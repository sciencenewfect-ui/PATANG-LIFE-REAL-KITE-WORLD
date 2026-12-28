# Friend Animation Driver Setup

यह optional component FriendBrain के gameplay events को Unity Animator से जोड़ता है।

## Setup
1. Friend character पर Animator Controller assign करें।
2. Animator में ये Bool parameters बनाएँ: `IsWalking`, `IsPreparing`, `IsFlying`, `IsChasing`।
3. ये Trigger parameters बनाएँ: `Talk`, `Happy`, `Challenge`, `Cheer`।
4. Character पर `FriendAnimationDriver` जोड़ें और Animator reference assign करें। Parameter names अलग हों तो Inspector में बदलें।
5. Animator transitions में अपने walk, kite-preparation, flying, chase, talking और happy clips जोड़ें।

## Notes
- Driver केवल Animator parameters भेजता है; यह खुद animation clips या 3D facial rig नहीं बनाता।
- Facial expressions के लिए Animator में face blendshape/face-bone clips को Talk/Happy triggers से जोड़ें।
- Animator न होने पर gameplay scripts चलते रहेंगे; animation नहीं दिखेगी।
- यह Unity Editor में compile/play-test नहीं किया गया है।
