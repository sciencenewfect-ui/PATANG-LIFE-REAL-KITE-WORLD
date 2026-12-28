using UnityEngine;

namespace PatangLife.Vehicle
{
    /// <summary>
    /// Simple Rigidbody arcade driving prototype. Requires a Rigidbody and
    /// a Collider-based car body; not a wheel/suspension simulation.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class CarDriveController : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float acceleration = 10f;
        [SerializeField, Min(0f)] private float reverseAcceleration = 5f;
        [SerializeField, Min(0f)] private float maxForwardSpeed = 16f;
        [SerializeField, Min(0f)] private float maxReverseSpeed = 5f;
        [SerializeField, Min(0f)] private float steeringTorque = 4f;
        [SerializeField, Min(0f)] private float brakeStrength = 8f;

        private Rigidbody body;
        private float throttle;
        private float steering;
        private bool braking;\n        private bool engineRunning = true;\n        private bool parkingBrake;

        public float SpeedKmh => body == null ? 0f : body.velocity.magnitude * 3.6f;\n        public bool EngineRunning => engineRunning;\n        public bool ParkingBrakeEngaged => parkingBrake;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.centerOfMass += Vector3.down * 0.35f;
        }

        public void SetDriveInput(float value) => throttle = Mathf.Clamp(value, -1f, 1f);
        public void SetSteeringInput(float value) => steering = Mathf.Clamp(value, -1f, 1f);
        public void SetBrake(bool value) => braking = value;\n        public void SetEngineRunning(bool value) => engineRunning = value;\n        public void SetParkingBrake(bool value) => parkingBrake = value;

        private void FixedUpdate()
        {
            if (body == null) return;

            Vector3 localVelocity = transform.InverseTransformDirection(body.velocity);
            float forwardSpeed = localVelocity.z;

            if (engineRunning && !parkingBrake && throttle > 0f && forwardSpeed < maxForwardSpeed)
                body.AddForce(transform.forward * (throttle * acceleration), ForceMode.Acceleration);
            else if (engineRunning && !parkingBrake && throttle < 0f && forwardSpeed > -maxReverseSpeed)
                body.AddForce(transform.forward * (throttle * reverseAcceleration), ForceMode.Acceleration);

            float steeringAuthority = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / 2f);
            float direction = forwardSpeed >= 0f ? 1f : -1f;
            body.AddTorque(Vector3.up * (steering * steeringTorque * steeringAuthority * direction),
                ForceMode.Acceleration);

            if (braking || parkingBrake)
            {
                Vector3 planarVelocity = Vector3.ProjectOnPlane(body.velocity, Vector3.up);
                body.AddForce(-planarVelocity * brakeStrength, ForceMode.Acceleration);
            }
        }

        public void StopControls()
        {
            throttle = 0f;
            steering = 0f;
            braking = true;
        }
    }
}