using UnityEngine;
using PatangLife.Kite;

namespace PatangLife.Input
{
    /// <summary>Connect mobile UI buttons/joysticks to the kite controller.</summary>
    public sealed class KiteInputBridge : MonoBehaviour
    {
        [SerializeField] private KiteFlightController kite;

        public void SetKiteSteering(Vector2 steering)
        {
            if (kite != null) kite.SetSteering(steering);
        }

        public void ClearKiteSteering()
        {
            if (kite != null) kite.SetSteering(Vector2.zero);
        }
    }
}
