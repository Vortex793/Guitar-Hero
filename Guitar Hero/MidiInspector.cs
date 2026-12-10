using System.Diagnostics;
using System.Linq;
using Melanchall.DryWetMidi.Core;
using Melanchall.DryWetMidi.Interaction;

namespace Guitar_Hero
{
    public class MidiInspector
    {
        public static void InspectGuitarDifficulties(string path)
        {
            var midiFile = MidiFile.Read(path);

            var guitarTrack = midiFile.GetTrackChunks()
                .FirstOrDefault(track =>
                    track.Events
                        .OfType<SequenceTrackNameEvent>()
                        .Any(e => e.Text == "PART GUITAR"));

            if (guitarTrack == null)
            {
                Debug.WriteLine("PART GUITAR not found!");
                return;
            }

            var notes = guitarTrack.GetNotes().ToList();

            Debug.WriteLine("===== GUITAR PITCH COUNTS =====");

            foreach (var group in notes
                .GroupBy(n => (int)n.NoteNumber)
                .OrderBy(g => g.Key))
            {
                Debug.WriteLine($"Pitch {group.Key}: {group.Count()} notes");
            }

            Debug.WriteLine("===== DIFFICULTY COUNTS =====");

            int[] difficultyPitches = { 60, 72, 84, 96 };

            string[] difficulties =
            {
        "Easy", "Medium", "Hard", "Expert"
    };

            for (int i = 0; i < difficultyPitches.Length; i++)
            {
                int start = difficultyPitches[i];

                int count = notes.Count(n =>
                    (int)n.NoteNumber >= start &&
                    (int)n.NoteNumber <= start + 4);

                Debug.WriteLine(
                    $"{difficulties[i]}: {count} notes");
            }
        }
    }
}