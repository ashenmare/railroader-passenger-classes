# Passenger Classes

**Nexus Mods** https://www.nexusmods.com/railroader/mods/2412

This is the source of Passenger Classes 0.5.5. The ready-made zip is on the Nexus page.

Built for Railroader 0.6.3.

## Install
Unzip into your Railroader Mods folder, turn on "Allow DLL Mods" (Preferences > Features > Experimental), restart, then tick Passenger Classes in
Manage Mods. Without "Allow DLL Mods" the mod does not load and the first-class and sleeper cars come in as plain cars with no classes.

Every passenger car gets a class, from coach to parlor (first class), sleeper, lounge or baggage, and observation cars get the whole-train fare
bonus. It works for the stock cars, the first-class and sleeper twins this mod includes, and car packs by other authors. Coaches and
baggage cars of any pack brake like the stock coaches. Every player in multiplayer needs it, because it adds car definitions.

## Replaces first class
Passenger Classes includes everything First Class did, under the same car ids, so cars in your saves keep working. The two mods cannot
run together: with First Class ticked, the game leaves Passenger Classes off and says so in Manage Mods. To switch:
1. Untick First Class and tick Passenger Classes. Do not delete First Class's folder yet.
2. Load your save. If First Class is still installed you see one prompt, "This Save Uses Different Mods". Choose "Keep My Current Mods".
   ("Use This Save's Mods" is safe here too, but puts First Class back.)
3. If you already deleted First Class's folder you see two prompts: "Mod Not Available", where you choose "Load Without It", then "This Save
   Uses Different Mods", where you must choose "Keep My Current Mods". "Use This Save's Mods" there turns Passenger Classes off, and the
   first-class and sleeper cars are dropped when the save loads and gone at the next save.
4. Save once. From then on the save knows Passenger Classes and the prompts stop. Now you can delete First Class's folder.
Your First Class settings are copied over the first time Passenger Classes loads, if it has none of its own yet.
These prompts are described from the game's code and have not been played yet.
A parlor boards only the first-class share of a crowd (15%), so one that is new to you can run part empty. PPL and PPO cars from car packs
are parlors by default. To make one a coach, turn on "Change car classes" in the settings and right-click it.

HOW A CAR GETS ITS CLASS (the first that says something wins, one field at a time)
1. Your own choice for the car's model: turn on "Change car classes (right-click menu)" in the settings to set classes, and turn it off when you're done (off, the class entries are gone, but classes you set keep working), then right-click a car. The menu's first line says what the car is now ("Parlor (first class), observation", with ", your choice" added when you set it). Then "Make it a coach" (or parlor, sleeper, lounge, baggage car), "Turn observation on" or "off",
   "Take its class off" to take a model's class away, and "Back to its default" to undo your choice. It applies to every car of that model and is
   saved in choices.json in the mod's folder. In multiplayer the host's choices decide, and only the host sees these entries.
2. The car pack's own PassengerClasses.json (see FOR CAR MODELLERS), unless you switch "Read class files from car packs" off.
3. The built-in table: the stock coaches are coaches. The First Class twins are parlors and the sleeper twin a sleeper. Type PBO, PO and
   PPO are observation cars. PPL and PPO are parlors. Types starting CB, and exactly BE, BM or BH, are baggage cars.
4. A car with a passenger slot is a coach. Anything else has no class.

## What each class does
- Coach: nothing special. The game's own boarding, and its fare unless you change it (COACH FARE below).
- Parlor (first class): 15% of each crowd (a setting) wants first class. They board a parlor car before anyone and pay 200% of the fare
  (a setting). A parlor takes only its own riders: it runs part empty by design, and it is not a bigger coach. The seats are the car's
  own. The twins have 70% of the stock car's seats and cost 120% (settings change the price live, the seats are in the car).
- Sleeper: 6% of each crowd (a setting) on trips of at least 30 miles (a setting) wants a sleeper. A sleeper car takes only them,
  and they pay 350% (a setting). A sleeper rider with no berth takes a parlor seat, else a coach. The twin has 35 berths.
