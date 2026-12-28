using UnityEngine;

namespace PatangLife.Kite
{
    [RequireComponent(typeof(LineRenderer))]
    public sealed class KiteStringVisual : MonoBehaviour
    {
        [SerializeField] private Transform handAnchor;
        [SerializeField] private Transform kiteAnchor;
        [SerializeField, Range(2, 64)] private int segments = 24;
        [SerializeField, Min(0f)] private float sag = 0.35f;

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
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)(count - 1);
                Vector3 point = Vector3.Lerp(start, end, t);
                point.y -= Mathf.Sin(t * Mathf.PI) * sag;
                line.SetPosition(i, point);
            }
        }
    }
}
