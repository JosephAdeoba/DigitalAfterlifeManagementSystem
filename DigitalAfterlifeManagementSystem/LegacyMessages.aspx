<%@ Page Title="Legacy Messages" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="LegacyMessages.aspx.cs" Inherits="DigitalAfterlifeManagementSystem.LegacyMessages" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Legacy Messages</h2>
    <p>Create personal messages for trusted contacts.</p>

    <asp:HiddenField ID="hfMessageID" runat="server" />

    <div class="form-group">
        <label>Select Trusted Contact</label>
        <asp:DropDownList ID="ddlTrustedContact" runat="server" CssClass="form-control"></asp:DropDownList>
    </div>

    <div class="form-group">
        <label>Subject</label>
        <asp:TextBox ID="txtSubject" runat="server" CssClass="form-control"></asp:TextBox>
    </div>

    <div class="form-group">
        <label>Message</label>
        <asp:TextBox ID="txtMessageBody" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="6"></asp:TextBox>
    </div>

    <br />

    <asp:Button ID="btnSave" runat="server" Text="Save Message" CssClass="btn btn-primary" OnClick="btnSave_Click" />
    <asp:Button ID="btnClear" runat="server" Text="Clear Form" CssClass="btn btn-secondary" OnClick="btnClear_Click" />

    <br /><br />

    <asp:Label ID="lblMessage" runat="server"></asp:Label>

    <hr />

    <h3>Your Legacy Messages</h3>

    <asp:GridView ID="gvMessages" runat="server" CssClass="table table-bordered table-striped"
        AutoGenerateColumns="False" OnRowCommand="gvMessages_RowCommand">
        <Columns>
            <asp:BoundField DataField="ContactName" HeaderText="Trusted Contact" />
            <asp:BoundField DataField="ContactEmail" HeaderText="Email" />
            <asp:BoundField DataField="Subject" HeaderText="Subject" />
            <asp:BoundField DataField="MessageBody" HeaderText="Message" />
            <asp:BoundField DataField="DateCreated" HeaderText="Date Created" DataFormatString="{0:dd/MM/yyyy}" />

            <asp:TemplateField HeaderText="Actions">
                <ItemTemplate>
                    <asp:Button ID="btnEdit" runat="server" Text="Edit" CssClass="btn btn-sm btn-warning"
                        CommandName="EditMessage" CommandArgument='<%# Eval("MessageID") %>' />

                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-sm btn-danger"
                        CommandName="DeleteMessage" CommandArgument='<%# Eval("MessageID") %>'
                        OnClientClick="return confirm('Are you sure you want to delete this message?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <br />

    <a href="UserDashboard.aspx" class="btn btn-default">Back to Dashboard</a>

</asp:Content>