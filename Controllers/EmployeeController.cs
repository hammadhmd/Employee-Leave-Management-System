using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Web.Mvc;
using LeaveManagementMVC.Models;

namespace LeaveManagementMVC.Controllers
{
    public class EmployeeController : Controller
    {
        // check if employee is logged in
        private bool IsEmployeeLoggedIn()
        {
            return Session["UserId"] != null &&
                   Session["Role"] != null &&
                   Session["Role"].ToString() == "Employee";
        }

        // employee dashboard
        public ActionResult Dashboard()
        {
            // if not logged in go to login page
            if (!IsEmployeeLoggedIn())
                return RedirectToAction("Login", "Account");

            // create user model from session
            UserModel user = new UserModel()
            {
                UserId = Convert.ToInt32(Session["UserId"]),
                FullName = Session["FullName"].ToString(),
                UserRole = Session["Role"].ToString()
            };

            DBLayer db = new DBLayer();

            // parameter for stored procedure
            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@UserId", Session["UserId"])
            };

            // get leave balance
            DataTable dtBalance = db.ExecuteSelect("sp_GetLeaveBalance", param);

            if (dtBalance.Rows.Count > 0)
            {
                ViewBag.VacationDays = dtBalance.Rows[0]["VacationDays"];
                ViewBag.SickDays = dtBalance.Rows[0]["SickDays"];
            }
            else
            {
                ViewBag.VacationDays = 0;
                ViewBag.SickDays = 0;
            }

            return View(user);
        }

        // open apply leave page
        public ActionResult ApplyLeave()
        {
            if (!IsEmployeeLoggedIn())
                return RedirectToAction("Login", "Account");

            return View();
        }

        // submit leave request
        [HttpPost]
        public JsonResult ApplyLeave(LeaveRequestModel model)
        {
            if (!IsEmployeeLoggedIn())
                return Json(new { success = false });

            DBLayer db = new DBLayer();

            // parameters for leave request
            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@UserId", Session["UserId"]),
                new SqlParameter("@LeaveType", model.LeaveType),
                new SqlParameter("@StartDate", model.StartDate),
                new SqlParameter("@EndDate", model.EndDate),
                new SqlParameter("@Reason", model.Reason)
            };

            // insert leave request
            db.ExecuteDML("sp_ApplyLeave", param);

            return Json(new { success = true });
        }

        // show employee leave history
        public ActionResult MyLeaves()
        {
            if (!IsEmployeeLoggedIn())
                return RedirectToAction("Login", "Account");

            DBLayer db = new DBLayer();

            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@UserId", Session["UserId"])
            };

            DataTable dt = db.ExecuteSelect("sp_GetLeavesByUser", param);

            List<LeaveRequestModel> leaveList = new List<LeaveRequestModel>();

            // convert datatable rows to model list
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

            return View(leaveList);
        }
    }
}