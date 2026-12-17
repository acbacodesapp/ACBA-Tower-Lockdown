
using UnityEngine;
using System;

namespace ACBA
{
    public class ACBAKeycardReader : MonoBehaviour
    {
        public ACBAKeycardSystem keycardSystem;
        public ACBADoor door;

        [Header("Access Requirements")]
        public string requiredKeycardId;
        public int requiredAccessLevel = 1;

        public event Action<bool> OnAccessResult;

        public bool TryUnlock()
        {
            if (keycardSystem == null || door == null)
            {
                OnAccessResult?.Invoke(false);
                return false;
            }

            bool hasAccess;

            if (!string.IsNullOrEmpty(requiredKeycardId))
                hasAccess = keycardSystem.HasKeycard(
                    requiredKeycardId);
            else
                hasAccess = keycardSystem.HasAccess(
                    requiredAccessLevel);

            if (!hasAccess)
            {
                OnAccessResult?.Invoke(false);
                return false;
            }

            door.locked = false;
            OnAccessResult?.Invoke(true);
            return true;
        }
    }
}
