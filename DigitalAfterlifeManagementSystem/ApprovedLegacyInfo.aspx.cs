using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Net.Mail;

namespace DigitalAfterlifeManagementSystem
{
    public partial class ApprovedLegacyInfo : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DigitalAfterlifeDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnFindApproved_Click(object sender, EventArgs e)
        {
            string contactEmail = txtContactEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(contactEmail))
            {
                ShowMessage("Please enter your email address.", Color.Red);
                pnlApprovedInfo.Visible = false;
                return;
            }

            if (!IsValidEmail(contactEmail))
            {
                ShowMessage("Please enter a valid email address.", Color.Red);
                pnlApprovedInfo.Visible = false;
                return;
            }

            LoadApprovedAssets(contactEmail);
            LoadApprovedMessages(contactEmail);
        }

        private void LoadApprovedAssets(string contactEmail)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT
                        u.FullName AS OwnerName,
                        da.AssetName,
                        da.PlatformName,
                        da.AccountIdentifier,
                        da.WebsiteURL,
                        da.LegacyAction,
                        ISNULL(li.InstructionText, 'No instruction recorded') AS InstructionText
                    FROM AccessRequests ar
                    INNER JOIN TrustedContacts tc ON ar.TrustedContactID = tc.TrustedContactID
                    INNER JOIN Users u ON ar.UserID = u.UserID
                    INNER JOIN AssetAssignments aa ON tc.TrustedContactID = aa.TrustedContactID
                    INNER JOIN DigitalAssets da ON aa.AssetID = da.AssetID
                    LEFT JOIN LegacyInstructions li ON da.AssetID = li.AssetID
                    WHERE tc.ContactEmail = @ContactEmail
                    AND ar.Status = 'Approved'
                    AND da.UserID = ar.UserID
                    ORDER BY da.AssetName";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ContactEmail", contactEmail);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        gvApprovedAssets.DataSource = table;
                        gvApprovedAssets.DataBind();

                        if (table.Rows.Count > 0)
                        {
                            pnlApprovedInfo.Visible = true;
                            ShowMessage("Approved legacy information found.", Color.Green);
                        }
                        else
                        {
                            pnlApprovedInfo.Visible = false;
                            ShowMessage("No approved legacy information was found for this email address.", Color.Red);
                        }
                    }
                }
            }
        }

        private void LoadApprovedMessages(string contactEmail)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT
                        u.FullName AS OwnerName,
                        lm.Subject,
                        lm.MessageBody,
                        lm.DateCreated
                    FROM AccessRequests ar
                    INNER JOIN TrustedContacts tc ON ar.TrustedContactID = tc.TrustedContactID
                    INNER JOIN Users u ON ar.UserID = u.UserID
                    INNER JOIN LegacyMessages lm ON tc.TrustedContactID = lm.TrustedContactID
                    WHERE tc.ContactEmail = @ContactEmail
                    AND ar.Status = 'Approved'
                    AND lm.UserID = ar.UserID
                    ORDER BY lm.DateCreated DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ContactEmail", contactEmail);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        gvApprovedMessages.DataSource = table;
                        gvApprovedMessages.DataBind();
                    }
                }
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

        private void ShowMessage(string message, Color color)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = color;
        }
    }
}