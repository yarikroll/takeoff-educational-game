using System;
using System.Linq;
using NUnit.Framework;

namespace Takeoff
{
    public class LessonTests
    {
        [Test]
        public void EveryStripHasExactlyTheIntendedCapacity()
        {
            for (int stop = 0; stop < 3; stop++)
            for (int wind = 3; wind <= 8; wind++)
            for (int capacity = 1; capacity <= 6; capacity++)
            {
                var strip = new Airlift(stop == 1 ? -wind : wind, stop * 900, capacity);
                for (int load = 1; load <= 6; load++)
                {
                    var m = strip.Flight(load);
                    var result = m.Launch(Math.Ceiling(m.Goal));
                    Assert.That(result.Outcome, Is.EqualTo(load <= capacity ? Finish.Airborne : Finish.RunwayEnd),
                        $"stop {stop} wind {wind} capacity {capacity} load {load}");
                }
            }
        }

        [Test]
        public void QuestionsHaveOneKeyAndUniqueChoices()
        {
            Assert.That(LessonsBank.Questions.Select(q => q.Prompt).Distinct().Count(), Is.EqualTo(18));
            foreach (var q in LessonsBank.Questions)
            {
                Assert.That(q.Answer, Is.InRange(0,2));
                Assert.That(q.Options.Distinct().Count(), Is.EqualTo(3));
                Assert.That(q.Why, Is.Not.Empty);
            }
            var rng = new Random(42);
            int previous = -1;
            for (int i = 0; i < 100; i++)
            {
                var round = LessonsBank.Draw(rng, 5, previous);
                Assert.That(round.Distinct().Count(), Is.EqualTo(5));
                Assert.That(round[0], Is.Not.EqualTo(previous));
                previous = round[0];
            }
        }

        [Test]
        public void TrainerSolutionsMatchTheDisplayedInputs()
        {
            var f = FlightCheck.Calculate(FlightCheck.Trainer(), out _)!;
            double[] answers = {9810, 612.915625, 6.25, 25.83, 28.41, 24};
            for (int i = 0; i < answers.Length; i++)
            {
                var p = LessonsBank.Problem(f, i, 5);
                Assert.That(p.Answer, Is.EqualTo(answers[i]).Within(.02));
                Assert.IsTrue(FlightCheck.IsClose($"{p.Answer:G6} {p.Unit}", p.Answer, p.Unit));
                Assert.IsFalse(FlightCheck.IsClose("0", p.Answer, p.Unit));
            }
        }
    }
}
