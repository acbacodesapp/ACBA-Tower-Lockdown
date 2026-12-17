
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ACBA
{
    [Serializable]
    public class ACBAKeycard
    {
        public string keycardId;
        public string cardName;
        public int accessLevel;
        public bool collected;
    }

    public class ACBAKeycardSystem : MonoBehaviour
    {
        public List<ACBAKeycard> keycards =
            new List<ACBAKeycard>();

        public event Action<ACBAKeycard> OnKeycardCollected;

        public bool CollectKeycard(string id)
        {
            ACBAKeycard card =
                keycards.Find(k => k.keycardId == id);

            if (card == null || card.collected)
                return false;

            card.collected = true;
            OnKeycardCollected?.Invoke(card);
            return true;
        }

        public bool HasAccess(int requiredLevel)
        {
            return keycards.Exists(
                k => k.collected &&
                k.accessLevel >= requiredLevel);
        }

        public bool HasKeycard(string id)
        {
            return keycards.Exists(
                k => k.collected &&
                k.keycardId == id);
        }

        public void ResetKeycards()
        {
            foreach (ACBAKeycard card in keycards)
                card.collected = false;
        }
    }
}
