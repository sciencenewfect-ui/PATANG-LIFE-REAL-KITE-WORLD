using UnityEngine;

namespace PatangLife.Friends
{
    /// <summary>Trigger-based player interaction; wire a UI button to TalkToFriend().</summary>
    public sealed class FriendPlayerInteraction : MonoBehaviour
    {
        [SerializeField] private FriendBrain nearbyFriend;
        public FriendBrain NearbyFriend => nearbyFriend;

        private void OnTriggerEnter(Collider other)
        {
            FriendBrain friend = other.GetComponentInParent<FriendBrain>();
            if (friend != null) nearbyFriend = friend;
        }

        private void OnTriggerExit(Collider other)
        {
            FriendBrain friend = other.GetComponentInParent<FriendBrain>();
            if (friend != null && friend == nearbyFriend) nearbyFriend = null;
        }

        public void TalkToFriend()
        {
            if (nearbyFriend != null) nearbyFriend.InteractWithPlayer();
        }
    }
}