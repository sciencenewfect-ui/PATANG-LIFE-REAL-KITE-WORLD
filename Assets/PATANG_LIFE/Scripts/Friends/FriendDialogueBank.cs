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
        [TextArea] [SerializeField] private string[] playerInteractions =
        {
            "क्या भाई, आज कौन-सी पतंग उड़ाओगे?",
            "चलो पहले कन्नी ठीक से बाँध लेते हैं।",
            "हवा तेज हो रही है, धागा संभालकर रखना!",
            "आज तुम्हारी पतंग से पेच लड़ाना है!"
        };

        public string GetGreeting() => Pick(greetings);
        public string GetChallenge() => Pick(challenges);
        public string GetCutReaction() => Pick(cutReactions);
        public string GetPlayerInteraction() => Pick(playerInteractions);

        [TextArea] [SerializeField] private string[] kiteTalk =
        {
            "मेरी पतंग तो आज आसमान छूने वाली है!",
            "पहले कन्नी का संतुलन देख लेना, फिर उड़ाना।"
        };
        [TextArea] [SerializeField] private string[] challengeTalk =
        {
            "मंज़ूर है भाई! देखते हैं किसकी पतंग टिकती है।",
            "आ जा मैदान में, आज मज़ेदार पेच होगा!"
        };
        [TextArea] [SerializeField] private string[] windTalk =
        {
            "हवा अभी ठीक है, झोंके पर ध्यान रखना।",
            "हवा बदल रही है, धागा थोड़ा संभालकर चलाना।"
        };

        public string GetTopicResponse(int topic)
        {
            switch (topic)
            {
                case 0: return Pick(kiteTalk);
                case 1: return Pick(challengeTalk);
                case 2: return Pick(windTalk);
                default: return GetPlayerInteraction();
            }
        }

        private static string Pick(string[] lines)
        {
            if (lines == null || lines.Length == 0) return string.Empty;
            return lines[Random.Range(0, lines.Length)];
        }
    }
}