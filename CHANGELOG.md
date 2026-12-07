# Changelog

## 2.17.2

- Fixed TradeLord.log saying nothing when no haul animal was bought because the gold left to spend on that visit could not pay for one

## 2.17.1

- Fixed TradeLord.log writing code names such as ThinLot instead of a plain reason when a TradeLord ledger route was left off on arrival

## 2.17.0

- With Live world prices on, the map marker now drops a Buy From on the road once its goods will be gone before you get there
- TradeLord.log now names the goods a Buy From's shelf will run short of when the map marker drops it for that
- TradeLord.log's daily marker line now says how many Buy Froms were dropped because their shelf ran short

## 2.16.1

- Fixed TradeLord.log blaming a route from another market when a TradeLord ledger route was left off on arrival because the shelf ran out
- Fixed the ride check in TradeLord.log judging a ride your party did not travel most of the way on the road
- Fixed TradeLord.log writing twice on one visit to a market why no haul animal was bought
- Fixed TradeLord.log and the Test Autopilot log showing raw coin icon markup in game messages and events

## 2.16.0

- Buy haul animals now buys one over Most it will pay for a haul animal when the goods it carries on that load earn its whole price
- The hint for Most it will pay for a haul animal now says a dearer one is bought when its load earns its price, in every language
- TradeLord.log now names a haul animal turned down for its price, the bar it missed and what the goods it would carry would earn
- TradeLord.log now says how many haul animals were bought past Most it will pay for a haul animal because their load earned their price
- TradeLord.log now writes on every visit why no haul animal was on sale or cheap enough, not only on the first of several visits in a row

## 2.15.0

- In the Sold line, only the +N Trade XP now shows in red, and the rest of the line keeps its colour
- Test Autopilot now says who it recruited in a black line at the bottom, such as +1 Imperial Recruit recruited
- The TradeLord ledger now says how many routes it found at its top right, in larger letters, in place of a long line about sizing
- Fixed TradeLord.log naming the most a town's purse could hold, not its purse on arrival, when the map marker left a town too poor to pay

## 2.14.0

- The TradeLord ledger now lights the route you point at in gold, with a gold bar along its left edge, fading in and out
- Town names in the TradeLord ledger now show a gold underline as you point at them, so you can tell a click pins a map marker there
- The column headings in the TradeLord ledger now sit on a darker band
- The gold line under the headings of every TradeLord window now glows brightest in the middle and fades toward its ends
- The TradeLord ledger, Recent trades, What this means and Buy Workshops Remotely windows now cast a soft shadow on the map
- Net worth on the campaign map now sits between two thin gold lines

## 2.13.3

- Fixed TradeLord counting on more than 1000 in a village's purse when the village drops it back to 1000 before you arrive
- With Enable extended debug logging on, TradeLord.log now checks each hour how close its forecast of every village's purse came
- With Enable extended debug logging on, TradeLord.log now says what purse TradeLord expected a village to have on arrival and what it had

## 2.13.2

- Fixed TradeLordTestAutopilot.log leaving out that Trade is stuck at its learning limit when the save you had left already said the same

## 2.13.1

- Fixed Test Autopilot keeping part of a campaign you had left in memory after you load another save or go back to the main menu

## 2.13.0

- Adaptive spend limit now adds 1000 to what TradeLord may spend on a visit for every 10000 in your purse
- Most it will pay for a haul animal now defaults to 150%, so TradeLord pays up to half more than the cheapest price it knows

## 2.12.4

- TradeLord.log now writes the ground step read line only when what it reads changes, not every game hour

## 2.12.3

- Fixed TradeLordTestAutopilot.log showing the hour one too high for the second half of every hour

## 2.12.2

- Fixed Test Autopilot choosing the first of two event options that change just as little, instead of the last

## 2.12.1

- Fixed Test Autopilot not finding Poros when your game shows town names in a language that spells it differently
- Fixed Test Autopilot choosing an event option that says nothing of what it does over one that says Nothing happens

## 2.12.0

- Test Autopilot answers the game's events, such as Market Manipulation, with the option that changes the least, Nothing happens first
- Test Autopilot writes every event it answers, with each option and the one it chose, to TradeLordTestAutopilot.log
- Test Autopilot fills any room in your party with the cheapest lowest tier recruits at the next town or village it enters
- Test Autopilot puts one focus point on Trade when TradeLord warns that Trade is at its learning limit
- Test Autopilot pauses at day 21 00:00 only once, and keeps flying if you turn it back on

## 2.11.0

- TradeLord Test Autopilot is a new optional download beside TradeLord that flies a test run for you
- With Test Autopilot on, your party goes to Poros first, then wherever the map marker points, at the fastest speed
- Test Autopilot leaves each market a second after TradeLord trades there
- Test Autopilot asks bandits for free passage with TradeLord's line, then carries on at the fastest speed
- Test Autopilot pauses the game as day 21 begins, and stops to wait for you whenever the game asks you something
- Test Autopilot has its own green and red button beside Net worth, and is off whenever you load a save
- Test Autopilot also works beside earlier versions of TradeLord, and writes what it did to TradeLordTestAutopilot.log

## 2.10.1

- Fixed the game's news from the road showing below the Sold and Bought lines in a town, with Enable extended debug logging on
- Fixed the game's messages showing a moment late while the game is paused, with Enable extended debug logging on
- Fixed the game's repeated messages, such as a castle being defended, still showing one per line with Enable extended debug logging on
- Fixed Net worth on the campaign map changing a moment after your gold when TradeLord trades as you enter or leave a town

## 2.10.0

- Net worth, your gold and what you carry at the game's own value of each good, now shows just above your gold on the campaign map
- The TradeLord ledger now shows your Net worth beside its title
- TradeLord.log now writes your Net worth after each trade
- The Trade XP in the Sold line now shows in red
- With Enable extended debug logging on, the game's repeated messages, such as You've learned about, now show as one line with a count
- Fixed the campaign map pausing every hour on a long ride while the map marker weighs your cargo

## 2.9.31

- TradeLord now runs on game version 1.5.7.125802, and no longer on 1.5.6

## 2.9.30

- Fixed Restock and keep food (days of supply) counting a party of fewer than 20 men as eating a whole unit of food a day
- Fixed TradeLord treating a party as down to less than a day of its own food while it still had part of a unit to eat
- Fixed the TradeLord ledger opened on the road counting how soon a shelf empties from where it last scanned, not where you stand
- Fixed the Turkish What this means in the TradeLord ledger spelling the Qty column unlike the panel's heading

## 2.9.29

- Fixed TradeLord buying food for your party on your first visit to a market in a campaign loaded from a save older than 2.9.25

## 2.9.28

- TradeLord.log's checks and trading on arrival no longer set memory aside for a party before checking whose party it is

## 2.9.27

- Count what is on its way to a market no longer sets a little memory aside every time any party enters or leaves a settlement

## 2.9.26

- Fixed the TradeLord ledger opened on the road showing Conf as last scanned while Days and Score counted from where you stand

## 2.9.25

- TradeLord no longer buys food for your party on your first visit to a market in a new campaign, so your starting gold goes to trade goods
- Fixed What this means in the TradeLord ledger saying a shelf that empties first lowers Conf in the market you are in
- Count what is on its way to a market no longer checks every party entering a settlement for a villagers' ride, only villagers

## 2.9.24

- Fixed caravans heading for the market you are in lowering Conf there with Live world prices or Count what is on its way to a market off
- Fixed TradeLord.log's map marker table naming the caravans heading for a market as if they still lowered its Conf

## 2.9.23

- Fixed the map marker lowering a market's Conf for caravans and villagers heading there, which Count what is on its way already counts
- Fixed TradeLord aiming goods from the villagers' offer at a town that takes part of them over one that takes them all
- Fixed Conf marking down goods bought or sold in bulk a second time for how their price slides unit by unit
- The hint for Rank routes by confidence no longer names margin, and names a flat quote among what lowers Conf

## 2.9.22

- Fixed TradeLord buying lesser goods first in the market you are in, because buying most of a thin shelf there lowered Conf

## 2.9.21

- Fixed TradeLord buying lesser goods first in the market you are in, because a shelf running low after you buy lowered Conf
- With Enable extended debug logging on, TradeLord.log's buying plan now spells out what each good's Conf is made of

## 2.9.20

