using System;
using System.Web;
using System.Web.UI;

namespace AcademicLeaveSystem
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                HttpCookie cookie = Request.Cookies["LastUser"];
                if (cookie != null)
                    txtUsername.Text = cookie.Value;
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string uname = txtUsername.Text.Trim();
            string pwd = txtPassword.Text.Trim();

            string role = null;
            if (uname == "student" && pwd == "student123") role = "Student";
            else if (uname == "admin" && pwd == "admin123") role = "Admin";

            if (role != null)
            {
                Session["Username"] = uname;
                Session["Role"] = role;

                HttpCookie cookie = new HttpCookie("LastUser", uname);
                cookie.Expires = DateTime.Now.AddDays(7);
                Response.Cookies.Add(cookie);

                if (role == "Admin")
                    Response.Redirect("~/LeaveRequests.aspx");
                else
                    Response.Redirect("~/AcademicCalendar.aspx");
            }
            else
            {
                lblMessage.Text = "Invalid username or password.";
            }
        }
    }
}