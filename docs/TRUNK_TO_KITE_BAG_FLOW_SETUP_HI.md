# Trunk से Kite Bag निकालने का Setup

## इस milestone में
- Trunk अब `IsOpen` state देता है।
- Ignition reference assign होने पर Parking Brake लगे बिना trunk toggle नहीं होगा।
- KiteBagPickup में optional trunk dependency है: trunk खुला न हो तो bag pickup नहीं होगा।
- Bag उठाने पर Rigidbody temporarily kinematic होता है; छोड़ने पर physics वापस चालू होती है।

## Unity setup
1. TrunkInteraction में trunk lid pivot और CarIgnitionController assign करें।
2. Bag object को trunk के अंदर रखें; उसके Collider और जरूरत के अनुसार Rigidbody जोड़ें।
3. Player पर carry socket (खाली Transform) बनाएँ, जैसे हाथ/कंधे के सामने।
4. KiteBagPickup में Carry Socket और TrunkInteraction assign करें।
5. Mobile pickup button को `TogglePickup()` से जोड़ें।
6. Trunk button को `ToggleTrunk()` से जोड़ें।
7. Bag की जगह और rotation को model के अनुसार adjust करें।

## सीमाएँ
यह interaction prototype है। Bag grip animation, collision-aware placement, character hand IK और Unity scene wiring शामिल नहीं हैं। Unity compile और Android testing बाकी है।
