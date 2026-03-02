using UnityEngine;
using UnityEngine.InputSystem;

namespace BattleRoyale.Foundation
{
    public class InputReader : MonoBehaviour, IPlayerInputSource
    {
        [SerializeField] private InputActionAsset actions;

        private InputAction move;
        private InputAction sprint;
        private InputAction jump;

        private bool jumpPressed;

        public Vector2 Move => move != null ? move.ReadValue<Vector2>() : Vector2.zero;
        public bool SprintHeld => sprint != null && sprint.IsPressed();
        public bool JumpHeld => jump != null && jump.IsPressed();
        public bool JumpPressedThisFrame => jumpPressed;

        private void OnEnable()
        {
            if (actions == null)
            {
                return;
            }

            var map = actions.FindActionMap("Gameplay", true);
            move = map.FindAction("Move", true);
            sprint = map.FindAction("Sprint", true);
            jump = map.FindAction("Jump", true);
            jump.performed += OnJumpPerformed;
            map.Enable();
        }

        private void OnDisable()
        {
            if (jump != null)
            {
                jump.performed -= OnJumpPerformed;
            }
        }

        private void LateUpdate()
        {
            jumpPressed = false;
        }

        private void OnJumpPerformed(InputAction.CallbackContext obj)
        {
            jumpPressed = true;
        }
    }
}
