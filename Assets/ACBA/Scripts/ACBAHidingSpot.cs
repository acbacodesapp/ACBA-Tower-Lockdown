using UnityEngine;

namespace ACBA
{
    public class ACBAHidingSpot : ACBAInteractable
    {
        public Transform hidePoint;
        public Transform exitPoint;
        public bool occupied { get; private set; }
        GameObject occupant;
        public override void Interact(GameObject player)
        {
            if (!player) return;
            if (!occupied)
            {
                occupant = player; occupied = true;
                var cc = player.GetComponent<CharacterController>(); if (cc) cc.enabled = false;
                player.transform.position = hidePoint ? hidePoint.position : transform.position;
                player.transform.rotation = hidePoint ? hidePoint.rotation : transform.rotation;
                if (cc) cc.enabled = true;
                var controller = player.GetComponent<ACBAPlayerController>(); if (controller) controller.enabled = false;
                prompt = "Exit hiding";
            }
            else if (occupant == player) Exit();
        }
        public void Exit()
        {
            if (!occupant) return;
            var cc = occupant.GetComponent<CharacterController>(); if (cc) cc.enabled = false;
            occupant.transform.position = exitPoint ? exitPoint.position : transform.position + transform.forward;
            if (cc) cc.enabled = true;
            var controller = occupant.GetComponent<ACBAPlayerController>(); if (controller) controller.enabled = true;
            occupant = null; occupied = false; prompt = "Hide";
        }
        public GameObject SearchAndReveal()
        {
            if(!occupied || !occupant) return null;
            GameObject found=occupant;
            Exit();
            return found;
        }
        public bool IsOccupied => occupied;
    }
}
