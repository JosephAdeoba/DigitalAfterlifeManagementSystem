<%@ Page Title="Access Request" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ContactAccessRequest.aspx.cs" Inherits="DigitalAfterlifeManagementSystem.ContactAccessRequest" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Trusted Contact Access Request</h2>
    <p>If you have been nominated as a trusted contact, you can request access to assigned legacy information.</p>

    <div class="form-group">
        <label>Your Email Address</label>
        <asp:TextBox ID="txtContactEmail" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
    </div>

    <br />

    <asp:Button ID="btnFind" runat="server" Text="Find My Assigned Records" CssClass="btn btn-primary" OnClick="btnFind_Click" />

    <br /><br />

    <asp:Label ID="lblFindMessage" runat="server"></asp:Label>

    <asp:Panel ID="pnlRequest" runat="server" Visible="false">

        <hr />

        <div class="form-group">
            <label>Select Linked User</label>
            <asp:DropDownList ID="ddlLinkedUsers" runat="server" CssClass="form-control"></asp:DropDownList>
        </div>

        <div class="form-group">
            <label>Reason for Request</label>
            <asp:TextBox ID="txtRequestReason" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5"
                placeholder="Explain why you are requesting access to the assigned legacy information."></asp:TextBox>
        </div>

        <br />

        <asp:Button ID="btnSubmitRequest" runat="server" Text="Submit Access Request" CssClass="btn btn-success" OnClick="btnSubmitRequest_Click" />

    </asp:Panel>

    <br /><br />

    <asp:Label ID="lblMessage" runat="server"></asp:Label>

</asp:Content>