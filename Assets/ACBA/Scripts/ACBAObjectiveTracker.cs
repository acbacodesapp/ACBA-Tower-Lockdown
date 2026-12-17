
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ACBA
{
    [Serializable]
    public class ACBAObjectiveEntry
    {
        public string objectiveId;
        public string objectiveName;
        [TextArea] public string description;
        public bool completed;
        public int currentProgress;
        public int requiredProgress = 1;
    }

    public class ACBAObjectiveTracker : MonoBehaviour
    {
        [Header("Objectives")]
        public List<ACBAObjectiveEntry> objectives =
            new List<ACBAObjectiveEntry>();

        public event Action<ACBAObjectiveEntry> OnObjectiveCompleted;
        public event Action OnAllObjectivesCompleted;

        public void AddObjective(
            string id,
            string name,
            string description,
            int requiredProgress = 1)
        {
            if (string.IsNullOrEmpty(id) || FindObjective(id) != null)
                return;

            objectives.Add(new ACBAObjectiveEntry
            {
                objectiveId = id,
                objectiveName = name,
                description = description,
                requiredProgress = Mathf.Max(1, requiredProgress),
                currentProgress = 0,
                completed = false
            });
        }

        public void AddProgress(string id, int amount = 1)
        {
            ACBAObjectiveEntry objective = FindObjective(id);

            if (objective == null || objective.completed || amount <= 0)
                return;

            objective.currentProgress = Mathf.Min(
                objective.currentProgress + amount,
                objective.requiredProgress);

            if (objective.currentProgress >= objective.requiredProgress)
                CompleteObjective(objective);
        }

        public void CompleteObjective(string id)
        {
            ACBAObjectiveEntry objective = FindObjective(id);

            if (objective != null)
                CompleteObjective(objective);
        }

        private void CompleteObjective(ACBAObjectiveEntry objective)
        {
            if (objective.completed)
                return;

            objective.completed = true;
            objective.currentProgress = objective.requiredProgress;

            OnObjectiveCompleted?.Invoke(objective);

            if (AreAllObjectivesCompleted())
                OnAllObjectivesCompleted?.Invoke();
        }

        public ACBAObjectiveEntry FindObjective(string id)
        {
            return objectives.Find(
                objective => objective.objectiveId == id);
        }

        public bool AreAllObjectivesCompleted()
        {
            return objectives.Count > 0 &&
                   objectives.TrueForAll(objective => objective.completed);
        }

        public int GetCompletedCount()
        {
            return objectives.FindAll(
                objective => objective.completed).Count;
        }

        public void ResetObjectives()
        {
            foreach (ACBAObjectiveEntry objective in objectives)
            {
                objective.completed = false;
                objective.currentProgress = 0;
            }
        }
    }
}
