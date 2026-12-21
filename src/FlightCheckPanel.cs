using System;
using UnityEngine;
using UnityEngine.UI;

namespace Takeoff
{
    public sealed partial class FlightSchool
    {
        // Only validated edits enter _values. Every lesson uses the same plane.
        private FlightCheck Plane => FlightCheck.Calculate(_values, out _, _engines)!;
        private string[]? _saved;
        private string _savedName = "";

        private void Check()
        {
            Page();
            if (_missingAircraft)
            {
                Title("CHECK YOUR WINGS");
                Words("I couldn't read the mass and wingspan of this plane. Check that it has wings, or enter its measurements.", 85, 155);
                Click(_panel, "Use example trainer", -142, 300, 284, 46, Example);
                Next("ENTER DETAILS", () => Edit(0, (string[])_values.Clone()));
                return;
            }
            var headline = Label(_panel, "", 0, 16, 370, 46, 35, true);
            var icon = Rect(_panel, "Trainer", -107, 70, 214, 78);
            icon.gameObject.AddComponent<Image>().sprite = PlaneIcon();
            icon.pivot = new Vector2(.5f,.5f);
            icon.anchoredPosition = new Vector2(0, -109);
            var reason = Words("", 154, 91, 21);
            var speed = Words("", 263, 36, 22);
            var source = Words("", 350, 50, 18);
            void Refresh()
            {
                var f = Plane;
                speed.text = $"Airspeed     {f.Speed:G5} m/s";
                source.text = _engines?.Label ?? _aircraft + "  •  Estimate";
                var tilt = 0f;
                if (!f.InRange)
                {
                    headline.text = "TOO FAST TO ESTIMATE";
                    reason.text = "This lesson models low speeds. Move the slider to the left.";
                }
                else if (!f.HasLift)
                {
                    headline.text = "TOO SLOW";
                    reason.text = "The wings can't lift this much weight. Try a higher speed or bigger wings.";
                    tilt = -9;
                }
                else if (_unknownThrust)
                {
                    headline.text = "ENOUGH LIFT";
                    reason.text = "This propulsion setup is outside the model. Try a forward-facing jet or propeller.";
                }
                else if (_engines?.Count == 0)
                {
                    headline.text = "GLIDE ONLY";
                    reason.text = "The wings can support you, but you need an engine to maintain speed in level flight.";
                }
                else if (!f.HasThrust)
                {
                    headline.text = "NEEDS MORE THRUST";
                    reason.text = "The wings can lift the plane, but drag will slow it down. Try a stronger engine.";
                    tilt = -4;
                }
                else
                {
                    headline.text = "LEVEL FLIGHT POSSIBLE";
                    reason.text = "You have enough lift and thrust. How slowly can you fly?";
                }
                icon.localRotation = Quaternion.Euler(0, 0, tilt);
            }
            SpeedSlider((float)Plane.Speed, v => { _values[3] = Num(v); Refresh(); });
            Refresh();
            Next("PLANE DETAILS", () => Edit(0, (string[])_values.Clone()));
        }

        private void Example()
        {
            _values = FlightCheck.Trainer();
            _aircraft = "Example trainer";
            _engines = null;
            _missingAircraft = false;
            Check();
        }

        private void Edit(int group, string[] draft)
        {
            Page();
            string[] titles = { "YOUR PLANE", "ENGINE AND AIR", "WING SETTINGS" };
            string[] help = {
                "Measure both wings together. Span is the distance from tip to tip.",
                _engines?.Label ?? "The trainer has a fixed thrust rating.",
                "Leave these estimates as they are unless you have test data."
            };
            Title(titles[group]);
            var hint = Words(help[group], 62, 75);
            int[][] fields = { new[] {0, 1, 2}, new[] {5, 4, 3}, new[] {6, 7, 8} };
            var edits = new InputField[3];
            for (int i = 0; i < 3; ++i)
            {
                int field = fields[group][i];
                edits[i] = NumberField(FlightCheck.Labels[field], 146 + i * 57, draft[field]);
                if (field == 5)
                {
                    edits[i].readOnly = true;
                    edits[i].text = _unknownThrust ? "Unknown" : Num(FlightCheck.Calculate(draft, out _, _engines)!.Thrust);
                }
            }
            if (group == 1 && !_unknownThrust)
            {
                void RefreshRating(string _unused)
                {
                    draft[4] = edits[1].text;
                    draft[3] = edits[2].text;
                    var model = FlightCheck.Calculate(draft, out _, _engines);
                    edits[0].text = model == null ? "" : Num(model.Thrust);
                }
                edits[1].onValueChanged.AddListener(RefreshRating);
                edits[2].onValueChanged.AddListener(RefreshRating);
            }
            bool Collect()
            {
                for (int i = 0; i < 3; ++i)
                    if (fields[group][i] != 5) draft[fields[group][i]] = edits[i].text;
                if (FlightCheck.Calculate(draft, out string error) != null) return true;
                hint.text = error;
                hint.color = new Color(1,.78f,.55f);
                return false;
            }
            Click(_panel, group == 0 ? "Engine and air" : "Back", -175, 335, 170, 48, () =>
            {
                if (Collect()) Edit(group == 0 ? 1 : group-1, draft);
            });
            if (group == 0)
                Click(_panel, "Compare", 5, 335, 170, 48, () => { if (Collect()) Compare(draft); });
            else
                Click(_panel, group == 1 ? "Wing settings" : "Plane", 5, 335, 170, 48,
                    () => { if (Collect()) Edit(group == 1 ? 2 : 0, draft); });
            Next("CHECK FLIGHT", () =>
            {
                if (!Collect()) return;
                Apply(draft);
                Check();
            });
        }

