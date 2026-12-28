# Opponent Kite AI Setup (Hindi)

यह prototype opponent की पतंग को player kite की ओर steer करता है और पास आने पर cut attempt progress बढ़ाता है।

## Unity Inspector Setup
1. Opponent kite GameObject पर Rigidbody और `KiteFlightController` होना चाहिए।
2. उसी kite (या AI manager object) पर `OpponentKiteAIController` लगाएँ।
3. `opponentKite` में opponent kite Transform दें।
4. `playerKite` में player kite Transform दें।
5. `flightController` में opponent का KiteFlightController दें।
6. `duelController` में scene का KiteDuelController दें।
7. KiteDuelController में player/opponent kite और दोनों KiteFallController references भी assign करें।

## मुख्य tuning values
- Engage Distance: AI कब player को chase करना शुरू करे।
- Cut Distance: कितनी नज़दीकी पर cut attempt हो।
- Alignment Threshold: opponent kite को player की दिशा में कितना aligned होना चाहिए।
- Seconds To Cut: लगातार valid position में रहने पर cut होने का समय।
- Maneuver Strength: approach के दौरान हल्की random steering variation।

## जरूरी सीमाएँ
- यह अभी steering-force आधारित gameplay AI है; वास्तविक हवा, मांझा friction, string intersection या काटने की भौतिक simulation नहीं।
- AI को cut attempt करने के लिए opponent kite का forward axis player kite की दिशा में होना चाहिए। Kite model की forward orientation अलग हो तो alignment logic/tuning बदलनी होगी।
- Opponent Kite Rigidbody, wind और KiteFlightController की setup सही होनी चाहिए।
- Unity Editor में compile, scene wiring और play-test अभी नहीं किए गए।
