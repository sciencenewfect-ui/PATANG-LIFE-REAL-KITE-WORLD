# Natural kite-look body animation setup

## Purpose
`KiteLookAtDriver` adds a restrained look-at response so the character's head and upper torso can follow the active kite while the Animator continues to play authored body animations.

## Scene wiring
1. Use a valid Humanoid character with authored idle and kite-control clips.
2. Add this component to the character root or a dedicated animation-control object.
3. Assign the character root.
4. Assign the chest/spine bone and head bone from the selected model's actual hierarchy.
5. Assign the kite's `KiteFlightController` component.
6. Start with Body Weight around 0.2–0.3 and Head Weight around 0.6–0.75.
7. Tune Max Yaw and Max Pitch so the neck and spine do not twist unnaturally.
8. Test with the Animator and Hand IK active together.

## Rig calibration
Humanoid models differ in bone orientation and proportions. The driver uses the character root's local forward/up convention to calculate the desired look direction, then applies a local Euler offset to the assigned bones. Validate this convention on the actual model; adjust the rig or code if its local bone axes differ.

## Important integration note
This is a procedural additive-style look response, not a replacement for authored animation. It does not create the character, rig, Avatar, animation clips, or Animator Controller. The selected character must be visually tested for clipping, neck twisting, shoulder deformation, and interaction with the two-hand IK constraints. For production, consider moving this behavior into a dedicated Animation Rigging Multi-Aim constraint layer if the rig requires more precise axis control.
