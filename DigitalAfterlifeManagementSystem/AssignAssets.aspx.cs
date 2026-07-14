using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web.UI.WebControls;

namespace DigitalAfterlifeManagementSystem
{
    public partial class AssignAssets : System.Web.UI.Page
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
                LoadAssets();
                LoadContacts();
                LoadAssignments();
            }
        }

        private void LoadAssets()
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT AssetID, AssetName
                    FROM DigitalAssets
                    WHERE UserID = @UserID
                    ORDER BY AssetName";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    conn.Open();

                    ddlAssets.DataSource = cmd.ExecuteReader();
                    ddlAssets.DataTextField = "AssetName";
                    ddlAssets.DataValueField = "AssetID";
                    ddlAssets.DataBind();
                }
            }

            ddlAssets.Items.Insert(0, new ListItem("Select digital asset", ""));
        }

        private void LoadContacts()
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

                    ddlContacts.DataSource = cmd.ExecuteReader();
                    ddlContacts.DataTextField = "ContactName";
                    ddlContacts.DataValueField = "TrustedContactID";
                    ddlContacts.DataBind();
                }
            }

            ddlContacts.Items.Insert(0, new ListItem("Select trusted contact", ""));
        }

        private void LoadAssignments()
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        aa.AssignmentID,
                        da.AssetName,
                        da.PlatformName,
                        tc.ContactName,
                        tc.ContactEmail,
                        aa.DateAssigned
                    FROM AssetAssignments aa
                    INNER JOIN DigitalAssets da ON aa.AssetID = da.AssetID
                    INNER JOIN TrustedContacts tc ON aa.TrustedContactID = tc.TrustedContactID
                    WHERE da.UserID = @UserID
                    ORDER BY aa.DateAssigned DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        gvAssignments.DataSource = table;
                        gvAssignments.DataBind();
                    }
                }
            }
        }

        protected void btnAssign_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ddlAssets.SelectedValue))
            {
                ShowMessage("Please select a digital asset.", Color.Red);
                return;
            }

            if (string.IsNullOrWhiteSpace(ddlContacts.SelectedValue))
            {
                ShowMessage("Please select a trusted contact.", Color.Red);
                return;
            }

            int assetId = Convert.ToInt32(ddlAssets.SelectedValue);
            int trustedContactId = Convert.ToInt32(ddlContacts.SelectedValue);
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string ownershipQuery = @"
                    SELECT COUNT(*)
                    FROM DigitalAssets da
                    INNER JOIN TrustedContacts tc ON da.UserID = tc.UserID
                    WHERE da.AssetID = @AssetID
                    AND tc.TrustedContactID = @TrustedContactID
                    AND da.UserID = @UserID";

                using (SqlCommand ownershipCmd = new SqlCommand(ownershipQuery, conn))
                {
                    ownershipCmd.Parameters.AddWithValue("@AssetID", assetId);
                    ownershipCmd.Parameters.AddWithValue("@TrustedContactID", trustedContactId);
                    ownershipCmd.Parameters.AddWithValue("@UserID", userId);

                    int validOwnership = (int)ownershipCmd.ExecuteScalar();

                    if (validOwnership == 0)
                    {
                        ShowMessage("Invalid asset or trusted contact selected.", Color.Red);
                        return;
                    }
                }

                string duplicateQuery = @"
                    SELECT COUNT(*)
                    FROM AssetAssignments
                    WHERE AssetID = @AssetID
                    AND TrustedContactID = @TrustedContactID";

                using (SqlCommand duplicateCmd = new SqlCommand(duplicateQuery, conn))
                {
                    duplicateCmd.Parameters.AddWithValue("@AssetID", assetId);
                    duplicateCmd.Parameters.AddWithValue("@TrustedContactID", trustedContactId);

                    int existingAssignment = (int)duplicateCmd.ExecuteScalar();

                    if (existingAssignment > 0)
                    {
                        ShowMessage("This asset has already been assigned to this trusted contact.", Color.Red);
                        return;
                    }
                }

                string insertQuery = @"
                    INSERT INTO AssetAssignments
                    (AssetID, TrustedContactID)
                    VALUES
                    (@AssetID, @TrustedContactID)";

                using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                {
                    insertCmd.Parameters.AddWithValue("@AssetID", assetId);
                    insertCmd.Parameters.AddWithValue("@TrustedContactID", trustedContactId);

                    insertCmd.ExecuteNonQuery();
                    AuditLogger.Log(Convert.ToInt32(Session["UserID"]), "Asset Assigned", "User assigned a digital asset to a trusted contact.");
                }
            }

            ShowMessage("Digital asset assigned successfully.", Color.Green);
            ddlAssets.SelectedIndex = 0;
            ddlContacts.SelectedIndex = 0;
            LoadAssignments();
        }

        protected void gvAssignments_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "RemoveAssignment")
            {
                int assignmentId = Convert.ToInt32(e.CommandArgument);
                RemoveAssignment(assignmentId);
                LoadAssignments();
            }
        }

        private void RemoveAssignment(int assignmentId)
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    DELETE aa
                    FROM AssetAssignments aa
                    INNER JOIN DigitalAssets da ON aa.AssetID = da.AssetID
                    WHERE aa.AssignmentID = @AssignmentID
                    AND da.UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AssignmentID", assignmentId);
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    AuditLogger.Log(Convert.ToInt32(Session["UserID"]), "Asset Assignment Removed", "User removed an asset assignment.");
                }
            }

            ShowMessage("Asset assignment removed successfully.", Color.Green);
        }

        private void ShowMessage(string message, Color color)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = color;
        }
    }
}