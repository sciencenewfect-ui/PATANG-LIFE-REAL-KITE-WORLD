using UnityEngine;
using UnityEngine.Animations.Rigging;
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
        [SerializeField] private KiteLaunchController launch;

        [Header("Hand IK blend")]
        [SerializeField] private TwoBoneIKConstraint leftHandIK;
        [SerializeField] private TwoBoneIKConstraint rightHandIK;
        [SerializeField, Range(0f, 1f)] private float engagedIKWeight = 1f;
        [SerializeField, Min(0f)] private float ikBlendSpeed = 5f;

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

            UpdateIKWeight();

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

        private void UpdateIKWeight()
        {
            bool engaged = launch != null && launch.HasLaunched;
            float targetWeight = engaged ? engagedIKWeight : 0f;
            float blend = 1f - Mathf.Exp(-ikBlendSpeed * Time.deltaTime);

            if (leftHandIK != null)
                leftHandIK.weight = Mathf.Lerp(leftHandIK.weight, targetWeight, blend);
            if (rightHandIK != null)
                rightHandIK.weight = Mathf.Lerp(rightHandIK.weight, targetWeight, blend);
        }

        private void MoveTarget(Transform target, Vector3 worldPosition)
        {
            float blend = 1f - Mathf.Exp(-followSpeed * Time.deltaTime);
            target.position = Vector3.Lerp(target.position, worldPosition, blend);
        }
    }
}
