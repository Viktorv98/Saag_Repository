using OxyPlot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Saag
{
    public class SineSignal: Signal
    {
        public SineSignal(double amplitude, double periodicity, int numberOfPoints)
            : base(amplitude, periodicity, numberOfPoints) { }

        public override List<DataPoint> Generate()
        {
            List<DataPoint> listValue = new List<DataPoint>();
            double stepPhase = (2.0 * Math.PI * Periodicity) / NumberOfPoints;

            for (int i = 0; i < NumberOfPoints; i++)
            {
                listValue.Add(new DataPoint(i, Amplitude * Math.Sin(i * stepPhase)));
            }
            return listValue;
        }
    }
}
