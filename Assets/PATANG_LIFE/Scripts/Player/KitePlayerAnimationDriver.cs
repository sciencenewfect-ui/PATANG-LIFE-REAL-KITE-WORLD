using UnityEngine;
using PatangLife.Kite;

namespace PatangLife.Player
{
    /// <summary>
    /// Feeds live kite/reel state into a humanoid Animator.
    /// Animator Controller must define the parameter names below and contain
    /// authored human animation clips; this script does not create animations.
    /// </summary>
    public sealed class KitePlayerAnimationDriver : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Animator animator;
        [SerializeField] private KiteFlightController flight;
        [SerializeField] private KiteStringTether tether;
        [SerializeField] private KiteReelController reel;

        [Header("Animator parameter names")]
        [SerializeField] private string steeringXParameter = "KiteSteerX";
        [SerializeField] private string steeringYParameter = "KiteSteerY";
        [SerializeField] private string reelParameter = "ReelInput";
        [SerializeField] private string tensionParameter = "LineTension";
        [SerializeField] private string flyingParameter = "KiteFlying";

        [Header("Smoothing")]
        [SerializeField, Min(0f)] private float dampTime = 0.12f;
        [SerializeField, Min(0.01f)] private float maxTensionForAnimation = 28f;

        private int steeringXHash;
        private int steeringYHash;
        private int reelHash;
        private int tensionHash;
        private int flyingHash;
        private bool hasAnimator;

        private void Awake()
        {
            hasAnimator = animator != null;
            if (!hasAnimator) return;

            steeringXHash = Animator.StringToHash(steeringXParameter);
            steeringYHash = Animator.StringToHash(steeringYParameter);
            reelHash = Animator.StringToHash(reelParameter);
            tensionHash = Animator.StringToHash(tensionParameter);
            flyingHash = Animator.StringToHash(flyingParameter);
        }

        private void Update()
        {
            if (!hasAnimator || !animator.isActiveAndEnabled) return;

            Vector2 steering = flight != null ? flight.CurrentSteering : Vector2.zero;
            float reelInput = reel != null ? reel.ReelInput : 0f;
            float tension = tether != null
                ? Mathf.Clamp01(tether.CurrentTension / maxTensionForAnimation)
                : 0f;
            bool flying = flight != null && flight.enabled;

            animator.SetFloat(steeringXHash, steering.x, dampTime, Time.deltaTime);
            animator.SetFloat(steeringYHash, steering.y, dampTime, Time.deltaTime);
            animator.SetFloat(reelHash, reelInput, dampTime, Time.deltaTime);
            animator.SetFloat(tensionHash, tension, dampTime, Time.deltaTime);
            animator.SetBool(flyingHash, flying);
        }
    }
}
