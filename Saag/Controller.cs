using LiveChartsCore.Defaults;
using OxyPlot;
using OxyPlot.Series;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace Saag
{
    public class Controller
    {
        public PlotModel PlotModel { get; private set; }
        private IRepositorySignal repository;
        private CalculateClass calculate;
        private TextBox maxValue, minValue, averValue, countValue;
        public Controller(TextBox maxValue, TextBox minValue, TextBox averValue, TextBox countValue)
        {
            this.maxValue = maxValue;
            this.minValue = minValue;
            this.averValue = averValue;
            this.countValue = countValue;
            InitializePlotModel();    
            repository = new SignalDataRepository($"Data Source=dateSignals.db");
            calculate = new CalculateClass();
        }

        private void InitializePlotModel()
        {
            PlotModel = new PlotModel { Title = "Сгенерированный сигнал" };
            PlotModel.Series.Add(new LineSeries { Title = "Сигнал" });
        }

        public void GenerateSignal(double amplitude, double periodicity, int numberOfPoints, string typeSignal)
        {
            Signal generator;
            if (typeSignal == "Синусоида")
            {
                generator = new SineSignal(amplitude, periodicity, numberOfPoints);
            }
            else if (typeSignal == "Меандр")
            {
                generator = new MeandrSignal(amplitude, periodicity, numberOfPoints);
            }
            else
            {
                MessageBox.Show("Не выбран тип сигнала!");
                return;
            }
            List<DataPoint> generatedPoints = generator.Generate();
            string pointsJson = JsonSerializer.Serialize(generatedPoints);
            List<double> resCalculate = calculate.AllCalculate(generatedPoints);

            DataSignals signal = new DataSignals
            {
                TimeGeneration = System.DateTime.Now.ToString(),
                TypeSignal = typeSignal,
                Amplitude = amplitude,
                Periodicity = periodicity,
                NumberOfPoints = numberOfPoints,
                MasPointsJson = pointsJson
            };
            repository.Create(signal);

            var lineSeries = PlotModel.Series.First() as LineSeries;
            if (lineSeries != null)
            {
                lineSeries.Points.Clear();
                lineSeries.Points.AddRange(generatedPoints);
                lineSeries.Title = typeSignal;
            }

            PlotModel.InvalidatePlot(true);
            maxValue.Text = resCalculate[0].ToString("F5");
            minValue.Text = resCalculate[1].ToString("F5");
            averValue.Text = resCalculate[2].ToString("F5");
            countValue.Text = resCalculate[3].ToString();
        }
    }
}