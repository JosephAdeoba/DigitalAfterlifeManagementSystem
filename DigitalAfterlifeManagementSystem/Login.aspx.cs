using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace DigitalAfterlifeManagementSystem
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                lblMessage.Text = "Please enter your email address and password.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            string connectionString = ConfigurationManager.ConnectionStrings["DigitalAfterlifeDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT UserID, FullName, Email, PasswordHash, Role, IsActive
                    FROM Users
                    WHERE Email = @Email";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            bool isActive = Convert.ToBoolean(reader["IsActive"]);

                            if (!isActive)
                            {
                                lblMessage.Text = "This account has been deactivated.";
                                lblMessage.ForeColor = System.Drawing.Color.Red;
                                return;
                            }

                            string storedHash = reader["PasswordHash"].ToString();

                            if (VerifyPassword(password, storedHash))
                            {
                                Session["UserID"] = reader["UserID"].ToString();
                                Session["FullName"] = reader["FullName"].ToString();
                                Session["Email"] = reader["Email"].ToString();
                                Session["Role"] = reader["Role"].ToString();

                                string role = reader["Role"].ToString();

                                if (role == "Admin")
                                {
                                    Response.Redirect("AdminDashboard.aspx");
                                }
                                else
                                {
                                    AuditLogger.Log(Convert.ToInt32(reader["UserID"]), "Login", "User logged in successfully.");
                                    Response.Redirect("UserDashboard.aspx");
                                }
                            }
                            else
                            {
                                AuditLogger.Log(null, "Failed Login", "Failed login attempt for email: " + email);
                                lblMessage.Text = "Incorrect email address or password.";
                                lblMessage.ForeColor = System.Drawing.Color.Red;
                            }
                        }
                        else
                        {
                            lblMessage.Text = "Incorrect email address or password.";
                            lblMessage.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                }
            }
        }

        private bool VerifyPassword(string enteredPassword, string storedPasswordHash)
        {
            string[] parts = storedPasswordHash.Split(':');

            if (parts.Length != 2)
            {
                return false;
            }

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] storedHash = Convert.FromBase64String(parts[1]);

            using (var pbkdf2 = new Rfc2898DeriveBytes(enteredPassword, salt, 10000))
            {
                byte[] enteredHash = pbkdf2.GetBytes(32);

                for (int i = 0; i < storedHash.Length; i++)
                {
                    if (storedHash[i] != enteredHash[i])
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}