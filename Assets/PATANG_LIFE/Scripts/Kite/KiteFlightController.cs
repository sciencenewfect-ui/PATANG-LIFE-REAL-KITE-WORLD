using UnityEngine;
using PatangLife.Environment;

namespace PatangLife.Kite
{
    /// <summary>
    /// Early tunable flight approximation. Not a validated aerodynamic model.
    /// Requires a Rigidbody and a WindField reference.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class KiteFlightController : MonoBehaviour
    {
        [SerializeField] private WindField wind;
        [SerializeField, Min(0f)] private float lift = 1.8f;
        [SerializeField, Min(0f)] private float steeringForce = 2f;
        [SerializeField, Min(0f)] private float maxSpeed = 18f;

        private Rigidbody body;
        private Vector2 steering;

        public float StringTension { get; private set; }
        public Vector2 CurrentSteering => steering;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.useGravity = true;
        }

        public void SetSteering(Vector2 value) => steering = Vector2.ClampMagnitude(value, 1f);

        private void FixedUpdate()
        {
            if (wind == null || body == null) return;

            Vector3 airVelocity = wind.Velocity - body.velocity;
            float relativeSpeed = airVelocity.magnitude;
            if (relativeSpeed > 0.01f)
            {
                Vector3 airflow = airVelocity / relativeSpeed;
                Vector3 liftDirection = Vector3.ProjectOnPlane(Vector3.up, airflow).normalized;
                body.AddForce(airflow * (relativeSpeed * 0.35f), ForceMode.Acceleration);
                body.AddForce(liftDirection * (relativeSpeed * lift), ForceMode.Acceleration);
            }

            Vector3 steer = transform.right * steering.x + transform.up * steering.y;
            body.AddForce(steer * steeringForce, ForceMode.Acceleration);
            body.velocity = Vector3.ClampMagnitude(body.velocity, maxSpeed);
            StringTension = Mathf.Clamp01(body.velocity.magnitude / Mathf.Max(1f, maxSpeed));
        }
    }
}
