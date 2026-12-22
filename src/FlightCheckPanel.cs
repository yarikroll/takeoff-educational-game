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
                Words("We couldn't read the mass and wingspan of this plane. Check that it has wings, or enter its measurements.", 85, 155);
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
            int limit = (int)Math.Min(12, Math.Ceiling(f.StallSpeed * 1.1));
            var task = LessonsBank.Problem(f, step, limit > 1 ? UnityEngine.Random.Range(1, limit) : 0);
            Title(task.Title);
            Words(task.Prompt, 58, 88);
            Words(task.Formula, 146, 78, 21);
            var field = NumberField(task.Label, 232, "");
            var feedback = Words("", 280, 66, 19);
            bool done = false;
            Button next = null!;
            void Finish(string prefix)
            {
                if (done) return;
                done = true;
                field.readOnly = true;
                feedback.text = $"{prefix}{task.Answer:G6} {task.Unit}";
                next.GetComponentInChildren<Text>().text = step == 5 ? "PLAY AIRLIFT" : "NEXT QUESTION";
            }
            next = Click(_stack, "CHECK ANSWER", -200, 420, 400, 60, () =>
            {
                if (done) { if (step < 5) MathTask(step+1); else Show(5); return; }
                if (FlightCheck.IsClose(field.text, task.Answer, task.Unit)) Finish("Correct!  ");
                else feedback.text = task.Hint;
            }, true, Blue, 42);
            Click(_panel, "Show answer", -155, 351, 310, 42, () => Finish("Answer   "));
        }

        private readonly System.Random _random = new System.Random();
        private int[] _round = Array.Empty<int>();
        private int _points;

        private void StartQuiz()
        {
            _round = LessonsBank.Draw(_random, 5, _round.Length == 0 ? -1 : _round[0]);
            _points = 0;
            Quiz(0);
        }

        private void Quiz(int n)
        {
            Page();
            var q = LessonsBank.Questions[_round[n]];
            Title($"DESIGN QUIZ   {n+1} / {_round.Length}");
            Words(q.Prompt, 58, 97, 21);
            var feedback = Words("", 308, 97, 19);
            bool answered = false;
            var buttons = new Button[3];
            int offset = _random.Next(3);
            for (int i = 0; i < buttons.Length; i++)
            {
                int option = (i + offset) % 3;
                buttons[i] = Click(_panel, q.Options[option], -168, 158 + 50*i, 336, 44, () =>
                {
                    if (answered) return;
                    answered = true;
                    bool correct = q.Answer == option;
                    if (correct) _points++;
                    for (int j = 0; j < buttons.Length; j++)
                    {
                        var b = buttons[j];
                        b.transition = Selectable.Transition.None;
                        b.interactable = false;
                        b.image.color = (j + offset) % 3 == q.Answer ? new Color32(33,130,89,255) : new Color(.22f,.25f,.3f);
                    }
                    feedback.text = (correct ? "Correct! " : q.Options[q.Answer] + ". ") + q.Why;
                    if (n+1 < _round.Length) Next("NEXT QUESTION", () => Quiz(n+1));
                    else Next($"SCORE {_points}/5   PLAY AGAIN", StartQuiz);
                });
            }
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
                ("RUNWAY WIND", "Airspeed measures flow past the wings. Ground speed measures how fast the runway passes under the wheels.",
                  "At 30 m/s airspeed a 6 m/s headwind means rolling at 24 m/s. Turn around and you need 36 m/s. Try Airlift to see how much runway that costs.", ""),
                ("CARGO", "Wing loading is weight divided by wing area. Loading the same wings with more supplies raises stall speed.",
                  $"Your wing loading is {f.Weight/f.Area:G4} N/m². Add 21% more mass and stall speed rises 10%, because lift depends on speed squared.", "lift-equation"),
                ("TURNING", "Banking tilts the lift force. Part pulls you around the turn, leaving less to hold you up.",
                  "In a steady level turn at 60 degrees of bank, only half the lift points up. You need twice the lift and stall speed rises about 41%.", ""),
                ("TEST YOUR DESIGN", "Press F2 in the designer to copy mass, wing area and span. Reopen the panel after changing the aircraft.",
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
