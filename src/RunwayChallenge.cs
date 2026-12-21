using System;
using System.Collections.Generic;

namespace Takeoff
{
    internal enum Finish { Airborne, TooEarly, RunwayEnd, NoPower, NoClimb, OutsideModel }

    // The player chooses a rotation airspeed. Integrate in short time steps and
    // record the roll for replay. Airspeed drives forces, ground speed drives distance.
    internal sealed class RunwayChallenge
    {
        internal readonly FlightCheck Plane;
        internal readonly double Length, Headwind;
        internal readonly string Title, Brief;
        internal readonly int Stage;
        internal double Limit => Plane.Speed * .30 / Plane.Mach;
        internal double Goal => 1.1 * Plane.StallSpeed;
        internal RunwayChallenge(FlightCheck plane, double length, double headwind, string title, string brief, int stage)
        {
            Plane = plane; Length = length; Headwind = headwind;
            Title = title; Brief = brief; Stage = stage;
        }

        internal static RunwayChallenge Mission(int stage, bool option, FlightCheck own)
        {
            if (stage == 3)
                return new RunwayChallenge(own, 550, 0, "YOUR PLANE", "Can your design leave a 550 m runway? Use Flight Check to find its stall speed.", stage);
            string[] input = FlightCheck.Trainer();
            if (stage == 1)
            {
                input[0] = "1220";
                if (option) { input[6] = "2"; input[7] = "0.045"; }
            }
            if (stage == 2) input[4] = "1800";
            var plane = FlightCheck.Calculate(input, out _)!;
            switch (stage)
            {
                case 0: return new RunwayChallenge(plane, 400, 0, "FIRST SOLO",
                    "Stall speed is 26 m/s. Pick a speed at least 10% higher. Wait too long and you'll run out of runway.", stage);
                case 1: return new RunwayChallenge(plane, 425, 0, "CARGO RUN",
                    "Cargo adds weight. Flaps give more lift but add drag. Can you take off in 425 m?", stage);
                default: return new RunwayChallenge(plane, 245, option ? 9 : -9, "MOUNTAIN PASS",
                    "Thin mountain air. Only 245 m of runway. Which wind helps the wings reach flying speed sooner?", stage);
            }
        }

        internal sealed class Attempt
        {
            internal Finish Outcome;
            internal double Distance, Airspeed;
            internal int Stars;
            internal readonly List<(float distance, float airspeed)> Frames = new List<(float, float)>();
        }

        internal Attempt Launch(double rotate)
        {
            var a = new Attempt();
            var f = Plane;
            double x = 0, speed = 0;
            double k = 1 / (Math.PI * f.AspectRatio * f.Efficiency);
            const double dt = .025;
            Attempt Stop(Finish result)
            {
                a.Distance = x;
                a.Airspeed = Math.Max(0, speed + Headwind);
                a.Frames.Add(((float)x, (float)a.Airspeed));
                a.Outcome = result;
                if (result == Finish.Airborne)
                    a.Stars = rotate <= Goal * 1.06 ? 3 : rotate <= Goal * 1.15 ? 2 : 1;
                return a;
            }
            if (Goal > Limit || rotate > Limit || f.Engines?.Known == false)
                return Stop(Finish.OutsideModel);
            for (int i = 0; i < 4800; i++)
            {
                double air = Math.Max(0, speed + Headwind);
                if (i % 4 == 0) a.Frames.Add(((float)x, (float)air));
                double qS = .5 * f.Density * air * air * f.Area;
                double thrust = f.ThrustAt(air);
                if (air + 1e-9 >= rotate)
                {
                    if (air < Goal || qS <= 0) return Stop(Finish.TooEarly);
                    double cl = f.Weight / qS;
                    double drag = qS * (f.Cd0 + k * cl * cl);
                    return Stop(thrust <= drag ? Finish.NoClimb : Finish.Airborne);
                }
                double rollCl = Math.Min(.4, f.ClMax * .5);
                double dragRoll = qS * (f.Cd0 + k * rollCl * rollCl);
                double rolling = .025 * Math.Max(0, f.Weight - qS * rollCl);
                double accel = (thrust - dragRoll - rolling) / f.Mass;
                if (accel <= .0001) return Stop(Finish.NoPower);
                double step = Math.Min(dt, (rotate - Headwind - speed) / accel);
                x += speed * step + .5 * accel * step * step;
                speed += accel * step;
                if (step < dt) speed = rotate - Headwind;
                if (x >= Length) { x = Length; return Stop(Finish.RunwayEnd); }
            }
            return Stop(Finish.NoPower);
        }

        internal string Advice(Attempt a)
        {
            switch (a.Outcome)
            {
                case Finish.Airborne:
                    return $"Airborne with {Length-a.Distance:F0} m left. " +
                        (a.Stars == 3 ? "You kept a lift margin and saved runway." : "Try rotating a little earlier for a higher rating.");
                case Finish.TooEarly:
                    return $"Too early. Allow 10% over stall speed. Try {Math.Ceiling(Goal)} m/s or more.";
                case Finish.RunwayEnd:
                    return $"You reached {Math.Floor(a.Airspeed)} m/s. " + (a.Airspeed > Goal ? "Choose a lower speed to lift off earlier."
                        : Stage == 1 ? "Try flaps. They reduce the speed you need." : Stage == 2 ? "Face the wind to build airspeed sooner." : "Try more wing area or a lighter plane.");
                case Finish.NoClimb: return "The engine can't overcome drag after liftoff. Reduce drag or increase power.";
                case Finish.NoPower: return "Not enough thrust to reach that speed. Check your engines or aim lower.";
                default: return "Use a low-speed plane with conventional engines for this challenge.";
            }
        }
    }
}
