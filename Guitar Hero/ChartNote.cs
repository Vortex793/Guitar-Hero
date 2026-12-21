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
        public double TimeMs;
        public double SustainMs;

        public bool IsHit;
        public bool IsMissed { get; set; }

        public ChartNote(int fret, double timeMs, double sustainMs)
        {
            Fret = fret;
            TimeMs = timeMs;
            SustainMs = sustainMs;
            IsHit = false;
        }
    }
}
