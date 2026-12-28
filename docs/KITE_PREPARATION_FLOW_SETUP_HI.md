# Kite Preparation Flow Setup

## चरण
1. Player کے ہاتھ/سامنے carry socket سے bag اٹھائیں۔
2. UI button `OpenBag()` کو call کرے۔
3. ہر kite prefab کے Select button سے `SelectKite(kiteTransform)` call کریں۔
4. Kite model پر left bridle point، right bridle point اور center point بنائیں۔
5. `TieBridle()` دونوں طرف کے فاصلوں کا فرق tolerance کے اندر ہونے پر ہی bridle balanced قبول کرتا ہے۔
6. `PrepareReel()` سے reel visual فعال کریں۔
7. `IsReadyToFly` اگلے kite launch system کے لیے readiness flag ہے۔

## Inspector wiring
- KitePreparationController میں KiteBagPickup assign کریں۔
- Selected Kite Display کے لیے scene میں display transform رکھیں۔
- منتخب kite prefab کے bridle points assign کریں۔
- Optional LineRenderer کو Bridle Visual میں assign کریں۔
- Reel prop को Reel Visual में assign करें।
- Hindi status को UI Text से bind करने के लिए Status property पढ़ें।

## सीमाएँ
यह तैयारी का state prototype है। असली धागा बाँधने की hand animation, inventory slots, अलग-अलग kite prefab data, और physical string connection अभी नहीं बने हैं। Bridle balance अभी दो measured distances के अंतर पर आधारित सरल check है, वास्तविक aerodynamics नहीं। Unity compile और device test बाकी हैं।
