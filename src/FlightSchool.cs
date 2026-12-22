using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using Jundroo.SimplePlanes.ModTools.Interfaces;
using UnityEngine;
using UnityEngine.UI;
using SceneManager = UnityEngine.SceneManagement.SceneManager;

namespace Takeoff
{
    // Use the shipped menu factory so font, scaling, hover, back button, scrolling
    // and page transitions follow SimplePlanes. Its page types are assembly-internal.
    public sealed partial class FlightSchool : MonoBehaviour
    {
        private const string School = "takeoff-educational-game";
        private static readonly string[] Lessons = { "FLIGHT CHECK", "TRY THE MATH", "DESIGN QUIZ", "HOW IT WORKS", "TAKEOFF", "AIRLIFT" };
        private static readonly Type? MainType = typeof(Assets.Scripts.Scenes.SceneManager).Assembly
            .GetType("Assets.Scripts.Menu.LevelMenu.MainPageScript");
        private const BindingFlags Members = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
        private static object Call(Component target, string method, params object?[] args) =>
            target.GetType().GetMethod(method, Members)!.Invoke(target, args)!;
        private static Component Field(Component c, string name) =>
            (Component)c.GetType().GetField(name, Members)!.GetValue(c)!;

        private Component? _main, _page;
        private Button[] _tabs = Array.Empty<Button>();
        private RectTransform _view = null!;
        private GameObject? _overlay;
        private GameObject? _content;
        private Font _heading = null!, _body = null!;
        private Sprite? _planeIcon, _schoolIcon, _knob;
        private int _scene = -1;
        private bool _registered, _menuAttempted;
        private float _nextAttempt, _openInDesignerUntil;
        private string[] _values = FlightCheck.Trainer();
        private string _aircraft = "Example trainer";
        private bool _missingAircraft;
        private Powerplant? _engines, _savedEngines;
        private bool _unknownThrust => _engines?.Known == false;
        internal static bool PanelOpen { get; private set; }

        private void Update()
        {
            var scene = SceneManager.GetActiveScene();
            if (scene.handle != _scene)
            {
                CloseOverlay();
                _scene = scene.handle;
                _menuAttempted = _registered = false;
                _nextAttempt = 0;
                _main = _page = null;
                _tabs = Array.Empty<Button>();
            }
            if (Input.GetKeyDown(KeyCode.F2) && !Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.RightShift))
            {
                if (_main != null && _page != null)
                {
                    if (Mathf.Abs(_page.transform.localPosition.x) < 1) Call(_page, "OnBackClicked");
                    else Call(_main, "SelectPage", School);
                }
                else if (SimplePlanesBridge.IsInDesigner || SimplePlanesBridge.IsInFlightLevel) ToggleOverlay();
            }
            if (PanelOpen && Input.GetKeyDown(KeyCode.Escape)) CloseOverlay();
            if (Time.unscaledTime < _nextAttempt) return;
            _nextAttempt = Time.unscaledTime + 0.4f;
            if (_openInDesignerUntil > Time.unscaledTime && SimplePlanesBridge.IsInDesigner &&
                SimplePlanesBridge.GetDesignerAircraft() != null)
            {
                _openInDesignerUntil = 0;
                if (!PanelOpen) ToggleOverlay();
            }
            if (!_menuAttempted && scene.name == "LevelMenu" && MainType != null)
            {
                var main = FindObjectOfType(MainType) as Component;
                if (main == null || !(Call(main, "get_Buttons") is IList buttons) || buttons.Count < 2) return;
                _menuAttempted = true;
                try { InstallMenu(main, buttons); }
                catch (Exception ex) { Debug.LogError("[takeoff-educational-game] Could not add menu page. " + ex); }
            }
            if (!_registered && SimplePlanesBridge.IsInDesigner && SimplePlanesBridge.GetDesignerAircraft() != null)
            {
                try
                {
                    _registered = Assets.Game.UserInterfaceModService.Instance
                        .CreateDesignerButton(SchoolIcon(), School, ToggleOverlay) != null;
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[takeoff-educational-game] Designer toolbar unavailable. " + ex.Message);
                    _nextAttempt = Time.unscaledTime + 4;
                }
            }
        }

        private static void FitTitle(Text label)
        {
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.resizeTextMaxSize = label.fontSize;
            label.resizeTextMinSize = 14;
            label.resizeTextForBestFit = true;
        }

