using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game;
using Model;
using Model.Definition;
using Model.Ops;
using Newtonsoft.Json.Linq;

namespace PassengerClasses
{
    // The pack author bonuses at work. PackBonus.cs lets the game read a car part of kind PassengerBonus; this reads what such parts say off a car's definition, once,
    // and applies them in the two places a rider's fare and waiting time are decided (Fares.QueuePrefix for the fare, PackHours.cs for the extra waiting hours of riders aboard). The rules are Logic's (PackPart, Holds,
    // PackApplies). A definition with no such part costs one dictionary lookup, and nothing is allocated for a payment (the debug line aside).
    //
    // ObjectDefinition.Components is a public OrdinalSortedDictionary<Component> (a SortedDictionary<string, Component>), null when a definition has none; Component.Enabled is a public bool, default true; Car.Definition is the one CarDefinition every car of a model shares
    // Car.CarType is a public CarType (Definition.CarType), a readonly struct that holds its code as one string and reads as it (ToString), so a car's type text costs no allocation; GameDateTime.Hours is the hour of the day on the game clock, a float from 0 up to but not including 24
    internal static class PackRead
    {
        // What one car definition carries: its serving parts, split by kind so a payment walks only what it needs.
        internal sealed class Def
        {
            internal Logic.PackPart[] Fare, Hours;      // the valid, served parts of kind 0 and kind 2 (null when none)
            internal int Parts, Valid, NotServed, Invalid;
            internal string FirstWhy = "";
        }

        private static readonly Def Empty = new Def();
        private static readonly Dictionary<string, Def> Cache = new Dictionary<string, Def>(StringComparer.Ordinal);
        private static readonly HashSet<string> Told = new HashSet<string>(StringComparer.Ordinal);      // definitions already named in the log this game start
        private static int _failures;
        private static bool _down;
        // The hour and miles the last sum used (NaN: not used) and the car counts it was asked for (-1: not asked), for the debug lines.
        private static double _hour = double.NaN, _miles = double.NaN;
        private static int _cars = -1, _ofType = -1;

        internal static bool Down => _down;

        // Mod load: everything starts again.
        internal static void Reset() { Cache.Clear(); Told.Clear(); _failures = 0; _down = false; }
        // A world load: the definitions are read again (a pack may have changed), the failures start at zero.
        internal static void ResetWorld() { Cache.Clear(); _failures = 0; _down = false; }
        // The debug log was switched on or off: the per definition lines are written again.
        internal static void DebugReset() { Cache.Clear(); }

        // ---- reading the parts ----

