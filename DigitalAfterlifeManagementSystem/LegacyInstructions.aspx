<%@ Page Title="Legacy Instructions" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="LegacyInstructions.aspx.cs" Inherits="DigitalAfterlifeManagementSystem.LegacyInstructions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Legacy Instructions</h2>
    <p>Create instructions explaining how each digital asset should be handled in the future.</p>

    <asp:HiddenField ID="hfInstructionID" runat="server" />

    <div class="form-group">
        <label>Select Digital Asset</label>
        <asp:DropDownList ID="ddlAssets" runat="server" CssClass="form-control"></asp:DropDownList>
    </div>

    <div class="form-group">
        <label>Instruction</label>
        <asp:TextBox ID="txtInstruction" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="6"
            placeholder="Example: Please memorialise this account if possible. If not, download important photos and then request account deletion."></asp:TextBox>
    </div>

    <br />

    <asp:Button ID="btnSave" runat="server" Text="Save Instruction" CssClass="btn btn-primary" OnClick="btnSave_Click" />
    <asp:Button ID="btnClear" runat="server" Text="Clear Form" CssClass="btn btn-secondary" OnClick="btnClear_Click" />

    <br /><br />

    <asp:Label ID="lblMessage" runat="server"></asp:Label>

    <hr />

    <h3>Your Legacy Instructions</h3>

    <asp:GridView ID="gvInstructions" runat="server" CssClass="table table-bordered table-striped"
        AutoGenerateColumns="False" OnRowCommand="gvInstructions_RowCommand">
        <Columns>
            <asp:BoundField DataField="AssetName" HeaderText="Asset Name" />
            <asp:BoundField DataField="PlatformName" HeaderText="Platform" />
            <asp:BoundField DataField="LegacyAction" HeaderText="Preferred Action" />
            <asp:BoundField DataField="InstructionText" HeaderText="Instruction" />
            <asp:BoundField DataField="DateCreated" HeaderText="Date Created" DataFormatString="{0:dd/MM/yyyy}" />

            <asp:TemplateField HeaderText="Actions">
                <ItemTemplate>
                    <asp:Button ID="btnEdit" runat="server" Text="Edit" CssClass="btn btn-sm btn-warning"
                        CommandName="EditInstruction" CommandArgument='<%# Eval("InstructionID") %>' />

                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-sm btn-danger"
                        CommandName="DeleteInstruction" CommandArgument='<%# Eval("InstructionID") %>'
                        OnClientClick="return confirm('Are you sure you want to delete this instruction?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <br />

    <a href="UserDashboard.aspx" class="btn btn-default">Back to Dashboard</a>

</asp:Content>