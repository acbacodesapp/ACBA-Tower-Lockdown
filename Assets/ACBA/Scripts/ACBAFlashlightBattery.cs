
using System;
using UnityEngine;

namespace ACBA
{
    public class ACBAFlashlightBattery : MonoBehaviour
    {
        [Header("Battery")]
        public float maximumBattery = 100f;
        public float currentBattery = 100f;
        public float drainRate = 2f;

        [Header("Warnings")]
        public float lowBatteryThreshold = 15f;

        [Header("Replacement")]
        public float replacementDuration = 3f;
        public bool isReplacing;
        public bool isFlashlightOn;

        private float replacementTimer;

        public event Action<float> OnBatteryChanged;
        public event Action OnBatteryEmpty;
        public event Action OnLowBattery;

        private bool lowBatteryWarningSent;

        private void Update()
        {
            if (isReplacing)
            {
                replacementTimer -= Time.deltaTime;

                if (replacementTimer <= 0f)
                    FinishReplacement();

                return;
            }

            if (!isFlashlightOn || currentBattery <= 0f)
                return;

            currentBattery = Mathf.Max(
                0f,
                currentBattery - drainRate * Time.deltaTime);

            OnBatteryChanged?.Invoke(currentBattery);

            if (currentBattery <= 0f)
            {
                isFlashlightOn = false;
                OnBatteryEmpty?.Invoke();
                return;
            }

            if (currentBattery <= lowBatteryThreshold &&
                !lowBatteryWarningSent)
            {
                lowBatteryWarningSent = true;
                OnLowBattery?.Invoke();
            }
        }

        public void ToggleFlashlight(bool state)
        {
            if (isReplacing)
                return;

            isFlashlightOn = state && currentBattery > 0f;
        }

        public bool StartReplacement()
        {
            if (isReplacing || currentBattery >= maximumBattery)
                return false;

            isFlashlightOn = false;
            isReplacing = true;
            replacementTimer = replacementDuration;

            return true;
        }

        private void FinishReplacement()
        {
            currentBattery = maximumBattery;
            isReplacing = false;
            lowBatteryWarningSent = false;

            OnBatteryChanged?.Invoke(currentBattery);
        }

        public void AddBattery(float amount)
        {
            if (amount <= 0f)
                return;

            currentBattery = Mathf.Clamp(
                currentBattery + amount,
                0f,
                maximumBattery);

            if (currentBattery > lowBatteryThreshold)
                lowBatteryWarningSent = false;

            OnBatteryChanged?.Invoke(currentBattery);
        }
    }
}
