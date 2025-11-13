using OxyPlot;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Saag
{
    abstract public class Signal
    {
        public Signal(double Amplitude, double Periodicity, int NumberOfPoints)
        {
            this.Amplitude = Amplitude;
            this.Periodicity = Periodicity;
            this.NumberOfPoints = NumberOfPoints;
        }

        public double Amplitude { get; set; }
        public double Periodicity { get; set; }
        public int NumberOfPoints { get; set; }

        public abstract List<DataPoint> Generate();

    }
}
