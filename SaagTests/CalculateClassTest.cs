using NUnit.Framework;
using OxyPlot;
using Saag;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaagTests
{
    internal class CalculateClassTest
    {
        private CalculateClass calculate;
        List<DataPoint> dataPoints;

        [SetUp]
        public void Setup()
        {
            calculate = new CalculateClass();
            dataPoints = new List<DataPoint>();
            dataPoints.Add(new DataPoint(0, 0.0));
            dataPoints.Add(new DataPoint(1, 0.25));
            dataPoints.Add(new DataPoint(2, 0.50));
            dataPoints.Add(new DataPoint(3, 0.25));
            dataPoints.Add(new DataPoint(4, 0.0));
            dataPoints.Add(new DataPoint(5, -0.25));
            dataPoints.Add(new DataPoint(6, -0.50));
            dataPoints.Add(new DataPoint(7, -0.25));
            dataPoints.Add(new DataPoint(8, 0.0));
        }

        [Test]
        public void AllCalculateTest()
        {
            List<double> listTest = calculate.AllCalculate(dataPoints);

            Assert.AreEqual(4, listTest.Count, "Метод должен вернуть 4 значения.");
        }

        [Test]
        public void MaxValueTest()
        {
            double max = 0.50;
            List<double> listTest = calculate.AllCalculate(dataPoints);

            Assert.AreEqual(max, listTest[0], "Максимальное значение должно равняться 0.50.");
        }

        [Test]
        public void MinValueTest()
        {
            double min = -0.50;
            List<double> listTest = calculate.AllCalculate(dataPoints);

            Assert.AreEqual(min, listTest[1], "Максимальное значение должно равняться -0.50.");
        }

        [Test]
        public void AverValueTest()
        {
            double aver = 0.0;
            List<double> listTest = calculate.AllCalculate(dataPoints);

            Assert.AreEqual(aver, listTest[2], "Максимальное значение должно равняться 0.0.");
        }
    }
}
