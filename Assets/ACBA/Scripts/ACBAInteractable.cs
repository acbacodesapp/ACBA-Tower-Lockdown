using UnityEngine;

namespace ACBA
{
    public abstract class ACBAInteractable : MonoBehaviour
    {
        public string prompt = "Interact";
        public virtual void Interact(GameObject player) { }
    }
}
