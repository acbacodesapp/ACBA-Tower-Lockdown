using UnityEngine;

namespace ACBA
{
    public class ACBAFlashlight : MonoBehaviour
    {
        public Light beam;
        public KeyCode toggleKey = KeyCode.F;
        public float batterySeconds = 300f;
        public float rechargePerSecond = 0.0f;
        public bool IsOn => beam && beam.enabled;
        void Update()
        {
            if (Input.GetKeyDown(toggleKey)) Toggle();
            if (beam && beam.enabled) batterySeconds = Mathf.Max(0, batterySeconds - Time.deltaTime);
            else batterySeconds = Mathf.Min(300f, batterySeconds + rechargePerSecond * Time.deltaTime);
            if (batterySeconds <= 0 && beam) beam.enabled = false;
        }
        public void Toggle() { if (beam && (beam.enabled || batterySeconds > 0)) beam.enabled = !beam.enabled; }
    }
}
