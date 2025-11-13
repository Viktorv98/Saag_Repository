using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using LiveCharts;

namespace Saag
{
    public partial class MainWindow : Window
    {
        private Controller controller;
        public MainWindow()
        {
            InitializeComponent();
            controller = new Controller(MaxValue, MinValue, AverValue, CountValue);
            ChartControl.Model = controller.PlotModel;
        }

        private void Button_Click_Generate(object sender, RoutedEventArgs e)
        {
            if (CheckParams(TextA.Text, TextP.Text, TextN.Text))
                GenerateSignal();
        }

        public Boolean CheckParams (string _amplitude, string _periodicity,string _numberOfPoints)
        {
            double amplitude = 0, periodicity = 0;
            int numberOfPoints = 0;
            try
            {
                amplitude = double.Parse(_amplitude);
                if (amplitude < 0)
                {
                    throw new ExceptionParametrs("Амплитуда не может быть отрицательной", amplitude, "Амплитуда:");
                }
                periodicity = double.Parse(_periodicity);
                if (periodicity <= 0)
                {
                    throw new ExceptionParametrs("Частота не может быть отрицательной или равной нулю!", periodicity, "Частота:");
                }
                numberOfPoints = int.Parse(_numberOfPoints);
                if (numberOfPoints < 100 || numberOfPoints > 10000)
                {
                    throw new ExceptionParametrs("Количество точек должно быть в диапазоне от 100 до 10000!", numberOfPoints, "Количество точек:");
                }
            }
            catch (ExceptionParametrs ex)
            {
                MessageBox.Show(ex.Value.ToString(), ex.Message);
                return false;
            }
            catch (FormatException)
            {
                MessageBox.Show("Проверьте введённые данные на корректность!\nНеобходимо заполнить все поля!\nВо входных данных не допускаются пробелы, нечисловые значения и точка!");
                return false;
            }
            return true;
        }
        private void GenerateSignal()
        {   
            string signalType = (TypeSignalBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            try
            {
                controller.GenerateSignal(double.Parse(TextA.Text), double.Parse(TextP.Text), int.Parse(TextN.Text), signalType);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка при генерации: {ex.Message}");
            }
        }
    }
}