- Fixed TradeLord.log's villager check giving goods brought home unsold as the reason a village's next trip was ready (#197)
- Fixed the Count what is on its way to a market hint and What this means in the TradeLord ledger leaving out villagers

## 2.9.19

- Fixed Count what is on its way to a market counting a village's next trip fuller than its villagers can carry beside the goods they brought home (#197)
- Fixed Count what is on its way to a market leaving perk, building and culture bonuses out of the horses and mules villages make

## 2.9.18

- Fixed Count what is on its way to a market counting too few weapons, shields and clothing on days a workshop makes them more than once (#198)

## 2.9.17

- Fixed the campaign map still stuttering a little every in-game hour on the road while caravans and villagers are followed (#199)
- Fixed Count what is on its way to a market leaving out the quality the game rolls for the weapons, armour and clothing workshops make (#198)
- Fixed Count what is on its way to a market leaving out the goods villagers bring home unsold (#197)
- With Enable extended debug logging on, TradeLord.log's villager check says when a next trip carries goods its party brought home (#197)

## 2.9.16

- Fixed the campaign map stuttering every in-game hour on the road while the map marker weighs your cargo again (#199)
- The map marker weighs your cargo again in less time with Town travel ceiling off (#199)
- Fixed Count what is on its way to a market counting workshops making clothing, weapons and shields more or less often than the game makes them (#198)
- Fixed Count what is on its way to a market counting some villages' next trip a day late when their store was just short of full (#197)
- Fixed TradeLord.log's busiest frame leaving out the hourly forecast and the map marker (#199)
- With Enable extended debug logging on, TradeLord.log says how many markets the map marker left once their road was timed (#199)
- With Enable extended debug logging on, TradeLord.log's villager check says how much of a village's load came home unsold (#197)

## 2.9.15

- Fixed Count what is on its way to a market getting wrong how much of a good a town uses up when demand moves to a good standing in for it (#190)
- Fixed Count what is on its way to a market counting a town's workshops running again the same day at prices their first run had already moved (#191)
- Fixed Count what is on its way to a market leaving out the iron, hardwood, wool and leather workshops use up to make weapons, armour and gear (#191)
- Fixed Count what is on its way to a market timing villagers' rides at a fixed speed instead of how long each village's villagers really take (#197)
- Fixed TradeLord.log's villager check taking a visit villagers made before leaving their village for the next trip it was counted for (#197)
- Fixed TradeLord.log's villager check timing a next trip's ride from an earlier time the villagers left their village (#197)
- Fixed TradeLord.log's villager check rolling the game's own dice for a village's horses when it read how full the village store is (#197)
- With Enable extended debug logging on, TradeLord.log's villager check says what made each next trip ready and how full its store was (#197)
- With Enable extended debug logging on, TradeLord.log's town tick check counts the weapons, armour and other gear workshops make (#191)
- With Enable extended debug logging on, TradeLord.log's town tick check says how far a workshop's last run cleared the game's bar (#191)
- With Enable extended debug logging on, TradeLord.log says each hour how long the towns' use, workshops and purses took to work out

## 2.9.14

- With Enable extended debug logging on, TradeLord.log now compares what each town uses up each day with what TradeLord said (#189)
- With Enable extended debug logging on, TradeLord.log now compares the demand moved to a stand-in good each day with the game's (#190)
- With Enable extended debug logging on, TradeLord.log now also counts each town's use after demand moves as in the game (#190)
- With Enable extended debug logging on, TradeLord.log now compares what workshops make and take each day with what TradeLord said (#191)
- With Enable extended debug logging on, TradeLord.log now says why TradeLord expected a workshop run to stop (#191)
- With Enable extended debug logging on, TradeLord.log says each day for how many towns the hour they use their goods is known (#192)
- With Enable extended debug logging on, TradeLord.log says how far off a town's hour read from its workshops was (#192)
- Fixed TradeLord.log's caravan check judging which caravans came after you by when you were due instead of when you got there (#180)
- Fixed TradeLord.log's caravan check counting caravans from a ride you did not make (#180)
- With Enable extended debug logging on, TradeLord.log's caravan check shows your sale counted for each caravan and what you sold there (#180)
- With Enable extended debug logging on, TradeLord.log's caravan check splits caravans after you by whether your sale was counted (#180)
- With Enable extended debug logging on, TradeLord.log's caravan check says how often a day a change in your sale was taken in (#180)
- With Enable extended debug logging on, TradeLord.log's villager check says when a next trip left its village and how long it rode (#197)
- With Enable extended debug logging on, TradeLord.log's villager check compares how early or late next trips came with the game's dice (#197)
- With Enable extended debug logging on, TradeLord.log's villager check names next trips that came sooner than the game's dice allow (#197)
- With Enable extended debug logging on, TradeLord.log's villager check says where missing villagers are and how full their store is (#197)
- With Enable extended debug logging on, TradeLord.log's forecast check also scores each figure on TradeLord's own curve (#97)
- With Enable extended debug logging on, TradeLord.log's forecast check counts the figures that moved more than twice what was said (#97)

## 2.9.12

- Fixed Count what is on its way to a market counting villagers apart from caravans instead of in the order they reach a market (#188)
- Fixed Count what is on its way to a market pricing villagers' sales at today's prices instead of the prices they meet on arrival (#188)
- Fixed Count what is on its way to a market leaving horses and mules out of what a village's next trip sells (#196)
- Fixed TradeLord.log's villager check taking a village's empty visit to its town for the next trip it was counted for (#196)
- Fixed Count what is on its way to a market leaving workshops' goods out of the prices caravans and villagers meet on arrival (#191)
- Fixed Count what is on its way to a market counting a town's use of its goods through the day instead of once a day at its own hour (#189)
- Fixed Count what is on its way to a market leaving out how much of a good a town uses up when demand moves to or from a good standing in for it (#190)
- Fixed Count what is on its way to a market counting what a town earns from using up its goods at their worth instead of their price (#190)
- Fixed Count what is on its way to a market reading a town's daily hour off its workshops instead of the town's own hour (#192)
- Fixed Count what is on its way to a market reading the caravans' price averages too early in a new game (#193)
- Count what is on its way to a market now takes in a big change in your sale at the map marker's market straight away, once an hour at most (#180)
- Fixed Count what is on its way to a market counting your planned sale all or nothing for caravans due around the time you arrive (#180)

## 2.9.11

- Fixed Count what is on its way to a market counting a caravan's own sale twice in the prices it buys at in the same town (#174)
- Fixed Count what is on its way to a market pricing all the units a caravan sells or buys at the price of the first one (#175)
- Fixed Count what is on its way to a market taking what caravans not bound yet draw from a town's purse at the price left after their sale (#175)
- Fixed TradeLord.log's caravan check counting what a caravan sold at the price left after its sale instead of what it was paid (#175)
- Fixed Count what is on its way to a market leaving out what caravans already in a town will buy there before they leave (#176)
- With Enable extended debug logging on, TradeLord.log now says each hour how many caravans in a town are still to buy (#176)
- Fixed Count what is on its way to a market expecting caravans and villagers to set off half an hour later on average than they do (#177)
- Fixed Count what is on its way to a market letting a village's new villagers carry more than their men and pack animals can (#178)
- Fixed Count what is on its way to a market moving no demand onto a stand-in good when the town had no demand for it (#179)
- Fixed Count what is on its way to a market judging how much a caravan sells partly on today's prices instead of the prices it meets on arrival (#181)
- Fixed TradeLord.log's caravan line each hour counting caravans as selling at other prices when only goods they do not sell had moved (#182)
- Fixed TradeLord.log's caravan check counting villagers among the caravans still awaited (#183)
- Fixed TradeLord.log's villager check counting a village's later trips against what its first trip sold (#184)
- Fixed TradeLord.log counting only the looted villages sending a load in time as the looted villages it follows (#185)

## 2.9.10

- Fixed Count what is on its way to a market pricing what a caravan buys before its own sale reaches the shelf instead of as it leaves the town (#168)
- Fixed Count what is on its way to a market leaving out your own sale at the market the map marker sends you to when a caravan comes after you (#168)
- Fixed Count what is on its way to a market holding a town's supply and demand where they stand instead of moving them each day as the game does (#168)
- Fixed Count what is on its way to a market reading the prices caravans weigh a market against every hour instead of once a day as the game does (#168)

## 2.9.9

- Fixed Count what is on its way to a market counting caravans' sales and purchases at today's prices instead of the prices they meet on arrival (#168)
- With Enable extended debug logging on, TradeLord.log's caravan check now says what price a caravan was counted to meet and what it met (#168)
- With Enable extended debug logging on, TradeLord.log now says each hour how many caravans were counted at their arrival prices (#168)

## 2.9.8

- Fixed Count what is on its way to a market timing a village's next trip as if it made goods all day instead of once a day at its own hour (#173)
- Fixed Count what is on its way to a market leaving out what a looted village sends once it recovers before you arrive (#173)
- Fixed Count what is on its way to a market missing that a village makes more or less once its hearth crosses into a new level (#173)
- Fixed Count what is on its way to a market expecting villagers short of men to carry less than they do once their village tops them up (#173)
- With Enable extended debug logging on, TradeLord.log now says for how many villages it knows the hour they make their goods (#173)
- With Enable extended debug logging on, TradeLord.log now says how many looted villages it follows until they recover (#173)

## 2.9.7

- With Enable extended debug logging on, TradeLord.log now checks what villagers sold where you set off for against what was counted (#148)

## 2.9.6

- Fixed TradeLord timing a ride you set off on in the middle of the hour from where your party stood at the start of that hour (#172)
- Fixed TradeLord.log losing the marker check for a Staged Trading deal taken after going out to the map and back in (#150)
- Fixed TradeLord.log's shadow marker check weighing markets you went to on your own instead of the map marker's market (#103)

## 2.9.5

- With Enable extended debug logging on, TradeLord.log now scores the TradeLord ledger's promises by how many units they were for (#169)

## 2.9.4

- Fixed the TradeLord ledger's Left column and Conf counting a market's shelf as lasting until the next quarter day after it ran short (#146)
- Fixed Count what is on its way to a market putting a town's daily tick at the hour one of its workshops changed owner (#133)
- With Enable extended debug logging on, TradeLord.log's shadow marker check now compares profit a day with where you really sold (#103)

## 2.9.3

- With Enable extended debug logging on, TradeLord.log now says how the TradeLord ledger timed its routes when you open it on the road (#117)

## 2.9.2

- Fixed TradeLord.log leaving the marker check out for a Staged Trading deal taken at the market the map marker had marked (#150)
- Fixed TradeLord.log counting a ride as turned away from when a fight or a trade on the road only paused it (#171)

## 2.9.1

- Fixed TradeLord.log counting nearly every hour on the road as an hour a new Buy From waited for you to enter or leave a market (#108)
- Fixed TradeLord.log's weather step check reading a turn of the weather as a mismatch when night fell or day broke with it (#164)

## 2.9.0

- Fixed Count what is on its way to a market counting goods as landing in a town whose purse could no longer pay for them
- Fixed Count what is on its way to a market leaving out the gold a town pays its workshops for their goods and takes for their inputs
- Fixed Count what is on its way to a market expecting a workshop to run on a day its town's purse could not pay for its goods
- Fixed TradeLord refilling a poor town's purse bit by bit instead of at its daily tick once no workshop there had run for two days
- Fixed the forecast counting goods that land hours after you arrive at a market less than six hours away
- Fixed the forecast stock of a market jumping every six hours as your ride to it got shorter
- The TradeLord ledger now shows Days and Score from where your party stands when you open it on the road, and orders its routes by that Score
- On the road, a TradeLord ledger route whose road is still being measured shows its Days and Score as scanned, and says so
- Fixed TradeLord.log describing the ride from the market you stand in along an old road
- Fixed TradeLord.log taking two villages that share a name for one village counted twice
- With Enable extended debug logging on, TradeLord.log now says what sellers on the road want from a town's purse and what it can pay them
- With Enable extended debug logging on, TradeLord.log now says what each caravan Count what is on its way to a market counted was to sell and what it sold
- With Enable extended debug logging on, TradeLord.log now checks each hour how close its forecast of every town's purse came
- With Enable extended debug logging on, TradeLord.log now says what other parties buying food and horses and selling loot do to a town's purse and stock
- With Enable extended debug logging on, TradeLord.log now breaks each forecast check figure down into workshops, villagers, caravans and the town's own use
- With Enable extended debug logging on, TradeLord.log now compares the map marker with one that believes good news only at the next market
- With Enable extended debug logging on, TradeLord.log now counts each day the hours a new Buy From waited for you to enter or leave a market

## 2.8.9

- Fixed the map marker sending you back and forth between two markets on the road while nothing had changed
- Fixed the map marker sending you off to a new Buy From partway along a ride
- Fixed TradeLord counting on a town's purse refilling during a ride that ends before the town refills it
- Fixed TradeLord leaving out the gold a town takes in each day for the goods it uses up
- Fixed the forecast price of a market jumping every six hours as your ride to it got shorter
- Fixed the map marker and the TradeLord ledger timing the same ride from the market you stand in differently
- Fixed a Buy From's ride on to its Sell At being taken from an old route scan instead of timed afresh
- Fixed a Buy From counting as sold the goods Hold cargo for the best market would keep for the map marker's market
- Fixed Hold cargo for the best market leaving your ride to the market you sell at first out of the purse and travel ceiling it checks
- A town's purse on your arrival now counts in part the sellers due there around the time you arrive, rather than all or nothing
- With Enable extended debug logging on, TradeLord.log now says who draws a town's purse: caravans, villagers and the villages' next trips
- With Enable extended debug logging on, TradeLord.log now says what caravans not bound yet will draw from a town's purse and pay into it
- With Enable extended debug logging on, TradeLord.log now scores a Staged Trading deal you take against the map marker
- With Enable extended debug logging on, TradeLord.log now says when the map marker will not go back to a market it left on the road
- With Enable extended debug logging on, TradeLord.log now says when a new Buy From waits until you enter or leave a market
- With Enable extended debug logging on, TradeLord.log now says each day how often the map marker moved, turned back and dropped a Buy From

## 2.8.8

- Fixed travel times as you enter or leave a market counting from where your party stood, and how fast it rode, at the top of the hour

## 2.8.7

- Fixed TradeLord leaving out the gold caravans pay into a town's purse when they buy there
- The campaign map pauses for less time while the TradeLord ledger scans its routes, most of all with Town travel ceiling set to 0
- With Enable extended debug logging on, TradeLord.log now says what caravans on the road will pay into a town's purse as they buy there

## 2.8.6

- Fixed travel times not counting your party as Disorganized after a fight, or as recovered, until the next hour
- Fixed the campaign map pausing as you left a market where nothing had changed since the TradeLord ledger last scanned there
- With Enable extended debug logging on, TradeLord.log now says what purse TradeLord expected a town to have when you got there and what it had
- With Enable extended debug logging on, TradeLord.log now says how long each step of the TradeLord ledger's route scan took
- With Enable extended debug logging on, TradeLord.log now says when the TradeLord ledger kept its route scan as you left a market

## 2.8.5

- Fixed the map marker marking a market for goods Hold cargo for the best market would keep there for their own Sell At

## 2.8.4

- Fixed the map marker sending you to a TradeLord ledger route's Buy From for a route worth almost nothing, because your cargo sold well there
- Fixed the map marker pricing your cargo in a Buy From by other rules than in the market it marks for selling
- Fixed TradeLord.log saying the map marker moved to the town it was already on

## 2.8.3

- Fixed the map marker letting go of a TradeLord ledger route's Buy From partway through the ride once your wages had been paid
- TradeLord.log now counts your wages when it says your purse fell too far since the last route scan

## 2.8.2

- Fixed the map marker weighing a TradeLord ledger route's Buy From on the route alone, leaving out what your cargo would fetch there
- TradeLord.log now says how much selling what you carry adds when the map marker shows a TradeLord ledger route's Buy From

## 2.8.1

- Fixed the map marker never showing a TradeLord ledger route's Buy From once TradeLord had bought anything in the market you left
- TradeLord.log now says exactly why the map marker stopped showing a TradeLord ledger route's Buy From
- With Enable extended debug logging on, TradeLord.log now says why the map marker shows no Buy From of a TradeLord ledger route

## 2.8.0

- The map marker now shows the Buy From of a TradeLord ledger route when that route earns more a day than selling what you carry
- The map marker now shows the Buy From of the best TradeLord ledger route when you carry nothing to sell
- The Auto-mark best sell market on map hint now says when the map marker shows a TradeLord ledger route's Buy From
- TradeLord.log now says when the map marker shows a TradeLord ledger route's Buy From and what selling your cargo would earn instead
- Fixed TradeLord.log saying a good the TradeLord ledger listed was no longer priced when the market had simply run out of it

## 2.7.6

- Fixed Count what is on its way to a market leaving out what caravans that have not chosen a market yet will buy there
- Fixed Hold cargo for the best market selling a good, in the market the map marker sent you to, far below what its own Sell At pays

## 2.7.5

- Fixed the TradeLord ledger offering a good that the market then refused, because it left out the same good already in your cargo
- Fixed a good left only for lack of cargo room being reported as having nowhere in reach to resell it
- TradeLord no longer buys a good that earns under a tenth a day of the best good to buy at that market, weighed at the Conf of selling there
- Fixed a town whose purse is empty now never being weighed as a Sell At, even when it refills before you could get there
- Fixed a road not yet walked being timed as if its ground were flat until hundreds of other roads had been measured
- Fixed the campaign map stalling again and again while the TradeLord ledger measures roads with Town travel ceiling off
- Fixed the route scan and the map marker being slow with Town travel ceiling off
- With Enable extended debug logging on, TradeLord.log now says why a good the TradeLord ledger listed was left when you walked in
- With Enable extended debug logging on, TradeLord.log now says what both markets earn at their Conf when the map marker holds its mark
- With Enable extended debug logging on, TradeLord.log now says how long the route scan spent ranking markets and on what your cargo frees

## 2.7.4

- Fixed TradeLord expecting too much for goods it carries a day or more to a town that caravans will choose and restock before you arrive
- Fixed TradeLord counting a market's gold as it is now instead of what it will have when you arrive
- Fixed TradeLord timing your ride to a port town as partly at sea when you have ships but would walk there
- With War Sails, travel times that sail and then go ashore now count the wind, the waters, the hours going ashore and the ground you walk
- The route scan now drops sooner the routes whose sell price could never clear Minimum profit margin once goods land there
- Fixed TradeLord.log showing the raw profit a day when it said the map marker weighed each market at the Conf of selling there
- With Enable extended debug logging on, TradeLord.log now says how much gold a market will have when you get there
- With Enable extended debug logging on, TradeLord.log now says the hours going ashore on a ride that sails and then walks
- With Enable extended debug logging on, TradeLord.log now says what the count of caravans yet to choose a market is worked out from

## 2.7.3

- Fixed TradeLord expecting too much for goods it carries a day or more to a town that its villages restock before you arrive
- With Enable extended debug logging on, TradeLord.log now says each hour what the villages will send their towns before you arrive

## 2.7.2

- Fixed TradeLord buying goods with a low Conf just because they added up to more profit, when other goods earned more a day at their Conf
- With Enable extended debug logging on, TradeLord.log's buying plan now says what each buying order earns a day at the Conf of selling there

## 2.7.1

- TradeLord now runs on game version 1.5.6.125053, and no longer on 1.5.5
- Fixed every ride being timed at one pace, with no ground, night or weather, on game version 1.5.6
- Fixed the campaign map stuttering every hour on game version 1.5.6
- Fixed Count what is on its way to a market timing every caravan and villager in a straight line on game version 1.5.6
- Fixed War Sails perks and your ships' speed at sea not being counted on game version 1.5.6
- TradeLord.log now says once when a game update stops TradeLord reading a speed, and TradeLord stops trying until the game restarts

## 2.7.0

- With War Sails, travel times at sea now count the Open Sea and River speed bonuses and Shallow Draft on every stretch your ships sail
- With War Sails, travel times at sea now count an Undermanned or Overmanned crew, Overburdened ships and Over fleet size
- With War Sails, travel times at sea now count your Navigator's Shipmaster skill and the Shipmaster perks that change sailing speed
- With War Sails, travel times at sea now count snow on the way and the hours your party stays Disorganized
- With War Sails, travel times at sea now count the ships and crews of the parties in your army
- With War Sails, travel times at sea now count the game's option for faster movement on the campaign map
- With Enable extended debug logging on, TradeLord.log now says each hour what makes up your ships' speed at sea
- With Enable extended debug logging on, TradeLord.log now weighs your ships' speed against the game's own every hour at sea
- With Enable extended debug logging on, TradeLord.log now says how much of a ride at sea runs through open sea, coastal waters and river

## 2.6.0

- With War Sails, travel times now count the wind on a ride all at sea, along the course your ships would sail, leaving storms out
- With War Sails, travel times at sea now count the Fair Winds perk while the wind is behind you
- With War Sails, travel times at sea now count the Shock and Awe perk while the wind is against you
- TradeLord.log now says how much of a ride is at sea and what the War Sails wind adds to your ships' speed there
- TradeLord.log now says whether rides at sea are timed with the War Sails wind, and why not when they are not

## 2.5.3

- Fixed the map marker missing a better market while the Sell At your goods were bought for was not the marked one
- Fixed TradeLord buying in the order that earns less when your cargo room ran out before your purse
- Fixed the hint for Village travel ceiling giving its default as 1 where the slider shows 1.0

## 2.5.2

- TradeLord.log now says how much of a market's till the sellers already on the road will draw before you arrive

## 2.5.1

- Fixed a villager walking home empty counting against its own village
- A villager loading a village's goods counts against that village when you buy there, and against the town it carries them to when you sell there

## 2.5.0

- Villagers heading home no longer count against a village in its Carv. count or the Conf it feeds, so villages are in the running again
- TradeLord now buys in the order that earns more even where that means taking the ledger's own rows out of their order
- The map marker now counts the oldest price you have recorded for a market against it, not whichever good sat first in your cargo
- Fixed a road TradeLord could not walk being timed as if the ground were flat
- TradeLord.log now says which test threw an opening price away: your margin, the till, your cargo room or a better route
- TradeLord.log now says what the slowest road walk of the hour was, how long it was and what it cost to walk
- TradeLord.log now says how the game's own Speed ran while you rode, from the slowest reading to the quickest

## 2.4.5

- The TradeLord ledger says when it is still measuring roads, and more routes appear as they are measured
- TradeLord.log now says how many roads a route scan left for the background rather than walking them while you waited

## 2.4.4

- TradeLord.log now says how much longer a road TradeLord has not walked takes even on an hour when the ledger walked every road it needed

## 2.4.3

- TradeLord.log now says how much longer a road it has not walked takes than the game's own distance makes it look
- TradeLord.log now counts a route scan in the busiest frame, so a scan that holds the map up shows there

## 2.4.2

- Fixed TradeLord.log calling the map marker's profit a day figure gold a day
- The map marker now counts a market's till against it where the till cannot take your whole cargo, so a village with a small purse falls behind
- The Carv. count and the Conf it feeds now count villagers as well as caravans at or heading for a market
- TradeLord.log now writes the Conf of every market the map marker priced, with its till and the traffic heading there, and sums the day

## 2.4.0

- Fixed the map freezing for seconds when the TradeLord ledger scanned, as it no longer walks the road to every market while you wait
- TradeLord now weighs both buying orders against your purse and your cargo room and buys in the one that earns more
- TradeLord.log now says what carried you when TradeLord gave its time and again on arrival, with your prisoners, wounded, mounts and morale
- TradeLord.log now writes the number the map marker chose on, so the market it marked is never listed behind one paying more a day
- Fixed the TradeLord ledger panel showing an older scan than the last one while it was open
- Fixed the caravan ride check never writing its straight line reading into TradeLord.log

## 2.3.4

- Fixed the caravan ride check in TradeLord.log giving an average where the middle half and the count arriving late say more
- The caravan ride check in TradeLord.log now says how far the caravans it set aside for fleeing or fighting ran from what was said

## 2.3.3

- Fixed TradeLord.log losing the weather step check that reads the snow and wet ground steps as the weather turns over your party

## 2.3.2

- Fixed TradeLord.log losing what the busiest frame spent on TradeLord's travel work

## 2.3.1

- Fixed TradeLord.log losing the night step, the Disorganized step, the game clock check and the ground step readings
- Fixed TradeLord.log losing the ride check that weighs every ride you set off on against the time TradeLord gave for it
- Fixed TradeLord.log losing the caravan ride check that weighs how close Count what is on its way to a market came to when caravans arrived

## 2.3.0

- Travel times are now worked out along the road the game's own pathfinding would take, with the ground, the weather and the nights on the way
- Fixed the ground and the weather on a ride being read along a straight line instead of the road your party would actually ride
- Fixed the game freezing for many seconds the first time TradeLord looks for routes with Town travel ceiling at 0
- On the campaign map, TradeLord now walks the roads between the markets within your travel ceilings in the background, nearest first

## 2.2.10

- The ledger is worked out faster, as TradeLord now skips a market whose best possible price could never clear your Min profit margin

## 2.2.9

- Fixed a promise counting as missed, and its market losing trust, when you walked in long after the day it said
- Fixed a forecast figure counting as missed when you walked in long after the day it said
- TradeLord.log's promise check now says how many days after the promise was made you walked in

## 2.2.8

- TradeLord.log's promise check now says the price TradeLord had for that market and what it counted as landing by your arrival

## 2.2.7

- TradeLord.log's cursor notes now say whether the campaign map is getting your mouse and what TradeLord's own layer takes
- TradeLord.log's cursor notes now name the spot the game itself reports under your mouse

## 2.2.6

- The map now hitches less, as the map marker leaves out a market that could not pay enough for your cargo to beat the best it found

## 2.2.5

- The map now hitches less with Town travel ceiling at 0, where the map marker weighs every market there is

## 2.2.4

- TradeLord now finds its routes quicker, so the map hitches less when you walk into a town

## 2.2.3

- TradeLord now reads the weather along a road with less work, so the map runs a little smoother

## 2.2.2

- Fixed the campaign map stuttering worse the longer you played

## 2.2.1

- Fixed Hold cargo for the best market holding a good for its Sell At when the marked market pays more for it
- Fixed TradeLord.log giving the wrong reason when a sale had no Hold cargo for the best market line
- Fixed the message when TradeLord holds your cargo naming only the Sell At when goods were kept for the marked market
- The hint for Hold cargo for the best market now says it holds goods you bought for their Sell At, or the marked market where it pays more
- Fixed a good from a villagers' offer getting a Sell At that does not pay your Min profit margin on it

## 2.2.0

- Hold cargo for the best market now holds each good for the Sell At it was bought for, or else for the marked market
- Hold cargo for the best market now holds a good for its Sell At even with Auto-mark best sell market on map off
- When TradeLord holds your cargo, the message now says it keeps your goods for their Sell At instead of the marked market
- The hint for Hold cargo for the best market now says a good is held for its Sell At, or else the marked market, in every language
- TradeLord.log now says whether each held good was kept for the Sell At it was bought for or for the marked market
- TradeLord.log now writes every sale against the Hold cargo for the best market line, or says why that sale had none
- Fixed TradeLord.log naming a best other buyer past your travel ceilings after a sale
- With Enable extended debug logging on, TradeLord.log now says what the best other buyer would pay for all the units of each sale

## 2.1.1

- Fixed TradeLord picking where to sell goods from a villagers' offer by what they fetch instead of the profit a day over what you paid
- Fixed the map marker not starting from the Sell At that goods from a villagers' offer were bought for

## 2.1.0

- Fixed TradeLord spending your purse on other goods before the ones the TradeLord ledger offered at that market
- TradeLord now buys as many of a good as the TradeLord ledger's Qty shows, for the Sell At the TradeLord ledger shows
- TradeLord now ranks trades by their profit a day for each unit of weight carried, or herd room taken, so light and costly goods come first
- The TradeLord ledger's Score now shows profit a day for each unit of weight carried
- TradeLord may now spend past Max spend per visit, up to the profit the TradeLord ledger expects from its routes out of that market
- The hint for Max spend per visit now says the TradeLord ledger's expected profit can raise it, in every language
- The TradeLord ledger now sizes each route's Qty to your purse and what you may spend there as well as your cargo
- TradeLord now gives each route out of a market the money and cargo room left after the better routes above it from that market
- The TradeLord ledger now says how many routes your cargo, your purse or what you may spend there held back
- The TradeLord ledger's Qty now also counts herd room, Stop buying at this many held and Share of the hold one good may fill
- The TradeLord ledger's Qty now also counts what you already carry and what TradeLord already bought there this visit
- Pick where to sell on the whole load now also picks the TradeLord ledger's Sell At
- Fixed the TradeLord ledger offering routes out of the market Auto sell and Auto buy leave alone the first time you come back
- The TradeLord ledger now says how many routes it set aside from the market Auto sell and Auto buy leave alone the first time you come back
- Fixed the TradeLord ledger keeping the routes it showed inside a market after you leave it
- The map marker now starts from the Sell At your goods were bought for and moves only if your whole cargo earns more a day elsewhere
- Fixed Hold cargo for the best market and the TradeLord ledger's cargo room disagreeing on what is kept for the marked market
- In a tooltip, Best market to sell this! and if sold there instead now go by the market TradeLord would sell at
- TradeLord now picks where to sell goods bought from a caravan on the road the way the TradeLord ledger does
- The best other buyer TradeLord.log names after a sale is now the one the TradeLord ledger would pick
- Travel times now count forests, rivers, fords, bridges and deserts on the way, for your party, caravans and villagers
- Fixed travel times worked out just after you leave a town being off by up to 4%
- When your party has less than a day of its own food, TradeLord now buys food past its usual bar if it would sell on at a profit
- With Enable extended debug logging on, TradeLord.log now writes each buying plan and what TradeLord did about every good in it
- With Enable extended debug logging on, TradeLord.log now says what buying by profit for each denar would have made when money ran out first
- With Enable extended debug logging on, the promise check in TradeLord.log now names the market each good was bought for
- With Enable extended debug logging on, TradeLord.log now says when the TradeLord ledger changes where a good sells best
- With Enable extended debug logging on, TradeLord.log now says what the TradeLord ledger found when it scanned again as you left a market
- With Enable extended debug logging on, the route scan line in TradeLord.log now says how many routes were held back or set aside
- With Enable extended debug logging on, TradeLord.log now says when the map marker marks a market your goods were not bought for
- With Enable extended debug logging on, the ride check in TradeLord.log now says how long you rode through forests, water and deserts
- With Enable extended debug logging on, TradeLord.log now gives the forest, water and desert steps it reads from your party
- With Enable extended debug logging on, TradeLord.log now says once a day whether buying ever went against the TradeLord ledger's Sell At
- With Enable extended debug logging on, TradeLord.log now says when a hungry party buys food past its usual bar, and where it would sell on

## 2.0.8

- Fixed settings kept from an older TradeLord holding the Town travel ceiling at the old 2.4 days, so fewer towns stayed in reach
- TradeLord.log now says when a Town travel ceiling of 2.4 days kept from an older TradeLord is moved to 3.0
- Fixed the TradeLord ledger offering more of a good than fits in your cargo when Hold cargo for the best market keeps your goods at Buy From
- Fixed travel times jumping up while rain falls where your party stands and running short on wet ground on the road
- With Enable extended debug logging on, TradeLord.log now gives the wet ground step it works out from your riders until it reads one
- Fixed TradeLord buying trade goods from a caravan on the road while your party has less than a day of its own food
- Fixed TradeLord.log saying a day of food was bought before any trade good when none could be bought
- Fixed Count what is on its way to a market expecting villagers to sell a town more than its gold can pay for
- With Enable extended debug logging on, the ride check in TradeLord.log now says how the road of each ride was measured

## 2.0.7

- Fixed the map marker keeping a market marked after the ride there runs past your travel ceilings
- Fixed Hold cargo for the best market holding goods for a market past your travel ceilings
- Fixed the TradeLord ledger offering a village as Sell At when the ride there runs past your Village travel ceiling
- Fixed the TradeLord ledger offering more of a good than fits in your cargo once you sell at Buy From
- The TradeLord ledger now says when its routes are sized to your cargo, and when no route fits at all
- Fixed travel times running long when you set off from the middle of a road
- TradeLord.log now says under each buying pass how much of your purse and of Max spend per visit was free to spend

## 2.0.6

- Fixed Count what is on its way to a market timing caravans and villagers along a straight line instead of the road they take
- With Enable extended debug logging on, the caravan ride check in TradeLord.log now sets aside caravans and villagers that fled or fought
- With Enable extended debug logging on, the caravan ride check in TradeLord.log now weighs the same rides against a straight line too
- With Enable extended debug logging on, TradeLord.log now says each hour how many caravans and villagers are on their road or fleeing
- Fixed the weather cost line in TradeLord.log counting part of the busiest frame twice

## 2.0.5

- Fixed travel times counting a whole ride at the speed your party has while Disorganized
- Fixed Days in the TradeLord ledger counting Disorganized on the ride from Buy From to Sell At when it wears off before you reach Buy From
- Fixed Count what is on its way to a market expecting Disorganized caravans and villagers to stay slow for their whole ride
- With Enable extended debug logging on, TradeLord.log now says how much Disorganized slowed your party each time it wears off
- With Enable extended debug logging on, TradeLord.log now breaks the marked market's travel time down by night, snow, wet ground and Disorganized
- With Enable extended debug logging on, TradeLord.log now says each hour how many caravans and villagers were timed along their road, and in how long

## 2.0.4

- Fixed travel times jumping up and down as snow or rain falls where your party stands
- Fixed travel times leaving out the rain and snow that will fall on the road your party would take
- Fixed Count what is on its way to a market leaving out the rain and snow on the road caravans and villagers take
- With Enable extended debug logging on, TradeLord.log now says how much snow and wet ground slow your party each time the weather over it turns
- With Enable extended debug logging on, TradeLord.log now says once a day how often its weather forecast came true
- With Enable extended debug logging on, the ride check in TradeLord.log now weighs the snow and wet ground on the road against the forecast
- With Enable extended debug logging on, TradeLord.log now notes a War Sails storm standing over the road you set off on
- With Enable extended debug logging on, TradeLord.log now says once a day how much time the weather forecast took

## 2.0.3

- Fixed travel times in the TradeLord ledger, the tooltips and the map marker running a third longer at night
- Fixed travel times leaving out the nights on the way
- Fixed travel times in the TradeLord ledger, the tooltips and the map marker coming out shorter than the ride really takes
- Fixed the TradeLord ledger, the tooltips and the map marker offering markets past your Town travel ceiling and Village travel ceiling
- The Town travel ceiling now starts at 3.0 days, so as many towns stay in reach as before
- Days in the TradeLord ledger now counts the nights on the way from Buy From to Sell At from the time you reach Buy From
- Fixed Count what is on its way to a market expecting caravans and villagers to arrive sooner than they do
- Fixed Count what is on its way to a market expecting caravans and villagers to arrive a third later than they do at night
- With Enable extended debug logging on, TradeLord.log now weighs every ride you set off on against the travel time TradeLord gave for it
- With Enable extended debug logging on, TradeLord.log now says once a day how close Count what is on its way to a market came to when caravans arrived
- With Enable extended debug logging on, TradeLord.log now says at nightfall and daybreak how much the night slows your party and caravans
- With Enable extended debug logging on, TradeLord.log now checks once a day how many hours the game takes to move a party as far as its Speed

## 2.0.2

- Fixed TradeLord.log saying no food was on sale at a village when the only food left was the last unit TradeLord never takes
- Fixed a party down to less than a day of food getting no haul animal for food costing over 1.5 times the cheapest price TradeLord knows
- When your party has less than a day of its own food, TradeLord now buys a day of food before any trade good
- Fixed TradeLord counting food you bought to trade as your party's own when it buys a haul animal to carry food
- The hints for Max spend per visit and Gold before it buys a haul animal now say they look at your party's own food, in every language
- TradeLord.log now says when a day of food is bought before any trade good because your party has less than a day of its own food
- When your party has less than a day of its own food, TradeLord now buys that one day of food even below your Gold reserve
- The hint for Restock and keep food (days of supply) now says only a missing day of food may go below your Gold reserve, in every language
- TradeLord.log now says when a day of food is bought below your Gold reserve

## 2.0.1

- Fixed Left, Qty and Conf in the TradeLord ledger leaving out what the buy town's own workshops make
- Fixed TradeLord trading with a caravan or villagers on the road while they are in a fight
- Fixed Staged Trading laying out a second deal in the same visit as if the first one had never been taken
- Fixed Free passage from bandits holding off only the band you spoke to and not the other bands that would have joined in
- Fixed Nothing sold here or Nothing bought here showing after TradeLord sold animals or bought food in that market
- Fixed Never sell, Always sell, Never buy and Always buy not splitting names typed with a Chinese comma
- Fixed Simulation mode (dry run) selling haul animals that the goods it bought on paper would have needed
- Fixed the hint for Rank routes by confidence naming caravan traffic where Left is what lowers Conf
- Fixed TradeLord.log naming the wrong next best market when the map marker moves
- Fixed Count what is on its way to a market working out what a caravan sells in a town at your prices instead of the caravan's
- Fixed leaving a market you loaded a save in and walking straight back in not counting as the same visit, so TradeLord traded there again
- Fixed the map marker pointing at the market you loaded a save in as soon as you walked out of it
- Fixed TradeLord trading on arrival at the market it last traded at after you load a save, instead of leaving it alone the first time back
- Fixed the map marker pointing at the market TradeLord last traded at after you load a save
- Fixed TradeLord selling animals as you leave the market it made its last trade at, on your first time back, after loading a save made there
- The hint for Livestock policy now says Sell animals that slow you down still sells sheep, cattle and hogs to lift the herd speed penalty
- Fixed Count what is on its way to a market leaving out everything on the road once a market was less than three hours away
- The marker check in TradeLord.log now also weighs the sale against what the map marker said as you walked out of the last market
- Every line in TradeLord.log now starts with the campaign day and the time of day, marked night while parties travel slower
- TradeLord.log now names, for each good sold, the best other buyer within your travel ceilings, its price a unit and how far away it is
- Fixed TradeLord buying no livestock and no haul animals with War Sails installed
- Fixed TradeLord never selling animals to get your party back up to speed with War Sails installed
- Fixed TradeLord leaving the villagers' offer to you whenever it held livestock with War Sails installed
- Fixed Esc closing the whole TradeLord ledger instead of only What this means or Buy Workshops Remotely when one of them was open
- Fixed Count what is on its way to a market expecting villagers to sell the haul animals they keep for themselves
- Fixed Count what is on its way to a market getting wrong how much of each good a caravan sells when it reaches a town
- Fixed Count what is on its way to a market expecting caravans to sell the haul animals they keep for themselves
- Fixed Count what is on its way to a market expecting caravans to buy other goods than the ones the game has them buy
- Fixed Count what is on its way to a market expecting a caravan to spend its whole purse instead of at most 1500 denars on each good it buys

## 1.104.13

- TradeLord.log's cursor notes now only appear with Extensive cursor debug logging on, a new setting under Debug that is off by default

## 1.104.12

- Fixed the campaign map's pointer jumping somewhere else after a right or middle click

## 1.104.11

- Fixed the campaign map's pointer sometimes staying on the forbidden sign after a right click until you moved the mouse
- TradeLord.log now says where the pointer comes back when it lands somewhere else after a right click on the campaign map

## 1.104.10

- Fixed the campaign map's pointer still freezing after a right click, e.g. staying on the forbidden sign in the town menu

## 1.104.9

- Fixed the campaign map's pointer freezing after a right click, keeping the forbidden sign over land or the normal pointer over sea

## 1.104.8

- Fixed most of the gold TradeLord spends in a town going to the town's owner instead of into the town's purse
- Fixed the gold TradeLord spends in a village not going into the village's purse
- Fixed TradeLord sometimes weighing a castle's village that has no town to trade with against another town than the trade screen uses

## 1.104.7

- Fixed TradeLord buying and selling at prices the trade screen never offers in a castle's village that has no town to trade with
- TradeLord.log's price trace now names the town a castle's village really takes its prices from when it has no town to trade with

## 1.104.6

- TradeLord.log now notes when the forbidden sign stays on the screen while the campaign map asks for the normal pointer, and what ended it
- TradeLord.log now says which part of the game last asked for the forbidden sign, and where the mouse was then
- TradeLord.log now says which mouse pointer was really on the screen in the second before a quick right click on the campaign map
- TradeLord.log now says, half a second after a quick right click on the campaign map, whether the forbidden sign is still on the screen
- TradeLord.log's cursor notes now say how the last TradeLord window was opened or closed, such as with Esc or a click outside it
- TradeLord.log's cursor notes now name any other mod that sets the mouse pointer or changes how the game picks it
- TradeLord.log now notes when the game goes half a second without picking a mouse pointer on the campaign map
- TradeLord.log now says once when it cannot read which mouse pointer is on the screen

## 1.104.5

- Fixed the profit in the Sold line showing in the same colour as the rest of the line instead of golden yellow

## 1.104.4

- Fixed the Ledger panel hotkey (map screen) opening or closing the ledger panel while you type a clan or kingdom name

## 1.104.3

- Fixed a route whose Left is blank getting a lower Conf than one whose shelf empties first, when caravans head for its markets
- Fixed the map marker weighing a market as if TradeLord sold your bought goods there before what you never bought
- Fixed the Turkish item tooltip and route list calling a village a town
- Fixed What this means in the TradeLord ledger and the Chinese hint for Auto-mark best sell market on map calling a village a town

## 1.104.2

- The mod is supported on Bannerlord 1.5.5.124170 only

## 1.104.1

- Fixed the map marker weighing a market whose merchant is short of gold on other goods than the ones TradeLord would really sell there
- TradeLord.log's breakdown of the marked market now adds up to its total when the merchant cannot pay for all your cargo
- TradeLord.log now says when a market's merchant has too little gold for one unit of anything that clears Minimum profit margin

## 1.104.0

- The villagers' dialog now offers you That was a nice trade once TradeLord has bought their offer on the road

## 1.103.12

- The mod is supported on Bannerlord 1.5.4.123627 only

## 1.103.11

- Fixed your party eating food bought to trade because Max spend per visit left no room to buy food of its own
- The hint for Max spend per visit now says food may go past it once your party has less than a day of its own food
- TradeLord.log now names the cheapest food on sale when your party is short of a day of its own food and finds none it may buy
- Fixed the map marker pointing at the wrong market for a moment after you took a deal Staged Trading laid out
- TradeLord.log now names the cheapest haul animal on sale and the price bar it missed when TradeLord buys none
- The hint for Most it will pay for a haul animal now says the cheapest price is looked for within your travel ceilings
- Fixed a few small forecasts that came true early in a campaign making TradeLord trust what is on its way far too much
- TradeLord.log now says how much gold the checked forecasts were about when it says how far it trusts what is on its way

## 1.103.10

- TradeLord.log now writes down what the campaign map's cursor was doing when you give the map a quick right click
- TradeLord.log now says which mouse button was held down or let go when the forbidden sign went away
- TradeLord.log now notes when you leave the campaign map while the forbidden sign is still under the mouse
- TradeLord.log now keeps watching the forbidden sign even when the ledger panel could not be set up
- TradeLord.log's forbidden sign notes now say whether the campaign map was still working out the cursor
- TradeLord.log's forbidden sign notes now name everything under the mouse and say whether the mouse was shown
- TradeLord.log's forbidden sign notes now say when the Ledger panel hotkey (map screen) was last let go
- TradeLord.log's forbidden sign notes now only look at the campaign map and change nothing on it
- Fixed one unreadable detail stopping the forbidden sign notes in TradeLord.log for the rest of a campaign
- Fixed TradeLord.log counting the forbidden sign as still on while the mouse was outside the game's window

## 1.103.9

- Fixed the mouse pointer staying on screen as you turn the camera with the right mouse button near the TradeLord or Recent trades button
- TradeLord.log now writes down what the campaign map was doing when the forbidden sign stays on for a few seconds as you move the mouse

## 1.103.8

- Fixed TradeLord leaving the villagers' offer to you when it held gear within Sell loot up to tier, such as a Commoner Tunic
- Fixed TradeLord still selling to caravans with Auto sell off, and still buying from caravans and villagers with Auto buy off
- Fixed Buy Workshops Remotely telling you to raise Most workshops you may own when your Trade skill has not yet earned another workshop
- Fixed the hint for Protect unique and crafted items saying only an always-sell entry can move a haul animal
- The hints for Auto sell and Auto buy now say they cover trading on the road too
- The hint for Economy settling delay now says it holds trading on the road back too
- Fixed English text writing a count of one as many, such as 1 more days, 1 items and 1 profitable routes
- Fixed Russian text getting the word form wrong after a count of goods, workshops, price checks, walk-ins or recent trades, such as 1 or 2
- Fixed Russian text writing denars in the wrong form after amounts such as 21 or 104
- Fixed a Russian tooltip line about Minimum stock for buy suggestions referring to the setting with the wrong gender
- Fixed the Chinese names of Share of the hold one good may fill and Share of the hold TradeLord may fill using two words for the hold
- Fixed the Turkish text calling the campaign, the smithy, the cargo, the hold and the margin by two different names each

## 1.103.7

- Fixed Mark a market rising or falling still marking markets in the tooltip while Live world prices is on
- Fixed the Turkish hint for the Reset button misnaming the Always sell and Always buy lists
- Fixed the Turkish and Chinese text calling workshops by two different names
- The hint for Village travel ceiling now says it never takes a village past the Town travel ceiling, which villages follow at 0
- The hint for Pick where to sell on the whole load now says it is on by default
- Fixed the Russian hints naming Live world prices without marking it as a setting
- Fixed the hints about minimum stock and Bulk price simulation calling Live world prices by another name

## 1.103.6

- Fixed a party down to less than a day of food getting no haul animal for its food with your purse under Gold before it buys a haul animal
- The hint for Gold before it buys a haul animal now says a party down to less than a day of food may go below it
- The hint for Max spend per visit now says a haul animal to carry food for a party down to less than a day of it may go past it
- Fixed the Turkish hint for Livestock policy and the Turkish Nothing bought here message calling your party by another name
- Fixed the Russian and Chinese names of Share of the hold one good may fill writing 0 = off differently from the other settings
- Fixed the Russian name of Gold before it buys a haul animal writing 0 = off differently from the other settings
- Fixed the Chinese hints for Trust a market by what it has paid and Learn the resale safety factor missing a space before TradeLord
- Fixed the Turkish warning about your gold reserve when buying a workshop misspelling gold reserve

## 1.103.5

- Fixed the map marker and Hold cargo for the best market going on prices you have not seen while Live world prices is off

## 1.103.4

- Fixed the hint for Auto-mark best sell market on map saying it marks the market paying most, not the one that earns the most a day
- Fixed What this means in the TradeLord ledger saying Carv. counts only the caravans in a route's two towns, not those heading there
- Fixed the Turkish hint for Stop buying at this many held calling your party a caravan
- Fixed the Turkish hint for Max spend per visit calling your party by another name
- Fixed the Turkish and Chinese hints for Always sell calling Protect unique and crafted items by another name
- Fixed the Turkish hint for Count what is on its way to a market using a different word for town than every other Turkish line
- Fixed the Chinese hint for Restock and keep food (days of supply) calling Gold reserve by another name
- Fixed the Russian and Chinese hints naming Restock and keep food (days of supply) without marking it as a setting
- Fixed the Russian hints for Protect unique and crafted items and the Reset button not marking the item lists they name
- Fixed a Russian line in What this means in the TradeLord ledger not marking Bulk price simulation as a setting
- Fixed a curly apostrophe in the Turkish warning about your gold reserve when buying a workshop

## 1.103.3

- The profit in the Sold line is now golden yellow, with a denar coin in place of the word denars
- The hint for Detailed trade summary now shows the profit the way the Sold line writes it
- Fixed large gaps between the trades in the Recent trades window
- Fixed the mouse wheel zooming the map instead of scrolling the Recent trades window
- Fixed a party down to less than a day of food getting no food, or no haul animal to carry it, once trade goods had used Max spend per visit
- The hint for Max spend per visit now says food for a party down to less than a day of it may go past it

## 1.103.2

- Fixed Staged Trading restocking too little food after it sold your own food, when Price a sale must beat was not Each unit's own price
- Fixed the map marker leaving a market when its travel time briefly crossed your travel ceiling and no other market would take your cargo
- Fixed TradeLord.log saying gear from a villagers' offer would be sold as loot even when your settings keep it

## 1.103.1

- Fixed clothes from a villagers' offer TradeLord took, such as a Commoner Tunic, being kept until a market paid more than the villagers asked

## 1.103.0

- The profit in the Sold line is now in orange, so you can find it at a glance
- The Sold and Bought lines now name every good traded, largest first, instead of the first six and a count of the rest
- The hint for Detailed trade summary now says the goods are named largest first
- Fixed clothes from a villagers' offer you took, such as a Commoner Tunic, being kept until a market paid more than the villagers asked
- TradeLord.log now says why the map marker moved, such as the marked market coming under siege
- Fixed Restock and keep food (days of supply) buying no food when every food cost more than 1.5 times the cheapest price TradeLord knew
- The hint for Restock and keep food (days of supply) now says it pays up to twice a food's value
- Your party now eats its own food before food bought to trade
- Fixed food laid out on the trade screen by Staged Trading being counted as your party's food
- Food from a villagers' offer you take now counts as food bought to trade
- Fixed the map marker leaving a market for an hour when its travel time briefly crossed your travel ceiling
- TradeLord works out the best routes faster, most of all with the travel ceilings off
- TradeLord.log now names the five parts of Conf for each price it checks

## 1.102.2

- Fixed the map marker jumping back and forth between two markets as you travel
- Fixed the price expected at a market jumping up and down when what is on its way lands there about when you would arrive
- Fixed TradeLord trusting what is on its way to a market in full before it had checked a single forecast
- Fixed food bought to trade, such as cheese, being held back as your party's food instead of being sold
- Fixed Restock and keep food (days of supply) leaving your party short of food at every market that was not the cheapest it knew
- The hint for Restock and keep food (days of supply) now says it pays up to 1.5 times the cheapest price it knows
- The hint for Restock and keep food (days of supply) now says food bought to trade is counted last
- Fixed TradeLord.log calling a village's purse a town purse
- Fixed the hint for Detailed trade summary showing an old form of the Sold line

## 1.102.1

- Fixed TradeLord.log's promise check letting a price above the promise hide one below it in the here: line

## 1.102.0

- The TradeLord ledger now weighs every market a good could be bought at, so a nearby market charging a little more can win a place

## 1.101.3

- Fixed Sell animals that slow you down selling back animals you had just bought by hand in the same visit
- Fixed your party going hungry when the food on sale cost more than the cheapest price TradeLord knows
- The hint for Restock and keep food (days of supply) now says a party short of a day's food pays up to twice the cheapest price
- Fixed TradeLord.log's promise check letting a price above the promise hide one below it in each Conf band

## 1.101.2

- Fixed the Sold line showing before the Bought line on screen

## 1.101.1

- TradeLord.log now numbers where each unit came from: 1 market, 2 caravan, 3 villager party, 4 loot, 5 others
- Goods you take on a loot screen after a battle, a surrender or forced supplies are now marked as loot in TradeLord.log
- Goods you carry off in a raid are now marked as loot in TradeLord.log
- Goods that came without a purchase any other way, such as quest rewards or gifts, are now marked as others in TradeLord.log

## 1.101.0

- Trade messages no longer start with TradeLord, and say the profit in denars
- Animals sold to get your party back up to speed are now part of the Sold line instead of a line of their own
- Food restocked and haul animals bought are now part of the Bought line instead of lines of their own
- The Sold line now shows the Trade XP the sale added, and your Trade skill when it goes up a level
- The separate message saying TradeLord credited your Trade skill is gone
- What this means in the TradeLord ledger now says how close prices came to the promised Sell price, above or below
- The count of prices What this means has checked starts over once, as the old count let a price above its promise count as kept
- TradeLord.log now says where each unit came from: a market, a caravan, villagers, or no purchase at all
- TradeLord.log now says for each unit sold whether the game gives Trade XP for it
- Goods that came without a purchase, loot and rewards among them, now get unit numbers and are named in TradeLord.log when sold
- When some of a good is eaten, lost or given away, its oldest units now go first, bought or not

## 1.100.0

- TradeLord now sells what you never bought, loot included, then what you bought, and buys once both are sold
- Fixed TradeLord reporting what it bought on one visit, haul animals included, in several lines instead of one
- Fixed TradeLord reporting what it sold on one visit in two lines, one for what you never bought and one for what you bought
- Fixed restocked food, and animals sold to get your party back up to speed, each taking up to two lines on one visit
- The hint for Trade entry in town menu now says it sells what you never bought, loot included, then what you bought, then buys
- Fixed long lines under What this means in the TradeLord ledger running on into a second line, in every language

## 1.99.2

- Fixed units bought on the trade screen being written down at the deal's price per unit instead of what each one really cost
- Fixed units sold on the trade screen being booked against the deal's average instead of what each one fetched
- Fixed Average you paid still counting what the units you had already sold cost
- Fixed the newer of two units bought at one price going first when TradeLord took the cheapest units
- When some of a good is eaten, lost or given away, the units you bought first now go first
- TradeLord.log now names every unit you sell on the trade screen by its number, with what it cost and what it fetched

## 1.99.1

- Fixed fresh units of a food good skipping Hold cargo for the best market once other units of it had waited past Sell at cost after
- Fixed a good you sell by hand with Each unit's own price counting as your cheapest units while a dearer unit stayed in your cargo
- Fixed units Staged Trading laid out on the trade screen being booked as cheaper units you never sold, with Each unit's own price
- Fixed Average you paid booking a sale against the least dear unit the price covers instead of the dearest one
- Fixed units you bought together by hand not adding up to what you paid for them
- Fixed the Turkish name of Sell at cost after leaving out that it waits a number of days
- Fixed the Russian and Chinese hint for Sell at cost after not marking the setting names it mentions
- Fixed a stray space in the Chinese message saying how much Trade XP your skill gained
- Fixed the learning limit warning telling you to raise your focus in Trade and your attribute together when both are as high as they go

## 1.99.0

- What a good counts as having cost you is now called Price a sale must beat
- Three choices of Price a sale must beat are now called Each unit's own price, Average you paid and Cheapest market price
- Every unit you buy now keeps a row of its own with the day you bought it, even when you buy many at one price
- With Each unit's own price, of two units bought at one price the older one now sells first
- With Each unit's own price, Sell at cost after is a new setting, 30 days by default, for units you bought that have waited too long to sell
- With Each unit's own price, a unit that waited past Sell at cost after may sell for what it cost you, with no margin and no Hold cargo for the best market
- With Each unit's own price, Hold cargo for the best market now counts unit by unit which of your units the marked market would take at a profit
- With Each unit's own price, Hold cargo for the best market never holds a unit that waited past Sell at cost after
- Goods you already carry count their age from the day you first load your save with this version
- TradeLord.log now says how many days each unit TradeLord sells had waited

## 1.98.0

- Every unit you buy now gets a number no other unit is ever given, and keeps the price you paid for it
- Goods you already carry get their unit numbers the first time you load your save
- What a good counts as having cost you has a new choice, What each unit cost you, and TradeLord now ships with it
- With What each unit cost you, the dearest unit the price beats by your margin sells first, and a unit it cannot beat stays in your cargo
- With What each unit cost you, the market marked on your map is chosen by what each unit would sell for over its own price
- With What each unit cost you, a good you sell by hand counts as the dearest units its price covers
- Fixed the profit on a good bought at more than eight different prices being worked out from prices averaged together
- TradeLord.log now names every unit TradeLord sells by its number, with what it cost, what it fetched and the least it had to fetch
- TradeLord now warns you with every Trade XP it credits while Trade is within one point of its learning limit or past it
- The learning limit warning says how many focus points in Trade or attribute points would raise the limit

## 1.97.9

- The message that TradeLord credited your Trade skill now also says how much Trade XP your skill gained

## 1.97.8

- Fixed the Nothing bought here message showing after TradeLord had bought goods to trade in that market
- Fixed unpinning a town in the TradeLord ledger, or trading there, taking off a map marker a quest or the encyclopedia put on it
- Fixed the caravan dialog offering you That was a nice trade when TradeLord had traded nothing with the caravan
- Fixed the hint for Days to keep a price you recorded saying 0 keeps every price, when only the 2500 newest are kept
- Fixed the hint for Color prices by world market saying livestock, when it colors horses, mules and camels too
- Fixed the purse warning in Simulation mode (dry run) naming your real gold instead of what the dry run left you

## 1.97.7

- Fixed TradeLord.ini.new being left beside TradeLord.ini when the game stopped while saving your settings
- The hint for Learn the resale safety factor now names the TradeLord ledger instead of this panel
- The hint for Trust a market by what it has paid now names the TradeLord ledger instead of this panel

## 1.97.6

- Fixed Buy Workshops Remotely saying a workshop pays for itself sooner than it really does
- Buying a workshop from Buy Workshops Remotely now says it pays less in its first days with you
- With Trade XP multiplier at 100%, the message that TradeLord credited your Trade skill now says the game counted that profit

## 1.97.5

- Trade XP for what TradeLord sells is now exactly what the game gives for the same sale made on its trade screen
- Fixed the Trade XP from a trade being left out of a save the game made the moment TradeLord traded
- TradeLord.log now says how much profit the game's own trade record gives for what TradeLord sold
- The hint for What a good counts as having cost you now says Trade XP is what the game gives for that sale

## 1.97.4

- Learn the resale safety factor now only ever lowers Resale safety factor from what you set
- What this means now shows the share of a price elsewhere TradeLord counts on only once your walk-ins have lowered it
- The hint for Resale safety factor now says Learn the resale safety factor only ever lowers it
- The hint for Learn the resale safety factor now says it never raises Resale safety factor above what you set

## 1.97.2

- The profit TradeLord reports is now what each unit you bought fetched over what that unit really cost you
- Fixed TradeLord giving profit and Trade XP for selling loot, animals or anything else you never bought
- Fixed goods bought from villagers earning Trade XP the game itself never gives for them, whether TradeLord or you sold them
- Profit and Trade XP no longer follow What a good counts as having cost you, and profit reads what each unit you sold really cost instead
- Fixed a deal you took on the trade screen that lost money being reported as 0 profit
- The hint for What a good counts as having cost you now says profit is what each unit fetched over what it cost you
- The hint for What a good counts as having cost you now says only trade goods and livestock you never bought must beat the cheapest market
- TradeLord.log now says the profit on a deal you took on the trade screen is what the units you had bought fetched over their cost

## 1.97.1

- How much of a price elsewhere TradeLord counts on is now learned from how much of the ledger's promised Sell price held when you walked in
- Added Learn the resale safety factor under Buying, on out of the box; turn it off to use Resale safety factor exactly as you set it
- Learn the resale safety factor starts off if you had set a Resale safety factor of your own before it arrived
- What this means now says what share of a price elsewhere TradeLord counts on once your walk-ins have moved it
- The hint for Resale safety factor now says it only moves with Learn the resale safety factor on, as your walk-ins show
- Fixed What this means saying the Sell price held at more than 100% of what this panel promised
- The count of prices What this means has checked starts over once, as the old count let a price above its promise hide one below it
- Each market's record of what it paid against the ledger's promise starts over once, so no old price above a promise hides one below it
- Fixed a forecast of what is on its way to a market earning more trust when more moved than it said
- How far TradeLord trusts what is on its way to a market starts over once, as the old record counted a bigger move than forecast as more
- Fixed TradeLord trading with caravans and villagers at war with you when Exclude hostile markets is off
- TradeLord.log now says why no haul animal was bought after your cargo filled
- TradeLord.log now says why no food was bought when your party is short of food
- Fixed TradeLord.ini left half written if the game stopped while saving it, putting your settings back to what TradeLord ships with
- Fixed a damaged purchase record in a save stopping TradeLord from selling that good or pricing it for the map marker
- The route scan no longer spends time working out forecast figures the forecast check has no room to keep

## 1.97.0

- Buy Workshops Remotely now lists first the workshop that pays for itself soonest, not the one that has earned the most lately
- Buy Workshops Remotely now shows what each workshop pays its owner a day
- Buying a workshop from Buy Workshops Remotely now says about how many days it takes to pay for itself
- When your cargo room or your gold runs short, TradeLord now buys first the good that makes the most for each unit of room or each denar
- Fixed a market paying well over the ledger's promise for one good hiding that it paid under the promise for another
- Fixed the forecast of what is on its way to a market being judged at the end of the ride it expected, not on the day you walked in
- Fixed small forecasts of what is on its way to a market counting as much as large ones when TradeLord judges how far to trust them
- Enable extended debug logging now writes the map marker's table of every market it priced only when the marker moves
- Enable extended debug logging now writes what share of a price elsewhere TradeLord counts on when buying, whenever it changes
- Fixed the Chinese warning about your gold reserve when buying a workshop writing troop wages with the wrong character
- Fixed the Russian warning about your gold reserve when buying a workshop spelling denars differently from every other message

## 1.96.0

- Added Earn workshops with Trade skill under General, off out of the box, which makes you earn workshops up to Most workshops you may own
- Earn workshops with Trade skill lets you own the game's own limit plus one workshop for every 25 points of your Trade skill
- With Earn workshops with Trade skill on, the renown tooltip on the clan screen shows the workshop your next clan tier adds

## 1.95.7

- Fixed Buy Workshops Remotely offering workshops in towns at war with you when Exclude hostile markets is off
- Fixed Buy Workshops Remotely offering each town's hidden Artisans workshop, which the game never sells
- Most workshops you may own now falls back to the game's own limit if a game update stops TradeLord making room for more workshops
- TradeLord.log now names any other mod that changes how many workshops you may own

## 1.95.6

- Fixed the renown tooltip on the clan screen offering more workshops at the next tier when Most workshops you may own sets the limit

## 1.95.5

- Fixed unpinning a town in the TradeLord ledger taking the map marker off it when Auto-mark best sell market on map pointed there
- Fixed What this means in the TradeLord ledger saying Left counts from when you arrive, when it counts from now
- The clan screen's Workshops count on the Other tab now uses Most workshops you may own instead of your clan tier's limit
- The hint for Restock and keep food (days of supply) now says it never pays more for food than the cheapest price TradeLord knows

## 1.95.4

- Fixed a saved game crashing soon after loading because of a workshop bought after raising Most workshops you may own

## 1.95.3

- Fixed the game crashing after raising Most workshops you may own and buying a workshop past its old value without reloading
- Fixed TradeLord.ini losing settings from a newer TradeLord after you start an older one with MCM

## 1.95.2

- Fixed changes you make in TradeLord.ini being overwritten by the MCM settings screen when you start the game
- Fixed Most workshops you may own not lifting the limit when you buy a workshop from its owner in town
- Fixed Buy to fill the ships buying livestock as if it took no room in the ships' hold
- Buy to fill the ships now counts every good at the weight the ships' hold gives it, Boatswain perks included
- Fixed the note that Staged Trading is holding its trade back showing on arrival with Silence trade messages on
- Fixed the TradeLord ledger sending you to Knowledge for Town travel ceiling and Village travel ceiling, which are under Trade Pool
- Fixed the hint for Most it will pay for a haul animal saying it goes by the cheapest price you ever saw, not the cheapest TradeLord knows
- The hint for Most it will pay for a haul animal now gives its default as 125%, the way the slider shows it

## 1.95.1

- The longest hints on the settings screen are shorter

## 1.95.0

- Selling animals to get your party back up to speed now waits until the buying and the sale of what you never bought are done
- Fixed Hold cargo for the best market not counting the gold this market pays for goods you bought that the marked market does not want

## 1.94.3

- Fixed the Russian hint for Hold cargo for the best market not naming Auto-mark best sell market on map as a setting
- Fixed the Russian and Chinese hints for Hold cargo for the best market using a different word for loot than Sell loot up to tier

## 1.94.2

- Fixed Hold cargo for the best market leaving out the goods this market cannot take when it shares out the gold of the marked market
- Fixed Hold cargo for the best market leaving out the goods you bought in the same visit when it shares out the gold of the marked market
- Fixed Hold cargo for the best market counting two qualities of one good as if the marked market would buy each on its own
- Fixed Hold cargo for the best market keeping too little of a good whose price here falls fast when the marked market is short of gold
- The hint for Hold cargo for the best market now says it holds only as many as the marked market would buy
- The lines TradeLord.log writes for goods Hold cargo for the best market kept are now marked as simulated in a dry run

## 1.94.1

- Fixed Hold cargo for the best market keeping back more goods than the market marked on your map has the gold to buy
- Fixed Hold cargo for the best market selling a whole stack on the way when the marked market pays far more for the first few
- Fixed Hold cargo for the best market keeping a whole stack when the marked market pays little for the last few
- Fixed Hold cargo for the best market keeping goods for a marked market after you turned off Trade with towns or Trade with villages
- TradeLord.log now says which goods Hold cargo for the best market kept, how many, and for which market
- The reason shown when TradeLord holds cargo back is now shorter
- The hint for Hold cargo for the best market no longer reads as if it only holds goods you bought on the way
- Fixed a stray comma in the Turkish hint for Hold cargo for the best market

## 1.94.0

- Hold cargo for the best market is one slider now, on at 75% out of the box, and 0% holds nothing
- Hold cargo for the best market now holds a good for the market marked on your map, not the priciest market in reach
- Hold cargo for the best market holds only goods you bought, so looted gear still goes to the first market that can pay for it
- Hold cargo for the best market keeps back only as many of a good as the market marked on your map would buy
- Hold cargo for the best market holds nothing in the marked market itself, or while Auto-mark best sell market on map is off
- Hold cargo for the best market holds nothing in a market you load a save in, until you ride out
- The map marker weighs every market on what it pays, whatever Hold cargo for the best market is set to
- The reason shown when TradeLord holds cargo back now names Hold cargo for the best market
- When a good misses both Minimum profit margin and Hold cargo for the best market, the reason shown now says prices here miss your margin
- The hint for Hold cargo for the best market now says what the slider holds back and when it holds nothing

## 1.93.16

- Fixed TradeLord.log timing picking a buyer and the route scan no finer than the system clock ticks
- Fixed TradeLord.log's promise check saying a market's record lowers route scores when it lowers nothing

## 1.93.15

- Fixed Hold cargo for the best market ignoring Count what is on its way to a market when it weighs the best market
- Fixed the map marker holding on to a worse market once the market TradeLord made its last trade at was no longer left out
- TradeLord.log now says when the map marker moves because the market TradeLord last traded at is back and earns more a day
- The hint for Count what is on its way to a market now says what uses it, and which prices need Bulk price simulation
- The hint for Auto-mark best sell market on map now says it skips the market TradeLord last traded at until you return
- The hint for Hold cargo for the best market now says it counts what is on its way to that market

## 1.93.14

- Fixed the map marker pointing back at the market TradeLord made its last trade at when Auto sell is off or Staged Trading is on
- A deal you take from Staged Trading now counts as TradeLord's last trade at that market
- The map marker now weighs your cargo again as soon as the deal TradeLord laid out is closed
- Returning to where TradeLord made its last trade now counts as the first time back under Staged Trading or with Auto sell and Auto buy off
- Fixed TradeLord.log leaving out the map marker's weighing when only the units or whether it holds the mark changed
- TradeLord.log now names each other market whose gold or units changed when the map marker weighs your cargo again and stays put
- TradeLord.log now says when the map marker newly prices a market, stops pricing one or finds a new next best market
- TradeLord.log now shows today's price next to what the map marker expects a market to pay once what is on its way lands
- TradeLord.log now says when coming back to the market TradeLord made its last trade at lets the map marker mark it again
- Fixed TradeLord.log saying trading on arrival leaves a market alone when nothing trades as you arrive
- Fixed TradeLord.log calling the daily herd check "on the road" while you were in a town, a village or a castle

## 1.93.13

- Fixed the map marker staying on a market that pays less after you used Trade here now (TradeLord) in the town you are in

## 1.93.12

- Fixed the map marker passing over the market TradeLord traded at before this town, once TradeLord has traded in this town
- Fixed TradeLord.log saying the market a good is bought for counted what is on its way there when that changed nothing
- Fixed TradeLord.log timing the map marker's weighing no finer than the system clock ticks

## 1.93.11

- Fixed TradeLord ignoring Count what is on its way to a market when it picks the market it buys a good to sell at
- Fixed the map marker ignoring Count what is on its way to a market when it picks where to sell your cargo
- Fixed the map marker pointing at the market TradeLord made its last trade at, which Auto sell leaves alone the first time you come back
- A trade with caravans or villagers on the road now frees the market TradeLord made its last trade at, so arriving there trades as usual
- Fixed TradeLord.log giving the wrong sign for the gold of a deal Staged Trading laid out on the trade screen
- Fixed TradeLord.log saying TradeLord had traded at a market you had only walked into
- Fixed TradeLord.log writing "1 men" in the herd check
- TradeLord.log now writes the map marker's weighing again only when what your cargo would fetch there changes
- TradeLord.log no longer writes a price trace, or a herd check as you come and go, at a castle or the training field
- TradeLord.log now names the band that gives you free passage, not only its number
- TradeLord.log now writes down the Trade profit the game credits and your Trade skill rising when you take a deal Staged Trading laid out
- TradeLord.log now says how long the map marker took each time it writes down what it weighed
- TradeLord.log now names the market the map marker leaves out because TradeLord made its last trade there
- TradeLord.log now says when the market TradeLord buys a good for is priced with what is on its way there

## 1.93.10

- Fixed Esc opening the game's own menu as well as closing the TradeLord ledger or Recent trades
- Auto sell and Auto buy now leave the market TradeLord made its last trade at alone the first time you come back to it
- Coming back to the market TradeLord made its last trade at now shows a note pointing you to Trade here now (TradeLord)
- TradeLord.log now says when trading on arrival left a market alone because TradeLord made its last trade there
- TradeLord.log now says when selling animals on the way out of a market waits because TradeLord made its last trade there
- TradeLord.log now notes each market TradeLord traded at as you leave it

## 1.93.9

- Fixed Count what is on its way to a market counting only the next run of one line of each workshop, however long your ride
- Count what is on its way to a market now follows every workshop line daily, for twice your Town travel ceiling and a day, ten days at most
- Count what is on its way to a market now counts a workshop run only while the town holds its inputs and the run pays
- Count what is on its way to a market now counts your own workshops drawing on their warehouse and landing only what you send to the market
- Count what is on its way to a market starts learning afresh how far to trust itself, now that it follows every workshop run

## 1.93.8

- Buy haul animals no longer buys an animal that would leave your purse at or below Gold before it buys a haul animal
- The hint under Gold before it buys a haul animal now says your purse has to stay above it once the animal is paid for
- Fixed Simulation mode (dry run) keeping the cargo room of the haul animals and spare mounts it would sell
- TradeLord.log now says when the next haul animal would have taken your purse down to Gold before it buys a haul animal

## 1.93.7

- Fixed Buy haul animals buying more animals after they had taken your purse down to Gold before it buys a haul animal
- Fixed Simulation mode (dry run) leaving out the goods and food the haul animals it would buy could carry
- TradeLord.log now says when Gold before it buys a haul animal stopped Buy haul animals partway through

## 1.93.6

- Fixed TradeLord saying it credited profit to your Trade skill once the skill had stopped learning, instead of naming its learning limit
- Fixed Trust a market by what it has paid scoring a price you walked in on well before the time the ledger panel promised it for
- Trust a market by what it has paid starts learning afresh, counting only walk-ins that came near the time the ledger panel promised
- What this means starts afresh on how much of the promised Sell price has held, counting only walk-ins near the time promised
- Trust a market by what it has paid now holds a market to the first Sell price the ledger panel promised for a good, not a later one
- TradeLord.log's promise check now keeps a promise for a later walk-in when you walked in too soon to say anything
- Fixed TradeLord.log's marker check scoring a market you reached too soon to say anything, such as after the map's teleport cheat
- Fixed the map marker flicking to another market and back when a slow stretch of road briefly put the marked one past your travel ceiling
- The hint under Town travel ceiling now says a town already marked on the map may pass it by a fifth
- TradeLord.log now says when the map marker keeps a market a little past your travel ceiling

## 1.93.5

- Fixed Buy haul animals buying animals before your goods, even when your cargo had room to spare
- Buy haul animals now buys only as many animals as the gold left after them can fill with goods
- Buy haul animals now also buys for the food Restock and keep food (days of supply) asks for when your cargo is too full for it
- Buy haul animals no longer buys while your cargo is fuller than Share of the hold TradeLord may fill allows, and TradeLord.log says so
- The hint under Buy haul animals now says it buys only to carry goods or food a full cargo left behind
- Fixed the Chinese hint under Buy haul animals giving the Mule the wrong name
- TradeLord.log now names the weight of goods or food your full cargo left behind whenever it buys haul animals
- Fixed Count what is on its way to a market never moving a village's price in the ledger panel and item tooltips
- Fixed Count what is on its way to a market ignoring what a town uses up each day and what its workshops take
- The ledger panel's Qty, Left and Conf now count what a town and its workshops use up
- Count what is on its way to a market starts learning afresh how far to trust itself, now that it counts what leaves a market
- The hint under Count what is on its way to a market now names what the town and its workshops use up, and says a village follows its town
- The ledger panel's legend now says its prices and stock count what the town and its workshops use up
- TradeLord.log now judges the forecast with what the town uses up counted to the day you walked in
- TradeLord.log now gives the forecast's unit figure as what lands less what leaves, rather than what lands alone
- Fixed Pick where to sell on the whole load weighing units you would never buy
- Fixed Pick where to sell on the whole load choosing a market without the gold to pay for the load
- Fixed Pick where to sell on the whole load weighing more livestock than your herd has room for
- Pick where to sell on the whole load now picks the market again when the gold left buys fewer units than it weighed
- TradeLord.log now says the whole-load pick counts only the units that clear your margin and the market's purse
- Fixed every market dropping out of reach for an hour after the map's teleport cheat, which took the map marker off and stopped buying
- Fixed every market counting as out of reach while you stood in a village after the map's teleport cheat
- Fixed TradeLord.log blaming your travel ceilings or empty purses when the map marker had found no road at all
- Fixed TradeLord.log putting denars in the wrong place in the forecast check, as in 950 left instead denars
- Fixed TradeLord.log's forecast check reading backwards when it had said goods would leave a market
- Fixed the villagers' offer message blaming your margin when there was nowhere in reach to resell the goods

## 1.93.4

- Fixed Count what is on its way to a market counting what villagers carry back home as goods landing in their village

## 1.93.3

- Fixed looted gear never being sold with What a good counts as having cost you set to Cheapest market you know
- Fixed the map marker leaving looted gear out with What a good counts as having cost you set to Cheapest market you know
- Fixed TradeLord profit counting a loss on looted gear or a horse you never bought with What a good counts as having cost you set to Cheapest market you know

## 1.93.2

- Fixed TradeLord writing down the wrong price for goods you bought by hand when you traded others of the same kind at the same time
- Fixed the deal Staged Trading lays out counting less profit than you really made once you press Done
- TradeLord.log now gives the gold from the deal Staged Trading lays out as the trade screen's own figure, not an estimate

## 1.93.1

- Fixed Mark a market rising or falling comparing a market you look at less than a day apart against a price from long ago, or not at all

## 1.93.0

- Added Adaptive spend limit under Max spend per visit, on out of the box, which lets TradeLord spend more per visit as your purse grows
- Adaptive spend limit keeps Max spend per visit until your purse is five times it, then adds that much again for every doubling
- With 1000 as Max spend per visit, Adaptive spend limit lets TradeLord spend 2000 at a 10000 purse and 3000 at 20000
- Fixed TradeLord's forecast going unchecked when you reach a market before the figure it gave for that market is due
- TradeLord.log now gives the price a purchase is meant to fetch as the buyer's average over the units bought, not the first unit's price
- The hint under Max spend per visit now names Adaptive spend limit

## 1.92.0

- TradeLord now takes the villagers' whole offer whenever it clears your margin, whatever Max spend per visit says
- Grain in the villagers' offer no longer stops TradeLord taking it while Never buy grain is on
- Buy cap per item, Stop buying at this many held and Share of the hold one good may fill no longer hold back the villagers' offer
- A message now says why TradeLord left the villagers' offer to you
- A message now says when your profit could add no Trade XP because your Trade skill is past its learning limit, and what would lift it
- The hint under Trade with caravans and villagers now says the villagers' offer is taken whatever your caps and Never buy grain say

## 1.91.9

- Fixed Sell animals that slow you down keeping every haul animal while your ships were full with Buy to fill the ships on

## 1.91.8

- Fixed Sell animals that slow you down selling more animals than it needed when some of them were lame
- Fixed Buy haul animals paying for a lame animal that adds no cargo room until you load the game again
- Fixed Simulation mode (dry run) selling too few animals to get you back up to speed after it sold a lame horse on your always-sell list
- TradeLord.log now names the lame animals Sell animals that slow you down leaves alone when it has nothing else it may sell
- Fixed TradeLord profit dropping when you sold goods you never paid for cheaply in a deal Staged Trading laid out
- Fixed TradeLord.log writing the map marker's days with a comma in some languages

## 1.91.7

- Fixed TradeLord selling goods your other quests were waiting on when a game update left it unable to read one kind of quest
- Fixed TradeLord refusing to sell any animal when a game update left it unable to read a quest that never asks for animals

## 1.91.6

- Fixed Sell animals that slow you down selling haul animals your cargo still needed
- Fixed goods asked for in Needs Tools, Needs Crafting Materials and Gang Leader Needs Weapons quests being sold before you handed them over
- Fixed TradeLord trading with your own caravans, and with caravans on a raft or carrying no goods, which the game never lets you do
- Fixed Food policy, Smithing material policy and Livestock policy set to Buy only never buying those goods to trade
- Fixed goods on the Always buy list not being bought when their policy was set to Leave alone or Buy only
- Fixed Restock and keep food (days of supply) buying no food when the Food policy was set to Leave alone or Sell only
- Fixed Free passage from bandits making every party on the map leave you alone for hours, not just the bandits who let you go
- Fixed goods TradeLord bought for you earning no Trade XP when you later sold them by hand
- Fixed Trade XP along the top of the ledger counting the profit rather than the XP your Trade skill actually gained
- Fixed companions riding with you gaining twice the Trade XP their share of the profit should give them
- Fixed TradeLord throwing away the settings in TradeLord.ini that a later version of TradeLord had saved there

## 1.91.5

- Fixed goods of different qualities, like a lame horse and a sound one, sharing one record of what you paid for them

## 1.91.4

- Fixed meeting the same caravan or villagers again straight away counting as a new meeting when the hour turned in between
- Fixed leaving a town or village and walking straight back in counting as a new visit when the hour had turned since you arrived

## 1.91.3

- Fixed Best sell prices and Best buy prices in a lame horse's tooltip showing a sound horse's prices

## 1.91.2

- Fixed meeting the same caravan or villagers again days later still counting what you spent the first time against Max spend per visit
- Fixed TradeLord passing over goods it had traded with a caravan days earlier when meeting that caravan again
- TradeLord no longer trades in a town or village when the game cannot say whether you may trade there

## 1.91.1

- Fixed Hold cargo for the best market weighing rusty or fine looted gear against what the best market pays for a plain piece
- Fixed the map marker pricing rusty or fine looted gear in your cargo as if it were plain
- Fixed Color prices by world market judging a lame horse against the best price for a sound one

## 1.91.0

- TradeLord no longer sells anything to a party of villagers you meet on the road
- TradeLord now buys the villagers' whole offer when you meet them on the road, if the whole lot clears your margin
- Once TradeLord has bought the villagers' offer, "I'm going to market too" no longer shows in that meeting, so nothing is bought twice
- Fixed TradeLord forgetting what you paid when you take the villagers' offer yourself
- The hint under Trade with caravans and villagers now says how TradeLord trades with villagers

## 1.90.19

- Fixed TradeLord trading with a caravan on the road at each good's own worth instead of the nearest town's prices, as the trade screen does

## 1.90.18

- Fixed TradeLord selling animals as you left a town or village while Staged Trading was on
- Fixed the deal Staged Trading lays out filling only part of the room left in your cargo
- Fixed the deal Staged Trading lays out leaving part of a good unsold when you carried it in more than one quality
- Fixed the deal Staged Trading lays out selling too few animals to get your party back up to speed
- Fixed the deal Staged Trading lays out buying food you did not need after selling some of yours
- Fixed TradeLord passing over livestock when your cargo was nearly full, though livestock takes no room in it
- Fixed Share of the hold one good may fill holding back how much livestock TradeLord would buy
- Fixed Simulation mode (dry run) counting the animals it would sell as cargo room freed for buying
- Fixed TradeLord forgetting what you really paid for goods you bought by hand from a caravan on the road

## 1.90.17

- Fixed a deal laid out by Staged Trading counting against TradeLord's forecast and Trust a market by what it has paid, taken or cancelled
- Fixed the marker check in TradeLord.log starting over every day as your party ate its food
- The forecast and promise checks in TradeLord.log now write their line even when everything at a market was passed over or set aside
- Fixed the forecast check in TradeLord.log saying you bought or sold denars when it meant goods worth that much
- Fixed the promise check in TradeLord.log leaving unclear which price your own trading had moved

## 1.90.16

- Fixed TradeLord trusting its forecast less because of goods you bought or sold in a market yourself
- Fixed TradeLord trusting its forecast less because of a market you reached well before the time that forecast was for
- Fixed Trust a market by what it has paid scoring a market lower when your own trading had moved its price
- Fixed the marker check in TradeLord.log always reading 100% instead of weighing a sale against what the map marker first said

## 1.90.15

- Fixed the Turkish text calling you sen in some places and siz in others
- Fixed the Turkish messages for Sell animals that slow you down writing denar and best case differently from the other trade messages

## 1.90.14

- Fixed TradeLord never trading in towns and villages when Staged Trading was on and Trade entry in town menu was off
- Fixed the Staged Trading notice asking you to choose Trade here now (TradeLord) in castles and other places where that entry never shows
- The hint under Trade entry in town menu now says the entry still shows while Staged Trading holds trading back as you arrive

## 1.90.13

- Fixed What this means naming the Qty and Conf columns differently from the ledger in Turkish, Russian and Chinese
- Fixed the hint under Auto-mark best sell market on map misnaming Minimum profit margin in Turkish and Russian
- Fixed the Russian hint under Count what is on its way to a market not naming Live world prices the way the settings screen does
- Fixed Nothing bought here misnaming Buy cap per item in Turkish, Russian and Chinese
- Fixed the Turkish settings mixing Öntanımlı and Varsayılan for default
- Fixed Ledger entry in town menu using other Turkish words for town and entry than Trade entry in town menu
- Fixed the Turkish hint under Share of the profit your companions learn from calling Trade XP by another name
- Fixed the Russian Trade XP line in the ledger writing the Trade skill in lower case

## 1.90.12

- Fixed TradeLord selling only part of your loot or animals when the same item sat in your bags in more than one quality
- Fixed TradeLord buying fewer haul animals or livestock than a market had when it held them in more than one quality
- Fixed Stop buying at this many held and Share of the hold one good may fill counting only one quality of a good you carry
- Fixed TradeLord forgetting part of what you paid for goods bought by hand when you carried the same item in another quality
- Fixed Stock in item tooltips and in the ledger counting only one quality of a good a market holds
- Fixed TradeLord's forecast going unchecked at new markets after a long stretch of play without restarting the game
- Fixed the hint under Pick where to sell on the whole load still saying only the five best markets are weighed
- Fixed the Turkish name and hint of Minimum stock value for buy suggestions and the minimum stock tooltip lines missing Turkish letters
- Fixed the Turkish, Russian and Chinese tooltip lines and hints about minimum stock misnaming Minimum stock for buy suggestions
- Fixed the Turkish, Russian and Chinese hint under Enable extended debug logging misnaming Count what is on its way to a market

## 1.90.11

- Fixed the ledger's Price, Qty and Profit letting what is on its way to a market move its price by more than half
- Best buy prices and Best sell prices in an item's tooltip now count what is on its way to a market by the same rule as the ledger

## 1.90.10

- Fixed a good a quest is waiting on being held back a second time as if it were part of your food reserve

## 1.90.9

- Fixed TradeLord trusting its forecast less because of a market you reached long after the time that forecast was for
- The selling pass starts quicker when you carry trade goods you did not buy yourself

## 1.90.8

- Fixed the ledger ranking a very short route above one that pays far more

## 1.90.7

- Fixed the map marker sending you to a nearby town when another was paying far more
- Fixed a purchase being aimed at a nearby market when one further off earns it back faster

## 1.90.6

- Fixed TradeLord only learning how far off its forecast has been while Enable extended debug logging was on

## 1.90.5

- What is on its way to a market is now counted at the share that forecast has actually been right by
- Fixed the ledger opening a route at a price far above what that market is paying
- TradeLord.log now lists every market the map marker priced, instead of the five best
- TradeLord.log now says how far off the forecast has been this campaign and how much of it is being counted

## 1.90.4

- Fixed the map marker swapping between two towns while you were riding to one of them
- Fixed the ledger promising a price the market would not pay once you got there

## 1.90.2

- The Free passage from bandits setting is written as BanditFreePassage in TradeLord.ini now, and the value you had is carried over

## 1.90.1

- Fixed the mouse showing a forbidden sign over the campaign map when the cursor was near the TradeLord button
- Fixed a strip down the right edge of the campaign map swallowing your clicks
- The mouse wheel now still zooms the campaign map while the cursor is over the TradeLord button

## 1.90.0

- The market a buy is aimed at is picked from every market in reach now, not the five paying most for one unit, so buying takes longer
- The map marker now reads every market's price live, instead of keeping one it read up to three hours earlier
- A market is weighed on the units it would really take from you, stopping where your Minimum profit margin runs out
- The map marker is quicker despite reading prices live, because it stops asking a market once your margin is gone

## 1.89.1

- The selling pass starts quicker with a full inventory, because it no longer works out a price for gear it cannot sell
- The selling pass and the map marker are quicker for goods you bought yourself, because their worth is read from what you paid
- When a market sells nothing and several goods are held back for different reasons, the message on screen may name a different one

## 1.89.0

- Picking where to sell is quicker, so a buying pass in a market full of goods finishes sooner
- Town travel ceiling now says on the settings screen that setting it to 0 weighs every town in Calradia and is the slowest TradeLord runs
- With Enable extended debug logging on, TradeLord.log says while Town travel ceiling is off how many markets are being weighed
- With Enable extended debug logging on, TradeLord.log says after every route scan how many prices it opened and how long it took

## 1.88.2

- The buying pass is quicker in a market full of goods, and quicker still when you are already carrying a large load

## 1.88.1

- Pick the market a buy is aimed at on the whole stack is now called Pick where to sell on the whole load, and its hint is plainer

## 1.88.0

- Added Pick the market a buy is aimed at on the whole stack, on out of the box, which weighs markets on the whole lot, not one unit
- With Enable extended debug logging on, TradeLord.log names the market the whole stack picked when one unit would have picked another
- With Enable extended debug logging on, TradeLord.log says after every buying pass how many price ladders it walked and how long they took

## 1.87.0

- The three switches under Debug are one setting now, Enable extended debug logging, and it ships on
- Whichever of the three old switches under Debug you had on in your settings file carries over to Enable extended debug logging

## 1.86.0

- With Enable extended debug logging on, TradeLord.log now names the market TradeLord bought each good for and what it pays a unit there
- Fixed TradeLord.log saying a price went down to a figure higher than the one it started at

## 1.85.2

- Fixed the buying pass going on what you were carrying before it started buying rather than on what you carry now
- Fixed TradeLord reading how much gold a market has while Live world prices is off, when it goes on what you have seen
- Fixed the buying pass weighing more of a good than your buy cap per item would ever let it take

## 1.85.1

- Fixed TradeLord buying more of a good than the market it means to sell it in would still pay a good price for
- Fixed TradeLord filling your cargo for a market whose merchant cannot pay for that much of it
- Fixed a merchant running out of gold before TradeLord reached the goods that would have made you the most
- Fixed a purchase being judged against one of the dearest markets when a nearer one would earn the money back faster
- Fixed a good a quest is waiting on and your food reserve both want being held back only once

## 1.85.0

- Fixed the map marker going on what a market would pay for your cargo instead of what you would make there
- Fixed the map marker valuing your whole stack at the price of the first unit
- The TradeLord ledger now weighs every market a good could be sold at, so a nearby market paying a little less can win a place

## 1.84.0

- Enable extended debug logging now writes everything the map marker weighed to TradeLord.log
- With Enable extended debug logging on, TradeLord.log lists the markets the map marker priced, best first, with days, units, gold and rate
- With Enable extended debug logging on, TradeLord.log breaks the marked market down good by good, with what each fetches and cost you
- With Enable extended debug logging on, TradeLord.log says how much of the marked market's pay is profit, and which the marker went on
- With Enable extended debug logging on, TradeLord.log scores the marked market when you walk in, against what it really paid you
- With Enable extended debug logging on, TradeLord.log writes a line when the map marker weighs your cargo again and stays where it is
- With Enable extended debug logging on, TradeLord.log says how many markets the map marker left out and what left each of them out

## 1.83.3

- Fixed the map marker pointing at the town paying the most in total instead of the one paying the most per day
- TradeLord.log now says what the marked town and the next best one would each earn you per day

## 1.83.2

- Food is now restocked after trading, so your gold and cargo space go to trade goods first

## 1.83.1

- Fixed TradeLord valuing a purchase against a buyer days away instead of a nearby one paying almost the same

## 1.83.0

- Fixed TradeLord buying the good with the fattest margin percentage instead of the one that would actually make you the most gold

## 1.82.3

- Where the ledger lists more than one trade out of a market, the one it scores highest is bought first

## 1.82.2

- The hint under Minimum stock value for buy suggestions now explains the rule instead of naming a couple of goods as examples

## 1.82.1

- Fixed Minimum stock value for buy suggestions going by the shop's asking price instead of what the goods are worth

## 1.82.0

- Fixed rare high value goods (e.g. jewelry) not being offered in the ledger, because they are almost never stocked 10 or more in early game
- Added Minimum stock value for buy suggestions, which judges a shelf in denars rather than in units
- TradeLord now buys the good the ledger sent you for first, so your gold goes to the trade you travelled for
- An item tooltip with no buy prices now says how many units and how many denars no market in reach could manage

## 1.81.13

- The no buy prices line in an item tooltip is now shorter and set a clause to a line, so tooltips no longer stretch across the screen

## 1.81.12

- Fixed the map marker and the ledger offering towns the game can find no road to
- An item tooltip with no buy prices now says why, instead of leaving the list out without a word
- The forecast check in TradeLord.log now keeps the units expected and the denars expected apart, so the two no longer read as one number

## 1.81.11

- A caravan is now counted as leaving only what the market it is heading for will really buy
- Villagers on the road are now counted too, unloading the lot at the town their village trades with

## 1.81.10

- Fixed a town being listed at a forecast price far off what it pays today, which you would never actually get
- A caravan on the road now only drops part of its cargo at its next stop, so the stock forecast is closer to what you find
- A market with no road to it is no longer offered as a place to sell, and shows no travel time

## 1.81.9

- Fixed item tooltips listing towns at prices you would never actually get

## 1.81.8

- Fixed a TradeLord.ini locked by something else being written over with the starting settings, losing everything you had set

## 1.81.7

- TradeLord now puts 1000 denars back into every village left with an empty purse, once, so they will trade again
- TradeLord says on screen how many village purses it refilled, and names each one in the log

## 1.81.6

- Villages now keep the last coin in their purse, so Buy products no longer greys out with Village shop is not available right now
- The map marker and the ledger now skip a village left with nothing but that coin

## 1.81.5

- Campaigns left running at speed are smoother, because reading what the workshops will make next costs less each hour

## 1.81.4

- The TradeLord ledger opens faster, because a town's shelves are now read once instead of once for every good

## 1.81.3

- The TradeLord ledger opens faster again, because a town's shelves are read once rather than once for every workshop in it

## 1.81.2

- Fixed a deal taken on the trade screen earning your Trade skill twice
- The ledger's Trade XP counts a deal you take on the trade screen too, not just what TradeLord trades itself

## 1.81.1

- Fixed a deal taken on the trade screen being reported twice to the rest of your game

## 1.81.0

- The ledger now shows the Trade XP TradeLord has earned you next to the profit, and keeps it in your save
- Selling something with a quality, like a Fine sword, no longer earns Trade XP, because selling it by hand never did either
- Anything else in your game that watches your trading profit now sees what TradeLord trades, the same as a trade you make by hand

## 1.80.14

- Fixed a failed trade leaving TradeLord's hold on prices in place, which could change what caravans and villagers paid for their own goods
- A good whose trade screen price cannot be read is now left alone, instead of traded at a price you would never be charged

## 1.80.12

- TradeLord now buys and sells at the price the trade screen would charge you, so what it earns is what you would earn by hand
- Villages pay about half for what you sell, the way they always have at the trade screen, so TradeLord passes over most village sales again
- Trading with a faction you are at war with now costs what it costs you by hand, not the peacetime price
- TradeLord now trades nothing in a market where it cannot read the price you would be charged

## 1.80.11

- Recent trades is now kept in your save, so the last twenty buys and sells are still there when you load the campaign

## 1.80.10

- Fixed Staged Trading laying out a deal at prices the trade screen would not charge

## 1.80.9

- Fixed villages looking like they pay half what they really do, which made TradeLord skip sales worth making
- Fixed markets of a faction you are at war with carrying a price penalty TradeLord is never actually charged

## 1.80.8

- The forecast score in TradeLord.log now says how many units left a market, instead of writing it as a number below zero

## 1.80.7

- The mod is supported on Bannerlord 1.4.8.119303 and 1.5.3.122374

## 1.80.6

- What this means now explains that with Bulk price simulation off, only stock counts what is on its way to a market
- Trust a market by what it has paid now says it needs Rank routes by confidence, the way the other settings do

## 1.80.5

- What this means no longer claims a market's Score is lowered while Rank routes by confidence is off

## 1.80.4

- Fixed Recent trades saying nothing has been traded this campaign when it meant nothing since you loaded the game

## 1.80.3

- The TradeLord ledger opens faster, because a market is no longer searched top to bottom for goods it never stocked
- Item tooltips are lighter under the mouse, because the best market lists are no longer built twice

## 1.80.2

- Fixed Recent trades opened from the campaign map not scrolling or closing
- Recent trades now closes when you open the game menu over it

## 1.80.1

- Fixed food restocking, haul animal buying and Minimum profit margin moving with caravans heading somewhere you are not going

## 1.79.3

- The ledger's Price columns now show what you would really pay and be paid on arrival
- Fixed routes being dropped from the ledger, or their Qty cut short, over prices at markets you are not standing in yet

## 1.79.2

- Fixed the ledger dropping a route that should have topped the list when Count what is on its way to a market raised what the buyer would pay

## 1.79.1

- Fixed the ledger and Buy Workshops Remotely breaking when a workshop, its town or its owner has no name, which now shows as an id
- Fixed TradeLord.log repeating the map marker line when the marked town was one you had already pinned from the ledger

## 1.79.0

- Recent trades now opens from its own button on the campaign map, under the TradeLord one
- Workshops for sale is now called Buy Workshops Remotely, and so is the window that confirms a purchase
- TradeLord button on the map screen now says it puts two buttons on the map, not one

## 1.78.5

- What this means has left the row along the bottom of the ledger, and a ? beside the title opens it instead

## 1.78.4

- Fixed the ledger breaking when a good or a market on a route has no name, which now shows as an id
- Recent trades, and the log line for a trade screen that will not open, now name a market or party by its id where it has no name

## 1.78.3

- Fixed an item list with a line break in it losing everything after the break

## 1.78.2

- Silence trade messages now names the three warnings it still shows on screen
- Mark a market rising or falling now says it needs Live world prices off, since with them on it marks nothing

## 1.78.1

- Fixed Trust a market by what it has paid counting every price it checked as a whole visit
- The line under the routes and TradeLord.log now say how many prices were checked, rather than calling them arrivals
- TradeLord.log now says how a market's own record stands as you walk in, and that it is what lowers routes selling there
- Fixed an empty message raised mid trade stopping the game showing messages at all

## 1.78.0

- The ledger now learns from what a market has really paid you, and scores a market that pays less than it promised lower
- The ledger keeps a record for each market in your save, and only counts it after five visits there
- A market's record can never move a route's Score by more than a quarter
- Trust a market by what it has paid, in the Knowledge settings, turns it off, and it ships on
- What this means now says when a market's own record is lowering a route's Score

## 1.77.2

- Auto-mark best sell market on map now checks the richest markets first and stops early, so riding across Calradia costs far less
- The map marker now keeps a price it read for a few hours instead of one, so the town it points at can be picked on slightly older prices
- TradeLord.log now writes the map marker line only when the marker moves, and says when a town's purse is all your cargo could fetch there
- Buy to fill the ships now asks what your fleet is carrying once per trade instead of once per unit
- TradeLord.log now names the messages it held back during a trade, instead of just counting them

## 1.77.1

- Fixed Auto-mark best sell market on map repricing every market on the map each time you walk in or out of a settlement

## 1.76.9

- Fixed a save written by a newer TradeLord losing what you paid for your goods when you go back to an older build

## 1.76.8

- A pass that trades a lot of goods no longer stutters as it finishes, because the list reaches TradeLord.log in one go
- The panel's promise score and the forecast score now reach TradeLord.log in one go as you walk into a market

## 1.76.7

- With Enable extended debug logging on, the price trace no longer stutters as you walk in, because it reaches TradeLord.log in one go
- The trade screen opens faster, because the best markets are worked out once instead of once for every good

## 1.76.6

- Fixed Most workshops you may own lifting the limit for every other clan at your clan tier as well as your own
- Auto-mark best sell market on map costs far less while you ride
- The TradeLord ledger opens faster again, because a shelf's life is worked out once for each market rather than once for every size of deal
- Fixed Never sell, Always sell, Never buy and Always buy slowing down every trading pass

## 1.76.5

- Fixed hovering a good drifting the prices TradeLord had recorded for it, further away with every hover
- The prices TradeLord records also colour your inventory and set what it will pay, so a hover could quietly change both
- The TradeLord ledger opens faster, and faster again with Live world prices or Bulk price simulation off

## 1.76.4

- Fixed TradeLord being able to claim every later trade you made by hand as its own
- Buying a workshop now checks the gold really left your purse, so one is never free and never paid for twice
- TradeLord.log now says what a workshop cost you and what the game actually took

## 1.76.3

- Fixed selling 29 iron by hand for 1742 denars being written down as 1742 iron, wiping what your iron had cost
- Fixed TradeLord selling a good below what you paid once a hand sale had wiped the record of what it cost you
- Fixed buying by hand being written down as far more of a good than you bought

## 1.76.2

- Fixed Staged Trading reading a sale of 29 iron back as 1742 iron, with the gold running to hundreds of thousands of denars
- Fixed your Trade skill and the TradeLord profit on the ledger being credited with gold a misread Staged Trading sale never made
- TradeLord now checks what it read off the trade screen against what your purse really did, and counts nothing when the two disagree
- Profit from a sale can no longer be reported as more than the sale fetched
- Fixed Recent trades dating a trade made today as Day 91,082, which now reads Today or how many days ago it was

## 1.76.1

- Most workshops you may own now lifts the limit for your own clan only
- The confirm box now warns you when a workshop takes you below your Gold reserve and wage cover, and still lets you buy it

## 1.76.0

- Added Workshops for sale, a button under the ledger listing every workshop a notable would sell you, most profitable first
- You can buy a workshop straight from Workshops for sale, wherever you are standing, and it confirms before spending a denar
- Added Most workshops you may own under General, at 200, and a 0 hands the limit back to the game
- The deal Staged Trading lays out now reports what moved when you press Done, and credits the profit to your Trade skill
- The line under the routes has moved into a window of its own on a new What this means button, one clause to a line
- The price trace and the forecast score in TradeLord.log both ship on now

## 1.75.1

- The map marker line in TradeLord.log now calls the market it beat the next best it priced, rather than the second best on the map
- Fixed a market whose prices could not be read saying so only once a session, and never again in your next campaign

## 1.75.0

- Fixed the map marker sending you to a town that then refuses to sell anything and tells you your cargo is full
- TradeLord.log now writes a line every time the map marker moves, and says what beat what
- Added Gold before it buys a haul animal under Buying, at 2000 denars, so your early gold goes on goods instead
- Added Most it will pay for a haul animal under Buying, at 125%, so it no longer holds out for the cheapest price it has ever seen

## 1.74.0

- Fixed meeting the same caravan or villagers again buying back what TradeLord had just sold them
- Lay the trade out for you first is now called Staged Trading
- The trade screen Staged Trading opens now shows what the laid out deal comes to in its own running total
- Once you close the trade screen Staged Trading opens, TradeLord says what your purse did on it
- Recent trades now opens in a window of its own, from its own button below the TradeLord ledger
- The line under the routes is now large enough to read and no longer runs off the bottom of the panel

## 1.73.0

- Left now counts towards a route's Conf, so a route whose shelf empties before you get there ranks below one that still has the goods waiting
- A route whose shelf the forecast says will hold is no longer marked down twice for the same caravans
- The line under the routes now says what Left does, not just what it means
- Routes are ranked by Left only with Live world prices on, and with it off the caravan count decides as before

## 1.72.0

- Added Recent trades at the end of the ledger, the last twenty buys and sells with the day, the town and the gold
- Gold gained reads green and gold spent amber, so a buying visit and a selling visit tell apart at a glance
- Recent trades is kept for the session only and never written into your save

## 1.71.2

- Fixed Economy settling delay shutting every market on a campaign whose age the game cannot work out
- The days left of Economy settling delay are never shown as none, or as more than you set

## 1.71.1

- TradeLord now keeps at most 2500 recorded prices, oldest forgotten first, so a long campaign cannot grow your save without end
- TradeLord.log now says at every save how many recorded prices and purchase records went into it, and how large they are

## 1.71.0

- Added a Left column to the ledger, saying how many hours the shelf holds what a route quotes before the caravans buy it out
- The panel is a little wider to make room for it

## 1.70.0

- Added Share of the hold TradeLord may fill under Buying, which leaves room for what a battle or a quest hands you
- Added Share of the profit your companions learn from under General, which gives every companion riding with you Trade XP
- An item tooltip now says what you paid per unit for a good you own, so you can see at a glance whether the market in front of you beats it
- The panel no longer quotes more of a good than a market will have when you arrive

## 1.69.3

- TradeLord.log now says each day how many recorded prices it forgot and how many it kept

## 1.69.2

- Fixed a market looking as though it is next door when the game could not work out how far away it was
- Fixed the panel dividing by a price of nothing when working out how many of a good are worth showing

## 1.69.1

- Fixed a save written by a newer TradeLord losing every recorded price the moment you go back to an older build
- The log now says how many prices it could not read out of a save and why, instead of dropping them without a word

## 1.69.0

- Added Days to keep a price you recorded under Knowledge, so a market you have not seen for a while stops being suggested
- Days to keep a price you recorded starts at 15, and a 0 keeps every price for as long as your campaign lasts

## 1.68.0

- Added Mark a market rising or falling under Insight, which ships off, so tooltips read as they did before until you turn it on

## 1.67.0

- Item tooltips now mark a market rising or falling when its price has moved 5% or more since the last day you looked
- TradeLord now remembers the price from your previous visit to a market as well as the latest one
- An older campaign keeps every price it had, and starts marking a direction after two visits to a market
- The opening line now says the default settings are there to get you earning as fast as possible

## 1.66.0

- TradeLord.log now opens every campaign with one self check line, so a bug report is one line to paste rather than a hunt through the log
- Anything TradeLord cannot read now says so as your campaign opens rather than the first time it matters

## 1.65.0

- Added Lay the trade out for you first under Automation, which opens the trade screen with the whole deal laid out on it
- Every unit of a laid out deal is priced at what it really fetches, so the screen's total is the one TradeLord worked out
- With Lay the trade out for you first on, nothing is traded as you arrive, and Trade here now (TradeLord) lays the deal out instead
- A deal with nothing in it says so rather than leaving you looking at an empty screen
- Simulation mode (dry run) still wins over Lay the trade out for you first, so a dry run never puts anything on the screen

## 1.64.1

- Fixed what a workshop will make next always landing a day away instead of when the game says the run is due
- What a workshop will make next is now valued at the good that town actually stocks, not the cheapest of its kind in Calradia
- Two routes reaching the same market within the same quarter day can no longer quote it differently
- Pricing a route does less work for the same answer, adding a market's takings up once an hour rather than once for every good

## 1.64.0

- The panel now scores its own promise, holding the Sell price it quoted against what the market really pays when you walk in
- The line under the routes says how much of the promised Sell price has really been there, and over how many arrivals
- With Enable extended debug logging on, TradeLord.log breaks the forecast score down by Conf
- A promise you arrive far too late for is dropped rather than scored

## 1.63.0

- Added a forecast score to TradeLord.log, which writes down what a market was expected to hold and what it really held
- The forecast score in TradeLord.log needs Count what is on its way to a market, and ships off

## 1.62.2

- In Russian and Simplified Chinese, the note under Keep gold for days of wages now calls Gold reserve by its name on the settings screen
- In Turkish, Chinese and Russian, the note under Auto-mark best sell market on map now names the travel ceilings properly
- In Russian, the note under Count what is on its way to a market now calls Live world prices by its name on the settings screen

## 1.62.1

- The ledger now marks a route Qty! where its amount counts goods still on the road, so a number larger than the shelf is never a surprise
- The line under the routes says what Qty! means

## 1.62.0

- The five markets in an item tooltip are now priced as each will be when you get there
- A tooltip's five markets are ordered on the prices you will actually be offered, so one about to be picked over no longer tops the list
- The note under Count what is on its way to a market now says it reaches a tooltip price as well as a route
- The opening summary now names what is actually weighed in a route rather than counting the factors behind it

## 1.61.0

- A route's price now counts the gold the caravans are bringing to spend, so a market about to be picked over no longer looks cheap
- A caravan's purse is spread over the goods that are cheap where it is heading, which is what a trader would actually buy
- A caravan's purse counts only where it is going, only if it arrives before you, and never for more gold than it carries
- Count goods on their way to a market is now called Count what is on its way to a market, since it counts the gold as well
- The line under the routes now says prices count what will be bought off a market as well as what will be added to it

## 1.60.0

- A route's price now counts what is still on its way, the cargo the caravans will unload and what the workshops will make next
- Goods that would land after you arrive are left out, each end of a route counted against its own travel time
- The stock behind a buy town's confidence now counts the cargo heading there, so a deal a caravan brings is no longer hidden
- The workshop list on the ledger now says what each workshop will make next, beside what it has earned
- Added Count goods on their way to a market under Knowledge, on out of the box, and it follows Live world prices
- The line under the routes now says when prices and stock are counting what is on the way

## 1.59.0

- The map marker can now land on a village as well as a town, as long as Trade with villages is on
- A village being raided or rebuilding is never marked, since you could not trade there anyway
- Auto-mark best sell town on map is now called Auto-mark best sell market on map, and keeps to the Village travel ceiling

## 1.58.2

- The message and the ledger now split the gold held back between Gold reserve and Keep gold for days of wages, and name both
- Where Gold reserve alone is holding your money back, TradeLord names it, so you know which setting to lower
- Fixed TradeLord blaming your gold reserve when it was Max spend per visit that stopped the buying

## 1.58.1

- TradeLord now tells you on screen that the market is still settling as you walk in, unless Silence trade messages is on

## 1.58.0

- Livestock is no longer counted as food, so a herd is bought and sold as ordinary goods with only the herd speed penalty holding it back
- Keep some of every kind of food now says livestock is left out, because a herd is traded as goods and never as food

## 1.57.0

- An army waiting on livestock now holds that many head of your herd back from selling

## 1.56.0

- Two more quests are read for what they are waiting on, the army that needs supplies and the headman who needs grain

## 1.55.0

- TradeLord now holds back any good an active quest of yours is waiting on, a trade good or a raw material as well as an animal
- Three more quests are read for what they are waiting on, among them the artisan deliveries
- Nothing bought here now says when it was your Buy cap per item that stopped a good, rather than blaming your purse
- Fixed the warning that your purse is under your gold reserve being swallowed by a visit that sold something
- The town marked on your map is never one TradeLord would walk into and then leave alone
- When TradeLord cannot thin your herd, TradeLord.log now names the animals it is holding back rather than going quiet
- Always sell now says a good a quest is waiting on still holds, not only an animal

## 1.54.0

- Keep gold for days of wages now ships at 0, so a large army no longer stops TradeLord buying out of the box
- Nothing bought here now blames your purse only when nothing else held a good back, so the reason you see is the one you can act on
- With Simulation mode (dry run) on, what it spends goes back into the market's gold, so a later sale is measured properly

## 1.53.0

- When it buys nothing, TradeLord.log now says what your purse holds and how much is held back
- Fixed Silence trade messages still putting a line on screen when you met a caravan during the Economy settling delay

## 1.52.4

- Fixed a language file that points somewhere else leaving the game waiting while TradeLord fetched it

## 1.52.3

- Fixed a dry run counting food it had already sold towards your food reserve, so it now sells the same animals a real pass would

## 1.52.2

- Fixed a dry run overstating the profit on a good that sits in more than one stack in your bags

## 1.52.1

- Restock and keep food (days of supply) set to 0 now keeps no food back at all, not even the few of each kind
- The hint under Keep some of every kind of food now says it needs Restock and keep food (days of supply) turned on

## 1.52.0

- Buy cap per item and Stop buying at this many held now hold while TradeLord restocks your food and buys haul animals
- Share of the hold one good may fill now holds while TradeLord restocks your food, and is left off haul animals
- The lines TradeLord adds when you meet a caravan or bandits now come out in the language you picked

## 1.51.1

- Fixed turning Trade with towns off leaving the map marker on a town TradeLord will not trade in

## 1.51.0

- Added Trade with towns, which turns trading in town menus off the same way Trade with villages does, and it ships on
- The settings screen has a new Trade Pool group, holding who TradeLord trades with, the two travel ceilings and Exclude hostile markets
- The longest hints on the settings screen are shorter, so a hint no longer spills over the settings beneath it

## 1.50.2

- Trade with caravans and villagers you meet is now called Trade with caravans and villagers

## 1.50.0

- Fixed getting your party back up to speed selling the animals Restock and keep food (days of supply) was holding back
- Where your herd is also your food, the herd speed penalty can now stay rather than eat into the reserve, and TradeLord.log says so
- An animal on your always sell list is still sold to get you back up to speed
- Fixed what a good cost you drifting by a denar as a stack sold down, which stopped a sale early with goods left worth selling
- When a quest is waiting on more animals than your food reserve holds back, TradeLord now keeps the larger of the two

## 1.48.0

- Keeping food back and restocking it are one setting now, Restock and keep food (days of supply), which ships at 3 days
- If you had set your own restock days, TradeLord now goes by the days of food you kept back for both and says so in TradeLord.log
- Town travel ceiling now ships at 2.4 days instead of 3
- The price trace now has a Debug group of its own at the foot of the settings screen
- The price trace is now written as you walk into a market, before anything is traded, so it holds the prices TradeLord went on
- With the price trace on, every good a pass moves is written down with the price TradeLord quoted next to what the market really paid
- When TradeLord cannot read the game's herd penalty, TradeLord.log now names everything that stops, not just livestock buying
- Fixed the herd check in TradeLord.log reporting no herd penalty when it could not read one at all
- Fixed a panel hotkey written with a leading plus, such as +T, reporting an empty modifier in TradeLord.log
- Fixed buying none of a good leaving TradeLord holding a cost against goods you have none of

## 1.47.5

- The hint under How many of each kind of food to keep now names Keep food (days of supply) properly, in every language

## 1.47.4

- Fixed TradeLord selling off part of your food reserve when the same food sat in two stacks in your bags

## 1.47.3

- Fixed the running total of what TradeLord has made you turning negative once it passed about 2.1 billion denars

## 1.47.2

- Fixed a dry run stopping short over looted gear and horses, which your inventory keeps in a separate stack for each quality

## 1.47.1

- Every price TradeLord quotes is now read the way the trade screen reads it, so it matches what you are offered
- Village prices moved the most, because a village's own shelves were being left out of what TradeLord read there

## 1.47.0

- Added a price trace to TradeLord.log, off out of the box, which writes down what the market you are in pays and charges
- The price trace names the market, the price model the game is running, and any other mod changing either of them

## 1.46.2

- Goods you never paid for are no longer given away at the first market that will take them, and now wait for a price that clears your margin
- Nothing sold here and Nothing bought here now name a reason about your own cargo, instead of blaming haul animals and mounts
- Fixed Wait here for some time setting TradeLord trading all over again every time the menu came back

## 1.46.1

- TradeLord now reads the SettingsVersion line in TradeLord.ini, so a file already up to date is left exactly as you wrote it
- A value you type into TradeLord.ini by hand is now checked, and a wrong one is named in TradeLord.log

## 1.46.0

- TradeLord.log is now emptied at startup once it has grown past 999 KB, so it cannot grow without end
- TradeLord.log is only emptied at startup, never as the game closes, so the log you send on still holds the whole session
- TradeLord.log says when it was emptied and how large it had grown, so a short log is never a mystery
- Fixed one line TradeLord could not write to its log slowing down every line after it for the rest of the session

## 1.45.0

- Hold cargo for the best market now waits only for a market inside your travel ceilings, not for the best price in Calradia
- Your travel ceilings keep everything you had set, carried forward under their new names by TradeLord.ini itself

## 1.44.0

- Fixed the map marker sending you to a town outside your Town travel ceiling, where TradeLord will not sell
- The town marked on your map now follows you as you ride, instead of waiting until you enter or leave a settlement
- Travel ceiling is now called Town travel ceiling, since that is what it governs
- A market that sold nothing now says why, even when TradeLord bought something there
- Fixed TradeLord saying a market had nothing worth trading when there was nothing to weigh up in the first place

## 1.43.0

- Leaving a market and walking straight back in counts as the same visit, so TradeLord no longer buys back what it just sold you
- Your Max spend per visit now lasts a whole visit, instead of starting again each time you step back inside
- TradeLord.ini is no longer rewritten when you start the game and none of your settings have changed
- TradeLord.log now names the goods it stops holding against a resale when they leave your party unsold, rather than only counting them

## 1.42.4

- Fixed buying at a market yourself leaving TradeLord thinking you took thousands more of a good than you did
- Fixed the game working out the price of thousands of units you never bought

## 1.42.3

- Meeting a caravan or villagers on the road and trading nothing with them now really does tell you why, which 1.42.0 meant to do and did not

## 1.42.2

- Selling at a market now works the best markets out for everything in your bags in one go, the way buying already did

## 1.42.1

- Walking into a market now works the best markets out for the whole shelf in one go, so a busy market costs your game less
- Restocking your food and buying a haul animal now work the best markets out for the whole shelf in one go
- The ledger now lets go of what it worked the routes out with as soon as it has finished

## 1.42.0

- Meeting a caravan or villagers on the road and trading nothing with them now tells you why, the same as walking into a market already did
- The TradeLord ledger now lists a route even when your purse is empty or your herd is full, so it always tells you where the profit is
- When your purse is empty the ledger says so under the routes, rather than in place of them

## 1.41.9

- TradeLord no longer asks a town what it pays for a good when that town is already beyond your Travel ceiling

## 1.41.8

- Fixed TradeLord falling back to English until you restart the game, when it could not read its language file for a moment

## 1.41.7

- The language you pick, and every other setting you choose from a list, now take hold as you pick them instead of waiting for a restart
- TradeLord.log now says when the settings screen has taken charge, not only that it is still waiting for it
- With Live world prices off, writing down what a market charges no longer gets slower the more towns you have visited

## 1.41.6

- Walking into a market no longer has TradeLord work the best markets out all over again, since walking in moves no prices
- After TradeLord trades, it works out again only the goods whose price its own trading moved, instead of every good on the map

## 1.41.4

- The price lines and the profit colouring in your inventory cost less on every row of the screen
- Working out which markets pay best for a good costs less each time

## 1.41.3

- Buying at a market no longer asks twice of every good on the shelf whether you allow TradeLord to buy it
- Buying no longer works out what your party can still carry when your purse or a spending cap has already stopped the purchase
- The campaign map no longer checks every panel on screen for a text box on every frame, only when you press the TradeLord hotkey

## 1.41.2

- How many animals your party can drive is no longer counted one animal at a time
- Thinning your herd no longer counts how many haul animals your cargo can spare one animal at a time
- The daily check on the road now works out how many animals must go once instead of twice
- Whether your animals are slowing you down is now decided on a real difference in your speed, not the smallest one the game can report
- TradeLord no longer reopens its log for every line it writes, so a busy market visit costs the game less
- Auto-mark best sell town on map no longer prices your cargo in a town whose gold could never beat the best one found so far

## 1.41.1

- When grain is what TradeLord left alone, it now says grain fills the cargo for little return instead of naming a setting

## 1.41.0

- Share of the hold one good may fill now ships at 45% instead of off, so one cheap good can no longer take your whole cargo
- A town you pinned on the map loses its pin once TradeLord has traded there, instead of pins piling up until you clear each one by hand
- Fixed a good held back by Never buy grain being reported as on your never sell or never buy list when those lists were empty
- Buying a large stack no longer works out what your party can carry all over again for every single unit

## 1.40.4

- Fixed an item list entry such as Iron Ore also covering a different good whose short name is one of the words in it
- An item list entry that TradeLord.log already said matches no good now really covers nothing, instead of quietly covering part of one

## 1.40.3

- Trading a large stack with a caravan or villagers on the road no longer costs the game extra work on every unit
- A dry run now says you already traded a good on this visit when that is what stopped it selling more, instead of blaming your food reserve

## 1.40.2

- Fixed trading a large stack at a market costing the game extra work on every single unit, which started in 1.40.1

## 1.40.1

- The download now carries every change made since 1.40.0
- Quick sell and quick buy now stop quietly when your party cannot be read, instead of writing an error to TradeLord.log
- Selling to a caravan or a party of villagers on the road works out what you took in once instead of twice

## 1.40.0

- Fixed Silence trade messages not covering a trade with a caravan or a party of villagers you meet on the road
- The Always sell hint now says an animal a quest is waiting on is still held back, alongside your never sell list and an inventory lock
- Trading in a market no longer works out which markets are in reach after each pass, so a busy town settles faster

## 1.39.2

- An animal a quest is waiting on is now kept back even where your always sell list names it

## 1.39.0

- Selling an animal to get your party back up to speed now counts towards the profit TradeLord has made you and earns Trade skill
- A visit that trades nothing now says when a quest may be waiting on your animals, instead of blaming your food reserve
- The best markets and the routes on the panel are worked out again as you ride, instead of waiting for the hour to turn

## 1.38.5

- Fixed TradeLord matching its own lines to their translations differently depending on the language your computer is set to

## 1.38.4

- Selling animals to get your party back up to speed now leaves a quest item alone, the way the rest of TradeLord's selling already did
- Fixed the lines you can say in a conversation coming out in the wrong order for the rest of your session

## 1.38.3

- Fixed the line asking a band to let you pass never appearing when you met one

## 1.38.2

- Fixed a campaign save failing over TradeLord's own note keeping, which now lets the save through and writes what went wrong to TradeLord.log

## 1.38.1

- Fixed an error TradeLord wrote to its log on every startup, and went on writing until a campaign was loaded

## 1.38.0

- Fixed the game closing itself when you met bandits
- Asking a band to let you pass is now a line you say to them, in among your other answers, instead of a pop up
- The bandits answer, the talk closes, and your party rides on, so nothing is left half finished behind the conversation
- Free passage from bandits now says on the settings screen that it adds a line to what you can say to them

## 1.37.10

- A visit that trades nothing now names which protection held your goods back, instead of saying only that your protections did
- Where more than one protection was in the way, the message names the first one TradeLord met
- The warning that your cargo is full now tells you what to do about it, recruit more men, buy more horses, or sell goods yourself

## 1.37.9

- Animals a quest is waiting on are now held back from every sale, not only from thinning the herd
- Fixed a good a market stocks twice slipping past your limits on how much of one good to hold

## 1.37.8

- Trading with a party on the road now stops at your Max spend per visit, instead of buying on until your purse is down to your gold reserve
- The campaign map no longer works out every trade route the moment it opens, so a long campaign no longer hitches

## 1.37.7

- Protect unique and crafted items now covers animals as well as gear, so a unique animal is no longer sold

## 1.37.6

- Simulation mode now models a whole visit at once, so a dry run no longer reports more trading than a real visit would
- Fixed simulation mode selling the same animals again and again, and buying goods already taken off the shelf
- Simulation mode now spends what a meeting on the road just earned, and no longer buys back the goods it has just sold to that party

## 1.37.5

- Fixed the cattle or horses you are carrying to deliver for a quest being sold as you walk into a market

## 1.37.4

- Fixed looted goods being counted as something you paid for, when you had eaten the last of that food earlier the same day

## 1.37.3

- Food your troops eat, and anything else that leaves your party unsold, no longer counts as still bought

## 1.37.2

- Restocking your food buys grain again, so it works in a farming village where grain is the only cheap food
- The inventory lock setting now says how each side matches a lock, selling by item and quality, buying by item alone

## 1.37.1

- The free passage setting now describes what it really does, asking you as you meet the band
- The setting that sells animals to get your party back up to speed now says that an animal a quest is waiting on is left alone

## 1.37.0

- Fixed getting your party back up to speed selling the animals a quest is waiting on

## 1.36.2

- Fixed a lock on a horse of a particular quality, such as a spirited or a lame one, being ignored when thinning your herd
- A good you buy by hand is now written down at what its own quality cost you, so a fine one is not sold for less than you paid

## 1.36.1

- Fixed a caravan or a party of villagers you have just traded with trading all over again when you talk to them without riding away first
- Selling to a caravan or villagers on the road now makes the coin sound, the way selling in a town does
- Reset on the settings screen now always takes hold at once and is written to TradeLord.ini

## 1.36.0

- Fixed trading with a caravan or a party of villagers on the road failing every time
- Fixed the free passage line turning up among your battle orders before a fight
- Bandits who have let you go now leave you be for a few hours, instead of turning round and hitting you again the moment the game unpauses
- The language you pick now takes hold when you press Done on the settings screen, and the ledger panel changes over with it
- TradeLord.log says how long the free passage holds and which band it holds off you

## 1.35.2

- Auto sell and Auto buy now sit just under Language, at the top of the settings screen
- Dragging a slider no longer fills TradeLord.log with every value it passes through, and your change is written down once

## 1.35.1

- Fixed turning down free passage stopping the same band of bandits ever offering it again

## 1.35.0

- The language you pick now reaches the town menu entries too, so Trade here now changes over the moment you pick it
- Quiet automation is called Silence trade messages now
- How many of each kind to keep is called How many of each kind of food to keep, and its hint says it counts the food itself rather than days
- How many of each kind of food to keep now starts at two rather than three
- The Reset button now puts your settings back at once instead of taking several seconds over it
- The hint under Ledger panel hotkey (map screen) now says one key name is all it takes, and anything else falls back to T
- TradeLord.log now says how many of your settings had been changed when you press Reset

## 1.34.0

- TradeLord now trades with a caravan the moment you meet it on the road, before anyone says a word
- A party of villagers on the road now trades with you the same way a caravan does
- Trade with caravans you meet is called Trade with caravans and villagers you meet now, and it governs both
- Bandits now offer you free passage as soon as you meet them, asking whether to ride on or fight
- TradeLord.log now calls a trade with a caravan or villagers a sale or a purchase on the road, and names the party
- TradeLord.log names the band each time free passage is offered

## 1.33.0

- Your setting for buying haul animals is called BuyHaulAnimals in TradeLord.ini now, and whatever you had saved is carried over
- The hint under Share of the hold one good may fill now calls them haul animals, the same name the rest of the settings screen already uses
- TradeLord.log now calls a Mule, a Sumpter Horse, a Work Horse, a Saddle Horse and a Pack Camel a haul animal
- The hint under the Language setting now says the language takes hold as you pick it, and the town menu follows next load

## 1.32.0

- The ledger now counts your purse, so it no longer offers you 32 of something you can only pay for 3 of
- Your gold reserve and your spending cap for the visit are left out of what the ledger reckons you can afford
- When your purse is what holds the ledger back, the panel says so, instead of blaming your travel ceilings

## 1.31.0

- Trading with a caravan on the road now sells your looted goods when the ones you bought fall short of your margin
- Hold cargo for the best market now holds your cargo back from a caravan on the road as well, instead of only from a town
- A caravan can no longer sell you enough livestock to drop your party into the herd speed penalty
- Stop buying at this many held and Share of the hold one good may fill now hold when you buy from a caravan, not only in a market
- Economy settling delay now holds on the road too, so a caravan will not trade with you before the day you set either

## 1.30.3

- Fixed installing Mod Options after playing without it replacing every setting in TradeLord.ini with the ones TradeLord ships with
- TradeLord.log now says why your settings file was the one TradeLord read

## 1.30.2

- Fixed loading a saved game inside a town stopping TradeLord selling the animals slowing your party down
- TradeLord.log no longer says a trade was turned down as you leave a castle or a hideout
- With Buy to fill the ships off, thinning your herd now keeps enough haul animals for your carts rather than your ships
- TradeLord.log now says once why TradeLord cannot work out your herd, whichever part of it asked first

## 1.30.0

- Restocking food now buys only where the market asks no more than the cheapest price you know of
- Buying a haul animal and restocking food both stop before your gold reaches your reserve, so there is always something left to trade with
- The hints under Buy haul animals and Restock and keep food (days of supply) now say what each does

## 1.29.1

- Fixed TradeLord selling animals on the way out of a settlement it had refused to trade in on the way in
- TradeLord says so in TradeLord.log when it holds back on the way out, naming the settlement

## 1.29.0

- TradeLord now looks at your herd three times a visit, as you enter, once it has finished trading, and again as you leave
- Each herd check now notices on its own when losing men in a battle or to desertion shrinks how much your party can drive
- While you are on the road with no market in reach, TradeLord.log names the herd once a day for as long as it is slowing you down
- Every herd check is written to TradeLord.log with the numbers behind it, down to how many animals must go
- Every animal joining or leaving your party is now named in TradeLord.log, with what was paid and why it moved

## 1.28.1

- Thinning your herd now works out how many haul animals your cargo needs properly, so a party that never puts to sea will part with a spare

## 1.28.0

- Thinning your herd now sells in a set order, livestock first, then a spare mount, then your haul animals, and your war horses last
- TradeLord never sells a horse one of your men on foot is riding, since that horse is not what is slowing you down
- Livestock and haul animals can go this way now, so a party that has picked up more mules than its men can drive is no longer stuck slow
- TradeLord keeps enough haul animals to carry what you already have, so thinning your herd never leaves your cargo on the ground
- The setting that governs all this is now called Sell animals that slow you down, because spare mounts are no longer the only thing it sells
- A Saddle Horse is now one of the animals TradeLord buys for your baggage train and keeps out of its ordinary selling
- A Mule or a Pack Camel that cannot be ridden is no longer kept as a haul animal, so it is now sold like any other cargo
- The hint under the Language setting now says only that a language change needs the game restarted
- TradeLord.log now names both animals, with the item id for each, when an item list entry means two of them, such as Saddle Horse

## 1.27.4

- The language you pick now reaches the settings screen itself, every setting name, hint, heading and the Reset button
- The words inside each list of choices follow the next time you open the settings screen

## 1.27.3

- Fixed your settings in TradeLord.ini being written over with the shipped ones at startup
- Anything you set by hand in TradeLord.ini is now read as it stands when the game starts

## 1.27.2

- Fixed Bannerlord closing itself at the main menu with TradeLord and Mod Options installed together
- With Mod Options installed, the TradeLord settings screen is back, Reset button and every setting on it

## 1.27.1

- Picking a new language on the settings screen now takes hold as you set it, so the choices under each setting are spoken in it straight away
- The names, hints and headings on the settings screen now change language the moment you pick a new one
- The hint under the language setting no longer says the screen changes language the next time you open it, because that was not what happened

## 1.26.1

- A number in TradeLord.ini is now held to the same limits as the settings screen, so a damaged file cannot put TradeLord somewhere odd
- A number pulled back inside its limits says so in TradeLord.log, naming the setting and what was used instead

## 1.26.0

- Added a Reset button at the very top of the settings screen, which puts every setting back to the value TradeLord ships with in one click
- Reset empties your four item lists as well, and is written into TradeLord.ini straight away
- TradeLord.log now lists every setting you have moved away from the value TradeLord ships with, each time you start the game
- Changing a setting is written to TradeLord.log as it happens, naming what it was, what it is now, and what TradeLord ships with
- The Reset button is spoken in the language TradeLord is set to, like the rest of the settings screen

## 1.25.0

- TradeLord.ini and the MCM settings screen are twins now, so you can install or remove MCM and keep every setting
- TradeLord.ini and the settings screen each record when they were last saved, and the one saved last wins
- Editing TradeLord.ini by hand while MCM is installed now works
- Changing anything on the settings screen writes it straight into TradeLord.ini, so removing MCM never costs you a setting

## 1.24.0

- TradeLord.ini now says which shape it is in, and an older file is brought forward by itself, so a setting is never quietly lost
- A file that still keeps some of every kind of food as a single number is carried over to the switch and the amount that replaced it
- A file that still has keeping smeltable weapons as a switch is carried over to the choice of three that replaced it
- Everything TradeLord carries over is written to TradeLord.log in plain words, so you can see what it did with a setting you had set

## 1.23.1

- The Old Work Horse should not have been given as an example of an animal that carries nothing, since it carries whatever its age

## 1.23.0

- An animal that carries nothing for you and is not livestock is no longer kept with your haul animals, and is sold like any other cargo

## 1.22.0

- TradeLord now sells a spare mount nobody can ride once it drags you into the herd speed penalty, so your party stops crawling
- TradeLord sells the cheapest spare first, never a haul animal, and one switch turns the whole thing off
- A mule, a sumpter horse, a work horse and a pack camel are now called haul animals on the settings screen
- Three settings no longer say a mount can never be sold, because now one can

## 1.21.0

- The setting that buys mules and horses now calls them animals rather than beasts

## 1.20.0

- TradeLord now trades with a caravan you meet on the road, so talk to it and the deal is already done, paid out of the caravan's own purse
- Added a setting capping how much of your hold one good may fill as a share rather than a flat count, so the ceiling grows with your carts
- A horse one of your men on foot can ride no longer counts against the herd

## 1.19.0

- Keeping smeltable weapons is now a choice of three, and the new one keeps a weapon only while a part of it is locked in your smithy
- Asking bandits to let you go is now on out of the box, and one switch turns it off

## 1.18.0

- TradeLord now buys mules and sumpter horses when a market asks no more than one is worth
- TradeLord never buys more pack animals than your party can drive without slowing down
- Restocking now tops your food back up to three days of supply instead of five
- Added a switch, off until you turn it on, that lets you ask bandits to let you go, with no fight and no ransom
- The setting that keeps smeltable weapons now says plainly what it holds back, every weapon built from smithing parts

## 1.17.0

- TradeLord now tops your food back up to five days of supply, buying whatever food the market has going cheapest
- TradeLord now holds back three days of your troops' wages on top of your gold reserve, so a shopping trip never eats the payroll
- Added a switch that keeps every weapon the smithy can break down for parts, so a smithing playthrough stops selling off its own raw material
- Added a switch that sizes what it buys to what your ships can hold rather than what your carts can, for a War Sails fleet
- The ledger panel's cargo line counts your ships instead of your carts once you ask it to buy for your ships
- Without MCM installed, TradeLord now writes a TradeLord.ini beside its log that you can edit to change any of its settings
- Fixed Default on the settings screen leaving every setting exactly as it was, instead of putting each one back to what TradeLord ships with

## 1.16.1

- The switch that keeps every kind of food now names the food variety morale bonus the way the game does

## 1.16.0

- Keeping some of every kind of food is now a switch you turn on, with how many to keep set separately and starting at three of each

## 1.15.0

- TradeLord can now hold back a few of every kind of food you carry, so selling your stores no longer costs your food variety morale bonus

## 1.14.5

- The ledger panel's title, buttons and column headings now follow the language you pick

## 1.14.4

- Fixed TradeLord saying a market has nothing worth trading when the reason nothing sold was your own cargo

## 1.14.3

- A market whose merchant has run out of gold is no longer named as the best place to sell

## 1.14.2

- TradeLord no longer buys a good your own settings will never let it sell
- The ledger panel opens faster, most noticeably in a long campaign with many markets in reach

## 1.14.1

- The ledger panel no longer opens on its hotkey while you are typing into a box on the campaign map

## 1.14.0

- TradeLord now speaks Simplified Chinese, chosen from the same Language setting that already offered English, Turkish and Russian

## 1.13.1

- Fixed the best market marker pointing at a town whose merchant has no gold left to pay for your cargo
- Fixed TradeLord warning that it cannot buy at a market when you have turned both auto buy and its town menu trade entry off
- A panel hotkey with something other than Ctrl, Alt or Shift in front of it now says so in the log
- Walking into a market is a little quicker when your never sell, always sell, never buy and always buy lists are all empty

## 1.13.0

- The settings screen now ends with Selling and Buying, side by side, with every other setting above them
- The settings that shape both halves of a trade, along with the two town menu entries, have moved into General
- The switches that trade as you arrive are now called Auto sell and Auto buy
- The note under the food policy no longer says where on the screen the food reserve sits, since it has moved

## 1.12.1

- A market where TradeLord traded nothing at all now says so in one line instead of two, naming what stopped it
- A market where TradeLord did trade no longer also tells you the other half of the pass moved nothing

## 1.12.0

- TradeLord now tells you on screen why it traded nothing at a market, instead of only writing it to the log
- Turning quiet automation on keeps the lines saying why a market traded nothing off the screen too
- TradeLord now speaks Russian, chosen from the same Language setting that already offered English and Turkish
- Added a setting that hides the TradeLord ledger entry in the town and village menus, the way the trade entry could already be hidden

## 1.11.1

- Gaining or losing ships now changes which markets are in reach straight away, instead of waiting for the hour to turn

## 1.11.0

- The food, smithing material and livestock rules are now picked from a list that names each choice, not a slider
- The setting that decides what a good counts as having cost you is picked from a list too, and it and its note are written in plain words now
- Selling looted gear now starts switched on at tier 1, which is what looters and bandits drop, and you can still raise it or switch it off
- Added an always buy list to match the always sell one, so a good named on it is bought past every other rule
- Your never sell and never buy lists and anything you locked in the inventory still hold
- Switching the food, smithing material, livestock and cost settings over to lists keeps whatever you had already picked

## 1.10.0

- The settings screen now reads in TradeLord's own Language setting, not the language the game is set to
- The screen takes a new language the next time you open it, and the note under the Language setting now says so

## 1.9.0

- The switches that decide when TradeLord sells and buys now say plainly what they do
- Every setting that still talked about quick sell and quick buy now names selling and buying, in English and in Turkish

## 1.8.0

- Added a setting that stops quick buy adding to a good once you carry as many as you allow
- The town and village menus now carry one TradeLord trade entry instead of three, and it sells and then buys in one go
- The setting that used to show three TradeLord trade entries now shows or hides the single one

## 1.7.0

- TradeLord now speaks Turkish, from a new Language setting at the top of its options, and it starts on English
- Playing Bannerlord in Turkish now puts the whole of TradeLord into Turkish, its settings screen included

## 1.6.33

- The settings screen is now built against Mount and Blade Mod Configuration Menu 5.12.3

## 1.6.32

- Fixed an item list entry quietly catching a second good, so Iron Ore now leaves Iron alone
- The ledger now spends your denar caps unit by unit, so a route no longer offers a quantity your caps would stop you buying

## 1.6.31

- The town marked on the map for your cargo is now one whose merchants can actually pay for it
- Fixed a map pin that cannot be put back when a save loads taking the TradeLord entries out of the town menu with it

## 1.6.30

- A pass that trades nothing now gives the same reason every time, not a different one from visit to visit
- The ledger panel and the price tooltips open with less of a pause

## 1.6.29

- TradeLord now tells you as you enter a market when your purse is at or under your gold reserve, so you know why it is buying nothing
- A pass that bought nothing now names your purse or your spending caps when that is what stopped it
- The cargo full warning stays quiet when the purse warning has already been given, since selling clears both

## 1.6.28

- The warning that your cargo is full is now given once, as you enter a market, instead of a second time as you leave it

## 1.6.27

- An item list entry that still matches no good after you correct it says so on screen again
- Changing a setting no longer sends TradeLord through every good in the game when your item lists are empty

## 1.6.26

- The never sell, always sell and never buy lists now take the name a good is shown under, such as Iron Ore, as well as its item id
- A Never sell, Always sell or Never buy entry that matches no good is now named on screen and in the log, instead of quietly doing nothing
- Added a quiet automation setting that keeps trading done on entry to the log, off your screen
- Starting a second campaign without closing the game now logs the ledger panel's hotkey and map button again

## 1.6.25

- The message shown when the ledger has no routes now points at your travel ceilings

## 1.6.23

- TradeLord is now built against Bannerlord 1.4.8.119303, and still runs on 1.4.7 and the 1.5.1 beta

## 1.6.22

- Buy cap per item can now be set to 0 to turn the cap off
- Buy cap per item now says on the setting itself what 0 does
- A market where TradeLord bought nothing because of your gold reserve or spending cap now says so
- The item tooltip no longer puts a TradeLord heading above the prices it adds
- The line of notes under the ledger is now large enough to read

## 1.6.21

- The cargo full warning now appears only on a visit where TradeLord traded nothing
- Profit credited to your Trade skill is reported in one line instead of two, and it names your new Trade level

## 1.6.20

- Note: a campaign last saved by TradeLord 1.6.18 or earlier no longer opens, and campaigns saved by 1.6.19 and later are unaffected
- A price or purchase record for an item with an unusual character in its name is now left out of the save

## 1.6.19

- A campaign saved by this version still opens after you remove TradeLord from it
- The price ledger and your purchase records carry over from a campaign that was saved by an earlier version

## 1.6.17

- Fixed the TradeLord entries in the town and village menus going missing when the map marker cannot be restored as your save loads
- A menu the game does not have no longer costs TradeLord the entries in the menus that it does have
- Fixed starting another campaign without closing the game leaving livestock buying switched off

## 1.6.16

- A market that pays less than the town you are holding your cargo for now says so, instead of blaming your profit margin
- A herd already as large as your party can drive now says so, instead of reporting that there is no room to carry more
- The town TradeLord marks as your best place to sell is back on the map as soon as you load a save

## 1.6.15

- The log now names every market that traded nothing, instead of falling silent after the first market that gave the same reasons
- Fixed the log going silent about problems in a second campaign started without closing the game
- A recorded price your save cannot read is now dropped as the ledger loads, instead of stopping the ledger from loading at all

## 1.6.14

- The town TradeLord marks as your best place to sell no longer removes a marker you had placed on that town yourself
- A town you pinned in the ledger panel is marked on the map again as soon as you load the save
- Turning live world prices off while standing in a market now records it at once, instead of leaving it blank

## 1.6.13

- A newer line of MCM is now named in the log as exactly that, instead of being reported as MCM missing entirely

## 1.6.12

- Selling loot now counts profit and Trade XP against what it would have cost at the cheapest market you know, not the whole sale price

## 1.6.11

- Your save no longer keeps a purchase record for every good you have finished selling

## 1.6.10

- The TradeLord button on the campaign map now covers only its own space, instead of a strip that reached well past it on ultrawide screens

## 1.6.9

- Every setting name, hint and heading on the settings screen can now be translated

## 1.6.8

- Fixed the TradeLord button on the campaign map swallowing map clicks well above and below the button itself
- Fixed part of the food you asked TradeLord to keep being spent on goods quick sell was never going to sell
- Other mods now get first say over their own notifications while TradeLord is trading

## 1.6.7

- The Trade XP message now names its number for what it is, the denars of profit credited to your Trade skill
- Clicking a town in the ledger panel now pins it even when TradeLord is already marking that town as your best place to sell
- Quick sell no longer spends part of your food reserve on goods it then passes over because you bought them here on this visit
- Fixed one trade message the game refuses to show leaving every message after it repeating

## 1.6.6

- Fixed putting an item on the always sell list making quick buy purchase it against your category policy
- The route lines in the ledger popup are now translatable, like every other line the mod shows

## 1.6.5

- A village that is down to its last of each good now says so, instead of reporting that it has nothing worth trading
- The ledger panel now reopens instantly within the same game hour, and the Refresh button rescans whenever you want fresh numbers
- Trade messages left over from a campaign you have closed no longer appear once you are back at the main menu
- A damaged never sell, always sell or never buy list in the settings file no longer stops trading outright

## 1.6.4

- TradeLord now warns you in red when your cargo is full, instead of quietly buying nothing

## 1.6.3

- Fixed a release going out with an empty description, the way 1.6.1 did

## 1.6.2

- Every setting now explains itself on hover, where keep food, never sell, always sell and the coin sound had no description before
- The never sell and always sell descriptions now say where to find an item id and which of the two lists wins when they disagree
- The buying settings are now written in the order they appear on screen
- A fault while showing a trade message, or while closing a campaign, is now logged and stepped over instead of reaching the game
- Asking the ledger what a good cost when it has never seen that good now answers instead of faulting

## 1.6.1

- The Trade XP a trade earns is now reported in amber, right after the sold and bought lines instead of before them
- The gold reserve now starts at 300 denars instead of 100, and your own setting is unchanged

## 1.6.0

- Fixed a trade that failed partway through stopping the game showing any notifications at all until you reloaded
- Ending a campaign no longer leaves leftover trade state behind for the next one
- Every settings description is rewritten in plain English
- The panel and the ledger popup now say resale safety factor, the same name the settings screen uses, instead of resale haircut
- Added this changelog

## 1.5.11

- The black star in tooltips is now a plain asterisk, because the game's font may not have that character and would draw an empty box
- Fixed the panel's workshop board listing every workshop in Calradia even with live world prices switched off, where it now lists your own
- The panel's Total profit line is now called TradeLord profit, which is what it actually counts
- The settings hints no longer mention other trade mods

## 1.5.10

- Fixed a town with no price for a good being called the cheapest place to buy it, because a missing price read as 0 and 0 sorts cheapest
- Fixed the mod failing to load at all when your Documents folder path could not be worked out

## 1.5.9

- Fixed a town pinned in the ledger panel not coming unpinned after you reloaded the campaign
- Fixed the automatic marker deleting a pin you had placed by hand

## 1.5.8

- Fixed the ledger panel having no translatable text at all, so anyone playing in another language got an English panel
- Fixed the tooltip's Profit, Stock and days labels not being translatable
- Every line the mod shows now ships in the language file, so the whole mod can be translated

## 1.5.7

- Fixed a stack of part bought, part looted goods being refused entirely when the bought units missed your margin
- The purchase record is now drawn down against the units it actually covers, in every cost basis mode

## 1.5.6

- Fixed the log being written to the game's program folder, where it fails silently under Program Files
- Fixed live price mode saving a price note nothing ever reads for every good in every settlement, so saves shrink
- The message filter now silences only the game's own trade messages during a pass, not other mods'
- Fixed a purchase you made yourself being recorded at the price after the trade, which is higher than what you actually paid
- A failed panel setup is now retried twice more before being given up on
- A panel hotkey the game cannot name is now reported in the log instead of silently becoming T
- Fixed the cargo marker picking the first town it scanned even when the cargo was worth nothing anywhere

## 1.5.5

- Fixed a dry run blocking the real trade that followed it in the same visit
- Fixed a mixed stack charging the looted units a cost they never had

## 1.5.4

- Fixed a release still being able to go missing when it timed out on its way out
- Fixed three refusals being answered with a message that was not true, such as blaming your goods when the merchant was simply out of money
- The panel now marks which routes it could not price unit by unit
- Fixed an English footnote sitting in an otherwise translated window
- Every comment was taken out of the C# sources

## 1.5.2

- Fixed the panel listing round trips it could only half make, when a category was set to buy only
- Fixed the War Sails port menus being added by trying and hoping rather than checking
- Fixed the panel and the tooltip quoting different prices for the same shelf
- Two fields nothing ever read are gone from the internal price quote
- Fixed a release going missing when it timed out on its way out

## 1.5.1

- Fixed observed price mode quoting live prices through the new bulk pricing
- Fixed a shelf that cannot be priced per unit being asked for its price once per unit, giving the same answer every time
- Fixed the confidence score partly measuring two of the game's own price readings disagreeing with each other
- Fixed the nothing traded message usually naming the wrong reason, because loot in your inventory drowned out the real one
- Fixed two settings sharing a position with two others in the Action group
- The quiet no trade log line no longer repeats itself at every town gate

## 1.5.0

- The panel now prices a whole lot one unit at a time, the way you will actually buy it
- Routes are now ranked by how likely their profit is to survive the trip, not by profit alone
- When a pass trades nothing, it now says which rule stopped it
- Food, smithing materials and livestock each take a policy now, instead of a plain on and off switch
- The mod's menu entries are now in the War Sails port menus

## 1.4.3

- Fixed observed price mode going on quoting prices it had moved itself
- Fixed the ledger panel being torn down and rebuilt every time you opened any other screen
- The cost basis now asks the same livestock question the rest of the mod asks
- Fixed Trade XP collapsing to almost nothing on goods you had not bought

## 1.4.2

- Fixed two more village states the game refuses to trade in still being offered as destinations
- Fixed the travel fallback pairing a straight line distance with the pathfinder's land ratio
- A visit no longer shows the same market is still settling message twice

## 1.4.1

- Fixed quick buy pricing the whole shelf before noticing it had no money to spend
- Fixed a pass stopped by the safety guard blaming your trade policy instead of saying what actually happened
- Fixed the route planner offering a village's last unit, which the mod would never actually take
- Auto trade on entry no longer asks twice what counts as a market

## 1.4.0

- Fixed the ledger panel not scrolling
- The panel hotkey now accepts a modifier, such as Ctrl+T
- Added a running campaign profit total to the panel's top row, kept in your save
- Trade summaries are now coloured, green for profit, amber for none, blue for spending and grey for notices
- Trade summaries are no longer buried under the messages the game posts when you enter a town

## 1.3.35

- Fixed the panel's Refresh button not actually refreshing the routes, because it rebuilt them from the same cache
- Tidied one redundantly written name in the source

## 1.3.34

- Fixed the two travel distance readings disagreeing about whether your party can sail
- Fixed travel times going stale the moment your cargo changed your speed
- Buying a ship now takes effect at once, instead of leaving land only distances in place for up to an hour
- Fixed prices going stale after a trade you made yourself on the game's own trade screen
- Fixed the last price paid being rounded down where the average paid is rounded properly

## 1.3.33

- Fixed a fully sold stack keeping a denar or two of leftover cost, which nudged the next purchase's average price up
- Prices are refreshed after the mod's own trading moves them, so the panel stops quoting stale numbers
- Protect mounts, unique and crafted items is now called Protect unique and crafted items, since mounts are always protected
- A leftover number and two lines of code that could no longer run are gone

## 1.3.32

- Simulation mode now says it is a best case, in the message, the log and the settings hint

## 1.3.31

- Fixed a sale closing below your minimum profit margin, and sometimes at an outright loss

## 1.3.30

- Fixed a damaged purchase record being able to stop a save from loading
- The record of what you paid is now rebuilt in one place instead of two

## 1.3.29

- The buy side margin rule now has one copy instead of four written two different ways
- The market eligibility filter now has one copy instead of one for each knowledge mode

## 1.3.28

- Fixed the straight line travel estimate being able to exceed the real one, which would have wrongly hidden markets you could reach

## 1.3.27

- The tooltip hook now takes only the two arguments it actually reads, so a game update has fewer ways to break it

## 1.3.26

- Fixed the new route search asking the game's pathfinder about every pair it considered

## 1.3.25

- Fixed the planner throwing a whole good away when its cheapest buy town and dearest sell town were too far apart
- Fixed route quantities ignoring the per visit spend cap, which is usually the cap that runs out first
- Quick buy no longer works out your herd when there is no livestock on the shelf to buy

## 1.3.24

- Fixed a cow being kept back as food ahead of the grain sitting next to it

## 1.3.23

- Fixed the food reserve counting a cow as one meal, when the game counts it as its meat value
- Fixed the herd guard undercounting the herd in cavalry parties
- The mod now asks the game's own trade permission rules instead of working around them

## 1.3.22

- Fixed the mod trading at villages the game had closed after a raid
- Fixed the ledger panel taking the whole keyboard, so space pauses again and the speed keys work while it is open

## 1.3.19

- The cargo map marker now updates as you leave a settlement too, so it follows what you actually traded
- The hint under the cargo map marker setting now names all three moments it updates

## 1.3.18

- Fixed the per item denar cap never reaching the route panel, so a route could show 32 units of a good the cap stops at 5
- The price colouring hint now mentions livestock and horses, which 1.3.14 added
- The Minimum profit margin hint now says it applies to buying and to the route panel too, not just selling
- The Economy settling delay hint now says it stops the town menu buttons as well as the automation

## 1.3.17

- Fixed the panel listing routes quick buy would refuse when conservative route projection was switched off
- The Conservative route projection hint now says which half of it changes what you see and which half changes what it does

## 1.3.16

- Fixed Hold cargo for the best market checking the price once and then letting the whole stack go
- Fixed the food reserve letting a good skip the rest of the sell rules
- The ledger popup now explains why Profit is not simply sell price minus buy price times quantity

## 1.3.15

- Fixed the food reserve keeping whichever food came first, so it held the wine and sold the grain, and it now keeps the cheapest food
- Livestock is now kept back last, behind every sack of grain
- Fixed a fault that could fill the log with hundreds of error reports a second
- Minimum stock for buy suggestions now says it only applies in live price mode

## 1.3.14

- Fixed simulation mode ignoring the merchant's gold, so a dry run happily reported selling more than a town could pay for
- Fixed the trade screen colouring trade goods only, leaving horses and livestock grey even though the tooltip could price them
- Fixed the panel never proposing a livestock route even though quick buy would buy livestock
- The ledger popup no longer tells you to press T for the panel, since that popup only appears when the panel cannot open
- A piece of the panel's closing code that nothing could ever reach is gone

## 1.3.13

- Fixed quick buy spending the per visit budget in shelf order, so a 12% margin listed first beat a 60% one further down
- Fixed the cost basis changing halfway through selling one stack, so your margin was silently two different margins in one sale
- Fixed pressing Done in the settings screen being able to switch your automation off
- The panel now counts caravan traffic by walking the party list once instead of once for every town shown
- Entering any settlement anywhere no longer costs work for parties that are not yours

## 1.3.12

- Fixed towns under siege and villages being raided being ranked as ordinary markets and proposed as destinations
- Fixed quick buy buying goods the selling side had just been taught to refuse

## 1.3.11

- Fixed quick sell being able to sell a quest item, which silently failed the quest later
- Fixed quick sell being able to sell items the game marks as not merchandise, such as tournament prizes and banners
- Fixed the panel keeping hold of your mouse and keyboard when the screen changed while it was open

## 1.3.10

- Fixed a settings combination that switched your automation back off on the next load, with nothing said
- Fixed Hold cargo for the best market ignoring livestock
- Fixed the ledger popup naming the text in the hotkey setting rather than the key the panel actually listens for
- Fixed the hotkey setting accepting comma separated text like T,Y, which left the panel with no working hotkey at all

## 1.3.9

- Fixed observed mode rebuilding its market rankings on every tooltip and every inventory row, instead of once a game hour
- Entering a market now clears the stored rankings, so the panel and tooltips no longer serve answers from before you walked in
- Fixed the panel proposing routes for locked items that quick buy would refuse to buy
- The one line trade summary now names the six goods worth the most denars, not whichever came first in the list
- The startup log no longer claims MCM was registered when the companion file was from a different version
- Fixed an empty or cut off item list setting throwing an error and silently stopping a whole trade pass

## 1.3.8

- Fixed Keep food (days of supply) not covering livestock, so a herder could leave town with the whole herd sold and nothing to eat
- Fixed quick buy buying goods you had locked in the inventory
- Fixed Suppress vanilla trade-rumor lines still hiding the game's own hints when TradeLord had no prices to show in their place
- Quick buy now stops looking once the budget is spent, instead of pricing the rest of the shelf first

## 1.3.6

- Fixed quick buy buying goods quick sell would never sell, such as smithing materials, which then sat in the cargo forever
- Fixed Suppress vanilla trade-rumor lines leaving you with no prices at all when TradeLord's tooltip section was off
- Fixed simulation mode writing its per item buy caps back to the visit record
- The cargo marker now values only what quick sell would actually put on the counter, not locked items, never sell entries and reserved food
- Fixed the panel not giving your keyboard and mouse back when it closed, which could leave the map unresponsive after an encounter
- A trade pass now reports itself in one line instead of eight
- Protect smithing materials now ships off, since it governs buying as well as selling

## 1.3.5

- Fixed battle loot, companion transfers and stash moves being recorded as purchases at full market price
- Fixed the per visit trade counters carrying over into the next campaign you loaded in the same session
- Entering a market now takes prices once a game hour instead of three times an entry
- The market scan now builds its list of markets in reach once a game hour and shares it
- Fixed a sale that paid no gold still handing the goods over and draining the cost record
- Fixed turning off Detailed trade summary also stopping the full item list reaching the log, which its own description promises
- The log now writes the version banner first
- The panel no longer proposes routes for goods on your never sell list
- A single failed panel setup no longer disables the panel for the rest of the session
- Looking up the distance between two towns no longer builds a throwaway label each time
- Fixed the panel hotkey firing while the escape menu was open
- The cargo marker now refreshes on every settlement entry, not only when entry automation is switched on
- The travel distances are now cleared with the campaign, like everything else
- Quick-sell option in town menu now explains that it also hides the quick trade entry

## 1.3.4

- Fixed the per item buying caps starting again on every quick buy click, so clicking twice bought twice the cap
- Simulation mode now previews against whatever the caps have left and puts them back where it found them
- The village last unit rule now measures against the stock left on this pass rather than the shelf you walked in on

## 1.3.3

- Fixed the panel's legend line being far too long for its row, so half of it was invisible, including the note explaining the Profit column
- Fixed the panel's no routes message being cut off, so the advice a new player needs was hidden

## 1.3.2

- Fixed smithing protection silently switching off in the second campaign of a session
- Fixed the food reserve being kept for each kind of food instead of in total, which held roughly five times as much food as the setting said
- Fixed Exclude hostile markets doing nothing when turned off, because trading with hostile towns was blocked either way
- Fixed profit and Trade XP on livestock you had bought being reported at the full sale price instead of the margin
- Fixed a purchase that moved no gold still being written to the cost record, which permanently dragged that good's cost basis towards zero
- Fixed the panel only being able to unpin the most recent town it pinned, stranding every earlier pin on the map
- Fixed the daily cargo marker removing a marker you had pinned by hand
- Fixed simulation mode ignoring the rule that stops it selling a good and buying it straight back at the same counter
- Fixed simulation mode ignoring carry weight, so it reported buying more than the party could hold
- Observed mode now looks settlements up directly instead of scanning every settlement on the map for every tooltip row
- Looking up a price no longer builds a throwaway label each time
- Leaving a campaign no longer keeps the previous campaign's settlements, parties and prices in memory
- The map panel is rebuilt whenever the map screen is replaced, and logs itself once a session
- The never sell, always sell and never buy lists now match item ids whatever the capitalisation
- The duplicated market settling check is one now, and an unused piece of the source is gone

## 1.3.1

- Automatic passes on entering a town are silent when nothing traded, instead of reporting bought 0 items for 0 denars
- Observed mode now respects the trade with villages setting exactly as live mode does
- The panel hotkey is read once instead of being read again every frame
- Dead code and every source comment are gone

## 1.3.0

- Grain is no longer bought out of the box, because it is heavy and low margin, and a never buy list is added alongside it
- Livestock now trades both ways out of the box, and a purchase can never push your party into the herd speed penalty
- The settings now ship trader ready, with auto sell and auto buy on and a gold reserve of 100
- Quick buy never takes a village's last unit of anything, so the game's own buy products option always has stock to show
- The map button now reads TradeLord

## 1.2.0

- Fixed the map button catching your mouse where you could not see it, leaving a permanent forbidden cursor on the world map
- Trade summaries now name the goods, for example Sold 8 Olives for 240 denars
- Added auto buy on entry, and auto sell and auto buy now sit together in the settings
- Routes must now clear your minimum profit margin after the resale safety factor, so razor thin routes are no longer listed

## 1.1.0

- Added quick trade, one menu option that sells and then buys in a single pass
- Added livestock selling, off out of the box, and mounts and pack animals are never sold
- Added a TradeLord button on the right edge of the campaign map that opens the ledger panel
- Added a workshop tracker and a caravan traffic column to the panel
- Observed mode now records the horses and livestock a shelf actually holds, so animal tooltips work without live prices
- Fixed three things from the 1.0 review, the stored prices, the panel's own pins, and a number typed as the panel hotkey

## 1.0.0

- First release, with a price ledger in your save, best prices in item tooltips, a route panel, and quick sell and quick buy in town

---

The versions below are the earlier test builds, from the two repositories this one replaced. They were all numbered 1.0 at the time, and the numbers here were given to them afterwards to put them in order.

## 0.916Alpha

- The download now unpacks straight into the game folder, the layout mod managers expect

## 0.915Alpha

- Clicking a town in the ledger panel now pins a map marker on it, and clicking again takes it off
- The buy cap per item now starts at 32 instead of 50
- The spend per visit now starts at 1000 denars instead of no limit at all

## 0.914Alpha

- Added the first changelog, with an entry for every release so far

## 0.913Alpha

- Travel days now follow real routes instead of straight lines, so a town across a sea no longer reads as a short trip
- Travel times are now kept, so tooltips stay quick to hover

## 0.912Alpha

- Added travel ceilings, so a market more than three days away, or a village more than one, is no longer offered
- The town and village travel ceilings can be turned off or changed in the settings
- When two markets tie on price, the nearer one now ranks first
- An empty list now names the ceiling that emptied it

## 0.911Alpha

- Verdict lines now use a star the game's font can draw

## 0.909Alpha

- Fixed every colour in the panel being ignored

## 0.908Alpha

- Fixed the panel rendering upside down, with the title at the bottom and the worst routes first
- Column headers are now gold and underlined, so they never read as an entry
- The profit per day cell now carries a green to orange gradient across the visible list
- The panel's Best column is now called Profit per day

## 0.907Alpha

- Route proposals are now capped by the sell town's own gold, so a bulk run no longer promises profit the buyer cannot pay

## 0.906Alpha

- The mod now refuses to touch MCM unless the whole stack is installed, and names the missing piece
- Consult the TradeLord ledger in the town menu now opens the map panel

## 0.905Alpha

- Added the ledger as a panel on the campaign map, opened by hotkey, with sortable routes and clickable towns
- Item tooltips now list the top five buy and sell markets, with profit, stock and travel days
- The route popup now says its day counts are measured from where your party is
- The panel's artwork now ships inside the download

## 0.904Alpha

- The XP line now says its number is profit in denars, not raw XP

## 0.903Alpha

- Fixed the route report telling anyone whose gold was below the reserve that there were no profitable routes
- Tooltips now use the game's own coin icon instead of a bare d
- Tooltips now spell out stock, denars and days
- The startup log now reads the game version from the game itself, instead of trusting the number stamped on its files

## 0.902Alpha

- Fixed the mod refusing to load at all on any install without MCM
- The settings menu now lives in its own file, loaded only when MCM is there
- The launcher's version warning is gone
- Harmony is matched to the version the game's own Harmony module ships

## 0.901Alpha

- Added a guard that stops a trade if gold ever moves the wrong way

## 0.900Alpha

- First test build, with a price ledger in your save, best prices in item tooltips, and quick sell and quick buy in town
