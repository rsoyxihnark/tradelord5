using System.Collections.Generic;
using TradeLord;
using Xunit;

namespace TradeLord.Tests
{
    public class BuyPassTests
    {
        private struct Says : IWhatTheGameSays
        {
            public bool Locked() => false;

            public bool Smeltable() => false;

            public bool PartsAllLearned() => true;
        }

        private sealed class Stall
        {
            internal Good Good;
            internal int Amount = 1;
            internal int Price = 100;
            internal int Step;
            internal int Resale = 200;
            internal int ResaleStep;
            internal int BuyerTill;
            internal bool Elsewhere = true;
            internal int Carried;
        }

        private sealed class FakeMarket : IBuyingMarket
        {
            internal readonly List<Stall> Stalls = new List<Stall>();
            internal readonly List<string> Taken = new List<string>();
            internal readonly List<string> LaidOut = new List<string>();
            internal Options Rules = new Options();
            internal Books Ledger = new Books();
            internal bool Sim;
            internal bool OnTheScreen;
            internal int Purse = 100000;
            internal float Cargo = 1000f;
            internal int Herd = 100;
            internal bool InAVillage;
            internal readonly Dictionary<int, int> LedgerAsksFor = new Dictionary<int, int>();
            internal bool Halted;
            internal int RefuseAfter = -1;
            internal int PayNothingAfter = -1;
            internal int Described;
            internal int Ranked = -1;
            internal int Weighed = -1;
            internal float ShareCap;

            internal Stall Add(Good good, int amount = 1, int price = 100, int resale = 200)
            {
                var stall = new Stall { Good = good, Amount = amount, Price = price, Resale = resale };
                Stalls.Add(stall);
                return stall;
            }

            public int Count => Stalls.Count;

            public bool Stopped => Halted;

            public bool Village => InAVillage;

            public int AmountAt(int at) => Stalls[at].Amount;

            public Good GoodAt(int at)
            {
                Described++;
                return Stalls[at].Good;
            }

            public bool MayBuy(int at, in Good good, out Block why) =>
                TradeRules.MayBuy(good, false, Rules, default(Says), out why);

            public int TheLedgerAsksFor(int at) =>
                LedgerAsksFor.TryGetValue(at, out int rank) ? rank : 0;

            public int TheirsToSell(int at) =>
                System.Math.Min(Stalls[at].Amount,
                                Stalls[at].Amount - Ledger.Stocked(Sim, Stalls[at].Good.Id));

            public int Carried(int at) => Stalls[at].Carried;

            public void PriceTheMarketsFor(List<Pick> shelf) => Ranked = shelf.Count;

            internal readonly Dictionary<int, PlannedSale> Plans = new Dictionary<int, PlannedSale>();

            public bool Planned(int at, out PlannedSale plan, out Block why)
            {
                if (Plans.TryGetValue(at, out plan)) { why = Block.None; return true; }
                why = Block.NoResaleMarket;
                if (!Stalls[at].Elsewhere) return false;
                Good good = Stalls[at].Good;
                int held = Stalls[at].Carried + Ledger.Held(Sim, good.Id);
                var ahead = PricesAhead(at);
                int theirs = TradeRules.UnitsAPlanMayTake(good, ahead(0), Ledger.Purchases(Sim, good.Id), held,
                                                          ShareCap, Herd - Ledger.HerdTaken(Sim), TheirsToSell(at),
                                                          Rules);
                if (theirs <= 0)
                {
                    why = good.IsLivestock && Herd - Ledger.HerdTaken(Sim) <= 0
                        ? Block.HerdFull
                        : TradeRules.WhatCapsAGood(good, ahead(0), Ledger.Purchases(Sim, good.Id), held, ShareCap, Rules);
                    if (why == Block.None) why = Block.NoStock;
                    return false;
                }
                int units = 0, profit = 0, cost = 0;
                while (units < theirs)
                {
                    int price = ahead(units);
                    int sell = ResaleUpTo(at, held + units + 1) - ResaleUpTo(at, held + units);
                    if (!TradeMath.BuyAcceptable(price, TradeMath.Realizable(sell, ResaleSafety()), Rules.MinProfitMargin)) break;
                    if (Stalls[at].BuyerTill > 0 && ResaleUpTo(at, held + units + 1) > Stalls[at].BuyerTill) break;
                    if (cost + price > Purse) break;
                    profit += sell - price;
                    cost += price;
                    units++;
                }
                if (units == 0) { why = Block.BelowMargin; return false; }
                Weighed = units;
                Asked.Add((at, units));
                plan = new PlannedSale
                {
                    Qty = units, QtyUncut = units, Profit = profit, Cost = cost,
                    Key = TradeMath.Key(profit, 1f, 1f, false, Stalls[at].Good.Weight, units, 1f),
                    KeyByDenar = TradeMath.KeyByDenar(profit, 1f, 1f, false, cost, 1f),
                    KeyByProfit = TradeMath.KeyByProfit(1f, 1f, false, 1f)
                };
                why = Block.None;
                return true;
            }

            internal readonly List<(int at, int units)> Asked = new List<(int at, int units)>();

            internal int ResaleAsked;

            public bool ResaleMarket(int at, int paid, int units, out int price)
            {
                ResaleAsked++;
                Weighed = units;
                Asked.Add((at, units));
                price = Stalls[at].Resale;
                return Stalls[at].Elsewhere;
            }

            public int ResaleUpTo(int at, int units)
            {
                if (units <= 0 || !Stalls[at].Elsewhere) return 0;
                int total = 0;
                for (int u = 0; u < units; u++)
                {
                    int price = Stalls[at].Resale - Stalls[at].ResaleStep * u;
                    if (price <= 0) break;
                    total += price;
                }
                return total;
            }

            public int ResaleTill(int at) => Stalls[at].BuyerTill;

