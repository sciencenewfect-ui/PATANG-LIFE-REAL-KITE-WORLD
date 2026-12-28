# Car Door और Safe Parking Setup

## जोड़ा गया
- `CarDoorInteraction`: door pivot को smooth तरीके से open/close करता है।
- चलती कार में door interaction रोकता है (default सीमा 1 km/h)।
- Ignition controller शुरू में parking brake लगाता है।
- TrunkInteraction में optional ignition reference है; reference जोड़ने पर parking brake खुले बिना trunk नहीं खुलेगा।

## Unity में जोड़ें
1. Car model के door hinge पर empty GameObject बनाकर door mesh को उसका child रखें।
2. `CarDoorInteraction` को car root या door पर लगाएँ।
3. Door Pivot में hinge object assign करें और Open Local Euler को model के अनुसार adjust करें।
4. CarDriveController assign करें।
5. Mobile Door button को `ToggleDoor()` से जोड़ें।
6. TrunkInteraction में CarIgnitionController assign करें ताकि trunk केवल parked स्थिति में खुले।
7. Parking brake button को CarIgnitionController के `ToggleParkingBrake()` से जोड़ें।

## सीमाएँ
यह pivot-based prototype है, वास्तविक door latch/hinge physics नहीं। Door axis और rotation हर car model में अलग हो सकते हैं। Scene wiring, Unity compile और Android testing अभी बाकी हैं।
