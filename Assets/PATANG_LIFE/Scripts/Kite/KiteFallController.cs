using UnityEngine;
using PatangLife.Environment;

namespace PatangLife.Kite
{
    /// <summary>Enables gravity and wind drift after a kite is cut, then reports landing.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class KiteFallController : MonoBehaviour
    {
        [SerializeField] private WindField wind;
        [SerializeField, Min(0f)] private float windDrift = 0.18f;
        [SerializeField, Min(0f)] private float terminalSpeed = 12f;
        [SerializeField, Min(0.01f)] private float groundCheckDistance = 0.35f;
        [SerializeField] private LayerMask groundMask = ~0;

        private Rigidbody body;
        public bool IsFalling { get; private set; }
        public bool HasLanded { get; private set; }
        public Vector3 LandingPosition { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        public void StartFalling()
        {
            if (IsFalling || HasLanded) return;
            IsFalling = true;
            body.isKinematic = false;
            body.useGravity = true;
            body.AddTorque(Random.insideUnitSphere * 1.8f, ForceMode.Impulse);
        }

        private void FixedUpdate()
        {
            if (!IsFalling || HasLanded || body == null) return;

            if (wind != null)
                body.AddForce(wind.Velocity * windDrift, ForceMode.Acceleration);

            body.velocity = Vector3.ClampMagnitude(body.velocity, terminalSpeed);

            if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit,
                    groundCheckDistance, groundMask, QueryTriggerInteraction.Ignore))
            {
                HasLanded = true;
                IsFalling = false;
                LandingPosition = hit.point;
                body.velocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
                body.isKinematic = true;
                transform.position = hit.point;
            }
        }
    }
}