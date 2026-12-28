using System;
using UnityEngine;
using PatangLife.Friends;

namespace PatangLife.Kite
{
    public enum KiteDuelOutcome { None, PlayerWon, PlayerLost }

    /// <summary>
    /// Proximity-and-hold pech prototype. It does not simulate abrasive string contact.
    /// </summary>
    public sealed class KiteDuelController : MonoBehaviour
    {
        [SerializeField] private Transform playerKite;
        [SerializeField] private Transform opponentKite;
        [SerializeField] private FriendGroupDirector friendGroup;
        [SerializeField] private KiteFallController playerFallController;
        [SerializeField] private KiteFallController opponentFallController;
        [SerializeField, Min(0.1f)] private float clashDistance = 2.2f;
        [SerializeField, Min(0.1f)] private float secondsToCut = 3.5f;
        [SerializeField, Min(0f)] private float progressDecayPerSecond = 0.8f;

        private bool clashHeld;
        private bool alreadyCut;
        public float ClashProgress { get; private set; }
        public bool IsOpponentCut { get; private set; }
        public bool IsPlayerKiteCut { get; private set; }
        public bool IsInClashRange { get; private set; }
        public KiteDuelOutcome Outcome { get; private set; }
        public event Action<KiteDuelOutcome> DuelFinished;

        public void SetClashInput(bool held) => clashHeld = held;

        private void Update()
        {
            if (alreadyCut || playerKite == null || opponentKite == null)
            {
                IsInClashRange = false;
                return;
            }

            IsInClashRange = Vector3.Distance(playerKite.position, opponentKite.position) <= clashDistance;
            if (clashHeld && IsInClashRange)
            {
                ClashProgress = Mathf.MoveTowards(ClashProgress, 1f,
                    Time.deltaTime / Mathf.Max(0.1f, secondsToCut));
                if (ClashProgress >= 1f) CutOpponentKite();
            }
            else
            {
                ClashProgress = Mathf.MoveTowards(ClashProgress, 0f,
                    progressDecayPerSecond * Time.deltaTime);
            }
        }

        private void CutOpponentKite()
        {
            if (alreadyCut) return;
            alreadyCut = true;
            IsOpponentCut = true;
            clashHeld = false;
            Vector3 cutPosition = opponentKite.position;
            if (opponentFallController != null) opponentFallController.StartFalling();
            FinishDuel(KiteDuelOutcome.PlayerWon, true, cutPosition);
        }

        /// <summary>Call when the opponent's gameplay logic cuts the player's kite.</summary>
        public void CutPlayerKite()
        {
            if (alreadyCut) return;
            alreadyCut = true;
            IsPlayerKiteCut = true;
            clashHeld = false;
            Vector3 cutPosition = playerKite != null ? playerKite.position : transform.position;
            if (playerFallController != null) playerFallController.StartFalling();
            FinishDuel(KiteDuelOutcome.PlayerLost, false, cutPosition);
        }

        private void FinishDuel(KiteDuelOutcome outcome, bool announceCutToFriends, Vector3 cutPosition)
        {
            Outcome = outcome;
            if (announceCutToFriends && friendGroup != null)
                friendGroup.AnnounceKiteCut(cutPosition);
            if (friendGroup != null)
                friendGroup.AnnounceDuelResult(outcome == KiteDuelOutcome.PlayerWon);
            DuelFinished?.Invoke(outcome);
            Debug.Log(outcome == KiteDuelOutcome.PlayerWon
                ? "Woh kaata! Player wins the kite duel."
                : "Player kite cut. Opponent wins the kite duel.", this);
        }

        public void ResetDuel()
        {
            ClashProgress = 0f;
            IsInClashRange = false;
            alreadyCut = false;
            IsOpponentCut = false;
            IsPlayerKiteCut = false;
            Outcome = KiteDuelOutcome.None;
            clashHeld = false;
        }
    }
}