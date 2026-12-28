# Kite Pech / Duel Setup

1. Player और opponent kite के Transform assign करें।
2. Opponent kite पर Rigidbody और KiteFallController लगाएँ।
3. KiteFallController में WindField और सही ground mask सेट करें।
4. KiteDuelController में दोनों kite transforms, opponent fall controller और FriendGroupDirector assign करें।
5. Mobile Clash button के Pointer Down पर `SetClashInput(true)`, Pointer Up पर `SetClashInput(false)` call करें।
6. Optional KiteDuelStatusDisplay लगाकर Duel controller, Text और Slider references assign करें।
7. `clashDistance` और `secondsToCut` को gameplay के अनुसार tune करें।

## वर्तमान व्यवहार
दोनों पतंगें निर्धारित दूरी में हों और clash button लगातार दबा हो तो progress बढ़ती है। बटन छोड़ने या दूरी से बाहर जाने पर progress घटती है। Progress पूरी होने पर opponent kite गिरने लगती है और FriendGroupDirector दोस्तों को कट पतंग की ओर भेजता है।

## सीमाएँ
यह gameplay pech approximation है: धागों का वास्तविक intersection, abrasive manjha, tension exchange, collision-based cutting या multiplayer synchronization लागू नहीं है। Unity में scene references, NavMesh, ground colliders और Android input का परीक्षण बाकी है।
