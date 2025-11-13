using OxyPlot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Saag
{
    public class CalculateClass
    {
        public List<double> AllCalculate(List<DataPoint> dataPoints)
        {
            List<double> masRes = new List<double>();
            List<double> masPoints = new List<double>();
            for (int i = 0; i < dataPoints.Count; i++)
            {
                masPoints.Add(dataPoints[i].Y);
            }
            masRes.Add(MaxValue(masPoints));
            masRes.Add(MinValue(masPoints));
            masRes.Add(AverageValue(masPoints));
            masRes.Add(CountIntersections(masPoints));
            return masRes;
        }

        private double MaxValue(List<double> masPoints)
        {
            return masPoints.Max();
        }

        private double MinValue(List<double> masPoints)
        {
            return masPoints.Min();
        }

        private double AverageValue(List<double> masPoints)
        {
            return masPoints.Average();
        }

        private double CountIntersections(List<double> masPoints)
        {
            int count = 0;

            int? previeSign = null;

            foreach (double point in masPoints)
            {
                int sign = Math.Sign(point);
                if (sign != 0)
                {
                    previeSign = sign;
                    break;
                }
            }

            if (!previeSign.HasValue)
            {
                return 0;
            }

            for (int i = 0; i < masPoints.Count; i++)
            {
                int currentSign = Math.Sign(masPoints[i]);

                if (currentSign == 0)
                {
                }
                else if (currentSign != previeSign.Value)
                {
                    count++;
                    previeSign = currentSign;
                }
            }
            return (double)count;
        }

    }
}
