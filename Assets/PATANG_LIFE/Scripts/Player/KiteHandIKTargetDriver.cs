using UnityEngine;
using PatangLife.Kite;

namespace PatangLife.Player
{
    /// <summary>
    /// Moves hand IK targets for Animation Rigging TwoBoneIK constraints.
    /// Assign the targets as the Left/Right Hand IK constraint targets in the Rig.
    /// This positions targets only; the rigged humanoid and constraints must exist.
    /// </summary>
    public sealed class KiteHandIKTargetDriver : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform characterRoot;
        [SerializeField] private Transform leftHandTarget;
        [SerializeField] private Transform rightHandTarget;
        [SerializeField] private KiteFlightController flight;
        [SerializeField] private KiteReelController reel;
        [SerializeField] private KiteStringTether tether;

        [Header("Target positions in character-root local space")]
        [SerializeField] private Vector3 leftRestOffset = new Vector3(-0.28f, 1.28f, 0.38f);
        [SerializeField] private Vector3 rightRestOffset = new Vector3(0.28f, 1.32f, 0.46f);
        [SerializeField, Min(0f)] private float steeringReach = 0.12f;
        [SerializeField, Min(0f)] private float reelPullReach = 0.10f;
        [SerializeField, Min(0f)] private float tensionSpread = 0.06f;
        [SerializeField, Min(0f)] private float followSpeed = 12f;

        private void Awake()
        {
            if (characterRoot == null) characterRoot = transform;
            if (leftHandTarget == null || rightHandTarget == null)
            {
                Debug.LogWarning("[KiteHandIKTargetDriver] Assign both hand target transforms. Hand IK target motion is disabled.", this);
                enabled = false;
            }
        }

        private void LateUpdate()
        {
            if (characterRoot == null || leftHandTarget == null || rightHandTarget == null) return;

            Vector2 steer = flight != null ? flight.CurrentSteering : Vector2.zero;
            float reelInput = reel != null ? reel.ReelInput : 0f;
            float tension01 = tether != null
                ? Mathf.Clamp01(tether.CurrentTension / 28f)
                : 0f;

            Vector3 steeringOffset = new Vector3(steer.x, steer.y * 0.55f, 0f) * steeringReach;
            Vector3 pullOffset = Vector3.back * (Mathf.Max(0f, reelInput) * reelPullReach);
            Vector3 spreadOffset = Vector3.right * (tension01 * tensionSpread);

            Vector3 leftLocal = leftRestOffset + steeringOffset + pullOffset - spreadOffset;
            Vector3 rightLocal = rightRestOffset + steeringOffset + pullOffset + spreadOffset;

            MoveTarget(leftHandTarget, characterRoot.TransformPoint(leftLocal));
            MoveTarget(rightHandTarget, characterRoot.TransformPoint(rightLocal));
        }

        private void MoveTarget(Transform target, Vector3 worldPosition)
        {
            float blend = 1f - Mathf.Exp(-followSpeed * Time.deltaTime);
            target.position = Vector3.Lerp(target.position, worldPosition, blend);
        }
    }
}
