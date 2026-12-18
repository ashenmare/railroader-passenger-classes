using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Game;
using Game.State;
using HarmonyLib;
using Model;
using Model.Ops;

namespace PassengerClasses
{
    // The pack authors' extra waiting hours for riders aboard. A car pack can give a car a PassengerBonus part of kind 2, extra hours of waiting (PackBonus.cs lets the game read it,
    // PackRead.cs works out which hours apply to which car). The game drops a rider group aboard a car once its boarding time is more than 4 game hours old, and it checks that on every
    // tick of PassengerExpiration.Tick. This prefix runs just before that check and, for each group aboard a car to which H extra hours apply, moves the group's boarding time forward by
    // tick x H / (4 + H), never past now (Logic.PackAllowance), so the group lasts 4 + H hours. The game's own Tick then runs on the moved times.
    //
    // A sleep, a time skip or the time command makes the clock jump: a tick that comes more than 120 game seconds after the one before gives nothing (Logic.PackTick), and so does the first
    // tick of a world. Riders waiting on a platform are not aboard and get nothing from this hook. Patient Passengers (a separate mod) moves the same boarding time forward too, by the
    // miles run, never past now: both only move it forward, so their credits add and neither needs the other.
    //
    // The prefix takes no parameters and returns void, so it never skips the game's Tick and Harmony runs it even when another mod's prefix has skipped the original. It names no game
    // member itself: Mono resolves a method's members when it compiles it, so it only calls a NoInlining worker inside a try.
    //
    // PassengerExpiration.Tick is a private instance void method with no parameters; the host starts a 60 s loop that calls it (a WaitForSeconds on scaled game time) and calls it again on every TimeAdvanced, which a sleep or a skip raises; only the host runs either
    // Tick expires riders aboard by taking each passenger car's marker, removing every group whose Boarded is not at or after now less 4 hours (ExpirationTimeInGameHours = 4) and writing the marker back with SetPassengerMarker, all inside a StateManager.TransactionScope
    // PassengerGroup is a struct with public Origin and Destination (stop ids), Count and a settable Boarded (a GameDateTime made from a double of seconds, GameDateTime(double totalSeconds)); the marker stores Boarded as whole seconds, (int)TotalSeconds
    internal static class PackHours
    {
        private static volatile bool _live;
        internal static bool Live { get { return _live; } set { _live = value; Mirror(); } }
        private static bool _unavailable, _patched, _down;
        private static int _failures;
        private static double _lastTick = double.NaN;
        private static readonly List<Car> Cars = new List<Car>();

        // Whether the hook is on: found, patched, not switched off by failures (the feed's hoursHook).
        internal static bool HookOn => Live && _patched && !_unavailable && !_down;
        internal static bool Unavailable => _unavailable;

        // Mod load: the hook is not forgotten (it stays on the game's method): `_patched` is left as it is.
        internal static void Reset() { _unavailable = false; _down = false; _failures = 0; _lastTick = double.NaN; Cars.Clear(); Mirror(); }
        // A world load or unload: the last tick is another world's, the failures start at zero.
        internal static void ResetWorld() { _lastTick = double.NaN; _failures = 0; _down = false; Cars.Clear(); Mirror(); }
        internal static void SetUnavailable(bool on) { _unavailable = on; Mirror(); }
        private static void Mirror() { Api.PackHoursHook = HookOn; }

        // Whether this tick may do anything at all (the mod live, the setting on, this mod serving the kind, the hook not down).
        private static bool Wanted() => Live && !_unavailable && !_down && Logic.UsePackBonuses && PackBonus.State == PackBonus.Serving;

        // Resolved before patching, so a game that renamed the method loses the pack hours alone (the day book's pattern): null when it is there as this was made for, else what is missing.
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static string Resolve()
        {
            MethodInfo m = AccessTools.Method(typeof(PassengerExpiration), "Tick");
            if (m == null || m.IsStatic || m.ReturnType != typeof(void) || m.GetParameters().Length != 0) return "PassengerExpiration.Tick";
            if (typeof(TimeWeather).GetProperty("Now") == null) return "TimeWeather.Now";
            if (typeof(GameDateTime).GetProperty("TotalSeconds") == null || typeof(GameDateTime).GetConstructor(new[] { typeof(double) }) == null) return "GameDateTime.TotalSeconds";
            return null;
        }

        // Applied apart from the other hooks: if it won't go on, the pack hours alone are off and the method is left as the game has it. True when it is on. FailPatchForCheck is for the
        // game-code checks: it makes the patch throw.
        internal static bool FailPatchForCheck { get; set; }
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static bool Patch(Harmony h)
        {
            MethodInfo m = null;
            try
            {
                m = AccessTools.Method(typeof(PassengerExpiration), "Tick");
                if (FailPatchForCheck) throw new InvalidOperationException("the check made this patch fail");
                h.Patch(m, prefix: new HarmonyMethod(typeof(PackHours), nameof(Prefix)));
                _patched = true; Mirror();
                return true;
            }
            catch (Exception e)
            {
                _patched = false; _unavailable = true; Mirror();   // nothing is taken off: a hook left behind is inert behind _unavailable
                Main.WarnOnce("pack-hours-patch", "Passenger Classes: the pack authors' extra waiting hours are off (the hook on the riders' expiry wouldn't go on: " + PathClean.CleanText(e.Message) + "); everything else goes on");
                if (DebugLog.On) DebugLog.Event(Main.Id, "pack-hours-down", "reason", "patch-threw", "type", e.GetType().Name);
                return false;
            }
        }

        // Always lets the game's Tick run (no parameters, no result): anything that goes wrong here leaves that tick as the game has it.
        internal static void Prefix()
        {
            if (!Live) return;
            try { Run(); }
            catch (Exception e) { Failed("tick", e); }
        }

