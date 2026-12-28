using UnityEngine;

namespace PatangLife.Kite
{
    /// <summary>
    /// Lightweight opponent kite pilot. Steers toward the player's kite and can trigger
    /// the loss callback when it remains in cutting range. This is a gameplay prototype,
    /// not physical manjha/string-contact simulation.
    /// </summary>
    public sealed class OpponentKiteAIController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform opponentKite;
        [SerializeField] private Transform playerKite;
        [SerializeField] private KiteFlightController flightController;
        [SerializeField] private KiteDuelController duelController;

        [Header("Flight behavior")]
        [SerializeField, Min(0.5f)] private float engageDistance = 24f;
        [SerializeField, Min(0.1f)] private float steeringGain = 1.4f;
        [SerializeField, Min(0f)] private float verticalBias = 0.15f;
        [SerializeField, Min(0f)] private float maneuverStrength = 0.25f;
        [SerializeField, Min(0.5f)] private float maneuverChangeInterval = 2.5f;

        [Header("Cut attempt")]
        [SerializeField, Min(0.1f)] private float cutDistance = 2.2f;
        [SerializeField, Range(0f, 1f)] private float alignmentThreshold = 0.65f;
        [SerializeField, Min(0.1f)] private float secondsToCut = 4.5f;
        [SerializeField, Min(0f)] private float progressDecayPerSecond = 0.6f;

        private float cutProgress;
        private float nextManeuverTime;
        private Vector2 maneuver;

        public float CutProgress => cutProgress;
        public bool IsEngaged { get; private set; }

        private void Update()
        {
            if (opponentKite == null || playerKite == null ||
                flightController == null || duelController == null ||
                duelController.Outcome != KiteDuelOutcome.None)
            {
                IsEngaged = false;
                return;
            }

            Vector3 offset = playerKite.position - opponentKite.position;
            float distance = offset.magnitude;
            IsEngaged = distance <= engageDistance;

            if (!IsEngaged)
            {
                cutProgress = Mathf.MoveTowards(cutProgress, 0f,
                    progressDecayPerSecond * Time.deltaTime);
                flightController.SetSteering(Vector2.zero);
                return;
            }

            if (Time.time >= nextManeuverTime)
            {
                maneuver = Random.insideUnitCircle * maneuverStrength;
                nextManeuverTime = Time.time + maneuverChangeInterval;
            }

            Vector3 localTarget = opponentKite.InverseTransformDirection(offset.normalized);
            Vector2 steering = new Vector2(
                Mathf.Clamp(localTarget.x * steeringGain + maneuver.x, -1f, 1f),
                Mathf.Clamp(localTarget.y * steeringGain + verticalBias + maneuver.y, -1f, 1f));
            flightController.SetSteering(steering);

            Vector3 toPlayer = offset.normalized;
            Vector3 opponentForward = opponentKite.forward;
            float alignment = Vector3.Dot(opponentForward, toPlayer);
            bool canAttemptCut = distance <= cutDistance && alignment >= alignmentThreshold;

            if (canAttemptCut)
            {
                cutProgress = Mathf.MoveTowards(cutProgress, 1f,
                    Time.deltaTime / secondsToCut);
                if (cutProgress >= 1f)
                {
                    cutProgress = 1f;
                    duelController.CutPlayerKite();
                    flightController.SetSteering(Vector2.zero);
                }
            }
            else
            {
                cutProgress = Mathf.MoveTowards(cutProgress, 0f,
                    progressDecayPerSecond * Time.deltaTime);
            }
        }

        public void ResetAI()
        {
            cutProgress = 0f;
            IsEngaged = false;
            maneuver = Vector2.zero;
            nextManeuverTime = Time.time + maneuverChangeInterval;
            if (flightController != null) flightController.SetSteering(Vector2.zero);
        }
    }
}