using System;
using System.Collections.Generic;

namespace PassengerClasses
{
    // Who sits in which section of a mixed car (0.4.0, Coach-Parlor and Sleeper-Parlor). The game keeps a car's riders by origin and destination only, with no class, so
    // for the one car that holds two classes this mod keeps a small book of its own: every boarding is written down with the class it was boarded as (the mixed car boards one
    // class at a time, Boarding.cs), and the book is read where a rider's class matters: the seats each section still has, and the fare a rider pays when they get off.
    // It is the same shape as Ride.cs and reconciled the same way, against the car's own passenger marker per (origin, destination) pair: riders who left by a transfer were
    // never paid for, so when the book holds more of a pair than the marker the oldest runs are dropped. The book is saved with the car (0.4.0: a note in the car's own
    // key-value object, SectionsSave.cs; Encode and Load here are its text) and read back at the car's first look after a world load, then cut to the marker, which is the truth for
    // the counts. A rider the book does not cover (no note, an unreadable one, or more riders aboard than the book holds) is "unknown", worked as the car's UnknownClass, which is
    // never the dearer class (a Coach-Parlor's coach, a Sleeper-Parlor's parlor), so a load never overcharges. Game-free (tests/LogicCheck.cs runs it).
    internal static class Sections
    {
        private struct Run { internal string Origin, Dest; internal int Count, Cls; }
        private const int MaxRuns = 64;        // a boarding is 1 or 2 riders; runs of one pair and class are merged, and more than this drops the oldest (those riders become unknown)

        private static readonly Dictionary<string, List<Run>> Cars = new Dictionary<string, List<Run>>(StringComparer.Ordinal);

        // A pair of the car's marker, handed in by Boarding (the game's own groups, copied so this file names no game type).
        internal struct Pair { internal string Origin, Dest; internal int Count; }

        // The save: cars looked at since the world loaded (their note, if any, is read), the loaded books not yet cut to a marker, and the cars whose book changed since it was written.
        private static readonly HashSet<string> Looked = new HashSet<string>(StringComparer.Ordinal);
        private static readonly HashSet<string> Fresh = new HashSet<string>(StringComparer.Ordinal);
        private static readonly HashSet<string> Dirty = new HashSet<string>(StringComparer.Ordinal);
        private const string NoteVersion = "1";

        internal static void Reset() { Cars.Clear(); Looked.Clear(); Fresh.Clear(); Dirty.Clear(); }
        internal static int CarsKept => Cars.Count;
        internal static int Runs(string carId) => Cars.TryGetValue(carId, out List<Run> l) ? l.Count : 0;

        // The book's riders of one car by class (into[0] coach, [1] parlor, [2] sleeper), for the debug log's lines about the saved note.
        internal static void Count(string carId, int[] into)
        {
            into[0] = 0; into[1] = 0; into[2] = 0;
            if (carId == null || !Cars.TryGetValue(carId, out List<Run> list)) return;
            for (int i = 0; i < list.Count; i++) if (list[i].Cls >= 0 && list[i].Cls <= 2) into[list[i].Cls] += list[i].Count;
        }

        // The cut a whole-marker read just made of a loaded book (CutToMarker), for the debug log: the car and the book's riders before and after. Each whole-marker read
        // starts with none, so a reader that asks right after its own read sees only that read's cut.
        private static string _cutCar; private static int _cutBefore, _cutAfter;
        internal static bool TakeCut(out string carId, out int before, out int after) { carId = _cutCar; before = _cutBefore; after = _cutAfter; _cutCar = null; return carId != null; }

        // The class a mixed car's unknown riders (no entry in the book) are worked as: the lower fare of its two sections. kind 1 Coach-Parlor, 2 Sleeper-Parlor.
        internal static int UnknownClass(int kind) => kind == 2 ? 1 : 0;

