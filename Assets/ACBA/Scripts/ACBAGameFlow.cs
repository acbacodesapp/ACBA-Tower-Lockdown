using UnityEngine;

namespace ACBA
{
    public class ACBAGameFlow : MonoBehaviour
    {
        public GameObject meetingOpeningRoot;
        public GameObject wakeUpGameplayRoot;
        public ACBATaskSystem tasks;
        void Start()
        {
            ACBAGameState.Reset();
            // Chapter 1 starts after the meeting attack: the player wakes among the aftermath.
            if(meetingOpeningRoot) meetingOpeningRoot.SetActive(false);
            if(wakeUpGameplayRoot) wakeUpGameplayRoot.SetActive(true);
        }
        public bool CanEscape => ACBAGameState.LockdownReleased;
        public void TryEscape()
        {
            if(!CanEscape) return;
            Debug.Log("ACBA Chapter 1: Escape ending reached.");
        }
        public void CallForHelp()
        {
            Debug.Log("ACBA Chapter 1: Call for Help ending — Chapter 2 unlocked.");
        }
    }
}
