using UnityEngine;

namespace SimpleGame
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class MobileWalker : MonoBehaviour
    {
        [SerializeField] private MobileJoystick joystick;
        [SerializeField] private TouchButton jumpButton;
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private float moveSpeed = 5.2f;
        [SerializeField] private float jumpSpeed = 5.8f;
        [SerializeField] private float gravity = -18f;

        private CharacterController controller;
        private float verticalVelocity;

        public void Configure(MobileJoystick movementJoystick, TouchButton jump, Transform viewPivot)
        {
            joystick = movementJoystick;
            jumpButton = jump;
            cameraPivot = viewPivot;
        }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            var input = joystick != null ? joystick.Value : Vector2.zero;
            var forward = cameraPivot != null ? cameraPivot.forward : transform.forward;
            var right = cameraPivot != null ? cameraPivot.right : transform.right;

            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            var movement = Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);

            if (controller.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }

            if (controller.isGrounded && jumpButton != null && jumpButton.WasPressedThisFrame)
            {
                verticalVelocity = jumpSpeed;
            }

            verticalVelocity += gravity * Time.deltaTime;
            controller.Move(((movement * moveSpeed) + (Vector3.up * verticalVelocity)) * Time.deltaTime);

            if (movement.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(movement),
                    12f * Time.deltaTime);
            }
        }
    }
}
