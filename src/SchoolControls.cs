using System;
using UnityEngine;
using UnityEngine.UI;

namespace Takeoff
{
    public sealed partial class FlightSchool
    {
        // The game's linear-color UI uses almost opaque black over the moving sky.
        private static readonly Color Dark = new Color(0, 0, 0, .95f);
        private static readonly Color Blue = new Color32(43, 90, 157, 255);
        private RectTransform _panel = null!, _stack = null!;

        // Same canvas units as LevelMenu. All child coordinates are top-centred.
        private static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
        {
            var rt = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = new Vector2(.5f, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w, h);
            return rt;
        }

        private static RectTransform Box(Transform parent, string name, float x, float y, float w, float h, Color color)
        {
            var box = Rect(parent, name, x, y, w, h);
            box.gameObject.AddComponent<Image>().color = color;
            return box;
        }

        private Text Label(Transform parent, string value, float x, float y, float w, float h, int size = 20,
            bool title = false, TextAnchor align = TextAnchor.MiddleCenter)
        {
            var t = Rect(parent, "Label", x - w / 2, y, w, h).gameObject.AddComponent<Text>();
            t.font = title ? _heading : _body;
            t.fontSize = size;
            t.alignment = align;
            t.color = Color.white;
            t.raycastTarget = false;
            t.supportRichText = false;
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = 15;
            t.resizeTextMaxSize = size;
            t.text = value;
            return t;
        }

        private Button Click(Transform parent, string caption, float x, float y, float w, float h, Action action,
            bool title = false, Color? color = null, int size = 20)
        {
            var rt = Box(parent, caption, x, y, w, h, Color.white);
            var btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = rt.GetComponent<Image>();
            var c = btn.colors;
            c.normalColor = color ?? Blue;
            c.highlightedColor = new Color32(65, 125, 192, 255);
            c.selectedColor = c.normalColor;
            c.pressedColor = new Color32(25, 63, 111, 255);
            c.fadeDuration = .06f;
            btn.colors = c;
            var text = Label(rt, caption, 0, 0, w - 12, h, size, title);
            if (!title) text.fontStyle = FontStyle.Bold;
            btn.onClick.AddListener(() => action());
            return btn;
        }

        private void Page()
        {
            CancelRoll();
            if (_content != null)
            {
                _content.SetActive(false);
                Destroy(_content);
            }
            _stack = Rect(_view, "Lesson", -200, 0, 400, 480);
            _content = _stack.gameObject;
            _panel = Box(_stack, "Description", -200, 0, 400, 410, Dark);
        }

        private void Next(string text, Action action) => Click(_stack, text, -200, 420, 400, 60, action, true, Blue, 42);
        private void Title(string text) => Label(_panel, text, 0, 14, 364, 46, 34, true);
        private Text Words(string text, float top, float height, int size = 20) =>
            Label(_panel, text, 0, top, 356, height, size);

        private InputField NumberField(string label, float y, string value)
        {
            Label(_panel, label, -70, y, 210, 44, 20, false, TextAnchor.MiddleLeft);
            var input = Box(_panel, "Number", 45, y, 130, 44, new Color(1, 1, 1, .18f));
            var field = input.gameObject.AddComponent<InputField>();
            field.targetGraphic = input.GetComponent<Image>();
            field.textComponent = Label(input, "", 0, 0, 118, 44, 21);
            field.textComponent.resizeTextForBestFit = false;
            field.textComponent.supportRichText = false;
            field.characterLimit = 12;
            field.text = value;
            return field;
        }

