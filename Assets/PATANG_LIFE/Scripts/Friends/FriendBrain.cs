using System;
using UnityEngine;
using UnityEngine.AI;

namespace PatangLife.Friends
{
    public enum FriendActivity { Idle, WalkingToSpot, PreparingKite, FlyingKite, ChasingCutKite }

    /// <summary>Offline companion state machine. Requires a baked NavMesh for movement.</summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class FriendBrain : MonoBehaviour
    {
        [SerializeField] private FriendProfile profile;
        [SerializeField] private FriendDialogueBank dialogueBank;
        [SerializeField] private Transform[] flyingSpots;
        [SerializeField, Min(0.5f)] private float decisionInterval = 8f;

        private NavMeshAgent agent;
        private float nextDecision;
        private FriendActivity activity = FriendActivity.Idle;
        private bool hasArrivalTime;
        private float arrivalTime;

        public event Action<string, string> DialogueSpoken;
        public event Action<FriendActivity> ActivityChanged;
        public FriendActivity Activity => activity;
        public string DisplayName => profile != null ? profile.FriendName : gameObject.name;
        public bool HasChaseArrivalTime => hasArrivalTime;
        public float ChaseArrivalTime => arrivalTime;

        private void Awake() { agent = GetComponent<NavMeshAgent>(); }

        private void Start()
        {
            SayGreeting();
            nextDecision = Time.time + UnityEngine.Random.Range(1f, decisionInterval);
        }

        private void Update()
        {
            if (activity == FriendActivity.ChasingCutKite && !hasArrivalTime && HasReachedDestination())
            {
                hasArrivalTime = true;
                arrivalTime = Time.time;
            }
            if (Time.time < nextDecision || activity == FriendActivity.ChasingCutKite) return;
            nextDecision = Time.time + decisionInterval + UnityEngine.Random.Range(0f, 3f);
            ChooseNextActivity();
        }

        private void SetActivity(FriendActivity next)
        {
            if (activity == next) return;
            activity = next;
            ActivityChanged?.Invoke(activity);
        }

        private void ChooseNextActivity()
        {
            if (flyingSpots != null && flyingSpots.Length > 0 && UnityEngine.Random.value < 0.65f)
            {
                Transform spot = flyingSpots[UnityEngine.Random.Range(0, flyingSpots.Length)];
                if (spot != null && agent.isOnNavMesh)
                {
                    SetActivity(FriendActivity.WalkingToSpot);
                    agent.SetDestination(spot.position);
                    return;
                }
            }
            SetActivity(UnityEngine.Random.value < 0.5f ? FriendActivity.PreparingKite : FriendActivity.FlyingKite);
            if (activity == FriendActivity.PreparingKite) SayChallenge();
        }

        public void InteractWithPlayer()
        {
            if (activity == FriendActivity.ChasingCutKite)
            {
                Speak("अभी रुको भाई, पहले कटी पतंग पकड़ लें!");
                return;
            }
            string line = dialogueBank != null ? dialogueBank.GetPlayerInteraction() : "राम-राम भाई!";
            Speak(line);
        }

        public void RespondToPlayerTopic(int topic)
        {
            if (activity == FriendActivity.ChasingCutKite)
            {
                Speak("पहले कटी पतंग पकड़ लें, फिर बात करेंगे!");
                return;
            }
            string response = dialogueBank != null
                ? dialogueBank.GetTopicResponse(topic)
                : "हाँ भाई, बताओ!";
            Speak(response);
        }

        public void ReactToDuelResult(bool won)
        {
            Speak(profile != null ? profile.GetDuelReaction(won) :
                (won ? "वाह भाई! शानदार मुकाबला!" : "कोई बात नहीं, अगली बार जीतेंगे!"));
        }

        public void OnKiteCut(Vector3 landingPosition)
        {
            hasArrivalTime = false;
            arrivalTime = 0f;
            SetActivity(FriendActivity.ChasingCutKite);
            if (agent.isOnNavMesh) agent.SetDestination(landingPosition);
            else Speak("रास्ता नहीं मिला, NavMesh जाँचो!");
            SayCutReaction();
        }

        public bool HasReachedDestination(float tolerance = 1.8f)
        {
            if (agent == null || !agent.isOnNavMesh || agent.pathPending || !agent.hasPath) return false;
            return agent.remainingDistance <= Mathf.Max(tolerance, agent.stoppingDistance);
        }

        public void OnKiteRecovered()
        {
            if (activity != FriendActivity.ChasingCutKite) return;
            Speak("मिल गई पतंग! चलो वापस चलते हैं।");
            ResumeFlying();
        }

        public void ResumeFlying()
        {
            hasArrivalTime = false;
            SetActivity(FriendActivity.Idle);
            if (agent != null && agent.isOnNavMesh) agent.ResetPath();
            nextDecision = Time.time + 1f;
        }

        private void SayGreeting() { if (dialogueBank != null) Speak(dialogueBank.GetGreeting()); }
        private void SayChallenge() { if (dialogueBank != null) Speak(dialogueBank.GetChallenge()); }
        private void SayCutReaction() { if (dialogueBank != null) Speak(dialogueBank.GetCutReaction()); }

        private void Speak(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return;
            Debug.Log(DisplayName + ": " + line, this);
            DialogueSpoken?.Invoke(DisplayName, line);
        }
    }
}