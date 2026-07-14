<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="DigitalAfterlifeManagementSystem.AdminDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Administrator Dashboard</h2>
    <p>Review trusted-contact access requests and manage access decisions.</p>

    <asp:Label ID="lblWelcome" runat="server" CssClass="h4"></asp:Label>

    <hr />

    <h3>Pending Access Requests</h3>

    <asp:Label ID="lblMessage" runat="server"></asp:Label>

    <br /><br />

    <asp:GridView ID="gvRequests" runat="server" CssClass="table table-bordered table-striped"
        AutoGenerateColumns="False" OnRowCommand="gvRequests_RowCommand">
        <Columns>
            <asp:BoundField DataField="RequestID" HeaderText="Request ID" />
            <asp:BoundField DataField="UserFullName" HeaderText="Original User" />
            <asp:BoundField DataField="ContactName" HeaderText="Trusted Contact" />
            <asp:BoundField DataField="ContactEmail" HeaderText="Contact Email" />
            <asp:BoundField DataField="Relationship" HeaderText="Relationship" />
            <asp:BoundField DataField="RequestReason" HeaderText="Reason" />
            <asp:BoundField DataField="RequestedDate" HeaderText="Requested Date" DataFormatString="{0:dd/MM/yyyy}" />

            <asp:TemplateField HeaderText="Admin Notes">
                <ItemTemplate>
                    <asp:TextBox ID="txtAdminNotes" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2"
                        placeholder="Optional admin notes"></asp:TextBox>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Actions">
                <ItemTemplate>
                    <asp:Button ID="btnApprove" runat="server" Text="Approve" CssClass="btn btn-sm btn-success"
                        CommandName="ApproveRequest" CommandArgument='<%# Eval("RequestID") %>' />

                    <asp:Button ID="btnReject" runat="server" Text="Reject" CssClass="btn btn-sm btn-danger"
                        CommandName="RejectRequest" CommandArgument='<%# Eval("RequestID") %>'
                        OnClientClick="return confirm('Are you sure you want to reject this request?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <hr />

    <h3>Recent Access Request Decisions</h3>

    <asp:GridView ID="gvDecisions" runat="server" CssClass="table table-bordered table-striped"
        AutoGenerateColumns="False">
        <Columns>
            <asp:BoundField DataField="RequestID" HeaderText="Request ID" />
            <asp:BoundField DataField="UserFullName" HeaderText="Original User" />
            <asp:BoundField DataField="ContactName" HeaderText="Trusted Contact" />
            <asp:BoundField DataField="Status" HeaderText="Status" />
            <asp:BoundField DataField="AdminNotes" HeaderText="Admin Notes" />
            <asp:BoundField DataField="DecisionDate" HeaderText="Decision Date" DataFormatString="{0:dd/MM/yyyy}" />
        </Columns>
    </asp:GridView>

    <br />

    <a href="AuditLogs.aspx" class="btn btn-secondary">View Audit Logs</a>
    <a href="Logout.aspx" class="btn btn-danger">Logout</a>

</asp:Content>