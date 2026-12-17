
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

        [Header("Ending Connection")]
        public ACBAEndingSystem endingSystem;

        public event Action OnAlarmActivated;
        public event Action OnAlarmDeactivated;
        public event Action OnPoliceRescueUnlocked;

        private void Awake()
        {
            if (endingSystem == null)
                endingSystem = GetComponent<ACBAEndingSystem>();
        }

        private void Update()
        {
            if (!alarmActive || policeRescueUnlocked)
                return;

            activeTime += Time.deltaTime;

            if (activeTime >= requiredRescueTime)
            {
                policeRescueUnlocked = true;

                if (endingSystem != null)
                {
                    endingSystem.SetPoliceAlarm(true);
                    endingSystem.UnlockPoliceRescue();
                }

                OnPoliceRescueUnlocked?.Invoke();
            }
        }

        public void ActivateAlarm()
        {
            if (alarmActive)
                return;

            alarmActive = true;

            if (endingSystem != null)
                endingSystem.SetPoliceAlarm(true);

            OnAlarmActivated?.Invoke();
        }

        public void DeactivateAlarm()
        {
            if (!canBeDisabled || !alarmActive)
                return;

            alarmActive = false;

            if (endingSystem != null)
                endingSystem.SetPoliceAlarm(false);

            OnAlarmDeactivated?.Invoke();
        }

        public void ResetAlarm()
        {
            alarmActive = false;
            activeTime = 0f;
            policeRescueUnlocked = false;

            if (endingSystem != null)
                endingSystem.SetPoliceAlarm(false);
        }

        public float GetRemainingRescueTime()
        {
            return Mathf.Max(0f, requiredRescueTime - activeTime);
        }
    }
}
