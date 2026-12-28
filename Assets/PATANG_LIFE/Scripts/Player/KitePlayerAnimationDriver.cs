using System.Collections.Generic;
using UnityEngine;
using PatangLife.Kite;

namespace PatangLife.Player
{
    /// <summary>
    /// Feeds locomotion and kite-control state into an authored humanoid Animator.
    /// Missing or incorrectly typed parameters are skipped with a one-time warning.
    /// </summary>
    public sealed class KitePlayerAnimationDriver : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Animator animator;
        [SerializeField] private PlayerMotor playerMotor;
        [SerializeField] private KiteLaunchController launch;
        [SerializeField] private KiteFlightController flight;
        [SerializeField] private KiteStringTether tether;
        [SerializeField] private KiteReelController reel;

        [Header("Animator parameter names")]
        [SerializeField] private string moveXParameter = "MoveX";
        [SerializeField] private string moveYParameter = "MoveY";
        [SerializeField] private string steeringXParameter = "KiteSteerX";
        [SerializeField] private string steeringYParameter = "KiteSteerY";
        [SerializeField] private string reelParameter = "ReelInput";
        [SerializeField] private string tensionParameter = "LineTension";
        [SerializeField] private string flyingParameter = "KiteFlying";
        [SerializeField] private string launchedParameter = "KiteLaunched";

        [Header("Smoothing")]
        [SerializeField, Min(0f)] private float dampTime = 0.12f;
        [SerializeField, Min(0.01f)] private float maxTensionForAnimation = 28f;

        private int moveXHash, moveYHash, steeringXHash, steeringYHash;
        private int reelHash, tensionHash, flyingHash, launchedHash;
        private bool hasMoveX, hasMoveY, hasSteeringX, hasSteeringY;
        private bool hasReel, hasTension, hasFlying, hasLaunched;

        private void Awake()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>();
            if (animator == null)
            {
                Debug.LogWarning("[KitePlayerAnimationDriver] No Animator assigned or found. Animation input is disabled.", this);
                enabled = false;
                return;
            }

            var types = new Dictionary<string, AnimatorControllerParameterType>();
            foreach (var parameter in animator.parameters) types[parameter.name] = parameter.type;

            hasMoveX = Validate(types, moveXParameter, AnimatorControllerParameterType.Float);
            hasMoveY = Validate(types, moveYParameter, AnimatorControllerParameterType.Float);
            hasSteeringX = Validate(types, steeringXParameter, AnimatorControllerParameterType.Float);
            hasSteeringY = Validate(types, steeringYParameter, AnimatorControllerParameterType.Float);
            hasReel = Validate(types, reelParameter, AnimatorControllerParameterType.Float);
            hasTension = Validate(types, tensionParameter, AnimatorControllerParameterType.Float);
            hasFlying = Validate(types, flyingParameter, AnimatorControllerParameterType.Bool);
            hasLaunched = Validate(types, launchedParameter, AnimatorControllerParameterType.Bool);

            moveXHash = Animator.StringToHash(moveXParameter);
            moveYHash = Animator.StringToHash(moveYParameter);
            steeringXHash = Animator.StringToHash(steeringXParameter);
            steeringYHash = Animator.StringToHash(steeringYParameter);
            reelHash = Animator.StringToHash(reelParameter);
            tensionHash = Animator.StringToHash(tensionParameter);
            flyingHash = Animator.StringToHash(flyingParameter);
            launchedHash = Animator.StringToHash(launchedParameter);
        }

        private bool Validate(Dictionary<string, AnimatorControllerParameterType> types, string name,
            AnimatorControllerParameterType expected)
        {
            if (!string.IsNullOrWhiteSpace(name) && types.TryGetValue(name, out var actual) && actual == expected)
                return true;

            Debug.LogWarning($"[KitePlayerAnimationDriver] Animator parameter '{name}' is missing or is not {expected}. That input will be skipped.", this);
            return false;
        }

        private void Update()
        {
            if (animator == null || !animator.isActiveAndEnabled) return;

            Vector2 move = playerMotor != null ? playerMotor.CurrentMoveInput : Vector2.zero;
            Vector2 steering = flight != null ? flight.CurrentSteering : Vector2.zero;
            float reelInput = reel != null ? reel.ReelInput : 0f;
            float tension = tether != null
                ? Mathf.Clamp01(tether.CurrentTension / Mathf.Max(0.01f, maxTensionForAnimation))
                : 0f;
            bool flying = flight != null && flight.enabled;
            bool launched = launch != null && launch.HasLaunched;

            if (hasMoveX) animator.SetFloat(moveXHash, move.x, dampTime, Time.deltaTime);
            if (hasMoveY) animator.SetFloat(moveYHash, move.y, dampTime, Time.deltaTime);
            if (hasSteeringX) animator.SetFloat(steeringXHash, steering.x, dampTime, Time.deltaTime);
            if (hasSteeringY) animator.SetFloat(steeringYHash, steering.y, dampTime, Time.deltaTime);
            if (hasReel) animator.SetFloat(reelHash, reelInput, dampTime, Time.deltaTime);
            if (hasTension) animator.SetFloat(tensionHash, tension, dampTime, Time.deltaTime);
            if (hasFlying) animator.SetBool(flyingHash, flying);
            if (hasLaunched) animator.SetBool(launchedHash, launched);
        }
    }
}