            public int PriceToBuy(int at) => Stalls[at].Price + Stalls[at].Step * Stalls[at].Carried;

            public System.Func<int, int> PricesAhead(int at) =>
                taken => Stalls[at].Price + Stalls[at].Step * (Stalls[at].Carried + taken);

            public int Spendable() => Purse;

            public float Room() => Cargo;

            public int HerdRoom() => Herd;

            public void Staged(int at, int price)
            {
                LaidOut.Add(Stalls[at].Good.Id);
                if (!OnTheScreen) return;
                Cargo -= Stalls[at].Good.Weight;
                Stalls[at].Amount--;
                Stalls[at].Carried++;
            }

            internal readonly List<(int at, int units, int gold)> ResoldFor = new List<(int at, int units, int gold)>();

            public void Resold(int at, int units, int gold) => ResoldFor.Add((at, units, gold));

            public float ResaleSafety() => Rules.ResaleSafetyFactor;

            public bool Take(int at, int price, out int cost)
            {
                cost = 0;
                if (RefuseAfter >= 0 && Taken.Count >= RefuseAfter) { Halted = true; return false; }
                if (PayNothingAfter >= 0 && Taken.Count >= PayNothingAfter) return true;
                cost = price;
                Purse -= price;
                Cargo -= Stalls[at].Good.Weight;
                Stalls[at].Amount--;
                Stalls[at].Carried++;
                Taken.Add(Stalls[at].Good.Id);
                return true;
            }
        }

        private static FakeMarket TwoOrdersApart(float cargo) =>
            new FakeMarket { Purse = 1000, Cargo = cargo };

        private static void TheTwoGoodsThatSplitTheOrders(FakeMarket market)
        {
            market.Add(Cargo("velvet", weight: 0.5f), amount: 10, price: 100, resale: 300);
            market.Add(Cargo("hardwood", weight: 5f), amount: 10, price: 30, resale: 150);
        }

        [Fact]
        public void The_buying_order_turns_to_the_denar_when_the_purse_runs_out_first()
        {
            FakeMarket market = TwoOrdersApart(1000f);
            TheTwoGoodsThatSplitTheOrders(market);
            List<Pick> stock = TradePass.WhatToBuy(market, market.Ledger, false, 0f, market.Rules,
                                                   new BlockTally());
            Assert.True(TradePass.OrdersWereWeighed);
            Assert.True(TradePass.OrderedByDenar);
            Assert.Equal(2600L, TradePass.WouldMakeByDenar);
            Assert.Equal(2000L, TradePass.WouldMakeByWeight);
            Assert.Equal("hardwood", stock[0].Good.Id);
            Assert.Equal("velvet", stock[1].Good.Id);
        }

        [Fact]
        public void The_buying_order_stays_on_the_weight_when_the_cargo_room_runs_out_first()
        {
            FakeMarket market = TwoOrdersApart(10f);
            TheTwoGoodsThatSplitTheOrders(market);
            List<Pick> stock = TradePass.WhatToBuy(market, market.Ledger, false, 0f, market.Rules,
                                                   new BlockTally());
            Assert.True(TradePass.OrdersWereWeighed);
            Assert.False(TradePass.OrderedByDenar);
            Assert.Equal(240L, TradePass.WouldMakeByDenar);
            Assert.Equal(2000L, TradePass.WouldMakeByWeight);
            Assert.Equal("velvet", stock[0].Good.Id);
            Assert.Equal("hardwood", stock[1].Good.Id);
        }

        [Fact]
        public void The_buying_order_that_earns_more_a_day_at_the_Conf_of_selling_there_wins_over_more_profit()
        {
            var market = new FakeMarket { Purse = 300, Cargo = 1000f };
            market.Add(Cargo("silver", weight: 0.5f), amount: 3, price: 131, resale: 430);
            market.Add(Cargo("hardwood", weight: 2f), amount: 20, price: 31, resale: 57);
            market.Plans[0] = new PlannedSale
            {
                Qty = 3, QtyUncut = 3, Priced = 3, Cost = 393, Profit = 462,
                Key = TradeMath.Key(462, 0.17f, 1f, true, 0.5f, 3, 1.1f),
                KeyByDenar = TradeMath.KeyByDenar(462, 0.17f, 1f, true, 393, 1.1f),
                KeyByProfit = TradeMath.KeyByProfit(0.17f, 1f, true, 1.1f)
            };
            market.Plans[1] = new PlannedSale
            {
                Qty = 20, QtyUncut = 20, Priced = 20, Cost = 628, Profit = 231,
                Key = TradeMath.Key(231, 0.41f, 1f, true, 2f, 20, 0.6f),
                KeyByDenar = TradeMath.KeyByDenar(231, 0.41f, 1f, true, 628, 0.6f),
                KeyByProfit = TradeMath.KeyByProfit(0.41f, 1f, true, 0.6f)
            };
            List<Pick> stock = TradePass.WhatToBuy(market, market.Ledger, false, 0f, market.Rules,
                                                   new BlockTally());
            Assert.True(TradePass.OrdersWereWeighed);
            Assert.True(TradePass.WouldMakeByWeight > TradePass.WouldMakeByDenar);
            Assert.True(TradePass.WeighsByDenar > TradePass.WeighsByWeight);
            Assert.True(TradePass.OrderedByDenar);
            Assert.Equal("hardwood", stock[0].Good.Id);
            Assert.Equal("silver", stock[1].Good.Id);
        }

