using UnityEngine;
using PatangLife.Environment;

namespace PatangLife.Kite
{
    /// <summary>
    /// World-space kite line renderer. Sag responds to tether tension and a
    /// subtle lateral deflection responds to wind. This is a visual approximation;
    /// it does not replace the tether force simulation.
    /// </summary>
    [RequireComponent(typeof(LineRenderer))]
    public sealed class KiteStringVisual : MonoBehaviour
    {
        [SerializeField] private Transform handAnchor;
        [SerializeField] private Transform kiteAnchor;
        [SerializeField] private KiteStringTether tether;
        [SerializeField] private WindField wind;
        [SerializeField, Range(2, 64)] private int segments = 32;
        [SerializeField, Min(0f)] private float sag = 0.35f;
        [SerializeField, Min(0f)] private float windDeflection = 0.08f;
        [SerializeField, Min(0.01f)] private float referenceTension = 12f;

        private LineRenderer line;

        private void Awake()
        {
            line = GetComponent<LineRenderer>();
            line.positionCount = Mathf.Max(2, segments);
            line.useWorldSpace = true;
        }

        private void LateUpdate()
        {
            if (handAnchor == null || kiteAnchor == null || line == null) return;

            int count = Mathf.Max(2, segments);
            if (line.positionCount != count) line.positionCount = count;

            Vector3 start = handAnchor.position;
            Vector3 end = kiteAnchor.position;
            Vector3 windDirection = wind != null ? wind.Direction : Vector3.zero;
            Vector3 span = end - start;
            Vector3 lateralWind = Vector3.ProjectOnPlane(windDirection, span.sqrMagnitude > 0.001f ? span.normalized : Vector3.up);
            if (lateralWind.sqrMagnitude > 0.001f) lateralWind.Normalize();

            float tension01 = tether != null
                ? Mathf.Clamp01(tether.CurrentTension / referenceTension)
                : 0f;
            float currentSag = sag * (1f - tension01 * 0.85f);

            for (int i = 0; i < count; i++)
            {
                float t = i / (float)(count - 1);
                float curve = Mathf.Sin(t * Mathf.PI);
                Vector3 point = Vector3.Lerp(start, end, t);
                point.y -= curve * currentSag;
                point += lateralWind * (curve * windDeflection * (wind != null ? wind.Speed : 0f));
                line.SetPosition(i, point);
            }

            line.enabled = tether == null || !tether.IsBroken;
        }
    }
}
