using System;
using System.Collections.Generic;

namespace AcademicLeaveSystem
{
    public class Global : System.Web.HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            Application["LeaveRequests"] = new List<LeaveRequest>();
        }
    }
}