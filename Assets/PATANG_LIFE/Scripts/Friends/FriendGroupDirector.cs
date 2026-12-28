using UnityEngine;

namespace PatangLife.Friends
{
    public sealed class FriendGroupDirector : MonoBehaviour
    {
        [SerializeField] private FriendBrain[] friends;

        public void AnnounceKiteCut(Vector3 landingPosition)
        {
            if (friends == null) return;
            foreach (FriendBrain friend in friends)
            {
                if (friend != null) friend.OnKiteCut(landingPosition);
            }
        }

        public int ActiveFriendCount
        {
            get
            {
                if (friends == null) return 0;
                int count = 0;
                foreach (FriendBrain friend in friends)
                    if (friend != null) count++;
                return count;
            }
        }
    }
}
