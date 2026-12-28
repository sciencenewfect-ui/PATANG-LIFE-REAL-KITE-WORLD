using UnityEngine;

namespace PatangLife.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        [SerializeField] private Transform cameraPivot;
        [SerializeField, Min(0f)] private float moveSpeed = 4.2f;
        [SerializeField, Min(0f)] private float lookSensitivity = 140f;
        [SerializeField, Min(0f)] private float gravity = 22f;
        [SerializeField, Min(0f)] private float jumpHeight = 1.1f;
        [SerializeField] private float pitchMin = -55f;
        [SerializeField] private float pitchMax = 70f;

        private CharacterController controller;
        private Vector2 moveInput;
        private Vector2 lookInput;
        private float yaw;
        private float pitch;
        private float verticalVelocity;

        public Vector2 CurrentMoveInput => moveInput;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            yaw = transform.eulerAngles.y;
        }

        public void SetMoveInput(Vector2 value) => moveInput = Vector2.ClampMagnitude(value, 1f);
        public void SetLookInput(Vector2 value) => lookInput = Vector2.ClampMagnitude(value, 1f);

        public void Jump()
        {
            if (controller.isGrounded)
                verticalVelocity = Mathf.Sqrt(jumpHeight * 2f * gravity);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            yaw += lookInput.x * lookSensitivity * dt;
            pitch = Mathf.Clamp(pitch - lookInput.y * lookSensitivity * dt, pitchMin, pitchMax);
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            if (cameraPivot != null) cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);

            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            verticalVelocity -= gravity * dt;

            Vector3 planar = (transform.right * moveInput.x + transform.forward * moveInput.y) * moveSpeed;
            Vector3 velocity = planar + Vector3.up * verticalVelocity;
            controller.Move(velocity * dt);
        }
    }
}