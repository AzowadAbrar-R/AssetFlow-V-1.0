
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace p
{
    public partial class EquipmentInventory : Form
    {
        private bool isLoading = false;

        public EquipmentInventory()
        {
            InitializeComponent();

            btnRefresh.Click += btnRefresh_Click;

            btnViewDetails.Click += btnViewDetails_Click;

            txtSearchEquipment.TextChanged += txtSearchEquipment_TextChanged;

            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;

            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;

            equipmentDataGridView.SelectionChanged +=
                equipmentDataGridView_SelectionChanged;
        }

        // FORM LOAD

        private void EquipmentInventory_Load(object sender, EventArgs e)
        {
            this.Text = "AssetFlow - Equipment Inventory";

            if (Login.LoggedInRoleID != 1)
            {
                MessageBox.Show("Access denied.");

                EquipmentContentPanel.Enabled = false;

                btnBack.Enabled = true;

                return;
            }

            isLoading = true;

            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbStatus.Items.Clear();

            cmbStatus.Items.Add("All Status");
            cmbStatus.Items.Add("Available");
            cmbStatus.Items.Add("Reserved");
            cmbStatus.Items.Add("Issued");
            cmbStatus.Items.Add("Overdue");
            cmbStatus.Items.Add("Damaged");
            cmbStatus.Items.Add("Under Maintenance");
            cmbStatus.Items.Add("Retired");

            cmbStatus.SelectedIndex = 0;

            equipmentDataGridView.ReadOnly = true;

            equipmentDataGridView.MultiSelect = false;

            equipmentDataGridView.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            LoadCategories();

            isLoading = false;

            LoadCounts();

            LoadData();
        }

        // LOAD CATEGORIES

        private void LoadCategories()
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT CategoryName FROM Categories ORDER BY CategoryName",
                con);

            DataTable dt = new DataTable();

            da.Fill(dt);

            cmbCategory.Items.Clear();

            cmbCategory.Items.Add("All Categories");

            foreach (DataRow row in dt.Rows)
            {
                cmbCategory.Items.Add(
                    row["CategoryName"].ToString());
            }

            cmbCategory.SelectedIndex = 0;

            con.Close();
        }

        // LOAD SUMMARY COUNTS

        private void LoadCounts()
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            // AVAILABLE EQUIPMENT

            SqlDataAdapter da1 = new SqlDataAdapter(
                "SELECT * FROM Assets WHERE AssetStatus = 'Available'",
                con);

            DataTable dt1 = new DataTable();

            da1.Fill(dt1);

            lblAvailableEquipmentCount.Text =
                dt1.Rows.Count.ToString();

            // ISSUED EQUIPMENT

            SqlDataAdapter da2 = new SqlDataAdapter(
                "SELECT * FROM Assets WHERE AssetStatus = 'Borrowed'",
                con);

            DataTable dt2 = new DataTable();

            da2.Fill(dt2);

            lblIssuedEquipmentCount.Text =
                dt2.Rows.Count.ToString();

            // UNDER MAINTENANCE EQUIPMENT

            SqlDataAdapter da3 = new SqlDataAdapter(
                "SELECT * FROM Assets WHERE AssetStatus = 'Under Maintenance'",
                con);

            DataTable dt3 = new DataTable();

            da3.Fill(dt3);

            lblMaintenanceCount.Text =
                dt3.Rows.Count.ToString();

            con.Close();
        }

        // LOAD EQUIPMENT DATA

        private void LoadData()
        {
            if (isLoading || Login.LoggedInRoleID != 1)
            {
                return;
            }

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            string search = txtSearchEquipment.Text.Trim();

            string category = cmbCategory.Text;

            string status = cmbStatus.Text;

            string query = @"
                SELECT
                    AssetID,
                    AssetCode,
                    EquipmentName,
                    CategoryName,
                    Model,
                    LocationName,
                    ConditionStatus,

                    CASE
                        WHEN AssetStatus = 'Borrowed'
                        AND AssetID IN
                        (
                            SELECT AssetID
                            FROM vw_OverdueBorrowings
                        )
                        THEN 'Overdue'

                        WHEN AssetStatus = 'Borrowed'
                        THEN 'Issued'

                        ELSE AssetStatus
                    END AS DisplayStatus

                FROM vw_AssetDetails

                WHERE
                    EquipmentName LIKE @search
                    OR AssetCode LIKE @search
                    OR Model LIKE @search
                    OR Brand LIKE @search
                    OR CAST(AssetID AS NVARCHAR) LIKE @search";

            // CATEGORY FILTER

            if (category != "All Categories" && category != "")
            {
                query = @"
                    SELECT
                        AssetID,
                        AssetCode,
                        EquipmentName,
                        CategoryName,
                        Model,
                        LocationName,
                        ConditionStatus,

                        CASE
                            WHEN AssetStatus = 'Borrowed'
                            AND AssetID IN
                            (
                                SELECT AssetID
                                FROM vw_OverdueBorrowings
                            )
                            THEN 'Overdue'

                            WHEN AssetStatus = 'Borrowed'
                            THEN 'Issued'

                            ELSE AssetStatus
                        END AS DisplayStatus

                    FROM vw_AssetDetails

                    WHERE
                    (
                        EquipmentName LIKE @search
                        OR AssetCode LIKE @search
                        OR Model LIKE @search
                        OR Brand LIKE @search
                        OR CAST(AssetID AS NVARCHAR) LIKE @search
                    )
                    AND CategoryName = @category";
            }

            // STATUS FILTER

            if (status == "Issued")
            {
                query += " AND AssetStatus = 'Borrowed'";
            }
            else if (status == "Overdue")
            {
                query += @"
                    AND AssetStatus = 'Borrowed'
                    AND AssetID IN
                    (
                        SELECT AssetID
                        FROM vw_OverdueBorrowings
                    )";
            }
            else if (status != "All Status" && status != "")
            {
                query += " AND AssetStatus = @status";
            }

            query += " ORDER BY AssetID DESC";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@search", "%" + search + "%");

            if (category != "All Categories" && category != "")
            {
                cmd.Parameters.AddWithValue("@category", category);
            }

            if (status != "All Status" &&
                status != "" &&
                status != "Issued" &&
                status != "Overdue")
            {
                cmd.Parameters.AddWithValue("@status", status);
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();

            da.Fill(dt);

            con.Close();

            equipmentDataGridView.AutoGenerateColumns = true;

            equipmentDataGridView.DataSource = dt;

            // COLUMN HEADERS

            equipmentDataGridView.Columns["AssetID"].Visible = false;

            equipmentDataGridView.Columns["AssetCode"].HeaderText =
                "Asset Code";

            equipmentDataGridView.Columns["EquipmentName"].HeaderText =
                "Equipment Name";

            equipmentDataGridView.Columns["CategoryName"].HeaderText =
                "Category";

            equipmentDataGridView.Columns["Model"].HeaderText =
                "Model";

            equipmentDataGridView.Columns["LocationName"].HeaderText =
                "Location";

            equipmentDataGridView.Columns["ConditionStatus"].HeaderText =
                "Condition";

            equipmentDataGridView.Columns["DisplayStatus"].HeaderText =
                "Status";

            // COLUMN WIDTH

            equipmentDataGridView.Columns["AssetCode"].FillWeight = 85;

            equipmentDataGridView.Columns["EquipmentName"].FillWeight = 140;

            equipmentDataGridView.Columns["CategoryName"].FillWeight = 110;

            equipmentDataGridView.Columns["Model"].FillWeight = 100;

            equipmentDataGridView.Columns["LocationName"].FillWeight = 130;

            equipmentDataGridView.Columns["ConditionStatus"].FillWeight = 85;

            equipmentDataGridView.Columns["DisplayStatus"].FillWeight = 110;

            foreach (DataGridViewColumn column in equipmentDataGridView.Columns)
            {
                column.SortMode =
                    DataGridViewColumnSortMode.NotSortable;
            }

            equipmentDataGridView.ClearSelection();

            btnViewDetails.Enabled = false;
        }

        // SEARCH EQUIPMENT

        private void txtSearchEquipment_TextChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        // CATEGORY FILTER

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        // STATUS FILTER

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        // REFRESH

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 1)
            {
                return;
            }

            isLoading = true;

            txtSearchEquipment.Clear();

            LoadCategories();

            cmbStatus.SelectedIndex = 0;

            isLoading = false;

            LoadCounts();

            LoadData();
        }

        // SELECT EQUIPMENT

        private void equipmentDataGridView_SelectionChanged(
            object sender, EventArgs e)
        {
            btnViewDetails.Enabled =
                equipmentDataGridView.SelectedRows.Count > 0 &&
                Login.LoggedInRoleID == 1;
        }

        // VIEW EQUIPMENT DETAILS

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 1)
            {
                MessageBox.Show("Access denied.");

                return;
            }

            if (equipmentDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an equipment first.");

                return;
            }

            int assetID = Convert.ToInt32(
                equipmentDataGridView.SelectedRows[0]
                .Cells["AssetID"].Value);

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM vw_AssetDetails WHERE AssetID = @assetID",
                con);

            cmd.Parameters.AddWithValue("@assetID", assetID);

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();

            da.Fill(dt);

            con.Close();

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Equipment information not found.");

                return;
            }

            DataRow row = dt.Rows[0];

            string purchaseDate = "Not available";

            string purchasePrice = "Not available";

            if (row["PurchaseDate"] != DBNull.Value)
            {
                purchaseDate = Convert.ToDateTime(row["PurchaseDate"])
                    .ToString("dd MMM yyyy");
            }

            if (row["PurchasePrice"] != DBNull.Value)
            {
                purchasePrice = Convert.ToDecimal(row["PurchasePrice"])
                    .ToString("N2") + " BDT";
            }

            string assetStatus = row["AssetStatus"].ToString();

            if (assetStatus == "Borrowed")
            {
                assetStatus = "Issued";

                SqlConnection con2 = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

                con2.Open();

                SqlCommand overdueCheck = new SqlCommand(
                    "SELECT * FROM vw_OverdueBorrowings WHERE AssetID = @assetID",
                    con2);

                overdueCheck.Parameters.AddWithValue("@assetID", assetID);

                SqlDataAdapter da2 = new SqlDataAdapter(overdueCheck);

                DataTable dt2 = new DataTable();

                da2.Fill(dt2);

                con2.Close();

                if (dt2.Rows.Count > 0)
                {
                    assetStatus = "Overdue";
                }
            }

            MessageBox.Show(
                "Asset ID: " + row["AssetID"] + "\n\n" +
                "Asset Code: " + row["AssetCode"] + "\n\n" +
                "Equipment Name: " + row["EquipmentName"] + "\n\n" +
                "Category: " + row["CategoryName"] + "\n\n" +
                "Brand: " + row["Brand"] + "\n\n" +
                "Model: " + row["Model"] + "\n\n" +
                "Serial Number: " + row["SerialNumber"] + "\n\n" +
                "Location: " + row["LocationName"] + "\n\n" +
                "Room Number: " + row["RoomNumber"] + "\n\n" +
                "Purchase Date: " + purchaseDate + "\n\n" +
                "Purchase Price: " + purchasePrice + "\n\n" +
                "Condition: " + row["ConditionStatus"] + "\n\n" +
                "Status: " + assetStatus,
                "Equipment Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // BACK TO ADMIN DASHBOARD

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminDashboard adminDashboardForm = new AdminDashboard();

            adminDashboardForm.Show();

            this.Hide();
        }

        // DESIGNER EVENTS

        private void EquipmentHeaderPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelIssuedEquipment_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
