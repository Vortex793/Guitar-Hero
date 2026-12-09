using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guitar_Hero
{
    public class SongManager
    {
        public List<Song> Songs = new List<Song>();

        public void LoadSongs()
        {
            string songsPath = Path.Combine(
                AppContext.BaseDirectory, "Content", "Songs");

            if (!Directory.Exists(songsPath))
            {
                Directory.CreateDirectory(songsPath);
                return;
            }

            string[] folders =
                Directory.GetDirectories(songsPath);

            foreach (string folder in folders)
            {
                string chartPath =
                    Path.Combine(folder, "notes.chart");

                string audioPath =
                    Path.Combine(folder, "song.ogg");

                if (!File.Exists(chartPath))
                    continue;

                Song song = new Song();

                song.Name = Path.GetFileName(folder);
                song.Artist = "Unknown";
                song.FolderPath = folder;
                song.ChartPath = chartPath;
                song.AudioPath = audioPath;

                string midiPath = Path.Combine(folder, "notes.mid");

                song.Notes = MidiLoader.LoadMidi(
    midiPath,
    Difficulty.Expert
);

                Songs.Add(song);
            }
        }
    }

}
