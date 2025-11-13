using OxyPlot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Saag
{
    public class MeandrSignal : Signal
    {
        public MeandrSignal(double amplitude, double periodicity, int numberOfPoints)
            : base(amplitude, periodicity, numberOfPoints) { }

        public override List<DataPoint> Generate()
        {
            List<DataPoint> listValue = new List<DataPoint>();
            double stepPhase = (2.0 * Math.PI * Periodicity) / NumberOfPoints;
            for (int i = 0; i < NumberOfPoints; i++)
            {
                double currentPhase = i * stepPhase;
                double normalizedPhase = currentPhase % (2.0 * Math.PI);

                double y;
                if (normalizedPhase < Math.PI)
                {
                    y = Amplitude;
                }
                else
                {
                    y = -Amplitude;
                }
                listValue.Add(new DataPoint(i, y));
            }
            return listValue;
        }
    }
}
