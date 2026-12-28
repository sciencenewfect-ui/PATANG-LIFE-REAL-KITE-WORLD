using UnityEngine;

namespace PatangLife.Kite
{
    /// <summary>
    /// Prototype reel: negative input pays string out; positive input reels it in.
    /// Connect mobile UI buttons/joystick to SetReelInput.
    /// </summary>
    public sealed class KiteReelController : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float startingLineLength = 18f;
        [SerializeField, Min(1f)] private float minimumLineLength = 3f;
        [SerializeField, Min(1f)] private float maximumLineLength = 180f;
        [SerializeField, Min(0.1f)] private float reelSpeed = 8f;

        private float reelInput;
        public float LineLength { get; private set; }
        public float ReelInput => reelInput;

        private void Awake()
        {
            LineLength = Mathf.Clamp(startingLineLength, minimumLineLength, maximumLineLength);
        }

        public void SetReelInput(float value)
        {
            reelInput = Mathf.Clamp(value, -1f, 1f);
        }

        public void ReelIn() => SetReelInput(1f);
        public void PayOut() => SetReelInput(-1f);
        public void StopReel() => SetReelInput(0f);

        private void Update()
        {
            // Positive input shortens the available line; negative input releases more.
            LineLength = Mathf.Clamp(
                LineLength - reelInput * reelSpeed * Time.deltaTime,
                minimumLineLength,
                maximumLineLength);
        }
    }
}