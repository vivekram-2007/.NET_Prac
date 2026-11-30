<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Inventory.aspx.cs" Inherits="InventoryWeb.Inventory" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Inventory Management</title>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Inventory Management</h2>
        <table>
            <tr>
                <td>Product ID</td>
                <td><asp:TextBox ID="txtId" runat="server" ReadOnly="true"></asp:TextBox></td>
            </tr>
            <tr>
                <td>Product Name</td>
                <td><asp:TextBox ID="txtName" runat="server"></asp:TextBox></td>
            </tr>
            <tr>
                <td>Category</td>
                <td><asp:TextBox ID="txtCategory" runat="server"></asp:TextBox></td>
            </tr>
            <tr>
                <td>Quantity</td>
                <td><asp:TextBox ID="txtQty" runat="server"></asp:TextBox></td>
            </tr>
            <tr>
                <td>Price</td>
                <td><asp:TextBox ID="txtPrice" runat="server"></asp:TextBox></td>
            </tr>
        </table>
        <br />
        <asp:Button ID="btnAdd" runat="server" Text="Add" OnClick="btnAdd_Click" />
        <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" />
        <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" />
        <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click" />
        <br /><br />
        <asp:Label ID="lblMsg" runat="server" ForeColor="Green"></asp:Label>
        <br /><br />
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="true"
            AutoGenerateSelectButton="true" DataKeyNames="ProductId"
            OnSelectedIndexChanged="GridView1_SelectedIndexChanged" CellPadding="5">
        </asp:GridView>
    </form>
</body>
</html>
