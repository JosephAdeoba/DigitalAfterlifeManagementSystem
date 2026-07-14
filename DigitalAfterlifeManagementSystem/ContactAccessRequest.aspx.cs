using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Net.Mail;
using System.Web.UI.WebControls;

namespace DigitalAfterlifeManagementSystem
{
    public partial class ContactAccessRequest : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DigitalAfterlifeDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnFind_Click(object sender, EventArgs e)
        {
            string contactEmail = txtContactEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(contactEmail))
            {
                ShowFindMessage("Please enter your email address.", Color.Red);
                pnlRequest.Visible = false;
                return;
            }

            if (!IsValidEmail(contactEmail))
            {
                ShowFindMessage("Please enter a valid email address.", Color.Red);
                pnlRequest.Visible = false;
                return;
            }

            LoadLinkedUsers(contactEmail);
        }

        private void LoadLinkedUsers(string contactEmail)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT DISTINCT
                        tc.TrustedContactID,
                        u.FullName + ' - ' + tc.Relationship AS LinkedUser
                    FROM TrustedContacts tc
                    INNER JOIN Users u ON tc.UserID = u.UserID
                    INNER JOIN AssetAssignments aa ON tc.TrustedContactID = aa.TrustedContactID
                    WHERE tc.ContactEmail = @ContactEmail
                    AND tc.Status <> 'Removed'
                    AND u.IsActive = 1
                    ORDER BY LinkedUser";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ContactEmail", contactEmail);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        if (table.Rows.Count == 0)
                        {
                            ddlLinkedUsers.Items.Clear();
                            pnlRequest.Visible = false;
                            ShowFindMessage("No assigned legacy information was found for this email address.", Color.Red);
                            return;
                        }

                        ddlLinkedUsers.DataSource = table;
                        ddlLinkedUsers.DataTextField = "LinkedUser";
                        ddlLinkedUsers.DataValueField = "TrustedContactID";
                        ddlLinkedUsers.DataBind();

                        ddlLinkedUsers.Items.Insert(0, new ListItem("Select linked user", ""));

                        pnlRequest.Visible = true;
                        ShowFindMessage("Assigned records found. You can now submit an access request.", Color.Green);
                    }
                }
            }
        }

        protected void btnSubmitRequest_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ddlLinkedUsers.SelectedValue))
            {
                ShowMessage("Please select the linked user.", Color.Red);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRequestReason.Text))
            {
                ShowMessage("Please enter a reason for the request.", Color.Red);
                return;
            }

            int trustedContactId = Convert.ToInt32(ddlLinkedUsers.SelectedValue);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                int userId = GetUserIdForTrustedContact(conn, trustedContactId);

                if (userId == 0)
                {
                    ShowMessage("The selected trusted-contact record could not be found.", Color.Red);
                    return;
                }

                string duplicateQuery = @"
                    SELECT COUNT(*)
                    FROM AccessRequests
                    WHERE TrustedContactID = @TrustedContactID
                    AND UserID = @UserID
                    AND Status = 'Pending'";

                using (SqlCommand duplicateCmd = new SqlCommand(duplicateQuery, conn))
                {
                    duplicateCmd.Parameters.AddWithValue("@TrustedContactID", trustedContactId);
                    duplicateCmd.Parameters.AddWithValue("@UserID", userId);

                    int pendingRequests = (int)duplicateCmd.ExecuteScalar();

                    if (pendingRequests > 0)
                    {
                        ShowMessage("You already have a pending access request for this user.", Color.Red);
                        return;
                    }
                }

                string insertQuery = @"
                    INSERT INTO AccessRequests
                    (TrustedContactID, UserID, RequestReason, Status)
                    VALUES
                    (@TrustedContactID, @UserID, @RequestReason, 'Pending')";

                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@TrustedContactID", trustedContactId);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@RequestReason", txtRequestReason.Text.Trim());

                    cmd.ExecuteNonQuery();
                    AuditLogger.Log(userId, "Access Request Submitted", "A trusted contact submitted an access request.");
                }
            }

            ShowMessage("Access request submitted successfully. An administrator will review the request.", Color.Green);

            txtRequestReason.Text = "";
            ddlLinkedUsers.SelectedIndex = 0;
        }

        private int GetUserIdForTrustedContact(SqlConnection conn, int trustedContactId)
        {
            string query = @"
                SELECT UserID
                FROM TrustedContacts
                WHERE TrustedContactID = @TrustedContactID
                AND Status <> 'Removed'";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@TrustedContactID", trustedContactId);

                object result = cmd.ExecuteScalar();

                if (result == null)
                {
                    return 0;
                }

                return Convert.ToInt32(result);
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                MailAddress mail = new MailAddress(email);
                return mail.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void ShowFindMessage(string message, Color color)
        {
            lblFindMessage.Text = message;
            lblFindMessage.ForeColor = color;
        }

        private void ShowMessage(string message, Color color)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = color;
        }
    }
}