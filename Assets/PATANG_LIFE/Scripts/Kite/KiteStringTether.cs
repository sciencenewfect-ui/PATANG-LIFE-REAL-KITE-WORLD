using UnityEngine;

namespace PatangLife.Kite
{
    /// <summary>
    /// Approximate spring tether. Assign the kite Rigidbody, reel controller,
    /// and a hand/reel anchor. This is a gameplay approximation, not a
    /// physically validated kite-string simulation.
    /// </summary>
    public sealed class KiteStringTether : MonoBehaviour
    {
        [SerializeField] private Rigidbody kiteBody;
        [SerializeField] private Transform handAnchor;
        [SerializeField] private KiteReelController reel;
        [SerializeField, Min(0f)] private float springStrength = 12f;
        [SerializeField, Min(0f)] private float damping = 2.5f;
        [SerializeField, Min(0f)] private float breakTension = 28f;

        public float CurrentTension { get; private set; }
        public bool IsBroken { get; private set; }

        private void FixedUpdate()
        {
            if (IsBroken || kiteBody == null || handAnchor == null || reel == null)
                return;

            Vector3 offset = kiteBody.worldCenterOfMass - handAnchor.position;
            float distance = offset.magnitude;
            if (distance < 0.001f) return;

            float stretch = Mathf.Max(0f, distance - reel.LineLength);
            Vector3 direction = offset / distance;
            float separatingSpeed = Vector3.Dot(kiteBody.velocity, direction);
            float forceMagnitude = Mathf.Max(0f, stretch * springStrength + separatingSpeed * damping);

            CurrentTension = forceMagnitude;
            if (CurrentTension >= breakTension)
            {
                IsBroken = true;
                return;
            }

            if (forceMagnitude > 0f)
                kiteBody.AddForce(-direction * forceMagnitude, ForceMode.Force);
        }

        public void ResetTether()
        {
            IsBroken = false;
            CurrentTension = 0f;
        }
    }
}