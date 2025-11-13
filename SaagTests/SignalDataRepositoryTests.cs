using NUnit.Framework;
using OxyPlot;
using Saag;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace SaagTests
{
    [TestFixture]
    internal class SignalDataRepositoryTests
    {
        private SignalDataRepository repository;

        [SetUp]
        public void Setup()
        {
            //repository = new SignalDataRepository($"Data Source=:memory:");
            repository = new SignalDataRepository($"Data Source=dateSignal.db");
        }

        [Test]
        public void CreateTests()
        {
            // Arrange
            var testSignal = new DataSignals {
                TimeGeneration = System.DateTime.Now.ToString(),
                TypeSignal = "Синусоида",
                Amplitude = 1,
                Periodicity = 1,
                NumberOfPoints = 100,
                MasPointsJson = "X:0, Y:0"
            };

            // Act
            int countSaveSignal = repository.Create(testSignal);

            // Assert
            Assert.AreEqual(countSaveSignal, 1, "Строка сигнала была сохранена в таблицу.");
        }
    }
}
