using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web.UI.WebControls;

namespace DigitalAfterlifeManagementSystem
{
    public partial class LegacyMessages : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DigitalAfterlifeDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadTrustedContacts();
                LoadMessages();
            }
        }

        private void LoadTrustedContacts()
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT TrustedContactID, ContactName
                    FROM TrustedContacts
                    WHERE UserID = @UserID
                    AND Status <> 'Removed'
                    ORDER BY ContactName";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    conn.Open();

                    ddlTrustedContact.DataSource = cmd.ExecuteReader();
                    ddlTrustedContact.DataTextField = "ContactName";
                    ddlTrustedContact.DataValueField = "TrustedContactID";
                    ddlTrustedContact.DataBind();
                }
            }

            ddlTrustedContact.Items.Insert(0, new ListItem("Select trusted contact", ""));
        }

        private void LoadMessages()
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        lm.MessageID,
                        tc.ContactName,
                        tc.ContactEmail,
                        lm.Subject,
                        lm.MessageBody,
                        lm.DateCreated
                    FROM LegacyMessages lm
                    INNER JOIN TrustedContacts tc ON lm.TrustedContactID = tc.TrustedContactID
                    WHERE lm.UserID = @UserID
                    ORDER BY lm.DateCreated DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        gvMessages.DataSource = table;
                        gvMessages.DataBind();
                    }
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ddlTrustedContact.SelectedValue))
            {
                ShowMessage("Please select a trusted contact.", Color.Red);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSubject.Text))
            {
                ShowMessage("Please enter a subject.", Color.Red);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMessageBody.Text))
            {
                ShowMessage("Please enter a message.", Color.Red);
                return;
            }

            if (string.IsNullOrWhiteSpace(hfMessageID.Value))
            {
                InsertMessage();
            }
            else
            {
                UpdateMessage();
            }

            ClearForm();
            LoadMessages();
        }

        private void InsertMessage()
        {
            int userId = Convert.ToInt32(Session["UserID"]);
            int trustedContactId = Convert.ToInt32(ddlTrustedContact.SelectedValue);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string ownershipQuery = @"
                    SELECT COUNT(*)
                    FROM TrustedContacts
                    WHERE TrustedContactID = @TrustedContactID
                    AND UserID = @UserID
                    AND Status <> 'Removed'";

                using (SqlCommand ownershipCmd = new SqlCommand(ownershipQuery, conn))
                {
                    ownershipCmd.Parameters.AddWithValue("@TrustedContactID", trustedContactId);
                    ownershipCmd.Parameters.AddWithValue("@UserID", userId);

                    int validContact = (int)ownershipCmd.ExecuteScalar();

                    if (validContact == 0)
                    {
                        ShowMessage("Invalid trusted contact selected.", Color.Red);
                        return;
                    }
                }

                string insertQuery = @"
                    INSERT INTO LegacyMessages
                    (UserID, TrustedContactID, Subject, MessageBody)
                    VALUES
                    (@UserID, @TrustedContactID, @Subject, @MessageBody)";

                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@TrustedContactID", trustedContactId);
                    cmd.Parameters.AddWithValue("@Subject", txtSubject.Text.Trim());
                    cmd.Parameters.AddWithValue("@MessageBody", txtMessageBody.Text.Trim());

                    cmd.ExecuteNonQuery();
                }
            }

            ShowMessage("Legacy message added successfully.", Color.Green);
        }

        private void UpdateMessage()
        {
            int userId = Convert.ToInt32(Session["UserID"]);
            int messageId = Convert.ToInt32(hfMessageID.Value);
            int trustedContactId = Convert.ToInt32(ddlTrustedContact.SelectedValue);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE LegacyMessages
                    SET 
                        TrustedContactID = @TrustedContactID,
                        Subject = @Subject,
                        MessageBody = @MessageBody
                    WHERE MessageID = @MessageID
                    AND UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MessageID", messageId);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@TrustedContactID", trustedContactId);
                    cmd.Parameters.AddWithValue("@Subject", txtSubject.Text.Trim());
                    cmd.Parameters.AddWithValue("@MessageBody", txtMessageBody.Text.Trim());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            ShowMessage("Legacy message updated successfully.", Color.Green);
        }

        protected void gvMessages_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int messageId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditMessage")
            {
                LoadMessageForEditing(messageId);
            }
            else if (e.CommandName == "DeleteMessage")
            {
                DeleteMessage(messageId);
                LoadMessages();
            }
        }

        private void LoadMessageForEditing(int messageId)
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT MessageID, TrustedContactID, Subject, MessageBody
                    FROM LegacyMessages
                    WHERE MessageID = @MessageID
                    AND UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MessageID", messageId);
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            hfMessageID.Value = reader["MessageID"].ToString();
                            ddlTrustedContact.SelectedValue = reader["TrustedContactID"].ToString();
                            txtSubject.Text = reader["Subject"].ToString();
                            txtMessageBody.Text = reader["MessageBody"].ToString();

                            btnSave.Text = "Update Message";
                        }
                    }
                }
            }
        }

        private void DeleteMessage(int messageId)
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    DELETE FROM LegacyMessages
                    WHERE MessageID = @MessageID
                    AND UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MessageID", messageId);
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            ShowMessage("Legacy message deleted successfully.", Color.Green);
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            hfMessageID.Value = "";
            ddlTrustedContact.SelectedIndex = 0;
            txtSubject.Text = "";
            txtMessageBody.Text = "";
            btnSave.Text = "Save Message";
        }

        private void ShowMessage(string message, Color color)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = color;
        }
    }
}