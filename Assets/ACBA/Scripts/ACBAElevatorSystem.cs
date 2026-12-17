
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ACBA
{
    public enum ACBAElevatorStatus
    {
        Idle,
        Moving,
        Disabled,
        EmergencyStopped
    }

    [Serializable]
    public class ACBAElevator
    {
        public string elevatorId;
        public string elevatorName;
        public int currentFloor = 1;
        public int targetFloor = 1;
        public bool operational = true;
        public ACBAElevatorStatus status =
            ACBAElevatorStatus.Idle;
        public Transform elevatorCabin;
        public float floorHeight = 4f;
        public float movementSpeed = 2f;
    }

    public class ACBAElevatorSystem : MonoBehaviour
    {
        public List<ACBAElevator> elevators =
            new List<ACBAElevator>();

        public int minimumFloor = 1;
        public int maximumFloor = 5;

        public event Action<ACBAElevator> OnElevatorChanged;

        private void Update()
        {
            foreach (ACBAElevator elevator in elevators)
                UpdateElevator(elevator);
        }

        public bool CallElevator(string id, int floor)
        {
            ACBAElevator elevator = FindElevator(id);

            if (elevator == null ||
                !elevator.operational ||
                elevator.status ==
                    ACBAElevatorStatus.EmergencyStopped)
                return false;

            if (floor < minimumFloor || floor > maximumFloor)
                return false;

            elevator.targetFloor = floor;
            elevator.status = ACBAElevatorStatus.Moving;

            OnElevatorChanged?.Invoke(elevator);
            return true;
        }

        public void DisableElevator(string id)
        {
            SetOperational(id, false);
        }

        public void EnableElevator(string id)
        {
            SetOperational(id, true);
        }

        public void EmergencyStop(string id)
        {
            ACBAElevator elevator = FindElevator(id);

            if (elevator == null)
                return;

            elevator.status =
                ACBAElevatorStatus.EmergencyStopped;

            OnElevatorChanged?.Invoke(elevator);
        }

        public void ResetEmergencyStop(string id)
        {
            ACBAElevator elevator = FindElevator(id);

            if (elevator == null || !elevator.operational)
                return;

            elevator.status = ACBAElevatorStatus.Idle;
            elevator.targetFloor = elevator.currentFloor;

            OnElevatorChanged?.Invoke(elevator);
        }

        private void UpdateElevator(ACBAElevator elevator)
        {
            if (elevator.status != ACBAElevatorStatus.Moving ||
                elevator.elevatorCabin == null)
                return;

            float targetY =
                elevator.targetFloor * elevator.floorHeight;

            Vector3 targetPosition =
                new Vector3(
                    elevator.elevatorCabin.position.x,
                    targetY,
                    elevator.elevatorCabin.position.z);

            elevator.elevatorCabin.position =
                Vector3.MoveTowards(
                    elevator.elevatorCabin.position,
                    targetPosition,
                    elevator.movementSpeed * Time.deltaTime);

            if (Mathf.Abs(
                elevator.elevatorCabin.position.y - targetY)
                < 0.01f)
            {
                elevator.currentFloor = elevator.targetFloor;
                elevator.status = ACBAElevatorStatus.Idle;
                OnElevatorChanged?.Invoke(elevator);
            }
        }

        private void SetOperational(string id, bool state)
        {
            ACBAElevator elevator = FindElevator(id);

            if (elevator == null)
                return;

            elevator.operational = state;

            elevator.status = state
                ? ACBAElevatorStatus.Idle
                : ACBAElevatorStatus.Disabled;

            OnElevatorChanged?.Invoke(elevator);
        }

        private ACBAElevator FindElevator(string id)
        {
            return elevators.Find(e => e.elevatorId == id);
        }
    }
}
