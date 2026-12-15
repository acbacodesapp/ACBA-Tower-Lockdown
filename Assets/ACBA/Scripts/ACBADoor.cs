using UnityEngine;

namespace ACBA
{
    public class ACBADoor : ACBAInteractable
    {
        public Transform hinge;
        public float openAngle = 95f;
        public float speed = 4f;
        public bool locked;
        bool open;
        Quaternion closedRotation;
        void Start() { if (!hinge) hinge = transform; closedRotation = hinge.localRotation; }
        void Update()
        {
            if (!hinge) return;
            Quaternion target = closedRotation * Quaternion.Euler(0, open ? openAngle : 0, 0);
            hinge.localRotation = Quaternion.Slerp(hinge.localRotation, target, Time.deltaTime * speed);
        }
        public override void Interact(GameObject player)
        {
            if (locked) { prompt = "Locked"; return; }
            open = !open;
            prompt = open ? "Close door" : "Open door";
        }
        public void SetLocked(bool value) { locked = value; }
        public void ForceOpen() { locked = false; open = true; }
    }
}
