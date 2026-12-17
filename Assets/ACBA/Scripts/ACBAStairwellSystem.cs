
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ACBA
{
    [Serializable]
    public class ACBAStairwell
    {
        public string stairwellId;
        public string stairwellName;
        public int connectedFloorA;
        public int connectedFloorB;
        public Transform landingA;
        public Transform landingB;
        public bool accessible = true;
    }

    public class ACBAStairwellSystem : MonoBehaviour
    {
        public List<ACBAStairwell> stairwells =
            new List<ACBAStairwell>();

        public event Action<ACBAStairwell> OnStairwellChanged;

        public bool CanTravel(
            string stairwellId, int fromFloor, int toFloor)
        {
            ACBAStairwell stair = FindStairwell(stairwellId);

            if (stair == null || !stair.accessible)
                return false;

            return
                (fromFloor == stair.connectedFloorA &&
                 toFloor == stair.connectedFloorB) ||
                (fromFloor == stair.connectedFloorB &&
                 toFloor == stair.connectedFloorA);
        }

        public bool Travel(
            string stairwellId,
            int fromFloor,
            Transform player)
        {
            if (player == null)
                return false;

            ACBAStairwell stair = FindStairwell(stairwellId);

            if (stair == null || !stair.accessible)
                return false;

            Transform destination = null;

            if (fromFloor == stair.connectedFloorA)
                destination = stair.landingB;
            else if (fromFloor == stair.connectedFloorB)
                destination = stair.landingA;

            if (destination == null)
                return false;

            CharacterController controller =
                player.GetComponent<CharacterController>();

            if (controller != null)
                controller.enabled = false;

            player.SetPositionAndRotation(
                destination.position,
                destination.rotation);

            if (controller != null)
                controller.enabled = true;

            OnStairwellChanged?.Invoke(stair);
            return true;
        }

        public void SetAccessible(string id, bool accessible)
        {
            ACBAStairwell stair = FindStairwell(id);

            if (stair == null)
                return;

            stair.accessible = accessible;
            OnStairwellChanged?.Invoke(stair);
        }

        private ACBAStairwell FindStairwell(string id)
        {
            return stairwells.Find(s => s.stairwellId == id);
        }
    }
}
