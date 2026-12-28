using UnityEngine;
using PatangLife.Friends;

namespace PatangLife.Kite
{
    /// <summary>
    /// Simple proximity-based pech prototype. Two kites must remain close
    /// while the player holds the clash input to build contest progress.
    /// Tune thresholds in the Inspector; this is not real abrasive string physics.
    /// </summary>
    public sealed class KiteDuelController : MonoBehaviour
    {
        [SerializeField] private Transform playerKite;
        [SerializeField] private Transform opponentKite;
        [SerializeField] private FriendGroupDirector friendGroup;\n        [SerializeField] private KiteFallController opponentFallController;
        [SerializeField, Min(0.1f)] private float clashDistance = 2.2f;
        [SerializeField, Min(0.1f)] private float secondsToCut = 3.5f;
        [SerializeField, Min(0f)] private float progressDecayPerSecond = 0.8f;

        private bool clashHeld;
        private bool alreadyCut;
        public float ClashProgress { get; private set; }
        public bool IsOpponentCut => alreadyCut;

        public void SetClashInput(bool held)
        {
            clashHeld = held;
        }

        private void Update()
        {
            if (alreadyCut || playerKite == null || opponentKite == null)
                return;

            bool closeEnough = Vector3.Distance(playerKite.position, opponentKite.position) <= clashDistance;
            if (clashHeld && closeEnough)
            {
                ClashProgress = Mathf.MoveTowards(
                    ClashProgress, 1f, Time.deltaTime / Mathf.Max(0.1f, secondsToCut));
                if (ClashProgress >= 1f)
                    CutOpponentKite();
            }
            else
            {
                ClashProgress = Mathf.MoveTowards(
                    ClashProgress, 0f, progressDecayPerSecond * Time.deltaTime);
            }
        }

        private void CutOpponentKite()
        {
            alreadyCut = true;
            Vector3 landingPoint = opponentKite.position;
            if (friendGroup != null)
                friendGroup.AnnounceKiteCut(landingPoint);
            Debug.Log("Woh kaata! Opponent kite cut.", this);
        }

        public void ResetDuel()
        {
            ClashProgress = 0f;
            alreadyCut = false;
            clashHeld = false;
        }
    }
}