<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AcademicCalendar.aspx.cs" Inherits="AcademicLeaveSystem.AcademicCalendar" %>
<!DOCTYPE html>
<html>
<head runat="server"><title>Academic Calendar</title></head>
<body>
    <form id="form1" runat="server">
        <a href="LeaveApplication.aspx">Apply Leave</a> |
        <a href="LeaveRequests.aspx">Admin: Leave Requests</a> |
        <a href="Login.aspx">Logout</a>
        <h2>Academic Calendar</h2>
        <asp:Calendar ID="Calendar1" runat="server" OnDayRender="Calendar1_DayRender" OnSelectionChanged="Calendar1_SelectionChanged"></asp:Calendar>
        <br />
        <asp:Label ID="lblEvent" runat="server" Font-Bold="true"></asp:Label>
    </form>
</body>
</html>