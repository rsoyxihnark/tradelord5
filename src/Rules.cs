using System;
using System.Collections.Generic;

namespace TradeLord
{
    internal enum Block
    {
        None, NotMerchandise, NeverList, Locked, CategoryPolicy, Protected,
        MountOrHaulAnimal, NotTradable, FoodReserve, TradedHereAlready, NoStock,
        NoResaleMarket, BelowMargin, BelowBestMarket, MerchantTillEmpty, BudgetSpent,
        ItemCountCap, ItemValueCap, CarryWeight, HerdFull, VillageLastUnit, HeldEnough, Smeltable,
        QuestGoods, GrainSwitch, BuyerTillEmpty, ThinLot
    }

    internal struct Good
    {
        internal string Id;
        internal string Name;
        internal float Weight;
        internal int Value;
        internal int Tier;
        internal bool NotMerchandise;
        internal bool HasHorse;
        internal bool IsUnique;
        internal bool IsCraftedByPlayer;
        internal bool IsTradeGood;
        internal bool IsFood;
        internal bool IsAnimal;
        internal bool IsMountable;
        internal bool IsHaulAnimal;
        internal bool IsSpareMount;
        internal bool IsLivestock;
        internal bool IsPrizeMount;
        internal bool IsSmithingMaterial;
        internal bool IsGrain;
    }

    internal enum Bound { None, Cargo, Purse, SpendLimit }

    internal enum NoHold { None, MarkedMarket, ItsSellAt, NoMarket, OutOfReach }

    internal struct PlannedSale
    {
        internal int Qty;
        internal int QtyUncut;
        internal int Priced;
        internal int Profit;
        internal int Cost;
        internal float Key;
        internal float KeyByDenar;
        internal float KeyByProfit;
    }

    internal interface IWhatTheGameSays
    {
        bool Locked();
        bool Smeltable();
        bool PartsAllLearned();
    }

    internal struct SellFacts
    {
        internal bool QuestItem;
        internal int AwaitedHeld;
        internal int FoodHeld;
        internal bool QuestsReadable;
    }

    internal struct SellVerdict
    {
        internal bool Allowed;
        internal Block Why;
        internal int KeepCount;
        internal int DrewAwaited;
        internal int DrewFood;
    }

    internal struct Stamp
    {
        internal const int Timeless = int.MinValue;

        private int _hour;
        private int _generation;
        private bool _taken;

        internal bool Fresh(int hour, int generation) =>
            _taken && _hour == hour && _generation == generation;

        internal void Taken(int hour, int generation)
        {
            _taken = true;
            _hour = hour;
            _generation = generation;
        }

        internal void Stale()
        {
            _taken = false;
            _hour = 0;
            _generation = 0;
        }
    }

    internal static class Arrivals
    {
        internal const float SetOffFromTheGate = 1f;

        internal static bool StillTheSame(string here, string lastArrivalAt, bool tookToTheRoad) =>
            here != null && here == lastArrivalAt && !tookToTheRoad;

        internal static bool TakenToTheRoad(bool already, bool gateKnown,
                                            float squaredFromTheGate) =>
            already || (gateKnown && squaredFromTheGate > SetOffFromTheGate);

        internal const double StraightBackWithin = 1d;

        internal static bool StraightBack(double hours, double lastHours) =>
            hours >= lastHours && hours - lastHours < StraightBackWithin;

        internal static bool StillTheSameSitting(string here, string sittingAt,
                                                 double hours, double sittingHours) =>
            here != null && here == sittingAt && StraightBack(hours, sittingHours);

        internal static bool FirstTimeBack(string here, string lastTradedAt) =>
            here != null && here == lastTradedAt;

        internal static bool LeftAloneOnArrival(string from, string here, bool tradesOnArrival, string lastTradedAt) =>
            from != here && tradesOnArrival && FirstTimeBack(from, lastTradedAt);

        internal static string LastTradedAt(string leaving, bool traded, string lastTradedAt) =>
            traded && leaving != null ? leaving : lastTradedAt;

        internal static string AfterTheRoad(bool tradedOnTheRoad, string lastTradedAt) =>
            tradedOnTheRoad ? null : lastTradedAt;

        internal static string FirstVisitAt(bool firstVisitAhead, bool tradeAllowedHere, string here) =>
            firstVisitAhead && tradeAllowedHere ? here : null;

        internal static bool FirstVisitStillAhead(bool firstVisitAhead, bool tradeAllowedHere) =>
            firstVisitAhead && !tradeAllowedHere;

        internal static bool FoodWaitsForTheNextMarket(string here, string firstVisitAt) =>
            here != null && here == firstVisitAt;

        internal static bool FirstVisitAheadOnceLoaded(bool firstVisitAhead, string firstVisitAt, bool noMarketVisitedYet) =>
            firstVisitAhead || (firstVisitAt == null && noMarketVisitedYet);
    }

    internal static class Marks
    {
        internal static bool OutEarns(float back, float marked) => back > 0f && back > marked;

        internal static bool TheRoadRulesItOut(long purse, long couldFetch, float ride, float mostConf, float toBeat)
        {
            long most = purse < couldFetch ? purse : couldFetch;
            if (most <= 0L) return true;
            return TradeMath.PerDay(most, ride) * mostConf <= toBeat;
        }

        internal static bool SomeUnitCouldClear(int quoted, int unbought, int unboughtWorth, int paidFor,
                                                TradeMath.DearFirst floors, float margin)
        {
            if (quoted <= 0) return false;
            int top = TradeMath.MostAForecastCanReach(quoted);
            if (unbought > 0 && TradeMath.ProfitAcceptable(unboughtWorth, top, margin)) return true;
            return paidFor > 0 && floors.WithoutTheUnknown().Clears(top, margin);
        }

        internal const int ABeatenMarkIsRememberedFor = 24;
        internal const float AComebackMustBeatTheMarkBy = 1.25f;

        internal static bool RememberABeatenMark(IDictionary<string, int> beaten, string leftId, int hour,
                                                 bool onTheRoad, bool cargoSame, bool beatenForASecondHour)
        {
            if (beaten == null || leftId == null || !onTheRoad || !cargoSame || !beatenForASecondHour) return false;
            beaten[leftId] = hour;
            return true;
        }

        internal static bool LeftOnTheRoadLately(IDictionary<string, int> beaten, string id, int hourNow) =>
            beaten != null && id != null && beaten.TryGetValue(id, out int left) &&
            hourNow >= left && hourNow - left <= ABeatenMarkIsRememberedFor;

        internal static bool ComesBackTooSoon(IDictionary<string, int> beaten, string targetId, int hourNow,
                                              bool holderSells, float targetJudged, float holderJudged)
        {
            if (!holderSells || !LeftOnTheRoadLately(beaten, targetId, hourNow)) return false;
            return !(targetJudged > holderJudged * AComebackMustBeatTheMarkBy);
        }

        internal const float AGreatDealBeatsTheShadowBy = 1.5f;

        internal const long AGreatDealEarnsTheShadowAtLeast = 300L;

