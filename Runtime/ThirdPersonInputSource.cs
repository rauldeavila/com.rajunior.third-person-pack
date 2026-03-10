using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Prototype.ThirdPerson
{
    [DisallowMultipleComponent]
    public class ThirdPersonInputSource : MonoBehaviour
    {
        [Header("Move")]
        [SerializeField, Range(0f, 1f)] private float moveDeadZone = 0.1f;
        [SerializeField] private bool normalizeMove = true;

        [Header("Camera")]
        [SerializeField] private float keyboardLookMultiplier = 0.7f;
        [SerializeField] private float gamepadLookMultiplier = 1.5f;

        public Vector2 Move { get; private set; }
        public Vector2 Look { get; private set; }
        public bool SprintHeld { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool JumpHeld { get; private set; }

        private void Update()
        {
            ReadInputs();
        }

#if ENABLE_INPUT_SYSTEM
        private void ReadInputs()
        {
            Vector2 move = ReadMoveFromInputSystem();
            if (move.sqrMagnitude < moveDeadZone * moveDeadZone)
            {
                move = Vector2.zero;
            }

            if (normalizeMove && move.sqrMagnitude > 1f)
            {
                move.Normalize();
            }

            Move = Vector2.ClampMagnitude(move, 1f);
            Look = ReadLookFromInputSystem();
            SprintHeld = ReadSprintFromInputSystem();
            JumpPressed = ReadJumpFromInputSystem();
            JumpHeld = ReadJumpHoldFromInputSystem();
        }

        private Vector2 ReadMoveFromInputSystem()
        {
            Vector2 move = Vector2.zero;

            if (Keyboard.current != null)
            {
                if (Keyboard.current.wKey.isPressed)
                {
                    move.y += 1f;
                }

                if (Keyboard.current.sKey.isPressed)
                {
                    move.y -= 1f;
                }

                if (Keyboard.current.dKey.isPressed)
                {
                    move.x += 1f;
                }

                if (Keyboard.current.aKey.isPressed)
                {
                    move.x -= 1f;
                }
            }

            if (Gamepad.current != null)
            {
                Vector2 stick = Gamepad.current.leftStick.ReadValue();
                if (stick.sqrMagnitude > move.sqrMagnitude)
                {
                    move = stick;
                }
            }

            return move;
        }

        private Vector2 ReadLookFromInputSystem()
        {
            Vector2 look = Vector2.zero;
            Vector2 keyboardLook = Vector2.zero;

            if (Keyboard.current != null)
            {
                if (Keyboard.current.rightArrowKey.isPressed)
                {
                    keyboardLook.x += 1f;
                }

                if (Keyboard.current.leftArrowKey.isPressed)
                {
                    keyboardLook.x -= 1f;
                }

                if (Keyboard.current.upArrowKey.isPressed)
                {
                    keyboardLook.y -= 1f;
                }

                if (Keyboard.current.downArrowKey.isPressed)
                {
                    keyboardLook.y += 1f;
                }
            }

            look += keyboardLook * keyboardLookMultiplier;

            if (Gamepad.current != null)
            {
                look += Gamepad.current.rightStick.ReadValue() * gamepadLookMultiplier;
            }

            return Vector2.ClampMagnitude(look, 1f);
        }

        private bool ReadSprintFromInputSystem()
        {
            bool sprint = false;

            if (Keyboard.current != null)
            {
                sprint = Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed;
            }

            if (Gamepad.current != null)
            {
                sprint |= Gamepad.current.leftStickButton.isPressed || Gamepad.current.leftShoulder.isPressed;
            }

            return sprint;
        }

        private bool ReadJumpFromInputSystem()
        {
            bool jumpPressed = false;

            if (Keyboard.current != null)
            {
                jumpPressed = Keyboard.current.spaceKey.wasPressedThisFrame;
            }

            if (Gamepad.current != null)
            {
                jumpPressed |= Gamepad.current.buttonSouth.wasPressedThisFrame;
            }

            return jumpPressed;
        }

        private bool ReadJumpHoldFromInputSystem()
        {
            bool jumpHeld = false;

            if (Keyboard.current != null)
            {
                jumpHeld = Keyboard.current.spaceKey.isPressed;
            }

            if (Gamepad.current != null)
            {
                jumpHeld |= Gamepad.current.buttonSouth.isPressed;
            }

            return jumpHeld;
        }
#else
        private void ReadInputs()
        {
            Move = Vector2.zero;
            Look = Vector2.zero;
            SprintHeld = false;
            JumpPressed = false;
            JumpHeld = false;
        }
#endif
    }
}
