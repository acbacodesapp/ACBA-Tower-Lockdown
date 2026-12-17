using UnityEngine;

namespace ACBA
{
    [RequireComponent(typeof(CharacterController))]
    public class ACBAPlayerController : MonoBehaviour
    {
        [Header("Movement")]
        public float walkSpeed = 4.2f;
        public float sprintSpeed = 6.2f;
        public float crouchSpeed = 2.1f;
        public float gravity = -22f;
        public float jumpHeight = 1.1f;
        [Header("Stamina")]
        public float maxStamina = 100f;
        public float stamina = 100f;
        public float sprintDrainPerSecond = 22f;
        public float staminaRecoveryPerSecond = 16f;
        [Header("Look")]
        public Transform cameraPivot;
        public float mouseSensitivity = 2f;
        public float touchSensitivity = 0.12f;
        public float maxLookAngle = 82f;
        [Header("Footsteps")]
        public float FootstepInterval = 0.62f;
        public float walkNoise = 0.85f;
        public float sprintNoise = 1.25f;
        public float crouchNoise = 0.35f;

        CharacterController controller;
        Vector3 velocity;
        float pitch;
        Vector2 touchMove;
        bool sprinting;
        bool jumpRequested;
        bool crouching;
        bool hidden;
        float footstepTimer;

        public float StaminaPercent { get { return maxStamina <= 0f ? 0f : stamina / maxStamina * 100f; } }
        public bool IsCrouching { get { return crouching; } }

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            stamina = Mathf.Clamp(stamina, 0f, maxStamina);
        }

        void Update()
        {
            if (!controller || !cameraPivot || hidden) return;

            float mx = Input.GetAxis("Mouse X") * mouseSensitivity;
            float my = Input.GetAxis("Mouse Y") * mouseSensitivity;
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                // Touch look remains available; on-screen movement controls should call SetTouchMove.
                if (touch.phase == TouchPhase.Moved && touch.position.x > Screen.width * 0.35f)
                {
                    mx += touch.deltaPosition.x * touchSensitivity;
                    my += touch.deltaPosition.y * touchSensitivity;
                }
            }

            transform.Rotate(Vector3.up * mx);
            pitch = Mathf.Clamp(pitch - my, -maxLookAngle, maxLookAngle);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);

            Vector2 move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")) + touchMove;
            move = Vector2.ClampMagnitude(move, 1f);
            bool wantsSprint = (sprinting || Input.GetKey(KeyCode.LeftShift)) && move.y > 0.05f && !crouching && stamina > 0f;
            if (wantsSprint) stamina = Mathf.Max(0f, stamina - sprintDrainPerSecond * Time.deltaTime);
            else stamina = Mathf.Min(maxStamina, stamina + staminaRecoveryPerSecond * Time.deltaTime);

            float speed = crouching ? crouchSpeed : (wantsSprint ? sprintSpeed : walkSpeed);
            Vector3 planar = (transform.right * move.x + transform.forward * move.y) * speed;
            if (controller.isGrounded && velocity.y < 0f) velocity.y = -2f;
            if (jumpRequested && controller.isGrounded && !crouching)
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumpRequested = false;
            velocity.y += gravity * Time.deltaTime;
            controller.Move((planar + Vector3.up * velocity.y) * Time.deltaTime);

            if (controller.isGrounded && planar.sqrMagnitude > 0.25f)
            {
                footstepTimer -= Time.deltaTime;
                if (footstepTimer <= 0f)
                {
                    float noise = crouching ? crouchNoise : (wantsSprint ? sprintNoise : walkNoise);
                    ACBANoiseSystem.EmitNoise(transform.position, noise);
                    footstepTimer = FootstepInterval * (crouching ? 1.35f : 1f);
                }
            }
            else footstepTimer = 0f;
        }

        public void SetTouchMove(Vector2 value) { touchMove = Vector2.ClampMagnitude(value, 1f); }
        public void SetSprint(bool value) { sprinting = value; }
        public void SetCrouch(bool value) { crouching = value; }
        public void SetHidden(bool value) { hidden = value; if (value) { sprinting = false; touchMove = Vector2.zero; } }
        public void Jump() { jumpRequested = true; }
    }
}
