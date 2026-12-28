using UnityEngine;

namespace PatangLife.Vehicle
{
    /// <summary>Simple ignition and parking-brake interaction for the car prototype.</summary>
    public sealed class CarIgnitionController : MonoBehaviour
    {
        [SerializeField] private CarDriveController car;
        [SerializeField] private AudioSource engineAudio;
        [SerializeField] private float safeStopSpeedKmh = 2f;

        public bool IsIgnitionOn { get; private set; }
        public bool IsParked { get; private set; } = true;\n\n        private void Awake()\n        {\n            if (car != null) car.SetParkingBrake(true);\n        }

        public void ToggleIgnition()
        {
            if (car == null) return;
            if (IsIgnitionOn)
            {
                if (car.SpeedKmh > safeStopSpeedKmh) return;
                IsIgnitionOn = false;
                car.SetEngineRunning(false);
                if (engineAudio != null) engineAudio.Stop();
            }
            else
            {
                IsIgnitionOn = true;
                car.SetEngineRunning(true);
                if (engineAudio != null) engineAudio.Play();
            }
        }

        public void ToggleParkingBrake()
        {
            if (car == null) return;
            IsParked = !IsParked;
            car.SetParkingBrake(IsParked);
        }

        public void SetEngineAudio(AudioSource source)
        {
            engineAudio = source;
        }
    }
}