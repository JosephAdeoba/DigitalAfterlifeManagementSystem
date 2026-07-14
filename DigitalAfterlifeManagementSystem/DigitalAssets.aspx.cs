using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web.UI.WebControls;

namespace DigitalAfterlifeManagementSystem
{
    public partial class DigitalAssets : System.Web.UI.Page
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
                LoadCategories();
                LoadAssets();
            }
        }

        private void LoadCategories()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT CategoryID, CategoryName FROM AssetCategories WHERE IsActive = 1 ORDER BY CategoryName";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    ddlCategory.DataSource = cmd.ExecuteReader();
                    ddlCategory.DataTextField = "CategoryName";
                    ddlCategory.DataValueField = "CategoryID";
                    ddlCategory.DataBind();
                }
            }

            ddlCategory.Items.Insert(0, new ListItem("Select category", ""));
        }

        private void LoadAssets()
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        da.AssetID,
                        da.AssetName,
                        ac.CategoryName,
                        da.PlatformName,
                        da.AccountIdentifier,
                        da.WebsiteURL,
                        da.Description,
                        da.LegacyAction
                    FROM DigitalAssets da
                    LEFT JOIN AssetCategories ac ON da.CategoryID = ac.CategoryID
                    WHERE da.UserID = @UserID
                    ORDER BY da.DateCreated DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        gvAssets.DataSource = table;
                        gvAssets.DataBind();
                    }
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAssetName.Text))
            {
                ShowMessage("Please enter an asset name.", Color.Red);
                return;
            }

            if (string.IsNullOrWhiteSpace(ddlCategory.SelectedValue))
            {
                ShowMessage("Please select an asset category.", Color.Red);
                return;
            }

            if (string.IsNullOrWhiteSpace(hfAssetID.Value))
            {
                InsertAsset();
            }
            else
            {
                UpdateAsset();
            }

            ClearForm();
            LoadAssets();
        }

        private void InsertAsset()
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO DigitalAssets
                    (UserID, CategoryID, AssetName, PlatformName, AccountIdentifier, WebsiteURL, Description, LegacyAction)
                    VALUES
                    (@UserID, @CategoryID, @AssetName, @PlatformName, @AccountIdentifier, @WebsiteURL, @Description, @LegacyAction)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@CategoryID", Convert.ToInt32(ddlCategory.SelectedValue));
                    cmd.Parameters.AddWithValue("@AssetName", txtAssetName.Text.Trim());
                    cmd.Parameters.AddWithValue("@PlatformName", txtPlatformName.Text.Trim());
                    cmd.Parameters.AddWithValue("@AccountIdentifier", txtAccountIdentifier.Text.Trim());
                    cmd.Parameters.AddWithValue("@WebsiteURL", txtWebsiteURL.Text.Trim());
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@LegacyAction", ddlLegacyAction.SelectedValue);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    AuditLogger.Log(Convert.ToInt32(Session["UserID"]), "Digital Asset Added", "User added a digital asset: " + txtAssetName.Text.Trim());
                }
            }

            ShowMessage("Digital asset added successfully.", Color.Green);
        }

        private void UpdateAsset()
        {
            int userId = Convert.ToInt32(Session["UserID"]);
            int assetId = Convert.ToInt32(hfAssetID.Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE DigitalAssets
                    SET 
                        CategoryID = @CategoryID,
                        AssetName = @AssetName,
                        PlatformName = @PlatformName,
                        AccountIdentifier = @AccountIdentifier,
                        WebsiteURL = @WebsiteURL,
                        Description = @Description,
                        LegacyAction = @LegacyAction,
                        DateUpdated = GETDATE()
                    WHERE AssetID = @AssetID AND UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AssetID", assetId);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@CategoryID", Convert.ToInt32(ddlCategory.SelectedValue));
                    cmd.Parameters.AddWithValue("@AssetName", txtAssetName.Text.Trim());
                    cmd.Parameters.AddWithValue("@PlatformName", txtPlatformName.Text.Trim());
                    cmd.Parameters.AddWithValue("@AccountIdentifier", txtAccountIdentifier.Text.Trim());
                    cmd.Parameters.AddWithValue("@WebsiteURL", txtWebsiteURL.Text.Trim());
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@LegacyAction", ddlLegacyAction.SelectedValue);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    AuditLogger.Log(Convert.ToInt32(Session["UserID"]), "Digital Asset Updated", "User updated a digital asset.");
                }
            }

            ShowMessage("Digital asset updated successfully.", Color.Green);
        }

        protected void gvAssets_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int assetId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditAsset")
            {
                LoadAssetForEditing(assetId);
            }
            else if (e.CommandName == "DeleteAsset")
            {
                DeleteAsset(assetId);
                LoadAssets();
            }
        }

        private void LoadAssetForEditing(int assetId)
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT *
                    FROM DigitalAssets
                    WHERE AssetID = @AssetID AND UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AssetID", assetId);
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            hfAssetID.Value = reader["AssetID"].ToString();
                            txtAssetName.Text = reader["AssetName"].ToString();
                            txtPlatformName.Text = reader["PlatformName"].ToString();
                            txtAccountIdentifier.Text = reader["AccountIdentifier"].ToString();
                            txtWebsiteURL.Text = reader["WebsiteURL"].ToString();
                            txtDescription.Text = reader["Description"].ToString();
                            ddlLegacyAction.SelectedValue = reader["LegacyAction"].ToString();

                            if (reader["CategoryID"] != DBNull.Value)
                            {
                                ddlCategory.SelectedValue = reader["CategoryID"].ToString();
                            }

                            btnSave.Text = "Update Asset";
                        }
                    }
                }
            }
        }

        private void DeleteAsset(int assetId)
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    DELETE FROM DigitalAssets
                    WHERE AssetID = @AssetID AND UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AssetID", assetId);
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    AuditLogger.Log(Convert.ToInt32(Session["UserID"]), "Digital Asset Deleted", "User deleted a digital asset.");
                }
            }

            ShowMessage("Digital asset deleted successfully.", Color.Green);
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            hfAssetID.Value = "";
            txtAssetName.Text = "";
            txtPlatformName.Text = "";
            txtAccountIdentifier.Text = "";
            txtWebsiteURL.Text = "";
            txtDescription.Text = "";
            ddlCategory.SelectedIndex = 0;
            ddlLegacyAction.SelectedIndex = 0;
            btnSave.Text = "Save Asset";
        }

        private void ShowMessage(string message, Color color)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = color;
        }
    }
}