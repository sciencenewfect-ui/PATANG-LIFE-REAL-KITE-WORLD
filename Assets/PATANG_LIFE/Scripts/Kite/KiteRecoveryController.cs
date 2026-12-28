using UnityEngine;
using PatangLife.Player;

namespace PatangLife.Kite
{
    /// <summary>Lets the player recover a cut kite after it has landed nearby.</summary>
    public sealed class KiteRecoveryController : MonoBehaviour
    {
        [SerializeField] private KiteFallController fallenKite;
        [SerializeField] private Transform player;
        [SerializeField] private PlayerMotor playerMotor;
        [SerializeField, Min(0.5f)] private float pickupRange = 2f;

        public bool HasRecoveredKite { get; private set; }
        public float DistanceToKite
        {
            get
            {
                if (fallenKite == null || player == null) return -1f;
                return Vector3.Distance(player.position, fallenKite.transform.position);
            }
        }

        public bool CanRecover => !HasRecoveredKite && fallenKite != null &&
                                  fallenKite.HasLanded && DistanceToKite <= pickupRange;

        /// <summary>Connect this method to the on-screen Pick Up button.</summary>
        public void TryRecoverKite()
        {
            if (!CanRecover) return;

            HasRecoveredKite = true;
            fallenKite.gameObject.SetActive(false);
            Debug.Log("पतंग मिल गई! अब इसे वापस ले चलो।", this);
        }

        public void ResetRecovery()
        {
            HasRecoveredKite = false;
            if (fallenKite != null) fallenKite.gameObject.SetActive(true);
        }
    }
}