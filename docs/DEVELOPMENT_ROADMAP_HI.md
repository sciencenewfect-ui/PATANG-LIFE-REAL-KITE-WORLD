# PATANG LIFE — विकास रोडमैप

## लक्ष्य
एक immersive 3D भारतीय पतंगबाज़ी जीवन-अनुभव बनाना — केवल पतंग काटने वाला छोटा गेम नहीं। खिलाड़ी कार से खेत तक आए, दोस्तों के साथ तैयारी करे, पतंग उड़ाए और कटने पर पतंग पकड़ने दौड़े।

## चरण 0 — तकनीकी आधार
- Unity 3D Android project और Unity version pin करना
- Input, camera और scene structure
- Android build pipeline की जाँच

## चरण 1 — पहला खेलने योग्य ग्रामीण मैदान
- खेत, कच्चा रास्ता, पेड़ और दूर के घर
- Third-person player controller
- First-person / third-person camera toggle
- दिन का प्रकाश और वातावरण की आवाज़ें
- Android touch joystick और action buttons

## चरण 2 — पतंग उड़ाने का core loop
- हवा की दिशा और ताकत
- पतंग की lift, drag और sway
- डोर छोड़ना/खींचना और tension feedback
- पतंग की दिखाई देने वाली डोर
- tuning और debug telemetry

## चरण 3 — दोस्तों और तैयारी का अनुभव
- 4–5 AI friends का behavior/state system
- हिंदी संवाद: पहले subtitles, फिर voice
- कार, parking, trunk और kite bag interactions
- पतंग चुनना, tang बाँधना और balance test

## चरण 4 — पेच, कटाई और पीछा
- पतंगों की डोर के बीच contact
- पेच और cut outcome logic
- दोस्तों की प्रतिक्रिया: “वो काटा!”
- कटती पतंग का गिरना और chase/catch loop

## चरण 5 — Android polish
- mobile graphics/performance profiles
- UI, sound और settings
- device testing, crash fixes और release APK

## चरण 6 — Online multiplayer
Offline gameplay और kite physics स्थिर होने के बाद rooms, synchronization, latency handling और moderation के साथ multiplayer prototype।

## तकनीकी स्थिति
यह roadmap है, तैयार गेम या APK नहीं। वास्तविक Unity scenes, prefabs, 3D assets, animations, audio और Android build pipeline अभी बनाए/जाँचे जाने हैं। शुरुआती kite physics केवल prototype approximation होगी, validated aerodynamics नहीं।
