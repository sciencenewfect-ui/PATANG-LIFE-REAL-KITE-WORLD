using UnityEngine;

namespace PatangLife.Friends
{
    public enum FriendPersonality { Friendly, Competitive, Confident, Shy, Funny }
    public enum KiteFlyingStyle { Balanced, Aggressive, Defensive, Tricky, Cautious }

    [CreateAssetMenu(menuName = "Patang Life/Friend Profile", fileName = "FriendProfile")]
    public sealed class FriendProfile : ScriptableObject
    {
        [SerializeField] private string friendName = "Mohan";
        [SerializeField] private FriendPersonality personality = FriendPersonality.Friendly;
        [SerializeField, Range(0f, 1f)] private float confidence = 0.6f;
        [SerializeField, Range(0f, 1f)] private float competitiveness = 0.5f;
        [SerializeField] private Color shirtColor = Color.blue;
        [Header("Kite Flying Style")]
        [SerializeField] private KiteFlyingStyle kiteStyle = KiteFlyingStyle.Balanced;
        [SerializeField, Range(0.5f, 2f)] private float attackDrive = 1f;
        [SerializeField, Range(0.5f, 2f)] private float evasionDrive = 1f;
        [SerializeField, Range(0f, 1f)] private float trickiness = 0.25f;

        public string FriendName => friendName;
        public FriendPersonality Personality => personality;
        public float Confidence => confidence;
        public float Competitiveness => competitiveness;
        public Color ShirtColor => shirtColor;
        public KiteFlyingStyle KiteStyle => kiteStyle;
        public float AttackDrive => attackDrive;
        public float EvasionDrive => evasionDrive;
        public float Trickiness => trickiness;

        public string GetDuelReaction(bool won)
        {
            switch (personality)
            {
                case FriendPersonality.Competitive:
                    return won ? "अरे वाह! इस बार तुम जीत गए, अगला पेच मेरा!" : "देखा भाई! मुकाबला अभी बाकी है!";
                case FriendPersonality.Confident:
                    return won ? "अच्छा खेला! तुममें दम है।" : "मैंने कहा था ना, मेरी पतंग मजबूत है!";
                case FriendPersonality.Shy:
                    return won ? "बहुत बढ़िया... तुम अच्छा उड़ाते हो।" : "कोई बात नहीं, फिर कोशिश करेंगे।";
                case FriendPersonality.Funny:
                    return won ? "आज तो मेरी पतंग ने छुट्टी ले ली! शाबाश!" : "मेरी पतंग को आज VIP रास्ता मिल गया!";
                default:
                    return won ? "वाह भाई! शानदार मुकाबला!" : "कोई बात नहीं, अगली बार जीतेंगे!";
            }
        }
    }
}