        [Fact]
        public void A_good_the_scan_cut_to_your_cargo_counts_at_the_profit_it_was_priced_for()
        {
            var market = new FakeMarket { Purse = 100000, Cargo = 20f };
            market.Add(Cargo("velvet"), amount: 100, price: 100, resale: 120);
            market.Add(Cargo("hardwood"), amount: 20, price: 10, resale: 15);
            market.LedgerAsksFor[0] = 1;
            market.Plans[0] = new PlannedSale { Qty = 20, QtyUncut = 100, Priced = 20, Cost = 2000, Profit = 400, Key = 20f, KeyByDenar = 0.2f, KeyByProfit = 1f };
            market.Plans[1] = new PlannedSale { Qty = 20, QtyUncut = 20, Priced = 20, Cost = 200, Profit = 100, Key = 5f, KeyByDenar = 0.5f, KeyByProfit = 1f };
            List<Pick> stock = TradePass.WhatToBuy(market, market.Ledger, false, 0f, market.Rules, new BlockTally());
            Assert.True(TradePass.OrdersWereWeighed);
            Assert.Equal(400L, TradePass.WouldMakeByWeight);
            Assert.Equal(100L, TradePass.WouldMakeByDenar);
            Assert.Equal(400d, TradePass.WeighsByWeight, 3);
            Assert.Equal(100d, TradePass.WeighsByDenar, 3);
            Assert.False(TradePass.OrderedByDenar);
            Assert.Equal("velvet", stock[0].Good.Id);
        }

        private static Good Cargo(string id, float weight = 1f, int value = 100) =>
            new Good { Id = id, Name = id, IsTradeGood = true, Weight = weight, Value = value };

        private static Good Livestock(string id, float weight = 1f) =>
            new Good
            {
                Id = id, Name = id, HasHorse = true, IsLivestock = true, IsAnimal = true,
                Weight = weight, Value = 100
            };

        private sealed class Run
        {
            internal int Units;
            internal BlockTally Tally;
            internal Books Books;
        }

        private static Run Buy(FakeMarket market, float shareCap = 0f, bool sim = false,
                               Books books = null)
        {
            var run = new Run { Tally = new BlockTally(), Books = books ?? new Books() };
            market.Ledger = run.Books;
            market.Sim = sim;
            market.ShareCap = shareCap;
            var stock = new List<Pick>();
            if (market.Spendable() > 0)
                stock = TradePass.WhatToBuy(market, run.Books, sim, shareCap, market.Rules, run.Tally);
            else run.Tally.Note(Block.BudgetSpent);
            run.Units = TradePass.BuyThem(stock, market, run.Books, sim, shareCap, market.Rules,
                                          run.Tally).Units;
            return run;
        }

        private static FakeMarket Poros(int purse)
        {
            var market = new FakeMarket { Purse = purse };
            market.Add(Cargo("linen"), amount: 9, price: 183, resale: 1040).ResaleStep = 80;
            market.Add(Cargo("velvet"), amount: 3, price: 413, resale: 1188).ResaleStep = 60;
            market.Add(Cargo("wine"), amount: 9, price: 98, resale: 235).ResaleStep = 5;
            market.Add(Cargo("flax"), amount: 32, price: 9, resale: 27);
            return market;
        }

        private static readonly (float conf, float days)[] PorosRoutes =
        {
            (0.20f, 0.9f), (0.37f, 0.7f), (0.20f, 0.8f), (0.30f, 1.0f)
        };

        private static void TheLedgerPlans(FakeMarket market, bool ranked)
        {
            var keys = new List<(float key, int at)>();
            for (int at = 0; at < market.Count; at++)
            {
                Assert.True(market.Planned(at, out PlannedSale plan, out _));
                plan.Key = TradeMath.Key(plan.Profit, PorosRoutes[at].conf, 1f, true, market.Stalls[at].Good.Weight,
                                         plan.QtyUncut, PorosRoutes[at].days);
                market.Plans[at] = plan;
                keys.Add((plan.Key, at));
            }
            market.Asked.Clear();
            if (!ranked) return;
            keys.Sort((x, y) => y.key.CompareTo(x.key));
            for (int i = 0; i < keys.Count; i++) market.LedgerAsksFor[keys[i].at] = i + 1;
        }

        [Fact]
        public void At_Poros_velvet_and_linen_outrank_wine_on_profit_for_each_unit_of_weight()
        {
            FakeMarket market = Poros(100000);
            TheLedgerPlans(market, ranked: true);
            Assert.Equal(1, market.LedgerAsksFor[1]);
            Assert.Equal(2, market.LedgerAsksFor[0]);
            Assert.Equal(3, market.LedgerAsksFor[2]);
        }

        [Fact]
        public void At_Poros_with_966_to_spend_the_denar_order_earns_more_so_linen_goes_before_velvet()
        {
            FakeMarket market = Poros(966);
            TheLedgerPlans(market, ranked: true);
            Run run = Buy(market);
            Assert.True(TradePass.OrderedByDenar);
            Assert.Equal(3575L, TradePass.WouldMakeByDenar);
            Assert.Equal(1679L, TradePass.WouldMakeByWeight);
            Assert.Equal("linen", market.Taken[0]);
            Assert.DoesNotContain("velvet", market.Taken);
            Assert.True(run.Tally.Saw(Block.BudgetSpent));
        }

        [Fact]
        public void At_Poros_with_the_ledgers_expected_profit_as_the_limit_linen_is_bought_before_wine()
        {
            int limit = TradeMath.SpendLimit(1000, 2610 + 34, true, 2111);
            int left = TradeMath.Budget(2610, 300, limit, 34);
            Assert.Equal(2111, limit);
            Assert.Equal(2077, left);

            FakeMarket market = Poros(left);
            TheLedgerPlans(market, ranked: true);
            Buy(market);
            int lastLinen = market.Taken.LastIndexOf("linen");
            int firstWine = market.Taken.IndexOf("wine");
            Assert.Equal(5526L, TradePass.WouldMakeByDenar);
            Assert.Equal(4410L, TradePass.WouldMakeByWeight);
            Assert.Equal(new[] { "linen", "linen", "linen" }, market.Taken.GetRange(0, 3).ToArray());
            Assert.DoesNotContain("velvet", market.Taken);
            Assert.True(firstWine > lastLinen);
        }

