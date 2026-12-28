# Unity Scene Setup — शुरुआती Prototype

यह निर्देश उन scripts को Unity Editor में जोड़ने के लिए हैं। Repository में अभी पूर्ण Unity scene या APK मौजूद नहीं है।

## 1. Player
1. एक Capsule बनाकर नाम `Player` रखें।
2. Capsule पर `CharacterController` और `PlayerMotor` जोड़ें।
3. Player के अंदर खाली GameObject `CameraPivot` बनाएँ और Camera को उसका child बनाएँ।
4. PlayerMotor के `Camera Pivot` में CameraPivot assign करें।
5. UI joystick से `PlayerInputBridge.SetMovement(Vector2)` और look area से `SetLook(Vector2)` जोड़ें। Jump button को `Jump()` से जोड़ें।

## 2. Cameras
1. Player hierarchy में FirstPerson और ThirdPerson cameras रखें।
2. दोनों cameras को `CameraModeSwitcher` में assign करें।
3. UI toggle button को `ToggleMode()` से जोड़ें।
4. दोनों cameras के Audio Listener में से केवल active camera वाला Listener चालू रखें।

## 3. Wind and kite
1. Empty GameObject `WindField` बनाएँ और `WindField` component जोड़ें।
2. Kite GameObject में Rigidbody और `KiteFlightController` जोड़ें।
3. KiteFlightController के Wind field में WindField object assign करें।
4. Player hand और kite पर दो anchor transforms बनाएँ।
5. LineRenderer वाले object में `KiteStringVisual` जोड़कर दोनों anchors assign करें।
6. UI joystick को `KiteInputBridge.SetKiteSteering(Vector2)` से जोड़ें।

## 4. Prototype limitations
- Flight forces और string sag अभी शुरुआती approximations हैं।
- वास्तविक taut string constraint, collisions, kite-vs-kite pech, cut detection और tuned aerodynamic model अभी लागू नहीं हैं।
- Touch UI visuals, 3D environment assets, vehicle/trunk interactions, AI friends, Hindi voice, save system और multiplayer आगे के milestones हैं।
- Android build के लिए Unity Editor में Android Build Support, SDK/NDK और JDK setup चाहिए।
