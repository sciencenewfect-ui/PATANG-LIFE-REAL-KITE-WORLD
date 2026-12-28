# कार चलाना और उसमें बैठना — Prototype Setup

इस milestone में Rigidbody आधारित arcade driving और player enter/exit interaction जोड़ा गया है।

## CarDriveController setup

1. Car root पर Rigidbody और उचित Collider लगाएँ।
2. उसी root पर `CarDriveController` लगाएँ।
3. Rigidbody का mass और drag Inspector में tune करें; car body को जमीन के ऊपर सही ऊँचाई पर रखें।
4. Mobile accelerator button के Pointer Down/Up को क्रमशः `SetDriveInput(1)` और `SetDriveInput(0)` से जोड़ें।
5. Reverse के लिए `SetDriveInput(-1)`, steering के लिए `SetSteeringInput(-1..1)`, और brake के लिए `SetBrake(true/false)` इस्तेमाल करें।

## Enter/Exit setup

1. Car के अंदर seat position पर खाली Transform `SeatAnchor` बनाएँ।
2. Car के बाहर सुरक्षित जगह पर `ExitPoint` बनाएँ।
3. PlayerMotor, Player CharacterController, SeatAnchor, ExitPoint और CarDriveController assign करें।
4. On-foot और driving UI panels अलग रखें और दोनों references assign करें।
5. Interaction button को `EnterOrExit()` से जोड़ें।

## सीमाएँ

- यह arcade Rigidbody controller है; wheel colliders, suspension, gearbox, engine audio और damage simulation नहीं हैं।
- सीट/कैमरा alignment के लिए scene में anchors manually रखना होगा।
- Mobile UI event wiring अभी scene में नहीं की गई है।
- Scripts Unity में compile या device पर test नहीं हुई हैं; पूर्ण playable car scene अभी मौजूद नहीं है।
