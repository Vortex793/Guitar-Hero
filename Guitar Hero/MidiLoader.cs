using System.Collections.Generic;
using System.Linq;
using Melanchall.DryWetMidi.Core;
using Melanchall.DryWetMidi.Interaction;

namespace Guitar_Hero
{
    public enum Difficulty
    {
        Easy,
        Medium,
        Hard,
        Expert
    }

    public class MidiLoader
    {
        public static List<ChartNote> LoadMidi(
            string path,
            Difficulty difficulty)
        {
            List<ChartNote> notes = new List<ChartNote>();

            var midiFile = MidiFile.Read(path);
            var tempoMap = midiFile.GetTempoMap();

            int basePitch = difficulty switch
            {
                Difficulty.Easy => 60,
                Difficulty.Medium => 72,
                Difficulty.Hard => 84,
                Difficulty.Expert => 96,
                _ => 96
            };

            var guitarTrack = midiFile.GetTrackChunks()
                .FirstOrDefault(track =>
                    track.Events
                        .OfType<SequenceTrackNameEvent>()
                        .Any(e => e.Text == "PART GUITAR"));

            if (guitarTrack == null)
                return notes;

            foreach (var midiNote in guitarTrack.GetNotes())
            {
                int fret = (int)midiNote.NoteNumber - basePitch;

                if (fret < 0 || fret > 4)
                    continue;

                var startTime =
                    midiNote.TimeAs<MetricTimeSpan>(tempoMap);

                var noteLength =
                    midiNote.LengthAs<MetricTimeSpan>(tempoMap);

                notes.Add(new ChartNote(
                    fret,
                    startTime.TotalMilliseconds,
                    noteLength.TotalMilliseconds
                ));
            }

            return notes;
        }
    }
}