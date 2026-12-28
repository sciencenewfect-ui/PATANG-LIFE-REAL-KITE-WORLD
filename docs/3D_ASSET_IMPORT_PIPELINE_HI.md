# PATANG LIFE – असली 3D Assets Import Pipeline

यह दस्तावेज़ पहले playable milestone `RealisticRooftop` के लिए है। इसका उद्देश्य वास्तविक 3D assets को Unity में सही ढंग से लाना है। केवल C# scripts से photorealistic character, rooftop या kite नहीं बनते।

## 1. Unity version और folders

- Unity Editor: `2022.3.62f1`
- Render pipeline: URP
- सभी assets को इन folders में रखें:

```
Assets/PATANG_LIFE/
  Art/
    Characters/Player/
    Characters/Animations/
    Environment/Rooftop/
    Environment/Props/
    Kite/Models/
    Kite/Materials/
    Kite/Textures/
  Prefabs/
    Player/
    Environment/
    Kite/
  Scenes/
  Settings/
  Scripts/
```

## 2. पहले milestone के लिए अनिवार्य source assets

### Player character
- एक licensed humanoid FBX या compatible model।
- Humanoid Avatar mapping सफल हो।
- अलग animation clips: Idle, Walk, Run, StartKite, HoldReel, PullString, ReleaseString और LookAtKite।
- Character mesh पर सही scale, skeleton और materials हों।
- दोनों हाथों के लिए rigging/IK targets जोड़े जा सकें।

### Rooftop environment
- वास्तविक 3D rooftop/building mesh, parapet और floor collision।
- PBR albedo/base-color, normal और metallic/roughness maps।
- Props: पानी की टंकी, दरवाज़ा, बिजली के खंभे/तार और आसपास की इमारतें।
- मोबाइल के लिए LOD और baked lighting जहाँ उपयुक्त हो।

### Kite
- 3D paper kite mesh, सही pivot/orientation और UV।
- रंगीन paper material/texture और पतली string visual।
- Kite prefab में Rigidbody, collider और मौजूदा kite flight/tether scripts के लिए attachment points।

## 3. FBX import checklist

1. FBX को संबंधित `Art` folder में import करें।
2. Character के लिए Rig tab में Animation Type = Humanoid चुनें।
3. Avatar mapping में Configure खोलकर सभी आवश्यक bones valid करें।
4. Animation clips को अलग-अलग नाम दें और loop settings जाँचें।
5. Model scale और forward axis को scene में जाँचें।
6. Materials/textures को extract या सही source files से assign करें।
7. Prefab बनाकर references और colliders जोड़ें।

## 4. License और source tracking

- केवल ऐसे models, textures और animation clips इस्तेमाल करें जिनका commercial game use स्पष्ट रूप से अनुमत हो।
- हर बाहरी asset के साथ source URL, creator, license name, attribution requirement और download date लिखें।
- बिना अनुमति वाले ripped game assets या अस्पष्ट-license files शामिल न करें।
- Unity Asset Store package हो तो उसके license terms और project compatibility की पुष्टि करें।

## 5. First scene integration order

1. Rooftop mesh, collision और lighting।
2. Player humanoid prefab और Animator Controller।
3. PlayerMotor और camera rigs।
4. Kite prefab, Rigidbody और flight controller।
5. Hand anchor, reel, tether और string renderer।
6. Animation driver, hand IK और look-at driver।
7. Mobile controls और first-person/third-person camera switching।
8. Android device profiling: frame rate, memory, heat, loading और touch controls।

## 6. Acceptance gate

Milestone तभी complete माना जाएगा जब:
- Scene में वास्तविक humanoid, rooftop, kite और string assets हों।
- Character की movement और kite-holding/pulling animations सही दिखें।
- Kite wind और string tension के अनुसार प्रतिक्रिया दे।
- दोनों camera modes Android touch controls से काम करें।
- Android build वास्तविक device पर install और test हो।

**महत्वपूर्ण:** इस repository में pipeline और gameplay scripts मौजूद होना imported 3D art assets या tested APK होने का प्रमाण नहीं है। Asset readiness validator केवल asset presence का प्रारंभिक audit है; वह visual quality या gameplay correctness प्रमाणित नहीं करता।
