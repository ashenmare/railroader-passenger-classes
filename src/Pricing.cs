using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Model;
using Model.Database;
using Model.Definition;
using Model.Definition.Data;

namespace PassengerClasses
{
    // The stock baggage car rr/cbs-baggage01 ships with a listed price of 0, and the game offers a car for sale only above 0
    // (EquipmentPurchase.IsOfferedForSale), so it can't be bought. It gets BaggagePrice (Logic) while the listed price is 0; a listed
    // price the game or another mod gives it later is left alone.
    // The price of a first-class or sleeper car: the stock car's listed price times that class's setting (Logic.Price). A coach has no computed price
    // (EquipmentPricing.PriceFor is 0 for it) so CarDefinition.BasePrice uses the authored basePrice, which Data.rl bakes in at the default percent;
    // this postfix gives PriceFor's answer for a clone definition, so the setting is live and everything that reads BasePrice
    // follows (the buy window, the charge, trade-in, Used Equipment). With the dll off, the baked price stands.
    // The map from a clone definition to its stock definition is built on first use and kept while the library's
    // AllCarDefinitionInfos list is the same object (the game drops that list whenever its definitions are rebuilt).
    internal static class Pricing
    {
        private sealed class Entry { internal CarDefinition Stock; internal bool Sleeper; internal int Fixed, Mixed; internal string Id; internal int Logged = int.MinValue; }      // Mixed: 1 Coach-Parlor, 2 Sleeper-Parlor (priced at the blend of its two classes); Id and Logged: the debug log's line, written when the model's price changes
        private static Dictionary<CarDefinition, Entry> _stockOf;
        private static object _builtFrom;
        internal static volatile bool Live;
        private static int _failures;

        internal static void ResetWorld() { _failures = 0; _stockOf = null; _builtFrom = null; }

        // The switch changed: every model's price line is written again at its next pricing.
        internal static void DebugReset() { Dictionary<CarDefinition, Entry> map = _stockOf; if (map != null) foreach (Entry e in map.Values) e.Logged = int.MinValue; }

