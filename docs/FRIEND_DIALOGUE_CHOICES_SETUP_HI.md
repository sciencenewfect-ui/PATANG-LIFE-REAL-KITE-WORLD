# Friend Dialogue Choice Setup

अब खिलाड़ी पास के दोस्त से तीन विषयों पर बात शुरू कर सकता है:
- पतंग के बारे में पूछना: `AskAboutKites()`
- पेच की चुनौती देना: `ChallengeFriend()`
- हवा के बारे में पूछना: `AskAboutWind()`

## Unity UI wiring
1. Canvas में तीन छोटे UI Buttons बनाएँ।
2. हर Button के OnClick में Player के `FriendPlayerInteraction` component को जोड़ें।
3. पहले Button को `AskAboutKites()`, दूसरे को `ChallengeFriend()`, तीसरे को `AskAboutWind()` से जोड़ें।
4. Dialogue UI में `FriendDialogueUI` को speaker/dialogue Text और panel references के साथ assign रखें।
5. FriendDialogueBank asset में topic responses Inspector से बदले या बढ़ाए जा सकते हैं।

## व्यवहार और सीमा
दोस्त topic के अनुसार scripted Hindi response चुनता है और मौजूदा DialogueSpoken event से UI में दिखाता है। कटी पतंग का पीछा करते समय वह बातचीत टाल देता है। यह branching scripted dialogue है, generative AI या voice conversation नहीं।
