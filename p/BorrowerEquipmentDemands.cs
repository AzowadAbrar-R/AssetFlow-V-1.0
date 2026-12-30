
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace p
{
    public partial class BorrowerEquipmentDemands : Form
    {
        private string connectionString =
            "Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;" +
            "Initial Catalog=AssetFlowDB;" +
            "User ID=sa;Password=YOUR_SQL_PASSWORD;TrustServerCertificate=True;";

        private bool isLoading = false;

        public BorrowerEquipmentDemands()
        {
            InitializeComponent();

            // CONNECT BUTTON EVENTS

            btnRefreshDemands.Click += btnRefreshDemands_Click;

            btnViewDemandDetails.Click += btnViewDemandDetails_Click;

            btnBack.Click += btnBack_Click;

            // CONNECT SEARCH AND FILTER EVENTS

            txtSearchDemand.TextChanged += txtSearchDemand_TextChanged;

            cmbDemandType.SelectedIndexChanged +=
                cmbDemandType_SelectedIndexChanged;

            cmbDemandStatus.SelectedIndexChanged +=
                cmbDemandStatus_SelectedIndexChanged;

            // CONNECT GRID EVENT

            borrowerDemandsDataGridView.SelectionChanged +=
                borrowerDemandsDataGridView_SelectionChanged;
        }

        //
        // FORM LOAD
        //

        private void BorrowerEquipmentDemands_Load(
            object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 3)
            {
                MessageBox.Show("Access denied.");

                BorrowerDemandsContentPanel.Enabled = false;

                return;
            }

            isLoading = true;

            // DEFAULT FILTERS

            cmbDemandType.SelectedIndex = 0;

            cmbDemandStatus.SelectedIndex = 0;

            // DATAGRIDVIEW SETTINGS

            borrowerDemandsDataGridView.AutoGenerateColumns = true;

            borrowerDemandsDataGridView.ReadOnly = true;

            borrowerDemandsDataGridView.MultiSelect = false;

            borrowerDemandsDataGridView.AllowUserToAddRows = false;

            borrowerDemandsDataGridView.AllowUserToDeleteRows = false;

            borrowerDemandsDataGridView.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            borrowerDemandsDataGridView.RowHeadersVisible = false;

            borrowerDemandsDataGridView.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            borrowerDemandsDataGridView.EnableHeadersVisualStyles = false;

            borrowerDemandsDataGridView.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(40, 52, 77);

            borrowerDemandsDataGridView.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            borrowerDemandsDataGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(40, 52, 77);

            borrowerDemandsDataGridView.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Color.White;

            borrowerDemandsDataGridView.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(36, 90, 154);

            borrowerDemandsDataGridView.DefaultCellStyle.SelectionForeColor =
                Color.White;

            isLoading = false;

            LoadSummary();

            LoadDemands();

            UpdateButtons();
        }

        //
        // LOAD SUMMARY CARDS
        //

        private void LoadSummary()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"
                    SELECT

                        COUNT(*) AS TotalDemands,

                        SUM(CASE
                            WHEN DemandStatus IN
                            ('Submitted', 'Under Review')
                            THEN 1 ELSE 0
                        END) AS PendingDemands,

                        SUM(CASE
                            WHEN DemandStatus = 'Approved'
                            THEN 1 ELSE 0
                        END) AS ApprovedDemands,

                        SUM(CASE
                            WHEN DemandStatus = 'Rejected'
                            THEN 1 ELSE 0
                        END) AS RejectedDemands

                    FROM EquipmentDemands

                    WHERE BorrowerID = @borrowerID;
                    ";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@borrowerID", Login.LoggedInUserID);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblTotalDemandsCount.Text =
                            reader["TotalDemands"].ToString();

                        lblPendingDemandsCount.Text =
                            reader["PendingDemands"] == DBNull.Value
                            ? "0"
                            : reader["PendingDemands"].ToString();

                        lblApprovedDemandsCount.Text =
                            reader["ApprovedDemands"] == DBNull.Value
                            ? "0"
                            : reader["ApprovedDemands"].ToString();

                        lblRejectedDemandsCount.Text =
                            reader["RejectedDemands"] == DBNull.Value
                            ? "0"
                            : reader["RejectedDemands"].ToString();
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load demand summary.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // LOAD BORROWER DEMANDS
        //

        private void LoadDemands()
        {
            if (isLoading || Login.LoggedInRoleID != 3)
                return;

            try
            {
                isLoading = true;

                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"
                    SELECT

                        D.DemandID,

                        D.DemandType,

                        D.EquipmentName,

                        C.CategoryName,

                        D.EquipmentModel,

                        D.RequiredQuantity,

                        D.DemandReason,

                        D.DemandDate,

                        D.DemandStatus,

                        D.ReviewedAt,

                        D.ReviewRemarks

                    FROM EquipmentDemands D

                    INNER JOIN Categories C
                        ON D.CategoryID = C.CategoryID

                    WHERE D.BorrowerID = @borrowerID

                    AND
                    (
                        CAST(D.DemandID AS NVARCHAR(20)) LIKE @search

                        OR D.EquipmentName LIKE @search

                        OR ISNULL(D.EquipmentModel, '') LIKE @search

                        OR ISNULL(D.DemandReason, '') LIKE @search
                    )
                    ";

                    // DEMAND TYPE FILTER

                    if (cmbDemandType.Text != "All Types")
                    {
                        query += " AND D.DemandType = @demandType";
                    }

                    // DEMAND STATUS FILTER

                    if (cmbDemandStatus.Text != "All Status")
                    {
                        query += " AND D.DemandStatus = @status";
                    }

                    query += " ORDER BY D.DemandDate DESC, D.DemandID DESC";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@borrowerID", Login.LoggedInUserID);

                    cmd.Parameters.AddWithValue(
                        "@search",
                        "%" + txtSearchDemand.Text.Trim() + "%");

                    if (cmbDemandType.Text != "All Types")
                    {
                        cmd.Parameters.AddWithValue(
                            "@demandType", cmbDemandType.Text);
                    }

                    if (cmbDemandStatus.Text != "All Status")
                    {
                        cmd.Parameters.AddWithValue(
                            "@status", cmbDemandStatus.Text);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    // BIND DATAGRIDVIEW

                    borrowerDemandsDataGridView.DataSource = null;

                    borrowerDemandsDataGridView.DataSource = dt;

                    // COLUMN HEADERS

                    borrowerDemandsDataGridView.Columns["DemandID"]
                        .HeaderText = "Demand ID";

                    borrowerDemandsDataGridView.Columns["DemandType"]
                        .HeaderText = "Demand Type";

                    borrowerDemandsDataGridView.Columns["EquipmentName"]
                        .HeaderText = "Equipment";

                    borrowerDemandsDataGridView.Columns["CategoryName"]
                        .HeaderText = "Category";

                    borrowerDemandsDataGridView.Columns["EquipmentModel"]
                        .HeaderText = "Model";

                    borrowerDemandsDataGridView.Columns["RequiredQuantity"]
                        .HeaderText = "Required Quantity";

                    borrowerDemandsDataGridView.Columns["DemandReason"]
                        .HeaderText = "Demand Reason";

                    borrowerDemandsDataGridView.Columns["DemandDate"]
                        .HeaderText = "Demand Date";

                    borrowerDemandsDataGridView.Columns["DemandStatus"]
                        .HeaderText = "Status";

                    borrowerDemandsDataGridView.Columns["ReviewedAt"]
                        .HeaderText = "Reviewed Date";

                    borrowerDemandsDataGridView.Columns["ReviewRemarks"]
                        .HeaderText = "Review Remarks";

                    // DATE FORMAT

                    borrowerDemandsDataGridView.Columns["DemandDate"]
                        .DefaultCellStyle.Format = "dd MMM yyyy";

                    borrowerDemandsDataGridView.Columns["ReviewedAt"]
                        .DefaultCellStyle.Format = "dd MMM yyyy";

                    // COLUMN WIDTH

                    borrowerDemandsDataGridView.Columns["DemandID"].FillWeight = 65;

                    borrowerDemandsDataGridView.Columns["DemandType"].FillWeight = 105;

                    borrowerDemandsDataGridView.Columns["EquipmentName"].FillWeight = 110;

                    borrowerDemandsDataGridView.Columns["CategoryName"].FillWeight = 90;

                    borrowerDemandsDataGridView.Columns["EquipmentModel"].FillWeight = 90;

                    borrowerDemandsDataGridView.Columns["RequiredQuantity"].FillWeight = 85;

                    borrowerDemandsDataGridView.Columns["DemandReason"].FillWeight = 130;

                    borrowerDemandsDataGridView.Columns["DemandDate"].FillWeight = 90;

                    borrowerDemandsDataGridView.Columns["DemandStatus"].FillWeight = 90;

                    // SELECT FIRST ROW

                    if (borrowerDemandsDataGridView.Rows.Count > 0)
                    {
                        borrowerDemandsDataGridView.ClearSelection();

                        borrowerDemandsDataGridView.Rows[0].Selected = true;

                        borrowerDemandsDataGridView.CurrentCell =
                            borrowerDemandsDataGridView.Rows[0]
                            .Cells["DemandID"];
                    }
                    else
                    {
                        borrowerDemandsDataGridView.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load equipment demands.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isLoading = false;

                UpdateButtons();
            }
        }

        //
        // SEARCH DEMANDS
        //

        private void txtSearchDemand_TextChanged(
            object sender, EventArgs e)
        {
            LoadDemands();
        }

        //
        // DEMAND TYPE FILTER
        //

        private void cmbDemandType_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadDemands();
        }

        //
        // DEMAND STATUS FILTER
        //

        private void cmbDemandStatus_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadDemands();
        }

        //
        // REFRESH DEMANDS
        //

        private void btnRefreshDemands_Click(
            object sender, EventArgs e)
        {
            isLoading = true;

            txtSearchDemand.Clear();

            cmbDemandType.SelectedIndex = 0;

            cmbDemandStatus.SelectedIndex = 0;

            isLoading = false;

            LoadSummary();

            LoadDemands();
        }

        //
        // GET SELECTED DEMAND
        //

        private DataRow GetSelectedDemand()
        {
            if (borrowerDemandsDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please select a demand first.");

                return null;
            }

            DataRowView row =
                borrowerDemandsDataGridView.CurrentRow.DataBoundItem
                as DataRowView;

            if (row == null)
            {
                MessageBox.Show("Unable to read selected demand.");

                return null;
            }

            return row.Row;
        }

        //
        // UPDATE BUTTONS
        //

        private void UpdateButtons()
        {
            btnViewDemandDetails.Enabled =
                borrowerDemandsDataGridView.CurrentRow != null;

            btnNewDemand.Enabled =
                Login.LoggedInRoleID == 3;
        }

        private void borrowerDemandsDataGridView_SelectionChanged(
            object sender, EventArgs e)
        {
            UpdateButtons();
        }

        //
        // VIEW DEMAND DETAILS
        //

        private void btnViewDemandDetails_Click(
            object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 3)
            {
                MessageBox.Show("Access denied.");
                return;
            }

            DataRow row = GetSelectedDemand();

            if (row == null)
                return;

            StringBuilder details = new StringBuilder();

            details.AppendLine("EQUIPMENT DEMAND DETAILS");

            details.AppendLine("------------------------------");

            details.AppendLine(
                "Demand ID: " + row["DemandID"]);

            details.AppendLine(
                "Demand Type: " + row["DemandType"]);

            details.AppendLine(
                "Equipment: " + row["EquipmentName"]);

            details.AppendLine(
                "Category: " + row["CategoryName"]);

            details.AppendLine(
                "Model: " +
                (row["EquipmentModel"] == DBNull.Value
                ? "Not Specified"
                : row["EquipmentModel"].ToString()));

            details.AppendLine(
                "Required Quantity: " + row["RequiredQuantity"]);

            details.AppendLine();

            details.AppendLine("DEMAND INFORMATION");

            details.AppendLine("------------------------------");

            details.AppendLine(
                "Demand Date: " +
                Convert.ToDateTime(row["DemandDate"])
                .ToString("dd MMM yyyy"));

            details.AppendLine(
                "Status: " + row["DemandStatus"]);

            details.AppendLine();

            details.AppendLine("DEMAND REASON");

            details.AppendLine("------------------------------");

            details.AppendLine(
                row["DemandReason"].ToString());

            details.AppendLine();

            details.AppendLine("REVIEW INFORMATION");

            details.AppendLine("------------------------------");

            details.AppendLine(
                "Reviewed Date: " +
                (row["ReviewedAt"] == DBNull.Value
                ? "Not Reviewed Yet"
                : Convert.ToDateTime(row["ReviewedAt"])
                .ToString("dd MMM yyyy")));

            details.AppendLine(
                "Review Remarks: " +
                (row["ReviewRemarks"] == DBNull.Value
                ? "No Remarks"
                : row["ReviewRemarks"].ToString()));

            MessageBox.Show(
                details.ToString(),
                "Demand Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        //
        // OPEN NEW DEMAND FORM
        //

        private void btnNewDemand_Click(
            object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 3)
            {
                MessageBox.Show("Access denied.");
                return;
            }

            SubmitEquipmentDemand form =
                new SubmitEquipmentDemand();

            form.Show();

            this.Hide();
        }

        //
        // BACK TO BORROWER DASHBOARD
        //

        private void btnBack_Click(object sender, EventArgs e)
        {
            BorrowerDashboard dashboard =
                new BorrowerDashboard();

            dashboard.Show();

            this.Hide();
        }
    }
}
