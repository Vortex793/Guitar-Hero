using System.Diagnostics;
using System.Linq;
using Melanchall.DryWetMidi.Core;
using Melanchall.DryWetMidi.Interaction;

namespace Guitar_Hero
{
    public class MidiInspector
    {
        public static void Inspect(string path)
        {
            var midiFile = MidiFile.Read(path);

            int trackNumber = 0;

            foreach (var track in midiFile.GetTrackChunks())
            {
                var nameEvent = track.Events
                    .OfType<SequenceTrackNameEvent>()
                    .FirstOrDefault();

                string trackName = nameEvent?.Text ?? "Unnamed track";

                var notes = track.GetNotes().ToList();

                Debug.WriteLine("--------------------------------");
                Debug.WriteLine($"TRACK {trackNumber}");
                Debug.WriteLine($"Name: {trackName}");
                Debug.WriteLine($"Number of notes: {notes.Count}");

                if (notes.Count > 0)
                {
                    Debug.WriteLine(
                        $"Lowest pitch: {notes.Min(n => (int)n.NoteNumber)}");

                    Debug.WriteLine(
                        $"Highest pitch: {notes.Max(n => (int)n.NoteNumber)}");
                }

                trackNumber++;
            }
        }
    }
}