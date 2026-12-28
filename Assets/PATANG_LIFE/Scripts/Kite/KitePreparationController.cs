using UnityEngine;

namespace PatangLife.Kite
{
    /// <summary>
    /// Lightweight kite preparation state: bag opened, kite selected, bridle checked,
    /// and reel/string prepared. Connect the public methods to mobile UI buttons.
    /// </summary>
    public sealed class KitePreparationController : MonoBehaviour
    {
        [Header("Dependencies")]
        [SerializeField] private PatangLife.Vehicle.KiteBagPickup bagPickup;
        [SerializeField] private Transform selectedKiteDisplay;
        [SerializeField] private Transform bridleLeftPoint;
        [SerializeField] private Transform bridleRightPoint;
        [SerializeField] private Transform kiteBridleCenter;
        [SerializeField] private LineRenderer bridleVisual;
        [SerializeField] private GameObject reelVisual;

        [Header("Preparation")]
        [SerializeField, Min(0.05f)] private float bridleBalanceTolerance = 0.12f;

        public bool BagOpened { get; private set; }
        public bool KiteSelected { get; private set; }
        public bool BridleTied { get; private set; }
        public bool ReelPrepared { get; private set; }
        public bool IsReadyToFly => BagOpened && KiteSelected && BridleTied && ReelPrepared;
        public string Status { get; private set; } = "बैग लेकर आएँ";

        public void OpenBag()
        {
            if (bagPickup != null && !bagPickup.IsCarried)
            {
                Status = "पहले पतंगों का बैग उठाएँ";
                return;
            }
            BagOpened = true;
            Status = "बैग खुल गया — पतंग चुनें";
        }

        public void SelectKite(Transform kite)
        {
            if (!BagOpened || kite == null) return;
            if (selectedKiteDisplay != null)
            {
                selectedKiteDisplay.gameObject.SetActive(true);
                kite.gameObject.SetActive(false);
                selectedKiteDisplay.SetPositionAndRotation(kite.position, kite.rotation);
            }
            KiteSelected = true;
            BridleTied = false;
            ReelPrepared = false;
            Status = "पतंग चुनी गई — अब कन्नी बाँधें";
        }

        public void TieBridle()
        {
            if (!KiteSelected || bridleLeftPoint == null || bridleRightPoint == null ||
                kiteBridleCenter == null)
            {
                Status = "पतंग और कन्नी के points सेट करें";
                return;
            }

            float leftDistance = Vector3.Distance(bridleLeftPoint.position, kiteBridleCenter.position);
            float rightDistance = Vector3.Distance(bridleRightPoint.position, kiteBridleCenter.position);
            float difference = Mathf.Abs(leftDistance - rightDistance);
            if (difference > bridleBalanceTolerance)
            {
                BridleTied = false;
                Status = "कन्नी का संतुलन ठीक करें";
                return;
            }

            BridleTied = true;
            if (bridleVisual != null)
            {
                bridleVisual.positionCount = 3;
                bridleVisual.useWorldSpace = true;
                bridleVisual.SetPosition(0, bridleLeftPoint.position);
                bridleVisual.SetPosition(1, kiteBridleCenter.position);
                bridleVisual.SetPosition(2, bridleRightPoint.position);
            }
            Status = "कन्नी संतुलित है — चरखी तैयार करें";
        }

        public void PrepareReel()
        {
            if (!BridleTied)
            {
                Status = "पहले कन्नी का संतुलन ठीक करें";
                return;
            }
            ReelPrepared = true;
            if (reelVisual != null) reelVisual.SetActive(true);
            Status = "पतंग उड़ाने की तैयारी पूरी";
        }

        public void ResetPreparation()
        {
            BagOpened = false;
            KiteSelected = false;
            BridleTied = false;
            ReelPrepared = false;
            Status = "बैग लेकर आएँ";
            if (bridleVisual != null) bridleVisual.positionCount = 0;
            if (reelVisual != null) reelVisual.SetActive(false);
        }
    }
}