- Observation: an observation car at either end of the train, with its platform end free, raises every fare in the train by 20% (a
  setting, the game's own figure). The game only did this for the exact type PBO. The platform end is the end that is not the car's F
  end, the game's own rule. A pack file can say a model has it the other way.
- Lounge: a lounge car (type DLC, and the tavern-observation type PO, by default) in a train gives the riders who change trains off it more
  patience: the game drops a rider who waits to transfer more than 4 hours after boarding, and these wait 1 hour longer (a setting). It moves
  the time the game reads, so it adds to Patient Passengers' and Station Upgrades' own extra time. Off by default ("Lounge cars" in the settings).
- Baggage: see below. Off by default ("Riders bring baggage" in the settings).

MIXED CARS: COACH-PARLOR AND SLEEPER-PARLOR
Two more cars in the Equipment window: a "(Coach-Parlor)" version of each stock coach, and a "Palace Car (Sleeper-Parlor)". One car holds two classes. The Coach-Parlor
has a parlor section and a coach section; the Sleeper-Parlor a sleeper section and a parlor section. They are bought, not refitted. Railroads ran such combination cars on
branch lines: a short local cannot fill a whole parlor (15% of a crowd wants first class, so a parlor runs part empty by design), so one car carried a parlor end and a coach end.
- Seats. The total is in the car, the same on every computer: a Coach-Parlor has 90% of the stock car's seats (a third of the car at the first-class twin's 70% and two thirds
  at a coach's 100%): 54 on the open platform coach (stock 60), 75 on the steel coach (84), 45 on the heavyweight coach (50), 22 on the observation car (25). The Sleeper-Parlor
  has 35, the Palace Car's 70% (the first-class twin and the sleeper twin are both 70% of that body). The Equipment window shows the whole car's seats; it has no description line
  for cars, so the name says what the car is.
- The split is a setting, on the host's computer only. "Coach-Parlor car: parlor section" is 33% of the seats (18 of 54, 25 of 75, 15 of 45, 7 of 22), "Sleeper-Parlor car: parlor
  section" is 50% (18 parlor seats and 17 berths). The sections are rounded to the nearest seat and each keeps at least one. Changing it moves the split of cars already running; it never
  changes the total.
- Boarding is each section's own class rule. The parlor section takes first-class riders before anyone, as a parlor car does, and takes only them (and sleeper riders no berth is held
  for). The coach section boards like a coach, and holds back what the parlor seats anywhere at the stop are waiting for. The sleeper section takes only sleeper riders. A section is full
  at its own size even when the car has seats left in the other. The riders of the stop being left count as getting off.
- Fares go by the section a rider sat in: first-class riders pay the first-class fare, coach riders the coach fare, sleeper riders the sleeper fare, with the heat, the observation bonus,
  the baggage allowance and the breakdown line working on each rider's own class. Heat uses each class's own figures. The Fare line in the car window names both classes
  ("First class +100%, coach") and shows the parlor section's heat figure.
- Price is the stock car's at the blend of its two classes' prices by the split: 107% for the Coach-Parlor and 130% for the Sleeper-Parlor at the defaults (it follows the first-class
  and sleeper price settings, and the split setting). Refit does not offer the mixed cars. They are not in a class menu list: choosing a class for their model in the right-click menu
  makes every car of it a plain car of that class, with the seats it has.
- The mod keeps its own note of which section each rider boarded in, since the game keeps no class for a rider. The note is saved with the car (one short line in the car's own save
  data, about 70 bytes for a full car and under 1 KB on the stock map), so after loading a save riders aboard still pay the class they boarded as. The game's own passenger count is the truth: if the note is
  missing, unreadable, or holds more or fewer riders than are aboard, the riders it does not cover count as the lower fare (a Coach-Parlor's coach, a Sleeper-Parlor's
  parlor) until they get off, so a rider the note does not cover is never charged the higher fare. The note is trusted for the riders it names. If the car ran for a while without the mod's boarding rule (the mod left out for a session, the model made a plain class and put back, or the rule stood down after an error), riders who boarded then between the same two stations as a saved parlor or sleeper run pay that class. That is more money for you, never less. Only the host reads and writes it. Removing the mod leaves the line in the car, unused. Riders who leave a car by a transfer take their place in
  the note with the oldest riders of their trip. In the feed a mixed car's class is parlor, with `mixed`, `parlorSeats`, `parlorSeatsUsed`, `otherClass`, `otherSeats` and `otherSeatsUsed`
  added (FEEDS.md); the first-class feed gets no new keys.
- Every player in multiplayer needs it (it adds car definitions). The host decides boarding, fares and the split. Remove the mod only after selling the mixed cars, as for the twins.
- Not seen in the game yet: the cars in the Equipment window, the two sections filling and paying, and the Fare line's words.

