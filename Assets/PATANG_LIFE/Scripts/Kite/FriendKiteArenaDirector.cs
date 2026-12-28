using System;
using System.Collections.Generic;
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

    [Serializable]
    public sealed class FriendKiteScore
    {
        public FriendBrain friend;
        public int wins;
        public int losses;
        public int draws;
        public int points;
        public string FriendName => friend != null ? friend.DisplayName : "Unknown";
    }

    /// <summary>Schedules configured friend-vs-friend exhibitions and maintains a points table.</summary>
    public sealed class FriendKiteArenaDirector : MonoBehaviour
    {
        [SerializeField] private FriendKiteMatch[] matches;
        [SerializeField, Min(1f)] private float pauseBetweenMatches = 8f;
        [SerializeField] private bool startAutomatically = true;
        [SerializeField] private List<FriendKiteScore> scoreboard = new List<FriendKiteScore>();

        private int currentMatchIndex = -1;
        private float matchEndsAt;
        private float nextMatchAt;
        private bool matchRunning;

        public event Action<string, string> MatchAnnounced;
        public event Action<string, string> MatchFinished;
        public event Action ScoreboardChanged;
        public string CurrentMatchName { get; private set; }
        public bool IsMatchRunning => matchRunning;
        public IReadOnlyList<FriendKiteScore> Scoreboard => scoreboard;

        private void Awake() { BuildScoreboard(); }

        private void Start()
        {
            if (startAutomatically) StartNextMatch();
        }

        private void Update()
        {
            if (matchRunning && Time.time >= matchEndsAt)
                FinishCurrentMatch("मुकाबला बराबरी पर खत्म हुआ!", true);
            else if (!matchRunning && currentMatchIndex >= 0 && Time.time >= nextMatchAt)
                StartNextMatch();
        }

        private void BuildScoreboard()
        {
            if (scoreboard == null) scoreboard = new List<FriendKiteScore>();
            scoreboard.Clear();
            if (matches == null) return;
            foreach (FriendKiteMatch match in matches)
            {
                if (match == null) continue;
                AddFriend(match.firstFriend);
                AddFriend(match.secondFriend);
            }
        }

        private void AddFriend(FriendBrain friend)
        {
            if (friend == null || FindRecord(friend) != null) return;
            scoreboard.Add(new FriendKiteScore { friend = friend });
        }

        private FriendKiteScore FindRecord(FriendBrain friend)
        {
            for (int i = 0; i < scoreboard.Count; i++)
                if (scoreboard[i] != null && scoreboard[i].friend == friend) return scoreboard[i];
            return null;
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
                MatchAnnounced?.Invoke(match.firstFriend.DisplayName, match.secondFriend.DisplayName);
                Debug.Log(match.firstFriend.DisplayName + " और " + match.secondFriend.DisplayName + " का पतंग मुकाबला शुरू!", this);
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
            FriendKiteScore winnerRecord = FindRecord(winner);
            FriendKiteScore loserRecord = FindRecord(loser);
            if (winnerRecord != null) { winnerRecord.wins++; winnerRecord.points += 3; }
            if (loserRecord != null) loserRecord.losses++;
            FinishCurrentMatch(winner.DisplayName + " ने मुकाबला जीत लिया!", false);
            MatchFinished?.Invoke(winner.DisplayName, loser.DisplayName);
            ScoreboardChanged?.Invoke();
        }

        private void FinishCurrentMatch(string message, bool draw)
        {
            FriendKiteMatch match = matches[currentMatchIndex];
            matchRunning = false;
            if (match.firstPilot != null) match.firstPilot.enabled = false;
            if (match.secondPilot != null) match.secondPilot.enabled = false;
            if (draw)
            {
                FriendKiteScore first = FindRecord(match.firstFriend);
                FriendKiteScore second = FindRecord(match.secondFriend);
                if (first != null) { first.draws++; first.points++; }
                if (second != null) { second.draws++; second.points++; }
                MatchFinished?.Invoke(match.firstFriend.DisplayName, match.secondFriend.DisplayName);
                ScoreboardChanged?.Invoke();
            }
            Debug.Log(message, this);
            nextMatchAt = Time.time + pauseBetweenMatches;
        }

        public FriendKiteScore[] GetRankedScoreboard()
        {
            FriendKiteScore[] ranked = scoreboard.ToArray();
            Array.Sort(ranked, (a, b) =>
            {
                int points = b.points.CompareTo(a.points);
                if (points != 0) return points;
                int wins = b.wins.CompareTo(a.wins);
                if (wins != 0) return wins;
                return string.Compare(a.FriendName, b.FriendName, StringComparison.Ordinal);
            });
            return ranked;
        }

        private static bool IsConfigured(FriendKiteMatch match)
        {
            return match != null && match.firstFriend != null && match.secondFriend != null &&
                   match.firstPilot != null && match.secondPilot != null &&
                   match.firstKite != null && match.secondKite != null;
        }
    }
}