using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Net.Mail;
using System.Web.UI.WebControls;

namespace DigitalAfterlifeManagementSystem
{
    public partial class TrustedContacts : System.Web.UI.Page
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
                LoadContacts();
            }
        }

        private void LoadContacts()
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT TrustedContactID, ContactName, ContactEmail, Relationship, ContactNumber, Status
                    FROM TrustedContacts
                    WHERE UserID = @UserID AND Status <> 'Removed'
                    ORDER BY DateAdded DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        gvContacts.DataSource = table;
                        gvContacts.DataBind();
                    }
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string contactName = txtContactName.Text.Trim();
            string contactEmail = txtContactEmail.Text.Trim();
            string relationship = txtRelationship.Text.Trim();
            string contactNumber = txtContactNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(contactName))
            {
                ShowMessage("Please enter the contact name.", Color.Red);
                return;
            }

            if (string.IsNullOrWhiteSpace(contactEmail))
            {
                ShowMessage("Please enter the contact email address.", Color.Red);
                return;
            }

            if (!IsValidEmail(contactEmail))
            {
                ShowMessage("Please enter a valid email address.", Color.Red);
                return;
            }

            if (string.IsNullOrWhiteSpace(relationship))
            {
                ShowMessage("Please enter the relationship.", Color.Red);
                return;
            }

            if (string.IsNullOrWhiteSpace(hfTrustedContactID.Value))
            {
                InsertContact();
            }
            else
            {
                UpdateContact();
            }

            ClearForm();
            LoadContacts();
        }

        private void InsertContact()
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string checkQuery = @"
                    SELECT COUNT(*)
                    FROM TrustedContacts
                    WHERE UserID = @UserID 
                    AND ContactEmail = @ContactEmail
                    AND Status <> 'Removed'";

                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@UserID", userId);
                    checkCmd.Parameters.AddWithValue("@ContactEmail", txtContactEmail.Text.Trim());

                    int existingContacts = (int)checkCmd.ExecuteScalar();

                    if (existingContacts > 0)
                    {
                        ShowMessage("This trusted contact already exists.", Color.Red);
                        return;
                    }
                }

                string insertQuery = @"
                    INSERT INTO TrustedContacts
                    (UserID, ContactName, ContactEmail, Relationship, ContactNumber, Status)
                    VALUES
                    (@UserID, @ContactName, @ContactEmail, @Relationship, @ContactNumber, @Status)";

                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@ContactName", txtContactName.Text.Trim());
                    cmd.Parameters.AddWithValue("@ContactEmail", txtContactEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Relationship", txtRelationship.Text.Trim());
                    cmd.Parameters.AddWithValue("@ContactNumber", txtContactNumber.Text.Trim());
                    cmd.Parameters.AddWithValue("@Status", "Active");

                    cmd.ExecuteNonQuery();
                    AuditLogger.Log(Convert.ToInt32(Session["UserID"]), "Trusted Contact Added", "User added trusted contact: " + txtContactEmail.Text.Trim());
                }
            }

            ShowMessage("Trusted contact added successfully.", Color.Green);
        }

        private void UpdateContact()
        {
            int userId = Convert.ToInt32(Session["UserID"]);
            int trustedContactId = Convert.ToInt32(hfTrustedContactID.Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE TrustedContacts
                    SET 
                        ContactName = @ContactName,
                        ContactEmail = @ContactEmail,
                        Relationship = @Relationship,
                        ContactNumber = @ContactNumber
                    WHERE TrustedContactID = @TrustedContactID 
                    AND UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TrustedContactID", trustedContactId);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@ContactName", txtContactName.Text.Trim());
                    cmd.Parameters.AddWithValue("@ContactEmail", txtContactEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Relationship", txtRelationship.Text.Trim());
                    cmd.Parameters.AddWithValue("@ContactNumber", txtContactNumber.Text.Trim());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    AuditLogger.Log(Convert.ToInt32(Session["UserID"]), "Trusted Contact Updated", "User updated a trusted contact.");
                }
            }

            ShowMessage("Trusted contact updated successfully.", Color.Green);
        }

        protected void gvContacts_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int trustedContactId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditContact")
            {
                LoadContactForEditing(trustedContactId);
            }
            else if (e.CommandName == "RemoveContact")
            {
                RemoveContact(trustedContactId);
                LoadContacts();
            }
        }

        private void LoadContactForEditing(int trustedContactId)
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT *
                    FROM TrustedContacts
                    WHERE TrustedContactID = @TrustedContactID
                    AND UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TrustedContactID", trustedContactId);
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            hfTrustedContactID.Value = reader["TrustedContactID"].ToString();
                            txtContactName.Text = reader["ContactName"].ToString();
                            txtContactEmail.Text = reader["ContactEmail"].ToString();
                            txtRelationship.Text = reader["Relationship"].ToString();
                            txtContactNumber.Text = reader["ContactNumber"].ToString();

                            btnSave.Text = "Update Contact";
                        }
                    }
                }
            }
        }

        private void RemoveContact(int trustedContactId)
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE TrustedContacts
                    SET Status = 'Removed'
                    WHERE TrustedContactID = @TrustedContactID 
                    AND UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TrustedContactID", trustedContactId);
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    AuditLogger.Log(Convert.ToInt32(Session["UserID"]), "Trusted Contact Removed", "User removed a trusted contact.");
                }
            }

            ShowMessage("Trusted contact removed successfully.", Color.Green);
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            hfTrustedContactID.Value = "";
            txtContactName.Text = "";
            txtContactEmail.Text = "";
            txtRelationship.Text = "";
            txtContactNumber.Text = "";
            btnSave.Text = "Save Contact";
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