        private void SpeedSlider(float initial, Action<float> change, float maximum = 100)
        {
            var rt = Rect(_panel, "Airspeed", -156, 300, 312, 48);
            var s = rt.gameObject.AddComponent<Slider>();
            Box(rt, "Track", -146, 18, 292, 12, new Color(.8f,.8f,.8f));
            var track = Rect(rt, "Range", -146, 18, 292, 12);
            var fill = Box(track, "Fill", 0, 0, 0, 0, Blue);
            fill.pivot = new Vector2(.5f,.5f);
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = Vector2.one;
            fill.offsetMin = fill.offsetMax = Vector2.zero;
            var thumb = Box(track, "Handle", 0, 0, 26, 14, Color.white);
            thumb.pivot = new Vector2(.5f, .5f);
            thumb.anchoredPosition = Vector2.zero;
            if (_knob == null)
            {
                foreach (var slider in Resources.FindObjectsOfTypeAll<Slider>())
                {
                    if (slider != s && slider.targetGraphic is Image icon && icon.sprite != null)
                    {
                        _knob = icon.sprite;
                        break;
                    }
                }
            }
            thumb.GetComponent<Image>().sprite = _knob;
            s.fillRect = fill;
            s.handleRect = thumb;
            s.targetGraphic = thumb.GetComponent<Image>();
            s.minValue = 1;
            s.maxValue = Mathf.Max(maximum, initial);
            s.wholeNumbers = true;
            s.value = initial;
            s.onValueChanged.AddListener(v => change(v));
        }

        private Sprite SchoolIcon()
        {
            if (_schoolIcon != null) return _schoolIcon;
            var tex = new Texture2D(128, 128, TextureFormat.RGBA32, false);
            for (int y = 0; y < 128; ++y)
            for (int x = 0; x < 128; ++x)
            {
                float d = Mathf.Abs(x - 64);
                bool cap = d + Mathf.Abs(y - 80) * 2.35f < 57;
                bool band = d < 34 && y < 51 + d * .42f && y > 24 + d * .31f;
                bool tassel = x >= 106 && x <= 111 && y < 78 && y > 39 ||
                              y > 24 && y < 41 && Mathf.Abs(x - 108) < 3 + (41 - y) * .26f;
                tex.SetPixel(x, y, cap || band || tassel ? Color.white : Color.clear);
            }
            tex.Apply();
            _schoolIcon = Sprite.Create(tex, new UnityEngine.Rect(0,0,128,128), new Vector2(.5f,.5f));
            return _schoolIcon;
        }

        // Original side profile, rendered at twice display resolution for a crisp white icon.
        private Sprite PlaneIcon()
        {
            if (_planeIcon != null) return _planeIcon;
            var tex = new Texture2D(480, 176, TextureFormat.RGBA32, false);
            var pixels = new Color32[tex.width * tex.height];
            void Shape(bool solid, params int[] xy)
            {
                for (int y = 0; y < 176; y++)
                {
                    float row = (y + .5f) / 2;
                    var crossings = new System.Collections.Generic.List<float>();
                    for (int i = 0, j = xy.Length - 2; i < xy.Length; j = i, i += 2)
                    {
                        if ((xy[i+1] > row) == (xy[j+1] > row)) continue;
                        crossings.Add(2 * (xy[i] + (row - xy[i+1]) * (xy[j] - xy[i]) / (xy[j+1] - xy[i+1])));
                    }
                    crossings.Sort();
                    for (int i = 1; i < crossings.Count; i += 2)
                        for (int x = Mathf.RoundToInt(crossings[i-1]); x < Mathf.RoundToInt(crossings[i]); x++)
                            pixels[(175-y)*480+x] = solid ? new Color32(255,255,255,255) : default;
                }
            }
            Shape(true, 10,44, 25,41, 16,13, 27,13, 53,40, 106,36, 128,24, 158,24, 180,37,
                208,40, 215,44, 215,52, 200,57, 153,62, 122,61, 54,50, 10,48);
            Shape(false, 118,36, 132,27, 143,27, 144,36);
            Shape(false, 148,27, 157,27, 173,37, 149,36);
            Shape(true, 135,51, 167,51, 124,78, 103,78);
            Shape(false, 47,44, 118,44, 174,48, 129,48);
            Shape(true, 218,46, 220,15, 223,16, 222,45, 231,48, 222,51, 220,81, 217,80, 218,51, 214,51, 214,46);
            tex.SetPixels32(pixels);
            tex.Apply();
            _planeIcon = Sprite.Create(tex, new UnityEngine.Rect(0, 0, 480, 176), new Vector2(.5f, .5f));
            return _planeIcon;
        }
    }
}
