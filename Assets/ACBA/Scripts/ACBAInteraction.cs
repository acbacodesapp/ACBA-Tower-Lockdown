using UnityEngine;

namespace ACBA
{
    public class ACBAInteraction : MonoBehaviour
    {
        public Camera viewCamera;
        public float distance = 3f;
        public KeyCode interactKey = KeyCode.E;
        public ACBAInteractable Current { get; private set; }
        void Update()
        {
            Current = null;
            if (!viewCamera) return;
            if (Physics.Raycast(viewCamera.transform.position, viewCamera.transform.forward, out RaycastHit hit, distance))
                Current = hit.collider.GetComponentInParent<ACBAInteractable>();
            if (Current && Input.GetKeyDown(interactKey)) Current.Interact(gameObject);
        }
        public void InteractNow() { if (Current) Current.Interact(gameObject); }
    }
}