        [Fact]
        public void At_Poros_the_pass_buys_on_the_plan_the_ledger_gave_it_and_never_asks_another_buyer()
        {
            FakeMarket market = Poros(2077);
            TheLedgerPlans(market, ranked: true);
            Run run = Buy(market);
            Assert.Equal(0, market.ResaleAsked);
            Assert.Contains("linen", market.Taken);
            Assert.Contains("wine", market.Taken);
            Assert.False(run.Tally.Saw(Block.NoResaleMarket));
        }

        [Fact]
        public void A_good_the_ledger_offers_here_is_never_bought_after_one_it_does_not()
        {
            FakeMarket market = Poros(100000);
            TheLedgerPlans(market, ranked: false);
            market.LedgerAsksFor[3] = 1;
            Buy(market);
            Assert.Equal("flax", market.Taken[0]);
            int lastFlax = market.Taken.LastIndexOf("flax");
            Assert.Equal(market.Taken.FindAll(id => id == "flax").Count - 1, lastFlax);
        }

        [Fact]
        public void Nothing_is_bought_past_the_quantity_the_plan_shows()
        {
            FakeMarket market = Poros(100000);
            TheLedgerPlans(market, ranked: true);
            PlannedSale linen = market.Plans[0];
            linen.QtyUncut = 2;
            market.Plans[0] = linen;
            Buy(market);
            Assert.Equal(2, market.Taken.FindAll(id => id == "linen").Count);
        }

        [Fact]
        public void What_a_purchase_is_meant_to_fetch_is_the_buyers_prices_walked_over_the_units_bought()
        {
            var market = new FakeMarket();
            Stall iron = market.Add(Cargo("iron"), amount: 3, price: 100, resale: 300);
            iron.ResaleStep = 20;
            iron.Carried = 2;
            Run run = Buy(market);
            Assert.Equal(3, run.Units);
            Assert.Single(market.ResoldFor);
            Assert.Equal((0, 3, 260 + 240 + 220), market.ResoldFor[0]);
            Assert.Equal(240, TradeMath.PerUnit(market.ResoldFor[0].gold, market.ResoldFor[0].units));
        }

        [Fact]
        public void A_good_nothing_was_bought_of_writes_no_resale()
        {
            var market = new FakeMarket();
            market.Add(Cargo("iron"), amount: 3, price: 100, resale: 100);
            Run run = Buy(market);
            Assert.Equal(0, run.Units);
            Assert.Empty(market.ResoldFor);
            Assert.Equal(0, TradeMath.PerUnit(500, 0));
            Assert.Equal(167, TradeMath.PerUnit(500, 3));
        }

        [Fact]
        public void A_good_the_buying_pass_took_is_written_into_the_books_for_the_other_half()
        {
            var market = new FakeMarket();
            market.Add(Cargo("iron"), amount: 2);
            Run run = Buy(market);
            Assert.Equal(2, run.Units);
            Assert.True(run.Books.Bought(false, "iron"));
            Assert.Equal((2, 200), run.Books.Purchases(false, "iron"));
        }

        [Fact]
        public void A_category_set_to_buy_only_is_bought_when_it_pays_and_kept()
        {
            var market = new FakeMarket();
            market.Rules.CraftingPolicy = Options.PolicyBuyOnly;
            var ore = new Good { Id = "ore", Name = "ore", IsTradeGood = true, IsSmithingMaterial = true,
                                 Weight = 1f, Value = 100 };
            market.Add(ore, amount: 3);
            Run run = Buy(market);
            Assert.Equal(3, run.Units);
            Assert.False(TradeRules.ResaleAllowed(ore, market.Rules));
        }

        [Fact]
        public void A_good_on_the_always_buy_list_is_bought_past_a_category_left_alone()
        {
            var market = new FakeMarket();
            market.Rules.LivestockPolicy = Options.PolicyIgnore;
            market.Add(Livestock("cow"), amount: 2);
            Assert.Equal(0, Buy(market).Units);

            market.Rules.AlwaysBuyItems = "cow";
            Assert.Equal(2, Buy(market).Units);
        }

        [Fact]
        public void A_category_left_alone_or_sold_only_is_still_never_bought()
        {
            foreach (int policy in new[] { Options.PolicyIgnore, Options.PolicySellOnly })
            {
                var market = new FakeMarket();
                market.Rules.LivestockPolicy = policy;
                market.Add(Livestock("cow"), amount: 2);
                Run run = Buy(market);
                Assert.Equal(0, run.Units);
                Assert.Equal(Block.CategoryPolicy, run.Tally.Dominant());
            }
        }

        [Fact]
        public void A_good_worth_reselling_is_bought_off_the_shelf()
        {
            var market = new FakeMarket();
            market.Add(Cargo("iron"), amount: 3);
            Run run = Buy(market);
            Assert.Equal(3, run.Units);
            Assert.Equal(new[] { "iron", "iron", "iron" }, market.Taken);
        }

        [Fact]
        public void The_plan_for_a_buy_walks_the_far_market_from_the_units_you_already_carry()
        {
            var market = new FakeMarket();
            Stall stall = market.Add(Cargo("iron"), amount: 10, price: 100, resale: 300);
            stall.ResaleStep = 10;
            stall.Carried = 4;
            Run run = Buy(market);
            Assert.Equal(10, market.Weighed);
            Assert.Equal(10, run.Units);
            Assert.Equal((0, 10, 260 + 250 + 240 + 230 + 220 + 210 + 200 + 190 + 180 + 170), market.ResoldFor[0]);
        }

        [Fact]
        public void A_good_is_weighed_on_no_more_than_its_buy_cap_in_denars_lets_you_take()
        {
            var market = new FakeMarket();
            market.Rules.BuyValueCapPerItem = 300;
            Stall stall = market.Add(Cargo("iron"), amount: 10, price: 100, resale: 200);
            stall.Carried = 4;
            Buy(market);
            Assert.Equal((0, 3), market.Asked[0]);
        }

