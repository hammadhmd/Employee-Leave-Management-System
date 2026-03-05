using System;

namespace LeaveManagementMVC.Models
{
    public class LeaveRequestModel
    {
        public int LeaveId { get; set; }

        public int UserId { get; set; }

        public string LeaveType { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Reason { get; set; }

        public string LeaveStatus { get; set; }
    }
}