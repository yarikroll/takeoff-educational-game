using System;
using System.Collections.Generic;

namespace Takeoff
{
    // Full-throttle estimate at the requested airspeed. No aircraft state is mutated.
    internal sealed class Powerplant
    {
        private readonly List<(double watts, double area, double axial)> _disks = new List<(double, double, double)>();
        private double _rated;
        public int Count { get; private set; }
        public int Unsupported { get; private set; }
        public int Propellers => _disks.Count;
        public bool Known => Unsupported == 0;
        public string Label => !Known ? "Limited engine data" : Count == 0 ? "No engines" :
            $"{Count} engine{(Count == 1 ? "" : "s")}  •  Full power estimate";

        public void Skip() => Unsupported++;

        public void AddRated(double newtons)
        {
            if (!(newtons >= 0 && newtons < 1e10)) { Skip(); return; }
            _rated += newtons;
            Count++;
        }

        public void AddPropeller(double horsepower, double diameterMetres, double axial = 1)
        {
            if (!(horsepower > 0 && horsepower < 1e7 && diameterMetres > 0 && diameterMetres < 100 &&
                axial >= -1 && axial <= 1)) { Skip(); return; }
            _disks.Add((horsepower * 745.7, Math.PI * diameterMetres * diameterMetres / 4, axial));
            Count++;
        }

        public double Available(double speed, double density)
        {
            if (!(density > 0) || speed < 0) return 0;
            double lapse = Math.Min(1, density / 1.225);
            double thrust = _rated * lapse;
            foreach (var prop in _disks)
            {
                // Momentum theory, P = 2 rho A vi (V+vi)^2. Solve for induced
                // velocity vi. This remains finite at rest, unlike thrust = P/V.
                double power = prop.watts * .8 * lapse;
                double flow = 2 * density * prop.area;
                double v = speed * Math.Abs(prop.axial);
                double lo = 0, hi = Math.Pow(power / flow, 1.0/3.0);
                for (int i = 0; i < 32; ++i)
                {
                    double vi = .5 * (hi + lo);
                    if (flow * vi * (v + vi) * (v + vi) < power) lo = vi;
                    else hi = vi;
                }
                thrust += prop.axial * power / (v + hi);
            }
            return Math.Max(0, thrust);
        }
    }
}