        internal static bool AGreatDealBeatsTheShadow(float judged, long earned, float markJudged, long markEarned) =>
            judged > 0f && judged >= markJudged * AGreatDealBeatsTheShadowBy &&
            earned - markEarned >= AGreatDealEarnsTheShadowAtLeast;

        internal static bool AtAGate(bool onTheRoad, bool gatePending, bool cargoSame) =>
            !onTheRoad || gatePending || !cargoSame;

        internal static bool MayTakeUpABuyFrom(bool atAGate, string candidateId, string shownId) =>
            atAGate || (candidateId != null && candidateId == shownId);

        internal const float AWaitingBuyFromBeatsWhatYouHaveBy = 1.5f;

        internal static bool AGreatBuyFromWaits(float waitingRate, float rateYouHave) =>
            waitingRate > 0f && waitingRate > rateYouHave * AWaitingBuyFromBeatsWhatYouHaveBy;

        internal static float ShareTheShelfStillHolds(int planned, int onArrival)
        {
            if (planned <= 0) return 1f;
            if (onArrival <= 0) return 0f;
            return onArrival >= planned ? 1f : (float)onArrival / planned;
        }

        internal static bool TheShelfDroppedIt(bool keptAsScanned, bool keptOnTheShelf) =>
            keptAsScanned && !keptOnTheShelf;

        internal static bool TheFigureOnTheWayInScores(string site, string markedId, string wayInId, long wayInValue) =>
            site != null && site != markedId && site == wayInId && wayInValue > 0L;

        internal static bool TurnedAwayAfterABreak(string brokeOffFrom, string setOffFor) =>
            brokeOffFrom != null && setOffFor != brokeOffFrom;

        internal static bool WalkedInOnTheMark(string walkedInto, string sellMark, string buyMark) =>
            walkedInto != null && (walkedInto == sellMark || walkedInto == buyMark);

        internal static bool HoldsForASecondLook(bool holderPriced, bool afresh, bool cargoSame, int lostAt,
                                                 int hourNow) =>
            holderPriced && !afresh && cargoSame && (lostAt < 0 || lostAt >= hourNow);

        internal static void OweAFairLook(ISet<string> owed, IList<string> compared, string here, string leftOutNow,
                                          bool markMoved)
        {
            if (markMoved) owed.Clear();
            else
                for (int i = 0; compared != null && i < compared.Count; i++)
                    owed.Remove(compared[i]);
            if (here != null) owed.Remove(here);
            if (leftOutNow != null) owed.Add(leftOutNow);
        }

        internal static bool HoldsFor(string markId, string hereId, string walkedIntoId, string markedOnTheWayInId) =>
            markId != null && markId != hereId &&
            !(hereId != null && hereId == walkedIntoId && markedOnTheWayInId == hereId);

        internal static bool WorthSayingAgain(long value, int units, bool held,
                                              long saidValue, int saidUnits, bool saidHeld) =>
            value != saidValue || units != saidUnits || held != saidHeld;

        internal static (List<string> joined, List<string> changed, List<string> gone) WhatMovedOnTheBoard(
            List<(string where, int units, long value)> now,
            IDictionary<string, (string name, int units, long value)> told)
        {
            var joined = new List<string>();
            var changed = new List<string>();
            var gone = new List<string>();
            var still = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; now != null && i < now.Count; i++)
            {
                var (where, units, value) = now[i];
                if (where == null || !still.Add(where)) continue;
                if (told == null || !told.TryGetValue(where, out var was)) joined.Add(where);
                else if (was.units != units || was.value != value) changed.Add(where);
            }
            if (told != null)
                foreach (string where in told.Keys)
                    if (!still.Contains(where)) gone.Add(where);
            gone.Sort(StringComparer.Ordinal);
            return (joined, changed, gone);
        }

