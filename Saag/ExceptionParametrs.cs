using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Saag
{
    internal class ExceptionParametrs: Exception
    {
        public string Value { get; }

        public ExceptionParametrs(string message, double val, string nameParam)
            : base(message)
        {
            Value = nameParam + val.ToString();
        }
        public ExceptionParametrs(string message, int val, string nameParam)
        : base(message)
        {
            Value = nameParam + val.ToString();
        }
    }
}
