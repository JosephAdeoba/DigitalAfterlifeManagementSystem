<%@ Page Title="Digital Assets" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DigitalAssets.aspx.cs" Inherits="DigitalAfterlifeManagementSystem.DigitalAssets" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Digital Assets</h2>
    <p>Add and manage your online accounts and digital legacy information.</p>

    <asp:HiddenField ID="hfAssetID" runat="server" />

    <div class="form-group">
        <label>Asset Name</label>
        <asp:TextBox ID="txtAssetName" runat="server" CssClass="form-control"></asp:TextBox>
    </div>

    <div class="form-group">
        <label>Category</label>
        <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control"></asp:DropDownList>
    </div>

    <div class="form-group">
        <label>Platform Name</label>
        <asp:TextBox ID="txtPlatformName" runat="server" CssClass="form-control" placeholder="Example: Facebook, Gmail, OneDrive"></asp:TextBox>
    </div>

    <div class="form-group">
        <label>Account Identifier</label>
        <asp:TextBox ID="txtAccountIdentifier" runat="server" CssClass="form-control" placeholder="Username or email address"></asp:TextBox>
    </div>

    <div class="form-group">
        <label>Website URL</label>
        <asp:TextBox ID="txtWebsiteURL" runat="server" CssClass="form-control" placeholder="https://example.com"></asp:TextBox>
    </div>

    <div class="form-group">
        <label>Description</label>
        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3"></asp:TextBox>
    </div>

    <div class="form-group">
        <label>Preferred Legacy Action</label>
        <asp:DropDownList ID="ddlLegacyAction" runat="server" CssClass="form-control">
            <asp:ListItem Text="Select action" Value=""></asp:ListItem>
            <asp:ListItem Text="Delete account" Value="Delete account"></asp:ListItem>
            <asp:ListItem Text="Memorialise account" Value="Memorialise account"></asp:ListItem>
            <asp:ListItem Text="Preserve account" Value="Preserve account"></asp:ListItem>
            <asp:ListItem Text="Cancel subscription" Value="Cancel subscription"></asp:ListItem>
            <asp:ListItem Text="Transfer selected files" Value="Transfer selected files"></asp:ListItem>
            <asp:ListItem Text="Contact service provider" Value="Contact service provider"></asp:ListItem>
            <asp:ListItem Text="Other" Value="Other"></asp:ListItem>
        </asp:DropDownList>
    </div>

    <br />

    <asp:Button ID="btnSave" runat="server" Text="Save Asset" CssClass="btn btn-primary" OnClick="btnSave_Click" />
    <asp:Button ID="btnClear" runat="server" Text="Clear Form" CssClass="btn btn-secondary" OnClick="btnClear_Click" />

    <br /><br />

    <asp:Label ID="lblMessage" runat="server"></asp:Label>

    <hr />

    <h3>Your Digital Assets</h3>

    <asp:GridView ID="gvAssets" runat="server" CssClass="table table-bordered table-striped"
        AutoGenerateColumns="False" OnRowCommand="gvAssets_RowCommand">
        <Columns>
            <asp:BoundField DataField="AssetName" HeaderText="Asset Name" />
            <asp:BoundField DataField="CategoryName" HeaderText="Category" />
            <asp:BoundField DataField="PlatformName" HeaderText="Platform" />
            <asp:BoundField DataField="AccountIdentifier" HeaderText="Identifier" />
            <asp:BoundField DataField="LegacyAction" HeaderText="Legacy Action" />

            <asp:TemplateField HeaderText="Actions">
                <ItemTemplate>
                    <asp:Button ID="btnEdit" runat="server" Text="Edit" CssClass="btn btn-sm btn-warning"
                        CommandName="EditAsset" CommandArgument='<%# Eval("AssetID") %>' />

                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-sm btn-danger"
                        CommandName="DeleteAsset" CommandArgument='<%# Eval("AssetID") %>'
                        OnClientClick="return confirm('Are you sure you want to delete this asset?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <br />

    <a href="UserDashboard.aspx" class="btn btn-default">Back to Dashboard</a>

</asp:Content>