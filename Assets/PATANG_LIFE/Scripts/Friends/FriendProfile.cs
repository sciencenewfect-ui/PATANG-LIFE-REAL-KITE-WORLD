using UnityEngine;

namespace PatangLife.Friends
{
    [CreateAssetMenu(menuName = "Patang Life/Friend Profile", fileName = "FriendProfile")]
    public sealed class FriendProfile : ScriptableObject
    {
        [SerializeField] private string friendName = "Mohan";
        [SerializeField, Range(0f, 1f)] private float confidence = 0.6f;
        [SerializeField, Range(0f, 1f)] private float competitiveness = 0.5f;
        [SerializeField] private Color shirtColor = Color.blue;

        public string FriendName => friendName;
        public float Confidence => confidence;
        public float Competitiveness => competitiveness;
        public Color ShirtColor => shirtColor;
    }
}
