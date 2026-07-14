<%@ Page Title="Login" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="DigitalAfterlifeManagementSystem.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Login</h2>
    <p>Log in to access your digital legacy account.</p>

    <div class="form-group">
        <label>Email Address</label>
        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
    </div>

    <div class="form-group">
        <label>Password</label>
        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
    </div>

    <br />

    <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn btn-primary" OnClick="btnLogin_Click" />

    <br /><br />

    <asp:Label ID="lblMessage" runat="server"></asp:Label>

    <p>
        Do not have an account?
        <a href="Register.aspx">Register here</a>
    </p>
    <p>
        Are you a trusted contact?
        <a href="ContactAccessRequest.aspx">Request access here</a>
    </p>
    <p>
        Already approved?
        <a href="ApprovedLegacyInfo.aspx">View approved legacy information here</a>
    </p>

</asp:Content>