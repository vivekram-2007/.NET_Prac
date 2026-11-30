<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="PlacementWeb.Dashboard" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Placement Dashboard</title>
    <style>
        body { font-family: Arial; margin: 20px; }
        .card { display: inline-block; border: 1px solid #888; padding: 10px 20px; margin-right: 10px; text-align: center; }
        .card span { font-size: 24px; font-weight: bold; display: block; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Placement Dashboard</h2>

        <!-- Summary cards (filled from code-behind using ADO.NET) -->
        <div class="card">Total Students<span><asp:Label ID="lblTotal" runat="server"></asp:Label></span></div>
        <div class="card">Placed<span><asp:Label ID="lblPlaced" runat="server"></asp:Label></span></div>
        <div class="card">Highest Package (LPA)<span><asp:Label ID="lblMax" runat="server"></asp:Label></span></div>
        <div class="card">Average Package (LPA)<span><asp:Label ID="lblAvg" runat="server"></asp:Label></span></div>

        <br /><br />

        <!-- DropDownList data control -->
        Filter by Branch:
        <asp:DropDownList ID="ddlBranch" runat="server" AutoPostBack="true">
            <asp:ListItem>All</asp:ListItem>
            <asp:ListItem>CSE</asp:ListItem>
            <asp:ListItem>IT</asp:ListItem>
            <asp:ListItem>ECE</asp:ListItem>
            <asp:ListItem>MECH</asp:ListItem>
        </asp:DropDownList>

        &nbsp;&nbsp;
        <asp:HyperLink ID="lnkReport" runat="server" NavigateUrl="~/Report.aspx">View Crystal Report</asp:HyperLink>

        <br /><br />

        <!-- GridView + SqlDataSource data controls -->
        <asp:GridView ID="GridView1" runat="server" DataSourceID="SqlDataSource1"
            AutoGenerateColumns="False" DataKeyNames="PlacementId"
            AllowPaging="true" PageSize="5" AllowSorting="true" CellPadding="6">
            <Columns>
                <asp:BoundField DataField="PlacementId" HeaderText="ID" ReadOnly="true" SortExpression="PlacementId" />
                <asp:BoundField DataField="StudentName" HeaderText="Student" SortExpression="StudentName" />
                <asp:BoundField DataField="Branch" HeaderText="Branch" SortExpression="Branch" />
                <asp:BoundField DataField="Company" HeaderText="Company" SortExpression="Company" />
                <asp:BoundField DataField="Package" HeaderText="Package (LPA)" SortExpression="Package" />
                <asp:BoundField DataField="Status" HeaderText="Status" SortExpression="Status" />
            </Columns>
        </asp:GridView>

        <asp:SqlDataSource ID="SqlDataSource1" runat="server"
            ConnectionString="<%$ ConnectionStrings:PlacementDB %>"
            SelectCommand="SELECT * FROM Placements WHERE (@branch = 'All' OR Branch = @branch)">
            <SelectParameters>
                <asp:ControlParameter ControlID="ddlBranch" Name="branch"
                    PropertyName="SelectedValue" Type="String" />
            </SelectParameters>
        </asp:SqlDataSource>
    </form>
</body>
</html>