        // Each tick of the game's expiry, on the host: every passenger car's riders aboard get the hours that apply to that car.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void Run()
        {
            if (!Wanted()) return;
            if (!StateManager.IsHost || StateManager.IsUnloading) return;
            TrainController trains = TrainController.Shared;
            if (trains == null) return;
            double now = TimeWeather.Now.TotalSeconds;
            double tick = Logic.PackTick(_lastTick, now);
            _lastTick = now;
            if (tick <= 0) return;

            // A snapshot, like the game's own Tick takes: a marker write fires property observers, and nothing they do may change the list under us.
            Cars.Clear();
            bool any = false;
            foreach (Car car in trains.Cars)
            {
                if (car == null) continue;
                if (!any && PackRead.HasHours(car)) any = true;      // one cached lookup by definition; ANY car counts: a part for the whole train may sit on a car with no seats
                if (car.IsPassengerCar()) Cars.Add(car);
            }
            try
            {
                if (!any) return;      // no kind 2 part on any passenger car: nothing else is done
                // Tick opens its own TransactionScope only after this prefix returns, so we open the same kind around our writes. They land in the car's property store at once.
                using (StateManager.TransactionScope())
                {
                    for (int i = 0; i < Cars.Count; i++)
                    {
                        Car car = Cars[i];
                        if (car == null) continue;       // destroyed since the snapshot
                        _cur = IdOf(car);
                        try { OneCar(car, now, tick); }
                        catch (Exception e) { Failed("car", e); }
                        _cur = null;
                    }
                }
            }
            finally { Cars.Clear(); }
        }

        // One car: the hours that apply to it, then each group aboard. A car with no part for it costs one train walk and no marker read.
        private static void OneCar(Car car, double cap, double tick)
        {
            double h = PackRead.HoursOf(car, null, null, true, out bool sawMiles);       // the parts that ask for no trip's miles
            if (h <= 0 && !sawMiles) return;
            PassengerMarker? read = car.GetPassengerMarker();
            if (!read.HasValue) return;      // never carried anyone
            PassengerMarker marker = read.Value;
            if (marker.Groups == null || marker.Groups.Count == 0) return;
            bool changed = false;
            int moved = 0, capped = 0;
            double oldest = double.PositiveInfinity, oldestAdded = 0, maxHours = 0;
            object hour = "none", cars = "none", ofType = "none";
            bool counted = false;
            // Groups are only moved forward in place: none is merged, split, removed or reordered.
            for (int i = 0; i < marker.Groups.Count; i++)
            {
                PassengerGroup group = marker.Groups[i];
                double hours = h;
                if (sawMiles) hours = PackRead.HoursOf(car, group.Origin, group.Destination, false, out _);      // this group's own trip decides its miles parts
                if (hours <= 0) continue;
                double before = group.Boarded.TotalSeconds;
                double after = Logic.PackAllowance(before, cap, tick, hours, Logic.PackExpiryHours);
                // The marker stores whole seconds; only a change that survives that is worth a replicated write.
                double whole = Math.Floor(after);
                if (!(whole > before)) continue;
                group.Boarded = new GameDateTime(whole);
                marker.Groups[i] = group;
                changed = true; moved++;
                if (after >= cap) capped++;
                if (hours > maxHours) maxHours = hours;
                if (before < oldest) { oldest = before; oldestAdded = whole - before; }
                if (!counted && DebugLog.On) { counted = true; hour = PackRead.HourUsed; cars = PackRead.CarsUsed; ofType = PackRead.OfTypeUsed; }
            }
            if (!changed) return;
            car.SetPassengerMarker(marker);
            if (DebugLog.On) DebugLog.Event(Main.Id, "pack-hours", "car", car.id, "hours", maxHours, "tickSeconds", tick, "groups", moved, "added", oldestAdded, "capped", capped, "hour", hour, "cars", cars, "ofType", ofType);
        }

        // For the feed: the hours that apply to this car's riders now, miles conditioned parts left out. 0 when the setting is off, this mod does not serve the kind or the hook is not on.
        // Never throws.
        internal static double FeedHours(Car car)
        {
            try
            {
                if (!Logic.UsePackBonuses || PackBonus.State != PackBonus.Serving || !HookOn) return 0;
                return PackRead.HoursOf(car, null, null, true, out _);
            }
            catch (Exception) { return 0; }
        }

        private static string IdOf(Car car) { try { return car == null ? null : car.id; } catch (Exception) { return null; } }

        private static string _cur;      // the id of the car being worked on, for its failure line

        // One car's failure ("car", named by _cur) or the whole tick's ("tick"): counted, the car named once in the game's log, three switch the pack hours off until the mod is loaded again.
        // Names no game type, so the prefix can reach it.
        private static void Failed(string what, Exception e)
        {
            _failures++;
            string id = what == "car" ? _cur : null;
            if (DebugLog.On) DebugLog.Event(Main.Id, "failed", "where", "pack-hours", "type", e.GetType().Name, "n", _failures);
            if (id != null) Main.WarnOnce("pack-hours-car-" + id, "Passenger Classes: couldn't give the car " + id + " its pack authors' extra waiting hours, its riders keep the game's own time this tick: " + PathClean.CleanText(e.Message));
            else Main.WarnOnce("pack-hours-tick", "Passenger Classes: the pack authors' extra waiting hours failed, riders keep the game's own time this tick: " + PathClean.CleanText(e.Message));
            if (_failures >= 3 && !_down)
            {
                _down = true; Mirror();
                Main.WarnOnce("pack-hours-down", "Passenger Classes: the pack authors' extra waiting hours stand down until the next world load");
            }
        }
    }
}
