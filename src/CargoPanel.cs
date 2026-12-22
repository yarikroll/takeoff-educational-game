using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Takeoff
{
    public sealed partial class FlightSchool
    {
        private Airlift _strip = null!;
        private int _stop, _load, _score, _tries;
        private const string CargoBest = "Takeoff.airlift.best";

        private void StartAirlift()
        {
            _stop = _score = 0;
            NextStrip();
        }

        private void NextStrip()
        {
            _stop++;
            _load = 3;
            _tries = 2;
            _strip = new Airlift(Random.Range(3, 9) * (_stop == 2 ? -1 : 1),
                (_stop - 1) * 900, Random.Range(1, Airlift.MaxLoad + 1));
            CargoBrief();
        }

        private void CargoBrief()
        {
            Page();
            Title($"AIRLIFT   {_stop} / 3");
            Words($"Deliver as many crates as you can.\n{_tries} tries left here. Best load counts.", 60, 69);
            string wind = _strip.Wind > 0 ? "headwind" : "tailwind";
            Words($"{_strip.Length} m strip at {_strip.Altitude} m altitude\n{Math.Abs(_strip.Wind)} m/s {wind}", 134, 65, 21);
            var cargo = Words("", 206, 50, 24);
            var hint = Words("", 307, 90, 19);
            var boxes = new UnityEngine.UI.Image[6];
            void SelectLoad(int count)
            {
                _load = Mathf.Clamp(count, 1, Airlift.MaxLoad);
                cargo.text = $"{_load} {(_load == 1 ? "crate" : "crates")}   •   {_load * 60} kg";
                var m = _strip.Flight(_load);
                hint.text = $"Auto liftoff at {Math.Ceiling(m.Goal)} m/s\n" +
                    (_stop == 1 ? "More cargo raises the speed you need." :
                     _stop == 2 ? "A tailwind means more ground speed to get the same airflow." :
                     "Thin air gives less lift. Can the headwind make up for it?");
                for (int i = 0; i < 6; i++) boxes[i].color = i < _load ? new Color32(255,196,57,255) : new Color(.3f,.34f,.4f);
            }

            for (int i = 0; i < 6; i++)
                boxes[i] = Box(_panel, "Crate", -99 + i*34, 263, 28, 28, Blue).GetComponent<UnityEngine.UI.Image>();
            Click(_panel, "-", -178, 248, 65, 56, () => SelectLoad(_load - 1), true, Blue, 36);
            Click(_panel, "+", 113, 248, 65, 56, () => SelectLoad(_load + 1), true, Blue, 36);
            SelectLoad(_load);
            Next("SEND PLANE", () => Launch(_strip.Flight(_load)));
        }

        private int _bestLoad;
        private void CargoResult(RunwayChallenge m, RunwayChallenge.Attempt a)
        {
            if (_tries == 2) _bestLoad = 0;
            _tries--;
            bool won = a.Outcome == Finish.Airborne;
            if (won) _bestLoad = Math.Max(_bestLoad, _load);
            Title(won ? "DELIVERED" : "STRIP TOO SHORT");
            Words(won ? $"{_load} delivered with {m.Length - a.Distance:F0} m left." :
                $"Reached {a.Airspeed:F1} m/s. Needed {Math.Ceiling(m.Goal)} m/s.", 65, 65, 22);
            Words($"At liftoff the wings need {Math.Ceiling(m.Goal)} m/s of airspeed. " +
                (_strip.Wind > 0 ? "The headwind helps, so" : "The tailwind hurts, so") +
                $" the wheels need {Math.Ceiling(m.Goal) - m.Headwind} m/s on the ground.", 132, 120);
            Words($"Best here   {_bestLoad} crates", 259, 50, 23);
            void Bank()
            {
                _score += _bestLoad;
                if (_stop < 3) { NextStrip(); return; }
                Page();
                Title("AIRLIFT COMPLETE");
                int best = Math.Max(_score, PlayerPrefs.GetInt(CargoBest, 0));
                PlayerPrefs.SetInt(CargoBest, best);
                PlayerPrefs.Save();
                Words($"{_score} crates delivered\n{_score * 60} kg of supplies", 84, 91, 26);
                Words($"Personal best   {best} crates", 184, 60);
                Words("A lighter load helps twice. The engine accelerates less mass and the wings need less speed for lift.", 249, 132);
                Next("NEW ROUTE", StartAirlift);
            }
            if (_tries > 0 && _bestLoad < Airlift.MaxLoad && (won || _load > 1))
            {
                Click(_panel, "Finish stop", -130, 332, 260, 48, Bank);
                Next(won ? "TRY MORE CARGO" : "LIGHTEN LOAD", () => { _load += won ? 1 : -1; CargoBrief(); });
            }
            else Next(_stop == 3 ? "SEE TOTAL" : "NEXT STRIP", Bank);
        }
    }
}
