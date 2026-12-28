using UnityEngine;
using PatangLife.Friends;

namespace PatangLife.Kite
{
    /// <summary>
    /// Proximity-and-hold pech prototype. It does not simulate abrasive string contact.
    /// </summary>
    public sealed class KiteDuelController : MonoBehaviour
    {
        [SerializeField] private Transform playerKite;
        [SerializeField] private Transform opponentKite;
        [SerializeField] private FriendGroupDirector friendGroup;
        [SerializeField] private KiteFallController opponentFallController;
        [SerializeField, Min(0.1f)] private float clashDistance = 2.2f;
        [SerializeField, Min(0.1f)] private float secondsToCut = 3.5f;
        [SerializeField, Min(0f)] private float progressDecayPerSecond = 0.8f;

        private bool clashHeld;
        private bool alreadyCut;
        public float ClashProgress { get; private set; }
        public bool IsOpponentCut => alreadyCut;
        public bool IsInClashRange { get; private set; }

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
            clashHeld = false;
            Vector3 cutPosition = opponentKite.position;
            if (opponentFallController != null)
                opponentFallController.StartFalling();
            if (friendGroup != null)
            {
                friendGroup.AnnounceKiteCut(cutPosition);
                friendGroup.AnnounceDuelResult(true);
            }
            Debug.Log("Woh kaata! Opponent kite cut.", this);
        }

        public void ResetDuel()
        {
            ClashProgress = 0f;
            IsInClashRange = false;
            alreadyCut = false;
            clashHeld = false;
        }
    }
}