        internal static bool OnlyEatenFrom(List<(string good, int amount, bool food)> then,
                                           List<(string good, int amount, bool food)> now)
        {
            if (then == null || now == null) return false;
            var had = new Dictionary<string, (int amount, bool food)>(StringComparer.Ordinal);
            foreach (var (good, amount, food) in then)
            {
                had.TryGetValue(good, out var was);
                had[good] = (was.amount + amount, food);
            }
            var has = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var (good, amount, _) in now)
            {
                has.TryGetValue(good, out int was);
                has[good] = was + amount;
            }
            foreach (var one in has)
            {
                if (!had.TryGetValue(one.Key, out var was)) return false;
                if (was.food ? one.Value > was.amount : one.Value != was.amount) return false;
            }
            foreach (var one in had)
                if (!one.Value.food && !has.ContainsKey(one.Key)) return false;
            return true;
        }

        internal static bool FirstLookStands(string markedAt, string lookingAt,
                                             List<(string good, int amount, bool food)> markedCargo,
                                             List<(string good, int amount, bool food)> cargoNow,
                                             long markedValue) =>
            markedValue > 0L && markedAt != null && markedAt == lookingAt &&
            OnlyEatenFrom(markedCargo, cargoNow);

        internal const int ScanServesHours = 24;

        internal const float LeastGoldKept = 0.9f;

        internal static bool ScanStillServes(int goldThen, int goldNow,
                                             List<(string good, int amount, bool food)> cargoThen,
                                             List<(string good, int amount, bool food)> cargoNow,
                                             int wagesPaid = 0) =>
            OnlyEatenFrom(cargoThen, cargoNow) &&
            (goldThen <= 0 || goldNow >= goldThen * LeastGoldKept || (long)goldThen - goldNow <= wagesPaid);

        internal static int WagesPaidSince(int hoursSince, int dailyWage)
        {
            if (hoursSince <= 0 || dailyWage <= 0) return 0;
            long paid = (long)dailyWage * (((long)hoursSince + 23) / 24);
            return paid > int.MaxValue ? int.MaxValue : (int)paid;
        }

        internal static bool RowStillServes(int ageHours, float rideAtScanDays)
        {
            float ride = float.IsNaN(rideAtScanDays) || float.IsInfinity(rideAtScanDays) || rideAtScanDays < 0f
                ? 0f : rideAtScanDays;
            double limit = ScanServesHours + Math.Ceiling(24d * ride);
            return ageHours >= 0 && ageHours <= limit;
        }

        internal static (string from, string to, float profit, float sold, float days, float rate, int rows) BestPlaceToGo(
            IList<(string from, string to, float profit, float days)> rows,
            IDictionary<string, (float rate, float earned)> soldThere, string shownFrom)
        {
            var order = new List<(string from, string to)>();
            var groups = new Dictionary<(string from, string to), (float profit, float days, int rows)>();
            for (int i = 0; rows != null && i < rows.Count; i++)
            {
                var (from, to, profit, days) = rows[i];
                if (from == null || to == null || !(profit > 0f) || float.IsNaN(days)) continue;
                var key = (from, to);
                if (!groups.TryGetValue(key, out var group))
                {
                    order.Add(key);
                    groups[key] = (profit, days, 1);
                    continue;
                }
                groups[key] = (group.profit + profit, Math.Max(group.days, days), group.rows + 1);
            }
            (string from, string to, float profit, float sold, float days, float rate, int rows) best =
                (null, null, 0f, 0f, 0f, 0f, 0);
            float bar = 0f;
            foreach (var key in order)
            {
                var group = groups[key];
                (float rate, float earned) sold = default;
                if (soldThere != null) soldThere.TryGetValue(key.from, out sold);
                float rate = TradeMath.PerDay((sold.earned > 0f ? sold.earned : 0f) + group.profit, group.days);
                float weighed = TradeMath.RateTheMarkHolds(rate, key.from == shownFrom);
                if (!(weighed > bar)) continue;
                bar = weighed;
                best = (key.from, key.to, group.profit, sold.earned > 0f ? sold.earned : 0f, group.days, rate, group.rows);
            }
            return best;
        }

        internal static bool ShowsTheBuyTown(float buyRate, float sellRate, bool showingBuy)
        {
            if (!(buyRate > 0f)) return false;
            if (!(sellRate > 0f)) return true;
            return showingBuy
                ? !(sellRate > buyRate * TradeMath.TheMarkedTownHoldsBy)
                : buyRate > sellRate * TradeMath.TheMarkedTownHoldsBy;
        }
    }

    internal static class MapButton
    {
        internal static (bool showsMouse, bool takesWheel) LayerTakes(bool windowOpen) => (windowOpen, windowOpen);
    }

    internal sealed class PointerLooks
    {
        internal const int KnownAfter = 10;
        internal const int MostCounted = 1000;

        private readonly Dictionary<int, Dictionary<long, int>> _seen = new Dictionary<int, Dictionary<long, int>>();

        internal static bool Settled(float now, float since, float settle) => now - since >= settle;

        internal void See(int shape, long look, float now, float askedSince, float shownSince, float settle)
        {
            if (!Settled(now, askedSince, settle) || !Settled(now, shownSince, settle) || shownSince < askedSince) return;
            if (!_seen.TryGetValue(shape, out Dictionary<long, int> counts))
                _seen[shape] = counts = new Dictionary<long, int>();
            if (Known(shape, out long known) && known != look) return;
            counts.TryGetValue(look, out int seen);
            if (seen < MostCounted) counts[look] = seen + 1;
        }

        internal bool Known(int shape, out long look)
        {
            look = 0L;
            if (!_seen.TryGetValue(shape, out Dictionary<long, int> counts)) return false;
            int most = 0;
            foreach (KeyValuePair<long, int> one in counts)
                if (one.Value > most)
                {
                    most = one.Value;
                    look = one.Key;
                }
            return most >= KnownAfter;
        }

        internal bool ShapeOf(long look, out int shape)
        {
            foreach (int one in _seen.Keys)
                if (Known(one, out long known) && known == look)
                {
                    shape = one;
                    return true;
                }
            shape = 0;
            return false;
        }
    }

    internal static class PointerHeld
    {
        internal static bool Wrong(bool settled, bool known, long look, long wanted) => settled && known && look != wanted;

        internal static bool Still(long look, long held, bool settled, bool known, long wanted) =>
            look == held && (!settled || !known || look != wanted);
    }

    internal static class Ranks
    {
        internal const int Bands = 5;

        internal static float Of(int at, int count) =>
            count <= 1 || at < 0 ? 0f : (float)at / (count - 1);

        internal static int BandOf(float rank) =>
            rank < 0.2f ? 1 : rank < 0.45f ? 2 : rank < 0.7f ? 3 : rank < 0.85f ? 4 : Bands;
    }

    internal static class Settling
    {
        internal static bool StillHolding(int waitDays, float elapsedDays, out int daysLeft)
        {
            daysLeft = 0;
            if (waitDays <= 0) return false;
            float elapsed = TradeMath.Finite(elapsedDays, float.MaxValue);
            if (elapsed >= waitDays) return false;
            daysLeft = (int)Math.Ceiling(waitDays - (elapsed < 0f ? 0f : elapsed));
            if (daysLeft < 1) daysLeft = 1;
            if (daysLeft > waitDays) daysLeft = waitDays;
            return true;
        }
    }

    internal static class Herding
    {
        internal const int Cushion = 2;

        internal static string Men(int men) => men + (men == 1 ? " man" : " men");

        internal static int MountsNobodyRides(int mounts, int menOnFoot) =>
            Math.Max(0, (mounts < 0 ? 0 : mounts) - (menOnFoot < 0 ? 0 : menOnFoot));

        internal static int DrivenInAll(int herd, int mounts, int menOnFoot) =>
            (herd < 0 ? 0 : herd) + MountsNobodyRides(mounts, menOnFoot);

        internal static bool TheGameCountsItAtOnce(bool livestock, bool ofAQuality) =>
            livestock || !ofAQuality;

        internal const int ItemsAPackAnimalCarries = 10;

        internal static float CargoAHaulAnimalAdds(float packLine, int packAnimals, int averageWeight,
                                                   float addedUp, float capacity)
        {
            float each = packAnimals > 0 && packLine > 0f
                ? packLine / packAnimals
                : (float)ItemsAPackAnimalCarries * averageWeight;
            if (addedUp > 0f && capacity > addedUp) each *= capacity / addedUp;
            return TradeMath.Finite(each, 0f) > 0f ? each : 0f;
        }

        internal static bool AnotherHaulAnimalIsWanted(int hauled, float eachAdds, float cargoShare, float roomLeft,
                                                       float weightToCarry)
        {
            float each = cargoShare > 0f && cargoShare < 1f ? eachAdds * cargoShare : eachAdds;
            if (TradeMath.Finite(each, 0f) <= 0f || TradeMath.Finite(weightToCarry, 0f) <= 0f) return false;
            double room = (double)Math.Max(0, hauled) * each + TradeMath.Finite(roomLeft, 0f);
            return weightToCarry > room;
        }

        internal static int WhatTheNextLoadEarns(IList<(float weight, int price, int earns)> lots, int hauled,
                                                 float eachAdds, float cargoShare, float roomLeft, int budget)
        {
            float each = cargoShare > 0f && cargoShare < 1f ? eachAdds * cargoShare : eachAdds;
            if (lots == null || TradeMath.Finite(each, 0f) <= 0f || budget <= 0) return 0;
            double from = (double)Math.Max(0, hauled) * each + Math.Max(0f, TradeMath.Finite(roomLeft, 0f));
            double to = from + each;
            double at = 0d;
            long spent = 0L, earns = 0L;
            foreach (var (weight, price, unitEarns) in lots)
            {
                double end = at + Math.Max(0f, TradeMath.Finite(weight, 0f));
                if (end > to + LoadSlack) break;
                spent += Math.Max(0, price);
                if (spent > budget) break;
                if (end > from + LoadSlack) earns += Math.Max(0, unitEarns);
                at = end;
            }
            return earns >= int.MaxValue ? int.MaxValue : (int)earns;
        }

        internal static bool ItsLoadPaysForIt(int price, int loadEarns) => price > 0 && loadEarns >= price;

        internal static string WhatIsLeftCannotPayFor(string animal, int price, int left, bool starving) =>
            "the " + Math.Max(0, left) + " gold " +
            (starving ? "your purse holds above what TradeLord holds back"
                      : "left to spend on this visit, within Max spend per visit and what TradeLord holds back,") +
            " cannot pay for " + animal + " at " + price + ", the cheapest it would buy here";

        private const double LoadSlack = 0.001d;

        internal static bool PurseClearsTheFloor(int purse, int floor) => floor <= 0 || purse > floor;

        internal static bool PurseClearsTheFloor(int purse, int floor, bool starving) =>
            starving || PurseClearsTheFloor(purse, floor);

        internal const int ItemsASpareMountCarries = 2;

        internal static float CargoASpareMountAdds(int averageWeight, float addedUp, float capacity)
        {
            float each = (float)ItemsASpareMountCarries * averageWeight;
            if (addedUp > 0f && capacity > addedUp) each *= capacity / addedUp;
            return TradeMath.Finite(each, 0f) > 0f ? each : 0f;
        }

        internal static int HaulAnimalsToSpare(int held, int packAnimals, float packCapacity,
                                               float addedUp, float capacity, float carried)
        {
            if (held <= 0) return 0;
            float room = TradeMath.Finite(capacity - carried, 0f);
            if (room <= 0f) return 0;
            if (packAnimals <= 0 || packCapacity <= 0f) return held;
            float each = packCapacity / packAnimals;
            if (addedUp > 0f && capacity > addedUp) each *= capacity / addedUp;
            double spare = Math.Floor(room / each);
            if (double.IsNaN(spare) || spare <= 0d) return 0;
            return spare >= held ? held : (int)spare;
        }
    }

    internal static class Recent
    {
        internal const int MostKept = 20;

        internal static void Keep<TRecord>(IList<TRecord> held, TRecord one, int most)
        {
            if (held == null || most <= 0) return;
            held.Insert(0, one);
            while (held.Count > most) held.RemoveAt(held.Count - 1);
        }

        internal static string Coins(int gold) => gold > 0 ? "+" + gold : gold.ToString();

        internal static int DaysAgo(float then, float now)
        {
            float gap = TradeMath.Finite(now - then, 0f);
            if (gap <= 0f) return 0;
            return (int)gap;
        }
    }

    internal static class Screens
    {
        internal const string Family = "MCMv";

        internal static string Named(int generation) => Family + generation;

        internal static string GenerationOf(string assemblyName)
        {
            string name = assemblyName ?? "";
            if (!name.StartsWith(Family, StringComparison.OrdinalIgnoreCase)) return null;
            int end = Family.Length;
            while (end < name.Length && char.IsDigit(name[end])) end++;
            return end > Family.Length ? name.Substring(0, end) : null;
        }

        internal static string Which(IEnumerable<string> loaded, string wanted)
        {
            if (loaded == null) return null;
            string other = null;
            foreach (string assemblyName in loaded)
            {
                string generation = GenerationOf(assemblyName);
                if (generation == null) continue;
                if (string.Equals(generation, wanted, StringComparison.OrdinalIgnoreCase))
                    return generation;
                if (other == null) other = generation;
            }
            return other;
        }
    }

    internal static class Eating
    {
        internal static List<(int back, int take)> YourOwnFirst(IList<(int before, int after, int traded)> lines)
        {
            var swaps = new List<(int back, int take)>();
            if (lines == null) return swaps;
            int n = lines.Count;
            var own = new int[n];
            var tradeEaten = new int[n];
            for (int i = 0; i < n; i++)
            {
                int before = Math.Max(0, lines[i].before);
                int traded = Math.Min(Math.Max(0, lines[i].traded), before);
                int ownBefore = before - traded;
                int eaten = Math.Max(0, before - Math.Max(0, lines[i].after));
                int ownEaten = Math.Min(eaten, ownBefore);
                tradeEaten[i] = eaten - ownEaten;
                own[i] = ownBefore - ownEaten;
            }
            for (int i = 0; i < n; i++)
                while (tradeEaten[i] > 0)
                {
                    int take = -1;
                    for (int j = 0; j < n; j++)
                        if (j != i && own[j] > 0 && (take < 0 || own[j] > own[take])) take = j;
                    if (take < 0) return swaps;
                    swaps.Add((i, take));
                    own[take]--;
                    tradeEaten[i]--;
                }
            return swaps;
        }
    }

    internal static class ProfitMark
    {
        internal const string Style = "TradeLord.Profit";

        internal const string ChatBrush = "ChatLog.Text";

        internal const string Coin = "<img src=\"General\\Icons\\Coin@2x\" extend=\"6\">";

        internal static string Shown(int profit, bool styled) =>
            (styled ? "<span style=\"" + Style + "\">" + profit + "</span>" : profit.ToString()) + Coin;

        internal const string XpStyle = "TradeLord.TradeXp";

        internal static string XpShown(string said, string gained, bool styled)
        {
            if (!styled || string.IsNullOrEmpty(said)) return said ?? "";
            int at = string.IsNullOrEmpty(gained) ? -1 : said.IndexOf(gained, System.StringComparison.Ordinal);
            if (at >= 0)
                return said.Substring(0, at) + "<span style=\"" + XpStyle + "\">" + gained + "</span>" +
                       said.Substring(at + gained.Length);
            string words = said.TrimStart();
            if (words.Length == 0) return said;
            return said.Substring(0, said.Length - words.Length) + "<span style=\"" + XpStyle + "\">" + words + "</span>";
        }
    }

    internal static class GameNews
    {
        internal const char Named = '\u0001';
        internal const char Counted = '\u0002';
        internal const int ShortestName = 3;

        internal const float QuietFor = 1.5f;

        internal const float HeldAtMost = 4f;

        internal static bool StillHeld(float since, float last, float now, bool clockMoved) =>
            clockMoved && now >= since && now >= last && now - last < QuietFor && now - since < HeldAtMost;

        private static readonly System.Text.RegularExpressions.Regex Link =
            new System.Text.RegularExpressions.Regex("<a\\b[^>]*>.*?</a>",
                System.Text.RegularExpressions.RegexOptions.Singleline);

        private static readonly System.Text.RegularExpressions.Regex Tag =
            new System.Text.RegularExpressions.Regex("<[^>]+>");

        private static readonly System.Text.RegularExpressions.Regex Number =
            new System.Text.RegularExpressions.Regex("\\d+(?:[.,]\\d+)*");

        private static readonly System.Text.RegularExpressions.Regex Owned =
            new System.Text.RegularExpressions.Regex("\u0001(?:['\u2019]s|['\u2019])(?![\\p{L}\\p{N}])");

        private static readonly System.Text.RegularExpressions.Regex Spaces =
            new System.Text.RegularExpressions.Regex("\\s+");

        private static readonly System.Text.RegularExpressions.Regex CoinIcon =
            new System.Text.RegularExpressions.Regex("<img\\b[^>]*Coin[^>]*>",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        internal static string Readable(string said)
        {
            if (string.IsNullOrEmpty(said)) return said ?? "";
            string text = CoinIcon.Replace(said, " denars");
            text = Tag.Replace(text, "");
            return Spaces.Replace(text, " ").Trim();
        }

        internal static string Shape(string said, IList<string> namesLongestFirst)
        {
            if (string.IsNullOrEmpty(said)) return "";
            string shape = Link.Replace(said, Named.ToString());
            shape = Tag.Replace(shape, "");
            for (int i = 0; namesLongestFirst != null && i < namesLongestFirst.Count; i++)
                shape = Unnamed(shape, namesLongestFirst[i]);
            shape = Owned.Replace(shape, Named.ToString());
            shape = Number.Replace(shape, Counted.ToString());
            return Spaces.Replace(shape, " ").Trim();
        }

        private static string Unnamed(string text, string name)
        {
            if (string.IsNullOrEmpty(name) || name.Length < ShortestName) return text;
            int at = text.IndexOf(name, StringComparison.Ordinal);
            if (at < 0) return text;
            var kept = new System.Text.StringBuilder(text.Length);
            int from = 0;
            while (at >= 0)
            {
                int end = at + name.Length;
                bool whole = (at == 0 || !char.IsLetterOrDigit(text[at - 1])) &&
                             (end == text.Length || !char.IsLetterOrDigit(text[end]));
                kept.Append(text, from, at - from).Append(whole ? Named.ToString() : name);
                from = end;
                at = text.IndexOf(name, from, StringComparison.Ordinal);
            }
            return kept.Append(text, from, text.Length - from).ToString();
        }

        internal static string WithMore(string said, string more)
        {
            if (string.IsNullOrEmpty(more)) return said ?? "";
            if (string.IsNullOrEmpty(said)) return more.Trim();
            string trimmed = said.TrimEnd();
            char last = trimmed.Length == 0 ? ' ' : trimmed[trimmed.Length - 1];
            return last == '.' || last == '!' || last == '\u3002' || last == '\uff01'
                ? trimmed.Substring(0, trimmed.Length - 1) + more + last
                : trimmed + more;
        }
    }

    internal static class Tallies
    {
        internal static string Of(int applied, IList<string> refused)
        {
            int turned = refused == null ? 0 : refused.Count;
            if (applied < 0) applied = 0;
            string said = "patches " + applied + "/" + (applied + turned) + " applied";
            return turned == 0 ? said : said + ", " + string.Join(", ", ToArray(refused)) + " refused";
        }

        private static string[] ToArray(IList<string> refused)
        {
            var named = new string[refused.Count];
            for (int i = 0; i < refused.Count; i++) named[i] = refused[i] ?? "";
            return named;
        }
    }

    internal static class TradeRules
    {
        internal static bool Listed(ItemList list, in Good good) =>
            !list.Empty &&
            (list.HasId(good.Id) || (good.Name != null && list.HasName(good.Name)));

        internal static int PolicyFor(in Good good, Options s)
        {
            if (good.IsSmithingMaterial) return s.CraftingPolicy;
            if (good.HasHorse) return s.LivestockPolicy;
            if (good.IsFood) return s.FoodPolicy;
            return Options.PolicyBuySell;
        }

        internal static int DrawKeepBack(int available, int held, out bool any)
        {
            any = held > 0;
            return any ? Math.Min(available, held) : 0;
        }

        internal const int RankLivestock = 0;
        internal const int RankPlainMount = 1;
        internal const int RankHaulAnimal = 2;
        internal const int RankPrizeMount = 3;
        internal const int RankNotAnAnimal = -1;

        internal struct Ration
        {
            internal Good Good;
            internal int Amount;
            internal int Traded;
        }

        private static int YourOwn(in Ration held) =>
            held.Traded <= 0 ? held.Amount : held.Traded >= held.Amount ? 0 : held.Amount - held.Traded;

        internal static int FoodValue(in Good good)
        {
            if (good.Id == null || good.HasHorse) return 0;
            return good.IsFood ? 1 : 0;
        }

        internal static bool IsStorableFood(in Good good) =>
            good.Id != null && good.IsFood && !good.HasHorse;

        internal static int StillCarried(IDictionary<string, int> soldAlready, string id, int amount)
        {
            if (soldAlready == null || !soldAlready.TryGetValue(id, out int gone) || gone <= 0)
                return amount;
            int taken = Math.Min(gone, amount);
            soldAlready[id] = gone - taken;
            return amount - taken;
        }

        private static float CostPerFood(in Ration held) =>
            (float)held.Good.Value / FoodValue(held.Good);

        internal static Dictionary<string, int> FoodKeep(List<Ration> carried, float perDay, Options s)
        {
            var keep = new Dictionary<string, int>(StringComparer.Ordinal);
            int variety = s.KeepEveryFoodKind ? s.KeepPerFoodKind : 0;
            if (s.KeepFoodDays <= 0 || carried == null) return keep;
            if (!(perDay > 0f)) perDay = 1f;
            int reserve = (int)Math.Ceiling(perDay * s.KeepFoodDays);

            var food = new List<Ration>();
            var at = new Dictionary<string, int>(StringComparer.Ordinal);
            for (int i = 0; i < carried.Count; i++)
            {
                Ration held = carried[i];
                if (held.Amount <= 0 || FoodValue(held.Good) <= 0 ||
                    Listed(s.AlwaysSet, held.Good)) continue;
                if (at.TryGetValue(held.Good.Id, out int seen))
                {
                    Ration had = food[seen];
                    had.Amount += held.Amount;
                    had.Traded += held.Traded;
                    if (had.Traded > had.Amount) had.Traded = had.Amount;
                    food[seen] = had;
                    continue;
                }
                at[held.Good.Id] = food.Count;
                food.Add(held);
            }

            food.Sort((x, y) => CostPerFood(x).CompareTo(CostPerFood(y)));

            if (variety > 0)
                foreach (Ration held in food)
                {
                    int floor = Math.Min(YourOwn(held), variety);
                    keep.TryGetValue(held.Good.Id, out int had);
                    if (floor <= had) continue;
                    reserve -= (floor - had) * FoodValue(held.Good);
                    keep[held.Good.Id] = floor;
                }

            foreach (bool traded in new[] { false, true })
                foreach (Ration held in food)
                {
                    if (reserve <= 0) break;
                    int perUnit = FoodValue(held.Good);
                    keep.TryGetValue(held.Good.Id, out int had);
                    int upTo = traded ? held.Amount : YourOwn(held);
                    if (had >= upTo) continue;
                    int take = Math.Min(upTo - had, (reserve + perUnit - 1) / perUnit);
                    reserve -= take * perUnit;
                    keep[held.Good.Id] = had + take;
                }
            return keep;
        }

        internal static Dictionary<string, int> LivestockKeep(List<Ration> carried, int wanted)
        {
            var keep = new Dictionary<string, int>(StringComparer.Ordinal);
            if (carried == null) return keep;
            for (int i = 0; i < carried.Count && wanted > 0; i++)
            {
                Ration held = carried[i];
                if (held.Amount <= 0 || !held.Good.IsLivestock) continue;
                int take = Math.Min(held.Amount, wanted);
                keep.TryGetValue(held.Good.Id, out int had);
                keep[held.Good.Id] = had + take;
                wanted -= take;
            }
            return keep;
        }

        internal static int HerdShedRank(in Good good)
        {
            if (good.IsLivestock) return RankLivestock;
            if (good.IsSpareMount) return good.IsPrizeMount ? RankPrizeMount : RankPlainMount;
            if (good.IsHaulAnimal) return RankHaulAnimal;
            return RankNotAnAnimal;
        }

        internal static string AnimalGroup(in Good good)
        {
            if (!good.HasHorse) return null;
            if (good.IsHaulAnimal) return "a haul animal";
            if (good.IsSpareMount) return "a mount";
            if (good.IsLivestock) return "livestock";
            return "an animal TradeLord treats as ordinary cargo";
        }

        internal static bool InputsHeld(IList<(string category, int needed)> inputs,
                                       IDictionary<string, int> held)
        {
            if (inputs == null || inputs.Count == 0) return false;
            for (int i = 0; i < inputs.Count; i++)
            {
                var (category, needed) = inputs[i];
                if (category == null) return false;
                held.TryGetValue(category, out int have);
                if (have < needed) return false;
            }
            return true;
        }

        internal static int RunsSoonest(IList<(bool ready, float progress)> productions)
        {
            int pick = -1;
            float furthest = -1f;
            if (productions == null) return -1;
            for (int i = 0; i < productions.Count; i++)
            {
                var (ready, progress) = productions[i];
                if (!ready || progress <= furthest) continue;
                furthest = progress;
                pick = i;
            }
            return pick;
        }

        internal static bool StagesTheDeal(Options s) =>
            s != null && s.StagedTrading && !s.SimulationMode;

        internal static bool ResaleAllowed(in Good good, Options s) =>
            Listed(s.AlwaysSet, good) || TradeMath.PolicyAllows(PolicyFor(good, s), buying: false);

        internal static bool MayBuy<TGame>(in Good good, bool toFeed, Options s, TGame game,
                                           out Block why, bool wholeOffer = false)
            where TGame : struct, IWhatTheGameSays
        {
            why = Block.None;
            if (good.Id == null || good.NotMerchandise) { why = Block.NotMerchandise; return false; }
            if (Listed(s.NeverSet, good) || Listed(s.NeverBuySet, good))
            { why = Block.NeverList; return false; }
            if (game.Locked()) { why = Block.Locked; return false; }

            bool always = Listed(s.AlwaysBuySet, good);
            if (!always && !toFeed && s.NeverBuyGrain && good.IsGrain && !wholeOffer)
            { why = Block.GrainSwitch; return false; }
            if (!always && !toFeed && !TradeMath.PolicyAllows(PolicyFor(good, s), buying: true))
            { why = Block.CategoryPolicy; return false; }
            if (good.HasHorse)
            {
                if (good.IsLivestock) return true;
                why = Block.MountOrHaulAnimal;
                return false;
            }
            if (good.IsTradeGood) return true;
            if (wholeOffer && TakenAsLoot(good, s)) return true;
            why = Block.NotTradable;
            return false;
        }

        internal static bool MayHaul<TGame>(in Good good, Options s, TGame game)
            where TGame : struct, IWhatTheGameSays
        {
            if (good.Id == null || !good.IsHaulAnimal || good.NotMerchandise) return false;
            if (Listed(s.NeverSet, good) || Listed(s.NeverBuySet, good)) return false;
            return !game.Locked();
        }

        internal static bool MayShedForHerd<TGame>(in Good good, bool questItem, Options s, TGame game)
            where TGame : struct, IWhatTheGameSays
        {
            if (good.Id == null || !good.HasHorse || good.NotMerchandise || questItem) return false;
            if (Listed(s.NeverSet, good)) return false;
            if (s.ProtectSpecial && (good.IsUnique || good.IsCraftedByPlayer)) return false;
            return !game.Locked();
        }

        internal static Block WhatCapsAGood(in Good good, int price,
                                            (int count, int spent) taken, int held, float shareCap,
                                            Options s)
        {
            if (s.BuyCapPerItem > 0 && taken.count >= s.BuyCapPerItem) return Block.ItemCountCap;
            if (s.BuyValueCapPerItem > 0 && taken.spent + price > s.BuyValueCapPerItem) return Block.ItemValueCap;
            if (s.MaxHeldPerItem > 0 && held >= s.MaxHeldPerItem) return Block.HeldEnough;
            if (shareCap > 0f && (held + 1) * good.Weight > shareCap) return Block.HeldEnough;
            return Block.None;
        }

        internal static int UnitsTheCapsAllow(in Good good, int price, (int count, int spent) taken, int held,
                                              float shareCap, Options s)
        {
            long most = int.MaxValue;
            if (s.BuyCapPerItem > 0) most = Math.Min(most, (long)s.BuyCapPerItem - taken.count);
            if (s.BuyValueCapPerItem > 0 && price > 0)
                most = Math.Min(most, ((long)s.BuyValueCapPerItem - taken.spent) / price);
            if (s.MaxHeldPerItem > 0) most = Math.Min(most, (long)s.MaxHeldPerItem - held);
            if (shareCap > 0f && good.Weight > 0f)
                most = Math.Min(most, (long)Math.Floor(shareCap / good.Weight) - held);
            return most <= 0 ? 0 : (int)most;
        }

        internal static int UnitsAPlanMayTake(in Good good, int price, (int count, int spent) taken, int held,
                                              float shareCap, int herdRoom, int stock, Options s)
        {
            int most = UnitsTheCapsAllow(good, price, taken, held, shareCap, s);
            if (good.IsLivestock) most = Math.Min(most, Math.Max(0, herdRoom));
            return Math.Min(most, Math.Max(0, stock));
        }

        internal static int HighestPriceThatSellsOn(int sellOn, float safety, float margin)
        {
            if (sellOn <= 0) return 0;
            float realizable = TradeMath.Realizable(sellOn, safety);
            return TradeMath.MostThatHolds(sellOn, price => price == 0 || TradeMath.BuyAcceptable(price, realizable, margin));
        }

        internal static bool AHungryPartyMayPay(int price, int ceiling, int sellsOnUpTo) =>
            price > 0 && (price <= ceiling || price <= sellsOnUpTo);

        internal static Block WhatStopsBuying(in Good good, int price, int budget,
                                              (int count, int spent) taken, int held, float shareCap,
                                              bool livestock, int herdRoom, bool lastInVillage, Options s)
        {
            if (price > budget) return Block.BudgetSpent;
            Block capped = WhatCapsAGood(good, price, taken, held, shareCap, s);
            if (capped != Block.None) return capped;
            if (livestock && herdRoom <= 0) return Block.HerdFull;
            if (lastInVillage) return Block.VillageLastUnit;
            return Block.None;
        }

        internal static bool NoRoomForOneMore(in Good good, float roomLeft) =>
            good.Weight > 0.01f && good.Weight > roomLeft;

        internal static bool TradedAsMerchandise(in Good good) =>
            good.IsTradeGood || good.IsLivestock;

        internal static int BestMarketFloor(int elsewhere, float tolerance) =>
            (int)(elsewhere * tolerance);

        internal static bool BelowTheBestMarket(int price, int holdFloor) => price < holdFloor;

        internal static bool HeldForTheMark(int price, int floor, int boughtLeft, int holdFor) =>
            floor > 0 && boughtLeft > 0 && boughtLeft <= holdFor && BelowTheBestMarket(price, floor);

        internal static bool KeptForTheMark(int price, int[] rungs, int boughtLeft, float share) =>
            rungs != null && HeldForTheMark(price, FloorForTheLast(rungs, boughtLeft, share), boughtLeft, rungs.Length);

        internal static int FloorForTheLast(int[] rungs, int boughtLeft, float share) =>
            rungs == null || boughtLeft <= 0 || boughtLeft > rungs.Length
                ? 0 : BestMarketFloor(rungs[boughtLeft - 1], share);

        internal static int[] PastTheFirst(int[] ladder, int skipped)
        {
            if (ladder == null || skipped >= ladder.Length) return new int[0];
            if (skipped <= 0) return ladder;
            var rest = new int[ladder.Length - skipped];
            Array.Copy(ladder, skipped, rest, 0, rest.Length);
            return rest;
        }

        internal static int[] WhatSellsHere(Func<int, int> priceAt, int units, int paid, float margin, ref int till)
        {
            if (priceAt == null || units <= 0) return new int[0];
            var sold = new int[units];
            int count = 0;
            for (int u = 0; u < units; u++)
            {
                int price = priceAt(u);
                if (price <= 0 || !TradeMath.ProfitAcceptable(paid, price, margin) || price > till) break;
                till -= price;
                sold[count++] = price;
            }
            Array.Resize(ref sold, count);
            return sold;
        }

        internal static int[] WhatSellsHere(Func<int, int> priceAt, int units, TradeMath.DearFirst walk, float margin,
                                            ref int till)
        {
            if (priceAt == null || units <= 0) return new int[0];
            var sold = new int[units];
            int count = 0;
            for (int u = 0; u < units; u++)
            {
                int price = priceAt(u);
                if (price <= 0 || !walk.Clears(price, margin) || price > till) break;
                walk.Took();
                till -= price;
                sold[count++] = price;
            }
            Array.Resize(ref sold, count);
            return sold;
        }

        internal static int[] WhatTheWalkTakes(int[] rungs, TradeMath.DearFirst walk, float margin)
        {
            if (rungs == null) return new int[0];
            int count = 0;
            while (count < rungs.Length && rungs[count] > 0 && walk.Clears(rungs[count], margin))
            {
                walk.Took();
                count++;
            }
            if (count == rungs.Length) return rungs;
            var taken = new int[count];
            Array.Copy(rungs, taken, count);
            return taken;
        }

        internal static int[] SharePurse(int purse, int[][] rungs, int[][] here, int[] bought, float share)
        {
            int goods = rungs == null ? 0 : rungs.Length;
            var kept = new int[goods];
            if (purse <= 0 || share <= 0f) return kept;
            var asks = new List<(double ratio, int good, int unit)>();
            for (int g = 0; g < goods; g++)
            {
                int[] ladder = rungs[g];
                if (ladder == null) continue;
                int[] sells = here != null && g < here.Length ? here[g] : null;
                int units = bought != null && g < bought.Length ? bought[g] : 0;
                for (int u = 0; u < ladder.Length; u++)
                {
                    if (ladder[u] <= 0) break;
                    int last = units - u - 1;
                    int price = sells != null && last >= 0 && last < sells.Length ? sells[last] : 0;
                    asks.Add(((double)price / ladder[u], g, u));
                }
            }
            asks.Sort((x, y) => x.ratio != y.ratio ? x.ratio.CompareTo(y.ratio)
                              : x.good != y.good ? x.good.CompareTo(y.good)
                              : x.unit.CompareTo(y.unit));
            long left = purse;
            var shut = new bool[goods];
            foreach (var (_, g, u) in asks)
            {
                if (shut[g] || u != kept[g]) continue;
                if (rungs[g][u] > left) { shut[g] = true; continue; }
                left -= rungs[g][u];
                kept[g]++;
            }
            return kept;
        }

        internal static bool HoldForTheSellAt(bool sellAtInReach, bool markInReach, long sellAtPays, long markPays) =>
            sellAtInReach && (!markInReach || markPays <= sellAtPays);

        internal static string WhyNothingWasHeld(NoHold why)
        {
            switch (why)
            {
                case NoHold.MarkedMarket:
                    return ", in the marked market, with no Sell At of its own for Hold cargo for the best market to keep it for";
                case NoHold.ItsSellAt:
                    return ", in the Sell At it was bought for, where Hold cargo for the best market holds nothing back";
                case NoHold.OutOfReach:
                    return ", with the market Hold cargo for the best market would keep it for past your travel ceilings, out of gold or closed to you";
                default:
                    return ", with no Sell At or marked market for Hold cargo for the best market to keep it for";
            }
        }

        internal static int[] SharePurses(int[] purses, int[] heldFor, int[][] rungs, int[][] here, int[] bought,
                                          float share)
        {
            int goods = rungs == null ? 0 : rungs.Length;
            var kept = new int[goods];
            var done = new bool[goods];
            for (int g = 0; g < goods; g++)
            {
                if (done[g] || heldFor == null || g >= heldFor.Length || heldFor[g] < 0) continue;
                var theirs = new int[goods][];
                for (int o = g; o < goods && o < heldFor.Length; o++)
                {
                    if (heldFor[o] != heldFor[g]) continue;
                    theirs[o] = rungs[o];
                    done[o] = true;
                }
                int purse = purses != null && g < purses.Length ? purses[g] : 0;
                int[] shared = SharePurse(purse, theirs, here, bought, share);
                for (int o = g; o < goods; o++)
                    if (theirs[o] != null) kept[o] = shared[o];
            }
            return kept;
        }

        internal const int VillageLastCoin = 1;

        internal static int WhatTheTillCanPay(int till, bool village) =>
            Math.Max(0, village ? till - VillageLastCoin : till);

        internal static bool TheBuyerCouldNotPay(int drawnSoFar, int till) =>
            till > 0 && drawnSoFar > till;

        internal static int WhatTheBuyerPays(int drawnBefore, int drawnAfter, int till)
        {
            int reach = till > 0 && drawnAfter > till ? till : drawnAfter;
            return Math.Max(0, reach - drawnBefore);
        }

        internal static int OwedToThePurse(int paid, int before, int after) =>
            (int)Math.Max(0L, Math.Min(paid, paid - ((long)after - before)));

        internal const int VillagePurse = 1000;

        internal static int PutBackIntoAnEmptyPurse(int gold) =>
            gold <= 0 ? VillagePurse - gold : 0;

        internal static bool WorthIsWhatYouPaid(in Good good, int paid) =>
            paid > 0 || !TradedAsMerchandise(good);

        internal static int WorthToBeat(in Good good, int paid, int unpaidWorth) =>
            WorthIsWhatYouPaid(good, paid) ? paid : unpaidWorth;

        internal static bool TakenAsLoot(in Good good, Options s) =>
            good.Id != null && !good.IsTradeGood && !good.HasHorse &&
            s.MaxLootTier > 0 && !good.IsFood && !good.IsAnimal && !good.IsMountable &&
            good.Tier + 1 <= s.MaxLootTier;

        internal static SellVerdict MaySell<TGame>(in Good good, int amount, in SellFacts facts,
                                                   Options s, TGame game)
            where TGame : struct, IWhatTheGameSays
        {
            SellVerdict said = default(SellVerdict);

            if (good.Id == null || good.NotMerchandise || facts.QuestItem)
            { said.Why = Block.NotMerchandise; return said; }
            if (Listed(s.NeverSet, good)) { said.Why = Block.NeverList; return said; }

            if (game.Locked()) { said.Why = Block.Locked; return said; }
            int promised = DrawKeepBack(amount, facts.AwaitedHeld, out bool owed);
            if (owed)
            {
                said.DrewAwaited = promised;
                said.KeepCount = promised;
                if (amount <= said.KeepCount) { said.Why = Block.QuestGoods; return said; }
            }
            if (Listed(s.AlwaysSet, good)) { said.Allowed = true; return said; }
            if (!TradeMath.PolicyAllows(PolicyFor(good, s), buying: false))
            { said.Why = Block.CategoryPolicy; return said; }

            bool livestock = good.HasHorse;
            if (livestock && (good.IsHaulAnimal || good.IsSpareMount))
            { said.Why = Block.MountOrHaulAnimal; return said; }
            if (livestock && !facts.QuestsReadable) { said.Why = Block.QuestGoods; return said; }
            if (s.ProtectSpecial && (good.IsUnique || good.IsCraftedByPlayer))
            { said.Why = Block.Protected; return said; }
            if (!livestock && s.KeepSmeltableWeapons != Options.SmeltSellThem && game.Smeltable() &&
                (s.KeepSmeltableWeapons == Options.SmeltKeepAll || !game.PartsAllLearned()))
            { said.Why = Block.Smeltable; return said; }

            bool sellable = livestock || good.IsTradeGood ||
                (s.MaxLootTier > 0 && !good.IsFood && !good.IsAnimal && !good.IsMountable &&
                 good.Tier + 1 <= s.MaxLootTier);
            if (!sellable) { said.Why = Block.NotTradable; return said; }

            int reserved = DrawKeepBack(amount - said.KeepCount, facts.FoodHeld, out bool fed);
            if (fed)
            {
                said.DrewFood = reserved;
                said.KeepCount += reserved;
                if (amount <= said.KeepCount) { said.Why = Block.FoodReserve; return said; }
            }

            said.Allowed = true;
            return said;
        }
    }

    public static class Deals
    {
        public const int Slack = 2;

        public static int UnitsMoved(int amount, int gold, int price)
        {
            if (amount > 0) return amount;
            if (price > 0 && gold > 0) return Math.Max(1, gold / price);
            return gold > 0 ? 1 : 0;
        }

        public static string ToYourPurse(long purse) =>
            purse > 0L ? "puts " + purse + " gold into your purse"
            : purse < 0L ? "takes " + (-purse) + " gold out of your purse"
            : "leaves your purse where it is";

        public static bool AddsUp(int reckonedNet, int purseMoved) =>
            Math.Abs((long)reckonedNet - purseMoved) <= Slack + Math.Abs((long)purseMoved) / 100L;

        public static int NoMoreThanTheSale(int profit, int gained)
        {
            if (gained <= 0) return 0;
            return profit > gained ? gained : profit;
        }
    }

    public static class Holdings
    {
        public static int WorkshopsYouMayOwn(int gameSays, int youAsked)
        {
            if (youAsked <= 0) return gameSays;
            return youAsked;
        }

        public static int WorkshopsYouMayOwn(int gameSays, int youAsked, bool roomKept)
        {
            int mayOwn = WorkshopsYouMayOwn(gameSays, youAsked);
            return roomKept || mayOwn <= gameSays ? mayOwn : gameSays;
        }

        public const int TradeSkillPerWorkshop = 25;

        public static int WorkshopsYouEarn(int gameSays, int youAsked, int tradeSkill)
        {
            int ceiling = WorkshopsYouMayOwn(gameSays, youAsked);
            int earned = gameSays + (tradeSkill > 0 ? tradeSkill / TradeSkillPerWorkshop : 0);
            return earned < ceiling ? earned : ceiling;
        }

        public static bool TheTradeSkillHoldsYouBack(bool earning, int mayOwn, int youAsked) =>
            earning && mayOwn < youAsked;

        public const int MostWorkshopsYouMayAskFor = 200;

        public static int WorkshopRecordsToKeep(int gameSays) =>
            gameSays > MostWorkshopsYouMayAskFor ? gameSays : MostWorkshopsYouMayAskFor;

        public static bool RoomForOneMore(int owned, int mayOwn) => owned < mayOwn;

        public static long WorthOfAStack(int valueEach, int amount) =>
            valueEach > 0 && amount > 0 ? (long)valueEach * amount : 0L;

        public static long NetWorth(long gold, long cargo) => gold + (cargo > 0L ? cargo : 0L);

        public static int StillOwedForTheWorkshop(int cost, int paid) =>
            cost <= 0 || paid > 0 ? 0 : cost;

        public static bool TheGameIsAskingAboutYou(int askedAboutTier, int yourTier,
                                                   bool whileYouBuy) =>
            whileYouBuy && yourTier >= 0 && askedAboutTier == yourTier;

        public static bool TheGameIsWeighingYourNextTier(int askedAboutTier, int yourTier,
                                                         bool whileYouLookAhead) =>
            whileYouLookAhead && yourTier >= 0 &&
            (askedAboutTier == yourTier || askedAboutTier == yourTier + 1);

        public static bool DipsIntoWhatYouHoldBack(int cost, int purse, int heldBack) =>
            cost > 0 && heldBack > 0 && purse - cost < heldBack;

        public const int NeverPaysBack = int.MaxValue;

        public const float PaidOutInFull = 1f;

        public static int DaysToPayBack(int cost, int aDay, float smoothing)
        {
            if (cost <= 0) return 0;
            if (aDay <= 0) return NeverPaysBack;
            double plain = Math.Ceiling((double)cost / aDay);
            if (plain >= NeverPaysBack) return NeverPaysBack;
            double kept = TradeMath.Finite(smoothing, PaidOutInFull);
            if (kept <= PaidOutInFull) return (int)plain;
            double lost = kept - 1d;
            double left = lost / kept;
            long low = (long)plain;
            long high = (long)Math.Ceiling(Math.Min(plain + lost, NeverPaysBack));
            while (low < high)
            {
                long mid = low + (high - low) / 2;
                if (PaidBy(aDay, mid, lost, left) >= cost) high = mid; else low = mid + 1;
            }
            return low >= NeverPaysBack ? NeverPaysBack : (int)low;
        }

        public static double PaidBy(int aDay, long days, double lost, double left) =>
            days <= 0L ? 0d : (double)aDay * (days - lost * (1d - Math.Pow(left, days)));

        public static int SoonestToPayBackFirst((int cost, int aDay) x, (int cost, int aDay) y)
        {
            bool xPays = x.aDay > 0, yPays = y.aDay > 0;
            if (xPays != yPays) return xPays ? -1 : 1;
            if (!xPays) return x.cost.CompareTo(y.cost);
            int soonest = ((double)x.cost / x.aDay).CompareTo((double)y.cost / y.aDay);
            return soonest != 0 ? soonest : y.aDay.CompareTo(x.aDay);
        }
    }
}
