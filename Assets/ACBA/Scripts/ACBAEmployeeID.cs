
using UnityEngine;

namespace ACBA
{
    public class ACBAEmployeeID : MonoBehaviour
    {
        [Header("Employee Details")]
        public string employeeName;
        public string department;
        public string employeeId;
        public string jobTitle;

        [Header("Access")]
        public int clearanceLevel;
        public bool securityAccess;
        public bool maintenanceAccess;
        public bool supervisorAccess;

        public bool HasAccess(int requiredLevel)
        {
            return clearanceLevel >= requiredLevel;
        }

        public bool IsValid()
        {
            return !string.IsNullOrEmpty(employeeName) &&
                   !string.IsNullOrEmpty(employeeId);
        }

        public string GetBadgeDescription()
        {
            return employeeName + "\n" +
                   jobTitle + "\n" +
                   department + "\n" +
                   "ID: " + employeeId + "\n" +
                   "Clearance: " + clearanceLevel;
        }
    }
}