        private void InstallMenu(Component main, IList buttons)
        {
            var page = (Component)Call(main, "CreateListPage", School);
            var title = (Text)Field(page, "_titleText");
            FitTitle(title);
            var description = (Text)Field(page, "_description");
            _heading = title.font;
            _body = description.font;
            // Leave the native header, back control and scroll list intact.
            var right = description.transform;
            while (right.parent != page.transform && !title.transform.IsChildOf(right.parent)) right = right.parent;
            right.gameObject.SetActive(false);
            Field(page, "_playButton").gameObject.SetActive(false);
            _view = Rect(page.transform, "FlightSchool", 0, 98, 400, 480);
            _tabs = new Button[Lessons.Length];
            for (int n = 0; n < Lessons.Length; n++)
            {
                int index = (n + 4) % Lessons.Length;
                var item = (MonoBehaviour)Call(page, "AddButton", Lessons[index], Lessons[index], "", null);
                item.enabled = false; // replace the level-launch callback, retain Button and its native sounds
                var tab = item.GetComponent<Button>();
                tab.onClick.AddListener(() => Show(index));
                _tabs[index] = tab;
            }
            var designer = (MonoBehaviour)Call(page, "AddButton", "CHECK MY PLANE", "CHECK MY PLANE", "", null);
            designer.enabled = false;
            designer.GetComponent<Button>().onClick.AddListener(() =>
            {
                _openInDesignerUntil = Time.unscaledTime + 25;
                SimplePlanesBridge.OpenDesigner();
            });
            Show(4);
            var entry = (Component)Call(main, "AddButton", School, "");
            FitTitle((Text)Field(entry, "_text"));
            // The game's factory appends after Quit. Rotate positions to put the new item after Play.
            var insert = ((Component)buttons[1]!).transform.localPosition;
            for (int i = 2; i < buttons.Count; ++i)
                ((Component)buttons[i-1]!).transform.localPosition = ((Component)buttons[i]!).transform.localPosition;
            entry.transform.localPosition = insert;
            entry.transform.SetSiblingIndex(((Component)buttons[0]!).transform.GetSiblingIndex() + 1);
            buttons.RemoveAt(buttons.Count - 1);
            buttons.Insert(1, entry);
            // Hide the stock About entry only for this menu instance.
            for (int i = 0; i < buttons.Count; i++)
            {
                var item = (Component)buttons[i]!;
                var label = item.GetComponentInChildren<Text>(true);
                if (label == null || !string.Equals(label.text.Trim(), "About", StringComparison.OrdinalIgnoreCase)) continue;
                item.gameObject.SetActive(false);
                for (int j = buttons.Count - 1; j > i; j--)
                    ((Component)buttons[j]!).transform.localPosition = ((Component)buttons[j-1]!).transform.localPosition;
                buttons.RemoveAt(i);
                break;
            }
            _main = main;
            _page = page;
        }

        private void ToggleOverlay()
        {
            if (_overlay != null) { CloseOverlay(); return; }
            foreach (var font in Resources.FindObjectsOfTypeAll<Font>())
            {
                if (font.name == "AldotheApache") _heading = font;
                if (font.name == "DroidSans") _body = font;
            }
            if (_body == null) _body = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_heading == null) _heading = _body;
            _missingAircraft = !ReadPlane();
            _overlay = new GameObject("FlightSchool", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = _overlay.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 180;
            var scale = _overlay.GetComponent<CanvasScaler>();
            scale.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scale.referenceResolution = new Vector2(1320, 1080);
            scale.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            var frame = Rect(_overlay.transform, "Lessons", 0, 0, 400, 700);
            frame.anchorMin = frame.anchorMax = frame.pivot = new Vector2(0, .5f);
            frame.anchoredPosition = new Vector2(18, 0);
            var bar = Box(frame, "Header", -200, 0, 400, 60, Dark);
            Label(bar, School, -30, 0, 330, 60, 36, true);
            Click(bar, "X", 140, 0, 60, 60, CloseOverlay, true, Blue, 32);
            _tabs = new Button[Lessons.Length];
            for (int i = 0; i < Lessons.Length; i++)
            {
                int n = i;
                _tabs[i] = Click(frame, Lessons[i], -200 + 202 * (i % 2), 65 + 50 * (i / 2), 198, 45, () => Show(n), true, Dark, 26);
            }
            _view = Rect(frame, "Activity", -200, 220, 400, 480);
            PanelOpen = true;
            Show(0);
        }

        private void CloseOverlay()
        {
            CancelRoll();
            PanelOpen = false;
            if (_overlay != null) Destroy(_overlay);
            _overlay = null;
        }

        private bool ReadPlane()
        {
            var designer = SimplePlanesBridge.IsInDesigner;
            var craft = designer ? SimplePlanesBridge.GetDesignerAircraft() : SimplePlanesBridge.GetPlayerAircraft();
            if (craft == null) return false;
            try
            {
                var snapshot = (string[])_values.Clone();
                double mass = designer ? craft.GetStats(AircraftStats.LoadedWeight) : SimplePlanesBridge.ReadLiveTelemetry(craft).MassKg;
                snapshot[0] = Num(mass);
                snapshot[1] = Num(craft.GetStats(AircraftStats.WingArea));
                snapshot[2] = Num(craft.GetStats(AircraftStats.WingSpan));
                var engines = EngineReader.Read(craft);
                snapshot[5] = "0";
                if (FlightCheck.Calculate(snapshot, out _) == null) return false;
                _engines = engines;
                _values = snapshot;
                _aircraft = designer ? "Your hangar design" : "Your aircraft";
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[takeoff-educational-game] Could not read wing data. " + ex.Message);
                return false;
            }
        }

        private static string Num(double x) => x.ToString(x >= 100 ? "0.#" : "0.###", CultureInfo.InvariantCulture);

        private void Show(int index)
        {
            for (int i = 0; i < _tabs.Length; i++)
            {
                var colors = _tabs[i].colors;
                colors.normalColor = i == index ? Blue : Dark;
                colors.selectedColor = colors.normalColor;
                _tabs[i].colors = colors;
            }
            switch (index)
            {
                case 0: Check(); break;
                case 1: MathTask(0); break;
                case 2: StartQuiz(); break;
                case 3: Guide(0); break;
                case 5: StartAirlift(); break;
                case 4: MissionBrief(PanelOpen ? 3 : _stage); break;
            }
        }
    }
}
