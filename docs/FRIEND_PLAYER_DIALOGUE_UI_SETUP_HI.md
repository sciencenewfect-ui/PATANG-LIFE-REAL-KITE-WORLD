# Friend Player Dialogue UI Setup

1. हर दोस्त के Collider को player के interaction trigger से detect होने योग्य रखें।
2. Player पर `FriendPlayerInteraction` लगाएँ। इसकी trigger collider को Is Trigger करें; Rigidbody/CharacterController setup के अनुसार trigger events verify करें।
3. UI Canvas में Talk button, dialogue panel, speaker Text और dialogue Text बनाएँ।
4. Button OnClick को `FriendPlayerInteraction.TalkToFriend()` से जोड़ें।
5. Dialogue panel पर `FriendDialogueUI` लगाकर Interaction, Speaker Text, Dialogue Text और Panel references assign करें।
6. FriendBrain में Hindi DialogueBank ScriptableObject assign करें। Create Asset menu: Patang Life > Hindi Dialogue Bank.

## व्यवहार
पास के दोस्त को trigger से पहचानकर Talk button पर उसकी random Hindi interaction line दिखाई जाती है। दोस्त की greeting, challenge और cut reaction भी DialogueSpoken event के जरिए UI तक पहुँच सकती है। Console log भी रहता है।

## सीमाएँ
यह text dialogue UI है، voice/TTS नहीं। Trigger setup, Canvas layout, NavMesh और Android touch input Unity में configure और test करना बाकी है। Dialogue अभी scripted/random है، generative conversation नहीं۔
