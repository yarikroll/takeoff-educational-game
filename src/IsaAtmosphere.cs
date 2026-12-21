using System;

namespace Takeoff.Physics
{
    public readonly struct AtmosphereSample
    {
        public double AltitudeMeters { get; }
        public double TemperatureKelvin { get; }
        public double PressurePascals { get; }
        public double DensityKgPerM3 { get; }
        public double DensityRatioSigma { get; }
        public double SpeedOfSoundMps { get; }

        public AtmosphereSample(
            double altitudeMeters,
            double temperatureKelvin,
            double pressurePascals,
            double densityKgPerM3,
            double densityRatioSigma,
            double speedOfSoundMps)
        {
            AltitudeMeters = altitudeMeters;
            TemperatureKelvin = temperatureKelvin;
            PressurePascals = pressurePascals;
            DensityKgPerM3 = densityKgPerM3;
            DensityRatioSigma = densityRatioSigma;
            SpeedOfSoundMps = speedOfSoundMps;
        }
    }

    /// <summary>
    /// Calibrated International Standard Atmosphere (ISA) model:
    /// troposphere (h <= 11,000 m) + lower stratosphere (h > 11,000 m) with optional Delta-T ISA offset
    /// for hot-day / high-density-altitude takeoff scenarios.
    /// </summary>
    public static class IsaAtmosphere
    {
        public const double GravityMps2 = 9.80665;
        public const double SeaLevelTemperatureK = 288.15;
        public const double SeaLevelPressurePa = 101325.0;
        public const double SeaLevelDensityKgPerM3 = 1.2250;
        public const double LapseRateKPerM = 0.0065;
        public const double SpecificGasConstantAir = 287.058;
        public const double GammaAir = 1.4;
        public const double TropopauseAltitudeM = 11000.0;
        public const double TropopauseTemperatureK = 216.65;
        public const double TropopausePressurePa = 22632.06;

        private static readonly double PressureExponent = GravityMps2 / (SpecificGasConstantAir * LapseRateKPerM);

        public static AtmosphereSample Sample(double altitudeMeters, double deltaTemperatureIsaKelvin = 0.0)
        {
            double h = Math.Max(-500.0, altitudeMeters);
            double tIsa;
            double p;

            if (h <= TropopauseAltitudeM)
            {
                tIsa = SeaLevelTemperatureK - LapseRateKPerM * h;
                p = SeaLevelPressurePa * Math.Pow(tIsa / SeaLevelTemperatureK, PressureExponent);
            }
            else
            {
                tIsa = TropopauseTemperatureK;
                p = TropopausePressurePa * Math.Exp(-GravityMps2 * (h - TropopauseAltitudeM) / (SpecificGasConstantAir * TropopauseTemperatureK));
            }

            double tActual = Math.Max(150.0, tIsa + deltaTemperatureIsaKelvin);
            double rho = p / (SpecificGasConstantAir * tActual);
            double sigma = rho / SeaLevelDensityKgPerM3;
            double speedOfSound = Math.Sqrt(GammaAir * SpecificGasConstantAir * tActual);

            return new AtmosphereSample(h, tActual, p, rho, sigma, speedOfSound);
        }

        public static double TasToIas(double tasMps, double densityRatioSigma)
        {
            return tasMps * Math.Sqrt(Math.Max(0.0, densityRatioSigma));
        }

        public static double IasToTas(double iasMps, double densityRatioSigma)
        {
            double s = Math.Sqrt(Math.Max(1e-9, densityRatioSigma));
            return iasMps / s;
        }
    }
}
