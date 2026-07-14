<%@ Page Title="User Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserDashboard.aspx.cs" Inherits="DigitalAfterlifeManagementSystem.UserDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>User Dashboard</h2>

    <asp:Label ID="lblWelcome" runat="server" CssClass="h4"></asp:Label>

    <hr />

    <p>This dashboard allows you to manage your digital legacy information.</p>

    <div class="row">
        <div class="col-md-4">
            <div class="card p-3">
                <h4>Digital Assets</h4>
                <p>Add and manage your online accounts and digital assets.</p>
                <a href="DigitalAssets.aspx" class="btn btn-primary">Manage Assets</a>
                <br /><br />
                 <a href="LegacyInstructions.aspx" class="btn btn-secondary">Legacy Instructions</a>
            </div>
        </div>

        <div class="col-md-4">
            <div class="card p-3">
                <h4>Trusted Contacts</h4>
                <p>Add people who may receive selected legacy information.</p>
                <a href="TrustedContacts.aspx" class="btn btn-primary">Manage Contacts</a>
                 <br /><br />
                 <a href="AssignAssets.aspx" class="btn btn-secondary">Assign Assets</a>
            </div>
        </div>

        <div class="col-md-4">
            <div class="card p-3">
                <h4>Legacy Messages</h4>
                <p>Create messages or instructions for trusted contacts.</p>
                <a href="LegacyMessages.aspx" class="btn btn-primary">Manage Messages</a>
            </div>
        </div>
    </div>

    <br />

    <a href="Logout.aspx" class="btn btn-danger">Logout</a>

</asp:Content>