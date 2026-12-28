using System.Collections;
using UnityEngine;

namespace PatangLife.Vehicle
{
    /// <summary>Simple hinged boot interaction placeholder for the car preparation loop.</summary>
    public sealed class TrunkInteraction : MonoBehaviour
    {
        [SerializeField] private Transform trunkLid;\n        [SerializeField] private CarIgnitionController ignition;
        [SerializeField] private Vector3 openLocalEuler = new Vector3(-55f, 0f, 0f);
        [SerializeField, Min(0.1f)] private float animationDuration = 0.65f;

        private Quaternion closedRotation;
        private Quaternion openRotation;
        private Coroutine animationRoutine;

        private void Awake()
        {
            if (trunkLid == null) return;\n            if (ignition != null && !ignition.IsParked) return;
            closedRotation = trunkLid.localRotation;
            openRotation = Quaternion.Euler(openLocalEuler) * closedRotation;
        }

        public void ToggleTrunk()
        {
            if (trunkLid == null) return;
            bool opening = Quaternion.Angle(trunkLid.localRotation, closedRotation) < 5f;
            Quaternion target = opening ? openRotation : closedRotation;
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
                float t = Mathf.Clamp01(elapsed / animationDuration);
                trunkLid.localRotation = Quaternion.Slerp(start, target, t);
                yield return null;
            }
            trunkLid.localRotation = target;
            animationRoutine = null;
        }
    }
}
