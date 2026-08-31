using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;

namespace AcademicLeaveSystem
{
    public partial class AcademicCalendar : System.Web.UI.Page
    {
        Dictionary<DateTime, string> events = new Dictionary<DateTime, string>
        {
            { new DateTime(DateTime.Now.Year, 8, 15), "Independence Day" },
            { new DateTime(DateTime.Now.Year, 10, 2), "Gandhi Jayanti" },
            { new DateTime(DateTime.Now.Year, 9, 5), "Teachers' Day" }
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null)
                Response.Redirect("~/Login.aspx");
        }

        protected void Calendar1_DayRender(object sender, DayRenderEventArgs e)
        {
            if (events.ContainsKey(e.Day.Date))
            {
                e.Cell.BackColor = System.Drawing.Color.LightGreen;
                e.Cell.ToolTip = events[e.Day.Date];
            }
        }

        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {
            DateTime selected = Calendar1.SelectedDate;
            lblEvent.Text = events.ContainsKey(selected)
                ? "Event: " + events[selected]
                : "No event on " + selected.ToShortDateString();
        }
    }
}