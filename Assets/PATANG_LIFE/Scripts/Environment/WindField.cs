using UnityEngine;

namespace PatangLife.Environment
{
    /// <summary>Simple tunable wind field for early kite-flight prototyping.</summary>
    public sealed class WindField : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float baseSpeed = 4.5f;
        [SerializeField, Min(0f)] private float gustStrength = 1.5f;
        [SerializeField, Min(0.01f)] private float gustFrequency = 0.18f;
        [SerializeField] private Vector3 prevailingDirection = new Vector3(1f, 0.08f, 0.25f);

        public Vector3 Direction
        {
            get
            {
                Vector3 direction = prevailingDirection;
                direction.y += Mathf.Sin(Time.time * gustFrequency) * 0.035f;
                return direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector3.forward;
            }
        }

        public float Speed
        {
            get
            {
                float gust = (Mathf.PerlinNoise(Time.time * gustFrequency, 0.37f) - 0.5f) * 2f;
                return Mathf.Max(0f, baseSpeed + gust * gustStrength);
            }
        }

        public Vector3 Velocity => Direction * Speed;

        private void OnValidate()
        {
            if (prevailingDirection.sqrMagnitude < 0.0001f)
                prevailingDirection = Vector3.forward;
        }
    }
}
