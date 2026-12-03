using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guitar_Hero
{
    public class Song
    {
        public string Name;
        public string Artist;

        public string FolderPath;
        public string ChartPath;
        public string AudioPath;

        public List<ChartNote> Notes = new List<ChartNote>();
    }
}
