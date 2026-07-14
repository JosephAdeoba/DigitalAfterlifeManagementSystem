using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web.UI.WebControls;

namespace DigitalAfterlifeManagementSystem
{
    public partial class LegacyInstructions : System.Web.UI.Page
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
                LoadInstructions();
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

        private void LoadInstructions()
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        li.InstructionID,
                        da.AssetName,
                        da.PlatformName,
                        da.LegacyAction,
                        li.InstructionText,
                        li.DateCreated
                    FROM LegacyInstructions li
                    INNER JOIN DigitalAssets da ON li.AssetID = da.AssetID
                    WHERE da.UserID = @UserID
                    ORDER BY li.DateCreated DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        gvInstructions.DataSource = table;
                        gvInstructions.DataBind();
                    }
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ddlAssets.SelectedValue))
            {
                ShowMessage("Please select a digital asset.", Color.Red);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtInstruction.Text))
            {
                ShowMessage("Please enter an instruction.", Color.Red);
                return;
            }

            if (string.IsNullOrWhiteSpace(hfInstructionID.Value))
            {
                InsertInstruction();
            }
            else
            {
                UpdateInstruction();
            }

            ClearForm();
            LoadInstructions();
        }

        private void InsertInstruction()
        {
            int assetId = Convert.ToInt32(ddlAssets.SelectedValue);
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string ownershipQuery = @"
                    SELECT COUNT(*)
                    FROM DigitalAssets
                    WHERE AssetID = @AssetID
                    AND UserID = @UserID";

                using (SqlCommand ownershipCmd = new SqlCommand(ownershipQuery, conn))
                {
                    ownershipCmd.Parameters.AddWithValue("@AssetID", assetId);
                    ownershipCmd.Parameters.AddWithValue("@UserID", userId);

                    int validAsset = (int)ownershipCmd.ExecuteScalar();

                    if (validAsset == 0)
                    {
                        ShowMessage("Invalid digital asset selected.", Color.Red);
                        return;
                    }
                }

                string duplicateQuery = @"
                    SELECT COUNT(*)
                    FROM LegacyInstructions
                    WHERE AssetID = @AssetID";

                using (SqlCommand duplicateCmd = new SqlCommand(duplicateQuery, conn))
                {
                    duplicateCmd.Parameters.AddWithValue("@AssetID", assetId);

                    int existingInstruction = (int)duplicateCmd.ExecuteScalar();

                    if (existingInstruction > 0)
                    {
                        ShowMessage("This asset already has an instruction. Please edit the existing instruction instead.", Color.Red);
                        return;
                    }
                }

                string insertQuery = @"
                    INSERT INTO LegacyInstructions
                    (AssetID, InstructionText)
                    VALUES
                    (@AssetID, @InstructionText)";

                using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                {
                    insertCmd.Parameters.AddWithValue("@AssetID", assetId);
                    insertCmd.Parameters.AddWithValue("@InstructionText", txtInstruction.Text.Trim());

                    insertCmd.ExecuteNonQuery();
                }
            }

            ShowMessage("Legacy instruction added successfully.", Color.Green);
        }

        private void UpdateInstruction()
        {
            int instructionId = Convert.ToInt32(hfInstructionID.Value);
            int assetId = Convert.ToInt32(ddlAssets.SelectedValue);
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE li
                    SET 
                        li.AssetID = @AssetID,
                        li.InstructionText = @InstructionText,
                        li.DateUpdated = GETDATE()
                    FROM LegacyInstructions li
                    INNER JOIN DigitalAssets da ON li.AssetID = da.AssetID
                    WHERE li.InstructionID = @InstructionID
                    AND da.UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@InstructionID", instructionId);
                    cmd.Parameters.AddWithValue("@AssetID", assetId);
                    cmd.Parameters.AddWithValue("@InstructionText", txtInstruction.Text.Trim());
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            ShowMessage("Legacy instruction updated successfully.", Color.Green);
        }

        protected void gvInstructions_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int instructionId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditInstruction")
            {
                LoadInstructionForEditing(instructionId);
            }
            else if (e.CommandName == "DeleteInstruction")
            {
                DeleteInstruction(instructionId);
                LoadInstructions();
            }
        }

        private void LoadInstructionForEditing(int instructionId)
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        li.InstructionID,
                        li.AssetID,
                        li.InstructionText
                    FROM LegacyInstructions li
                    INNER JOIN DigitalAssets da ON li.AssetID = da.AssetID
                    WHERE li.InstructionID = @InstructionID
                    AND da.UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@InstructionID", instructionId);
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            hfInstructionID.Value = reader["InstructionID"].ToString();
                            ddlAssets.SelectedValue = reader["AssetID"].ToString();
                            txtInstruction.Text = reader["InstructionText"].ToString();

                            btnSave.Text = "Update Instruction";
                        }
                    }
                }
            }
        }

        private void DeleteInstruction(int instructionId)
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    DELETE li
                    FROM LegacyInstructions li
                    INNER JOIN DigitalAssets da ON li.AssetID = da.AssetID
                    WHERE li.InstructionID = @InstructionID
                    AND da.UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@InstructionID", instructionId);
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            ShowMessage("Legacy instruction deleted successfully.", Color.Green);
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            hfInstructionID.Value = "";
            ddlAssets.SelectedIndex = 0;
            txtInstruction.Text = "";
            btnSave.Text = "Save Instruction";
        }

        private void ShowMessage(string message, Color color)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = color;
        }
    }
}