using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TradeLord
{
    internal static class Carry
    {
        private static bool _warned;

        internal static void Forget() => _warned = false;

        internal static bool Sailing()
        {
            if (!Options.Current.UseFleetCapacity) return false;
            if (Travel.NavalActive) return true;
            if (!_warned)
            {
                _warned = true;
                Log.Write("buy to fill the ships is on but this party cannot sail - its carts are counted instead");
            }
            return false;
        }

        private static float Read(MobileParty party, bool capacity)
        {
            if (party == null) return 0f;
            if (Sailing())
                try
                {
                    InventoryCapacityModel model = Campaign.Current?.Models?.InventoryCapacityModel;
                    if (model != null)
                        return capacity
                            ? model.CalculateInventoryCapacity(party, true).ResultNumber
                            : model.CalculateTotalWeightCarried(party, true).ResultNumber;
                }
                catch (Exception e) { Log.Error(e, "fleet capacity (carts counted instead)"); }
            return capacity ? party.InventoryCapacity : party.TotalWeightCarried;
        }

        internal static long Worth(MobileParty party)
        {
            ItemRoster roster = party?.ItemRoster;
            if (roster == null) return 0L;
            long worth = 0L;
            for (int i = 0; i < roster.Count; i++)
            {
                ItemRosterElement el = roster.GetElementCopyAtIndex(i);
                if (el.EquipmentElement.Item == null || el.EquipmentElement.IsQuestItem) continue;
                worth += Holdings.WorthOfAStack(el.EquipmentElement.ItemValue, el.Amount);
            }
            return worth;
        }

        internal static float Capacity(MobileParty party) => Read(party, capacity: true);

        internal static float Carried(MobileParty party) => Read(party, capacity: false);

        internal static float Room(MobileParty party) =>
            TradeMath.RoomToFill(Capacity(party), Carried(party), Options.Current.MaxCargoShare);

        internal static float Weighs(ItemObject item)
        {
            if (item == null) return 0f;
            float onLand = item.HasHorseComponent ? 0f : item.Weight;
            if (!Sailing()) return onLand;
            try
            {
                InventoryCapacityModel model = Campaign.Current?.Models?.InventoryCapacityModel;
                MobileParty party = MobileParty.MainParty;
                if (model != null && party != null)
                    return model.GetItemEffectiveWeight(new EquipmentElement(item), party, true, out _);
            }
            catch (Exception e) { Log.Error(e, "a good's weight in the ships' hold (its weight on land is used instead)"); }
            return onLand;
        }
    }

    internal static class GameTradeBook
    {
        private static bool _read;
        private static MethodInfo _bought;
        private static MethodInfo _sold;
        private static readonly SalesOnOneScreen<EquipmentElement> _sales = new SalesOnOneScreen<EquipmentElement>(
            (one, other) => one.Item == other.Item && one.ItemModifier == other.ItemModifier);

        internal static void Forget()
        {
            _read = false;
            _bought = null;
            _sold = null;
            _sales.Forget();
        }

        private static TradeSkillCampaignBehavior Book()
        {
            TradeSkillCampaignBehavior book = Campaign.Current?.GetCampaignBehavior<TradeSkillCampaignBehavior>();
            if (book == null || _read) return book;
            _read = true;
            _bought = typeof(TradeSkillCampaignBehavior).GetMethod(
                "ProcessPurchases", BindingFlags.Instance | BindingFlags.NonPublic);
            _sold = typeof(TradeSkillCampaignBehavior).GetMethod(
                "ProcessSales", BindingFlags.Instance | BindingFlags.NonPublic);
            if (_bought == null || _sold == null)
                Log.Write("the game's own record of what you paid for your goods could not be reached on " +
                          "this game version, so what TradeLord trades for you is left out of it, the " +
                          "Trade XP the game gives for goods you sell by hand may be off, and TradeLord " +
                          "gives no Trade XP for its own sales");
            return book;
        }

        internal static void Bought(EquipmentElement what, int gold)
        {
            if (gold <= 0 || what.Item == null) return;
            TradeSkillCampaignBehavior book = Book();
            if (book == null) return;
            _bought?.Invoke(book, new object[] { new ItemRosterElement(what, 1), gold });
        }

        internal static void Sold(EquipmentElement what, int gold, bool muted)
        {
            if (what.Item != null) _sales.Sold(what, gold, muted);
        }

        internal static int Settle(out bool muted)
        {
            muted = true;
            if (_sales.Count == 0) return 0;
            SalesOnOneScreen<EquipmentElement>.Line[] lines = _sales.Closed(out muted);
            TradeSkillCampaignBehavior book = Book();
            if (book == null || _sold == null) return 0;
            int profit = 0;
            foreach (SalesOnOneScreen<EquipmentElement>.Line line in lines)
                if (_sold.Invoke(book, new object[] { new ItemRosterElement(line.What, line.Units), line.Gold, true }) is int gave)
                    profit = TradeMath.AddedUp(profit, gave);
            Log.Write("the game's own trade record gives " + profit + " denars of profit for the " + lines.Length +
                      " good(s) TradeLord just sold, what it gives for the same sales made on its trade screen");
            return profit;
        }
    }

    public class TradeActionBehavior : CampaignBehaviorBase
    {
        private string _pinnedTowns = "";
        private static readonly Books Visit = new Books();

        internal static Books TheVisit => Visit;
        internal static bool OnPaper => Options.Current.SimulationMode || Counter.Staging;
        internal static int VisitNumber { get; private set; }
        internal static bool SoldHereThisVisit { get; private set; }
        private static int _limitThisVisit;
        private static bool _cargoWasFull;
        private static (float weight, int cost, bool food) _unfitted;
        private static List<(float weight, int price, int earns)> _leftBehind;
        private static Block? _sellStalled;
        private static Block? _buyStalled;
        private static (int units, int gold, int profit, Settlement at) _soldThisRound;
        private static int _boughtThisRound;
        private static readonly OneLineEach<ItemObject> _told = new OneLineEach<ItemObject>();

        internal static bool AutomatedTradeInProgress { get; private set; }

        private static int _transactionDepth;

        private const int SilencedNamed = 6;

        private static readonly Dictionary<string, int> _silenced =
            new Dictionary<string, int>(StringComparer.Ordinal);

        internal static bool InGameTransaction => _transactionDepth > 0;

        private static PartyBase _tradingWith;

        internal static PartyBase TradingWith => _tradingWith;

        private static (Settlement at, int paid, int putBack, int untaxed) _purse;

        private static bool _saidPricesAreNotReal;

        internal static bool PricesAreReal()
        {
            if (Patcher.Holds(nameof(Patch_TownMarketData_GetPrice))) return true;
            if (!_saidPricesAreNotReal)
            {
                _saidPricesAreNotReal = true;
                Log.Write("trading in towns and villages is off: TradeLord could not take over the price a " +
                          "trade is charged at, so it would pay you a price you could not get at the trade " +
                          "screen yourself. It trades nothing in a settlement until that is fixed. Trading " +
                          "with a party on the road is unaffected.");
            }
            return false;
        }

        private static void OpenTransaction() => _transactionDepth++;

        private static void CloseTransaction()
        {
            if (_transactionDepth > 0) _transactionDepth--;
        }

        private static bool SwapOneUnit(bool selling, Action swap, PartyBase merchant,
                                        string what, string pass, out int gold)
        {
            int before = Hero.MainHero.Gold;
            Settlement paidInto = selling ? null : merchant?.Settlement;
            int pursed = paidInto?.SettlementComponent?.Gold ?? 0;
            int taxed = paidInto?.Town?.TradeTaxAccumulated ?? 0;
            _tradingWith = merchant;
            OpenTransaction();
            try { swap(); }
            finally { CloseTransaction(); _tradingWith = null; }
            gold = selling ? Hero.MainHero.Gold - before : before - Hero.MainHero.Gold;
            if (gold >= 0)
            {
                int paid = gold;
                if (paidInto?.SettlementComponent != null)
                    Guard.Run("paying the purse in full", () => PayThePurseInFull(paidInto, paid, pursed, taxed));
                return true;
            }
            Log.Write("ERROR: " + what + (selling ? " removed " : " added ") + (-gold) +
                      " gold - transaction direction changed on this game version. " + pass + " aborted.");
            return false;
        }

        private static void PayThePurseInFull(Settlement at, int paid, int pursed, int taxed)
        {
            SettlementComponent purse = at.SettlementComponent;
            int owed = TradeRules.OwedToThePurse(paid, pursed, purse.Gold);
            if (owed > 0) purse.ChangeGold(owed);
            int booked = at.Town == null ? 0 : at.Town.TradeTaxAccumulated - taxed;
            if (booked > 0) at.Town.TradeTaxAccumulated = taxed;
            _purse = (at, _purse.paid + paid, _purse.putBack + owed, _purse.untaxed + Math.Max(0, booked));
        }

        private static void ReportThePurse()
        {
            var (at, paid, putBack, untaxed) = _purse;
            _purse = default;
            if (at == null || putBack + untaxed == 0) return;
            Log.Write("  " + at.Name + "'s purse keeps all " + paid + " gold TradeLord paid it, as buying at the trade " +
                      "screen leaves it: the " + putBack + " gold the game's sale took out of it as tax went back in" +
                      (untaxed > 0 ? ", and the " + untaxed + " gold of trade tax it booked for " + at.Name +
                                     "'s owner was taken back" : ""));
        }

        private static void InAPass(Action work)
        {
            AutomatedTradeInProgress = true;
            try { work(); }
            finally
            {
                AutomatedTradeInProgress = false;
                _transactionDepth = 0;
                _tradingWith = null;
                ReportSilenced();
                ReportThePurse();
            }
        }

        internal static void ReleaseMessageFilter()
        {
            if (_transactionDepth == 0) return;
            _transactionDepth = 0;
            _tradingWith = null;
            Log.Write("ERROR: the message filter was still armed at the start of a frame - forced open. " +
                      "A transaction did not unwind; no message is suppressed beyond this frame.");
            ReportSilenced();
        }

        internal static void NoteSilenced(string said)
        {
            string line = said ?? "(a message with no words)";
            _silenced.TryGetValue(line, out int seen);
            _silenced[line] = seen + 1;
        }

        private static void ReportSilenced()
        {
            if (_silenced.Count == 0) return;
            int total = 0, named = 0;
            var lines = new List<string>();
            foreach (var kv in _silenced)
            {
                total += kv.Value;
                if (named++ < SilencedNamed)
                    lines.Add("    " + kv.Value + " x " + GameNews.Readable(kv.Key));
            }
            lines.Insert(0, "  silenced " + total + " message(s) raised inside the game's own " +
                            "transaction, " + _silenced.Count + " of them different:");
            if (_silenced.Count > SilencedNamed)
                lines.Add("    and " + (_silenced.Count - SilencedNamed) + " more not named here");
            _silenced.Clear();
            Log.WriteMany(lines);
        }

        internal static void ForgetVisit()
        {
            ResetVisit();
            _transactionDepth = 0;
            _tradingWith = null;
            _silenced.Clear();
            Notices.Forget();
            _told.Forget();
            _toSay.Clear();
            _screenXp = default(XpGained);
            _pendingXp = 0;
            _pendingProfit = 0;
            _pendingXpMuted = true;
            AutomatedTradeInProgress = false;
            _sittingAt = null;
            _sittingHours = -1d;
            ForgetArrivals();
            Marker.Forget();
            Shops.ForgetWhoIsBuying();
            Drove.Forget();
            Carry.Forget();
            TradePolicy.ForgetItemListAudit();
            TradePolicy.ForgetCraftingLookup();
            Errands.Forget();
            Priced.Forget();
            GameTradeBook.Forget();
            ForgetRoadMarket();
            ForgetTheMeeting();
            Meetings.ForgetWhoYouTradedWith();
        }

        public override void SyncData(IDataStore dataStore)
        {
            if (!dataStore.IsLoading)
                Guard.Run("Visit.PinsForSave", () => _pinnedTowns = LedgerPanel.PinnedIds());
            Settlement tracked = Marker.Tracked;
            dataStore.SyncData("TradeLord_TrackedTown", ref tracked);
            string sellMark = dataStore.IsLoading ? null : Marker.SellMarkId;
            dataStore.SyncData("TradeLord_SellMark", ref sellMark);
            Marker.Tracked = tracked;
            if (dataStore.IsLoading) Marker.TheSellMarkWas(sellMark);
            dataStore.SyncData("TradeLord_PanelPins", ref _pinnedTowns);
            if (_pinnedTowns == null) _pinnedTowns = "";
            string lastTraded = null;
            if (!dataStore.IsLoading)
                Guard.Run("Visit.LastTradedForSave", () => lastTraded = LastTradedAtOnceYouLeave());
            dataStore.SyncData("TradeLord_LastTradedAt", ref lastTraded);
            if (dataStore.IsLoading) _lastTradedAt = lastTraded;
            string heldBack = dataStore.IsLoading ? null : _heldBackAt;
            dataStore.SyncData("TradeLord_HeldBackAt", ref heldBack);
            if (dataStore.IsLoading) _heldBackAt = heldBack;
            bool firstVisitAhead = !dataStore.IsLoading && _firstVisitAhead;
            dataStore.SyncData("TradeLord_FirstVisitAhead", ref firstVisitAhead);
            if (dataStore.IsLoading) _firstVisitAhead = firstVisitAhead;
            string firstVisitAt = dataStore.IsLoading ? null : _firstVisitAt;
            dataStore.SyncData("TradeLord_FirstVisitAt", ref firstVisitAt);
            if (dataStore.IsLoading) _firstVisitAt = firstVisitAt;
        }

        public override void RegisterEvents()
        {
            CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
            CampaignEvents.SettlementEntered.AddNonSerializedListener(this, APartyEntered);
            CampaignEvents.OnSettlementLeftEvent.AddNonSerializedListener(this, APartyLeft);
            CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, OnDailyTick);
            CampaignEvents.TickEvent.AddNonSerializedListener(this, OnTick);
            CampaignEvents.ConversationEnded.AddNonSerializedListener(this, OnConversationEnded);
            CampaignEvents.OnBeforeSaveEvent.AddNonSerializedListener(this, OnBeforeSave);
            CampaignEvents.OnNewGameCreatedPartialFollowUpEndEvent.AddNonSerializedListener(this, OnNewGameMade);
        }

        private void OnNewGameMade(CampaignGameStarter starter)
        {
            Guard.Run("Action.OnNewGameMade", () =>
            {
                _firstVisitAhead = true;
                _firstVisitAt = null;
                Log.Write("a new campaign: TradeLord buys no food for your party on its first visit to a market, " +
                          "and restocks your food from the market after that");
            });
        }

        private void APartyEntered(MobileParty party, Settlement settlement, Hero hero)
        {
            if (party == MobileParty.MainParty) OnSettlementEntered(party, settlement, hero);
        }

        private void APartyLeft(MobileParty party, Settlement settlement)
        {
            if (party == MobileParty.MainParty) OnSettlementLeft(party, settlement);
        }

        private void OnConversationEnded(IEnumerable<CharacterObject> spoke) => Meetings.ConversationEnded();

        private void OnBeforeSave()
        {
            Guard.Run("Save.FlushToasts", FlushToasts);
        }

        private void OnTick(float dt)
        {
            MobileParty party = MobileParty.MainParty;
            if (party == null || party.CurrentSettlement != null) return;
            NoteTheRoadTaken(party);
            if (!Marker.WouldBeDue(party.GetPosition2D)) return;
            if (Options.Current.MarkBestSellTownOnMap && _markerWaited < Forecast.FramesAWarmUpWaits)
            {
                Guard.Run("Action.MarkerSaleTakenIn", Forecast.TakeInYourNewSale);
                bool warming = false;
                Guard.Run("Action.MarkerWarming", () => warming = Forecast.WarmedAStage());
                if (warming)
                {
                    _markerWaited++;
                    return;
                }
            }
            _markerWaited = 0;
            if (!Marker.DueAgain(party.GetPosition2D)) return;
            Guard.Run("Action.MarkerAsYouMove", Marker.Update);
        }

        private static int _markerWaited;

        private void OnDailyTick()
        {
            Guard.Run("Action.DailyHerdCheck", () =>
            {
                int shed = Drove.AnimalsToShed(MobileParty.MainParty);
                Settlement here = MobileParty.MainParty?.CurrentSettlement;
                if (shed > 0 && here == null) Drove.LogState("on the road, no market in reach", shed);
                else if (shed > 0)
                    Drove.LogState("at " + here.Name + (HasAMarket(here) ? "" : ", which has no market"), shed);
            });
            Guard.Run("Action.MarkerToday", Marker.SayHowItHeldToday);
            if (MobileParty.MainParty != null && MobileParty.MainParty.CurrentSettlement == null) Marker.DueNow();
            else Guard.Run("Action.DailyTick", Marker.Update);
        }

        private void OnSettlementLeft(MobileParty party, Settlement settlement)
        {
            if (party != MobileParty.MainParty) return;
            NoteTheGateBehind(party);
            NoteLeavingTheSitting(settlement);
            Marker.ForgetWhatYouCarry();
            LedgerBehavior.Instance?.TheRoutesWentStale(settlement);
            Guard.Run("Action.HerdReliefOnLeaving", () =>
            {
                if (HasAMarket(settlement)) Drove.LogState("leaving " + settlement.Name);
                if (!_visitTradeAllowed)
                {
                    if (IsMarket(settlement))
                        Log.Write("herd relief on the way out is skipped: the game would not let you trade at " +
                                  settlement.Name + " when you arrived");
                    return;
                }
                if (Options.Current.AutoSellOnEntry && Counter.HoldsBack())
                {
                    Log.Write("herd relief on the way out of " + settlement.Name + " is held back: Staged Trading " +
                              "lays the deal out on the trade screen from the menu entry instead, so nothing moved");
                    return;
                }
                if (Options.Current.AutoSellOnEntry && Arrivals.FirstTimeBack(settlement.StringId, _heldBackAt))
                {
                    Log.Write("herd relief on the way out of " + settlement.Name + " is held back: this is your " +
                              "first time back since TradeLord made its last trade here, so only Trade here now " +
                              "(TradeLord) trades here this visit");
                    return;
                }
                if (Options.Current.AutoSellOnEntry) ExecuteHerdRelief(settlement, quiet: true);
                CloseWhatMoved();
            });
            LedgerPanel.NetWorthNow();
            Guard.Run("Action.NoteWhereItTraded", () => NoteWhereItTraded(settlement));
            if (HasAMarket(settlement)) Marker.NoteTheWayOut(settlement);
            if (HasAMarket(settlement) && Options.Current.MarkBestSellTownOnMap &&
                !Guard.Read("Action.KeepTheScanOnLeaving", settlement,
                            s => LedgerBehavior.Instance?.KeepsItsScanOnLeaving(s) == true, false))
                Guard.Run("Action.RescanOnLeaving", () => LedgerBehavior.Instance?.BestRoutes(int.MaxValue));
            Guard.Run("Action.OnSettlementLeft", Marker.Update);
        }

        private static void NoteWhereItTraded(Settlement settlement)
        {
            bool traded = Visit.Moves(Simulating) > _movesAtArrival;
            _lastTradedAt = Arrivals.LastTradedAt(settlement?.StringId, traded, _lastTradedAt);
            if (traded)
                Log.Write("TradeLord traded at " + settlement?.Name + " this visit, so " +
                          (ArrivalTrades()
                              ? "trading on arrival leaves it alone the first time you come back and the map " +
                                "marker leaves it out until then"
                              : "the map marker leaves it out until you come back to it") +
                          ", unless TradeLord trades somewhere else first");
        }

        private static bool ArrivalTrades() =>
            (Options.Current.AutoSellOnEntry || Options.Current.AutoBuyOnEntry) && !Counter.HoldsBack();

        internal static bool TradesOnArrival => ArrivalTrades();

        internal static int LimitThisVisit => _limitThisVisit;

        private static bool _visitTradeAllowed;

        private static string _sittingAt;
        private static double _sittingHours = -1d;

        private static string _lastArrivalAt;
        private static string _lastTradedAt;
        private static string _heldBackAt;
        private static int _movesAtArrival;
        private static Vec2 _gateBehind;
        private static bool _gateBehindKnown;
        private static bool _tookToTheRoad;
        internal static bool StillTheSameArrival(Settlement settlement) =>
            Arrivals.StillTheSame(settlement?.StringId, _lastArrivalAt, _tookToTheRoad);

        internal static bool MarkerLeavesItOut(Settlement settlement) =>
            settlement != null && Arrivals.FirstTimeBack(settlement.StringId, LastTradedAtOnceYouLeave());

        internal static string MarketTheMarkerLeavesOut() => LastTradedAtOnceYouLeave();

        private static string LastTradedAtOnceYouLeave() =>
            Arrivals.LastTradedAt(MobileParty.MainParty?.CurrentSettlement?.StringId,
                                  Visit.Moves(Simulating) > _movesAtArrival, _lastTradedAt);

        internal static bool RoadTradeLanded;

        private static void NoteARoadTrade(MobileParty met, Books books, int movesBefore)
        {
            RoadTradeLanded = !Simulating && books.Moves(Simulating) > movesBefore;
            string was = _lastTradedAt;
            _lastTradedAt = Arrivals.AfterTheRoad(books.Moves(Simulating) > movesBefore, was);
            if (was != null && _lastTradedAt == null)
                Log.Write("TradeLord traded with " + met.Name + " on the road, so " +
                          (ArrivalTrades()
                              ? "trading on arrival no longer leaves the market it last traded at alone and the " +
                                "map marker no longer leaves it out"
                              : "the map marker no longer leaves out the market it last traded at"));
        }

        private static void NoteThisArrival(Settlement settlement)
        {
            _lastArrivalAt = settlement?.StringId;
            _heldBackAt = null;
            _gateBehindKnown = false;
            _tookToTheRoad = false;
        }

        private static void NoteTheGateBehind(MobileParty party)
        {
            _gateBehind = party.GetPosition2D;
            _gateBehindKnown = true;
        }

        private static void NoteTheRoadTaken(MobileParty party)
        {
            _tookToTheRoad = Arrivals.TakenToTheRoad(
                _tookToTheRoad, _gateBehindKnown,
                party.GetPosition2D.DistanceSquared(_gateBehind));
        }

        private static bool _firstVisitAhead;
        private static string _firstVisitAt;

        private static void NoteTheFirstVisit(Settlement settlement)
        {
            string was = _firstVisitAt;
            _firstVisitAt = Arrivals.FirstVisitAt(_firstVisitAhead, _visitTradeAllowed, settlement?.StringId);
            _firstVisitAhead = Arrivals.FirstVisitStillAhead(_firstVisitAhead, _visitTradeAllowed);
            if (was != null && _firstVisitAt == null)
                Log.Write("your party's first visit to a market in this campaign is behind it, so TradeLord " +
                          "restocks your food as usual from here on");
        }

        private static void TheFirstVisitAsTheGameRecordsIt()
        {
            bool ahead = Arrivals.FirstVisitAheadOnceLoaded(_firstVisitAhead, _firstVisitAt, NoMarketVisitedYet());
            if (ahead && !_firstVisitAhead)
                Log.Write("your party has visited no market in this campaign yet, by the game's own record, so TradeLord " +
                          "buys no food for your party on its first visit to one");
            _firstVisitAhead = ahead;
        }

        private static bool NoMarketVisitedYet()
        {
            MBReadOnlyList<Settlement> all = Settlement.All;
            if (all == null || all.Count == 0) return false;
            for (int i = 0; i < all.Count; i++)
                if (HasAMarket(all[i]) && all[i].HasVisited) return false;
            return true;
        }

        private static bool FoodWaitsForTheNextMarket(Settlement settlement)
        {
            if (!Arrivals.FoodWaitsForTheNextMarket(settlement?.StringId, _firstVisitAt)) return false;
            Log.Repeatable("resupply first visit", settlement.StringId,
                           "resupply: " + settlement.Name + " is your party's first visit to a market in this " +
                           "campaign, so TradeLord buys no food for your party here and your gold goes to trade goods");
            return true;
        }

        private static void ForgetArrivals()
        {
            _firstVisitAhead = false;
            _firstVisitAt = null;
            _lastArrivalAt = null;
            _lastTradedAt = null;
            _heldBackAt = null;
            _movesAtArrival = Visit.Moves(Simulating);
            _gateBehindKnown = false;
            _tookToTheRoad = false;
        }

        private static bool StillTheSameSitting(Settlement settlement)
        {
            double hours = CampaignTime.Now.ToHours;
            bool same = Arrivals.StillTheSameSitting(settlement?.StringId, _sittingAt,
                                                     hours, _sittingHours);
            _sittingAt = settlement?.StringId;
            _sittingHours = hours;
            return same;
        }

        private static void NoteLeavingTheSitting(Settlement settlement)
        {
            if (settlement != null && settlement.StringId == _sittingAt)
                _sittingHours = CampaignTime.Now.ToHours;
        }

        internal static void StartAFreshDryRun() => Visit.ForgetTheDryRun();

        private static void ResetVisit(bool sameSitting = false)
        {
            _visitTradeAllowed = false;
            Marker.ForgetWhatYouCarry();
            Marker.ForgetTheLaidOutDeal();
            if (sameSitting) Visit.ForgetTheDryRun(); else Visit.Forget();
            if (!sameSitting)
            {
                VisitNumber++;
                SoldHereThisVisit = false;
                _limitThisVisit = 0;
            }
            _cargoWasFull = false;
            _unfitted = default;
            _leftBehind = null;
            _sellStalled = null;
            _buyStalled = null;
            _soldThisRound = default;
            _boughtThisRound = 0;
        }

        private static bool NoRoomToCarry()
        {
            MobileParty party = MobileParty.MainParty;
            return party != null && Carry.Room(party) < 1f;
        }

        private static bool Simulating => Options.Current.SimulationMode;

        private static bool TradedThisVisit() => Visit.Traded(Simulating);

        private static TextObject PassMessage(bool sim, string simSaid, string realSaid,
                                              Dictionary<ItemObject, (int count, int gold)> detail,
                                              int items, int gold)
        {
            TextObject said = Tongue.Text(sim ? simSaid : realSaid);
            said.SetTextVariable("ITEMS", ItemSummary(detail, items));
            said.SetTextVariable("GOLD", gold);
            return said;
        }

        private static bool Muted(bool automated) => automated && Options.Current.QuietAutomation;

        private sealed class Pass
        {
            internal readonly Settlement Site;
            internal readonly SettlementComponent Market;
            internal readonly PartyBase Shop;
            internal readonly PartyBase Me;
            internal readonly MobileParty Party;
            internal readonly MobileParty Met;
            internal readonly IMarketData Road;

            internal int BoughtFrom => Site != null ? TradeMath.FromAMarket
                : Met != null && Met.IsVillager ? TradeMath.FromVillagers
                : TradeMath.FromACaravan;
            internal readonly Books Books;
            internal readonly bool Sim;
            internal readonly bool Quiet;
            internal readonly Dictionary<ItemObject, (int count, int gold)> Detail =
                new Dictionary<ItemObject, (int count, int gold)>();
            internal readonly Dictionary<ItemObject, (int count, int gold)> Quoted =
                new Dictionary<ItemObject, (int count, int gold)>();
            internal readonly Dictionary<ItemObject, (string where, int price)> Aimed =
                new Dictionary<ItemObject, (string where, int price)>();
            internal readonly Dictionary<ItemObject, (string where, int units, int there, int here, bool boughtFor)> Held =
                new Dictionary<ItemObject, (string where, int units, int there, int here, bool boughtFor)>();
            internal readonly Dictionary<ItemObject, Buyer> Elsewhere = new Dictionary<ItemObject, Buyer>();

            internal bool DirectionError;

            internal bool OnTheScreen;

            private ISet<string> _locked;
            private bool _lockedRead;
            private float _capacity = -1f;
            private float _eachHaul = -1f;
            private float _eachMount = -1f;
            private float _carried = -1f;
            private int _carriedAt = -1;
            private int _goldBefore;
            private ItemRosterElement _unit;
            private int _unitPrice;
            private Action _sellUnit;
            private Action _buyUnit;

            private Pass(Settlement site, MobileParty met, IMarketData road, Books books,
                         MobileParty party, bool quiet)
            {
                Site = site;
                Met = met;
                Road = road;
                Market = site?.SettlementComponent;
                Shop = site != null ? site.Party : met.Party;
                Books = books;
                books.LaidOut = Counter.Staging;
                Party = party;
                Me = party.Party;
                Sim = Options.Current.SimulationMode || Counter.Staging;
                Quiet = quiet;
            }

            internal static Pass Open(Settlement site, bool quiet)
            {
                if (!TradeActionBehavior.PricesAreReal()) return null;
                if (!MarketOpen(site, TradeActionBehavior.Muted(quiet))) return null;
                MobileParty party = MobileParty.MainParty;
                return party == null ? null : new Pass(site, null, null, Visit, party, quiet);
            }

            internal static Pass Meet(MobileParty met, IMarketData road, Books books, MobileParty party) =>
                new Pass(null, met, road, books, party, quiet: true);

            internal ISet<string> Locked
            {
                get
                {
                    if (_lockedRead) return _locked;
                    _lockedRead = true;
                    _locked = TradePolicy.LockedKeys();
                    return _locked;
                }
            }

            internal bool Muted => Counter.Staging || TradeActionBehavior.Muted(Quiet);

            internal bool Reports => Site != null;

            internal string Key => Site != null ? Site.StringId : Met.StringId;

            internal string Where => Site != null ? "at " + Site.Name : "from " + Met.Name;

            internal bool Village => Site != null && Site.IsVillage;

            internal string Place => Site != null
                ? Tongue.Named(Site.Name, Site.StringId)
                : Tongue.Named(Met.Name, Met.StringId);

            internal string Headed(string label) => label + (Sim ? Counter.Heading : ": ");

            internal ItemRoster Stock => Site != null ? Site.ItemRoster : Met.ItemRoster;

            internal int YoursToSell(ItemRosterElement el)
            {
                ItemObject item = el.EquipmentElement.Item;
                return Math.Min(el.Amount - Books.SoldFrom(Sim, LedgerBehavior.PaidKey(el.EquipmentElement)),
                                LedgerBehavior.InAll(Party.ItemRoster, item) + Books.Held(Sim, item.StringId));
            }

            internal int TheirsToSell(ItemRosterElement el)
            {
                ItemObject item = el.EquipmentElement.Item;
                return Math.Min(el.Amount,
                                LedgerBehavior.InAll(Stock, item) - Books.Stocked(Sim, item.StringId));
            }

            internal int TillNow => Site != null ? Market.Gold : Met.PartyTradeGold;

            internal int Till => TillNow - Books.TillDrawn(Sim);

            internal int Spendable() => TradeActionBehavior.Spendable(Books, Sim);

            internal bool WouldReachYourReserve(int price) => price >= Spendable();

            internal int SpendableToFeed(bool starving) => TradeActionBehavior.SpendableToFeed(Books, Sim, starving);

            internal bool WouldReachYourReserveToFeed(int price, bool starving) => price >= SpendableToFeed(starving);

            internal bool WouldEmptyYourPurse(int price) => price > TradeActionBehavior.WholePurse(Books, Sim);

            internal float Capacity =>
                (_capacity < 0f ? _capacity = Carry.Capacity(Party) : _capacity) + Books.CapacityAdded(Sim) -
                CapacitySoldOnPaper();

            internal float RoomTakenOnPaper()
            {
                int mounts = Books.MountsShed(Sim);
                if (mounts > 0 && _eachMount < 0f) _eachMount = Drove.CargoASpareMountAdds(Party);
                float lost = mounts > 0 ? mounts * _eachMount : 0f;
                return Books.Weight(Sim) - Books.CapacityAdded(Sim) + lost;
            }

            private float CapacitySoldOnPaper()
            {
                int hauls = Books.HaulsShed(Sim), mounts = Books.MountsShed(Sim);
                float sold = 0f;
                if (hauls > 0)
                {
                    if (_eachHaul < 0f) _eachHaul = Drove.CargoAHaulAnimalAdds(Party);
                    sold += hauls * _eachHaul;
                }
                if (mounts > 0)
                {
                    if (_eachMount < 0f) _eachMount = Drove.CargoASpareMountAdds(Party);
                    sold += mounts * _eachMount;
                }
                return sold;
            }

            internal float Carried()
            {
                int version = Party.ItemRoster.VersionNo;
                if (_carried >= 0f && version == _carriedAt) return _carried;
                _carriedAt = version;
                return _carried = Carry.Carried(Party);
            }

            internal float Room() =>
                TradeMath.RoomToFill(Capacity, Carried(), Options.Current.MaxCargoShare);

            internal float ShareCap =>
                Options.Current.MaxHeldShare > 0f ? Capacity * Options.Current.MaxHeldShare : 0f;

            internal void CountFrom() => _goldBefore = Hero.MainHero.Gold;

            internal int Gained(int simGold) => GoldGained(Sim, simGold, _goldBefore);

            internal int Spent(int simSpent) => GoldSpent(Sim, simSpent, _goldBefore);

            internal int Price(EquipmentElement what, bool selling) =>
                Site != null ? Priced.At(Market, what, Party, selling)
                             : Road.GetPrice(what, Party, selling, Shop);

            internal Func<int, int> PricesAhead(EquipmentElement what)
            {
                int now = Price(what, selling: false);
                if (Site == null || now <= 0) return taken => now;
                var rungs = new Ladder(Site, what, false, now, 0);
                int first = rungs.At(0);
                return taken =>
                {
                    int at = rungs.At(taken);
                    return at <= 0 || first <= 0 ? at : now + at - first;
                };
            }

            internal Func<int, int> SellingPricesAhead(EquipmentElement what)
            {
                int now = Price(what, selling: true);
                if (Site == null || now <= 0) return taken => now;
                var rungs = new Ladder(Site, what, true, now, 0);
                int first = rungs.At(0);
                return taken =>
                {
                    int at = rungs.At(taken);
                    return at <= 0 || first <= 0 ? at : now + at - first;
                };
            }

            internal void Tally(ItemObject item, int count, int gold) =>
                TradeActionBehavior.Tally(Detail, item, count, gold);

            internal void Quote(ItemObject item, int count, int gold)
            {
                if (Options.Current.ExtendedDebugLogging) TradeActionBehavior.Tally(Quoted, item, count, gold);
            }

            internal bool SellOne(ItemRosterElement el, int price, string what, string named, out int gold)
            {
                _unit = el;
                _unitPrice = price;
                if (_sellUnit == null)
                    _sellUnit = Site != null
                        ? (Action)(() => SellItemsAction.Apply(Me, Shop, _unit, 1, Site))
                        : () => HandOver(Me, Shop, _unit.EquipmentElement, _unitPrice);
                return Swap(true, _sellUnit, what, named, out gold);
            }

            internal bool BuyOne(ItemRosterElement el, int price, string what, string named, out int gold)
            {
                _unit = el;
                _unitPrice = price;
                if (_buyUnit == null)
                    _buyUnit = Site != null
                        ? (Action)(() => SellItemsAction.Apply(Shop, Me, _unit, 1, Site))
                        : () => TakeDelivery(Shop, Me, _unit.EquipmentElement, _unitPrice);
                return Swap(false, _buyUnit, what, named, out gold);
            }

            private bool Swap(bool selling, Action swap, string what, string named, out int gold)
            {
                if (SwapOneUnit(selling, swap, Site == null ? null : Shop, what, named, out gold))
                {
                    int paid = gold;
                    if (selling)
                    {
                        Guard.Run("GameTradeBook", () => GameTradeBook.Sold(_unit.EquipmentElement, paid, Muted));
                        if (Site != null) Guard.Run("RideCheck.YouSold", () => RideCheck.YouSoldAt(Site, paid));
                    }
                    else if (Met == null || !Met.IsVillager)
                        Guard.Run("GameTradeBook", () => GameTradeBook.Bought(_unit.EquipmentElement, paid));
                    return true;
                }
                DirectionError = true;
                return false;
            }

            private ISet<string> KindsMoved()
            {
                var moved = new HashSet<string>(StringComparer.Ordinal);
                foreach (var kv in Detail)
                {
                    string kind = LedgerBehavior.KindOf(kv.Key);
                    if (kind == null) return null;
                    moved.Add(kind);
                }
                return moved.Count > 0 ? moved : null;
            }

            internal void Moved(int? profit = null, int gold = 0, bool selling = true)
            {
                if (Sim) return;
                if (profit.HasValue) LedgerBehavior.Instance?.AddProfit(profit.Value);
                Guard.Run("Pass.NoteTrade", () => NoteTrade(selling, gold));
                CoinSound();
                if (Site == null) return;
                if (!OnTheScreen) Hindsight.YouTraded(Site, WhatMoved(selling));
                LedgerBehavior.Instance?.CaptureSettlement(Site, force: true, KindsMoved());
                Guard.Run("Pass.PinCleared", () => LedgerPanel.Unpin(Site));
            }

            private List<(ItemObject item, int intoTheMarket)> WhatMoved(bool selling)
            {
                var moved = new List<(ItemObject item, int intoTheMarket)>();
                foreach (var kv in Detail)
                    if (kv.Key != null && kv.Value.count > 0)
                        moved.Add((kv.Key, selling ? kv.Value.count : -kv.Value.count));
                return moved;
            }

            private void NoteTrade(bool selling, int gold)
            {
                if (gold <= 0 || Detail.Count == 0) return;
                int units = 0;
                foreach (var kv in Detail) units += kv.Value.count;
                LedgerBehavior.Instance?.NoteTrade(Place, ItemSummary(Detail, units),
                                                   selling ? gold : -gold, (float)CampaignTime.Now.ToDays);
            }

            internal void Capture()
            {
                if (Site != null) LedgerBehavior.Instance?.CaptureSettlement(Site);
            }

            internal void Logged(bool selling, string why)
            {
                if (selling && Options.Current.ExtendedDebugLogging)
                    foreach (var kv in Detail)
                        if (kv.Key != null && !Elsewhere.ContainsKey(kv.Key))
                            Elsewhere[kv.Key] = Marker.BestBuyersOf(new EquipmentElement(kv.Key), kv.Value.count)
                                                      .Besides(Site);
                LogDetail(selling, Sim, Detail, Quoted, Aimed, Elsewhere, why);
            }

            internal List<string> HeldFor()
            {
                var said = new List<string>(Held.Count);
                foreach (var kv in Held)
                    said.Add("held " + kv.Value.units + " " + kv.Key.StringId + " for " + kv.Value.where +
                             (kv.Value.boughtFor ? ", the Sell At it was bought for" : ", the marked market") +
                             ", which pays at least " + kv.Value.there + " each for them, against " + kv.Value.here +
                             " here (Hold cargo for the best market)" + (Sim ? Counter.Aside : ""));
                return said;
            }
        }

        private static void WarnUnmatchedItemLists()
        {
            TradePolicy.ItemListsNameTwoAnimals();
            if (!TradePolicy.ItemListsNameNothing()) return;
            Notices.Say(Tongue.Text("{=TL91}An entry on one of your TradeLord item lists matches no good in this game and is doing nothing. TradeLord.log names which."), Notices.Alert);
        }

        internal static int GoldHeldBack()
        {
            int wage = 0;
            try { wage = MobileParty.MainParty?.TotalWage ?? 0; }
            catch (Exception e) { Log.Error(e, "wage cover (the flat reserve still holds)"); }
            return TradeMath.Reserve(Options.Current.GoldReserve, Options.Current.KeepWageDays, wage);
        }

        internal static int Spendable(Books books, bool sim)
        {
            int purse = Hero.MainHero.Gold + books.Purse(sim);
            int held = GoldHeldBack();
            int paid = books.PaidOut(sim);
            return TradeMath.Budget(purse, held, SpendCap((long)purse + paid), paid);
        }

        internal static int SpendCap(long purseBeforeBuying)
        {
            int cap = TradeMath.AdaptiveSpendCap(Options.Current.MaxSpendPerVisit, purseBeforeBuying,
                                                 Options.Current.AdaptiveSpendLimit);
            Settlement here = MobileParty.MainParty?.CurrentSettlement;
            LedgerBehavior ledger = LedgerBehavior.Instance;
            if (cap <= 0 || here == null || ledger == null) return cap;
            long evidence = ledger.EvidenceAt(here).evidence;
            int limit = TradeMath.SpendLimit(Options.Current.MaxSpendPerVisit, purseBeforeBuying,
                                             Options.Current.AdaptiveSpendLimit, evidence);
            if (limit > _limitThisVisit) _limitThisVisit = limit;
            return Math.Max(cap, _limitThisVisit);
        }

        internal static int PurseForTheirOffer(Books books, bool sim) =>
            TradeMath.Budget(Hero.MainHero.Gold + books.Purse(sim), GoldHeldBack(), 0, 0);

        internal static int SpendableToFeed(Books books, bool sim, bool starving) =>
            starving ? PurseForTheirOffer(books, sim) : Spendable(books, sim);

        internal static int WholePurse(Books books, bool sim) => Math.Max(0, Hero.MainHero.Gold + books.Purse(sim));

        internal static int PurseForAVisit()
        {
            int purse = Hero.MainHero.Gold;
            int held = GoldHeldBack();
            return TradeMath.Budget(purse, held, SpendCap(purse), 0);
        }

        private static int GoldGained(bool sim, int simGold, int goldBefore) =>
            sim ? simGold : Hero.MainHero.Gold - goldBefore;

        private static int GoldSpent(bool sim, int simSpent, int goldBefore) =>
            sim ? simSpent : goldBefore - Hero.MainHero.Gold;

        private static void SayWhatHoldsYourPurse(Pass pass)
        {
            string said = ThePurseSaid(pass);
            Log.Repeatable("purse " + pass.Key, said, "nothing is bought " + pass.Where + ": " + said);
        }

        private static string ThePurseSaid(Pass pass)
        {
            int purse = Hero.MainHero.Gold + pass.Books.Purse(pass.Sim);
            int held = GoldHeldBack(), flat = Options.Current.GoldReserve;
            long before = (long)purse + pass.Books.PaidOut(pass.Sim);
            int cap = SpendCap(before);
            int set = Options.Current.MaxSpendPerVisit;
            int adaptive = TradeMath.AdaptiveSpendCap(set, before, Options.Current.AdaptiveSpendLimit);
            return "your purse is " + purse + " and TradeLord holds " + held + " of it back, " + flat +
                   " as your gold reserve and " + (held - flat) + " as " +
                   Options.Current.KeepWageDays + " day(s) of your wage bill" +
                   (cap > 0 ? ", with " + (cap - pass.Books.PaidOut(pass.Sim)) + " left of the " + cap +
                              (cap > adaptive ? " you may spend here" + WhatTheLedgerExpects(pass.Site, set, adaptive)
                                              : " you allow per visit" +
                                                (cap > set ? " (Max spend per visit " + set + ", raised by " +
                                                             "Adaptive spend limit as your purse grew)" : ""))
                            : "");
        }

        private static string WhatTheLedgerExpects(Settlement here, int set, int adaptive)
        {
            var said = LedgerBehavior.Instance?.EvidenceAt(here) ?? (0L, 0L, 0);
            return ": the TradeLord ledger expects " + said.evidence + " profit from " + said.routes +
                   " route(s) out of here (" + said.atConf + " of it counted at their Conf), above Max spend " +
                   "per visit " + set + (adaptive > set ? " raised to " + adaptive + " by Adaptive spend limit" : "") +
                   ", and this visit keeps the most it has read";
        }

        private static bool WarnPurseBelowReserve()
        {
            int held = GoldHeldBack(), flat = Options.Current.GoldReserve;
            int purse = Hero.MainHero.Gold + Visit.Purse(Simulating);
            if (purse - held > 0) return false;
            TextObject msg = Tongue.Text(held > flat
                ? "{=TL392}Your purse is at {GOLD} denars and TradeLord holds {RESERVE} of it back, {FLAT} for Gold reserve and {WAGES} for Keep gold for days of wages, so it will not buy anything here. Sell some cargo, or lower either of those in its settings."
                : "{=TL92}Your purse is at {GOLD} denars and your gold reserve is {RESERVE}, so TradeLord will not buy anything here. Sell some cargo, or lower Gold reserve in its settings.");
            msg.SetTextVariable("GOLD", purse);
            msg.SetTextVariable("RESERVE", held);
            msg.SetTextVariable("FLAT", flat);
            msg.SetTextVariable("WAGES", held - flat);
            Notices.Say(msg, Notices.Alert);
            return true;
        }

        private static void WarnNoRoomToCarry()
        {
            if (TradedThisVisit()) return;
            if (!NoRoomToCarry() && !_cargoWasFull) return;
            Notices.Say(Tongue.Text("{=TL82}Cargo is full. Recruit more men, buy more horses, or sell goods manually."),
                  Notices.Alert);
        }

        private void OnSessionLaunched(CampaignGameStarter starter)
        {
            Guard.Run("Action.OnSessionLaunched", () =>
            {
                ResetVisit();
                Marker.ForgetTheRead();
                Settlement inside = MobileParty.MainParty?.CurrentSettlement;
                if (inside != null) _visitTradeAllowed = CanTradeHere(inside);
                if (inside != null) Marker.NoteALoadInside(inside);
                if (inside != null) _lastArrivalAt = inside.StringId;
                TheFirstVisitAsTheGameRecordsIt();
                if (inside != null && _firstVisitAhead) NoteTheFirstVisit(inside);
                if (inside != null) StillTheSameSitting(inside);
                Guard.Run("Action.RestorePins", () => LedgerPanel.RestorePins(_pinnedTowns));
                Guard.Run("Action.RestoreSellMark", Marker.RestoreTheSellMark);
                Guard.Run("Action.RestoreMarker", Marker.Update);
                Guard.Run("Shops.MendTheGamesRecords", Shops.MendTheGamesRecords);
                Guard.Run("Shops.SayWhoSetsTheLimit", Shops.SayWhoSetsTheLimit);
                Log.Write(Travel.NavalActive
                    ? "naval capability: party can sail - routes and travel times include sea legs"
                    : "naval capability: land-only - land routing in effect");
                SelfCheck.Say();

                void AddOptions(string menu) => Guard.Run(
                    "menu " + menu + " (the other menus are unaffected)", () =>
                {
                    starter.AddGameMenuOption(menu, "tradelord_quicktrade",
                        Tongue.Text("{=TL26}Trade here now (TradeLord)").ToString(),
                        args =>
                        {
                            args.optionLeaveType = GameMenuOption.LeaveType.Trade;
                            args.Text = Tongue.Text("{=TL26}Trade here now (TradeLord)");
                            return (Options.Current.QuickSellMenu || Counter.HoldsBack()) && CanTradeHere(Settlement.CurrentSettlement);
                        },
                        args => Guard.Run("Action.QuickTradeMenu", () =>
                        {
                            if (!Counter.Ready(Settlement.CurrentSettlement)) return;
                            try
                            {
                                Drove.LogState("trading by hand at " + Settlement.CurrentSettlement.Name);
                                BeginTheRound();
                                ExecuteLootSale(Settlement.CurrentSettlement);
                                ExecuteQuickSell(Settlement.CurrentSettlement);
                                ExecuteResupply(Settlement.CurrentSettlement, aDayFirst: true);
                                ExecuteQuickBuy(Settlement.CurrentSettlement);
                                if (ExecuteHaulage(Settlement.CurrentSettlement))
                                    ExecuteQuickBuy(Settlement.CurrentSettlement);
                                ExecuteHerdRelief(Settlement.CurrentSettlement);
                                ExecuteResupply(Settlement.CurrentSettlement);
                                if (ExecuteHaulage(Settlement.CurrentSettlement))
                                    ExecuteResupply(Settlement.CurrentSettlement);
                                ExecuteHerdRelief(Settlement.CurrentSettlement);
                                Drove.LogState("after trading by hand at " + Settlement.CurrentSettlement.Name);
                                EndTheRound();
                            }
                            finally
                            {
                                TextObject laid = Counter.Settle();
                                if (laid != null) Notices.Say(laid, Notices.Note);
                                else Guard.Run("Action.MarkerAfterTradingByHand", Marker.Update);
                            }
                        }),
                        false, 6);

                    starter.AddGameMenuOption(menu, "tradelord_report",
                        Tongue.Text("{=TL11}Consult the TradeLord ledger").ToString(),
                        args =>
                        {
                            args.optionLeaveType = GameMenuOption.LeaveType.Submenu;
                            args.Text = Tongue.Text("{=TL11}Consult the TradeLord ledger");
                            return Options.Current.LedgerMenuEntry;
                        },
                        args => Guard.Run("Action.LedgerReport", () => ShowLedgerReport()),
                        false, 7);
                });

                AddOptions("town");
                AddOptions("village");

                if (NavalModulePresent())
                    foreach (string port in new[] { "port_menu", "naval_storyline_virtualport" })
                        AddOptions(port);

                Meetings.Lines(starter);
            });
        }

        private void OnSettlementEntered(MobileParty party, Settlement settlement, Hero hero)
        {
            if (party != MobileParty.MainParty) return;
            Guard.Run("Action.OnSettlementEntered", () =>
            {
                if (!StillTheSameArrival(settlement)) Marker.NoteTheWalkIn(settlement);
                Counter.Forget();
                PriceTrace.Say(settlement, "walked in, before anything was traded");
                Hindsight.Score(settlement);
                ResetVisit(StillTheSameSitting(settlement));
                _movesAtArrival = Visit.Moves(Simulating);
                _visitTradeAllowed = CanTradeHere(settlement);
                WarnUnmatchedItemLists();
                if (HasAMarket(settlement)) Drove.LogState("entering " + settlement.Name);

                if (StillTheSameArrival(settlement))
                {
                    if (HasAMarket(settlement))
                        Log.Write("trading on arrival at " + settlement.Name + " is left alone: your party has " +
                                  "not taken to the road since it last came in here, so this is the same arrival");
                    Marker.Update();
                    return;
                }
                NoteThisArrival(settlement);
                NoteTheFirstVisit(settlement);

                if (_visitTradeAllowed && Counter.HoldsBack())
                {
                    bool back = Arrivals.FirstTimeBack(settlement.StringId, _lastTradedAt);
                    if (back) _lastTradedAt = null;
                    if (!Muted(true)) Notices.Say(TheDealWaitsForYou(), Notices.Note);
                    Log.Write("trading on arrival at " + settlement.Name + " is held back: the deal is laid out " +
                              "on the trade screen from the menu entry instead, so nothing moved" +
                              (back
                                  ? ", and this is your first time back since TradeLord last traded here, so the " +
                                    "map marker no longer leaves it out"
                                  : ""));
                    Marker.Update();
                    return;
                }

                if (_visitTradeAllowed &&
                    (Options.Current.AutoSellOnEntry || Options.Current.AutoBuyOnEntry) &&
                    Arrivals.FirstTimeBack(settlement.StringId, _lastTradedAt))
                {
                    _lastTradedAt = null;
                    _heldBackAt = settlement.StringId;
                    if (Options.Current.QuickSellMenu && !Muted(true)) Notices.Say(FirstTimeBackNote(), Notices.Note);
                    Log.Write("trading on arrival at " + settlement.Name + " is left alone: TradeLord made its last " +
                              "trade here and this is your first time back, so only Trade here now (TradeLord) " +
                              "trades here this visit, and the map marker no longer leaves it out");
                    Marker.Update();
                    return;
                }

                if (_visitTradeAllowed && Arrivals.FirstTimeBack(settlement.StringId, _lastTradedAt))
                {
                    _lastTradedAt = null;
                    Log.Write("this is your first time back at " + settlement.Name + " since TradeLord last traded " +
                              "here, so the map marker no longer leaves it out");
                }

                BeginTheRound();
                if (Options.Current.AutoSellOnEntry) ExecuteLootSale(settlement, quiet: true);
                if (Options.Current.AutoSellOnEntry) ExecuteQuickSell(settlement, quiet: true);
                if (Options.Current.AutoBuyOnEntry) ExecuteResupply(settlement, quiet: true, aDayFirst: true);
                if (Options.Current.AutoBuyOnEntry) ExecuteQuickBuy(settlement, quiet: true);
                if (Options.Current.AutoBuyOnEntry && ExecuteHaulage(settlement, quiet: true))
                    ExecuteQuickBuy(settlement, quiet: true);
                if (Options.Current.AutoSellOnEntry) ExecuteHerdRelief(settlement, quiet: true);
                if (Options.Current.AutoBuyOnEntry) ExecuteResupply(settlement, quiet: true);
                if (Options.Current.AutoBuyOnEntry && ExecuteHaulage(settlement, quiet: true))
                    ExecuteResupply(settlement, quiet: true);
                if (Options.Current.AutoSellOnEntry) ExecuteHerdRelief(settlement, quiet: true);
                if (HasAMarket(settlement)) Drove.LogState("after trading at " + settlement.Name);
                EndTheRound();
                if (CanTradeHere(settlement) &&
                    (Options.Current.AutoBuyOnEntry || Options.Current.QuickSellMenu))
                {
                    if (!WarnPurseBelowReserve()) WarnNoRoomToCarry();
                }
                Marker.Update();
            });
        }

        private static bool NavalModulePresent()
        {
            try { return TaleWorlds.ModuleManager.ModuleHelper.GetModuleInfo("NavalDLC") != null; }
            catch { return false; }
        }

        internal static bool HasAMarket(Settlement s) => s != null && (s.IsTown || s.IsVillage);

        internal static bool IsMarket(Settlement s) =>
            s != null && ((s.IsTown && Options.Current.TradeWithTowns) ||
                          (s.IsVillage && Options.Current.TradeWithVillages));

        private static bool GameAllowsTrade(Settlement s)
        {
            if (s != Settlement.CurrentSettlement) return true;
            try
            {
                var model = Campaign.Current?.Models?.SettlementAccessModel;
                return model == null || model.CanMainHeroDoSettlementAction(
                    s, SettlementAccessModel.SettlementAction.Trade, out _, out _);
            }
            catch (Exception e)
            {
                Log.Error(e, "asking the game whether you may trade here (TradeLord trades nothing here " +
                             "until the game can answer)");
                return false;
            }
        }

        private static bool CanTradeHere(Settlement s) =>
            IsMarket(s) && !LedgerBehavior.VillageShut(s) && GameAllowsTrade(s) &&
            !(Options.Current.ExcludeHostileTowns && LedgerBehavior.IsHostile(s));

        private static TextObject FirstTimeBackNote()
        {
            TextObject line = Tongue.Text("{=TL475}TradeLord made its last trade here, so it leaves this market alone the first time you come back. Choose {ENTRY} in this menu to trade here now.");
            line.SetTextVariable("ENTRY", Tongue.Text("{=TL26}Trade here now (TradeLord)"));
            return line;
        }

        private static TextObject TheDealWaitsForYou()
        {
            TextObject line = Tongue.Text("{=TL403}TradeLord is holding its trade back until you have seen it. Choose {ENTRY} in this menu to have it laid out on the trade screen.");
            line.SetTextVariable("ENTRY", Tongue.Text("{=TL26}Trade here now (TradeLord)"));
            return line;
        }

        private static bool StillSettling(bool quiet)
        {
            int wait = Options.Current.EconomySettlingDays;
            if (wait <= 0) return false;
            float elapsed = Campaign.Current.Models.CampaignTimeModel.CampaignStartTime.ElapsedDaysUntilNow;
            if (!Settling.StillHolding(wait, elapsed, out int daysLeft)) return false;
            if (!quiet)
            {
                TextObject msg = Tongue.Text("{=TL18}The market is still settling ({DAYS} more day(s)).");
                msg.SetTextVariable("DAYS", daysLeft);
                Notices.Say(msg);
            }
            return true;
        }

        private static bool MarketOpen(Settlement settlement, bool quiet) =>
            CanTradeHere(settlement) && !StillSettling(quiet);

        private static int _pendingXp;
        private static int _pendingProfit;
        private static bool _tradeLordIsCreditingItsOwnTrade;

        internal static bool TradeLordIsCreditingItsOwnTrade => _tradeLordIsCreditingItsOwnTrade;
        private static bool _pendingXpMuted = true;

        private struct Took
        {
            internal int Units;
            internal int Gold;
            internal int Profit;
        }

        private static Took Reckon(Pass pass, List<(ItemRosterElement, int)> lines, List<List<int>> each,
                                   bool selling)
        {
            var took = default(Took);
            if (pass == null || lines == null) return took;
            for (int i = 0; i < lines.Count; i++)
            {
                var (el, said) = lines[i];
                ItemObject item = el.EquipmentElement.Item;
                List<int> prices = each != null && i < each.Count ? each[i] : null;
                if (item == null || said <= 0 || prices == null) continue;
                if (pass.Price(el.EquipmentElement, selling: selling) <= 0) continue;
                int count = prices.Count;
                if (count <= 0) continue;
                took.Units += count;
                took.Gold += said;
                if (selling)
                    took.Profit += LedgerBehavior.Instance?.MadeOnAHandSale(
                        el.EquipmentElement, prices,
                        TheVisit.DearDrawn(true, LedgerBehavior.PaidKey(el.EquipmentElement))) ?? 0;
                pass.Tally(item, count, said);
                if (selling) pass.Books.NoteSold(item.StringId);
                else foreach (int paid in prices) pass.Books.NoteBought(item.StringId, paid);
            }
            took.Profit = Deals.NoMoreThanTheSale(took.Profit, took.Gold);
            return took;
        }

        internal static void TookTheDeal(List<(ItemRosterElement, int)> bought, List<List<int>> boughtAt,
                                        List<(ItemRosterElement, int)> sold, List<List<int>> soldAt,
                                        bool quiet = false)
        {
            Settlement settlement = Settlement.CurrentSettlement;
            if (settlement?.SettlementComponent == null) return;
            int purseMoved = Counter.PurseMovedOnTheScreen();
            Pass selling = Pass.Open(settlement, quiet);
            Pass buying = Pass.Open(settlement, quiet);
            if (selling == null || buying == null) return;
            selling.OnTheScreen = true;
            buying.OnTheScreen = true;
            Took got = Reckon(selling, sold, soldAt, true);
            Took paid = Reckon(buying, bought, boughtAt, false);
            Visit.NoteADealTaken(got.Units + paid.Units);
            bool addsUp = Deals.AddsUp(got.Gold - paid.Gold, purseMoved);
            if (!addsUp)
                Log.Write("ERROR: the deal you took reckons as " + got.Gold + " gold in and " + paid.Gold +
                          " out, a net of " + (got.Gold - paid.Gold) + ", but your purse moved " + purseMoved +
                          " on that screen. TradeLord reports what it read and counts none of it towards your " +
                          "Trade skill or your TradeLord profit, because it cannot square the two.");
            ReportWhatYouSold(selling, got, addsUp);
            ReportWhatYouBought(buying, paid);
            if (addsUp && got.Units > 0)
                Guard.Run("Marker.CheckTheDeal",
                          () => Marker.ScoreTheMark(settlement, got.Units, got.Gold, got.Profit));
        }

        private static void ReportWhatYouSold(Pass pass, Took got, bool addsUp)
        {
            if (got.Units <= 0) return;
            pass.Moved(addsUp ? (int?)got.Profit : null, got.Gold, selling: true);
            Log.Write("the deal you took sold " + got.Units + " item(s) for +" + got.Gold +
                      " gold, profit about " + got.Profit + " " + pass.Where +
                      " (the gold is what the trade screen paid, and the profit is what the units you had bought fetched over what each of them cost you)");
            pass.Logged(selling: true, "the deal you took on the trade screen");
            _told.Add(Told.Sold, pass.Sim, pass.Detail, got.Units, got.Gold, got.Profit);
        }

        private static void ReportWhatYouBought(Pass pass, Took paid)
        {
            if (paid.Units <= 0) return;
            pass.Moved(gold: paid.Gold, selling: false);
            Log.Write("the deal you took bought " + paid.Units + " item(s) for -" + paid.Gold +
                      " gold " + pass.Where + " (what the trade screen charged)");
            pass.Logged(selling: false, "the deal you took on the trade screen");
            _told.Add(Told.Bought, pass.Sim, pass.Detail, paid.Units, paid.Gold);
        }

        internal static void WatchTheTradeScreen()
        {
            TextObject closed = Counter.Watch();
            if (closed == null) return;
            Notices.Say(closed, Notices.Note);
            Guard.Run("Action.NetWorthAfterTheDeal", () => SayTheNetWorth("after the deal TradeLord laid out closed"));
            LedgerPanel.NetWorthNow();
            Marker.ForgetWhatYouCarry();
            Guard.Run("Action.MarkerAfterTheDeal", Marker.Update);
        }

        private struct XpGained
        {
            internal int Xp;
            internal int Level;
        }

        private static XpGained _screenXp;

        internal static void NoteScreenXp(int xp, int level)
        {
            if (xp > 0) _screenXp.Xp = TradeMath.AddedUp(_screenXp.Xp, xp);
            if (level > 0) _screenXp.Level = level;
        }

        internal static void FlushToasts()
        {
            Guard.Run("GameTradeBook.Settle", SettleTheSales);
            int xp = _pendingXp;
            int profit = _pendingProfit;
            bool muted = _pendingXpMuted;
            _pendingXp = 0;
            _pendingProfit = 0;
            _pendingXpMuted = true;
            XpGained gained = _screenXp;
            _screenXp = default(XpGained);
            bool learned = true;
            if (xp > 0)
            {
                XpGained own = CreditTradeSkill(xp, profit, out learned);
                if (!muted)
                {
                    gained.Xp = TradeMath.AddedUp(gained.Xp, own.Xp);
                    if (own.Level > 0) gained.Level = own.Level;
                }
            }
            Guard.Run("Action.SayWhatMoved", () => SayWhatMoved(gained));
            if (xp > 0 && !(!learned && Guard.Read("TradeXp.Limit", muted, SayTheLearningLimit, false)))
                Guard.Run("TradeXp.Near", () => SayHowNearTheLearningLimit(muted));
            Notices.Drain();
        }

        private const float GameTradeXpPerDenarOfProfit = 0.5f;

        private static void CreditTheCompanionsWithYou(int xp)
        {
            float each = TradeMath.PartyShareOfProfit(xp, Options.Current.PartyTradeXpShare);
            if (each <= 0f) return;
            int credited = 0;
            foreach (Hero companion in Hero.MainHero.CompanionsInParty)
            {
                if (companion == null) continue;
                companion.AddSkillXp(DefaultSkills.Trade, each * GameTradeXpPerDenarOfProfit);
                credited++;
            }
            if (credited > 0)
                Log.Write("trade skill: " + credited + " companion(s) riding with you were each credited " +
                          ((int)each) + " of the " + xp + " denars of profit");
        }

        private static XpGained CreditTradeSkill(int xp, int profit, out bool learned)
        {
            var got = default(XpGained);
            learned = true;
            if (Campaign.Current == null || Hero.MainHero == null) return got;
            int before = Hero.MainHero.GetSkillValue(DefaultSkills.Trade);
            float xpBefore = Hero.MainHero.HeroDeveloper.GetSkillXp(DefaultSkills.Trade);
            OpenTransaction();
            try { SkillLevelingManager.OnTradeProfitMade(Hero.MainHero, xp); }
            finally { CloseTransaction(); ReportSilenced(); }
            int gained = (int)Math.Round(Hero.MainHero.HeroDeveloper.GetSkillXp(DefaultSkills.Trade) - xpBefore);
            LedgerBehavior.Instance?.AddTradeXp(gained);
            learned = gained > 0;
            if (profit > 0)
                Guard.Run("TradeXp.Event", () =>
                {
                    _tradeLordIsCreditingItsOwnTrade = true;
                    try { CampaignEventDispatcher.Instance.OnPlayerTradeProfit(profit); }
                    finally { _tradeLordIsCreditingItsOwnTrade = false; }
                });
            Guard.Run("TradeXp.Party", () => CreditTheCompanionsWithYou(xp));
            int now = Hero.MainHero.GetSkillValue(DefaultSkills.Trade);
            got.Xp = gained > 0 ? gained : 0;
            if (now > before)
            {
                got.Level = now;
                Log.Write("trade skill rose to " + now + " - named in TradeLord's own line");
            }
            bool asTheGameCounts = xp == profit;
            Log.Write("trade XP: " + xp + " denars of profit " + (asTheGameCounts
                          ? "the game counts for what TradeLord sold"
                          : "Trade XP multiplier made of the " + profit + " the game counts for what TradeLord sold") +
                      " added " + got.Xp + " Trade XP to your skill");
            return got;
        }

        private static void SayHowNearTheLearningLimit(bool muted)
        {
            Hero hero = Hero.MainHero;
            CharacterDevelopmentModel model = Campaign.Current?.Models?.CharacterDevelopmentModel;
            SkillObject trade = DefaultSkills.Trade;
            if (model == null || hero?.HeroDeveloper == null || trade == null) return;
            IReadOnlyPropertyOwner<CharacterAttribute> attributes = hero.CharacterAttributes;
            int focus = hero.HeroDeveloper.GetFocus(trade);
            int skill = hero.GetSkillValue(trade);
            int limit = MathF.Round(model.CalculateLearningLimit(attributes, focus, trade).ResultNumber);
            if (!TradeMath.NearTheLearningLimit(skill, limit)) return;

            int focusNeeded = TradeMath.FewestThatLets(model.MaxFocusPerSkill - focus,
                more => !TradeMath.NearTheLearningLimit(skill,
                    MathF.Round(model.CalculateLearningLimit(attributes, focus + more, trade).ResultNumber)));
            CharacterAttribute named = null;
            int pointsNeeded = 0;
            foreach (CharacterAttribute attribute in trade.Attributes)
            {
                if (attribute == null) continue;
                if (named == null) named = attribute;
                int needed = TradeMath.FewestThatLets(model.MaxAttribute - attributes.GetPropertyValue(attribute),
                    more => !TradeMath.NearTheLearningLimit(skill, MathF.Round(
                        model.CalculateLearningLimit(new Raised(attributes, attribute, more), focus, trade).ResultNumber)));
                if (needed > 0 && (pointsNeeded == 0 || needed < pointsNeeded))
                {
                    named = attribute;
                    pointsNeeded = needed;
                }
            }

            bool asHighAsItGoes = focusNeeded <= 0 && pointsNeeded <= 0
                && TradeMath.NearTheLearningLimit(skill, MathF.Round(model.CalculateLearningLimit(
                    AtTheirHighest(attributes, trade, model.MaxAttribute), Math.Max(focus, model.MaxFocusPerSkill), trade).ResultNumber));
            TextObject remedy = Tongue.Text(focusNeeded > 0 && pointsNeeded > 0
                ? "{=TL491} {FOCUS} more focus point(s) in Trade or {POINTS} more point(s) of {ATTRIBUTE} would raise the limit."
                : focusNeeded > 0
                    ? "{=TL492} {FOCUS} more focus point(s) in Trade would raise the limit."
                    : pointsNeeded > 0
                        ? "{=TL493} {POINTS} more point(s) of {ATTRIBUTE} would raise the limit."
                        : asHighAsItGoes
                            ? "{=TL498} Your focus in Trade and your {ATTRIBUTE} are as high as they go, so the limit cannot rise any further."
                            : "{=TL494} Raise your focus in Trade and your {ATTRIBUTE} together to raise the limit.");
            remedy.SetTextVariable("FOCUS", focusNeeded);
            remedy.SetTextVariable("POINTS", pointsNeeded);
            remedy.SetTextVariable("ATTRIBUTE", named?.Name?.ToString() ?? "");
            TextObject said = Tongue.Text(skill > limit
                ? "{=TL490}Trade ({SKILL}) is past its learning limit ({LIMIT}), so Trade XP comes slower and then stops.{REMEDY}"
                : "{=TL489}Trade ({SKILL}) is close to its learning limit ({LIMIT}): past it, Trade XP comes slower and then stops.{REMEDY}");
            said.SetTextVariable("SKILL", skill);
            said.SetTextVariable("LIMIT", limit);
            said.SetTextVariable("REMEDY", remedy.ToString());
            if (!muted) Notices.Say(said, Notices.Alert);

            int focusToSpend = hero.HeroDeveloper.UnspentFocusPoints;
            int pointsToSpend = hero.HeroDeveloper.UnspentAttributePoints;
            Log.Repeatable("trade-xp-near-limit", skill + "/" + limit + "/" + focus + "/" + focusNeeded + "/" + pointsNeeded,
                           "trade skill: Trade is at " + skill + " against a learning limit of " + limit + " with " +
                           focus + " focus point(s) in it, so TradeLord warns with every Trade XP it credits until " +
                           (focusNeeded > 0 ? focusNeeded + " more focus point(s)" : "no focus alone") + " or " +
                           (pointsNeeded > 0 ? pointsNeeded + " more point(s) of " + named?.StringId : "no attribute alone") +
                           " lift the limit clear of it, with " + focusToSpend + " focus and " + pointsToSpend +
                           " attribute point(s) unspent");
            if (focusToSpend <= 0 && pointsToSpend <= 0) return;
            TextObject spend = Tongue.Text("{=TL472}You have {FOCUS} focus point(s) and {POINTS} attribute point(s) left to spend on the character screen.");
            spend.SetTextVariable("FOCUS", focusToSpend);
            spend.SetTextVariable("POINTS", pointsToSpend);
            if (!muted) Notices.Say(spend, Notices.Alert);
        }

        private static bool SayTheLearningLimit(bool muted)
        {
            Hero hero = Hero.MainHero;
            CharacterDevelopmentModel model = Campaign.Current?.Models?.CharacterDevelopmentModel;
            SkillObject trade = DefaultSkills.Trade;
            if (model == null || hero?.HeroDeveloper == null || trade == null) return false;
            IReadOnlyPropertyOwner<CharacterAttribute> attributes = hero.CharacterAttributes;
            int focus = hero.HeroDeveloper.GetFocus(trade);
            int skill = hero.GetSkillValue(trade);
            if (TradeMath.StillLearns(model.CalculateLearningRate(attributes, focus, skill, trade).ResultNumber)) return false;
            int limit = MathF.Round(model.CalculateLearningLimit(attributes, focus, trade).ResultNumber);
            if (skill <= limit) return false;

            int focusNeeded = TradeMath.FewestThatLets(model.MaxFocusPerSkill - focus,
                more => TradeMath.StillLearns(model.CalculateLearningRate(attributes, focus + more, skill, trade).ResultNumber));
            CharacterAttribute named = null;
            int pointsNeeded = 0;
            foreach (CharacterAttribute attribute in trade.Attributes)
            {
                if (attribute == null) continue;
                if (named == null) named = attribute;
                int needed = TradeMath.FewestThatLets(model.MaxAttribute - attributes.GetPropertyValue(attribute),
                    more => TradeMath.StillLearns(
                        model.CalculateLearningRate(new Raised(attributes, attribute, more), focus, skill, trade).ResultNumber));
                if (needed > 0 && (pointsNeeded == 0 || needed < pointsNeeded))
                {
                    named = attribute;
                    pointsNeeded = needed;
                }
            }

            TextObject said = Tongue.Text(focusNeeded > 0 && pointsNeeded > 0
                ? "{=TL468}Trade XP could not be added: your Trade skill ({SKILL}) is past its learning limit ({LIMIT}). {FOCUS} more focus point(s) in Trade or {POINTS} more point(s) of {ATTRIBUTE} would let it learn again."
                : focusNeeded > 0
                    ? "{=TL469}Trade XP could not be added: your Trade skill ({SKILL}) is past its learning limit ({LIMIT}). {FOCUS} more focus point(s) in Trade would let it learn again."
                    : pointsNeeded > 0
                        ? "{=TL470}Trade XP could not be added: your Trade skill ({SKILL}) is past its learning limit ({LIMIT}). {POINTS} more point(s) of {ATTRIBUTE} would let it learn again."
                        : "{=TL471}Trade XP could not be added: your Trade skill ({SKILL}) is past its learning limit ({LIMIT}). Raise your focus in Trade and your {ATTRIBUTE} together to let it learn again.");
            said.SetTextVariable("SKILL", skill);
            said.SetTextVariable("LIMIT", limit);
            said.SetTextVariable("FOCUS", focusNeeded);
            said.SetTextVariable("POINTS", pointsNeeded);
            said.SetTextVariable("ATTRIBUTE", named?.Name?.ToString() ?? "");

            int focusToSpend = hero.HeroDeveloper.UnspentFocusPoints;
            int pointsToSpend = hero.HeroDeveloper.UnspentAttributePoints;
            Log.Repeatable("trade-xp-limit", skill + "/" + limit + "/" + focus + "/" + focusNeeded + "/" + pointsNeeded,
                           "Trade XP could not be added: Trade is at " + skill + ", past its learning limit of " +
                           limit + " with " + focus + " focus point(s) in it, so the game's learning rate for it " +
                           "is 0; " + (focusNeeded > 0 ? focusNeeded + " more focus point(s)" : "no focus alone") +
                           " or " + (pointsNeeded > 0 ? pointsNeeded + " more point(s) of " + named?.StringId
                                                      : "no attribute alone") +
                           " would let it learn again, with " + focusToSpend + " focus and " + pointsToSpend +
                           " attribute point(s) unspent");

            if (!muted) Notices.Say(said, Notices.Alert);
            if (focusToSpend <= 0 && pointsToSpend <= 0) return true;
            TextObject spend = Tongue.Text("{=TL472}You have {FOCUS} focus point(s) and {POINTS} attribute point(s) left to spend on the character screen.");
            spend.SetTextVariable("FOCUS", focusToSpend);
            spend.SetTextVariable("POINTS", pointsToSpend);
            if (!muted) Notices.Say(spend, Notices.Alert);
            return true;
        }

        private static IReadOnlyPropertyOwner<CharacterAttribute> AtTheirHighest(
            IReadOnlyPropertyOwner<CharacterAttribute> attributes, SkillObject skill, int most)
        {
            IReadOnlyPropertyOwner<CharacterAttribute> topped = attributes;
            foreach (CharacterAttribute attribute in skill.Attributes)
                if (attribute != null)
                    topped = new Raised(topped, attribute, Math.Max(0, most - attributes.GetPropertyValue(attribute)));
            return topped;
        }

        private sealed class Raised : IReadOnlyPropertyOwner<CharacterAttribute>
        {
            private readonly IReadOnlyPropertyOwner<CharacterAttribute> _had;
            private readonly CharacterAttribute _raised;
            private readonly int _by;

            internal Raised(IReadOnlyPropertyOwner<CharacterAttribute> had, CharacterAttribute raised, int by)
            {
                _had = had;
                _raised = raised;
                _by = by;
            }

            public int GetPropertyValue(CharacterAttribute attribute) =>
                _had.GetPropertyValue(attribute) + (attribute == _raised ? _by : 0);

            public bool HasProperty(CharacterAttribute attribute) =>
                attribute == _raised || _had.HasProperty(attribute);
        }

        private static string MeantFor(bool selling, Dictionary<ItemObject, (string where, int price)> aimed,
                                       ItemObject item)
        {
            if (selling || item == null || !Options.Current.ExtendedDebugLogging) return "";
            if (!aimed.TryGetValue(item, out var far) || far.where == null) return "";
            return ", meant for " + far.where + " at " + far.price + " a unit";
        }

        private static string BestElsewhere(bool selling, Dictionary<ItemObject, Buyer> elsewhere, ItemObject item,
                                            int units)
        {
            if (!selling || item == null || elsewhere == null || !elsewhere.TryGetValue(item, out Buyer other)) return "";
            if (other.Town == null) return "; no other market within your travel ceilings buys it";
            int last = units > 1 && other.Pays != null ? other.Pays.At(units - 1) : other.First;
            return "; the best other buyer within your travel ceilings is " +
                   Tongue.Named(other.Town.Name, other.Town.StringId) + ", which would pay " + other.Total +
                   " for the " + units + " unit(s) sold here, " + other.First +
                   (last == other.First ? " a unit" : last < other.First ? " a unit down to " + last : " a unit up to " + last) +
                   ", about " + Scoring.Figure(other.Days) + " day(s) away";
        }

        private static void LogDetail(bool selling, bool sim, Dictionary<ItemObject, (int count, int gold)> detail,
                                      Dictionary<ItemObject, (int count, int gold)> quoted,
                                      Dictionary<ItemObject, (string where, int price)> aimed,
                                      Dictionary<ItemObject, Buyer> elsewhere, string why)
        {
            var lines = new List<string>();
            foreach (var kv in detail)
            {
                lines.Add((selling ? "  sold " : "  bought ") + kv.Value.count + " " +
                          kv.Key.StringId + " for " + kv.Value.gold + (sim ? Counter.Aside : "") +
                          Quotation(quoted, kv.Key, kv.Value.gold) +
                          MeantFor(selling, aimed, kv.Key) +
                          BestElsewhere(selling, elsewhere, kv.Key, kv.Value.count));
                LogAnimalMoved(lines, selling, sim, kv.Key, kv.Value.count, kv.Value.gold, why);
            }
            Log.WriteMany(lines);
        }

        private static string Quotation(Dictionary<ItemObject, (int count, int gold)> quoted,
                                        ItemObject item, int gold)
        {
            if (quoted == null || !quoted.TryGetValue(item, out var said) || said.count <= 0) return "";
            return ", which TradeLord had quoted at " + said.gold +
                   (said.gold == gold ? " and the market charged the same"
                                      : " and the market moved " + gold + " instead");
        }

        private static void LogAnimalMoved(List<string> lines, bool selling, bool sim, ItemObject item, int count, int gold, string why)
        {
            if (item == null || !item.HasHorseComponent) return;
            lines.Add("  animal " + (selling ? "out: " : "in: ") + item.StringId +
                      " (" + (item.Name == null ? item.StringId : item.Name.ToString()) + ") x" + count +
                      (selling ? " for +" : " for -") + gold + " gold" + (sim ? Counter.Aside : "") +
                      " - " + why + "; TradeLord counts it as " + TradePolicy.AnimalGroup(item));
        }

        private static string ItemSummary(Dictionary<ItemObject, (int count, int gold)> detail, int totalItems)
        {
            if (!Options.Current.DetailedTradeSummary)
            {
                TextObject count = Tongue.Text("{=TL31}{COUNT} item(s)");
                count.SetTextVariable("COUNT", totalItems);
                return count.ToString();
            }

            var byValue = new List<KeyValuePair<ItemObject, (int count, int gold)>>(detail);
            byValue.Sort((x, y) => y.Value.gold.CompareTo(x.Value.gold));

            var sb = new StringBuilder();
            int named = 0;
            foreach (var kv in byValue)
            {
                if (named > 0) sb.Append(", ");
                sb.Append(kv.Value.count).Append(" ").Append(kv.Key.Name);
                named++;
            }
            return sb.ToString();
        }

        private static void Tally(Dictionary<ItemObject, (int count, int gold)> detail,
                                  ItemObject item, int count, int gold)
        {
            detail.TryGetValue(item, out var t);
            detail[item] = (t.count + count, t.gold + gold);
        }

        private static void CoinSound()
        {
            if (!Options.Current.CoinSound) return;
            try { TaleWorlds.Engine.SoundEvent.PlaySound2D("event:/ui/multiplayer/coin_add"); }
            catch { }
        }

        private static (int gold, int cargo) _roundOpenedWith = (-1, -1);

        private static long _netWorthSaid = -1L;

        private static void SayTheNetWorth(string after)
        {
            Hero hero = Hero.MainHero;
            MobileParty party = MobileParty.MainParty;
            if (hero == null || party == null) return;
            long cargo = Carry.Worth(party);
            long worth = Holdings.NetWorth(hero.Gold, cargo);
            long was = _netWorthSaid;
            _netWorthSaid = worth;
            Log.Write("net worth " + after + ": " + worth + ", your " + hero.Gold + " gold and " + cargo +
                      " for what you carry, each good at the game's own value for it" +
                      (was < 0L ? ""
                       : worth >= was ? ", up " + (worth - was) + " since TradeLord last wrote it"
                       : ", down " + (was - worth) + " since TradeLord last wrote it"));
        }

        private static (int gold, int cargo) WhatYouHoldNow() =>
            (Hero.MainHero?.Gold ?? -1, MobileParty.MainParty?.ItemRoster.VersionNo ?? -1);

        private static void BeginTheRound()
        {
            _roundOpenedWith = WhatYouHoldNow();
            CloseWhatMoved();
            Guard.Run("Ledger.CameWithoutAPurchase", () => LedgerBehavior.Instance?.NoteWhatCameWithoutAPurchase());
            _soldThisRound = default;
            _boughtThisRound = 0;
            _sellStalled = null;
            _buyStalled = null;
        }

        private static void EndTheRound()
        {
            var sold = _soldThisRound;
            if (sold.at != null)
                Guard.Run("Marker.Check", () => Marker.ScoreTheMark(sold.at, sold.units, sold.gold, sold.profit));
            CloseWhatMoved();
            ReportStalledPasses();
            LedgerPanel.NetWorthNow();
            if (WhatYouHoldNow() == _roundOpenedWith) return;
            Settlement here = MobileParty.MainParty?.CurrentSettlement;
            Guard.Run("Action.NetWorth", () =>
                SayTheNetWorth(here != null ? "after trading at " + here.Name : "after trading on the road"));
        }

        private static string XpSaid(XpGained gained)
        {
            if (gained.Xp <= 0) return "";
            TextObject said = Tongue.Text(gained.Level > 0
                ? "{=TL500} (+{XP} Trade XP, Trade is now {LEVEL})"
                : "{=TL499} (+{XP} Trade XP)");
            said.SetTextVariable("XP", gained.Xp);
            if (gained.Level > 0) said.SetTextVariable("LEVEL", gained.Level);
            return said.ToString();
        }

        private static string XpGainedSaid(XpGained gained)
        {
            if (gained.Xp <= 0) return "";
            TextObject said = Tongue.Text("{=TL519}+{XP} Trade XP");
            said.SetTextVariable("XP", gained.Xp);
            return said.ToString();
        }

        private static readonly List<OneLineEach<ItemObject>.Said> _toSay = new List<OneLineEach<ItemObject>.Said>();

        private static void CloseWhatMoved() => _toSay.AddRange(_told.Closed());

        private static void SayWhatMoved(XpGained gained)
        {
            CloseWhatMoved();
            var lines = new List<OneLineEach<ItemObject>.Said>(_toSay);
            _toSay.Clear();
            bool told = false;
            foreach (OneLineEach<ItemObject>.Said line in lines)
            {
                if (line.What == Told.Sold)
                {
                    TextObject sold = PassMessage(line.Sim,
                        "{=TL13}[Simulated, best case] Would sell {ITEMS} for {GOLD} denars, {PROFIT} profit.",
                        "{=TL02}Sold {ITEMS} for {GOLD} denars, {PROFIT} profit{XP}.",
                        line.Detail, line.Units, line.Gold);
                    sold.SetTextVariable("PROFIT", Notices.Profit(line.Profit));
                    sold.SetTextVariable("XP", line.Sim || told ? "" : Notices.TradeXp(XpSaid(gained), XpGainedSaid(gained)));
                    if (!line.Sim) told = true;
                    Notices.Say(sold, line.Profit > 0 ? Notices.Gain : Notices.Flat);
                }
                else
                    Notices.Say(PassMessage(line.Sim,
                        "{=TL14}[Simulated, best case] Would buy {ITEMS} for {GOLD} denars.",
                        "{=TL06}Bought {ITEMS} for {GOLD} denars.",
                        line.Detail, line.Units, line.Gold), Notices.Spend);
            }
            if (told || gained.Xp <= 0) return;
            TextObject alone = Tongue.Text(gained.Level > 0
                ? "{=TL502}What was sold added {XP} Trade XP, and Trade is now {LEVEL}."
                : "{=TL501}What was sold added {XP} Trade XP.");
            alone.SetTextVariable("XP", gained.Xp);
            if (gained.Level > 0) alone.SetTextVariable("LEVEL", gained.Level);
            Notices.Say(alone, Notices.Xp);
        }

        private static void NoteStalled(bool selling, Block why)
        {
            if (selling) _sellStalled = why; else if (_boughtThisRound == 0) _buyStalled = why;
        }

        private static void ReportStalledPasses()
        {
            Block? sell = _sellStalled;
            Block? buy = _buyStalled;
            _sellStalled = null;
            _buyStalled = null;
            if (!sell.HasValue && !buy.HasValue) return;

            TextObject none;
            if (sell.HasValue && buy.HasValue)
            {
                string stoppedSelling = BlockTally.Phrase(sell.Value).ToString();
                string stoppedBuying = BlockTally.Phrase(buy.Value).ToString();
                if (stoppedSelling == stoppedBuying)
                {
                    none = Tongue.Text("{=TL94}Nothing traded here - {REASON}.");
                    none.SetTextVariable("REASON", stoppedSelling);
                }
                else
                {
                    none = Tongue.Text("{=TL95}Nothing sold here - {REASON}, and nothing bought - {SECOND}.");
                    none.SetTextVariable("REASON", stoppedSelling);
                    none.SetTextVariable("SECOND", stoppedBuying);
                }
            }
            else if (sell.HasValue)
            {
                none = Tongue.Text("{=TL32}Nothing sold here - {REASON}.");
                none.SetTextVariable("REASON", BlockTally.Phrase(sell.Value));
            }
            else
            {
                none = Tongue.Text("{=TL33}Nothing bought here - {REASON}.");
                none.SetTextVariable("REASON", BlockTally.Phrase(buy.Value));
            }
            Notices.Say(none);
        }

        public static void ExecuteQuickSell(Settlement settlement, bool quiet = false) =>
            SellPass(Pass.Open(settlement, quiet), "quick-sell", "selling", "Selling", "the selling pass", loot: false);

        public static void ExecuteLootSale(Settlement settlement, bool quiet = false) =>
            SellPass(Pass.Open(settlement, quiet), "loot-sell", "selling loot", "Selling loot", "the loot sale", loot: true);

        private static void SellPass(Pass pass, string label, string what, string named, string why, bool loot)
        {
            if (pass == null) return;

            pass.Capture();
            if (pass.Site != null && !loot) SoldHereThisVisit = true;
            if (!loot && Options.Current.HoldCargoForBestMarket > 0f) EngineTally.HoldCargo++;

            var market = new SellingFrom(pass, what, named);

            pass.CountFrom();
            var tally = new BlockTally();

            Traded moved = default(Traded);
            InAPass(() => moved =
                TradePass.SellThem(market, pass.Books, pass.Sim, Options.Current, tally, loot));

            int soldItems = moved.Units;
            int profit = moved.Profit;
            int goldGained = pass.Gained(moved.SimGold);
            _soldThisRound = (_soldThisRound.units + soldItems, _soldThisRound.gold + goldGained,
                              _soldThisRound.profit + profit,
                              pass.Site != null && !pass.Sim ? pass.Site : _soldThisRound.at);

            if (soldItems > 0)
            {
                _sellStalled = null;
                pass.Moved(profit, goldGained, selling: true);
                Log.Write(pass.Headed(label) + soldItems +
                          " items, +" + goldGained + " gold, profit " + profit + " " + pass.Where);
                pass.Logged(selling: true, why);
                if (tally.Any) Log.Write("  stopped on: " + tally.Summary());
                foreach (string held in pass.HeldFor()) Log.Write("  " + held);
                if (!pass.Muted) _told.Add(Told.Sold, pass.Sim, pass.Detail, soldItems, goldGained, profit);
            }
            else if (!pass.DirectionError)
            {
                string held = string.Join("", pass.HeldFor().ConvertAll(one => "; " + one));
                if (tally.Any) Log.Repeatable(label + "-empty " + pass.Key, tally.Summary() + held,
                    label + " moved nothing " + pass.Where + ": " + tally.Summary() + held);
                Block stopped = tally.Dominant();
                bool first = _soldThisRound.units == 0 && (!loot || !_sellStalled.HasValue);
                if (stopped != Block.None && !pass.Muted && first) NoteStalled(selling: true, stopped);
            }
        }

        private sealed class SellingFrom : ISellingMarket
        {
            private readonly Pass _pass;
            private readonly List<ItemRosterElement> _plan = new List<ItemRosterElement>();
            private readonly Dictionary<ItemObject, int> _keepBack;
            private readonly Dictionary<ItemObject, int> _awaited;
            private readonly string _what;
            private readonly string _named;

            internal SellingFrom(Pass pass, string what, string named)
            {
                _pass = pass;
                _what = what;
                _named = named;
                ItemRoster roster = pass.Party.ItemRoster;
                var goods = new List<ItemObject>();
                for (int at = 0; at < roster.Count; at++) goods.Add(roster.GetItemAtIndex(at));
                LedgerBehavior.Instance?.PrimeMarketsFor(goods);
                var order = new List<(ItemRosterElement held, int gain, int at)>();
                for (int at = 0; at < roster.Count; at++)
                {
                    ItemRosterElement held = roster.GetElementCopyAtIndex(at);
                    order.Add((held, TradePolicy.CouldBeSold(held, pass.Locked)
                                         ? WhatThisStackWouldMake(pass, held) : 0, at));
                }
                order.Sort((x, y) => x.gain != y.gain ? y.gain.CompareTo(x.gain)
                                                      : x.at.CompareTo(y.at));
                for (int at = 0; at < order.Count; at++) _plan.Add(order[at].held);
                _keepBack = TradePolicy.KeptBack(roster, pass.Books, pass.Sim, out _awaited);
            }

            private static int WhatThisStackWouldMake(Pass pass, ItemRosterElement held)
            {
                ItemObject item = held.EquipmentElement.Item;
                if (item == null || held.Amount <= 0) return 0;
                int price = pass.Price(held.EquipmentElement, selling: true);
                if (price <= 0) return 0;
                long gain = ((long)price - TradePolicy.WorthToBeat(held.EquipmentElement)) * held.Amount;
                if (gain <= 0L) return 0;
                return gain > int.MaxValue ? int.MaxValue : (int)gain;
            }

            private ItemObject Item(int at) => _plan[at].EquipmentElement.Item;

            public int Count => _plan.Count;

            public bool Stopped => _pass.DirectionError;

            public bool Village => _pass.Site != null && _pass.Site.IsVillage;

            public string IdAt(int at)
            {
                ItemObject item = Item(at);
                return item == null ? null : item.StringId;
            }

            public Good GoodAt(int at) => TradePolicy.Describe(Item(at));

            public bool OfAQuality(int at) => _plan[at].EquipmentElement.ItemModifier != null;

            public bool MaySell(int at, in Good good, out int keep, out Block why) =>
                TradePolicy.MaySell(good, _plan[at], _pass.Locked, _keepBack, _awaited,
                                    out keep, out why);

            public int YoursToSell(int at) => _pass.YoursToSell(_plan[at]);

            public string PaidKeyAt(int at) => LedgerBehavior.PaidKey(_plan[at].EquipmentElement);

            public int CostBasis(int at) => TradePolicy.CostBasis(_plan[at].EquipmentElement);

            public int PurchasedUnits(int at) => LedgerBehavior.Instance?.PurchasedUnits(_plan[at].EquipmentElement) ?? 0;

            public Batch[] UnitCosts(int at) =>
                LedgerBehavior.Instance?.UnitCosts(_plan[at].EquipmentElement, _plan[at].Amount);

            public int UnpaidWorth(int at) => TradePolicy.UnpaidWorth(Item(at));

            private readonly Dictionary<ItemObject, (int mark, bool boughtFor, NoHold why)> _holdFor =
                new Dictionary<ItemObject, (int mark, bool boughtFor, NoHold why)>();
            private readonly List<(Settlement where, float ride, int purse)> _marks =
                new List<(Settlement where, float ride, int purse)>();
            private bool _aheadCopied;
            private Dictionary<ItemObject, int> _keepBackAhead;
            private Dictionary<ItemObject, int> _awaitedAhead;

            public int HoldableUnits(int at)
            {
                if (!_aheadCopied)
                {
                    _aheadCopied = true;
                    _keepBackAhead = _keepBack == null ? null : new Dictionary<ItemObject, int>(_keepBack);
                    _awaitedAhead = _awaited == null ? null : new Dictionary<ItemObject, int>(_awaited);
                }
                if (!TradePolicy.MaySell(_plan[at], _pass.Locked, _keepBackAhead, _awaitedAhead,
                                         out int keep, out _))
                    return 0;
                return Math.Max(0, YoursToSell(at) - keep);
            }

            public int HeldFor(int at)
            {
                ItemObject item = Item(at);
                if (item == null) return -1;
                if (_holdFor.TryGetValue(item, out var known)) return known.mark;
                Settlement where = Marker.HoldFor(_plan[at].EquipmentElement, YoursToSell(at), _pass.Site,
                                                  Travel.EstimateDaysFromParty, 0f,
                                                  out float ride, out int purse, out bool boughtFor, out NoHold why);
                int mark = where == null ? -1 : _marks.FindIndex(one => one.where == where);
                if (where != null && mark < 0)
                {
                    _marks.Add((where, ride, purse));
                    mark = _marks.Count - 1;
                }
                _holdFor[item] = (mark, boughtFor, why);
                return mark;
            }

            private Settlement MarkOf(int at, out bool boughtFor)
            {
                int mark = HeldFor(at);
                boughtFor = mark >= 0 && _holdFor[Item(at)].boughtFor;
                return mark < 0 ? null : _marks[mark].where;
            }

            public int ResalePurse(int at)
            {
                int mark = HeldFor(at);
                return mark < 0 ? 0 : _marks[mark].purse;
            }

            public bool ResaleMarket(int at, int units, int worth, out int[] rungs)
            {
                rungs = null;
                int mark = HeldFor(at);
                if (mark < 0) return false;
                var (where, ride, purse) = _marks[mark];
                rungs = Marker.WhatTheMarkTakes(where, _plan[at].EquipmentElement, units, worth, ride, purse);
                return rungs.Length > 0;
            }

            public Func<int, int> PricesHere(int at) => _pass.SellingPricesAhead(_plan[at].EquipmentElement);

            public void HeldBack(int at, int units, int there, int here)
            {
                ItemObject item = Item(at);
                Settlement mark = MarkOf(at, out bool boughtFor);
                if (item == null || mark == null || units <= 0) return;
                if (_pass.Held.TryGetValue(item, out var was))
                {
                    units += was.units;
                    there = Math.Min(there, was.there);
                }
                _pass.Held[item] = (Tongue.Named(mark.Name, mark.StringId), units, there, here, boughtFor);
            }

            public int PriceToSell(int at) => _pass.Price(_plan[at].EquipmentElement, selling: true);

            public int Till() => _pass.Till;

            public int TillNow() => _pass.TillNow;

            public void Staged(int at, int price)
            {
                Counter.Stage(_plan[at], selling: true, price);
                _pass.Tally(Item(at), 1, price);
            }

            public bool Give(int at, int price, out int proceeds)
            {
                ItemObject item = Item(at);
                _pass.Quote(item, 1, price);
                if (!_pass.SellOne(_plan[at], price, _what, _named, out proceeds)) return false;
                if (proceeds == 0) return true;
                _pass.Tally(item, 1, proceeds);
                return true;
            }

            public float Today => (float)CampaignTime.Now.ToDays;

            public void RecordedSale(int at, int unitPaid, int price, int bestPays, int keptFor)
            {
                LedgerBehavior ledger = LedgerBehavior.Instance;
                float bought = 0f;
                int from = TradeMath.FromAMarket;
                long number = ledger == null ? 0L : ledger.RecordSale(PaidKeyAt(at), 1, unitPaid, out bought, out from);
                ItemObject item = Item(at);
                if (item == null) return;
                float margin = Options.Current.MinProfitMargin;
                float share = Options.Current.HoldCargoForBestMarket;
                int waited = bought > 0f ? (int)Math.Floor(Today - bought) : -1;
                int agedAfter = Options.Current.SellAtCostAfterDays;
                bool eachAtItsOwn = Options.Current.CostBasisMode == Options.CostOfEachUnit;
                bool aged = eachAtItsOwn && agedAfter > 0 && bought > 0f && Today - bought >= agedAfter;
                Log.Write("unit " + (number > 0L ? "#" + number + " " : "") + "of " +
                          Tongue.Named(item.Name, item.StringId) + ", " + TradeMath.WhereFrom(from) + " for " + unitPaid +
                          (waited >= 0 ? " " + waited + " day(s) ago" : "") + ", sold for " + price +
                          (aged
                              ? ", at least the " + unitPaid + " it was bought for, as it had waited past the " +
                                agedAfter + " day(s) of Sell at cost after"
                              : eachAtItsOwn
                                  ? ", at least the " + TradeMath.LeastThatClears(unitPaid, margin) +
                                    " it needed to clear your margin"
                                  : "") +
                          (aged ? "" : AgainstTheHoldLine(at, bestPays, keptFor, share)) +
                          LedgerBehavior.TradeXpNote(from, _plan[at].EquipmentElement));
            }

            private string AgainstTheHoldLine(int at, int bestPays, int keptFor, float share)
            {
                if (keptFor < 0) return "";
                Settlement mark = MarkOf(at, out bool boughtFor);
                if (mark == null) return TradeRules.WhyNothingWasHeld(_holdFor.TryGetValue(Item(at), out var held) ? held.why : NoHold.NoMarket);
                string named = Tongue.Named(mark.Name, mark.StringId) +
                               (boughtFor ? ", the Sell At it was bought for" : ", the marked market");
                return bestPays > 0
                    ? ", and at least the " + TradeRules.BestMarketFloor(bestPays, share) + " that is " +
                      Math.Round(share * 100f) + "% of the " + bestPays + " " + named + " would pay for it"
                    : ", past the " + keptFor + " unit(s) Hold cargo for the best market keeps for " + named;
            }

            public void RecordedFreeSale(int at, int price) =>
                LedgerBehavior.Instance?.RecordFreeSale(_plan[at].EquipmentElement, price, "");
        }

        private const float HoldShareOff = 0f;

        private static Block WhatCapsAGood(in Good good, int price,
                                           (int count, int spent) taken, int held, float shareCap) =>
            TradeRules.WhatCapsAGood(good, price, taken, held, shareCap, Options.Current);

        private static bool NoRoomForOneMore(in Good good, float roomLeft) =>
            TradeRules.NoRoomForOneMore(good, roomLeft);

        private static string _foodMissed;

        private static readonly Dictionary<ItemObject, (int bar, string to, int sell)> _pastTheBar =
            new Dictionary<ItemObject, (int bar, string to, int sell)>();

        private static (int upTo, string to, int sell) WhatItSellsOnFor(Pass pass, ItemRosterElement el)
        {
            ItemObject item = el.EquipmentElement.Item;
            TradeRoute row;
            if (pass.Site != null)
            {
                LedgerBehavior ledger = LedgerBehavior.Instance;
                row = ledger == null ? null : ledger.HereRow(pass.Site, item, out _);
            }
            else
                row = Plan.BestSale(item, pass.PricesAhead(el.EquipmentElement), 1,
                                    LedgerBehavior.InAll(pass.Party.ItemRoster, item) + pass.Books.Held(pass.Sim, item.StringId),
                                    pass.Spendable(), null, out _, out _);
            if (row?.To == null || row.QtyUncut <= 0) return (0, null, 0);
            return (TradeRules.HighestPriceThatSellsOn(row.SellPrice, TradePolicy.ResaleSafety(),
                                                       Options.Current.MinProfitMargin),
                    Tongue.Named(row.To.Name, row.To.StringId), row.SellPrice);
        }

        private static List<(ItemRosterElement el, Good good, int price, int ceiling)> CheapestFirst(
            Pass pass, Func<ItemObject, bool> wanted, float tolerance = 1f, bool sellsOn = false)
        {
            var shelf = new List<(ItemRosterElement el, int price)>();
            var goods = new List<ItemObject>();
            ItemRoster shopRoster = pass.Stock;
            for (int i = 0; i < shopRoster.Count; i++)
            {
                ItemRosterElement el = shopRoster.GetElementCopyAtIndex(i);
                ItemObject it = el.EquipmentElement.Item;
                if (el.Amount <= 0 || !wanted(it)) continue;
                if (pass.Books.Sold(pass.Sim, it.StringId)) continue;
                if (pass.TheirsToSell(el) <= 0) continue;
                int price = pass.Price(el.EquipmentElement, selling: false);
                if (price <= 0) continue;
                shelf.Add((el, price));
                goods.Add(it);
            }
            LedgerBehavior.Instance?.PrimeMarketsFor(goods);

            var found = new List<(ItemRosterElement el, Good good, int price, int ceiling)>();
            _foodMissed = null;
            if (sellsOn) _pastTheBar.Clear();
            int missedAt = int.MaxValue;
            foreach (var (el, price) in shelf)
            {
                ItemObject it = el.EquipmentElement.Item;
                int worth = TradePolicy.UnpaidWorth(it);
                int ceiling = TradeMath.MostToPayOverTheCheapest(worth, tolerance);
                bool food = TradePolicy.IsStorableFood(it);
                if (food) ceiling = TradeMath.AtLeastTwiceItsValue(ceiling, it.Value);
                var onward = price > ceiling && sellsOn ? WhatItSellsOnFor(pass, el) : (0, null, 0);
                if (price > ceiling && TradeRules.AHungryPartyMayPay(price, ceiling, onward.upTo))
                {
                    _pastTheBar[it] = (ceiling, onward.to, onward.sell);
                    found.Add((el, TradePolicy.Describe(it), price, onward.upTo));
                    continue;
                }
                if (price > ceiling)
                {
                    if (food && price < missedAt)
                    {
                        missedAt = price;
                        _foodMissed = it.Name + " at " + price + " against a bar of " + ceiling + " (" + worth +
                                      " the cheapest price it knows, " + it.Value + " its value)";
                    }
                    continue;
                }
                found.Add((el, TradePolicy.Describe(it), price, ceiling));
            }
            found.Sort((x, y) => x.price.CompareTo(y.price));
            return found;
        }

        public static void ExecuteResupply(Settlement settlement, bool quiet = false, bool aDayFirst = false)
        {
            _unfitted = default;
            _leftBehind = null;
            if (Options.Current.KeepFoodDays <= 0) return;
            if (FoodWaitsForTheNextMarket(settlement)) return;
            Pass pass = Pass.Open(settlement, quiet);
            if (pass == null) return;
            Resupply(pass, aDayFirst);
        }

        private static void ADayOfFoodOnTheRoad(Pass pass)
        {
            if (Options.Current.KeepFoodDays <= 0 || pass == null) return;
            Resupply(pass, aDayFirst: true);
        }

        private static void Resupply(Pass pass, bool aDayFirst)
        {
            int own = TradePolicy.OwnFoodHeld(pass.Party.ItemRoster, pass.Books, pass.Sim);
            int shortfall = TradePolicy.FoodWanted() - own;
            if (aDayFirst) shortfall = Math.Min(shortfall, TradePolicy.ShortOfADay(own));
            if (shortfall <= 0) return;
            int wanted = shortfall;

            int stocked = 0, simSpent = 0;
            float simWeight = pass.Books.Weight(pass.Sim);
            float shareCap = pass.ShareCap;
            (ItemRosterElement el, Good good, int fed, int ceiling, int remaining, (int, int) taken, int held)?
                firstLeft = null;

            var larder = CheapestFirst(pass,
                it => TradePolicy.IsStorableFood(it) && TradePolicy.MayBuy(it, pass.Locked, out _, toFeed: true),
                TradeMath.ShortFoodTolerance);
            bool hungry = TradePolicy.ShortOfADay(own) > 0;
            if (larder.Count == 0 && !hungry)
            {
                string missed = _foodMissed;
                Log.Repeatable("resupply none on sale", pass.Key,
                               "resupply: your party is short " + shortfall + " unit(s) of food, and no food TradeLord " +
                               "may buy is on sale " + pass.Where + " at up to 1.5 times the cheapest price it " +
                               "knows for it or twice its value" +
                               (missed == null ? ", nor any it may buy at all" : ": the cheapest on sale is " + missed));
                return;
            }
            string stopped = null, hungryStopped = null;
            int pastTheCapUnits = 0, pastTheCapGold = 0, belowTheReserveUnits = 0, belowTheReserveGold = 0;

            pass.CountFrom();
            InAPass(() =>
            {
                foreach (var (el, good, _, ceiling) in larder)
                {
                    if (pass.DirectionError || shortfall <= 0) break;
                    ItemObject item = el.EquipmentElement.Item;
                    int fed = TradeRules.FoodValue(good);
                    if (fed <= 0) continue;
                    int remaining = pass.TheirsToSell(el);
                    var prior = pass.Books.Purchases(pass.Sim, item.StringId);
                    int countThis = prior.count, spentThis = prior.spent;
                    int held = LedgerBehavior.InAll(pass.Party.ItemRoster, item) +
                               pass.Books.Held(pass.Sim, item.StringId);

                    while (shortfall > 0 && remaining > 0)
                    {
                        int price = pass.Price(el.EquipmentElement, selling: false);
                        if (price <= 0 || price > ceiling)
                        {
                            stopped = "its price is above both 1.5 times the cheapest TradeLord knows and twice its value";
                            break;
                        }
                        bool aDayShort = TradePolicy.ShortOfADay(own + wanted - shortfall) > 0;
                        if (aDayShort && pass.WouldEmptyYourPurse(price))
                        {
                            stopped = "your purse cannot pay for it";
                            break;
                        }
                        bool belowTheReserve = aDayShort && pass.WouldReachYourReserveToFeed(price, hungry);
                        if (!aDayShort && pass.WouldReachYourReserveToFeed(price, hungry))
                        {
                            stopped = hungry ? "buying it would reach your gold reserve"
                                             : "buying it would reach your gold reserve or spending cap";
                            break;
                        }
                        bool pastTheCap = hungry && !belowTheReserve && pass.WouldReachYourReserve(price);
                        if (WhatCapsAGood(good, price, (countThis, spentThis), held, shareCap) != Block.None)
                        {
                            stopped = "your buying caps for it are reached";
                            break;
                        }
                        if (pass.Village && remaining <= 1) { stopped = TheVillageLastUnit; break; }
                        if (NoRoomForOneMore(good, pass.Room() - simWeight))
                        {
                            stopped = "your cargo has no room for it";
                            if (firstLeft == null)
                                firstLeft = (el, good, fed, ceiling, remaining, (countThis, spentThis), held);
                            break;
                        }

                        if (pass.Sim)
                        {
                            simSpent += price;
                            pass.Books.NotePurchase(item.StringId, price, good.Weight, fed);
                            simWeight = pass.Books.Weight(pass.Sim);
                            Counter.Stage(el, selling: false, price);
                        }
                        else
                        {
                            if (!pass.BuyOne(el, price, "restocking", "Restocking", out price)) break;
                            if (price == 0) break;
                            LedgerBehavior.Instance?.RecordPurchase(LedgerBehavior.PaidKey(el.EquipmentElement), new[] { price }, pass.BoughtFrom);
                            pass.Books.NoteBought(item.StringId, price);
                        }
                        stocked++;
                        remaining--;
                        shortfall -= fed;
                        countThis++;
                        spentThis += price;
                        held++;
                        pass.Tally(item, 1, price);
                        if (pastTheCap) { pastTheCapUnits++; pastTheCapGold += price; }
                        if (belowTheReserve) { belowTheReserveUnits++; belowTheReserveGold += price; }
                    }
                }

                int hunger = TradePolicy.ShortOfADay(own + wanted - shortfall);
                if (hunger <= 0 || pass.DirectionError) return;
                int hungryUnits = 0, hungryGold = 0;
                var lean = CheapestFirst(pass,
                    it => TradePolicy.IsStorableFood(it) && TradePolicy.MayBuy(it, pass.Locked, out _, toFeed: true),
                    TradeMath.HungryFoodTolerance, sellsOn: true);
                var saidPastTheBar = new HashSet<ItemObject>();
                foreach (var (el, good, _, ceiling) in lean)
                {
                    if (pass.DirectionError || hunger <= 0) break;
                    ItemObject item = el.EquipmentElement.Item;
                    int fed = TradeRules.FoodValue(good);
                    if (fed <= 0) continue;
                    int remaining = pass.TheirsToSell(el);
                    var prior = pass.Books.Purchases(pass.Sim, item.StringId);
                    int countThis = prior.count, spentThis = prior.spent;
                    int held = LedgerBehavior.InAll(pass.Party.ItemRoster, item) +
                               pass.Books.Held(pass.Sim, item.StringId);

                    while (hunger > 0 && remaining > 0)
                    {
                        int price = pass.Price(el.EquipmentElement, selling: false);
                        if (price <= 0 || price > ceiling)
                        {
                            hungryStopped = "its price is above twice the cheapest TradeLord knows, twice its value and what it would sell on for";
                            break;
                        }
                        if (pass.WouldEmptyYourPurse(price))
                        {
                            hungryStopped = "your purse cannot pay for it";
                            break;
                        }
                        bool belowTheReserve = pass.WouldReachYourReserveToFeed(price, hungry);
                        if (WhatCapsAGood(good, price, (countThis, spentThis), held, shareCap) != Block.None)
                        {
                            hungryStopped = "your buying caps for it are reached";
                            break;
                        }
                        if (pass.Village && remaining <= 1) { hungryStopped = TheVillageLastUnit; break; }
                        if (NoRoomForOneMore(good, pass.Room() - simWeight))
                        {
                            hungryStopped = "your cargo has no room for it";
                            if (firstLeft == null)
                                firstLeft = (el, good, fed, ceiling, remaining, (countThis, spentThis), held);
                            break;
                        }
                        bool pastTheCap = hungry && !belowTheReserve && pass.WouldReachYourReserve(price);

                        if (pass.Sim)
                        {
                            simSpent += price;
                            pass.Books.NotePurchase(item.StringId, price, good.Weight, fed);
                            simWeight = pass.Books.Weight(pass.Sim);
                            Counter.Stage(el, selling: false, price);
                        }
                        else
                        {
                            if (!pass.BuyOne(el, price, "restocking", "Restocking", out price)) break;
                            if (price == 0) break;
                            LedgerBehavior.Instance?.RecordPurchase(LedgerBehavior.PaidKey(el.EquipmentElement), new[] { price }, pass.BoughtFrom);
                            pass.Books.NoteBought(item.StringId, price);
                        }
                        stocked++;
                        remaining--;
                        shortfall -= fed;
                        hunger -= fed;
                        countThis++;
                        spentThis += price;
                        held++;
                        hungryUnits++;
                        hungryGold += price;
                        pass.Tally(item, 1, price);
                        if (_pastTheBar.TryGetValue(item, out var past) && saidPastTheBar.Add(item))
                            Log.Write("resupply: " + item.StringId + " at " + price + " is past the bar of " + past.bar +
                                      ", but the TradeLord ledger would sell it on at " + past.to + " for " + past.sell +
                                      ", so it is bought as your party's own food" + (pass.Sim ? Counter.Aside : ""));
                        if (pastTheCap) { pastTheCapUnits++; pastTheCapGold += price; }
                        if (belowTheReserve) { belowTheReserveUnits++; belowTheReserveGold += price; }
                    }
                }
                if (hungryUnits > 0)
                    Log.Write((pass.Sim ? "resupply (simulated, best case): " : "resupply: ") +
                              "your party had less than a day of its own food, so " + hungryUnits + " item(s) were bought for " +
                              hungryGold + " gold at up to twice the cheapest price TradeLord knows or twice their value " +
                              pass.Where);
                else if (hungryStopped != null)
                    Log.Repeatable("resupply hungry", pass.Key + "/" + hungryStopped,
                                   "resupply: your party has less than a day of its own food, and nothing more was " +
                                   "bought " + pass.Where + ": " + hungryStopped);
                else
                {
                    string missed = lean.Count == 0 ? _foodMissed : null;
                    Log.Repeatable("resupply hungry", pass.Key,
                                   "resupply: your party has less than a day of its own food, and none is on sale " +
                                   pass.Where + " at up to twice the cheapest price TradeLord knows or twice its " +
                                   "value, within what your purse can pay, your buying caps and your cargo room" +
                                   (missed == null ? "" : ": the cheapest on sale is " + missed));
                }
            });

            if (pastTheCapUnits > 0)
                Log.Write((pass.Sim ? "resupply (simulated, best case): " : "resupply: ") +
                          "your party had less than a day of its own food, so " + pastTheCapUnits + " item(s) for " +
                          pastTheCapGold + " gold were bought past Max spend per visit " + pass.Where +
                          ", still within your gold reserve");
            if (belowTheReserveUnits > 0)
                Log.Write((pass.Sim ? "resupply (simulated, best case): " : "resupply: ") +
                          "your party had less than a day of its own food, so " + belowTheReserveUnits + " item(s) for " +
                          belowTheReserveGold + " gold of that one day of food were bought below your gold reserve " +
                          pass.Where);
            if (shortfall > 0 && firstLeft.HasValue && !pass.DirectionError)
            {
                var left = firstLeft.Value;
                var food = FoodTheHoldLeftBehind(pass, left.el, left.good, left.fed, left.ceiling, shortfall,
                                                 left.remaining, left.taken, left.held, shareCap,
                                                 pass.Village, hungry);
                if (pass.Site != null) _unfitted = (food.weight, food.cost, true);
            }
            if (stocked <= 0)
            {
                if (shortfall > 0 && stopped != null && !pass.DirectionError)
                    Log.Repeatable("resupply none bought", pass.Key + "/" + stopped,
                                   "resupply: your party is short " + shortfall + " unit(s) of food, and none was bought " +
                                   pass.Where + ": " + stopped);
                return;
            }

            if (aDayFirst)
                Log.Write((pass.Sim ? "resupply (simulated, best case): " : "resupply: ") + "your party had less than " +
                          "a day of its own food, so a day of it was bought before any trade good " + pass.Where);
            _buyStalled = null;
            int spent = pass.Spent(simSpent);
            pass.Moved(gold: spent, selling: false);
            Log.Write((pass.Sim ? "resupply (simulated, best case): " : "resupply: ") + stocked +
                      " items, -" + spent + " gold " + pass.Where +
                      ", still short " + (shortfall > 0 ? shortfall : 0) + " unit(s) of food");
            pass.Logged(selling: false, "restocking the larder");
            if (!pass.Muted) _told.Add(Told.Bought, pass.Sim, pass.Detail, stocked, spent);
        }

        private const string TheVillageLastUnit =
            "a village is left its last unit of each good, so the game's own buy products option always has stock to show";

        private static string WhyNoHaulAnimalHere(Pass pass)
        {
            ItemRoster shelf = pass.Stock;
            int onSale = 0, cheapest = int.MaxValue;
            ItemObject pick = null;
            for (int i = 0; shelf != null && i < shelf.Count; i++)
            {
                ItemRosterElement el = shelf.GetElementCopyAtIndex(i);
                ItemObject it = el.EquipmentElement.Item;
                if (el.Amount <= 0 || !TradePolicy.MayHaul(it, pass.Locked)) continue;
                if (pass.Books.Sold(pass.Sim, it.StringId)) continue;
                int units = pass.TheirsToSell(el);
                if (units <= 0) continue;
                int price = pass.Price(el.EquipmentElement, selling: false);
                if (price <= 0) continue;
                onSale += units;
                if (price >= cheapest) continue;
                cheapest = price;
                pick = it;
            }
            if (pick == null) return "none is on sale here";
            string from = WhereTheHaulBarComesFrom(pick, out int bar);
            return "the cheapest of the " + onSale + " on sale here is " + pick.Name + " at " + cheapest +
                   ", against a bar of " + bar + ", which Most it will pay for a haul animal sets on " + from;
        }

        private static string WhereTheHaulBarComesFrom(ItemObject pick, out int bar)
        {
            var known = LedgerBehavior.Instance?.BestBuy(pick) ?? (null, 0);
            int worth = TradePolicy.UnpaidWorth(pick);
            bar = TradeMath.MostToPayOverTheCheapest(worth, Options.Current.HaulAnimalPriceTolerance);
            return known.Item1 == null || known.Item2 <= 0
                ? worth + ", its value, as TradeLord knows no price for it"
                : "the " + worth + " it knows at " + known.Item1.Name + ", about " +
                  Travel.EstimateDaysFromParty(known.Item1).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) +
                  " day(s) away";
        }

        private static string ItsLoadFellShort((ItemObject item, int price, int earns) turned)
        {
            string from = WhereTheHaulBarComesFrom(turned.item, out int bar);
            return turned.item.Name + " at " + turned.price + " is over the bar of " + bar +
                   ", which Most it will pay for a haul animal sets on " + from +
                   ", and the goods it would carry on this load earn " + turned.earns;
        }

        private static (float weight, int cost) FoodTheHoldLeftBehind(Pass pass, ItemRosterElement el, in Good good,
                                                                      int fed, int ceiling, int shortfall,
                                                                      int remaining, (int count, int spent) taken,
                                                                      int held, float shareCap, bool village,
                                                                      bool starving)
        {
            Func<int, int> ahead = pass.PricesAhead(el.EquipmentElement);
            int budget = pass.SpendableToFeed(starving);
            float weight = 0f;
            int cost = 0, units = 0;
            while (shortfall > 0 && remaining > 0)
            {
                int price = ahead(units);
                if (price <= 0 || price > ceiling || price >= budget) break;
                if (WhatCapsAGood(good, price, taken, held, shareCap) != Block.None) break;
                if (village && remaining <= 1) break;
                units++;
                remaining--;
                held++;
                shortfall -= fed;
                budget -= price;
                weight += good.Weight;
                cost = TradeMath.AddedUp(cost, price);
                taken = (taken.count + 1, taken.spent + price);
            }
            return (weight, cost);
        }

        private static IMarketData _roadMarket;
        private static bool _roadMarketFailed;

        internal static void ForgetRoadMarket() { _roadMarket = null; _roadMarketFailed = false; }

        private static IMarketData RoadMarket()
        {
            if (_roadMarket != null || _roadMarketFailed) return _roadMarket;
            try
            {
                Type made = typeof(Settlement).Assembly.GetType("TaleWorlds.CampaignSystem.Settlements.FakeMarketData");
                _roadMarket = made == null ? null : Activator.CreateInstance(made, true) as IMarketData;
            }
            catch (Exception e) { Log.Error(e, "road pricing (trading with caravans is off)"); }
            if (_roadMarket == null)
            {
                _roadMarketFailed = true;
                Log.Write("caravan trading: this game version has no off-market pricing TradeLord can read - trading with caravans is disabled, markets are unaffected");
            }
            return _roadMarket;
        }

        private static bool _saidTheOfferIsUnguarded;

        private static IMarketData TheirOfferFrom(MobileParty villagers)
        {
            Village home = villagers.HomeSettlement?.Village;
            if (home == null)
            {
                Log.Write(villagers.Name + " have no home village to price their offer at, " +
                          "so TradeLord leaves their offer to you");
                return null;
            }
            if (Meetings.TheirOfferIsGuarded()) return new TheirOffer(home);
            if (!_saidTheOfferIsUnguarded)
            {
                _saidTheOfferIsUnguarded = true;
                Log.Write("villagers: TradeLord could not take hold of the game's own offer on this game " +
                          "version, so it could not stop the same goods being bought twice. It leaves every " +
                          "villagers' offer to you until that is fixed.");
            }
            return null;
        }

        private static IMarketData PricedOnTheRoad(MobileParty met)
        {
            if (met != null && met.IsVillager) return TheirOfferFrom(met);
            if (met == null || !met.IsCaravan) return RoadMarket();
            MobileParty me = MobileParty.MainParty;
            Settlement near = me == null ? null : me.CurrentSettlement ??
                SettlementHelper.FindNearestTownToMobileParty(me, MobileParty.NavigationType.All)?.Settlement;
            IMarketData kept = Priced.Kept(near);
            if (kept == null) return RoadMarket();
            Log.Write("caravan " + met.Name + " is priced at " + near.Name + ", the market the game's own trade " +
                      "screen prices a caravan from");
            return kept;
        }

        private static void HandOver(PartyBase me, PartyBase shop, EquipmentElement what, int price)
        {
            me.ItemRoster.AddToCounts(what, -1);
            shop.ItemRoster.AddToCounts(what, 1);
            if (price > 0) GiveGoldAction.ApplyForPartyToCharacter(shop, Hero.MainHero, price, true);
        }

        private static void TakeDelivery(PartyBase shop, PartyBase me, EquipmentElement what, int price)
        {
            shop.ItemRoster.AddToCounts(what, -1);
            me.ItemRoster.AddToCounts(what, 1);
            if (price > 0) GiveGoldAction.ApplyForCharacterToParty(Hero.MainHero, shop, price, true);
        }

        private static bool RoadPartyReachable(MobileParty met)
        {
            if (!Meetings.IsRoadTrader(met)) return false;
            if (met.IsCaravan && met.Party?.Owner == Hero.MainHero)
            {
                Log.Write(met.Name + " is your own caravan, and the game never lets you trade with one of " +
                          "your own, so TradeLord leaves it alone");
                return false;
            }
            if (met.IsCaravan && (met.IsInRaftState || !Meetings.CarriesGoods(met)))
            {
                Log.Write(met.Name + (met.IsInRaftState ? " are on a raft" : " carry no goods") +
                          ", and the game only trades with a caravan that is off its raft and has goods to show, " +
                          "so TradeLord leaves it alone");
                return false;
            }
            if (met.MapEvent != null)
            {
                Log.Write(met.Name + " are in a fight, and the game offers no trade to a party in the middle of " +
                          "one, so TradeLord stays out of it");
                return false;
            }
            IFaction mine = Hero.MainHero?.MapFaction;
            if (mine == null || met.MapFaction == null || !FactionManager.IsAtWarAgainstFaction(met.MapFaction, mine))
                return true;
            Log.Write(met.Name + " are at war with you, and the game offers no trade to a party at war with you, " +
                      "so TradeLord leaves them alone");
            return false;
        }

        private static Books _meetingBooks;
        private static MobileParty _meetingBooksFor;
        private static double _meetingHours = -1d;

        internal static void ForgetTheMeeting()
        {
            _meetingBooks = null;
            _meetingBooksFor = null;
            _meetingHours = -1d;
        }

        private static Books BooksForTheMeeting(MobileParty met)
        {
            double hours = CampaignTime.Now.ToHours;
            if (_meetingBooks != null && _meetingBooksFor == met && Arrivals.StraightBack(hours, _meetingHours))
            {
                _meetingHours = hours;
                _meetingBooks.ForgetTheDryRun();
                Log.Write("meeting " + met.Name + " again: what TradeLord already traded with them still " +
                          "stands, so nothing it sold them is bought back and what it spent still counts");
                return _meetingBooks;
            }
            _meetingBooks = new Books();
            _meetingBooksFor = met;
            _meetingHours = hours;
            return _meetingBooks;
        }

        public static void ExecuteRoadTrade(MobileParty met)
        {
            if (!Options.Current.TradeWithCaravans) return;
            if (!RoadPartyReachable(met)) return;
            bool selling = Options.Current.AutoSellOnEntry && !met.IsVillager, buying = Options.Current.AutoBuyOnEntry;
            if (!selling && !buying) return;
            if (StillSettling(Muted(automated: true))) return;
            IMarketData road = PricedOnTheRoad(met);
            if (road == null) return;
            MobileParty party = MobileParty.MainParty;
            if (party == null) return;

            Books books = BooksForTheMeeting(met);
            int movesBefore = books.Moves(Simulating);
            string why = "trading with a party on the road";
            BeginTheRound();
            if (met.IsVillager)
                LotPass(Pass.Meet(met, road, books, party), why);
            else
            {
                if (selling) SellPass(Pass.Meet(met, road, books, party),
                                      "loot sale on the road", "selling loot on the road", "Road loot selling", why, loot: true);
                if (selling) SellPass(Pass.Meet(met, road, books, party),
                                      "sale on the road", "selling on the road", "Road trading", why, loot: false);
                if (buying) ADayOfFoodOnTheRoad(Pass.Meet(met, road, books, party));
                if (buying) BuyPass(Pass.Meet(met, road, books, party),
                                    "purchase on the road", "buying on the road", "Road buying", why);
            }
            NoteARoadTrade(met, books, movesBefore);
            EndTheRound();
        }

        private const int RankLivestock = TradeRules.RankLivestock;
        private const int RankHaulAnimal = TradeRules.RankHaulAnimal;

        public static void ExecuteHerdRelief(Settlement settlement, bool quiet = false)
        {
            if (!Options.Current.SellSpareMounts) return;
            Pass pass = Pass.Open(settlement, quiet);
            if (pass == null) return;

            int shed = Drove.AnimalsToShed(pass.Party);
            shed -= pass.Books.Shed(pass.Sim);
            if (shed <= 0) return;

            ItemRoster mine = pass.Party.ItemRoster;
            if (!Errands.AnimalsKnown) return;
            TradePolicy.KeptBack(mine, pass.Books, pass.Sim, out Dictionary<ItemObject, int> promised);
            var byHand = new Dictionary<ItemObject, int>();
            var keptByHand = new Dictionary<ItemObject, int>();

            int mountsLeft = Drove.SpareMounts(pass.Party);
            mountsLeft -= pass.Books.MountsShed(pass.Sim);
            int haulsLeft = -1;

            var stable = new List<(ItemRosterElement el, int rank, int price)>();
            for (int i = 0; i < mine.Count; i++)
            {
                ItemRosterElement el = mine.GetElementCopyAtIndex(i);
                ItemObject it = el.EquipmentElement.Item;
                if (el.Amount <= 0 || !TradePolicy.MayShedForHerd(el.EquipmentElement, pass.Locked)) continue;
                int rank = Drove.ShedRank(it);
                if (rank < 0) continue;
                if (!Herding.TheGameCountsItAtOnce(rank == RankLivestock, el.EquipmentElement.ItemModifier != null)) continue;
                if (pass.YoursToSell(el) <= 0) continue;
                int price = pass.Price(el.EquipmentElement, selling: true);
                if (price <= 0) continue;
                stable.Add((el, rank, price));
            }
            if (stable.Count == 0) { Drove.SayWhatItWillNotGiveUp(mine, shed, settlement); return; }
            stable.Sort((x, y) => x.rank != y.rank ? x.rank.CompareTo(y.rank) : x.price.CompareTo(y.price));

            int sold = 0, profit = 0, simGold = 0, simTill = pass.Till;

            pass.CountFrom();
            InAPass(() =>
            {
                foreach (var (el, rank, _) in stable)
                {
                    if (pass.DirectionError || shed <= 0) break;
                    ItemObject item = el.EquipmentElement.Item;
                    int remaining = pass.YoursToSell(el);
                    if (promised.TryGetValue(item, out int owed) && owed > 0)
                    {
                        int spare = Math.Min(remaining, owed);
                        promised[item] = owed - spare;
                        remaining -= spare;
                    }
                    if (!byHand.TryGetValue(item, out int yours)) yours = pass.Books.HandBought(item.StringId);
                    if (yours > 0 && remaining > 0)
                    {
                        int kept = Math.Min(remaining, yours);
                        byHand[item] = yours - kept;
                        remaining -= kept;
                        keptByHand.TryGetValue(item, out int keptBefore);
                        keptByHand[item] = keptBefore + kept;
                    }

                    string paidKey = LedgerBehavior.PaidKey(el.EquipmentElement);
                    Basis basis = Basis.For(TradePolicy.CostBasis(el.EquipmentElement),
                                            LedgerBehavior.Instance?.PurchasedUnits(el.EquipmentElement) ?? 0,
                                            paidKey, pass.Books, pass.Sim, Options.Current,
                                            LedgerBehavior.Instance?.UnitCosts(el.EquipmentElement, el.Amount));

                    while (remaining > 0 && shed > 0)
                    {
                        if (rank != RankLivestock && rank != RankHaulAnimal && mountsLeft <= 0) break;
                        if (rank == RankHaulAnimal && haulsLeft < 0)
                            haulsLeft = Math.Max(0, Drove.HaulAnimalsCargoCanSpare(pass.Party, pass.RoomTakenOnPaper()) - pass.Books.HaulsShed(pass.Sim));
                        if (rank == RankHaulAnimal && haulsLeft <= 0) break;
                        int price = pass.Price(el.EquipmentElement, selling: true);
                        if (price <= 0) break;
                        if (TradeRules.WhatTheTillCanPay(pass.Sim ? simTill : pass.TillNow,
                                                         settlement.IsVillage) < price) break;
                        if (pass.Sim)
                        {
                            simTill -= price;
                            simGold += price;
                            pass.Books.NoteSale(item.StringId, price, Carry.Weighs(item), TradePolicy.FoodValue(item));
                            pass.Books.NoteSoldFrom(paidKey);
                            pass.Books.NoteShed(rank == RankHaulAnimal, rank != RankLivestock);
                            Counter.Stage(el, selling: true, price);
                        }
                        else
                        {
                            if (!pass.SellOne(el, price, "selling an animal to relieve the herd", "Herd relief", out price)) break;
                            if (price == 0) break;
                            pass.Books.NoteSold(item.StringId);
                        }
                        bool bought = basis.SoldOne();
                        if (bought)
                        {
                            if (pass.Sim) pass.Books.NotePaidDrawn(paidKey, basis.SoldAt);
                            else LedgerBehavior.Instance?.RecordSale(paidKey, 1, basis.SoldAt);
                        }
                        else if (!pass.Sim)
                            LedgerBehavior.Instance?.RecordFreeSale(el.EquipmentElement, price,
                                                                    " to get your party back up to speed");
                        int credited = TradeMath.MadeOnAUnit(price, bought, basis.SoldAt);
                        profit += credited;
                        sold++;
                        remaining--;
                        shed--;
                        if (rank == RankHaulAnimal) haulsLeft--;
                        else if (rank != RankLivestock) mountsLeft--;
                        pass.Tally(item, 1, price);
                    }
                }
            });

            if (keptByHand.Count > 0)
            {
                var named = new List<string>();
                foreach (KeyValuePair<ItemObject, int> one in keptByHand)
                    named.Add(one.Value + " " + Tongue.Named(one.Key.Name, one.Key.StringId));
                Log.Write("herd relief" + (pass.Sim ? Counter.Aside : "") + " kept " + string.Join(", ", named) +
                          " that you bought by hand at " + settlement.Name + " on this visit" +
                          (shed > 0 ? ", so your herd still slows your party" : ""));
            }

            if (sold <= 0) return;

            _sellStalled = null;
            int gained = pass.Gained(simGold);
            pass.Moved(profit, gained, selling: true);
            Log.Write((pass.Sim ? "herd relief (simulated, best case): " : "herd relief: ") + sold +
                      " sold, +" + gained + " gold, profit " + profit + " at " + settlement.Name);
            pass.Logged(selling: true, "herd relief, getting the party back up to speed");
            if (!pass.Muted) _told.Add(Told.Sold, pass.Sim, pass.Detail, sold, gained, profit);
        }

        private static bool PurseBelowTheHaulAnimalFloor(Pass pass)
        {
            int floor = Options.Current.HaulAnimalGoldFloor;
            if (floor <= 0) return false;
            int purse = Hero.MainHero.Gold + pass.Books.Purse(pass.Sim);
            if (purse > floor) return false;
            Log.Repeatable("haul animal floor", purse + "/" + floor,
                           "haul animals are left alone: your purse is at " + purse +
                           " gold and Gold before it buys a haul animal is " + floor +
                           ", so nothing is bought until you are above it");
            return true;
        }

        public static bool ExecuteHaulage(Settlement settlement, bool quiet = false)
        {
            var unfitted = _unfitted;
            _unfitted = default;
            var lots = unfitted.food ? null : _leftBehind;
            _leftBehind = null;
            if (!Options.Current.BuyHaulAnimals || unfitted.weight <= 0f || unfitted.cost <= 0) return false;
            Pass pass = Pass.Open(settlement, quiet);
            if (pass == null) return false;
            int own = TradePolicy.OwnFoodHeld(pass.Party.ItemRoster, pass.Books, pass.Sim);
            bool starving = unfitted.food && TradePolicy.ShortOfADay(own) > 0;
            if (!starving && PurseBelowTheHaulAnimalFloor(pass)) return false;

            int herdRoom = Drove.RoomForLivestock(pass.Party);
            herdRoom -= pass.Books.HerdTaken(pass.Sim);
            if (herdRoom <= 0)
            {
                Log.Repeatable("haul animal herd", settlement.StringId,
                               "haul animals are left alone at " + settlement.Name + ": one more animal would put " +
                               "your party into the herd speed penalty");
                return false;
            }

            float each = Drove.CargoAHaulAnimalAdds(pass.Party);
            if (each <= 0f)
            {
                Log.Repeatable("haul animal no room", settlement.StringId,
                               "haul animals are left alone at " + settlement.Name + ": a haul animal would add no " +
                               "cargo room to your party");
                return false;
            }
            float roomLeft = pass.Room() - pass.Books.Weight(pass.Sim);
            if (roomLeft < 0f)
            {
                Log.Repeatable("haul animal overload", settlement.StringId,
                               "haul animals are left alone at " + settlement.Name + ": your cargo is already " +
                               (-roomLeft).ToString("0", System.Globalization.CultureInfo.InvariantCulture) +
                               " over what TradeLord may fill, so none is bought to carry what it left behind");
                return false;
            }

            int hauled = 0, simSpent = 0;
            bool enough = false, floored = false;
            int floor = Options.Current.HaulAnimalGoldFloor, purseAtTheFloor = 0, priceAtTheFloor = 0;
            bool pastTheCap = false;
            bool pastTheFloor = false;
            bool loaded = lots != null && lots.Count > 0;
            int paidByTheirLoad = 0;
            (ItemObject item, int price, int earns) turned = default;
            (ItemObject item, int price, int left) unpaid = default;

            var stable = CheapestFirst(pass, it => TradePolicy.MayHaul(it, pass.Locked),
                                       loaded ? float.PositiveInfinity : Options.Current.HaulAnimalPriceTolerance);
            if (stable.Count == 0)
            {
                Log.Repeatable("haul animal this visit", settlement.StringId + "/" + VisitNumber,
                               "haul animals are left alone at " + settlement.Name + ": " + WhyNoHaulAnimalHere(pass));
                return false;
            }

            pass.CountFrom();
            InAPass(() =>
            {
                foreach (var (el, good, _, ceiling) in stable)
                {
                    if (pass.DirectionError || enough) break;
                    if (!Herding.TheGameCountsItAtOnce(false, el.EquipmentElement.ItemModifier != null)) continue;
                    ItemObject item = el.EquipmentElement.Item;
                    int remaining = pass.TheirsToSell(el);
                    var prior = pass.Books.Purchases(pass.Sim, item.StringId);
                    int countThis = prior.count, spentThis = prior.spent;
                    int held = LedgerBehavior.InAll(pass.Party.ItemRoster, item) +
                               pass.Books.Held(pass.Sim, item.StringId);
                    int bar = loaded
                        ? TradeMath.MostToPayOverTheCheapest(TradePolicy.UnpaidWorth(item), Options.Current.HaulAnimalPriceTolerance)
                        : ceiling;

                    while (remaining > 0 && herdRoom > 0)
                    {
                        int price = pass.Price(el.EquipmentElement, selling: false);
                        if (price <= 0) break;
                        int purse = Hero.MainHero.Gold + pass.Books.Purse(pass.Sim);
                        if (!Herding.PurseClearsTheFloor(purse - price, floor, starving))
                        {
                            floored = true;
                            purseAtTheFloor = purse;
                            priceAtTheFloor = price;
                            enough = true;
                            break;
                        }
                        if (pass.WouldReachYourReserveToFeed(price, starving))
                        {
                            if (unpaid.item == null)
                                unpaid = (item, price, pass.SpendableToFeed(starving));
                            break;
                        }
                        if (WhatCapsAGood(good, price, (countThis, spentThis), held, HoldShareOff) != Block.None) break;
                        if (settlement.IsVillage && remaining <= 1) break;
                        float stillToCarry = TradeMath.WeightTheBudgetCanStillBuy(unfitted.weight, unfitted.cost,
                                                                                   pass.SpendableToFeed(starving) - price);
                        if (!Herding.AnotherHaulAnimalIsWanted(hauled, each, Options.Current.MaxCargoShare,
                                                               roomLeft, stillToCarry))
                        {
                            enough = true;
                            break;
                        }
                        bool dearer = price > bar;
                        if (dearer)
                        {
                            int earns = Herding.WhatTheNextLoadEarns(lots, hauled, each, Options.Current.MaxCargoShare,
                                                                     roomLeft, pass.SpendableToFeed(starving) - price);
                            if (!Herding.ItsLoadPaysForIt(price, earns))
                            {
                                if (turned.item == null) turned = (item, price, earns);
                                break;
                            }
                        }

                        bool overTheCap = starving && pass.WouldReachYourReserve(price);
                        bool underTheFloor = starving && !Herding.PurseClearsTheFloor(purse - price, floor);
                        if (pass.Sim)
                        {
                            simSpent += price;
                            pass.Books.NotePurchase(item.StringId, price, 0f, TradeRules.FoodValue(good));
                            pass.Books.NoteHerdTaken();
                            pass.Books.NoteCapacityAdded(each);
                            Counter.Stage(el, selling: false, price);
                        }
                        else
                        {
                            if (!pass.BuyOne(el, price, "buying a haul animal", "Haul animal buying", out price)) break;
                            if (price == 0) break;
                            LedgerBehavior.Instance?.RecordPurchase(LedgerBehavior.PaidKey(el.EquipmentElement), new[] { price }, pass.BoughtFrom);
                            pass.Books.NoteBought(item.StringId, price);
                        }
                        hauled++;
                        if (dearer) paidByTheirLoad++;
                        remaining--;
                        herdRoom--;
                        countThis++;
                        spentThis += price;
                        held++;
                        pass.Tally(item, 1, price);
                        if (overTheCap) pastTheCap = true;
                        if (underTheFloor) pastTheFloor = true;
                    }
                }
            });

            if (hauled <= 0)
            {
                if (floored)
                    Log.Repeatable("haul animal floor after paying", settlement.StringId,
                                   "haul animals are left alone at " + settlement.Name + ": the cheapest, at " +
                                   priceAtTheFloor + ", would leave your purse at " + (purseAtTheFloor - priceAtTheFloor) +
                                   ", not above the " + floor + " set in Gold before it buys a haul animal");
                else if (turned.item != null)
                    Log.Repeatable("haul animal this visit", settlement.StringId + "/" + VisitNumber,
                                   "haul animals are left alone at " + settlement.Name + ": " + ItsLoadFellShort(turned));
                else if (unpaid.item != null)
                    Log.Repeatable("haul animal this visit", settlement.StringId + "/" + VisitNumber,
                                   "haul animals are left alone at " + settlement.Name + ": " +
                                   Herding.WhatIsLeftCannotPayFor(Tongue.Named(unpaid.item.Name, unpaid.item.StringId),
                                                                  unpaid.price, unpaid.left, starving));
                return false;
            }

            int spent = pass.Spent(simSpent);
            pass.Moved(gold: spent, selling: false);
            float carrying = TradeMath.WeightTheBudgetCanStillBuy(unfitted.weight, unfitted.cost,
                                                                  pass.SpendableToFeed(starving));
            Log.Write((pass.Sim ? "haul animals (simulated, best case): " : "haul animals: ") + hauled +
                      " bought, -" + spent + " gold at " + settlement.Name + ", for " +
                      (unfitted.food ? "food" : "goods") + " weighing " +
                      carrying.ToString("0", System.Globalization.CultureInfo.InvariantCulture) +
                      " that your full cargo left behind and the gold left can still buy" +
                      (pastTheCap ? ", past Max spend per visit as your party has less than a day of its own food" : "") +
                      (pastTheFloor
                          ? (pastTheCap ? ", and" : ", as your party has less than a day of its own food,") +
                            " below Gold before it buys a haul animal"
                          : "") +
                      (paidByTheirLoad > 0
                          ? ", " + paidByTheirLoad + " of them over Most it will pay for a haul animal as the goods " +
                            "each carries on this load earn its price"
                          : "") +
                      (turned.item != null ? ", and passed over the next, as " + ItsLoadFellShort(turned) : "") +
                      (floored
                          ? ", stopping there as the next, at " + priceAtTheFloor + ", would leave your purse at " +
                            (purseAtTheFloor - priceAtTheFloor) + ", not above the " + floor +
                            " set in Gold before it buys a haul animal"
                          : ""));
            pass.Logged(selling: false, "stocking the baggage train");
            if (!pass.Muted) _told.Add(Told.Bought, pass.Sim, pass.Detail, hauled, spent);
            if (!unfitted.food)
            {
                _buyStalled = null;
                _cargoWasFull = false;
                _boughtThisRound += hauled;
            }
            return true;
        }

        public static void ExecuteQuickBuy(Settlement settlement, bool quiet = false) =>
            BuyPass(Pass.Open(settlement, quiet), "quick-buy", "buying", "Buying", "the buying pass");

        private static void BuyPass(Pass pass, string label, string what, string named, string why)
        {
            _unfitted = default;
            _leftBehind = null;
            if (pass == null) return;

            pass.Capture();

            pass.CountFrom();
            var tally = new BlockTally();
            float shareCap = pass.ShareCap;
            var market = new BuyingAt(pass, what, named);

            string purseSaid = null;
            var stock = new List<Pick>();
            int money = pass.Spendable();
            if (money > 0)
            {
                purseSaid = "before this pass " + ThePurseSaid(pass);
                stock = TradePass.WhatToBuy(market, pass.Books, pass.Sim, shareCap,
                                            Options.Current, tally);
            }
            else { tally.Note(Block.BudgetSpent); SayWhatHoldsYourPurse(pass); }

            var stoppedOn = new Dictionary<string, Block>(StringComparer.Ordinal);
            float room = pass.Room();
            Traded moved = default(Traded);
            InAPass(() => moved =
                TradePass.BuyThem(stock, market, pass.Books, pass.Sim, shareCap,
                                  Options.Current, tally, stoppedOn));

            int bought = moved.Units;

            if (pass.Reports && tally.Saw(Block.CarryWeight)) _cargoWasFull = true;
            if (pass.Reports)
                _unfitted = pass.DirectionError
                    ? default
                    : (moved.Unfitted, moved.UnfittedCost, false);
            if (pass.Reports) _leftBehind = pass.DirectionError ? null : moved.LeftBehind;

            int spent = pass.Spent(moved.SimGold);
            if (bought > 0)
            {
                _buyStalled = null;
                _boughtThisRound += bought;
                if (!pass.Sim || Counter.Staging) market.NoteWhatItWasBoughtFor(laidOut: Counter.Staging);
                pass.Moved(gold: spent, selling: false);
                Log.Write(pass.Headed(label) + bought +
                          " items, -" + spent + " gold " + pass.Where);
                pass.Logged(selling: false, why);
                if (tally.Any) Log.Write("  stopped on: " + tally.Summary());
                if (purseSaid != null) Log.Write("  purse: " + purseSaid);
                if (!pass.Muted) _told.Add(Told.Bought, pass.Sim, pass.Detail, bought, spent);
            }
            else if (!pass.DirectionError)
            {
                if (tally.Any) Log.Repeatable(label + "-empty " + pass.Key, tally.Summary(),
                    label + " moved nothing " + pass.Where + ": " + tally.Summary() +
                    (purseSaid != null && tally.Saw(Block.BudgetSpent) ? "; purse " + purseSaid : ""));
                Block stopped = tally.Dominant();
                if (stopped != Block.None && !pass.Muted) NoteStalled(selling: false, stopped);
            }
            SayWhatBecameOfThePlan(pass, market, stock, stoppedOn, tally, money, room);
        }

        private static void SayWhatBecameOfThePlan(Pass pass, BuyingAt market, List<Pick> stock,
                                                   Dictionary<string, Block> stoppedOn, BlockTally tally, int money,
                                                   float room)
        {
            if (!Options.Current.ExtendedDebugLogging || stock.Count == 0) return;
            var lines = new List<string>
            {
                "  buying plan " + pass.Where + ": " + money + " to spend and " + (int)room +
                " cargo room, in the order TradeLord buys"
            };
            int planned = 0;
            for (int i = 0; i < stock.Count; i++)
            {
                Pick one = stock[i];
                ItemObject item = market.ItemAt(one.At);
                TradeRoute row = market.PlanFor(item);
                if (item == null || row?.To == null) continue;
                planned++;
                pass.Detail.TryGetValue(item, out var took);
                stoppedOn.TryGetValue(one.Good.Id ?? "", out Block stop);
                string why = stop != Block.None ? stop.ToString()
                    : tally.Saw(Block.BudgetSpent) ? "not reached once your purse was spent" : "not reached";
                lines.Add("    #" + (i + 1) + " " + one.Good.Id + " for " + row.To.Name + " at " + row.SellPrice +
                          ", x" + one.Plan.Qty + " (up to " + one.Weighed + " before your cargo), +" + one.Plan.Profit +
                          ", " + row.TravelDays.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) +
                          " day(s), Conf " + Scoring.Share(row.Confidence) +
                          (row.Parts.Haste > 0f ? " (" + Confidence.Spelled(row.Parts) + ")" : "") +
                          (row.Trust < 1f ? ", trust " + Scoring.Share(row.Trust) : "") + ", " +
                          one.Key.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) +
                          " a day for each unit of weight, " +
                          TradeMath.PerDenarADay(one.Plan.Profit, one.Plan.Cost, row.TravelDays)
                                   .ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) +
                          " a day for each denar" +
                          (one.LedgerRank > 0 ? ", the TradeLord ledger's row " + one.LedgerRank : ", not a TradeLord ledger row here") +
                          ": " + (took.count > 0
                              ? "bought " + took.count + " for " + took.gold +
                                (took.count < one.Plan.Qty ? ", " + (one.Plan.Qty - took.count) + " short of the plan on " + why : "")
                              : "not bought, " + why));
            }
            if (TradePass.OrdersWereWeighed && planned > 1)
                lines.Add("    with the same " + money + " and " + (int)room + " cargo room, profit a day for each " +
                          "denar would make +" + TradePass.WouldMakeByDenar + ", " + ADay(TradePass.WeighsByDenar) +
                          (Options.Current.ConfidenceRanking ? " once each good is weighed at the Conf of selling there" : "") +
                          ", and profit a day for each unit of weight +" + TradePass.WouldMakeByWeight + ", " +
                          ADay(TradePass.WeighsByWeight) + ", so TradeLord bought " +
                          (TradePass.OrderedByDenar ? "by the denar" : "by the weight") + ", and " +
                          (tally.Saw(Block.BudgetSpent)
                              ? "your purse ran out before your cargo room"
                              : tally.Saw(Block.CarryWeight)
                                  ? "your cargo room ran out before your purse"
                                  : "neither your purse nor your cargo room ran out"));
            Log.WriteMany(lines);
        }

        private static string ADay(double weighed) =>
            weighed.ToString("0", System.Globalization.CultureInfo.InvariantCulture) + " a day";

        private static void LotPass(Pass pass, string why)
        {
            const string label = "villagers' offer taken";
            pass.CountFrom();
            var market = new BuyingAt(pass, "buying the villagers' offer", "Taking the villagers' offer",
                                      theirOffer: true);

            Block stops = TradePass.WhatStopsTheLot(market, pass.Books, pass.Sim, Options.Current, out Lot lot);
            if (lot.Units == 0) return;
            Log.Write(pass.Met.Name + " offer " + lot.Units + " goods for " + lot.Price + " gold" +
                      (lot.Weighed ? ", which TradeLord reckons it can sell on for " + (int)lot.Resale : "") +
                      (stops == Block.None
                          ? ": TradeLord takes the lot"
                          : ": TradeLord leaves the offer to you (" + stops +
                            (lot.Stopper >= 0 ? ", over " + market.IdAt(lot.Stopper) : "") +
                            (stops == Block.BudgetSpent ? ", " + market.Spendable() + " of your purse free to spend" : "") +
                            ")"));

            if (stops != Block.None)
            {
                if (!pass.Muted) Notices.Say(WhyTheOfferIsLeft(market, stops, lot), Notices.Note);
                return;
            }

            Traded moved = default(Traded);
            InAPass(() => moved = TradePass.TakeTheLot(market, pass.Books, pass.Sim));

            int bought = moved.Units;
            int spent = pass.Spent(moved.SimGold);
            if (bought <= 0) return;
            if (!pass.Sim) Meetings.TookTheirOffer(pass.Met);
            if (!pass.Sim || Counter.Staging) market.NoteWhatItWasBoughtFor(laidOut: Counter.Staging);
            pass.Moved(gold: spent, selling: false);
            Log.Write(pass.Headed(label) + bought + " items, -" + spent + " gold " + pass.Where);
            pass.Logged(selling: false, why);
            market.SayTheGearWrittenDownAsLoot();
            if (!pass.Muted) _told.Add(Told.Bought, pass.Sim, pass.Detail, bought, spent);
        }

        private static TextObject WhyTheOfferIsLeft(BuyingAt market, Block stops, in Lot lot)
        {
            TextObject said;
            if (stops == Block.BelowMargin)
            {
                said = Tongue.Text("{=TL461}TradeLord left the villagers' offer to you: {GOLD} denars for goods it reckons it can sell on for {RESALE}, short of your Minimum profit margin.");
                said.SetTextVariable("GOLD", lot.Price);
                said.SetTextVariable("RESALE", (int)lot.Resale);
            }
            else if (stops == Block.BudgetSpent)
            {
                said = Tongue.Text("{=TL462}TradeLord left the villagers' offer to you: they ask {GOLD} denars, and {SPEND} of your purse is free to spend.");
                said.SetTextVariable("GOLD", lot.Price);
                said.SetTextVariable("SPEND", Math.Max(0, market.Spendable()));
            }
            else if (lot.Stopper >= 0)
            {
                said = Tongue.Text("{=TL463}TradeLord left the villagers' offer to you because of the {GOOD} in it: {REASON}.");
                said.SetTextVariable("GOOD", market.NameAt(lot.Stopper));
                said.SetTextVariable("REASON", WhyOneGoodKeepsTheOfferOff(stops));
            }
            else
            {
                said = Tongue.Text("{=TL464}TradeLord left the villagers' offer to you: {REASON}.");
                said.SetTextVariable("REASON", BlockTally.Phrase(stops));
            }
            return said;
        }

        private static TextObject WhyOneGoodKeepsTheOfferOff(Block stops)
        {
            switch (stops)
            {
                case Block.MountOrHaulAnimal:
                    return Tongue.Text("{=TL465}TradeLord never buys a horse to trade");
                case Block.NotMerchandise:
                case Block.NotTradable:
                    return Tongue.Text("{=TL466}it is not a good TradeLord trades");
                case Block.NoStock:
                    return Tongue.Text("{=TL467}the game puts no price on it");
                default:
                    return BlockTally.Phrase(stops);
            }
        }

        private sealed class BuyingAt : IBuyingMarket
        {
            private readonly Pass _pass;
            private readonly string _what;
            private readonly string _named;
            private readonly bool _theirOffer;
            private ItemRosterElement[] _shelf;
            private Dictionary<string, int> _asked;
            private Dictionary<int, (Settlement where, Ladder rungs, int till)> _resale;
            private Dictionary<ItemObject, (int units, int gold)> _resold;
            private Dictionary<ItemObject, TradeRoute> _plans;
            private List<string> _gear;

            internal BuyingAt(Pass pass, string what, string named, bool theirOffer = false)
            {
                _pass = pass;
                _what = what;
                _named = named;
                _theirOffer = theirOffer;
            }

            private bool InTheOffer(int at) =>
                !_theirOffer || Item(at)?.ItemCategory != DefaultItemCategories.PackAnimal;

            private ItemRosterElement[] Shelf
            {
                get
                {
                    if (_shelf != null) return _shelf;
                    ItemRoster shopRoster = _pass.Stock;
                    _shelf = new ItemRosterElement[shopRoster.Count];
                    for (int at = 0; at < _shelf.Length; at++)
                        _shelf[at] = shopRoster.GetElementCopyAtIndex(at);
                    return _shelf;
                }
            }

            private ItemObject Item(int at) => Shelf[at].EquipmentElement.Item;

            internal ItemObject ItemAt(int at) => at >= 0 && at < Shelf.Length ? Item(at) : null;

            public int Count => Shelf.Length;

            public bool Stopped => _pass.DirectionError;

            public bool Village => _pass.Site != null && _pass.Site.IsVillage;

            public int AmountAt(int at) => InTheOffer(at) ? Shelf[at].Amount : 0;

            public Good GoodAt(int at) => TradePolicy.Describe(Item(at));

            public bool MayBuy(int at, in Good good, out Block why) =>
                TradePolicy.MayBuy(good, Item(at), _pass.Locked, out why, wholeOffer: _theirOffer);

            public string IdAt(int at) => Item(at)?.StringId ?? "";

            public string NameAt(int at) => Item(at)?.Name?.ToString() ?? IdAt(at);

            public int TheLedgerAsksFor(int at)
            {
                if (_asked == null)
                    _asked = LedgerBehavior.Instance?.WhatTheLedgerBuysAt(_pass.Site)
                             ?? new Dictionary<string, int>(StringComparer.Ordinal);
                ItemObject item = Item(at);
                return item != null && _asked.TryGetValue(item.StringId, out int rank) ? rank : 0;
            }

            public int TheirsToSell(int at) => InTheOffer(at) ? _pass.TheirsToSell(Shelf[at]) : 0;

            public int Carried(int at) => LedgerBehavior.InAll(_pass.Party.ItemRoster, Item(at));

            public void PriceTheMarketsFor(List<Pick> shelf)
            {
                var goods = new List<ItemObject>();
                foreach (Pick one in shelf) goods.Add(Item(one.At));
                LedgerBehavior.Instance?.PrimeMarketsFor(goods);
            }

            public bool Planned(int at, out PlannedSale plan, out Block why)
            {
                plan = default(PlannedSale);
                ItemObject item = Item(at);
                if (item == null) { why = Block.NotMerchandise; return false; }
                TradeRoute row;
                Ladder rungs;
                int till;
                if (_pass.Site != null)
                {
                    why = Block.NoResaleMarket;
                    LedgerBehavior ledger = LedgerBehavior.Instance;
                    row = ledger == null ? null : ledger.HereRow(_pass.Site, item, out why);
                    if (row == null) { if (why == Block.None) why = Block.NoResaleMarket; return false; }
                    EngineTally.Planned++;
                    TradeRoute listed = TheLedgerAsksFor(at) > 0 ? ledger.Listed(_pass.Site, item) : null;
                    if (listed != null && listed.To != row.To) EngineTally.OffTheLedger++;
                    rungs = Plan.SellLadder(row.Leg);
                    till = row.Leg?.Till ?? 0;
                }
                else
                {
                    why = Block.NoResaleMarket;
                    int theirs = TheirsToSell(at);
                    row = Plan.BestSale(item, PricesAhead(at), theirs,
                                        Carried(at) + _pass.Books.Held(_pass.Sim, item.StringId), Spendable(),
                                        null, out rungs, out till);
                    if (row == null) return false;
                    EngineTally.OnTheRoad++;
                }
                why = Block.None;
                plan = new PlannedSale
                {
                    Qty = row.Shown > 0 ? row.Shown : row.Quantity, QtyUncut = row.QtyUncut, Priced = row.Quantity,
                    Profit = row.TotalProfit, Cost = row.Cost, Key = row.Key, KeyByDenar = row.KeyByDenar,
                    KeyByProfit = row.KeyByProfit
                };
                Aim(at, row.To, row.SellPrice, rungs, till);
                if (_plans == null) _plans = new Dictionary<ItemObject, TradeRoute>();
                _plans[item] = row;
                return true;
            }

            private void Aim(int at, Settlement buyer, int price, Ladder rungs, int till)
            {
                ItemObject good = Item(at);
                if (good != null && !(_theirOffer && TradeRules.TakenAsLoot(GoodAt(at), Options.Current)))
                    _pass.Aimed[good] = (Tongue.Named(buyer.Name, buyer.StringId), price);
                if (_resale == null)
                    _resale = new Dictionary<int, (Settlement, Ladder, int)>();
                _resale[at] = (buyer, rungs ?? new Ladder(buyer, Item(at), true, price, 0), till);
            }

            internal void NoteWhatItWasBoughtFor(bool laidOut)
            {
                foreach (var kv in _pass.Detail)
                {
                    TradeRoute row = PlanFor(kv.Key);
                    if (row?.To == null || kv.Value.count <= 0) continue;
                    Marker.Intend(kv.Key, row, kv.Value.count, laidOut);
                }
            }

            internal TradeRoute PlanFor(ItemObject item) =>
                item != null && _plans != null && _plans.TryGetValue(item, out TradeRoute row) ? row : null;

            public bool ResaleMarket(int at, int paid, int units, out int price)
            {
                price = 0;
                ItemObject item = Item(at);
                TradeRoute row = Plan.BestSale(item, paid > 0 ? (Func<int, int>)(ahead => paid) : null, units, 0, 0,
                                               _pass.Site, out Ladder rungs, out int till);
                bool clears = row?.To != null;
                if (!clears) row = Plan.BestSale(item, null, units, 0, 0, _pass.Site, out rungs, out till);
                if (row?.To == null) return false;
                price = row.SellPrice;
                Aim(at, row.To, price, rungs, till);
                if (!clears || (_theirOffer && TradeRules.TakenAsLoot(GoodAt(at), Options.Current))) return true;
                if (_plans == null) _plans = new Dictionary<ItemObject, TradeRoute>();
                _plans[item] = row;
                return true;
            }

            public int ResaleUpTo(int at, int units) =>
                units <= 0 || _resale == null || !_resale.TryGetValue(at, out var far)
                    ? 0 : far.rungs.Through(units);

            public void Resold(int at, int units, int gold)
            {
                ItemObject good = Item(at);
                if (good == null || units <= 0 || !_pass.Aimed.TryGetValue(good, out var aimed)) return;
                if (_resold == null) _resold = new Dictionary<ItemObject, (int units, int gold)>();
                _resold.TryGetValue(good, out var was);
                was = (was.units + units, was.gold + gold);
                _resold[good] = was;
                _pass.Aimed[good] = (aimed.where, TradeMath.PerUnit(was.gold, was.units));
            }

            public int ResaleTill(int at) =>
                _resale != null && _resale.TryGetValue(at, out var far) ? far.till : 0;

            public int PriceToBuy(int at) => _pass.Price(Shelf[at].EquipmentElement, selling: false);

            public Func<int, int> PricesAhead(int at) => _pass.PricesAhead(Shelf[at].EquipmentElement);

            public int Spendable() =>
                _theirOffer ? TradeActionBehavior.PurseForTheirOffer(_pass.Books, _pass.Sim) : _pass.Spendable();

            public float Room() => _pass.Room();

            public int HerdRoom() => Drove.RoomForLivestock(_pass.Party);

            public void Staged(int at, int price)
            {
                Counter.Stage(Shelf[at], selling: false, price);
                _pass.Books.NoteBoughtToTrade(LedgerBehavior.PaidKey(Shelf[at].EquipmentElement),
                                              TradePolicy.FoodValue(Item(at)));
                _pass.Tally(Item(at), 1, price);
            }

            public bool Take(int at, int price, out int cost)
            {
                ItemObject item = Item(at);
                _pass.Quote(item, 1, price);
                if (!_pass.BuyOne(Shelf[at], price, _what, _named, out cost)) return false;
                if (cost != 0 && _theirOffer && TradeRules.TakenAsLoot(GoodAt(at), Options.Current))
                {
                    WriteDownTheirGear(at);
                    _pass.Tally(item, 1, cost);
                    return true;
                }
                if (cost == 0) return true;
                LedgerBehavior.Instance?.RecordPurchase(LedgerBehavior.PaidKey(Shelf[at].EquipmentElement), new[] { cost }, _pass.BoughtFrom,
                                                        traded: true);
                _pass.Tally(item, 1, cost);
                return true;
            }

            private void WriteDownTheirGear(int at)
            {
                string said = LedgerBehavior.Instance?.WriteDownTheirGear(LedgerBehavior.PaidKey(Shelf[at].EquipmentElement),
                                                                          Shelf[at].EquipmentElement, 1);
                if (said == null) return;
                if (_gear == null) _gear = new List<string>();
                _gear.Add(said);
            }

            internal void SayTheGearWrittenDownAsLoot()
            {
                if (_gear == null || _gear.Count == 0) return;
                Log.Write("  gear within Sell loot up to tier written down at no cost, like loot: " +
                          string.Join(", ", _gear.ToArray()));
                _gear = null;
            }

            public float ResaleSafety() => TradePolicy.ResaleSafety();
        }

        public static void ShowLedgerReport()
        {
            if (LedgerPanel.TryShowFromMenu()) return;

            var routes = LedgerBehavior.Instance?.BestRoutes(6);
            Log.Write("ledger report: " + (routes?.Count ?? 0) + " profitable routes");
            string body;
            if (routes == null || routes.Count == 0)
                body = Tongue.Text(Options.Current.Omniscient
                    ? "{=TL08}No profitable routes within your travel ceilings. Raise the ceilings in the Trade Pool settings, or move nearer to more markets."
                    : "{=TL89}No profitable routes within your travel ceilings, from the prices you have recorded so far. Walk more markets, or raise the ceilings in the Trade Pool settings.").ToString();
            else
            {
                var sb = new StringBuilder();
                foreach (var r in routes)
                {
                    TextObject line = Tongue.Text(
                        "{=TL84}{ITEM}: buy {FROM} ({BUY} denars) -> sell {TO} ({SELL})  x{QTY} = +{PROFIT} denars, ~{DAYS} day(s) from here");
                    line.SetTextVariable("ITEM", r.Item.Name);
                    line.SetTextVariable("FROM", r.From.Name);
                    line.SetTextVariable("BUY", r.BuyPrice);
                    line.SetTextVariable("TO", r.To.Name);
                    line.SetTextVariable("SELL", r.SellPrice);
                    line.SetTextVariable("QTY", r.Quantity);
                    line.SetTextVariable("PROFIT", r.TotalProfit);
                    line.SetTextVariable("DAYS", r.TravelDays.ToString("0.#"));
                    sb.AppendLine(line.ToString());
                }
                if (Options.Current.ConservativeRouteProjection)
                {
                    sb.AppendLine();
                    sb.Append(Tongue.Text("{=TL49}Profit already has the resale safety factor applied, so it is lower than the prices above suggest.").ToString());
                }
                body = sb.ToString();
            }
            InformationManager.ShowInquiry(new InquiryData(
                Tongue.Text("{=TL07}TradeLord ledger").ToString(), body,
                true, false, Tongue.Text("{=TL09}Close").ToString(), "", null, null));
        }

        private static void SettleTheSales()
        {
            int profit = GameTradeBook.Settle(out bool muted);
            if (profit > 0) AwardTradeXpForOurOwnTrade(profit, muted);
        }

        private static void AwardTradeXpForOurOwnTrade(int profit, bool muted)
        {
            int xp = (int)(profit * Options.Current.TradeXpMultiplier);
            if (xp <= 0) return;
            _pendingXp += xp;
            _pendingProfit += profit;
            if (!muted) _pendingXpMuted = false;
            Log.Write("trade profit fed to the XP system: " + xp + " denars");
        }
    }

    [HarmonyPatch(typeof(InformationManager), "DisplayMessage")]
    internal static class Patch_SilenceChunkedTradeLines
    {
        [HarmonyPriority(Priority.Last)]
        private static bool Prefix(InformationMessage __0)
        {
            if (!TradeActionBehavior.InGameTransaction) return true;
            TradeActionBehavior.NoteSilenced(__0?.Information);
            return false;
        }
    }
}
