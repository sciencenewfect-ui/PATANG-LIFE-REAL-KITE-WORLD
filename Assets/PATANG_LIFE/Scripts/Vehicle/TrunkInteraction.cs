using System.Collections;
using UnityEngine;

namespace PatangLife.Vehicle
{
    /// <summary>Hinged trunk interaction; optionally requires the car to be parked.</summary>
    public sealed class TrunkInteraction : MonoBehaviour
    {
        [SerializeField] private Transform trunkLid;
        [SerializeField] private CarIgnitionController ignition;
        [SerializeField] private Vector3 openLocalEuler = new Vector3(-55f, 0f, 0f);
        [SerializeField, Min(0.1f)] private float animationDuration = 0.65f;
        private Quaternion closedRotation;
        private Quaternion openRotation;
        private Coroutine animationRoutine;
        public bool IsOpen { get; private set; }

        private void Awake()
        {
            if (trunkLid == null) return;
            closedRotation = trunkLid.localRotation;
            openRotation = Quaternion.Euler(openLocalEuler) * closedRotation;
        }

        public void ToggleTrunk()
        {
            if (trunkLid == null) return;
            if (ignition != null && !ignition.IsParked) return;
            IsOpen = !IsOpen;
            Quaternion target = IsOpen ? openRotation : closedRotation;
            if (animationRoutine != null) StopCoroutine(animationRoutine);
            animationRoutine = StartCoroutine(AnimateLid(target));
        }

        private IEnumerator AnimateLid(Quaternion target)
        {
            Quaternion start = trunkLid.localRotation;
            float elapsed = 0f;
            while (elapsed < animationDuration)
            {
                elapsed += Time.deltaTime;
                trunkLid.localRotation = Quaternion.Slerp(start, target,
                    Mathf.Clamp01(elapsed / animationDuration));
                yield return null;
            }
            trunkLid.localRotation = target;
            animationRoutine = null;
        }
    }
}