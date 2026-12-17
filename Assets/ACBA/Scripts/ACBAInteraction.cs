using UnityEngine;

namespace ACBA
{
    public class ACBAInteraction : MonoBehaviour
    {
        public Camera viewCamera;
        public float distance = 3f;
        public KeyCode interactKey = KeyCode.E;
        public LayerMask interactionMask = ~0;
        public bool showDebugRay;
        public ACBAInteractable Current { get; private set; }

        void Update()
        {
            RefreshTarget();
            if (Current && Input.GetKeyDown(interactKey)) InteractNow();
        }

        public void RefreshTarget()
        {
            Current = null;
            if (!viewCamera) return;

            Ray ray = new Ray(viewCamera.transform.position, viewCamera.transform.forward);
            if (showDebugRay) Debug.DrawRay(ray.origin, ray.direction * distance, Color.cyan);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, distance, interactionMask, QueryTriggerInteraction.Ignore))
            {
                ACBAInteractable target = hit.collider.GetComponentInParent<ACBAInteractable>();
                if (target && target.CanInteract(gameObject)) Current = target;
            }
        }

        public void InteractNow()
        {
            if (Current && Current.CanInteract(gameObject)) Current.Interact(gameObject);
        }
    }
}
