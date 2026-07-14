using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace DigitalAfterlifeManagementSystem
{
    public partial class AuditLogs : System.Web.UI.Page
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
                LoadAuditLogs();
            }
        }

        private void LoadAuditLogs()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT TOP 100
                        al.LogID,
                        ISNULL(u.FullName, 'Unknown / Public User') AS FullName,
                        ISNULL(u.Email, 'N/A') AS Email,
                        al.ActionType,
                        al.ActionDescription,
                        al.DateTime,
                        al.IPAddress
                    FROM AuditLogs al
                    LEFT JOIN Users u ON al.UserID = u.UserID
                    ORDER BY al.DateTime DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        gvAuditLogs.DataSource = table;
                        gvAuditLogs.DataBind();
                    }
                }
            }
        }
    }
}