        [Fact]
        public void Livestock_is_weighed_on_no_more_head_than_your_herd_has_room_for()
        {
            var market = new FakeMarket { Herd = 3 };
            market.Add(Livestock("sheep", weight: 0f), amount: 20, price: 100, resale: 200);
            Run run = Buy(market);
            Assert.Equal((0, 3), market.Asked[0]);
            Assert.Equal(3, run.Units);
        }

        [Fact]
        public void A_good_its_buyer_can_pay_for_only_in_part_is_planned_on_what_the_buyer_can_pay()
        {
            var market = new FakeMarket { Purse = 1300 };
            market.Add(Cargo("iron"), amount: 10, price: 100, resale: 200);
            market.Add(Cargo("silver"), amount: 10, price: 100, resale: 400).BuyerTill = 800;
            Run run = Buy(market);
            Assert.Equal(new[] { (0, 10), (1, 2) }, market.Asked.ToArray());
            Assert.Equal(new[] { "silver", "silver" }, market.Taken.GetRange(0, 2).ToArray());
            Assert.Equal(12, run.Units);
        }

        [Fact]
        public void A_good_that_can_still_take_all_it_was_weighed_on_is_not_weighed_again()
        {
            var market = new FakeMarket { Purse = 5000 };
            market.Add(Cargo("iron"), amount: 10, price: 100, resale: 200);
            market.Add(Cargo("silver"), amount: 10, price: 100, resale: 400).BuyerTill = 800;
            Buy(market);
            Assert.Equal(2, market.Asked.Count);
        }

        [Fact]
        public void With_the_whole_load_switch_off_a_good_is_never_weighed_again()
        {
            var market = new FakeMarket { Purse = 1300 };
            market.Rules.PickTheBuyerOnTheWholeStack = false;
            market.Add(Cargo("iron"), amount: 10, price: 100, resale: 200);
            market.Add(Cargo("silver"), amount: 10, price: 100, resale: 400).BuyerTill = 800;
            Buy(market);
            Assert.Equal(2, market.Asked.Count);
        }

        [Fact]
        public void A_good_with_nowhere_to_resell_it_is_left_on_the_shelf()
        {
            var market = new FakeMarket();
            market.Add(Cargo("iron")).Elsewhere = false;
            Run run = Buy(market);
            Assert.Equal(0, run.Units);
            Assert.True(run.Tally.Saw(Block.NoResaleMarket));
        }

        [Fact]
        public void A_price_that_misses_your_margin_is_left_on_the_shelf()
        {
            var market = new FakeMarket();
            market.Add(Cargo("iron"), price: 100, resale: 130);
            Run run = Buy(market);
            Assert.Equal(0, run.Units);
            Assert.True(run.Tally.Saw(Block.BelowMargin));
        }

        [Fact]
        public void A_stack_is_bought_only_while_the_far_market_still_pays_for_one_more()
        {
            var market = new FakeMarket();
            market.Add(Cargo("iron"), amount: 10, price: 100, resale: 200).ResaleStep = 20;
            Run run = Buy(market);
            Assert.Equal(4, run.Units);
            Assert.True(run.Tally.Saw(Block.BelowMargin));
        }

        [Fact]
        public void A_far_market_that_cannot_pay_for_the_whole_stack_stops_the_buying()
        {
            var market = new FakeMarket();
            market.Add(Cargo("iron"), amount: 10, price: 100, resale: 200).BuyerTill = 500;
            Run run = Buy(market);
            Assert.Equal(2, run.Units);
            Assert.True(run.Tally.Saw(Block.BuyerTillEmpty));
        }

        [Fact]
        public void What_you_already_carry_is_counted_against_the_far_market_before_you_buy_more()
        {
            var market = new FakeMarket();
            Stall stall = market.Add(Cargo("iron"), amount: 10, price: 100, resale: 200);
            stall.ResaleStep = 20;
            stall.Carried = 3;
            Run run = Buy(market);
            Assert.Equal(1, run.Units);
            Assert.True(run.Tally.Saw(Block.BelowMargin));
        }

        [Fact]
        public void The_widest_margin_is_bought_first()
        {
            var market = new FakeMarket();
            market.Add(Cargo("iron"), price: 100, resale: 150);
            market.Add(Cargo("silver"), price: 100, resale: 400);
            market.Add(Cargo("wool"), price: 100, resale: 200);
            Buy(market);
            Assert.Equal(new[] { "silver", "wool", "iron" }, market.Taken);
        }

        [Fact]
        public void A_pick_goes_by_its_profit_for_each_unit_of_weight_however_many_of_it_you_could_take()
        {
            var few = new FakeMarket();
            few.Add(Cargo("wool"), amount: 3, price: 50, resale: 100);
            few.Add(Cargo("silver"), amount: 2, price: 500, resale: 700);
            Buy(few);
            Assert.Equal(new[] { "silver", "silver", "wool", "wool", "wool" }, few.Taken);

            var many = new FakeMarket();
            many.Add(Cargo("wool"), amount: 10, price: 50, resale: 100);
            many.Add(Cargo("silver"), amount: 2, price: 500, resale: 700);
            Buy(many);
            Assert.Equal("silver", many.Taken[0]);
            Assert.Equal(12, many.Taken.Count);
        }

        [Fact]
        public void When_the_hold_runs_short_the_good_that_makes_the_most_for_its_room_goes_first()
        {
            var market = new FakeMarket { Cargo = 20f };
            market.Add(Cargo("clay", weight: 2f), amount: 10, price: 20, resale: 40);
            market.Add(Cargo("jewelry", weight: 0.5f), amount: 2, price: 100, resale: 160);
            Buy(market);
            Assert.Equal("jewelry", market.Taken[0]);
            Assert.Equal("jewelry", market.Taken[1]);
            Assert.Equal(11, market.Taken.Count);
        }

