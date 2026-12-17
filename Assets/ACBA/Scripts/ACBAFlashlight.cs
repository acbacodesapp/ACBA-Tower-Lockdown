using System;
using UnityEngine;

namespace ACBA
{
    public class ACBAFlashlight : MonoBehaviour
    {
        public Light beam;
        public KeyCode toggleKey = KeyCode.F;
        [Header("Battery")]
        public float maxBatterySeconds = 300f;
        public float batterySeconds = 300f;
        public float rechargePerSecond = 0f;
        public bool rechargeWhenOff;
        public float lowBatteryThreshold = 30f;
        public bool flickerWhenLow = true;

        public event Action<float> OnBatteryChanged;
        float flickerTimer;
        bool flickerForcedOff;
        public bool IsOn { get { return beam && beam.enabled; } }
        public float BatteryPercent { get { return maxBatterySeconds <= 0f ? 0f : Mathf.Clamp01(batterySeconds / maxBatterySeconds) * 100f; } }

        void Start()
        {
            maxBatterySeconds = Mathf.Max(1f, maxBatterySeconds);
            batterySeconds = Mathf.Clamp(batterySeconds, 0f, maxBatterySeconds);
            if (beam && batterySeconds <= 0f) beam.enabled = false;
        }

        void Update()
        {
            if (Input.GetKeyDown(toggleKey)) Toggle();

            if (IsOn)
            {
                batterySeconds = Mathf.Max(0f, batterySeconds - Time.deltaTime);
                if (batterySeconds <= 0f && beam) beam.enabled = false;
                else if (flickerWhenLow && batterySeconds <= lowBatteryThreshold)
                {
                    flickerTimer -= Time.deltaTime;
                    if (flickerTimer <= 0f)
                    {
                        flickerForcedOff = !flickerForcedOff;
                        beam.enabled = !flickerForcedOff;
                        flickerTimer = flickerForcedOff ? UnityEngine.Random.Range(0.04f, 0.12f) : UnityEngine.Random.Range(0.15f, 0.5f);
                    }
                }
                else if (flickerForcedOff)
                {
                    flickerForcedOff = false;
                    beam.enabled = true;
                }
            }
            else if (rechargeWhenOff && rechargePerSecond > 0f)
            {
                batterySeconds = Mathf.Min(maxBatterySeconds, batterySeconds + rechargePerSecond * Time.deltaTime);
            }
            OnBatteryChanged?.Invoke(BatteryPercent);
        }

        public void Toggle()
        {
            if (!beam) return;
            if (beam.enabled) beam.enabled = false;
            else if (batterySeconds > 0f) beam.enabled = true;
        }

        public bool ReplaceBattery(float secondsToAdd)
        {
            if (secondsToAdd <= 0f || batterySeconds >= maxBatterySeconds) return false;
            batterySeconds = Mathf.Min(maxBatterySeconds, batterySeconds + secondsToAdd);
            OnBatteryChanged?.Invoke(BatteryPercent);
            return true;
        }

        public void SetBattery(float seconds)
        {
            batterySeconds = Mathf.Clamp(seconds, 0f, maxBatterySeconds);
            if (beam && batterySeconds <= 0f) beam.enabled = false;
            OnBatteryChanged?.Invoke(BatteryPercent);
        }
    }
}
