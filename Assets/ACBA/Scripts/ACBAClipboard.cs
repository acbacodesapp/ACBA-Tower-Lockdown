
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ACBA
{
    [Serializable]
    public class ACBAClipboardTask
    {
        public string taskId;
        public string taskName;
        public bool completed;
    }

    public class ACBAClipboard : MonoBehaviour
    {
        public List<ACBAClipboardTask> tasks =
            new List<ACBAClipboardTask>();

        public event Action OnClipboardChanged;

        public void AddTask(string id, string name)
        {
            if (string.IsNullOrEmpty(id))
                return;

            if (tasks.Exists(t => t.taskId == id))
                return;

            tasks.Add(new ACBAClipboardTask
            {
                taskId = id,
                taskName = name,
                completed = false
            });

            OnClipboardChanged?.Invoke();
        }

        public bool CompleteTask(string id)
        {
            ACBAClipboardTask task =
                tasks.Find(t => t.taskId == id);

            if (task == null || task.completed)
                return false;

            task.completed = true;
            OnClipboardChanged?.Invoke();
            return true;
        }

        public bool IsCompleted(string id)
        {
            ACBAClipboardTask task =
                tasks.Find(t => t.taskId == id);

            return task != null && task.completed;
        }

        public void RemoveTask(string id)
        {
            tasks.RemoveAll(t => t.taskId == id);
            OnClipboardChanged?.Invoke();
        }

        public void ClearClipboard()
        {
            tasks.Clear();
            OnClipboardChanged?.Invoke();
        }
    }
}
