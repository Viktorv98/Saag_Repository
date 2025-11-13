using NUnit.Framework;
using NUnit.Framework.Constraints;
using Saag;

namespace SaagTests
{
    public class SineSignalTests
    {
        private const double inaccuracy = 1e-3;

        [SetUp]
        public void Setup()
        {

        }

        [Test]
        public void GenerateTestSineSignal()
        {
            double amplitude = 1;
            double periodicity = 1;
            int numberOfPoints = 10000;
            Signal sineSignal = new SineSignal(amplitude, periodicity, numberOfPoints);
            int numberOfPointsTest = 10000;
            var masPoints = sineSignal.Generate();

            Assert.AreEqual(numberOfPointsTest, masPoints.Count, "Параметр 'количество точек' должно разняться количеству сгенерированных точек.");
            Assert.AreEqual(0.0, masPoints[0].Y, inaccuracy, "Первое значение должно быть равно 0.");
            Assert.AreEqual(amplitude, masPoints[2499].Y, inaccuracy, "2500 значение должно быть равно амплитуде.");
            Assert.AreEqual(0.0, masPoints[4999].Y, inaccuracy, "5000 значение должно быть равно 0.");
            Assert.AreEqual(-amplitude, masPoints[7499].Y, inaccuracy, "7500 значение должно быть равно -амплитуде.");

        }

        [Test]
        public void GenerateTestSineSignalWithAmplitude0()
        {
            double amplitude = 0;
            double periodicity = 1;
            int numberOfPoints = 100;
            Signal sineSignal = new SineSignal(amplitude, periodicity, numberOfPoints);
            int numberOfPointsTest = 100;
            var masPoints = sineSignal.Generate();

            Assert.AreEqual(numberOfPointsTest, masPoints.Count, "Параметр 'количество точек' должно разняться количеству сгенерированных точек.");
            Assert.AreEqual(0.0, masPoints[0].Y, inaccuracy, "Первое значение должно быть равно 0.");
            foreach (var value in masPoints)
            {
                Assert.AreEqual(0.0, value.Y, inaccuracy, "При нулевой амплитуде все значения должны быть равны 0.");
            }
        }
    }
}