        internal static Def DefOf(Car car)
        {
            var info = car?.DefinitionInfo;
            if (info == null) return Empty;
            string id = info.Identifier;
            if (id == null) return Empty;
            if (Cache.TryGetValue(id, out Def d)) return d;
            d = Parse(id, car.Definition);
            Cache[id] = d;
            return d;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static Def Parse(string id, Model.Definition.Data.CarDefinition def)
        {
            var comps = def?.Components;
            if (comps == null || comps.Count == 0) return Empty;
            List<Logic.PackPart> fare = null, hours = null;
            Def d = null;
            foreach (KeyValuePair<string, Component> kv in comps)
            {
                PackBonusPart part = kv.Value as PackBonusPart;
                if (part == null || !part.Enabled) continue;
                if (d == null) d = new Def();
                d.Parts++;
                Logic.PackPart p = Logic.PackPartFrom(Plain(part.BonusAmount), Plain(part.AppliesTo), Plain(part.BonusKind), Requirements(part.Requirements));
                if (!p.Valid) { d.Invalid++; if (d.FirstWhy.Length == 0) d.FirstWhy = p.Why; continue; }
                if (p.NotServed) { d.NotServed++; if (d.FirstWhy.Length == 0) d.FirstWhy = p.Kind == Logic.PackKindWaitMultiplier ? "kind 1 is not served" : "hours aboard is not served"; continue; }
                d.Valid++;
                if (p.Kind == Logic.PackKindFare) (fare ?? (fare = new List<Logic.PackPart>())).Add(p);
                else (hours ?? (hours = new List<Logic.PackPart>())).Add(p);
            }
            if (d == null) return Empty;
            if (fare != null) d.Fare = fare.ToArray();
            if (hours != null) d.Hours = hours.ToArray();
            if (DebugLog.On) DebugLog.Event(Main.Id, "pack-bonus-part", "model", id, "parts", d.Parts, "valid", d.Valid, "notServed", d.NotServed, "invalid", d.Invalid, "why", d.FirstWhy.Length == 0 ? "none" : d.FirstWhy);
            if ((d.Invalid > 0 || d.NotServed > 0) && Told.Add(id))
                Main.Log?.Warning("Passenger Classes: the car " + id + " has " + (d.Invalid > 0 ? d.Invalid + " PassengerBonus part(s) it can't read (" + d.FirstWhy + "), which do nothing" : "") + (d.Invalid > 0 && d.NotServed > 0 ? " and " : "") + (d.NotServed > 0 ? d.NotServed + " it has no rule for (" + (d.Invalid > 0 ? "" : d.FirstWhy) + "), which do nothing" : ""));
            return d;
        }

        // A JSON value as the plain value Logic reads: a long, a double, a string, or null. Anything else (a bool, an object, an array) comes back as the token itself, which Logic does not take.
        private static object Plain(JToken t)
        {
            if (t == null) return null;
            switch (t.Type)
            {
                case JTokenType.Null: case JTokenType.Undefined: return null;
                case JTokenType.Integer: try { return (long)t; } catch (Exception) { return (double)t; }
                case JTokenType.Float: return (double)t;
                case JTokenType.String: return (string)t;
                default: return t;
            }
        }

        private static object Field(JObject o, string name)
        {
            JToken v = o.GetValue(name, StringComparison.OrdinalIgnoreCase);
            return Plain(v);
        }

        // The requirements as Logic reads them: null when there are none (missing or null), an object[] of object[3] (or null for an item that is not an object) when a list, else the token.
        private static object Requirements(JToken t)
        {
            if (t == null || t.Type == JTokenType.Null || t.Type == JTokenType.Undefined) return null;
            JArray a = t as JArray;
            if (a == null) return t;
            var items = new object[a.Count];
            for (int i = 0; i < a.Count; i++)
            {
                JObject o = a[i] as JObject;
                items[i] = o == null ? null : new object[] { Field(o, "requirementType"), Field(o, "comparisonType"), Field(o, "value") };
            }
            return items;
        }

        // ---- the sums ----

        // The clock's hour of the day, through a trampoline so a game without TimeWeather.Now fails inside the caller's try.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static double ClockHour() => TimeWeather.Now.Hours;

        // The sum of what the applying parts of `kind` add, over the whole coupled train of `served` (a car's own part counts for the whole train, or for its own riders only). `applied` is how many
        // parts applied. With `noMiles` a part that asks for the trip's miles is left out and `sawMiles` says there was one. The train list is Baggage's one shared list: nothing here calls
        // anything that fills it again.
        private static double Sum(Car served, int kind, string origin, string dest, bool noMiles, out int applied, out bool sawMiles)
        {
            applied = 0; sawMiles = false; _hour = double.NaN; _miles = double.NaN; _cars = -1; _ofType = -1;
            List<Car> train = Baggage.TrainOf(served);
            double sum = 0, hour = double.NaN, miles = double.NaN;
            bool hourRead = false, milesRead = false;
            for (int i = 0; i < train.Count; i++)
            {
                Car c = train[i];
                Def d = DefOf(c);
                Logic.PackPart[] parts = kind == Logic.PackKindFare ? d.Fare : d.Hours;
                if (parts == null) continue;
                for (int k = 0; k < parts.Length; k++)
                {
                    Logic.PackPart p = parts[k];
                    if (p.NeedsMiles && noMiles) { sawMiles = true; continue; }
                    if (p.NeedsHour && !hourRead) { hour = ClockHour(); hourRead = true; _hour = hour; }
                    if (p.NeedsMiles && !milesRead) { miles = Boarding.MilesBetween(origin, dest); milesRead = true; _miles = miles; }
                    int ofType = p.NeedsTypeCount ? CountOfType(train, c) : 0;
                    if (!Logic.PackApplies(p, (object)c == (object)served, train.Count, ofType, hour, miles)) continue;
                    if (p.NeedsCarCount || p.NeedsTypeCount) { _cars = train.Count; if (p.NeedsTypeCount) _ofType = ofType; }
                    sum += Logic.PackContribution(p, kind);
                    applied++;
                }
            }
            return sum;
        }

        // The cars of the train whose car type text equals the carrier's.
        private static int CountOfType(List<Car> train, Car carrier)
        {
            string type = carrier.CarType.ToString();
            int n = 0;
            for (int i = 0; i < train.Count; i++) if (string.Equals(train[i].CarType.ToString(), type, StringComparison.Ordinal)) n++;
            return n;
        }

        private static bool Wanted() => !_down && Logic.UsePackBonuses && PackBonus.State == PackBonus.Serving;

        // The fare: the multiplier the game hands QueuePayment becomes max(0, multiplier + extra). A failure leaves the game's own multiplier for that rider, three switch the bonuses off.
        internal static void Fare(PassengerStop stop, string origin, string dest, ref float multiplier)
        {
            if (!Wanted()) return;
            Car car = Boarding.Serving;
            if (car == null) return;
            try
            {
                double extra = Sum(car, Logic.PackKindFare, origin, dest, false, out int applied, out _);
                if (extra == 0) return;
                float before = multiplier, after = Logic.PackMultiplier(before, extra);
                if (DebugLog.On) DebugLog.Event(Main.Id, "pack-bonus", "stop", stop.identifier, "car", car.id, "from", origin, "to", dest, "before", before, "extra", extra, "after", after,
                    "parts", applied, "floored", before + extra < 0, "hour", double.IsNaN(_hour) ? (object)"none" : _hour, "miles", double.IsNaN(_miles) ? (object)"none" : _miles);
                multiplier = after;      // last: a failure above leaves the game's own multiplier for this rider
            }
            catch (Exception e) { Failed("working out a fare bonus", e); }
        }

        // The extra waiting hours that apply to the riders of `car` (PackHours.cs): the sum of the served, valid, enabled parts of kind 2 of its coupled train that apply to it, never below
        // 0. With `noMiles` a part that asks for the trip's miles is left out and `sawMiles` says there was one (the hook then asks again for each rider group, with that group's own trip).
        // Throws what the game throws: the callers have their own try.
        internal static double HoursOf(Car car, string origin, string dest, bool noMiles, out bool sawMiles)
        {
            sawMiles = false;
            if (car == null) return 0;
            double sum = Sum(car, Logic.PackKindHours, origin, dest, noMiles, out int applied, out sawMiles);
            return applied == 0 ? 0 : Logic.PackHours(sum);
        }

        // Whether a car's train carries any part that gives hours (one cached definition lookup for the car).
        internal static bool HasHours(Car car) => DefOf(car).Hours != null;

        // For the debug line of the pack hours: what the last sum asked for.
        internal static object HourUsed => double.IsNaN(_hour) ? (object)"none" : _hour;
        internal static object CarsUsed => _cars < 0 ? (object)"none" : _cars;
        internal static object OfTypeUsed => _ofType < 0 ? (object)"none" : _ofType;

        private static void Failed(string what, Exception e)
        {
            _failures++;
            if (DebugLog.On) DebugLog.Event(Main.Id, "failed", "where", "pack-bonus", "what", what, "type", e.GetType().Name, "n", _failures);
            Main.WarnOnce("pack-bonus-" + what, "Passenger Classes: " + what + " failed, riders keep the game's own figure: " + PathClean.CleanText(e.Message));
            if (_failures >= 3 && !_down) { _down = true; Main.WarnOnce("pack-bonus-down", "Passenger Classes: the pack author bonuses stand down until the next world load"); }
        }
    }
}
