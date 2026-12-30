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
    public partial class OfficerMaintenance : Form
    {
        string connectionString = "Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;";

        private bool isLoading = false;

        public OfficerMaintenance()
        {
            InitializeComponent();

            //
            // CONNECT FORM LOAD EVENT
            //

            this.Load -= OfficerMaintenance_Load;
            this.Load += OfficerMaintenance_Load;
        }

        //
        // FORM LOAD
        //

        private void OfficerMaintenance_Load(object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 2)
            {
                MessageBox.Show("Access denied.");

                OfficerMaintenanceContentPanel.Enabled = false;

                return;
            }

            isLoading = true;

            cmbMaintenanceStatus.SelectedIndex = 0;

            maintenanceDataGridView.AutoGenerateColumns = true;

            maintenanceDataGridView.ReadOnly = true;

            maintenanceDataGridView.MultiSelect = false;

            maintenanceDataGridView.AllowUserToAddRows = false;

            maintenanceDataGridView.AllowUserToDeleteRows = false;

            maintenanceDataGridView.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            maintenanceDataGridView.RowHeadersVisible = false;

            maintenanceDataGridView.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            maintenanceDataGridView.EnableHeadersVisualStyles = false;

            maintenanceDataGridView.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(40, 52, 77);

            maintenanceDataGridView.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            maintenanceDataGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(40, 52, 77);

            maintenanceDataGridView.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Color.White;

            maintenanceDataGridView.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(36, 90, 154);

            maintenanceDataGridView.DefaultCellStyle.SelectionForeColor =
                Color.White;

            isLoading = false;

            LoadTechnicians();

            LoadCounts();

            LoadData();

            UpdateButtons();
        }

        //
        // LOAD TECHNICIANS
        //

        private void LoadTechnicians()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    string query =
                        "SELECT UserID, FullName " +
                        "FROM Users " +
                        "WHERE RoleID = 4 " +
                        "AND IsActive = 1 " +
                        "ORDER BY FullName";

                    SqlDataAdapter da =
                        new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    DataTable technicianTable = new DataTable();

                    technicianTable.Columns.Add(
                        "TechnicianID", typeof(int));

                    technicianTable.Columns.Add(
                        "TechnicianName", typeof(string));

                    technicianTable.Rows.Add(
                        -1, "All Technicians");

                    technicianTable.Rows.Add(
                        0, "Unassigned");

                    foreach (DataRow row in dt.Rows)
                    {
                        technicianTable.Rows.Add(
                            Convert.ToInt32(row["UserID"]),
                            row["FullName"].ToString());
                    }

                    cmbTechnician.DataSource = technicianTable;

                    cmbTechnician.DisplayMember = "TechnicianName";

                    cmbTechnician.ValueMember = "TechnicianID";

                    cmbTechnician.SelectedValue = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load technicians.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // LOAD MAINTENANCE SUMMARY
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

                        "(SELECT COUNT(*) " +
                        "FROM MaintenanceTickets " +
                        "WHERE TicketStatus <> 'Cancelled') AS TotalTickets, " +

                        "(SELECT COUNT(*) " +
                        "FROM MaintenanceTickets " +
                        "WHERE TicketStatus = 'Pending') AS OpenTickets, " +

                        "(SELECT COUNT(*) " +
                        "FROM MaintenanceTickets " +
                        "WHERE TicketStatus = 'In Progress') AS InProgressTickets, " +

                        "(SELECT COUNT(*) " +
                        "FROM MaintenanceTickets T " +
                        "WHERE T.TicketStatus <> 'Completed' " +
                        "AND T.TicketStatus <> 'Cancelled' " +
                        "AND EXISTS " +
                        "(SELECT 1 FROM MaintenanceRecords R " +
                        "WHERE R.TicketID = T.TicketID " +
                        "AND R.TestingResult = 'Repaired' " +
                        "AND R.HandoverStatus = 'Handed Over' " +
                        "AND NOT EXISTS " +
                        "(SELECT 1 FROM MaintenanceRecords R2 " +
                        "WHERE R2.TicketID = R.TicketID " +
                        "AND R2.HandoverStatus = 'Received')) " +
                        ") AS AwaitingInspection";

                    SqlCommand cmd = new SqlCommand(query, con);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblTotalTicketsCount.Text =
                            reader["TotalTickets"].ToString();

                        lblOpenTicketsCount.Text =
                            reader["OpenTickets"].ToString();

                        lblInProgressCount.Text =
                            reader["InProgressTickets"].ToString();

                        lblAwaitingInspectionCount.Text =
                            reader["AwaitingInspection"].ToString();
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load maintenance summary.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // LOAD MAINTENANCE TICKETS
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

                        "T.TicketID, " +

                        "T.AssetID, " +

                        "A.AssetCode, " +

                        "E.EquipmentName, " +

                        "T.ProblemDescription, " +

                        "T.Priority, " +

                        "T.TicketStatus, " +

                        "T.CreatedAt, " +

                        "T.CreatedBy, " +

                        "T.AssignedTechnicianID, " +

                        "T.AssignedAt, " +

                        "T.StartedAt, " +

                        "T.CompletedAt, " +

                        "U.FullName AS TechnicianName, " +

                        "R.RecordID, " +

                        "R.Diagnosis, " +

                        "R.RepairDetails, " +

                        "R.PartsReplaced, " +

                        "R.TestingResult, " +

                        "R.TestingNotes, " +

                        "R.HandoverStatus, " +

                        "R.HandoverDate, " +

                        "R.ReceivedBy, " +

                        "R.ReceivedAt, " +

                        "CASE " +

                        "WHEN R.TestingResult = 'Repaired' " +
                        "AND R.HandoverStatus = 'Handed Over' " +
                        "THEN 'Awaiting Inspection' " +

                        "ELSE T.TicketStatus END AS DisplayStatus " +

                        "FROM MaintenanceTickets T " +

                        "INNER JOIN Assets A " +
                        "ON T.AssetID = A.AssetID " +

                        "INNER JOIN Equipment E " +
                        "ON A.EquipmentID = E.EquipmentID " +

                        "LEFT JOIN Users U " +
                        "ON T.AssignedTechnicianID = U.UserID " +

                        "OUTER APPLY " +
                        "(SELECT TOP 1 * " +
                        "FROM MaintenanceRecords MR " +
                        "WHERE MR.TicketID = T.TicketID " +
                        "ORDER BY MR.RecordID DESC) R " +

                        ") AS MaintenanceList " +

                        "WHERE " +

                        "(CAST(TicketID AS NVARCHAR(20)) LIKE @search " +

                        "OR CAST(AssetID AS NVARCHAR(20)) LIKE @search " +

                        "OR AssetCode LIKE @search " +

                        "OR EquipmentName LIKE @search " +

                        "OR ProblemDescription LIKE @search " +

                        "OR TechnicianName LIKE @search)";

                    if (cmbMaintenanceStatus.Text != "All Status")
                    {
                        if (cmbMaintenanceStatus.Text == "Awaiting Inspection")
                        {
                            query +=
                                " AND DisplayStatus = 'Awaiting Inspection'";
                        }
                        else
                        {
                            query +=
                                " AND TicketStatus = @status";
                        }
                    }

                    if (cmbTechnician.SelectedValue != null)
                    {
                        int technicianID =
                            Convert.ToInt32(cmbTechnician.SelectedValue);

                        if (technicianID == 0)
                        {
                            query +=
                                " AND AssignedTechnicianID IS NULL";
                        }
                        else if (technicianID > 0)
                        {
                            query +=
                                " AND AssignedTechnicianID = @technicianID";
                        }
                    }

                    query += " ORDER BY CreatedAt DESC, TicketID DESC";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@search",
                        "%" + txtSearchTicket.Text.Trim() + "%");

                    if (cmbMaintenanceStatus.Text != "All Status" &&
                        cmbMaintenanceStatus.Text != "Awaiting Inspection")
                    {
                        cmd.Parameters.AddWithValue(
                            "@status", cmbMaintenanceStatus.Text);
                    }

                    if (cmbTechnician.SelectedValue != null)
                    {
                        int technicianID =
                            Convert.ToInt32(cmbTechnician.SelectedValue);

                        if (technicianID > 0)
                        {
                            cmd.Parameters.AddWithValue(
                                "@technicianID", technicianID);
                        }
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    maintenanceDataGridView.DataSource = null;

                    maintenanceDataGridView.DataSource = dt;

                    // SET COLUMN HEADERS

                    maintenanceDataGridView.Columns["TicketID"].HeaderText =
                        "Ticket ID";

                    maintenanceDataGridView.Columns["AssetCode"].HeaderText =
                        "Asset Code";

                    maintenanceDataGridView.Columns["EquipmentName"].HeaderText =
                        "Equipment";

                    maintenanceDataGridView.Columns["ProblemDescription"].HeaderText =
                        "Problem Description";

                    maintenanceDataGridView.Columns["Priority"].HeaderText =
                        "Priority";

                    maintenanceDataGridView.Columns["TechnicianName"].HeaderText =
                        "Technician";

                    maintenanceDataGridView.Columns["DisplayStatus"].HeaderText =
                        "Status";

                    maintenanceDataGridView.Columns["CreatedAt"].HeaderText =
                        "Created Date";

                    maintenanceDataGridView.Columns["CreatedAt"]
                        .DefaultCellStyle.Format = "dd MMM yyyy";

                    // HIDE INTERNAL COLUMNS

                    maintenanceDataGridView.Columns["AssetID"].Visible = false;

                    maintenanceDataGridView.Columns["CreatedBy"].Visible = false;

                    maintenanceDataGridView.Columns["AssignedTechnicianID"].Visible = false;

                    maintenanceDataGridView.Columns["AssignedAt"].Visible = false;

                    maintenanceDataGridView.Columns["StartedAt"].Visible = false;

                    maintenanceDataGridView.Columns["CompletedAt"].Visible = false;

                    maintenanceDataGridView.Columns["RecordID"].Visible = false;

                    maintenanceDataGridView.Columns["Diagnosis"].Visible = false;

                    maintenanceDataGridView.Columns["RepairDetails"].Visible = false;

                    maintenanceDataGridView.Columns["PartsReplaced"].Visible = false;

                    maintenanceDataGridView.Columns["TestingResult"].Visible = false;

                    maintenanceDataGridView.Columns["TestingNotes"].Visible = false;

                    maintenanceDataGridView.Columns["HandoverStatus"].Visible = false;

                    maintenanceDataGridView.Columns["HandoverDate"].Visible = false;

                    maintenanceDataGridView.Columns["ReceivedBy"].Visible = false;

                    maintenanceDataGridView.Columns["ReceivedAt"].Visible = false;

                    // SET COLUMN WIDTH

                    maintenanceDataGridView.Columns["TicketID"].FillWeight = 60;

                    maintenanceDataGridView.Columns["AssetCode"].FillWeight = 85;

                    maintenanceDataGridView.Columns["EquipmentName"].FillWeight = 105;

                    maintenanceDataGridView.Columns["ProblemDescription"].FillWeight = 145;

                    maintenanceDataGridView.Columns["Priority"].FillWeight = 70;

                    maintenanceDataGridView.Columns["TechnicianName"].FillWeight = 105;

                    maintenanceDataGridView.Columns["DisplayStatus"].FillWeight = 100;

                    maintenanceDataGridView.Columns["CreatedAt"].FillWeight = 90;

                    // SELECT FIRST ROW

                    if (maintenanceDataGridView.Rows.Count > 0)
                    {
                        maintenanceDataGridView.ClearSelection();

                        maintenanceDataGridView.Rows[0].Selected = true;

                        maintenanceDataGridView.CurrentCell =
                            maintenanceDataGridView.Rows[0]
                            .Cells["TicketID"];
                    }
                    else
                    {
                        maintenanceDataGridView.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load maintenance tickets.\n\n" + ex.Message,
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
        // SEARCH TICKETS
        //

        private void txtSearchTicket_TextChanged(
            object sender, EventArgs e)
        {
            LoadData();
        }

        //
        // FILTER TICKET STATUS
        //

        private void cmbMaintenanceStatus_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadData();
        }

        //
        // FILTER TECHNICIAN
        //

        private void cmbTechnician_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadData();
        }

        //
        // REFRESH MAINTENANCE DATA
        //

        private void btnRefreshMaintenance_Click(
            object sender, EventArgs e)
        {
            isLoading = true;

            txtSearchTicket.Clear();

            cmbMaintenanceStatus.SelectedIndex = 0;

            if (cmbTechnician.Items.Count > 0)
            {
                cmbTechnician.SelectedValue = -1;
            }

            isLoading = false;

            LoadTechnicians();

            LoadCounts();

            LoadData();
        }

        //
        // GET SELECTED TICKET
        //

        private DataRow GetSelectedTicket()
        {
            if (maintenanceDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please select a maintenance ticket.");

                return null;
            }

            DataRowView row =
                maintenanceDataGridView.CurrentRow.DataBoundItem
                as DataRowView;

            if (row == null)
            {
                MessageBox.Show("Unable to read selected ticket.");

                return null;
            }

            return row.Row;
        }

        //
        // UPDATE BUTTON STATUS
        //

        private void UpdateButtons()
        {
            btnViewDetails.Enabled = false;

            btnAssignTechnician.Enabled = false;

            btnVerifyClose.Enabled = false;

            if (maintenanceDataGridView.CurrentRow == null)
            {
                return;
            }

            DataRowView row =
                maintenanceDataGridView.CurrentRow.DataBoundItem
                as DataRowView;

            if (row == null)
            {
                return;
            }

            string status =
                Convert.ToString(row["DisplayStatus"]);

            btnViewDetails.Enabled = true;

            if (status == "Pending")
            {
                btnAssignTechnician.Enabled = true;
            }

            if (status == "Assigned")
            {
                btnAssignTechnician.Enabled = true;
            }

            if (status == "Awaiting Inspection")
            {
                btnVerifyClose.Enabled = true;
            }
        }

        private void maintenanceDataGridView_SelectionChanged(
            object sender, EventArgs e)
        {
            UpdateButtons();
        }

        //
        // VIEW MAINTENANCE DETAILS
        //

        private void btnViewDetails_Click(
            object sender, EventArgs e)
        {
            DataRow row = GetSelectedTicket();

            if (row == null)
            {
                return;
            }

            string details =
                "Ticket ID: " + row["TicketID"] + "\n\n" +

                "Asset ID: " + row["AssetID"] + "\n\n" +

                "Asset Code: " + row["AssetCode"] + "\n\n" +

                "Equipment: " + row["EquipmentName"] + "\n\n" +

                "Problem Description: " +
                row["ProblemDescription"] + "\n\n" +

                "Priority: " + row["Priority"] + "\n\n" +

                "Technician: " +
                (row["TechnicianName"] == DBNull.Value
                ? "Not Assigned"
                : row["TechnicianName"].ToString()) + "\n\n" +

                "Status: " + row["DisplayStatus"] + "\n\n" +

                "Created Date: " +
                Convert.ToDateTime(row["CreatedAt"])
                .ToString("dd MMM yyyy");

            if (row["Diagnosis"] != DBNull.Value)
            {
                details += "\n\nDiagnosis: " + row["Diagnosis"];
            }

            if (row["RepairDetails"] != DBNull.Value)
            {
                details += "\n\nRepair Details: " + row["RepairDetails"];
            }

            if (row["PartsReplaced"] != DBNull.Value)
            {
                details += "\n\nParts Replaced: " + row["PartsReplaced"];
            }

            if (row["TestingResult"] != DBNull.Value)
            {
                details += "\n\nTesting Result: " + row["TestingResult"];
            }

            if (row["TestingNotes"] != DBNull.Value)
            {
                details += "\n\nTesting Notes: " + row["TestingNotes"];
            }

            MessageBox.Show(
                details,
                "Maintenance Ticket Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        //
        // ASSIGN TECHNICIAN
        //

        private void btnAssignTechnician_Click(
            object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 2)
            {
                MessageBox.Show("Access denied.");

                return;
            }

            DataRow row = GetSelectedTicket();

            if (row == null)
            {
                return;
            }

            string status = Convert.ToString(row["TicketStatus"]);

            if (status != "Pending" && status != "Assigned")
            {
                MessageBox.Show(
                    "Technician can only be assigned to Pending or Assigned tickets.");

                return;
            }

            if (cmbTechnician.SelectedValue == null)
            {
                MessageBox.Show("Please select a technician.");

                return;
            }

            int technicianID =
                Convert.ToInt32(cmbTechnician.SelectedValue);

            if (technicianID <= 0)
            {
                MessageBox.Show(
                    "Please select an actual technician, not a filter option.");

                return;
            }

            int ticketID = Convert.ToInt32(row["TicketID"]);

            DialogResult result = MessageBox.Show(
                "Assign this technician to the selected ticket?\n\n" +

                "Ticket ID: " + ticketID + "\n\n" +

                "Technician: " +
                cmbTechnician.Text,

                "Confirm Technician Assignment",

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
                        // VERIFY TECHNICIAN

                        SqlCommand checkTechnician = new SqlCommand(
                            "SELECT COUNT(*) " +
                            "FROM Users " +
                            "WHERE UserID = @technicianID " +
                            "AND RoleID = 4 " +
                            "AND IsActive = 1",
                            con, transaction);

                        checkTechnician.Parameters.AddWithValue(
                            "@technicianID", technicianID);

                        if (Convert.ToInt32(
                            checkTechnician.ExecuteScalar()) != 1)
                        {
                            throw new Exception(
                                "Selected technician is not active or valid.");
                        }

                        // UPDATE MAINTENANCE TICKET

                        SqlCommand update = new SqlCommand(
                            "UPDATE MaintenanceTickets " +

                            "SET AssignedTechnicianID = @technicianID, " +

                            "AssignedAt = SYSDATETIME(), " +

                            "TicketStatus = 'Assigned' " +

                            "WHERE TicketID = @ticketID " +

                            "AND TicketStatus IN ('Pending', 'Assigned')",

                            con, transaction);

                        update.Parameters.AddWithValue(
                            "@technicianID", technicianID);

                        update.Parameters.AddWithValue(
                            "@ticketID", ticketID);

                        if (update.ExecuteNonQuery() != 1)
                        {
                            throw new Exception(
                                "Unable to assign technician.");
                        }

                        // CREATE MAINTENANCE RECORD

                        SqlCommand checkRecord = new SqlCommand(
                            "SELECT COUNT(*) " +
                            "FROM MaintenanceRecords " +
                            "WHERE TicketID = @ticketID " +
                            "AND TechnicianID = @technicianID",
                            con, transaction);

                        checkRecord.Parameters.AddWithValue(
                            "@ticketID", ticketID);

                        checkRecord.Parameters.AddWithValue(
                            "@technicianID", technicianID);

                        int recordExists =
                            Convert.ToInt32(checkRecord.ExecuteScalar());

                        if (recordExists == 0)
                        {
                            SqlCommand insertRecord = new SqlCommand(
                                "INSERT INTO MaintenanceRecords " +
                                "(TicketID, TechnicianID, TestingResult, " +
                                "WorkDate, HandoverStatus) " +

                                "VALUES " +
                                "(@ticketID, @technicianID, " +
                                "'In Progress', CONVERT(date, GETDATE()), 'Pending')",

                                con, transaction);

                            insertRecord.Parameters.AddWithValue(
                                "@ticketID", ticketID);

                            insertRecord.Parameters.AddWithValue(
                                "@technicianID", technicianID);

                            insertRecord.ExecuteNonQuery();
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
                    "Technician Assigned Successfully!",
                    "Assignment Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadCounts();

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Assignment Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // VERIFY AND CLOSE MAINTENANCE TICKET
        //

        private void btnVerifyClose_Click(
            object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 2)
            {
                MessageBox.Show("Access denied.");

                return;
            }

            DataRow row = GetSelectedTicket();

            if (row == null)
            {
                return;
            }

            int ticketID = Convert.ToInt32(row["TicketID"]);

            int assetID = Convert.ToInt32(row["AssetID"]);

            if (Convert.ToString(row["DisplayStatus"]) != "Awaiting Inspection")
            {
                MessageBox.Show(
                    "Only tickets awaiting inspection can be verified.");

                return;
            }

            DialogResult result = MessageBox.Show(
                "Verify and close this maintenance ticket?\n\n" +

                "Ticket ID: " + ticketID + "\n\n" +

                "Equipment: " + row["EquipmentName"] + "\n\n" +

                "Repair Result: Repaired",

                "Confirm Maintenance Completion",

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
                        // VERIFY REPAIR RECORD

                        SqlCommand checkRecord = new SqlCommand(
                            "SELECT TOP 1 RecordID " +

                            "FROM MaintenanceRecords " +

                            "WHERE TicketID = @ticketID " +

                            "AND TestingResult = 'Repaired' " +

                            "AND HandoverStatus = 'Handed Over' " +

                            "ORDER BY RecordID DESC",

                            con, transaction);

                        checkRecord.Parameters.AddWithValue(
                            "@ticketID", ticketID);

                        object recordID =
                            checkRecord.ExecuteScalar();

                        if (recordID == null)
                        {
                            throw new Exception(
                                "No repaired maintenance record is available for inspection.");
                        }

                        // UPDATE MAINTENANCE RECORD

                        SqlCommand updateRecord = new SqlCommand(
                            "UPDATE MaintenanceRecords " +

                            "SET HandoverStatus = 'Received', " +

                            "HandoverDate = SYSDATETIME(), " +

                            "ReceivedBy = @receivedBy, " +

                            "ReceivedAt = SYSDATETIME(), " +

                            "UpdatedAt = SYSDATETIME() " +

                            "WHERE RecordID = @recordID " +

                            "AND HandoverStatus = 'Handed Over' " +

                            "AND TestingResult = 'Repaired'",

                            con, transaction);

                        updateRecord.Parameters.AddWithValue(
                            "@receivedBy", Login.LoggedInUserID);

                        updateRecord.Parameters.AddWithValue(
                            "@recordID", Convert.ToInt32(recordID));

                        if (updateRecord.ExecuteNonQuery() != 1)
                        {
                            throw new Exception(
                                "Maintenance handover could not be verified.");
                        }

                        // UPDATE MAINTENANCE TICKET

                        SqlCommand updateTicket = new SqlCommand(
                            "UPDATE MaintenanceTickets " +

                            "SET TicketStatus = 'Completed', " +

                            "CompletedAt = SYSDATETIME() " +

                            "WHERE TicketID = @ticketID " +

                            "AND TicketStatus <> 'Completed' " +

                            "AND TicketStatus <> 'Cancelled'",

                            con, transaction);

                        updateTicket.Parameters.AddWithValue(
                            "@ticketID", ticketID);

                        if (updateTicket.ExecuteNonQuery() != 1)
                        {
                            throw new Exception(
                                "Unable to close maintenance ticket.");
                        }

                        // UPDATE ASSET CONDITION

                        SqlCommand updateAsset = new SqlCommand(
                            "UPDATE Assets " +

                            "SET AssetStatus = 'Available', " +

                            "ConditionStatus = 'Good' " +

                            "WHERE AssetID = @assetID " +

                            "AND AssetStatus = 'Under Maintenance'",

                            con, transaction);

                        updateAsset.Parameters.AddWithValue(
                            "@assetID", assetID);

                        if (updateAsset.ExecuteNonQuery() != 1)
                        {
                            throw new Exception(
                                "Asset status could not be updated. " +
                                "Please verify its current AssetStatus.");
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
                    "Maintenance Ticket Verified and Closed Successfully!\n\n" +

                    "Ticket ID: " + ticketID + "\n\n" +

                    "Equipment: " + row["EquipmentName"] + "\n\n" +

                    "Ticket Status: Completed\n\n" +

                    "Asset Status: Available",

                    "Maintenance Completed",

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadCounts();

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Verification Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // DATAGRIDVIEW CELL EVENT
        //

        private void maintenanceDataGridView_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            UpdateButtons();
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

        //
        // OPEN NEW MAINTENANCE TICKET FORM
        //

        private void btnNewTicket_Click(object sender, EventArgs e)
        {
            CreateMaintenanceTicket ticketForm =
                new CreateMaintenanceTicket();

            ticketForm.Show();

            this.Hide();
        }

        private void lblMaintenanceHeaderTitle_Click(object sender, EventArgs e)
        {

        }

        private void OfficerMaintenance_Load_1(object sender, EventArgs e)
        {

        }
    }
}