## Coach fare
Three settings own the coach fare, the one every other class is a percent of. The game's is $1 up to 2 miles, rising in a straight line to $8 at 50 miles, then $8
for any trip longer. Here: "Coach fare, short trips ($)" is the fare up to 2 miles (default 1), "Coach fare, each mile past 2 (cents a mile)" is the rise (default 7/48 of a dollar, 14.6 cents; the screen shows and takes cents, the file keeps dollars: farePerMile 0.145833),
and "Coach fare, most ($)" holds the fare down (default 8). The cap is a slider from $1 up, and its last stop is Unlimited, where long trips keep earning by the mile.
The fare is Round(short-trip fare + rate x miles past 2), held to the cap, in whole dollars, rounded as the game does (a half goes to the even dollar: 4.5 is 4, 5.5 is 6).
With the defaults it is the game's own number for every distance (checked against the game's own formula over a dense range). A rate that shows as 14.6 cents counts as the default (typed 14.6 is the exact 7/48, and 0.145833 in the file is read as it), so
saving the settings screen does not move any fare. The slider's handle says Unlimited at its last stop and the dollars below it. Unlimited is saved as 51 (a larger saved value reads as Unlimited too). A cap below the short-trip fare
caps that too. The first-class and sleeper percents, the observation bonus and the cold-weather effect work on the set fare exactly as before, and the payment, the fare breakdown line and the feed's
day figures show it. The feed's settings carry fareBase, farePerMile and fareCap (null when Unlimited). The Fare line names percents, not dollars, so it needs no change.
Baggage allowances still go by the game's own $1 to $8 distance bands (the same trip lengths as before), whatever the dollars come to, and so does the sleeper distance rule.
Only the host works fares, so the host's three settings decide in multiplayer. The difference is added to the game's own pending fare for each rider as they get off; if it ever fails
three times, the settings stand down until the next load and the game's own fare is paid. Only the game can show the three rows on the settings screen, and the slider's value text.

## Steam heat and cold-weather fares
"Steam heat" in the settings (on by default) switches the whole feature. Off, there is no heat line on a car and no heat effect on fares, with or without
Realistic Steam and Fuel Use.
With Realistic Steam and Fuel Use and its passenger heat on, the engine supplies the steam and that mod charges the coal and water, and the weather moves
what a car earns. In the cold an unheated car earns less: a coach 25% less, a parlor 30% less, a sleeper 40% less. A heated car earns a little more on a
bitter night: a coach 4%, a parlor 6%, a sleeper 10%. The size grows with the cold, from nothing at 60 F and above to the full figure at 20 F and below,
in a straight line between. When that mod reports the car's inside temperature, the effect slides with it instead, with a buffer: 70 F inside and warmer gives the full
bonus, the bonus slides down in a straight line to nothing at 62 F, nothing is cut down to there, and below 62 F the cut slides to its full figure at 50 F and colder
(a coach at 66 F is +2%, at 56 F -12.5%, at 50 F -25%, with the bitter-night outside scale and the setting on top). Railroads held cars at about 70 F and a car a few degrees
under was no complaint (the 62 F and 50 F corners are a judgement). The fare goes by the AVERAGE over each rider's ride, boarding to getting off, not by the temperature at the stop:
a car that warms from 45 F to 70 F on the way pays by how long it was cold, and a rider who boarded a cold car that stayed warm after the first stretch is not cut for it.
Passenger Classes writes the car's comfort figure down when riders board (the game does not say when a rider got on the car) and reads it again as they get off. A rider
who boarded before the game was loaded has no such note and is worked at the temperature at the stop. The Fare line on a car's window shows the temperature now. A car with no reading keeps the heated or unheated figures above. Baggage cars pay no fare, so nothing changes for them. The percent is of the car's whole fare, the game's fare plus the parlor
or sleeper extra, and it is worked on each rider's fare and paid in the game's own payment for the stop, once, with the extra. The figures are a design
choice, not a measured rule. Heat was part of the ticket and a car left cold was the failure riders complained of. At 14 F a sleeper that is not heated
earns 40% less and a heated one 10% more. "Cold-weather fares" in the settings scales both effects (100 as set, 0 turns the fare effect off).
Without Realistic Steam and Fuel Use, every passenger car is simply heated in the cold months, November to March by the game's calendar (a design choice),
at no cost, with no engine or steam needed, and no fare is cut. The car's row in the feed says "Heated" then and no fare moves (there is no air reading
without that mod, so there is no bonus either). With that mod installed but its passenger heat off, or its answer not readable, the same applies: the
cars are heated for nothing and fares are not cut, because a missing provider is never taken out of fares. If you turn that mod's own passenger heat to
Auto, it follows this Steam heat setting: with Steam heat off here, that mod does not heat or charge for steam either (it notices within a minute). Its On and Off are your word and are not changed by this setting.
A car's row in the feed says "cold car, fares -25%" or "heated, +4%" while the real heat's effect applies. Only the host's computer works fares, so only
it needs the heat feed. Only the game can show how it looks in the car lists that read the feed.

