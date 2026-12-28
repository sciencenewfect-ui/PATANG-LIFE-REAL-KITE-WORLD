using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace PatangLife.Kite
{
    /// <summary>Optional legacy-UI Text presenter for FriendKiteArenaDirector's standings.</summary>
    public sealed class FriendKiteScoreboardDisplay : MonoBehaviour
    {
        [SerializeField] private FriendKiteArenaDirector arena;
        [SerializeField] private Text scoreboardText;
        [SerializeField, Min(1)] private int visibleRows = 8;

        private void OnEnable()
        {
            if (arena != null) arena.ScoreboardChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            if (arena != null) arena.ScoreboardChanged -= Refresh;
        }

        public void Refresh()
        {
            if (scoreboardText == null) return;
            if (arena == null)
            {
                scoreboardText.text = "पतंग मुकाबला स्कोरबोर्ड उपलब्ध नहीं";
                return;
            }

            FriendKiteScore[] rows = arena.GetRankedScoreboard();
            StringBuilder output = new StringBuilder("🏆 पतंगबाज़ी रैंकिंग\n");
            int count = Mathf.Min(rows.Length, Mathf.Max(1, visibleRows));
            for (int i = 0; i < count; i++)
            {
                FriendKiteScore row = rows[i];
                output.Append(i + 1).Append(". ").Append(row.FriendName)
                    .Append("   ").Append(row.points).Append(" अंक")
                    .Append("  (जीत ").Append(row.wins)
                    .Append(" / हार ").Append(row.losses)
                    .Append(" / ड्रॉ ").Append(row.draws).AppendLine(")");
            }
            if (rows.Length == 0) output.Append("अभी कोई खिलाड़ी सेट नहीं है।");
            scoreboardText.text = output.ToString();
        }
    }
}