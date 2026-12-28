using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PatangLife.Friends
{
    /// <summary>Shows nearby friend dialogue in a simple legacy Unity UI panel.</summary>
    public sealed class FriendDialogueUI : MonoBehaviour
    {
        [SerializeField] private FriendPlayerInteraction interaction;
        [SerializeField] private Text speakerText;
        [SerializeField] private Text dialogueText;
        [SerializeField] private GameObject dialoguePanel;
        [SerializeField, Min(1f)] private float visibleSeconds = 4f;

        private FriendBrain subscribedFriend;
        private Coroutine hideRoutine;

        private void OnEnable() { RefreshSubscription(); }

        private void Update()
        {
            FriendBrain current = interaction != null ? interaction.NearbyFriend : null;
            if (current != subscribedFriend)
            {
                Unsubscribe();
                if (current != null)
                {
                    subscribedFriend = current;
                    subscribedFriend.DialogueSpoken += ShowLine;
                }
            }
        }

        private void OnDisable() { Unsubscribe(); }

        private void Unsubscribe()
        {
            if (subscribedFriend != null) subscribedFriend.DialogueSpoken -= ShowLine;
            subscribedFriend = null;
        }

        private void RefreshSubscription()
        {
            if (interaction != null && interaction.NearbyFriend != null)
            {
                subscribedFriend = interaction.NearbyFriend;
                subscribedFriend.DialogueSpoken += ShowLine;
            }
        }

        private void ShowLine(string speaker, string line)
        {
            if (speakerText != null) speakerText.text = speaker;
            if (dialogueText != null) dialogueText.text = line;
            if (dialoguePanel != null) dialoguePanel.SetActive(true);
            if (hideRoutine != null) StopCoroutine(hideRoutine);
            hideRoutine = StartCoroutine(HideAfterDelay());
        }

        private IEnumerator HideAfterDelay()
        {
            yield return new WaitForSeconds(visibleSeconds);
            if (dialoguePanel != null) dialoguePanel.SetActive(false);
            hideRoutine = null;
        }
    }
}