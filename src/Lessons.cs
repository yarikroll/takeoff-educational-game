using System;
namespace Takeoff
{
    internal static class LessonsBank
    {
        internal static readonly (string Prompt, string[] Options, int Answer, string Why)[] Questions = {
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
             "Lift depends on speed squared. Two times two is four."),
            ("You turn onto the opposite runway. A headwind becomes a tailwind. What changes at the same ground speed?",
             new[] { "Less airflow", "More airflow", "Same airflow" }, 0,
             "A tailwind moves with you. Subtract its speed from ground speed to get airspeed."),
            ("The strip is short. What trade do you make by lowering takeoff flaps?",
             new[] { "Less weight, less lift", "More lift, more drag", "More thrust, more drag" }, 1,
             "Flaps curve the wing more. You can lift off slower, but extra drag resists acceleration."),
            ("Your glider needs to stay up longer. Which wing helps cut induced drag at the same lift and speed?",
             new[] { "Shorter span", "Longer span", "Thicker paint" }, 1,
             "Spreading lift over a longer span reduces the energy lost to downward airflow."),
            ("The same plane flies at the same true airspeed and wing angle high in the mountains. What happens to lift?",
             new[] { "More lift", "Same lift", "Less lift" }, 2,
             "Thinner air means less mass flows past the wing each second. Increase speed to compensate."),
            ("You double the wing area at the same speed, air density and lift coefficient. What happens to lift?",
             new[] { "It doubles", "It quadruples", "It halves" }, 0,
             "Lift scales directly with area. Speed is the term that gets squared."),
            ("You bank into a turn. Why do you need more total lift to hold altitude?",
             new[] { "Mass increases", "Drag disappears", "Lift tilts sideways" }, 2,
             "Part of the lift turns the plane. Only the vertical part supports its weight."),
            ("Your plane pitches up until the airflow separates over the wing. What triggered the stall?",
             new[] { "Too much wing angle", "Too much fuel", "A short runway" }, 0,
             "Beyond a critical angle to the airflow, lift drops. A hard pull can stall even a fast plane."),
            ("The engine stops. How can a glider keep moving through the air?",
             new[] { "Hold the nose high", "Trade height for speed", "Extend air brakes" }, 1,
             "Descending releases stored energy. That energy pays for the drag that slows the glider."),
            ("The jet pushes with 2,000 N and drag pulls with 1,500 N. What force is left in level flight?",
             new[] { "3,500 N forward", "500 N backward", "500 N forward" }, 2,
             "Opposing forces subtract. The extra 500 N accelerates the plane forward."),
            ("The wings support the plane. What happens to induced drag if you fly slower but stay level?",
             new[] { "It rises", "It falls", "It vanishes" }, 0,
             "At lower speed the wing needs a higher lift coefficient. Producing that lift costs more drag."),
            ("Your stall speed is 30 m/s. Which is the lowest whole speed with the game’s 10% margin?",
             new[] { "31 m/s", "33 m/s", "40 m/s" }, 1,
             "One tenth of 30 is 3. Add it to 30 for the game target of 33 m/s."),
            ("You remove half the cargo. Why does the same engine now accelerate the plane faster at the same net force?",
             new[] { "Gravity weakens", "Air gets thinner", "Less mass to move" }, 2,
             "Acceleration equals net force divided by mass. A smaller mass gives a larger acceleration.")
        };

        internal static int[] Draw(Random random, int count, int avoidFirst)
        {
            var order = new int[Questions.Length];
            for (int i = 0; i < order.Length; i++) order[i] = i;
            for (int i = 0; i < count; i++)
            {
                int j = random.Next(i, order.Length);
                if (i == 0 && j == avoidFirst) j = (j + 1) % order.Length;
                (order[i], order[j]) = (order[j], order[i]);
            }
            Array.Resize(ref order, count);
            return order;
        }

        internal static (string Title, string Prompt, string Formula, string Label, string Unit, double Answer, string Hint)
            Problem(FlightCheck f, int step, int wind)
        {
            double speed = Math.Ceiling(f.StallSpeed * 1.1);
            switch (step)
            {
                case 0: return ("WEIGHT", $"Your plane has a mass of {f.Mass:G6} kg. How hard does gravity pull it down?",
                    "Weight = mass × 9.81", "Weight (N)", "N", f.Mass * 9.81, "Multiply kg by 9.81 to get newtons.");
                case 1: return ("WING LOADING", "How much weight does each square metre of wing support on average?",
                    $"{f.Weight:G6} N ÷ {f.Area:G6} m²", "Loading (N/m²)", "N/m²", f.Weight/f.Area, "Divide weight by total wing area.");
                case 2: return ("WING SHAPE", "Find aspect ratio. A high ratio means long, narrow wings.",
                    $"Span² ÷ area\n{f.Span:G5} × {f.Span:G5} ÷ {f.Area:G5}", "Aspect ratio", "", f.AspectRatio, "Square the span before dividing.");
                case 3: return ("STALL SPEED", "At what speed can the wings just support the weight in level flight?",
                    $"Take the square root of\n(2 × {f.Weight:G6}) / ({f.Density:G5} × {f.Area:G5} × {f.ClMax:G4})",
                    "Stall speed (m/s)", "m/s", f.StallSpeed, "Divide first, then take the square root.");
                case 4: return ("LIFT MARGIN", $"Stall speed is {f.StallSpeed:G5} m/s. Add the game’s 10% margin before rounding.",
                    $"{f.StallSpeed:G5} × 1.10", "Airspeed (m/s)", "m/s", f.StallSpeed*1.1, "Add one tenth to the stall speed.");
                default: return ("INTO THE WIND", $"Aim for {speed} m/s airspeed. A {wind} m/s headwind helps. How fast must the wheels roll?",
                    "Ground speed = airspeed − headwind", "Ground speed (m/s)", "m/s", speed-wind, "Subtract the wind from your target.");
            }
        }
    }
}
