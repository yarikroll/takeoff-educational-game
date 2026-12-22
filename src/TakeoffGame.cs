using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Takeoff
{
    public sealed partial class FlightSchool
    {
        private int _stage;
        private readonly float[] _picks = { 26, 30, 30, 40 };
        private readonly bool[] _options = new bool[4];
        private Coroutine? _roll;

        private void CancelRoll()
        {
            if (_roll == null) return;
            StopCoroutine(_roll);
            _roll = null;
        }

        private void MissionBrief(int stage)
        {
            Page();
            if (stage == 3 && (_missingAircraft || _unknownThrust || _engines?.Count == 0))
            {
                Title("RUNWAY TEST");
                Words("Add wings and a forward-facing engine in the designer, then reopen this panel. Or try the trainer.", 80, 170);
                Next("TRY TRAINER", () => MissionBrief(0));
                return;
            }
            if (stage < 3) _stage = stage;
            var m = RunwayChallenge.Mission(stage, _options[stage], Plane);
            int previous = stage == 0 ? (PanelOpen ? 3 : 2) : stage - 1;
            int following = stage == 2 ? (PanelOpen ? 3 : 0) : (stage+1) % 4;
            Click(_panel, "<", -182, 18, 48, 42, () => MissionBrief(previous));
            Click(_panel, ">", 134, 18, 48, 42, () => MissionBrief(following));
            Label(_panel, m.Title, 0, 12, 254, 54, 31, true);
            string rank = stage == 3 ? _engines?.Label ?? "Custom trial" :
                $"Mission {stage+1} of 3    •    Best {PlayerPrefs.GetInt(Key(stage), 0)}/3";
            Words(rank, 65, 35, 18);
            Words(m.Brief, 102, 98, 21);
            if (stage == 1 || stage == 2)
            {
                void Choose(bool b)
                {
                    _options[stage] = b;
                    MissionBrief(stage);
                }
                Click(_panel, stage == 1 ? "Flaps up" : "Tailwind", -170, 209, 165, 46,
                    () => Choose(false), false, !_options[stage] ? Blue : new Color(.22f,.25f,.3f));
                Click(_panel, stage == 1 ? "Flaps down" : "Headwind", 5, 209, 165, 46,
                    () => Choose(true), false, _options[stage] ? Blue : new Color(.22f,.25f,.3f));
            }
            else if (stage == 3)
                Click(_panel, "Check my wings", -150, 206, 300, 46, () => Show(0));
            else
            {
                var art = Rect(_panel, "Trainer", -75, 201, 150, 55);
                art.gameObject.AddComponent<Image>().sprite = PlaneIcon();
            }
            var pick = Words("", 263, 42, 22);
            void Set(float value)
            {
                _picks[stage] = value;
                pick.text = $"Lift off at   {value:F0} m/s";
            }
            Set(_picks[stage]);
            SpeedSlider(_picks[stage], Set, stage == 3 ? 100 : 50);
            Words("Drag the slider, then launch.", 351, 46, 18);
            Next("LAUNCH", () => Launch(m));
        }

        private static string Key(int stage) => "Takeoff.school.stars.v1." + stage;

        private void Launch(RunwayChallenge mission)
        {
            var attempt = mission.Launch(mission.Stage == 4 ? Math.Ceiling(mission.Goal) : _picks[mission.Stage]);
            Page();
            Title(mission.Title);
            var speed = Words("", 91, 50, 31);
            var runway = Box(_panel, "Runway", -178, 235, 356, 35, new Color(.28f,.32f,.38f));
            for (int i = 0; i < 9; i++) Box(runway, "Stripe", -161 + 38*i, 16, 19, 3, Color.white);
            for (int i = 0; i < 3; ++i) Box(runway, "End", 151 + i*8, 3, 4, 29, Color.white);
            var plane = Rect(_panel, "Aircraft", 0, 0, 100, 37);
            plane.pivot = new Vector2(.5f, .5f);
            plane.gameObject.AddComponent<Image>().sprite = PlaneIcon();
            var distance = Words("", 283, 66, 22);
            Next("SKIP TO RESULT", () => Debrief(mission, attempt));
            _roll = StartCoroutine(Playback(mission, attempt, speed, distance, plane));
        }

        private IEnumerator Playback(RunwayChallenge m, RunwayChallenge.Attempt a, Text speed, Text distance, RectTransform icon)
        {
            float elapsed = 0;
            float duration = Mathf.Clamp(a.Frames.Count / 60f, 1.4f, 4.5f);
            while (elapsed < duration + .9f)
            {
                if (_content == null || icon == null) { _roll = null; yield break; }
                if (!PanelOpen && _page != null && Mathf.Abs(_page.transform.localPosition.x) > 2)
                {
                    _roll = null;
                    if (m.Stage == 4) CargoBrief(); else MissionBrief(m.Stage);
                    yield break;
                }
                float progress = Mathf.Clamp01(elapsed / duration) * (a.Frames.Count-1);
                int i = (int)progress;
                var left = a.Frames[i];
                var right = a.Frames[Math.Min(i+1, a.Frames.Count-1)];
                float x = Mathf.Lerp(left.distance, right.distance, progress-i);
                float v = Mathf.Lerp(left.airspeed, right.airspeed, progress-i);
                float climb = a.Outcome == Finish.Airborne ? Mathf.Clamp01((elapsed-duration)*1.6f) : 0;
                icon.localRotation = Quaternion.Euler(0, 0, climb*13);
                icon.anchoredPosition = new Vector2(-133 + 254*x/(float)m.Length + 10*climb, -216 + 54*climb);
                speed.text = climb > 0 ? "AIRBORNE" : $"{v:F0} m/s";
                distance.text = $"{Math.Max(0, m.Length - x):F0} m of runway left";
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            _roll = null;
            Debrief(m, a);
        }

        private void Debrief(RunwayChallenge m, RunwayChallenge.Attempt a)
        {
            Page();
            if (m.Stage == 4) { CargoResult(m, a); return; }
            bool success = a.Outcome == Finish.Airborne;
            if (success && m.Stage < 3 && a.Stars > PlayerPrefs.GetInt(Key(m.Stage), 0))
            {
                PlayerPrefs.SetInt(Key(m.Stage), a.Stars);
                PlayerPrefs.Save();
            }
            Title(success ? "AIRBORNE" : a.Outcome == Finish.RunwayEnd ? "OUT OF RUNWAY" : "TRY AGAIN");
            if (success)
            {
                for (int j = 0; j < 3; j++)
                {
                    var medal = Box(_panel, "Medal", -94 + 70*j, 84, 48, 48,
                        j < a.Stars ? new Color32(255,196,57,255) : new Color(.4f,.43f,.48f));
                    if (_knob != null) medal.GetComponent<Image>().sprite = _knob;
                }
            }
            else Words($"Chosen speed    {_picks[m.Stage]:F0} m/s", 73, 60, 23);
            Words(m.Advice(a), 144, 115, 22);
            Words(success ? $"Rating   {a.Stars} / 3" : "Change one thing and try again.", 256, 55, 19);
            Click(_panel, "Watch replay", -164, 336, 158, 48, () => Launch(m));
            Click(_panel, "Why?", 6, 336, 158, 48, () => ExplainRun(m, a));
            if (success && m.Stage < 2) Next("NEXT MISSION", () => MissionBrief(m.Stage + 1));
            else if (success && m.Stage == 2) Next("MY RESULTS", Summary);
            else Next(success ? "FLIGHT CHECK" : "RETRY", () => { if (success) Show(0); else MissionBrief(m.Stage); });
        }

        private void ExplainRun(RunwayChallenge m, RunwayChallenge.Attempt a)
        {
            Page();
            Title("YOUR TAKEOFF");
            Words($"Stall speed   {m.Plane.StallSpeed:F1} m/s\nMission target   {Math.Ceiling(m.Goal):F0} m/s or more", 60, 80, 22);
            string lesson = m.Stage switch
            {
                1 => "Cargo raises the speed needed for lift. Flaps let the wing produce more lift at a lower speed, at the cost of extra drag.",
                2 => "Lift depends on airspeed. A headwind gives the wings airflow before the wheels even start moving.",
                _ => "This challenge adds 10% to stall speed for a margin. Accelerating beyond that uses more runway."
            };
            Words(lesson, 148, 122);
            Words($"You used {a.Distance:F0} of {m.Length:F0} m.\nAirspeed reached   {a.Airspeed:F1} m/s", 278, 108, 20);
            Next("ADJUST AND RETRY", () => MissionBrief(m.Stage));
        }

        private void Summary()
        {
            Page();
            Title("FLIGHT LOG");
            int total = 0;
            for (int i = 0; i < 3; ++i)
            {
                int stage = i;
                int score = PlayerPrefs.GetInt(Key(i), 0);
                total += score;
                Click(_panel, RunwayChallenge.Mission(i, false, Plane).Title + $"    {score} / 3",
                    -163, 90 + 65*i, 326, 53, () => MissionBrief(stage));
            }
            Words($"Best ratings   {total} / 9\nSelect a flight to improve your score.", 289, 96);
            Words("By Bekaidar and Yaroslav", 375, 30, 16);
            Next("FLIGHT CHECK", () => Show(0));
        }
    }
}