        // `n` riders from `origin` to `dest` boarded car `carId` as class `cls` (0 coach, 1 parlor, 2 sleeper).
        internal static void Board(string carId, string origin, string dest, int n, int cls)
        {
            if (carId == null || origin == null || dest == null || n <= 0) return;
            if (!Cars.TryGetValue(carId, out List<Run> list)) Cars[carId] = list = new List<Run>();
            Dirty.Add(carId); Fresh.Remove(carId);
            for (int i = list.Count - 1; i >= 0; i--)
            {
                Run r = list[i];
                if (r.Origin != origin || r.Dest != dest) continue;
                if (r.Cls == cls && r.Count > 0) { r.Count += n; list[i] = r; return; }
                break;      // only the newest run of the pair merges, so the pair's riders stay in boarding order
            }
            if (list.Count >= MaxRuns) list.RemoveAt(0);
            list.Add(new Run { Origin = origin, Dest = dest, Count = n, Cls = cls });
        }

        // The riders aboard that stay past `leavingStop` (the riders for that stop are getting off, so their seats count as free), by class: into[0] coach, [1] parlor, [2] sleeper.
        // `pairs` are the marker's groups. For each (origin, dest) pair the marker holds n riders; the book's runs for it are cut to the newest n (the older ones left by a
        // transfer), and any rider the book does not cover is unknown and counts as `unknownCls`.
        internal static void Staying(string carId, List<Pair> pairs, string leavingStop, int unknownCls, int[] into, bool wholeMarker = true)
        {
            into[0] = 0; into[1] = 0; into[2] = 0;
            if (wholeMarker) _cutCar = null;
            if (wholeMarker && Fresh.Contains(carId)) { Fresh.Remove(carId); CutToMarker(carId, pairs); }
            Cars.TryGetValue(carId, out List<Run> list);
            for (int i = 0; i < pairs.Count; i++)
            {
                Pair p = pairs[i];
                if (p.Count <= 0 || p.Dest == leavingStop) continue;
                bool seen = false;
                for (int j = 0; j < i; j++) if (pairs[j].Origin == p.Origin && pairs[j].Dest == p.Dest) { seen = true; break; }
                if (seen) continue;
                int n = 0;
                for (int j = i; j < pairs.Count; j++) if (pairs[j].Origin == p.Origin && pairs[j].Dest == p.Dest) n += pairs[j].Count;
                int booked = 0;
                if (list != null) for (int k = 0; k < list.Count; k++) if (list[k].Origin == p.Origin && list[k].Dest == p.Dest) booked += list[k].Count;
                int skip = Math.Max(0, booked - n);          // the oldest runs' riders are no longer aboard
                int covered = 0;
                if (list != null)
                    for (int k = 0; k < list.Count; k++)
                    {
                        Run r = list[k];
                        if (r.Origin != p.Origin || r.Dest != p.Dest) continue;
                        int c = r.Count;
                        int drop = Math.Min(skip, c); skip -= drop; c -= drop;
                        if (c <= 0) continue;
                        into[r.Cls] += c; covered += c;
                    }
                if (n > covered) into[unknownCls] += n - covered;
            }
        }

        // A rider of (origin, dest) gets off car `carId` (n of them: the game pays one at a time). `remaining` is how many riders of the pair the car's marker holds after these n
        // left (-1: not known, nothing is reconciled). Returns the class of the oldest of them and takes all n from the oldest runs; `unknownCls` when the book holds none of the pair.
        internal static int Alight(string carId, string origin, string dest, int n, int remaining, int unknownCls)
        {
            if (carId == null || origin == null || dest == null || n <= 0) return unknownCls;
            if (!Cars.TryGetValue(carId, out List<Run> list)) return unknownCls;
            Dirty.Add(carId);
            if (remaining >= 0)
            {
                int total = 0;
                for (int i = 0; i < list.Count; i++) if (list[i].Origin == origin && list[i].Dest == dest) total += list[i].Count;
                int excess = total - (remaining + n);
                for (int i = 0; i < list.Count && excess > 0; i++)
                {
                    Run r = list[i];
                    if (r.Origin != origin || r.Dest != dest) continue;
                    int drop = Math.Min(excess, r.Count);
                    r.Count -= drop; excess -= drop; list[i] = r;
                }
            }
            int need = n, first = -1;
            for (int i = 0; i < list.Count && need > 0; i++)
            {
                Run r = list[i];
                if (r.Origin != origin || r.Dest != dest || r.Count <= 0) continue;
                if (first < 0) first = r.Cls;
                int take = Math.Min(need, r.Count);
                r.Count -= take; need -= take; list[i] = r;
            }
            list.RemoveAll(x => x.Count <= 0);
            if (list.Count == 0) Cars.Remove(carId);
            return first < 0 ? unknownCls : first;
        }

