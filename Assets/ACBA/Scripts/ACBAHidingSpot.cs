using UnityEngine;

namespace ACBA
{
    public class ACBAHidingSpot : ACBAInteractable
    {
        public Transform hidePoint;
        public Transform exitPoint;
        public bool occupied { get; private set; }
        public GameObject Occupant { get { return occupant; } }
        GameObject occupant;

        public override bool CanInteract(GameObject player)
        {
            return base.CanInteract(player) && (!occupied || occupant == player);
        }

        public override void Interact(GameObject player)
        {
            if (!player) return;
            if (!occupied)
            {
                occupant = player;
                occupied = true;
                CharacterController cc = player.GetComponent<CharacterController>();
                if (cc) cc.enabled = false;
                player.transform.position = hidePoint ? hidePoint.position : transform.position;
                player.transform.rotation = hidePoint ? hidePoint.rotation : transform.rotation;
                if (cc) cc.enabled = true;

                ACBAPlayerController controller = player.GetComponent<ACBAPlayerController>();
                if (controller) controller.SetHidden(true);
                prompt = "Exit hiding";
                ACBANoiseSystem.EmitNoise(transform.position, 0.1f);
            }
            else if (occupant == player) Exit();
        }

        public void Exit()
        {
            if (!occupant) { occupied = false; prompt = "Hide"; return; }
            CharacterController cc = occupant.GetComponent<CharacterController>();
            if (cc) cc.enabled = false;
            occupant.transform.position = exitPoint ? exitPoint.position : transform.position + transform.forward;
            if (cc) cc.enabled = true;

            ACBAPlayerController controller = occupant.GetComponent<ACBAPlayerController>();
            if (controller) controller.SetHidden(false);
            occupant = null;
            occupied = false;
            prompt = "Hide";
        }

        public GameObject SearchAndReveal()
        {
            if (!occupied || !occupant) return null;
            GameObject found = occupant;
            Exit();
            return found;
        }

        public bool IsOccupied { get { return occupied && occupant; } }

        void OnDisable()
        {
            if (occupant) Exit();
        }
    }
}
