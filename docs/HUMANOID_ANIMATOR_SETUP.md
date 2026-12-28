# Humanoid Animator setup — PATANG LIFE

This is the integration contract for the first realistic rooftop-player scene. It does **not** supply a character model, animation clips, or a finished Animator Controller.

## 1. Character asset requirements

Use a properly rigged humanoid model with a Unity Humanoid Avatar. The rig must include upper/lower arms, hands, fingers, spine, shoulders, and head. The kite-flying pose needs both hands available for string/handle interaction. Avoid a static mannequin or a 2D cut-out.

Required authored clips (create or license them with appropriate usage rights):

- Idle/standing on rooftop, with subtle breathing and weight shifts.
- Kite launch / raising arms.
- Continuous kite-control pose with natural shoulder, elbow, wrist, and torso movement.
- Reel/pull and release actions.
- Look-up / track-kite head and upper-body motion.
- Optional walk/turn transitions for later gameplay.

Use in-place clips for the initial rooftop control loop. Root motion should remain disabled unless a later movement controller explicitly owns character translation.

## 2. Animator parameters

Create these exact parameters in the Animator Controller:

| Name | Type | Range / meaning |
|---|---|---|
| `KiteSteerX` | Float | Horizontal steering input, approximately -1 to +1 |
| `KiteSteerY` | Float | Vertical steering input, approximately -1 to +1 |
| `ReelInput` | Float | Reel input; follow the reel controller's signed input convention |
| `LineTension` | Float | Normalized visual tension, 0 to 1 |
| `KiteFlying` | Bool | Flight controller enabled state; not proof that a kite has physically launched |

The `KitePlayerAnimationDriver` reads these values and smooths float updates. It validates names and types at startup; a missing or incorrectly typed parameter is skipped with a warning rather than repeatedly generating Animator errors.

## 3. Suggested state-machine structure

- **GroundedIdle**: default state; idle loop.
- **Prepare/Launch**: triggered by a launch event/trigger supplied by the preparation/launch flow.
- **KiteControl**: locomotion-free control blend tree, driven by `KiteSteerX` and `KiteSteerY`.
- **ReelPull**: blend or additive layer driven by positive/negative `ReelInput`, depending on the project's reel convention.
- **HighTension**: optional additive upper-body pose driven by `LineTension`.
- Return to **GroundedIdle** when the launch/control system reports that kite control has ended.

Do not wire every state transition directly to `KiteFlying` without checking the launch lifecycle: this bool currently reflects whether the flight component is enabled.

## 4. Scene wiring checklist

1. Add the Humanoid model to the rooftop scene and confirm its Avatar is valid.
2. Assign the authored Animator Controller to its Animator.
3. Add `KitePlayerAnimationDriver` to the character root (or a dedicated animation object).
4. Assign Animator, `KiteFlightController`, `KiteStringTether`, and `KiteReelController` references in the Inspector. The Animator can be auto-found among children; gameplay references should be assigned explicitly.
5. Confirm all five parameter names and types match this document.
6. Enter Play Mode and check the Console for missing-reference or parameter warnings.
7. Test idle, steering, reel, and tension separately before tuning blend trees.

## 5. Current limitation / quality gate

The driver only transports gameplay values into an Animator. It does not generate human motion. A realistic result still requires the actual rigged character, authored animation clips, Animator Controller, rooftop scene, lighting/materials, kite/string assets, and device testing. Do not mark the first 3D milestone complete until those assets are present and visually reviewed on an Android device.
