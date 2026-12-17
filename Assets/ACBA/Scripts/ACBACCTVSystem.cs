
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ACBA
{
    public enum ACBACameraStatus
    {
        Working,
        Disabled,
        Destroyed
    }

    [Serializable]
    public class ACBACamera
    {
        public string cameraId;
        public string cameraName;
        public Camera securityCamera;
        public ACBACameraStatus status =
            ACBACameraStatus.Working;
    }

    public class ACBACCTVSystem : MonoBehaviour
    {
        public List<ACBACamera> cameras =
            new List<ACBACamera>();

        public int selectedCamera = -1;

        public event Action<ACBACamera> OnCameraSelected;
        public event Action<ACBACamera> OnCameraStatusChanged;

        public bool SelectCamera(int index)
        {
            if (index < 0 || index >= cameras.Count)
                return false;

            ACBACamera camera = cameras[index];

            if (camera.status != ACBACameraStatus.Working ||
                camera.securityCamera == null)
                return false;

            selectedCamera = index;
            OnCameraSelected?.Invoke(camera);
            return true;
        }

        public void DisableCamera(int index)
        {
            SetCameraStatus(index, ACBACameraStatus.Disabled);
        }

        public void DestroyCamera(int index)
        {
            SetCameraStatus(index, ACBACameraStatus.Destroyed);
        }

        public void RepairCamera(int index)
        {
            SetCameraStatus(index, ACBACameraStatus.Working);
        }

        private void SetCameraStatus(
            int index, ACBACameraStatus newStatus)
        {
            if (index < 0 || index >= cameras.Count)
                return;

            ACBACamera camera = cameras[index];

            if (camera.status == ACBACameraStatus.Destroyed &&
                newStatus != ACBACameraStatus.Destroyed)
                return;

            camera.status = newStatus;

            if (camera.securityCamera != null)
                camera.securityCamera.enabled =
                    newStatus == ACBACameraStatus.Working;

            if (selectedCamera == index &&
                newStatus != ACBACameraStatus.Working)
                selectedCamera = -1;

            OnCameraStatusChanged?.Invoke(camera);
        }
    }
}