        [Fact]
        public void When_the_purse_runs_short_the_order_that_earns_more_is_the_one_bought()
        {
            var market = new FakeMarket { Purse = 300 };
            market.Add(Cargo("velvet"), amount: 3, price: 100, resale: 170);
            market.Add(Cargo("wool"), amount: 15, price: 10, resale: 20);
            Run run = Buy(market);
            Assert.True(TradePass.OrderedByDenar);
            Assert.Equal(220L, TradePass.WouldMakeByDenar);
            Assert.Equal(210L, TradePass.WouldMakeByWeight);
            Assert.Equal("wool", market.Taken[0]);
            Assert.True(run.Tally.Saw(Block.BudgetSpent));
        }

        [Fact]
        public void When_everything_fits_the_pick_with_the_most_profit_for_each_unit_of_weight_still_goes_first()
        {
            var market = new FakeMarket();
            market.Add(Cargo("clay", weight: 2f), amount: 10, price: 20, resale: 40);
            market.Add(Cargo("jewelry", weight: 0.5f), amount: 2, price: 100, resale: 160);
            Buy(market);
            Assert.Equal("jewelry", market.Taken[0]);
            Assert.Equal(12, market.Taken.Count);
        }

        [Fact]
        public void The_plan_is_asked_once_for_every_good_that_survives_the_shelf()
        {
            var market = new FakeMarket();
            market.Add(Cargo("iron"));
            market.Add(Cargo("wool"));
            market.Add(Cargo("stone")).Amount = 0;
            Buy(market);
            Assert.Equal(new[] { (0, 1), (1, 1) }, market.Asked.ToArray());
        }

        [Fact]
        public void A_good_is_described_once_however_many_units_are_bought()
        {
            var market = new FakeMarket();
            market.Add(Cargo("iron"), amount: 8);
            Run run = Buy(market);
            Assert.Equal(8, run.Units);
            Assert.Equal(1, market.Described);
        }

        [Fact]
        public void An_empty_purse_never_reaches_the_shelf()
        {
            var market = new FakeMarket { Purse = 0 };
            market.Add(Cargo("iron"));
            Run run = Buy(market);
            Assert.Equal(0, run.Units);
            Assert.Equal(0, market.Described);
            Assert.Equal(Block.BudgetSpent, run.Tally.Dominant());
        }

        [Fact]
        public void The_purse_stops_the_pass_when_it_runs_down()
        {
            var market = new FakeMarket { Purse = 250 };
            market.Add(Cargo("iron"), amount: 10, price: 100);
            Run run = Buy(market);
            Assert.Equal(2, run.Units);
            Assert.True(run.Tally.Saw(Block.BudgetSpent));
        }

        [Fact]
        public void A_full_cargo_stops_the_pass()
        {
            var market = new FakeMarket { Cargo = 3.5f };
            market.Add(Cargo("iron", weight: 1f), amount: 10);
            Run run = Buy(market);
            Assert.Equal(3, run.Units);
            Assert.True(run.Tally.Saw(Block.CarryWeight));
        }

        private static Traded BuyAll(FakeMarket market)
        {
            var books = new Books();
            var tally = new BlockTally();
            market.Ledger = books;
            List<Pick> stock = TradePass.WhatToBuy(market, books, false, 0f, market.Rules, tally);
            return TradePass.BuyThem(stock, market, books, false, 0f, market.Rules, tally);
        }

        [Fact]
        public void A_full_cargo_counts_the_weight_and_gold_of_what_it_left_on_the_shelf()
        {
            var market = new FakeMarket { Cargo = 3.5f };
            market.Add(Cargo("iron", weight: 2f), amount: 10);
            Traded moved = BuyAll(market);
            Assert.Equal(1, moved.Units);
            Assert.Equal(18f, moved.Unfitted, 3);
            Assert.Equal(900, moved.UnfittedCost);
        }

        [Fact]
        public void What_a_full_cargo_left_behind_stops_where_the_far_market_stops_paying()
        {
            var market = new FakeMarket { Cargo = 1.5f };
            market.Add(Cargo("iron", weight: 1f), amount: 10).ResaleStep = 20;
            Traded moved = BuyAll(market);
            Assert.Equal(1, moved.Units);
            Assert.Equal(3f, moved.Unfitted, 3);
            Assert.Equal(300, moved.UnfittedCost);
        }

        [Fact]
        public void What_a_full_cargo_left_behind_stops_where_the_purse_runs_out()
        {
            var market = new FakeMarket { Cargo = 1.5f, Purse = 350 };
            market.Add(Cargo("iron", weight: 1f), amount: 10);
            Traded moved = BuyAll(market);
            Assert.Equal(1, moved.Units);
            Assert.Equal(2f, moved.Unfitted, 3);
            Assert.Equal(200, moved.UnfittedCost);
        }

        [Fact]
        public void What_a_full_cargo_left_behind_is_counted_at_the_price_each_unit_would_climb_to()
        {
            var market = new FakeMarket { Cargo = 1.5f };
            market.Add(Cargo("iron", weight: 1f), amount: 10).Step = 10;
            Traded moved = BuyAll(market);
            Assert.Equal(1, moved.Units);
            Assert.Equal(4f, moved.Unfitted, 3);
            Assert.Equal(500, moved.UnfittedCost);
        }

