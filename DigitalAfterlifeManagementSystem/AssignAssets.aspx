<%@ Page Title="Assign Assets" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AssignAssets.aspx.cs" Inherits="DigitalAfterlifeManagementSystem.AssignAssets" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Assign Digital Assets</h2>
    <p>Assign selected digital assets to trusted contacts.</p>

    <div class="form-group">
        <label>Select Digital Asset</label>
        <asp:DropDownList ID="ddlAssets" runat="server" CssClass="form-control"></asp:DropDownList>
    </div>

    <div class="form-group">
        <label>Select Trusted Contact</label>
        <asp:DropDownList ID="ddlContacts" runat="server" CssClass="form-control"></asp:DropDownList>
    </div>

    <br />

    <asp:Button ID="btnAssign" runat="server" Text="Assign Asset" CssClass="btn btn-primary" OnClick="btnAssign_Click" />

    <br /><br />

    <asp:Label ID="lblMessage" runat="server"></asp:Label>

    <hr />

    <h3>Current Asset Assignments</h3>

    <asp:GridView ID="gvAssignments" runat="server" CssClass="table table-bordered table-striped"
        AutoGenerateColumns="False" OnRowCommand="gvAssignments_RowCommand">
        <Columns>
            <asp:BoundField DataField="AssetName" HeaderText="Asset Name" />
            <asp:BoundField DataField="PlatformName" HeaderText="Platform" />
            <asp:BoundField DataField="ContactName" HeaderText="Trusted Contact" />
            <asp:BoundField DataField="ContactEmail" HeaderText="Contact Email" />
            <asp:BoundField DataField="DateAssigned" HeaderText="Date Assigned" DataFormatString="{0:dd/MM/yyyy}" />

            <asp:TemplateField HeaderText="Actions">
                <ItemTemplate>
                    <asp:Button ID="btnRemove" runat="server" Text="Remove" CssClass="btn btn-sm btn-danger"
                        CommandName="RemoveAssignment" CommandArgument='<%# Eval("AssignmentID") %>'
                        OnClientClick="return confirm('Are you sure you want to remove this assignment?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <br />

    <a href="UserDashboard.aspx" class="btn btn-default">Back to Dashboard</a>

</asp:Content>