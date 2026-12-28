using UnityEngine;

namespace PatangLife.CameraSystem
{
    public sealed class CameraModeSwitcher : MonoBehaviour
    {
        [SerializeField] private Camera firstPersonCamera;
        [SerializeField] private Camera thirdPersonCamera;
        [SerializeField] private bool startInThirdPerson = true;

        public bool IsThirdPerson { get; private set; }

        private void Start() => SetThirdPerson(startInThirdPerson);

        public void ToggleMode() => SetThirdPerson(!IsThirdPerson);

        public void SetThirdPerson(bool thirdPerson)
        {
            IsThirdPerson = thirdPerson;
            if (firstPersonCamera != null) firstPersonCamera.enabled = !thirdPerson;
            if (thirdPersonCamera != null) thirdPersonCamera.enabled = thirdPerson;
        }
    }
}