        [Fact]
        public void Each_unit_a_full_cargo_left_behind_is_written_down_with_its_weight_price_and_what_it_would_earn()
        {
            var market = new FakeMarket { Cargo = 1.5f };
            Stall iron = market.Add(Cargo("iron", weight: 1f), amount: 10);
            iron.Step = 10;
            iron.ResaleStep = 5;
            Traded moved = BuyAll(market);
            Assert.Equal(1, moved.Units);
            Assert.NotNull(moved.LeftBehind);
            Assert.Equal((int)moved.Unfitted, moved.LeftBehind.Count);
            int cost = 0;
            for (int i = 0; i < moved.LeftBehind.Count; i++)
            {
                var (weight, price, earns) = moved.LeftBehind[i];
                int resale = 200 - 5 * (i + 1);
                Assert.Equal(1f, weight, 3);
                Assert.Equal(110 + 10 * i, price);
                Assert.Equal(TradeMath.UnitEarns(TradeMath.Realizable(resale, market.Rules.ResaleSafetyFactor), price), earns);
                if (i > 0) Assert.True(earns < moved.LeftBehind[i - 1].earns);
                cost += price;
            }
            Assert.Equal(moved.UnfittedCost, cost);
        }

        [Fact]
        public void Goods_left_behind_are_written_down_in_the_order_the_buying_pass_took_them()
        {
            var market = new FakeMarket { Cargo = 0.5f };
            market.Add(Cargo("velvet", weight: 1f), amount: 2, price: 100, resale: 400);
            market.Add(Cargo("clay", weight: 1f), amount: 2, price: 10, resale: 30);
            Traded moved = BuyAll(market);
            Assert.Equal(0, moved.Units);
            Assert.Equal(4, moved.LeftBehind.Count);
            Assert.Equal(100, moved.LeftBehind[0].price);
            Assert.Equal(100, moved.LeftBehind[1].price);
            Assert.Equal(10, moved.LeftBehind[2].price);
            Assert.Equal(10, moved.LeftBehind[3].price);
            Assert.True(moved.LeftBehind[0].earns > moved.LeftBehind[2].earns);
        }

        [Fact]
        public void A_pass_the_cargo_never_stopped_leaves_nothing_behind_for_want_of_room()
        {
            var market = new FakeMarket { Purse = 250 };
            market.Add(Cargo("iron", weight: 1f), amount: 10);
            Traded moved = BuyAll(market);
            Assert.Equal(2, moved.Units);
            Assert.Equal(0f, moved.Unfitted, 3);
            Assert.Equal(0, moved.UnfittedCost);
        }

        [Fact]
        public void A_full_herd_leaves_livestock_where_it_stands()
        {
            var market = new FakeMarket { Herd = 0 };
            market.Add(Livestock("cow"), amount: 4);
            Run run = Buy(market);
            Assert.Equal(0, run.Units);
            Assert.True(run.Tally.Saw(Block.HerdFull));
        }

        [Fact]
        public void The_herd_takes_only_as_many_head_as_it_has_room_for()
        {
            var market = new FakeMarket { Herd = 2 };
            market.Add(Livestock("cow"), amount: 9);
            Run run = Buy(market);
            Assert.Equal(2, run.Units);
            Assert.True(run.Tally.Saw(Block.HerdFull));
        }

        [Fact]
        public void The_buy_cap_per_item_stops_at_the_count_you_set()
        {
            var market = new FakeMarket();
            market.Rules.BuyCapPerItem = 3;
            market.Add(Cargo("iron"), amount: 20);
            Run run = Buy(market);
            Assert.Equal(3, run.Units);
            Assert.True(run.Tally.Saw(Block.ItemCountCap));
        }

        [Fact]
        public void The_buy_cap_per_item_in_denars_stops_at_the_gold_you_set()
        {
            var market = new FakeMarket();
            market.Rules.BuyValueCapPerItem = 250;
            market.Add(Cargo("iron"), amount: 20, price: 100);
            Run run = Buy(market);
            Assert.Equal(2, run.Units);
            Assert.True(run.Tally.Saw(Block.ItemValueCap));
        }

        [Fact]
        public void A_village_keeps_the_last_of_each_good()
        {
            var market = new FakeMarket { InAVillage = true };
            market.Add(Cargo("grape"), amount: 3);
            Run run = Buy(market);
            Assert.Equal(2, run.Units);
            Assert.True(run.Tally.Saw(Block.VillageLastUnit));
        }

        [Fact]
        public void A_town_buys_the_last_of_a_good()
        {
            var market = new FakeMarket();
            market.Add(Cargo("grape"), amount: 3);
            Assert.Equal(3, Buy(market).Units);
        }

        [Fact]
        public void Carrying_as_many_as_you_allow_keeps_a_good_off_the_shelf()
        {
            var market = new FakeMarket();
            market.Rules.MaxHeldPerItem = 5;
            market.Add(Cargo("iron"), amount: 9).Carried = 5;
            Run run = Buy(market);
            Assert.Equal(0, run.Units);
            Assert.True(run.Tally.Saw(Block.HeldEnough));
        }

        [Fact]
        public void A_share_of_the_cargo_keeps_a_heavy_good_off_the_shelf()
        {
            var market = new FakeMarket();
            market.Add(Cargo("marble", weight: 10f), amount: 9).Carried = 4;
            Run run = Buy(market, shareCap: 40f);
            Assert.Equal(0, run.Units);
            Assert.True(run.Tally.Saw(Block.HeldEnough));
        }

        [Fact]
        public void A_good_you_already_sold_here_is_not_bought_back()
        {
            var market = new FakeMarket();
            market.Add(Cargo("iron"), amount: 4);
            var books = new Books();
            books.NoteSold("iron");
            Run run = Buy(market, books: books);
            Assert.Equal(0, run.Units);
            Assert.True(run.Tally.Saw(Block.TradedHereAlready));
        }

        [Fact]
        public void The_never_buy_list_keeps_a_good_off_the_shelf()
        {
            var market = new FakeMarket();
            market.Rules.NeverBuyItems = "iron";
            market.Add(Cargo("iron"), amount: 4);
            Run run = Buy(market);
            Assert.Equal(0, run.Units);
            Assert.True(run.Tally.Saw(Block.NeverList));
        }

