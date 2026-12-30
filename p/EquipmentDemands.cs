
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
    public partial class EquipmentDemands : Form
    {
        public EquipmentDemands()
        {
            InitializeComponent();

            txtSearchDemand.TextChanged += txtSearchDemand_TextChanged;

            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;

            btnRefresh.Click += btnRefresh_Click;

            button1.Click += btnViewDetails_Click;

            btnApprove.Click += btnApprove_Click;

            equipmentDemandsDataGridView.SelectionChanged +=
                equipmentDemandsDataGridView_SelectionChanged;
        }

        // FORM LOAD

        private void EquipmentDemands_Load(object sender, EventArgs e)
        {
            this.Text = "AssetFlow - Equipment Demands";

            if (Login.LoggedInRoleID != 1)
            {
                MessageBox.Show("Access denied.");

                EquipmentDemandsContentPanel.Enabled = false;

                return;
            }

            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbStatus.Items.Clear();

            cmbStatus.Items.Add("All Status");
            cmbStatus.Items.Add("Pending");
            cmbStatus.Items.Add("Under Review");
            cmbStatus.Items.Add("Approved");
            cmbStatus.Items.Add("Rejected");
            cmbStatus.Items.Add("Partially Fulfilled");
            cmbStatus.Items.Add("Fulfilled");
            cmbStatus.Items.Add("Cancelled");

            cmbStatus.SelectedIndex = 0;

            LoadCounts();

            LoadData();
        }

        // LOAD SUMMARY COUNTS

        private void LoadCounts()
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            SqlDataAdapter da1 = new SqlDataAdapter(
                "SELECT * FROM ProcurementDemands WHERE ProcurementStatus = 'Pending'",
                con);

            DataTable dt1 = new DataTable();

            da1.Fill(dt1);

            lblPendingDemandsCount.Text = dt1.Rows.Count.ToString();

            SqlDataAdapter da2 = new SqlDataAdapter(
                "SELECT * FROM ProcurementDemands WHERE ProcurementStatus = 'Approved'",
                con);

            DataTable dt2 = new DataTable();

            da2.Fill(dt2);

            lblApprovedDemandsCount.Text = dt2.Rows.Count.ToString();

            SqlDataAdapter da3 = new SqlDataAdapter(
                "SELECT * FROM ProcurementDemands WHERE ProcurementStatus = 'Rejected'",
                con);

            DataTable dt3 = new DataTable();

            da3.Fill(dt3);

            lblRejectedDemandsCount.Text = dt3.Rows.Count.ToString();

            con.Close();
        }

        // LOAD DEMAND DATA

        private void LoadData()
        {
            if (Login.LoggedInRoleID != 1)
            {
                return;
            }

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            string search = txtSearchDemand.Text.Trim();

            string status = cmbStatus.Text;

            string query = @"
                SELECT
                    ProcurementID,
                    EquipmentName,
                    CategoryName,
                    EquipmentModel,
                    RequestedByName,
                    RequiredQuantity,
                    SubmittedAt,
                    ProcurementStatus
                FROM vw_ProcurementDemands
                WHERE
                (
                    EquipmentName LIKE @search
                    OR EquipmentModel LIKE @search
                    OR RequestedByName LIKE @search
                    OR CAST(ProcurementID AS NVARCHAR(20)) LIKE @search
                )";

            if (status != "All Status" && status != "")
            {
                query = query + " AND ProcurementStatus = @status";
            }

            query = query + " ORDER BY ProcurementID DESC";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@search", "%" + search + "%");

            if (status != "All Status" && status != "")
            {
                cmd.Parameters.AddWithValue("@status", status);
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();

            da.Fill(dt);

            equipmentDemandsDataGridView.DataSource = dt;

            // COLUMN HEADERS

            equipmentDemandsDataGridView.Columns["ProcurementID"].HeaderText =
                "Demand ID";

            equipmentDemandsDataGridView.Columns["EquipmentName"].HeaderText =
                "Equipment Name";

            equipmentDemandsDataGridView.Columns["CategoryName"].HeaderText =
                "Category";

            equipmentDemandsDataGridView.Columns["EquipmentModel"].HeaderText =
                "Model";

            equipmentDemandsDataGridView.Columns["RequestedByName"].HeaderText =
                "Requested By";

            equipmentDemandsDataGridView.Columns["RequiredQuantity"].HeaderText =
                "Quantity";

            equipmentDemandsDataGridView.Columns["SubmittedAt"].HeaderText =
                "Request Date";

            equipmentDemandsDataGridView.Columns["ProcurementStatus"].HeaderText =
                "Status";

            equipmentDemandsDataGridView.Columns["SubmittedAt"]
                .DefaultCellStyle.Format = "dd MMM yyyy";

            equipmentDemandsDataGridView.ReadOnly = true;

            equipmentDemandsDataGridView.MultiSelect = false;

            equipmentDemandsDataGridView.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            foreach (DataGridViewColumn column in equipmentDemandsDataGridView.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            con.Close();

            equipmentDemandsDataGridView.ClearSelection();

            UpdateButtons();
        }

        // SEARCH

        private void txtSearchDemand_TextChanged(object sender, EventArgs e)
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
            txtSearchDemand.Clear();

            cmbStatus.SelectedIndex = 0;

            LoadData();

            LoadCounts();
        }

        // UPDATE BUTTONS

        private void UpdateButtons()
        {
            button1.Enabled = false;

            btnApprove.Enabled = false;

            btnReject.Enabled = false;

            if (equipmentDemandsDataGridView.SelectedRows.Count == 0)
            {
                return;
            }

            button1.Enabled = true;

            string status = equipmentDemandsDataGridView.SelectedRows[0]
                .Cells["ProcurementStatus"].Value.ToString();

            if (status == "Pending" || status == "Under Review")
            {
                btnApprove.Enabled = true;

                btnReject.Enabled = true;
            }
        }

        // SELECT ROW

        private void equipmentDemandsDataGridView_SelectionChanged(
            object sender, EventArgs e)
        {
            UpdateButtons();
        }

        // VIEW DETAILS

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (equipmentDemandsDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a demand.");

                return;
            }

            int demandID = Convert.ToInt32(
                equipmentDemandsDataGridView.SelectedRows[0]
                .Cells["ProcurementID"].Value);

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM vw_ProcurementDemands WHERE ProcurementID = @id",
                con);

            cmd.Parameters.AddWithValue("@id", demandID);

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();

            da.Fill(dt);

            con.Close();

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                MessageBox.Show(
                    "Demand ID: " + row["ProcurementID"] + "\n\n" +
                    "Equipment Name: " + row["EquipmentName"] + "\n\n" +
                    "Category: " + row["CategoryName"] + "\n\n" +
                    "Model: " + row["EquipmentModel"] + "\n\n" +
                    "Requested By: " + row["RequestedByName"] + "\n\n" +
                    "Required Quantity: " + row["RequiredQuantity"] + "\n\n" +
                    "Status: " + row["ProcurementStatus"],
                    "Demand Details",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        // APPROVE

        private void btnApprove_Click(object sender, EventArgs e)
        {
            UpdateDemandStatus("Approved");
        }

        // REJECT

        private void button2_Click(object sender, EventArgs e)
        {
            UpdateDemandStatus("Rejected");
        }

        // UPDATE DEMAND STATUS

        private void UpdateDemandStatus(string newStatus)
        {
            if (equipmentDemandsDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a demand.");

                return;
            }

            int demandID = Convert.ToInt32(
                equipmentDemandsDataGridView.SelectedRows[0]
                .Cells["ProcurementID"].Value);

            string status = equipmentDemandsDataGridView.SelectedRows[0]
                .Cells["ProcurementStatus"].Value.ToString();

            if (status != "Pending" && status != "Under Review")
            {
                MessageBox.Show("This demand has already been reviewed.");

                return;
            }

            string action = newStatus == "Approved" ? "approve" : "reject";

            DialogResult result = MessageBox.Show(
                "Are you sure you want to " + action + " this demand?",
                "Confirm Action",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "UPDATE ProcurementDemands SET ProcurementStatus = @status, ReviewedBy = @adminID, ReviewedAt = GETDATE() WHERE ProcurementID = @id",
                con);

            cmd.Parameters.AddWithValue("@status", newStatus);

            cmd.Parameters.AddWithValue("@adminID", Login.LoggedInUserID);

            cmd.Parameters.AddWithValue("@id", demandID);

            int rows = cmd.ExecuteNonQuery();

            con.Close();

            if (rows > 0)
            {
                MessageBox.Show(
                    "Demand " + newStatus + " successfully.");

                LoadCounts();

                LoadData();
            }
            else
            {
                MessageBox.Show("No demand was updated.");
            }
        }

        // BACK BUTTON - ORIGINAL DESIGNER EVENT NAME

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            AdminDashboard adminDashboardForm = new AdminDashboard();

            adminDashboardForm.Show();

            this.Hide();
        }

        // OTHER DESIGNER EVENTS

        private void lblRejectedDemandsCount_Click(object sender, EventArgs e)
        {

        }
    }
}
