using UnityEngine;
using PatangLife.Kite;

namespace PatangLife.Player
{
    /// <summary>
    /// Adds restrained upper-body and head tracking toward the active kite.
    /// Bone references and local aim axes must be calibrated for the selected Humanoid rig.
    /// </summary>
    public sealed class KiteLookAtDriver : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform characterRoot;
        [SerializeField] private Transform spineOrChest;
        [SerializeField] private Transform head;
        [SerializeField] private KiteFlightController flight;

        [Header("Tracking")]
        [SerializeField, Range(0f, 1f)] private float bodyWeight = 0.28f;
        [SerializeField, Range(0f, 1f)] private float headWeight = 0.72f;
        [SerializeField, Min(0f)] private float followSpeed = 5f;
        [SerializeField, Range(0f, 90f)] private float maxYaw = 65f;
        [SerializeField, Range(0f, 80f)] private float maxPitch = 45f;
        [SerializeField] private Vector3 localAimAxis = Vector3.forward;
        [SerializeField] private Vector3 localUpAxis = Vector3.up;

        private Quaternion spineBaseLocalRotation;
        private Quaternion headBaseLocalRotation;
        private bool hasSpineBase;
        private bool hasHeadBase;

        private void Awake()
        {
            if (characterRoot == null) characterRoot = transform;

            if (spineOrChest != null)
            {
                spineBaseLocalRotation = spineOrChest.localRotation;
                hasSpineBase = true;
            }

            if (head != null)
            {
                headBaseLocalRotation = head.localRotation;
                hasHeadBase = true;
            }

            if (!hasSpineBase && !hasHeadBase)
            {
                Debug.LogWarning("[KiteLookAtDriver] Assign a spine/chest bone and/or head bone. Look tracking is disabled.", this);
                enabled = false;
            }
        }

        private void LateUpdate()
        {
            if (flight == null || characterRoot == null) return;

            Vector3 direction = flight.transform.position - characterRoot.position;
            if (direction.sqrMagnitude < 0.0001f) return;

            Vector3 localDirection = characterRoot.InverseTransformDirection(direction.normalized);
            float yaw = Mathf.Clamp(
                Mathf.Atan2(localDirection.x, localDirection.z) * Mathf.Rad2Deg,
                -maxYaw, maxYaw);
            float pitch = Mathf.Clamp(
                -Mathf.Atan2(localDirection.y, new Vector2(localDirection.x, localDirection.z).magnitude) * Mathf.Rad2Deg,
                -maxPitch, maxPitch);

            Quaternion aimOffset = Quaternion.Euler(pitch, yaw, 0f);
            float blend = 1f - Mathf.Exp(-followSpeed * Time.deltaTime);

            if (hasSpineBase && spineOrChest != null)
            {
                Quaternion target = spineBaseLocalRotation * Quaternion.Slerp(Quaternion.identity, aimOffset, bodyWeight);
                spineOrChest.localRotation = Quaternion.Slerp(spineOrChest.localRotation, target, blend);
            }

            if (hasHeadBase && head != null)
            {
                Quaternion target = headBaseLocalRotation * Quaternion.Slerp(Quaternion.identity, aimOffset, headWeight);
                head.localRotation = Quaternion.Slerp(head.localRotation, target, blend);
            }
        }

        public void RecalibrateBasePose()
        {
            if (spineOrChest != null)
            {
                spineBaseLocalRotation = spineOrChest.localRotation;
                hasSpineBase = true;
            }

            if (head != null)
            {
                headBaseLocalRotation = head.localRotation;
                hasHeadBase = true;
            }
        }
    }
}
