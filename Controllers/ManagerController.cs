using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Web.Mvc;
using LeaveManagementMVC.Models;

namespace LeaveManagementMVC.Controllers
{
    public class ManagerController : Controller
    {
        // check if manager is logged in
        private bool IsManagerLoggedIn()
        {
            return Session["UserId"] != null &&
                   Session["Role"] != null &&
                   Session["Role"].ToString() == "Manager";
        }

        // manager dashboard - show pending leave requests
        public ActionResult Dashboard()
        {
            if (!IsManagerLoggedIn())
                return RedirectToAction("Login", "Account");

            DBLayer db = new DBLayer();

            // get pending leaves from database
            DataTable dt = db.ExecuteSelect("sp_GetPendingLeaves");

            List<LeaveRequestModel> leaveList = new List<LeaveRequestModel>();

            // convert datatable rows into model list
            foreach (DataRow row in dt.Rows)
            {
                leaveList.Add(new LeaveRequestModel()
                {
                    LeaveId = Convert.ToInt32(row["LeaveId"]),
                    LeaveType = row["LeaveType"].ToString(),
                    StartDate = Convert.ToDateTime(row["StartDate"]),
                    EndDate = Convert.ToDateTime(row["EndDate"]),
                    Reason = row["Reason"].ToString(),
                    LeaveStatus = row["LeaveStatus"].ToString()
                });
            }

            // used in view to display employee names
            ViewBag.EmployeeNames = dt;

            return View(leaveList);
        }

        // approve or reject leave request
        [HttpPost]
        public JsonResult UpdateStatus(int leaveId, string status)
        {
            if (!IsManagerLoggedIn())
                return Json(new { success = false });

            DBLayer db = new DBLayer();

            // if leave is approved then deduct balance
            if (status == "Approved")
            {
                SqlParameter[] param2 = new SqlParameter[]
                {
                    new SqlParameter("@LeaveId", leaveId)
                };

                int result = db.ExecuteDML("sp_DeductLeaveBalance", param2);

                // return error if leave balance is not enough
                if (result == -1)
                {
                    return Json(new { success = false, message = "Insufficient Leave Balance" });
                }
            }

            // update leave status
            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@LeaveId", leaveId),
                new SqlParameter("@Status", status)
            };

            db.ExecuteDML("sp_UpdateLeaveStatus", param);

            return Json(new { success = true });
        }

        // get approved leave data for calendar
        public JsonResult GetLeaveEvents()
        {
            DBLayer db = new DBLayer();

            DataTable dt = db.ExecuteSelect("sp_GetApprovedLeaves");

            var events = new List<object>();

            // convert records to calendar events
            foreach (DataRow row in dt.Rows)
            {
                events.Add(new
                {
                    title = row["FullName"].ToString() + " - Leave",
                    start = Convert.ToDateTime(row["StartDate"]).ToString("yyyy-MM-dd"),
                    end = Convert.ToDateTime(row["EndDate"]).AddDays(1).ToString("yyyy-MM-dd"),
                    color = "#e74c3c"
                });
            }

            return Json(events, JsonRequestBehavior.AllowGet);
        }
    }
}