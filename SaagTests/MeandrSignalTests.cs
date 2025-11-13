using NUnit.Framework;
using Saag;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaagTests
{
    internal class MeandrSignalTests
    {

        [SetUp]
        public void Setup()
        {

        }

        [Test]
        public void GenerateTestMeandrSignal()
        {
            double amplitude = 1;
            double periodicity = 1;
            int numberOfPoints = 100;
            Signal sineSignal = new MeandrSignal(amplitude, periodicity, numberOfPoints);
            int numberOfPointsTest = 100;
            var masPoints = sineSignal.Generate();

            Assert.AreEqual(numberOfPointsTest, masPoints.Count, "Параметр 'количество точек' должно разняться количеству сгенерированных точек.");
            Assert.AreEqual(amplitude, masPoints[0].Y, "Первое значение должно быть равно амплитуде.");
            foreach (var value in masPoints)
            {
                if (value.X < 50)
                {
                    Assert.AreEqual(amplitude, value.Y, "Первая половина значений периода должна равняться амплитуде.");
                }
                else
                {
                    Assert.AreEqual(-amplitude, value.Y, "Вторая половина значений периода должна равняться -амплитуде.");
                }
            }
        }

        [Test]
        public void GenerateTestMeandrSignal11()
        {
            double amplitude = 0;
            double periodicity = 1;
            int numberOfPoints = 100;
            Signal sineSignal = new MeandrSignal(amplitude, periodicity, numberOfPoints);
            int numberOfPointsTest = 100;
            var masPoints = sineSignal.Generate();

            Assert.AreEqual(numberOfPointsTest, masPoints.Count, "Параметр 'количество точек' должно разняться количеству сгенерированных точек.");
            Assert.AreEqual(amplitude, masPoints[0].Y, "Первое значение должно быть равно амплитуде.");
            foreach (var value in masPoints)
            {
                Assert.AreEqual(0.0, value.Y, "При нулевой амплитуде все значения должны быть равны 0.");
            }
        }
    }
}
