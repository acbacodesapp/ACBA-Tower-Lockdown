using UnityEngine;

namespace ACBA
{
    [RequireComponent(typeof(CharacterController))]
    public class ACBAPlayerController : MonoBehaviour
    {
        [Header("Movement")]
        public float walkSpeed = 4.2f;
        public float sprintSpeed = 6.2f;
        public float gravity = -22f;
        public float jumpHeight = 1.1f;
        [Header("Look")]
        public Transform cameraPivot;
        public float mouseSensitivity = 2.0f;
        public float touchSensitivity = 0.12f;
        public float maxLookAngle = 82f;
        CharacterController controller;
        Vector3 velocity;
        float pitch;
        Vector2 touchLook;
        Vector2 touchMove;
        bool sprinting;
        bool jumpRequested;
        float footstepTimer;
        public float FootstepInterval = 0.62f;
        void Awake() { controller = GetComponent<CharacterController>(); }
        void Update()
        {
            if (!controller || !cameraPivot) return;
            float mx = Input.GetAxis("Mouse X") * mouseSensitivity;
            float my = Input.GetAxis("Mouse Y") * mouseSensitivity;
            if (Input.touchCount > 0)
            {
                Touch t = Input.GetTouch(0);
                if (t.phase == TouchPhase.Moved) { mx += t.deltaPosition.x * touchSensitivity; my += t.deltaPosition.y * touchSensitivity; }
            }
            transform.Rotate(Vector3.up * mx);
            pitch = Mathf.Clamp(pitch - my, -maxLookAngle, maxLookAngle);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0, 0);
            Vector2 move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            move += touchMove;
            move = Vector2.ClampMagnitude(move, 1f);
            bool fast = sprinting || Input.GetKey(KeyCode.LeftShift);
            Vector3 planar = (transform.right * move.x + transform.forward * move.y) * (fast ? sprintSpeed : walkSpeed);
            if (controller.isGrounded && velocity.y < 0) velocity.y = -2f;
            if (jumpRequested && controller.isGrounded) velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumpRequested = false;
            velocity.y += gravity * Time.deltaTime;
            controller.Move((planar + Vector3.up * velocity.y) * Time.deltaTime);
            if (controller.isGrounded && planar.sqrMagnitude > 0.25f)
            {
                footstepTimer -= Time.deltaTime;
                if (footstepTimer <= 0f) { ACBANoiseSystem.EmitNoise(transform.position, fast ? 1.25f : 0.85f); footstepTimer = FootstepInterval; }
            }
            else footstepTimer = 0f;
        }
        public void SetTouchMove(Vector2 value) { touchMove = Vector2.ClampMagnitude(value, 1f); }
        public void SetSprint(bool value) { sprinting = value; }
        public void Jump() { jumpRequested = true; }
    }
}
