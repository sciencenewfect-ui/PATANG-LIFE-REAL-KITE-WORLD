# कार Dashboard, Ignition और Parking Brake

## नई सुविधाएँ

- `CarIgnitionController`: Engine ON/OFF और parking brake।
- `CarDashboardReadout`: speed, engine status, P/N/D indicator और optional speed needle।
- `CarDriveController` अपडेट: engine बंद या parking brake लगा होने पर acceleration रोकी जाती है।

## Unity setup

1. Car root पर `CarDriveController` और `CarIgnitionController` लगाएँ।
2. Ignition controller में CarDriveController assign करें।
3. Dashboard Canvas में Unity UI Text fields बनाएँ: speed, ignition status और gear status।
4. चाहें तो speedometer needle के लिए RectTransform assign करें।
5. `CarDashboardReadout` को dashboard object पर लगाकर सभी references जोड़ें।
6. Start Engine button को `ToggleIgnition()` से जोड़ें।
7. Parking button को `ToggleParkingBrake()` से जोड़ें।
8. Engine audio clip और AudioSource उपलब्ध हो तो assign करें।

## ध्यान दें

- यह केवल basic dashboard readout है, full animated car interior नहीं।
- Gear indicator अनुमानित display है; वास्तविक transmission/gearbox नहीं।
- Engine sound के लिए AudioSource और clip scene में जोड़ना होगा।
- UI objects और car model scene में manually wire करने होंगे।
- Unity compile और Android device test अभी बाकी हैं।
