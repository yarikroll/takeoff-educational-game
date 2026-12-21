using System;
using Takeoff;
using NUnit.Framework;

namespace Takeoff.Tests
{
    public class TakeoffTests
    {
        private static FlightCheck Model(Powerplant? engines = null) =>
            FlightCheck.Calculate(FlightCheck.Trainer(), out _, engines)!;

        [Test]
        public void TwinPropsAddAtEverySpeed()
        {
            var plant = new Powerplant();
            plant.AddPropeller(500, 1.778);
            double single = plant.Available(40, 1.225);
            plant.AddPropeller(500, 1.778);
            Assert.That(plant.Count, Is.EqualTo(2));
            Assert.That(plant.Available(40, 1.225), Is.EqualTo(2*single).Within(.001));
            Assert.That(plant.Available(0, 1.225), Is.GreaterThan(2*single));
            Assert.That(plant.Available(80, 1.225), Is.LessThan(2*single));
            Assert.That(plant.Available(40, .85), Is.LessThan(2*single));
            Assert.That(single * 40, Is.LessThan(500 * 745.7));
        }

        [Test]
        public void StaticThrustMatchesDiskPower()
        {
            var engines = new Powerplant();
            engines.AddPropeller(120, 2);
            double expected = Math.Pow(2*1.225*Math.PI*Math.Pow(120*745.7*.8,2), 1.0/3);
            Assert.That(engines.Available(0,1.225), Is.EqualTo(expected).Within(.01));
        }

        [Test]
        public void MixedEnginesAndNoFreeThrust()
        {
            var engines = new Powerplant();
            Assert.That(Model(engines).Thrust, Is.Zero);
            engines.AddRated(15000);
            engines.AddPropeller(300, 2);
            Assert.That(Model(engines).Thrust, Is.GreaterThan(15000));
            engines.AddPropeller(100, double.NaN);
            Assert.That(engines.Known, Is.False);
            Assert.That(RunwayChallenge.Mission(3,false,Model(engines)).Launch(40).Outcome, Is.EqualTo(Finish.OutsideModel));
        }

        [TestCase(0,false,26,"TooEarly")]
        [TestCase(0,false,29,"Airborne")]
        [TestCase(0,false,42,"RunwayEnd")]
        [TestCase(1,false,32,"RunwayEnd")]
        [TestCase(1,true,28,"Airborne")]
        [TestCase(2,false,33,"RunwayEnd")]
        [TestCase(2,true,33,"Airborne")]
        public void Missions(int stage, bool choice, int speed, string outcome)
        {
            var m = RunwayChallenge.Mission(stage, choice, Model());
            var a = m.Launch(speed);
            Assert.That(a.Outcome.ToString(), Is.EqualTo(outcome));
            Assert.That(a.Distance, Is.LessThanOrEqualTo(m.Length));
            Assert.That(a.Frames.Count, Is.GreaterThan(1));
            Assert.That(m.Launch(speed).Distance, Is.EqualTo(a.Distance));
        }

        [Test]
        public void EveryMissionHasPerfectSolution()
        {
            for (int i=0; i<3; ++i)
            {
                var m = RunwayChallenge.Mission(i, true, Model());
                Assert.That(m.Launch(Math.Ceiling(m.Goal)).Stars, Is.EqualTo(3));
            }
        }

        [Test]
        public void DesignTrialUsesInstalledEngines()
        {
            var e = new Powerplant();
            Assert.That(RunwayChallenge.Mission(3,false,Model(e)).Launch(30).Outcome, Is.EqualTo(Finish.NoPower));
            e.AddPropeller(500,1.778);
            Assert.That(RunwayChallenge.Mission(3,false,Model(e)).Launch(30).Outcome, Is.EqualTo(Finish.Airborne));
        }
    }
}
