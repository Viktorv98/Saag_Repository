using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Saag
{
    public interface IRepositorySignal
    {
        int Create(DataSignals signal); // создание объекта
    }
}
