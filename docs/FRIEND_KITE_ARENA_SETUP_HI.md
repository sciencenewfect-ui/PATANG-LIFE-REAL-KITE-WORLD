# Friend-vs-Friend Kite Arena Setup

यह milestone configured दोस्तों के बीच exhibition match schedule करता है।

## Scene setup
1. Empty GameObject बनाकर `FriendKiteArenaDirector` लगाएँ।
2. Matches array में हर मुकाबले के लिए दो FriendBrain, दो OpponentKiteAIController, दोनों पतंगों के Transform और match duration दें।
3. हर pilot को अपने kite GameObject, flight controller और उस pair के duel controller से wire करें।
4. OpponentKiteAIController में target Transform को दूसरे दोस्त की पतंग रखें, player kite को नहीं।
5. Match के दौरान pilots enabled रहेंगे; match खत्म होने पर disable होंगे।

## परिणाम जोड़ना
जब pair का KiteDuelController `DuelFinished` event बताए कि किसकी पतंग कटी, संबंधित FriendBrain को `ReportMatchWinner(winner)` दें। समय पूरा होने पर अभी match draw घोषित होता है।

## सीमा
यह arena scheduler है, पूर्ण tournament AI नहीं। Pair-specific KiteDuelController और kite references Inspector में manually configure करने होंगे। इस milestone में automated winner attribution, scoreboard persistence और Unity play-test शामिल नहीं हैं।
