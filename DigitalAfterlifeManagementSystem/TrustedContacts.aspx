<%@ Page Title="Trusted Contacts" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TrustedContacts.aspx.cs" Inherits="DigitalAfterlifeManagementSystem.TrustedContacts" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Trusted Contacts</h2>
    <p>Add and manage people who may receive selected digital legacy information.</p>

    <asp:HiddenField ID="hfTrustedContactID" runat="server" />

    <div class="form-group">
        <label>Contact Name</label>
        <asp:TextBox ID="txtContactName" runat="server" CssClass="form-control"></asp:TextBox>
    </div>

    <div class="form-group">
        <label>Contact Email</label>
        <asp:TextBox ID="txtContactEmail" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
    </div>

    <div class="form-group">
        <label>Relationship</label>
        <asp:TextBox ID="txtRelationship" runat="server" CssClass="form-control" placeholder="Example: Brother, Friend, Parent"></asp:TextBox>
    </div>

    <div class="form-group">
        <label>Contact Number</label>
        <asp:TextBox ID="txtContactNumber" runat="server" CssClass="form-control"></asp:TextBox>
    </div>

    <br />

    <asp:Button ID="btnSave" runat="server" Text="Save Contact" CssClass="btn btn-primary" OnClick="btnSave_Click" />
    <asp:Button ID="btnClear" runat="server" Text="Clear Form" CssClass="btn btn-secondary" OnClick="btnClear_Click" />

    <br /><br />

    <asp:Label ID="lblMessage" runat="server"></asp:Label>

    <hr />

    <h3>Your Trusted Contacts</h3>

    <asp:GridView ID="gvContacts" runat="server" CssClass="table table-bordered table-striped"
        AutoGenerateColumns="False" OnRowCommand="gvContacts_RowCommand">
        <Columns>
            <asp:BoundField DataField="ContactName" HeaderText="Name" />
            <asp:BoundField DataField="ContactEmail" HeaderText="Email" />
            <asp:BoundField DataField="Relationship" HeaderText="Relationship" />
            <asp:BoundField DataField="ContactNumber" HeaderText="Contact Number" />
            <asp:BoundField DataField="Status" HeaderText="Status" />

            <asp:TemplateField HeaderText="Actions">
                <ItemTemplate>
                    <asp:Button ID="btnEdit" runat="server" Text="Edit" CssClass="btn btn-sm btn-warning"
                        CommandName="EditContact" CommandArgument='<%# Eval("TrustedContactID") %>' />

                    <asp:Button ID="btnRemove" runat="server" Text="Remove" CssClass="btn btn-sm btn-danger"
                        CommandName="RemoveContact" CommandArgument='<%# Eval("TrustedContactID") %>'
                        OnClientClick="return confirm('Are you sure you want to remove this trusted contact?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <br />

    <a href="UserDashboard.aspx" class="btn btn-default">Back to Dashboard</a>

</asp:Content>