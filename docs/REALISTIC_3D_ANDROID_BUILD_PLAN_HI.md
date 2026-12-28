# PATANG LIFE — Realistic 3D Android Build Plan

## लक्ष्य
PATANG LIFE को 2D prototype नहीं, बल्कि realistic 3D kite-flying game बनाना है। Android फोन इसका target platform होगा और GitHub source control तथा automated build के लिए इस्तेमाल होगा।

## चुना गया तकनीकी रास्ता
- Game engine: Unity 3D (existing gameplay scripts C# में हैं, इसलिए migration कम होगा)।
- Render pipeline: Universal Render Pipeline (URP), mobile quality profile.
- Build target: Android / ARM64.
- Source control: GitHub.
- Build automation: GitHub Actions + Unity-compatible licensed build runner. Unity license credentials GitHub Secrets में सुरक्षित रखे जाएँगे; कभी repository में commit नहीं होंगे।

## पहला playable milestone: Rooftop Kite Flight
1. एक realistic Indian rooftop environment।
2. एक rigged human character, natural idle/standing pose और kite-flying hand animation।
3. एक detailed paper kite और visible kite string।
4. Wind-driven kite movement, string tension और pull/release controls।
5. Third-person camera तथा first-person camera toggle।
6. Touch controls और Android performance profile।

## Visual quality requirements
- Cartoon, flat 2D drawing या primitive-only final visuals स्वीकार्य नहीं।
- Human character के लिए rigged 3D model और suitable animation clips आवश्यक हैं।
- Rooftop, buildings, sky, kite और character के लिए properly licensed 3D assets/textures चाहिए।
- Photorealistic quality asset quality, lighting और mobile hardware पर निर्भर करेगी; इसे बिना assets और device testing के guarantee नहीं किया जा सकता।

## Repository की वर्तमान स्थिति
Repository में C# gameplay scripts और एक अलग native Android 2D prototype मौजूद हैं। अभी पूर्ण Unity project structure, Unity scene, model/texture assets और Android Unity build configuration स्थापित नहीं हैं। इसलिए मौजूदा Gradle APK को realistic 3D game न समझें।

## Build sequence
1. Unity project structure और URP Android configuration जोड़ना।
2. Rooftop test scene तथा human/kite asset pipeline जोड़ना।
3. Kite physics और player animation integrate करना।
4. First-person / third-person camera और touch controls जोड़ना।
5. Unity Android build को GitHub Actions से चलाना।
6. APK को वास्तविक Android device पर test करके performance और visuals सुधारना।

## APK release gate
जब तक Unity scene में human, rooftop, kite और string एक साथ चलकर Android device पर test न हो जाएँ, तब तक build को final 3D release नहीं कहा जाएगा।
