
<%@ Page Title="Online Event Registration" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="prac4._Default" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Online Event Registration</h2>

    <asp:Label ID="lblName" runat="server" Text="Name:"></asp:Label>
    <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
    <asp:RequiredFieldValidator ID="rfvName" runat="server"
        ControlToValidate="txtName"
        ErrorMessage="Name is required"
        ForeColor="Red">*</asp:RequiredFieldValidator>

    <br /><br />

    <asp:Label ID="lblEmail" runat="server" Text="Email:"></asp:Label>
    <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
    <asp:RequiredFieldValidator ID="rfvEmail" runat="server"
        ControlToValidate="txtEmail"
        ErrorMessage="Email is required"
        ForeColor="Red">*</asp:RequiredFieldValidator>

    <asp:RegularExpressionValidator ID="revEmail" runat="server"
        ControlToValidate="txtEmail"
        ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
        ErrorMessage="Enter a valid email"
        ForeColor="Red">*</asp:RegularExpressionValidator>

    <br /><br />

    <asp:Label ID="lblPhone" runat="server" Text="Phone:"></asp:Label>
    <asp:TextBox ID="txtPhone" runat="server"></asp:TextBox>
    <asp:RequiredFieldValidator ID="rfvPhone" runat="server"
        ControlToValidate="txtPhone"
        ErrorMessage="Phone is required"
        ForeColor="Red">*</asp:RequiredFieldValidator>

    <asp:RegularExpressionValidator ID="revPhone" runat="server"
        ControlToValidate="txtPhone"
        ValidationExpression="^[0-9]{10}$"
        ErrorMessage="Enter a valid 10-digit phone number"
        ForeColor="Red">*</asp:RegularExpressionValidator>

    <br /><br />

    <asp:Label ID="lblGender" runat="server" Text="Gender:"></asp:Label>
    <asp:RadioButton ID="rbMale" runat="server" Text="Male" GroupName="Gender" />
    <asp:RadioButton ID="rbFemale" runat="server" Text="Female" GroupName="Gender" />

    <br /><br />

    <asp:Label ID="lblEvent" runat="server" Text="Select Event:"></asp:Label>
    <asp:DropDownList ID="ddlEvent" runat="server">
        <asp:ListItem Text="-- Select Event --" Value=""></asp:ListItem>
        <asp:ListItem Text="Tech Fest" Value="Tech Fest"></asp:ListItem>
        <asp:ListItem Text="Coding Competition" Value="Coding Competition"></asp:ListItem>
        <asp:ListItem Text="Robotics Workshop" Value="Robotics Workshop"></asp:ListItem>
        <asp:ListItem Text="AI Seminar" Value="AI Seminar"></asp:ListItem>
    </asp:DropDownList>

    <asp:RequiredFieldValidator ID="rfvEvent" runat="server"
        ControlToValidate="ddlEvent"
        InitialValue=""
        ErrorMessage="Please select an event"
        ForeColor="Red">*</asp:RequiredFieldValidator>

    <br /><br />

    <asp:CheckBox ID="chkTerms" runat="server"
        Text="I agree to the Terms and Conditions" />

    <br /><br />

    <asp:Button ID="btnRegister" runat="server"
        Text="Register"
        OnClick="btnRegister_Click" />

    <br /><br />

    <asp:ValidationSummary ID="ValidationSummary1" runat="server"
        ForeColor="Red"
        HeaderText="Please correct the following errors:" />

    <asp:Label ID="lblMessage" runat="server"
        ForeColor="Green"></asp:Label>

</asp:Content>