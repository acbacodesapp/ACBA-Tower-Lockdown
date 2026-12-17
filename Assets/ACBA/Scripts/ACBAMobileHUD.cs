
using UnityEngine;
using UnityEngine.Events;

namespace ACBA
{
    public class ACBAMobileHUD : MonoBehaviour
    {
        [Header("Movement Input")]
        public Vector2 movementInput;
        public Vector2 lookInput;
        public bool sprintHeld;
        public bool crouchHeld;

        [Header("Button Events")]
        public UnityEvent onInteract;
        public UnityEvent onFlashlight;
        public UnityEvent onInventory;

        [Header("Input Settings")]
        public float lookSensitivity = 1f;
        public bool invertLookY;

        public void SetMovementInput(Vector2 value)
        {
            movementInput = Vector2.ClampMagnitude(value, 1f);
        }

        public void SetLookInput(Vector2 value)
        {
            lookInput = value * lookSensitivity;

            if (invertLookY)
                lookInput.y *= -1f;
        }

        public void ClearLookInput()
        {
            lookInput = Vector2.zero;
        }

        public void SetSprint(bool pressed)
        {
            sprintHeld = pressed;
        }

        public void SetCrouch(bool pressed)
        {
            crouchHeld = pressed;
        }

        public void PressInteract()
        {
            onInteract?.Invoke();
        }

        public void PressFlashlight()
        {
            onFlashlight?.Invoke();
        }

        public void PressInventory()
        {
            onInventory?.Invoke();
        }

        public void ResetInput()
        {
            movementInput = Vector2.zero;
            lookInput = Vector2.zero;
            sprintHeld = false;
            crouchHeld = false;
        }

        private void OnDisable()
        {
            ResetInput();
        }
    }
}
