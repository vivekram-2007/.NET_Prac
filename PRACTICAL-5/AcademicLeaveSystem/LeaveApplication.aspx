<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LeaveApplication.aspx.cs" Inherits="AcademicLeaveSystem.LeaveApplication" %>
<!DOCTYPE html>
<html>
<head runat="server"><title>Apply Leave</title></head>
<body>
    <form id="form1" runat="server">
        <a href="AcademicCalendar.aspx">Calendar</a> | <a href="Login.aspx">Logout</a>
        <h2>Apply for Leave</h2>

        Leave Type:
        <asp:RadioButtonList ID="rblLeaveType" runat="server">
            <asp:ListItem Text="Sick Leave" Value="Sick" Selected="True"></asp:ListItem>
            <asp:ListItem Text="Casual Leave" Value="Casual"></asp:ListItem>
            <asp:ListItem Text="Academic Leave" Value="Academic"></asp:ListItem>
        </asp:RadioButtonList>
        <br />

        From Date:
        <asp:Calendar ID="calFrom" runat="server"></asp:Calendar><br />

        To Date:
        <asp:Calendar ID="calTo" runat="server"></asp:Calendar><br />

        Reason:<br />
        <asp:TextBox ID="txtReason" runat="server" TextMode="MultiLine" Rows="4" Columns="40"></asp:TextBox>
        <asp:RequiredFieldValidator ID="rfvReason" runat="server" ControlToValidate="txtReason" ErrorMessage="Reason required" ForeColor="Red"></asp:RequiredFieldValidator>
        <br /><br />

        <asp:Button ID="btnSubmit" runat="server" Text="Submit Leave Request" OnClick="btnSubmit_Click" />
        <br /><br />
        <asp:Label ID="lblMsg" runat="server" ForeColor="Green"></asp:Label>

        <h3>My Leave Requests</h3>
        <asp:GridView ID="gvMyLeaves" runat="server" AutoGenerateColumns="true"></asp:GridView>
    </form>
</body>
</html>