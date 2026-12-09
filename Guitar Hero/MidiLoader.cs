
using System;
using System.Collections.Generic;

using Melanchall.DryWetMidi.Core;
using Melanchall.DryWetMidi.Interaction;

namespace Guitar_Hero
{
    public class MidiLoader
    {
        public static List<ChartNote> LoadMidi(string path)
        {
            List<ChartNote> notes = new List<ChartNote>();

            // Read MIDI file
            var midiFile = MidiFile.Read(path);

            // Get tempo information
            var tempoMap = midiFile.GetTempoMap();

            // Read every MIDI note
            foreach (var midiNote in midiFile.GetNotes())
            {
                int pitch = Convert.ToInt32(
                    midiNote.NoteNumber);

                // Convert MIDI pitch into a fret
                int fret = pitch - 60;

                // Only accept our five test pitches
                if (fret < 0 || fret > 4)
                    continue;

                // Convert MIDI timing into milliseconds
                var startTime =
                    midiNote.TimeAs<MetricTimeSpan>(tempoMap);

                var noteLength =
                    midiNote.LengthAs<MetricTimeSpan>(tempoMap);

                // Create our game note
                ChartNote note = new ChartNote(
                    fret,
                    startTime.TotalMilliseconds,
                    noteLength.TotalMilliseconds
                );

                notes.Add(note);
            }

            return notes;
        }
    }
}