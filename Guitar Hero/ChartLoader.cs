using System;
using System.IO;
using System.Collections.Generic;

namespace Guitar_Hero
{
    public class ChartLoader
    {
        public static List<ChartNote> LoadChart(string path)
        {
            // Create the list here
            List<ChartNote> notes = new List<ChartNote>();

            string[] lines = File.ReadAllLines(path);

            bool expertSection = false;

            foreach (string line in lines)
            {
                string text = line.Trim();

                if (text == "[ExpertSingle]")
                {
                    expertSection = true;
                    continue;
                }

                if (text.StartsWith("[") && text.EndsWith("]"))
                {
                    expertSection = false;
                }

                if (!expertSection)
                    continue;

                if (!text.Contains("= N"))
                    continue;

                string[] parts = text.Split(
                    new char[] { '=', ' ' },
                    StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length < 4)
                    continue;

                int tick = int.Parse(parts[0]);
                int fret = int.Parse(parts[2]);
                int sustain = int.Parse(parts[3]);

                notes.Add(new ChartNote(fret, tick, sustain));
            }

            // Return the list after the loop
            return notes;
        }
    }
}