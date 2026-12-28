using UnityEngine;
using PatangLife.Friends;

namespace PatangLife.Kite
{
    /// <summary>
    /// Optional race-to-kite component. The first assigned friend to reach
    /// the landing point recovers it and tells the group to regroup.
    /// </summary>
    public sealed class FriendKiteChaseController : MonoBehaviour
    {
        [SerializeField] private KiteFallController fallenKite;
        [SerializeField] private FriendGroupDirector friendGroup;
        [SerializeField] private float checkInterval = 0.25f;

        private float nextCheck;
        public bool FriendRecoveredKite { get; private set; }

        private void Update()
        {
            if (FriendRecoveredKite || fallenKite == null || friendGroup == null ||
                !fallenKite.HasLanded || Time.time < nextCheck)
                return;

            nextCheck = Time.time + Mathf.Max(0.05f, checkInterval);
            FriendBrain winner = friendGroup.GetFirstFriendAtKite();
            if (winner == null) return;

            FriendRecoveredKite = true;
            Debug.Log(winner.DisplayName + ": पतंग मैंने पकड़ ली!", winner);
            fallenKite.gameObject.SetActive(false);
            friendGroup.AnnounceKiteRecovered();
        }

        public void ResetChase()
        {
            FriendRecoveredKite = false;
            nextCheck = 0f;
            if (fallenKite != null) fallenKite.gameObject.SetActive(true);
        }
    }
}