# PATANG LIFE — Integrated 3D rooftop vertical slice

This document is the single scene-integration target for the first genuinely 3D Android milestone. It is a wiring and acceptance specification, not a claim that the scene or art assets already exist.

## Target Unity version and packages

- Unity Editor: 2022.3.62f1 (keep `ProjectSettings/ProjectVersion.txt` unchanged).
- URP, Input System, Animation Rigging and TextMeshPro are listed in `Packages/manifest.json`.
- Use URP materials and mobile-safe lighting. Do not substitute a 2D canvas scene or cartoon sprites for the 3D milestone.

## Required scene hierarchy

Create `Assets/PATANG_LIFE/Scenes/RooftopKiteFlight.unity` with this logical hierarchy:

```text
RooftopKiteFlight
├── Environment
│   ├── Rooftop_Ground
│   ├── Parapet_Walls
│   ├── Nearby_Houses
│   ├── Streets_And_Trees
│   ├── Distant_City
│   └── Lighting_And_Sky
├── Player
│   ├── Character_Model (Humanoid Avatar + Animator)
│   ├── RigBuilder
│   │   └── KiteArmRig
│   │       ├── LeftHand_TwoBoneIK
│   │       └── RightHand_TwoBoneIK
│   ├── LeftHand_IK_Target
│   ├── RightHand_IK_Target
│   ├── Reel_And_Hand_Anchor
│   └── Player_Controllers
├── Kite
│   ├── Kite_Model (Rigidbody + Collider)
│   ├── Bridle_Anchor
│   ├── Kite_String (LineRenderer)
│   └── Kite_Controllers
├── Wind
│   └── WindField
├── Cameras
│   ├── ThirdPersonCamera
│   └── FirstPersonCamera
├── Mobile_UI
│   ├── Movement_Stick
│   ├── Kite_Steering_Stick
│   ├── Pull_String_Button
│   ├── Release_String_Button
│   ├── Launch_Button
│   └── Camera_Mode_Button
└── Game_Systems
    ├── Audio
    └── Session_Manager
```

The hierarchy is a target; create objects only when the corresponding real asset/component is available.

## Character asset and animation requirements

Import a rigged humanoid FBX with a valid Humanoid Avatar. The character must have correctly mapped hips, spine, head, upper/lower arms, hands, upper/lower legs and feet. Use a real skinned mesh, PBR textures and a mobile-appropriate polygon budget.

Animator Controller states:
- Idle
- Walk / Run (use a 2D locomotion blend tree driven by `MoveX` and `MoveY`)
- Kite_Control (authored two-hand kite grip loop)
- Kite_Launch (launch action)
- Kite_Recovery (optional recovery action)

The controller script writes these parameters when present: `MoveX`, `MoveY`, `KiteSteerX`, `KiteSteerY`, `ReelInput`, `LineTension`, `KiteFlying`, `KiteLaunched`. Parameter names and types must match exactly. Transitions should be damped and must not cause abrupt full-body snapping.

## Two-hand IK wiring

1. Add a RigBuilder to the character root and a Rig layer containing two TwoBoneIKConstraints.
2. For each constraint, assign the correct upper arm, lower arm and hand bones.
3. Create stable scene-level left/right target transforms (not children of animated hand bones).
4. Assign the targets to their matching constraints.
5. Add `KiteHandIKTargetDriver`; assign character root, both targets, flight, reel, tether, launch, and both TwoBoneIKConstraint references.
6. Tune offsets against the chosen model. Keep the physical tether hand anchor on the actual reel/hand anchor, not automatically on an IK target.
7. Test arm bend direction, elbow pole vectors, grip alignment and reach limits in Play Mode.

The driver blends both constraint weights up after launch and back down after reset. It does not create the rig, Avatar, constraints or animation clips.

## Kite, string and wind wiring

- Kite model: Rigidbody, collider, flight controller and launch controller.
- Flight controller: assign Rigidbody and WindField; tune forces only after testing with the actual kite mass and scale.
- Tether: assign kite body, bridle anchor and physical hand/reel anchor; tune spring, damping and break threshold.
- Reel: connect mobile pull/release inputs and tether line-length control.
- String visual: LineRenderer endpoints must follow bridle and hand/reel anchors; verify visible sag and tension response.
- WindField: begin with a steady baseline plus bounded gust variation. Do not claim validated real-world aerodynamics; current force model is a gameplay approximation.

## Camera and mobile controls

- Both cameras must follow the same player/kite session and be switchable without resetting flight state.
- First-person view should use a head-height camera with safe pitch limits; third-person should keep the player and kite direction legible.
- Use touch controls with dead zones, sensitivity settings and safe screen margins. Pull and release must be separate, clearly readable actions.
- Test portrait/landscape only after choosing the game's target orientation; avoid blocking the kite with UI.

## Environment and visual quality gate

Required art: rooftop geometry with believable scale, parapet and surface detail, nearby buildings, streets, trees, distant skyline, sky and sunlight. Use PBR albedo/normal/roughness maps where supported, baked lighting where practical, LODs and occlusion/culling appropriate to mobile.

Do not mark the milestone as realistic/complete while any of these are missing:
- rigged, textured 3D human model;
- authored character animation clips and valid Animator Controller;
- modeled 3D kite and visible string;
- rooftop/environment meshes and materials;
- wired Unity scene with both camera modes and touch controls.

## Android performance and release gate

- Configure Android Player Settings, IL2CPP, ARM64 and a supported graphics API after the scene exists.
- Use URP mobile settings, texture compression, mesh LODs, limited real-time shadows and object pooling where needed.
- Build through the existing Unity GitHub Actions workflow only after valid Unity license secrets are configured privately in repository Actions settings.
- A successful workflow is not enough by itself: install the APK on a physical Android device and test launch, steering, reel, string tension, camera switching, pause/resume and thermal/performance stability.

## Current status

The repository contains gameplay scripts and setup notes, but this specification does not mean the scene, art assets, animation clips or APK have been created or tested. Keep those gates explicit in release notes.
