
using System;
using UnityEngine;

namespace ACBA
{
    public class ACBASecurityAlarm : MonoBehaviour
    {
        [Header("Alarm Settings")]
        public bool alarmActive;
        public float requiredRescueTime = 120f;
        public float activeTime;
        public bool policeRescueUnlocked;

        [Header("Alarm Controls")]
        public bool canBeDisabled = true;

        public event Action OnAlarmActivated;
        public event Action OnAlarmDeactivated;
        public event Action OnPoliceRescueUnlocked;

        private void Update()
        {
            if (!alarmActive || policeRescueUnlocked)
                return;

            activeTime += Time.deltaTime;

            if (activeTime >= requiredRescueTime)
            {
                policeRescueUnlocked = true;
                OnPoliceRescueUnlocked?.Invoke();
            }
        }

        public void ActivateAlarm()
        {
            if (alarmActive)
                return;

            alarmActive = true;
            OnAlarmActivated?.Invoke();
        }

        public void DeactivateAlarm()
        {
            if (!canBeDisabled || !alarmActive)
                return;

            alarmActive = false;
            OnAlarmDeactivated?.Invoke();
        }

        public void ResetAlarm()
        {
            alarmActive = false;
            activeTime = 0f;
            policeRescueUnlocked = false;
        }

        public float GetRemainingRescueTime()
        {
            return Mathf.Max(0f, requiredRescueTime - activeTime);
        }
    }
}
