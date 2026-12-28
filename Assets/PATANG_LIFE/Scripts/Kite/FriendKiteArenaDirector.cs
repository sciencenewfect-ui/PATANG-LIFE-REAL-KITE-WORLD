using System;
using UnityEngine;
using PatangLife.Friends;

namespace PatangLife.Kite
{
    [Serializable]
    public sealed class FriendKiteMatch
    {
        public string matchName = "Field Challenge";
        public FriendBrain firstFriend;
        public FriendBrain secondFriend;
        public OpponentKiteAIController firstPilot;
        public OpponentKiteAIController secondPilot;
        public Transform firstKite;
        public Transform secondKite;
        [Min(1f)] public float matchDuration = 45f;
    }

    /// <summary>
    /// Schedules configured friend-vs-friend kite exhibitions and reports a timed draw.
    /// Each pilot must be wired to its own kite and a duel controller for that pair.
    /// </summary>
    public sealed class FriendKiteArenaDirector : MonoBehaviour
    {
        [SerializeField] private FriendKiteMatch[] matches;
        [SerializeField, Min(1f)] private float pauseBetweenMatches = 8f;
        [SerializeField] private bool startAutomatically = true;

        private int currentMatchIndex = -1;
        private float matchEndsAt;
        private float nextMatchAt;
        private bool matchRunning;

        public event Action<string, string> MatchAnnounced;
        public event Action<string, string> MatchFinished;
        public string CurrentMatchName { get; private set; }
        public bool IsMatchRunning => matchRunning;

        private void Start()
        {
            if (startAutomatically) StartNextMatch();
        }

        private void Update()
        {
            if (matchRunning && Time.time >= matchEndsAt)
                FinishCurrentMatch("मुकाबला बराबरी पर खत्म हुआ!", true);
            else if (!matchRunning && currentMatchIndex >= 0 &&
                     Time.time >= nextMatchAt)
                StartNextMatch();
        }

        public void StartNextMatch()
        {
            if (matches == null || matches.Length == 0 || matchRunning) return;
            int attempts = 0;
            while (attempts < matches.Length)
            {
                currentMatchIndex = (currentMatchIndex + 1) % matches.Length;
                FriendKiteMatch match = matches[currentMatchIndex];
                attempts++;
                if (!IsConfigured(match)) continue;

                CurrentMatchName = match.matchName;
                matchRunning = true;
                matchEndsAt = Time.time + Mathf.Max(1f, match.matchDuration);
                if (match.firstPilot != null) match.firstPilot.enabled = true;
                if (match.secondPilot != null) match.secondPilot.enabled = true;
                string first = match.firstFriend.DisplayName;
                string second = match.secondFriend.DisplayName;
                MatchAnnounced?.Invoke(first, second);
                Debug.Log(first + " और " + second + " का पतंग मुकाबला शुरू!", this);
                return;
            }
            Debug.LogWarning("Friend kite arena: कोई पूरी तरह configured match नहीं मिला.", this);
        }

        public void ReportMatchWinner(FriendBrain winner)
        {
            if (!matchRunning || winner == null) return;
            FriendKiteMatch match = matches[currentMatchIndex];
            if (winner != match.firstFriend && winner != match.secondFriend) return;
            FriendBrain loser = winner == match.firstFriend ? match.secondFriend : match.firstFriend;
            FinishCurrentMatch(winner.DisplayName + " ने मुकाबला जीत लिया!", false);
            MatchFinished?.Invoke(winner.DisplayName, loser.DisplayName);
        }

        private void FinishCurrentMatch(string message, bool draw)
        {
            FriendKiteMatch match = matches[currentMatchIndex];
            matchRunning = false;
            if (match.firstPilot != null) match.firstPilot.enabled = false;
            if (match.secondPilot != null) match.secondPilot.enabled = false;
            if (draw) MatchFinished?.Invoke(match.firstFriend.DisplayName, match.secondFriend.DisplayName);
            Debug.Log(message, this);
            nextMatchAt = Time.time + pauseBetweenMatches;
        }

        private static bool IsConfigured(FriendKiteMatch match)
        {
            return match != null && match.firstFriend != null && match.secondFriend != null &&
                   match.firstPilot != null && match.secondPilot != null &&
                   match.firstKite != null && match.secondKite != null;
        }
    }
}