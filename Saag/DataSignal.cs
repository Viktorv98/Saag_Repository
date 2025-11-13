using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Saag
{
    public class DataSignals
    {
        public int Id { get; set; }
        public string TimeGeneration { get; set; }
        public string TypeSignal { get; set; }
        public double Amplitude { get; set; }
        public double Periodicity { get; set; }
        public int NumberOfPoints { get; set; }
        public string MasPointsJson { get; set; }
    }
}
