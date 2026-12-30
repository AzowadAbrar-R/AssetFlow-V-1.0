
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace p
{
    public partial class BorrowerRequests : Form
    {
        string connectionString = "Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;";

        private bool isLoading = false;

        public BorrowerRequests()
        {
            InitializeComponent();

            // CONNECT SEARCH AND FILTER EVENTS

            txtSearchRequest.TextChanged -= txtSearchRequest_TextChanged;
            txtSearchRequest.TextChanged += txtSearchRequest_TextChanged;

            cmbRequestStatus.SelectedIndexChanged -= cmbRequestStatus_SelectedIndexChanged;
            cmbRequestStatus.SelectedIndexChanged += cmbRequestStatus_SelectedIndexChanged;

            cmbRequestDateRange.SelectedIndexChanged -= cmbRequestDateRange_SelectedIndexChanged;
            cmbRequestDateRange.SelectedIndexChanged += cmbRequestDateRange_SelectedIndexChanged;

            // CONNECT BUTTON EVENTS

            btnRefreshRequests.Click -= btnRefreshRequests_Click;
            btnRefreshRequests.Click += btnRefreshRequests_Click;

            btnViewDetails.Click -= btnViewDetails_Click;
            btnViewDetails.Click += btnViewDetails_Click;

            btnApproveRequest.Click -= btnApproveRequest_Click;
            btnApproveRequest.Click += btnApproveRequest_Click;

            btnRejectRequest.Click -= btnRejectRequest_Click;
            btnRejectRequest.Click += btnRejectRequest_Click;

            // CONNECT DATAGRIDVIEW EVENT

            borrowerRequestsDataGridView.SelectionChanged -=
                borrowerRequestsDataGridView_SelectionChanged;

            borrowerRequestsDataGridView.SelectionChanged +=
                borrowerRequestsDataGridView_SelectionChanged;
        }

        //
        // FORM LOAD
        //

        private void BorrowerRequests_Load(object sender, EventArgs e)
        {
            this.Text = "AssetFlow - Borrow Requests";

            if (Login.LoggedInRoleID != 2)
            {
                MessageBox.Show("Access denied.");

                BorrowerRequestsContentPanel.Enabled = false;

                return;
            }

            isLoading = true;

            cmbRequestStatus.SelectedIndex = 0;

            cmbRequestDateRange.SelectedIndex = 0;

            borrowerRequestsDataGridView.AutoGenerateColumns = false;

            borrowerRequestsDataGridView.ReadOnly = true;

            borrowerRequestsDataGridView.MultiSelect = false;

            borrowerRequestsDataGridView.AllowUserToAddRows = false;

            borrowerRequestsDataGridView.AllowUserToDeleteRows = false;

            borrowerRequestsDataGridView.RowHeadersVisible = false;

            borrowerRequestsDataGridView.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            borrowerRequestsDataGridView.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            borrowerRequestsDataGridView.EnableHeadersVisualStyles = false;

            borrowerRequestsDataGridView.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(40, 52, 77);

            borrowerRequestsDataGridView.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            borrowerRequestsDataGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(40, 52, 77);

            borrowerRequestsDataGridView.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Color.White;

            borrowerRequestsDataGridView.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(36, 90, 154);

            borrowerRequestsDataGridView.DefaultCellStyle.SelectionForeColor =
                Color.White;

            isLoading = false;

            LoadCounts();

            LoadData();

            UpdateButtons();
        }

        //
        // LOAD REQUEST SUMMARY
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

                        "COUNT(*) AS TotalRequests, " +

                        "COUNT(CASE WHEN RequestStatus = 'Pending' " +
                        "THEN 1 END) AS PendingRequests, " +

                        "COUNT(CASE WHEN RequestStatus = 'Approved' " +
                        "THEN 1 END) AS ApprovedRequests, " +

                        "COUNT(CASE WHEN RequestStatus = 'Rejected' " +
                        "THEN 1 END) AS RejectedRequests " +

                        "FROM BorrowRequests";

                    SqlCommand cmd = new SqlCommand(query, con);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblTotalRequestsCount.Text =
                            reader["TotalRequests"].ToString();

                        lblPendingRequestsCount.Text =
                            reader["PendingRequests"].ToString();

                        lblApprovedRequestsCount.Text =
                            reader["ApprovedRequests"].ToString();

                        lblRejectedRequestsCount.Text =
                            reader["RejectedRequests"].ToString();
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load request summary.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // LOAD BORROW REQUESTS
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
                        "SELECT " +

                        "R.RequestID, " +

                        "R.BorrowerName, " +

                        "(SELECT STRING_AGG(" +

                        "CONVERT(NVARCHAR(MAX), " +

                        "E.EquipmentName + ' (' + " +

                        "CAST(I.RequestedQuantity AS NVARCHAR(10)) + ')'), ', ') " +

                        "FROM BorrowRequestItems I " +

                        "INNER JOIN Equipment E " +

                        "ON I.EquipmentID = E.EquipmentID " +

                        "WHERE I.RequestID = R.RequestID) AS EquipmentItems, " +

                        "R.TotalRequestedQuantity AS TotalQuantity, " +

                        "R.RequestDate AS SubmittedDate, " +

                        "R.ExpectedBorrowDate AS CollectionDate, " +

                        "R.ExpectedReturnDate AS ProposedReturnDate, " +

                        "R.RequestStatus AS Status " +

                        "FROM vw_BorrowRequests R " +

                        "WHERE (" +

                        "CAST(R.RequestID AS NVARCHAR(20)) LIKE @search " +

                        "OR R.BorrowerName LIKE @search " +

                        "OR R.Username LIKE @search " +

                        "OR R.Purpose LIKE @search)";

                    // STATUS FILTER

                    if (cmbRequestStatus.Text != "All Status")
                    {
                        query += " AND R.RequestStatus = @status";
                    }

                    // DATE RANGE FILTER

                    if (cmbRequestDateRange.Text == "Last 30 Days" ||
                        cmbRequestDateRange.Text == "Last 90 Days" ||
                        cmbRequestDateRange.Text == "This Year")
                    {
                        query += " AND R.RequestDate >= @dateFrom";
                    }

                    query +=
                        " ORDER BY R.RequestDate DESC, R.RequestID DESC";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@search",
                        "%" + txtSearchRequest.Text.Trim() + "%");

                    if (cmbRequestStatus.Text != "All Status")
                    {
                        cmd.Parameters.AddWithValue(
                            "@status", cmbRequestStatus.Text);
                    }

                    if (cmbRequestDateRange.Text == "Last 30 Days")
                    {
                        cmd.Parameters.AddWithValue(
                            "@dateFrom", DateTime.Now.AddDays(-30));
                    }
                    else if (cmbRequestDateRange.Text == "Last 90 Days")
                    {
                        cmd.Parameters.AddWithValue(
                            "@dateFrom", DateTime.Now.AddDays(-90));
                    }
                    else if (cmbRequestDateRange.Text == "This Year")
                    {
                        cmd.Parameters.AddWithValue(
                            "@dateFrom",
                            new DateTime(DateTime.Now.Year, 1, 1));
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    borrowerRequestsDataGridView.DataSource = null;

                    // SET DATAGRIDVIEW COLUMNS

                    colRequestID.DataPropertyName = "RequestID";

                    colBorrowerName.DataPropertyName = "BorrowerName";

                    colEquipmentItems.DataPropertyName = "EquipmentItems";

                    colTotalQuantity.DataPropertyName = "TotalQuantity";

                    colSubmittedDate.DataPropertyName = "SubmittedDate";

                    colCollectionDate.DataPropertyName = "CollectionDate";

                    colProposedReturnDate.DataPropertyName =
                        "ProposedReturnDate";

                    colStatus.DataPropertyName = "Status";

                    // SET DATE FORMAT

                    colSubmittedDate.DefaultCellStyle.Format = "dd MMM yyyy";

                    colCollectionDate.DefaultCellStyle.Format = "dd MMM yyyy";

                    colProposedReturnDate.DefaultCellStyle.Format = "dd MMM yyyy";

                    borrowerRequestsDataGridView.DataSource = dt;

                    if (borrowerRequestsDataGridView.Rows.Count > 0)
                    {
                        borrowerRequestsDataGridView.ClearSelection();

                        borrowerRequestsDataGridView.Rows[0].Selected = true;

                        borrowerRequestsDataGridView.CurrentCell =
                            borrowerRequestsDataGridView.Rows[0]
                            .Cells["colRequestID"];
                    }
                    else
                    {
                        borrowerRequestsDataGridView.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load borrow requests.\n\n" + ex.Message,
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
        // SEARCH REQUEST
        //

        private void txtSearchRequest_TextChanged(
            object sender, EventArgs e)
        {
            LoadData();
        }

        //
        // FILTER BY STATUS
        //

        private void cmbRequestStatus_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadData();
        }

        //
        // FILTER BY DATE RANGE
        //

        private void cmbRequestDateRange_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadData();
        }

        //
        // REFRESH REQUESTS
        //

        private void btnRefreshRequests_Click(
            object sender, EventArgs e)
        {
            isLoading = true;

            txtSearchRequest.Clear();

            cmbRequestStatus.SelectedIndex = 0;

            cmbRequestDateRange.SelectedIndex = 0;

            isLoading = false;

            LoadCounts();

            LoadData();
        }

        //
        // GET SELECTED REQUEST
        //

        private DataRow GetSelectedRequest()
        {
            if (borrowerRequestsDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please select a request first.");

                return null;
            }

            DataRowView row =
                borrowerRequestsDataGridView.CurrentRow.DataBoundItem
                as DataRowView;

            if (row == null)
            {
                MessageBox.Show("Unable to read selected request.");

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

            btnApproveRequest.Enabled = false;

            btnRejectRequest.Enabled = false;

            if (Login.LoggedInRoleID != 2)
            {
                return;
            }

            DataRow row = GetSelectedRequestWithoutMessage();

            if (row == null)
            {
                return;
            }

            string status = Convert.ToString(row["Status"]);

            btnViewDetails.Enabled = true;

            if (status == "Pending")
            {
                btnApproveRequest.Enabled = true;

                btnRejectRequest.Enabled = true;
            }
        }

        private DataRow GetSelectedRequestWithoutMessage()
        {
            if (borrowerRequestsDataGridView.CurrentRow == null)
            {
                return null;
            }

            DataRowView row =
                borrowerRequestsDataGridView.CurrentRow.DataBoundItem
                as DataRowView;

            return row == null ? null : row.Row;
        }

        private void borrowerRequestsDataGridView_SelectionChanged(
            object sender, EventArgs e)
        {
            UpdateButtons();
        }

        //
        // VIEW REQUEST DETAILS
        //

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 2)
            {
                MessageBox.Show("Access denied.");

                return;
            }

            DataRow selectedRow = GetSelectedRequest();

            if (selectedRow == null)
            {
                return;
            }

            int requestID = Convert.ToInt32(selectedRow["RequestID"]);

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "SELECT * FROM vw_BorrowRequests " +
                        "WHERE RequestID = @id", con);

                    cmd.Parameters.AddWithValue("@id", requestID);

                    DataTable dt = new DataTable();

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Request not found.");

                        return;
                    }

                    DataRow row = dt.Rows[0];

                    StringBuilder details = new StringBuilder();

                    details.AppendLine("Request ID: " + row["RequestID"]);

                    details.AppendLine("Borrower: " + row["BorrowerName"]);

                    details.AppendLine("Username: " + row["Username"]);

                    details.AppendLine(
                        "Request Date: " +
                        Convert.ToDateTime(row["RequestDate"])
                        .ToString("dd MMM yyyy"));

                    details.AppendLine(
                        "Expected Borrow Date: " +
                        Convert.ToDateTime(row["ExpectedBorrowDate"])
                        .ToString("dd MMM yyyy"));

                    details.AppendLine(
                        "Expected Return Date: " +
                        Convert.ToDateTime(row["ExpectedReturnDate"])
                        .ToString("dd MMM yyyy"));

                    details.AppendLine("Purpose: " + row["Purpose"]);

                    details.AppendLine(
                        "Total Requested Quantity: " +
                        row["TotalRequestedQuantity"]);

                    details.AppendLine(
                        "Total Approved Quantity: " +
                        row["TotalApprovedQuantity"]);

                    details.AppendLine("Status: " + row["RequestStatus"]);

                    details.AppendLine();

                    details.AppendLine("EQUIPMENT DETAILS");

                    details.AppendLine("------------------------------");

                    SqlCommand itemCmd = new SqlCommand(
                        "SELECT " +
                        "E.EquipmentName, " +
                        "E.Brand, " +
                        "E.Model, " +
                        "I.RequestedQuantity, " +
                        "I.ApprovedQuantity " +
                        "FROM BorrowRequestItems I " +
                        "INNER JOIN Equipment E " +
                        "ON I.EquipmentID = E.EquipmentID " +
                        "WHERE I.RequestID = @id", con);

                    itemCmd.Parameters.AddWithValue("@id", requestID);

                    SqlDataReader reader = itemCmd.ExecuteReader();

                    while (reader.Read())
                    {
                        details.AppendLine(
                            "Equipment: " + reader["EquipmentName"]);

                        details.AppendLine(
                            "Brand: " + reader["Brand"]);

                        details.AppendLine(
                            "Model: " + reader["Model"]);

                        details.AppendLine(
                            "Requested Quantity: " +
                            reader["RequestedQuantity"]);

                        details.AppendLine(
                            "Approved Quantity: " +
                            reader["ApprovedQuantity"]);

                        details.AppendLine();
                    }

                    reader.Close();

                    if (row["ReviewedByName"] != DBNull.Value)
                    {
                        details.AppendLine(
                            "Reviewed By: " + row["ReviewedByName"]);
                    }

                    if (row["ReviewRemarks"] != DBNull.Value)
                    {
                        details.AppendLine(
                            "Review Remarks: " + row["ReviewRemarks"]);
                    }

                    MessageBox.Show(
                        details.ToString(),
                        "Borrow Request Details",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load request details.\n\n" + ex.Message,
                    "Details Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // APPROVE REQUEST
        //

        private void btnApproveRequest_Click(
            object sender, EventArgs e)
        {
            UpdateRequestStatus("Approved");
        }

        //
        // REJECT REQUEST
        //

        private void btnRejectRequest_Click(
            object sender, EventArgs e)
        {
            UpdateRequestStatus("Rejected");
        }

        //
        // SEND BORROWER NOTIFICATION
        //

        private void SendNotification(
            SqlConnection con,
            SqlTransaction transaction,
            int borrowerID,
            string status,
            int requestID,
            string remarks)
        {
            string title;

            string message;

            if (status == "Approved")
            {
                title = "Borrow Request Approved";

                message =
                    "Your borrow request #" + requestID +
                    " has been approved. Your equipment is reserved. " +
                    "Please collect it on the approved collection date.";
            }
            else
            {
                title = "Borrow Request Rejected";

                message =
                    "Your borrow request #" + requestID +
                    " has been rejected. Remarks: " + remarks;
            }

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Notifications " +
                "(UserID, Title, Message, CreatedAt, IsRead) " +
                "VALUES " +
                "(@userID, @title, @message, SYSDATETIME(), 0)",
                con, transaction);

            cmd.Parameters.AddWithValue("@userID", borrowerID);

            cmd.Parameters.AddWithValue("@title", title);

            cmd.Parameters.AddWithValue("@message", message);

            cmd.ExecuteNonQuery();
        }

        //
        // UPDATE REQUEST STATUS
        //

        private void UpdateRequestStatus(string newStatus)
        {
            if (Login.LoggedInRoleID != 2)
            {
                MessageBox.Show("Access denied.");

                return;
            }

            DataRow selectedRow = GetSelectedRequest();

            if (selectedRow == null)
            {
                return;
            }

            int requestID =
                Convert.ToInt32(selectedRow["RequestID"]);

            string currentStatus =
                Convert.ToString(selectedRow["Status"]);

            if (currentStatus != "Pending")
            {
                MessageBox.Show(
                    "Only pending requests can be reviewed.");

                return;
            }

            string remarks;

            if (newStatus == "Approved")
            {
                remarks = "Request approved by Equipment Officer.";
            }
            else
            {
                remarks = "Request rejected by Equipment Officer.";
            }

            string action =
                newStatus == "Approved" ? "approve" : "reject";

            DialogResult result = MessageBox.Show(
                "Are you sure you want to " + action +
                " this borrow request?\n\n" +

                "Request ID: " + requestID,

                "Confirm Request",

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

                    SqlTransaction transaction =
                        con.BeginTransaction(
                            System.Data.IsolationLevel.Serializable);

                    try
                    {
                        // LOCK AND VERIFY REQUEST

                        SqlCommand check = new SqlCommand(
                            "SELECT BorrowerID " +

                            "FROM BorrowRequests WITH (UPDLOCK, HOLDLOCK) " +

                            "WHERE RequestID = @id " +

                            "AND RequestStatus = 'Pending'",

                            con, transaction);

                        check.Parameters.AddWithValue("@id", requestID);

                        object borrowerValue = check.ExecuteScalar();

                        if (borrowerValue == null)
                        {
                            throw new Exception(
                                "This request is no longer pending.");
                        }

                        int borrowerID =
                            Convert.ToInt32(borrowerValue);

                        // APPROVE REQUEST AND RESERVE ASSETS

                        if (newStatus == "Approved")
                        {
                            ApproveAndReserveAssets(
                                con,
                                transaction,
                                requestID);
                        }
                        else
                        {
                            // RESET APPROVED QUANTITY

                            SqlCommand rejectItems = new SqlCommand(
                                "UPDATE BorrowRequestItems " +

                                "SET ApprovedQuantity = 0 " +

                                "WHERE RequestID = @id",

                                con, transaction);

                            rejectItems.Parameters.AddWithValue(
                                "@id", requestID);

                            rejectItems.ExecuteNonQuery();
                        }

                        // UPDATE BORROW REQUEST

                        SqlCommand updateRequest = new SqlCommand(
                            "UPDATE BorrowRequests " +

                            "SET RequestStatus = @status, " +

                            "ReviewedBy = @officerID, " +

                            "ReviewedAt = SYSDATETIME(), " +

                            "ReviewRemarks = @remarks " +

                            "WHERE RequestID = @id " +

                            "AND RequestStatus = 'Pending'",

                            con, transaction);

                        updateRequest.Parameters.AddWithValue(
                            "@status", newStatus);

                        updateRequest.Parameters.AddWithValue(
                            "@officerID", Login.LoggedInUserID);

                        updateRequest.Parameters.AddWithValue(
                            "@remarks", remarks);

                        updateRequest.Parameters.AddWithValue(
                            "@id", requestID);

                        if (updateRequest.ExecuteNonQuery() != 1)
                        {
                            throw new Exception(
                                "Request could not be updated.");
                        }

                        // NOTIFY BORROWER

                        SendNotification(
                            con,
                            transaction,
                            borrowerID,
                            newStatus,
                            requestID,
                            remarks);

                        // COMMIT TRANSACTION

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();

                        throw;
                    }
                }

                MessageBox.Show(
                    "Borrow request " + newStatus.ToLower() +
                    " successfully.\n\n" +

                    "Request ID: " + requestID,

                    "Request Updated",

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadCounts();

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Request Update Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // APPROVE REQUEST AND RESERVE ASSETS
        //

        private void ApproveAndReserveAssets(
            SqlConnection con,
            SqlTransaction transaction,
            int requestID)
        {
            // LOAD REQUEST ITEMS

            SqlCommand itemCommand = new SqlCommand(
                "SELECT RequestItemID, EquipmentID, RequestedQuantity " +

                "FROM BorrowRequestItems " +

                "WHERE RequestID = @requestID",

                con, transaction);

            itemCommand.Parameters.AddWithValue(
                "@requestID", requestID);

            DataTable items = new DataTable();

            using (SqlDataAdapter da =
                new SqlDataAdapter(itemCommand))
            {
                da.Fill(items);
            }

            if (items.Rows.Count == 0)
            {
                throw new Exception(
                    "No equipment items were found in this request.");
            }

            // PROCESS EACH REQUEST ITEM

            foreach (DataRow item in items.Rows)
            {
                int requestItemID =
                    Convert.ToInt32(item["RequestItemID"]);

                int equipmentID =
                    Convert.ToInt32(item["EquipmentID"]);

                int requestedQuantity =
                    Convert.ToInt32(item["RequestedQuantity"]);

                if (requestedQuantity <= 0)
                {
                    throw new Exception(
                        "Invalid requested quantity.");
                }

                // FIND AVAILABLE ASSETS

                SqlCommand stockCommand = new SqlCommand(
                    "SELECT TOP (@quantity) AssetID " +

                    "FROM Assets WITH (UPDLOCK, HOLDLOCK) " +

                    "WHERE EquipmentID = @equipmentID " +

                    "AND AssetStatus = 'Available' " +

                    "AND ConditionStatus = 'Good' " +

                    "ORDER BY AssetID",

                    con, transaction);

                stockCommand.Parameters.AddWithValue(
                    "@quantity", requestedQuantity);

                stockCommand.Parameters.AddWithValue(
                    "@equipmentID", equipmentID);

                List<int> assetIDs = new List<int>();

                using (SqlDataReader reader =
                    stockCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        assetIDs.Add(
                            Convert.ToInt32(reader["AssetID"]));
                    }
                }

                // CHECK STOCK AVAILABILITY

                if (assetIDs.Count < requestedQuantity)
                {
                    throw new Exception(
                        "Not enough available equipment.\n\n" +

                        "Equipment ID: " + equipmentID + "\n" +

                        "Requested: " + requestedQuantity + "\n" +

                        "Available: " + assetIDs.Count + "\n\n" +

                        "The request was not approved. No changes were saved.");
                }

                // RESERVE EACH ASSET

                foreach (int assetID in assetIDs)
                {
                    // UPDATE ASSET STATUS

                    SqlCommand updateAsset = new SqlCommand(
                        "UPDATE Assets " +

                        "SET AssetStatus = 'Reserved' " +

                        "WHERE AssetID = @assetID " +

                        "AND AssetStatus = 'Available' " +

                        "AND ConditionStatus = 'Good'",

                        con, transaction);

                    updateAsset.Parameters.AddWithValue(
                        "@assetID", assetID);

                    if (updateAsset.ExecuteNonQuery() != 1)
                    {
                        throw new Exception(
                            "Unable to reserve Asset ID: " + assetID);
                    }

                    // CREATE ASSET RESERVATION

                    SqlCommand insertReservation = new SqlCommand(
                        "INSERT INTO AssetReservations " +

                        "(RequestItemID, AssetID, ReservedBy, ReservationStatus) " +

                        "VALUES " +

                        "(@requestItemID, @assetID, @reservedBy, 'Active')",

                        con, transaction);

                    insertReservation.Parameters.AddWithValue(
                        "@requestItemID", requestItemID);

                    insertReservation.Parameters.AddWithValue(
                        "@assetID", assetID);

                    insertReservation.Parameters.AddWithValue(
                        "@reservedBy", Login.LoggedInUserID);

                    insertReservation.ExecuteNonQuery();
                }

                // UPDATE APPROVED QUANTITY

                SqlCommand updateItem = new SqlCommand(
                    "UPDATE BorrowRequestItems " +

                    "SET ApprovedQuantity = @quantity " +

                    "WHERE RequestItemID = @requestItemID",

                    con, transaction);

                updateItem.Parameters.AddWithValue(
                    "@quantity", requestedQuantity);

                updateItem.Parameters.AddWithValue(
                    "@requestItemID", requestItemID);

                if (updateItem.ExecuteNonQuery() != 1)
                {
                    throw new Exception(
                        "Unable to update approved quantity.");
                }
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

        private void btnApproveRequest_Click_1(object sender, EventArgs e)
        {

        }
    }
}
