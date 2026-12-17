using UnityEngine;

namespace ACBA
{
    /// <summary>Base class for objects that can be used by the player.</summary>
    public abstract class ACBAInteractable : MonoBehaviour
    {
        [Tooltip("Text shown when the player looks at this object.")]
        public string prompt = "Interact";

        public virtual bool CanInteract(GameObject player) { return enabled && gameObject.activeInHierarchy; }

        public virtual void Interact(GameObject player) { }
    }
}
