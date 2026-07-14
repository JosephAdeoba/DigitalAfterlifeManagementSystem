<%@ Page Title="Approved Legacy Information" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ApprovedLegacyInfo.aspx.cs" Inherits="DigitalAfterlifeManagementSystem.ApprovedLegacyInfo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Approved Legacy Information</h2>
    <p>Trusted contacts can view legacy information after an access request has been approved.</p>

    <div class="form-group">
        <label>Your Email Address</label>
        <asp:TextBox ID="txtContactEmail" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
    </div>

    <br />

    <asp:Button ID="btnFindApproved" runat="server" Text="Find Approved Information" CssClass="btn btn-primary" OnClick="btnFindApproved_Click" />

    <br /><br />

    <asp:Label ID="lblMessage" runat="server"></asp:Label>

    <asp:Panel ID="pnlApprovedInfo" runat="server" Visible="false">

        <hr />

        <h3>Approved Digital Assets</h3>

        <asp:GridView ID="gvApprovedAssets" runat="server" CssClass="table table-bordered table-striped"
            AutoGenerateColumns="False">
            <Columns>
                <asp:BoundField DataField="OwnerName" HeaderText="Original User" />
                <asp:BoundField DataField="AssetName" HeaderText="Asset Name" />
                <asp:BoundField DataField="PlatformName" HeaderText="Platform" />
                <asp:BoundField DataField="AccountIdentifier" HeaderText="Account Identifier" />
                <asp:BoundField DataField="WebsiteURL" HeaderText="Website URL" />
                <asp:BoundField DataField="LegacyAction" HeaderText="Legacy Action" />
                <asp:BoundField DataField="InstructionText" HeaderText="Legacy Instruction" />
            </Columns>
        </asp:GridView>

        <hr />

        <h3>Approved Legacy Messages</h3>

        <asp:GridView ID="gvApprovedMessages" runat="server" CssClass="table table-bordered table-striped"
            AutoGenerateColumns="False">
            <Columns>
                <asp:BoundField DataField="OwnerName" HeaderText="Original User" />
                <asp:BoundField DataField="Subject" HeaderText="Subject" />
                <asp:BoundField DataField="MessageBody" HeaderText="Message" />
                <asp:BoundField DataField="DateCreated" HeaderText="Date Created" DataFormatString="{0:dd/MM/yyyy}" />
            </Columns>
        </asp:GridView>

    </asp:Panel>

    <br />

    <a href="Login.aspx" class="btn btn-default">Back to Login</a>

</asp:Content>