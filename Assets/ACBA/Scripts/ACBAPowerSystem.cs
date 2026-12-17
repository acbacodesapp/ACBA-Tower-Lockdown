
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ACBA
{
    [Serializable]
    public class ACBAPowerZone
    {
        public string zoneId;
        public string zoneName;
        public bool hasPower = true;
        public bool fuseInstalled = true;
    }

    public class ACBAPowerSystem : MonoBehaviour
    {
        public List<ACBAPowerZone> zones =
            new List<ACBAPowerZone>();

        public event Action<ACBAPowerZone> OnPowerChanged;

        public void CutPower(string zoneId)
        {
            SetPower(zoneId, false);
        }

        public void RestorePower(string zoneId)
        {
            ACBAPowerZone zone = FindZone(zoneId);

            if (zone == null || !zone.fuseInstalled)
                return;

            SetPower(zoneId, true);
        }

        public bool ReplaceFuse(string zoneId)
        {
            ACBAPowerZone zone = FindZone(zoneId);

            if (zone == null)
                return false;

            zone.fuseInstalled = true;
            RestorePower(zoneId);
            return true;
        }

        public void RemoveFuse(string zoneId)
        {
            ACBAPowerZone zone = FindZone(zoneId);

            if (zone == null)
                return;

            zone.fuseInstalled = false;
            SetPower(zoneId, false);
        }

        public bool HasPower(string zoneId)
        {
            ACBAPowerZone zone = FindZone(zoneId);
            return zone != null && zone.hasPower;
        }

        private void SetPower(string zoneId, bool state)
        {
            ACBAPowerZone zone = FindZone(zoneId);

            if (zone == null)
                return;

            zone.hasPower = state;
            OnPowerChanged?.Invoke(zone);
        }

        private ACBAPowerZone FindZone(string zoneId)
        {
            return zones.Find(z => z.zoneId == zoneId);
        }
    }
}
