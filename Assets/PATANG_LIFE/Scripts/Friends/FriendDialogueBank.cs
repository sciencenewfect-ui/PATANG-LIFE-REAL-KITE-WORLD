using UnityEngine;

namespace PatangLife.Friends
{
    [CreateAssetMenu(menuName = "Patang Life/Hindi Dialogue Bank", fileName = "HindiDialogueBank")]
    public sealed class FriendDialogueBank : ScriptableObject
    {
        [TextArea] [SerializeField] private string[] greetings =
        {
            "राम-राम भाई! आज हवा बढ़िया चल रही है।",
            "चलो, आज देखते हैं किसकी पतंग सबसे ऊँची जाती है।",
            "अरे वाह! सब अपनी-अपनी पतंग तैयार करो।"
        };

        [TextArea] [SerializeField] private string[] challenges =
        {
            "भाई, आज पेच लगाकर दिखाना!",
            "मेरी पतंग के पास अपनी पतंग लाकर दिखा।",
            "आज तो मुकाबला जमने वाला है!"
        };

        [TextArea] [SerializeField] private string[] cutReactions =
        {
            "वो काटा! वाह भाई वाह!",
            "अरे! पतंग कट गई, जल्दी पकड़ो!",
            "शाबाश! अब भागो, पतंग उधर जा रही है!"
        };

        public string GetGreeting() => Pick(greetings);
        public string GetChallenge() => Pick(challenges);
        public string GetCutReaction() => Pick(cutReactions);

        private static string Pick(string[] lines)
        {
            if (lines == null || lines.Length == 0) return string.Empty;
            return lines[Random.Range(0, lines.Length)];
        }
    }
}
