using UnityEngine;

namespace PatangLife.Friends
{
    /// <summary>Coordinates the friend group and selects the earliest kite-chase arrival.</summary>
    public sealed class FriendGroupDirector : MonoBehaviour
    {
        [SerializeField] private FriendBrain[] friends;

        public void AnnounceKiteCut(Vector3 landingPosition)
        {
            if (friends == null) return;
            foreach (FriendBrain friend in friends)
                if (friend != null) friend.OnKiteCut(landingPosition);
        }

        public FriendBrain GetFirstFriendAtKite()
        {
            if (friends == null) return null;
            FriendBrain winner = null;
            float earliest = float.PositiveInfinity;
            foreach (FriendBrain friend in friends)
            {
                if (friend == null || friend.Activity != FriendActivity.ChasingCutKite ||
                    !friend.HasChaseArrivalTime) continue;
                if (friend.ChaseArrivalTime < earliest)
                {
                    earliest = friend.ChaseArrivalTime;
                    winner = friend;
                }
            }
            return winner;
        }

        public void AnnounceDuelResult(bool playerWon)
        {
            if (friends == null) return;
            foreach (FriendBrain friend in friends)
                if (friend != null) friend.ReactToDuelResult(playerWon);
        }

        public void AnnounceKiteRecovered()
        {
            if (friends == null) return;
            foreach (FriendBrain friend in friends)
                if (friend != null) friend.OnKiteRecovered();
        }

        public int ActiveFriendCount
        {
            get
            {
                if (friends == null) return 0;
                int count = 0;
                foreach (FriendBrain friend in friends) if (friend != null) count++;
                return count;
            }
        }
    }
}