        private void Apply(string[] draft)
        {
            if (_missingAircraft || draft[0] != _values[0] || draft[1] != _values[1] || draft[2] != _values[2])
                _aircraft = "Custom design";
            _values = draft;
            _missingAircraft = false;
        }

        private void Compare(string[] draft)
        {
            Page();
            Title("COMPARE DESIGNS");
            var candidate = FlightCheck.Calculate(draft, out _)!;
            if (_saved == null)
                Words("Save this design, then change its wing area. Can you lower its stall speed without adding thrust?", 80, 150);
            else
            {
                var saved = FlightCheck.Calculate(_saved, out _)!;
                Words($"Stall speed\nSaved   {saved.StallSpeed:F1} m/s\nNew   {candidate.StallSpeed:F1} m/s", 60, 115, 23);
                Words("The plane with the lower stall speed can fly more slowly before it loses lift.", 177, 88);
                Click(_panel, "Restore saved design", -155, 270, 310, 45, () =>
                {
                    _values = (string[])_saved.Clone();
                    _aircraft = _savedName;
                    _engines = _savedEngines;
                    _missingAircraft = false;
                    Check();
                });
            }
            Click(_panel, "Back", -155, 337, 310, 45, () => Edit(0, draft));
            Next("SAVE DESIGN", () =>
            {
                Apply(draft);
                _saved = (string[])draft.Clone();
                _savedName = _aircraft;
                _savedEngines = _engines;
                Check();
            });
        }

        private void MathTask(int step)
        {
            Page();
            var f = Plane;
            bool weight = step == 0;
            string unit = weight ? "N" : "m/s";
            double target = weight ? f.Mass * 9.81 : f.StallSpeed;
            Title(weight ? "HOW HEAVY IS IT?" : "HOW SLOW CAN IT FLY?");
            Words(weight ? $"Your plane has a mass of {f.Mass:G6} kg. What is its weight in newtons?"
                         : "Find the stall speed. That's the slowest speed that can support the plane in level flight.", 58, 88);
            Words(weight ? "Weight = mass × gravity\nUse 9.81 for gravity."
                         : $"Take the square root of\n(2 × {f.Weight:G6}) / ({f.Density:G5} × {f.Area:G5} × {f.ClMax:G4})", 146, 78, 21);
            var field = NumberField(weight ? "Weight (N)" : "Stall speed (m/s)", 232, "");
            var feedback = Words("", 280, 66, 19);
            string solution = weight ? $"{f.Mass:G6} × 9.81 = {target:G6} N"
                : $"Stall speed = {target:G5} m/s";
            bool done = false;
            Button next = null!;
            next = Click(_stack, "CHECK ANSWER", -200, 420, 400, 60, () =>
            {
                if (done) { if (weight) MathTask(1); else Show(0); return; }
                if (FlightCheck.IsClose(field.text, target, unit)) Finish("Correct!  ");
                else feedback.text = weight ? "Multiply mass by gravity. Try again." : "Divide first, then take the square root.";
            }, true, Blue, 42);
            void Finish(string prefix)
            {
                done = true;
                field.readOnly = true;
                feedback.text = prefix + solution;
                next.GetComponentInChildren<Text>().text = weight ? "NEXT QUESTION" : "FLIGHT CHECK";
            }
            Click(_panel, "Show answer", -155, 351, 310, 42, () => Finish(""));
        }

