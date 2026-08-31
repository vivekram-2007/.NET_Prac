<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LeaveRequests.aspx.cs" Inherits="AcademicLeaveSystem.LeaveRequests" %>
<!DOCTYPE html>
<html>
<head runat="server"><title>Leave Requests</title></head>
<body>
    <form id="form1" runat="server">
        <a href="Login.aspx">Logout</a>
        <h2>All Leave Requests</h2>
        <asp:GridView ID="gvLeaves" runat="server" AutoGenerateColumns="false" DataKeyNames="Id" OnRowCommand="gvLeaves_RowCommand">
            <Columns>
                <asp:BoundField DataField="Id" HeaderText="ID" />
                <asp:BoundField DataField="Username" HeaderText="Username" />
                <asp:BoundField DataField="LeaveType" HeaderText="Type" />
                <asp:BoundField DataField="FromDate" HeaderText="From" DataFormatString="{0:d}" />
                <asp:BoundField DataField="ToDate" HeaderText="To" DataFormatString="{0:d}" />
                <asp:BoundField DataField="Reason" HeaderText="Reason" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
                <asp:TemplateField HeaderText="Action">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkApprove" runat="server" CommandName="Approve" CommandArgument='<%# Eval("Id") %>'>Approve</asp:LinkButton>
                        &nbsp;
                        <asp:LinkButton ID="lnkReject" runat="server" CommandName="Reject" CommandArgument='<%# Eval("Id") %>'>Reject</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>