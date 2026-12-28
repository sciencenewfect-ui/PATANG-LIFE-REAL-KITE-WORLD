using UnityEngine;
using UnityEngine.UI;

namespace PatangLife.Kite
{
    /// <summary>Displays pech range, contest progress, and cut result in legacy Unity UI.</summary>
    public sealed class KiteDuelStatusDisplay : MonoBehaviour
    {
        [SerializeField] private KiteDuelController duel;
        [SerializeField] private Text progressText;
        [SerializeField] private Text stateText;
        [SerializeField] private Slider progressSlider;

        private void Update()
        {
            if (duel == null) return;
            float progress = Mathf.Clamp01(duel.ClashProgress);
            if (progressSlider != null) progressSlider.value = progress;
            if (progressText != null) progressText.text = $"पेच: {progress * 100f:0}%";

            if (stateText != null)
            {
                if (duel.IsOpponentCut) stateText.text = "वो काटा! पतंग कट गई";
                else if (duel.IsInClashRange) stateText.text = "पेच की रेंज में — बटन दबाएँ";
                else stateText.text = "दूसरी पतंग के पास जाएँ";
            }
        }
    }
}