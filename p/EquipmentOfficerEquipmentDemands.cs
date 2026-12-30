
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace p
{
    public partial class EquipmentOfficerEquipmentDemands : Form
    {
        string connectionString = "Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;";

        private bool isLoading = false;

        public EquipmentOfficerEquipmentDemands()
        {
            InitializeComponent();

            // CONNECT BUTTON EVENTS

            btnRefreshDemands.Click -= btnRefreshDemands_Click;
            btnRefreshDemands.Click += btnRefreshDemands_Click;

            btnViewDemandDetails.Click -= btnViewDemandDetails_Click;
            btnViewDemandDetails.Click += btnViewDemandDetails_Click;

            btnCheckAvailability.Click -= btnCheckAvailability_Click;
            btnCheckAvailability.Click += btnCheckAvailability_Click;

            btnNotifyBorrower.Click -= btnNotifyBorrower_Click;
            btnNotifyBorrower.Click += btnNotifyBorrower_Click;

            btnCreateProcurementDemand.Click -= btnCreateProcurementDemand_Click;
            btnCreateProcurementDemand.Click += btnCreateProcurementDemand_Click;

            // CONNECT DATAGRIDVIEW EVENTS

            officerDemandsDataGridView.SelectionChanged -=
                officerDemandsDataGridView_SelectionChanged;

            officerDemandsDataGridView.SelectionChanged +=
                officerDemandsDataGridView_SelectionChanged;

            // SET BUTTON CURSOR

            btnBack.Cursor = Cursors.Hand;
            btnRefreshDemands.Cursor = Cursors.Hand;
            btnViewDemandDetails.Cursor = Cursors.Hand;
            btnCheckAvailability.Cursor = Cursors.Hand;
            btnNotifyBorrower.Cursor = Cursors.Hand;
            btnCreateProcurementDemand.Cursor = Cursors.Hand;
        }

        //
        // FORM LOAD
        //

        private void EquipmentOfficerEquipmentDemands_Load(
            object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 2)
            {
                MessageBox.Show("Access denied.");

                OfficerDemandsContentPanel.Enabled = false;

                return;
            }

            isLoading = true;

            cmbDemandType.SelectedIndex = 0;
            cmbDemandStatus.SelectedIndex = 0;

            officerDemandsDataGridView.AutoGenerateColumns = true;
            officerDemandsDataGridView.ReadOnly = true;
            officerDemandsDataGridView.MultiSelect = false;

            officerDemandsDataGridView.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            officerDemandsDataGridView.AllowUserToAddRows = false;
            officerDemandsDataGridView.AllowUserToDeleteRows = false;

            officerDemandsDataGridView.RowHeadersVisible = false;

            officerDemandsDataGridView.EnableHeadersVisualStyles = false;

            officerDemandsDataGridView.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(40, 52, 77);

            officerDemandsDataGridView.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            officerDemandsDataGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(40, 52, 77);

            officerDemandsDataGridView.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Color.White;

            officerDemandsDataGridView.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(36, 90, 154);

            officerDemandsDataGridView.DefaultCellStyle.SelectionForeColor =
                Color.White;

            officerDemandsDataGridView.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            isLoading = false;

            LoadCounts();

            LoadData();

            UpdateButtons();
        }

        //
        // LOAD DEMAND SUMMARY
        //

        private void LoadCounts()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    string query =
                        "SELECT " +

                        "COUNT(*) AS TotalDemands, " +

                        "SUM(CASE WHEN DemandStatus = 'Submitted' " +
                        "THEN 1 ELSE 0 END) AS PendingDemands, " +

                        "SUM(CASE WHEN DemandStatus = 'Under Review' " +
                        "THEN 1 ELSE 0 END) AS AvailabilityChecked, " +

                        "(SELECT COUNT(DISTINCT DemandID) " +
                        "FROM ProcurementDemands " +
                        "WHERE ProcurementStatus <> 'Cancelled' " +
                        "AND DemandID IS NOT NULL) AS ProcurementDemands " +

                        "FROM EquipmentDemands";

                    SqlCommand cmd = new SqlCommand(query, con);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblTotalDemandsCount.Text =
                            Convert.ToString(reader["TotalDemands"]);

                        lblPendingDemandsCount.Text =
                            Convert.ToString(reader["PendingDemands"]);

                        lblAvailabilityCheckedCount.Text =
                            Convert.ToString(reader["AvailabilityChecked"]);

                        lblProcurementDemandsCount.Text =
                            Convert.ToString(reader["ProcurementDemands"]);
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
        // LOAD EQUIPMENT DEMANDS
        //

        private void LoadData()
        {
            if (isLoading || Login.LoggedInRoleID != 2)
            {
                return;
            }

            try
            {
                isLoading = true;

                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    string query =
                        "SELECT * FROM " +

                        "(SELECT " +

                        "D.DemandID, " +
                        "D.BorrowerID, " +

                        "U.FullName AS BorrowerName, " +

                        "CASE " +
                        "WHEN D.DemandType = 'Existing Equipment' " +
                        "THEN 'Unavailable Equipment' " +
                        "ELSE D.DemandType END AS DemandType, " +

                        "D.EquipmentID, " +
                        "D.EquipmentName, " +
                        "D.CategoryID, " +
                        "D.EquipmentModel, " +
                        "D.RequiredQuantity, " +
                        "D.DemandReason, " +
                        "D.DemandDate, " +

                        "CASE " +

                        "WHEN EXISTS " +
                        "(SELECT 1 FROM ProcurementDemands P " +
                        "WHERE P.DemandID = D.DemandID " +
                        "AND P.ProcurementStatus <> 'Cancelled') " +

                        "THEN 'Referred for Procurement' " +

                        "WHEN D.DemandStatus = 'Submitted' " +
                        "THEN 'Pending' " +

                        "WHEN D.DemandStatus = 'Under Review' " +
                        "AND D.ReviewRemarks LIKE 'Borrower notified:%' " +
                        "THEN 'Borrower Notified' " +

                        "WHEN D.DemandStatus = 'Under Review' " +
                        "THEN 'Availability Checked' " +

                        "ELSE D.DemandStatus END AS DemandStatus, " +

                        "D.ReviewedBy, " +
                        "D.ReviewedAt, " +
                        "D.ReviewRemarks " +

                        "FROM EquipmentDemands D " +

                        "INNER JOIN Users U " +
                        "ON D.BorrowerID = U.UserID) AS DemandList " +

                        "WHERE " +

                        "(CAST(DemandID AS NVARCHAR(20)) LIKE @search " +
                        "OR BorrowerName LIKE @search " +
                        "OR EquipmentName LIKE @search " +
                        "OR DemandReason LIKE @search)";

                    if (cmbDemandType.Text != "All Types")
                    {
                        query += " AND DemandType = @demandType";
                    }

                    if (cmbDemandStatus.Text != "All Status")
                    {
                        query += " AND DemandStatus = @status";
                    }

                    query +=
                        " ORDER BY DemandDate DESC, DemandID DESC";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@search",
                        "%" + txtSearchDemand.Text.Trim() + "%");

                    if (cmbDemandType.Text != "All Types")
                    {
                        cmd.Parameters.AddWithValue(
                            "@demandType",
                            cmbDemandType.Text);
                    }

                    if (cmbDemandStatus.Text != "All Status")
                    {
                        cmd.Parameters.AddWithValue(
                            "@status",
                            cmbDemandStatus.Text);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    officerDemandsDataGridView.DataSource = null;

                    officerDemandsDataGridView.DataSource = dt;

                    // SET COLUMN HEADERS

                    officerDemandsDataGridView.Columns["DemandID"].HeaderText =
                        "Demand ID";

                    officerDemandsDataGridView.Columns["BorrowerName"].HeaderText =
                        "Borrower";

                    officerDemandsDataGridView.Columns["DemandType"].HeaderText =
                        "Demand Type";

                    officerDemandsDataGridView.Columns["EquipmentName"].HeaderText =
                        "Equipment";

                    officerDemandsDataGridView.Columns["EquipmentModel"].HeaderText =
                        "Model";

                    officerDemandsDataGridView.Columns["RequiredQuantity"].HeaderText =
                        "Required Quantity";

                    officerDemandsDataGridView.Columns["DemandReason"].HeaderText =
                        "Demand Reason";

                    officerDemandsDataGridView.Columns["DemandDate"].HeaderText =
                        "Demand Date";

                    officerDemandsDataGridView.Columns["DemandStatus"].HeaderText =
                        "Status";

                    // SET DATE FORMAT

                    officerDemandsDataGridView.Columns["DemandDate"]
                        .DefaultCellStyle.Format = "dd MMM yyyy";

                    // HIDE UNNECESSARY COLUMNS

                    officerDemandsDataGridView.Columns["BorrowerID"].Visible =
                        false;

                    officerDemandsDataGridView.Columns["EquipmentID"].Visible =
                        false;

                    officerDemandsDataGridView.Columns["CategoryID"].Visible =
                        false;

                    officerDemandsDataGridView.Columns["ReviewedBy"].Visible =
                        false;

                    officerDemandsDataGridView.Columns["ReviewedAt"].Visible =
                        false;

                    officerDemandsDataGridView.Columns["ReviewRemarks"].Visible =
                        false;

                    // SET COLUMN WIDTH

                    officerDemandsDataGridView.Columns["DemandID"].FillWeight = 55;

                    officerDemandsDataGridView.Columns["BorrowerName"].FillWeight = 90;

                    officerDemandsDataGridView.Columns["DemandType"].FillWeight = 105;

                    officerDemandsDataGridView.Columns["EquipmentName"].FillWeight = 100;

                    officerDemandsDataGridView.Columns["EquipmentModel"].FillWeight = 85;

                    officerDemandsDataGridView.Columns["RequiredQuantity"].FillWeight = 75;

                    officerDemandsDataGridView.Columns["DemandReason"].FillWeight = 110;

                    officerDemandsDataGridView.Columns["DemandDate"].FillWeight = 75;

                    officerDemandsDataGridView.Columns["DemandStatus"].FillWeight = 95;

                    // SELECT FIRST ROW

                    if (officerDemandsDataGridView.Rows.Count > 0)
                    {
                        officerDemandsDataGridView.ClearSelection();

                        officerDemandsDataGridView.Rows[0].Selected = true;

                        officerDemandsDataGridView.CurrentCell =
                            officerDemandsDataGridView.Rows[0]
                            .Cells["DemandID"];
                    }
                    else
                    {
                        officerDemandsDataGridView.ClearSelection();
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
        // SEARCH DEMAND
        //

        private void txtSearchDemand_TextChanged(
            object sender, EventArgs e)
        {
            LoadData();
        }

        //
        // FILTER DEMAND TYPE
        //

        private void cmbDemandType_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadData();
        }

        //
        // FILTER DEMAND STATUS
        //

        private void cmbDemandStatus_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadData();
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

            LoadCounts();

            LoadData();
        }

        //
        // GET SELECTED DEMAND
        //

        private DataRow GetSelectedDemand()
        {
            if (officerDemandsDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please select a demand first.");

                return null;
            }

            DataRowView row =
                officerDemandsDataGridView.CurrentRow.DataBoundItem
                as DataRowView;

            if (row == null)
            {
                MessageBox.Show("Unable to read selected demand.");

                return null;
            }

            return row.Row;
        }

        //
        // UPDATE BUTTON STATUS
        //

        private void UpdateButtons()
        {
            btnViewDemandDetails.Enabled = false;

            btnCheckAvailability.Enabled = false;

            btnNotifyBorrower.Enabled = false;

            btnCreateProcurementDemand.Enabled = false;

            if (isLoading)
            {
                return;
            }

            if (officerDemandsDataGridView.CurrentRow == null)
            {
                return;
            }

            DataRowView row =
                officerDemandsDataGridView.CurrentRow.DataBoundItem
                as DataRowView;

            if (row == null)
            {
                return;
            }

            string status =
                Convert.ToString(row["DemandStatus"]);

            btnViewDemandDetails.Enabled = true;

            if (status == "Pending")
            {
                btnCheckAvailability.Enabled = true;
            }
            else if (status == "Availability Checked")
            {
                btnNotifyBorrower.Enabled = true;

                btnCreateProcurementDemand.Enabled = true;
            }
            else if (status == "Borrower Notified")
            {
                btnCreateProcurementDemand.Enabled = true;
            }
        }

        private void officerDemandsDataGridView_SelectionChanged(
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
            DataRow row = GetSelectedDemand();

            if (row == null)
            {
                return;
            }

            string details =
                "Demand ID: " + row["DemandID"] + "\n\n" +

                "Borrower: " + row["BorrowerName"] + "\n\n" +

                "Demand Type: " + row["DemandType"] + "\n\n" +

                "Equipment: " + row["EquipmentName"] + "\n\n" +

                "Model: " + row["EquipmentModel"] + "\n\n" +

                "Required Quantity: " + row["RequiredQuantity"] + "\n\n" +

                "Demand Date: " +
                Convert.ToDateTime(row["DemandDate"])
                .ToString("dd MMM yyyy") + "\n\n" +

                "Reason: " + row["DemandReason"] + "\n\n" +

                "Status: " + row["DemandStatus"];

            if (row["ReviewedAt"] != DBNull.Value)
            {
                details +=
                    "\n\nReviewed At: " +
                    Convert.ToDateTime(row["ReviewedAt"])
                    .ToString("dd MMM yyyy");
            }

            if (row["ReviewRemarks"] != DBNull.Value)
            {
                details +=
                    "\n\nReview Remarks: " +
                    row["ReviewRemarks"];
            }

            MessageBox.Show(
                details,
                "Equipment Demand Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        //
        // CHECK EQUIPMENT AVAILABILITY
        //

        private void btnCheckAvailability_Click(
            object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 2)
            {
                MessageBox.Show("Access denied.");

                return;
            }

            DataRow row = GetSelectedDemand();

            if (row == null)
            {
                return;
            }

            int demandID = Convert.ToInt32(row["DemandID"]);

            int requiredQuantity =
                Convert.ToInt32(row["RequiredQuantity"]);

            if (Convert.ToString(row["DemandStatus"]) != "Pending")
            {
                MessageBox.Show("Only pending demands can be checked.");

                return;
            }

            int availableQuantity = 0;

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        if (row["EquipmentID"] != DBNull.Value)
                        {
                            int equipmentID =
                                Convert.ToInt32(row["EquipmentID"]);

                            SqlCommand check = new SqlCommand(
                                "SELECT COUNT(*) " +
                                "FROM Assets A " +
                                "WHERE A.EquipmentID = @equipmentID " +
                                "AND A.AssetStatus = 'Available' " +
                                "AND A.ConditionStatus = 'Good' " +
                                "AND NOT EXISTS " +
                                "(SELECT 1 FROM AssetReservations R " +
                                "WHERE R.AssetID = A.AssetID " +
                                "AND R.ReservationStatus = 'Active')",
                                con, transaction);

                            check.Parameters.AddWithValue(
                                "@equipmentID", equipmentID);

                            availableQuantity =
                                Convert.ToInt32(check.ExecuteScalar());
                        }

                        string remarks =
                            "Availability checked. Available quantity: " +
                            availableQuantity +
                            ". Required quantity: " +
                            requiredQuantity + ".";

                        SqlCommand update = new SqlCommand(
                            "UPDATE EquipmentDemands " +
                            "SET DemandStatus = 'Under Review', " +
                            "ReviewedBy = @reviewedBy, " +
                            "ReviewedAt = SYSDATETIME(), " +
                            "ReviewRemarks = @remarks " +
                            "WHERE DemandID = @demandID " +
                            "AND DemandStatus = 'Submitted'",
                            con, transaction);

                        update.Parameters.AddWithValue(
                            "@reviewedBy", Login.LoggedInUserID);

                        update.Parameters.AddWithValue(
                            "@remarks", remarks);

                        update.Parameters.AddWithValue(
                            "@demandID", demandID);

                        int affected = update.ExecuteNonQuery();

                        if (affected != 1)
                        {
                            throw new Exception(
                                "Demand could not be updated.");
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();

                        throw;
                    }
                }

                MessageBox.Show(
                    "Availability Check Completed!\n\n" +

                    "Equipment: " + row["EquipmentName"] + "\n\n" +

                    "Required Quantity: " + requiredQuantity + "\n\n" +

                    "Available Quantity: " + availableQuantity + "\n\n" +

                    (availableQuantity >= requiredQuantity
                    ? "Sufficient equipment is available."
                    : "Equipment is insufficient. Procurement may be required."),

                    "Availability Result",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadCounts();

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Availability Check Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // NOTIFY BORROWER
        //

        private void btnNotifyBorrower_Click(
            object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 2)
            {
                MessageBox.Show("Access denied.");

                return;
            }

            DataRow row = GetSelectedDemand();

            if (row == null)
            {
                return;
            }

            if (Convert.ToString(row["DemandStatus"]) != "Availability Checked")
            {
                MessageBox.Show(
                    "Please check availability before notifying the borrower.");

                return;
            }

            int demandID = Convert.ToInt32(row["DemandID"]);

            int borrowerID = Convert.ToInt32(row["BorrowerID"]);

            int requiredQuantity =
                Convert.ToInt32(row["RequiredQuantity"]);

            int availableQuantity = 0;

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        if (row["EquipmentID"] != DBNull.Value)
                        {
                            SqlCommand stock = new SqlCommand(
                                "SELECT COUNT(*) " +
                                "FROM Assets A " +
                                "WHERE A.EquipmentID = @equipmentID " +
                                "AND A.AssetStatus = 'Available' " +
                                "AND A.ConditionStatus = 'Good' " +
                                "AND NOT EXISTS " +
                                "(SELECT 1 FROM AssetReservations R " +
                                "WHERE R.AssetID = A.AssetID " +
                                "AND R.ReservationStatus = 'Active')",
                                con, transaction);

                            stock.Parameters.AddWithValue(
                                "@equipmentID",
                                Convert.ToInt32(row["EquipmentID"]));

                            availableQuantity =
                                Convert.ToInt32(stock.ExecuteScalar());
                        }

                        string title = "Equipment Demand Update";

                        string message =
                            "Your demand for " +
                            row["EquipmentName"] +
                            " has been reviewed.\n\n" +

                            "Required Quantity: " +
                            requiredQuantity + "\n" +

                            "Available Quantity: " +
                            availableQuantity + "\n\n" +

                            (availableQuantity >= requiredQuantity
                            ? "Sufficient equipment is available."
                            : "Available equipment is insufficient. Procurement may be required.");

                        SqlCommand notification = new SqlCommand(
                            "INSERT INTO Notifications " +
                            "(UserID, Title, Message) " +
                            "VALUES (@userID, @title, @message)",
                            con, transaction);

                        notification.Parameters.AddWithValue(
                            "@userID", borrowerID);

                        notification.Parameters.AddWithValue(
                            "@title", title);

                        notification.Parameters.AddWithValue(
                            "@message", message);

                        notification.ExecuteNonQuery();

                        SqlCommand update = new SqlCommand(
                            "UPDATE EquipmentDemands " +
                            "SET ReviewRemarks = @remarks " +
                            "WHERE DemandID = @demandID " +
                            "AND DemandStatus = 'Under Review'",
                            con, transaction);

                        update.Parameters.AddWithValue(
                            "@remarks",
                            "Borrower notified: " + message);

                        update.Parameters.AddWithValue(
                            "@demandID", demandID);

                        if (update.ExecuteNonQuery() != 1)
                        {
                            throw new Exception(
                                "Unable to update demand notification status.");
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();

                        throw;
                    }
                }

                MessageBox.Show(
                    "Borrower has been notified successfully.",
                    "Notification Sent",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadCounts();

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Notification Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // CREATE PROCUREMENT DEMAND
        //

        private void btnCreateProcurementDemand_Click(
            object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 2)
            {
                MessageBox.Show("Access denied.");

                return;
            }

            DataRow row = GetSelectedDemand();

            if (row == null)
            {
                return;
            }

            string status = Convert.ToString(row["DemandStatus"]);

            if (status != "Availability Checked" &&
                status != "Borrower Notified")
            {
                MessageBox.Show(
                    "Please check availability before creating procurement demand.");

                return;
            }

            int demandID = Convert.ToInt32(row["DemandID"]);

            int categoryID = Convert.ToInt32(row["CategoryID"]);

            int requiredQuantity =
                Convert.ToInt32(row["RequiredQuantity"]);

            object equipmentID = row["EquipmentID"];

            string equipmentName =
                Convert.ToString(row["EquipmentName"]);

            string equipmentModel =
                row["EquipmentModel"] == DBNull.Value
                ? "Not specified"
                : Convert.ToString(row["EquipmentModel"]);

            string demandType =
                Convert.ToString(row["DemandType"]);

            string procurementType =
                demandType == "Unavailable Equipment"
                ? "Additional Units"
                : "New Equipment";

            string demandReason =
                Convert.ToString(row["DemandReason"]);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to create a procurement demand?\n\n" +

                "Demand ID: " + demandID + "\n" +

                "Equipment: " + equipmentName + "\n" +

                "Required Quantity: " + requiredQuantity + "\n\n" +

                "Procurement Type: " + procurementType,

                "Confirm Procurement Demand",

                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        SqlCommand check = new SqlCommand(
                            "SELECT COUNT(*) " +
                            "FROM ProcurementDemands " +
                            "WHERE DemandID = @demandID " +
                            "AND ProcurementStatus <> 'Cancelled'",
                            con, transaction);

                        check.Parameters.AddWithValue(
                            "@demandID", demandID);

                        int existing =
                            Convert.ToInt32(check.ExecuteScalar());

                        if (existing > 0)
                        {
                            throw new Exception(
                                "Procurement demand already exists.");
                        }

                        SqlCommand insert = new SqlCommand(
                            "INSERT INTO ProcurementDemands " +
                            "(DemandID, RequestedBy, EquipmentID, " +
                            "EquipmentName, CategoryID, EquipmentModel, " +
                            "DemandType, RequiredQuantity, ApprovedQuantity, " +
                            "FulfilledQuantity, DemandReason, ProcurementStatus) " +

                            "VALUES " +
                            "(@demandID, @requestedBy, @equipmentID, " +
                            "@equipmentName, @categoryID, @equipmentModel, " +
                            "@demandType, @requiredQuantity, 0, 0, " +
                            "@demandReason, 'Pending')",
                            con, transaction);

                        insert.Parameters.AddWithValue(
                            "@demandID", demandID);

                        insert.Parameters.AddWithValue(
                            "@requestedBy", Login.LoggedInUserID);

                        insert.Parameters.AddWithValue(
                            "@equipmentID",
                            equipmentID == DBNull.Value
                            ? (object)DBNull.Value
                            : equipmentID);

                        insert.Parameters.AddWithValue(
                            "@equipmentName", equipmentName);

                        insert.Parameters.AddWithValue(
                            "@categoryID", categoryID);

                        insert.Parameters.AddWithValue(
                            "@equipmentModel", equipmentModel);

                        insert.Parameters.AddWithValue(
                            "@demandType", procurementType);

                        insert.Parameters.AddWithValue(
                            "@requiredQuantity", requiredQuantity);

                        insert.Parameters.AddWithValue(
                            "@demandReason", demandReason);

                        insert.ExecuteNonQuery();

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();

                        throw;
                    }
                }

                MessageBox.Show(
                    "Procurement Demand Created Successfully!\n\n" +

                    "Demand ID: " + demandID + "\n" +

                    "Equipment: " + equipmentName + "\n" +

                    "Required Quantity: " + requiredQuantity + "\n" +

                    "Procurement Type: " + procurementType + "\n" +

                    "Status: Pending",

                    "Procurement Created",

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadCounts();

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Procurement Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // BACK TO EQUIPMENT OFFICER DASHBOARD
        //

        private void btnBack_Click(object sender, EventArgs e)
        {
            EquipmentOfficerDashboard dashboard =
                new EquipmentOfficerDashboard();

            dashboard.Show();

            this.Hide();
        }
    }
}
