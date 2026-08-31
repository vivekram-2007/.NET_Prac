using System;
using System.Collections.Generic;
using System.Linq;

namespace AcademicLeaveSystem
{
    public partial class LeaveApplication : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"]?.ToString() != "Student")
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
                BindMyLeaves();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            var list = (List<LeaveRequest>)Application["LeaveRequests"];

            LeaveRequest lr = new LeaveRequest
            {
                Id = list.Count + 1,
                Username = Session["Username"].ToString(),
                LeaveType = rblLeaveType.SelectedValue,
                FromDate = calFrom.SelectedDate == DateTime.MinValue ? DateTime.Now : calFrom.SelectedDate,
                ToDate = calTo.SelectedDate == DateTime.MinValue ? DateTime.Now : calTo.SelectedDate,
                Reason = txtReason.Text.Trim(),
                Status = "Pending"
            };

            Application.Lock();
            list.Add(lr);
            Application.UnLock();

            lblMsg.Text = "Leave request submitted successfully!";
            txtReason.Text = "";
            BindMyLeaves();
        }

        private void BindMyLeaves()
        {
            var list = (List<LeaveRequest>)Application["LeaveRequests"];
            string uname = Session["Username"].ToString();
            gvMyLeaves.DataSource = list.Where(l => l.Username == uname).ToList();
            gvMyLeaves.DataBind();
        }
    }
}