# ग्रामीण वातावरण Prototype — Setup

## Procedural layout
1. Unity में एक खाली GameObject बनाएँ: `RuralFieldPrototype`।
2. उस पर `RuralFieldPrototypeBuilder` component लगाएँ।
3. Play दबाएँ। Script placeholder ground, dirt road, पेड़, गाँव के घर और एक placeholder car बनाएगी।
4. यह blockout केवल scale और gameplay layout जाँचने के लिए है। ये final art assets नहीं हैं।

## Car trunk
1. Car model में trunk lid के pivot पर एक child Transform रखें।
2. `TrunkInteraction` को car root पर लगाएँ।
3. Trunk Lid field में pivot Transform assign करें।
4. UI button के OnClick में `ToggleTrunk()` जोड़ें।

## Kite bag
1. Kite bag prefab पर `KiteBagPickup` लगाएँ।
2. Player पर हाथ/पीठ के पास `CarrySocket` Transform बनाएँ।
3. Carry Socket assign करें।
4. Mobile pickup button को `TogglePickup()` से जोड़ें।

## अभी placeholder क्या है?
- Procedural field objects साधारण Unity primitives हैं, photorealistic rural assets नहीं।
- Car अभी केवल blockout है; driving, doors, seats और realistic trunk model अभी नहीं हैं।
- Kite bag pickup में inventory, hand animation और collision polish आगे जोड़े जाएँगे।
- कोई पूर्ण Unity scene या APK अभी commit नहीं हुआ है।
