using UnityEngine;
using PatangLife.Player;

namespace PatangLife.Input
{
    /// <summary>Public methods can be wired to on-screen joystick and buttons.</summary>
    public sealed class PlayerInputBridge : MonoBehaviour
    {
        [SerializeField] private PlayerMotor player;

        public void SetMovement(Vector2 value)
        {
            if (player != null) player.SetMoveInput(value);
        }

        public void SetLook(Vector2 value)
        {
            if (player != null) player.SetLookInput(value);
        }

        public void Jump()
        {
            if (player != null) player.Jump();
        }

        public void StopMovement()
        {
            if (player != null) player.SetMoveInput(Vector2.zero);
        }

        public void StopLook()
        {
            if (player != null) player.SetLookInput(Vector2.zero);
        }
    }
}
