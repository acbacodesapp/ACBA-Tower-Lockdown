
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ACBA
{
    [Serializable]
    public class ACBAEmployeeBelonging
    {
        public string itemId;
        public string itemName;
        public int quantity = 1;
        public bool collected;
    }

    public class ACBAEmployeeBody : MonoBehaviour
    {
        [Header("Employee Information")]
        public string employeeName;
        public string department;
        public string employeeId;
        public string clearanceLevel;

        [Header("Search Settings")]
        public List<ACBAEmployeeBelonging> belongings =
            new List<ACBAEmployeeBelonging>();

        public float searchDuration = 4f;
        public bool alreadySearched;
        public bool isBeingSearched;

        public event Action<ACBAEmployeeBody> OnSearchStarted;
        public event Action<ACBAEmployeeBody> OnSearchCompleted;
        public event Action<ACBAEmployeeBelonging> OnBelongingFound;

        public bool BeginSearch()
        {
            if (alreadySearched || isBeingSearched)
                return false;

            isBeingSearched = true;
            OnSearchStarted?.Invoke(this);
            return true;
        }

        public void CompleteSearch()
        {
            if (!isBeingSearched)
                return;

            isBeingSearched = false;
            alreadySearched = true;

            OnSearchCompleted?.Invoke(this);
        }

        public void CancelSearch()
        {
            isBeingSearched = false;
        }

        public bool CollectBelonging(int index)
        {
            if (index < 0 || index >= belongings.Count)
                return false;

            ACBAEmployeeBelonging item = belongings[index];

            if (item.collected)
                return false;

            item.collected = true;
            OnBelongingFound?.Invoke(item);
            return true;
        }
    }
}
