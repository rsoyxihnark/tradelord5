using System.Collections.Generic;
using System.Globalization;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TradeLord
{
    internal sealed class Paying
    {
        private readonly List<int> _rungs = new List<int>();
        private readonly Settlement _site;
        private readonly SettlementComponent _market;
        private readonly EquipmentElement _el;
        private readonly MobileParty _party;
        private readonly float _ride;
        private Ladder _walk;
        private int _flat;
        private int _landed;
        private bool _asked;

        internal Paying(Settlement site, SettlementComponent market, EquipmentElement el,
                        MobileParty party, float ride)
        {
            _site = site;
            _market = market;
            _el = el;
            _party = party;
            _ride = ride;
        }

        internal int Today => _flat;

        internal bool OnItsWay => _landed != 0;

        internal int At(int taken)
        {
            while (_rungs.Count <= taken) _rungs.Add(Next());
            return _rungs[taken];
        }

        private int Next()
        {
            if (!_asked)
            {
                _asked = true;
                _flat = Options.Current.Omniscient
                    ? Priced.At(_market, _el, _party, true)
                    : LedgerBehavior.Instance?.SeenSellPrice(_el, _site) ?? 0;
                int landed = _el.Item == null || _flat <= 0
                    ? 0 : Forecast.WorthShiftAsItHasHeld(_site, _el.Item, _ride);
                _landed = landed;
                Ladder walk = _el.Item == null || _flat <= 0
                    ? null : Bulk.AsItLands(_site, _el, true, _flat, landed);
                _walk = walk != null && (walk.Walkable || landed != 0) ? walk : null;
            }
            return _walk != null ? _walk.At(_rungs.Count) : _flat;
        }
    }

    internal struct Buyer
    {
        internal Settlement Town;
        internal float Days;
        internal int Purse;
        internal int First;
        internal long Total;
        internal float Score;
        internal Paying Pays;
    }

    internal struct Buyers
    {
        internal Buyer Best;
        internal Buyer Next;

        internal Buyer Besides(Settlement here) => Best.Town != null && Best.Town == here ? Next : Best;
    }

    internal static class Marker
    {
        private static Settlement _tracked;

        private static Settlement _picked;

        private static Settlement _buyMark;

        private static readonly HashSet<string> _owedAFairLook = new HashSet<string>(System.StringComparer.Ordinal);

        private sealed class Meant
        {
            internal ItemObject Item;
            internal string To;
            internal int Units;
            internal int ProfitEach;
            internal int Price;
            internal int Shelf;
            internal int Landed;
            internal float Days;
            internal float AtHours;
        }

        private static readonly Dictionary<string, Meant> _intended =
            new Dictionary<string, Meant>(System.StringComparer.Ordinal);

        private static readonly Dictionary<string, Meant> _laidOutFor =
            new Dictionary<string, Meant>(System.StringComparer.Ordinal);

        internal static void Intend(ItemObject item, TradeRoute row, int units, bool laidOut)
        {
            if (item == null || row?.To == null || units <= 0) return;
            var into = laidOut ? _laidOutFor : _intended;
            into.TryGetValue(item.StringId, out Meant was);
            into[item.StringId] = new Meant
            {
                Item = item, To = row.To.StringId,
                Units = (was != null && was.To == row.To.StringId ? was.Units : 0) + units,
                ProfitEach = TradeMath.PerUnit(row.TotalProfit, row.Quantity), Price = row.SellPrice,
                Shelf = LedgerBehavior.StockOf(row.To, item), Landed = row.Leg?.LandedAtSell ?? 0,
                Days = row.TravelDays, AtHours = (float)CampaignTime.Now.ToHours
            };
        }

        internal static void TheLaidOutBuyWasTaken(ItemObject item, int units)
        {
            if (item == null || units <= 0 || !_laidOutFor.TryGetValue(item.StringId, out Meant meant)) return;
            _laidOutFor.Remove(item.StringId);
            _intended.TryGetValue(item.StringId, out Meant was);
            meant.Units = System.Math.Min(units, meant.Units) + (was != null && was.To == meant.To ? was.Units : 0);
            _intended[item.StringId] = meant;
        }

        internal static void ForgetTheLaidOutDeal() => _laidOutFor.Clear();

        internal static List<string> WhatWasBoughtFor(Settlement site, SettlementComponent market)
        {
            var lines = new List<string>();
            if (site == null || market == null) return lines;
            float now = (float)CampaignTime.Now.ToHours;
            foreach (var kv in _intended)
            {
                Meant meant = kv.Value;
                if (meant.To != site.StringId || meant.Item == null) continue;
                int pays = Priced.At(market, meant.Item, MobileParty.MainParty, true);
                lines.Add("  " + meant.Units + " " + kv.Key + " bought " +
                          TradeMath.DaysSince(meant.AtHours, now).ToString("0.0", CultureInfo.InvariantCulture) +
                          " day(s) ago for " + site.Name + " at " + meant.Price + " a unit: it pays " + pays +
                          " now; the shelf held " + meant.Shelf + " and holds " + LedgerBehavior.StockOf(site, meant.Item) +
                          (Forecast.On
                              ? ", where Count what is on its way to a market counted goods of that kind worth " +
                                meant.Landed + " denars landing by your arrival"
                              : ""));
            }
            return lines;
        }

        private static Settlement IntendedTown(
            List<(EquipmentElement item, int amount, int worth, TradeMath.DearFirst floors)> cargo,
            List<(Settlement s, SettlementComponent market, int gold, float days)> reachable, MobileParty party,
            out string goods)
        {
            goods = null;
            if (_intended.Count == 0) return null;
            var carried = new Dictionary<string, int>(System.StringComparer.Ordinal);
            foreach (var one in cargo)
            {
                if (one.item.Item == null) continue;
                carried.TryGetValue(one.item.Item.StringId, out int had);
                carried[one.item.Item.StringId] = had + one.amount;
            }
            var open = new HashSet<string>(System.StringComparer.Ordinal);
            foreach (var one in reachable) open.Add(one.s.StringId);
            string inside = party?.CurrentSettlement?.StringId;
            float now = (float)CampaignTime.Now.ToHours;
            var gone = new List<string>();
            var worth = new Dictionary<string, long>(System.StringComparer.Ordinal);
            var named = new Dictionary<string, List<string>>(System.StringComparer.Ordinal);
            foreach (var kv in _intended)
            {
                Meant meant = kv.Value;
                bool stillThere = open.Contains(meant.To) || meant.To == inside;
                if (!carried.TryGetValue(kv.Key, out int held) || held <= 0 || !stillThere ||
                    Scoring.TooOldToSay(meant.Days, meant.AtHours, now, out _))
                {
                    gone.Add(kv.Key);
                    continue;
                }
                if (!open.Contains(meant.To)) continue;
                worth.TryGetValue(meant.To, out long sum);
                worth[meant.To] = sum + (long)System.Math.Min(held, meant.Units) * System.Math.Max(0, meant.ProfitEach);
                if (!named.TryGetValue(meant.To, out var list)) named[meant.To] = list = new List<string>();
                list.Add(kv.Key);
            }
            foreach (string id in gone) _intended.Remove(id);
            string best = null;
            long most = -1L;
            foreach (var kv in worth)
                if (kv.Value > most || (kv.Value == most && string.CompareOrdinal(kv.Key, best) < 0))
                {
                    most = kv.Value;
                    best = kv.Key;
                }
            if (best == null) return null;
            goods = string.Join(", ", named[best].ToArray());
            return Settlement.Find(best);
        }

        private static void TheIntendedTownNext(
            List<(Settlement s, SettlementComponent market, int gold, float days)> reachable, Settlement intended,
            Settlement holder)
        {
            if (intended == null || intended == holder) return;
            int to = holder != null && reachable.Count > 0 && reachable[0].s == holder ? 1 : 0;
            for (int at = to + 1; at < reachable.Count; at++)
            {
                if (reachable[at].s != intended) continue;
                var meant = reachable[at];
                reachable.RemoveAt(at);
                reachable.Insert(to, meant);
                return;
            }
        }

        private static string _walkedInto;
        private static string _markedOnTheWayIn;
        private static string _keptForItsSellAt;

        private static int _hour = -1;
        private static Vec2 _at;
        private const float MovedFar = 100f;

        private static Stamp _cargoStamp;
        private static int _cargoVersion = -1;
        private static List<(EquipmentElement item, int amount, int worth, TradeMath.DearFirst floors)> _cargo;
        private static List<(string good, int amount, bool food)> _cargoHeld;

        private static string _markedId;
        private static long _markedValue;
        private static long _markedEarned;
        private static int _markedUnits;
        private static float _markedRate;
        private static float _markedDays;
        private static int _markedAt = -1;
        private static List<(string good, int amount, bool food)> _markedCargo;
        private static Settlement _walkedOutOf;
        private static bool _justWalkedOut;
        private static string _outMarkId;
        private static long _outValue;
        private static long _outEarned;
        private static int _outUnits;
        private static float _outRate;
        private static float _outDays;
        private static int _outAt = -1;
        private static long _lastValue;
        private static int _lastAt = -1;

        private struct HeldFigure
        {
            internal string Id;
            internal long Value;
            internal long Earned;
            internal int Units;
            internal float Rate;
            internal float Days;
            internal int At;
            internal long Last;
            internal int LastAt;
        }

        private static HeldFigure _wayIn;

        private static long _saidValue = -1L;
        private static float _saidRate = -1f;
        private static long _toldValue = -1L;
        private static int _toldUnits = -1;
        private static bool _toldHeld;
        private static bool _toldSecondLook;
        private static int _lostAt = -1;
        private static List<(string good, int amount, bool food)> _heldCargo;
        private static string _toldNext;
        private static readonly Dictionary<string, (string name, int units, long value)> _toldBoard =
            new Dictionary<string, (string name, int units, long value)>(System.StringComparer.Ordinal);

        internal static Settlement Tracked
        {
            get => _tracked;
            set
            {
                _tracked = value;
                if (value != null && value != _buyMark) _picked = value;
            }
        }

        internal static string SellMarkId => _picked?.StringId ?? "";

        private static string _sellMarkSaved;

        internal static void TheSellMarkWas(string sellMarkId) => _sellMarkSaved = sellMarkId;

        internal static void RestoreTheSellMark()
        {
            string saved = _sellMarkSaved;
            _sellMarkSaved = null;
            if (saved == null) return;
            _picked = saved.Length == 0 ? null : Settlement.Find(saved);
            _buyMark = _tracked != null && _tracked != _picked ? _tracked : null;
            _buyMarkRestored = _buyMark != null;
        }

        private static bool _buyMarkRestored;

        internal static bool WouldBeDue(Vec2 at) =>
            (int)CampaignTime.Now.ToHours != _hour || at.DistanceSquared(_at) > MovedFar;

        internal static bool DueAgain(Vec2 at)
        {
            if (!WouldBeDue(at)) return false;
            _hour = (int)CampaignTime.Now.ToHours;
            _at = at;
            return true;
        }

        internal static void DueNow() => _hour = -1;

        internal static void ForgetWhatYouCarry()
        {
            _cargo = null;
            _cargoStamp.Stale();
            _cargoVersion = -1;
            _cargoHeld = null;
        }

        internal static void ForgetTheRead()
        {
            ForgetWhatYouCarry();
        }

        internal static void Forget()
        {
            ForgetTheRead();
            _intended.Clear();
            _laidOutFor.Clear();
            _tracked = null;
            _picked = null;
            _buyMark = null;
            _buyTo = null;
            _buyMarkRestored = false;
            _owedAFairLook.Clear();
            _beatenOnTheRoad.Clear();
            _atAGate = _gatePending = false;
            _moves = _secondHourMoves = _comebacksHeld = _comebacksLetThrough = _buyFromsTaken = _buyFromsDropped = 0;
            _buyFromsShelfShort = 0;
            _turnedAwayHours = 0f;
            _walkedInto = null;
            _markedOnTheWayIn = null;
            _keptForItsSellAt = null;
            _hour = -1;
            _markedId = null;
            _markedValue = 0L;
            _markedEarned = 0L;
            _markedUnits = 0;
            _markedRate = 0f;
            _markedDays = 0f;
            _markedAt = -1;
            _markedCargo = null;
            _walkedOutOf = null;
            _justWalkedOut = false;
            _outMarkId = null;
            _outValue = 0L;
            _outEarned = 0L;
            _outUnits = 0;
            _outRate = 0f;
            _outDays = 0f;
            _outAt = -1;
            _lastValue = 0L;
            _lastAt = -1;
            _wayIn = default(HeldFigure);
            _saidValue = -1L;
            _saidRate = -1f;
            _toldValue = -1L;
            _toldUnits = -1;
            _toldHeld = false;
            _toldSecondLook = false;
            _lostAt = -1;
            _heldCargo = null;
            _toldNext = null;
            _toldBoard.Clear();
            _gateWaits = 0;
            _gateWaitHour = -1;
            _gateWeighHour = -1;
            Shadow.Forget();
        }

        private struct Share
        {
            internal ItemObject Item;
            internal string Good;
            internal int Amount;
            internal int Moved;
            internal int Price;
            internal int Last;
            internal int Today;
            internal int Paid;
            internal long Cost;
            internal long Fetched;
        }

        private struct Weighing
        {
            internal Settlement Where;
            internal float Days;
            internal int Units;
            internal long Value;
            internal long Earned;
            internal float Rate;
            internal float Judged;
            internal string Conf;
        }

        private struct Takings
        {
            internal long Value;
            internal long Cost;
            internal float Weight;
            internal int Units;
            internal int Kinds;
            internal bool PurseCapped;
        }

        private struct Reckoning
        {
            internal Settlement Intended;
            internal string IntendedGoods;
            internal float IntendedRate;
            internal float IntendedJudged;
            internal Settlement Best;
            internal Settlement RunnerUp;
            internal bool Held;
            internal long Value;
            internal long RunnerUpValue;
            internal long Cost;
            internal float Rate;
            internal float RunnerUpRate;
            internal float Judged;
            internal float RunnerUpJudged;
            internal bool OneBasis;
            internal float HolderJudged;
            internal float Bar;
            internal float Days;
            internal int Units;
            internal int Kinds;
            internal int Purse;
            internal int Carried;
            internal int Weighed;
            internal int Refused;
            internal int TooPoor;
            internal bool PurseCapped;
            internal int Told;
            internal int Left;
            internal int NoTill;
            internal int Unseen;
            internal int PastCeiling;
            internal int LongerRoad;
            internal int RefusedUnpriced;
            internal int NoRoad;
            internal int Shut;
            internal int AtWar;
            internal Settlement CameBackTo;
            internal Settlement KeptFor;
            internal Settlement Afresh;
            internal Settlement Unheld;
            internal List<string> Compared;
            internal double Took;
            internal List<Share> Bill;
            internal List<Weighing> Board;
            internal bool HeldForASecondLook;
            internal bool HeldForAComeback;
            internal bool HolderPriced;
            internal long HolderValue;
            internal long HolderCost;
            internal float HolderRate;
            internal float HolderDays;
            internal int HolderUnits;
            internal int HolderKinds;
            internal int HolderPurse;
            internal bool HolderPurseCapped;
            internal bool HolderTooPoor;
            internal int HolderPoorPurse;
            internal List<Share> HolderBill;
            internal string HolderLost;
        }

        internal static void Update()
        {
            VisualTrackerManager tracker = Campaign.Current?.VisualTrackerManager;
            if (tracker == null) return;
            Guard.Run("Marker.YourNewSale", Forecast.TakeInYourNewSale);
            Settlement target = null;
            Reckoning how = default(Reckoning);
            bool on = Options.Current.MarkBestSellTownOnMap;
            long frameBefore = Travel.FrameTicksSoFar();
            long started = System.Diagnostics.Stopwatch.GetTimestamp();
            HoldThePayings();
            try { if (on) target = TheMarkFairlyWeighed(out how); }
            finally { LetThePayingsGo(); }
            long spent = System.Diagnostics.Stopwatch.GetTimestamp() - started;
            Travel.SpentThisFrame(spent, frameBefore);
            how.Took = spent * 1000d / System.Diagnostics.Stopwatch.Frequency;

            int hour = (int)CampaignTime.Now.ToHours;
            Settlement was = _picked;
            int lostBefore = _lostAt;
            bool cargoSame = Marks.OnlyEatenFrom(_heldCargo, _cargoHeld);
            bool onTheRoad = MobileParty.MainParty?.CurrentSettlement == null;
            if (!cargoSame) _beatenOnTheRoad.Clear();
            _atAGate = Marks.AtAGate(onTheRoad, _gatePending, cargoSame);
            _gatePending = false;
            if (_picked != null && target != _picked && target != null &&
                Marks.ComesBackTooSoon(_beatenOnTheRoad, target.StringId, hour,
                                       how.HolderPriced && how.HolderLost == null && how.HolderValue > 0L,
                                       how.Judged, how.HolderJudged))
            {
                _comebacksHeld++;
                if (Options.Current.ExtendedDebugLogging)
                    Log.Repeatable("marker comeback", _picked.StringId + "<" + target.StringId,
                                   "map marker stays on " + _picked.Name + " rather than going back to " + target.Name +
                                   ", which it left on the road within the day: " + target.Name + " would weigh " +
                                   how.Judged.ToString("0") + " against " + how.HolderJudged.ToString("0") +
                                   ", and going back needs more than " +
                                   (how.HolderJudged * Marks.AComebackMustBeatTheMarkBy).ToString("0"));
                TheHolderStays(ref how);
                how.HeldForAComeback = true;
                target = _picked;
                _lostAt = -1;
            }
            else if (_picked != null && target != _picked && target != null &&
                     Marks.HoldsForASecondLook(how.HolderPriced, how.Afresh != null, cargoSame, _lostAt, hour))
            {
                if (_lostAt < 0) _lostAt = hour;
                TheHolderStays(ref how);
                target = _picked;
            }
            else
            {
                _lostAt = -1;
                _heldCargo = _cargoHeld;
            }
            if (on && Options.Current.ExtendedDebugLogging)
                Shadow.Weigh(how, how.Unheld == null ? was : null, _atAGate, hour, onTheRoad, target);

            if (target != null)
            {
                if (target.IsVillage) EngineTally.MarkedVillage++;
                else EngineTally.MarkedTown++;
            }

            WhatItSaidOnTheWayOut(target, how);
            if (on && how.Intended != null && target != null && target != how.Intended &&
                Options.Current.ExtendedDebugLogging)
                Log.Repeatable("marker intended", target.StringId + ">" + how.Intended.StringId,
                               "map marker chose " + target.Name + " over " + how.Intended.Name +
                               ", the Sell At the TradeLord ledger planned for your " + how.IntendedGoods + ": " +
                               (int)how.Rate + " against " + (int)how.IntendedRate +
                               " profit a day for your whole cargo" +
                               (Options.Current.ConfidenceRanking
                                   ? ", and " + (int)how.Judged + " against " + (int)how.IntendedJudged +
                                     " once each is weighed at the Conf of selling there"
                                   : ""));

            string buySaid = on ? TheBuyTownToShow(target, how) : LetTheBuyMarkGo(target, "the map marker is switched off");
            ShowOnTheMap(tracker, _buyMark ?? target);
            Guard.Run("Marker.YourSale", () => TellTheForecastYourSale(on && _buyMark == null ? target : null));

            if (target == _picked)
            {
                if (buySaid != null) Log.Write(buySaid);
                Marks.OweAFairLook(_owedAFairLook, how.Compared, MobileParty.MainParty?.CurrentSettlement?.StringId,
                                   target == null ? null : TradeActionBehavior.MarketTheMarkerLeavesOut(), target == null);
                if (target != null) SayItWeighedAgain(target, how);
                return;
            }
            _picked = target;
            _moves++;
            if (was != null && target != null && Marks.LeftOnTheRoadLately(_beatenOnTheRoad, target.StringId, hour))
                _comebacksLetThrough++;
            if (was != null && target != null &&
                Marks.RememberABeatenMark(_beatenOnTheRoad, was.StringId, hour, onTheRoad, cargoSame, lostBefore >= 0))
                _secondHourMoves++;
            Marks.OweAFairLook(_owedAFairLook, how.Compared, MobileParty.MainParty?.CurrentSettlement?.StringId,
                               target == null ? null : TradeActionBehavior.MarketTheMarkerLeavesOut(), true);
            string why = on ? Why(how) : "the map marker is switched off";
            string left = on ? LeftBecause(was, target, how, lostBefore, cargoSame) : null;
            string alongside = WhileTheMapShowsTheBuyTown(target != null);
            Log.Write(target != null
                ? "map marker moved to " + target.Name + (left == null ? "" : " from " + was.Name + " because " + left) +
                  ": " + why + alongside
                : left == null
                    ? "map marker taken off the map: " + why + alongside
                    : "map marker taken off " + was.Name + " because " + left + ": " + why + alongside);
            if (buySaid != null && on) Log.Write(buySaid);
            Ultra(how, board: true);
            Told(how);
            Remember(target, how);
        }

        private static void TellTheForecastYourSale(Settlement target)
        {
            MobileParty party = MobileParty.MainParty;
            if (target == null || party == null || party.CurrentSettlement == target || !Forecast.On)
            {
                Forecast.TakeYourSale(null, 0f, null);
                return;
            }
            float ride = Travel.EstimateDaysFromParty(target);
            int gold = TradeMath.OutOfReach(ride) ? 0 : PurseOf(target, ride);
            var sold = new List<(ItemObject item, int units)>();
            if (gold > 0)
            {
                var bill = new List<Share>();
                HoldThePayings();
                try { WhatItWouldSell(target, target.SettlementComponent, party, ride, WhatYouCarryToSell(party), gold, bill); }
                finally { LetThePayingsGo(); }
                foreach (Share one in bill)
                    if (one.Item != null && one.Moved > 0) sold.Add((one.Item, one.Moved));
            }
            Forecast.TakeYourSale(target, ride, sold);
        }

        internal static List<(string good, int amount, bool food)> WhatYouHoldNow()
        {
            MobileParty party = MobileParty.MainParty;
            return party == null ? null : Held(WhatYouCarryToSell(party));
        }

        private static void ShowOnTheMap(VisualTrackerManager tracker, Settlement onMap)
        {
            if (onMap != null && _tracked == onMap && tracker.CheckTracked(onMap)) return;
            if (_tracked != null && _tracked != onMap && tracker.CheckTracked(_tracked))
                tracker.RemoveTrackedObject(_tracked);
            _tracked = null;
            if (onMap == null) return;
            tracker.RegisterObject(onMap);
            _tracked = onMap;
        }

        private static string WhileTheMapShowsTheBuyTown(bool holding) =>
            _buyMark == null
                ? ""
                : "; the map shows " + _buyMark.Name + ", the Buy From of the TradeLord ledger's best route" +
                  (holding ? ", while this stays the market it would sell your cargo at" : "");

        private static readonly Dictionary<string, int> _beatenOnTheRoad = new Dictionary<string, int>(System.StringComparer.Ordinal);
        private static bool _atAGate, _gatePending;
        private static int _moves, _secondHourMoves, _comebacksHeld, _comebacksLetThrough, _buyFromsTaken, _buyFromsDropped;
        private static int _buyFromsShelfShort;
        private static int _gateWaits, _gateWaitHour = -1, _gateWeighHour = -1;
        private static float _turnedAwayHours;

        internal static void NoteATurnAway(float hours)
        {
            if (hours > 0f && !float.IsInfinity(hours)) _turnedAwayHours += hours;
        }

        internal static void SayHowItHeldToday()
        {
            if (Options.Current.ExtendedDebugLogging)
                Log.Write("marker today: " + _moves + " move(s), " + _secondHourMoves + " of them beaten for a second " +
                          "hour on the road with the same cargo; " + _comebacksHeld + " hour(s) it held back a comeback to a market " +
                          "it left on the road and " + _comebacksLetThrough + " comeback(s) let through; " + _buyFromsTaken + " Buy From(s) taken up " +
                          "and " + _buyFromsDropped + " dropped before you got there, " + _buyFromsShelfShort +
                          " of them as the shelf there ran short; " + _gateWaits + " hour(s) a new " +
                          "Buy From earning half again as much as what the map marker offered waited for you to enter " +
                          "or leave a market; and " +
                          _turnedAwayHours.ToString("0.#", CultureInfo.InvariantCulture) +
                          " h of rides you turned away from");
            _moves = _secondHourMoves = _comebacksHeld = _comebacksLetThrough = _buyFromsTaken = _buyFromsDropped = 0;
            _buyFromsShelfShort = 0;
            _gateWaits = 0;
            _turnedAwayHours = 0f;
            Shadow.SayHowItHeldToday();
        }

        private static void CountAGateWait()
        {
            int hour = (int)CampaignTime.Now.ToHours;
            if (hour == _gateWaitHour) return;
            _gateWaitHour = hour;
            _gateWaits++;
        }

        private static class Shadow
        {
            private static Settlement _mark;
            private static readonly Dictionary<string, (Settlement where, float judged, long earned, float days)> _lowest =
                new Dictionary<string, (Settlement, float, long, float)>(System.StringComparer.Ordinal);
            private static List<(EquipmentElement item, int amount, int worth, TradeMath.DearFirst floors)> _cargo;
            private static Settlement _checkAt;
            private static string _checkFrom;
            private static int _checkHour = -1;
            private static List<(EquipmentElement item, int amount, int worth, TradeMath.DearFirst floors)> _checkCargo;
            private static string _checkFromId;
            private static string _checkLeftFrom;
            private static int _checkLeft = -1;
            private static int _checkIn = -1;
            private static long _checkSold;
            private static bool _checkSoldKept;
            private static string _soldAt;
            private static long _soldEarned;
            private static bool _walkedInOnTheMark;
            private static int _shadowMoves, _shadowGreatDeals, _shadowApart;

            internal static void Forget()
            {
                _mark = null;
                _lowest.Clear();
                _cargo = null;
                _checkAt = null;
                _checkFrom = null;
                _checkHour = -1;
                _checkCargo = null;
                _checkFromId = null;
                _checkLeftFrom = null;
                _checkLeft = -1;
                _checkIn = -1;
                _checkSold = 0L;
                _checkSoldKept = false;
                _soldAt = null;
                _soldEarned = 0L;
                _walkedInOnTheMark = false;
                _shadowMoves = _shadowGreatDeals = _shadowApart = 0;
            }

            internal static void NoteAWalkIn(Settlement at)
            {
                _walkedInOnTheMark = Marks.WalkedInOnTheMark(at?.StringId, _picked?.StringId, _buyMark?.StringId);
                if (_checkAt != null && !_checkSoldKept && _soldAt != null && _soldAt == _checkFromId)
                {
                    _checkSold = _soldEarned;
                    _checkSoldKept = true;
                }
                _soldAt = at?.StringId;
                _soldEarned = 0L;
            }

            internal static void NoteASale(Settlement site, int profit)
            {
                if (site?.StringId != null && site.StringId == _soldAt) _soldEarned += profit;
            }

            internal static void Weigh(in Reckoning how, Settlement holder, bool atAGate, int hour, bool onTheRoad,
                                       Settlement live)
            {
                MobileParty party = MobileParty.MainParty;
                if (party == null) return;
                CheckWhatItWouldHavePaid(party, hour);
                Settlement here = party.CurrentSettlement;
                if (atAGate && !onTheRoad && here != null && _mark != null && _mark != here && _cargo != null &&
                    _checkAt == null && _walkedInOnTheMark && _lowest.TryGetValue(_mark.StringId, out var last) &&
                    !TradeMath.OutOfReach(last.days))
                {
                    _checkAt = _mark;
                    _checkFrom = here.Name?.ToString() ?? here.StringId;
                    _checkHour = hour + System.Math.Max(1, (int)System.Math.Round(last.days * 24f));
                    _checkCargo = _cargo;
                    _checkFromId = here.StringId;
                    _checkLeftFrom = _walkedOutOf?.Name?.ToString();
                    _checkLeft = _walkedOutOf == null ? -1 : _outAt;
                    _checkIn = hour;
                    _checkSoldKept = false;
                }
                if (onTheRoad) _cargo = WhatYouCarryToSell(party);
                if (atAGate) _lowest.Clear();
                for (int i = 0; how.Board != null && i < how.Board.Count; i++)
                {
                    Weighing one = how.Board[i];
                    float judged = one.Where == holder && one.Judged > 0f
                        ? one.Judged / TradeMath.TheMarkedTownHoldsBy
                        : one.Judged;
                    Lowest(one.Where, judged, one.Earned, one.Days);
                }
                if (_mark != null && !OnTheBoard(how, _mark))
                {
                    var priced = PriceIt(_mark, party, how.OneBasis);
                    if (priced.judged > 0f) Lowest(_mark, priced.judged, priced.earned, priced.days);
                    else _lowest.Remove(_mark.StringId);
                }
                Settlement was = _mark;
                Settlement best = null;
                float bestJudged = 0f;
                long bestEarned = 0L;
                foreach (var one in _lowest.Values)
                {
                    float judged = one.where == _mark ? TradeMath.RateTheMarkHolds(one.judged, true) : one.judged;
                    if (judged <= bestJudged) continue;
                    best = one.where;
                    bestJudged = judged;
                    bestEarned = one.earned;
                }
                (Settlement where, float judged, long earned, float days) mine = default;
                bool held = _mark != null && _lowest.TryGetValue(_mark.StringId, out mine);
                if (atAGate || !held)
                    _mark = best;
                else if (best != null && best != _mark &&
                         Marks.AGreatDealBeatsTheShadow(bestJudged, bestEarned,
                                                         TradeMath.RateTheMarkHolds(mine.judged, true), mine.earned))
                {
                    _mark = best;
                    _shadowGreatDeals++;
                }
                if (_mark != was)
                {
                    _shadowMoves++;
                    Log.Repeatable("shadow marker", _mark?.StringId ?? "",
                                   "shadow marker, which believes good news only at the next market, " +
                                   (_mark == null ? "has no market" : "moved to " + _mark.Name) +
                                   (was == null ? "" : " from " + was.Name) +
                                   (atAGate ? " at a gate" : held ? " for a great deal" : " as its market went unpriced"));
                }
                if (_mark != null && live != null && _mark != live) _shadowApart++;
            }

            private static bool OnTheBoard(in Reckoning how, Settlement s)
            {
                for (int i = 0; how.Board != null && i < how.Board.Count; i++)
                    if (how.Board[i].Where == s) return true;
                return false;
            }

            private static void Lowest(Settlement where, float judged, long earned, float days)
            {
                if (where?.StringId == null) return;
                if (_lowest.TryGetValue(where.StringId, out var had) && had.judged <= judged) return;
                _lowest[where.StringId] = (where, judged, earned, days);
            }

            private static (float judged, long earned, float days) PriceIt(Settlement s, MobileParty party, bool oneBasis)
            {
                SettlementComponent market = s?.SettlementComponent;
                var cargo = WhatYouCarryToSell(party);
                if (market == null || cargo.Count == 0) return (0f, 0L, float.NaN);
                float ride = Travel.EstimateDaysFromParty(s);
                if (TradeMath.OutOfReach(ride)) return (0f, 0L, ride);
                int purse = PurseOf(s, ride);
                if (purse <= 0) return (0f, 0L, ride);
                Takings took = WhatItWouldSell(s, market, party, ride, cargo, purse, null);
                if (took.Value <= 0L) return (0f, 0L, ride);
                long earned = System.Math.Min(took.Value, purse) - took.Cost;
                float rate = TradeMath.PerDay(earned, ride);
                if (oneBasis)
                    rate *= AtTheConfOfSelling(s, ride, took.PurseCapped ? purse : 0, party, cargo,
                                               LedgerBehavior.CaravanPressure());
                return (rate, earned, ride);
            }

            private static void CheckWhatItWouldHavePaid(MobileParty party, int hour)
            {
                if (_checkAt == null || hour < _checkHour) return;
                Settlement at = _checkAt;
                var cargo = _checkCargo;
                string from = _checkFrom;
                long sold = _checkSoldKept ? _checkSold : _soldAt != null && _soldAt == _checkFromId ? _soldEarned : 0L;
                int left = _checkLeft, walkedIn = _checkIn, there = _checkHour;
                string leftFrom = _checkLeftFrom;
                _checkAt = null;
                _checkCargo = null;
                _checkFromId = null;
                _checkSoldKept = false;
                SettlementComponent market = at.SettlementComponent;
                if (market == null || cargo == null || cargo.Count == 0 || !Options.Current.Omniscient) return;
                int purse = PurseOf(at, 0f);
                Takings took = WhatItWouldSell(at, market, party, 0f, cargo, purse, null);
                long value = System.Math.Min(took.Value, purse);
                Log.Repeatable("shadow marker check", at.StringId + "@" + hour,
                               "shadow marker check: the cargo you carried into " + from + " would have fetched " + value +
                               " at " + at.Name + ", the market the shadow marker held, earning " + (value - took.Cost) +
                               " over what it cost, at the hour you would have got there, its purse holding " + purse +
                               ADayEach(value - took.Cost, sold, from, leftFrom, left, walkedIn, there));
            }

            private static string ADayEach(long shadowEarned, long sold, string soldAt, string leftFrom, int left,
                                           int walkedIn, int there)
            {
                if (left < 0 || leftFrom == null || walkedIn < left || there < walkedIn) return "";
                float toThere = TradeMath.DaysSince(left, there);
                float toHere = TradeMath.DaysSince(left, walkedIn);
                return "; counted from when you left " + leftFrom + ", the shadow marker's market comes to " +
                       TradeMath.PerDay(shadowEarned, toThere).ToString("0") + " profit a day over " +
                       Scoring.Figure(toThere) + " day(s), against " + TradeMath.PerDay(sold, toHere).ToString("0") +
                       " a day for the " + sold + " profit you made selling at " + soldAt + " over " +
                       Scoring.Figure(toHere) + " day(s)";
            }

            internal static void SayHowItHeldToday()
            {
                if (Options.Current.ExtendedDebugLogging && (_shadowMoves > 0 || _shadowApart > 0))
                    Log.Repeatable("shadow marker today", _shadowMoves + "/" + _shadowApart,
                                   "shadow marker today: " + _shadowMoves + " move(s), " + _shadowGreatDeals +
                                   " of them for a great deal on the road, and " + _shadowApart +
                                   " weighing(s) on a different market from the map marker");
                _shadowMoves = _shadowGreatDeals = _shadowApart = 0;
            }
        }

        private static void CountADroppedBuyFrom(Settlement was)
        {
            if (was == null) return;
            Settlement here = MobileParty.MainParty?.CurrentSettlement;
            if (here != was && _walkedInto != was.StringId) _buyFromsDropped++;
        }

        private static string LetTheBuyMarkGo(Settlement target, string because)
        {
            Settlement was = _buyMark;
            CountADroppedBuyFrom(was);
            _buyMark = null;
            _buyMarkRestored = false;
            if (was == null) return null;
            return target == null
                ? "map marker taken off " + was.Name + ": " + because
                : target == was
                    ? "map marker stays on " + target.Name + ", now as the market it would sell your cargo at: " + because
                    : "map marker moved to " + target.Name + " from " + was.Name + ": " + because;
        }

        private static Settlement _buyTo;

        private static string NoBuyFrom(Settlement target, string kind, string because)
        {
            if (_buyMark == null && Options.Current.ExtendedDebugLogging)
                Log.Repeatable("marker no buy from", kind + "|" + target?.StringId,
                               "map marker shows no Buy From of a TradeLord ledger route" +
                               (target == null ? "" : " while it marks " + target.Name) + ": " + because);
            return LetTheBuyMarkGo(target, because);
        }

        private static string TheBuyTownToShow(Settlement target, in Reckoning how)
        {
            MobileParty party = MobileParty.MainParty;
            LedgerBehavior ledger = LedgerBehavior.Instance;
            if (party == null || ledger == null) return LetTheBuyMarkGo(target, "there is no TradeLord ledger to read");
            var scan = ledger.LastScan;
            if (scan.rows == null)
                return _buyMarkRestored && _buyMark != null && ARideToBuyFrom(_buyMark, party) >= 0f
                    ? null
                    : NoBuyFrom(target, "scan", "the TradeLord ledger has no route scan yet");
            _buyMarkRestored = false;
            if (!ledger.LastScanStillServes(WhatYouHoldNow()))
                return NoBuyFrom(target, "stale", ledger.WhyTheLastScanServesNot(WhatYouHoldNow()));

            int age = (int)CampaignTime.Now.ToHours - scan.hour;
            bool atConf = Options.Current.ConfidenceRanking;
            var cargo = WhatYouCarryToSell(party);
            var pressure = atConf && cargo.Count > 0 ? LedgerBehavior.CaravanPressure() : null;
            var rides = new Dictionary<Settlement, float>();
            var sold = new Dictionary<string, (float rate, float earned)>(System.StringComparer.Ordinal);
            var rows = new List<(string from, string to, float profit, float days)>();
            var own = new List<(string from, string to, float profit, float days)>();
            var waiting = new List<(string from, string to, float profit, float days)>();
            int hourNow = (int)CampaignTime.Now.ToHours;
            bool weighTheWaiting = Options.Current.ExtendedDebugLogging && hourNow != _gateWeighHour;
            bool heldAtTheGate = false;
            var shelfShort = new List<string>();
            var asScanned = new List<(string from, string to, float profit, float days)>();
            foreach (TradeRoute r in scan.rows)
            {
                if (r?.From == null || r.To == null || r.Leg == null || r.TotalProfit <= 0) continue;
                if (!Marks.RowStillServes(age, r.Leg.ToBuy)) continue;
                bool held = r.From != target && !Marks.MayTakeUpABuyFrom(_atAGate, r.From.StringId, _buyMark?.StringId);
                if (held)
                {
                    heldAtTheGate = true;
                    if (!weighTheWaiting) continue;
                }
                if (!rides.TryGetValue(r.From, out float ride))
                {
                    rides[r.From] = ride = r.From == target ? how.Days : ARideToBuyFrom(r.From, party);
                    if (ride >= 0f)
                        sold[r.From.StringId] = WhatYourCargoEarnsThere(r.From, ride, party, cargo, pressure, target);
                }
                if (ride < 0f) continue;
                float days = ride + Travel.EstimateDaysBetween(r.From, r.To, ride);
                if (TradeMath.OutOfReach(days) || !LedgerBehavior.WithinTravelCeiling(r.To, days)) continue;
                float profit = atConf ? r.TotalProfit * r.Confidence * r.Trust : r.TotalProfit;
                float holds = WhatTheShelfStillHolds(r, ride, shelfShort);
                if (!held && r.From != target) asScanned.Add((r.From.StringId, r.To.StringId, profit, days));
                (held ? waiting : r.From == target ? own : rows).Add((r.From.StringId, r.To.StringId, profit * holds, days));
            }
            if (weighTheWaiting && heldAtTheGate)
            {
                _gateWeighHour = hourNow;
                if (target != null && !sold.ContainsKey(target.StringId))
                    sold[target.StringId] = WhatYourCargoEarnsThere(target, how.Days, party, cargo, pressure);
                float youHave = target == null ? 0f : sold[target.StringId].rate;
                var shown = Marks.BestPlaceToGo(rows, sold, _buyMark?.StringId);
                if (shown.from != null && shown.rate > youHave) youHave = shown.rate;
                var yours = Marks.BestPlaceToGo(own, sold, null);
                if (yours.from != null && yours.rate > youHave) youHave = yours.rate;
                var waits = Marks.BestPlaceToGo(waiting, sold, null);
                if (waits.from != null && Marks.AGreatBuyFromWaits(waits.rate, youHave)) CountAGateWait();
            }
            var best = Marks.BestPlaceToGo(rows, sold, _buyMark?.StringId);
            string emptied = TheShelfLetItGo(target, how.Days, best, asScanned, own, sold, party, cargo, pressure, shelfShort);
            if (emptied != null) return emptied;
            if (best.from == null)
                return heldAtTheGate
                    ? NoBuyFrom(target, "gate", "the TradeLord ledger has no route left in reach that may be taken up on the road, " +
                                                "as a new Buy From is only taken up as you enter or leave a market or your cargo changes")
                    : NoBuyFrom(target, "reach", "the TradeLord ledger has no route left that starts in reach");

            if (target != null && !sold.ContainsKey(target.StringId))
                sold[target.StringId] = WhatYourCargoEarnsThere(target, how.Days, party, cargo, pressure);
            float sellRate = target == null ? 0f : sold[target.StringId].rate;
            var mine = Marks.BestPlaceToGo(own, sold, null);
            float sell = mine.from != null && mine.rate > sellRate ? mine.rate : sellRate;
            Settlement from = Settlement.Find(best.from);
            Settlement to = Settlement.Find(best.to);
            string weighed = atConf ? " at their Conf" : "";
            string selling = target == null
                ? "and you carry nothing it would sell"
                : "against " + sell.ToString("0") + " a day selling what you carry at " + target.Name +
                  (mine.from != null && sell > sellRate ? " and buying for the ledger's route from there" : "");
            if (from == null || !Marks.ShowsTheBuyTown(best.rate, sell, _buyMark != null))
                return NoBuyFrom(target, "sell|" + best.from, target == null
                    ? "no route the TradeLord ledger found is worth showing"
                    : "selling what you carry there earns " + sell.ToString("0") + " a day" + weighed + " against " +
                      best.rate.ToString("0") + " for the TradeLord ledger's route from " +
                      ((object)from?.Name ?? best.from) +
                      (best.sold > 0f ? " counted with what you carry would fetch there" : ""));

            Settlement was = _buyMark;
            Settlement wasTo = _buyTo;
            if (was != from)
            {
                CountADroppedBuyFrom(was);
                _buyFromsTaken++;
            }
            _buyMark = from;
            _buyTo = to;
            if (was == from && wasTo == to) return null;
            return "map marker moved to " + from.Name + (was != null && was != from ? " from " + was.Name : "") +
                   ", the Buy From of the TradeLord ledger's best route: " + best.rows + " good(s) for " +
                   ((object)to?.Name ?? best.to) + ", " + best.profit.ToString("0") + " profit" + weighed +
                   (best.sold > 0f
                       ? " and " + best.sold.ToString("0") + " more from selling what you carry there"
                       : "") +
                   " over " + best.days.ToString("0.0", CultureInfo.InvariantCulture) + " day(s), so " +
                   best.rate.ToString("0") + " profit a day, " + selling +
                   (target == null ? "" : "; the market it would sell your cargo at is still " + target.Name) +
                   "; the route scan is " + age + " hour(s) old";
        }

        private static float WhatTheShelfStillHolds(TradeRoute r, float ride, List<string> shortOf)
        {
            if (!Options.Current.Omniscient || r.Item == null || r.Quantity <= 0) return 1f;
            int now = LedgerBehavior.StockOf(r.From, r.Item) - (r.From.IsVillage ? 1 : 0);
            int onArrival = TradeMath.StockAfterShift(now, Forecast.UnitsLanding(r.From, r.Item, ride),
                                                      Forecast.UnitsLeaving(r.From, r.Item, ride));
            float share = Marks.ShareTheShelfStillHolds(r.Quantity, onArrival);
            if (share < 1f && r.From == _buyMark)
            {
                string said = r.Item.Name + " " + onArrival + " of the " + r.Quantity + " planned";
                if (!shortOf.Contains(said)) shortOf.Add(said);
            }
            return share;
        }

        private static string TheShelfLetItGo(Settlement target, float sellDays,
            (string from, string to, float profit, float sold, float days, float rate, int rows) best,
            List<(string from, string to, float profit, float days)> asScanned,
            List<(string from, string to, float profit, float days)> own,
            Dictionary<string, (float rate, float earned)> sold, MobileParty party,
            List<(EquipmentElement item, int amount, int worth, TradeMath.DearFirst floors)> cargo,
            Dictionary<Settlement, int> pressure, List<string> shortOf)
        {
            Settlement shown = _buyMark;
            if (shown == null || shortOf.Count == 0) return null;
            if (best.from != null && best.from != shown.StringId) return null;
            if (target != null && !sold.ContainsKey(target.StringId))
                sold[target.StringId] = WhatYourCargoEarnsThere(target, sellDays, party, cargo, pressure);
            float sellRate = target == null ? 0f : sold[target.StringId].rate;
            var mine = Marks.BestPlaceToGo(own, sold, null);
            float sell = mine.from != null && mine.rate > sellRate ? mine.rate : sellRate;
            var scanned = Marks.BestPlaceToGo(asScanned, sold, shown.StringId);
            bool keptAsScanned = scanned.from == shown.StringId && Marks.ShowsTheBuyTown(scanned.rate, sell, true);
            bool keptOnTheShelf = best.from == shown.StringId && Marks.ShowsTheBuyTown(best.rate, sell, true);
            if (!Marks.TheShelfDroppedIt(keptAsScanned, keptOnTheShelf)) return null;
            int droppedBefore = _buyFromsDropped;
            string said = LetTheBuyMarkGo(target, "by the time you get there, the shelf at " + shown.Name +
                                                  " will hold too little of what the TradeLord ledger's route would buy there: " +
                                                  string.Join(", ", shortOf));
            if (_buyFromsDropped > droppedBefore) _buyFromsShelfShort++;
            return said;
        }

        private static float ARideToBuyFrom(Settlement s, MobileParty party)
        {
            if (s == party.CurrentSettlement) return -1f;
            if (TradeActionBehavior.StillTheSameArrival(s)) return -1f;
            if (!TradeActionBehavior.IsMarket(s)) return -1f;
            if (TradeActionBehavior.MarkerLeavesItOut(s)) return -1f;
            if (s.StringId == _keptForItsSellAt) return -1f;
            if (LedgerBehavior.UnderAttack(s) || LedgerBehavior.VillageShut(s)) return -1f;
            if (Options.Current.ExcludeHostileTowns && LedgerBehavior.IsHostile(s)) return -1f;
            float ride = Travel.EstimateDaysFromParty(s);
            return TradeMath.OutOfReach(ride) || !LedgerBehavior.WithinTravelCeiling(s, ride) ? -1f : ride;
        }

        private static (float rate, float earned) WhatYourCargoEarnsThere(
            Settlement s, float ride, MobileParty party,
            List<(EquipmentElement item, int amount, int worth, TradeMath.DearFirst floors)> cargo,
            Dictionary<Settlement, int> pressure, Settlement sellMark = null)
        {
            SettlementComponent market = s?.SettlementComponent;
            if (market == null || cargo == null || cargo.Count == 0 || TradeMath.OutOfReach(ride)) return (0f, 0f);
            int purse = PurseOf(s, ride);
            if (purse <= 0) return (0f, 0f);
            Takings took = WhatItWouldSell(s, market, party, ride, cargo, purse, null, sellMark);
            if (took.Value <= 0L) return (0f, 0f);
            float earned = (took.Value > purse ? purse : took.Value) - took.Cost;
            if (!(earned > 0f)) return (0f, 0f);
            float conf = AtTheConfOfSelling(s, ride, took.PurseCapped ? purse : 0, party, cargo, pressure, sellMark);
            return (TradeMath.PerDay(earned, ride) * conf, earned * conf);
        }

        private static float AtTheConfOfSelling(Settlement s, float ride, int till, MobileParty party,
            List<(EquipmentElement item, int amount, int worth, TradeMath.DearFirst floors)> cargo,
            Dictionary<Settlement, int> pressure, Settlement sellMark = null)
        {
            if (!Options.Current.ConfidenceRanking || cargo == null || cargo.Count == 0) return 1f;
            int caravans = pressure != null && pressure.TryGetValue(s, out int onTheRoad) ? onTheRoad : 0;
            long worthThere = till > 0
                ? WhatItWouldSell(s, s.SettlementComponent, party, ride, cargo, int.MaxValue, null, sellMark).Value
                : 1L;
            return Plan.SellSide(TheStalestYouCarryAt(cargo, s), s, ride, true, caravans, till, worthThere,
                                 out _, out _);
        }

        private static void TheHolderStays(ref Reckoning how)
        {
            how.RunnerUp = how.Best;
            how.RunnerUpValue = how.Value;
            how.RunnerUpRate = how.Rate;
            how.RunnerUpJudged = how.Judged;
            how.Best = _picked;
            how.Value = how.HolderValue;
            how.Cost = how.HolderCost;
            how.Rate = how.HolderRate;
            how.Judged = how.HolderJudged;
            how.Days = how.HolderDays;
            how.Units = how.HolderUnits;
            how.Kinds = how.HolderKinds;
            how.Purse = how.HolderPurse;
            how.PurseCapped = how.HolderPurseCapped;
            how.Bill = how.HolderBill;
            how.Held = false;
            how.HeldForASecondLook = true;
        }

        private static string LeftBecause(Settlement was, Settlement target, in Reckoning how, int lostBefore,
                                             bool cargoSame)
        {
            if (was == null || was == target) return null;
            if (how.Afresh != null && how.Unheld != null)
                return "a market left out while it was marked was weighed again and earns more a day";
            if (how.HolderLost != null) return how.HolderLost;
            if (!how.HolderPriced) return was.Name + " was not priced";
            if (target == null)
                return was.Name + " would earn " + how.HolderRate.ToString("0") + " profit a day on what you carry";
            string against = target.Name + " earns " + how.Rate.ToString("0") + " profit a day against " + was.Name + "'s " +
                             how.HolderRate.ToString("0") +
                             (Options.Current.ConfidenceRanking
                                 ? ", " + how.Judged.ToString("0") + " against " + how.HolderJudged.ToString("0") +
                                   " once each is weighed at the Conf of selling there"
                                 : "");
            if (!cargoSame) return "your cargo changed and " + against;
            return lostBefore >= 0 ? against + " for a second hour in a row" : against;
        }

        private static List<(string where, int units, long value)> OnTheBoard(in Reckoning how)
        {
            if (how.Board == null) return null;
            var board = new List<(string where, int units, long value)>(how.Board.Count);
            for (int i = 0; i < how.Board.Count; i++)
            {
                Weighing one = how.Board[i];
                if (one.Where != null) board.Add((one.Where.StringId, one.Units, one.Value));
            }
            return board;
        }

        private static void Told(in Reckoning how)
        {
            _toldValue = how.Board == null ? -1L : how.Value;
            _toldUnits = how.Units;
            _toldHeld = how.Held;
            _toldSecondLook = how.HeldForASecondLook;
            _toldNext = how.RunnerUp?.StringId;
            _toldBoard.Clear();
            for (int i = 0; how.Board != null && i < how.Board.Count; i++)
            {
                Weighing one = how.Board[i];
                if (one.Where != null)
                    _toldBoard[one.Where.StringId] =
                        (Tongue.Named(one.Where.Name, one.Where.StringId), one.Units, one.Value);
            }
        }

        private static void SayItWeighedAgain(Settlement target, in Reckoning how)
        {
            if (!Options.Current.ExtendedDebugLogging) return;
            if (Marks.WorthSayingAgain(how.Value, how.Units, how.Held, _toldValue, _toldUnits, _toldHeld) ||
                how.HeldForASecondLook != _toldSecondLook)
            {
                Log.Write("map marker weighed your cargo again and stayed on " + target.Name + ": " + Why(how) +
                          WhileTheMapShowsTheBuyTown(true));
                Ultra(how, board: false);
                SayWhatElseMoved(target, how, alongside: true);
                Told(how);
            }
            else if (SayWhatElseMoved(target, how, alongside: false)) Told(how);
            if (how.Value == _saidValue && how.Rate == _saidRate) return;
            Remember(target, how);
        }

        private static bool SayWhatElseMoved(Settlement target, in Reckoning how, bool alongside)
        {
            if (how.Board == null) return false;
            how.Board.Sort(FastestFirst);
            var (joined, changed, gone) = Marks.WhatMovedOnTheBoard(OnTheBoard(how), _toldBoard);
            bool nextMoved = !string.Equals(how.RunnerUp?.StringId, _toldNext, System.StringComparison.Ordinal);
            if (joined.Count == 0 && changed.Count == 0 && gone.Count == 0 && !nextMoved) return false;
            var said = new List<string>();
            for (int i = 0; i < how.Board.Count; i++)
            {
                Weighing one = how.Board[i];
                if (one.Where == null || one.Where == target) continue;
                string id = one.Where.StringId;
                bool fresh = joined.Contains(id);
                if (!fresh && !changed.Contains(id)) continue;
                string row = Tongue.Named(one.Where.Name, id) + (fresh ? " newly priced, " : " now ") + one.Units +
                             " unit(s) for " + one.Value + " gold at " + one.Rate.ToString("0") + " profit a day";
                if (!fresh) row += ", was " + _toldBoard[id].units + " unit(s) for " + _toldBoard[id].value + " gold";
                said.Add(row);
            }
            for (int i = 0; i < gone.Count; i++)
                said.Add(_toldBoard[gone[i]].name + " no longer priced, was " + _toldBoard[gone[i]].units +
                         " unit(s) for " + _toldBoard[gone[i]].value + " gold");
            if (nextMoved)
                said.Add(how.RunnerUp == null
                    ? "no other market it priced would take any of it now"
                    : "the next best is now " + how.RunnerUp.Name + " at " + how.RunnerUpRate.ToString("0") +
                      " profit a day for " + how.RunnerUpValue + " gold");
            if (said.Count == 0) return false;
            Log.Write(alongside
                ? "  and of the other markets it priced, " + string.Join("; ", said)
                : "map marker weighed your cargo again and stayed on " + target.Name + ", still " + how.Units +
                  " unit(s) for " + how.Value + " gold, now " + how.Rate.ToString("0") +
                  " profit a day, and only other markets moved: " + string.Join("; ", said) +
                  WhileTheMapShowsTheBuyTown(true));
            return true;
        }

        private static void Remember(Settlement target, in Reckoning how)
        {
            _saidValue = how.Value;
            _saidRate = how.Rate;
            string lookingAt = target == null ? null : target.StringId;
            _lastValue = target == null ? 0L : how.Value;
            _lastAt = Freshness.Hour;
            if (Marks.FirstLookStands(_markedId, lookingAt, _markedCargo, _cargoHeld, _markedValue)) return;
            _markedCargo = _cargoHeld;
            _markedId = lookingAt;
            _markedValue = target == null ? 0L : how.Value;
            _markedEarned = target == null ? 0L : how.Value - how.Cost;
            _markedUnits = how.Units;
            _markedRate = how.Rate;
            _markedDays = how.Days;
            _markedAt = Freshness.Hour;
        }

        internal static void NoteTheWayOut(Settlement from)
        {
            if (from == null) return;
            _walkedOutOf = from;
            _justWalkedOut = true;
            _beatenOnTheRoad.Clear();
            _gatePending = true;
        }

        private static void WhatItSaidOnTheWayOut(Settlement target, in Reckoning how)
        {
            if (!_justWalkedOut) return;
            _justWalkedOut = false;
            _outMarkId = target == null ? null : target.StringId;
            _outValue = target == null ? 0L : how.Value;
            _outEarned = target == null ? 0L : how.Value - how.Cost;
            _outUnits = how.Units;
            _outRate = how.Rate;
            _outDays = how.Days;
            _outAt = Freshness.Hour;
        }

        internal static void ScoreTheMark(Settlement site, int units, int gold, int profit)
        {
            if (!Options.Current.ExtendedDebugLogging) return;
            Shadow.NoteASale(site, profit);
            bool wayIn = Marks.TheFigureOnTheWayInScores(site?.StringId, _markedId, _wayIn.Id, _wayIn.Value);
            HeldFigure held = TheFigureItHolds();
            if (wayIn) HoldTheFigure(_wayIn);
            ScoreTheFigureItHeld(site, units, gold);
            if (wayIn) HoldTheFigure(held);
            _wayIn = default(HeldFigure);
            ScoreWhatItSaidOnTheWayOut(site, units, gold, profit);
        }

        private static HeldFigure TheFigureItHolds() => new HeldFigure
        {
            Id = _markedId,
            Value = _markedValue,
            Earned = _markedEarned,
            Units = _markedUnits,
            Rate = _markedRate,
            Days = _markedDays,
            At = _markedAt,
            Last = _lastValue,
            LastAt = _lastAt
        };

        private static void HoldTheFigure(HeldFigure figure)
        {
            _markedId = figure.Id;
            _markedValue = figure.Value;
            _markedEarned = figure.Earned;
            _markedUnits = figure.Units;
            _markedRate = figure.Rate;
            _markedDays = figure.Days;
            _markedAt = figure.At;
            _lastValue = figure.Last;
            _lastAt = figure.LastAt;
        }

        private static void ScoreWhatItSaidOnTheWayOut(Settlement site, int units, int gold, int profit)
        {
            if (site == null || _walkedOutOf == null || _outMarkId == null) return;
            if (site.StringId != _outMarkId || _outValue <= 0L) return;
            long said = _outValue;
            _outValue = 0L;
            float ride = TradeMath.DaysSince(_outAt, Freshness.Hour);
            float held = TradeMath.HeldShare(said > int.MaxValue ? int.MaxValue : (int)said, gold);
            float aDay = TradeMath.PerDay(profit, ride);
            Log.Write("marker check on the way out of " + _walkedOutOf.Name + ": it marked " + site.Name + " for " +
                      _outUnits + " unit(s) worth " + said + " gold, " + _outEarned + " of it profit, " +
                      _outRate.ToString("0") + " profit a day, about " +
                      _outDays.ToString("0.#", CultureInfo.InvariantCulture) + " day(s) away; the ride took " +
                      Scoring.Figure(ride) + " day(s) and you sold " + units + " unit(s) for " + gold + " gold, " +
                      profit + " of it profit, " + aDay.ToString("0") + " profit a day" +
                      (held == TradeMath.NoShareToGive ? "" : ", " + Scoring.Share(held) + " of the gold it said") +
                      (_outRate > 0f ? " and " + Scoring.Share(aDay / _outRate) + " of the profit a day it said" : ""));
        }

        private static void ScoreTheFigureItHeld(Settlement site, int units, int gold)
        {
            if (site == null || _markedId == null || site.StringId != _markedId) return;
            if (_markedValue <= 0L) return;
            long said = _markedValue;
            long last = _lastValue;
            int lastAt = _lastAt;
            _markedValue = 0L;
            _lastValue = 0L;
            float since = TradeMath.DaysSince(_markedAt, Freshness.Hour);
            if (Scoring.TooSoonToSay(_markedDays, since))
            {
                Log.Write("marker check at " + site.Name + ": it marked this market about " +
                          _markedDays.ToString("0.#", CultureInfo.InvariantCulture) + " day(s) away and you walked in " +
                          Scoring.Figure(since) + " day(s) later, too soon to say anything about what it marked on");
                return;
            }
            float held = TradeMath.HeldShare(said > int.MaxValue ? int.MaxValue : (int)said, gold);
            float heldLast = TradeMath.HeldShare(last > int.MaxValue ? int.MaxValue : (int)last, gold);
            Log.Write("marker check at " + site.Name + ": it marked this market for " + _markedUnits +
                      " unit(s) worth " + said + " gold, " + _markedEarned + " of it profit, " +
                      _markedRate.ToString("0") +
                      " profit a day, about " + _markedDays.ToString("0.#", CultureInfo.InvariantCulture) + " day(s) away; you walked in " +
                      Scoring.Figure(since) + " day(s) later and sold " + units + " unit(s) for " + gold +
                      (held == TradeMath.NoShareToGive
                          ? ""
                          : ", " + Scoring.Share(held) + " of what it marked on") +
                      (last == said || heldLast == TradeMath.NoShareToGive
                          ? ""
                          : "; its last look, " + Scoring.Figure(TradeMath.DaysSince(lastAt, Freshness.Hour)) +
                            " day(s) before you walked in, came to " + last + " gold, and the sale was " +
                            Scoring.Share(heldLast) + " of that"));
        }

        private const string TheMarketLeftAlone =
            "the market TradeLord last traded at, until you come back to it";

        private const string TheMarketThatKept =
            "where Hold cargo for the best market kept your goods for the Sell At they were bought for, until you walk into another market";

        private static string Why(in Reckoning how)
        {
            if (how.Carried == 0) return "nothing in your cargo is yours to sell";
            if (how.Best == null)
                return "of the " + how.Weighed + " market(s) it looked at, " + how.Refused +
                       " would pay too little for any of the " + how.Carried + " good(s) you carry to " +
                       "clear Minimum profit margin, " + how.TooPoor +
                       " have too little gold for one unit of any that does, " +
                       how.NoRoad + " have no road it could find, " +
                       how.PastCeiling + " are past your travel ceilings and " + how.NoTill +
                       " have no gold at all" +
                       (how.Unseen > 0
                           ? ", " + how.Unseen + " have no price you have seen for anything you carry"
                           : "") +
                       (how.CameBackTo != null
                           ? ", and it leaves out " + how.CameBackTo.Name + ", " + TheMarketLeftAlone
                           : "") +
                       (how.KeptFor != null
                           ? ", and it leaves out " + how.KeptFor.Name + ", " + TheMarketThatKept
                           : "");
            return how.Kinds + " of the " + how.Carried + " good(s) you carry clear Minimum profit " +
                   "margin there, " + how.Units + " unit(s) for " + how.Value + " gold, " +
                   (how.Value - how.Cost) + " of it profit" +
                   (how.PurseCapped
                       ? ", which is all that " + MarketKind(how.Best) + "'s purse of " + how.Purse + " can take"
                       : how.Purse == PurseUnread
                           ? ", its purse left unread as Live world prices is off"
                           : " against a " + MarketKind(how.Best) + " purse of " + how.Purse) +
                   ", about " + how.Days.ToString("0.#", CultureInfo.InvariantCulture) + " day(s) away" +
                   ", so " + how.Rate.ToString("0") + " profit a day" + TheNextBest(how) +
                   (how.Afresh != null && how.Unheld != null
                       ? ", marked afresh because " + how.Afresh.Name + ", left out while " + how.Unheld.Name +
                         " was marked, now earns more a day than it"
                       : "");
        }

        private static string MarketKind(Settlement s) => s != null && s.IsVillage ? "village" : "town";

        private static string TheNextBest(in Reckoning how)
        {
            if (how.RunnerUp == null) return ", and no other market it priced would take any of it";
            string next = how.RunnerUp.Name + ", the next best it priced, at " +
                          how.RunnerUpRate.ToString("0") + " profit a day for " +
                          how.RunnerUpValue + " gold";
            string weighed = how.OneBasis
                ? ", " + (how.Judged / TradeMath.TheMarkedTownHoldsBy).ToString("0") + " against " +
                  how.RunnerUpJudged.ToString("0") + " once each is weighed at the Conf of selling there"
                : "";
            if (how.HeldForAComeback)
                return ", and it holds the mark against " + next + weighed +
                       ", which it left on the road within the day";
            if (how.HeldForASecondLook)
                return ", and it holds the mark against " + next + weighed +
                       ", until another market earns more in a later hour";
            if (how.Held)
                return ", and it holds the mark against " + next + weighed +
                       ", because the marker only moves for a clear gain";
            if (how.RunnerUpRate > how.Rate)
                return ", chosen over " + next + ", because once each is weighed at the Conf of selling there it " +
                       "comes to " + how.Judged.ToString("0") + " against " + how.RunnerUpJudged.ToString("0");
            return ", ahead of " + next;
        }

        private static readonly System.Comparison<Weighing> FastestFirst =
            (x, y) => x.Judged != y.Judged ? y.Judged.CompareTo(x.Judged)
                                           : string.CompareOrdinal(x.Where.StringId, y.Where.StringId);

        private static void Ultra(in Reckoning how, bool board)
        {
            if (!Options.Current.ExtendedDebugLogging) return;
            var said = new List<string>();
            if (how.Best != null)
            {
                said.Add("  ultralog: what it marked " + how.Best.Name + " on");
                said.Add("    " + Travel.TheRideTo(how.Best));
                said.Add("    " + Travel.TheRoadsOthersRide());
                string villages = Forecast.TheVillagesSend();
                if (villages != null) said.Add("    " + villages);
                string caravans = Forecast.TheCaravansMeet();
                if (caravans != null) said.Add("    " + caravans);
                string unseen = Forecast.TheCaravansNotYetBound();
                if (unseen != null) said.Add("    " + unseen);
                if (how.Bill != null)
                    for (int i = 0; i < how.Bill.Count; i++)
                    {
                        Share share = how.Bill[i];
                        said.Add("    " + share.Good + ": " + share.Moved + " of the " + share.Amount +
                                 " you carry, " + (share.Last == share.Price
                                     ? share.Price + " a unit"
                                     : share.Price + (share.Last < share.Price ? " a unit down to "
                                                                               : " a unit up to ") +
                                       share.Last) +
                                 (share.Today > 0 && share.Today != share.Price
                                     ? ", " + share.Today + " a unit today before what is on its way lands"
                                     : "") +
                                 ", " + share.Fetched + " gold, cost " + share.Paid + " a unit = " +
                                 share.Cost + " gold, profit " + (share.Fetched - share.Cost));
                    }
                said.Add("    " + how.Value + " gold in all, of which " + how.Cost +
                         " is what it cost you, so it marked on the " + (how.Value - how.Cost) +
                         (how.PurseCapped
                             ? ", which is all that " + MarketKind(how.Best) + "'s purse of " + how.Purse +
                               " can take"
                             : ""));
            }
            if (board && how.Board != null && how.Board.Count > 0)
            {
                how.Board.Sort(FastestFirst);
                said.Add("  ultralog: the " + how.Board.Count + " market(s) it priced, best first");
                for (int i = 0; i < how.Board.Count; i++)
                {
                    Weighing one = how.Board[i];
                    said.Add("    " + Tongue.Named(one.Where.Name, one.Where.StringId).PadRight(18) +
                             one.Days.ToString("0.00", CultureInfo.InvariantCulture).PadLeft(6) + " day(s) " +
                             one.Units.ToString().PadLeft(5) + " unit(s) " +
                             one.Value.ToString().PadLeft(9) + " gold " +
                             one.Earned.ToString().PadLeft(9) + " profit " +
                             one.Rate.ToString("0").PadLeft(9) + " profit a day" +
                             (one.Judged.ToString("0") == one.Rate.ToString("0")
                                 ? ""
                                 : ", weighed " + one.Judged.ToString("0")) +
                             (one.Conf == null ? "" : ", " + one.Conf) +
                             (one.Where == how.Best ? "  (marked)" : ""));
                }
            }
            if (how.Carried > 0)
            {
                said.Add("  ultralog: " + how.Weighed + " market(s) weighed, " + how.Told +
                         " priced, " + how.Refused + " would pay too little for anything you carry" +
                         (how.RefusedUnpriced > 0
                             ? " (" + how.RefusedUnpriced + " of them left unpriced, as not even the most a " +
                               "forecast lets them pay clears your margin)"
                             : "") + ", " + how.TooPoor +
                         " have too little gold for one unit of anything that clears your margin, " +
                         how.Left + " left unpriced once no price they could pay would beat " +
                         how.Bar.ToString("0") +
                         (how.Bar.ToString("0") == how.Rate.ToString("0")
                             ? " profit a day"
                             : " profit a day as weighed at the Conf of selling there") + ", in " +
                         how.Took.ToString("0.0", CultureInfo.InvariantCulture) + " ms" +
                         (how.LongerRoad > 0
                             ? ", " + how.LongerRoad + " of those left once the road there was timed longer than the " +
                               "straight line"
                             : ""));
                said.Add("  ultralog: left out before pricing, " + how.NoTill +
                         " with nothing in the till, " +
                         (how.Unseen > 0 ? how.Unseen + " with no price you have seen, " : "") +
                         how.PastCeiling + " past your travel ceilings, " +
                         how.NoRoad + " with no road it could find, " + how.Shut +
                         " under siege, raided or shut, " + how.AtWar + " at war with you" +
                         (how.CameBackTo != null
                             ? ", and " + how.CameBackTo.Name + ", " + TheMarketLeftAlone
                             : "") +
                         (how.KeptFor != null
                             ? ", and " + how.KeptFor.Name + ", " + TheMarketThatKept
                             : ""));
            }
            if (said.Count > 0) Log.WriteMany(said);
        }

        private static ItemObject TheStalestYouCarryAt(
            List<(EquipmentElement item, int amount, int worth, TradeMath.DearFirst floors)> cargo, Settlement s)
        {
            ItemObject stalest = cargo[0].item.Item;
            LedgerBehavior ledger = LedgerBehavior.Instance;
            if (Options.Current.Omniscient || ledger == null) return stalest;
            float oldest = ledger.ObservationAgeDays(stalest, s);
            for (int i = 1; i < cargo.Count; i++)
            {
                ItemObject one = cargo[i].item.Item;
                float age = ledger.ObservationAgeDays(one, s);
                if (age <= oldest) continue;
                oldest = age;
                stalest = one;
            }
            return stalest;
        }

        private static List<(EquipmentElement item, int amount, int worth, TradeMath.DearFirst floors)> WhatYouCarryToSell(
            MobileParty party)
        {
            int version = party.ItemRoster.VersionNo;
            if (_cargo != null && Freshness.Fresh(ref _cargoStamp) &&
                version == _cargoVersion) return _cargo;
            Freshness.Taken(ref _cargoStamp);
            _cargoVersion = version;
            ISet<string> locked = TradePolicy.LockedKeys();
            var keepBack = TradePolicy.KeptBack(party.ItemRoster, TradeActionBehavior.TheVisit,
                                                sim: false, out var awaited);
            var cargo = new List<(EquipmentElement item, int amount, int worth, TradeMath.DearFirst floors)>();
            float today = (float)CampaignTime.Now.ToDays;
            for (int i = 0; i < party.ItemRoster.Count; i++)
            {
                ItemRosterElement el = party.ItemRoster.GetElementCopyAtIndex(i);
                if (!TradePolicy.MaySell(el, locked, keepBack, awaited, out int keep)) continue;
                if (el.Amount - keep <= 0) continue;
                int worth = TradePolicy.WorthToBeat(el.EquipmentElement);
                Batch[] costs = LedgerBehavior.Instance?.UnitCosts(el.EquipmentElement, el.Amount);
                int covers = Options.Current.CostBasisMode == 0 && costs != null
                    ? TradeMath.WhatTheAverageCovers(worth, Options.Current.MinProfitMargin)
                    : int.MaxValue;
                int unknown = el.Amount - TradeMath.UnitsIn(costs);
                cargo.Add((el.EquipmentElement, el.Amount - keep, worth,
                           Options.Current.CostBasisMode == Options.CostOfEachUnit
                               ? TradeMath.DearFirst.EachAtItsOwnCost(costs, worth, unknown, Options.Current.MinProfitMargin,
                                                                      today, Options.Current.SellAtCostAfterDays)
                               : new TradeMath.DearFirst(costs, covers, worth, unknown)));
            }
            _cargo = cargo;
            _cargoHeld = Held(cargo);
            return cargo;
        }

        private static List<(string good, int amount, bool food)> Held(
            List<(EquipmentElement item, int amount, int worth, TradeMath.DearFirst floors)> cargo)
        {
            var held = new List<(string good, int amount, bool food)>(cargo.Count);
            for (int i = 0; i < cargo.Count; i++)
            {
                EquipmentElement el = cargo[i].item;
                if (el.Item == null) continue;
                held.Add((el.ItemModifier == null ? el.Item.StringId : el.Item.StringId + "@" + el.ItemModifier.StringId,
                          cargo[i].amount, el.Item.IsFood));
            }
            return held;
        }

        private static readonly Dictionary<(Settlement site, ItemObject item, ItemModifier kind, MobileParty party, float ride), Paying>
            _payings = new Dictionary<(Settlement, ItemObject, ItemModifier, MobileParty, float), Paying>();
        private static int _payingsHeld;

        internal static void HoldThePayings()
        {
            if (_payingsHeld++ == 0) _payings.Clear();
        }

        internal static void LetThePayingsGo()
        {
            if (_payingsHeld > 0 && --_payingsHeld == 0) _payings.Clear();
        }

        private static Paying WhatThatMarketPays(Settlement site, SettlementComponent market,
                                                 EquipmentElement el, MobileParty party, float ride)
        {
            if (_payingsHeld <= 0 || site == null || el.Item == null || el.IsQuestItem)
                return new Paying(site, market, el, party, ride);
            var key = (site, el.Item, el.ItemModifier, party, ride);
            if (!_payings.TryGetValue(key, out Paying pays)) _payings[key] = pays = new Paying(site, market, el, party, ride);
            return pays;
        }

        internal static Buyers BestBuyersOf(EquipmentElement el, int units)
        {
            Buyers found = default(Buyers);
            MobileParty party = MobileParty.MainParty;
            List<(Settlement town, int price)> markets =
                el.Item == null || units <= 0 || party == null ? null : LedgerBehavior.Instance?.EverySell(el.Item);
            var pressure = markets == null ? null : LedgerBehavior.CaravanPressure();
            for (int i = 0; markets != null && i < markets.Count; i++)
            {
                Settlement town = markets[i].town;
                SettlementComponent market = town?.SettlementComponent;
                if (market == null) continue;
                float ride = Travel.EstimateDaysFromParty(town);
                if (TradeMath.OutOfReach(ride) || !LedgerBehavior.WithinTravelCeiling(town, ride)) continue;
                int purse = PurseOf(town, ride);
                Paying pays = WhatThatMarketPays(town, market, el, party, ride);
                var one = new Buyer
                {
                    Town = town, Days = ride, Purse = purse, First = pays.At(0), Pays = pays,
                    Total = TradeMath.WhatALadderPays(pays.At, units, purse)
                };
                if (one.First <= 0 || one.Total <= 0L) continue;
                one.Score = Plan.SaleScore(el.Item, town, one.Total, (long)one.First * units, units, ride, true, 0,
                                           pressure.TryGetValue(town, out int caravans) ? caravans : 0, out _, out _);
                if (found.Best.Town == null || one.Score > found.Best.Score)
                {
                    found.Next = found.Best;
                    found.Best = one;
                }
                else if (found.Next.Town == null || one.Score > found.Next.Score)
                    found.Next = one;
            }
            return found;
        }

        private static (int unbought, int worth)[] StillUnbought(
            MobileParty party, List<(EquipmentElement item, int amount, int worth, TradeMath.DearFirst floors)> cargo)
        {
            var still = new (int unbought, int worth)[cargo.Count];
            for (int at = 0; at < cargo.Count; at++)
            {
                int stack = party.ItemRoster.FindIndexOfElement(cargo[at].item);
                int held = stack >= 0 ? party.ItemRoster.GetElementNumber(stack) : cargo[at].amount;
                int unbought = System.Math.Max(0, cargo[at].amount - (held - cargo[at].floors.Unknown));
                still[at] = (unbought, unbought > 0 ? TradePolicy.WorthToBeatUnbought(cargo[at].item) : 0);
            }
            return still;
        }

        private static long MostThisCargoCouldFetch(
            Settlement site, SettlementComponent market, MobileParty party,
            List<(EquipmentElement item, int amount, int worth, TradeMath.DearFirst floors)> cargo,
            (int unbought, int worth)[] still)
        {
            long most = 0L;
            float margin = Options.Current.MinProfitMargin;
            for (int at = 0; at < cargo.Count; at++)
            {
                int quoted = Options.Current.Omniscient
                    ? Priced.At(market, cargo[at].item, party, true)
                    : LedgerBehavior.Instance?.SeenSellPrice(cargo[at].item, site) ?? 0;
                if (!Marks.SomeUnitCouldClear(quoted, still[at].unbought, still[at].worth,
                                              cargo[at].amount - still[at].unbought, cargo[at].floors, margin))
                    continue;
                most += (long)TradeMath.MostAForecastCanReach(quoted) * cargo[at].amount;
            }
            return most;
        }

        private static Takings WhatItWouldSell(
            Settlement site, SettlementComponent market, MobileParty party, float ride,
            List<(EquipmentElement item, int amount, int worth, TradeMath.DearFirst floors)> cargo,
            int gold, List<Share> bill, Settlement sellMark = null)
        {
            float share = Options.Current.HoldCargoForBestMarket;
            bool asTheMark = sellMark == null || sellMark == site;
            return WhatItWouldFetch(site, market, party, ride, cargo, gold, bill,
                                    WhatTheMarkWouldKeep(site, ride, cargo, share, asTheMark,
                                                         asTheMark ? null : sellMark), share);
        }

        private static Takings WhatItWouldFetch(
            Settlement site, SettlementComponent market, MobileParty party, float ride,
            List<(EquipmentElement item, int amount, int worth, TradeMath.DearFirst floors)> cargo,
            int gold, List<Share> bill, int[][] keptFor = null, float share = 0f)
        {
            Takings took = default(Takings);
            bool eachAtItsOwnCost = Options.Current.CostBasisMode == Options.CostOfEachUnit;
            var order = new List<(Paying pays, long gain, int at)>(cargo.Count);
            var paying = new Paying[cargo.Count];
            var stacks = new int[cargo.Count];
            var unbought = new int[cargo.Count];
            for (int at = 0; at < cargo.Count; at++)
            {
                Paying pays = WhatThatMarketPays(site, market, cargo[at].item, party, ride);
                int first = pays.At(0);
                int stack = party.ItemRoster.FindIndexOfElement(cargo[at].item);
                int held = stack >= 0 ? party.ItemRoster.GetElementNumber(stack) : cargo[at].amount;
                long gain = first > 0 ? ((long)first - cargo[at].worth) * held : 0L;
                order.Add((pays, gain > 0L ? gain : 0L, at));
                paying[at] = pays;
                stacks[at] = held;
                unbought[at] = System.Math.Max(0, cargo[at].amount - (held - cargo[at].floors.Unknown));
            }
            order.Sort(TheStackThatMakesTheMostFirst);
            var lines = new Share[cargo.Count];
            var sold = new List<int>(cargo.Count);
            foreach (var (pays, _, at) in order)
            {
                if (unbought[at] <= 0) continue;
                int loose = TradePolicy.WorthToBeatUnbought(cargo[at].item);
                long fetched = 0L;
                int moved = 0;
                for (int u = 0; u < unbought[at]; u++)
                {
                    int price = pays.At(u);
                    if (price <= 0) break;
                    if (!TradeMath.ProfitAcceptable(loose, price, Options.Current.MinProfitMargin)) break;
                    if (took.Value + fetched + price > gold) { took.PurseCapped = true; break; }
                    if (moved == 0) lines[at].Price = price;
                    lines[at].Last = price;
                    fetched += price;
                    moved++;
                }
                if (moved == 0) continue;
                long cost = (long)loose * moved;
                took.Value += fetched;
                took.Cost += cost;
                took.Units += moved;
                took.Weight += moved * Carry.Weighs(cargo[at].item.Item);
                lines[at].Moved = moved;
                lines[at].Cost = cost;
                lines[at].Fetched = fetched;
                sold.Add(at);
            }
            var resorted = new List<(Paying pays, long gain, int at)>(order.Count);
            foreach (var (pays, _, at) in order)
            {
                int taken = lines[at].Moved;
                int next = pays.At(taken);
                long gain = next > 0 ? ((long)next - cargo[at].worth) * (stacks[at] - taken) : 0L;
                resorted.Add((pays, gain > 0L ? gain : 0L, at));
            }
            resorted.Sort(TheStackThatMakesTheMostFirst);
            foreach (var (pays, _, at) in resorted)
            {
                var (item, amount, worth, floors) = cargo[at];
                TradeMath.DearFirst walk = floors.WithoutTheUnknown();
                int from = lines[at].Moved;
                int paidFor = amount - unbought[at];
                long fetched = 0L, booked = 0L;
                int moved = 0;
                for (int u = from; u < from + paidFor; u++)
                {
                    int price = pays.At(u);
                    if (price <= 0) break;
                    if (!walk.Clears(price, Options.Current.MinProfitMargin)) break;
                    if (keptFor != null && TradeRules.KeptForTheMark(price, keptFor[at], paidFor - moved, share)) break;
                    if (took.Value + fetched + price > gold) { took.PurseCapped = true; break; }
                    booked += walk.Took();
                    if (from + moved == 0) lines[at].Price = price;
                    lines[at].Last = price;
                    fetched += price;
                    moved++;
                }
                if (moved == 0) continue;
                long cost = eachAtItsOwnCost ? booked : (long)worth * moved;
                took.Value += fetched;
                took.Cost += cost;
                took.Units += moved;
                took.Weight += moved * Carry.Weighs(item.Item);
                if (from == 0) sold.Add(at);
                lines[at].Moved += moved;
                lines[at].Cost += cost;
                lines[at].Fetched += fetched;
            }
            foreach (int at in sold)
            {
                took.Kinds++;
                Paying pays = paying[at];
                Share line = lines[at];
                EquipmentElement item = cargo[at].item;
                bill?.Add(new Share
                {
                    Item = item.Item,
                    Good = item.Item == null ? "" : Tongue.Named(item.Item.Name, item.Item.StringId),
                    Amount = cargo[at].amount,
                    Moved = line.Moved,
                    Price = line.Price,
                    Last = line.Last,
                    Today = pays.OnItsWay ? pays.Today : 0,
                    Paid = (int)System.Math.Round((double)line.Cost / line.Moved),
                    Cost = line.Cost,
                    Fetched = line.Fetched
                });
            }
            return took;
        }

        private static readonly System.Comparison<(Paying pays, long gain, int at)> TheStackThatMakesTheMostFirst =
            (x, y) => x.gain != y.gain ? y.gain.CompareTo(x.gain) : x.at.CompareTo(y.at);

        private static readonly
            System.Comparison<(Settlement s, SettlementComponent market, int gold, float days)>
            FastestPurseFirst = (x, y) =>
            {
                float faster = TradeMath.PerDay(x.gold, x.days);
                float slower = TradeMath.PerDay(y.gold, y.days);
                return faster != slower ? slower.CompareTo(faster)
                                        : string.CompareOrdinal(x.s.StringId, y.s.StringId);
            };

        private static void TheMarkedTownFirst(
            List<(Settlement s, SettlementComponent market, int gold, float days)> reachable, Settlement holder)
        {
            if (holder == null) return;
            for (int at = 1; at < reachable.Count; at++)
            {
                if (reachable[at].s != holder) continue;
                var held = reachable[at];
                reachable.RemoveAt(at);
                reachable.Insert(0, held);
                return;
            }
        }

        private static Settlement TheMarkFairlyWeighed(out Reckoning how)
        {
            Settlement best = BestSellTownForCargo(out how, _picked);
            if (how.Afresh == null || best == null || best != _picked)
            {
                how.Afresh = null;
                return best;
            }
            Settlement back = how.Afresh;
            List<string> compared = how.Compared;
            best = BestSellTownForCargo(out how, null);
            how.Afresh = back;
            how.Unheld = _picked;
            how.Compared = compared;
            return best;
        }

        private static float RateThere((Settlement s, SettlementComponent market, int gold, float days) one,
                                       MobileParty party,
                                       List<(EquipmentElement item, int amount, int worth, TradeMath.DearFirst floors)> cargo)
        {
            float ride = Travel.EstimateDaysFromParty(one.s);
            if (TradeMath.OutOfReach(ride)) return 0f;
            int gold = PurseOf(one.s, ride);
            if (gold <= 0) return 0f;
            Takings took = WhatItWouldSell(one.s, one.market, party, ride, cargo, gold, null);
            if (took.Value <= 0L) return 0f;
            long total = took.Value > gold ? gold : took.Value;
            return TradeMath.PerDay(total - took.Cost, ride);
        }

        private static Settlement OutEarnsTheMark(
            List<(Settlement s, SettlementComponent market, int gold, float days)> reachable, Settlement holder,
            MobileParty party, List<(EquipmentElement item, int amount, int worth, TradeMath.DearFirst floors)> cargo,
            List<string> compared)
        {
            int mine = -1;
            for (int at = 0; at < reachable.Count; at++)
                if (reachable[at].s == holder) { mine = at; break; }
            Settlement back = null;
            float marked = 0f;
            float best = 0f;
            bool priced = false;
            for (int at = 0; at < reachable.Count; at++)
            {
                Settlement s = reachable[at].s;
                if (!_owedAFairLook.Contains(s.StringId)) continue;
                compared.Add(s.StringId);
                if (mine < 0) continue;
                if (!priced) { marked = RateThere(reachable[mine], party, cargo); priced = true; }
                float rate = RateThere(reachable[at], party, cargo);
                if (!Marks.OutEarns(rate, marked) || (back != null && rate <= best)) continue;
                best = rate;
                back = s;
            }
            return back;
        }

        internal const int PurseUnread = int.MaxValue;

        internal static int PurseOf(Settlement s, float days) =>
            Options.Current.Omniscient
                ? TradeRules.WhatTheTillCanPay(Forecast.TillOnArrival(s, days), s.IsVillage)
                : PurseUnread;

        private static string TheCaravansPayIn(Settlement s, float ride)
        {
            int takesIn = Forecast.TillTakesInBefore(s, ride);
            return takesIn > 0 ? " while the caravans buying there pay " + takesIn + " into it, after the game's tax" : "";
        }

        private static int PurseAtMost(Settlement s) =>
            Options.Current.Omniscient
                ? TradeRules.WhatTheTillCanPay(Forecast.TillAtMost(s), s.IsVillage)
                : PurseUnread;

        private static bool SeenAnyOf(
            List<(EquipmentElement item, int amount, int worth, TradeMath.DearFirst floors)> cargo, Settlement s)
        {
            LedgerBehavior ledger = LedgerBehavior.Instance;
            if (ledger == null) return false;
            foreach (var (item, _, _, _) in cargo)
                if (ledger.SeenSellPrice(item, s) > 0) return true;
            return false;
        }

        private static Settlement BestSellTownForCargo(out Reckoning how, Settlement holder)
        {
            how = default(Reckoning);
            MobileParty party = MobileParty.MainParty;
            if (party == null) return null;
            bool ultra = Options.Current.ExtendedDebugLogging;
            var cargo = WhatYouCarryToSell(party);
            how.Carried = cargo.Count;
            if (cargo.Count == 0) return null;
            EngineTally.Marker++;

            var reachable = new List<(Settlement s, SettlementComponent market, int gold, float days)>();
            foreach (Settlement s in Settlement.All)
            {
                SettlementComponent market = s.SettlementComponent;
                if (market == null) continue;
                if (s == party.CurrentSettlement) continue;
                if (TradeActionBehavior.StillTheSameArrival(s)) continue;
                if (!TradeActionBehavior.IsMarket(s)) continue;
                if (TradeActionBehavior.MarkerLeavesItOut(s)) { how.CameBackTo = s; continue; }
                if (s.StringId == _keptForItsSellAt) { how.KeptFor = s; continue; }
                if (LedgerBehavior.UnderAttack(s) || LedgerBehavior.VillageShut(s)) { how.Shut++; continue; }
                if (Options.Current.ExcludeHostileTowns && LedgerBehavior.IsHostile(s))
                { how.AtWar++; continue; }
                how.Weighed++;
                if (!Options.Current.Omniscient && !SeenAnyOf(cargo, s)) { how.Unseen++; continue; }
                int purse = PurseAtMost(s);
                if (purse <= 0) { how.NoTill++; continue; }
                float cap = LedgerBehavior.TravelCeiling(s);
                float soonest = Travel.StraightDaysFromParty(s);
                if (cap <= 0f) { reachable.Add((s, market, purse, soonest)); continue; }
                if (soonest > cap) { how.PastCeiling++; continue; }
                float ride = Travel.EstimateDaysFromParty(s);
                if (TradeMath.OutOfReach(ride)) { how.NoRoad++; continue; }
                if (!LedgerBehavior.WithinTravelCeiling(s, ride)) { how.PastCeiling++; continue; }
                reachable.Add((s, market, purse, ride));
            }
            reachable.Sort(FastestPurseFirst);
            if (holder != null && _owedAFairLook.Count > 0)
            {
                how.Compared = new List<string>();
                how.Afresh = OutEarnsTheMark(reachable, holder, party, cargo, how.Compared);
            }
            TheMarkedTownFirst(reachable, holder);
            how.Intended = IntendedTown(cargo, reachable, party, out how.IntendedGoods);
            TheIntendedTownNext(reachable, how.Intended, holder);
            bool oneBasis = how.Intended != null && Options.Current.ConfidenceRanking;
            how.OneBasis = oneBasis;
            var pressure = oneBasis ? LedgerBehavior.CaravanPressure() : null;
            if (ultra) how.Board = new List<Weighing>();
            var still = StillUnbought(party, cargo);

            float bar = 0f;
            int roadless = 0;
            for (int at = 0; at < reachable.Count; at++)
            {
                var (s, market, gold, ride) = reachable[at];
                long could = -1L;
                if (s != holder && s != how.Intended)
                {
                    if (TradeMath.PerDay(gold, ride) <= bar) break;
                    float most = oneBasis ? Confidence.MostItCanBe(ride) : 1f;
                    if (TradeMath.PerDay(gold, ride) * most <= how.RunnerUpJudged) continue;
                    could = MostThisCargoCouldFetch(s, market, party, cargo, still);
                    if (could <= 0L) { how.Refused++; how.RefusedUnpriced++; continue; }
                    float fetches = TradeMath.PerDay(could, ride);
                    if (fetches <= bar || fetches * most <= how.RunnerUpJudged) continue;
                }
                float straight = ride;
                ride = Travel.EstimateDaysFromParty(s);
                if (TradeMath.OutOfReach(ride)) { how.NoRoad++; roadless++; continue; }
                if (could >= 0L && ride > straight &&
                    Marks.TheRoadRulesItOut(gold, could, ride, oneBasis ? Confidence.MostItCanBe(ride) : 1f,
                                            how.RunnerUpJudged))
                {
                    how.LongerRoad++;
                    continue;
                }
                gold = PurseOf(s, ride);
                if (gold <= 0) { how.NoTill++; continue; }
                how.Told++;
                Takings took = WhatItWouldSell(s, market, party, ride, cargo, gold, null);
                if (took.Value <= 0L && took.PurseCapped)
                {
                    how.TooPoor++;
                    if (s == holder)
                    {
                        how.HolderTooPoor = true;
                        how.HolderPoorPurse = gold;
                    }
                    continue;
                }
                if (took.Value <= 0L) { how.Refused++; continue; }
                long total = took.Value > gold ? gold : took.Value;
                long earned = total - took.Cost;
                float rate = TradeMath.PerDay(earned, ride);
                if (s == how.Intended) how.IntendedRate = rate;
                int till = 0;
                long worthThere = 1L;
                if (oneBasis && took.PurseCapped)
                {
                    till = gold;
                    worthThere = WhatItWouldSell(s, market, party, ride, cargo, int.MaxValue, null).Value;
                }
                float judged = rate;
                string confSaid = null;
                if (oneBasis)
                {
                    int caravans = pressure.TryGetValue(s, out int onTheRoad) ? onTheRoad : 0;
                    judged = rate * Plan.SellSide(TheStalestYouCarryAt(cargo, s), s, ride, true, caravans, till,
                                                  worthThere, out Confidence.Parts parts, out float trust);
                    EngineTally.ConfWeighed++;
                    if (parts.Depth < 1f) EngineTally.TillCountedAgainst++;
                    if (parts.Quiet < 1f) EngineTally.TrafficCountedAgainst++;
                    int paysOut = Forecast.TillPaysOutBefore(s, ride);
                    if (paysOut > 0) EngineTally.TillPaidOutFirst++;
                    if (ultra)
                    {
                        confSaid = Confidence.Spelled(parts) + " x trust " + Scoring.Share(trust) +
                                   (till > 0
                                       ? ", its till " + till + " against the " + worthThere +
                                         " your cargo would fetch there"
                                       : ", its till covered the whole sale") +
                                   (paysOut > 0
                                       ? ", and the sellers already on the road want to draw " + paysOut +
                                         " of that till before you arrive, of which it can pay them " +
                                         Forecast.TillPaidOutBefore(s, ride) + TheCaravansPayIn(s, ride) +
                                         ", leaving it " + Forecast.TillOnArrival(s, ride) + " when you get there"
                                       : "") +
                                   ", " + caravans + " caravan(s) and villager(s) at or heading there" +
                                   (Forecast.On && caravans > 0
                                       ? ", counted in its prices and its till, not against its Conf"
                                       : "");
                    }
                }
                float weighed = TradeMath.RateTheMarkHolds(judged, s == holder);
                if (s == how.Intended) how.IntendedJudged = weighed;
                if (s == holder)
                {
                    how.HolderPriced = true;
                    how.HolderValue = total;
                    how.HolderCost = took.Cost;
                    how.HolderRate = rate;
                    how.HolderJudged = weighed;
                    how.HolderDays = ride;
                    how.HolderUnits = took.Units;
                    how.HolderKinds = took.Kinds;
                    how.HolderPurse = gold;
                    how.HolderPurseCapped = took.PurseCapped;
                }
                how.Board?.Add(new Weighing
                {
                    Where = s, Days = ride, Units = took.Units, Value = total,
                    Earned = earned, Rate = rate, Judged = weighed, Conf = confSaid
                });
                if (weighed > bar)
                {
                    bar = weighed;
                    if (how.Best != null && how.Judged > how.RunnerUpJudged)
                    {
                        how.RunnerUp = how.Best;
                        how.RunnerUpValue = how.Value;
                        how.RunnerUpRate = how.Rate;
                        how.RunnerUpJudged = how.Judged;
                    }
                    how.Rate = rate;
                    how.Judged = weighed;
                    how.Value = total;
                    how.Best = s;
                    how.Days = ride;
                    how.Units = took.Units;
                    how.Kinds = took.Kinds;
                    how.Purse = gold;
                    how.PurseCapped = took.PurseCapped;
                    how.Cost = took.Cost;
                }
                else if (weighed > how.RunnerUpJudged)
                {
                    how.RunnerUpJudged = weighed;
                    how.RunnerUpRate = rate;
                    how.RunnerUpValue = total;
                    how.RunnerUp = s;
                }
            }
            how.Bar = bar;
            if (holder != null && !how.HolderPriced)
                how.HolderLost = TheMarkLeftOut(holder, party, cargo, reachable, ref how);
            how.Held = how.Best != null && how.Best == holder && how.RunnerUpRate > how.Rate;
            how.Left = reachable.Count - how.Told - roadless - how.RefusedUnpriced;
            if (ultra && how.Best != null)
            {
                how.Bill = new List<Share>();
                WhatItWouldSell(how.Best, how.Best.SettlementComponent, party, how.Days, cargo, how.Purse, how.Bill);
            }
            if (ultra && how.HolderPriced && how.Best != holder)
            {
                how.HolderBill = new List<Share>();
                WhatItWouldSell(holder, holder.SettlementComponent, party, how.HolderDays, cargo, how.HolderPurse,
                                how.HolderBill);
            }
            return how.Best;
        }

        private static string TheMarkLeftOut(
            Settlement holder, MobileParty party,
            List<(EquipmentElement item, int amount, int worth, TradeMath.DearFirst floors)> cargo,
            List<(Settlement s, SettlementComponent market, int gold, float days)> reachable, ref Reckoning how)
        {
            for (int at = 0; at < reachable.Count; at++)
                if (reachable[at].s == holder)
                    return how.HolderTooPoor
                        ? holder.Name + "'s purse of " + how.HolderPoorPurse +
                          " when you get there cannot pay for one unit of anything you carry that clears Minimum profit margin"
                        : holder.Name + " would pay too little for anything you carry to clear Minimum profit margin";
            SettlementComponent market = holder.SettlementComponent;
            if (market == null) return holder.Name + " has no market";
            if (holder == party.CurrentSettlement || TradeActionBehavior.StillTheSameArrival(holder))
                return "you walked into " + holder.Name;
            if (!TradeActionBehavior.IsMarket(holder)) return holder.Name + " is a market TradeLord is set not to trade with";
            if (TradeActionBehavior.MarkerLeavesItOut(holder))
                return "TradeLord traded at " + holder.Name + " and leaves it out until you come back to it";
            if (holder.StringId == _keptForItsSellAt)
                return "Hold cargo for the best market kept your goods at " + holder.Name +
                       " for the Sell At they were bought for, and the marker leaves it out until you walk into another market";
            if (holder.IsUnderSiege)
            {
                MobileParty besieger = holder.SiegeEvent?.BesiegerCamp?.LeaderParty;
                return holder.Name + " is under siege" + (besieger == null ? "" : " by " + besieger.Name);
            }
            if (holder.IsUnderRaid) return holder.Name + " is being raided";
            if (LedgerBehavior.VillageShut(holder))
                return holder.Name + " is shut, its village " +
                       (holder.Village.VillageState == Village.VillageStates.Looted ? "looted" : holder.Village.VillageState.ToString());
            if (Options.Current.ExcludeHostileTowns && LedgerBehavior.IsHostile(holder))
                return holder.Name + " is at war with you";
            if (!Options.Current.Omniscient && !SeenAnyOf(cargo, holder))
                return holder.Name + " has no price you have seen for anything you carry";
            float ride = Travel.EstimateDaysFromParty(holder);
            if (TradeMath.OutOfReach(ride)) return "no road to " + holder.Name + " could be found";
            int purse = PurseOf(holder, ride);
            if (purse <= 0)
                return holder.Name + "'s purse would be empty when you get there, " + market.Gold + " gold now";
            if (LedgerBehavior.WithinTravelCeiling(holder, ride)) return null;
            return holder.Name + " is " + ride.ToString("0.#", CultureInfo.InvariantCulture) + " day(s) away, past your travel " +
                   "ceiling of " + LedgerBehavior.TravelCeiling(holder).ToString("0.#", CultureInfo.InvariantCulture) + " day(s)";
        }

        internal static void NoteTheWalkIn(Settlement at)
        {
            _beatenOnTheRoad.Clear();
            _gatePending = true;
            if (at?.StringId != _keptForItsSellAt) _keptForItsSellAt = null;
            _walkedInto = at?.StringId;
            _markedOnTheWayIn = _picked?.StringId;
            _wayIn = _markedId != null && _markedId == at?.StringId ? TheFigureItHolds() : default(HeldFigure);
            Shadow.NoteAWalkIn(at);
        }

        internal static void NoteALoadInside(Settlement at)
        {
            _keptForItsSellAt = null;
            _walkedInto = at?.StringId;
            _markedOnTheWayIn = at?.StringId;
        }

        internal static Settlement TheMarkToHoldFor(Settlement here, Settlement sellMark = null)
        {
            Settlement mark = sellMark ?? _picked;
            if (!Options.Current.MarkBestSellTownOnMap || mark?.SettlementComponent == null) return null;
            if (!TradeActionBehavior.IsMarket(mark)) return null;
            bool holds = sellMark != null
                ? Marks.HoldsFor(mark.StringId, here?.StringId, here?.StringId, mark.StringId)
                : Marks.HoldsFor(mark.StringId, here?.StringId, _walkedInto, _markedOnTheWayIn);
            if (!holds) return null;
            if (LedgerBehavior.UnderAttack(mark) || LedgerBehavior.VillageShut(mark)) return null;
            if (Options.Current.ExcludeHostileTowns && LedgerBehavior.IsHostile(mark)) return null;
            return mark;
        }

        internal static Settlement HoldFor(EquipmentElement el, int units, Settlement here,
                                           System.Func<Settlement, float> rideTo, float lead,
                                           out float ride, out int purse, out bool boughtFor, out NoHold why,
                                           bool asTheMark = false, Settlement sellMark = null)
        {
            ride = 0f;
            purse = 0;
            boughtFor = false;
            why = NoHold.NoMarket;
            if (el.Item == null || rideTo == null) return null;
            bool marked = asTheMark || (sellMark == null && InTheMarkedMarket(here));
            Settlement meant = BoughtFor(el.Item);
            if (meant != null && meant == here) { why = NoHold.ItsSellAt; return null; }
            if (marked && meant == null) { why = NoHold.MarkedMarket; return null; }
            float meantRide = 0f, markRide = 0f;
            int meantPurse = 0, markPurse = 0;
            bool meantHolds = meant != null && MayHoldFor(meant) && InReach(meant, rideTo, lead, out meantRide, out meantPurse);
            Settlement mark = marked ? null : TheMarkToHoldFor(here, sellMark);
            bool markHolds = mark != null && mark != meant && InReach(mark, rideTo, lead, out markRide, out markPurse);
            long meantPays = 0L, markPays = 0L;
            if (meantHolds && markHolds)
            {
                meantPays = PaysFor(meant, el, units, lead + meantRide, meantPurse);
                markPays = PaysFor(mark, el, units, lead + markRide, markPurse);
            }
            if (TradeRules.HoldForTheSellAt(meantHolds, markHolds, meantPays, markPays))
            {
                if (marked && !asTheMark && here == MobileParty.MainParty?.CurrentSettlement)
                    _keptForItsSellAt = here.StringId;
                ride = meantRide;
                purse = meantPurse;
                boughtFor = true;
                why = NoHold.None;
                return meant;
            }
            if (markHolds)
            {
                ride = markRide;
                purse = markPurse;
                why = NoHold.None;
                return mark;
            }
            if (meant != null || mark != null) why = NoHold.OutOfReach;
            return null;
        }

        private static long PaysFor(Settlement s, EquipmentElement el, int units, float ride, int purse)
        {
            MobileParty party = MobileParty.MainParty;
            if (s?.SettlementComponent == null || party == null || units <= 0) return 0L;
            Paying pays = WhatThatMarketPays(s, s.SettlementComponent, el, party, ride);
            return TradeMath.WhatALadderPays(pays.At, units, purse);
        }

        private static bool InTheMarkedMarket(Settlement here) =>
            here != null && Options.Current.MarkBestSellTownOnMap &&
            (_picked == here || (here.StringId == _walkedInto && _markedOnTheWayIn == here.StringId));

        private static Settlement BoughtFor(ItemObject item)
        {
            if (item == null || !_intended.TryGetValue(item.StringId, out Meant meant) || meant.To == null) return null;
            if (Scoring.TooOldToSay(meant.Days, meant.AtHours, (float)CampaignTime.Now.ToHours, out _)) return null;
            return Settlement.Find(meant.To);
        }

        private static bool MayHoldFor(Settlement s) =>
            s?.SettlementComponent != null && TradeActionBehavior.IsMarket(s) &&
            !LedgerBehavior.UnderAttack(s) && !LedgerBehavior.VillageShut(s) &&
            !(Options.Current.ExcludeHostileTowns && LedgerBehavior.IsHostile(s));

        private static bool InReach(Settlement s, System.Func<Settlement, float> rideTo, float lead, out float ride,
                                    out int purse)
        {
            ride = rideTo(s);
            purse = 0;
            if (TradeMath.OutOfReach(ride)) return false;
            float whole = System.Math.Max(0f, TradeMath.Finite(lead, 0f)) + ride;
            purse = PurseOf(s, whole);
            return LedgerBehavior.WithinTravelCeiling(s, whole) && purse > 0;
        }

        internal static (float room, int gold) WhatYourCargoFrees(Settlement site, float holdShare)
        {
            MobileParty party = MobileParty.MainParty;
            SettlementComponent market = site?.SettlementComponent;
            if (party == null || market == null) return (0f, 0);
            var cargo = WhatYouCarryToSell(party);
            if (cargo.Count == 0) return (0f, 0);
            float ride = Travel.EstimateDaysFromParty(site);
            if (TradeMath.OutOfReach(ride)) return (0f, 0);
            int purse = PurseOf(site, ride);
            if (purse <= 0) return (0f, 0);
            Takings took = WhatItWouldFetch(site, market, party, ride, cargo, purse, null,
                                            WhatTheMarkWouldKeep(site, ride, cargo, holdShare), holdShare);
            long gold = took.Value > purse ? purse : took.Value;
            return (took.Weight, gold > 0L ? (int)gold : 0);
        }

        private static int[][] WhatTheMarkWouldKeep(
            Settlement site, float ride,
            List<(EquipmentElement item, int amount, int worth, TradeMath.DearFirst floors)> cargo, float holdShare,
            bool asTheMark = false, Settlement sellMark = null)
        {
            if (!(holdShare > 0f)) return null;
            MobileParty party = MobileParty.MainParty;
            SettlementComponent market = site.SettlementComponent;
            if (party == null || market == null) return null;
            var rungs = new int[cargo.Count][];
            var here = new int[cargo.Count][];
            var bought = new int[cargo.Count];
            var heldFor = new int[cargo.Count];
            var purses = new int[cargo.Count];
            var marks = new List<Settlement>();
            System.Func<Settlement, float> onwardTo = to => Travel.EstimateDaysBetween(site, to, ride);
            int till = PurseOf(site, ride);
            for (int at = 0; at < cargo.Count; at++)
            {
                heldFor[at] = -1;
                var (el, amount, worth, floors) = cargo[at];
                int units = System.Math.Max(0, amount - floors.AgedLeft);
                if (units <= 0) continue;
                Settlement mark = HoldFor(el, units, site, onwardTo, ride, out float onward, out int purse, out _, out _,
                                          asTheMark, sellMark);
                if (mark == null) continue;
                int[] ladder = WhatTheMarkTakes(mark, el, units, worth, ride + onward, purse);
                if (ladder.Length == 0) continue;
                Paying pays = WhatThatMarketPays(site, market, el, party, ride);
                here[at] = TradeRules.WhatSellsHere(pays.At, units, worth, Options.Current.MinProfitMargin, ref till);
                rungs[at] = ladder;
                bought[at] = units;
                heldFor[at] = marks.IndexOf(mark);
                if (heldFor[at] < 0)
                {
                    marks.Add(mark);
                    heldFor[at] = marks.Count - 1;
                }
                purses[at] = purse;
            }
            if (marks.Count == 0) return null;
            int[] kept = TradeRules.SharePurses(purses, heldFor, rungs, here, bought, holdShare);
            for (int at = 0; at < cargo.Count; at++)
                if (rungs[at] != null && kept[at] < rungs[at].Length) System.Array.Resize(ref rungs[at], kept[at]);
            return rungs;
        }

        internal static int[] WhatTheMarkTakes(Settlement mark, EquipmentElement el, int carried,
                                               int worth, float ride, int purse)
        {
            MobileParty party = MobileParty.MainParty;
            if (mark?.SettlementComponent == null || party == null || el.Item == null) return new int[0];
            Paying pays = WhatThatMarketPays(mark, mark.SettlementComponent, el, party, ride);
            return TradeMath.WhatTheMarkTakes(pays.At, carried, worth, Options.Current.MinProfitMargin, purse);
        }
    }
}
