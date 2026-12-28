using UnityEngine;

namespace PatangLife.Vehicle
{
    /// <summary>Pickup/drop interaction for a kite bag, optionally gated by an open trunk.</summary>
    public sealed class KiteBagPickup : MonoBehaviour
    {
        [SerializeField] private Transform carrySocket;
        [SerializeField] private TrunkInteraction trunk;
        [SerializeField] private bool requireOpenTrunk = true;
        [SerializeField] private KeyCode desktopTestKey = KeyCode.E;
        private Rigidbody body;
        private bool isCarried;
        public bool IsCarried => isCarried;

        private void Awake() { body = GetComponent<Rigidbody>(); }

        private void Update()
        {
            if (Application.isEditor && UnityEngine.Input.GetKeyDown(desktopTestKey))
                TogglePickup();
        }

        public void TogglePickup()
        {
            if (carrySocket == null) return;
            if (!isCarried && requireOpenTrunk && (trunk == null || !trunk.IsOpen)) return;
            isCarried = !isCarried;
            if (isCarried)
            {
                if (body != null)
                {
                    body.isKinematic = true;
                    body.velocity = Vector3.zero;
                    body.angularVelocity = Vector3.zero;
                }
                transform.SetParent(carrySocket, false);
                transform.localPosition = Vector3.zero;
                transform.localRotation = Quaternion.identity;
            }
            else
            {
                transform.SetParent(null, true);
                if (body != null) body.isKinematic = false;
            }
        }
    }
}