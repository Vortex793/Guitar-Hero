using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guitar_Hero
{
    public class ChartNote
    {

        public int Fret;
        public int Tick;
        public int Sustain;

        public ChartNote(int fret, int tick, int sustain)
        {
            Fret = fret;
            Tick = tick;
            Sustain = sustain;
        }

    }
}
