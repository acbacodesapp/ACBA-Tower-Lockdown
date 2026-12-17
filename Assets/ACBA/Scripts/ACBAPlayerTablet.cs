
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ACBA
{
    public enum ACBAMapMarkerType
    {
        Player,
        Objective,
        Security,
        Maintenance,
        Elevator,
        Stairwell,
        Camera,
        DamagedDoor
    }

    public enum ACBASystemStatus
    {
        Working,
        Disabled,
        Destroyed
    }

    [Serializable]
    public class ACBAMapMarker
    {
        public string markerId;
        public string markerName;
        public ACBAMapMarkerType markerType;
        public Vector3 worldPosition;
        public int floor = 1;
        public bool visible = true;
    }

    [Serializable]
    public class ACBATabletSystemStatus
    {
        public string systemId;
        public string systemName;
        public int floor = 1;
        public ACBASystemStatus status;
    }

    public class ACBAPlayerTablet : MonoBehaviour
    {
        [Header("Tablet Battery")]
        public float battery = 50f;
        public bool isPoweredOn = true;

        [Header("Map")]
        public bool officeMapInstalled;
        public int selectedFloor = 1;

        public List<ACBAMapMarker> markers =
            new List<ACBAMapMarker>();

        public List<ACBATabletSystemStatus> systemStatuses =
            new List<ACBATabletSystemStatus>();

        public event Action OnTabletUpdated;

        private void Update()
        {
            if (!isPoweredOn)
                return;

            if (battery <= 0f)
            {
                battery = 0f;
                isPoweredOn = false;
                OnTabletUpdated?.Invoke();
            }
        }

        public void InstallOfficeMap()
        {
            officeMapInstalled = true;
            OnTabletUpdated?.Invoke();
        }

        public void SelectFloor(int floor)
        {
            if (floor < 0 || floor > 5)
                return;

            selectedFloor = floor;
            OnTabletUpdated?.Invoke();
        }

        public void AddMarker(ACBAMapMarker marker)
        {
            if (marker == null ||
                string.IsNullOrEmpty(marker.markerId))
                return;

            markers.RemoveAll(
                m => m.markerId == marker.markerId);

            markers.Add(marker);
            OnTabletUpdated?.Invoke();
        }

        public void RemoveMarker(string id)
        {
            markers.RemoveAll(m => m.markerId == id);
            OnTabletUpdated?.Invoke();
        }

        public void UpdateSystemStatus(
            string id, ACBASystemStatus status)
        {
            ACBATabletSystemStatus system =
                systemStatuses.Find(s => s.systemId == id);

            if (system == null)
                return;

            system.status = status;
            OnTabletUpdated?.Invoke();
        }

        public void Recharge(float amount)
        {
            battery = Mathf.Clamp(battery + amount, 0f, 50f);

            if (battery > 0f)
                isPoweredOn = true;

            OnTabletUpdated?.Invoke();
        }

        public void TurnOn()
        {
            if (battery <= 0f)
                return;

            isPoweredOn = true;
            OnTabletUpdated?.Invoke();
        }

        public void TurnOff()
        {
            isPoweredOn = false;
            OnTabletUpdated?.Invoke();
        }

        public List<ACBAMapMarker> GetVisibleMarkers()
        {
            return markers.FindAll(m =>
                m.visible &&
                m.floor == selectedFloor &&
                m.markerType != ACBAMapMarkerType.Player);
        }
    }
}
