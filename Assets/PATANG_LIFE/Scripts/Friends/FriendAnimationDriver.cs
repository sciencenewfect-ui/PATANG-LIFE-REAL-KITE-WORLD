using UnityEngine;

namespace PatangLife.Friends
{
    /// <summary>Optional Animator bridge for friend movement states and dialogue gestures.</summary>
    [RequireComponent(typeof(FriendBrain))]
    public sealed class FriendAnimationDriver : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [Header("Animator bool parameters")]
        [SerializeField] private string walkingParameter = "IsWalking";
        [SerializeField] private string preparingParameter = "IsPreparing";
        [SerializeField] private string flyingParameter = "IsFlying";
        [SerializeField] private string chasingParameter = "IsChasing";
        [Header("Animator trigger parameters")]
        [SerializeField] private string talkTrigger = "Talk";
        [SerializeField] private string happyTrigger = "Happy";
        [SerializeField] private string challengeTrigger = "Challenge";
        [SerializeField] private string chaseTrigger = "Cheer";

        private FriendBrain brain;

        private void Awake()
        {
            brain = GetComponent<FriendBrain>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
        }

        private void OnEnable()
        {
            if (brain == null) brain = GetComponent<FriendBrain>();
            brain.DialogueSpoken += OnDialogue;
            brain.ActivityChanged += OnActivityChanged;
            ApplyActivity(brain.Activity);
        }

        private void OnDisable()
        {
            if (brain == null) return;
            brain.DialogueSpoken -= OnDialogue;
            brain.ActivityChanged -= OnActivityChanged;
        }

        private void OnActivityChanged(FriendActivity activity) => ApplyActivity(activity);

        private void ApplyActivity(FriendActivity activity)
        {
            if (animator == null) return;
            SetBool(walkingParameter, activity == FriendActivity.WalkingToSpot);
            SetBool(preparingParameter, activity == FriendActivity.PreparingKite);
            SetBool(flyingParameter, activity == FriendActivity.FlyingKite);
            SetBool(chasingParameter, activity == FriendActivity.ChasingCutKite);
            if (activity == FriendActivity.ChasingCutKite) Trigger(chaseTrigger);
            if (activity == FriendActivity.PreparingKite) Trigger(challengeTrigger);
        }

        private void OnDialogue(string speaker, string line)
        {
            if (animator == null) return;
            Trigger(talkTrigger);
            if (line.Contains("वाह") || line.Contains("मिल गई")) Trigger(happyTrigger);
        }

        private void SetBool(string parameter, bool value)
        {
            if (!string.IsNullOrEmpty(parameter) && HasParameter(parameter, AnimatorControllerParameterType.Bool))
                animator.SetBool(parameter, value);
        }

        private void Trigger(string parameter)
        {
            if (!string.IsNullOrEmpty(parameter) && HasParameter(parameter, AnimatorControllerParameterType.Trigger))
                animator.SetTrigger(parameter);
        }

        private bool HasParameter(string parameter, AnimatorControllerParameterType type)
        {
            foreach (AnimatorControllerParameter item in animator.parameters)
                if (item.name == parameter && item.type == type) return true;
            return false;
        }
    }
}