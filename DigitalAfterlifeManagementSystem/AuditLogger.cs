using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;

namespace DigitalAfterlifeManagementSystem
{
    public static class AuditLogger
    {
        public static void Log(int? userId, string actionType, string actionDescription)
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["DigitalAfterlifeDB"].ConnectionString;

                string ipAddress = "Unknown";

                if (HttpContext.Current != null && HttpContext.Current.Request != null)
                {
                    ipAddress = HttpContext.Current.Request.UserHostAddress;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        INSERT INTO AuditLogs
                        (UserID, ActionType, ActionDescription, IPAddress)
                        VALUES
                        (@UserID, @ActionType, @ActionDescription, @IPAddress)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (userId.HasValue)
                        {
                            cmd.Parameters.AddWithValue("@UserID", userId.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@UserID", DBNull.Value);
                        }

                        cmd.Parameters.AddWithValue("@ActionType", actionType);
                        cmd.Parameters.AddWithValue("@ActionDescription", actionDescription);
                        cmd.Parameters.AddWithValue("@IPAddress", ipAddress);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // Audit logging should not stop the main system from working.
            }
        }
    }
}