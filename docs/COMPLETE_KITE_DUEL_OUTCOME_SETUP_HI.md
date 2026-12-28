# Complete Kite Duel Outcome Setup

KiteDuelController अब दो outcomes संभालता है:
- `PlayerWon`: खिलाड़ी opponent की पतंग काटता है।
- `PlayerLost`: opponent की logic खिलाड़ी की पतंग काटती है।

## Inspector wiring
1. `playerKite` और `opponentKite` transforms assign करें।
2. Player kite पर Rigidbody और KiteFallController रखें; उसे `playerFallController` में assign करें।
3. Opponent kite के KiteFallController को `opponentFallController` में assign करें।
4. FriendGroupDirector assign करें ताकि दोस्त जीत/हार पर personality-based dialogue बोलें।

## Opponent cut integration
जब opponent AI या कोई दूसरा gameplay system खिलाड़ी की पतंग काटे, उस event पर:
`KiteDuelController.CutPlayerKite()`
call करें। यह player kite की falling शुरू करता है और friends को हार का परिणाम भेजता है।

## Result access
- `Outcome` से current outcome पढ़ें।
- `DuelFinished` event UI/scoreboard को नतीजा दिखाने के लिए subscribe किया जा सकता है।
- `ResetDuel()` अगला मुकाबला शुरू करने से पहले state reset करता है।

सीमा: Opponent द्वारा खिलाड़ी की पतंग काटने का AI निर्णय अभी इस controller में नहीं है; `CutPlayerKite()` को बाहरी cut-detection logic से call करना होगा। मौजूदा clash progress अभी proximity-and-hold approximation है, असली मांझा physics नहीं। Unity compile/play-test नहीं किया गया।
