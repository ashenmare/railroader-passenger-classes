using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using HarmonyLib;
using JsonSubTypes;
using Model;
using Model.Definition;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PassengerClasses
{
    // A car part of kind "PassengerBonus": data a pack author puts on a car to say its riders pay more, or wait longer. The kind is not the game's. A pack that carries
    // it (the ASLW heavyweight coaches do) cannot be read by the game on its own: its reader refuses the WHOLE Definitions.json at the first kind it does not know, and every
    // car of the pack is gone. This type lets the game read such a file. It is read as loosely as the file allows, so nothing an author writes inside such a part can make the
    // file fail: every field is taken as whatever JSON it is and worked out later (Logic.PackPartFrom), and a field this mod does not know is kept as it is and written back.
    //
    // The fields, as the packs write them: bonusAmount (a number), appliesTo (a whole number: 0 the whole train, 1 this car), bonusKind (0 a fare multiplier, 1 a multiplier
    // of the riders' waiting time, 2 extra hours of waiting), requirements (a list of { requirementType, comparisonType, value }).
    //
    // Model.Definition.Component is abstract with an abstract string Kind, read through the JsonSubtypes converter on "Kind" ([JsonConverter(typeof(JsonSubtypes), "Kind")]); ObjectComponentManager reads a component's lifetime from its ComponentAttribute, index 0, with no test, so the type must carry one
    [Component(ComponentDefinitionMask.Car, ComponentLifetime.Model)]
    internal sealed class PackBonusPart : Component
    {
        public override string Kind => PackBonus.Kind;

        public JToken BonusAmount { get; set; }
        public JToken AppliesTo { get; set; }
        public JToken BonusKind { get; set; }
        public JToken Requirements { get; set; }

        // Whatever else the part carries: kept, and written back by the game's own writer.
        [JsonExtensionData]
        public IDictionary<string, JToken> Other { get; set; }

        // The file's own "kind" lands in Other (Kind has no setter). It is taken out, or the game's writer would write the kind twice.
        [OnDeserialized]
        internal void Read(StreamingContext context)
        {
            PackBonus.PartRead();
            if (Other == null || Other.Count == 0) return;
            List<string> drop = null;
            foreach (KeyValuePair<string, JToken> kv in Other)
                if (string.Equals(kv.Key, "kind", StringComparison.OrdinalIgnoreCase)) (drop ?? (drop = new List<string>())).Add(kv.Key);
            if (drop != null) foreach (string k in drop) Other.Remove(k);
            if (Other.Count == 0) Other = null;
        }
    }

    // The part builds nothing: it is data. The game throws for a component with no builder each time a car's model is made (ComponentFactory.BuildComponent), so it has one.
    internal sealed class PackBonusBuilder : IComponentBuilder
    {
        public Type ComponentType => typeof(PackBonusPart);
        public ComponentBuildResult Build(ComponentBuilderContext ctx, Component component) => ComponentBuildResult.Empty;
    }

    // Teaching the game the kind. Its own Harmony id and its own life: it is started first thing at mod load, before anything else of this mod can stand down, because what
    // is at stake is whether a pack's cars exist at all, not how they are paid.
    //
    // THE RULE (never two registrations of one kind: the JSON library builds its kind table with Add, so a kind named twice throws for EVERY component of EVERY pack, the
    // game's own included):
    //   1. Legos Better Passenger is the mod the kind comes from. When the game says that pack is loaded (IModContext.CheckDependency, by its id), nothing here is patched.
    //   2. Otherwise one postfix goes on the JSON library's JsonSubtypes.GetSubTypeMapping(Type), the method that builds the kind table for one read, at the LAST priority.
    //      For the game's Component type only, it adds the kind to the table it is handed when the table does not have it. A table that already has the kind (another mod
    //      served it, in whatever way and whatever the load order) is left alone.
    // The table is built again for every component read, so there is nothing to undo but the patch.
    //
    // JsonSubTypes.JsonSubtypes.GetSubTypeMapping(Type) is internal virtual, declared on JsonSubtypes, returns the public NullableDictionary<object, Type> (TryGetValue, Add) it fills from the KnownSubType attributes on every call; GetTypeFromDiscriminatorValue calls it for each object read and throws "Unknown <type> Kind '<value>'" when the table has entries and none matches; one such throw refuses the pack's whole Definitions.json, and mod dlls are loaded and their OnModLoad run before the definitions are read
    // ComponentFactory keeps its builders in the private static Dictionary<Type, IComponentBuilder> _builders, filled once from the game's own assembly by the private static PrepareBuildersIfNeeded (only while it is null); BuildComponent throws "No builder for" a type that is not in it
    internal static class PackBonus
    {
        internal const string Kind = "PassengerBonus";
        internal const string HarmonyId = "ashenmare.passenger-classes.pack-bonus";
        internal const string LegosId = "legotrainman/legos-better-passenger";

        // What this mod does with the kind, for the log, the debug log and the feed: "serving", "legos" (that mod is loaded), "other" (another mod served the kind first),
        // "unavailable" (the JSON library's method was not found, or the patch would not go on), "failed" (the hook failed three times), "off" (not started).
        internal const string Serving = "serving", Legos = "legos", Other = "other", Unavailable = "unavailable", Failed = "failed", Off = "off";
        // The feed (Api.cs) names no game type, so what it says about the kind is kept in Api's own fields as well: State, BuilderIn and the parts read write through.
        private static string _state = Off;
        private static bool _builderIn;
        internal static string State { get => _state; private set { _state = value; Api.PackState = value; } }
        internal static bool BuilderIn { get => _builderIn; private set { _builderIn = value; Api.PackBuilder = value; } }
        internal static int PartsRead => _parts;

        private const BindingFlags Any = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly;
        private static MethodInfo _map;
        private static FieldInfo _buildersField;
        private static MethodInfo _prepare;
        private static volatile bool _live;
        private static int _failures, _parts;

        internal static void PartRead() { _parts++; Api.PackParts = _parts; }

        // Null when the JSON library's method is as this was written for, else what is not.
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static string Resolve()
        {
            _map = null;
            MethodInfo m = typeof(JsonSubtypes).GetMethod("GetSubTypeMapping", Any, null, new[] { typeof(Type) }, null);
            if (m == null || m.IsStatic || m.ReturnType != typeof(NullableDictionary<object, Type>)) return "JsonSubtypes.GetSubTypeMapping(Type)";
            _map = m;
            return null;
        }

        // Null when the game's builder table is as this was written for, else what is not (the kind is served all the same: without a builder the game logs an error each
        // time such a car's model is made, and the car is whole).
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static string ResolveBuilders()
        {
            _buildersField = typeof(ComponentFactory).GetField("_builders", BindingFlags.NonPublic | BindingFlags.Static);
            if (_buildersField == null || _buildersField.FieldType != typeof(Dictionary<Type, IComponentBuilder>)) { _buildersField = null; return "ComponentFactory._builders"; }
            _prepare = typeof(ComponentFactory).GetMethod("PrepareBuildersIfNeeded", BindingFlags.NonPublic | BindingFlags.Static, null, Type.EmptyTypes, null);
            if (_prepare == null) { _buildersField = null; return "ComponentFactory.PrepareBuildersIfNeeded"; }
            return null;
        }

        // The decision, for the debug log: written once the log is started (it is not at the time Start runs) and at each world load, so a log always carries it.
        internal static void LogState(string when)
        {
            if (DebugLog.On) DebugLog.Event(Main.Id, "pack-bonus-serve", "when", when, "state", State, "partsRead", PartsRead, "builder", BuilderIn, "usePackBonuses", Logic.UsePackBonuses);
        }

        // Mod load. `packLoaded` answers whether a pack id is loaded (the game's IModContext.CheckDependency). Never throws. Runs again on a mod-set change, on the same
        // assembly: whatever an earlier run left is taken off first.
        internal static void Start(Func<string, bool> packLoaded)
        {
            Stop();
            _parts = 0; _failures = 0; Api.PackParts = 0;
            bool legos = false;
            try { legos = packLoaded != null && packLoaded(LegosId); } catch (Exception) { legos = false; }
            Logic.BaggageOff = legos;     // Legos does baggage itself; this mod's baggage riders would stack on it
            if (legos)
            {
                State = Legos;
                Main.Log?.Info("Passenger Classes: Legos Better Passenger is loaded and reads the PassengerBonus car parts itself, so Passenger Classes leaves them to it");
                if (DebugLog.On) DebugLog.Event(Main.Id, "pack-bonus-serve", "serving", false, "why", Legos);
                return;
            }
            string missing;
            try { missing = Resolve(); } catch (Exception e) { missing = e.GetType().Name; }
            if (missing != null)
            {
                State = Unavailable;
                Main.Log?.Warning("Passenger Classes can't read PassengerBonus car parts on this game version (not found: " + missing + "); a pack that carries them needs Legos Better Passenger");
                if (DebugLog.On) DebugLog.Event(Main.Id, "pack-bonus-serve", "serving", false, "why", Unavailable, "missing", missing);
                return;
            }
            // The hook on the JSON library's method goes on once per game process and is never taken off; unpatching and patching that hot method again crashed the game
            // natively (the first Definitions.json read after a mod reload, 12-06). A reload finds it on and only turns _live back on.
            if (!PatchOnce.Begin(HarmonyId, out string held))
            {
                if (held != null)
                {
                    State = Unavailable;
                    Main.Log?.Warning("Passenger Classes can't read PassengerBonus car parts until the game restarts (the hook of an earlier load is only half on); a pack that carries them needs Legos Better Passenger");
                    if (DebugLog.On) DebugLog.Event(Main.Id, "pack-bonus-serve", "serving", false, "why", Unavailable, "held", true);
                    return;
                }
            }
            else
            {
                try { new Harmony(HarmonyId).Patch(_map, postfix: new HarmonyMethod(typeof(PackBonus), nameof(MapPostfix)) { priority = Priority.Last }); PatchOnce.Done(HarmonyId); }
                catch (Exception e)
                {
                    PatchOnce.Failed(HarmonyId);   // nothing is taken off: a hook left behind is inert behind _live
                    State = Unavailable;
                    Main.Log?.Warning("Passenger Classes can't read PassengerBonus car parts on this game version (the hook wouldn't go on: " + PathClean.CleanText(e.Message) + "); a pack that carries them needs Legos Better Passenger");
                    if (DebugLog.On) DebugLog.Event(Main.Id, "pack-bonus-serve", "serving", false, "why", Unavailable, "type", e.GetType().Name);
                    return;
                }
            }
            string noBuilder = null;
            try { noBuilder = ResolveBuilders(); if (noBuilder == null) { Builders()[typeof(PackBonusPart)] = new PackBonusBuilder(); BuilderIn = true; } }
            catch (Exception e) { noBuilder = e.GetType().Name; BuilderIn = false; }
            if (noBuilder != null) Main.Log?.Warning("Passenger Classes: the PassengerBonus car parts are read, but the game's part builders weren't reachable (" + noBuilder + "), so the game's log will show an error for each such part when a car's model is made; the cars are whole");
            State = Serving; _live = true;
            Main.Log?.Info("Passenger Classes: reading the PassengerBonus car parts that packs carry (Legos Better Passenger isn't loaded)");
            if (DebugLog.On) DebugLog.Event(Main.Id, "pack-bonus-serve", "serving", true, "why", Serving, "builder", BuilderIn);
        }

        // The game fills its builder table on first use; it is filled here (the game's own method, the game's own builders) so ours can join it. If that throws, the table
        // goes back to unfilled so the game fills it itself later.
        private static Dictionary<Type, IComponentBuilder> Builders()
        {
            if (!(_buildersField.GetValue(null) is Dictionary<Type, IComponentBuilder> builders))
            {
                try { _prepare.Invoke(null, null); }
                catch (Exception) { _buildersField.SetValue(null, null); throw; }
                builders = _buildersField.GetValue(null) as Dictionary<Type, IComponentBuilder>;
                if (builders == null) throw new InvalidOperationException("ComponentFactory has no builders after preparing them");
            }
            return builders;
        }

        // Mod unload, and the first step of every start: the postfix off (it stays on the JSON library's method and does nothing while _live is false, so a pack's PassengerBonus
        // part fails as it does with no mod: the game's own "Unknown Component Kind", which it catches), our builder out of the game's table. Never unpatches.
        internal static void Stop()
        {
            _live = false;
            try
            {
                if (BuilderIn && _buildersField?.GetValue(null) is Dictionary<Type, IComponentBuilder> builders
                    && builders.TryGetValue(typeof(PackBonusPart), out IComponentBuilder b) && b is PackBonusBuilder) builders.Remove(typeof(PackBonusPart));
            }
            catch (Exception) { }
            BuilderIn = false;
            State = Off;
        }

        // After the JSON library has built the kind table for one read. Nothing may leave this method: it runs inside the library, for every component of every pack.
        internal static void MapPostfix(Type __0, NullableDictionary<object, Type> __result)
        {
            if (!_live || __result == null || __0 != typeof(Component)) return;
            try
            {
                if (__result.TryGetValue(Kind, out Type other))
                {
                    if (other != typeof(PackBonusPart) && State == Serving) Yield();
                    return;
                }
                __result.Add(Kind, typeof(PackBonusPart));
            }
            catch (Exception e) { ReadFailed("reading a pack's car part", e); }
        }

        // Another mod put the kind in the table first: its parts are its own, and this mod reads none.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void Yield()
        {
            State = Other;
            Main.InfoOnce("pack-bonus-other", "Passenger Classes: another mod reads the PassengerBonus car parts, so Passenger Classes leaves them to it");
            if (DebugLog.On) DebugLog.Event(Main.Id, "pack-bonus-serve", "serving", false, "why", Other);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ReadFailed(string what, Exception e)
        {
            if (++_failures < 3) return;
            _live = false; State = Failed;
            Main.WarnOnce("pack-bonus-failed", "Passenger Classes: reading the PassengerBonus car parts failed three times and is off until the mod is loaded again; a pack that carries them may not load: " + PathClean.CleanText(e.Message));
            if (DebugLog.On) DebugLog.Event(Main.Id, "pack-bonus-serve", "serving", false, "why", Failed, "type", e.GetType().Name);
        }
    }
}
