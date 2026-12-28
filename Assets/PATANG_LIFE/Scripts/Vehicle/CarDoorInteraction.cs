using System.Collections;
using UnityEngine;

namespace PatangLife.Vehicle
{
    /// <summary>Animated car-door pivot interaction for entering and exiting.</summary>
    public sealed class CarDoorInteraction : MonoBehaviour
    {
        [SerializeField] private Transform doorPivot;
        [SerializeField] private Vector3 openLocalEuler = new Vector3(0f, 62f, 0f);
        [SerializeField] private CarDriveController car;
        [SerializeField, Min(0.1f)] private float animationDuration = 0.45f;
        [SerializeField, Min(0f)] private float safeDoorSpeedKmh = 1f;

        private Quaternion closedRotation;
        private Quaternion openRotation;
        private bool isOpen;
        private Coroutine animationRoutine;

        public bool IsOpen => isOpen;

        private void Awake()
        {
            if (doorPivot == null) return;
            closedRotation = doorPivot.localRotation;
            openRotation = closedRotation * Quaternion.Euler(openLocalEuler);
        }

        public void ToggleDoor()
        {
            if (doorPivot == null) return;
            if (car != null && car.SpeedKmh > safeDoorSpeedKmh) return;
            isOpen = !isOpen;
            Quaternion target = isOpen ? openRotation : closedRotation;
            if (animationRoutine != null) StopCoroutine(animationRoutine);
            animationRoutine = StartCoroutine(AnimateDoor(target));
        }

        private IEnumerator AnimateDoor(Quaternion target)
        {
            Quaternion start = doorPivot.localRotation;
            float elapsed = 0f;
            while (elapsed < animationDuration)
            {
                elapsed += Time.deltaTime;
                doorPivot.localRotation = Quaternion.Slerp(start, target,
                    Mathf.Clamp01(elapsed / animationDuration));
                yield return null;
            }
            doorPivot.localRotation = target;
            animationRoutine = null;
        }
    }
}