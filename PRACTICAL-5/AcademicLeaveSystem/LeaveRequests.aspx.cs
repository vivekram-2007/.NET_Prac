using System;
using System.Collections.Generic;
using System.Linq;

namespace AcademicLeaveSystem
{
    public partial class LeaveRequests : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"]?.ToString() != "Admin")
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
                BindGrid();
        }

        private void BindGrid()
        {
            var list = (List<LeaveRequest>)Application["LeaveRequests"];
            gvLeaves.DataSource = list;
            gvLeaves.DataBind();
        }

        protected void gvLeaves_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            var list = (List<LeaveRequest>)Application["LeaveRequests"];
            var req = list.FirstOrDefault(l => l.Id == id);

            if (req != null)
            {
                Application.Lock();
                if (e.CommandName == "Approve") req.Status = "Approved";
                else if (e.CommandName == "Reject") req.Status = "Rejected";
                Application.UnLock();
            }

            BindGrid();
        }
    }
}