using System;
using UnityEngine;

namespace ACBA
{
    public class ACBAGameFlow : MonoBehaviour
    {
        [Header("Chapter 1 scene roots")]
        public GameObject workdayRoot;
        public GameObject meetingOpeningRoot;
        public GameObject wakeUpGameplayRoot;
        public ACBATaskSystem tasks;

        [Header("Start mode")]
        [Tooltip("Keep enabled to preserve the previous behaviour (start after the meeting attack). Disable to begin with the workday.")]
        public bool startAfterMeeting = true;

        public enum Chapter1Phase { Workday, Meeting, Aftermath, Escape }
        public Chapter1Phase CurrentPhase { get; private set; }
        public event Action<Chapter1Phase> OnPhaseChanged;

        void Start()
        {
            ACBAGameState.Reset();
            if (startAfterMeeting) BeginAftermath();
            else BeginWorkday();
        }

        public void StartNewGame(bool beginAfterMeetingSequence)
        {
            ACBAGameState.Reset();
            if (tasks) tasks.ResetTasksForNewGame();
            if (beginAfterMeetingSequence) BeginAftermath();
            else BeginWorkday();
        }

        public void BeginWorkday()
        {
            SetRoot(workdayRoot, true);
            SetRoot(meetingOpeningRoot, false);
            SetRoot(wakeUpGameplayRoot, false);
            SetPhase(Chapter1Phase.Workday);
        }

        public void BeginMeeting()
        {
            SetRoot(workdayRoot, false);
            SetRoot(meetingOpeningRoot, true);
            SetRoot(wakeUpGameplayRoot, false);
            SetPhase(Chapter1Phase.Meeting);
        }

        public void BeginAftermath()
        {
            SetRoot(workdayRoot, false);
            SetRoot(meetingOpeningRoot, false);
            SetRoot(wakeUpGameplayRoot, true);
            SetPhase(Chapter1Phase.Aftermath);
        }

        public bool CanEscape { get { return ACBAGameState.LockdownReleased; } }

        public void TryEscape()
        {
            if (!CanEscape) return;
            SetPhase(Chapter1Phase.Escape);
            Debug.Log("ACBA Chapter 1: Escape ending reached.");
        }

        public void CallForHelp()
        {
            if (!CanEscape)
            {
                Debug.Log("ACBA: Complete the required lockdown objectives before calling for help.");
                return;
            }
            SetPhase(Chapter1Phase.Escape);
            Debug.Log("ACBA Chapter 1: Call for Help ending reached.");
        }

        void SetRoot(GameObject root, bool active)
        {
            if (root) root.SetActive(active);
        }

        void SetPhase(Chapter1Phase phase)
        {
            CurrentPhase = phase;
            OnPhaseChanged?.Invoke(phase);
        }
    }
}