        // ---- the saved note ----
        // Text: "1;<stop>,<stop>;<run>,<run>" where a run is origin.destination.class.riders (the two stops are positions in the stop list, class 0 coach, 1 parlor, 2 sleeper),
        // the runs oldest first, as the book keeps them. A full car is a few dozen bytes to under a kilobyte (tests/LogicCheck.cs SV). Null: no book, or a stop id the text cannot hold
        // (an empty one, or one with a ; , or . in it: the real ones are lower case words with hyphens), which saves nothing and leaves the riders unknown.
        internal static string Encode(string carId)
        {
            if (carId == null || !Cars.TryGetValue(carId, out List<Run> list) || list.Count == 0) return null;
            var stops = new List<string>();
            var sb = new System.Text.StringBuilder(NoteVersion).Append(';');
            var runs = new System.Text.StringBuilder();
            for (int i = 0; i < list.Count; i++)
            {
                Run r = list[i];
                int o = StopIndex(stops, r.Origin), d = StopIndex(stops, r.Dest);
                if (o < 0 || d < 0) return null;
                if (i > 0) runs.Append(',');
                runs.Append(o).Append('.').Append(d).Append('.').Append(r.Cls).Append('.').Append(r.Count);
            }
            sb.Append(string.Join(",", stops)).Append(';').Append(runs);
            return sb.ToString();
        }

        private static int StopIndex(List<string> stops, string id)
        {
            if (string.IsNullOrEmpty(id) || id.IndexOfAny(BadStop) >= 0) return -1;
            int k = stops.IndexOf(id);
            if (k >= 0) return k;
            stops.Add(id);
            return stops.Count - 1;
        }
        private static readonly char[] BadStop = { ';', ',', '.' };

        // The car is looked at for the first time since the world loaded: its note (null: none) becomes its book. `kind` 1 Coach-Parlor (classes 0 and 1 are valid), 2 Sleeper-Parlor
        // (1 and 2). A note that is not exactly this shape, holds a class the car has not, a count out of 1 to 999, more than MaxRuns runs or a stop out of its list is thrown away whole
        // (the riders are unknown, the lower class). Returns whether a book was loaded. A car already in the book (it boarded before this look) keeps what it has.
        internal static bool Load(string carId, string note, int kind)
        {
            if (carId == null || !Looked.Add(carId)) return false;
            if (Cars.ContainsKey(carId) || note == null) return false;
            List<Run> list = Decode(note, kind);
            if (list == null || list.Count == 0) return false;
            Cars[carId] = list; Fresh.Add(carId);
            return true;
        }
        internal static bool WasLooked(string carId) => carId != null && Looked.Contains(carId);

        private static List<Run> Decode(string note, int kind)
        {
            try
            {
                string[] part = note.Split(';');
                if (part.Length != 3 || part[0] != NoteVersion || part[2].Length == 0) return null;
                string[] stops = part[1].Length == 0 ? new string[0] : part[1].Split(',');
                for (int i = 0; i < stops.Length; i++) if (stops[i].Length == 0) return null;
                string[] runs = part[2].Split(',');
                if (runs.Length > MaxRuns) return null;
                var list = new List<Run>(runs.Length);
                int low = kind == 2 ? 1 : 0, high = kind == 2 ? 2 : 1;
                foreach (string text in runs)
                {
                    string[] f = text.Split('.');
                    if (f.Length != 4) return null;
                    int o = Num(f[0], stops.Length - 1), d = Num(f[1], stops.Length - 1), c = Num(f[2], 2), n = Num(f[3], 999);
                    if (o < 0 || d < 0 || c < low || c > high || n < 1) return null;
                    list.Add(new Run { Origin = stops[o], Dest = stops[d], Count = n, Cls = c });
                }
                return list;
            }
            catch (Exception) { return null; }
        }

