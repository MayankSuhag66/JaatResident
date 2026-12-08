using UnityEngine;
using UnityEngine.InputSystem;

namespace SmartHouse
{
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonController : MonoBehaviour
    {
        [SerializeField] Transform cameraPivot;
        [SerializeField] float walkSpeed = 3.5f;
        [SerializeField] float sprintSpeed = 7f; // while Shift is held
        [SerializeField] float lookSensitivity = 0.1f; // degrees per pixel of mouse delta
        [SerializeField] float jumpHeight = 1.0f;
        [SerializeField] float gravity = -18f;

        // True while an on-screen UI (the phone) needs the mouse: no mouse-look, no click-to-relock.
        public static bool UIOpen;

        CharacterController controller;
        float pitch;
        float verticalVelocity;

        void Awake() => controller = GetComponent<CharacterController>();

        void Start()
        {
            UIOpen = false; // static survives Play sessions when domain reload is off
            LockCursor(true);
        }

        void Update()
        {
            var kb = Keyboard.current;
            var mouse = Mouse.current;

            if (kb != null && kb.escapeKey.wasPressedThisFrame) LockCursor(false);
            else if (!UIOpen && mouse != null && mouse.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked) LockCursor(true);

            if (!UIOpen && mouse != null && Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 delta = mouse.delta.ReadValue() * lookSensitivity;
                transform.Rotate(0f, delta.x, 0f);
                pitch = Mathf.Clamp(pitch - delta.y, -85f, 85f);
                if (cameraPivot != null) cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            }

            Vector2 move = Vector2.zero;
            if (kb != null)
            {
                if (kb.wKey.isPressed) move.y += 1f;
                if (kb.sKey.isPressed) move.y -= 1f;
                if (kb.dKey.isPressed) move.x += 1f;
                if (kb.aKey.isPressed) move.x -= 1f;
            }
            Vector3 horizontal = (transform.right * move.x + transform.forward * move.y);
            if (horizontal.sqrMagnitude > 1f) horizontal.Normalize();

            if (controller.isGrounded)
            {
                verticalVelocity = -2f; // keeps the controller pressed onto the floor
                if (kb != null && kb.spaceKey.wasPressedThisFrame)
                    verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
            verticalVelocity += gravity * Time.deltaTime;

            float speed = kb != null && (kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed) ? sprintSpeed : walkSpeed;
            controller.Move((horizontal * speed + Vector3.up * verticalVelocity) * Time.deltaTime);
        }

        static void LockCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
