using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.State;
using KeyValue.Runtime;
using Model;

namespace PassengerClasses
{
    // The section book of a mixed car, saved with the car (0.4.0). The car's own key-value object is what the game saves per car and sends to a joined player, so a note in it
    // rides in the save and over the network with no save format of ours: one string under the key below, the text of Sections.Encode. Same way as Conductor's
    // and Realistic Steam and Fuel Use's per-car keys. Host only: the host boards and fares, so only the host reads and writes it; a client's copy is the game's to carry and nothing
    // here looks at it. Written when the book changed, once at the end of the car's step (ServeFinalizer), never per boarding or per frame; an equal text sends nothing (the game's
    // Set returns at an equal value). Read at the car's first look after a world load, then cut to the car's own marker (Sections.Staying). Without the mod the key is
    // an unknown key the game keeps and ignores; an older 0.4.0 build ignores it the same way. Names game types, so Boarding reaches it inside its trys, NoInlining.
    internal static class SectionsSave
    {
        internal const string Key = "_ashenmare.passenger-classes.sections";
        // the text last read or written for each car this world: an equal text is not written again
        private static readonly Dictionary<string, string> Written = new Dictionary<string, string>(StringComparer.Ordinal);
        internal static int Writes;     // how many times a car's key was written (the checks count them)

        internal static void ResetWorld() { Written.Clear(); }

        // Car.KeyValueObject is a public field; indexing it by a string key reads a Value (Null when absent) and assigns one; a String Value reads back through Type and StringValue; the game saves the car's whole dictionary (Car.Descriptor) and loads it back into the car before it is looked at [load]
        // The car's first look since the world loaded: its note becomes its book. `kind` 1 Coach-Parlor, 2 Sleeper-Parlor.
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void Look(Car car, int kind)
        {
            if (car == null || !StateManager.IsHost || Sections.WasLooked(car.id)) return;
            string note = null;
            Value v = car.KeyValueObject[Key];
            if (v.Type == KeyValue.Runtime.ValueType.String) note = v.StringValue;
            Written[car.id] = note;
            bool loaded = Sections.Load(car.id, note, kind);
            if (DebugLog.On) LogRead(car, kind, note, loaded);
        }

        // The debug log's lines for the saved note. sections-read: the car's first look after a load, the note's length (-1: none), whether it became the book and the riders
        // it holds by class (a note that was refused, or none, leaves the riders aboard at the car's lower class). sections-cut: the loaded book cut to the car's own marker, the
        // book's riders before and after. sections-saved: the key written at the end of a step, the lengths before and after (-1: no note; the key is removed when the last
        // rider is off) and the riders by class. The text is the note itself (stop ids and counts, nothing else) with its dots written as hyphens: a run is four dotted
        // numbers, which the log's privacy scrub takes for an address and masks (and with slashes it takes the text for a path).
        private static string Shown(string note) => note.Replace('.', '-');
        private static readonly int[] CountScratch = new int[3];
        private static void LogRead(Car car, int kind, string note, bool loaded)
        {
            Sections.Count(car.id, CountScratch);
            DebugLog.Event(Main.Id, "sections-read", "car", car.id, "mixed", kind == 2 ? "sleeper-parlor" : "coach-parlor", "note", note == null ? -1 : note.Length, "loaded", loaded,
                "runs", Sections.Runs(car.id), "coach", CountScratch[0], "parlor", CountScratch[1], "sleeper", CountScratch[2], "text", loaded ? Shown(note) : "-");
        }

        // Called right after a whole-marker read (Sections.Staying) by Boarding, behind the debug switch.
        internal static void LogCut()
        {
            if (!Sections.TakeCut(out string id, out int before, out int after)) return;
            Sections.Count(id, CountScratch);
            DebugLog.Event(Main.Id, "sections-cut", "car", id, "ridersBefore", before, "ridersAfter", after, "coach", CountScratch[0], "parlor", CountScratch[1], "sleeper", CountScratch[2]);
        }

        private static void LogSaved(Car car, string had, string text)
        {
            Sections.Count(car.id, CountScratch);
            DebugLog.Event(Main.Id, "sections-saved", "car", car.id, "was", had == null ? -1 : had.Length, "note", text == null ? -1 : text.Length, "runs", Sections.Runs(car.id),
                "coach", CountScratch[0], "parlor", CountScratch[1], "sleeper", CountScratch[2], "text", text == null ? "-" : Shown(text));
        }

        // The car's step is over: its book written to the key when it changed.
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void Flush(Car car)
        {
            if (car == null || !StateManager.IsHost || !Sections.TakeDirty(car.id)) return;
            string text = Sections.Encode(car.id);
            Written.TryGetValue(car.id, out string had);
            if (text == had) return;
            if (text == null && had == null) return;
            car.KeyValueObject[Key] = text == null ? Value.Null() : Value.String(text);
            Written[car.id] = text; Writes++;
            if (DebugLog.On) LogSaved(car, had, text);
        }
    }
}