        // A plain decimal 0 to max (no sign, no space, no leading plus): -1 when it is anything else.
        private static int Num(string s, int max)
        {
            if (s.Length == 0 || s.Length > 4) return -1;
            int v = 0;
            for (int i = 0; i < s.Length; i++) { char ch = s[i]; if (ch < '0' || ch > '9') return -1; v = v * 10 + (ch - '0'); }
            return v > max ? -1 : v;
        }

        // The book cut to the car's own marker: pairs the marker does not hold are dropped, and a pair the book holds more of than the marker has the oldest runs cut (the marker is the
        // truth for who is aboard). A pair the marker holds more of is left: those riders are unknown at the next read.
        private static void CutToMarker(string carId, List<Pair> pairs)
        {
            if (!Cars.TryGetValue(carId, out List<Run> list)) return;
            int ridersBefore = 0;
            for (int i = 0; i < list.Count; i++) ridersBefore += list[i].Count;
            var have = new Dictionary<string, int>(StringComparer.Ordinal);
            for (int i = 0; i < pairs.Count; i++) { if (pairs[i].Count <= 0) continue; string k = pairs[i].Origin + "\n" + pairs[i].Dest; have.TryGetValue(k, out int v); have[k] = v + pairs[i].Count; }
            var booked = new Dictionary<string, int>(StringComparer.Ordinal);
            for (int i = 0; i < list.Count; i++) { string k = list[i].Origin + "\n" + list[i].Dest; booked.TryGetValue(k, out int v); booked[k] = v + list[i].Count; }
            for (int i = 0; i < list.Count; i++)
            {
                Run r = list[i]; string k = r.Origin + "\n" + r.Dest;
                have.TryGetValue(k, out int n);
                int skip = Math.Max(0, booked[k] - n);          // the oldest runs' riders are no longer aboard
                int drop = Math.Min(skip, r.Count);
                booked[k] -= drop; r.Count -= drop; list[i] = r;
            }
            list.RemoveAll(x => x.Count <= 0);
            int ridersAfter = 0;
            for (int i = 0; i < list.Count; i++) ridersAfter += list[i].Count;
            _cutCar = carId; _cutBefore = ridersBefore; _cutAfter = ridersAfter;
            if (list.Count == 0) Cars.Remove(carId);
            Dirty.Add(carId);
        }

        // The car's book changed since it was last taken: true once, then false until it changes again.
        internal static bool TakeDirty(string carId) => carId != null && Dirty.Remove(carId);

        // How the riders of one marker group split by class, for the baggage rule (a group of `count` riders from origin to dest on car `carId`): the newest `n` of the book's
        // pair are the riders aboard, as Staying reads them. Fills into[0..2] for this group's share of the pair (the pair's riders split by the same cut, proportionally).
        private static readonly int[] SplitCounts = new int[3];
        private static readonly List<Pair> SplitOne = new List<Pair>(1);
        internal static void Split(string carId, string origin, string dest, int pairCount, int groupCount, int unknownCls, int[] into)
        {
            into[0] = 0; into[1] = 0; into[2] = 0;
            if (pairCount <= 0 || groupCount <= 0) return;
            int[] c = SplitCounts;
            SplitOne.Clear(); SplitOne.Add(new Pair { Origin = origin, Dest = dest, Count = pairCount });
            Staying(carId, SplitOne, null, unknownCls, c, false);
            // groups of one pair take the pair's classes in proportion (rounded, the last takes the rest): the baggage figure only needs the mix
            int left = groupCount;
            for (int k = 0; k < 3; k++)
            {
                int part = k == 2 ? left : (int)Math.Round(groupCount * (double)c[k] / pairCount, MidpointRounding.AwayFromZero);
                part = Math.Min(part, left);
                into[k] = part; left -= part;
            }
        }
    }
}
