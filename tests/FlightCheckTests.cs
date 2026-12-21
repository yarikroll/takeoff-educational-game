using System;
using Takeoff;
using NUnit.Framework;

namespace Takeoff.Tests
{
    public class FlightCheckTests
    {
        private static FlightCheck Solve(int index = 0, string value = "1000")
        {
            var inputs = FlightCheck.Trainer();
            inputs[index] = value;
            var f = FlightCheck.Calculate(inputs, out var error);
            Assert.That(f, Is.Not.Null, error);
            return f!;
        }

        [Test]
        public void TrainerForcesAndStall()
        {
            var f = Solve();
            Assert.That(f.Weight, Is.EqualTo(9806.65).Within(.001));
            Assert.That(f.StallSpeed, Is.EqualTo(25.82888).Within(.0001));
            Assert.That(f.MaxLift, Is.EqualTo(23519.58).Within(.01));
            Assert.That(f.Drag, Is.EqualTo(860.858).Within(.001));
            Assert.That(f.CanBalance, Is.True);
        }

        [Test]
        public void RejectsStallInsufficientThrustAndHighMach()
        {
            Assert.That(Solve(3, "25.82").HasLift, Is.False);
            Assert.That(Solve(3, "25.83").HasLift, Is.True);
            Assert.That(Solve(5, "860").CanBalance, Is.False);
            Assert.That(Solve(5, "861").CanBalance, Is.True);
            Assert.That(Solve(5, "0").HasThrust, Is.False);
            Assert.That(Solve(3, "150").InRange, Is.False);
        }

        [Test]
        public void DesignTradeoffs()
        {
            var t = Solve();
            Assert.That(Solve(0,"1210").StallSpeed, Is.EqualTo(1.1*t.StallSpeed).Within(1e-8));
            Assert.That(Solve(1,"32").StallSpeed, Is.EqualTo(t.StallSpeed/Math.Sqrt(2)).Within(1e-8));
            Assert.That(Solve(2,"20").CdInduced, Is.EqualTo(t.CdInduced/4).Within(1e-8));
            Assert.That(Solve(4,"3000").StallSpeed, Is.GreaterThan(t.StallSpeed));
            Assert.That(Solve(3,"80").MaxLift, Is.EqualTo(4*t.MaxLift).Within(1e-8));
            Assert.That(Solve(8,"0,8").Drag, Is.EqualTo(t.Drag));
        }

        [TestCase(0, "NaN")]
        [TestCase(1, "0")]
        [TestCase(2, "-1")]
        [TestCase(3, "Infinity")]
        [TestCase(4, "20001")]
        [TestCase(5, "-100")]
        [TestCase(6, "")]
        [TestCase(7, "0")]
        [TestCase(8, "1.1")]
        public void InvalidField(int i, string input)
        {
            var inputs = FlightCheck.Trainer();
            inputs[i] = input;
            Assert.That(FlightCheck.Calculate(inputs, out string error), Is.Null);
            Assert.That(error, Does.Contain(FlightCheck.Labels[i]));
        }

        [Test]
        public void GradingAllowsUnitsAndRounding()
        {
            Assert.That(FlightCheck.IsClose("25,8 m/s", Solve().StallSpeed, "m/s"));
            Assert.That(FlightCheck.IsClose("9810 N", Solve().Weight, "N"));
            Assert.That(FlightCheck.IsClose("1000", Solve().Weight, "N"), Is.False);
            Assert.That(FlightCheck.IsClose("NaN", Solve().Weight, "N"), Is.False);
        }
    }
}