## Fare line and payment breakdown
Two readouts, each its own setting and on by default. Neither changes any fare or payment.
"Fare line in the car window": the Passenger tab of a passenger car's window starts with a Fare row: the car's class and its extra over the coach fare, the
heat effect when one applies, and the observation bonus when its train has one. For example "Sleeper +250%, heated +10%". The other words are "Coach", "First
class +100%", "cold car -25%" and "Heated" (heated at no cost, without Realistic Steam and Fuel Use's heat). With an inside temperature it reads "60 F inside +2%" or "42 F inside -24%". A car the mod gives no class has no row. Only the
host sees it: the fare settings, the classes and the heat are the host's, so a joined client has the game's own window.
"Fare breakdown when a stop pays": a second console line follows the game's own, for example "Sylva: $120 (coach $34, first $52, sleeper $25, heat +$9)".
First and sleeper include their extra, heat is the cold-weather change (a minus for a cold car), bags is the excess baggage fee, and the observation bonus is
inside the class figures. The whole dollars add up to what the game paid. Nothing is said when the parts cannot account for the payment. Each line is also written to Player.log, as the game's own is.
Not seen in the game yet: how either looks, and a second player's view.

## The station window
On the host, the Passengers tab of the station agent window (click the depot) reads Count, First, Sleeper, Destination, Longest Wait. First and Sleeper
are the riders who want first class and a sleeper, parts of Count, from the same count the feed's station rows carry. Longest Wait is the game's own
(riders who changed trains here only, a stop of its own riders reads N/A). With two or more destinations a bold Total row closes the list.
With both shares at 0, on a client (the count is the host's), or on a game version whose window differs from 0.6.3's, you get the game's own table.
Station Upgrades' section stays under it. Not seen in the game yet: whether the columns fit the window.

## Seats when you change a class
Right-clicking a model into a class asks first ("Make every ... a sleeper? 42 berths each. 6 on your railroad.") because it changes every car of
that model. A coach made a parlor keeps 70% of its seats (a setting, the same as the First Class twins), and one made a sleeper 50% of them as
berths (a setting): an 84-seat coach made a sleeper has 42 berths. The change is made in the car's definition, so the boarding, the hover text
(30/42), the car inspector, Tag Loads and the Industry Inspector all show it. Cars built as a parlor or a sleeper (the twins, a pack's parlor
cars) keep their own seats, and a pack whose file gives `seats` for a car in its class has those. "default" puts the seats back. A class chosen in an earlier build re-seats its model the next time a world loads (one line in the log says so). Riders already
aboard stay aboard. In multiplayer every player needs the same choices, since the seats are in each computer's own definitions.

## Refit
Turn a coach you own into its first-class or sleeper twin, or a twin back into a coach, without selling it. Stand the car on a repair
track, right-click it and pick "Refit as first class", "Refit as sleeper" (the Palace Car) or "Refit back to coach". The game asks first,
with the price. The car keeps its number, its place in the train, its paint, its condition and its miles. Only the host has these entries.
- The car must be yours, empty, and standing still with the train it is coupled to. A car on an open Used Equipment lease can't be refitted. Once the lease is paid off it can (with Used Equipment 0.6.3 or later).
- The price is what the first-class or sleeper car costs over the coach, plus labor: 10% of the first-class or sleeper car's price, at
  least $250 (two settings). Back to a coach costs the labor only, and nothing is paid back. At the default prices: open platform coach
  $1,424, Osgood-Bradley coach $2,064, Palace Car $2,192 (as a sleeper $3,699), Palace Observation $2,512.
- It is one Equipment line in the ledger.
- A camera following the car lets go of it.
- Livery Loader decals placed on the coach model don't follow the car to its twin.
- If the game can't build the new car, the old one is put back and nothing is charged. The log says why.
- On a game version where a refit can't work, these entries are missing and the log says so once. The rest of the mod is unaffected.
- Played alone, not yet with a second player. In multiplayer every player should see the car change and stay coupled.

## Brakes
The game gives a car 0.9 of its empty weight as nominal braking only when its type code starts with PB or CB, and 0.7 for every other
type, so most car packs brake a fifth weaker than the stock coaches. Passenger Classes gives every car with a passenger slot, and every
car with a class, the coach figure, in the car and in the Auto Engineer's stopping plan. Locomotives and tenders are untouched. A class
you choose from the menu applies to the cars already on your track.

## The stock baggage car
The C-44-C-425B Baggage Car is listed at $0 in the game, so it cannot be bought. It costs $3,500 here, a little under the cheapest coach
because it has no seats. Its type already brakes like a coach. A price the game or another mod gives it is left alone. With baggage on it
holds 40,000 lb of bags (the game's own slot for it is a mail load nothing uses).

BAGGAGE (off by default)
The shop lists the stock baggage car's capacity as 1,000: that is the game's unused mail slot. This mod gives it 40,000 lb of baggage room.
Riders bring checked bags by the fare band of their trip (the game's $1 to $8 distance bands, whatever the coach fare settings pay) and the class of the car they sit in:
    fare        coach     first class   sleeper
    $1 and $2   none      none          none
    $3 to $5    25 lb     50 lb         100 lb
    $6 to $8    50 lb     100 lb        200 lb
1 rider in 5 (a setting) brings double: on average each rider also brings 20% of their allowance as excess, which pays $2 per 100 lb (a
setting) with the fare. Every car carries its own riders' normal bags in its racks: coach 30 lb a seat, parlor 60 lb a seat, sleeper 120 lb a berth
(three settings, a lounge car uses the coach figure). Each passenger car also has a small luggage area (500 lb, a setting) for its own riders' bags
past the racks: the normal ones first, then the excess. The area is the car's own: it is not shared along the train. What is left past a car's
racks and area needs baggage room somewhere in the train: a baggage car, a combine's baggage end (the stock-style 12,000 lb), any car whose pack gives
it a baggage slot of pounds (a baggage-express car's 40,000 lb), or the baggage figure in a pack's file. A rider whose bags don't fit waits on the
platform for the next train, where they were in the crowd, with the age they had. The excess bags that don't fit their car's area ride in whatever
room is left after the normal bags, and pay the fee in that proportion. The excess that fits the area always rides and pays. Those riders are not
turned away for it.
So an all-coach local needs no baggage car, and neither does a first-class car on a $3 to $5 trip: a 56-seat parlor with 56 riders at 50 lb has 2,800 lb of bags, and its racks
hold 56 x 60 = 3,360. Long runs and sleepers still want a baggage car or a combine. Worked example, cars full, defaults:
- Short run ($3 to $5): an 80-seat coach has 80 x 25 = 2,000 lb of bags in racks of 2,400, and its 400 lb of excess fits the 500 lb area:
  it needs nothing from a baggage car. A 56-seat parlor has 2,800 lb in racks of 3,360, and 560 lb of excess: the area takes 500, 60 lb is
  left for a baggage room.
- Long run ($6 to $8): the coach has 4,000 lb against racks of 2,400 and an area of 500, so 1,100 lb of normal bags and 800 lb of excess need
  baggage room. A parlor of 56 (5,600 lb, racks 3,360): 1,740 lb of normal bags and 1,120 of excess. A sleeper of 22 berths (4,400 lb, racks
  2,640): 1,260 lb of normal bags and 880 of excess. One parlor, one sleeper and three coaches need 6,300 lb of normal bags and 4,400 of excess
  in a baggage room, 10,700 lb: one 12,000 lb combine is enough. With none, a long-run coach boards 58 riders (2,900 lb at 50 lb each).
The bags are counted from the riders aboard each time a car is served, as averages. Nothing is saved, and the game's own dropping of expired
riders is counted from the next service. Bags follow the class of the car a rider is in, not the class they wanted.

## Pack author bonuses
Some car packs give their coaches a bonus. The pack "ASLW Heavyweight Coaches" is one. The bonus is a part of kind PassengerBonus on the car, and the
game does not know that kind. The game refuses a whole pack that has a part it does not know, so without a mod that teaches it the kind, every car of
such a pack is missing. Passenger Classes teaches the game the kind, so "ASLW Heavyweight Coaches" loads and works with Passenger Classes and no other
mod. Legos Better Passenger works beside this mod (see the next section).
Restart the game after you change the mod list.
"Use pack author bonuses" in the settings (on by default) decides whether the bonuses apply. Off, the cars still load and the bonuses do nothing.
Only the host works fares and waiting, so the host's setting decides in multiplayer. A joined client's own setting changes no money.
- A part says what it gives, to whom, and when. What it gives is a fare multiplier or extra hours of waiting. It applies to the whole train the car is
  coupled in, or to the riders of that car only. It can ask that the train has a number of cars, that it has a number of cars of this car's type, that
  the game clock is inside some hours of the day, or that the trip is a number of miles. All of what it asks must hold.
- How fares combine. A rider's fare is the coach fare for the miles times (the observation bonus plus the pack bonuses that apply). Bonuses add to each
  other and to the observation bonus, they do not multiply each other. A part's amount counts as the amount minus 1, so 1.2 adds 0.2 and 0.9 takes off 0.1.
  The first-class and sleeper extras are taken on that fare, as they are on the observation bonus. The only limit is that the multiplier is never below 0.
  Worked example: a coach rider on a trip of 50 miles or more has a $8 fare. The train has an observation car at its end (1.2), one coach with a part of
  1.2 for the whole train and another with a part of 1.05 for the whole train. The multiplier is 1.2 + 0.2 + 0.05 = 1.45, so the rider pays $8 x 1.45 =
  $11.60. A first-class car's riders in the same train, at the default 200%, pay that $11.60 plus the same again.
- Extra hours of waiting go to the riders aboard. The game drops a group of riders aboard a car once they have been aboard for more than 4 hours. For a car
  to which extra hours apply, this mod slows that clock, so its riders give up after 4 hours plus the extra instead. With 2 extra hours a group that boards at
  8 o'clock is dropped just after 14 o'clock and not just after 12. A sleep, a time skip or the time command gives no extra, so riders who boarded before one
  are dropped as the game drops them. Riders waiting on a platform to change trains get nothing from this. They are not aboard, and the lounge rule is its
  own, older feature. If Patient Passengers is installed too, its credit for the miles run adds on top of this, because both only move the time forward.
  No wait is moved past now. Only the host does this. The feed's packExtraHours says how many extra hours a car's riders have now.
- Not served. A part that multiplies the riders' waiting time does nothing here, this mod has no rule for it. A part with a requirement on the hours the rider
  has been aboard does nothing either, since the game does not give the fare the time a rider boarded. A part this mod cannot read (a number that is not a
  number, an unknown kind, a bad requirement) does nothing and the car still loads. Each car with such a part gets one line in the game's log that says so.
- Only the game shows whether the bonuses are what the pack's author meant. Seen in the game (debug logs of 12-15, ASLW Heavyweight Coaches): the pack's parts read, a payment with a bonus in it, and extra waiting hours added. Not seen: the setting turned off.

## Legos better passenger
Legos Better Passenger (legotrainman) replaces one step of the game's boarding: its patch on PassengerStop.LoadOne sends the game's one call to the private
AllocateWaitingPassengersForDestinations to its own static copy of it. The boarding rules of Passenger Classes (the class shares, the seats held back for
first class and sleeper riders, the sections of the Coach-Parlor and Sleeper-Parlor cars, the day book and fare bookkeeping that follows a boarding) hook that
private method, so up to 0.5.4 they never ran with Legos loaded.
From 0.5.5 the mod looks for Legos' copy (LegosBetterPassenger.PassengerStopLoadOnePatch.AllocateWaitingPassengersForDestinations) and puts the same hooks on it.
The hooks go on once and stay until the game restarts, like the others. The game's log says which step the rules run on, once a load.
- The copy is found by its class and method name, and its parameters are checked first (the stop, the room, the destinations, three out values, the car). The
  Legos 1.0.3 dll has exactly these. If a Legos version has another shape, or the class can't be found, the boarding rules stay off, the log says so once, and
  fares, seats and menus go on. The game's own boarding then runs, with Legos' baggage.
- Baggage riders are off while Legos is loaded, whatever the setting says, since Legos does baggage itself and both would stack. The log says so once when the
  setting was on. The setting itself is left as it is.
- Legos reads the PassengerBonus parts itself. "Use pack author bonuses" and the pack hours do nothing while it is loaded, and this mod does not register the kind.
- The day book's hook on expiring riders now runs ahead of other mods' hooks on that method, so Legos' expiry hook (which skips the game's own method) does not
  keep the day book from counting.
- The Auto Engineer's hold at a stop asks the same rule beside Legos as without it.
- Seen in the game (12-17, Legos 1.0.3 with Library of Stuff 1.0.0, on a copy of a running railroad): the log names Legos' step, riders board coaches inside
  it with the first-class seats held back, parlor riders pay the parlor fare, and the stop's breakdown line is posted. Without Legos the same copy boards on
  the game's step and the mod reads the PassengerBonus parts itself.
- Not seen in the game yet: sleeper cars and the Coach-Parlor and Sleeper-Parlor sections beside Legos, the baggage setting on beside Legos, Legos ticked
  in the middle of a world (the rules start at the next world load), the expiring-riders hook, and the Auto Engineer's hold at a stop.

## For car modellers
Put a file named PassengerClasses.json beside your pack's Definitions.json. Never put anything for this mod inside Definitions.json: a
component the game does not know rejects the whole pack for players without the mod.

  { "format": 1,
    "cars": {
      "yourpack/ppo70": { "class": "parlor", "observation": true },
      "yourpack/be60":  { "class": "baggage", "baggage": 600 }
    } }

class: coach, parlor, sleeper, lounge or baggage. observation: true or false. platformAtOtherEnd: true if the platform is at the car's
F end. seats: the seats the car has as a parlor or a sleeper (wins over the share a coach keeps when the player converts it). baggage: pounds of bags the car's baggage compartment holds, on top of the seat racks, with baggage on this is the car's room (replacing a baggage slot's figure). Also read and kept, not used yet:
farePercent, and from the older CustomBonus component by the same names, bonusAmount, minNumOfCars, maxNumOfCars, startHour, endHour,
minimumOfCartype and maximumOfCartype.
Any "format" number is read the same way. Keys and class words this version does not know are ignored. A file that is not valid JSON is
skipped, with one line in the log. Most packs need no file: the type codes above are recognized, and players can fix a model with the
right-click menu (once "Change car classes" is on). Only cars of the pack the file sits in are read from it.

SETTINGS (Preferences > Mods, all take effect at once except the seats)
The coach fare: short trips, each mile past 2, and the most (Unlimited at the top).
Change car classes (right-click menu). Refit labor and its minimum. First-class riders, fare and car price. The share of its seats a coach keeps made a parlor or a sleeper. Sleeper riders, fare, car price and shortest trip. The observation bonus. Reading pack files. The
Use pack author bonuses. Steam heat and Cold-weather fares. The Fare line and the fare breakdown switches. Lounge switch and its extra hours. The baggage switch, the bags by fare and class, the share bringing double, the fee, the racks by class and the luggage area. Also "Debug log (for bug reports)" (see DEBUG LOG).

## Debug log
The "Debug log (for bug reports)" setting is one switch for every ashenmare mod that has it: turn it on in any of them and
it is on in all, now, and it stays on after a restart until you turn it off. While it is on, the mods write one file per
game session, Documents\Railroader\Logs\ashenmare-debug-<date>-<time>.log (Linux/Proton: the same folder inside the
game's Proton prefix). To report a bug: turn it on, play until it happens, turn it off, and send the session's files (the newest ones). Each
line is a time, the mod, what it decided and the numbers it used: the class each car model got and why, who boarded and what
they paid, who was turned away and why, the observation bonus, a class change, the price and the brake figure a car was given,
which section of a Coach-Parlor or Sleeper-Parlor a rider boarded and paid in, and the note saved with such a car. The row
always shows the switch as it is now, and saving your other settings leaves it alone. It holds no chat, no player or company names, and
this mod's lines carry no home folder, account name, machine name, Steam id or address (a path is cut to what follows
Railroader). A file stops at 5 MB and the next one starts. Files older than 7 days go, and the oldest go once they pass 100 MB together. With the setting off nothing is
written and nothing extra runs.

## The feed
Two feeds. "passenger-classes" lists each passenger and baggage car with its class, where the class came from, observation, seats and
seats used, and each station with the first-class and sleeper riders waiting and those who found no room or berth since the last train
pulled in. "first-class" is First Class's own feed with the same keys and its four car columns, so readers written for it, such as the
Industry Inspector's Passengers tab, keep working. FEEDS.md has every key.
The feed's car rows say when the cold-weather fare applies (heatEffect). The "passenger-classes" feed also carries today's and yesterday's figures for Railroad Books: riders boarded by class, fares by part (the game's
fare, the first-class and sleeper extra, baggage fees), what the station was paid, and who was left behind and why, for the whole railroad, each
station and each train (named by its lead engine, the first locomotive from the A end). Only the host has them: nothing is saved, so they start
counting when a game loads and that day is marked partial, and a client's days read as unknown. A rider who wanted first class or a sleeper and rode
a lower class is counted, and still paid a fare: only the difference between the classes is lost. On a game version that lacks something the day
figures need they are off (the feed says "unavailable") and nothing else changes. Riders held back by baggage are counted once a day at the most held at a
station for a destination. They may still ride later. "Gave up" counts only riders the game drops from a platform that is not their own
(waiting more than 4 game hours), so riders who start at a station and wait there are never in it, and a zero there does not mean nobody gave up.
Fares are the unrounded sums. The game rounds each payment up, so the "paid" figure is the ledger's. A day holds at most 128 station rows and 64
train rows. The railroad's totals are always whole, and the day says when the rows ran out.

## Things worth knowing
- Which riders want which class is a count kept in memory for each station and destination. Nothing is saved. A loaded game starts again
  at the shares. A rider who changes trains joins that crowd like anyone else.
- The sleeper distance is measured from the station where a rider boards to their destination, not from where they began their journey: a
  rider changing trains on a short last leg of a long trip has no sleeper.
- The extra a premium rider pays is added to the game's own fare payment at the station, one ledger line a station.
- Boarding and fares run on the host. Braking and the Auto Engineer's plans are the game's physics as far as the code shows. Give every
  player the same settings and the same class choices.
- Only the game can show where an observation car's platform end is on a model. If the bonus does not appear with a car at the tail,
  turn the car around, or put platformAtOtherEnd in its file entry.
- Not tested in multiplayer.

## Changing mods in game
Unticking Passenger Classes in Manage Mods (or changing any mod) switches it off, but its hooks stay in the game until the game restarts. Taking them out while the game runs is what crashed it, so it never does. Restart the game for a clean unload.

## Removing it
Sell your first-class, sleeper, Coach-Parlor and Sleeper-Parlor cars first. A car whose definition is missing is dropped when the game loads and is gone after the next
save, with a message from the game. The rest of the save is unaffected. Class choices and settings stay in the mod's folder.

## Changes
0.5.5:
Added: works alongside Legos Better Passenger: the class boarding rules run inside its passenger step.
Added: the game's log says which passenger step the boarding rules run on.
Changed: baggage riders are off while Legos Better Passenger is loaded.
Changed: the day book's hook on expiring riders runs ahead of other mods' hooks on that method.
0.5.4:
Changed: the tooltip of "Use pack author bonuses" is one short sentence.
Changed: the README says Legos Better Passenger does not work beside this mod.
Changed: the log warning for three failed reads of pack parts says the feature stays off until the mod is loaded again.
0.5.3:
Changed: Passenger Classes' hooks now go on once and stay until the game restarts. A mod reload switches the mod off and on again and takes no hook off.
0.5.2:
Changed: after a refit, the neighbour cars' couplers and air hoses are put back in a step of their own.
0.5.1:
Changed: a refit removes the car, builds the new one and, only if that fails, puts the old one back, each in its own step.
0.5.0:
Added: the PassengerBonus car part kind, so car packs that carry it load with this mod alone.
Added: the setting Use pack author bonuses, on by default, which applies those parts as a fare multiplier and as extra waiting hours for the riders aboard.
Added: the debug log shows the pack bonus decision, each payment a bonus changed, and each car's parts.
Added: the feed says what this mod does with the kind.
0.4.3:
Added: Coach-Parlor cars, one car with a parlor section and a coach section.
Added: a Sleeper-Parlor Palace Car, with a sleeper section and a parlor section.
Added: each section boards and pays by its own class.
Added: two settings for how much of a mixed car is its parlor section.
Added: the debug log shows prices, brakes, the Auto Engineer's hold and the mixed cars' sections.
Added: the refit labor settings in the feed for other mods.
Fixed: saving your settings no longer turns the shared debug log off when this mod had no saved settings yet.
Fixed: settings are saved safely, so a crash can't lose them.
Fixed: a crash can no longer leave a broken debug switch file.
Fixed: a failure while drawing the station window's passenger table no longer blanks the tab.
Changed: updated the mod feed code.
0.3.0:
Added: the coach fare as three settings, the fare up to 2 miles, the rise a mile past that, and a cap with an Unlimited step. The defaults are the game's own fares.
0.2.0: First release.
Added: classes for every passenger car, set by the player, a pack file or the built-in table.
Added: the observation bonus for every observation car.
Added: coach brakes for every passenger and baggage car.
Added: sleeper riders on long trips only.
Added: lounge cars that give transferring riders more patience.
Added: riders' baggage with baggage-car room and an excess fee.
Added: the stock baggage car to the shop.
Added: today and yesterday figures to the feed for Railroad Books.
Added: First and Sleeper columns to the station window.
Added: refit of a coach to first class or a sleeper, and back.
Added: the First Class twins under their old ids.
Added: steam heat, where unheated cars earn less in the cold and heated cars a little more.
Added: a fare that follows the car's inside temperature over each rider's ride.
Added: Steam heat and Cold-weather fares settings.
Added: a Fare line to a passenger car's window.
Added: a console line with the fare by class and heat when a stop pays.

## Building

Needs the .NET SDK (8 or newer) and a Railroader install for the game's dlls. Point the build at the game's
Managed folder (`Railroader_Data/Managed`) with a property or an environment variable.

```
dotnet build PassengerClasses.csproj -c Release -p:ManagedPath="<game folder>/Railroader_Data/Managed"
```

or set `RAILROADER_MANAGED` to that folder once and run `dotnet build PassengerClasses.csproj -c Release`. The build stops with a
message if the folder is missing. NuGet brings in Harmony and the .NET Framework reference assemblies.

The output is `bin/Release/PassengerClasses.dll` and `bin/Release/0Harmony.dll`. To try it, put both and the `Scripts` folder beside `Info.json`
in a folder named `PassengerClasses` under `Documents/Railroader/Mods`, and turn on Allow DLL Mods in Preferences.

## License

MIT, see LICENSE.
The release zip includes Harmony (MIT), see THIRD-PARTY-NOTICES.txt.

Making a Railroader mod? Use our settings menu in yours: https://github.com/ashenmare/railroader-mod-settings
Made with AI assistance (Claude), every release reviewed and audited in game by a human.
