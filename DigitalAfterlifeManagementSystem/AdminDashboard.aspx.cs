using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web.UI.WebControls;

namespace DigitalAfterlifeManagementSystem
{
    public partial class AdminDashboard : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DigitalAfterlifeDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("UserDashboard.aspx");
            }

            if (!IsPostBack)
            {
                lblWelcome.Text = "Welcome, " + Session["FullName"].ToString();
                LoadPendingRequests();
                LoadRecentDecisions();
            }
        }

        private void LoadPendingRequests()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        ar.RequestID,
                        u.FullName AS UserFullName,
                        tc.ContactName,
                        tc.ContactEmail,
                        tc.Relationship,
                        ar.RequestReason,
                        ar.RequestedDate
                    FROM AccessRequests ar
                    INNER JOIN Users u ON ar.UserID = u.UserID
                    INNER JOIN TrustedContacts tc ON ar.TrustedContactID = tc.TrustedContactID
                    WHERE ar.Status = 'Pending'
                    ORDER BY ar.RequestedDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        gvRequests.DataSource = table;
                        gvRequests.DataBind();
                    }
                }
            }
        }

        private void LoadRecentDecisions()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT TOP 10
                        ar.RequestID,
                        u.FullName AS UserFullName,
                        tc.ContactName,
                        ar.Status,
                        ar.AdminNotes,
                        ar.DecisionDate
                    FROM AccessRequests ar
                    INNER JOIN Users u ON ar.UserID = u.UserID
                    INNER JOIN TrustedContacts tc ON ar.TrustedContactID = tc.TrustedContactID
                    WHERE ar.Status IN ('Approved', 'Rejected')
                    ORDER BY ar.DecisionDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        gvDecisions.DataSource = table;
                        gvDecisions.DataBind();
                    }
                }
            }
        }

        protected void gvRequests_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int requestId = Convert.ToInt32(e.CommandArgument);

            GridViewRow row = ((Button)e.CommandSource).NamingContainer as GridViewRow;
            TextBox txtAdminNotes = row.FindControl("txtAdminNotes") as TextBox;

            string adminNotes = txtAdminNotes != null ? txtAdminNotes.Text.Trim() : "";

            if (e.CommandName == "ApproveRequest")
            {
                UpdateRequestStatus(requestId, "Approved", adminNotes);
                ShowMessage("Access request approved successfully.", Color.Green);
            }
            else if (e.CommandName == "RejectRequest")
            {
                UpdateRequestStatus(requestId, "Rejected", adminNotes);
                ShowMessage("Access request rejected successfully.", Color.Green);
            }

            LoadPendingRequests();
            LoadRecentDecisions();
        }

        private void UpdateRequestStatus(int requestId, string status, string adminNotes)
        {
            int adminId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE AccessRequests
                    SET 
                        Status = @Status,
                        AdminNotes = @AdminNotes,
                        DecisionDate = GETDATE(),
                        ReviewedByAdminID = @ReviewedByAdminID
                    WHERE RequestID = @RequestID
                    AND Status = 'Pending'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RequestID", requestId);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@AdminNotes", adminNotes);
                    cmd.Parameters.AddWithValue("@ReviewedByAdminID", adminId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    AuditLogger.Log(adminId, "Access Request " + status, "Administrator changed access request " + requestId + " to " + status + ".");
                }
            }
        }

        private void ShowMessage(string message, Color color)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = color;
        }
    }
}