
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ACBA
{
    [Serializable]
    public class ACBATask
    {
        public string id;
        public string title;

        [TextArea]
        public string description;

        public bool completed;
    }

    [Serializable]
    public class ACBATaskSaveData
    {
        public List<string> completedIds = new List<string>();
    }

    public class ACBATaskSystem : MonoBehaviour
    {
        [Header("Tasks for this chapter")]
        public List<ACBATask> tasks = new List<ACBATask>();

        [Header("Optional randomized task pool")]
        public bool randomizeTasksOnNewGame;
        [Min(1)] public int randomizedTaskCount = 4;
        public List<ACBATask> taskPool = new List<ACBATask>();

        [Header("Local save")]
        public bool saveProgress = true;
        public string saveSlotId = "Slot1";

        public event Action OnTasksChanged;

        public int CompletedCount
        {
            get
            {
                int count = 0;

                for (int i = 0; i < tasks.Count; i++)
                {
                    if (tasks[i] != null && tasks[i].completed)
                        count++;
                }

                return count;
            }
        }

        public int TotalCount => tasks.Count;

        private void Start()
        {
            if (tasks.Count == 0)
                AddDefaultTasks();

            if (saveProgress)
                LoadProgress();

            OnTasksChanged?.Invoke();
        }

        private void AddDefaultTasks()
        {
            Add("restore_power", "Restore power",
                "Reach the electrical room and restart the tower power.");

            Add("unlock_exit", "Lift the lockdown",
                "Find the security control and release the emergency lockdown.");

            Add("escape", "Reach an exit",
                "Find a safe way out of the tower.");
        }

        private void Add(string id, string title, string description)
        {
            tasks.Add(new ACBATask
            {
                id = id,
                title = title,
                description = description
            });
        }

        public void ResetTasksForNewGame()
        {
            if (randomizeTasksOnNewGame && taskPool.Count > 0)
            {
                tasks.Clear();

                List<ACBATask> available =
                    new List<ACBATask>(taskPool);

                int count = Mathf.Clamp(
                    randomizedTaskCount, 1, available.Count);

                for (int i = 0; i < count; i++)
                {
                    int index = UnityEngine.Random.Range(
                        0, available.Count);

                    ACBATask source = available[index];
                    available.RemoveAt(index);

                    tasks.Add(new ACBATask
                    {
                        id = source.id,
                        title = source.title,
                        description = source.description,
                        completed = false
                    });
                }
            }
            else
            {
                for (int i = 0; i < tasks.Count; i++)
                {
                    if (tasks[i] != null)
                        tasks[i].completed = false;
                }

                if (tasks.Count == 0)
                    AddDefaultTasks();
            }

            if (saveProgress)
                SaveProgress();

            OnTasksChanged?.Invoke();
        }

        public void Complete(string id)
        {
            if (string.IsNullOrEmpty(id))
                return;

            ACBATask task =
                tasks.Find(t => t != null && t.id == id);

            if (task != null && !task.completed)
            {
                task.completed = true;

                if (saveProgress)
                    SaveProgress();

                OnTasksChanged?.Invoke();
            }
        }

        public bool IsComplete(string id)
        {
            ACBATask task =
                tasks.Find(t => t != null && t.id == id);

            return task != null && task.completed;
        }

        public void SaveProgress()
        {
            if (!saveProgress)
                return;

            ACBATaskSaveData data =
                new ACBATaskSaveData();

            for (int i = 0; i < tasks.Count; i++)
            {
                if (tasks[i] != null && tasks[i].completed)
                    data.completedIds.Add(tasks[i].id);
            }

            PlayerPrefs.SetString(
                SaveKey(),
                UnityEngine.JsonUtility.ToJson(data));

            PlayerPrefs.Save();
        }

        public void LoadProgress()
        {
            if (!saveProgress)
                return;

            string json = PlayerPrefs.GetString(SaveKey(), "");

            if (string.IsNullOrEmpty(json))
                return;

            ACBATaskSaveData data =
                UnityEngine.JsonUtility.FromJson<ACBATaskSaveData>(json);

            if (data == null || data.completedIds == null)
                return;

            for (int i = 0; i < tasks.Count; i++)
            {
                if (tasks[i] != null)
                {
                    tasks[i].completed =
                        data.completedIds.Contains(tasks[i].id);
                }
            }
        }

        private string SaveKey()
        {
            return "ACBA_Tasks_" + saveSlotId;
        }
    }
}
