
using System;
using UnityEngine;

namespace ACBA
{
    public class ACBABarricade : MonoBehaviour
    {
        [Header("Barricade")]
        public string barricadeName = "Furniture";
        public float movementSpeed = 1.5f;
        public float resistance = 20f;
        public bool canBeMoved = true;
        public bool blocksEnemy = true;

        [Header("Movement")]
        public bool isBeingMoved;
        public Transform movementTarget;

        private Vector3 targetPosition;

        public event Action OnBarricadeMoved;
        public event Action OnBarricadeDestroyed;

        private void Start()
        {
            targetPosition = transform.position;
        }

        private void Update()
        {
            if (!isBeingMoved)
                return;

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                movementSpeed * Time.deltaTime);

            if (Vector3.Distance(
                transform.position, targetPosition) < 0.05f)
            {
                isBeingMoved = false;
                OnBarricadeMoved?.Invoke();
            }
        }

        public bool MoveTo(Vector3 destination)
        {
            if (!canBeMoved || isBeingMoved)
                return false;

            targetPosition = destination;
            isBeingMoved = true;
            return true;
        }

        public void StopMoving()
        {
            isBeingMoved = false;
            targetPosition = transform.position;
        }

        public void ApplyDamage(float damage)
        {
            if (damage <= 0f || resistance <= 0f)
                return;

            resistance -= damage;

            if (resistance <= 0f)
                DestroyBarricade();
        }

        private void DestroyBarricade()
        {
            OnBarricadeDestroyed?.Invoke();
            Destroy(gameObject);
        }
    }
}