        private static readonly (string Prompt, string[] Options, int Answer, string Why)[] Questions = {
            ("Your plane stalls just before landing. Which change helps it fly more slowly?",
             new[] { "Add cargo", "Increase wing area", "Shorten the wings" }, 1,
             "A bigger wing can support the same weight at a lower speed."),
            ("Your engine can't keep up with drag. What happens if you keep the plane level?",
             new[] { "It slows down", "It speeds up", "Speed stays the same" }, 0,
             "Drag pulls harder than the engine pushes, so airspeed falls."),
            ("You add cargo without changing the wings. How does stall speed change?",
             new[] { "It stays the same", "It falls", "It rises" }, 2,
             "More weight needs more lift. The same wings now need more speed."),
            ("Your plane passes the flight check but keeps pitching down. What should you check?",
             new[] { "Runway length", "Balance and trim", "Fuel color" }, 1,
             "A plane can still rotate even when forces balance. Check the center of mass and elevator."),
            ("You roll at 30 m/s into a 10 m/s headwind. What is your airspeed?",
             new[] { "40 m/s", "30 m/s", "20 m/s" }, 0,
             "The air moves toward you, so the wings feel 30 + 10 m/s."),
            ("You double airspeed without changing air density, wing area or lift coefficient. How much lift do you get?",
             new[] { "Half as much", "Twice as much", "Four times as much" }, 2,
             "Lift depends on speed squared. Two times two is four.")
        };

        private void Quiz(int n)
        {
            Page();
            var q = Questions[n];
            Title($"DESIGN QUIZ   {n+1} / {Questions.Length}");
            Words(q.Prompt, 58, 95, 21);
            var feedback = Words("", 313, 89, 19);
            for (int i = 0; i < q.Options.Length; i++)
            {
                int option = i;
                Click(_panel, q.Options[i], -168, 161 + 51*i, 336, 44, () =>
                {
                    feedback.text = (q.Answer == option ? "Correct! " : "Try again. ") + q.Why;
                });
            }
            Next(n < Questions.Length - 1 ? "NEXT QUESTION" : "TRY AGAIN", () => Quiz((n+1) % Questions.Length));
        }

        private void Guide(int n)
        {
            Page();
            var f = Plane;
            var pages = new (string Title, string Concept, string Example, string Link)[] {
                ("LIFT AND WEIGHT", "Gravity pulls down. Air flowing around the wings creates lift. For level flight, lift must balance weight.",
                  $"Your plane weighs {f.Weight:G5} newtons. That's the lift it needs to stay level.", "lift-equation"),
                ("AIRSPEED", "Airspeed is how fast the plane moves through the air. At the same wing angle, flying faster usually gives you more lift.",
                  "Lift = ½ × air density × speed² × wing area × lift coefficient.\n\nThin air at high altitude means less lift at the same speed.", "lift-equation"),
                ("STALL SPEED", "The lift coefficient tells you how well the wing turns airflow into lift. Its highest value is called CLmax.",
                  $"Stall speed = square root of\n(2 × weight) / (air density × area × CLmax).\n\nFor your plane, that's {f.StallSpeed:G4} m/s.", "lift-equation"),
                ("THRUST AND DRAG", "The engine pushes forward. Drag pulls back. To keep your speed steady, the two must balance.",
                  f.HasLift && f.InRange ? $"At your selected speed, the model needs {f.Drag:G5} N of thrust to match drag." : "Try a speed above stall in the low-speed range to estimate drag.", "drag-equation"),
                ("WING SHAPE", "CD0 measures drag when the wings produce no lift. Making lift adds more drag, called induced drag.",
                  "Longer, narrower wings can reduce induced drag. Efficiency e describes how evenly the wing uses its span compared with an ideal lift distribution.", "induced-drag-coefficient"),
                ("ENGINE POWER", "Jets report rated thrust. For a propeller we estimate thrust from engine power, propeller diameter and airspeed.",
                  "Try moving the airspeed slider, then open Plane Details and Engine and Air. At higher speeds, the same propeller power gives less thrust.", "propellers"),
                ("TEST YOUR DESIGN", "Open Flight School in the designer to copy mass, wing area and span. Reopen it after changing the aircraft.",
                  "This is a low-speed estimate for level flight. It assumes standard air. Test balance, controls and takeoff distance in the game.", "")
            };
            var lesson = pages[n];
            Title(lesson.Title);
            Words(lesson.Concept, 68, 115, 21);
            Words(lesson.Example, 191, 142);
            if (lesson.Link != "")
                Click(_panel, "Read at NASA Glenn", -150, 346, 300, 44, () =>
                    Application.OpenURL("https://www1.grc.nasa.gov/beginners-guide-to-aeronautics/" + lesson.Link + "/"));
            Next(n == pages.Length-1 ? "FLIGHT CHECK" : "NEXT", () =>
            {
                if (n == pages.Length-1) Show(0);
                else Guide(n+1);
            });
        }
    }
}
