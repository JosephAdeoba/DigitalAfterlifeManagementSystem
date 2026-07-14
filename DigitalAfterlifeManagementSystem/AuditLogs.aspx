<%@ Page Title="Audit Logs" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AuditLogs.aspx.cs" Inherits="DigitalAfterlifeManagementSystem.AuditLogs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Audit Logs</h2>
    <p>This page shows important actions that have taken place within the system.</p>

    <asp:Label ID="lblMessage" runat="server"></asp:Label>

    <br /><br />

    <asp:GridView ID="gvAuditLogs" runat="server" CssClass="table table-bordered table-striped"
        AutoGenerateColumns="False">
        <Columns>
            <asp:BoundField DataField="LogID" HeaderText="Log ID" />
            <asp:BoundField DataField="FullName" HeaderText="User" />
            <asp:BoundField DataField="Email" HeaderText="Email" />
            <asp:BoundField DataField="ActionType" HeaderText="Action Type" />
            <asp:BoundField DataField="ActionDescription" HeaderText="Description" />
            <asp:BoundField DataField="DateTime" HeaderText="Date / Time" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
            <asp:BoundField DataField="IPAddress" HeaderText="IP Address" />
        </Columns>
    </asp:GridView>

    <br />

    <a href="AdminDashboard.aspx" class="btn btn-default">Back to Admin Dashboard</a>

</asp:Content>