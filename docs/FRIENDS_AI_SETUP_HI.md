# दोस्तों का AI — Unity Setup

## अभी क्या उपलब्ध है?
- FriendProfile: नाम, confidence, competitiveness और shirt color जैसी profile settings।
- FriendDialogueBank: हिंदी greeting, challenge और kite-cut reaction के text lines।
- FriendBrain: idle, walking, preparing, flying और chasing states वाला शुरुआती offline AI।
- FriendGroupDirector: kite cut event पर सभी configured दोस्तों को chase करवाने का entry point।

## Unity में जोड़ना
1. एक NavMesh Surface वाला मैदान बनाएँ और walkable ground को bake करें।
2. हर दोस्त के character prefab पर NavMeshAgent और FriendBrain लगाएँ।
3. Project window में Create > Patang Life > Friend Profile से हर दोस्त की profile बनाएँ।
4. Create > Patang Life > Hindi Dialogue Bank से dialogue asset बनाएँ।
5. FriendBrain में profile, dialogue bank और flying spot transforms assign करें।
6. Scene में FriendGroupDirector बनाएँ और 4–5 FriendBrain references assign करें।
7. पतंग कटने की gameplay event से `AnnounceKiteCut(landingPosition)` call करें।

## सीमाएँ
- यह केवल शुरुआती state-machine है; अभी character animations, facial expressions, voice audio/TTS, conversational memory और tactical kite-fighting AI नहीं हैं।
- Dialogue अभी Unity Console में log होता है; स्क्रीन subtitle और Hindi voice अगली implementation में जोड़े जाएँगे।
- NavMesh bake और actual character prefabs के बिना दोस्तों का चलना परीक्षण नहीं किया जा सकता।
- Multiplayer इसमें शामिल नहीं है; पहले offline AI gameplay स्थिर होगा।
