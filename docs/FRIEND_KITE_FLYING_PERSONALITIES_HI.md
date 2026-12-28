# Friend Kite Flying Personalities

अब FriendProfile में दोस्त की social personality के साथ kite flying style भी सेट कर सकते हैं।

## उपलब्ध styles
- **Balanced:** सामान्य attack और maneuver.
- **Aggressive:** तेज approach और अपेक्षाकृत जल्दी cut attempt.
- **Defensive:** अधिक evasive movement, कम attack drive.
- **Tricky:** random feints और unpredictable movement.
- **Cautious:** धीमा attack, ज्यादा सुरक्षित movement.

## Setup
1. Unity में Project window में Create > Patang Life > Friend Profile चुनें।
2. अलग-अलग दोस्तों के लिए अलग FriendProfile assets बनाएं।
3. Kite Style, Attack Drive, Evasion Drive और Trickiness सेट करें।
4. OpponentKiteAIController के Friend Profile field में उस दोस्त का profile assign करें।
5. अलग-अलग दोस्तों के लिए अलग kite GameObjects, KiteFlightController और AI instances रखें।

Profile runtime में Awake पर पढ़ा जाता है। Runtime में profile बदलने पर `ApplyFriendStyle()` दोबारा call करें।

सीमा: अभी ये profiles AI की steering और cut attempt tuning बदलते हैं; अलग-अलग रणनीतियों की advanced planning, collision-aware string physics और Unity play-test अभी बाकी हैं।
