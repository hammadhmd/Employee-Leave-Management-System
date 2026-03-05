using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;
using LeaveManagementMVC.Models;

namespace LeaveManagementMVC.Controllers
{
    public class AccountController : Controller
    {
        // open login page
        public ActionResult Login()
        {
            // if user already logged in redirect to dashboard
            if (Session["UserId"] != null)
            {
                if (Session["Role"].ToString() == "Manager")
                    return RedirectToAction("Dashboard", "Manager");
                else
                    return RedirectToAction("Dashboard", "Employee");
            }

            return View();
        }

        [HttpPost]
        public JsonResult Login(string email, string password, bool rememberMe = false)
        {
            DBLayer db = new DBLayer();

            // parameters for stored procedure
            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@Email", email),
                new SqlParameter("@Password", password)
            };

            // check user from database
            DataTable dt = db.ExecuteSelect("sp_LoginUser", param);

            if (dt.Rows.Count > 0)
            {
                // store user data in session
                Session["UserId"] = dt.Rows[0]["UserId"].ToString();
                Session["FullName"] = dt.Rows[0]["FullName"].ToString();
                Session["Role"] = dt.Rows[0]["UserRole"].ToString();

                // remember email if checkbox selected
                if (rememberMe)
                {
                    Response.Cookies["UserEmail"].Value = email;
                    Response.Cookies["UserEmail"].Expires = DateTime.Now.AddDays(7);
                }
                else
                {
                    Response.Cookies["UserEmail"].Expires = DateTime.Now.AddDays(-1);
                }

                string redirectUrl = "";

                // redirect based on role
                if (Session["Role"].ToString() == "Manager")
                    redirectUrl = Url.Action("Dashboard", "Manager");
                else
                    redirectUrl = Url.Action("Dashboard", "Employee");

                return Json(new { success = true, redirectUrl = redirectUrl });
            }

            // invalid login
            return Json(new { success = false });
        }

        // logout user
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            return RedirectToAction("Login");
        }

        // session timeout page
        public ActionResult SessionExpired()
        {
            return View();
        }
    }
}