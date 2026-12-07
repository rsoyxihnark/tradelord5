using System;
using System.Collections.Generic;
using TradeLord;
using Xunit;

namespace TradeLord.Tests
{
    public class TradeMathTests
    {
        private const int AveragePaid = 0, LastPaid = 1, CheapestKnown = 2;

        private static long _numbered = TradeMath.FirstUnitNumber;

        private static void Buy(PurchaseRecord rec, int count, int totalPaid) =>
            BuyEach(rec, TradeMath.SpreadOver(count, totalPaid));

        private static void BuyEach(PurchaseRecord rec, params int[] paid)
        {
            TradeMath.AddPurchase(rec, paid, _numbered, 100f);
            _numbered += paid.Length;
        }

        private static PurchaseRecord Bought(int count, int totalPaid)
        {
            var rec = new PurchaseRecord { ItemId = "grain" };
            Buy(rec, count, totalPaid);
            return rec;
        }

        [Fact]
        public void The_purse_holds_back_the_flat_reserve_and_the_wages_together()
        {
            Assert.Equal(300, TradeMath.Reserve(300, 0, 250));
            Assert.Equal(300, TradeMath.Reserve(300, 3, 0));
            Assert.Equal(1050, TradeMath.Reserve(300, 3, 250));
        }

        [Fact]
        public void The_wage_cover_grows_with_the_army_while_the_flat_reserve_stays_put()
        {
            Assert.Equal(360, TradeMath.Reserve(300, 3, 20));
            Assert.Equal(3300, TradeMath.Reserve(300, 3, 1000));
        }

        [Fact]
        public void A_figure_that_makes_no_sense_is_dropped_and_the_rest_of_the_hold_stands()
        {
            Assert.Equal(750, TradeMath.Reserve(-500, 3, 250));
            Assert.Equal(300, TradeMath.Reserve(300, -3, 250));
            Assert.Equal(300, TradeMath.Reserve(300, 3, -250));
            Assert.Equal(0, TradeMath.Reserve(-500, 0, 250));
        }

        [Fact]
        public void A_wage_bill_too_large_to_count_still_leaves_a_usable_reserve()
        {
            Assert.Equal(int.MaxValue, TradeMath.Reserve(300, 30, int.MaxValue));
            Assert.True(TradeMath.Reserve(300, 30, int.MaxValue) > 0);
        }

        [Fact]
        public void What_is_left_to_spend_is_the_purse_less_everything_held_back()
        {
            int held = TradeMath.Reserve(300, 3, 100);
            Assert.Equal(400, TradeMath.Budget(1000, held, 0, 0));
            Assert.Equal(0, TradeMath.Budget(600, held, 0, 0));
        }

        [Fact]
        public void The_spending_cap_counts_what_this_visit_has_already_spent()
        {
            Assert.Equal(1000, TradeMath.Budget(9700, 300, 1000, 0));
            Assert.Equal(400, TradeMath.Budget(9100, 300, 1000, 600));
            Assert.Equal(0, TradeMath.Budget(8700, 300, 1000, 1000));
        }

        [Fact]
        public void Units_you_never_bought_are_still_offered_when_the_bought_ones_miss_the_margin()
        {
            int remaining = 10, paidLeft = 4;
            Assert.True(TradeMath.SkipTheUnitsYouPaidFor(false, ref remaining, ref paidLeft));
            Assert.Equal(6, remaining);
            Assert.Equal(0, paidLeft);
        }

        [Fact]
        public void A_lot_you_paid_for_outright_stops_at_the_margin_and_moves_nothing()
        {
            int remaining = 4, paidLeft = 10;
            Assert.False(TradeMath.SkipTheUnitsYouPaidFor(false, ref remaining, ref paidLeft));
            Assert.Equal(4, remaining);
            Assert.Equal(10, paidLeft);

            remaining = 10; paidLeft = 0;
            Assert.False(TradeMath.SkipTheUnitsYouPaidFor(false, ref remaining, ref paidLeft));
            Assert.Equal(10, remaining);

            remaining = 10; paidLeft = 4;
            Assert.False(TradeMath.SkipTheUnitsYouPaidFor(true, ref remaining, ref paidLeft));
            Assert.Equal(10, remaining);
            Assert.Equal(4, paidLeft);
        }

        [Fact]
        public void Selling_what_you_bought_takes_only_the_units_you_bought()
        {
            int remaining = 10;
            Assert.True(TradeMath.KeepToTheBoughtUnits(ref remaining, 4));
            Assert.Equal(4, remaining);
            remaining = 3;
            Assert.True(TradeMath.KeepToTheBoughtUnits(ref remaining, 4));
            Assert.Equal(3, remaining);
            remaining = 10;
            Assert.False(TradeMath.KeepToTheBoughtUnits(ref remaining, 0));
            Assert.Equal(10, remaining);
            remaining = 0;
            Assert.False(TradeMath.KeepToTheBoughtUnits(ref remaining, 4));
        }

        [Fact]
        public void What_a_lot_cost_per_unit_is_what_you_paid_for_it()
        {
            Assert.Equal(12, TradeMath.UnitBasis(Bought(10, 120), AveragePaid));
            Assert.Equal(12, TradeMath.UnitBasis(Bought(10, 120), LastPaid));
        }

        [Fact]
        public void Buying_again_at_a_new_price_averages_the_lot_and_remembers_the_last()
        {
            var rec = Bought(10, 100);
            Buy(rec, 10, 300);
            Assert.Equal(20, TradeMath.UnitBasis(rec, AveragePaid));
            Assert.Equal(30, TradeMath.UnitBasis(rec, LastPaid));
        }

        [Fact]
        public void Selling_part_of_a_lot_leaves_the_rest_costing_what_it_did()
        {
            var rec = Bought(10, 120);
            TradeMath.DrainSale(rec, 4);
            Assert.Equal(6, rec.Count);
            Assert.Equal(12, TradeMath.UnitBasis(rec, AveragePaid));
        }

        [Fact]
        public void Selling_a_lot_down_one_at_a_time_leaves_the_rest_costing_what_those_units_cost()
        {
            foreach (var lot in new[]
                     {
                         (count: 9, each: 50), (count: 13, each: 200), (count: 7, each: 100),
                         (count: 3, each: 10), (count: 6, each: 25)
                     })
            {
                var rec = new PurchaseRecord { ItemId = "grain" };
                BuyEach(rec, TradeMath.AtOnePrice(lot.count, lot.each));
                while (rec.Count > 1)
                {
                    TradeMath.DrainSale(rec, 1);
                    Assert.Equal(lot.each, TradeMath.UnitBasis(rec, AveragePaid));
                }
            }
            var rising = new PurchaseRecord { ItemId = "wine" };
            BuyEach(rising, 33, 34, 35, 38);
            TradeMath.DrainSale(rising, 1);
            Assert.Equal(34 + 35 + 38, rising.TotalPaid);
            Assert.Equal(36, TradeMath.UnitBasis(rising, AveragePaid));
        }

        [Fact]
        public void Selling_a_lot_in_chunks_leaves_the_rest_costing_the_same_as_selling_it_singly()
        {
            var singly = Bought(13, 200);
            for (int i = 0; i < 6; i++) TradeMath.DrainSale(singly, 1);
            var chunked = Bought(13, 200);
            TradeMath.DrainSale(chunked, 6);
            Assert.Equal(singly.Count, chunked.Count);
            Assert.Equal(TradeMath.UnitBasis(singly, AveragePaid),
                         TradeMath.UnitBasis(chunked, AveragePaid));
        }

        [Fact]
        public void Selling_the_whole_lot_clears_what_it_cost()
        {
            var rec = Bought(10, 120);
            TradeMath.DrainSale(rec, 10);
            Assert.Equal(0, rec.Count);
            Assert.Equal(0, rec.TotalPaid);
            Assert.Equal(TradeMath.NoRecordedBasis, TradeMath.UnitBasis(rec, AveragePaid));
        }

        [Fact]
        public void Selling_more_than_you_hold_never_takes_the_lot_below_nothing()
        {
            var rec = Bought(3, 30);
            TradeMath.DrainSale(rec, 99);
            Assert.Equal(0, rec.Count);
            Assert.Equal(0, rec.TotalPaid);
            TradeMath.DrainSale(rec, 99);
            Assert.Equal(0, rec.Count);
            Assert.Equal(0, rec.TotalPaid);
        }

        [Fact]
        public void A_good_you_never_bought_has_no_price_you_paid()
        {
            Assert.Equal(TradeMath.NoRecordedBasis, TradeMath.UnitBasis(null, AveragePaid));
            Assert.Equal(TradeMath.NoRecordedBasis, TradeMath.UnitBasis(Bought(0, 0), AveragePaid));
        }

        [Fact]
        public void The_cheapest_known_mode_never_reads_what_you_paid()
        {
            Assert.Equal(TradeMath.NoRecordedBasis, TradeMath.UnitBasis(Bought(10, 120), CheapestKnown));
        }

        [Fact]
        public void Buying_and_selling_over_and_over_never_leaves_a_negative_cost()
        {
            var rec = Bought(7, 93);
            for (int round = 1; round <= 200; round++)
            {
                Buy(rec, round % 5 + 1, round * 13 % 97 + 1);
                TradeMath.DrainSale(rec, round % 7 + 1);
                Assert.True(rec.Count >= 0);
                Assert.True(rec.TotalPaid >= 0);
                int unit = TradeMath.UnitBasis(rec, AveragePaid);
                Assert.True(unit == TradeMath.NoRecordedBasis || unit >= 0);
            }
        }

        [Fact]
        public void A_unit_the_average_would_sell_at_a_loss_keeps_its_own_price()
        {
            var rec = Bought(1, 836);
            Buy(rec, 4, 1114);
            int basis = TradeMath.UnitBasis(rec, AveragePaid);
            Assert.Equal(390, basis);
            Assert.Equal(448, TradeMath.WhatTheAverageCovers(basis, 0.15f));
            Assert.Equal(new[] { 836 }, Dear(rec, TradeMath.WhatTheAverageCovers(basis, 0.15f), rec.Count));
            Assert.Equal(new[] { 278, 278, 279, 279, 836 }, Units(TradeMath.UnitCosts(rec, rec.Count)));
        }

        [Fact]
        public void Units_bought_up_one_rising_price_are_all_held_to_the_average_as_before()
        {
            var rec = new PurchaseRecord { ItemId = "linen" };
            foreach (int paid in new[] { 249, 257, 266, 275, 286, 298 }) Buy(rec, 1, paid);
            int basis = TradeMath.UnitBasis(rec, AveragePaid);
            Assert.Equal(272, basis);
            Assert.Null(Dear(rec, TradeMath.WhatTheAverageCovers(basis, 0.15f), rec.Count));
        }

        [Fact]
        public void The_average_covers_its_margin_and_no_basis_covers_nothing()
        {
            Assert.Equal(115, TradeMath.WhatTheAverageCovers(100, 0.15f));
            Assert.Equal(100, TradeMath.WhatTheAverageCovers(100, 0f));
            Assert.Equal(100, TradeMath.WhatTheAverageCovers(100, float.NaN));
            Assert.Equal(TradeMath.NoRecordedBasis, TradeMath.WhatTheAverageCovers(TradeMath.NoRecordedBasis, 0.15f));
        }

        [Fact]
        public void Goods_bought_at_one_price_have_no_unit_dearer_than_what_they_cost()
        {
            var rec = Bought(6, 600);
            Assert.Null(Dear(rec, TradeMath.UnitBasis(rec, AveragePaid), rec.Count));
            Assert.Equal(new[] { 100, 100, 100, 100, 100, 100 }, Units(TradeMath.UnitCosts(rec, rec.Count)));
            Assert.Null(TradeMath.UnitCosts(null, 6));
        }

        [Fact]
        public void A_sale_is_taken_from_the_cheapest_units_first_and_the_average_is_what_the_units_left_cost()
        {
            var rec = Bought(1, 836);
            BuyEach(rec, 277, 278, 279, 280);
            Assert.Equal(390, TradeMath.UnitBasis(rec, AveragePaid));
            TradeMath.DrainSale(rec, 4);
            Assert.Equal(1, rec.Count);
            Assert.Equal(836, rec.TotalPaid);
            Assert.Equal(836, TradeMath.UnitBasis(rec, AveragePaid));
            TradeMath.DrainSale(rec, 1);
            Assert.Empty(rec.Batches);
            Assert.Null(TradeMath.UnitCosts(rec, 1));
        }

        [Fact]
        public void The_last_price_paid_mode_still_never_lets_a_dearer_unit_go_under_what_it_cost()
        {
            var rec = Bought(1, 836);
            Buy(rec, 4, 1114);
            int basis = TradeMath.UnitBasis(rec, LastPaid);
            Assert.Equal(278, basis);
            Assert.Equal(new[] { 279, 279, 836 }, Dear(rec, basis, rec.Count));
        }

        private static Batch[] Costs(params int[] units)
        {
            var batches = new List<Batch>();
            foreach (int unit in units)
            {
                int last = batches.Count - 1;
                if (last >= 0 && batches[last].Unit == unit)
                {
                    Batch same = batches[last];
                    same.Count++;
                    batches[last] = same;
                }
                else batches.Add(new Batch { Unit = unit, Count = 1 });
            }
            return batches.Count == 0 ? null : batches.ToArray();
        }

        private static int[] Units(Batch[] costs)
        {
            if (costs == null) return null;
            var units = new List<int>();
            foreach (Batch one in costs)
                for (int u = 0; u < one.Count; u++) units.Add(one.Unit);
            return units.ToArray();
        }

        private static int[] Dear(PurchaseRecord rec, int covers, int held)
        {
            int[] costs = Units(TradeMath.UnitCosts(rec, held));
            if (costs == null) return null;
            var dear = new List<int>();
            foreach (int cost in costs) if (cost > covers) dear.Add(cost);
            return dear.Count == 0 ? null : dear.ToArray();
        }

        private static List<int> Walked(TradeMath.DearFirst walk, int units, Func<int, int> priceAt, float margin = 0.15f)
        {
            var sold = new List<int>();
            for (int u = 0; u < units; u++)
            {
                int price = priceAt(u);
                if (!TradeMath.ProfitAcceptable(walk.Floor(price), price, margin)) break;
                sold.Add(walk.Took());
            }
            return sold;
        }

        [Fact]
        public void The_dear_unit_takes_the_best_price_rather_than_the_one_left_after_the_cheap_ones()
        {
            var sold = Walked(new TradeMath.DearFirst(Costs(278, 278, 278, 278, 836), 448, 390), 5, u => 1135 - 109 * u);
            Assert.Equal(new[] { 836, 278, 278, 278, 278 }, sold.ToArray());
        }

        [Fact]
        public void A_price_under_what_the_dear_unit_cost_sells_the_cheap_ones_first_and_the_dear_one_last()
        {
            var sold = Walked(new TradeMath.DearFirst(Costs(278, 278, 278, 278, 836), 448, 390), 5, u => 484);
            Assert.Equal(new[] { 278, 278, 278, 278, 836 }, sold.ToArray());
        }

        [Fact]
        public void Of_several_dear_units_the_dearest_the_price_clears_goes_first()
        {
            var sold = Walked(new TradeMath.DearFirst(Costs(100, 100, 500, 900), 115, 100), 4, u => 700 - 10 * u);
            Assert.Equal(new[] { 500, 100, 100, 900 }, sold.ToArray());
            sold = Walked(new TradeMath.DearFirst(Costs(100, 100, 500, 900), 115, 100), 4, u => 1100 - 10 * u);
            Assert.Equal(new[] { 900, 500, 100, 100 }, sold.ToArray());
        }

        [Fact]
        public void Of_several_dear_units_a_price_covers_the_dearest_is_booked_and_the_dearer_one_waits()
        {
            var sold = Walked(new TradeMath.DearFirst(Costs(100, 400, 500, 900), 115, 100), 4, u => 600);
            Assert.Equal(new[] { 500, 400, 100, 900 }, sold.ToArray());
        }

        [Fact]
        public void Dear_units_a_price_passed_over_are_still_taken_cheapest_first_and_never_twice()
        {
            var walk = new TradeMath.DearFirst(Costs(100, 300, 300, 400, 500, 500, 900), 115, 100);
            Assert.Equal(100, walk.Floor(2000));
            Assert.Equal(900, walk.Took());
            Assert.Equal(100, walk.Floor(510));
            Assert.Equal(500, walk.Took());
            Assert.Equal(100, walk.Floor(350));
            Assert.Equal(300, walk.Took());
            TradeMath.DearFirst copy = walk;
            var rest = new List<int>();
            for (int u = 0; u < 4; u++) rest.Add(walk.Took());
            Assert.Equal(new[] { 100, 300, 400, 500 }, rest.ToArray());
            Assert.Equal(TradeMath.NoUnitThisPriceSells, walk.Floor(5000));
            Assert.Equal(100, copy.Took());
            Assert.Equal(300, copy.Took());
        }

        [Fact]
        public void With_no_dear_unit_the_walk_is_the_average_it_always_was()
        {
            var walk = new TradeMath.DearFirst(null, 115, 100, 3);
            Assert.Equal(100, walk.Floor(116));
            Assert.Equal(100, walk.Took());
            var sold = Walked(new TradeMath.DearFirst(null, 115, 100, 3), 5, u => 116);
            Assert.Equal(3, sold.Count);
        }

        [Fact]
        public void Units_taken_without_asking_a_price_come_off_the_cheap_ones_first()
        {
            var walk = new TradeMath.DearFirst(Costs(100, 500, 900), 115, 100);
            Assert.Equal(100, walk.Took());
            Assert.Equal(500, walk.Took());
            Assert.Equal(900, walk.Took());
            Assert.Equal(100, walk.Took());
        }

        [Fact]
        public void A_copy_of_the_walk_leaves_the_one_it_was_copied_from_where_it_was()
        {
            var first = new TradeMath.DearFirst(Costs(100, 100, 500, 500, 900), 115, 100);
            TradeMath.DearFirst copy = first;
            Assert.Equal(new[] { 900, 500, 500, 100, 100 }, Walked(copy, 5, u => 2000).ToArray());
            Assert.Equal(new[] { 900, 500, 500, 100, 100 }, Walked(first, 5, u => 2000).ToArray());
        }

        [Fact]
        public void Units_taken_from_both_ends_of_one_dear_batch_never_come_to_more_than_it_holds()
        {
            var walk = new TradeMath.DearFirst(Costs(500, 500, 500), 115, 100);
            Assert.Equal(100, walk.Floor(600));
            Assert.Equal(500, walk.Took());
            Assert.Equal(500, walk.Took());
            Assert.Equal(500, walk.Took());
            Assert.Equal(TradeMath.NoUnitThisPriceSells, walk.Floor(600));
            Assert.Equal(100, walk.Took());
        }

        [Fact]
        public void Units_already_drawn_are_left_out_of_the_walk_from_the_cheapest_up()
        {
            Batch[] costs = Costs(500, 900);
            TradeMath.DropTheCheapest(ref costs, 1);
            var sold = Walked(new TradeMath.DearFirst(costs, 115, 100), 2, u => 2000);
            Assert.Equal(new[] { 900 }, sold.ToArray());
            TradeMath.DropTheCheapest(ref costs, 5);
            Assert.Null(costs);
        }

        [Fact]
        public void Every_price_paid_is_kept_apart_however_many_prices_there_are()
        {
            var rec = Bought(1, 5000);
            for (int price = 100; price < 130; price++) Buy(rec, 1, price);
            Assert.Equal(31, rec.Batches.Count);
            Assert.True(TradeMath.BatchesAddUp(rec));
            Assert.Equal(5000, rec.Batches[rec.Batches.Count - 1].Unit);
            Assert.Equal(1, rec.Batches[rec.Batches.Count - 1].Count);
            var paid = new List<int>();
            for (int price = 100; price < 130; price++) paid.Add(price);
            paid.Add(5000);
            Assert.Equal(paid.ToArray(), Units(TradeMath.UnitCosts(rec, rec.Count)));
        }

        [Fact]
        public void The_batches_always_add_up_to_what_the_record_holds_however_goods_come_and_go()
        {
            var rng = new Random(9601);
            var rec = Bought(3, 90);
            for (int round = 0; round < 5000; round++)
            {
                if (rng.Next(3) > 0) Buy(rec, rng.Next(1, 6), rng.Next(1, 4000));
                else TradeMath.DrainSale(rec, rng.Next(0, 9));
                Assert.True(TradeMath.BatchesAddUp(rec));
                int basis = TradeMath.UnitBasis(rec, AveragePaid);
                Batch[] costs = TradeMath.UnitCosts(rec, rec.Count);
                Assert.True(costs == null ? rec.Count == 0 : TradeMath.UnitsIn(costs) == rec.Count);
            }
        }

        [Fact]
        public void A_record_kept_before_batches_were_written_down_counts_as_one_batch_at_its_average()
        {
            var rec = new PurchaseRecord { ItemId = "felt", TotalPaid = 1200, Count = 4, LastUnitPaid = 300 };
            Buy(rec, 1, 900);
            Assert.True(TradeMath.BatchesAddUp(rec));
            Assert.Equal(2, rec.Batches.Count);
            Assert.Equal(300, rec.Batches[0].Unit);
            Assert.Equal(4, rec.Batches[0].Count);
            Assert.Equal(new[] { 900 }, Dear(rec, TradeMath.UnitBasis(rec, AveragePaid), rec.Count));
        }

        [Fact]
        public void Selling_nothing_leaves_the_record_exactly_as_it_was()
        {
            var rec = Bought(4, 1114);
            int paid = rec.TotalPaid;
            TradeMath.DrainSale(rec, 0);
            TradeMath.DrainSale(rec, -3);
            Assert.Equal(4, rec.Count);
            Assert.Equal(paid, rec.TotalPaid);
        }

        [Fact]
        public void With_no_walk_in_judged_yet_the_resale_safety_factor_you_set_is_the_one_used()
        {
            Assert.Equal(0.85f, TradeMath.ResaleSafetyAsPromisesHeld(0.85f, true, 0, TradeMath.NoShareToGive), 4);
            Assert.Equal(0.85f, TradeMath.ResaleSafetyAsPromisesHeld(0.85f, true, 40, TradeMath.NoShareToGive), 4);
            Assert.Equal(0.85f, TradeMath.ResaleSafetyAsPromisesHeld(0.85f, true, 40, float.NaN), 4);
        }

        [Fact]
        public void With_learning_off_the_factor_you_set_is_used_however_the_prices_held()
        {
            Assert.Equal(0.85f, TradeMath.ResaleSafetyAsPromisesHeld(0.85f, false, 5000, 1f), 4);
            Assert.Equal(0.6f, TradeMath.ResaleSafetyAsPromisesHeld(0.6f, false, 5000, 0.95f), 4);
        }

        [Fact]
        public void Prices_that_held_at_their_promise_never_raise_the_safety_above_what_you_set()
        {
            Assert.Equal(0.85f, TradeMath.ResaleSafetyAsPromisesHeld(0.85f, true, TradeMath.EnoughWalkIns, 1f), 4);
            Assert.Equal(0.85f, TradeMath.ResaleSafetyAsPromisesHeld(0.85f, true, 5000, 1f), 4);
            Assert.Equal(0.6f, TradeMath.ResaleSafetyAsPromisesHeld(0.6f, true, 5000, 0.9f), 4);
        }

        [Fact]
        public void The_owners_own_record_of_prices_holding_at_96_percent_leaves_the_safety_as_set()
        {
            Assert.Equal(0.85f, TradeMath.ResaleSafetyAsPromisesHeld(0.85f, true, 51, 0.958f), 4);
        }

        [Fact]
        public void Prices_that_held_under_what_you_set_lower_the_safety_toward_them()
        {
            Assert.Equal(0.85f, TradeMath.ResaleSafetyAsPromisesHeld(0.9f, true, TradeMath.EnoughWalkIns, 0.8f), 3);
        }

        [Fact]
        public void Prices_that_fall_short_move_the_safety_down_but_never_under_half()
        {
            float lower = TradeMath.ResaleSafetyAsPromisesHeld(0.85f, true, 100000, 0.3f);
            Assert.True(lower < 0.52f);
            Assert.True(lower >= TradeMath.LeastResaleSafety);
            Assert.Equal(0.75f, TradeMath.ResaleSafetyAsPromisesHeld(1f, true, TradeMath.EnoughWalkIns, 0.5f), 3);
        }

        [Fact]
        public void A_few_walk_ins_that_fall_short_move_the_safety_only_a_little()
        {
            float after = TradeMath.ResaleSafetyAsPromisesHeld(0.85f, true, 2, 0.6f);
            Assert.True(after > 0.8f && after < 0.85f);
        }

        [Fact]
        public void A_sale_of_a_dear_unit_is_taken_from_its_own_batch()
        {
            var rec = new PurchaseRecord { ItemId = "felt" };
            Buy(rec, 1, 836);
            Buy(rec, 4, 1114);
            TradeMath.DrainSale(rec, 1, 836);
            Assert.Equal(4, rec.Batches.Count);
            Assert.Equal(new[] { 278, 278, 279, 279 }, Units(TradeMath.UnitCosts(rec, rec.Count)));
            TradeMath.DrainSale(rec, 1, 999);
            Assert.Equal(3, rec.Batches.Count);
        }

        [Fact]
        public void Nine_prices_paid_are_nine_prices_kept_and_none_is_averaged_into_another()
        {
            var rec = new PurchaseRecord { ItemId = "felt" };
            foreach (int paid in new[] { 100, 101, 110, 111, 120, 121, 130, 500, 900 }) Buy(rec, 1, paid);
            Assert.Equal(9, rec.Batches.Count);
            Assert.Equal(new[] { 100, 101, 110, 111, 120, 121, 130, 500, 900 },
                         Units(TradeMath.UnitCosts(rec, rec.Count)));
        }

        private static long[] NumbersOf(PurchaseRecord rec)
        {
            var numbers = new List<long>();
            foreach (Batch one in rec.Batches)
                for (int u = 0; u < one.Count; u++) numbers.Add(one.First + u);
            numbers.Sort();
            return numbers.ToArray();
        }

        private static int[] CostsOf(List<TradeMath.SoldUnit> sold)
        {
            var costs = new List<int>();
            foreach (TradeMath.SoldUnit one in sold) if (one.Bought) costs.Add(one.Cost);
            return costs.ToArray();
        }

        private static TradeMath.DearFirst OwnCost(Batch[] costs, int worth = 200, int unknown = 0) =>
            TradeMath.DearFirst.EachAtItsOwnCost(costs, worth, unknown, 0.15f);

        [Fact]
        public void Each_unit_at_its_own_cost_sells_the_dearest_the_price_clears_by_your_margin_first()
        {
            Assert.Equal(new[] { 200, 100 }, Walked(OwnCost(Costs(100, 200, 300)), 3, u => 260).ToArray());
        }

        [Fact]
        public void Each_unit_at_its_own_cost_goes_down_the_ladder_as_the_price_falls()
        {
            Assert.Equal(new[] { 300, 200, 100 }, Walked(OwnCost(Costs(100, 200, 300)), 3, u => 400 - 50 * u).ToArray());
            Assert.Equal(new[] { 300, 100 }, Walked(OwnCost(Costs(100, 200, 300)), 3, u => 345 - 120 * u).ToArray());
        }

        [Fact]
        public void A_unit_whose_own_cost_the_price_cannot_clear_by_your_margin_never_sells()
        {
            var walk = OwnCost(Costs(300));
            Assert.Equal(TradeMath.NoUnitThisPriceSells, walk.Floor(344));
            Assert.Equal(300, walk.Floor(345));
            Assert.Equal(300, walk.Took());
            Assert.Equal(TradeMath.NoUnitThisPriceSells, walk.Floor(5000));
        }

        [Fact]
        public void Units_of_no_known_cost_go_at_the_average_once_no_unit_with_a_cost_clears()
        {
            var walk = OwnCost(Costs(300), worth: 200, unknown: 2);
            Assert.Equal(200, walk.Floor(250));
            Assert.Equal(200, walk.Took());
            Assert.Equal(300, walk.Floor(400));
            Assert.Equal(300, walk.Took());
            Assert.Equal(200, walk.Floor(400));
            Assert.Equal(200, walk.Took());
            Assert.Equal(TradeMath.NoUnitThisPriceSells, walk.Floor(400));
        }

        [Fact]
        public void A_copy_of_an_own_cost_walk_leaves_the_one_it_was_copied_from_where_it_was()
        {
            var first = OwnCost(Costs(100, 200, 200, 300));
            TradeMath.DearFirst copy = first;
            Assert.Equal(new[] { 300, 200, 200, 100 }, Walked(copy, 4, u => 1000).ToArray());
            Assert.Equal(new[] { 300, 200, 200, 100 }, Walked(first, 4, u => 1000).ToArray());
        }

        [Fact]
        public void An_own_cost_walk_never_takes_more_units_than_it_holds_however_they_are_taken()
        {
            var walk = OwnCost(Costs(100, 100, 300));
            Assert.Equal(300, walk.Floor(400));
            Assert.Equal(300, walk.Took());
            Assert.Equal(100, walk.Took());
            Assert.Equal(100, walk.Floor(400));
            Assert.Equal(100, walk.Took());
            Assert.Equal(TradeMath.NoUnitThisPriceSells, walk.Floor(400));
            var one = OwnCost(Costs(500, 500, 500));
            Assert.Equal(500, one.Took());
            Assert.Equal(500, one.Floor(600));
            Assert.Equal(500, one.Took());
            Assert.Equal(500, one.Floor(600));
            Assert.Equal(500, one.Took());
            Assert.Equal(TradeMath.NoUnitThisPriceSells, one.Floor(600));
        }

        [Theory]
        [InlineData(300, 0.15f, 345)]
        [InlineData(100, 0.15f, 115)]
        [InlineData(100, 0f, 100)]
        [InlineData(0, 0.15f, 1)]
        public void The_least_price_that_clears_a_unit_is_the_least_your_margin_accepts(int cost, float margin, int least)
        {
            Assert.Equal(least, TradeMath.LeastThatClears(cost, margin));
            Assert.True(TradeMath.ProfitAcceptable(cost, least, margin));
            Assert.False(TradeMath.ProfitAcceptable(cost, least - 1, margin));
        }

        [Fact]
        public void Every_unit_bought_has_a_number_and_a_sale_takes_the_number_of_the_unit_it_sold()
        {
            var rec = new PurchaseRecord { ItemId = "cloth" };
            TradeMath.AddPurchase(rec, TradeMath.AtOnePrice(1, 100), 1L, 100f);
            TradeMath.AddPurchase(rec, TradeMath.AtOnePrice(1, 200), 2L, 100f);
            TradeMath.AddPurchase(rec, TradeMath.AtOnePrice(1, 300), 3L, 100f);
            Assert.Equal(3L, TradeMath.NumberASaleTakes(rec, 300));
            TradeMath.DrainSale(rec, 1, 300);
            Assert.Equal(new[] { 100, 200 }, Units(TradeMath.UnitCosts(rec, rec.Count)));
            Assert.Equal(2L, TradeMath.NumberASaleTakes(rec, 200));
            Assert.Equal(1L, TradeMath.NumberASaleTakes(rec, 0));
            Assert.Equal(0L, TradeMath.NumberASaleTakes(null, 100));
        }

        [Fact]
        public void Units_bought_one_after_another_at_one_price_keep_a_number_and_a_row_each()
        {
            var rec = new PurchaseRecord { ItemId = "cloth" };
            TradeMath.AddPurchase(rec, TradeMath.AtOnePrice(2, 100), 10L, 100f);
            TradeMath.AddPurchase(rec, TradeMath.AtOnePrice(3, 100), 12L, 100f);
            TradeMath.AddPurchase(rec, TradeMath.AtOnePrice(1, 100), 20L, 100f);
            Assert.Equal(6, rec.Batches.Count);
            Assert.Equal(new[] { 20L, 14L, 13L, 12L, 11L, 10L }, rec.Batches.ConvertAll(one => one.First).ToArray());
            Assert.Equal(10L, TradeMath.NumberASaleTakes(rec, 100));
            TradeMath.DrainSale(rec, 1, 100);
            Assert.Equal(11L, TradeMath.NumberASaleTakes(rec, 100));
            Assert.Equal(5, rec.Batches.Count);
        }

        [Fact]
        public void Units_with_no_number_or_one_another_unit_has_get_new_numbers_past_every_number_in_use()
        {
            var plain = new PurchaseRecord { ItemId = "wine", Count = 2, TotalPaid = 200 };
            plain.Batches = new List<Batch> { new Batch { Unit = 100, Count = 2 } };
            var kept = new PurchaseRecord { ItemId = "oil", Count = 3, TotalPaid = 600 };
            kept.Batches = new List<Batch> { new Batch { Unit = 200, Count = 3, First = 5L } };
            var twice = new PurchaseRecord { ItemId = "salt", Count = 2, TotalPaid = 600 };
            twice.Batches = new List<Batch> { new Batch { Unit = 300, Count = 2, First = 6L } };
            var old = new PurchaseRecord { ItemId = "fur", Count = 4, TotalPaid = 400 };

            long next = TradeMath.NumberEveryUnit(new List<PurchaseRecord> { plain, kept, twice, old }, 1L, out long numbered);

            Assert.Equal(8L, numbered);
            Assert.Equal(16L, next);
            Assert.Equal(5L, kept.Batches[0].First);
            var used = new HashSet<long>();
            foreach (PurchaseRecord rec in new[] { plain, kept, twice, old })
                foreach (Batch one in rec.Batches)
                    for (long n = one.First; n < one.First + one.Count; n++)
                    {
                        Assert.True(n >= TradeMath.FirstUnitNumber && n < next);
                        Assert.True(used.Add(n));
                    }
            Assert.Equal(11, used.Count);
        }

        [Fact]
        public void A_number_given_out_is_never_given_again_even_after_its_unit_is_sold()
        {
            var rec = new PurchaseRecord { ItemId = "cloth" };
            TradeMath.AddPurchase(rec, TradeMath.AtOnePrice(3, 100), 40L, 100f);
            TradeMath.DrainSale(rec, 3, 100);
            Assert.Equal(0, rec.Count);
            Assert.Equal(43L, TradeMath.NumberEveryUnit(new List<PurchaseRecord> { rec }, 43L, out long none));
            Assert.Equal(0L, none);
            var held = new PurchaseRecord { ItemId = "cloth" };
            TradeMath.AddPurchase(held, TradeMath.AtOnePrice(2, 100), 90L, 100f);
            Assert.Equal(92L, TradeMath.NumberEveryUnit(new List<PurchaseRecord> { held }, 0L, out none));
            Assert.Equal(0L, none);
        }

        [Fact]
        public void A_run_of_numbers_that_would_run_past_the_largest_number_is_numbered_afresh()
        {
            var rec = new PurchaseRecord { ItemId = "cloth", Count = 5, TotalPaid = 500 };
            rec.Batches = new List<Batch> { new Batch { Unit = 100, Count = 5, First = long.MaxValue - 1 } };
            long next = TradeMath.NumberEveryUnit(new List<PurchaseRecord> { rec }, 7L, out long numbered);
            Assert.Equal(5L, numbered);
            Assert.Equal(7L, rec.Batches[0].First);
            Assert.Equal(12L, next);
        }

        private static Batch Unit(long number, int paid, float day) =>
            new Batch { Unit = paid, Count = 1, First = number, Day = day };

        private static Batch[] Sorted(params Batch[] rows)
        {
            var list = new List<Batch>(rows);
            list.Sort(TradeMath.CheapestFirstOldestLast);
            return list.ToArray();
        }

        [Fact]
        public void Every_unit_bought_has_a_row_of_its_own_even_at_one_price()
        {
            var rec = new PurchaseRecord { ItemId = "cloth" };
            TradeMath.AddPurchase(rec, TradeMath.AtOnePrice(3, 100), 7L, 40f);
            Assert.Equal(3, rec.Batches.Count);
            Assert.All(rec.Batches, one => Assert.Equal(1, one.Count));
            Assert.All(rec.Batches, one => Assert.Equal(40f, one.Day));
            Assert.Equal(new[] { 9L, 8L, 7L }, rec.Batches.ConvertAll(one => one.First).ToArray());
        }

        [Fact]
        public void Of_two_units_at_one_price_the_older_one_goes_first()
        {
            var rec = new PurchaseRecord { ItemId = "wine" };
            TradeMath.AddPurchase(rec, TradeMath.AtOnePrice(1, 100), 1L, 10f);
            TradeMath.AddPurchase(rec, TradeMath.AtOnePrice(1, 100), 2L, 20f);
            Assert.Equal(1L, TradeMath.NumberASaleTakes(rec, 100));
            Assert.Equal(10f, TradeMath.DayASaleTakes(rec, 100));
            TradeMath.DrainSale(rec, 1, 100);
            Assert.Equal(2L, TradeMath.NumberASaleTakes(rec, 100));
            var walk = OwnCost(Sorted(Unit(1, 100, 10f), Unit(2, 100, 20f), Unit(3, 50, 30f)));
            Assert.Equal(100, walk.Floor(200));
            Assert.Equal(100, walk.Took());
        }

        [Fact]
        public void A_run_kept_by_an_older_TradeLord_is_split_into_one_row_for_each_unit()
        {
            var rec = new PurchaseRecord { ItemId = "cloth", Count = 5, TotalPaid = 700 };
            rec.Batches = new List<Batch> { new Batch { Unit = 100, Count = 3, First = 5L }, new Batch { Unit = 200, Count = 2 } };
            var all = new List<PurchaseRecord> { rec };
            long next = TradeMath.NumberEveryUnit(all, 1L, out long numbered);
            Assert.Equal(0L, TradeMath.KeepEveryUnitApart(all));
            Assert.Equal(2L, numbered);
            Assert.Equal(10L, next);
            Assert.Equal(5, rec.Batches.Count);
            Assert.All(rec.Batches, one => Assert.Equal(1, one.Count));
            Assert.Equal(new[] { 7L, 6L, 5L, 9L, 8L }, rec.Batches.ConvertAll(one => one.First).ToArray());
            Assert.Equal(5, TradeMath.DateEveryUnit(all, 300f));
            Assert.All(rec.Batches, one => Assert.Equal(300f, one.Day));
            Assert.Equal(0, TradeMath.DateEveryUnit(all, 400f));
        }

        [Fact]
        public void A_record_claiming_more_units_than_any_party_carries_is_cut_down_before_it_is_split()
        {
            var rec = new PurchaseRecord { ItemId = "felt", Count = 2000000000, TotalPaid = 2000000000, LastUnitPaid = 1 };
            rec.Batches = new List<Batch> { new Batch { Unit = 999, Count = 2000000000, First = 1L } };
            long trimmed = TradeMath.KeepEveryUnitApart(new List<PurchaseRecord> { rec });
            Assert.Equal(2000000000L - TradeMath.MostUnitsKeptApart, trimmed);
            Assert.Equal(TradeMath.MostUnitsKeptApart, rec.Count);
            Assert.Equal(TradeMath.MostUnitsKeptApart, rec.Batches.Count);
        }

        [Fact]
        public void A_unit_past_its_age_sells_for_what_it_cost_with_no_margin()
        {
            var walk = TradeMath.DearFirst.EachAtItsOwnCost(
                Sorted(Unit(21, 120, 88f), Unit(22, 100, 69f), Unit(23, 70, 95f)), 0, 0, 0.15f, 100f, 30);
            Assert.Equal(1, walk.AgedLeft);
            Assert.Equal(100, walk.Floor(105));
            Assert.True(walk.PickedHasAged);
            Assert.True(walk.Clears(105, 0.15f));
            Assert.Equal(100, walk.Took());
            Assert.Equal(0, walk.AgedLeft);
            Assert.Equal(70, walk.Floor(99));
            Assert.False(walk.PickedHasAged);
        }

        [Fact]
        public void A_unit_past_its_age_never_sells_under_what_it_cost()
        {
            var walk = TradeMath.DearFirst.EachAtItsOwnCost(Sorted(Unit(1, 100, 10f)), 0, 0, 0.15f, 100f, 30);
            Assert.False(walk.Clears(99, 0.15f));
            Assert.True(walk.Clears(100, 0.15f));
        }

        [Fact]
        public void With_no_age_limit_or_no_day_a_unit_always_needs_its_margin()
        {
            var off = TradeMath.DearFirst.EachAtItsOwnCost(Sorted(Unit(1, 100, 10f)), 0, 0, 0.15f, 100f, 0);
            Assert.Equal(0, off.AgedLeft);
            Assert.False(off.Clears(110, 0.15f));
            var undated = TradeMath.DearFirst.EachAtItsOwnCost(Sorted(Unit(1, 100, 0f)), 0, 0, 0.15f, 100f, 30);
            Assert.Equal(0, undated.AgedLeft);
            Assert.False(undated.Clears(110, 0.15f));
        }

        [Fact]
        public void Holding_all_but_the_aged_sells_only_units_past_their_age()
        {
            var walk = TradeMath.DearFirst.EachAtItsOwnCost(
                Sorted(Unit(1, 50, 60f), Unit(2, 60, 99f)), 0, 0, 0.15f, 100f, 30);
            Assert.True(walk.KeepOnlyTheAged());
            Assert.True(walk.HoldingAllButTheAged);
            Assert.Equal(50, walk.Floor(80));
            Assert.Equal(50, walk.Took());
            Assert.Equal(TradeMath.NoUnitThisPriceSells, walk.Floor(80));
            Assert.False(walk.KeepOnlyTheAged());
        }

        [Fact]
        public void Without_the_aged_a_walk_counts_only_units_still_inside_their_age()
        {
            var walk = TradeMath.DearFirst.EachAtItsOwnCost(
                Sorted(Unit(1, 10, 50f), Unit(2, 20, 99f), Unit(3, 30, 99f)), 15, 2, 0.15f, 100f, 30);
            TradeMath.DearFirst fresh = walk.WithoutTheAged();
            Assert.Equal(20, fresh.LeastItAsks());
            Assert.Equal(10, walk.LeastItAsks());
            Assert.Equal(new[] { 32 }, TradeRules.WhatTheWalkTakes(new[] { 32, 28, 24 }, fresh, 0.15f));
            int till = 1000;
            Assert.Equal(new[] { 40, 35 }, TradeRules.WhatSellsHere(u => 40 - 5 * u, 3, fresh, 0.15f, ref till));
            Assert.Equal(925, till);
        }

        [Fact]
        public void A_walk_without_the_unknown_units_sells_only_the_units_with_a_price_paid()
        {
            var walk = new TradeMath.DearFirst(Costs(100, 100), 115, 100, 3);
            TradeMath.DearFirst known = walk.WithoutTheUnknown();
            Assert.Equal(3, walk.Unknown);
            Assert.Equal(0, known.Unknown);
            Assert.Equal(new[] { 100, 100, 100, 100, 100 }, Walked(walk, 5, u => 116).ToArray());
            Assert.Equal(new[] { 100, 100 }, Walked(known, 5, u => 116).ToArray());
        }

        [Fact]
        public void Each_at_its_own_cost_a_walk_without_the_unknown_units_never_sells_one_at_the_worth()
        {
            var walk = TradeMath.DearFirst.EachAtItsOwnCost(Costs(300), 200, 2, 0.15f);
            TradeMath.DearFirst known = walk.WithoutTheUnknown();
            Assert.Equal(2, walk.Unknown);
            Assert.Equal(new[] { 200, 200 }, Walked(walk, 3, u => 250).ToArray());
            Assert.Empty(Walked(known, 3, u => 250));
            Assert.Equal(new[] { 300 }, Walked(known, 3, u => 400).ToArray());
        }

        [Fact]
        public void Dear_units_a_dry_run_already_drew_are_left_out_one_for_one()
        {
            Batch[] dearer = Costs(500, 836, 836);
            Assert.Equal(2, TradeMath.LeaveOut(ref dearer, new List<int> { 836, 500, 999 }));
            Assert.Equal(new[] { 836 }, Units(dearer));
            Assert.Equal(1, TradeMath.LeaveOut(ref dearer, new List<int> { 836 }));
            Assert.Null(dearer);
            Assert.Equal(0, TradeMath.LeaveOut(ref dearer, new List<int> { 836 }));
        }

        [Fact]
        public void A_resale_safety_setting_outside_its_range_is_held_inside_it()
        {
            Assert.Equal(1f, TradeMath.ResaleSafetyAsPromisesHeld(1.5f, true, 0, TradeMath.NoShareToGive));
            Assert.Equal(0.5f, TradeMath.ResaleSafetyAsPromisesHeld(0.2f, true, 0, TradeMath.NoShareToGive));
            Assert.Equal(0.5f, TradeMath.ResaleSafetyAsPromisesHeld(float.NaN, false, 0, TradeMath.NoShareToGive));
        }

        [Fact]
        public void A_dear_unit_sells_once_the_price_beats_the_average_by_your_margin()
        {
            var at = Walked(new TradeMath.DearFirst(Costs(836), 0, 390), 1, u => 836);
            Assert.Equal(new[] { 836 }, at.ToArray());
            var under = Walked(new TradeMath.DearFirst(Costs(836), 0, 390), 1, u => 449);
            Assert.Equal(new[] { 836 }, under.ToArray());
            var belowTheMargin = Walked(new TradeMath.DearFirst(Costs(836), 0, 390), 1, u => 448);
            Assert.Empty(belowTheMargin);
        }

        [Fact]
        public void A_hand_sale_takes_for_each_price_the_dearest_unit_it_covers_and_works_down_from_there()
        {
            var rec = new PurchaseRecord { ItemId = "felt" };
            Buy(rec, 1, 500);
            Buy(rec, 1, 900);
            Buy(rec, 8, 800);
            int covers = TradeMath.WhatTheAverageCovers(TradeMath.UnitBasis(rec, AveragePaid), 0.15f);
            Assert.Equal(253, covers);
            Assert.Equal(new[] { 900, 500 }, CostsOf(TradeMath.WhatAHandSaleTook(rec, new[] { 950, 600 }, covers, null)));
            Assert.Equal(new[] { 500, 100 }, CostsOf(TradeMath.WhatAHandSaleTook(rec, new[] { 600, 400 }, covers, null)));
            Assert.Equal(new[] { 100, 100 }, CostsOf(TradeMath.WhatAHandSaleTook(rec, new[] { 200, 200 }, covers, null)));
        }

        [Fact]
        public void A_hand_sale_with_each_unit_at_its_own_cost_takes_for_each_price_the_dearest_unit_it_covers()
        {
            var rec = new PurchaseRecord { ItemId = "cloth" };
            Buy(rec, 1, 100);
            Buy(rec, 1, 200);
            Buy(rec, 1, 300);
            Assert.Equal(new[] { 200 }, CostsOf(TradeMath.WhatAHandSaleTook(rec, new[] { 250 }, TradeMath.EachUnitApart, null)));
            Assert.Equal(new[] { 300, 200 }, CostsOf(TradeMath.WhatAHandSaleTook(rec, new[] { 300, 200 }, TradeMath.EachUnitApart, null)));
            Assert.Equal(250 - 200, TradeMath.MadeOnAHandSale(rec, new[] { 250 }, TradeMath.EachUnitApart, null));
        }

        [Fact]
        public void A_hand_sale_with_each_unit_at_its_own_cost_is_not_put_off_by_a_dear_unit_left_unsold()
        {
            var rec = new PurchaseRecord { ItemId = "cloth" };
            foreach (int paid in new[] { 50, 120, 130, 1000 }) Buy(rec, 1, paid);
            Assert.Equal(new[] { 130, 120 }, CostsOf(TradeMath.WhatAHandSaleTook(rec, new[] { 150, 150 }, TradeMath.EachUnitApart, null)));
            Assert.Equal(300 - 130 - 120, TradeMath.MadeOnAHandSale(rec, new[] { 150, 150 }, TradeMath.EachUnitApart, null));
            TradeMath.DrainHandSale(rec, new[] { 150, 150 }, TradeMath.EachUnitApart, null);
            Assert.Equal(new[] { 50, 1000 }, Units(TradeMath.UnitCosts(rec, rec.Count)));
        }

        [Fact]
        public void Units_laid_out_for_a_hand_sale_are_taken_at_their_own_cost()
        {
            var rec = new PurchaseRecord { ItemId = "cloth" };
            foreach (int paid in new[] { 10, 290, 300, 3000 }) Buy(rec, 1, paid);
            var laidOut = new List<int> { 300, 290 };
            Assert.Equal(new[] { 300, 290 }, CostsOf(TradeMath.WhatAHandSaleTook(rec, new[] { 350, 345 }, TradeMath.EachUnitApart, laidOut)));
            Assert.Equal(695 - 300 - 290, TradeMath.MadeOnAHandSale(rec, new[] { 350, 345 }, TradeMath.EachUnitApart, laidOut));
        }

        [Fact]
        public void Units_bought_together_on_the_trade_screen_keep_the_price_each_one_cost()
        {
            var rec = new PurchaseRecord { ItemId = "wine" };
            TradeMath.AddPurchase(rec, new[] { 33, 34, 35 }, 40L, 100f);
            Assert.Equal(new[] { 33, 34, 35 }, Units(TradeMath.UnitCosts(rec, rec.Count)));
            Assert.Equal(new[] { 40L, 41L, 42L }, NumbersOf(rec));
            Assert.Equal(102, rec.TotalPaid);
            Assert.Equal(35, rec.LastUnitPaid);
            Assert.Equal(102, TradeMath.WorthOf(new[] { 33, 34, 35 }));
        }

        [Fact]
        public void A_hand_sale_names_each_unit_it_took_with_the_price_that_unit_fetched()
        {
            var rec = new PurchaseRecord { ItemId = "wine" };
            TradeMath.AddPurchase(rec, new[] { 33, 34, 35 }, 40L, 100f);
            List<TradeMath.SoldUnit> sold = TradeMath.DrainHandSale(rec, new[] { 36, 35, 34, 33 }, TradeMath.EachUnitApart, null);
            Assert.Equal(new[] { 35, 34, 33 }, CostsOf(sold));
            Assert.Equal(new[] { 42L, 41L, 40L }, new[] { sold[0].Number, sold[1].Number, sold[2].Number });
            Assert.Equal(new[] { 36, 35, 34, 33 }, new[] { sold[0].Price, sold[1].Price, sold[2].Price, sold[3].Price });
            Assert.False(sold[3].Bought);
            Assert.Equal(0, rec.Count);
            Assert.Equal(0, rec.TotalPaid);
        }

        [Fact]
        public void Units_laid_out_by_Staged_Trading_are_taken_first_and_units_added_by_hand_after_them()
        {
            var rec = new PurchaseRecord { ItemId = "wine" };
            TradeMath.AddPurchase(rec, new[] { 100, 300, 500 }, 1L, 100f);
            var laidOut = new List<int> { 300 };
            List<TradeMath.SoldUnit> sold = TradeMath.WhatAHandSaleTook(rec, new[] { 600, 590 }, TradeMath.EachUnitApart, laidOut);
            Assert.Equal(new[] { 300, 500 }, CostsOf(sold));
            Assert.Equal((600 - 300) + (590 - 500), TradeMath.MadeOnAHandSale(rec, new[] { 600, 590 }, TradeMath.EachUnitApart, laidOut));
            Assert.Equal(3, rec.Count);
        }

        [Fact]
        public void Of_two_units_bought_at_one_price_the_older_one_leaves_first_when_neither_is_named()
        {
            var rec = new PurchaseRecord { ItemId = "wine" };
            TradeMath.AddPurchase(rec, new[] { 50 }, 7L, 90f);
            TradeMath.AddPurchase(rec, new[] { 50 }, 9L, 99f);
            TradeMath.DrainSale(rec, 1);
            Assert.Equal(new[] { 9L }, NumbersOf(rec));
        }

        [Fact]
        public void A_saved_record_carrying_an_old_average_is_added_up_again_from_its_units()
        {
            var rec = new PurchaseRecord { ItemId = "wine" };
            TradeMath.AddPurchase(rec, new[] { 100, 300 }, 1L, 100f);
            rec.TotalPaid = 600;
            var kept = new PurchaseRecord { ItemId = "salt" };
            TradeMath.AddPurchase(kept, new[] { 50 }, 3L, 100f);
            Assert.Equal(1, TradeMath.AddUpEveryRecord(new List<PurchaseRecord> { rec, kept, null }));
            Assert.Equal(400, rec.TotalPaid);
            Assert.Equal(200, TradeMath.UnitBasis(rec, AveragePaid));
            Assert.Equal(50, kept.TotalPaid);
        }

        [Fact]
        public void A_unit_bought_to_trade_keeps_that_mark_when_its_units_are_kept_apart()
        {
            var rec = new PurchaseRecord { ItemId = "cheese" };
            TradeMath.AddPurchase(rec, new[] { 68 }, 1L, 100f, TradeMath.FromAMarket, traded: true);
            TradeMath.AddPurchase(rec, new[] { 40 }, 2L, 100f);
            Assert.Equal(new[] { false, true }, rec.Batches.ConvertAll(one => one.Traded).ToArray());
            rec.Batches = new List<Batch> { new Batch { Unit = 68, Count = 2, First = 5L, Day = 9f, Traded = true } };
            rec.Count = 2;
            rec.TotalPaid = 136;
            TradeMath.KeepEveryUnitApart(new List<PurchaseRecord> { rec });
            Assert.Equal(2, rec.Batches.Count);
            Assert.True(rec.Batches.TrueForAll(one => one.Traded));
        }

        [Fact]
        public void Every_unit_keeps_where_it_came_from_and_only_market_and_caravan_units_count_for_Trade_XP()
        {
            var rec = new PurchaseRecord { ItemId = "wine" };
            TradeMath.AddPurchase(rec, new[] { 30 }, 1L, 100f, TradeMath.FromVillagers);
            TradeMath.AddPurchase(rec, new[] { 40 }, 2L, 100f, TradeMath.FromACaravan);
            TradeMath.AddPurchase(rec, new[] { 50 }, 3L, 100f);
            Assert.Equal(new[] { TradeMath.FromVillagers, TradeMath.FromACaravan, TradeMath.FromAMarket },
                         rec.Batches.ConvertAll(one => one.From).ToArray());
            Assert.Equal(TradeMath.FromVillagers, TradeMath.FromASaleTakes(rec, 30));
            Assert.False(TradeMath.GivesTradeXp(TradeMath.FromVillagers));
            Assert.False(TradeMath.GivesTradeXp(TradeMath.FromLoot));
            Assert.False(TradeMath.GivesTradeXp(TradeMath.FromElsewhere));
            Assert.True(TradeMath.GivesTradeXp(TradeMath.FromACaravan));
            Assert.True(TradeMath.GivesTradeXp(TradeMath.FromAMarket));
            Assert.Equal("source 3 (villager party), bought", TradeMath.WhereFrom(TradeMath.FromVillagers));
            Assert.Equal("source 4 (loot), came without a purchase", TradeMath.WhereFrom(TradeMath.FromLoot));
            List<TradeMath.SoldUnit> sold = TradeMath.DrainHandSale(rec, new[] { 45 }, TradeMath.EachUnitApart, null);
            Assert.Equal(TradeMath.FromACaravan, sold[0].From);
        }

        [Fact]
        public void Where_a_unit_came_from_is_numbered_1_market_2_caravan_3_villager_party_4_loot_5_others()
        {
            int[] sources = { TradeMath.FromAMarket, TradeMath.FromACaravan, TradeMath.FromVillagers,
                              TradeMath.FromLoot, TradeMath.FromElsewhere };
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, Array.ConvertAll(sources, TradeMath.SourceNumber));
            Assert.Equal(new[] { "market", "caravan", "villager party", "loot", "others" },
                         Array.ConvertAll(sources, TradeMath.SourceNamed));
            Assert.Equal(new[] { false, false, false, true, true }, Array.ConvertAll(sources, TradeMath.CameFree));
            Assert.All(sources, one => Assert.True(TradeMath.IsASource(one)));
            Assert.False(TradeMath.IsASource(5));
            Assert.False(TradeMath.IsASource(-1));
            Assert.Equal("source 1 (market), bought", TradeMath.WhereFrom(TradeMath.FromAMarket));
            Assert.Equal("source 2 (caravan), bought", TradeMath.WhereFrom(TradeMath.FromACaravan));
            Assert.Equal("source 5 (others), came without a purchase", TradeMath.WhereFrom(TradeMath.FromElsewhere));
        }

        [Fact]
        public void What_left_the_party_unsold_comes_off_the_oldest_units_bought_or_not()
        {
            var bought = new PurchaseRecord { ItemId = "grain" };
            var free = new PurchaseRecord { ItemId = "grain" };
            TradeMath.AddPurchase(bought, new[] { 20, 21 }, 10L, 50f);
            TradeMath.AddPurchase(free, new int[3], 20L, 40f, TradeMath.FromLoot);
            TradeMath.AddPurchase(bought, new[] { 22 }, 30L, 60f);
            Assert.Equal(0, TradeMath.DrainTheOldestOf(bought, free, 2));
            Assert.Equal(1, free.Count);
            Assert.Equal(3, bought.Count);
            Assert.Equal(2, TradeMath.DrainTheOldestOf(bought, free, 3));
            Assert.Equal(0, free.Count);
            Assert.Equal(new[] { 22 }, Units(TradeMath.UnitCosts(bought, bought.Count)));
            Assert.Equal(0, free.TotalPaid);
        }

        [Fact]
        public void A_unit_that_came_without_a_purchase_leaves_oldest_first_with_its_number()
        {
            var free = new PurchaseRecord { ItemId = "iron" };
            TradeMath.AddPurchase(free, new int[2], 7L, 90f, TradeMath.FromElsewhere);
            TradeMath.AddPurchase(free, new int[1], 3L, 80f, TradeMath.FromLoot);
            Assert.True(TradeMath.DrainTheOldestUnit(free, out long number, out float day, out int from));
            Assert.Equal(3L, number);
            Assert.Equal(80f, day);
            Assert.Equal(TradeMath.FromLoot, from);
            Assert.Equal(2, free.Count);
            Assert.Equal(0, free.TotalPaid);
            Assert.False(TradeMath.DrainTheOldestUnit(new PurchaseRecord { ItemId = "none" }, out _, out _, out _));
        }

        [Fact]
        public void A_spread_used_only_when_the_screen_cannot_be_read_still_adds_up_to_the_gold()
        {
            Assert.Equal(new[] { 279, 279, 278, 278 }, TradeMath.SpreadOver(4, 1114));
            Assert.Equal(1114, TradeMath.WorthOf(TradeMath.SpreadOver(4, 1114)));
            Assert.Empty(TradeMath.SpreadOver(0, 1114));
        }

        [Fact]
        public void A_deal_shrunk_on_the_trade_screen_takes_only_as_many_dear_units_as_really_moved()
        {
            var rec = new PurchaseRecord { ItemId = "felt" };
            Buy(rec, 1, 500);
            Buy(rec, 1, 900);
            Buy(rec, 8, 800);
            int covers = TradeMath.WhatTheAverageCovers(TradeMath.UnitBasis(rec, AveragePaid), 0.15f);
            var laidOut = new List<int> { 900, 500 };
            Assert.Equal(new[] { 900 }, CostsOf(TradeMath.WhatAHandSaleTook(rec, new[] { 2500 }, covers, laidOut)));
            Assert.Equal(new[] { 900, 500 }, CostsOf(TradeMath.WhatAHandSaleTook(rec, new[] { 2500, 2500 }, covers, laidOut)));
        }

        [Fact]
        public void A_record_claiming_far_more_than_is_held_lists_no_more_dear_units_than_are_held()
        {
            var rec = new PurchaseRecord { ItemId = "felt", Count = 2000000000, TotalPaid = 2000000000, LastUnitPaid = 1 };
            rec.Batches = new List<Batch> { new Batch { Unit = 999, Count = 2000000000 } };
            Batch[] costs = TradeMath.UnitCosts(rec, 5);
            Assert.Equal(5, TradeMath.UnitsIn(costs));
            Assert.All(costs, one => Assert.Equal(999, one.Unit));
            Assert.Null(TradeMath.UnitCosts(rec, 0));
        }

        [Fact]
        public void A_record_claiming_more_than_is_held_drops_the_oldest_units_as_the_daily_check_would()
        {
            var rec = new PurchaseRecord { ItemId = "felt" };
            Buy(rec, 3, 2700);
            Buy(rec, 7, 4200);
            Assert.Equal(new[] { 600, 600, 600, 600, 600 }, Units(TradeMath.UnitCosts(rec, 5)));
            TradeMath.DrainWhatLeftUnsold(rec, 5);
            Assert.Equal(new[] { 600, 600, 600, 600, 600 }, Units(TradeMath.UnitCosts(rec, 5)));
            Assert.Equal(5 * 600, rec.TotalPaid);
        }

        [Fact]
        public void A_unit_bought_dear_keeps_its_own_cost_after_some_of_the_good_is_eaten()
        {
            var rec = new PurchaseRecord { ItemId = "jewelry" };
            Buy(rec, 10, 1000);
            Buy(rec, 1, 836);
            TradeMath.DrainWhatLeftUnsold(rec, 1);
            Assert.Equal(10, rec.Count);
            int covers = TradeMath.WhatTheAverageCovers(TradeMath.UnitBasis(rec, AveragePaid), 0.15f);
            Assert.Equal(new[] { 836 }, Dear(rec, covers, rec.Count));
        }

        [Fact]
        public void Goods_that_left_unsold_come_off_the_oldest_units_first()
        {
            var rec = new PurchaseRecord { ItemId = "felt" };
            Buy(rec, 4, 1112);
            Buy(rec, 1, 836);
            TradeMath.DrainWhatLeftUnsold(rec, 4);
            Assert.Equal(new[] { 836 }, Units(TradeMath.UnitCosts(rec, rec.Count)));
            var even = new PurchaseRecord { ItemId = "felt" };
            Buy(even, 1, 100);
            Buy(even, 1, 900);
            TradeMath.DrainWhatLeftUnsold(even, 1);
            Assert.Equal(new[] { 900 }, Units(TradeMath.UnitCosts(even, even.Count)));
            var dated = new PurchaseRecord { ItemId = "felt" };
            TradeMath.AddPurchase(dated, new[] { 500 }, 50L, 90f);
            TradeMath.AddPurchase(dated, new[] { 100 }, 10L, 95f);
            TradeMath.DrainWhatLeftUnsold(dated, 1);
            Assert.Equal(new[] { 100 }, Units(TradeMath.UnitCosts(dated, dated.Count)));
        }

        [Fact]
        public void Goods_that_left_without_a_sale_drain_a_huge_record_without_listing_every_unit()
        {
            var rec = new PurchaseRecord { ItemId = "felt", Count = 2000000000, TotalPaid = 2000000000, LastUnitPaid = 1 };
            rec.Batches = new List<Batch> { new Batch { Unit = 999, Count = 2000000000 } };
            TradeMath.DrainWhatLeftUnsold(rec, 1999999995);
            Assert.Equal(5, rec.Count);
            Assert.True(TradeMath.BatchesAddUp(rec));
            Assert.Equal(5 * 999, rec.TotalPaid);
        }

        [Theory]
        [InlineData(Options.PolicyIgnore, true, false)]
        [InlineData(Options.PolicyIgnore, false, false)]
        [InlineData(Options.PolicySellOnly, true, false)]
        [InlineData(Options.PolicySellOnly, false, true)]
        [InlineData(Options.PolicyBuyOnly, true, true)]
        [InlineData(Options.PolicyBuyOnly, false, false)]
        [InlineData(Options.PolicyBuySell, true, true)]
        [InlineData(Options.PolicyBuySell, false, true)]
        public void Each_category_policy_allows_exactly_what_its_name_says(int policy, bool buying, bool allowed)
        {
            Assert.Equal(allowed, TradeMath.PolicyAllows(policy, buying));
        }

        [Fact]
        public void A_policy_value_nobody_defined_allows_nothing()
        {
            foreach (int stray in new[] { -1, 4, 99, int.MaxValue, int.MinValue })
            {
                Assert.False(TradeMath.PolicyAllows(stray, buying: true));
                Assert.False(TradeMath.PolicyAllows(stray, buying: false));
            }
        }

        [Fact]
        public void A_unit_you_bought_makes_what_it_fetched_over_what_that_unit_cost()
        {
            Assert.Equal(40, TradeMath.MadeOnAUnit(price: 100, bought: true, unitCost: 60));
            Assert.Equal(0, TradeMath.MadeOnAUnit(price: 60, bought: true, unitCost: 60));
        }

        [Fact]
        public void A_sale_below_what_the_unit_cost_is_reported_as_the_loss_it_is()
        {
            Assert.Equal(-25, TradeMath.MadeOnAUnit(price: 75, bought: true, unitCost: 100));
        }

        [Fact]
        public void A_unit_you_never_bought_makes_no_profit_whatever_it_fetched()
        {
            Assert.Equal(0, TradeMath.MadeOnAUnit(price: 80, bought: false, unitCost: 0));
            Assert.Equal(0, TradeMath.MadeOnAUnit(price: 5000, bought: false, unitCost: 50));
        }

        [Fact]
        public void A_negative_cost_is_never_a_bonus_on_top_of_the_price()
        {
            Assert.Equal(10, TradeMath.MadeOnAUnit(price: 10, bought: true, unitCost: -100));
        }

        [Fact]
        public void A_hand_sale_makes_what_each_unit_fetched_over_what_that_unit_cost()
        {
            var rec = new PurchaseRecord { ItemId = "felt" };
            Buy(rec, 1, 836);
            Buy(rec, 4, 1112);
            int covers = TradeMath.WhatTheAverageCovers(TradeMath.UnitBasis(rec, AveragePaid), 0.15f);
            Assert.Equal(1135 - 836, TradeMath.MadeOnAHandSale(rec, new[] { 1135 }, covers, null));
            Assert.Equal(484 - 278, TradeMath.MadeOnAHandSale(rec, new[] { 484 }, covers, null));
            Assert.Equal(5 * 1000 - 836 - 4 * 278, TradeMath.MadeOnAHandSale(rec, TradeMath.AtOnePrice(5, 1000), covers, null));
            Assert.Equal(5, rec.Count);
        }

        [Fact]
        public void A_hand_sale_counts_nothing_for_units_you_never_bought()
        {
            var rec = new PurchaseRecord { ItemId = "felt" };
            Buy(rec, 2, 600);
            Assert.Equal(2 * 400 - 600, TradeMath.MadeOnAHandSale(rec, TradeMath.AtOnePrice(4, 400), 345, null));
            Assert.Equal(0, TradeMath.MadeOnAHandSale(null, TradeMath.AtOnePrice(4, 400), 345, null));
            Assert.Equal(0, TradeMath.MadeOnAHandSale(rec, new int[0], 345, null));
        }

        [Theory]
        [InlineData(100, 115, 0.15f, true)]
        [InlineData(100, 114, 0.15f, false)]
        [InlineData(100, 100, 0f, true)]
        [InlineData(100, 99, 0f, false)]
        [InlineData(100, 200, 1f, true)]
        [InlineData(100, 199, 1f, false)]
        public void A_sale_clears_the_margin_only_at_or_above_the_marked_up_basis(
            int basis, int sellPrice, float margin, bool acceptable)
        {
            Assert.Equal(acceptable, TradeMath.ProfitAcceptable(basis, sellPrice, margin));
        }

        [Fact]
        public void With_no_basis_any_positive_price_clears_and_zero_does_not()
        {
            Assert.True(TradeMath.ProfitAcceptable(costBasis: 0, townSellPrice: 1, margin: 5f));
            Assert.False(TradeMath.ProfitAcceptable(costBasis: 0, townSellPrice: 0, margin: 0f));
            Assert.False(TradeMath.ProfitAcceptable(costBasis: 0, townSellPrice: -5, margin: 0f));
        }

        [Theory]
        [InlineData(100, 0.85f, 85f)]
        [InlineData(100, 1f, 100f)]
        [InlineData(0, 0.85f, 0f)]
        public void The_safety_factor_discounts_a_far_market_price(int far, float factor, float expected)
        {
            Assert.Equal(expected, TradeMath.Realizable(far, factor), 3);
        }

        [Theory]
        [InlineData(100, 115f, 0.15f, true)]
        [InlineData(100, 114f, 0.15f, false)]
        [InlineData(100, 100f, 0f, true)]
        [InlineData(0, 500f, 0f, false)]
        [InlineData(-5, 500f, 0f, false)]
        public void A_purchase_clears_only_when_the_discounted_resale_covers_the_markup(
            int buyPrice, float realizable, float margin, bool acceptable)
        {
            Assert.Equal(acceptable, TradeMath.BuyAcceptable(buyPrice, realizable, margin));
        }

        [Fact]
        public void A_free_good_is_never_bought_however_good_the_resale_looks()
        {
            Assert.False(TradeMath.BuyAcceptable(buyPrice: 0, realizable: float.MaxValue, margin: 0f));
        }

        [Theory]
        [InlineData(0f, 0.85f)]
        [InlineData(0.15f, 0.85f)]
        [InlineData(0.5f, 1f)]
        [InlineData(1f, 0.6f)]
        public void Anything_worth_buying_is_worth_selling_at_the_same_margin(float margin, float safety)
        {
            for (int buy = 1; buy <= 400; buy += 7)
            {
                for (int far = 1; far <= 2000; far += 37)
                {
                    float realizable = TradeMath.Realizable(far, safety);
                    if (!TradeMath.BuyAcceptable(buy, realizable, margin)) continue;

                    Assert.True(TradeMath.ProfitAcceptable(buy, (int)realizable + 1, margin),
                        $"buy {buy} cleared at margin {margin} but selling at {(int)realizable + 1} did not");
                }
            }
        }

        [Fact]
        public void A_stricter_margin_never_admits_a_purchase_a_looser_one_refused()
        {
            foreach (int buy in new[] { 1, 17, 100, 999 })
            {
                foreach (float realizable in new[] { 0f, 50f, 100f, 1500f })
                {
                    bool loose = TradeMath.BuyAcceptable(buy, realizable, 0.10f);
                    bool strict = TradeMath.BuyAcceptable(buy, realizable, 0.50f);
                    Assert.True(loose || !strict);
                }
            }
        }

        [Fact]
        public void A_stricter_margin_never_admits_a_sale_a_looser_one_refused()
        {
            foreach (int basis in new[] { 1, 17, 100, 999 })
            {
                foreach (int sell in new[] { 0, 50, 100, 1500 })
                {
                    bool loose = TradeMath.ProfitAcceptable(basis, sell, 0.10f);
                    bool strict = TradeMath.ProfitAcceptable(basis, sell, 0.50f);
                    Assert.True(loose || !strict);
                }
            }
        }

        [Fact]
        public void The_shipped_defaults_are_the_ones_the_rules_were_written_for()
        {
            var fresh = new Options();
            Assert.Equal(0, fresh.Language);
            Assert.Equal(0.15f, fresh.MinProfitMargin, 3);
            Assert.Equal(0.85f, fresh.ResaleSafetyFactor, 3);
            Assert.Equal(Options.PolicyBuySell, fresh.FoodPolicy);
            Assert.Equal(Options.PolicyBuySell, fresh.CraftingPolicy);
            Assert.Equal(Options.PolicyBuySell, fresh.LivestockPolicy);

            Assert.True(TradeMath.BuyAcceptable(100, TradeMath.Realizable(136, fresh.ResaleSafetyFactor), fresh.MinProfitMargin));
            Assert.False(TradeMath.BuyAcceptable(100, TradeMath.Realizable(135, fresh.ResaleSafetyFactor), fresh.MinProfitMargin));
        }

        [Fact]
        public void A_prohibitive_margin_refuses_every_purchase()
        {
            for (int buy = 1; buy <= 1000; buy += 13)
                Assert.False(TradeMath.BuyAcceptable(buy, buy * 10f, margin: 100f));
        }

        private static int WalkedOneByOne(int highest, Func<int, bool> holds)
        {
            int most = 0;
            while (most < highest && holds(most + 1)) most++;
            return most;
        }

        [Fact]
        public void The_halving_search_finds_what_walking_one_at_a_time_finds()
        {
            for (int highest = 0; highest <= 300; highest++)
                for (int threshold = 0; threshold <= highest + 1; threshold++)
                {
                    int stops = threshold;
                    Func<int, bool> holds = step => step <= stops;
                    Assert.Equal(WalkedOneByOne(highest, holds),
                                 TradeMath.MostThatHolds(highest, holds));
                }
        }

        [Fact]
        public void The_halving_search_never_asks_more_than_a_handful_of_times()
        {
            int asked = 0;
            int found = TradeMath.MostThatHolds(256, step => { asked++; return step <= 200; });
            Assert.Equal(200, found);
            Assert.True(asked <= 9, "asked " + asked + " times");
        }

        [Fact]
        public void Nothing_holds_when_the_first_step_already_fails()
        {
            Assert.Equal(0, TradeMath.MostThatHolds(50, step => false));
            Assert.Equal(50, TradeMath.MostThatHolds(50, step => true));
            Assert.Equal(0, TradeMath.MostThatHolds(0, step => true));
        }

        [Fact]
        public void The_halving_search_reaches_the_largest_whole_number_there_is()
        {
            Assert.Equal(int.MaxValue, TradeMath.MostThatHolds(int.MaxValue, step => step > 0));
            Assert.Equal(1000, TradeMath.MostThatHolds(int.MaxValue, step => step > 0 && step <= 1000));
        }

        [Fact]
        public void A_modifier_counts_as_unchanged_only_within_a_hair_of_the_neutral_one()
        {
            Assert.True(TradeMath.Unchanged(1f, 1f));
            Assert.True(TradeMath.Unchanged(1f, 1f + TradeMath.SameModifier / 2f));
            Assert.False(TradeMath.Unchanged(1f, 0.99f));
            Assert.False(TradeMath.Unchanged(1f, 1.01f));
        }

        [Fact]
        public void A_party_that_has_stopped_still_counts_as_walking()
        {
            TradeMath.SpeedsInEffect(0f, 0f, out float land, out float sea);
            Assert.Equal(TradeMath.WalkingPace, land);
            Assert.Equal(TradeMath.WalkingPace, sea);
        }

        [Fact]
        public void A_party_with_no_ships_sails_at_the_speed_it_walks()
        {
            TradeMath.SpeedsInEffect(6f, 0f, out float land, out float sea);
            Assert.Equal(6f, land);
            Assert.Equal(6f, sea);
        }

        [Fact]
        public void A_fleet_that_can_sail_keeps_its_own_speed()
        {
            TradeMath.SpeedsInEffect(6f, 9f, out float land, out float sea);
            Assert.Equal(6f, land);
            Assert.Equal(9f, sea);
        }

        [Fact]
        public void A_fleet_sails_between_its_average_and_its_slowest_ship()
        {
            Assert.Equal(5f, TradeMath.FleetSpeed(18f, 3, 4f));
            Assert.Equal(7f, TradeMath.FleetSpeed(21f, 3, 7f));
            Assert.Equal(0f, TradeMath.FleetSpeed(0f, 0, 0f));
        }

        [Fact]
        public void One_slow_ship_holds_the_whole_fleet_back()
        {
            float even = TradeMath.FleetSpeed(21f, 3, 7f);
            float dragging = TradeMath.FleetSpeed(21f, 3, 1f);
            Assert.True(dragging < even);
        }

        [Fact]
        public void A_journey_all_on_land_is_its_distance_at_the_land_speed()
        {
            Assert.Equal(2.4f, TradeMath.DaysAtSpeed(240f, 1f, 5f, 10f), 4);
        }

        [Fact]
        public void A_journey_all_at_sea_is_its_distance_at_the_sea_speed()
        {
            Assert.Equal(1.2f, TradeMath.DaysAtSpeed(240f, 0f, 5f, 10f), 4);
        }

        [Fact]
        public void A_journey_with_a_sea_leg_counts_each_leg_at_its_own_speed()
        {
            Assert.Equal(1.8f, TradeMath.DaysAtSpeed(240f, 0.5f, 5f, 10f), 4);
        }

        [Fact]
        public void A_party_rides_twenty_times_its_speed_in_a_game_day()
        {
            Assert.Equal(1.2f, TradeMath.HoursAPartyTakesToCoverItsSpeed);
            Assert.Equal(1f, TradeMath.DaysAtSpeed(100f, 1f, 5f, 5f), 4);
            Assert.Equal(1f, TradeMath.DaysAtBestSpeed(100f, 5f, 5f), 4);
            Assert.Equal(1f, TradeMath.EtaDays(100f, 5f), 4);
        }

        private const int Dawn = 2, Dusk = 22;

        private sealed class Sky : TradeMath.ISky
        {
            private readonly Func<int, double, (bool snowy, bool wet, double until)> _read;

            internal Sky(Func<int, double, (bool snowy, bool wet, double until)> read)
            {
                _read = read;
            }

            public void Read(int cell, double clockHours, out bool snowy, out bool wet, out double hoursToChange)
            {
                var said = _read(cell, clockHours);
                snowy = said.snowy;
                wet = said.wet;
                hoursToChange = said.until;
            }
        }

        private static float Walked(float start, float land, float sea, float pace, bool seaFirst, out float night)
        {
            night = 0f;
            double clock = seaFirst ? sea : 0d, left = land, step = 0.0005d;
            while (left > 1e-9)
            {
                double hour = ((start + clock) % 24d + 24d) % 24d;
                bool day = hour >= Dawn && hour < Dusk;
                double rate = day ? 1d : pace;
                double spent = Math.Min(step, left / rate);
                clock += spent;
                left -= spent * rate;
                if (!day) night += (float)spent;
            }
            return (float)(clock + (seaFirst ? 0d : sea));
        }

        [Fact]
        public void A_ride_check_weighs_the_time_taken_against_the_time_said()
        {
            Assert.Equal(0.1f, TradeMath.RideOffBy(10f, 11f), 4);
            Assert.Equal(-0.2f, TradeMath.RideOffBy(10f, 8f), 4);
            Assert.True(float.IsNaN(TradeMath.RideOffBy(0f, 8f)));
            var sorted = new List<float> { -0.1f, 0f, 0.1f, 0.3f };
            Assert.Equal(0.05f, TradeMath.Quantile(sorted, 0.5f), 4);
            Assert.Equal(-0.025f, TradeMath.Quantile(sorted, 0.25f), 4);
            Assert.Equal(0.3f, TradeMath.Quantile(sorted, 1f), 4);
            Assert.True(float.IsNaN(TradeMath.Quantile(new List<float>(), 0.5f)));
        }

        [Fact]
        public void A_ride_the_game_jumped_most_of_is_not_judged()
        {
            Assert.True(TradeMath.TheGameJumpedYou(60.34f, 13.64f));
            Assert.True(TradeMath.TheGameJumpedYou(60.34f, 0f));
            Assert.False(TradeMath.TheGameJumpedYou(24.10f, 24.06f));
            Assert.False(TradeMath.TheGameJumpedYou(120.9f, 104f));
            Assert.False(TradeMath.TheGameJumpedYou(0f, 0f));
            Assert.False(TradeMath.TheGameJumpedYou(float.NaN, 3f));
            Assert.False(TradeMath.TheGameJumpedYou(60f, float.NaN));
        }

        [Fact]
        public void A_buyer_is_ranked_on_what_it_pays_for_every_unit_its_purse_can_take()
        {
            Func<int, int> falling = u => 50 - u * 5;
            Assert.Equal(50L + 45L + 40L, TradeMath.WhatALadderPays(falling, 3, int.MaxValue));
            Assert.Equal(50L + 45L, TradeMath.WhatALadderPays(falling, 3, 100));
            Assert.Equal(0L, TradeMath.WhatALadderPays(falling, 3, 49));
            Assert.Equal(50L + 45L + 40L + 35L + 30L + 25L + 20L + 15L + 10L + 5L,
                         TradeMath.WhatALadderPays(falling, 20, int.MaxValue));
            Assert.Equal(0L, TradeMath.WhatALadderPays(null, 3, int.MaxValue));
            Assert.Equal(0L, TradeMath.WhatALadderPays(falling, 0, int.MaxValue));
        }

        [Fact]
        public void Every_log_line_reads_the_campaign_day_and_the_clock_and_says_when_it_is_night()
        {
            Assert.Equal("day 14 20:24".PadRight(TradeMath.GameClockWidth), TradeMath.GameClock(14, 20.4f, false));
            Assert.Equal("day 3 23:59 night".PadRight(TradeMath.GameClockWidth), TradeMath.GameClock(3, 23.9999f, true));
            Assert.Equal("day 0 00:00 night".PadRight(TradeMath.GameClockWidth), TradeMath.GameClock(0, 0f, true));
            Assert.Equal("day 7 00:00".PadRight(TradeMath.GameClockWidth), TradeMath.GameClock(7, float.NaN, false));
            Assert.Equal("day 7 00:00".PadRight(TradeMath.GameClockWidth), TradeMath.GameClock(7, -3f, false));
            Assert.Equal(TradeMath.GameClockWidth, TradeMath.NoGameClock.Length);
            Assert.Equal(TradeMath.GameClockWidth, TradeMath.GameClock(1234, 12.5f, true).Length);
        }

        [Fact]
        public void A_journey_of_no_distance_takes_no_days()
        {
            Assert.Equal(0f, TradeMath.DaysAtSpeed(0f, 1f, 5f, 10f));
            Assert.Equal(0f, TradeMath.DaysAtBestSpeed(0f, 5f, 10f));
        }

        [Fact]
        public void The_quick_estimate_never_says_a_journey_takes_longer_than_it_does()
        {
            foreach (float ratio in new[] { 0f, 0.25f, 0.5f, 0.75f, 1f })
                Assert.True(TradeMath.DaysAtBestSpeed(240f, 5f, 10f)
                            <= TradeMath.DaysAtSpeed(240f, ratio, 5f, 10f) + 1e-4f);
        }

        [Fact]
        public void A_landing_is_worth_its_units_at_the_price_of_one()
        {
            Assert.Equal(0, TradeMath.WorthOf(0, 50));
            Assert.Equal(0, TradeMath.WorthOf(10, 0));
            Assert.Equal(0, TradeMath.WorthOf(-3, 50));
            Assert.Equal(500, TradeMath.WorthOf(10, 50));
        }

        [Fact]
        public void A_landing_worth_more_than_a_number_can_hold_stops_at_the_top()
        {
            Assert.Equal(int.MaxValue, TradeMath.WorthOf(int.MaxValue, 2));
            Assert.Equal(int.MaxValue, TradeMath.ShelfAfterLanding(int.MaxValue, int.MaxValue));
            Assert.Equal(int.MaxValue, TradeMath.StockAfterLanding(int.MaxValue, 5));
        }

        [Fact]
        public void What_lands_is_added_to_what_the_market_already_holds()
        {
            Assert.Equal(1200, TradeMath.ShelfAfterLanding(1000, 200));
            Assert.Equal(1000, TradeMath.ShelfAfterLanding(1000, 0));
            Assert.Equal(0, TradeMath.ShelfAfterLanding(0, -400));
            Assert.Equal(36, TradeMath.StockAfterLanding(12, 24));
        }

        [Fact]
        public void A_landing_of_nothing_leaves_the_stock_where_it_was()
        {
            Assert.Equal(12, TradeMath.StockAfterLanding(12, 0));
            Assert.Equal(12, TradeMath.StockAfterLanding(12, -9));
        }

        [Fact]
        public void What_the_purses_on_the_road_will_take_comes_off_the_shelf_too()
        {
            Assert.Equal(26, TradeMath.StockAfterShift(12, 24, 10));
            Assert.Equal(36, TradeMath.StockAfterShift(12, 24, 0));
            Assert.Equal(36, TradeMath.StockAfterShift(12, 24, -10));
            Assert.Equal(0, TradeMath.StockAfterShift(12, 24, 900));
            Assert.Equal(int.MaxValue, TradeMath.StockAfterShift(int.MaxValue, 5, 0));
        }

        [Fact]
        public void A_moment_is_taken_up_to_the_quarter_day_so_what_lands_then_is_counted()
        {
            Assert.Equal(0.75f, TradeMath.UpToTheQuarterDay(0.75f));
            Assert.Equal(0.75f, TradeMath.UpToTheQuarterDay(0.6f));
            Assert.Equal(1f, TradeMath.UpToTheQuarterDay(0.8f));
            Assert.Equal(0.25f, TradeMath.UpToTheQuarterDay(0.01f));
            Assert.Equal(0f, TradeMath.UpToTheQuarterDay(0f));
            Assert.Equal(0f, TradeMath.UpToTheQuarterDay(-3f));
        }

        [Fact]
        public void What_lands_on_a_day_is_counted_by_the_moment_that_day_rounds_up_to()
        {
            var rng = new System.Random(9021);
            for (int round = 0; round < 20000; round++)
            {
                float days = (float)(rng.NextDouble() * 12d);
                Assert.True(TradeMath.LandsInTime(days, TradeMath.UpToTheQuarterDay(days)));
            }
        }

        [Fact]
        public void Days_are_read_back_as_hours()
        {
            Assert.Equal(24f, TradeMath.HoursOf(1f));
            Assert.Equal(6f, TradeMath.HoursOf(0.25f));
            Assert.Equal(0f, TradeMath.HoursOf(0f));
            Assert.Equal(0f, TradeMath.HoursOf(-2f));
        }

        [Fact]
        public void The_hold_is_filled_no_further_than_the_share_you_allow()
        {
            Assert.Equal(100f, TradeMath.RoomToFill(1000f, 900f, 1f));
            Assert.Equal(0f, TradeMath.RoomToFill(1000f, 900f, 0.9f));
            Assert.Equal(-400f, TradeMath.RoomToFill(1000f, 900f, 0.5f));
            Assert.Equal(100f, TradeMath.RoomToFill(1000f, 900f, 0f));
        }

        [Fact]
        public void The_next_daily_tick_is_read_off_the_last_run_and_falls_back_to_half_a_day()
        {
            Assert.Equal(0.7f, TradeMath.NextDailyTickIn(0.3d), 4);
            Assert.Equal(0.7f, TradeMath.NextDailyTickIn(1.3d), 4);
            Assert.Equal(1f, TradeMath.NextDailyTickIn(0d), 4);
            Assert.Equal(1f, TradeMath.NextDailyTickIn(1d), 4);
            Assert.Equal(TradeMath.TickTimeUnknown, TradeMath.NextDailyTickIn(2.5d), 4);
            Assert.Equal(TradeMath.TickTimeUnknown, TradeMath.NextDailyTickIn(-0.1d), 4);
            Assert.Equal(TradeMath.TickTimeUnknown, TradeMath.NextDailyTickIn(double.NaN), 4);
        }

        [Fact]
        public void A_town_uses_up_as_many_goods_a_day_as_its_budget_for_the_kind_buys_at_its_own_price()
        {
            Assert.Equal(400, TradeMath.WorthUsedUpADay(500f, 50, 40));
            Assert.Equal(0, TradeMath.WorthUsedUpADay(0f, 50, 40));
            Assert.Equal(0, TradeMath.WorthUsedUpADay(float.NaN, 50, 40));
            Assert.Equal(0, TradeMath.WorthUsedUpADay(500f, 0, 40));
            Assert.Equal(0, TradeMath.WorthUsedUpADay(500f, 50, 0));
            Assert.Equal(int.MaxValue, TradeMath.WorthUsedUpADay(float.MaxValue, 1, 1000));
        }

        [Fact]
        public void Goods_left_behind_for_want_of_room_count_only_as_far_as_the_gold_left_would_buy_them()
        {
            Assert.Equal(90f, TradeMath.WeightTheBudgetCanStillBuy(90f, 600, 600), 3);
            Assert.Equal(90f, TradeMath.WeightTheBudgetCanStillBuy(90f, 600, 5000), 3);
            Assert.Equal(30f, TradeMath.WeightTheBudgetCanStillBuy(90f, 600, 200), 3);
            Assert.Equal(0f, TradeMath.WeightTheBudgetCanStillBuy(90f, 600, 0), 3);
            Assert.Equal(0f, TradeMath.WeightTheBudgetCanStillBuy(0f, 600, 600), 3);
            Assert.Equal(0f, TradeMath.WeightTheBudgetCanStillBuy(90f, 0, 600), 3);
            Assert.Equal(0f, TradeMath.WeightTheBudgetCanStillBuy(float.NaN, 600, 600), 3);
        }

        [Fact]
        public void A_companion_learns_from_a_share_of_the_profit_and_from_nothing_when_it_is_off()
        {
            Assert.Equal(50f, TradeMath.PartyShareOfProfit(200, 0.25f));
            Assert.Equal(0f, TradeMath.PartyShareOfProfit(200, 0f));
            Assert.Equal(0f, TradeMath.PartyShareOfProfit(200, -1f));
            Assert.Equal(0f, TradeMath.PartyShareOfProfit(0, 0.25f));
            Assert.Equal(0f, TradeMath.PartyShareOfProfit(-200, 0.25f));
        }

        [Fact]
        public void Cargo_counts_only_when_it_arrives_before_you_do()
        {
            Assert.True(TradeMath.LandsInTime(1.5f, 2.4f));
            Assert.True(TradeMath.LandsInTime(2.4f, 2.4f));
            Assert.False(TradeMath.LandsInTime(3f, 2.4f));
            Assert.True(TradeMath.LandsInTime(0f, 0f));
        }

        [Fact]
        public void A_party_crawling_along_is_still_credited_with_a_walking_pace()
        {
            Assert.Equal(0f, TradeMath.EtaDays(0f, 4f));
            Assert.Equal(1.2f, TradeMath.EtaDays(120f, 5f), 4);
            Assert.Equal(TradeMath.EtaDays(120f, TradeMath.WalkingPace),
                         TradeMath.EtaDays(120f, 0f), 4);
        }

        [Fact]
        public void What_a_market_will_hold_is_what_lands_less_what_is_bought_off_it()
        {
            Assert.Equal(400, TradeMath.WorthShift(1000, 600));
            Assert.Equal(-600, TradeMath.WorthShift(0, 600));
            Assert.Equal(1000, TradeMath.WorthShift(1000, 0));
            Assert.Equal(1000, TradeMath.WorthShift(1000, -50));
        }

        [Fact]
        public void A_shelf_cannot_be_bought_down_past_half_of_what_is_on_it()
        {
            Assert.Equal(250, TradeMath.ShelfAfterLanding(500, TradeMath.WorthShift(0, 900)));
            Assert.Equal(250, TradeMath.ShelfAfterLanding(500, TradeMath.WorthShift(0, 400)));
            Assert.Equal(300, TradeMath.ShelfAfterLanding(500, TradeMath.WorthShift(0, 200)));
            Assert.Equal(0, TradeMath.ShelfAfterLanding(0, TradeMath.WorthShift(0, 900)));
        }

        [Fact]
        public void A_shelf_the_forecast_adds_to_is_left_where_the_landing_puts_it()
        {
            Assert.Equal(900, TradeMath.ShelfAfterLanding(500, TradeMath.WorthShift(400, 0)));
            Assert.Equal(500, TradeMath.ShelfAfterLanding(500, TradeMath.WorthShift(0, 0)));
            Assert.Equal(int.MaxValue, TradeMath.ShelfAfterLanding(int.MaxValue, int.MaxValue));
        }

        [Fact]
        public void A_move_bigger_than_the_forecast_said_counts_as_all_of_it_and_no_more()
        {
            Assert.True(TradeMath.HowMuchCameTrue(100, 100, out float right));
            Assert.Equal(1f, right);
            Assert.True(TradeMath.HowMuchCameTrue(100, 90, out float under));
            Assert.True(TradeMath.HowMuchCameTrue(100, 110, out float overBy));
            Assert.Equal(0.9f, under, 4);
            Assert.Equal(TradeMath.MostOfAMoveThatCounts, overBy);
            Assert.True(TradeMath.HowMuchCameTrue(-100, -150, out float bigger));
            Assert.Equal(TradeMath.MostOfAMoveThatCounts, bigger);
            Assert.True(TradeMath.HowMuchCameTrue(100, 250, out float wild));
            Assert.Equal(TradeMath.MostOfAMoveThatCounts, wild);
        }

        [Fact]
        public void One_wild_miss_cannot_speak_for_the_whole_forecast()
        {
            Assert.True(TradeMath.HowMuchCameTrue(-76, -2000, out float over));
            Assert.Equal(TradeMath.MostOfAMoveThatCounts, over);
            Assert.True(TradeMath.HowMuchCameTrue(100, -5000, out float against));
            Assert.Equal(TradeMath.LeastOfAMoveThatCounts, against);
            Assert.True(TradeMath.HowMuchCameTrue(-400, -200, out float half));
            Assert.Equal(0.5f, half, 4);
            Assert.True(TradeMath.HowMuchCameTrue(300, 0, out float none));
            Assert.Equal(0f, none);
            Assert.False(TradeMath.HowMuchCameTrue(0, 700, out _));
        }

        [Fact]
        public void What_came_true_counts_each_figure_by_the_size_of_what_it_said()
        {
            TradeMath.HowMuchCameTrue(1000, 500, out float big);
            TradeMath.HowMuchCameTrue(10, -2000, out float small);
            float share = TradeMath.ShareThatCameTrue(1010f, 1000f * big + 10f * small);
            Assert.Equal(490f / 1010f, share, 4);
            Assert.Equal(0f, TradeMath.ShareThatCameTrue(1010f, -300f));
            Assert.Equal(TradeMath.NoShareToGive, TradeMath.ShareThatCameTrue(0f, 0f));
            Assert.Equal(TradeMath.NoShareToGive, TradeMath.ShareThatCameTrue(1010f, float.NaN));
        }

        private static float BySize(params (int said, int moved)[] figures)
        {
            long weighed = 0L, matched = 0L;
            foreach (var (said, moved) in figures)
            {
                if (!TradeMath.HowMuchCameTrue(said, moved, out float share)) continue;
                weighed = TradeMath.AddedUp(weighed, TradeMath.SizeOf(said));
                matched = TradeMath.AddedUp(matched, TradeMath.SizedShareThatCameTrue(said, share));
            }
            return TradeMath.ShareBySize(weighed, matched);
        }

        [Fact]
        public void By_size_a_forecast_that_came_true_every_time_is_trusted_in_full()
        {
            Assert.Equal(1f, BySize((100, 100), (400, 400), (-50, -50)), 4);
        }

        [Fact]
        public void By_size_one_big_miss_counts_for_its_size_and_no_more()
        {
            float share = BySize((1000, 0), (100, 100), (100, 100), (100, 100));
            Assert.Equal(300f / 1300f, share, 4);
            Assert.True(share > 0.2f);
        }

        [Fact]
        public void By_size_no_figure_counts_for_more_than_it_said_either_way()
        {
            Assert.Equal(1f, BySize((100, 5000)), 4);
            Assert.Equal(1f, BySize((100, 110)), 4);
            Assert.Equal(0.5f, BySize((100, 100), (100, -5000), (100, 100), (100, 100)), 4);
            Assert.Equal(0f, BySize((100, -5000)));
        }

        [Fact]
        public void By_size_nothing_checked_says_nothing_and_a_huge_record_never_overflows()
        {
            Assert.Equal(TradeMath.NoShareToGive, BySize());
            Assert.Equal(TradeMath.NoShareToGive, BySize((0, 700)));
            Assert.Equal(long.MaxValue, TradeMath.AddedUp(long.MaxValue - 5L, 10L));
            Assert.Equal(long.MinValue, TradeMath.AddedUp(long.MinValue + 5L, -10L));
            Assert.Equal(2147483648L, TradeMath.SizeOf(int.MinValue));
            Assert.Equal(700L, TradeMath.SizeOf(-700));
        }

        [Fact]
        public void A_forecast_that_has_never_been_checked_is_taken_at_half()
        {
            Assert.Equal(0.5f, TradeMath.TrustBeforeAnyCheck);
            Assert.Equal(TradeMath.TrustBeforeAnyCheck, TradeMath.TrustInTheForecast(0L, 0.9f));
            Assert.Equal(TradeMath.TrustBeforeAnyCheck, TradeMath.TrustInTheForecast(-3L, 0.9f));
            Assert.Equal(TradeMath.TrustBeforeAnyCheck, TradeMath.TrustInTheForecast(15000L, TradeMath.NoShareToGive));
        }

        [Fact]
        public void A_forecast_that_keeps_missing_is_believed_less_and_less()
        {
            float few = TradeMath.TrustInTheForecast(600L, 0.3f);
            float many = TradeMath.TrustInTheForecast(240000L, 0.3f);
            Assert.True(few > many);
            Assert.True(many > 0.3f && many < 0.32f);
            Assert.True(TradeMath.TrustInTheForecast(240000L, 0f) < many);
            Assert.Equal(0.5f, TradeMath.TrustInTheForecast(900L, 0.5f), 4);
        }

        [Fact]
        public void A_forecast_that_keeps_coming_true_is_believed_more_and_more_but_never_past_full()
        {
            float few = TradeMath.TrustInTheForecast(600L, 1f);
            float many = TradeMath.TrustInTheForecast(240000L, 1f);
            Assert.True(few > TradeMath.TrustBeforeAnyCheck);
            Assert.True(many > few);
            Assert.Equal(0.75f, TradeMath.TrustInTheForecast(TradeMath.EnoughForecastWorth, 1f), 4);
            Assert.True(many > 0.95f && many < 1f);
            Assert.Equal(many, TradeMath.TrustInTheForecast(240000L, 1.7f), 4);
        }

        [Fact]
        public void A_landing_counts_in_full_well_before_you_arrive_in_part_near_it_and_not_at_all_well_after()
        {
            Assert.Equal(1f, TradeMath.ShareThatLands(0.75f, 1f));
            Assert.Equal(0.5f, TradeMath.ShareThatLands(1f, 1f), 4);
            Assert.Equal(0.75f, TradeMath.ShareThatLands(0.875f, 1f), 4);
            Assert.Equal(0f, TradeMath.ShareThatLands(1.25f, 1f));
            Assert.Equal(0f, TradeMath.ShareThatLands(3f, 1f));
            Assert.Equal(0f, TradeMath.ShareThatLands(float.NaN, 1f));
        }

        [Fact]
        public void On_a_short_ride_the_part_counted_narrows_to_half_the_ride_and_none_is_a_plain_test()
        {
            Assert.Equal(1f, TradeMath.ShareThatLands(0.125f, 0.25f));
            Assert.Equal(0.5f, TradeMath.ShareThatLands(0.25f, 0.25f), 4);
            Assert.Equal(0f, TradeMath.ShareThatLands(0.375f, 0.25f));
            Assert.Equal(1f, TradeMath.ShareThatLands(0f, 0.25f));
            Assert.Equal(1f, TradeMath.ShareThatLands(0f, 0f));
            Assert.Equal(0f, TradeMath.ShareThatLands(0.01f, 0f));
        }

        [Fact]
        public void A_landing_a_little_later_or_sooner_moves_its_share_only_a_little()
        {
            float hour = 1f / 24f;
            foreach (float horizon in new[] { 0.25f, 0.5f, 1f, 2.75f })
                for (float eta = 0f; eta < horizon + 1f; eta += hour)
                {
                    float jump = Math.Abs(TradeMath.ShareThatLands(eta + hour, horizon) -
                                          TradeMath.ShareThatLands(eta, horizon));
                    Assert.True(jump <= 4f * hour + 0.0001f);
                }
        }

        [Fact]
        public void What_is_on_its_way_is_counted_at_the_trust_it_has_earned()
        {
            Assert.Equal(500, TradeMath.WorthShiftTrusted(1000, 0.5f));
            Assert.Equal(-500, TradeMath.WorthShiftTrusted(-1000, 0.5f));
            Assert.Equal(1000, TradeMath.WorthShiftTrusted(1000, 1f));
            Assert.Equal(0, TradeMath.WorthShiftTrusted(1000, 0f));
            Assert.Equal(0, TradeMath.WorthShiftTrusted(0, 0.5f));
        }

        [Fact]
        public void A_few_small_forecasts_that_came_true_cannot_lift_the_trust_far()
        {
            float small = TradeMath.TrustInTheForecast(447L, 1f);
            Assert.True(small > TradeMath.TrustBeforeAnyCheck && small < 0.6f);
            Assert.True(TradeMath.TrustInTheForecast(25000L, 1f) > 0.9f);
            Assert.True(TradeMath.TrustInTheForecast(1249L, 0f) > 0.3f);
            Assert.True(TradeMath.TrustInTheForecast(25000L, 0f) < 0.1f);
        }

        [Fact]
        public void The_trust_in_a_forecast_never_overflows_however_much_it_has_judged()
        {
            Assert.Equal(1f, TradeMath.TrustInTheForecast(long.MaxValue, 1f), 4);
            Assert.Equal(0f, TradeMath.TrustInTheForecast(long.MaxValue, 0f), 4);
        }

        [Fact]
        public void A_forecast_that_has_been_missing_moves_a_shelf_less_than_one_that_has_not()
        {
            int wild = TradeMath.WorthShift(0, 8000);
            int held = TradeMath.WorthShiftTrusted(wild, TradeMath.TrustInTheForecast(240000L, 0.5f));
            Assert.True(held > wild);
            Assert.Equal(5000, TradeMath.ShelfAfterLanding(10000, wild));
            Assert.True(TradeMath.ShelfAfterLanding(10000, held) > 5000);
        }

        [Fact]
        public void A_market_has_to_beat_the_marked_town_by_a_clear_margin()
        {
            float marked = TradeMath.RateTheMarkHolds(500f, true);
            Assert.True(marked > 500f);
            Assert.False(TradeMath.RateTheMarkHolds(550f, false) > marked);
            Assert.True(TradeMath.RateTheMarkHolds(700f, false) > marked);
        }

        [Fact]
        public void A_town_that_is_not_marked_is_weighed_at_what_it_pays()
        {
            Assert.Equal(500f, TradeMath.RateTheMarkHolds(500f, false));
            Assert.Equal(0f, TradeMath.RateTheMarkHolds(0f, false));
        }

        [Fact]
        public void Villagers_sell_a_town_only_as_many_units_as_its_gold_can_pay_for()
        {
            Assert.Equal(10, TradeMath.WhatVillagersSell(10, 5000, 100));
            Assert.Equal(4, TradeMath.WhatVillagersSell(10, 450, 100));
            Assert.Equal(0, TradeMath.WhatVillagersSell(10, 99, 100));
            Assert.Equal(0, TradeMath.WhatVillagersSell(10, 0, 100));
            Assert.Equal(0, TradeMath.WhatVillagersSell(10, 5000, 0));
            Assert.Equal(0, TradeMath.WhatVillagersSell(0, 5000, 100));
        }

        [Fact]
        public void What_villagers_sold_is_the_gold_they_carry_out_of_the_town_over_what_they_carried_in()
        {
            Assert.Equal(840, TradeMath.WhatVillagersSoldFor(0, 840));
            Assert.Equal(300, TradeMath.WhatVillagersSoldFor(200, 500));
            Assert.Equal(0, TradeMath.WhatVillagersSoldFor(500, 500));
            Assert.Equal(0, TradeMath.WhatVillagersSoldFor(500, 0));
        }

        [Fact]
        public void Wet_ground_takes_three_tenths_of_what_riders_and_footmen_on_horses_add_to_the_pace_as_the_game_counts_it()
        {
            Assert.Equal(-0.09f, TradeMath.WetGroundStep(100, 100, 0, 0), 4);
            Assert.Equal(-0.045f, TradeMath.WetGroundStep(100, 0, 100, 100), 4);
            Assert.Equal(-0.054f, TradeMath.WetGroundStep(100, 50, 50, 20), 4);
            Assert.Equal(-0.0225f, TradeMath.WetGroundStep(100, 0, 100, 50), 4);
        }

        [Fact]
        public void A_party_all_on_foot_or_with_no_men_is_not_slowed_by_wet_ground()
        {
            Assert.Equal(0f, TradeMath.WetGroundStep(100, 0, 100, 0));
            Assert.Equal(0f, TradeMath.WetGroundStep(0, 0, 0, 0));
            Assert.Equal(0f, TradeMath.WetGroundStep(-5, 3, 3, 3));
            Assert.Equal(-0.09f, TradeMath.WetGroundStep(10, 40, 0, 0), 4);
        }

        [Fact]
        public void A_route_carries_only_as_many_units_as_fit_in_the_room_your_cargo_will_have()
        {
            Assert.Equal(32, TradeMath.UnitsThatFit(80f, 2.5f));
            Assert.Equal(1, TradeMath.UnitsThatFit(1.9f, 1f));
            Assert.Equal(0, TradeMath.UnitsThatFit(0.9f, 1f));
            Assert.Equal(0, TradeMath.UnitsThatFit(0f, 1f));
            Assert.Equal(0, TradeMath.UnitsThatFit(-5f, 1f));
            Assert.Equal(0, TradeMath.UnitsThatFit(float.NaN, 1f));
            Assert.Equal(int.MaxValue, TradeMath.UnitsThatFit(10f, 0f));
            Assert.Equal(int.MaxValue, TradeMath.UnitsThatFit(float.PositiveInfinity, 1f));
            Assert.Equal(int.MaxValue, TradeMath.UnitsThatFit(10f, float.NaN));
        }

        [Fact]
        public void A_marked_town_that_pays_nothing_holds_on_to_nothing()
        {
            Assert.Equal(0f, TradeMath.RateTheMarkHolds(0f, true));
            Assert.Equal(float.MaxValue, TradeMath.RateTheMarkHolds(float.MaxValue, true));
            Assert.True(TradeMath.RateTheMarkHolds(1f, false) > TradeMath.RateTheMarkHolds(0f, true));
        }

        [Fact]
        public void A_quantity_larger_than_the_shelf_leans_on_what_is_still_coming()
        {
            Assert.True(TradeMath.StillComing(60, 20));
            Assert.False(TradeMath.StillComing(20, 20));
            Assert.False(TradeMath.StillComing(5, 20));
            Assert.True(TradeMath.StillComing(1, 0));
            Assert.True(TradeMath.StillComing(1, -4));
        }

        [Fact]
        public void A_market_nobody_counted_the_stock_of_leans_on_nothing()
        {
            Assert.False(TradeMath.StillComing(999, int.MaxValue));
        }

        [Fact]
        public void What_happened_against_what_was_said_reads_over_as_positive_and_short_as_negative()
        {
            Assert.Equal(0, TradeMath.MissedBy(300, 300));
            Assert.Equal(60, TradeMath.MissedBy(300, 360));
            Assert.Equal(-60, TradeMath.MissedBy(300, 240));
            Assert.Equal(-300, TradeMath.MissedBy(300, 0));
            Assert.Equal(540, TradeMath.MissedBy(-300, 240));
        }

        [Fact]
        public void A_miss_never_runs_off_the_end_of_what_a_number_holds()
        {
            Assert.Equal(int.MaxValue, TradeMath.MissedBy(int.MinValue, int.MaxValue));
            Assert.Equal(int.MinValue, TradeMath.MissedBy(int.MaxValue, int.MinValue));
        }

        [Fact]
        public void How_far_off_a_figure_was_is_measured_against_the_size_of_what_it_said()
        {
            Assert.Equal(0.2f, TradeMath.OffByShare(300, 240), 4);
            Assert.Equal(0.2f, TradeMath.OffByShare(300, 360), 4);
            Assert.Equal(0f, TradeMath.OffByShare(300, 300), 4);
            Assert.Equal(1f, TradeMath.OffByShare(-300, 0), 4);
            Assert.Equal(2f, TradeMath.OffByShare(300, -300), 4);
        }

        [Fact]
        public void A_figure_that_said_nothing_would_move_gets_no_share_to_be_off_by()
        {
            Assert.Equal(TradeMath.NoShareToGive, TradeMath.OffByShare(0, 400));
            Assert.Equal(TradeMath.NoShareToGive, TradeMath.OffByShare(0, 0));
        }

        [Fact]
        public void An_average_over_nothing_is_nothing_rather_than_a_break()
        {
            Assert.Equal(0f, TradeMath.MeanOf(0f, 0), 4);
            Assert.Equal(0f, TradeMath.MeanOf(12f, 0), 4);
            Assert.Equal(4f, TradeMath.MeanOf(12f, 3), 4);
            Assert.Equal(0.25f, TradeMath.MeanOf(1f, 4), 4);
        }

        [Fact]
        public void The_days_to_a_market_are_read_to_the_nearest_quarter_day()
        {
            Assert.Equal(0f, TradeMath.ToTheQuarterDay(0f), 4);
            Assert.Equal(0f, TradeMath.ToTheQuarterDay(0.1f), 4);
            Assert.Equal(0.25f, TradeMath.ToTheQuarterDay(0.125f), 4);
            Assert.Equal(0.25f, TradeMath.ToTheQuarterDay(0.3f), 4);
            Assert.Equal(0.5f, TradeMath.ToTheQuarterDay(0.4f), 4);
            Assert.Equal(2.5f, TradeMath.ToTheQuarterDay(2.4f), 4);
            Assert.Equal(2.5f, TradeMath.ToTheQuarterDay(2.6f), 4);
            Assert.Equal(2.75f, TradeMath.ToTheQuarterDay(2.63f), 4);
            Assert.Equal(0f, TradeMath.ToTheQuarterDay(-3f), 4);
        }

        [Fact]
        public void A_ride_shorter_than_three_hours_is_still_a_ride_and_never_reads_as_no_time_at_all()
        {
            var rng = new System.Random(5517);
            for (int round = 0; round < 20000; round++)
            {
                float days = (float)(rng.NextDouble() * 0.125d);
                if (days <= 0f) continue;
                Assert.Equal(0f, TradeMath.ToTheQuarterDay(days), 4);
                Assert.Equal(TradeMath.HorizonStep, TradeMath.ARideToTheQuarterDay(days), 4);
            }
            Assert.Equal(TradeMath.HorizonStep, TradeMath.ARideToTheQuarterDay(float.Epsilon), 4);
            Assert.Equal(0f, TradeMath.ARideToTheQuarterDay(0f), 4);
            Assert.Equal(0f, TradeMath.ARideToTheQuarterDay(-3f), 4);
            Assert.Equal(0f, TradeMath.ARideToTheQuarterDay(float.NaN), 4);
            Assert.Equal(0f, TradeMath.ARideToTheQuarterDay(float.PositiveInfinity), 4);
            Assert.Equal(0.25f, TradeMath.ARideToTheQuarterDay(0.3f), 4);
            Assert.Equal(2.5f, TradeMath.ARideToTheQuarterDay(2.4f), 4);
        }

        [Fact]
        public void Two_trips_that_land_within_the_same_quarter_day_are_read_as_one_horizon()
        {
            Assert.Equal(TradeMath.ToTheQuarterDay(2.38f), TradeMath.ToTheQuarterDay(2.45f), 4);
            Assert.NotEqual(TradeMath.ToTheQuarterDay(2.3f), TradeMath.ToTheQuarterDay(2.45f));
        }

        [Fact]
        public void The_good_a_town_stocks_most_of_stands_for_what_a_workshop_of_that_kind_makes()
        {
            Assert.True(TradeMath.StandsBetter(5, 100, 0, 0));
            Assert.True(TradeMath.StandsBetter(5, 100, 3, 50));
            Assert.False(TradeMath.StandsBetter(2, 10, 3, 50));
            Assert.True(TradeMath.StandsBetter(3, 40, 3, 50));
            Assert.False(TradeMath.StandsBetter(3, 60, 3, 50));
        }

        [Fact]
        public void A_good_the_town_holds_none_of_never_stands_for_anything()
        {
            Assert.False(TradeMath.StandsBetter(0, 10, 0, 0));
            Assert.False(TradeMath.StandsBetter(-2, 10, 0, 0));
            Assert.False(TradeMath.StandsBetter(0, 10, 4, 90));
        }

        [Fact]
        public void A_promise_is_scored_on_the_share_of_it_the_market_still_pays()
        {
            Assert.Equal(1f, TradeMath.HeldShare(140, 140), 4);
            Assert.Equal(0.5f, TradeMath.HeldShare(140, 70), 4);
            Assert.Equal(1.25f, TradeMath.HeldShare(140, 175), 4);
            Assert.Equal(0f, TradeMath.HeldShare(140, 0), 4);
            Assert.Equal(0f, TradeMath.HeldShare(140, -9), 4);
        }

        [Fact]
        public void A_promise_with_no_price_behind_it_is_given_no_share_to_be_scored_on()
        {
            Assert.Equal(TradeMath.NoShareToGive, TradeMath.HeldShare(0, 140));
            Assert.Equal(TradeMath.NoShareToGive, TradeMath.HeldShare(-5, 140));
        }

        [Fact]
        public void A_promise_is_only_worth_scoring_while_you_arrived_near_when_it_said_you_would()
        {
            Assert.True(TradeMath.WorthScoring(2f, 2f));
            Assert.True(TradeMath.WorthScoring(2f, 3f));
            Assert.False(TradeMath.WorthScoring(2f, 3.01f));
            Assert.False(TradeMath.WorthScoring(2f, 5f));
            Assert.True(TradeMath.WorthScoring(0f, 1f));
            Assert.False(TradeMath.WorthScoring(0f, 1.5f));
            Assert.True(TradeMath.WorthScoring(-3f, 0.5f));
        }

        [Fact]
        public void A_forecast_is_judged_only_once_half_its_time_has_passed()
        {
            Assert.True(TradeMath.TooSoonToJudge(1.8f, 0f));
            Assert.True(TradeMath.TooSoonToJudge(1.8f, 0.2f));
            Assert.True(TradeMath.TooSoonToJudge(1.8f, 0.89f));
            Assert.False(TradeMath.TooSoonToJudge(1.8f, 0.9f));
            Assert.False(TradeMath.TooSoonToJudge(1.8f, 1.8f));
            Assert.False(TradeMath.TooSoonToJudge(1.8f, 4.6f));
        }

        [Fact]
        public void A_forecast_for_no_time_at_all_is_never_too_soon_to_judge()
        {
            Assert.False(TradeMath.TooSoonToJudge(0f, 0f));
            Assert.False(TradeMath.TooSoonToJudge(-2f, 0f));
            Assert.False(TradeMath.TooSoonToJudge(float.NaN, 0f));
            Assert.True(TradeMath.TooSoonToJudge(float.PositiveInfinity, 1000f));
        }

        [Fact]
        public void The_time_a_forecast_must_wait_is_half_of_the_time_it_was_for()
        {
            Assert.Equal(0.5f, TradeMath.SoonestAForecastIsJudged);
            for (float within = 0.1f; within < 6f; within += 0.37f)
            {
                Assert.True(TradeMath.TooSoonToJudge(within, within * 0.49f));
                Assert.False(TradeMath.TooSoonToJudge(within, within * 0.51f));
                Assert.True(TradeMath.WorthScoring(within, within * 0.51f));
            }
        }

        [Fact]
        public void What_you_put_into_a_market_is_worth_its_units_at_the_good_s_own_value()
        {
            Assert.Equal(960, TradeMath.YourOwnWorth(32, 30));
            Assert.Equal(-960, TradeMath.YourOwnWorth(-32, 30));
            Assert.Equal(0, TradeMath.YourOwnWorth(0, 30));
            Assert.Equal(0, TradeMath.YourOwnWorth(5, 0));
            Assert.Equal(0, TradeMath.YourOwnWorth(5, -10));
            Assert.Equal(int.MaxValue, TradeMath.YourOwnWorth(int.MaxValue, 7));
            Assert.Equal(int.MinValue, TradeMath.YourOwnWorth(int.MinValue, 7));
        }

        [Fact]
        public void Your_own_trades_add_up_without_ever_wrapping_round()
        {
            Assert.Equal(-12, TradeMath.AddedUp(-32, 20));
            Assert.Equal(int.MaxValue, TradeMath.AddedUp(int.MaxValue, 1));
            Assert.Equal(int.MinValue, TradeMath.AddedUp(int.MinValue, -1));
            Assert.Equal(0, TradeMath.AddedUp(0, 0));
        }

        [Fact]
        public void What_moved_leaves_out_what_you_moved_yourself()
        {
            Assert.Equal(0, TradeMath.WithoutYours(-32, -32));
            Assert.Equal(-6, TradeMath.WithoutYours(-38, -32));
            Assert.Equal(10, TradeMath.WithoutYours(50, 40));
            Assert.Equal(25, TradeMath.WithoutYours(25, 0));
            Assert.Equal(int.MaxValue, TradeMath.WithoutYours(int.MaxValue, -5));
            Assert.Equal(int.MinValue, TradeMath.WithoutYours(int.MinValue, 5));
        }

        [Fact]
        public void Every_confidence_falls_in_one_band_and_a_dearer_one_never_falls_lower()
        {
            var seen = new System.Collections.Generic.HashSet<int>();
            int last = 0;
            for (int step = 0; step <= 100; step++)
            {
                int band = TradeMath.BandOf(step / 100f);
                Assert.InRange(band, 0, TradeMath.Bands - 1);
                Assert.True(band >= last);
                last = band;
                seen.Add(band);
            }
            Assert.Equal(TradeMath.Bands, seen.Count);
            Assert.Equal(0, TradeMath.BandOf(0.24f));
            Assert.Equal(1, TradeMath.BandOf(0.25f));
            Assert.Equal(2, TradeMath.BandOf(0.5f));
            Assert.Equal(3, TradeMath.BandOf(0.75f));
            Assert.Equal(3, TradeMath.BandOf(1f));
        }

        [Fact]
        public void Time_since_a_figure_was_written_down_is_counted_in_days_and_never_backwards()
        {
            Assert.Equal(1f, TradeMath.DaysSince(24f, 48f), 4);
            Assert.Equal(0.5f, TradeMath.DaysSince(0f, 12f), 4);
            Assert.Equal(0f, TradeMath.DaysSince(48f, 24f), 4);
            Assert.Equal(0f, TradeMath.DaysSince(48f, 48f), 4);
        }

        [Fact]
        public void A_number_that_is_not_a_number_is_read_as_the_value_asked_for_instead()
        {
            Assert.Equal(7f, TradeMath.Finite(float.NaN, 7f));
            Assert.Equal(7f, TradeMath.Finite(float.PositiveInfinity, 7f));
            Assert.Equal(7f, TradeMath.Finite(float.NegativeInfinity, 7f));
            Assert.Equal(3.5f, TradeMath.Finite(3.5f, 7f));
            Assert.Equal(0f, TradeMath.Finite(0f, 7f));
        }

        [Fact]
        public void A_distance_the_game_cannot_work_out_reads_as_far_away_rather_than_next_door()
        {
            Assert.Equal(TradeMath.FurthestThereIs, TradeMath.DaysAtSpeed(float.NaN, 1f, 5f, 5f));
            Assert.Equal(TradeMath.FurthestThereIs, TradeMath.DaysAtSpeed(100f, float.NaN, 5f, 5f));
            Assert.Equal(TradeMath.FurthestThereIs, TradeMath.DaysAtBestSpeed(float.NaN, 5f, 5f));
            Assert.Equal(TradeMath.FurthestThereIs, TradeMath.EtaDays(float.NaN, 5f));
            Assert.Equal(100f / TradeMath.WalkingPace * TradeMath.HoursAPartyTakesToCoverItsSpeed / 24f,
                         TradeMath.EtaDays(100f, float.NaN), 5);
        }

        [Fact]
        public void A_travel_time_the_game_can_work_out_is_left_exactly_as_it_was()
        {
            float hours = TradeMath.HoursAPartyTakesToCoverItsSpeed;
            Assert.Equal(120f / 5f * hours / 24f, TradeMath.DaysAtSpeed(120f, 1f, 5f, 9f), 5);
            Assert.Equal(120f / 9f * hours / 24f, TradeMath.DaysAtBestSpeed(120f, 5f, 9f), 5);
            Assert.Equal(120f / 5f * hours / 24f, TradeMath.EtaDays(120f, 5f), 5);
            Assert.Equal(0f, TradeMath.DaysAtSpeed(0f, 1f, 5f, 5f));
            Assert.Equal(0f, TradeMath.EtaDays(-5f, 5f));
        }

        [Fact]
        public void A_window_a_price_or_a_run_that_is_not_a_number_falls_back_to_the_safe_reading()
        {
            Assert.Equal(0f, TradeMath.ToTheQuarterDay(float.NaN));
            Assert.Equal(0f, TradeMath.ToTheQuarterDay(float.PositiveInfinity));
            Assert.Equal(TradeMath.TickTimeUnknown, TradeMath.NextDailyTickIn(double.NaN));
            Assert.Equal(TradeMath.TickTimeUnknown, TradeMath.NextDailyTickIn(double.PositiveInfinity));
            Assert.Equal(0f, TradeMath.WhatACaravanThinksAKindIsWorth(1f, float.NaN, 0, 4f, 50f, 1f, 1f, false, false));
            Assert.Equal(0f, TradeMath.MeanOf(float.NaN, 4));
            Assert.Equal(0f, TradeMath.DaysSince(float.PositiveInfinity, float.PositiveInfinity));
            Assert.Equal(0f, TradeMath.Realizable(100, float.NaN));
            Assert.Equal(0f, TradeMath.FleetSpeed(float.NaN, 2, 5f));
        }

        [Fact]
        public void Every_travel_rule_hands_back_a_real_number_whatever_it_is_handed()
        {
            float[] odd = { float.NaN, float.PositiveInfinity, float.NegativeInfinity,
                            float.MaxValue, float.MinValue, 0f, -1f, 1f };
            foreach (float a in odd)
                foreach (float b in odd)
                {
                    Assert.False(float.IsNaN(TradeMath.DaysAtSpeed(a, b, a, b)));
                    Assert.False(float.IsInfinity(TradeMath.DaysAtSpeed(a, b, a, b)));
                    Assert.False(float.IsNaN(TradeMath.DaysAtBestSpeed(a, a, b)));
                    Assert.False(float.IsInfinity(TradeMath.DaysAtBestSpeed(a, a, b)));
                    Assert.False(float.IsNaN(TradeMath.EtaDays(a, b)));
                    Assert.False(float.IsInfinity(TradeMath.EtaDays(a, b)));
                    Assert.False(float.IsNaN(TradeMath.ToTheQuarterDay(a)));
                    Assert.False(float.IsInfinity(TradeMath.ToTheQuarterDay(a)));
                    Assert.False(float.IsNaN(TradeMath.NextDailyTickIn(a)));
                    Assert.False(float.IsNaN(TradeMath.DaysSince(a, b)));
                    Assert.False(float.IsNaN(TradeMath.WhatACaravanThinksAKindIsWorth(a, b, 0, a, b, 1f, 1f, false, false)));
                    Assert.False(float.IsNaN(TradeMath.ACaravansRoomFactor(a, 1000)));
                    Assert.False(float.IsNaN(TradeMath.MeanOf(a, 3)));
                }
        }

        [Fact]
        public void A_tolerance_of_one_pays_no_more_than_the_cheapest_ever_seen()
        {
            Assert.Equal(110, TradeMath.MostToPayOverTheCheapest(110, 1f));
        }

        [Fact]
        public void A_quarter_over_the_cheapest_is_what_the_shipped_tolerance_allows()
        {
            Assert.Equal(137, TradeMath.MostToPayOverTheCheapest(110, 1.25f));
            Assert.Equal(500, TradeMath.MostToPayOverTheCheapest(400, 1.25f));
        }

        [Fact]
        public void A_party_short_of_its_days_of_food_may_pay_up_to_half_again_the_cheapest_price()
        {
            Assert.Equal(1.5f, TradeMath.ShortFoodTolerance);
            Assert.Equal(15, TradeMath.MostToPayOverTheCheapest(10, TradeMath.ShortFoodTolerance));
            Assert.True(TradeMath.ShortFoodTolerance < TradeMath.HungryFoodTolerance);
        }

        [Fact]
        public void A_party_short_of_a_day_of_food_may_pay_up_to_twice_the_cheapest_price()
        {
            Assert.Equal(2f, TradeMath.HungryFoodTolerance);
            Assert.Equal(220, TradeMath.MostToPayOverTheCheapest(110, TradeMath.HungryFoodTolerance));
        }

        [Fact]
        public void Only_the_food_short_of_one_day_is_bought_above_the_cheapest_price()
        {
            Assert.Equal(7, TradeMath.FoodShortOfADay(3, 10f, 0));
            Assert.Equal(10, TradeMath.FoodShortOfADay(0, 10f, 0));
            Assert.Equal(10, TradeMath.FoodShortOfADay(-4, 10f, 0));
            Assert.Equal(0, TradeMath.FoodShortOfADay(10, 10f, 0));
            Assert.Equal(0, TradeMath.FoodShortOfADay(25, 10f, 0));
            Assert.Equal(0, TradeMath.FoodShortOfADay(0, 0f, 0));
        }

        [Fact]
        public void A_tolerance_below_one_never_pays_less_than_the_cheapest()
        {
            Assert.Equal(110, TradeMath.MostToPayOverTheCheapest(110, 0.5f));
            Assert.Equal(110, TradeMath.MostToPayOverTheCheapest(110, 0f));
            Assert.Equal(110, TradeMath.MostToPayOverTheCheapest(110, -3f));
        }

        [Fact]
        public void A_cheapest_of_nothing_is_no_ceiling_at_all()
        {
            Assert.Equal(0, TradeMath.MostToPayOverTheCheapest(0, 1.25f));
            Assert.Equal(0, TradeMath.MostToPayOverTheCheapest(-40, 1.25f));
        }

        [Fact]
        public void A_tolerance_that_is_not_a_number_falls_back_to_the_cheapest()
        {
            Assert.Equal(110, TradeMath.MostToPayOverTheCheapest(110, float.NaN));
        }

        [Fact]
        public void The_ceiling_never_overflows_however_large_the_tolerance()
        {
            Assert.Equal(int.MaxValue,
                         TradeMath.MostToPayOverTheCheapest(int.MaxValue, float.PositiveInfinity));
            Assert.Equal(int.MaxValue, TradeMath.MostToPayOverTheCheapest(int.MaxValue, 1000f));
        }

        [Fact]
        public void The_ceiling_never_falls_below_the_cheapest_at_any_tolerance()
        {
            var roll = new System.Random(5518);
            for (int i = 0; i < 20000; i++)
            {
                int cheapest = roll.Next(1, 50000);
                float tolerance = (float)(roll.NextDouble() * 4.0);
                int ceiling = TradeMath.MostToPayOverTheCheapest(cheapest, tolerance);
                Assert.True(ceiling >= cheapest);
                if (tolerance > 1f) Assert.True(ceiling <= (long)cheapest * 4L + 1L);
            }
        }

        [Fact]
        public void A_ride_longer_than_any_on_the_map_is_out_of_reach()
        {
            Assert.False(TradeMath.OutOfReach(0f));
            Assert.False(TradeMath.OutOfReach(999f));
            Assert.True(TradeMath.OutOfReach(TradeMath.LongerThanAnyRide));
            Assert.True(TradeMath.OutOfReach(float.MaxValue));
            Assert.True(TradeMath.OutOfReach(float.NaN));
            Assert.True(TradeMath.OutOfReach(float.PositiveInfinity));
            Assert.True(TradeMath.DaysAtSpeed(float.MaxValue, 1f, 4.8f, 4.8f) == TradeMath.FurthestThereIs);
            Assert.True(TradeMath.DaysAtBestSpeed(float.MaxValue, 4.8f, 4.8f) == TradeMath.FurthestThereIs);
            Assert.True(TradeMath.DaysAtSpeed(240f, 1f, 10f, 10f) ==
                        240f / 10f * TradeMath.HoursAPartyTakesToCoverItsSpeed / 24f);
        }

        [Fact]
        public void A_forecast_far_above_the_live_price_is_held_to_the_cap()
        {
            Assert.Equal(150, TradeMath.ForecastWithin(100, 900));
            Assert.Equal(120, TradeMath.ForecastWithin(100, 120));
        }

        [Fact]
        public void A_forecast_far_below_the_live_price_is_held_to_the_cap()
        {
            Assert.Equal(58, TradeMath.ForecastWithin(117, 15));
            Assert.Equal(80, TradeMath.ForecastWithin(100, 80));
            Assert.Equal(15, TradeMath.ForecastWithin(0, 15));
        }

        [Fact]
        public void A_price_the_forecast_did_not_move_is_left_exactly_where_it_was()
        {
            foreach (int price in new[] { 1, 2, 3, 7, 99, 100, 101, 5000 })
                Assert.Equal(price, TradeMath.ForecastWithin(price, price));
            foreach (int forecast in new[] { 1, 20, 49, 50, 51, 149, 150, 151, 900 })
            {
                int held = TradeMath.ForecastWithin(100, forecast);
                Assert.Equal(held, TradeMath.ForecastWithin(100, held));
            }
        }

        private static int Flooded(int shift) => Math.Max(1, 100 - shift / 10);

        private static int Drained(int shift) => Math.Max(1, 100 - shift / 5);

        [Fact]
        public void A_landing_that_keeps_the_first_unit_within_reach_is_left_whole()
        {
            Assert.Equal(300, TradeMath.LandingWithinReach(100, 300, Flooded(300), Flooded));
            Assert.Equal(500, TradeMath.LandingWithinReach(100, 500, Flooded(500), Flooded));
            Assert.Equal(-250, TradeMath.LandingWithinReach(100, -250, Drained(-250), Drained));
            Assert.Equal(0, TradeMath.LandingWithinReach(100, 0, 900, Flooded));
        }

        [Fact]
        public void A_landing_that_would_move_the_first_unit_too_far_is_held_to_the_most_that_keeps_it_within_reach()
        {
            int flood = TradeMath.LandingWithinReach(100, 5000, Flooded(5000), Flooded);
            Assert.Equal(509, flood);
            Assert.Equal(50, Flooded(flood));
            Assert.Equal(49, Flooded(flood + 1));

            int drain = TradeMath.LandingWithinReach(100, -4000, Drained(-4000), Drained);
            Assert.Equal(-254, drain);
            Assert.Equal(150, Drained(drain));
            Assert.Equal(151, Drained(drain - 1));
        }

        [Fact]
        public void Every_landing_too_far_the_same_way_is_held_to_the_same_most()
        {
            foreach (int landed in new[] { 510, 600, 1000, 5000, 100000, int.MaxValue })
                Assert.Equal(509, TradeMath.LandingWithinReach(100, landed, Flooded(landed), Flooded));
            foreach (int landed in new[] { -255, -300, -4000, -100000, int.MinValue })
                Assert.Equal(-254, TradeMath.LandingWithinReach(100, landed, Drained(landed), Drained));
        }

        [Fact]
        public void A_held_landing_never_reaches_further_than_the_landing_itself()
        {
            Assert.Equal(300, TradeMath.NoFurtherThan(300, 509));
            Assert.Equal(509, TradeMath.NoFurtherThan(5000, 509));
            Assert.Equal(-100, TradeMath.NoFurtherThan(-100, -254));
            Assert.Equal(-254, TradeMath.NoFurtherThan(-4000, -254));
            Assert.Equal(0, TradeMath.NoFurtherThan(700, 0));
            Assert.Equal(0, TradeMath.NoFurtherThan(-700, 0));
        }

        [Fact]
        public void A_caravan_sells_nothing_where_a_kind_sells_below_its_limit_against_the_average()
        {
            Assert.Equal(0, TradeMath.WhatACaravanUnloads(100, 1.0f, 1.0f, 0.8f, 0, 1000f, 100, 100, false, false));
            Assert.Equal(0, TradeMath.WhatACaravanUnloads(100, 0.8f, 1.0f, 0.8f, 0, 1000f, 100, 100, false, false));
            Assert.Equal(0, TradeMath.WhatACaravanUnloads(100, 1.2f, 1.2f, 1.0f, 0, 1000f, 100, 100, false, false));
        }

        [Fact]
        public void A_caravan_laden_with_a_kind_sells_it_even_where_it_fetches_no_more_than_usual()
        {
            Assert.Equal(12, TradeMath.WhatACaravanUnloads(100, 1.0f, 1.0f, 0.8f, 5000, 1000f, 100, 100, false, false));
            Assert.Equal(5, TradeMath.WhatACaravanUnloads(100, 1.0f, 1.0f, 0.8f, 1250, 1000f, 100, 100, false, false));
            Assert.Equal(4, TradeMath.WhatACaravanUnloads(100, 0.8f, 1.0f, 0.8f, 5000, 1000f, 100, 100, false, false));
            Assert.Equal(0.4f, TradeMath.WhatHoldingAKindTakesOff(9000), 4);
            Assert.Equal(0f, TradeMath.WhatHoldingAKindTakesOff(0));
        }

        [Fact]
        public void A_convoy_sells_five_thirds_of_what_a_caravan_does_and_haul_animals_half_again_as_much()
        {
            Assert.Equal(6, TradeMath.WhatACaravanUnloads(100, 1.2f, 1.0f, 0.8f, 0, 1000f, 100, 100, false, false));
            Assert.Equal(10, TradeMath.WhatACaravanUnloads(100, 1.2f, 1.0f, 0.8f, 0, 1000f, 100, 100, true, false));
            Assert.Equal(9, TradeMath.WhatACaravanUnloads(100, 1.2f, 1.0f, 0.8f, 0, 1000f, 100, 100, false, true));
        }

        [Fact]
        public void A_caravan_unloads_no_more_than_it_carries_and_reads_nothing_it_cannot()
        {
            Assert.Equal(5, TradeMath.WhatACaravanUnloads(5, 1.5f, 1.0f, 0.8f, 0, 1000f, 100, 100, false, false));
            Assert.Equal(1, TradeMath.WhatACaravanUnloads(100, 1.2f, 1.0f, 0.8f, 0, 0f, 100, 100, false, false));
            Assert.Equal(0, TradeMath.WhatACaravanUnloads(0, 2.0f, 1.0f, 0.8f, 0, 1000f, 100, 100, false, false));
            Assert.Equal(0, TradeMath.WhatACaravanUnloads(100, 2.0f, 1.0f, 0.8f, 0, 1000f, 100, 0, false, false));
            Assert.Equal(0, TradeMath.WhatACaravanUnloads(100, float.NaN, 1.0f, 0.8f, 0, 1000f, 100, 100, false, false));
            Assert.Equal(0, TradeMath.WhatACaravanUnloads(100, 1.2f, float.NaN, 0.8f, 0, 1000f, 100, 100, false, false));
            Assert.Equal(0, TradeMath.WhatACaravanUnloads(100, 1.2f, 0f, 0.8f, 0, 1000f, 100, 100, false, false));
        }

        [Fact]
        public void A_caravan_sells_off_the_animals_it_drives_past_three_for_every_five_men()
        {
            Assert.Equal(4, TradeMath.AnimalsACaravanSellsOff(10, 10));
            Assert.Equal(1, TradeMath.AnimalsACaravanSellsOff(7, 10));
            Assert.Equal(0, TradeMath.AnimalsACaravanSellsOff(6, 10));
            Assert.Equal(0, TradeMath.AnimalsACaravanSellsOff(2, 10));
        }

        [Fact]
        public void A_caravan_wants_a_kind_by_how_far_under_the_average_it_sells()
        {
            float budget = TradeMath.ACaravansBudgetFactor(10000), room = TradeMath.ACaravansRoomFactor(0f, 1000);
            Assert.Equal(23.5714f, TradeMath.WhatACaravanThinksAKindIsWorth(0.7f, 1f, 0, 4f, 50f, budget, room, false, false), 3);
            Assert.Equal(25.9286f, TradeMath.WhatACaravanThinksAKindIsWorth(0.7f, 1f, 0, 4f, 50f, budget, room, true, false), 3);
            Assert.Equal(35.3571f, TradeMath.WhatACaravanThinksAKindIsWorth(0.7f, 1f, 0, 4f, 50f, budget, room, false, true), 3);
            Assert.Equal(132f, TradeMath.WhatACaravanThinksAKindIsWorth(0.5f, 1f, 0, 9f, 200f, budget, room, false, false), 3);
            Assert.Equal(0f, TradeMath.WhatACaravanThinksAKindIsWorth(1f, 1f, 0, 4f, 50f, budget, room, false, false));
            Assert.Equal(0f, TradeMath.WhatACaravanThinksAKindIsWorth(0.7f, 1f, 5000, 4f, 50f, budget, room, false, false));
            Assert.Equal(0f, TradeMath.WhatACaravanThinksAKindIsWorth(float.NaN, 1f, 0, 4f, 50f, budget, room, false, false));
        }

        [Fact]
        public void A_caravan_wants_more_with_a_fuller_purse_and_less_with_a_fuller_cargo()
        {
            Assert.Equal(0.1f, TradeMath.ACaravansBudgetFactor(0), 4);
            Assert.Equal(0.6f, TradeMath.ACaravansBudgetFactor(2500), 4);
            Assert.Equal(1.1f, TradeMath.ACaravansBudgetFactor(5000), 4);
            Assert.Equal(1.1f, TradeMath.ACaravansBudgetFactor(20000), 4);
            Assert.Equal(1.1f, TradeMath.ACaravansRoomFactor(0f, 1000), 4);
            Assert.Equal(0.6504f, TradeMath.ACaravansRoomFactor(500f, 1000), 3);
            Assert.Equal(0.1f, TradeMath.ACaravansRoomFactor(5000f, 1000), 4);
            Assert.Equal(1.1f, TradeMath.ACaravansRoomFactor(float.NaN, 1000), 4);
        }

        [Fact]
        public void A_caravan_spends_at_most_half_its_purse_half_again_what_a_kind_is_worth_and_the_most_on_one_kind()
        {
            Assert.Equal(1500, TradeMath.WhatACaravanSpendsOnAKind(10000, 2000f, 1500));
            Assert.Equal(1000, TradeMath.WhatACaravanSpendsOnAKind(2000, 2000f, 1500));
            Assert.Equal(600, TradeMath.WhatACaravanSpendsOnAKind(10000, 400f, 1500));
            Assert.Equal(0, TradeMath.WhatACaravanSpendsOnAKind(10000, 6.9f, 1500));
            Assert.Equal(0, TradeMath.WhatACaravanSpendsOnAKind(0, 2000f, 1500));
            Assert.Equal(0, TradeMath.WhatACaravanSpendsOnAKind(10000, float.NaN, 1500));
            Assert.Equal(0, TradeMath.WhatACaravanSpendsOnAKind(10000, 2000f, 0));
        }

        [Fact]
        public void A_caravan_takes_what_it_spends_for_within_the_shelf_its_limit_and_its_cargo()
        {
            Assert.Equal(30, TradeMath.WhatACaravanTakesOfAKind(1500, 50, 100, 300, 1f, 0f, 1000, false));
            Assert.Equal(20, TradeMath.WhatACaravanTakesOfAKind(1500, 50, 20, 300, 1f, 0f, 1000, false));
            Assert.Equal(300, TradeMath.WhatACaravanTakesOfAKind(1500, 2, 1000, 300, 1f, 0f, 1000, false));
            Assert.Equal(10, TradeMath.WhatACaravanTakesOfAKind(1500, 50, 100, 300, 10f, 800f, 1000, false));
            Assert.Equal(30, TradeMath.WhatACaravanTakesOfAKind(1500, 50, 100, 300, 10f, 800f, 1000, true));
            Assert.Equal(0, TradeMath.WhatACaravanTakesOfAKind(1500, 50, 100, 300, 10f, 950f, 1000, false));
            Assert.Equal(0, TradeMath.WhatACaravanTakesOfAKind(0, 50, 100, 300, 1f, 0f, 1000, false));
            Assert.Equal(0, TradeMath.WhatACaravanTakesOfAKind(1500, 0, 100, 300, 1f, 0f, 1000, false));
            Assert.Equal(0, TradeMath.WhatACaravanTakesOfAKind(1500, 50, 100, -3, 1f, 0f, 1000, false));
        }

        [Fact]
        public void A_shelf_holding_enough_units_counts_whatever_a_unit_costs()
        {
            Assert.True(TradeMath.EnoughOnTheShelf(10, 19, 10, 500));
            Assert.True(TradeMath.EnoughOnTheShelf(47, 19, 10, 500));
            Assert.False(TradeMath.EnoughOnTheShelf(9, 19, 10, 500));
        }

        [Fact]
        public void A_shelf_short_on_units_still_counts_when_what_it_holds_is_worth_enough()
        {
            Assert.True(TradeMath.EnoughOnTheShelf(2, 250, 10, 500));
            Assert.True(TradeMath.EnoughOnTheShelf(2, 290, 10, 500));
            Assert.True(TradeMath.EnoughOnTheShelf(5, 100, 10, 500));
            Assert.False(TradeMath.EnoughOnTheShelf(1, 250, 10, 500));
            Assert.False(TradeMath.EnoughOnTheShelf(9, 25, 10, 500));
        }

        [Fact]
        public void A_shop_down_to_its_last_unit_cannot_pass_by_asking_a_high_price()
        {
            Assert.False(TradeMath.EnoughOnTheShelf(1, 250, 10, 500));
            Assert.False(TradeMath.EnoughOnTheShelf(2, 25, 10, 500));
            Assert.True(TradeMath.EnoughOnTheShelf(10, 10, 10, 500));
        }

        [Fact]
        public void A_shelf_is_counted_the_way_the_game_counts_one_at_the_goods_own_worth()
        {
            Assert.Equal(500, TradeMath.WorthOf(2, 250));
            Assert.True(TradeMath.EnoughOnTheShelf(2, 250, 10, TradeMath.WorthOf(2, 250)));
            Assert.False(TradeMath.EnoughOnTheShelf(2, 250, 10, TradeMath.WorthOf(2, 250) + 1));
        }

        [Fact]
        public void A_worth_floor_of_zero_leaves_the_unit_floor_exactly_as_it_was()
        {
            Assert.False(TradeMath.EnoughOnTheShelf(2, 250, 10, 0));
            Assert.False(TradeMath.EnoughOnTheShelf(9, 10, 10, 0));
            Assert.True(TradeMath.EnoughOnTheShelf(10, 10, 10, 0));
        }

        [Fact]
        public void No_unit_floor_at_all_lets_every_market_through_as_it_always_did()
        {
            Assert.True(TradeMath.EnoughOnTheShelf(0, 0, 0, 0));
            Assert.True(TradeMath.EnoughOnTheShelf(0, 0, 0, 500));
            Assert.True(TradeMath.EnoughOnTheShelf(1, 19, 0, 500));
        }

        [Fact]
        public void An_empty_shelf_or_an_unpriced_good_never_clears_the_worth_floor()
        {
            Assert.False(TradeMath.EnoughOnTheShelf(0, 250, 10, 500));
            Assert.False(TradeMath.EnoughOnTheShelf(-3, 250, 10, 500));
            Assert.False(TradeMath.EnoughOnTheShelf(2, 0, 10, 500));
            Assert.False(TradeMath.EnoughOnTheShelf(2, -250, 10, 500));
        }

        [Fact]
        public void A_shelf_worth_more_than_an_int_can_hold_still_clears_the_floor()
        {
            Assert.True(TradeMath.EnoughOnTheShelf(100000, 100000, 1000000, 500));
        }

        [Fact]
        public void A_trip_shorter_than_half_a_day_counts_as_half_a_day()
        {
            Assert.Equal(0.5f, TradeMath.NoTripCountsShorterThan);
            Assert.Equal(TradeMath.PerDay(100, 0f), TradeMath.PerDay(100, TradeMath.NoTripCountsShorterThan));
            Assert.Equal(200f, TradeMath.PerDay(100, 0.01f));
        }

        [Fact]
        public void With_the_whole_load_switch_off_a_market_is_weighed_on_its_first_unit_alone()
        {
            Assert.Equal(200f, TradeMath.OneUnitRate(400, 300, 0.3f, false, 0.9f));
            Assert.Equal(100f, TradeMath.OneUnitRate(400, 300, 0.5f, true, 0.875f));
            Assert.Equal(0f, TradeMath.OneUnitRate(300, 300, 1f, false, 1f));
            Assert.Equal(0f, TradeMath.OneUnitRate(0, 0, 1f, false, 1f));
            Assert.Equal(0f, TradeMath.OneUnitRate(400, 300, float.NaN, false, 1f));
        }

        [Fact]
        public void A_town_at_the_door_paying_far_less_no_longer_outpaces_a_richer_one_a_day_away()
        {
            Assert.True(TradeMath.PerDay(349, 1.03f) > TradeMath.PerDay(154, 0.18f));
            Assert.True(TradeMath.PerDay(900, 1.03f) > TradeMath.PerDay(349, 1.03f));
        }

        [Fact]
        public void A_nearer_market_paying_less_in_all_still_earns_more_a_day()
        {
            Assert.True(TradeMath.PerDay(2069f, 3f) > TradeMath.PerDay(2140f, 7.5f));
            Assert.Equal(2140f / 7.5f, TradeMath.PerDay(2140f, 7.5f), 2);
        }

        [Fact]
        public void A_far_market_paying_far_more_still_wins()
        {
            Assert.True(TradeMath.PerDay(9000f, 7.5f) > TradeMath.PerDay(500f, 1f));
        }

        [Fact]
        public void Nothing_to_carry_there_and_no_trip_at_all_are_both_handled()
        {
            Assert.Equal(0f, TradeMath.PerDay(0f, 3f));
            Assert.Equal(0f, TradeMath.PerDay(-5f, 3f));
            Assert.Equal(0f, TradeMath.PerDay(100f, float.NaN));
            Assert.Equal(TradeMath.PerDay(100f, 0f),
                         TradeMath.PerDay(100f, TradeMath.NoTripCountsShorterThan));
        }

        [Fact]
        public void The_adaptive_spend_limit_holds_the_base_until_the_purse_is_five_times_it()
        {
            Assert.Equal(1000, TradeMath.AdaptiveSpendCap(1000, 0, true));
            Assert.Equal(1000, TradeMath.AdaptiveSpendCap(1000, 1000, true));
            Assert.Equal(1000, TradeMath.AdaptiveSpendCap(1000, 5000, true));
            Assert.Equal(1000, TradeMath.AdaptiveSpendCap(1000, -500, true));
        }

        [Fact]
        public void The_adaptive_spend_limit_adds_one_base_each_time_the_purse_doubles_past_that()
        {
            Assert.Equal(1584, TradeMath.AdaptiveSpendCap(1000, 7500, true));
            Assert.Equal(1999, TradeMath.AdaptiveSpendCap(1000, 9999, true));
            Assert.Equal(3000, TradeMath.AdaptiveSpendCap(1000, 10000, true));
            Assert.Equal(5000, TradeMath.AdaptiveSpendCap(1000, 20000, true));
            Assert.Equal(8000, TradeMath.AdaptiveSpendCap(1000, 40000, true));
            Assert.Equal(9380, TradeMath.AdaptiveSpendCap(1000, 52068, true));
            Assert.Equal(6000, TradeMath.AdaptiveSpendCap(2000, 20000, true));
            int before = 1000;
            for (long purse = 5000; purse <= 1000000; purse += 2500)
            {
                int now = TradeMath.AdaptiveSpendCap(1000, purse, true);
                Assert.True(now >= before);
                before = now;
            }
        }

        [Fact]
        public void The_adaptive_spend_limit_adds_1000_for_every_10000_in_the_purse_whatever_the_base()
        {
            Assert.Equal(2000, TradeMath.AdaptiveSpendCap(2000, 9999, true));
            Assert.Equal(3000, TradeMath.AdaptiveSpendCap(2000, 10000, true));
            Assert.Equal(5000, TradeMath.AdaptiveSpendCap(5000, 9999, true));
            Assert.Equal(6000, TradeMath.AdaptiveSpendCap(5000, 10000, true));
            Assert.Equal(7000, TradeMath.AdaptiveSpendCap(5000, 20000, true));
            Assert.Equal(500 + 4000 + 2000, TradeMath.AdaptiveSpendCap(500, 40000, true));
        }

        [Fact]
        public void With_the_adaptive_spend_limit_off_or_no_base_the_setting_stands_as_it_is()
        {
            Assert.Equal(1000, TradeMath.AdaptiveSpendCap(1000, 50000, false));
            Assert.Equal(0, TradeMath.AdaptiveSpendCap(0, 50000, true));
            Assert.Equal(int.MaxValue, TradeMath.AdaptiveSpendCap(int.MaxValue, long.MaxValue, true));
        }

        [Fact]
        public void The_fewest_points_that_let_a_skill_learn_again_are_counted_up_from_one()
        {
            Assert.Equal(1, TradeMath.FewestThatLets(5, more => more >= 1));
            Assert.Equal(3, TradeMath.FewestThatLets(5, more => more >= 3));
            Assert.Equal(5, TradeMath.FewestThatLets(5, more => more >= 5));
            Assert.Equal(0, TradeMath.FewestThatLets(5, more => more >= 6));
            Assert.Equal(0, TradeMath.FewestThatLets(0, more => true));
            Assert.Equal(0, TradeMath.FewestThatLets(-2, more => true));
            Assert.Equal(0, TradeMath.FewestThatLets(5, null));
        }

        [Fact]
        public void Trade_one_point_under_its_learning_limit_starts_the_warning_and_two_under_ends_it()
        {
            Assert.False(TradeMath.NearTheLearningLimit(53, 55));
            Assert.True(TradeMath.NearTheLearningLimit(54, 55));
            Assert.True(TradeMath.NearTheLearningLimit(55, 55));
            Assert.True(TradeMath.NearTheLearningLimit(70, 55));
            Assert.False(TradeMath.NearTheLearningLimit(54, 56));
            Assert.True(TradeMath.NearTheLearningLimit(0, 0));
        }

        [Fact]
        public void The_fewest_focus_points_that_end_the_warning_lift_the_limit_two_clear_of_the_skill()
        {
            System.Func<int, int> limit = focus => 25 + 30 * focus;
            Assert.Equal(1, TradeMath.FewestThatLets(5, more => !TradeMath.NearTheLearningLimit(54, limit(1 + more))));
            Assert.Equal(2, TradeMath.FewestThatLets(5, more => !TradeMath.NearTheLearningLimit(113, limit(1 + more))));
            Assert.Equal(3, TradeMath.FewestThatLets(5, more => !TradeMath.NearTheLearningLimit(114, limit(1 + more))));
        }

        [Fact]
        public void A_learning_rate_the_game_floors_at_nothing_is_lifted_by_one_social_point_or_one_focus_point()
        {
            System.Func<int, int, int, float> rate = (social, focus, skill) =>
            {
                int limit = (int)System.Math.Round(System.Math.Max(0f, (social - 1f) * 10f) + focus * 30f);
                float factors = 0.4f * social;
                if (focus != 0) factors += focus * 1f;
                if (skill > limit) factors += -1f - 0.1f * (skill - limit);
                float result = 1.25f + 1.25f * factors;
                return result < 0f ? 0f : result;
            };
            Assert.True(rate(2, 0, 18) > 0f);
            Assert.False(TradeMath.StillLearns(rate(2, 0, 18)));
            Assert.Equal(1, TradeMath.FewestThatLets(5, more => TradeMath.StillLearns(rate(2, more, 18))));
            Assert.Equal(1, TradeMath.FewestThatLets(8, more => TradeMath.StillLearns(rate(2 + more, 0, 18))));
            Assert.True(TradeMath.StillLearns(rate(2, 0, 17)));
            Assert.Equal(0f, rate(2, 0, 19));
        }

        [Fact]
        public void A_learning_rate_left_over_from_rounding_teaches_nothing_and_the_smallest_real_one_still_does()
        {
            Assert.False(TradeMath.StillLearns(0f));
            Assert.False(TradeMath.StillLearns(1.1920929e-7f));
            Assert.False(TradeMath.StillLearns(5.9604645e-7f));
            Assert.False(TradeMath.StillLearns(-0.5f));
            Assert.False(TradeMath.StillLearns(float.NaN));
            Assert.True(TradeMath.StillLearns(0.125f));
            Assert.True(TradeMath.StillLearns(TradeMath.SmallestLearningRateThatTeaches));
            Assert.True(TradeMath.StillLearns(1.25f));
        }

        [Fact]
        public void The_marked_market_takes_the_units_that_clear_your_margin_at_what_it_pays_for_each()
        {
            int[] rungs = { 415, 400, 380, 300, 110 };
            Assert.Equal(new[] { 415, 400, 380, 300 }, TradeMath.WhatTheMarkTakes(u => rungs[u], 5, 100, 0.15f, -1));
        }

        [Fact]
        public void The_marked_market_takes_no_more_than_its_purse_or_than_you_carry()
        {
            int[] rungs = { 415, 400, 380, 300 };
            Assert.Equal(new[] { 415, 400 }, TradeMath.WhatTheMarkTakes(u => rungs[u], 4, 100, 0.15f, 1000));
            Assert.Equal(new[] { 415 }, TradeMath.WhatTheMarkTakes(u => rungs[u], 1, 100, 0.15f, -1));
        }

        [Fact]
        public void A_marked_market_that_pays_nothing_or_misses_your_margin_takes_nothing()
        {
            Assert.Empty(TradeMath.WhatTheMarkTakes(u => 0, 3, 100, 0.15f, -1));
            Assert.Empty(TradeMath.WhatTheMarkTakes(u => 114, 3, 100, 0.15f, -1));
            Assert.Empty(TradeMath.WhatTheMarkTakes(u => 500, 0, 100, 0.15f, -1));
            Assert.Empty(TradeMath.WhatTheMarkTakes(null, 3, 100, 0.15f, -1));
            Assert.Empty(TradeMath.WhatTheMarkTakes(u => 500, 3, 100, 0.15f, 0));
        }
    
        [Fact]
        public void A_unit_from_a_villagers_offer_written_down_at_no_cost_says_so_when_it_sells()
        {
            Assert.Equal("source 3 (villager party), came with a villagers' offer at no cost",
                         TradeMath.WhereFreeFrom(TradeMath.FromVillagers));
            Assert.Equal(TradeMath.WhereFrom(TradeMath.FromLoot), TradeMath.WhereFreeFrom(TradeMath.FromLoot));
            Assert.Equal(TradeMath.WhereFrom(TradeMath.FromElsewhere), TradeMath.WhereFreeFrom(TradeMath.FromElsewhere));
            Assert.Equal("source 3 (villager party), bought", TradeMath.WhereFrom(TradeMath.FromVillagers));
        }

        [Fact]
        public void A_food_is_never_refused_for_price_at_up_to_twice_its_value()
        {
            Assert.Equal(2f, TradeMath.FoodValueTolerance);
            int known = TradeMath.MostToPayOverTheCheapest(10, TradeMath.ShortFoodTolerance);
            Assert.Equal(40, TradeMath.AtLeastTwiceItsValue(known, 20));
            Assert.Equal(15, TradeMath.AtLeastTwiceItsValue(known, 5));
            Assert.Equal(16, TradeMath.AtLeastTwiceItsValue(TradeMath.MostToPayOverTheCheapest(0, TradeMath.ShortFoodTolerance), 8));
            Assert.Equal(20, TradeMath.AtLeastTwiceItsValue(TradeMath.MostToPayOverTheCheapest(10, TradeMath.HungryFoodTolerance), 8));
            Assert.Equal(0, TradeMath.AtLeastTwiceItsValue(0, 0));
        }

        [Fact]
        public void The_dear_first_walk_says_whether_the_unit_it_took_was_bought_to_trade()
        {
            var costs = new[] { new Batch { Unit = 10, Count = 1, Traded = true }, new Batch { Unit = 20, Count = 1 } };
            var walk = TradeMath.DearFirst.EachAtItsOwnCost(costs, 0, 0, 0f);
            walk.Floor(100);
            Assert.Equal(20, walk.Took());
            Assert.False(walk.TookTraded);
            walk.Floor(100);
            Assert.Equal(10, walk.Took());
            Assert.True(walk.TookTraded);

            var average = new TradeMath.DearFirst(new[] { new Batch { Unit = 10, Count = 1, Traded = true } }, 15, 10);
            Assert.Equal(10, average.Took());
            Assert.True(average.TookTraded);
        }

        [Fact]
        public void Units_TradeLord_laid_out_to_trade_are_marked_so_and_units_added_by_hand_are_not()
        {
            var rec = new PurchaseRecord { ItemId = "fish" };
            TradeMath.AddPurchase(rec, new[] { 30, 30 }, 10L, 100f);
            TradeMath.AddPurchase(rec, new[] { 32, 32, 33 }, 12L, 101f);
            Assert.Equal(2, TradeMath.MarkBoughtToTrade(rec, 12L, 2));
            Assert.Equal(2, TradeMath.UnitsBoughtToTrade(rec));
            Assert.Equal(0, TradeMath.MarkBoughtToTrade(rec, 12L, 2));
            Assert.Equal(0, TradeMath.MarkBoughtToTrade(rec, 0L, 2));
            Assert.Equal(5, rec.Count);
        }

        [Fact]
        public void Food_that_left_unsold_comes_off_your_own_units_first_and_food_bought_to_trade_last()
        {
            var bought = new PurchaseRecord { ItemId = "fish" };
            TradeMath.AddPurchase(bought, new[] { 30, 30 }, 10L, 100f, TradeMath.FromAMarket, traded: true);
            TradeMath.AddPurchase(bought, new[] { 20, 20 }, 12L, 101f);
            var free = new PurchaseRecord { ItemId = "fish" };
            TradeMath.AddPurchase(free, new[] { 0 }, 14L, 102f, TradeMath.FromLoot);

            Assert.Equal(2, TradeMath.DrainYourOwnFoodFirst(bought, free, 3));
            Assert.Equal(0, free.Count);
            Assert.Equal(2, bought.Count);
            Assert.Equal(2, TradeMath.UnitsBoughtToTrade(bought));

            Assert.Equal(1, TradeMath.DrainYourOwnFoodFirst(bought, null, 1));
            Assert.Equal(1, TradeMath.UnitsBoughtToTrade(bought));
            Assert.Equal(1, bought.Count);
        }

        [Fact]
        public void A_food_record_claiming_more_than_is_held_drops_your_own_units_first()
        {
            var rec = new PurchaseRecord { ItemId = "fish" };
            TradeMath.AddPurchase(rec, new[] { 30 }, 10L, 100f, TradeMath.FromAMarket, traded: true);
            TradeMath.AddPurchase(rec, new[] { 20 }, 11L, 101f);

            Batch[] food = TradeMath.UnitCostsOfFood(rec, 1);
            Assert.Single(food);
            Assert.True(food[0].Traded);
            Assert.Equal(30, food[0].Unit);

            Batch[] other = TradeMath.UnitCosts(rec, 1);
            Assert.Single(other);
            Assert.Equal(20, other[0].Unit);
        }

        private static bool TodayThrowsAway(int openingBuy, int openingSell, int stocked, int till, float days,
                                            bool beaten, float bestKey, float safety, float margin)
        {
            float realizable = TradeMath.Realizable(openingSell, safety);
            if (!TradeMath.BuyAcceptable(openingBuy, realizable, margin)) return true;
            int qtyCap = till > 0 ? Math.Min(stocked, till / openingSell) : stocked;
            if (qtyCap <= 0) return true;
            float ceiling = (float)(openingSell - openingBuy) * qtyCap;
            return beaten && TradeMath.PerDay(ceiling, days) <= bestKey;
        }

        [Fact]
        public void A_forecast_never_lifts_a_price_past_the_most_the_route_scan_counts_on()
        {
            foreach (int live in new[] { 1, 2, 3, 7, 10, 33, 99, 100, 101, 250, 999, 1000, 4097, 65535 })
            {
                int most = TradeMath.MostAForecastCanReach(live);
                Assert.Equal(most, TradeMath.ForecastWithin(live, int.MaxValue));
                foreach (int forecast in new[] { -5, 0, 1, live / 2, live, most - 1, most, most + 1, live * 3 })
                    Assert.True(TradeMath.ForecastWithin(live, forecast) <= most);
            }
        }

        [Fact]
        public void A_pair_the_route_scan_passes_over_is_one_it_would_throw_away_at_any_opening_price()
        {
            int passed = 0;
            foreach (float safety in new[] { 0.6f, 0.85f, 1f })
                foreach (float margin in new[] { 0f, 0.15f, 0.4f })
                    foreach (int buy in new[] { 0, 1, 40, 99, 250 })
                        foreach (int quoted in new[] { 1, 30, 70, 100, 180, 400 })
                            foreach (int stocked in new[] { 1, 6, 30 })
                                foreach (float days in new[] { 0.2f, 2f, 9f })
                                    foreach (float bestKey in new[] { 0f, 5f, 80f, 900f })
                                        foreach (bool beaten in new[] { false, true })
                                        {
                                            if (!TradeMath.NoOpeningPriceCouldMakeIt(buy, quoted, 3, stocked, days,
                                                                                    beaten, bestKey, safety, margin))
                                                continue;
                                            passed++;
                                            int most = TradeMath.MostAForecastCanReach(quoted);
                                            foreach (int walked in new[] { -3, 0, 1, quoted / 2, quoted, most, most * 2 })
                                                foreach (int till in new[] { 0, 50, 5000 })
                                                    Assert.True(TodayThrowsAway(buy, TradeMath.ForecastWithin(quoted, walked),
                                                                                stocked, till, days, beaten, bestKey,
                                                                                safety, margin));
                                        }
            Assert.True(passed > 0);
            Assert.False(TradeMath.NoOpeningPriceCouldMakeIt(10, 100, 0, 5, 2f, true, 99999f, 0.85f, 0.15f));
            Assert.False(TradeMath.NoOpeningPriceCouldMakeIt(10, 0, 3, 5, 2f, true, 99999f, 0.85f, 0.15f));
            Assert.False(TradeMath.NoOpeningPriceCouldMakeIt(10, 100, 3, 5, 2f, true, 99999f, float.NaN, 0.15f));
        }

        [Fact]
        public void The_route_scan_picks_the_same_routes_with_and_without_passing_over_pairs()
        {
            var rng = new Random(1031);
            int skipped = 0;
            for (int item = 0; item < 400; item++)
            {
                float safety = new[] { 0.6f, 0.85f, 1f }[rng.Next(3)];
                float margin = new[] { 0f, 0.15f, 0.3f }[rng.Next(3)];
                var pairs = new List<(int buy, int quoted, int landed, int walked, int stocked, int till, float days)>();
                int many = rng.Next(1, 60);
                for (int i = 0; i < many; i++)
                    pairs.Add((rng.Next(1, 400), rng.Next(1, 600), rng.Next(3) == 0 ? 0 : rng.Next(-40, 41),
                               rng.Next(-10, 1200), rng.Next(1, 60), rng.Next(3) == 0 ? 0 : rng.Next(0, 20000),
                               0.1f + (float)rng.NextDouble() * 15f));
                var plain = Scan(pairs, false, safety, margin, out int plainWalks, out _);
                var quick = Scan(pairs, true, safety, margin, out int quickWalks, out int passed);
                skipped += passed;
                Assert.Equal(plain, quick);
                Assert.Equal(plainWalks, quickWalks);
            }
            Assert.True(skipped > 0);
        }

        private static (int at, float key) Scan(
            List<(int buy, int quoted, int landed, int walked, int stocked, int till, float days)> pairs,
            bool passOver, float safety, float margin, out int walks, out int passed)
        {
            int bestAt = -1;
            float bestKey = 0f;
            walks = 0;
            passed = 0;
            for (int i = 0; i < pairs.Count; i++)
            {
                var p = pairs[i];
                if (passOver && TradeMath.NoOpeningPriceCouldMakeIt(p.buy, p.quoted, p.landed, p.stocked, p.days,
                                                                    bestAt >= 0, bestKey, safety, margin))
                {
                    passed++;
                    continue;
                }
                int openingSell = p.landed == 0 ? p.walked : TradeMath.ForecastWithin(p.quoted, p.walked);
                if (TodayThrowsAway(p.buy, openingSell, p.stocked, p.till, p.days, bestAt >= 0, bestKey, safety, margin))
                    continue;
                walks++;
                int units = p.till > 0 ? Math.Min(p.stocked, p.till / openingSell) : p.stocked;
                int profit = units * (openingSell - p.buy) - units * (units - 1) / 2;
                if (profit <= 0) continue;
                float key = TradeMath.PerDay(profit, p.days);
                if (bestAt >= 0 && key <= bestKey) continue;
                bestAt = i;
                bestKey = key;
            }
            return (bestAt, bestKey);
        }

        [Fact]
        public void The_key_is_profit_at_its_Conf_for_each_unit_of_weight_a_day()
        {
            Assert.Equal(2160f * 0.2f / (9f * 0.9f), TradeMath.Key(2160, 0.2f, 1f, true, 1f, 9, 0.9f), 3);
            Assert.Equal(2160f / (9f * 0.9f), TradeMath.Key(2160, 0.2f, 1f, false, 1f, 9, 0.9f), 3);
            Assert.Equal(2160f * 0.2f * 0.8f / (9f * 0.9f), TradeMath.Key(2160, 0.2f, 0.8f, true, 1f, 9, 0.9f), 3);
            Assert.Equal(2 * TradeMath.Key(1000, 1f, 1f, true, 2f, 5, 1f), TradeMath.Key(1000, 1f, 1f, true, 1f, 5, 1f), 3);
        }

        [Fact]
        public void The_key_floors_a_short_hop_at_half_a_day_and_a_feather_at_a_tenth_of_a_weight()
        {
            Assert.Equal(TradeMath.Key(100, 1f, 1f, true, 1f, 1, 0.5f), TradeMath.Key(100, 1f, 1f, true, 1f, 1, 0.05f));
            Assert.Equal(TradeMath.Key(100, 1f, 1f, true, 0.1f, 1, 1f), TradeMath.Key(100, 1f, 1f, true, 0f, 1, 1f));
            Assert.Equal(0f, TradeMath.Key(0, 1f, 1f, true, 1f, 1, 1f));
            Assert.Equal(0f, TradeMath.Key(-50, 1f, 1f, true, 1f, 1, 1f));
            Assert.Equal(0f, TradeMath.Key(100, 1f, 1f, true, 1f, 0, 1f));
            Assert.Equal(0f, TradeMath.Key(100, 1f, 1f, true, 1f, 1, float.NaN));
        }

        [Fact]
        public void A_herd_slot_counts_as_the_share_of_the_hold_it_stands_for()
        {
            Assert.Equal(10f, TradeMath.HerdWeight(220f, 2, 20));
            Assert.Equal(0f, TradeMath.HerdWeight(220f, 0, 0));
            Assert.Equal(0f, TradeMath.HerdWeight(0f, 3, 3));
            Assert.Equal(0f, TradeMath.HerdWeight(float.PositiveInfinity, 3, 3));
        }

        [Fact]
        public void The_spend_limit_is_Max_spend_per_visit_or_the_ledgers_expected_profit_whichever_is_more()
        {
            Assert.Equal(2111, TradeMath.SpendLimit(1000, 2644, true, 2111));
            Assert.Equal(1000, TradeMath.SpendLimit(1000, 2644, true, 400));
            Assert.Equal(TradeMath.AdaptiveSpendCap(1000, 40000, true), TradeMath.SpendLimit(1000, 40000, true, 900));
            Assert.Equal(0, TradeMath.SpendLimit(0, 2644, true, 5000));
            Assert.Equal(int.MaxValue, TradeMath.SpendLimit(1000, 2644, false, long.MaxValue));
            Assert.Equal(2077, TradeMath.Budget(2610, 300, TradeMath.SpendLimit(1000, 2644, true, 2111), 34));
        }

        [Fact]
        public void What_an_order_buys_stops_at_the_purse_and_at_the_cargo_room()
        {
            var byWeight = new List<(int units, int cost, int profit, float hauls, float keyByProfit)>
            {
                (3, 1239, 774, 3f, 1f), (9, 1647, 2160, 18f, 1f), (9, 882, 1233, 9f, 1f)
            };
            var byDenar = new List<(int units, int cost, int profit, float hauls, float keyByProfit)>
            {
                (9, 882, 1233, 9f, 1f), (9, 1647, 2160, 18f, 1f), (3, 1239, 774, 3f, 1f)
            };
            Assert.Equal(774L + 960L + 137L, TradeMath.WhatThisOrderBuys(byWeight, 2077, -1f));
            Assert.Equal(516L + 137L, TradeMath.WhatThisOrderBuys(byWeight, 966, -1f));
            Assert.Equal(1233L, TradeMath.WhatThisOrderBuys(byDenar, 966, -1f));
            Assert.True(TradeMath.WhatThisOrderBuys(byDenar, 966, -1f) >
                        TradeMath.WhatThisOrderBuys(byWeight, 966, -1f));
            Assert.Equal(774L + 2160L + 1233L, TradeMath.WhatThisOrderBuys(byDenar, 100000, -1f));
            Assert.Equal(0L, TradeMath.WhatThisOrderBuys(byDenar, 0, -1f));
            Assert.Equal(0L, TradeMath.WhatThisOrderBuys(null, 500, -1f));
            Assert.Equal(0L, TradeMath.WhatThisOrderBuys(byDenar, 100000, 0f));
            Assert.Equal(1233L, TradeMath.WhatThisOrderBuys(byDenar, 100000, 9f));
            Assert.Equal(1233L + 2160L, TradeMath.WhatThisOrderBuys(byDenar, 100000, 27f));
        }

        [Fact]
        public void What_an_order_buys_is_weighed_on_each_goods_key_by_profit_for_the_units_it_takes()
        {
            float cotton = 0.29f / 0.6f, flax = 0.27f / 0.6f, silver = 0.17f / 1.1f, hardwood = 0.41f / 0.6f;
            var order = new List<(int units, int cost, int profit, float hauls, float keyByProfit)>
            {
                (2, 131, 31, 0f, cotton), (22, 198, 215, 0f, flax), (3, 393, 462, 0f, silver), (7, 220, 81, 0f, hardwood)
            };
            Assert.Equal(31L + 215L + 154L + 12L, TradeMath.WhatThisOrderBuys(order, 509, -1f, out double weighed));
            Assert.Equal(31d * cotton + 215d * flax + 154d * silver + 81d / 7 * hardwood, weighed, 3);
            Assert.Equal(0L, TradeMath.WhatThisOrderBuys(order, 0, -1f, out weighed));
            Assert.Equal(0d, weighed);
            Assert.Equal(0L, TradeMath.WhatThisOrderBuys(null, 500, -1f, out weighed));
            Assert.Equal(0d, weighed);
        }

        [Fact]
        public void An_order_that_makes_less_profit_wins_where_its_goods_earn_more_a_day_at_their_Conf()
        {
            float cotton = 0.29f / 0.6f, flax = 0.27f / 0.6f, silver = 0.17f / 1.1f, hardwood = 0.41f / 0.6f,
                  salt = 0.26f / 0.6f;
            var byWeight = new List<(int units, int cost, int profit, float hauls, float keyByProfit)>
            {
                (2, 131, 31, 0f, cotton), (22, 198, 215, 0f, flax), (3, 393, 462, 0f, silver), (7, 220, 81, 0f, hardwood)
            };
            var byDenar = new List<(int units, int cost, int profit, float hauls, float keyByProfit)>
            {
                (22, 198, 215, 0f, flax), (7, 220, 81, 0f, hardwood), (11, 418, 127, 0f, salt),
                (3, 393, 462, 0f, silver), (2, 131, 31, 0f, cotton)
            };
            long weight = TradeMath.WhatThisOrderBuys(byWeight, 509, -1f, out double weighsByWeight);
            long denar = TradeMath.WhatThisOrderBuys(byDenar, 509, -1f, out double weighsByDenar);
            Assert.Equal(412L, weight);
            Assert.Equal(319L, denar);
            Assert.True(weighsByDenar > weighsByWeight);
            Assert.True(TradeMath.TheOtherOrderEarnsMore(weighsByWeight, weight, weighsByDenar, denar));
        }

        [Fact]
        public void A_goods_key_by_profit_is_its_Conf_and_trust_over_the_days_and_no_ride_counts_under_half_a_day()
        {
            Assert.Equal(0.27f * 0.9f / 0.6f, TradeMath.KeyByProfit(0.27f, 0.9f, true, 0.6f), 5);
            Assert.Equal(1f / 0.6f, TradeMath.KeyByProfit(0.27f, 0.9f, false, 0.6f), 5);
            Assert.Equal(0.5f / TradeMath.NoTripCountsShorterThan, TradeMath.KeyByProfit(0.5f, 1f, true, 0.1f), 5);
            Assert.Equal(0f, TradeMath.KeyByProfit(0.5f, 1f, true, float.NaN));
            Assert.Equal(TradeMath.KeyByDenar(215, 0.27f, 0.9f, true, 198, 0.6f) * 198f / 215f,
                         TradeMath.KeyByProfit(0.27f, 0.9f, true, 0.6f), 5);
        }

        [Fact]
        public void The_other_buying_order_wins_only_on_more_weighed_and_on_more_profit_where_the_two_weigh_the_same()
        {
            Assert.True(TradeMath.TheOtherOrderEarnsMore(143.4, 412L, 162.2, 319L));
            Assert.False(TradeMath.TheOtherOrderEarnsMore(162.2, 319L, 143.4, 412L));
            Assert.True(TradeMath.TheOtherOrderEarnsMore(100d, 400L, 100d + 1e-9, 401L));
            Assert.False(TradeMath.TheOtherOrderEarnsMore(100d + 1e-9, 401L, 100d, 400L));
            Assert.False(TradeMath.TheOtherOrderEarnsMore(100d, 400L, 100d, 400L));
            Assert.True(TradeMath.TheOtherOrderEarnsMore(0d, 300L, 0d, 319L));
            Assert.False(TradeMath.TheOtherOrderEarnsMore(0d, 319L, 0d, 300L));
        }

        [Fact]
        public void Caravans_are_followed_in_the_order_they_reach_their_markets_so_an_earlier_one_moves_the_price_a_later_one_meets()
        {
            Assert.Equal(new List<int> { 2, 0, 3, 1 }, TradeMath.InTheOrderTheyArrive(new[] { 1.5f, 3f, 0.2f, 1.5f }));
            Assert.Equal(new List<int> { 1, 0 }, TradeMath.InTheOrderTheyArrive(new[] { float.NaN, 4f }));
            Assert.Empty(TradeMath.InTheOrderTheyArrive(null));
        }

        [Fact]
        public void A_caravan_leaves_a_town_a_third_of_its_hours_and_less_often_the_more_of_its_men_are_wounded()
        {
            Assert.Equal(1f / 3f, TradeMath.ACaravanLeavesAnHourWith(0f), 4);
            Assert.Equal(0.4f / 3f, TradeMath.ACaravanLeavesAnHourWith(0.03f), 4);
            Assert.Equal(0.1f / 3f, TradeMath.ACaravanLeavesAnHourWith(0.3f), 4);
            Assert.Equal(0f, TradeMath.ACaravanLeavesAnHourWith(0.5f));
            Assert.Equal(3f / 24f, TradeMath.DaysVillagersWaitFor(TradeMath.ACaravanLeavesAnHourWith(0f)), 4);
            Assert.True(float.IsPositiveInfinity(TradeMath.DaysVillagersWaitFor(TradeMath.ACaravanLeavesAnHourWith(0.5f))));
        }

        [Fact]
        public void A_towns_daily_ticks_before_a_moment_are_counted_from_its_next_tick()
        {
            Assert.Equal(new List<float> { 0.3f, 1.3f }, TradeMath.TownTicksBefore(0.3f, 2f));
            Assert.Empty(TradeMath.TownTicksBefore(0.3f, 0.3f));
            Assert.Equal(new List<float> { 0.5f }, TradeMath.TownTicksBefore(float.NaN, 1f));
            Assert.Empty(TradeMath.TownTicksBefore(0.3f, float.NaN));
        }

        [Fact]
        public void Demand_moves_to_a_substitute_only_when_the_substitute_is_scarcer_and_more_wanted_as_the_game_does_it()
        {
            var (demand, other) = TradeMath.DemandShiftedToASubstitute(100f, 10f, 10f, 30f, 0.5f);
            Assert.Equal(20f, demand, 4);
            Assert.Equal(20f, other, 4);
            Assert.Equal((10f, 30f), TradeMath.DemandShiftedToASubstitute(10f, 10f, 100f, 30f, 0.5f));
            Assert.Equal((30f, 10f), TradeMath.DemandShiftedToASubstitute(100f, 30f, 10f, 10f, 0.5f));
            Assert.Equal((15f, 15f), TradeMath.DemandShiftedToASubstitute(100f, 0f, 10f, 30f, 0.5f));
            Assert.Equal((30f, 0f), TradeMath.DemandShiftedToASubstitute(100f, 30f, 10f, 0f, 0.5f));
        }

        [Fact]
        public void A_towns_supply_and_demand_step_each_day_and_a_substitute_takes_its_share_after_them()
        {
            var supply = new[] { 1000f, 100f };
            var demand = new[] { 10f, 30f };
            TradeMath.StepSupplyAndDemand(supply, demand, new[] { 1000, 100 }, new[] { 10f, 30f },
                                          new[] { (0, 1, 0.5f) },
                                          (g, shelf, want, was, wasWanted) =>
                                              GameModel.TheGamesDailySupplyAndDemand(shelf, want, was, wasWanted));
            Assert.Equal(1000f, supply[0], 3);
            Assert.Equal(100f, supply[1], 3);
            Assert.Equal(20f, demand[0], 3);
            Assert.Equal(20f, demand[1], 3);
            var (s, d) = GameModel.TheGamesDailySupplyAndDemand(5000f, 40f, 2000f, 20f);
            Assert.Equal(2450f, s, 2);
            Assert.Equal(23f, d, 3);
            Assert.Equal(0.1f, GameModel.TheGamesDailySupplyAndDemand(0f, 0f, 0f, 0f).supply, 4);
        }

        [Fact]
        public void A_caravan_is_paid_for_each_unit_at_the_price_the_shelf_has_reached_as_the_game_walks_it()
        {
            Assert.Equal(100 + 90 + 80, TradeMath.WhatAWalkFetches(3, i => 100 - 10 * i));
            Assert.Equal(0, TradeMath.WhatAWalkFetches(0, i => 100));
            Assert.Equal(1300, TradeMath.ShelfForAUnitOfAWalk(1000, 3, 100, true));
            Assert.Equal(700, TradeMath.ShelfForAUnitOfAWalk(1000, 3, 100, false));
            Assert.Equal(0, TradeMath.ShelfForAUnitOfAWalk(100, 3, 100, false));
        }

        [Fact]
        public void A_towns_budget_for_a_kind_follows_its_price_index_as_the_game_counts_it()
        {
            Assert.Equal(100f * (float)System.Math.Pow(1.15 / 1.3, 0.3), TradeMath.BudgetAtAnotherIndex(100f, 1.15f, 1.3f), 3);
            Assert.Equal(100f, TradeMath.BudgetAtAnotherIndex(100f, 1.3f, 1.3f), 4);
            Assert.Equal(100f, TradeMath.BudgetAtAnotherIndex(100f, 0f, 1.3f), 4);
        }

        [Fact]
        public void A_villages_next_trips_are_checked_one_arrival_at_a_time()
        {
            Assert.True(TradeMath.OnTheSameArrival(1.25f, 1.25f));
            Assert.False(TradeMath.OnTheSameArrival(2.25f, 1.25f));
            Assert.False(TradeMath.OnTheSameArrival(float.NaN, 1.25f));
        }

        [Fact]
        public void An_hourly_roll_first_comes_half_an_hour_after_the_chance_opens_and_a_new_village_party_carries_what_its_men_and_pack_animals_can()
        {
            Assert.Equal(2.5f / 24f, TradeMath.DaysUntilARollTakes(1f / 3f), 4);
            Assert.Equal((1f / 0.15f - 0.5f) / 24f, TradeMath.DaysUntilARollTakes(0.15f), 4);
            Assert.Equal(4.5f / 24f, TradeMath.DaysUntilARollTakes(0.2f), 4);
            Assert.True(float.IsPositiveInfinity(TradeMath.DaysUntilARollTakes(0f)));
            Assert.Equal(10f + 19 * 20f + 4 * 100f, TradeMath.RoomOfANewParty(8f, 19, 300f), 3);
            Assert.Equal(10f + 9 * 20f + 4 * 100f, TradeMath.RoomOfANewParty(8f, 19, 5.5f), 3);
            Assert.Equal(10f + 30 * 20f + 15 * 100f, TradeMath.RoomOfANewParty(30f, 19, 300f), 3);
            Assert.Equal(10f, TradeMath.RoomOfANewParty(float.NaN, 0, float.NaN), 3);
        }

        [Fact]
        public void A_towns_ticks_ahead_are_counted_as_the_list_of_them_is_and_its_hour_is_read_off_the_last_tick_seen()
        {
            foreach (float first in new[] { 0.1f, 0.5f, 1f, float.NaN, 0f })
                foreach (float days in new[] { 0f, 0.05f, 0.5f, 1f, 1.1f, 2.5f, 3f, 70f })
                    Assert.Equal(TradeMath.TownTicksBefore(first, days).Count, TradeMath.TownTicksCountBefore(first, days));
            Assert.Equal(0.25d, TradeMath.DaysSinceATickSeen(10.25d, 10d), 6);
            Assert.Equal(0.25d, TradeMath.DaysSinceATickSeen(12.25d, 10d), 6);
            Assert.True(double.IsNaN(TradeMath.DaysSinceATickSeen(9d, 10d)));
        }

        [Fact]
        public void A_tick_is_kept_for_later_caravans_only_when_it_comes_before_the_caravan_being_followed()
        {
            Assert.True(TradeMath.ATickMayBeKept(false, 3f, 1f));
            Assert.True(TradeMath.ATickMayBeKept(true, 0.5f, 1f));
            Assert.False(TradeMath.ATickMayBeKept(true, 1f, 1f));
            Assert.False(TradeMath.ATickMayBeKept(true, 1.5f, 1f));
            Assert.False(TradeMath.ATickMayBeKept(true, 0.2f, 0f));
        }

        [Fact]
        public void A_long_walk_is_priced_from_a_few_of_its_units_and_comes_close_to_pricing_every_one()
        {
            int Exact(int units, Func<int, int> price) => TradeMath.WhatAWalkFetches(units, price);
            Func<int, int> falling = i => 1000 - 2 * i;
            Func<int, int> curved = i => (int)Math.Round(800d * Math.Pow(1d + i / 40d, -0.6d));
            Func<int, int> floored = i => Math.Max(120, 900 - 7 * i);
            foreach (Func<int, int> price in new[] { falling, curved, floored })
                foreach (int units in new[] { 1, 5, 16, 17, 40, 120, 333 })
                {
                    int exact = Exact(units, price);
                    int quick = TradeMath.WhatALongWalkFetches(units, price);
                    Assert.True(Math.Abs(quick - exact) <= Math.Max(2, exact * 0.005), units + " units: " + quick + " " + exact);
                }
            Assert.Equal(TradeMath.WhatAWalkFetches(16, falling), TradeMath.WhatALongWalkFetches(16, falling));
            Assert.Equal(0, TradeMath.WhatALongWalkFetches(0, falling));
        }

        [Fact]
        public void Your_planned_sale_counts_only_for_those_who_come_after_you_and_only_a_real_change_reads_it_again()
        {
            Assert.Equal(0f, TradeMath.YourSaleCountsFor(1f, 0.9f));
            Assert.Equal(0.5f, TradeMath.YourSaleCountsFor(1f, 1f), 3);
            Assert.Equal(1f, TradeMath.YourSaleCountsFor(1f, 1.3f), 3);
            Assert.Equal(0f, TradeMath.YourSaleCountsFor(float.NaN, 1f));
            Assert.True(TradeMath.YourSaleMovedEnough("town_a", 1000, "town_b", 1000));
            Assert.True(TradeMath.YourSaleMovedEnough(null, 0, "town_a", 1000));
            Assert.True(TradeMath.YourSaleMovedEnough("town_a", 1000, null, 0));
            Assert.False(TradeMath.YourSaleMovedEnough("town_a", 1000, "town_a", 1050));
            Assert.True(TradeMath.YourSaleMovedEnough("town_a", 1000, "town_a", 1200));
            Assert.False(TradeMath.YourSaleMovedEnough(null, 0, null, 0));
            Assert.Equal(300, TradeMath.WorthOfAll(new Dictionary<string, int> { { "a", 100 }, { "b", 200 }, { "c", -5 } }));
        }

        [Fact]
        public void A_substitute_moves_the_towns_budget_as_it_moves_demand_and_its_takings_count_the_shelf_at_its_price()
        {
            Assert.Equal(9f, (TradeMath.DemandShiftedToASubstitute(20f, 10f, 5f, 20f, 0.9f).demand - 10f), 3);
            Assert.Equal(0f, (TradeMath.DemandShiftedToASubstitute(5f, 10f, 20f, 20f, 0.9f).demand - 10f), 3);
            Assert.Equal(2000f, TradeMath.ShelfAtItsPrice(1000f, 40, 20), 3);
            Assert.Equal(1000f, TradeMath.ShelfAtItsPrice(1000f, 0, 20), 3);
            Assert.Equal(400, TradeMath.WhatATownTakesInForWhatItUses(400f, TradeMath.ShelfAtItsPrice(300f, 40, 20)));
        }

        [Fact]
        public void Villagers_bring_to_sell_all_they_carry_but_the_pack_animals_they_keep_for_themselves()
        {
            Assert.Equal(12, TradeMath.UnitsVillagersBringToSell(12, false, 5));
            Assert.Equal(7, TradeMath.UnitsVillagersBringToSell(12, true, 5));
            Assert.Equal(0, TradeMath.UnitsVillagersBringToSell(4, true, 5));
            Assert.Equal(4, TradeMath.UnitsVillagersBringToSell(4, true, -3));
        }

        [Fact]
        public void A_shelf_that_gains_or_loses_worth_gains_or_loses_the_units_that_worth_stands_for()
        {
            Assert.Equal(15, TradeMath.StockAfterAShelfShift(10, 1000, 1500, 100));
            Assert.Equal(0, TradeMath.StockAfterAShelfShift(10, 1000, 0, 100));
            Assert.Equal(10, TradeMath.StockAfterAShelfShift(10, 1000, 1500, 0));
        }

        [Fact]
        public void A_price_index_read_back_from_the_game_counts_as_the_same_only_within_a_hair()
        {
            Assert.True(TradeMath.SameIndex(1.25f, 1.25005f));
            Assert.False(TradeMath.SameIndex(1.25f, 1.26f));
            Assert.False(TradeMath.SameIndex(float.NaN, 1.25f));
        }

        [Fact]
        public void A_villages_warehouse_holds_five_days_of_what_it_makes_and_it_stops_making_past_half_again()
        {
            Assert.Equal(62, TradeMath.AVillagesWarehouse(12.4f));
            Assert.Equal(5, TradeMath.AVillagesWarehouse(0.3f));
            Assert.Equal(5, TradeMath.AVillagesWarehouse(float.NaN));
            List<TradeMath.VillageLoad> brim = TradeMath.WhatAVillageSends(
                new[] { 95f }, new[] { 12f }, new[] { 1f }, new[] { false }, 0f, 2.9f, true, 0.25f, 7f, 0.5f,
                new[] { 1f });
            Assert.Equal(95f * TradeMath.ShareVillagersLoad(), brim[0].Units[0], 2);
            List<TradeMath.VillageLoad> under = TradeMath.WhatAVillageSends(
                new[] { 80f }, new[] { 12f }, new[] { 1f }, new[] { false }, 0f, 2.9f, true, 0.25f, 7f, 0.5f,
                new[] { 1f });
            Assert.Equal(92f * TradeMath.ShareVillagersLoad(), under[0].Units[0], 2);
        }

        [Fact]
        public void A_store_the_games_rounding_fills_at_least_half_the_time_counts_as_full_on_that_tick()
        {
            float wait = (1f / 0.15f - 0.5f) / 24f;
            List<TradeMath.VillageLoad> half = TradeMath.WhatAVillageSends(
                new[] { 30f }, new[] { 7.5f }, new[] { 1f }, new[] { false }, 0f, 0f, true, 0.25f, 7f, 0.5f,
                new[] { 1f });
            Assert.Equal(38, TradeMath.AVillagesWarehouse(7.5f));
            Assert.Equal(0.5f, half[0].Ready, 3);
            Assert.Equal(0.5f + wait + 0.25f, half[0].Days, 3);
            List<TradeMath.VillageLoad> short1 = TradeMath.WhatAVillageSends(
                new[] { 29f }, new[] { 7.5f }, new[] { 1f }, new[] { false }, 0f, 0f, true, 0.25f, 7f, 0.5f,
                new[] { 1f });
            Assert.Equal(1.5f, short1[0].Ready, 3);
            List<TradeMath.VillageLoad> exact = TradeMath.WhatAVillageSends(
                new[] { 37f }, new[] { 7.5f }, new[] { 1f }, new[] { false }, 0f, 0f, true, 0.25f, 7f, 0.5f,
                new[] { 1f });
            Assert.Equal(0.5f, exact[0].Ready, 3);
        }

        [Fact]
        public void A_workshop_runs_its_equipment_line_as_often_as_the_games_random_pick_would_clear_the_bar()
        {
            var (perValue, below) = TradeMath.TheGamesPicks(new List<(int value, float penalty)>
            {
                (300, 0f), (100, 0f), (200, 0f), (0, 0f), (500, float.NaN)
            });
            Assert.Equal(new[] { 100d, 200d, 300d }, perValue);
            double w1 = 1d / 200d, w2 = 1d / 300d, w3 = 1d / 400d, all = w1 + w2 + w3;
            Assert.Equal(0d, below[0], 6);
            Assert.Equal(w1 / all, below[1], 6);
            Assert.Equal(1d, below[3], 6);
            var picks = new TradeMath.Picks { PerValue = perValue, Below = below, Factor = 1f };
            Assert.Equal(1d, TradeMath.ShareOfPicksClearing(picks, 99d), 6);
            Assert.Equal((w2 + w3) / all, TradeMath.ShareOfPicksClearing(picks, 100d), 6);
            Assert.Equal(w3 / all, TradeMath.ShareOfPicksClearing(picks, 250d), 6);
            Assert.Equal(0d, TradeMath.ShareOfPicksClearing(picks, 300d), 6);
            picks.Factor = 2f;
            Assert.Equal(w3 / all, TradeMath.ShareOfPicksClearing(picks, 500d), 6);
            Assert.Equal(0d, TradeMath.ShareOfPicksClearing(null, 1d), 6);
        }

        [Fact]
        public void Villagers_home_with_goods_left_unsold_take_them_out_with_their_stores_next_trip_in_the_room_left()
        {
            float share = TradeMath.ShareVillagersLoad();
            float wait = (1f / 0.15f - 0.5f) / 24f;
            var brought = new[] { 0f, 0f, 10f };
            var weight = new[] { 1f, 1f, 2f };
            var onHoof = new[] { false, false, false };
            float left = TradeMath.RoomBesideWhatIsBroughtHome(50f, brought, weight, onHoof);
            Assert.Equal(30f, left, 4);
            List<TradeMath.VillageLoad> loads = TradeMath.WhatAVillageSends(
                new[] { 40f, 20f, 0f }, new[] { 10f, 2f, 0f }, weight, onHoof,
                50f, 0f, true, 0.25f, 7f, 0.5f, new[] { 1f }, float.NaN, left);
            Assert.Equal(3, loads.Count);
            Assert.Equal(30f, loads[0].Units[0] + loads[0].Units[1], 2);
            Assert.Equal(50f * share, loads[1].Units[0], 2);
            Assert.Equal(16f * share, loads[1].Units[1], 2);

            List<TradeMath.VillageLoad> merged = TradeMath.TheTripWithGoodsBroughtHome(loads, brought);
            Assert.Same(loads, merged);
            Assert.Equal(3, merged.Count);
            Assert.True(merged[0].Brought);
            Assert.False(merged[1].Brought);
            Assert.Equal(wait + 0.25f, merged[0].Days, 3);
            Assert.Equal(10f, merged[0].Units[2], 4);
            Assert.Equal(50f, merged[0].Units[0] + merged[0].Units[1] + 2f * merged[0].Units[2], 2);

            var none = new List<TradeMath.VillageLoad>();
            Assert.Empty(TradeMath.TheTripWithGoodsBroughtHome(none, brought));
            Assert.Same(loads, TradeMath.TheTripWithGoodsBroughtHome(loads, new[] { 0f, 9f }));
            Assert.False(TradeMath.TheTripWithGoodsBroughtHome(
                new List<TradeMath.VillageLoad>
                {
                    new TradeMath.VillageLoad { Days = 0.5f, Units = new[] { 4f, 0f, 0f }, SetOut = 0.25f }
                }, new[] { 0f, 0f, 0f })[0].Brought);
        }

        [Fact]
        public void Goods_brought_home_take_room_only_from_the_first_trip_and_animals_take_none()
        {
            float share = TradeMath.ShareVillagersLoad();
            Assert.Equal(50f, TradeMath.RoomBesideWhatIsBroughtHome(50f, new[] { 0f, 0f, 10f }, new[] { 1f, 1f, 2f },
                                                                   new[] { false, false, true }), 4);
            Assert.Equal(0f, TradeMath.RoomBesideWhatIsBroughtHome(15f, new[] { 0f, 0f, 10f }, new[] { 1f, 1f, 2f },
                                                                  new[] { false, false, false }), 4);
            Assert.True(float.IsNaN(TradeMath.RoomBesideWhatIsBroughtHome(0f, new[] { 1f }, new[] { 1f }, new[] { false })));
            Assert.True(float.IsNaN(TradeMath.RoomBesideWhatIsBroughtHome(50f, new[] { 0f }, new[] { 1f }, new[] { false })));
            Assert.True(float.IsNaN(TradeMath.RoomBesideWhatIsBroughtHome(50f, null, new[] { 1f }, new[] { false })));

            List<TradeMath.VillageLoad> full = TradeMath.WhatAVillageSends(
                new[] { 40f, 20f, 5f }, new[] { 10f, 2f, 0f }, new[] { 1f, 1f, 50f }, new[] { false, false, true },
                50f, 0f, true, 0.25f, 7f, 0.5f, new[] { 1f }, float.NaN, 0f);
            Assert.Equal(0f, full[0].Units[0] + full[0].Units[1], 4);
            Assert.Equal(5f * share, full[0].Units[2], 3);

            List<TradeMath.VillageLoad> plain = TradeMath.WhatAVillageSends(
                new[] { 40f, 20f }, new[] { 10f, 2f }, new[] { 1f, 1f }, new[] { false, false },
                0f, 0f, true, 0.25f, 7f, 0.5f, new[] { 1f });
            List<TradeMath.VillageLoad> unset = TradeMath.WhatAVillageSends(
                new[] { 40f, 20f }, new[] { 10f, 2f }, new[] { 1f, 1f }, new[] { false, false },
                0f, 0f, true, 0.25f, 7f, 0.5f, new[] { 1f }, float.NaN, float.NaN);
            Assert.Equal(plain.Count, unset.Count);
            for (int k = 0; k < plain.Count; k++) Assert.Equal(plain[k].Units[0], unset[k].Units[0], 4);
        }

        [Fact]
        public void A_gear_lines_picks_carry_the_quality_the_game_rolls_for_what_it_makes_at_its_price()
        {
            var picks = new List<(int value, int priced, float penalty, double share)>();
            TradeMath.AddTheGamesQualities(picks, 200, 0f, new List<(float priceFactor, float score)>
            {
                (1.5f, 1f), (0.5f, 2f), (2f, 0f)
            }, 1f);
            Assert.Equal(3, picks.Count);
            Assert.Equal((200, 200, 0f, 0.25d), picks[0]);
            Assert.Equal((200, 300, 0f, 0.25d), picks[1]);
            Assert.Equal((200, 100, 0f, 0.5d), picks[2]);
            var plain = new List<(int value, int priced, float penalty, double share)>();
            TradeMath.AddTheGamesQualities(plain, 200, 0f, null, 0f);
            Assert.Equal((200, 200, 0f, 1d), Assert.Single(plain));
            var (perValue, below) = TradeMath.TheGamesPicks(picks);
            Assert.Equal(new[] { 100d, 200d, 300d }, perValue);
            Assert.Equal(0.5d, below[1], 6);
            Assert.Equal(0.75d, below[2], 6);
            var (mean, value) = TradeMath.TheGamesPickWeighed(picks);
            Assert.Equal(175d, mean, 6);
            Assert.Equal(175, value);
        }

        [Fact]
        public void A_gear_lines_day_makes_as_many_runs_as_the_games_chain_of_picks_would()
        {
            Assert.Equal(0.7d + 0.49d + 0.343d + 0.2401d, TradeMath.RunsAChainOfPicksMakes(0.7d, 4), 6);
            Assert.Equal(0.4d, TradeMath.RunsAChainOfPicksMakes(0.4d, 1), 6);
            Assert.Equal(3d, TradeMath.RunsAChainOfPicksMakes(1.5d, 3), 6);
            Assert.Equal(0d, TradeMath.RunsAChainOfPicksMakes(0.5d, 0), 6);
            Assert.Equal(0d, TradeMath.RunsAChainOfPicksMakes(double.NaN, 2), 6);
        }

        [Fact]
        public void A_market_the_road_rules_out_is_one_that_could_not_beat_the_runner_up_even_at_its_fullest()
        {
            Assert.True(Marks.TheRoadRulesItOut(1000L, 5000L, 2f, 1f, 500f));
            Assert.False(Marks.TheRoadRulesItOut(1000L, 5000L, 2f, 1f, 499f));
            Assert.True(Marks.TheRoadRulesItOut(5000L, 1000L, 2f, 1f, 500f));
            Assert.True(Marks.TheRoadRulesItOut(5000L, 4000L, 2f, 0.25f, 500f));
            Assert.True(Marks.TheRoadRulesItOut(0L, 4000L, 2f, 1f, 0f));
        }

        [Fact]
        public void A_market_whose_highest_reachable_price_misses_the_margin_on_every_good_could_clear_nothing()
        {
            var paid = new TradeMath.DearFirst(Costs(100, 100), 115, 100);
            Assert.False(Marks.SomeUnitCouldClear(76, 0, 0, 2, paid, 0.15f));
            Assert.True(Marks.SomeUnitCouldClear(77, 0, 0, 2, paid, 0.15f));
            Assert.False(Marks.SomeUnitCouldClear(0, 0, 0, 2, paid, 0.15f));
            Assert.False(Marks.SomeUnitCouldClear(1000, 0, 0, 0, paid, 0.15f));
            Assert.True(Marks.SomeUnitCouldClear(40, 1, 50, 2, paid, 0.15f));
            Assert.False(Marks.SomeUnitCouldClear(40, 0, 50, 2, paid, 0.15f));
            var aged = TradeMath.DearFirst.EachAtItsOwnCost(
                new[] { new Batch { Unit = 100, Count = 1, Day = 1f } }, 100, 0, 0.15f, 20f, 10);
            Assert.True(Marks.SomeUnitCouldClear(67, 0, 0, 1, aged, 0.15f));
            Assert.False(Marks.SomeUnitCouldClear(66, 0, 0, 1, aged, 0.15f));
        }

        [Fact]
        public void A_market_ruled_out_before_pricing_is_one_whose_every_price_up_to_the_forecast_ceiling_clears_nothing()
        {
            var rng = new Random(199);
            float[] margins = { 0f, 0.05f, 0.15f, 0.4f };
            for (int trial = 0; trial < 4000; trial++)
            {
                int many = rng.Next(0, 5);
                var units = new int[many];
                for (int i = 0; i < many; i++) units[i] = rng.Next(1, 400);
                Array.Sort(units);
                Batch[] costs = Costs(units);
                for (int i = 0; costs != null && i < costs.Length; i++) costs[i].Day = rng.Next(0, 30);
                float margin = margins[rng.Next(margins.Length)];
                int worth = rng.Next(1, 400);
                int unknown = rng.Next(0, 3);
                bool ownCost = rng.Next(2) == 0;
                TradeMath.DearFirst floors = ownCost
                    ? TradeMath.DearFirst.EachAtItsOwnCost(costs, worth, unknown, margin, 30f, rng.Next(0, 2) * 10)
                    : new TradeMath.DearFirst(costs, TradeMath.WhatTheAverageCovers(worth, margin), worth, unknown);
                int unbought = rng.Next(0, 3);
                int paidFor = many;
                int loose = rng.Next(0, 400);
                int quoted = rng.Next(-5, 500);
                bool could = Marks.SomeUnitCouldClear(quoted, unbought, loose, paidFor, floors, margin);
                int top = quoted <= 0 ? 0 : TradeMath.MostAForecastCanReach(quoted);
                bool any = false;
                for (int price = 1; price <= top && !any; price++)
                    any = unbought > 0 && TradeMath.ProfitAcceptable(loose, price, margin) ||
                          paidFor > 0 && floors.WithoutTheUnknown().Clears(price, margin);
                Assert.Equal(any, could);
            }
        }

        [Fact]
        public void Villagers_take_three_fifths_of_each_good_and_set_out_about_seven_hours_after_the_warehouse_fills()
        {
            Assert.Equal(1f - 0.8f * 0.8f * 0.8f * 0.8f, TradeMath.ShareVillagersLoad(), 4);
            Assert.Equal(1f / 0.15f / 24f, TradeMath.DaysVillagersWaitFor(TradeMath.VillagersSetOutAnHourWith), 4);
            Assert.Equal(5f / 24f, TradeMath.DaysVillagersWaitFor(TradeMath.VillagersLeaveATownAnHourWith), 4);
            Assert.True(float.IsPositiveInfinity(TradeMath.DaysVillagersWaitFor(0f)));
        }

        [Fact]
        public void A_full_village_sends_its_goods_to_its_town_and_sends_again_once_its_warehouse_fills_again()
        {
            float share = TradeMath.ShareVillagersLoad();
            float wait = (1f / 0.15f - 0.5f) / 24f;
            List<TradeMath.VillageLoad> loads = TradeMath.WhatAVillageSends(
                new[] { 40f, 20f }, new[] { 10f, 2f }, new[] { 1f, 1f }, new[] { false, false },
                0f, 0f, true, 0.25f, 7f, 0.5f, new[] { 1f });
            Assert.Equal(3, loads.Count);
            Assert.Equal(wait + 0.25f, loads[0].Days, 3);
            Assert.Equal(40f * share, loads[0].Units[0], 2);
            Assert.Equal(20f * share, loads[0].Units[1], 2);
            Assert.Equal(2.5f + wait + 0.25f, loads[1].Days, 3);
            Assert.Equal((40f * (1f - share) + 30f) * share, loads[1].Units[0], 2);
            Assert.Equal(5.5f + wait + 0.25f, loads[2].Days, 3);
        }

        [Fact]
        public void A_village_sends_again_on_the_day_its_own_hour_fills_the_warehouse()
        {
            float wait = (1f / 0.15f - 0.5f) / 24f;
            List<TradeMath.VillageLoad> late = TradeMath.WhatAVillageSends(
                new[] { 40f, 20f }, new[] { 10f, 2f }, new[] { 1f, 1f }, new[] { false, false },
                0f, 0f, true, 0.25f, 7f, 0.9f, new[] { 1f });
            Assert.Equal(2.9f + wait + 0.25f, late[1].Days, 3);
            List<TradeMath.VillageLoad> early = TradeMath.WhatAVillageSends(
                new[] { 40f, 20f }, new[] { 10f, 2f }, new[] { 1f, 1f }, new[] { false, false },
                0f, 0f, true, 0.25f, 7f, 0.1f, new[] { 1f });
            Assert.Equal(3.1f + wait + 0.25f, early[1].Days, 3);
            List<TradeMath.VillageLoad> unseen = TradeMath.WhatAVillageSends(
                new[] { 40f, 20f }, new[] { 10f, 2f }, new[] { 1f, 1f }, new[] { false, false },
                0f, 0f, true, 0.25f, 7f, float.NaN, new[] { 1f });
            Assert.Equal(2.5f + wait + 0.25f, unseen[1].Days, 3);
        }

        [Fact]
        public void Villagers_away_from_home_or_short_of_room_send_later_or_less_and_a_village_that_cannot_fill_sends_nothing()
        {
            float wait = (1f / 0.15f - 0.5f) / 24f;
            List<TradeMath.VillageLoad> away = TradeMath.WhatAVillageSends(
                new[] { 40f, 20f }, new[] { 10f, 2f }, new[] { 1f, 1f }, new[] { false, false },
                0f, 1f, true, 0.25f, 7f, 0.5f, new[] { 1f });
            Assert.Equal(1f + wait + 0.25f, away[0].Days, 3);
            Assert.Equal(50f * TradeMath.ShareVillagersLoad(), away[0].Units[0], 2);

            List<TradeMath.VillageLoad> far = TradeMath.WhatAVillageSends(
                new[] { 40f, 20f }, new[] { 10f, 2f }, new[] { 1f, 1f }, new[] { false, false },
                0f, 0f, true, 2f, 10f, 0.5f, new[] { 1f });
            Assert.Equal(2, far.Count);
            Assert.Equal(wait + 2f + 4.5f / 24f + 2f + wait + 2f, far[1].Days, 3);

            List<TradeMath.VillageLoad> unraised = TradeMath.WhatAVillageSends(
                new[] { 40f, 20f }, new[] { 10f, 2f }, new[] { 1f, 1f }, new[] { false, false },
                0f, 0f, false, 0.25f, 7f, 0.5f, new[] { 1f });
            Assert.Equal(wait + 1f / 0.15f / 24f + 0.25f, unraised[0].Days, 3);

            List<TradeMath.VillageLoad> cut = TradeMath.WhatAVillageSends(
                new[] { 40f, 20f, 5f }, new[] { 10f, 2f, 0f }, new[] { 1f, 1f, 50f }, new[] { false, false, true },
                10f, 0f, true, 0.25f, 7f, 0.5f, new[] { 1f });
            Assert.Equal(10f, cut[0].Units[0] + cut[0].Units[1], 2);
            Assert.Equal(5f * TradeMath.ShareVillagersLoad(), cut[0].Units[2], 3);

            Assert.Empty(TradeMath.WhatAVillageSends(new[] { 3f }, new[] { 0f }, new[] { 1f }, new[] { false },
                                                     0f, 0f, true, 0.25f, 7f, 0.5f, new[] { 1f }));
            Assert.Empty(TradeMath.WhatAVillageSends(new[] { 60f }, new[] { 12f }, new[] { 1f }, new[] { false },
                                                     0f, 0f, true, 0.25f, 0.4f, 0.5f, new[] { 1f }));
            Assert.Empty(TradeMath.WhatAVillageSends(null, new[] { 12f }, new[] { 1f }, new[] { false },
                                                     0f, 0f, true, 0.25f, 7f, 0.5f, new[] { 1f }));
        }

        [Fact]
        public void A_looted_village_sends_nothing_until_the_day_it_recovers_and_makes_its_goods_again()
        {
            float wait = (1f / 0.15f - 0.5f) / 24f;
            List<TradeMath.VillageLoad> loads = TradeMath.WhatAVillageSends(
                new[] { 40f, 20f }, new[] { 10f, 2f }, new[] { 1f, 1f }, new[] { false, false },
                0f, 0f, true, 0.25f, 7f, 0.5f, new[] { 0f, 0f, 0f, 1f });
            Assert.Equal(2.5f + wait + 0.25f, loads[0].Days, 3);
            Assert.Equal(50f * TradeMath.ShareVillagersLoad(), loads[0].Units[0], 2);
            Assert.Empty(TradeMath.WhatAVillageSends(
                new[] { 40f, 20f }, new[] { 10f, 2f }, new[] { 1f, 1f }, new[] { false, false },
                0f, 0f, true, 0.25f, 7f, 0.5f, new[] { 0f }));
        }

        [Fact]
        public void A_village_whose_hearth_reaches_a_new_level_makes_more_and_its_warehouse_holds_more()
        {
            float wait = (1f / 0.15f - 0.5f) / 24f;
            List<TradeMath.VillageLoad> grown = TradeMath.WhatAVillageSends(
                new[] { 20f }, new[] { 6f }, new[] { 1f }, new[] { false }, 0f, 0f, true, 0.25f, 7f, 0.5f,
                new[] { 1f, 2f });
            Assert.Equal(3.5f + wait + 0.25f, grown[0].Days, 3);
            Assert.Equal(68f * TradeMath.ShareVillagersLoad(), grown[0].Units[0], 2);
            List<TradeMath.VillageLoad> level = TradeMath.WhatAVillageSends(
                new[] { 20f }, new[] { 6f }, new[] { 1f }, new[] { false }, 0f, 0f, true, 0.25f, 7f, 0.5f,
                new[] { 1f });
            Assert.Equal(1.5f + wait + 0.25f, level[0].Days, 3);
            Assert.Equal(32f * TradeMath.ShareVillagersLoad(), level[0].Units[0], 2);
        }

        [Fact]
        public void A_villages_hearth_level_and_growth_follow_the_games_steps()
        {
            Assert.Equal(0, TradeMath.HearthLevelOf(199.9f));
            Assert.Equal(1, TradeMath.HearthLevelOf(200f));
            Assert.Equal(1, TradeMath.HearthLevelOf(599.9f));
            Assert.Equal(2, TradeMath.HearthLevelOf(600f));
            Assert.Equal(4f, TradeMath.AVillageGrowsItsHearthBy(299f));
            Assert.Equal(1.2f, TradeMath.AVillageGrowsItsHearthBy(300f));
            Assert.Equal(0.2f, TradeMath.AVillageGrowsItsHearthBy(600f));
            Assert.Equal(new[] { 1f, 2f, 2f, 2f }, TradeMath.WhatAVillageMakesEachTick(196f, 4f, false, 0, 3));
            Assert.Equal(new[] { 1f, 1f, 1f }, TradeMath.WhatAVillageMakesEachTick(196f, 1f, false, 0, 2));
            Assert.Equal(new[] { 0f, 0f, 0f, 1f, 1f }, TradeMath.WhatAVillageMakesEachTick(250f, -1f, true, 3, 4));
            Assert.Equal(new[] { 0f, 0f, 0.5f }, TradeMath.WhatAVillageMakesEachTick(201f, -1f, true, 2, 2));
            Assert.Equal(new[] { 0f, 0f, 1f }, TradeMath.WhatAVillageMakesEachTick(12f, -5f, true, 2, 2));
        }

        [Fact]
        public void A_looted_village_heals_each_day_by_how_weak_its_faction_is()
        {
            Assert.Equal(0.12f, TradeMath.AVillageHealsADayBy(500f), 4);
            Assert.Equal(0.09f, TradeMath.AVillageHealsADayBy(4000f), 4);
            Assert.Equal(0.06f, TradeMath.AVillageHealsADayBy(10000f), 4);
            Assert.Equal(0.12f, TradeMath.AVillageHealsADayBy(float.NaN), 4);
            Assert.Equal(9, TradeMath.TicksAVillageHealsIn(0f, 0.12f));
            Assert.Equal(10, TradeMath.TicksAVillageHealsIn(0f, 0.1f));
            Assert.Equal(1, TradeMath.TicksAVillageHealsIn(0.88f, 0.12f));
            Assert.Equal(1, TradeMath.TicksAVillageHealsIn(1f, 0.1f));
            Assert.Equal(int.MaxValue, TradeMath.TicksAVillageHealsIn(0.5f, 0f));
        }

        [Fact]
        public void A_village_makes_its_goods_once_a_day_at_the_hour_it_was_last_seen_making_them()
        {
            Assert.Equal(0.5f, TradeMath.DaysToAVillagesNextTick(10.25d, 9.75d), 4);
            Assert.Equal(1f, TradeMath.DaysToAVillagesNextTick(10d, 10d), 4);
            Assert.True(TradeMath.DaysToAVillagesNextTick(10.9999999d, 10d) < 1E-3f);
            Assert.True(TradeMath.DaysToAVillagesNextTick(10.9999999d, 10d) > 0f);
            Assert.Equal(0.3f, TradeMath.DaysToAVillagesNextTick(12.9d, 10.2d), 3);
            Assert.Equal(TradeMath.AVillagesTickUnseen, TradeMath.DaysToAVillagesNextTick(5d, 6d));
            Assert.Equal(TradeMath.AVillagesTickUnseen, TradeMath.DaysToAVillagesNextTick(5d, double.NaN));
        }

        [Fact]
        public void Villagers_short_of_men_are_topped_up_before_they_load_and_carry_more()
        {
            Assert.Equal(19, TradeMath.IdealVillagers(12, 300f, 8f));
            Assert.Equal(22, TradeMath.IdealVillagers(12, 300f, 25f));
            Assert.Equal(430f, TradeMath.RoomOnceToppedUp(250f, 10, 19, 300f));
            Assert.Equal(250f, TradeMath.RoomOnceToppedUp(250f, 20, 19, 300f));
            Assert.Equal(350f, TradeMath.RoomOnceToppedUp(250f, 10, 19, 5f));
        }

        [Fact]
        public void A_figure_priced_for_some_units_is_scaled_to_the_units_it_is_weighed_on()
        {
            Assert.Equal(10000, TradeMath.Scaled(2000, 100, 20));
            Assert.Equal(2000, TradeMath.Scaled(400, 100, 20));
            Assert.Equal(200, TradeMath.Scaled(400, 10, 20));
            Assert.Equal(400, TradeMath.Scaled(400, 20, 20));
            Assert.Equal(400, TradeMath.Scaled(400, 100, 0));
            Assert.Equal(-500, TradeMath.Scaled(-100, 10, 2));
            Assert.Equal(int.MaxValue, TradeMath.Scaled(int.MaxValue, 3, 2));
            Assert.Equal(int.MinValue, TradeMath.Scaled(int.MinValue, 3, 2));
        }

        [Fact]
        public void The_key_by_denar_carries_the_same_numerator_over_what_it_cost()
        {
            Assert.Equal(2160f * 0.2f / (1647f * 0.9f), TradeMath.KeyByDenar(2160, 0.2f, 1f, true, 1647, 0.9f), 4);
            Assert.Equal(2160f / (1647f * 0.9f), TradeMath.KeyByDenar(2160, 0.2f, 1f, false, 1647, 0.9f), 4);
            Assert.Equal(2160f * 0.2f * 0.8f / (1647f * 0.9f),
                         TradeMath.KeyByDenar(2160, 0.2f, 0.8f, true, 1647, 0.9f), 4);
            Assert.Equal(0f, TradeMath.KeyByDenar(2160, 1f, 1f, true, 0, 0.9f));
            Assert.Equal(0f, TradeMath.KeyByDenar(0, 1f, 1f, true, 1647, 0.9f));
            Assert.Equal(TradeMath.KeyByDenar(100, 1f, 1f, true, 500, 0.5f),
                         TradeMath.KeyByDenar(100, 1f, 1f, true, 500, 0.05f));
        }

        [Fact]
        public void A_real_ride_is_never_counted_as_quicker_than_the_rough_guess_it_replaces()
        {
            Assert.Equal(1.25f, TradeMath.HowMuchLongerTheRideIs(0.8f, 1.0f), 4);
            Assert.Equal(1f, TradeMath.HowMuchLongerTheRideIs(1.0f, 1.0f), 4);
            Assert.Equal(1f, TradeMath.HowMuchLongerTheRideIs(1.0f, 0.9f), 4);
            Assert.True(float.IsNaN(TradeMath.HowMuchLongerTheRideIs(0f, 1.0f)));
            Assert.True(float.IsNaN(TradeMath.HowMuchLongerTheRideIs(-1f, 1.0f)));
            Assert.True(float.IsNaN(TradeMath.HowMuchLongerTheRideIs(1.0f, 0f)));
            Assert.True(float.IsNaN(TradeMath.HowMuchLongerTheRideIs(1.0f, float.NaN)));
            Assert.True(float.IsNaN(TradeMath.HowMuchLongerTheRideIs(1.0f, float.PositiveInfinity)));
            Assert.True(float.IsNaN(TradeMath.HowMuchLongerTheRideIs(1f, TradeMath.LongestARideRunsOver * 2f)));
            Assert.Equal(TradeMath.LongestARideRunsOver,
                         TradeMath.HowMuchLongerTheRideIs(1f, TradeMath.LongestARideRunsOver), 4);
        }

        [Fact]
        public void The_stretch_taken_for_unwalked_pairs_is_the_upper_quartile_of_what_was_walked()
        {
            var walked = new List<float> { 1.02f, 1.05f, 1.10f, 1.18f, 1.25f, 1.31f, 1.44f, 1.60f };
            walked.Sort();
            float upper = TradeMath.Quantile(walked, 0.75f);
            float middle = TradeMath.Quantile(walked, 0.5f);
            Assert.True(upper > middle);
            Assert.Equal(1.3425f, upper, 4);
            Assert.True(upper >= 1f);
        }

        [Fact]
        public void A_profit_a_day_for_each_denar_is_the_profit_a_day_over_what_it_cost()
        {
            Assert.Equal(TradeMath.PerDay(960, 0.9f) / 732f, TradeMath.PerDenarADay(960, 732, 0.9f), 5);
            Assert.Equal(0f, TradeMath.PerDenarADay(960, 0, 0.9f));
        }

        [Fact]
        public void A_sell_market_no_price_could_make_clear_your_margin_is_passed_over_before_it_is_priced()
        {
            Assert.True(TradeMath.NoPriceCouldClearTheMargin(100, 60, 1f, 0.1f));
            Assert.False(TradeMath.NoPriceCouldClearTheMargin(100, 200, 1f, 0.1f));
            Assert.False(TradeMath.NoPriceCouldClearTheMargin(100, 0, 1f, 0.1f));
            Assert.False(TradeMath.NoPriceCouldClearTheMargin(100, 60, float.NaN, 0.1f));
            Assert.False(TradeMath.NoPriceCouldClearTheMargin(100, 60, -1f, 0.1f));
            Assert.True(TradeMath.NoPriceCouldClearTheMargin(0, 60, 1f, 0.1f));
        }

        [Fact]
        public void Passing_a_sell_market_over_on_the_most_a_price_could_reach_never_drops_one_its_real_price_would_keep()
        {
            int looked = 0, passed = 0;
            foreach (int openingBuy in new[] { 1, 40, 300, 2000 })
                foreach (int quotedSell in new[] { 1, 50, 310, 2400 })
                    foreach (float safety in new[] { 0.5f, 0.9f, 1f })
                        foreach (float margin in new[] { 0f, 0.1f, 0.5f })
                        {
                            looked++;
                            if (!TradeMath.NoPriceCouldClearTheMargin(openingBuy, quotedSell, safety, margin)) continue;
                            passed++;
                            int upper = TradeMath.MostAForecastCanReach(quotedSell);
                            for (int openingSell = 0; openingSell <= upper; openingSell += Math.Max(1, upper / 7))
                                Assert.False(TradeMath.BuyAcceptable(openingBuy,
                                                                     TradeMath.Realizable(openingSell, safety), margin));
                        }
            Assert.Equal(144, looked);
            Assert.Equal(PassedOverOnTheMargin, passed);
        }

        private const int PassedOverOnTheMargin = 72;

        [Fact]
        public void A_sell_market_the_shortest_road_could_not_make_pay_is_passed_over_before_its_road_is_walked()
        {
            Assert.True(TradeMath.NoRoadCouldMakeIt(100, 120, 4, 6f, true, 100f));
            Assert.False(TradeMath.NoRoadCouldMakeIt(100, 120, 4, 6f, true, 10f));
            Assert.False(TradeMath.NoRoadCouldMakeIt(100, 120, 4, 6f, false, 100f));
            Assert.False(TradeMath.NoRoadCouldMakeIt(100, 0, 4, 6f, true, 100f));
            Assert.False(TradeMath.NoRoadCouldMakeIt(100, 120, 0, 6f, true, 100f));
            Assert.False(TradeMath.NoRoadCouldMakeIt(400, 120, 4, 6f, true, 100f));
            Assert.False(TradeMath.NoRoadCouldMakeIt(100, 120, 4, float.NaN, true, 100f));
            Assert.False(TradeMath.NoRoadCouldMakeIt(100, 120, 4, -1f, true, 100f));
        }

        [Fact]
        public void A_pair_passed_over_at_the_most_its_Conf_could_be_never_held_a_route_that_beats_the_one_found()
        {
            var rng = new Random(287);
            int passed = 0;
            for (int i = 0; i < 200000; i++)
            {
                int buy = rng.Next(1, 400);
                int quoted = rng.Next(1, 700);
                int stocked = rng.Next(1, 80);
                int fits = rng.Next(1, 120);
                float soonest = (float)rng.NextDouble() * 20f;
                float key = (float)rng.NextDouble() * 300f;
                int mayCarry = TradeMath.UnitsARouteMayCarry(stocked, fits);
                if (!TradeMath.NoRoadCouldMakeIt(buy, quoted, mayCarry, soonest, true, key,
                                                 Confidence.MostItCanBe(soonest)))
                    continue;
                passed++;
                float days = rng.Next(4) == 0 ? soonest : soonest + (float)rng.NextDouble() * 10f;
                int sell = rng.Next(4) == 0 ? TradeMath.MostAForecastCanReach(quoted)
                                            : rng.Next(1, TradeMath.MostAForecastCanReach(quoted) + 1);
                int units = rng.Next(4) == 0 ? Math.Min(stocked, fits) : rng.Next(1, Math.Min(stocked, fits) + 1);
                int flat = (sell - buy) * units;
                int profit = flat - rng.Next(0, 3) * units;
                if (profit <= 0) continue;
                float conf = Confidence.Of(rng.Next(2) == 0, flat, rng.Next(0, 300), units, days,
                                           rng.Next(0, 9), rng.Next(3) == 0 ? -1f : (float)rng.NextDouble() * 9f,
                                           rng.Next(3) == 0 ? Confidence.NotKnown : (float)rng.NextDouble() * 20f,
                                           days - soonest > 0f ? (float)rng.NextDouble() * (days - soonest) : 0f);
                float trust = Confidence.AsPromisesHaveHeld(1f, rng.Next(0, 60), (float)rng.NextDouble() * 1.5f);
                Assert.True(TradeMath.PerDay(profit, days) * conf * trust <= key);
            }
            Assert.True(passed > 1000);
        }

        [Fact]
        public void The_route_scan_picks_the_same_route_with_every_pass_over_at_its_Conf_as_with_none()
        {
            var rng = new Random(2087);
            int skipped = 0;
            for (int item = 0; item < 1500; item++)
            {
                float safety = new[] { 0.6f, 0.85f, 1f }[rng.Next(3)];
                float margin = new[] { 0f, 0.15f, 0.3f }[rng.Next(3)];
                var pairs = new List<ConfPair>();
                int many = rng.Next(1, 60);
                for (int i = 0; i < many; i++)
                {
                    float days = 0.1f + (float)rng.NextDouble() * 15f;
                    pairs.Add(new ConfPair
                    {
                        Buy = rng.Next(1, 400), Quoted = rng.Next(1, 600),
                        Landed = rng.Next(3) == 0 ? 0 : rng.Next(-40, 41), Walked = rng.Next(-10, 1200),
                        Stocked = rng.Next(1, 60), Fits = rng.Next(5) == 0 ? 0 : rng.Next(1, 90),
                        Till = rng.Next(3) == 0 ? 0 : rng.Next(0, 20000), Days = days,
                        Soonest = days * (float)rng.NextDouble(), Simulated = rng.Next(2) == 0,
                        Shelf = rng.Next(0, 200), Caravans = rng.Next(0, 9),
                        Age = rng.Next(3) == 0 ? -1f : (float)rng.NextDouble() * 9f,
                        RunsOut = rng.Next(3) == 0 ? Confidence.NotKnown : (float)rng.NextDouble() * 20f,
                        Trust = Confidence.AsPromisesHaveHeld(1f, rng.Next(0, 60), (float)rng.NextDouble() * 1.5f)
                    });
                }
                var plain = ConfScan(pairs, false, safety, margin, out _);
                var quick = ConfScan(pairs, true, safety, margin, out int passed);
                skipped += passed;
                Assert.Equal(plain, quick);
            }
            Assert.True(skipped > 1000);
        }

        private struct ConfPair
        {
            public int Buy, Quoted, Landed, Walked, Stocked, Fits, Till, Shelf, Caravans;
            public float Days, Soonest, Age, RunsOut, Trust;
            public bool Simulated;
        }

        private static (int at, float key) ConfScan(List<ConfPair> pairs, bool passOver, float safety, float margin,
                                                    out int passed)
        {
            int bestAt = -1;
            float bestKey = 0f;
            passed = 0;
            for (int i = 0; i < pairs.Count; i++)
            {
                ConfPair p = pairs[i];
                bool beaten = bestAt >= 0;
                int mayCarry = TradeMath.UnitsARouteMayCarry(p.Stocked, p.Fits);
                if (passOver && TradeMath.NoRoadCouldMakeIt(p.Buy, p.Quoted, mayCarry, p.Soonest, beaten, bestKey,
                                                            Confidence.MostItCanBe(p.Soonest)))
                {
                    passed++;
                    continue;
                }
                if (passOver && TradeMath.NoOpeningPriceCouldMakeIt(p.Buy, p.Quoted, p.Landed, mayCarry, p.Days, beaten,
                                                                    bestKey, safety, margin,
                                                                    Confidence.MostItCanBe(p.Days)))
                {
                    passed++;
                    continue;
                }
                int openingSell = p.Landed == 0 ? p.Quoted : TradeMath.ForecastWithin(p.Quoted, p.Walked);
                if (!TradeMath.BuyAcceptable(p.Buy, TradeMath.Realizable(openingSell, safety), margin)) continue;
                int qtyCap = p.Till > 0 ? Math.Min(p.Stocked, p.Till / openingSell) : p.Stocked;
                if (qtyCap <= 0 || p.Fits <= 0) continue;
                float ceiling = (float)(openingSell - p.Buy) * Math.Min(qtyCap, p.Fits);
                if (passOver && beaten && TradeMath.PerDay(ceiling, p.Days) * Confidence.MostItCanBe(p.Days) <= bestKey)
                {
                    passed++;
                    continue;
                }
                int units = Math.Min(qtyCap, p.Fits);
                int flat = units * (openingSell - p.Buy);
                int profit = flat - units * (units - 1) / 2;
                if (profit <= 0) continue;
                float conf = Confidence.Of(p.Simulated, flat, p.Shelf, units, p.Days, p.Caravans, p.Age,
                                           p.RunsOut, p.Days - p.Soonest);
                float score = TradeMath.PerDay(profit, p.Days) * conf * p.Trust;
                if (beaten && score <= bestKey) continue;
                bestAt = i;
                bestKey = score;
            }
            return (bestAt, bestKey);
        }

        [Fact]
        public void A_route_may_carry_no_more_than_the_shelf_holds_or_your_cargo_has_room_for()
        {
            Assert.Equal(4, TradeMath.UnitsARouteMayCarry(10, 4));
            Assert.Equal(10, TradeMath.UnitsARouteMayCarry(10, 40));
            Assert.Equal(10, TradeMath.UnitsARouteMayCarry(10, 10));
            Assert.Equal(10, TradeMath.UnitsARouteMayCarry(10, 0));
            Assert.Equal(10, TradeMath.UnitsARouteMayCarry(10, -3));
            Assert.Equal(0.3f, TradeMath.NoMoreThanWhole(0.3f));
            Assert.Equal(1f, TradeMath.NoMoreThanWhole(1.5f));
            Assert.Equal(1f, TradeMath.NoMoreThanWhole(0f));
            Assert.Equal(1f, TradeMath.NoMoreThanWhole(-1f));
            Assert.Equal(1f, TradeMath.NoMoreThanWhole(float.NaN));
            Assert.True(TradeMath.NoRoadCouldMakeIt(100, 120, 4, 6f, true, 50f, 0.5f));
            Assert.False(TradeMath.NoRoadCouldMakeIt(100, 120, 4, 6f, true, 50f));
            Assert.False(TradeMath.NoRoadCouldMakeIt(100, 120, 4, 6f, true, 50f, float.NaN));
        }

        [Fact]
        public void The_shortest_ride_over_a_measured_road_counts_its_land_and_never_more_than_its_length()
        {
            Assert.Equal(7f, TradeMath.ShortestOnLand(RoadOf((Else, 1, 0, 3f), (Plain, 2, 0, 4f)), 7f), 4);
            Assert.Equal(6.5f, TradeMath.ShortestOnLand(RoadOf((Else, 1, 0, 3f), (Plain, 2, 0, 4f)), 6.5f), 4);
            Assert.Equal(7f, TradeMath.ShortestOnLand(RoadOf((Else, 1, 0, 3f), (Plain, 2, 0, 4f)), 10f), 4);
            var skipped = RoadOf((Else, 1, 0, 5f));
            skipped.Insert(0, new TradeMath.Run { Ground = Else, Face = 0, Cell = 0, Length = -2f });
            Assert.Equal(5f, TradeMath.ShortestOnLand(skipped, 9f), 4);
            Assert.Equal(0f, TradeMath.ShortestOnLand(RoadOf((Else, 1, 0, 3f), (Sea, 2, 0, 4f)), 7f));
            var odd = RoadOf((Else, 1, 0, 3f));
            odd.Add(new TradeMath.Run { Ground = Else, Face = 2, Cell = 0, Length = float.NaN });
            Assert.Equal(0f, TradeMath.ShortestOnLand(odd, 7f));
            Assert.Equal(0f, TradeMath.ShortestOnLand(RoadOf((Else, 1, 0, 3f)), 0f));
            Assert.Equal(0f, TradeMath.ShortestOnLand(RoadOf((Else, 1, 0, 3f)), float.NaN));
            Assert.Equal(0f, TradeMath.ShortestOnLand(RoadOf((Else, 1, 0, 3f)), float.PositiveInfinity));
            Assert.Equal(0f, TradeMath.ShortestOnLand(null, 7f));
        }

        [Fact]
        public void No_ride_over_a_land_road_is_quicker_than_its_length_at_the_partys_best_pace()
        {
            var rng = new Random(1105);
            for (int i = 0; i < 4000; i++)
            {
                var road = new List<TradeMath.Run>();
                float length = 0f;
                int runs = rng.Next(1, 12);
                for (int k = 0; k < runs; k++)
                {
                    float piece = (float)rng.NextDouble() * 20f;
                    TradeMath.AddRun(road, rng.Next(0, TradeMath.GroundSea), k, rng.Next(0, 3), piece);
                    length += piece;
                }
                float Factor(float low, float high) => low + (float)rng.NextDouble() * (high - low);
                var pace = new TradeMath.Pace
                {
                    Base = Factor(1f, 9f), Rest = Factor(-0.2f, 0.2f), Day = Factor(-0.1f, 0.2f),
                    Night = Factor(-0.5f, 0.1f), Snow = Factor(-0.3f, 0.1f), Wet = Factor(-0.3f, 0.1f),
                    Slow = Factor(-0.6f, 0.1f), SlowHours = rng.NextDouble() * 12d, Sea = Factor(1f, 9f),
                    Even = rng.Next(5) == 0
                };
                for (int g = 0; g < TradeMath.Grounds; g++) pace.OnGround[g] = Factor(-0.4f, 0.3f);
                var sky = new SkyOf();
                for (int c = 0; c < 3; c++)
                    for (int turn = 0; turn < 3; turn++)
                        sky.Set(c, rng.NextDouble() * 60d, rng.Next(2) == 0, rng.Next(2) == 0);
                float measured = rng.Next(3) == 0 ? length * Factor(0.98f, 1.02f) : length;
                float shortest = TradeMath.ShortestOnLand(road, measured);
                float soonest = TradeMath.DaysAtBestSpeed(shortest, pace.BestOnLand, 0f) *
                                TradeMath.ARideIsNeverShorterThanItsRoadBy;
                float ridden = pace.Even
                    ? TradeMath.DaysAtSpeed(measured, 1f, pace.Base, pace.Afloat)
                    : TradeMath.DaysAlong(road, pace, sky, rng.NextDouble() * 72d, 6, 20, rng.Next(2) == 0, null);
                Assert.True(soonest <= ridden, "ride " + ridden + " came in under the soonest " + soonest);
            }
        }

        [Fact]
        public void A_sell_market_close_enough_to_beat_the_best_route_keeps_its_road_walked()
        {
            Assert.False(TradeMath.NoRoadCouldMakeIt(100, 400, 10, 0.5f, true, 1000f));
            Assert.True(TradeMath.NoRoadCouldMakeIt(100, 400, 10, 40f, true, 1000f));
        }

        [Fact]
        public void Passing_a_sell_market_over_on_the_shortest_road_never_drops_one_its_real_road_would_have_kept()
        {
            int looked = 0, passed = 0;
            foreach (int openingBuy in new[] { 1, 40, 300, 2000 })
                foreach (int quotedSell in new[] { 1, 50, 310, 2400 })
                    foreach (int stocked in new[] { 1, 3, 20, 400 })
                        foreach (float soonest in new[] { 0.01f, 0.4f, 2.5f, 19f })
                            foreach (float longer in new[] { 0f, 0.3f, 4f, 55f })
                                foreach (float bestKey in new[] { 0.01f, 7f, 180f, 9000f })
                                {
                                    looked++;
                                    if (!TradeMath.NoRoadCouldMakeIt(openingBuy, quotedSell, stocked, soonest,
                                                                     true, bestKey)) continue;
                                    passed++;
                                    float most = (float)(TradeMath.MostAForecastCanReach(quotedSell) - openingBuy) * stocked;
                                    Assert.True(TradeMath.PerDay(most, soonest + longer) <= bestKey);
                                }
            Assert.Equal(4096, looked);
            Assert.Equal(724, passed);
        }

        [Fact]
        public void A_face_and_a_weather_cell_are_kept_apart_in_one_region()
        {
            foreach (int face in new[] { -1, 0, 7, int.MaxValue })
                foreach (int cell in new[] { -1, 0, 1023, int.MaxValue })
                {
                    long region = TradeMath.RegionOf(face, cell);
                    Assert.Equal(face, TradeMath.FaceOfRegion(region));
                    Assert.Equal(cell, TradeMath.CellOfRegion(region));
                }
        }

        [Fact]
        public void A_leg_that_stays_on_one_face_is_looked_up_once_for_each_step()
        {
            int lookups = 0;
            List<TradeMath.Piece> pieces = PiecesAlong(10f, 1f, at => { lookups++; return 7; });
            Assert.Single(pieces);
            Assert.Equal(10f, pieces[0].Length, 4);
            Assert.Equal(11, lookups);
            Assert.Empty(PiecesAlong(0f, 1f, at => 7));
            Assert.Empty(PiecesAlong(float.NaN, 1f, at => 7));
            Assert.Single(PiecesAlong(0.004f, 1f, at => 7));
        }

        [Fact]
        public void A_party_whose_snow_slowdown_has_not_caught_up_yet_keeps_its_speed_until_the_next_face()
        {
            var road = RoadOf((Else, 1, 0, 10f), (Else, 2, 0, 20f));
            var sky = new SkyOf().Set(0, 0d, true, true);
            TradeMath.Pace pace = PaceOf(6f, snow: -0.125f, wet: -0.09f);
            pace.SnowAtStart = false;
            Assert.Equal(10d / 4.55d + 20d / 3.925d, HoursAlong(road, pace, sky, 4d, null, false), 3);
            Assert.Equal(30d / 3.925d, HoursAlong(road, pace, sky, 4d, null, true), 3);
        }

        [Fact]
        public void A_party_whose_speed_could_not_be_read_rides_at_one_pace_everywhere()
        {
            TradeMath.Pace pace = TradeMath.Pace.AllAt(5f, 8f);
            var road = RoadOf((Forest, 1, 0, 25f), (Sea, 2, 0, 40f));
            var sky = new SkyOf().Set(0, 0d, true, true);
            Assert.Equal(6d + 6d, HoursAlong(road, pace, sky, 20d), 3);
            Assert.Equal(5f, pace.BestOnLand);
        }

        [Fact]
        public void A_ride_into_the_night_slows_down_at_sunset()
        {
            var tally = new TradeMath.Tally();
            var road = RoadOf((Else, 1, 0, 20f));
            Assert.Equal(2d + 10d / 3.75d, HoursAlong(road, PaceOf(6f, night: -0.25f), null, 20d, tally), 3);
            Assert.Equal(10d / 3.75d, tally.Night, 3);
        }

        [Fact]
        public void A_ride_is_priced_at_the_speed_the_party_has_by_day()
        {
            Assert.Equal(5f, TradeMath.SpeedByDay(3.75f, 3.75f, 5f), 4);
            Assert.Equal(6f, TradeMath.SpeedByDay(4.5f, 3.75f, 5f), 4);
            Assert.Equal(4f, TradeMath.SpeedByDay(4f, 4f, 4f));
        }

        [Fact]
        public void A_ride_looked_at_by_night_is_slowed_only_until_sunrise()
        {
            var road = RoadOf((Else, 1, 0, 20f));
            Assert.Equal(2d + 12.5d / 5d, HoursAlong(road, PaceOf(6f, night: -0.25f), null, 0d), 3);
        }

        [Fact]
        public void A_ride_of_several_days_counts_every_night_on_the_way()
        {
            var tally = new TradeMath.Tally();
            var road = RoadOf((Else, 1, 0, 360f));
            Assert.Equal(75d, HoursAlong(road, PaceOf(6f, night: -0.25f), null, 2d, tally), 3);
            Assert.Equal(12d, tally.Night, 3);
        }

        [Fact]
        public void A_ride_set_off_at_a_clock_too_far_ahead_to_tell_the_hours_apart_keeps_one_light_the_whole_way()
        {
            var road = RoadOf((Else, 1, 0, 50f));
            TradeMath.Pace pace = PaceOf(6f, night: -0.25f);
            foreach (double start in new[] { 1e17d, 1e5d + float.MaxValue * 24d })
            {
                double hours = HoursAlong(road, pace, null, start);
                Assert.True(Math.Abs(hours - 10d) < 1e-3 || Math.Abs(hours - 50d / 3.75d) < 1e-3, hours.ToString());
            }
        }

        [Fact]
        public void A_ride_that_ends_before_sunset_is_all_at_the_day_speed()
        {
            var road = RoadOf((Else, 1, 0, 50f));
            Assert.Equal(10d, HoursAlong(road, PaceOf(6f, night: -0.25f), TradeMath.ClearSky.Always, 4d), 3);
        }

        [Fact]
        public void A_ride_that_starts_disorganized_is_slowed_only_while_it_lasts()
        {
            var tally = new TradeMath.Tally();
            var road = RoadOf((Else, 1, 0, 20f));
            TradeMath.Pace pace = PaceOf(6f, night: -0.25f, slow: -0.4f, slowHours: 2d);
            Assert.Equal(2d + 14d / 5d, HoursAlong(road, pace, null, 4d, tally), 3);
            Assert.Equal(2d, tally.Slow, 3);
        }

        [Fact]
        public void A_second_leg_starts_with_only_what_is_left_of_the_disorganized_hours()
        {
            TradeMath.Pace pace = PaceOf(6f, slow: -0.4f, slowHours: 5d);
            Assert.Same(pace, pace.After(0d));
            Assert.Equal(2d, pace.After(3d).SlowHours, 6);
            Assert.Equal(0d, pace.After(9d).SlowHours);
            Assert.Equal(5d, pace.SlowHours);
            Assert.Same(pace.OnGround, pace.After(3d).OnGround);
            Assert.Equal(6d, pace.After(-1d).SlowHours, 6);
            Assert.Same(pace, pace.After(double.NaN));
            TradeMath.Pace calm = PaceOf(6f);
            Assert.Same(calm, calm.After(3d));
        }

        [Fact]
        public void A_weather_turn_handed_to_a_ride_is_always_found_again_at_the_moment_it_was_handed()
        {
            var at = new List<double> { double.NegativeInfinity, 0.1d, 0.7d, 4.1d, 8.1d };
            foreach (double from in new[] { 0d, 0.3d, 1e-7d, 1234.567d, -2.2d })
                for (int k = 1; k < at.Count; k++)
                {
                    double handed = at[k] - from;
                    Assert.Equal(k, TradeMath.LastAtOrBefore(at, from, handed));
                    Assert.Equal(k - 1, TradeMath.LastAtOrBefore(at, from, handed - 1e-6d));
                }
        }

        [Fact]
        public void Every_face_a_straight_leg_crosses_is_found_to_within_a_hundredth_of_a_step()
        {
            long RegionAt(float at) => at < 2.5f ? 1 : at < 2.53f ? 2 : at < 7f ? 3 : 4;
            List<TradeMath.Piece> pieces = PiecesAlong(10f, 1f, RegionAt);
            Assert.Equal(new long[] { 1, 2, 3, 4 }, pieces.ConvertAll(p => p.Region).ToArray());
            Assert.Equal(2.5f, pieces[0].Length, 2);
            Assert.Equal(0.03f, pieces[1].Length, 2);
            Assert.Equal(4.47f, pieces[2].Length, 2);
            Assert.Equal(3f, pieces[3].Length, 2);
            float sum = 0f;
            foreach (TradeMath.Piece piece in pieces) sum += piece.Length;
            Assert.Equal(10f, sum, 4);
        }

        [Fact]
        public void Every_ride_hands_back_a_real_number_whatever_it_is_handed()
        {
            float[] odd = { float.NaN, float.PositiveInfinity, float.NegativeInfinity, -3f, 0f, 1e-30f, 5f };
            foreach (float a in odd)
                foreach (float b in odd)
                {
                    TradeMath.Pace pace = PaceOf(a, night: b, wet: b, snow: a, slow: b, slowHours: a);
                    pace.Sea = b;
                    var road = RoadOf((Else, 1, 0, 10f), (Sea, 2, 1, 5f));
                    road.Add(new TradeMath.Run { Length = a, Ground = Else, Face = 3, Cell = 1 });
                    foreach (double start in new[] { double.NaN, double.PositiveInfinity, -7d, 23.99d })
                    {
                        float days = TradeMath.DaysAlong(road, pace, new SkyOf().Set(0, 1d, true, true), start, 2, 22,
                                                         false, new TradeMath.Tally());
                        Assert.False(float.IsNaN(days));
                        Assert.True(days >= 0f);
                        Assert.True(days == TradeMath.FurthestThereIs || !TradeMath.OutOfReach(days));
                    }
                }
            Assert.Equal(0f, TradeMath.DaysAlong(null, PaceOf(5f), null, 3d, 2, 22, true, null));
            Assert.Equal(0f, TradeMath.DaysAlong(RoadOf((Else, 1, 0, 5f)), null, null, 3d, 2, 22, true, null));
        }

        [Fact]
        public void Night_falls_at_sunset_and_lifts_at_sunrise_as_the_game_has_it()
        {
            Assert.False(TradeMath.DarkAt(21.99, 2, 22));
            Assert.True(TradeMath.DarkAt(22, 2, 22));
            Assert.True(TradeMath.DarkAt(1.99, 2, 22));
            Assert.False(TradeMath.DarkAt(2, 2, 22));
            Assert.True(TradeMath.DarkAt(46, 2, 22));
            Assert.True(TradeMath.DarkAt(10, 22, 2));
            Assert.False(TradeMath.DarkAt(10, 0, 24));
            Assert.Equal(22d, TradeMath.NextTurnOfLight(10, 2, 22));
            Assert.Equal(26d, TradeMath.NextTurnOfLight(22, 2, 22));
            Assert.Equal(2d, TradeMath.NextTurnOfLight(1, 2, 22));
            Assert.Equal(26d, TradeMath.NextTurnOfLight(23.5, 2, 22));
            Assert.Equal(double.PositiveInfinity, TradeMath.NextTurnOfLight(10, 0, 24));
            Assert.Equal(double.PositiveInfinity, TradeMath.NextTurnOfLight(10, 22, 2));
        }

        [Fact]
        public void Rain_that_falls_on_the_road_slows_a_mounted_party_from_the_moment_it_falls()
        {
            var tally = new TradeMath.Tally();
            var road = RoadOf((Else, 1, 0, 30f));
            var sky = new SkyOf().Set(0, 2d, true, false);
            Assert.Equal(2d + 20d / 4.55d, HoursAlong(road, PaceOf(6f, wet: -0.09f), sky, 4d, tally), 3);
            Assert.Equal(20d / 4.55d, tally.Wet, 3);
        }

        [Fact]
        public void Riding_into_a_snowy_stretch_on_the_same_wet_ground_waits_for_the_next_face()
        {
            var road = RoadOf((Else, 1, 0, 10f), (Else, 1, 1, 5f), (Else, 2, 1, 10f));
            var sky = new SkyOf().Set(0, 0d, true, false).Set(1, 0d, true, true);
            TradeMath.Pace pace = PaceOf(6f, snow: -0.125f, wet: -0.09f);
            Assert.Equal(15d / 4.55d + 10d / 3.925d, HoursAlong(road, pace, sky, 4d), 3);
        }

        [Fact]
        public void Riding_out_of_the_rain_lifts_the_wet_ground_slowdown_at_the_edge_of_the_rain()
        {
            var tally = new TradeMath.Tally();
            var road = RoadOf((Else, 1, 0, 9.1f), (Else, 1, 1, 10f));
            var sky = new SkyOf().Set(0, 0d, true, false);
            Assert.Equal(2d + 2d, HoursAlong(road, PaceOf(6f, wet: -0.09f), sky, 4d, tally), 3);
            Assert.Equal(2d, tally.Wet, 3);
        }

        [Fact]
        public void Snow_that_falls_on_dry_ground_slows_the_party_at_once()
        {
            var road = RoadOf((Else, 1, 0, 10f), (Else, 2, 0, 20f));
            var sky = new SkyOf().Set(0, 1d, true, true);
            TradeMath.Pace pace = PaceOf(6f, snow: -0.125f, wet: -0.09f);
            Assert.Equal(1d + 25d / 3.925d, HoursAlong(road, pace, sky, 4d), 3);
        }

        [Fact]
        public void Snow_that_falls_on_ground_already_wet_slows_the_party_from_the_next_face_as_the_game_does()
        {
            var road = RoadOf((Else, 1, 0, 10f), (Else, 2, 0, 20f));
            var sky = new SkyOf().Set(0, 0d, true, false).Set(0, 1d, true, true);
            TradeMath.Pace pace = PaceOf(6f, snow: -0.125f, wet: -0.09f);
            Assert.Equal(10d / 4.55d + 20d / 3.925d, HoursAlong(road, pace, sky, 4d), 3);
        }

        [Fact]
        public void The_forest_slows_the_party_down_only_on_the_stretch_that_runs_through_it()
        {
            var road = RoadOf((Plain, 1, 0, 10f), (Forest, 2, 0, 12f), (Plain, 3, 0, 5f));
            Assert.Equal(2d + 3d + 1d, HoursAlong(road, PaceOf(6f, forest: -0.2f), null, 4d), 3);
        }

        [Fact]
        public void The_ground_on_a_road_is_kept_in_order_with_each_run_of_one_kind_joined_up()
        {
            var road = RoadOf((Plain, 1, 0, 1f), (Plain, 1, 0, 0.5f), (Forest, 2, 0, 2f), (Forest, 2, 1, 1f),
                              (Plain, 3, 1, 0f), (Plain, 3, 1, float.NaN), (Plain, 3, 1, 4f));
            Assert.Equal(4, road.Count);
            Assert.Equal(1.5f, road[0].Length);
            Assert.Equal(TradeMath.GroundForest, road[1].Ground);
            Assert.Equal(1, road[2].Cell);
            Assert.Equal(5.5f, TradeMath.LengthOn(road, TradeMath.GroundPlain));
            Assert.Equal(3f, TradeMath.LengthOn(road, TradeMath.GroundForest));
            Assert.Equal(8.5f, TradeMath.LengthOn(road, -1));
            Assert.Equal(0f, TradeMath.LengthOn(null, -1));
        }

        [Fact]
        public void The_quick_estimate_never_says_a_road_takes_longer_than_riding_it_does()
        {
            TradeMath.Pace pace = PaceOf(6f, night: -0.25f, forest: -0.2f, snow: -0.125f, wet: -0.09f, slow: -0.4f,
                                         slowHours: 3d);
            pace.OnGround[TradeMath.GroundPlain] = 0.05f;
            pace.Day = 0.02f;
            pace.Sea = 4f;
            var sky = new SkyOf().Set(0, 0d, true, false).Set(0, 5d, true, true).Set(1, 2d, false, false);
            var roads = new[]
            {
                RoadOf((Plain, 1, 0, 40f)),
                RoadOf((Else, 1, 0, 10f), (Forest, 2, 1, 8f), (Else, 3, 1, 20f)),
                RoadOf((Forest, 1, 1, 200f), (Sea, 2, 1, 50f))
            };
            foreach (var road in roads)
                for (int start = 0; start < 24; start += 3)
                {
                    float quick = TradeMath.DaysAtBestSpeed(TradeMath.LengthOn(road, -1), pace.BestOnLand, pace.Sea);
                    Assert.True(quick <= TradeMath.DaysAlong(road, pace, sky, start, 2, 22, true, null) + 1e-5f);
                }
        }

        [Fact]
        public void The_sea_is_crossed_at_the_fleet_speed_whatever_the_hour()
        {
            TradeMath.Pace pace = PaceOf(6f, night: -0.25f);
            pace.Sea = 9f;
            var road = RoadOf((Sea, TradeMath.Unread, TradeMath.Unread, 30f));
            Assert.Equal(4d, HoursAlong(road, pace, null, 21d), 3);
        }

        [Fact]
        public void The_speed_by_day_never_slows_a_party_down_or_trusts_a_reading_that_is_not_a_number()
        {
            Assert.Equal(4f, TradeMath.SpeedByDay(4f, 4f, 3f));
            Assert.Equal(4f, TradeMath.SpeedByDay(4f, 0f, 5f));
            Assert.Equal(4f, TradeMath.SpeedByDay(4f, 3.75f, float.NaN));
            Assert.Equal(4f, TradeMath.SpeedByDay(4f, 3.75f, float.PositiveInfinity));
            Assert.Equal(0f, TradeMath.SpeedByDay(0f, 3.75f, 5f));
            Assert.True(float.IsNaN(TradeMath.SpeedByDay(float.NaN, 3.75f, 5f)));
        }

        [Fact]
        public void The_weather_comes_round_to_each_place_in_the_order_the_game_updates_it()
        {
            Assert.Equal(0, TradeMath.TurnsUntil(5, 5, 1024));
            Assert.Equal(3, TradeMath.TurnsUntil(8, 5, 1024));
            Assert.Equal(1021, TradeMath.TurnsUntil(2, 5, 1024));
            Assert.Equal(0, TradeMath.TurnsUntil(2, 5, 0));
            var at = new List<double> { 0d, 4d, 8d };
            Assert.Equal(-1, TradeMath.LastAtOrBefore(at, 0d, -0.5d));
            Assert.Equal(0, TradeMath.LastAtOrBefore(at, 0d, 0d));
            Assert.Equal(1, TradeMath.LastAtOrBefore(at, 0d, 4d));
            Assert.Equal(1, TradeMath.LastAtOrBefore(at, 0d, 7.9d));
            Assert.Equal(2, TradeMath.LastAtOrBefore(at, 0d, 100d));
            Assert.Equal(-1, TradeMath.LastAtOrBefore(at, 0d, double.NaN));
            Assert.Equal(-1, TradeMath.LastAtOrBefore(new List<double>(), 0d, 3d));
            Assert.Equal(2, TradeMath.LastAtOrBefore(at, 3d, 5d));
            Assert.Equal(0, TradeMath.LastAtOrBefore(new List<double> { double.NegativeInfinity, 4d }, 2.5d, -9d));
        }

        [Fact]
        public void Where_the_night_falls_on_the_road_changes_how_long_the_ride_takes()
        {
            TradeMath.Pace pace = PaceOf(6f, night: -0.25f, forest: -0.2f);
            var there = RoadOf((Plain, 1, 0, 10f), (Forest, 2, 0, 8f), (Plain, 3, 0, 20f));
            var back = RoadOf((Plain, 3, 0, 20f), (Forest, 2, 0, 8f), (Plain, 1, 0, 10f));
            Assert.Equal(2d + 8d / 2.75d + (4d - 8d / 2.75d) + (20d - (4d - 8d / 2.75d) * 3.75d) / 5d,
                         HoursAlong(there, pace, null, 20d), 3);
            Assert.Equal(2d + 10d / 3.75d + (4d - 10d / 3.75d) + (8d - (4d - 10d / 3.75d) * 2.75d) / 4d + 2d,
                         HoursAlong(back, pace, null, 20d), 3);
        }

        private const int Else = TradeMath.GroundElse;

        private static double HoursAlong(List<TradeMath.Run> road, TradeMath.Pace pace, TradeMath.ISky sky,
                                         double start, TradeMath.Tally tally = null, bool fresh = true) =>
            TradeMath.DaysAlong(road, pace, sky, start, 2, 22, fresh, tally) * 24d;

        private const int Plain = TradeMath.GroundPlain;

        private sealed class SkyOf : TradeMath.ISky
        {
            private readonly Dictionary<int, List<(double At, bool Wet, bool Snowy)>> _cells =
                new Dictionary<int, List<(double, bool, bool)>>();

            public SkyOf Set(int cell, double at, bool wet, bool snowy)
            {
                if (!_cells.TryGetValue(cell, out var turns)) _cells[cell] = turns = new List<(double, bool, bool)>();
                turns.Add((at, wet, snowy));
                turns.Sort((a, b) => a.At.CompareTo(b.At));
                return this;
            }

            public void Read(int cell, double hours, out bool wet, out bool snowy, out double changes)
            {
                wet = false;
                snowy = false;
                changes = double.PositiveInfinity;
                if (!_cells.TryGetValue(cell, out var turns)) return;
                foreach (var (at, w, s) in turns)
                {
                    if (at <= hours)
                    {
                        wet = w;
                        snowy = s;
                        continue;
                    }
                    changes = at;
                    break;
                }
            }
        }

        private const int Forest = TradeMath.GroundForest;

        private const int Sea = TradeMath.GroundSea;

        private static TradeMath.Pace PaceOf(float speed, float night = 0f, float forest = 0f, float snow = 0f,
                                             float wet = 0f, float slow = 0f, double slowHours = 0d)
        {
            var pace = new TradeMath.Pace
            {
                Base = speed, Night = night, Snow = snow, Wet = wet, Slow = slow, SlowHours = slowHours, Sea = speed
            };
            pace.OnGround[TradeMath.GroundForest] = forest;
            return pace;
        }

        private static List<TradeMath.Run> RoadOf(params (int ground, int face, int cell, float length)[] runs)
        {
            var road = new List<TradeMath.Run>();
            foreach (var (ground, face, cell, length) in runs) TradeMath.AddRun(road, ground, face, cell, length);
            return road;
        }

        private static List<TradeMath.Piece> PiecesAlong(float length, float stride, Func<float, long> regionAt)
        {
            var pieces = new List<TradeMath.Piece>();
            TradeMath.RegionsAlong(length, stride, regionAt, pieces);
            return pieces;
        }

        private static (float x, float y) Heading(float degrees)
        {
            double r = degrees * Math.PI / 180d;
            return ((float)-Math.Sin(r), (float)Math.Cos(r));
        }

        [Fact]
        public void The_wind_on_the_map_is_read_the_way_War_Sails_reads_it_with_no_storm()
        {
            TradeMath.WindOnTheMap(0f, 0f, out float x, out float y);
            Assert.Equal(0f, x);
            Assert.Equal(1f / 15f, y, 6);
            TradeMath.WindOnTheMap(0.01f, 0f, out x, out y);
            Assert.Equal(1f / 15f, x, 6);
            Assert.Equal(0f, y, 6);
            TradeMath.WindOnTheMap(0f, -2f, out x, out y);
            Assert.Equal(0f, x, 6);
            Assert.Equal(-0.46f, y, 6);
            TradeMath.WindOnTheMap(0.18f, 0.24f, out x, out y);
            Assert.Equal(0.18f, x, 5);
            Assert.Equal(0.24f, y, 5);
        }

        [Fact]
        public void A_wind_behind_the_ships_pushes_them_by_up_to_one_and_a_half_times_its_strength()
        {
            var (bx, by) = Heading(30f);
            var (wx, wy) = Heading(30f);
            Assert.Equal(0.46f * 1.5f, TradeMath.WindBehind(bx, by, wx * 0.46f, wy * 0.46f, out bool astern), 4);
            Assert.True(astern);
            var (sx, sy) = Heading(90f);
            Assert.Equal(0.46f * 0.5f * 1.5f, TradeMath.WindBehind(bx, by, sx * 0.46f, sy * 0.46f, out astern), 4);
            Assert.True(astern);
            var (hx, hy) = Heading(150f);
            Assert.Equal(0f, TradeMath.WindBehind(bx, by, hx * 0.46f, hy * 0.46f, out astern));
            Assert.False(astern);
            Assert.Equal(0f, TradeMath.WindBehind(bx, by, 0f, 0f, out astern));
            Assert.False(astern);
            Assert.Equal(0f, TradeMath.WindBehind(bx, by, float.NaN, 0f, out astern));
            Assert.False(astern);
        }

        [Fact]
        public void The_angle_to_the_wind_is_not_wrapped_round_just_as_War_Sails_leaves_it()
        {
            var (bx, by) = Heading(170f);
            var (wx, wy) = Heading(-170f);
            Assert.Equal(0f, TradeMath.WindBehind(bx, by, wx * 0.3f, wy * 0.3f, out bool astern));
            Assert.False(astern);
            var (cx, cy) = Heading(-10f);
            var (dx, dy) = Heading(10f);
            Assert.True(TradeMath.WindBehind(cx, cy, dx * 0.3f, dy * 0.3f, out astern) > 0f);
            Assert.True(astern);
        }

        private static TradeMath.Sail SailOf(float push, float fair, int water = TradeMath.WaterUnread) =>
            new TradeMath.Sail { Push = push, Fair = fair, Water = water };

        private static TradeMath.Pace ShipsOf(float sea)
        {
            var pace = new TradeMath.Pace { Sea = sea, SeaRest = -0.1f, SeaAdd = -0.3f, SeaSnow = -0.125f, SeaSlow = -0.4f };
            pace.SeaLeast = 1f;
            pace.OnWater[TradeMath.WaterOpen] = 0.448f;
            pace.OnWater[TradeMath.WaterRiver] = 0.5f + 0.02f;
            pace.OnWater[TradeMath.WaterCoast] = 0.02f;
            pace.AddOnWater[TradeMath.WaterOpen] = -0.2f;
            pace.AddOnWater[TradeMath.WaterElse] = -0.2f;
            pace.AddOnWater[TradeMath.WaterCoast] = 0.2f;
            pace.AddOnWater[TradeMath.WaterRiver] = 0.2f;
            return pace;
        }

        [Fact]
        public void Ships_sail_faster_with_the_wind_Fair_Winds_and_Shock_and_Awe_but_never_past_ten()
        {
            var pace = new TradeMath.Pace { Sea = 4f };
            Assert.Equal(4f, pace.AtSea(SailOf(0f, 0f), false, false));
            Assert.Equal(6f, pace.AtSea(SailOf(0.5f, 0f), false, false), 4);
            pace.FairWinds = 0.1f;
            Assert.Equal(6.4f, pace.AtSea(SailOf(0.5f, 1f), false, false), 4);
            Assert.Equal(6.2f, pace.AtSea(SailOf(0.5f, 0.5f), false, false), 4);
            Assert.Equal(4f, pace.AtSea(SailOf(0f, 0f), false, false));
            pace.ShockAndAwe = 0.1f;
            Assert.Equal(4.4f, pace.AtSea(SailOf(0f, 0f), false, false), 4);
            Assert.Equal(6.4f, pace.AtSea(SailOf(0.5f, 1f), false, false), 4);
            Assert.Equal(6.4f, pace.AtSea(SailOf(0.5f, 0.5f), false, false), 4);
            Assert.Equal(4f, pace.AtSea(TradeMath.WaterUnread, 0f, false, false));
            Assert.Equal(4f, new TradeMath.Pace { Sea = 4f }.AtSea(SailOf(float.NaN, float.NaN), false, false));
            Assert.Equal(10f, new TradeMath.Pace { Sea = 8f }.AtSea(SailOf(0.69f, 0f), false, false), 4);
            Assert.Equal(10f, new TradeMath.Pace { Sea = 12f }.AtSea(SailOf(0.5f, 0f), false, false), 4);
            Assert.Equal(0f, new TradeMath.Pace { Sea = 0f }.AtSea(SailOf(0.5f, 0f), false, false));
        }

        [Fact]
        public void The_ships_speed_at_sea_is_worked_out_the_way_War_Sails_works_it_out()
        {
            TradeMath.Pace pace = ShipsOf(4f);
            Assert.Equal((4f - 0.3f - 0.2f) * (1f - 0.1f + 0.448f) * 1.25f,
                         pace.AtSea(SailOf(0.25f, 1f, TradeMath.WaterOpen), false, false), 4);
            Assert.Equal((4f - 0.3f + 0.2f) * (1f - 0.1f + 0.52f), pace.AtSea(TradeMath.WaterRiver, 0f, false, false), 4);
            Assert.Equal((4f - 0.3f + 0.2f) * (1f - 0.1f + 0.02f - 0.125f - 0.4f),
                         pace.AtSea(TradeMath.WaterCoast, 0f, true, true), 4);
            Assert.Equal((4f - 0.3f - 0.2f) * (1f - 0.1f), pace.AtSea(TradeMath.WaterElse, 0f, false, false), 4);
            Assert.Equal((4f - 0.3f) * (1f - 0.1f), pace.Afloat, 4);
            Assert.Equal(pace.Afloat, pace.On(Sea, true, false, true, false), 4);
            Assert.Equal((4f - 0.3f) * (1f - 0.1f - 0.4f), pace.On(Sea, false, false, false, true), 4);
            Assert.Equal(1f, ShipsOf(0.5f).AtSea(TradeMath.WaterCoast, 0f, true, true));
            Assert.Equal(10f, ShipsOf(9f).AtSea(SailOf(0.69f, 1f, TradeMath.WaterOpen), false, false));
            Assert.Equal(pace.Afloat, pace.AtSea(99, 0f, false, false));
        }

        [Fact]
        public void The_crew_the_cargo_and_the_size_of_the_fleet_slow_the_ships_as_War_Sails_has_it()
        {
            Assert.Equal(-0.1f, TradeMath.Undermanned(30, 40), 5);
            Assert.Equal(0f, TradeMath.Undermanned(40, 40));
            Assert.Equal(0f, TradeMath.Undermanned(5, 0));
            Assert.Equal(-0.4f, TradeMath.Undermanned(0, 40), 5);
            Assert.Equal(1f / 1.2f - 1f, TradeMath.Overmanned(60, 50), 5);
            Assert.Equal(0f, TradeMath.Overmanned(50, 50));
            Assert.Equal(-1f, TradeMath.Overmanned(10, 0));
            Assert.Equal(0f, TradeMath.OverFleetSize(3, 1f));
            Assert.Equal(-0.2f / (1f + (float)Math.Exp(1d)), TradeMath.OverFleetSize(4, 1f), 5);
            Assert.Equal(-0.1f, TradeMath.OverFleetSize(6, 1f), 5);
            Assert.Equal(-0.2f / (1f + (float)Math.Exp(-1.5d)) * 0.7f * 0.7f, TradeMath.OverFleetSize(9, 0.49f), 5);
            Assert.Equal(-0.4f, TradeMath.Overburdened(150f, 100, 0.8f), 5);
            Assert.Equal(0f, TradeMath.Overburdened(100f, 100, 0.8f));
            Assert.Equal(0f, TradeMath.Overburdened(100f, 0, 1f));
            Assert.Equal(0.165f, TradeMath.ShallowDraft(10f, 4, true), 5);
            Assert.Equal(-0.165f, TradeMath.ShallowDraft(10f, 4, false), 5);
            Assert.Equal(0f, TradeMath.ShallowDraft(10f, 0, true));
        }

        [Fact]
        public void No_wind_or_water_on_the_map_takes_ships_past_the_soonest_a_ride_at_sea_is_counted_for()
        {
            var paces = new[]
            {
                new TradeMath.Pace { Sea = 4f },
                new TradeMath.Pace { Sea = 4f, FairWinds = 0.1f },
                new TradeMath.Pace { Sea = 4f, ShockAndAwe = 0.1f },
                new TradeMath.Pace { Sea = 4f, FairWinds = 0.1f, ShockAndAwe = 0.1f },
                new TradeMath.Pace { Sea = 4f, ShockAndAwe = 0.9f },
                ShipsOf(4f),
                ShipsOf(2f)
            };
            paces[6].FairWinds = 0.1f;
            Assert.Equal(4f * (1f + 0.46f * 1.5f + 0.1f), paces[1].BestAtSea, 4);
            Assert.Equal(4f * 1.9f, paces[4].BestAtSea, 4);
            Assert.Equal((4f - 0.3f + 0.2f) * (1f - 0.1f + 0.52f) * 1.69f, paces[5].BestAtSea, 4);
            foreach (TradeMath.Pace pace in paces)
            {
                Assert.True(pace.Afloat <= pace.BestAtSea);
                for (float flow = 0f; flow <= 1f; flow += 0.1f)
                    for (float wind = -180f; wind < 180f; wind += 10f)
                        for (float bearing = -180f; bearing < 180f; bearing += 10f)
                        {
                            var (wx, wy) = Heading(wind);
                            TradeMath.WindOnTheMap(wx * flow, wy * flow, out float x, out float y);
                            var (bx, by) = Heading(bearing);
                            float push = TradeMath.WindBehind(bx, by, x, y, out bool astern);
                            for (int water = 0; water < TradeMath.Waters; water++)
                                for (int c = 0; c < 4; c++)
                                    Assert.True(pace.AtSea(SailOf(push, astern ? 1f : 0f, water), (c & 1) != 0,
                                                           (c & 2) != 0) <= pace.BestAtSea + 1E-04f);
                        }
            }
            Assert.Equal(10f, new TradeMath.Pace { Sea = 7f, FairWinds = 0.1f }.BestAtSea, 4);
        }

        [Fact]
        public void Sea_stretches_joined_into_one_run_take_as_long_as_they_did_apart()
        {
            var runs = new List<TradeMath.Run>();
            var sails = new List<TradeMath.Sail>();
            TradeMath.AddRunAtSea(runs, sails, 7, 3, TradeMath.WaterOpen, 10f, 0f, 0f);
            TradeMath.AddRunAtSea(runs, sails, 7, 3, TradeMath.WaterOpen, 10f, 1f, 1f);
            Assert.Single(runs);
            Assert.Equal(Sea, runs[0].Ground);
            Assert.Equal(7, runs[0].Face);
            Assert.Equal(3, runs[0].Cell);
            Assert.Equal(20f, runs[0].Length, 4);
            Assert.Equal(1f / 3f, sails[0].Push, 4);
            Assert.Equal(0.5f, sails[0].Fair, 4);
            Assert.Equal(TradeMath.WaterOpen, sails[0].Water);
            TradeMath.AddRunAtSea(runs, sails, 7, 3, TradeMath.WaterOpen, 5f, 0.2f, 1f);
            TradeMath.AddRunAtSea(runs, sails, 7, 3, TradeMath.WaterOpen, 0f, 9f, 1f);
            TradeMath.AddRunAtSea(runs, sails, 7, 3, TradeMath.WaterOpen, float.NaN, 9f, 1f);
            TradeMath.AddRunAtSea(runs, sails, 7, 3, TradeMath.WaterOpen, float.PositiveInfinity, 9f, 1f);
            Assert.Single(runs);
            Assert.Single(sails);
            Assert.Equal(25f, runs[0].Length, 4);
            Assert.Equal(0.6f, sails[0].Fair, 4);
            TradeMath.Pace pace = ShipsOf(4f);
            pace.Even = true;
            pace.Base = 5f;
            double Hours(List<TradeMath.Run> road, IList<TradeMath.Sail> on) =>
                TradeMath.DaysAlong(road, pace, null, 3d, 2, 22, true, null, on) * 24d;
            double apart = Hours(RoadOf((Sea, 7, 3, 10f)), new[] { SailOf(0f, 0f, TradeMath.WaterOpen) }) +
                           Hours(RoadOf((Sea, 7, 3, 10f)), new[] { SailOf(1f, 1f, TradeMath.WaterOpen) }) +
                           Hours(RoadOf((Sea, 7, 3, 5f)), new[] { SailOf(0.2f, 1f, TradeMath.WaterOpen) });
            Assert.Equal(apart, Hours(runs, sails), 3);
            TradeMath.AddRunAtSea(runs, sails, 8, 3, TradeMath.WaterOpen, 5f, 0f, 0f);
            TradeMath.AddRunAtSea(runs, sails, 8, 4, TradeMath.WaterOpen, 5f, 0f, 0f);
            TradeMath.AddRunAtSea(runs, sails, 8, 4, TradeMath.WaterCoast, 5f, 0f, 0f);
            Assert.Equal(4, runs.Count);
            Assert.Equal(4, sails.Count);
            Assert.Equal(TradeMath.WaterCoast, sails[3].Water);
        }

        [Fact]
        public void A_sea_leg_with_the_wind_behind_takes_less_time_and_one_without_takes_what_it_did()
        {
            List<TradeMath.Run> road = RoadOf((Sea, 4, 0, 60f));
            var pace = PaceOf(4f);
            float calm = TradeMath.DaysAlong(road, pace, null, 3d, 2, 22, true, null);
            Assert.Equal(calm, TradeMath.DaysAlong(road, pace, null, 3d, 2, 22, true, null, new[] { SailOf(0f, 1f) }));
            float pushed = TradeMath.DaysAlong(road, pace, null, 3d, 2, 22, true, null, new[] { SailOf(0.5f, 1f) });
            Assert.Equal(calm / 1.5f, pushed, 4);
            pace.FairWinds = 0.1f;
            Assert.Equal(calm / 1.6f, TradeMath.DaysAlong(road, pace, null, 3d, 2, 22, true, null, new[] { SailOf(0.5f, 1f) }), 4);
            var even = TradeMath.Pace.AllAt(5f, 4f);
            Assert.Equal(TradeMath.DaysAtSpeed(60f, 0f, 5f, 4f),
                         TradeMath.DaysAlong(road, even, null, 3d, 2, 22, true, null, new[] { SailOf(0f, 1f) }), 5);
            Assert.Equal(TradeMath.DaysAtSpeed(60f, 0f, 5f, 4f) / 1.5f,
                         TradeMath.DaysAlong(road, even, null, 3d, 2, 22, true, null, new[] { SailOf(0.5f, 1f) }), 5);
            Assert.Equal(TradeMath.FurthestThereIs,
                         TradeMath.DaysAlong(road, TradeMath.Pace.AllAt(5f, 0f), null, 3d, 2, 22, true, null,
                                             new[] { SailOf(0f, 1f) }));
        }

        [Fact]
        public void Ships_sail_Disorganized_only_while_it_lasts_and_slower_in_snow()
        {
            List<TradeMath.Run> road = RoadOf((Sea, 4, 9, 60f));
            TradeMath.Pace pace = ShipsOf(4f);
            TradeMath.Sail[] coast = { SailOf(0f, 1f, TradeMath.WaterCoast) };
            float fast = pace.AtSea(TradeMath.WaterCoast, 0f, false, false);
            float slow = pace.AtSea(TradeMath.WaterCoast, 0f, false, true);
            Assert.Equal(60f * 1.2f / fast, TradeMath.DaysAlong(road, pace, null, 3d, 2, 22, true, null, coast) * 24f, 3);
            pace.SlowHours = 2d;
            float covered = slow * 2f / 1.2f;
            Assert.Equal(2f + (60f - covered) * 1.2f / fast,
                         TradeMath.DaysAlong(road, pace, null, 3d, 2, 22, true, null, coast) * 24f, 3);
            pace.SlowHours = 0d;
            SkyOf sky = new SkyOf().Set(9, 0d, false, true);
            Assert.Equal(60f * 1.2f / pace.AtSea(TradeMath.WaterCoast, 0f, true, false),
                         TradeMath.DaysAlong(road, pace, sky, 3d, 2, 22, true, null, coast) * 24f, 3);
        }

        [Fact]
        public void The_night_step_is_read_from_the_pace_the_game_gives_either_side_of_the_turn()
        {
            Assert.Equal(-0.25f, TradeMath.NightStepFrom(5f, 3.75f, -0.25f, true), 4);
            Assert.Equal(-0.25f, TradeMath.NightStepFrom(3.75f, 5f, 0f, false), 4);
            Assert.Equal(-0.15f, TradeMath.NightStepFrom(6f, 5.1f, -0.15f, true), 4);
            Assert.True(float.IsNaN(TradeMath.NightStepFrom(0f, 5f, 0f, false)));
            Assert.True(TradeMath.LikeAStep(-0.25f));
            Assert.False(TradeMath.LikeAStep(-0.95f));
            Assert.False(TradeMath.LikeAStep(float.NaN));
            Assert.Equal(3.75f, TradeMath.PaceAfterTheTurn(5f, -0.25f, 3.75f, -0.25f, true), 4);
            Assert.Equal(5f, TradeMath.PaceAfterTheTurn(3.75f, 0f, 5f, -0.25f, false), 4);
            Assert.Equal(4f, TradeMath.PaceAfterTheTurn(5f, -0.25f, 3.75f, -0.2f, true), 4);
            Assert.True(TradeMath.ClearOfLimits(5f, 1f, 100f));
            Assert.False(TradeMath.ClearOfLimits(1f, 1f, 100f));
        }

        [Fact]
        public void A_ride_counts_the_hours_it_spent_on_each_kind_of_ground()
        {
            var tally = new TradeMath.Tally();
            var road = RoadOf((Plain, 1, 0, 6f), (Forest, 2, 0, 6f), (TradeMath.GroundDesert, 3, 0, 6f));
            double hours = HoursAlong(road, PaceOf(6f), null, 10d, tally);
            Assert.Equal(hours, tally.Hours, 3);
            Assert.Equal(hours, tally.OnGround[Plain] + tally.OnGround[Forest] + tally.OnGround[TradeMath.GroundDesert], 3);
            Assert.True(tally.OnGround[Plain] > 0d);
            Assert.True(tally.OnGround[Forest] > 0d);
            Assert.True(tally.OnGround[TradeMath.GroundDesert] > 0d);
            Assert.Equal(0d, tally.OnGround[TradeMath.GroundWater], 6);
        }

        [Fact]
        public void A_weather_step_is_read_only_from_a_turn_that_changed_that_weather_alone()
        {
            TradeMath.WeatherSteps(false, false, false, true, 0.1f, 0.05f, float.NaN, out float snow, out float wet);
            Assert.True(float.IsNaN(snow));
            Assert.Equal(-0.05f, wet, 4);
            TradeMath.WeatherSteps(false, true, true, true, 0.05f, -0.075f, float.NaN, out snow, out wet);
            Assert.Equal(-0.125f, snow, 4);
            Assert.True(float.IsNaN(wet));
            TradeMath.WeatherSteps(true, true, false, false, -0.175f, 0f, -0.05f, out snow, out wet);
            Assert.Equal(-0.125f, snow, 4);
            TradeMath.WeatherSteps(false, false, true, true, 0f, -0.175f, float.NaN, out snow, out wet);
            Assert.True(float.IsNaN(snow) && float.IsNaN(wet));
        }

        [Fact]
        public void A_towns_purse_closes_a_quarter_of_its_gap_to_what_it_would_hold_each_day()
        {
            Assert.Equal(40000, TradeMath.WhatATownsPurseWouldHold(20000, 5000));
            Assert.Equal(40000, TradeMath.WhatATownsPurseWouldHold(50000, -2500));
            Assert.Equal(0, TradeMath.WhatATownsPurseWouldHold(0, -100));
            Assert.Equal(int.MaxValue, TradeMath.WhatATownsPurseWouldHold(int.MaxValue, int.MaxValue));
            Assert.Equal(20000, TradeMath.TillWhenYouArrive(20000, 40000, null, 0f));
            Assert.Equal(25000, TradeMath.TillWhenYouArrive(20000, 40000, null, 1f));
            Assert.Equal(28750, TradeMath.TillWhenYouArrive(20000, 40000, null, 2f));
            Assert.Equal(45625, TradeMath.TillWhenYouArrive(50000, 40000, null, 2f));
            Assert.Equal(20000, TradeMath.TillWhenYouArrive(20000, 0, null, 3f));
            Assert.Equal(0, TradeMath.TillWhenYouArrive(-5, 0, null, 3f));
        }

        [Fact]
        public void A_villages_purse_is_cut_back_to_a_thousand_at_its_daily_tick_before_you_arrive()
        {
            Assert.Equal(1000, TradeMath.AVillagesPurseIsCutBackTo);
            Assert.Equal(1000, TradeMath.AVillagesPurseWhenYouArrive(2500, 1f, 0.3f));
            Assert.Equal(2500, TradeMath.AVillagesPurseWhenYouArrive(2500, 0.2f, 0.6f));
            Assert.Equal(1750, TradeMath.AVillagesPurseWhenYouArrive(2500, 0.5f, 0.5f));
            Assert.Equal(800, TradeMath.AVillagesPurseWhenYouArrive(800, 3f, 0.1f));
            Assert.Equal(1000, TradeMath.AVillagesPurseWhenYouArrive(1000, 3f, 0.1f));
            Assert.Equal(0, TradeMath.AVillagesPurseWhenYouArrive(-5, 1f, 0.1f));
            Assert.Equal(2500, TradeMath.AVillagesPurseWhenYouArrive(2500, 0f, 0f));
            Assert.Equal(2500, TradeMath.AVillagesPurseWhenYouArrive(2500, float.NaN, 0f));
            Assert.Equal(1000, TradeMath.AVillagesPurseWhenYouArrive(2500, 3f, float.NaN));
            Assert.Equal(2050, TradeMath.AVillagesPurseWhenYouArrive(2500, 0.3f, float.NaN));
            Assert.Equal(2500, TradeMath.AVillagesPurseWhenYouArrive(2500, 0.3f, float.PositiveInfinity));
        }

        [Fact]
        public void A_villages_purse_on_arrival_never_rises_and_never_falls_below_the_cut_back_or_with_a_shorter_ride()
        {
            int[] golds = { 0, 500, 1000, 1001, 1600, 25000 };
            for (int g = 0; g < golds.Length; g++)
                for (float tick = 0f; tick <= 2f; tick += 1f / 48f)
                {
                    int before = int.MaxValue;
                    for (float days = 0f; days <= 3f; days += 1f / 96f)
                    {
                        int purse = TradeMath.AVillagesPurseWhenYouArrive(golds[g], days, tick);
                        Assert.InRange(purse, Math.Min(golds[g], 1000), golds[g]);
                        Assert.True(purse <= before, golds[g] + " at " + tick + " rose to " + purse + " over " + days);
                        before = purse;
                    }
                }
        }

        [Fact]
        public void Sellers_on_the_road_draw_the_purse_in_the_order_they_arrive_and_it_refills_between_them()
        {
            double Closed(double till, double days) => 40000d - (40000d - till) * Math.Pow(0.75d, days);
            var paid = new List<(float days, int gold)> { (0.5f, 10000), (1f, 5000), (3f, 9000) };
            double expected = Closed(Math.Max(0d, Closed(Math.Max(0d, Closed(20000d, 0.5d) - 10000d), 0.5d) - 5000d), 1d);
            Assert.Equal((int)Math.Round(expected), TradeMath.TillWhenYouArrive(20000, 40000, paid, 2f));
            Assert.Equal((int)Math.Round(Closed(20000d, 0.4d) - 0.25d * 10000d), TradeMath.TillWhenYouArrive(20000, 40000, paid, 0.4f));
            var flood = new List<(float days, int gold)> { (0.1f, 90000), (0.2f, 0), (0.2f, -50) };
            Assert.Equal((int)Math.Round(Closed(0d, 0.9d)), TradeMath.TillWhenYouArrive(20000, 40000, flood, 1f));
            Assert.Equal(0, TradeMath.TillWhenYouArrive(20000, 0, flood, 1f));
            Assert.Equal(TradeMath.TillWhenYouArrive(20000, 40000, null, 2f),
                         TradeMath.TillWhenYouArrive(20000, 40000, new List<(float, int)>(), 2f));
        }

        [Fact]
        public void A_forecast_price_glides_between_quarter_days_instead_of_jumping()
        {
            Assert.Equal(0.25f, TradeMath.TheQuarterDayBelow(0.1f));
            Assert.Equal(0.25f, TradeMath.TheQuarterDayBelow(0.25f));
            Assert.Equal(0.25f, TradeMath.TheQuarterDayBelow(0.3f));
            Assert.Equal(0.5f, TradeMath.TheQuarterDayBelow(0.74f));
            Assert.Equal(1f, TradeMath.TheQuarterDayBelow(1f));
            Assert.Equal(0f, TradeMath.TheQuarterDayBelow(0f));
            Assert.Equal(0f, TradeMath.TheQuarterDayBelow(float.NaN));
            Assert.Equal(0.2f, TradeMath.ShareOfTheQuarterDayAbove(0.3f, 0.25f), 4);
            Assert.Equal(0f, TradeMath.ShareOfTheQuarterDayAbove(0.25f, 0.25f));
            Assert.Equal(0f, TradeMath.ShareOfTheQuarterDayAbove(0.1f, 0.25f));
            Assert.Equal(-150, TradeMath.BlendedShift(-100, -200, 0.5f));
            Assert.Equal(-100, TradeMath.BlendedShift(-100, -200, 0f));
            Assert.Equal(-200, TradeMath.BlendedShift(-100, -200, 1f));
            int ShiftAt(float horizon) => (int)Math.Round(-1000d * horizon);
            int Priced(float days) =>
                TradeMath.ShiftOverTheHorizon(days, 0, (at, h) => ShiftAt(h), (at, h) => ShiftAt(h));
            int before = Priced(0.01f);
            for (float days = 0.02f; days <= 3f; days += 0.01f)
            {
                int now = Priced(days);
                Assert.True(Math.Abs(now - before) <= 12, "the price jumped by " + (now - before) + " at " + days);
                before = now;
            }
        }

        [Fact]
        public void A_forecast_price_reads_an_uncached_shift_under_a_quarter_day_and_cached_ones_above_it()
        {
            var cached = new List<float>();
            var fresh = new List<float>();
            int Cached(int at, float h) { cached.Add(h); return (int)Math.Round(-1000d * h); }
            int Fresh(int at, float h) { fresh.Add(h); return -7; }
            Assert.Equal(-7, TradeMath.ShiftOverTheHorizon(0.1f, 0, Cached, Fresh));
            Assert.Empty(cached);
            Assert.Equal(0.1f, fresh[0], 4);
            fresh.Clear();
            Assert.Equal(-250, TradeMath.ShiftOverTheHorizon(0.25f, 0, Cached, Fresh));
            Assert.Single(cached);
            Assert.Empty(fresh);
            cached.Clear();
            Assert.Equal(-300, TradeMath.ShiftOverTheHorizon(0.3f, 0, Cached, Fresh));
            Assert.Equal(new[] { 0.25f, 0.5f }, cached.ToArray());
            Assert.Empty(fresh);
        }

        [Fact]
        public void A_forecast_under_a_quarter_day_is_read_at_the_ride_itself_and_above_it_between_two_quarter_days()
        {
            TradeMath.ForecastHorizon(0.1f, out float low, out float high, out float share);
            Assert.Equal(0.1f, low, 4);
            Assert.Equal(0.1f, high, 4);
            Assert.Equal(0f, share);
            TradeMath.ForecastHorizon(0.3f, out low, out high, out share);
            Assert.Equal(0.25f, low, 4);
            Assert.Equal(0.5f, high, 4);
            Assert.Equal(0.2f, share, 4);
            TradeMath.ForecastHorizon(0.25f, out low, out high, out share);
            Assert.Equal(0.25f, low, 4);
            Assert.Equal(0f, share);
            foreach (float bad in new[] { -1f, float.NaN, float.NegativeInfinity })
            {
                TradeMath.ForecastHorizon(bad, out low, out high, out share);
                Assert.Equal(0f, low);
                Assert.Equal(0f, share);
            }
        }

        [Fact]
        public void A_towns_purse_fills_only_at_its_daily_tick_and_a_ride_that_misses_it_finds_no_refill()
        {
            var paid = new List<(float days, int gold)> { (0.1f, 2015) };
            Assert.Equal(87, TradeMath.TillWhenYouArrive(2102, 56000, paid, 0.38f, null, 0.6f, 0));
            int ticked = TradeMath.TillWhenYouArrive(2102, 56000, paid, 0.38f, null, 0.2f, 0);
            float share = TradeMath.ShareThatLands(0.2f, 0.38f);
            Assert.Equal((int)Math.Round(87d + share * (TradeMath.ATownsDailyTick(87d, 56000, 0d) - 87d)), ticked);
            double Closed(double till, double days) => 56000d - (56000d - till) * Math.Pow(0.75d, days);
            Assert.Equal((int)Math.Round(Closed(Math.Max(0d, Closed(2102d, 0.1d) - 2015d), 0.28d)),
                         TradeMath.TillWhenYouArrive(2102, 56000, paid, 0.38f));
            Assert.Equal(TradeMath.TillWhenYouArrive(2102, 56000, paid, 0.38f),
                         TradeMath.TillWhenYouArrive(2102, 56000, paid, 0.38f, null, float.NaN, 5000));
            int twoTicks = TradeMath.TillWhenYouArrive(20000, 40000, null, 2f, null, 0.5f, 1000);
            double first = TradeMath.ATownsDailyTick(20000d, 40000, 1000d);
            Assert.Equal((int)Math.Round(TradeMath.ATownsDailyTick(first, 40000, 1000d)), twoTicks);
        }

        [Fact]
        public async System.Threading.Tasks.Task A_purse_forecast_for_a_town_out_of_reach_returns_at_once_while_its_daily_tick_is_known()
        {
            var paid = new List<(float days, int gold)> { (0.1f, 2015) };
            var run = System.Threading.Tasks.Task.Run(() =>
                TradeMath.TillWhenYouArrive(2102, 56000, paid, TradeMath.FurthestThereIs, null, 0.6f, 500));
            Assert.Same(run, await System.Threading.Tasks.Task.WhenAny(run, System.Threading.Tasks.Task.Delay(10000)));
            Assert.Equal(TradeMath.TillWhenYouArrive(2102, 56000, paid, TradeMath.FurthestThereIs), await run);
            Assert.Equal(TradeMath.TillWhenYouArrive(2102, 56000, paid, TradeMath.LongerThanAnyRide),
                         TradeMath.TillWhenYouArrive(2102, 56000, paid, TradeMath.LongerThanAnyRide, null, 0.6f, 500));
            Assert.NotEqual(TradeMath.TillWhenYouArrive(2102, 56000, paid, 3f),
                            TradeMath.TillWhenYouArrive(2102, 56000, paid, 3f, null, 0.6f, 500));
        }

        [Fact]
        public void A_daily_tick_adds_what_the_town_used_up_then_closes_a_quarter_of_the_gap()
        {
            Assert.Equal(19000d, TradeMath.ATownsDailyTick(10000d, 40000, 2000d), 3);
            Assert.Equal(55000d, TradeMath.ATownsDailyTick(60000d, 40000, 0d), 3);
            Assert.Equal(12000d, TradeMath.ATownsDailyTick(10000d, 0, 2000d), 3);
            Assert.Equal(10000d, TradeMath.ATownsDailyTick(-5d, 40000, 0d), 3);
            Assert.Equal(0.7f, TradeMath.ATownTicksIn(0.3d), 4);
            Assert.Equal(0.7f, TradeMath.ATownTicksIn(1.3d), 4);
            Assert.Equal(1f, TradeMath.ATownTicksIn(0d), 4);
            Assert.True(float.IsNaN(TradeMath.ATownTicksIn(2.5d)));
            Assert.True(float.IsNaN(TradeMath.ATownTicksIn(-1d)));
            Assert.True(float.IsNaN(TradeMath.ATownTicksIn(double.NaN)));
            Assert.Equal(300, TradeMath.WhatATownTakesInForWhatItUses(500f, 300f));
            Assert.Equal(300, TradeMath.WhatATownTakesInForWhatItUses(300f, 500f));
            Assert.Equal(0, TradeMath.WhatATownTakesInForWhatItUses(0.005f, 100f));
            Assert.Equal(0, TradeMath.WhatATownTakesInForWhatItUses(float.NaN, 100f));
            Assert.Equal(0, TradeMath.WhatATownTakesInForWhatItUses(100f, 0f));
        }

        [Fact]
        public void A_towns_purse_with_ticks_income_and_caravans_paying_in_never_holds_more_than_the_most_counted_on()
        {
            var rng = new Random(889);
            for (int i = 0; i < 30000; i++)
            {
                int gold = rng.Next(-100, 90000);
                int wouldHold = rng.Next(1, 90000);
                int income = rng.Next(0, 6000);
                var paid = new List<(float days, int gold)>();
                var taken = new List<(float days, int gold)>();
                for (int k = rng.Next(0, 8); k > 0; k--) paid.Add(((float)rng.NextDouble() * 9f, rng.Next(-10, 40000)));
                for (int k = rng.Next(0, 8); k > 0; k--) taken.Add(((float)rng.NextDouble() * 9f, rng.Next(-10, 9000)));
                paid.Sort((x, y) => x.days.CompareTo(y.days));
                taken.Sort((x, y) => x.days.CompareTo(y.days));
                float tick = rng.Next(5) == 0 ? float.NaN : (float)rng.NextDouble();
                float days = (float)rng.NextDouble() * 10f;
                int most = TradeMath.MostATillCanHold(gold, wouldHold, taken, income);
                int till = TradeMath.TillWhenYouArrive(gold, wouldHold, paid, days, taken, tick, income);
                Assert.True(till <= most, "the purse came to " + till + " past the most of " + most);
                Assert.True(till >= 0);
            }
            Assert.Equal(46000, TradeMath.MostATillCanHold(20000, 40000, null, 2000));
            Assert.Equal(90000, TradeMath.MostATillCanHold(90000, 40000, null, 2000));
        }

        [Fact]
        public void The_purse_lines_count_each_draw_at_the_same_share_the_purse_on_arrival_counts_it()
        {
            Assert.Equal(1000d, TradeMath.TheShareThatCounts(1000, 0.5f, 2f), 3);
            Assert.Equal(300d, TradeMath.TheShareThatCounts(1000, 2.1f, 2f), 3);
            Assert.Equal(0d, TradeMath.TheShareThatCounts(1000, 2.3f, 2f), 3);
            Assert.Equal(0d, TradeMath.TheShareThatCounts(-5, 0.5f, 2f), 3);
            Assert.Equal(0d, TradeMath.TheShareThatCounts(1000, 0.5f, 0f), 3);
            Assert.Equal(1000d, TradeMath.TheShareThatCounts(1000, float.NaN, 2f), 3);
            var paid = new List<(float days, int gold)> { (0.5f, 1000), (2.1f, 2000), (3f, 500) };
            double said = 0d;
            foreach (var (days, gold) in paid) said += TradeMath.TheShareThatCounts(gold, days, 2f);
            Assert.Equal(1600d, said, 3);
            Assert.Equal(50000 - 1600, TradeMath.TillWhenYouArrive(50000, 0, paid, 2f));
        }

        [Fact]
        public void A_towns_purse_draw_is_split_by_who_brings_it_and_names_a_village_counted_twice()
        {
            var draws = new List<(int gold, TradeMath.TillDraw from, string who, string id)>
            {
                (500, TradeMath.TillDraw.Caravans, "Caravan A", "caravan_a"),
                (300, TradeMath.TillDraw.Villagers, "Village X", "village_x"),
                (700, TradeMath.TillDraw.VillagesNextTrips, "Village X", "village_x"),
                (200, TradeMath.TillDraw.VillagesNextTrips, "Village Y", "village_y"),
                (100, TradeMath.TillDraw.Villagers, "Village Z", "village_z"),
                (-5, TradeMath.TillDraw.Caravans, "Nobody", "nobody")
            };
            var split = TradeMath.TillDrawsBySource(draws, 3);
            Assert.Equal(500L, split.caravans);
            Assert.Equal(400L, split.villagers);
            Assert.Equal(900L, split.villages);
            Assert.Equal(new[] { "Village X", "Caravan A", "Village Y" }, split.top.ConvertAll(one => one.who).ToArray());
            Assert.Equal(1000L, split.top[0].gold);
            Assert.Equal(new List<string> { "Village X" }, split.both);
            Assert.Empty(TradeMath.TillDrawsBySource(null, 3).top);
        }

        private static double[] Settle(int gold, params (float days, int gold)[] claims) =>
            TradeMath.WhatAPurseCanPay(gold, 0, new List<(float, int)>(claims), null, float.NaN, 0, 10f);

        [Fact]
        public void A_purse_pays_sellers_in_the_order_they_arrive_and_the_last_gets_only_what_is_left()
        {
            double[] paid = Settle(1000, (1.5f, 600), (0.5f, 600), (1.0f, 600));
            Assert.Equal(0d, paid[0], 3);
            Assert.Equal(600d, paid[1], 3);
            Assert.Equal(400d, paid[2], 3);
        }

        [Fact]
        public void Sellers_arriving_together_share_what_a_purse_can_pay_whatever_order_they_are_listed_in()
        {
            double[] even = Settle(600, (1f, 600), (1f, 600));
            Assert.Equal(300d, even[0], 3);
            Assert.Equal(300d, even[1], 3);
            double[] uneven = Settle(600, (1f, 900), (1f, 300));
            Assert.Equal(450d, uneven[0], 3);
            Assert.Equal(150d, uneven[1], 3);
            double[] turned = Settle(600, (1f, 300), (1f, 900));
            Assert.Equal(150d, turned[0], 3);
            Assert.Equal(450d, turned[1], 3);
            double[] apart = Settle(600, (1f, 600), (1f + 2.01f / 24f, 600));
            Assert.Equal(600d, apart[0], 3);
            Assert.Equal(0d, apart[1], 3);
            double[] close = Settle(600, (1f, 600), (1f + 1f / 24f, 600));
            Assert.InRange(close[0], 400d, 500d);
            Assert.Equal(600d, close[0] + close[1], 3);
            double[] three = Settle(900, (2f, 600), (2.01f, 600), (1.99f, 600));
            Assert.Equal(900d, three[0] + three[1] + three[2], 3);
            Assert.InRange(three[0], 299d, 301d);
        }

        [Fact]
        public void A_purse_never_pays_out_more_than_it_held_was_paid_and_was_refilled()
        {
            var rng = new Random(290);
            for (int i = 0; i < 4000; i++)
            {
                int gold = rng.Next(-100, 30000);
                int income = rng.Next(0, 3000);
                var claims = new List<(float days, int gold)>();
                var takes = new List<(float days, int gold)>();
                for (int k = rng.Next(0, 12); k > 0; k--) claims.Add(((float)rng.NextDouble() * 12f, rng.Next(-10, 20000)));
                for (int k = rng.Next(0, 6); k > 0; k--) takes.Add(((float)rng.NextDouble() * 12f, rng.Next(-10, 9000)));
                float tick = rng.Next(4) == 0 ? float.NaN : (float)rng.NextDouble();
                var shopDays = new List<float>();
                for (float at = 0.5f; at <= 10f; at += 1f) shopDays.Add(at);
                double shopsIn = 0d, shopsOut = 0d;
                double[] paid = TradeMath.WhatAPurseCanPay(gold, 0, claims, takes, tick, income, 10f, shopDays,
                                                           (at, till, share) =>
                                                           {
                                                               double add = rng.Next(0, 2000);
                                                               double after = Math.Max(0d, till + add - rng.Next(0, 5000));
                                                               shopsIn += add;
                                                               shopsOut += till + add - after;
                                                               return after;
                                                           });
                double held = Math.Max(0, gold) + shopsIn;
                foreach (var (days, amount) in takes) if (amount > 0 && days <= 10f) held += amount;
                if (!float.IsNaN(tick)) for (float at = tick; at <= 10f; at += 1f) held += income;
                double out_ = shopsOut;
                for (int k = 0; k < claims.Count; k++)
                {
                    Assert.InRange(paid[k], 0d, Math.Max(0, claims[k].gold) + 1e-6);
                    if (claims[k].gold <= 0 || claims[k].days - TradeMath.ASellerIsPaidAcross / 2f >= 10f) continue;
                    double past = claims[k].days + TradeMath.ASellerIsPaidAcross / 2f - 10f;
                    out_ += paid[k] - (past > 0d ? claims[k].gold * past / TradeMath.ASellerIsPaidAcross : 0d);
                }
                Assert.True(out_ <= held + 1e-3, "paid out " + out_ + " against " + held);
            }
        }

        [Fact]
        public void A_seller_or_a_workshop_moved_by_a_minute_moves_what_a_purse_pays_only_a_little()
        {
            double[] before = null;
            for (int minute = 0; minute <= 480; minute++)
            {
                float at = 0.8f + minute / 1440f;
                double[] paid = Settle(1000, (1f, 600), (1.02f, 600), (at, 600));
                if (before != null)
                    for (int k = 0; k < 3; k++) Assert.InRange(Math.Abs(paid[k] - before[k]), 0d, 12d);
                before = paid;
            }
            before = null;
            var claims = new List<(float, int)> { (1f, 600), (1.03f, 600) };
            for (int minute = 0; minute <= 360; minute++)
            {
                var shopDay = new List<float> { 0.85f + minute / 1440f };
                double[] paid = TradeMath.WhatAPurseCanPay(1500, 0, claims, null, float.NaN, 0, 10f, shopDay,
                                                           (day, till, share) => Math.Max(0d, till - 500d));
                if (before != null)
                    for (int k = 0; k < 2; k++) Assert.InRange(Math.Abs(paid[k] - before[k]), 0d, 12d);
                before = paid;
            }
        }

        [Fact]
        public void A_purse_walk_ends_at_once_for_a_seller_out_of_reach_and_a_horizon_without_end()
        {
            var claims = new List<(float, int)> { (float.PositiveInfinity, 500), (float.NaN, 400), (TradeMath.LongerThanAnyRide, 300) };
            var watch = System.Diagnostics.Stopwatch.StartNew();
            double[] paid = TradeMath.WhatAPurseCanPay(100, 5000, claims, null, 0.3f, 100, float.PositiveInfinity);
            Assert.True(watch.ElapsedMilliseconds < 1000);
            Assert.Equal(500d, paid[0], 3);
            Assert.Equal(100d, paid[1], 3);
            Assert.Equal(300d, paid[2], 3);
            Assert.Empty(TradeMath.WhatAPurseCanPay(0, 0, null, null, float.NaN, 0, float.NaN));
        }

        [Fact]
        public void A_seller_due_past_the_purse_walk_is_counted_in_full_and_one_on_its_edge_in_part()
        {
            double[] paid = Settle(0, (12f, 600), (9f, 600), (10f, 600));
            Assert.Equal(600d, paid[0], 3);
            Assert.Equal(0d, paid[1], 3);
            Assert.Equal(300d, paid[2], 3);
        }

        [Fact]
        public void A_towns_workshops_run_on_the_purse_before_its_daily_refill_and_draw_it_before_later_sellers()
        {
            var seen = new List<double>();
            TradeMath.WhatAPurseCanPay(2000, 10000, null, null, 0.5f, 0, 10f, new List<float> { 0.5f, 1.5f },
                                       (at, till, share) =>
                                       {
                                           seen.Add(till);
                                           return till;
                                       });
            Assert.Equal(new[] { 2000d, 4000d }, seen.ToArray());
            double[] paid = TradeMath.WhatAPurseCanPay(1000, 0, new List<(float, int)> { (1f, 600) }, null, 0.5f, 0, 10f,
                                                       new List<float> { 0.5f }, (at, till, share) => till - 800d);
            Assert.Equal(200d, paid[0], 3);
        }

        [Fact]
        public void A_towns_workshops_run_before_its_refill_on_every_day_whatever_hour_the_town_ticks()
        {
            for (int hundredth = 1; hundredth < 100; hundredth++)
            {
                float tick = hundredth / 100f;
                var days = new List<float>();
                for (float at = tick; at <= 10f; at += 1f) days.Add(at);
                var seen = new List<double>();
                TradeMath.WhatAPurseCanPay(2000, 10000, null, null, tick, 0, 10f, days,
                                           (at, till, share) =>
                                           {
                                               seen.Add(till);
                                               return till;
                                           });
                for (int k = 0; k < seen.Count; k++)
                    Assert.Equal(10000d - 8000d * Math.Pow(0.75d, k), seen[k], 3);
            }
        }

        [Fact]
        public void A_workshop_sees_the_share_of_a_sellers_goods_its_purse_has_paid_for_so_far()
        {
            var claims = new List<(float, int)> { (1f, 600) };
            double share = double.NaN;
            TradeMath.WhatAPurseCanPay(0, 0, claims, null, float.NaN, 0, 10f, new List<float> { 1f },
                                       (at, till, paidFor) => { share = paidFor(0); return till; });
            Assert.Equal(0d, share, 3);
            TradeMath.WhatAPurseCanPay(10000, 0, claims, null, float.NaN, 0, 10f, new List<float> { 1f },
                                       (at, till, paidFor) => { share = paidFor(0); return till; });
            Assert.Equal(1d, share, 3);
            TradeMath.WhatAPurseCanPay(300, 0, claims, null, float.NaN, 0, 10f, new List<float> { 1.5f },
                                       (at, till, paidFor) => { share = paidFor(0); return till; });
            Assert.Equal(0.5d, share, 3);
            double unknown = double.NaN;
            TradeMath.WhatAPurseCanPay(0, 0, claims, null, float.NaN, 0, 10f, new List<float> { 0.5f },
                                       (at, till, paidFor) => { share = paidFor(0); unknown = paidFor(5); return till; });
            Assert.Equal(1d, share, 3);
            Assert.Equal(1d, unknown, 3);
        }

        [Fact]
        public void A_purse_with_its_workshops_settled_never_holds_more_than_the_most_counted_on()
        {
            var rng = new Random(2900);
            for (int i = 0; i < 6000; i++)
            {
                int gold = rng.Next(-100, 90000);
                int wouldHold = rng.Next(1, 90000);
                int income = rng.Next(0, 6000);
                var claims = new List<(float days, int gold)>();
                var takes = new List<(float days, int gold)>();
                for (int k = rng.Next(0, 8); k > 0; k--) claims.Add(((float)rng.NextDouble() * 9f, rng.Next(-10, 40000)));
                for (int k = rng.Next(0, 8); k > 0; k--) takes.Add(((float)rng.NextDouble() * 9f, rng.Next(-10, 9000)));
                float tick = rng.Next(5) == 0 ? float.NaN : (float)rng.NextDouble();
                var shopDays = new List<float>();
                for (float at = float.IsNaN(tick) ? 0.5f : tick; at <= 10f; at += 1f) shopDays.Add(at);
                var draws = new List<(float days, int gold)>();
                var takings = new List<(float days, int gold)>(takes);
                double[] paid = TradeMath.WhatAPurseCanPay(gold, wouldHold, claims, takes, tick, income, 10f, shopDays,
                                                           (at, till, share) =>
                                                           {
                                                               int add = rng.Next(0, 3000), take = rng.Next(0, 3000);
                                                               takings.Add((at - 2E-4f, add));
                                                               draws.Add((at - 1E-4f, take));
                                                               return till + add - take;
                                                           });
                for (int k = 0; k < claims.Count; k++) draws.Add((claims[k].days, (int)Math.Round(paid[k])));
                draws.Sort((x, y) => x.days.CompareTo(y.days));
                takings.Sort((x, y) => x.days.CompareTo(y.days));
                float days = (float)rng.NextDouble() * 10f;
                int most = TradeMath.MostATillCanHold(gold, wouldHold, takings, income);
                int arrives = TradeMath.TillWhenYouArrive(gold, wouldHold, draws, days, takings, tick, income);
                Assert.True(arrives <= most, "the purse came to " + arrives + " past the most of " + most);
                Assert.True(arrives >= 0);
            }
        }

        [Fact]
        public void A_caravan_counted_at_your_market_is_judged_sold_late_or_never_come_once_the_game_has_traded_it()
        {
            Assert.Equal(TradeMath.CaravanCame.Waiting, TradeMath.WhatACaravanDid(10d, 12d, 20d, double.NaN, false, false, false));
            Assert.Equal(TradeMath.CaravanCame.Waiting, TradeMath.WhatACaravanDid(36d, 12d, 20d, double.NaN, false, false, false));
            Assert.Equal(TradeMath.CaravanCame.NeverCame, TradeMath.WhatACaravanDid(36.5d, 12d, 20d, double.NaN, false, false, false));
            Assert.Equal(TradeMath.CaravanCame.NeverCame, TradeMath.WhatACaravanDid(11d, 12d, 20d, double.NaN, false, true, false));
            Assert.Equal(TradeMath.CaravanCame.NeverCame, TradeMath.WhatACaravanDid(11d, 12d, 20d, double.NaN, false, false, true));
            Assert.Equal(TradeMath.CaravanCame.Waiting, TradeMath.WhatACaravanDid(12.5d, 12d, 20d, 12d, false, false, false));
            Assert.Equal(TradeMath.CaravanCame.Sold, TradeMath.WhatACaravanDid(12.5d, 12d, 20d, 12d, true, false, false));
            Assert.Equal(TradeMath.CaravanCame.Sold, TradeMath.WhatACaravanDid(13d, 12d, 20d, 12d, false, false, true));
            Assert.Equal(TradeMath.CaravanCame.CameAfterYou, TradeMath.WhatACaravanDid(22d, 12d, 20d, 21d, false, false, false));
            Assert.Equal(TradeMath.CaravanCame.Sold, TradeMath.WhatACaravanDid(21d, 12d, 20d, 20d, false, false, false));
        }

        [Fact]
        public void A_purse_forecast_is_weighed_against_the_larger_of_what_was_said_and_what_was_held()
        {
            Assert.Equal(0f, TradeMath.PurseMissedBy(1000, 1000), 4);
            Assert.Equal(-0.5f, TradeMath.PurseMissedBy(2000, 1000), 4);
            Assert.Equal(0.5f, TradeMath.PurseMissedBy(1000, 2000), 4);
            Assert.Equal(-1f, TradeMath.PurseMissedBy(5000, 0), 4);
            Assert.Equal(0f, TradeMath.PurseMissedBy(0, 0), 4);
            Assert.Equal(1f, TradeMath.PurseMissedBy(0, 300), 4);
        }

        [Fact]
        public void Conf_retimed_from_where_you_stand_moves_with_the_ride_and_the_score_moves_with_it()
        {
            Assert.Equal(0.5f, Confidence.Retimed(0.5f, 2f, 2f), 5);
            Assert.Equal(0.6f, Confidence.Retimed(0.3f, 3f, 0f), 5);
            Assert.Equal(0.3f, Confidence.Retimed(0.6f, 0f, 3f), 5);
            Assert.Equal(1f, Confidence.Retimed(0.9f, 6f, 0f), 5);
            Assert.Equal(0.01f, Confidence.Retimed(0.01f, 0f, 9f), 5);
            Assert.Equal(0.4f, Confidence.Retimed(0.4f, float.NaN, 1f), 5);
            Assert.Equal(0f, Confidence.Retimed(0f, 1f, 2f), 5);
            var rng = new Random(2925);
            for (int round = 0; round < 5000; round++)
            {
                float was = (float)rng.NextDouble() * 9f, now = (float)rng.NextDouble() * 9f;
                float scanned = Confidence.Of(true, 100, rng.Next(0, 60), rng.Next(1, 40), was, 0, -1f,
                                              rng.Next(3) == 0 ? Confidence.NotKnown : (float)rng.NextDouble() * 9f, 0.5f);
                Assert.True(Confidence.Retimed(scanned, was, now) <= Confidence.MostItCanBe(now) + 1E-5f);
            }
            Assert.Equal(5f, TradeMath.KeyAtAnotherConf(10f, 0.5f, 0.25f), 4);
            Assert.Equal(10f, TradeMath.KeyAtAnotherConf(10f, 0f, 0.25f), 4);
            Assert.Equal(10f, TradeMath.KeyAtAnotherConf(10f, 0.5f, float.NaN), 4);
            Assert.Equal(0f, TradeMath.KeyAtAnotherConf(0f, 0.5f, 0.25f), 4);
            float scan = TradeMath.Key(1000L, 0.4f, 1f, true, 2f, 10, 3f);
            float conf = Confidence.Retimed(0.4f, 3f, 1.5f);
            Assert.Equal(TradeMath.Key(1000L, conf, 1f, true, 2f, 10, 1.5f),
                         TradeMath.KeyAtAnotherConf(TradeMath.KeyRetimed(scan, 3f, 1.5f), 0.4f, conf), 3);
        }

        [Fact]
        public void A_ledger_score_retimed_from_where_you_stand_moves_with_the_ride_as_the_scan_counts_it()
        {
            Assert.Equal(10f, TradeMath.KeyRetimed(10f, 2f, 2f), 4);
            Assert.Equal(5f, TradeMath.KeyRetimed(10f, 2f, 4f), 4);
            Assert.Equal(20f, TradeMath.KeyRetimed(10f, 2f, 1f), 4);
            Assert.Equal(40f, TradeMath.KeyRetimed(10f, 2f, 0.1f), 4);
            Assert.Equal(10f, TradeMath.KeyRetimed(10f, 0.2f, 0.4f), 4);
            Assert.Equal(0f, TradeMath.KeyRetimed(0f, 2f, 1f), 4);
            Assert.Equal(10f, TradeMath.KeyRetimed(10f, float.NaN, 1f), 4);
            float profit = TradeMath.Key(1000L, 0.8f, 1f, true, 2f, 10, 3f);
            Assert.Equal(TradeMath.Key(1000L, 0.8f, 1f, true, 2f, 10, 1.5f), TradeMath.KeyRetimed(profit, 3f, 1.5f), 3);
        }

        [Fact]
        public void The_ledger_shows_its_best_routes_by_the_score_it_shows_and_cuts_them_only_after_that()
        {
            var keys = new List<float> { 3f, 9f, 3f, 12f, 1f };
            Assert.Equal(new List<int> { 3, 1, 0, 2, 4 }, TradeMath.ByShownScore(keys, 30));
            Assert.Equal(new List<int> { 3, 1 }, TradeMath.ByShownScore(keys, 2));
            Assert.Empty(TradeMath.ByShownScore(null, 30));
        }

        [Fact]
        public void A_workshop_that_changed_owner_never_moves_the_hour_a_town_ticks()
        {
            Assert.Equal(10.375d, TradeMath.TheRunThatTellsTheTick(new[] { 10.375d, 10.8d }, 10.9d, double.NaN), 6);
            Assert.Equal(10.375d, TradeMath.TheRunThatTellsTheTick(new[] { 10.8d, 10.375d }, 10.9d, 9.375d), 6);
            Assert.True(double.IsNaN(TradeMath.TheRunThatTellsTheTick(new[] { 10.8d }, 10.9d, 9.375d)));
            Assert.Equal(10.8d, TradeMath.TheRunThatTellsTheTick(new[] { 10.8d, 10.8d }, 10.9d, 9.375d), 6);
            Assert.Equal(10.99d, TradeMath.TheRunThatTellsTheTick(new[] { 10.99d }, 11.2d, 9.01d), 6);
            Assert.True(double.IsNaN(TradeMath.TheRunThatTellsTheTick(new[] { 7d }, 10.9d, double.NaN)));
            Assert.True(double.IsNaN(TradeMath.TheRunThatTellsTheTick(new double[0], 10.9d, 9.375d)));
            Assert.True(double.IsNaN(TradeMath.TheRunThatTellsTheTick(new[] { 11.5d }, 10.9d, double.NaN)));
        }

        [Fact]
        public void A_towns_daily_tick_once_seen_is_kept_after_its_workshops_stop_running()
        {
            Assert.Equal(0.3d, TradeMath.DaysSinceTheTick(0.3d, double.NaN), 6);
            Assert.Equal(1.7d, TradeMath.DaysSinceTheTick(1.7d, 9.2d), 6);
            Assert.Equal(0.5d, TradeMath.DaysSinceTheTick(2.5d, 2.5d), 6);
            Assert.Equal(0.25d, TradeMath.DaysSinceTheTick(double.NaN, 7.25d), 6);
            Assert.True(double.IsNaN(TradeMath.DaysSinceTheTick(5d, double.NaN)));
            Assert.True(double.IsNaN(TradeMath.DaysSinceTheTick(double.NaN, -1d)));
            Assert.True(double.IsNaN(TradeMath.DaysSinceTheTick(double.NaN, double.PositiveInfinity)));
            Assert.Equal(0.75f, TradeMath.ATownTicksIn(TradeMath.DaysSinceTheTick(double.NaN, 7.25d)), 4);
        }

        [Fact]
        public void Two_villages_of_the_same_name_are_told_apart_by_their_id_when_drawing_a_purse()
        {
            var draws = new List<(int gold, TradeMath.TillDraw from, string who, string id)>
            {
                (300, TradeMath.TillDraw.Villagers, "Village X", "village_x1"),
                (700, TradeMath.TillDraw.VillagesNextTrips, "Village X", "village_x2"),
                (400, TradeMath.TillDraw.Villagers, "Village W", "village_w"),
                (100, TradeMath.TillDraw.VillagesNextTrips, "Village W", "village_w")
            };
            var split = TradeMath.TillDrawsBySource(draws, 5);
            Assert.Equal(new List<string> { "Village W" }, split.both);
            Assert.Equal(new[] { "Village X", "Village W", "Village X" }, split.top.ConvertAll(one => one.who).ToArray());
            Assert.Equal(new[] { 700L, 500L, 300L }, split.top.ConvertAll(one => one.gold).ToArray());
        }

        [Fact]
        public void What_a_caravan_pays_buying_in_a_town_reaches_its_purse_less_the_games_tax()
        {
            Assert.Equal(16, TradeMath.WhatAPurseKeepsOfAPurchase(54, 0.7f));
            Assert.Equal(54, TradeMath.WhatAPurseKeepsOfAPurchase(54, 0f));
            Assert.Equal(54, TradeMath.WhatAPurseKeepsOfAPurchase(54, -0.5f));
            Assert.Equal(0, TradeMath.WhatAPurseKeepsOfAPurchase(54, 1f));
            Assert.Equal(0, TradeMath.WhatAPurseKeepsOfAPurchase(54, 1.5f));
            Assert.Equal(0, TradeMath.WhatAPurseKeepsOfAPurchase(54, float.NaN));
            Assert.Equal(0, TradeMath.WhatAPurseKeepsOfAPurchase(0, 0.7f));
            Assert.Equal(0, TradeMath.WhatAPurseKeepsOfAPurchase(-5, 0.7f));
            Assert.Equal(int.MaxValue, TradeMath.WhatAPurseKeepsOfAPurchase(int.MaxValue, 0f));
        }

        [Fact]
        public void Caravans_buying_in_a_town_refill_its_purse_after_the_sellers_arriving_with_them_draw_it()
        {
            double Closed(double till, double days) => 40000d - (40000d - till) * Math.Pow(0.75d, days);
            var paid = new List<(float days, int gold)> { (0.5f, 30000), (1f, 5000) };
            var taken = new List<(float days, int gold)> { (0.5f, 4000), (1.5f, 2000), (5f, 9000) };
            double drawn = Math.Max(0d, Closed(20000d, 0.5d) - 30000d) + 4000d;
            double refilled = Math.Max(0d, Closed(drawn, 0.5d) - 5000d);
            double expected = Closed(Closed(refilled, 0.5d) + 2000d, 0.5d);
            Assert.Equal((int)Math.Round(expected), TradeMath.TillWhenYouArrive(20000, 40000, paid, 2f, taken));
            Assert.Equal((int)Math.Round(Closed(Closed(20000d, 0.5d) + 4000d, 0.5d)),
                         TradeMath.TillWhenYouArrive(20000, 40000, null, 1f, taken));
            Assert.Equal(TradeMath.TillWhenYouArrive(20000, 40000, paid, 2f),
                         TradeMath.TillWhenYouArrive(20000, 40000, paid, 2f, new List<(float, int)>()));
            Assert.Equal((int)Math.Round(Closed(20000d, 0.4d) - 0.25d * 30000d + 0.25d * 4000d),
                         TradeMath.TillWhenYouArrive(20000, 40000, paid, 0.4f, taken));
            var odd = new List<(float days, int gold)> { (0.2f, 0), (0.3f, -70), (float.NaN, 500) };
            Assert.Equal((int)Math.Round(Closed(20500d, 1d)), TradeMath.TillWhenYouArrive(20000, 40000, null, 1f, odd));
        }

        [Fact]
        public void A_towns_purse_never_holds_more_on_arrival_than_the_most_the_route_scan_and_the_marker_count_on()
        {
            var rng = new Random(88);
            for (int i = 0; i < 20000; i++)
            {
                int gold = rng.Next(-100, 90000);
                int wouldHold = rng.Next(0, 90000);
                var paid = new List<(float days, int gold)>();
                var taken = new List<(float days, int gold)>();
                for (int k = rng.Next(0, 8); k > 0; k--) paid.Add(((float)rng.NextDouble() * 6f, rng.Next(-10, 40000)));
                for (int k = rng.Next(0, 8); k > 0; k--) taken.Add(((float)rng.NextDouble() * 6f, rng.Next(-10, 9000)));
                paid.Sort((x, y) => x.days.CompareTo(y.days));
                taken.Sort((x, y) => x.days.CompareTo(y.days));
                int most = TradeMath.MostATillCanHold(gold, wouldHold, taken);
                float days = (float)rng.NextDouble() * 8f;
                Assert.True(TradeMath.TillWhenYouArrive(gold, wouldHold, paid, days, taken) <= most);
                Assert.True(TradeMath.TillWhenYouArrive(gold, wouldHold, paid, days) <= TradeMath.MostATillCanHold(gold, wouldHold, null));
            }
            Assert.Equal(40000, TradeMath.MostATillCanHold(20000, 40000, null));
            Assert.Equal(50000, TradeMath.MostATillCanHold(50000, 40000, null));
            Assert.Equal(46000, TradeMath.MostATillCanHold(20000, 40000,
                                                           new List<(float, int)> { (1f, 4000), (2f, 2000), (3f, -5) }));
            Assert.Equal(int.MaxValue, TradeMath.MostATillCanHold(int.MaxValue, 0, new List<(float, int)> { (1f, 5) }));
        }

        [Fact]
        public void A_landing_rules_out_a_route_only_when_even_the_price_before_it_lands_cannot_clear_the_margin()
        {
            Assert.False(TradeMath.LandingCannotLiftItPastTheMargin(100, 200, 150, 50, 0.9f, 0.2f));
            Assert.True(TradeMath.LandingCannotLiftItPastTheMargin(100, 200, 120, 50, 0.9f, 0.2f));
            Assert.True(TradeMath.LandingCannotLiftItPastTheMargin(100, 200, 50, 50, 0.9f, 0.2f));
            Assert.False(TradeMath.LandingCannotLiftItPastTheMargin(100, 200, 120, 0, 0.9f, 0.2f));
            Assert.False(TradeMath.LandingCannotLiftItPastTheMargin(100, 200, 120, -40, 0.9f, 0.2f));
            Assert.False(TradeMath.LandingCannotLiftItPastTheMargin(100, 200, 0, 50, 0.9f, 0.2f));
            Assert.False(TradeMath.LandingCannotLiftItPastTheMargin(100, 0, 120, 50, 0.9f, 0.2f));
            Assert.False(TradeMath.LandingCannotLiftItPastTheMargin(100, 200, 120, 50, float.NaN, 0.2f));
            for (int unlanded = 1; unlanded <= 400; unlanded++)
            {
                if (!TradeMath.LandingCannotLiftItPastTheMargin(100, 200, unlanded, 30, 0.9f, 0.2f)) continue;
                for (int landedPrice = 1; landedPrice <= unlanded; landedPrice++)
                    Assert.False(TradeMath.BuyAcceptable(100, TradeMath.Realizable(
                        TradeMath.ForecastWithin(200, landedPrice), 0.9f), 0.2f));
            }
        }

        [Fact]
        public void A_ride_that_sails_then_goes_ashore_waits_for_the_landing_and_walks_on_at_the_hour_it_lands()
        {
            TradeMath.Pace pace = PaceOf(4f, night: -0.25f);
            pace.Sea = 6f;
            var sea = RoadOf((Sea, 1, 0, 30f));
            var sails = new[] { SailOf(0.5f, 1f) };
            var land = RoadOf((Plain, 2, 0, 40f));
            double afloat = TradeMath.DaysAlong(sea, pace, null, 3d, 2, 22, true, null, sails) * 24d;
            Assert.Equal(30d * 1.2d / 9d, afloat, 3);
            double walk = TradeMath.DaysAlong(land, pace, null, 3d + afloat + 2d, 2, 22, true, null) * 24d;
            Assert.Equal(afloat + 2d + walk,
                         TradeMath.DaysAfloatThenAshore(sea, sails, 2f, land, pace, null, 3d, 2, 22, true, null) * 24d, 3);
            double late = TradeMath.DaysAlong(land, pace, null, 3d + afloat + 8d, 2, 22, true, null) * 24d;
            Assert.True(late > walk);
            Assert.Equal(afloat + 8d + late,
                         TradeMath.DaysAfloatThenAshore(sea, sails, 8f, land, pace, null, 3d, 2, 22, true, null) * 24d, 3);
            double straightOn = TradeMath.DaysAlong(land, pace, null, 3d + afloat, 2, 22, true, null) * 24d;
            Assert.Equal(afloat + straightOn,
                         TradeMath.DaysAfloatThenAshore(sea, sails, float.NaN, land, pace, null, 3d, 2, 22, true, null) * 24d, 3);
            Assert.Equal(afloat + straightOn,
                         TradeMath.DaysAfloatThenAshore(sea, sails, -5f, land, pace, null, 3d, 2, 22, true, null) * 24d, 3);
            Assert.Equal(0f, TradeMath.DaysAfloatThenAshore(sea, sails, 2f, land, null, null, 3d, 2, 22, true, null));
            Assert.Equal(TradeMath.FurthestThereIs,
                         TradeMath.DaysAfloatThenAshore(sea, sails, 2f, land, PaceOf(0f), null, 3d, 2, 22, true, null));
        }

        [Fact]
        public void The_walk_after_a_landing_reads_the_weather_and_Disorganized_hours_where_they_stand_by_then()
        {
            TradeMath.Pace pace = PaceOf(4f, snow: -0.5f, slow: -0.4f, slowHours: 6d);
            pace.Sea = 6f;
            var sea = RoadOf((Sea, 1, 5, 24f));
            var sails = new[] { SailOf(0f, 1f) };
            var land = RoadOf((Plain, 2, 9, 40f));
            SkyOf sky = new SkyOf().Set(9, 0d, false, false).Set(9, 7d, true, true);
            float alone = TradeMath.DaysAlong(sea, pace, sky, 3d, 2, 22, true, null, sails);
            double landed = alone * 24d + 1d;
            double walk = TradeMath.DaysAlong(land, pace.After(landed), new TradeMath.SkyAfter(sky, landed),
                                              3d + landed, 2, 22, true, null) * 24d;
            var tally = new TradeMath.Tally();
            double ride = TradeMath.DaysAfloatThenAshore(sea, sails, 1f, land, pace, sky, 3d, 2, 22, true, tally) * 24d;
            Assert.Equal(landed + walk, ride, 3);
            Assert.True(tally.Snow > 0d);
            Assert.Equal(tally.Snow, tally.Wet, 6);
            Assert.Equal(ride - 1d, tally.Hours, 3);
            Assert.True(walk > TradeMath.DaysAlong(land, pace.After(landed), null, 3d + landed, 2, 22, true, null) * 24d);
            var later = new TradeMath.SkyAfter(sky, 5d);
            later.Read(9, 1d, out bool wet, out bool snowy, out double changes);
            Assert.False(snowy);
            Assert.Equal(2d, changes, 6);
            later.Read(9, 3d, out wet, out snowy, out changes);
            Assert.True(snowy);
            Assert.True(wet);
        }

        [Fact]
        public void A_turn_seen_after_the_watch_began_counts_for_the_days_it_could_have_been_seen_in()
        {
            Assert.Equal(1f / 2.5f, TradeMath.HowOftenSuchATurnComes(0.5f, 3f), 5);
            Assert.Equal(1f / 7f, TradeMath.HowOftenSuchATurnComes(0.5f, 20f), 5);
            Assert.Equal(1f / 7f, TradeMath.HowOftenSuchATurnComes(3f, 20f), 5);
            Assert.Equal(0f, TradeMath.HowOftenSuchATurnComes(0.5f, 1.2f));
            Assert.Equal(1f, TradeMath.HowOftenSuchATurnComes(0f, 1f), 5);
            Assert.Equal(0f, TradeMath.HowOftenSuchATurnComes(-0.1f, 5f));
            Assert.Equal(0f, TradeMath.HowOftenSuchATurnComes(float.NaN, 5f));
            Assert.Equal(0f, TradeMath.HowOftenSuchATurnComes(0.5f, float.NaN));
        }

        [Fact]
        public void Caravans_yet_to_choose_a_market_land_what_their_turns_bring_in_the_days_left_after_their_ride()
        {
            var turns = new List<(float lead, float perDay)> { (0.5f, 2f), (1.5f, 1f), (float.NaN, 9f), (0.2f, -3f) };
            Assert.Equal(2f * 1.5f + 1f * 0.5f, TradeMath.WhatUnseenCaravansBring(turns, 2f), 4);
            Assert.Equal(2f * 0.5f, TradeMath.WhatUnseenCaravansBring(turns, 1f), 4);
            Assert.Equal(0f, TradeMath.WhatUnseenCaravansBring(turns, 0.4f));
            Assert.Equal(0f, TradeMath.WhatUnseenCaravansBring(turns, float.NaN));
            Assert.Equal(0f, TradeMath.WhatUnseenCaravansBring(null, 2f));
        }

        [Fact]
        public void What_is_seen_on_the_road_and_what_is_yet_to_choose_the_market_add_up_to_all_that_lands()
        {
            float[] legs = { 0.5f, 1.5f, 2.5f };
            const int turnsADay = 10;
            const int daysWatched = 30;
            float rate = turnsADay;
            var turns = new List<(float lead, float perDay)>();
            for (int k = 0; k < turnsADay * daysWatched; k++)
            {
                float chose = k / (float)turnsADay;
                float leg = legs[k % legs.Length];
                float landed = chose + leg;
                if (landed > daysWatched || landed < daysWatched - TradeMath.ACaravansTurnIsKeptFor) continue;
                float perDay = TradeMath.HowOftenSuchATurnComes(leg, daysWatched);
                if (perDay > 0f) turns.Add((leg, perDay));
            }
            foreach (float within in new[] { 0.5f, 1f, 2f, 3f })
            {
                float onTheRoad = 0f;
                foreach (float leg in legs) onTheRoad += rate / legs.Length * Math.Min(within, leg);
                float unseen = TradeMath.WhatUnseenCaravansBring(turns, within);
                Assert.Equal(rate * within, onTheRoad + unseen, rate * within * 0.03f);
            }
        }

        [Fact]
        public void The_unseen_draw_on_a_purse_is_spread_over_each_quarter_day_it_comes_in()
        {
            var draws = new List<(float lead, float perDay)> { (0.5f, 400f) };
            var into = new List<(float days, int gold)>();
            TradeMath.UnseenDraws(draws, 1f, into);
            Assert.Equal(2, into.Count);
            Assert.Equal((0.625f, 100), into[0]);
            Assert.Equal((0.875f, 100), into[1]);
            into.Clear();
            TradeMath.UnseenDraws(draws, 50f, into);
            Assert.Equal(38, into.Count);
            int all = 0;
            foreach (var one in into) all += one.gold;
            Assert.Equal((int)TradeMath.WhatUnseenCaravansBring(draws, 10f), all);
            into.Clear();
            TradeMath.UnseenDraws(draws, float.NaN, into);
            TradeMath.UnseenDraws(null, 5f, into);
            Assert.Empty(into);
        }

        [Fact]
        public void A_good_under_a_tenth_a_day_of_the_best_good_to_buy_is_left_as_thin()
        {
            double pottery = TradeMath.KeyByProfit(0.57f, 1f, true, 0.7f) * 117d;
            double sheep = TradeMath.KeyByProfit(0.41f, 1f, true, 4.3f) * 8d;
            double velvet = TradeMath.KeyByProfit(0.27f, 1f, true, 4.0f) * 252d;
            Assert.True(TradeMath.TooThinBeside(sheep, pottery));
            Assert.False(TradeMath.TooThinBeside(velvet, pottery));
            Assert.False(TradeMath.TooThinBeside(pottery, pottery));
            Assert.True(TradeMath.TooThinBeside(9.99d, 100d));
            Assert.False(TradeMath.TooThinBeside(10d, 100d));
            Assert.False(TradeMath.TooThinBeside(0d, 0d));
            Assert.False(TradeMath.TooThinBeside(double.NaN, 100d));
        }

        [Fact]
        public void The_ledger_looks_again_only_once_its_last_scan_has_rested_nine_times_as_long()
        {
            Assert.True(TradeMath.TheScanHasRested(0L, 0L, 9d));
            Assert.False(TradeMath.TheScanHasRested(899L, 100L, 9d));
            Assert.True(TradeMath.TheScanHasRested(900L, 100L, 9d));
            Assert.True(TradeMath.TheScanHasRested(long.MaxValue / 2, 1000L, 9d));
        }

        [Fact]
        public void A_caravan_sale_comes_as_more_and_a_caravan_purchase_as_less()
        {
            Assert.Equal((12, true), TradeMath.WhatACaravanMoved(12));
            Assert.Equal((7, false), TradeMath.WhatACaravanMoved(-7));
            Assert.Equal((0, false), TradeMath.WhatACaravanMoved(0));
            Assert.Equal((0, false), TradeMath.WhatACaravanMoved(int.MinValue));
            Assert.Equal((int.MaxValue, false), TradeMath.WhatACaravanMoved(-int.MaxValue));
        }

        [Fact]
        public void The_town_tick_check_shifts_a_substitute_in_pair_order_exactly_as_the_daily_step_does()
        {
            var pairs = new[] { (0, 1, 0.5f), (1, 2, 0.9f) };
            var supply = new[] { 1000f, 100f, 10f };
            var demand = new[] { 10f, 30f, 60f };
            var stepSupply = (float[])supply.Clone();
            var stepDemand = (float[])demand.Clone();
            TradeMath.StepSupplyAndDemand(stepSupply, stepDemand, new[] { 1000, 100, 10 }, new[] { 10f, 30f, 60f }, pairs,
                                          (g, shelf, want, was, wasWanted) =>
                                              GameModel.TheGamesDailySupplyAndDemand(shelf, want, was, wasWanted));
            TradeMath.StepSupplyAndDemand(supply, demand, new[] { 1000, 100, 10 }, new[] { 10f, 30f, 60f }, null,
                                          (g, shelf, want, was, wasWanted) =>
                                              GameModel.TheGamesDailySupplyAndDemand(shelf, want, was, wasWanted));
            var before = (float[])demand.Clone();
            float[] shifts = TradeMath.ShiftsInPairOrder(supply, demand, pairs);
            for (int g = 0; g < 3; g++) Assert.Equal(stepDemand[g], demand[g], 4);
            Assert.Equal(demand[0] - before[0], shifts[0], 4);
            Assert.Equal(10f, shifts[0], 3);
            Assert.Empty(TradeMath.ShiftsInPairOrder(supply, demand, null));
        }

        [Fact]
        public void A_shift_counted_on_the_day_before_the_step_misses_what_the_game_moves_after_it()
        {
            var supply = new[] { 1000f, 100f };
            var demand = new[] { 21f, 19f };
            var unstepped = TradeMath.DemandShiftedToASubstitute(supply[0], demand[0], supply[1], demand[1], 0.9f);
            Assert.Equal(21f, unstepped.demand, 3);
            TradeMath.StepSupplyAndDemand(supply, demand, new[] { 1000, 100 }, new[] { 10f, 30f }, null,
                                          (g, shelf, want, was, wasWanted) =>
                                              GameModel.TheGamesDailySupplyAndDemand(shelf, want, was, wasWanted));
            float[] shifts = TradeMath.ShiftsInPairOrder(supply, demand, new[] { (0, 1, 0.9f) });
            Assert.True(shifts[0] > 0f);
        }

        [Fact]
        public void The_dice_alone_bring_a_village_trip_a_median_one_and_two_thirds_hours_sooner_than_their_average()
        {
            double[] one = TradeMath.HoursAllTheDiceTake(new[] { 0.15f });
            double all = 0d;
            foreach (double odds in one) all += odds;
            Assert.Equal(1d, all, 6);
            Assert.Equal(0d, one[0], 9);
            Assert.Equal(0.15d, one[1], 6);
            Assert.Equal(1f / 0.15f + 1f / 0.2f, TradeMath.HoursTheDiceAreSaidToTake(new[] { 0.15f, 0.2f }), 4);
            TradeMath.DiceAlone single = TradeMath.WhatTheDiceAloneGive(new List<float[]> { new[] { 0.15f } }, 24f);
            Assert.Equal(-5f / 3f, single.Median, 3);
            Assert.Equal(0.6276f, single.Early, 3);
            Assert.Equal(-17f / 3f, single.Low, 3);
            Assert.Equal(22f / 3f, single.High, 3);
            TradeMath.DiceAlone stay = TradeMath.WhatTheDiceAloneGive(new List<float[]> { new[] { 0.2f, 0.15f } }, 24f);
            Assert.Equal(-23f / 3f, stay.Low, 3);
            Assert.Equal(28f / 3f, stay.High, 3);
            Assert.True(float.IsNaN(TradeMath.WhatTheDiceAloneGive(new List<float[]>(), 24f).Median));
            Assert.True(float.IsNaN(TradeMath.WhatTheDiceAloneGive(null, 24f).Early));
        }

        [Fact]
        public void A_trip_sooner_than_all_its_dice_could_bring_it_is_named_and_one_inside_them_is_not()
        {
            Assert.True(TradeMath.CameSoonerThanTheDiceAllow(-7f, 6.17f));
            Assert.False(TradeMath.CameSoonerThanTheDiceAllow(-6f, 6.17f));
            Assert.False(TradeMath.CameSoonerThanTheDiceAllow(-9f, 10.67f));
            Assert.False(TradeMath.CameSoonerThanTheDiceAllow(float.NaN, 6.17f));
            Assert.False(TradeMath.CameSoonerThanTheDiceAllow(-30f, float.NaN));
        }

        [Fact]
        public void A_caravan_after_you_is_grouped_by_whether_your_sale_was_counted_and_how_soon_after_you_it_came()
        {
            Assert.Equal(6d, TradeMath.HoursYourSaleTakesToLandInFull, 6);
            Assert.Equal(TradeMath.YourSaleGroup.NotAfterYou, TradeMath.GroupedByYourSale(true, 10d, 9d));
            Assert.Equal(TradeMath.YourSaleGroup.NotAfterYou, TradeMath.GroupedByYourSale(true, 10d, 10d));
            Assert.Equal(TradeMath.YourSaleGroup.NotAfterYou, TradeMath.GroupedByYourSale(true, 10d, double.NaN));
            Assert.Equal(TradeMath.YourSaleGroup.NotCounted, TradeMath.GroupedByYourSale(false, 10d, 30d));
            Assert.Equal(TradeMath.YourSaleGroup.WithinItsLanding, TradeMath.GroupedByYourSale(true, 10d, 16d));
            Assert.Equal(TradeMath.YourSaleGroup.Later, TradeMath.GroupedByYourSale(true, 10d, 16.5d));
        }

        [Fact]
        public void The_workshop_reading_of_a_towns_hour_is_put_off_by_the_hours_between_it_and_the_real_tick()
        {
            Assert.Equal(0f, TradeMath.HoursTheWorkshopReadingWasOff(0f), 4);
            Assert.Equal(0f, TradeMath.HoursTheWorkshopReadingWasOff(1f), 4);
            Assert.Equal(6f, TradeMath.HoursTheWorkshopReadingWasOff(0.25f), 4);
            Assert.Equal(-6f, TradeMath.HoursTheWorkshopReadingWasOff(0.75f), 4);
            Assert.True(float.IsNaN(TradeMath.HoursTheWorkshopReadingWasOff(float.NaN)));
            Assert.True(float.IsNaN(TradeMath.HoursTheWorkshopReadingWasOff(1.5f)));
        }

        [Fact]
        public void A_figure_that_moved_past_twice_what_was_said_is_counted_apart_and_scores_nothing_on_the_curve()
        {
            Assert.True(TradeMath.MovedPastTwiceWhatWasSaid(100, 300));
            Assert.False(TradeMath.MovedPastTwiceWhatWasSaid(100, 200));
            Assert.True(TradeMath.MovedPastTwiceWhatWasSaid(-100, -201));
            Assert.False(TradeMath.MovedPastTwiceWhatWasSaid(0, 500));
            Assert.Equal(0f, TradeMath.OnTheCurve(3d), 4);
            Assert.Equal(-1f, TradeMath.OnTheCurve(-1d), 4);
            float weighed = 200f, curve = 100f * TradeMath.OnTheCurve(3d) + 100f * TradeMath.OnTheCurve(-1d);
            Assert.Equal(0f, TradeMath.ShareThatCameTrue(weighed, curve), 4);
            Assert.Equal(2f, TradeMath.UsedAgainstSaid(5, 10), 4);
            Assert.True(float.IsPositiveInfinity(TradeMath.UsedAgainstSaid(0, 3)));
            Assert.True(float.IsNaN(TradeMath.UsedAgainstSaid(0, 0)));
        }

        [Fact]
        public void A_village_load_carries_when_TradeLord_has_it_ready_set_off_and_its_party_home()
        {
            float wait = (1f / 0.15f - 0.5f) / 24f;
            float again = 1f / 0.15f / 24f;
            List<TradeMath.VillageLoad> loads = TradeMath.WhatAVillageSends(
                new[] { 40f, 20f }, new[] { 10f, 2f }, new[] { 1f, 1f }, new[] { false, false },
                0f, 0.1f, true, 0.25f, 7f, 0.5f, new[] { 1f });
            Assert.Equal(0.1f, loads[0].Ready, 4);
            Assert.Equal(0.1f, loads[0].Back, 4);
            Assert.Equal(0.1f + wait, loads[0].SetOut, 4);
            Assert.Equal(loads[0].SetOut + 0.25f, loads[0].Days, 4);
            Assert.False(loads[0].Unraised);
            List<TradeMath.VillageLoad> fresh = TradeMath.WhatAVillageSends(
                new[] { 40f, 20f }, new[] { 10f, 2f }, new[] { 1f, 1f }, new[] { false, false },
                0f, 0f, false, 0.25f, 7f, 0.5f, new[] { 1f });
            Assert.True(fresh[0].Unraised);
            Assert.Equal(wait + again, fresh[0].SetOut - fresh[0].Ready, 4);
            Assert.False(fresh[1].Unraised);
        }
        [Fact]
        public void A_shop_line_that_makes_gear_is_weighed_at_the_games_own_pick_with_each_items_selling_penalty()
        {
            var (perValue, value) = TradeMath.TheGamesPickWeighed(new List<(int value, float penalty)>
            {
                (100, 0.3f), (300, 0.35f)
            });
            double w1 = 1d / 200d, w2 = 1d / 400d;
            Assert.Equal((w1 * 100d / 1.3d + w2 * 300d / 1.35d) / (w1 + w2), perValue, 6);
            Assert.Equal((int)Math.Round((w1 * 100d + w2 * 300d) / (w1 + w2)), value);
            Assert.Equal((0d, 0), TradeMath.TheGamesPickWeighed(new List<(int value, float penalty)>()));
            Assert.Equal((0d, 0), TradeMath.TheGamesPickWeighed((List<(int value, float penalty)>)null));
            Assert.Equal(76, TradeMath.ATownPaysForAMake(76.9d, 1f));
            Assert.Equal(1, TradeMath.ATownPaysForAMake(0.2d, 1f));
            Assert.Equal(0, TradeMath.ATownPaysForAMake(0d, 1f));
            Assert.Equal(0, TradeMath.ATownPaysForAMake(50d, float.NaN));
        }

        [Fact]
        public void A_villager_ride_is_learned_only_inside_half_to_twice_the_flat_ride_and_counted_by_its_last_three()
        {
            Assert.True(TradeMath.ARideIsLearned(0.4f, 0.5f));
            Assert.False(TradeMath.ARideIsLearned(0.2f, 0.5f));
            Assert.False(TradeMath.ARideIsLearned(2.74f, 0.42f));
            Assert.False(TradeMath.ARideIsLearned(float.PositiveInfinity, 0.5f));
            var kept = new List<float>();
            foreach (float one in new[] { 0.5f, 0.6f, 0.4f, 0.9f }) TradeMath.KeepTheLast(kept, one, TradeMath.RidesLearnedPerWay);
            Assert.Equal(new[] { 0.6f, 0.4f, 0.9f }, kept.ToArray());
            Assert.Equal(0.6f, TradeMath.TheRideToCount(kept, 1f, null), 4);
            var ratios = new List<float> { 0.8f, 0.9f, 0.85f, 0.86f };
            Assert.Equal(1f, TradeMath.TheRideToCount(null, 1f, ratios), 4);
            ratios.Add(0.87f);
            Assert.Equal(0.86f, TradeMath.TheRideToCount(new List<float>(), 1f, ratios), 4);
            Assert.True(float.IsNaN(TradeMath.MedianOf(new List<float>())));
        }

        [Fact]
        public void A_party_heading_home_is_counted_its_learned_way_home_for_the_share_of_the_road_still_to_go()
        {
            Assert.Equal(0.25f, TradeMath.WhatIsLeftOfARide(0.5f, 5f, 10f), 4);
            Assert.Equal(0.5f, TradeMath.WhatIsLeftOfARide(0.5f, 15f, 10f), 4);
            Assert.Equal(0f, TradeMath.WhatIsLeftOfARide(0.5f, -1f, 10f), 4);
            Assert.True(float.IsNaN(TradeMath.WhatIsLeftOfARide(0.5f, 5f, 0f)));
            Assert.True(float.IsNaN(TradeMath.WhatIsLeftOfARide(float.NaN, 5f, 10f)));
        }

        [Fact]
        public void A_village_counts_its_party_coming_home_at_the_way_home_and_not_the_way_out()
        {
            float wait = (1f / 0.15f - 0.5f) / 24f;
            float stay = (1f / 0.2f - 0.5f) / 24f;
            List<TradeMath.VillageLoad> one = TradeMath.WhatAVillageSends(
                new[] { 40f, 20f }, new[] { 10f, 2f }, new[] { 1f, 1f }, new[] { false, false },
                0f, 0f, true, 0.25f, 9f, 0.5f, new[] { 1f });
            List<TradeMath.VillageLoad> two = TradeMath.WhatAVillageSends(
                new[] { 40f, 20f }, new[] { 10f, 2f }, new[] { 1f, 1f }, new[] { false, false },
                0f, 0f, true, 0.25f, 9f, 0.5f, new[] { 1f }, 0.75f);
            Assert.Equal(one[0].Days, two[0].Days, 4);
            Assert.Equal(one[0].SetOut + 0.25f + stay + 0.25f, one[1].Back, 4);
            Assert.Equal(two[0].SetOut + 0.25f + stay + 0.75f, two[1].Back, 4);
            Assert.Equal(wait + 0.25f, two[0].Days, 3);
        }
}

    internal static class GameModel
    {
        internal static (float supply, float demand) TheGamesDailySupplyAndDemand(float inStore, float wanted,
                                                                                float supply, float demand) =>
            (System.Math.Max(0.1f, supply * 0.85f + inStore * 0.15f), demand * 0.85f + wanted * 0.15f);
    }

    public class PartEatenFoodTests
    {
        [Fact]
        public void A_part_eaten_unit_counts_toward_the_last_day_of_food()
        {
            Assert.Equal(0, TradeMath.FoodShortOfADay(0, 0.05f, 80));
            Assert.Equal(1, TradeMath.FoodShortOfADay(0, 0.05f, 3));
            Assert.Equal(2, TradeMath.FoodShortOfADay(0, 2f, 80));
            Assert.Equal(1, TradeMath.FoodShortOfADay(1, 2f, 80));
            Assert.Equal(0, TradeMath.FoodShortOfADay(2, 2f, 0));
            Assert.Equal(0, TradeMath.FoodShortOfADay(1, 1.2f, 50));
        }
    }
}
