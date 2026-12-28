using UnityEngine;
using UnityEngine.UI;

namespace PatangLife.Kite
{
    /// <summary>Optional legacy-UI readout for kite line length and tether tension.</summary>
    public sealed class KiteFlightStatusDisplay : MonoBehaviour
    {
        [SerializeField] private KiteReelController reel;
        [SerializeField] private KiteStringTether tether;
        [SerializeField] private KiteLaunchController launch;
        [SerializeField] private Text lineLengthText;
        [SerializeField] private Text tensionText;
        [SerializeField] private Text stateText;
        [SerializeField, Min(0.1f)] private float tensionWarning = 18f;

        private void Update()
        {
            if (reel != null && lineLengthText != null)
                lineLengthText.text = $"धागा: {reel.LineLength:0.0} m";

            if (tether != null && tensionText != null)
            {
                tensionText.text = $"तनाव: {tether.CurrentTension:0.0}";
                tensionText.color = tether.CurrentTension >= tensionWarning
                    ? new Color(1f, 0.35f, 0.25f)
                    : Color.white;
            }

            if (stateText != null)
            {
                if (tether != null && tether.IsBroken)
                    stateText.text = "धागा टूट गया!";
                else if (launch != null)
                    stateText.text = launch.Status;
                else
                    stateText.text = "पतंग नियंत्रण";
            }
        }
    }
}