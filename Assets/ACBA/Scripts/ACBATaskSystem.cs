using System;
using System.Collections.Generic;
using UnityEngine;

namespace ACBA
{
    [Serializable] public class ACBATask { public string id; public string title; [TextArea] public string description; public bool completed; }
    public class ACBATaskSystem : MonoBehaviour
    {
        public List<ACBATask> tasks = new List<ACBATask>();
        public event Action OnTasksChanged;
        void Start()
        {
            if (tasks.Count == 0)
            {
                Add("restore_power", "Restore power", "Reach the electrical room and restart the tower power.");
                Add("unlock_exit", "解除 lockdown / Lift the lockdown", "Find the security control and release the emergency lockdown.");
                Add("escape", "Reach an exit", "Find a safe way out of the tower.");
            }
        }
        void Add(string id, string title, string description) { tasks.Add(new ACBATask { id=id, title=title, description=description }); }
        public void Complete(string id)
        {
            var task = tasks.Find(t => t.id == id);
            if (task != null && !task.completed) { task.completed = true; OnTasksChanged?.Invoke(); }
        }
        public bool IsComplete(string id) { var t=tasks.Find(x=>x.id==id); return t!=null && t.completed; }
    }
}
