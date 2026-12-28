using UnityEngine;

namespace PatangLife.Vehicle
{
    /// <summary>Prototype pickup/drop interaction for a kite bag prop.</summary>
    public sealed class KiteBagPickup : MonoBehaviour
    {
        [SerializeField] private Transform carrySocket;
        [SerializeField] private KeyCode desktopTestKey = KeyCode.E;

        private Rigidbody body;
        private bool isCarried;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            // Keyboard fallback is for Editor testing; mobile UI should call TogglePickup.
            if (Application.isEditor && UnityEngine.Input.GetKeyDown(desktopTestKey))
                TogglePickup();
        }

        public void TogglePickup()
        {
            if (carrySocket == null) return;

            isCarried = !isCarried;
            if (isCarried)
            {
                if (body != null) body.isKinematic = true;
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
