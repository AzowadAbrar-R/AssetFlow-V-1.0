using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace p
{
    public partial class ManageEquipment : Form
    {
        public static int SelectedAssetID = 0;

        public ManageEquipment()
        {
            InitializeComponent();

            this.Load += ManageEquipment_Load;

            btnRefreshEquipment.Click += btnRefreshEquipment_Click;

            btnViewEquipmentDetails.Click += btnViewEquipmentDetails_Click;

            txtSearchEquipment.TextChanged += txtSearchEquipment_TextChanged;

            cmbEquipmentCategory.SelectedIndexChanged += cmbEquipmentCategory_SelectedIndexChanged;

            cmbEquipmentStatus.SelectedIndexChanged += cmbEquipmentStatus_SelectedIndexChanged;
        }

        private void ManageEquipment_Load(object sender, EventArgs e)
        {
            this.Text = "AssetFlow - Manage Equipment";

            equipmentInventoryDataGridView.AutoGenerateColumns = false;

            colAssetID.DataPropertyName = "AssetID";

            colEquipmentName.DataPropertyName = "EquipmentName";

            colCategory.DataPropertyName = "CategoryName";

            colModel.DataPropertyName = "Model";

            colLocation.DataPropertyName = "LocationName";

            colCondition.DataPropertyName = "ConditionStatus";

            colStatus.DataPropertyName = "AssetStatus";

            LoadCategories();

            LoadStatus();

            LoadCounters();

            LoadData();
        }

        private void LoadCounters()
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT " +
                "COUNT(*) AS TotalUnits, " +
                "COUNT(CASE WHEN AssetStatus = 'Available' THEN 1 END) AS AvailableUnits, " +
                "COUNT(CASE WHEN AssetStatus = 'Borrowed' THEN 1 END) AS IssuedUnits, " +
                "COUNT(CASE WHEN AssetStatus = 'Under Maintenance' THEN 1 END) AS MaintenanceUnits " +
                "FROM Assets WHERE AssetStatus != 'Retired'", con);

            DataTable dt = new DataTable();

            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                lblTotalUnitsCount.Text = dt.Rows[0]["TotalUnits"].ToString();

                lblAvailableUnitsCount.Text = dt.Rows[0]["AvailableUnits"].ToString();

                lblIssuedUnitsCount.Text = dt.Rows[0]["IssuedUnits"].ToString();

                lblMaintenanceUnitsCount.Text = dt.Rows[0]["MaintenanceUnits"].ToString();
            }

            con.Close();
        }

        private void LoadCategories()
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT CategoryName FROM Categories ORDER BY CategoryName", con);

            DataTable dt = new DataTable();

            da.Fill(dt);

            cmbEquipmentCategory.Items.Clear();

            cmbEquipmentCategory.Items.Add("All Categories");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                cmbEquipmentCategory.Items.Add(
                    dt.Rows[i]["CategoryName"].ToString());
            }

            cmbEquipmentCategory.SelectedIndex = 0;

            con.Close();
        }

        private void LoadStatus()
        {
            cmbEquipmentStatus.Items.Clear();

            cmbEquipmentStatus.Items.Add("All Status");

            cmbEquipmentStatus.Items.Add("Available");

            cmbEquipmentStatus.Items.Add("Reserved");

            cmbEquipmentStatus.Items.Add("Borrowed");

            cmbEquipmentStatus.Items.Add("Damaged");

            cmbEquipmentStatus.Items.Add("Under Maintenance");

            cmbEquipmentStatus.Items.Add("Retired");

            cmbEquipmentStatus.SelectedIndex = 0;
        }

        private void LoadData()
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            string search = txtSearchEquipment.Text.Trim();

            string category = cmbEquipmentCategory.Text;

            string status = cmbEquipmentStatus.Text;

            string query =
                "SELECT AssetID, EquipmentName, CategoryName, " +
                "Model, LocationName, ConditionStatus, AssetStatus " +
                "FROM vw_AssetDetails " +
                "WHERE (CAST(AssetID AS NVARCHAR(20)) LIKE @search " +
                "OR AssetCode LIKE @search " +
                "OR EquipmentName LIKE @search " +
                "OR Model LIKE @search)";

            if (category != "" && category != "All Categories")
            {
                query = query + " AND CategoryName = @category";
            }

            if (status != "" && status != "All Status")
            {
                query = query + " AND AssetStatus = @status";
            }

            query = query + " ORDER BY AssetID DESC";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@search", "%" + search + "%");

            cmd.Parameters.AddWithValue("@category", category);

            cmd.Parameters.AddWithValue("@status", status);

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();

            da.Fill(dt);

            equipmentInventoryDataGridView.DataSource = dt;

            equipmentInventoryDataGridView.ClearSelection();

            lblEmptyInventoryHint.Visible = dt.Rows.Count == 0;

            if (dt.Rows.Count == 0)
            {
                lblEmptyInventoryHint.Text = "No equipment records found.";

                lblEmptyInventoryHint.BringToFront();
            }

            con.Close();
        }

        private void txtSearchEquipment_TextChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void cmbEquipmentCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void cmbEquipmentStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnRefreshEquipment_Click(object sender, EventArgs e)
        {
            txtSearchEquipment.Clear();

            LoadCategories();

            LoadStatus();

            LoadCounters();

            LoadData();
        }

        private void btnViewEquipmentDetails_Click(object sender, EventArgs e)
        {
            if (equipmentInventoryDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an equipment first.");

                return;
            }

            int assetID = Convert.ToInt32(
                equipmentInventoryDataGridView.SelectedRows[0].Cells["colAssetID"].Value);

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM vw_AssetDetails WHERE AssetID = @id", con);

            cmd.Parameters.AddWithValue("@id", assetID);

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();

            da.Fill(dt);

            con.Close();

            if (dt.Rows.Count > 0)
            {
                string details =
                    "Asset ID: " + dt.Rows[0]["AssetID"] + "\n\n" +

                    "Asset Code: " + dt.Rows[0]["AssetCode"] + "\n\n" +

                    "Equipment Name: " + dt.Rows[0]["EquipmentName"] + "\n\n" +

                    "Category: " + dt.Rows[0]["CategoryName"] + "\n\n" +

                    "Brand: " + dt.Rows[0]["Brand"] + "\n\n" +

                    "Model: " + dt.Rows[0]["Model"] + "\n\n" +

                    "Serial Number: " + dt.Rows[0]["SerialNumber"] + "\n\n" +

                    "Location: " + dt.Rows[0]["LocationName"] + "\n\n" +

                    "Condition: " + dt.Rows[0]["ConditionStatus"] + "\n\n" +

                    "Status: " + dt.Rows[0]["AssetStatus"];

                MessageBox.Show(
                    details,
                    "Equipment Details",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Equipment record not found.");

                LoadData();
            }
        }

        private void btnAddEquipment_Click(object sender, EventArgs e)
        {
            AddEquipment addEquipmentForm = new AddEquipment();

            addEquipmentForm.Show();

            this.Hide();
        }

        private void btnEditEquipment_Click(object sender, EventArgs e)
        {
            if (equipmentInventoryDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an equipment first.");

                return;
            }

            SelectedAssetID = Convert.ToInt32(
                equipmentInventoryDataGridView.SelectedRows[0].Cells["colAssetID"].Value);

            EditEquipment editEquipmentForm = new EditEquipment();

            editEquipmentForm.Show();

            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            EquipmentOfficerDashboard equipmentOfficerDashboardForm = new EquipmentOfficerDashboard();

            equipmentOfficerDashboardForm.Show();

            this.Hide();
        }

        private void equipmentInventoryDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ManageEquipmentContentPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}