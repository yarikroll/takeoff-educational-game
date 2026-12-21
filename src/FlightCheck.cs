using System;
using System.Globalization;
using Takeoff.Physics;

namespace Takeoff
{
    // The same model runs in the Unity plugin and the headless test suite.
    // Straight, unbanked, unaccelerated flight. Thrust acts along the flight path.
    internal sealed class FlightCheck
    {
        internal const double G = IsaAtmosphere.GravityMps2;
        internal readonly double Mass, Area, Span, Speed, Altitude, Thrust, ClMax, Cd0, Efficiency;
        internal readonly double Weight, Density, Q, ClRequired, MaxLift, StallSpeed, AspectRatio;
        internal readonly double CdInduced, Drag, Mach;
        internal bool HasLift => MaxLift >= Weight;
        internal bool HasThrust => Thrust >= Drag;
        internal bool InRange => Mach <= 0.3;
        internal bool CanBalance => InRange && HasLift && HasThrust && Engines?.Known != false;

        internal readonly Powerplant? Engines;
        internal double ThrustAt(double speed) => Engines?.Available(speed, Density) ?? Thrust;

        private FlightCheck(double[] v, Powerplant? engines)
        {
            Mass = v[0]; Area = v[1]; Span = v[2]; Speed = v[3]; Altitude = v[4];
            Engines = engines;
            ClMax = v[6]; Cd0 = v[7]; Efficiency = v[8];
            var air = IsaAtmosphere.Sample(Altitude);
            Density = air.DensityKgPerM3;
            Thrust = engines?.Available(Speed, Density) ?? v[5];
            Mach = Speed / air.SpeedOfSoundMps;
            Weight = Mass * G;
            Q = 0.5 * Density * Speed * Speed;
            ClRequired = Weight / (Q * Area);
            MaxLift = Q * Area * ClMax;
            StallSpeed = Math.Sqrt(2 * Weight / (Density * Area * ClMax));
            AspectRatio = Span * Span / Area;
            // NASA Glenn's finite-wing polar. Above CLmax this is only an
            // extrapolation so the UI suppresses the drag/thrust verdict.
            CdInduced = ClRequired * ClRequired / (Math.PI * AspectRatio * Efficiency);
            Drag = Q * Area * (Cd0 + CdInduced);
        }

        internal static readonly string[] Labels = {
            "Mass (kg)", "Wing area (m²)", "Span (m)", "Airspeed (m/s)", "Altitude (m)",
            "Thrust (N)", "Max lift CLmax", "Base drag CD0", "Efficiency e"
        };

        internal static string[] Trainer() => new[] { "1000", "16", "10", "40", "0", "1800", "1.5", "0.03", "0.8" };
        private static readonly double[] Min = { 0.01, 0.001, 0.01, 0.01, -500, 0, 0.01, 0.0001, 0.01 };
        private static readonly double[] Max = { 1e9, 1e6, 1e4, 5000, 20000, 1e10, 10, 5, 1 };

        private static bool Number(string s, out double value) =>
            double.TryParse(s.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
            && !double.IsNaN(value) && !double.IsInfinity(value);

        internal static FlightCheck? Calculate(string[] inputs, out string error, Powerplant? engines = null)
        {
            var values = new double[Labels.Length];
            for (int i = 0; i < values.Length; i++)
            {
                if (!Number(inputs[i], out values[i]) || values[i] < Min[i] || values[i] > Max[i])
                {
                    error = $"Enter {Labels[i]} between {Min[i]} and {Max[i]}. Omit thousands separators.";
                    return null;
                }
            }
            error = "";
            return new FlightCheck(values, engines);
        }

        internal static bool IsClose(string answer, double expected, string unit)
        {
            string s = answer.Trim();
            if (s.EndsWith(unit, StringComparison.OrdinalIgnoreCase))
                s = s.Substring(0, s.Length - unit.Length);
            return Number(s, out double x) && x > 0 &&
                Math.Abs(x - expected) <= Math.Max(0.02 * expected, Math.Min(0.05, 0.1 * expected));
        }
    }
}
