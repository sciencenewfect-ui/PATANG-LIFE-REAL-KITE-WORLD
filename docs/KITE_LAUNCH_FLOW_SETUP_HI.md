# Kite Launch Flow Setup

## क्या जुड़ा
- `KiteLaunchController` तैयारी पूरी होने पर kite Rigidbody को launch anchor पर रखता है।
- Flight controller और optional string tether launch पर enable होते हैं।
- Launch impulse पतंग को शुरुआती गति देता है।
- ResetLaunch flight/tether बंद करके शुरुआती स्थिति तैयार करता है।

## Unity Inspector setup
1. KitePreparationController में bag, selected kite, bridle points और reel references जोड़ें।
2. Kite prefab पर Rigidbody, KiteFlightController, KiteStringTether और KiteStringVisual रखें।
3. KiteLaunchController में Preparation, Flight, Tether और उसी kite का Rigidbody assign करें।
4. Launch Anchor को player के हाथ/चरखी के पास रखें और उसकी forward direction सही करें।
5. Mobile Launch button को `LaunchKite()` से जोड़ें।
6. `HasLaunched` और `Status` को UI में दिखा सकते हैं।
7. WindField reference KiteFlightController में assign करें; tether में hand anchor और KiteReelController assign करें।

## Prototype सीमाएँ
Launch impulse केवल शुरुआती gameplay trigger है। यह हाथ से छोड़ने की animation, वास्तविक aerodynamic lift, धागे की पूर्ण constraint physics या हवा के विरुद्ध स्थिर उड़ान का प्रमाण नहीं है। Physics tuning, Unity compile और Android testing बाकी हैं।
