# Two-hand kite control IK — scene wiring

## Required character rig

- A Unity Humanoid Avatar with valid upper/lower arm and hand bones on both sides.
- An Animator with the authored kite-control animation as the base pose.
- An Animation Rigging Rig layer containing two `TwoBoneIKConstraint` components: one for the left arm and one for the right arm.
- Each constraint's Root/Mid/Tip must reference the corresponding upper arm, lower arm, and hand bones.

## Target objects

Create two empty GameObjects under a stable scene-level IK target parent (not under the animated hand bones):
- `LeftHand_IK_Target`
- `RightHand_IK_Target`

Assign each target to its matching Two Bone IK Constraint. Start with modest target offsets and tune them against the actual character's scale and proportions.

## Driver setup

1. Add `KiteHandIKTargetDriver` to the character root or a dedicated control object.
2. Assign character root, both target transforms, flight controller, reel controller, and tether.
3. Tune the local rest offsets so the hands meet the actual kite handle/string grip pose.
4. Tune steering reach, reel pull reach, tension spread, and follow speed on the real rig.
5. Keep the tether's `handAnchor` assigned to the actual hand/reel anchor transform; do not assign an IK target as a substitute unless the scene design deliberately uses that target as the physical anchor.
6. Test with the actual Animator Controller and RigBuilder in Play Mode. Verify there is no arm over-extension or target snapping.

## Important limitations

The script only moves two target transforms. It does not create a humanoid mesh, Avatar, bones, constraints, RigBuilder, animation clips, or a realistic hand grip. Those assets and components must be authored and wired in the Unity scene. The default offsets are starting values only and must be calibrated for the selected character.
