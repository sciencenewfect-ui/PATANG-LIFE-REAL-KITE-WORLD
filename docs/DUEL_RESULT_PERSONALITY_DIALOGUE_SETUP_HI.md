# Duel Result Dialogue Wiring

अब जब `KiteDuelController` opponent की पतंग काटता है:
1. Opponent kite का fall शुरू होता है।
2. FriendGroupDirector दोस्तों को कटी पतंग की जगह बताता है।
3. FriendGroupDirector सभी configured दोस्तों को `AnnounceDuelResult(true)` भेजता है।
4. हर दोस्त अपने FriendProfile personality के अनुसार जीत की प्रतिक्रिया बोलता है।

## Unity setup
- KiteDuelController पर FriendGroupDirector reference assign करें।
- FriendGroupDirector की Friends array में वे FriendBrain objects रखें जिनकी प्रतिक्रिया दिखानी है।
- प्रत्येक FriendBrain में अलग FriendProfile asset assign करें।
- Dialogue UI सक्रिय/पास के दोस्त की DialogueSpoken event सुनता है; सभी दोस्तों की प्रतिक्रियाएँ एक साथ event में निकल सकती हैं, इसलिए scene में अलग group-announcer UI की जरूरत पड़ सकती है।

## सीमा
यह अभी player द्वारा opponent kite काटने पर जीत की प्रतिक्रिया जोड़ता है। Player की अपनी पतंग कटने पर हार की प्रतिक्रिया स्वतः नहीं जुड़ी, क्योंकि उस घटना के लिए अलग player-kite cut event अभी उपलब्ध नहीं है। Duel cutting अभी proximity-and-hold prototype है, वास्तविक मांझा physics नहीं। Unity compile/play test नहीं किया गया।
