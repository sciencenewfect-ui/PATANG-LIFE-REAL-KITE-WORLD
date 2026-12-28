# Friend Kite Arena Scoreboard – Unity Setup (Hindi)

## क्या जुड़ा है
- हर configured दोस्त का अलग रिकॉर्ड: जीत, हार, ड्रॉ और अंक।
- जीत = 3 अंक, ड्रॉ = 1 अंक प्रति खिलाड़ी, हार = 0 अंक।
- रैंकिंग पहले कुल अंकों से, फिर जीत की संख्या से; बराबरी पर नाम के अनुसार।
- मैच का परिणाम रिकॉर्ड होने पर `ScoreboardChanged` event UI को refresh करता है।

## Unity में सेटअप
1. `FriendKiteArenaDirector` वाले Arena GameObject को चुनें।
2. Inspector में Matches array में हर दोस्त की entry, दोनों FriendBrain, दोनों अलग OpponentKiteAIController, दोनों kite Transform और match duration सेट करें।
3. Canvas में एक UI > Text (Legacy) बनाएँ। उसे स्क्रीन पर standings panel की तरह रखें।
4. उसी या अलग GameObject पर `FriendKiteScoreboardDisplay` जोड़ें।
5. Arena field में FriendKiteArenaDirector और Scoreboard Text field में बनाया हुआ Text drag करें।
6. Visible Rows से दिखने वाले खिलाड़ियों की अधिकतम संख्या तय करें।

## जरूरी परिणाम-वायरिंग
यह scoreboard अपने-आप kite गिरने की घटना से विजेता नहीं पहचानता। हर pair के duel controller के `DuelFinished` event को ऐसे callback से जोड़ें जो वास्तविक विजेता FriendBrain मिलने पर `FriendKiteArenaDirector.ReportMatchWinner(winner)` call करे। समय पूरा होने पर arena draw अपने-आप दर्ज करता है।

यदि duel controller अभी केवल PlayerWon/PlayerLost outcome देता है, तो friend-vs-friend match के लिए अलग pair-aware result adapter लिखना/जोड़ना होगा। गलत खिलाड़ी को winner भेजने पर परिणाम दर्ज नहीं होगा।

## नोट
यह code-level prototype है। Unity Editor में compile, scene wiring या Android build इस commit में run नहीं किया गया है। UI के लिए Legacy Text इस्तेमाल हुआ है; TextMeshPro हो तो presenter को TMP_Text के अनुसार बदलें।
