using UnityEngine;

namespace PatangLife.Kite
{
    /// <summary>Connects completed kite preparation to a first playable launch action.</summary>
    public sealed class KiteLaunchController : MonoBehaviour
    {
        [SerializeField] private KitePreparationController preparation;
        [SerializeField] private KiteFlightController flight;
        [SerializeField] private KiteStringTether tether;
        [SerializeField] private Rigidbody kiteBody;
        [SerializeField] private Transform launchAnchor;
        [SerializeField, Min(0f)] private float launchImpulse = 3.5f;
        [SerializeField] private Vector3 launchDirection = new Vector3(0f, 0.65f, 1f);

        public bool HasLaunched { get; private set; }
        public string Status { get; private set; } = "पतंग की तैयारी करें";

        private void Awake()
        {
            if (flight != null) flight.enabled = false;
            if (tether != null) tether.enabled = false;
        }

        public void LaunchKite()
        {
            if (HasLaunched) return;
            if (preparation == null || !preparation.IsReadyToFly)
            {
                Status = "पहले पतंग, कन्नी और चरखी तैयार करें";
                return;
            }
            if (kiteBody == null || flight == null || launchAnchor == null)
            {
                Status = "Launch system के references जोड़ें";
                return;
            }

            kiteBody.transform.SetPositionAndRotation(launchAnchor.position, launchAnchor.rotation);
            kiteBody.velocity = Vector3.zero;
            kiteBody.angularVelocity = Vector3.zero;
            kiteBody.isKinematic = false;
            flight.enabled = true;
            if (tether != null)
            {
                tether.ResetTether();
                tether.enabled = true;
            }

            Vector3 direction = launchAnchor.TransformDirection(launchDirection.normalized);
            kiteBody.AddForce(direction * launchImpulse, ForceMode.Impulse);
            HasLaunched = true;
            Status = "पतंग हवा में है — धागा संभालें";
        }

        public void ResetLaunch()
        {
            HasLaunched = false;
            if (flight != null) flight.enabled = false;
            if (tether != null)
            {
                tether.enabled = false;
                tether.ResetTether();
            }
            if (kiteBody != null)
            {
                kiteBody.velocity = Vector3.zero;
                kiteBody.angularVelocity = Vector3.zero;
            }
            Status = "पतंग की तैयारी करें";
        }
    }
}