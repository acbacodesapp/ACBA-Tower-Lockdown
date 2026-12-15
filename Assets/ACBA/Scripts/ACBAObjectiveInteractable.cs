using UnityEngine;

namespace ACBA
{
    public class ACBAObjectiveInteractable : ACBAInteractable
    {
        public string taskIdToComplete;
        public bool requiresPower;
        public override void Interact(GameObject player)
        {
            var tasks = FindObjectOfType<ACBATaskSystem>();
            if (requiresPower && !ACBAGameState.PowerRestored) { prompt = "No power"; return; }
            if (taskIdToComplete == "restore_power") ACBAGameState.PowerRestored = true;
            if (taskIdToComplete == "unlock_exit") ACBAGameState.LockdownReleased = true;
            if (tasks) tasks.Complete(taskIdToComplete);
            prompt = "Completed";
            enabled = false;
        }
    }
    public static class ACBAGameState
    {
        public static bool PowerRestored;
        public static bool LockdownReleased;
        public static void Reset() { PowerRestored=false; LockdownReleased=false; }
    }
}
