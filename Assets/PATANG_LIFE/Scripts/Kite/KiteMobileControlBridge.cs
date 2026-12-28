using UnityEngine;

namespace PatangLife.Kite
{
    /// <summary>Single mobile UI bridge for steering and reel-in/pay-out controls.</summary>
    public sealed class KiteMobileControlBridge : MonoBehaviour
    {
        [SerializeField] private KiteFlightController flight;
        [SerializeField] private KiteReelController reel;

        public void SetSteering(Vector2 value)
        {
            if (flight != null) flight.SetSteering(value);
        }

        public void StopSteering()
        {
            if (flight != null) flight.SetSteering(Vector2.zero);
        }

        public void ReelIn() { if (reel != null) reel.ReelIn(); }
        public void PayOut() { if (reel != null) reel.PayOut(); }
        public void StopReel() { if (reel != null) reel.StopReel(); }
        public void SetReelInput(float value) { if (reel != null) reel.SetReelInput(value); }
    }
}