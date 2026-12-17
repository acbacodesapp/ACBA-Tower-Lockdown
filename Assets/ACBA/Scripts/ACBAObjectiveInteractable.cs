using UnityEngine;

namespace ACBA
{
    public class ACBAObjectiveInteractable : ACBAInteractable
    {
        public string taskIdToComplete;
        public bool requiresPower;
        public bool oneUse = true;

        public override void Interact(GameObject player)
        {
            if (requiresPower && !ACBAGameState.PowerRestored)
            {
                prompt = "No power";
                return;
            }

            if (string.IsNullOrEmpty(taskIdToComplete))
            {
                prompt = "Unavailable";
                return;
            }

            if (taskIdToComplete == "restore_power") ACBAGameState.PowerRestored = true;
            if (taskIdToComplete == "unlock_exit") ACBAGameState.LockdownReleased = true;

            ACBATaskSystem tasks = FindObjectOfType<ACBATaskSystem>();
            if (tasks) tasks.Complete(taskIdToComplete);

            prompt = "Completed";
            if (oneUse) enabled = false;
        }
    }

    public static class ACBAGameState
    {
        public static bool PowerRestored;
        public static bool LockdownReleased;

        public static void Reset()
        {
            PowerRestored = false;
            LockdownReleased = false;
        }
    }
}
