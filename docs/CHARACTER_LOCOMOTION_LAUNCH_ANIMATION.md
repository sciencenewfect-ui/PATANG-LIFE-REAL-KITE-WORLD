# Character locomotion and kite launch animation integration

This integration extends the animation driver with actual player movement input and the launch controller's launch state. It supplies parameters to an authored Animator Controller; it does not generate animation clips.

## Animator parameters

Create these exact parameters:

| Name | Type | Use |
|---|---|---|
| `MoveX` | Float | Player left/right movement input (-1 to +1) |
| `MoveY` | Float | Player forward/back movement input (-1 to +1) |
| `KiteSteerX` | Float | Kite horizontal steering |
| `KiteSteerY` | Float | Kite vertical steering |
| `ReelInput` | Float | Reel input; positive reels in, negative pays out |
| `LineTension` | Float | Normalized string tension (0 to 1) |
| `KiteFlying` | Bool | Flight component enabled state |
| `KiteLaunched` | Bool | Launch controller's confirmed HasLaunched state |

## Suggested state and blend-tree layout

- **Idle**: default state when MoveX and MoveY are near zero and kite is not launched.
- **Locomotion**: 2D Freeform Directional blend tree driven by MoveX and MoveY. Include idle, forward, backward, left, right, and diagonal clips if available.
- **KitePreparation**: authored preparation/holding pose before launch.
- **KiteLaunch**: launch clip; transition when KiteLaunched becomes true. Use an appropriate exit time and return to KiteControl.
- **KiteControl**: upper-body kite steering blend tree driven by KiteSteerX and KiteSteerY.
- **ReelPull**: additive or upper-body layer driven by ReelInput.
- **HighTension**: subtle upper-body response driven by LineTension.

Use Avatar Masks for upper-body-only layers so kite control does not unnecessarily override the legs. Blend and transition durations must be tuned with the selected clips.

## Scene wiring

1. Assign the character's Animator and Animator Controller.
2. Assign PlayerMotor, KiteLaunchController, KiteFlightController, KiteStringTether, and KiteReelController references.
3. Add the eight parameters above with matching types.
4. Connect the locomotion blend tree and launch/control transitions.
5. Test reset: KiteLaunchController.ResetLaunch should return KiteLaunched to false.
6. Test actual authored clips on the selected Humanoid rig alongside the Hand IK and look-at drivers.

## Current limitation

The launch controller currently exposes a boolean launch state, not a timed animation event. The Animator should use a controlled transition/exit time rather than assuming a precise launch frame. Realistic walking, preparation, launch, and kite-control clips, the character rig, and a Unity scene still need to be supplied and tested.
