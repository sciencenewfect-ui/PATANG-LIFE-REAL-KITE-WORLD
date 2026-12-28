# Mobile Kite Controls Setup

## Components
- `KiteMobileControlBridge`: steering, reel-in, pay-out और stop methods को mobile UI से जोड़ता है।
- `KiteFlightStatusDisplay`: धागे की लंबाई, अनुमानित tether tension और launch state दिखाता है।

## UI wiring
1. Scene में एक GameObject पर `KiteMobileControlBridge` लगाएँ।
2. Inspector में सक्रिय `KiteFlightController` और `KiteReelController` assign करें।
3. Steering joystick के value-change event को `SetSteering(Vector2)` और release event को `StopSteering()` से जोड़ें।
4. धागा अंदर खींचने वाले button के Pointer Down को `ReelIn()`, Pointer Up को `StopReel()` से जोड़ें।
5. धागा छोड़ने वाले button के Pointer Down को `PayOut()`, Pointer Up को `StopReel()` से जोड़ें। Button के लिए EventTrigger या अपना pointer handler इस्तेमाल कर सकते हैं।
6. `KiteFlightStatusDisplay` लगाकर Reel, Tether, Launch और तीन legacy UI Text references assign करें।

## ध्यान दें
यह bridge UI events देता है; यह अपने-आप joystick या buttons नहीं बनाता। Tether tension spring-model का अनुमान है, वास्तविक धागे का calibrated force नहीं। Tension warning केवल UI संकेत है। Unity में references जोड़कर compile, device input और physics test करना बाकी है।
