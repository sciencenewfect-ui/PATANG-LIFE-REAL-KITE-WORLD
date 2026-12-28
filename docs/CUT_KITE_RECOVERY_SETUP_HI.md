# कटी पतंग का गिरना और वापस उठाना

इस milestone में कटी पतंग के लिए गिरने और खिलाड़ी द्वारा उठाने का शुरुआती loop जोड़ा गया है।

## Unity setup

1. Opponent kite पर Rigidbody और Collider रखें।
2. उसी object पर `KiteFallController` लगाएँ और जरूरत हो तो WindField reference दें।
3. `KiteDuelController` के Inspector में Opponent Fall Controller assign करें।
4. जमीन पर Collider होना जरूरी है। Ground Layer को `groundMask` में शामिल करें।
5. Player पर `KiteRecoveryController` लगाएँ।
6. Fallen Kite, Player Transform और PlayerMotor references assign करें।
7. Mobile UI के Pick Up button को `TryRecoverKite()` से जोड़ें।
8. खिलाड़ी को जमीन पर गिरी पतंग के पास जाकर button दबाना होगा।

## Gameplay flow

- पेच पूरा होने पर opponent kite कटती है।
- KiteFallController gravity और सीमित wind drift चालू करता है।
- जमीन छूने पर पतंग रुकती है और landing position दर्ज होती है।
- खिलाड़ी पास पहुँचकर Pick Up दबाता है; पतंग scene से hide हो जाती है।

## सीमाएँ

यह अभी शुरुआती prototype है। जमीन का raycast, kite collider और physics layers सही configure करना जरूरी है। अभी inventory/bag में पतंग जोड़ना, दोस्त द्वारा पहले पतंग उठा लेना, दौड़ते हुए animation, reward/score और reset/spawn system शामिल नहीं हैं। Unity compile और playtest अभी नहीं हुआ है।
