using UnityEngine;

namespace ACBA
{
    public class ACBADoor : ACBAInteractable
    {
        [Header("Door movement")]
        public Transform hinge;
        public float openAngle = 95f;
        public float speed = 4f;
        public bool locked;
        public bool startsOpen;

        [Header("Optional persistent damage")]
        public bool canBeBroken;
        public float breakDuration = 10f;
        public bool broken { get; private set; }
        public string persistentId;
        public bool saveWorldState = true;

        bool open;
        bool breaking;
        float breakTimer;
        Quaternion closedRotation;
        string SaveKey { get { return "ACBA_Door_" + (string.IsNullOrEmpty(persistentId) ? GetInstanceID().ToString() : persistentId); } }

        void Start()
        {
            if (!hinge) hinge = transform;
            closedRotation = hinge.localRotation;
            open = startsOpen;

            if (saveWorldState && !string.IsNullOrEmpty(persistentId))
            {
                broken = PlayerPrefs.GetInt(SaveKey + "_Broken", 0) == 1;
                open = PlayerPrefs.GetInt(SaveKey + "_Open", open ? 1 : 0) == 1;
                locked = PlayerPrefs.GetInt(SaveKey + "_Locked", locked ? 1 : 0) == 1;
            }
            if (broken) open = true;
            UpdatePrompt();
        }

        void Update()
        {
            if (breaking)
            {
                breakTimer += Time.deltaTime;
                if (breakTimer >= Mathf.Max(0.1f, breakDuration)) BreakDoor();
            }

            if (!hinge || broken) return;
            Quaternion target = closedRotation * Quaternion.Euler(0f, open ? openAngle : 0f, 0f);
            hinge.localRotation = Quaternion.Slerp(hinge.localRotation, target, Time.deltaTime * Mathf.Max(0.01f, speed));
        }

        public override bool CanInteract(GameObject player)
        {
            return base.CanInteract(player) && !broken;
        }

        public override void Interact(GameObject player)
        {
            if (broken) { prompt = "Door broken"; return; }
            if (locked) { prompt = "Locked"; return; }
            open = !open;
            breaking = false;
            UpdatePrompt();
            SaveState();
            if (open) ACBANoiseSystem.EmitNoise(transform.position, 0.35f);
        }

        public void SetLocked(bool value)
        {
            locked = value;
            SaveState();
            UpdatePrompt();
        }

        public void ForceOpen()
        {
            if (broken) return;
            locked = false;
            open = true;
            breaking = false;
            UpdatePrompt();
            SaveState();
        }

        public void BeginBreaking()
        {
            if (!canBeBroken || broken || breaking) return;
            breaking = true;
            breakTimer = 0f;
            prompt = "Door is being damaged";
            ACBANoiseSystem.EmitNoise(transform.position, 1.5f);
        }

        public void CancelBreaking()
        {
            breaking = false;
            breakTimer = 0f;
            UpdatePrompt();
        }

        public void BreakDoor()
        {
            if (broken) return;
            broken = true;
            breaking = false;
            locked = false;
            open = true;
            prompt = "Broken door";
            SaveState();
            ACBANoiseSystem.EmitNoise(transform.position, 2f);
        }

        void UpdatePrompt()
        {
            if (broken) prompt = "Broken door";
            else if (breaking) prompt = "Door is being damaged";
            else prompt = locked ? "Locked" : (open ? "Close door" : "Open door");
        }

        void SaveState()
        {
            if (!saveWorldState || string.IsNullOrEmpty(persistentId)) return;
            PlayerPrefs.SetInt(SaveKey + "_Broken", broken ? 1 : 0);
            PlayerPrefs.SetInt(SaveKey + "_Open", open ? 1 : 0);
            PlayerPrefs.SetInt(SaveKey + "_Locked", locked ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}
