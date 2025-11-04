using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Tm
{// Клас для обліку часу
    public class TimeClock
    {
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public DateTime BreakStart { get; set; }
        public DateTime BreakEnd { get; set; }

    }

}
