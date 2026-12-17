
using System;
using UnityEngine;

namespace ACBA
{
    public enum ACBAEndingType
    {
        None,
        Airship,
        FrontDoor,
        Car,
        PoliceRescue
    }

    public class ACBAEndingSystem : MonoBehaviour
    {
        [Header("Ending Requirements")]
        public bool airshipAvailable;
        public bool frontDoorAvailable;
        public bool carAvailable;
        public bool policeAlarmActive;
        public bool policeRescueAvailable;

        public bool endingTriggered;
        public ACBAEndingType currentEnding =
            ACBAEndingType.None;

        public event Action<ACBAEndingType> OnEndingTriggered;

        public bool TryTriggerEnding(ACBAEndingType ending)
        {
            if (endingTriggered ||
                ending == ACBAEndingType.None)
                return false;

            if (!IsEndingAvailable(ending))
                return false;

            endingTriggered = true;
            currentEnding = ending;

            OnEndingTriggered?.Invoke(ending);
            return true;
        }

        public bool IsEndingAvailable(ACBAEndingType ending)
        {
            switch (ending)
            {
                case ACBAEndingType.Airship:
                    return airshipAvailable;

                case ACBAEndingType.FrontDoor:
                    return frontDoorAvailable;

                case ACBAEndingType.Car:
                    return carAvailable;

                case ACBAEndingType.PoliceRescue:
                    return policeRescueAvailable &&
                           policeAlarmActive;

                default:
                    return false;
            }
        }

        public void SetPoliceAlarm(bool active)
        {
            policeAlarmActive = active;

            if (!active)
                policeRescueAvailable = false;
        }

        public void UnlockPoliceRescue()
        {
            if (policeAlarmActive)
                policeRescueAvailable = true;
        }

        public void ResetEnding()
        {
            endingTriggered = false;
            currentEnding = ACBAEndingType.None;
        }
    }
}
