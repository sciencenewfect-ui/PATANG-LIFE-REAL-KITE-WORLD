# Friend Chase Race Update

- FriendBrain अब chase destination पर पहुँचने का समय रिकॉर्ड करता है।
- FriendGroupDirector सभी दोस्तों में सबसे पहले पहुँचे दोस्त को arrival timestamp से चुनता है; Inspector array order अब winner तय नहीं करता।
- Chase खत्म होने पर NavMeshAgent का पुराना path reset होता है।

## Unity setup / testing
1. हर दोस्त पर NavMeshAgent और FriendBrain रखें।
2. खेत के walkable ground पर NavMesh bake करें और सभी दोस्तों को NavMesh पर spawn करें।
3. FriendGroupDirector में सभी FriendBrain references assign करें।
4. Cut kite के landing point तक NavMesh path उपलब्ध रखें।
5. Play Mode में अलग-अलग agent speed रखें और देखें कि सबसे पहले पहुँचने वाला दोस्त winner बनता है।

## सीमा
अगर दो दोस्त एक ही frame में पहुँचते हैं तो उनके arrival timestamps बराबर हो सकते हैं; ऐसी स्थिति में array order tie-break कर सकता है। यह offline NavMesh prototype है, voice dialogue या network multiplayer नहीं।
