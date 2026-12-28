# पतंग की डोर, चरखी और पेच — Unity Setup

यह milestone तीन prototype scripts जोड़ता है:

- `KiteReelController`: डोर छोड़ना और वापस खींचना।
- `KiteStringTether`: हाथ/चरखी anchor और पतंग Rigidbody के बीच spring-जैसा तनाव।
- `KiteDuelController`: दूसरी पतंग के पास आने पर clash input से cut progress बनाना।

## Scene में जोड़ने का तरीका

1. Player के हाथ या चरखी की जगह एक खाली GameObject बनाकर `HandAnchor` नाम दें।
2. Player पर `KiteReelController` लगाएँ।
3. उड़ती पतंग पर Rigidbody और मौजूदा `KiteFlightController` रखें।
4. पतंग पर `KiteStringTether` लगाकर Kite Body, Hand Anchor और Reel references दें।
5. दूसरी पतंग के लिए एक अलग Transform रखें।
6. किसी gameplay manager पर `KiteDuelController` लगाकर Player Kite, Opponent Kite और Friend Group references दें।
7. Mobile UI के button events को `ReelIn()`, `PayOut()`, `StopReel()` और `SetClashInput(bool)` से जोड़ें।

## Prototype controls

- `ReelIn`: डोर की उपलब्ध लंबाई कम करता है।
- `PayOut`: डोर की उपलब्ध लंबाई बढ़ाता है।
- `StopReel`: चरखी रोकता है।
- `SetClashInput(true/false)`: पेच के दौरान clash input दबाना/छोड़ना।

## अभी की सीमाएँ

- डोर तनाव एक सरल spring approximation है; हवा, डोर का वजन, घर्षण और वास्तविक पतंग की aerodynamic forces का पूरा model नहीं है।
- पेच अभी पतंगों की दूरी और input के आधार पर progress बनाता है; मांझे/डोर के वास्तविक संपर्क या कटने का physics simulation नहीं है।
- कटने पर मित्रों को landing position भेजी जाती है। गिरती पतंग की वास्तविक trajectory, जमीन पर pickup और reward loop अभी जोड़ना बाकी है।
- Scripts को Unity में compile और playtest नहीं किया गया है। Inspector references और UI wiring आवश्यक हैं।
