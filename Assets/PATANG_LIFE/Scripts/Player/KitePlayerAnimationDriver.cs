using System.Collections.Generic;
using UnityEngine;
using PatangLife.Kite;

namespace PatangLife.Player
{
    /// <summary>
    /// Feeds kite/reel state into an authored humanoid Animator Controller.
    /// Missing or incorrectly typed parameters are disabled safely and reported once.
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

        private int steeringXHash, steeringYHash, reelHash, tensionHash, flyingHash;
        private bool hasSteeringX, hasSteeringY, hasReel, hasTension, hasFlying;

        private void Awake()
        {
            if (animator == null)
                animator = GetComponentInChildren<Animator>();

            if (animator == null)
            {
                Debug.LogWarning("[KitePlayerAnimationDriver] No Animator assigned or found. Animation input is disabled.", this);
                enabled = false;
                return;
            }

            var parameterTypes = new Dictionary<string, AnimatorControllerParameterType>();
            foreach (var parameter in animator.parameters)
                parameterTypes[parameter.name] = parameter.type;

            hasSteeringX = Validate(parameterTypes, steeringXParameter, AnimatorControllerParameterType.Float);
            hasSteeringY = Validate(parameterTypes, steeringYParameter, AnimatorControllerParameterType.Float);
            hasReel = Validate(parameterTypes, reelParameter, AnimatorControllerParameterType.Float);
            hasTension = Validate(parameterTypes, tensionParameter, AnimatorControllerParameterType.Float);
            hasFlying = Validate(parameterTypes, flyingParameter, AnimatorControllerParameterType.Bool);

            steeringXHash = Animator.StringToHash(steeringXParameter);
            steeringYHash = Animator.StringToHash(steeringYParameter);
            reelHash = Animator.StringToHash(reelParameter);
            tensionHash = Animator.StringToHash(tensionParameter);
            flyingHash = Animator.StringToHash(flyingParameter);
        }

        private bool Validate(
            Dictionary<string, AnimatorControllerParameterType> parameters,
            string parameterName,
            AnimatorControllerParameterType expectedType)
        {
            if (string.IsNullOrWhiteSpace(parameterName) ||
                !parameters.TryGetValue(parameterName, out var actualType) ||
                actualType != expectedType)
            {
                Debug.LogWarning(
                    $"[KitePlayerAnimationDriver] Animator parameter '{parameterName}' is missing or is not {expectedType}. That input will be skipped.",
                    this);
                return false;
            }

            return true;
        }

        private void Update()
        {
            if (animator == null || !animator.isActiveAndEnabled) return;

            Vector2 steering = flight != null ? flight.CurrentSteering : Vector2.zero;
            float reelInput = reel != null ? reel.ReelInput : 0f;
            float tension = tether != null
                ? Mathf.Clamp01(tether.CurrentTension / Mathf.Max(0.01f, maxTensionForAnimation))
                : 0f;
            bool flying = flight != null && flight.enabled;

            if (hasSteeringX) animator.SetFloat(steeringXHash, steering.x, dampTime, Time.deltaTime);
            if (hasSteeringY) animator.SetFloat(steeringYHash, steering.y, dampTime, Time.deltaTime);
            if (hasReel) animator.SetFloat(reelHash, reelInput, dampTime, Time.deltaTime);
            if (hasTension) animator.SetFloat(tensionHash, tension, dampTime, Time.deltaTime);
            if (hasFlying) animator.SetBool(flyingHash, flying);
        }
    }
}
