using UnityEngine;
using UnityEngine.UI;

namespace PatangLife.Vehicle
{
    /// <summary>Optional Unity UI readout for speed, ignition, and parking status.</summary>
    public sealed class CarDashboardReadout : MonoBehaviour
    {
        [SerializeField] private CarDriveController car;
        [SerializeField] private CarIgnitionController ignition;
        [SerializeField] private Text speedText;
        [SerializeField] private Text ignitionText;
        [SerializeField] private Text gearText;
        [SerializeField] private RectTransform speedNeedle;
        [SerializeField] private float needleMinAngle = 135f;
        [SerializeField] private float needleMaxAngle = -135f;
        [SerializeField] private float displayedMaxSpeed = 180f;

        private void Update()
        {
            if (car == null) return;

            float speed = car.SpeedKmh;
            if (speedText != null)
                speedText.text = Mathf.RoundToInt(speed).ToString("000") + " km/h";

            if (ignitionText != null)
                ignitionText.text = ignition != null && ignition.IsIgnitionOn ? "ENGINE ON" : "ENGINE OFF";

            if (gearText != null)
            {
                if (car.ParkingBrakeEngaged) gearText.text = "P";
                else if (speed < 1f) gearText.text = "N";
                else gearText.text = "D";
            }

            if (speedNeedle != null)
            {
                float normalized = Mathf.Clamp01(speed / Mathf.Max(1f, displayedMaxSpeed));
                float angle = Mathf.Lerp(needleMinAngle, needleMaxAngle, normalized);
                speedNeedle.localRotation = Quaternion.Euler(0f, 0f, angle);
            }
        }
    }
}