using System;

namespace Takeoff
{
    internal sealed class Airlift
    {
        internal readonly int Wind, Altitude, Length;
        internal const int MaxLoad = 6;
        internal Airlift(int wind, int altitude, int capacity)
        {
            Wind = wind;
            Altitude = altitude;
            // Place the runway end between two real roll distances. Every stop
            // has a winning load, even in thin air with a tailwind.
            Length = (int)Math.Round((Roll(capacity) + Roll(capacity + 1)) / 2);
        }

        private double Roll(int crates)
        {
            var m = Flight(crates, 5000);
            return m.Launch(Math.Ceiling(m.Goal)).Distance;
        }

        internal RunwayChallenge Flight(int crates, int? length = null)
        {
            var data = FlightCheck.Trainer();
            data[0] = (1000 + 60 * crates).ToString();
            data[4] = Altitude.ToString();
            return new RunwayChallenge(FlightCheck.Calculate(data, out _)!, length ?? Length,
                Wind, "AIRLIFT", "", 4);
        }
    }
}