        // EquipmentPricing.PriceFor(CarDefinition) is public static, int; it is 0 for a car that is not a locomotive or tender, and CarDefinition.BasePrice then uses AuthoredBasePrice [load]
        // AssetPackManager.AllCarDefinitionInfos returns a cached list that DefinitionsDidChange sets to null whenever the definitions are rebuilt, so a new list object means new definition objects
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static string Resolve()
        {
            var pf = AccessTools.Method(typeof(EquipmentPricing), "PriceFor", new[] { typeof(CarDefinition) });
            if (pf == null || pf.ReturnType != typeof(int)) return "EquipmentPricing.PriceFor";
            if (typeof(IContentLibrary).GetProperty("AllCarDefinitionInfos") == null) return "IContentLibrary.AllCarDefinitionInfos";
            if (typeof(CarDefinition).GetProperty("AuthoredBasePrice") == null) return "CarDefinition.AuthoredBasePrice";
            return null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void Patch(Harmony harmony)
        {
            harmony.Patch(AccessTools.Method(typeof(EquipmentPricing), "PriceFor", new[] { typeof(CarDefinition) }), postfix: new HarmonyMethod(typeof(Pricing), nameof(PriceForPostfix)));
        }

        internal static void PriceForPostfix(CarDefinition definition, ref int __result)
        {
            if (!Live || definition == null || definition is LocomotiveDefinition) return;
            try
            {
                IContentLibrary lib = TrainController.Shared?.ContentLibrary;
                if (lib == null) return;
                object list = lib.AllCarDefinitionInfos;
                Dictionary<CarDefinition, Entry> map = ReferenceEquals(list, _builtFrom) ? _stockOf : null;
                if (map == null) map = Build(lib, list);
                if (map != null && map.TryGetValue(definition, out Entry e))
                {
                    int game = __result;
                    __result = e.Fixed > 0 ? (definition.AuthoredBasePrice > 0 ? __result : e.Fixed) : e.Mixed > 0 ? Logic.Price(e.Stock.AuthoredBasePrice, MixedPercent(e.Mixed)) : Logic.Price(e.Stock.AuthoredBasePrice, ClassPercent(e));
                    if (DebugLog.On && e.Logged != __result) LogPrice(e, definition, game, __result);
                }
            }
            catch (Exception ex)
            {
                _failures++;
                if (DebugLog.On) DebugLog.Event(Main.Id, "failed", "where", "pricing", "what", "pricing a car", "type", ex.GetType().Name, "n", _failures);
                Main.WarnOnce("price", "Passenger Classes: pricing a car failed (the listed price stands): " + PathClean.CleanText(ex.Message));
                if (_failures >= 3) { Live = false; Main.WarnOnce("price-down", "Passenger Classes: pricing stands down until the next world load"); }
            }
        }

        // The debug log's line for a model's price: the stock car's listed price, the percent in force (the class's setting, or a mixed car's blend), the game's own answer
        // (0 for a car) and the price given; `kind` says which rule (first-class, sleeper, coach-parlor, sleeper-parlor, or baggage: the fixed price while the game lists 0).
        // Written when the model's price changes (the game asks for a price whenever a window reads it), and again after the switch changes.
        private static void LogPrice(Entry e, CarDefinition definition, int game, int price)
        {
            e.Logged = price;
            bool fix = e.Fixed > 0;
            DebugLog.Event(Main.Id, "price", "model", e.Id, "kind", fix ? "baggage" : e.Mixed == 2 ? "sleeper-parlor" : e.Mixed == 1 ? "coach-parlor" : e.Sleeper ? "sleeper" : "first-class",
                "stock", fix ? definition.AuthoredBasePrice : e.Stock.AuthoredBasePrice, "percent", fix ? 0 : e.Mixed > 0 ? MixedPercent(e.Mixed) : ClassPercent(e),
                "game", game, "price", price);
        }

        // A one-class twin's price percent: its class's setting.
        private static int ClassPercent(Entry e) => e.Sleeper ? Logic.SleeperPricePercent : Logic.PricePercent;

        // The blend of the parlor price percent and the other section's (100 for a coach, the sleeper percent for a sleeper) by the parlor section's share of the seats.
        private static int MixedPercent(int kind) =>
            kind == 2 ? Logic.MixedPricePercent(Logic.SleeperParlorShare, Logic.PricePercent, Logic.SleeperPricePercent) : Logic.MixedPricePercent(Logic.CoachParlorShare, Logic.PricePercent, 100);

        private static Dictionary<CarDefinition, Entry> Build(IContentLibrary lib, object list)
        {
            var map = new Dictionary<CarDefinition, Entry>();
            foreach (string[] c in Logic.Cars)
            {
                if (!lib.TryGetDefinitionInfo(c[0], out TypedContainerItem<CarDefinition> stock)) continue;
                if (lib.TryGetDefinitionInfo(c[1], out TypedContainerItem<CarDefinition> clone) && !ReferenceEquals(clone.Definition, stock.Definition)) map[clone.Definition] = new Entry { Stock = stock.Definition, Sleeper = Logic.IsSleeperId(c[1]), Id = c[1] };
            }
            foreach (string[] c in Logic.MixedCars)
            {
                if (!lib.TryGetDefinitionInfo(c[0], out TypedContainerItem<CarDefinition> stock)) continue;
                if (lib.TryGetDefinitionInfo(c[1], out TypedContainerItem<CarDefinition> mixed) && !ReferenceEquals(mixed.Definition, stock.Definition)) map[mixed.Definition] = new Entry { Stock = stock.Definition, Mixed = Logic.MixedOfId(c[1]), Id = c[1] };
            }
            if (lib.TryGetDefinitionInfo(Logic.BaggageCarId, out TypedContainerItem<CarDefinition> bag) && bag.Definition.AuthoredBasePrice <= 0) map[bag.Definition] = new Entry { Fixed = Logic.BaggagePrice, Id = Logic.BaggageCarId };
            _stockOf = map;
            _builtFrom = list;
            return map;
        }
    }
}