        [Fact]
        public void A_price_that_climbs_as_you_buy_stops_the_pass_where_it_stops_paying()
        {
            var market = new FakeMarket();
            market.Add(Cargo("iron"), amount: 20, price: 100, resale: 200).Step = 20;
            Run run = Buy(market);
            Assert.Equal(3, run.Units);
            Assert.True(run.Tally.Saw(Block.BelowMargin));
        }

        [Fact]
        public void A_trade_that_goes_the_wrong_way_stops_the_whole_pass()
        {
            var market = new FakeMarket { RefuseAfter = 1 };
            market.Add(Cargo("iron"), amount: 5);
            market.Add(Cargo("wool"), amount: 5, resale: 400);
            Run run = Buy(market);
            Assert.Equal(1, run.Units);
            Assert.Single(market.Taken);
        }

        [Fact]
        public void A_trade_that_pays_nothing_leaves_the_rest_of_that_good_alone()
        {
            var market = new FakeMarket { PayNothingAfter = 2 };
            market.Add(Cargo("iron"), amount: 6);
            market.Add(Cargo("wool"), amount: 2, resale: 400);
            Run run = Buy(market);
            Assert.Equal(new[] { "wool", "wool" }, market.Taken.GetRange(0, 2));
            Assert.Equal(2, run.Units);
        }

        [Fact]
        public void A_dry_run_lays_the_deal_out_and_moves_nothing()
        {
            var market = new FakeMarket();
            market.Add(Cargo("iron"), amount: 3);
            Run run = Buy(market, sim: true);
            Assert.Equal(3, run.Units);
            Assert.Empty(market.Taken);
            Assert.Equal(new[] { "iron", "iron", "iron" }, market.LaidOut);
            Assert.Equal(100000, market.Purse);
        }

        [Fact]
        public void A_dry_run_books_what_it_would_have_spent_and_carried()
        {
            var market = new FakeMarket();
            market.Add(Cargo("iron", weight: 2f), amount: 3, price: 100);
            Run run = Buy(market, sim: true);
            Assert.Equal(3, run.Units);
            Assert.Equal((3, 300), run.Books.Purchases(true, "iron"));
            Assert.Equal(3, run.Books.Held(true, "iron"));
            Assert.Equal(6f, run.Books.Weight(true));
        }

        [Fact]
        public void A_dry_run_fills_the_cargo_as_it_goes()
        {
            var market = new FakeMarket { Cargo = 3.5f };
            market.Add(Cargo("iron", weight: 1f), amount: 10);
            Run run = Buy(market, sim: true);
            Assert.Equal(3, run.Units);
            Assert.True(run.Tally.Saw(Block.CarryWeight));
        }

        [Fact]
        public void A_dry_run_counts_the_head_it_would_have_driven()
        {
            var market = new FakeMarket { Herd = 2 };
            market.Add(Livestock("cow"), amount: 9);
            Run run = Buy(market, sim: true);
            Assert.Equal(2, run.Units);
            Assert.Equal(2, run.Books.HerdTaken(true));
        }

        [Fact]
        public void A_second_dry_run_over_the_same_books_takes_the_first_one_into_account()
        {
            var market = new FakeMarket();
            market.Rules.BuyCapPerItem = 3;
            market.Add(Cargo("iron"), amount: 20);
            var books = new Books();
            Assert.Equal(3, Buy(market, sim: true, books: books).Units);
            Assert.Equal(0, Buy(market, sim: true, books: books).Units);
        }

        [Fact]
        public void A_deal_laid_out_on_the_trade_screen_fills_all_the_room_the_screen_has()
        {
            var market = new FakeMarket { Cargo = 10.5f, OnTheScreen = true };
            market.Add(Cargo("iron", weight: 1f), amount: 20);
            Run run = Buy(market, sim: true, books: new Books { LaidOut = true });
            Assert.Equal(10, run.Units);
            Assert.True(run.Tally.Saw(Block.CarryWeight));
            Assert.Equal(100000, market.Purse);
        }

        [Fact]
        public void A_deal_laid_out_on_the_trade_screen_counts_what_it_laid_out_once()
        {
            var market = new FakeMarket { OnTheScreen = true };
            market.Rules.MaxHeldPerItem = 4;
            market.Rules.BuyCapPerItem = 2;
            market.Add(Cargo("iron"), amount: 20);
            var books = new Books { LaidOut = true };
            Assert.Equal(2, Buy(market, sim: true, books: books).Units);
            market.Rules.BuyCapPerItem = 0;
            Assert.Equal(2, Buy(market, sim: true, books: books).Units);
            Assert.Equal(4, market.Stalls[0].Carried);
        }

        [Fact]
        public void Buying_weighs_a_price_elsewhere_at_the_resale_safety_the_market_hands_it()
        {
            var careful = new FakeMarket();
            careful.Rules.ResaleSafetyFactor = 0.85f;
            careful.Add(Cargo("wool"), amount: 1, price: 100, resale: 120);
            Assert.Equal(0, Buy(careful).Units);

            var trusting = new FakeMarket();
            trusting.Rules.ResaleSafetyFactor = 1f;
            trusting.Add(Cargo("wool"), amount: 1, price: 100, resale: 120);
            Assert.Equal(1, Buy(trusting).Units);
        }

        [Fact]
        public void A_good_whose_buyer_takes_only_a_few_is_weighed_on_those_few_when_the_hold_runs_short()
        {
            var market = new FakeMarket { Cargo = 6f };
            market.Rules.ResaleSafetyFactor = 1f;
            Stall silk = market.Add(Cargo("silk"), amount: 50, price: 100, resale: 131);
            silk.BuyerTill = 655;
            market.Add(Cargo("wool"), amount: 5, price: 100, resale: 127);

            Buy(market);

            Assert.Equal(new[] { "silk", "silk", "silk", "silk", "silk", "wool" }, market.Taken.ToArray());
        }
    }
}
