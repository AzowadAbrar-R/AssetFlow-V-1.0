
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
    public partial class IssueEquipment : Form
    {
        string connectionString = "Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;";

        private bool isLoading = false;

        public IssueEquipment()
        {
            InitializeComponent();

            txtSearchIssueRecord.TextChanged -= txtSearchIssueRecord_TextChanged;
            txtSearchIssueRecord.TextChanged += txtSearchIssueRecord_TextChanged;

            cmbIssueStatus.SelectedIndexChanged -= cmbIssueStatus_SelectedIndexChanged;
            cmbIssueStatus.SelectedIndexChanged += cmbIssueStatus_SelectedIndexChanged;

            btnRefreshIssue.Click -= btnRefreshIssue_Click;
            btnRefreshIssue.Click += btnRefreshIssue_Click;

            btnViewIssueDetails.Click -= btnViewIssueDetails_Click;
            btnViewIssueDetails.Click += btnViewIssueDetails_Click;

            btnIssueSelected.Click -= btnIssueSelected_Click;
            btnIssueSelected.Click += btnIssueSelected_Click;

            issueEquipmentDataGridView.SelectionChanged -= issueEquipmentDataGridView_SelectionChanged;
            issueEquipmentDataGridView.SelectionChanged += issueEquipmentDataGridView_SelectionChanged;
        }

        private void IssueEquipment_Load(object sender, EventArgs e)
        {
            this.Text = "AssetFlow - Issue Equipment";

            if (Login.LoggedInRoleID != 2)
            {
                MessageBox.Show("Access denied.");

                IssueEquipmentContentPanel.Enabled = false;

                return;
            }

            isLoading = true;

            cmbIssueStatus.SelectedIndex = 0;

            issueEquipmentDataGridView.AutoGenerateColumns = false;

            issueEquipmentDataGridView.ReadOnly = true;

            issueEquipmentDataGridView.MultiSelect = false;

            issueEquipmentDataGridView.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            issueEquipmentDataGridView.EnableHeadersVisualStyles = false;

            issueEquipmentDataGridView.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(40, 52, 77);

            issueEquipmentDataGridView.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            issueEquipmentDataGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(40, 52, 77);

            issueEquipmentDataGridView.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Color.White;

            issueEquipmentDataGridView.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(36, 90, 154);

            issueEquipmentDataGridView.DefaultCellStyle.SelectionForeColor =
                Color.White;

            btnIssueSelected.Enabled = false;

            btnViewIssueDetails.Enabled = false;

            isLoading = false;

            LoadCounts();

            LoadData();
        }

        //
        // LOAD ISSUE SUMMARY
        //

        private void LoadCounts()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query =
                        "SELECT " +
                        "(SELECT COUNT(*) FROM AssetReservations " +
                        "WHERE ReservationStatus = 'Active') AS ReadyToIssue, " +

                        "(SELECT COUNT(*) FROM BorrowTransactionItems I " +
                        "INNER JOIN BorrowTransactions T " +
                        "ON I.TransactionID = T.TransactionID " +
                        "WHERE CAST(T.IssueDate AS DATE) = CAST(GETDATE() AS DATE)) AS IssuedToday, " +

                        "(SELECT COUNT(*) FROM BorrowTransactionItems " +
                        "WHERE ReturnedAt IS NULL) AS CurrentlyIssued";

                    SqlCommand cmd = new SqlCommand(query, con);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblReadyToIssueCount.Text =
                            reader["ReadyToIssue"].ToString();

                        lblIssuedTodayCount.Text =
                            reader["IssuedToday"].ToString();

                        lblCurrentlyIssuedCount.Text =
                            reader["CurrentlyIssued"].ToString();
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load issue summary.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // LOAD ISSUE RECORDS
        //

        private void LoadData()
        {
            if (isLoading || Login.LoggedInRoleID != 2)
            {
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query =
                        "SELECT " +
                        "BR.RequestID, " +
                        "U.FullName AS BorrowerName, " +
                        "A.AssetID, " +
                        "E.EquipmentName, " +
                        "BR.ExpectedBorrowDate AS CollectionDate, " +
                        "BR.ExpectedReturnDate AS FinalDueDate, " +
                        "'Reserved' AS IssueStatus, " +
                        "R.ReservationID " +

                        "FROM AssetReservations R " +

                        "INNER JOIN BorrowRequestItems I " +
                        "ON R.RequestItemID = I.RequestItemID " +

                        "INNER JOIN BorrowRequests BR " +
                        "ON I.RequestID = BR.RequestID " +

                        "INNER JOIN Users U " +
                        "ON BR.BorrowerID = U.UserID " +

                        "INNER JOIN Assets A " +
                        "ON R.AssetID = A.AssetID " +

                        "INNER JOIN Equipment E " +
                        "ON A.EquipmentID = E.EquipmentID " +

                        "WHERE R.ReservationStatus = 'Active' ";

                    query +=
                        "UNION ALL " +

                        "SELECT " +
                        "T.RequestID, " +
                        "U.FullName AS BorrowerName, " +
                        "A.AssetID, " +
                        "E.EquipmentName, " +
                        "BR.ExpectedBorrowDate AS CollectionDate, " +
                        "T.DueDate AS FinalDueDate, " +
                        "'Issued' AS IssueStatus, " +
                        "CAST(NULL AS INT) AS ReservationID " +

                        "FROM BorrowTransactionItems I " +

                        "INNER JOIN BorrowTransactions T " +
                        "ON I.TransactionID = T.TransactionID " +

                        "INNER JOIN BorrowRequests BR " +
                        "ON T.RequestID = BR.RequestID " +

                        "INNER JOIN Users U " +
                        "ON BR.BorrowerID = U.UserID " +

                        "INNER JOIN Assets A " +
                        "ON I.AssetID = A.AssetID " +

                        "INNER JOIN Equipment E " +
                        "ON A.EquipmentID = E.EquipmentID " +

                        "WHERE I.ReturnedAt IS NULL ";

                    string finalQuery =
                        "SELECT * FROM (" + query + ") AS IssueRecords " +
                        "WHERE (CAST(RequestID AS NVARCHAR(20)) LIKE @search " +
                        "OR BorrowerName LIKE @search " +
                        "OR CAST(AssetID AS NVARCHAR(20)) LIKE @search " +
                        "OR EquipmentName LIKE @search)";

                    if (cmbIssueStatus.Text != "All Status")
                    {
                        finalQuery += " AND IssueStatus = @status";
                    }

                    finalQuery +=
                        " ORDER BY RequestID DESC, AssetID DESC";

                    SqlCommand cmd = new SqlCommand(finalQuery, con);

                    cmd.Parameters.AddWithValue(
                        "@search",
                        "%" + txtSearchIssueRecord.Text.Trim() + "%");

                    if (cmbIssueStatus.Text != "All Status")
                    {
                        cmd.Parameters.AddWithValue(
                            "@status", cmbIssueStatus.Text);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    issueEquipmentDataGridView.DataSource = null;

                    colRequestID.DataPropertyName = "RequestID";

                    colBorrowerName.DataPropertyName = "BorrowerName";

                    colAssetID.DataPropertyName = "AssetID";

                    colEquipmentName.DataPropertyName = "EquipmentName";

                    colCollectionDate.DataPropertyName = "CollectionDate";

                    colFinalDueDate.DataPropertyName = "FinalDueDate";

                    colIssueStatus.DataPropertyName = "IssueStatus";

                    colRequestID.HeaderText = "Request ID";

                    colBorrowerName.HeaderText = "Borrower";

                    colAssetID.HeaderText = "Asset ID";

                    colEquipmentName.HeaderText = "Equipment";

                    colCollectionDate.HeaderText = "Collection Date";

                    colFinalDueDate.HeaderText = "Final Due Date";

                    colIssueStatus.HeaderText = "Status";

                    colCollectionDate.DefaultCellStyle.Format =
                        "dd MMM yyyy";

                    colFinalDueDate.DefaultCellStyle.Format =
                        "dd MMM yyyy";

                    issueEquipmentDataGridView.DataSource = dt;

                    issueEquipmentDataGridView.ClearSelection();

                    UpdateButtons();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load issue records.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // SEARCH ISSUE RECORD
        //

        private void txtSearchIssueRecord_TextChanged(
            object sender, EventArgs e)
        {
            LoadData();
        }

        //
        // FILTER ISSUE STATUS
        //

        private void cmbIssueStatus_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadData();
        }

        //
        // REFRESH ISSUE RECORDS
        //

        private void btnRefreshIssue_Click(
            object sender, EventArgs e)
        {
            isLoading = true;

            txtSearchIssueRecord.Clear();

            cmbIssueStatus.SelectedIndex = 0;

            isLoading = false;

            LoadCounts();

            LoadData();
        }

        //
        // UPDATE BUTTON STATUS
        //

        private void UpdateButtons()
        {
            btnViewIssueDetails.Enabled = false;

            btnIssueSelected.Enabled = false;

            if (issueEquipmentDataGridView.SelectedRows.Count == 0)
            {
                return;
            }

            DataRowView row =
                issueEquipmentDataGridView.SelectedRows[0].DataBoundItem
                as DataRowView;

            if (row == null)
            {
                return;
            }

            string status = Convert.ToString(row["IssueStatus"]);

            btnViewIssueDetails.Enabled = true;

            if (status == "Reserved")
            {
                btnIssueSelected.Enabled = true;
            }
        }

        private void issueEquipmentDataGridView_SelectionChanged(
            object sender, EventArgs e)
        {
            UpdateButtons();
        }

        //
        // VIEW ISSUE DETAILS
        //

        private void btnViewIssueDetails_Click(
            object sender, EventArgs e)
        {
            if (issueEquipmentDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an issue record.");

                return;
            }

            DataRowView row =
                issueEquipmentDataGridView.SelectedRows[0].DataBoundItem
                as DataRowView;

            if (row == null)
            {
                return;
            }

            int requestID = Convert.ToInt32(row["RequestID"]);

            int assetID = Convert.ToInt32(row["AssetID"]);

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query =
                        "SELECT " +
                        "BR.RequestID, " +
                        "U.FullName AS BorrowerName, " +
                        "U.Email, " +
                        "U.Phone, " +
                        "E.EquipmentName, " +
                        "A.AssetCode, " +
                        "A.SerialNumber, " +
                        "A.ConditionStatus, " +
                        "BR.ExpectedBorrowDate, " +
                        "BR.ExpectedReturnDate, " +
                        "BR.Purpose " +

                        "FROM BorrowRequests BR " +

                        "INNER JOIN Users U " +
                        "ON BR.BorrowerID = U.UserID " +

                        "INNER JOIN BorrowRequestItems I " +
                        "ON BR.RequestID = I.RequestID " +

                        "INNER JOIN Assets A " +
                        "ON A.AssetID = @assetID " +
                        "AND A.EquipmentID = I.EquipmentID " +

                        "INNER JOIN Equipment E " +
                        "ON A.EquipmentID = E.EquipmentID " +

                        "WHERE BR.RequestID = @requestID";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@requestID", requestID);

                    cmd.Parameters.AddWithValue("@assetID", assetID);

                    DataTable dt = new DataTable();

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Issue details not found.");

                        return;
                    }

                    DataRow details = dt.Rows[0];

                    MessageBox.Show(
                        "Request ID: " + details["RequestID"] + "\n\n" +
                        "Borrower: " + details["BorrowerName"] + "\n\n" +
                        "Email: " + details["Email"] + "\n\n" +
                        "Phone: " + details["Phone"] + "\n\n" +
                        "Equipment: " + details["EquipmentName"] + "\n\n" +
                        "Asset Code: " + details["AssetCode"] + "\n\n" +
                        "Serial Number: " + details["SerialNumber"] + "\n\n" +
                        "Condition: " + details["ConditionStatus"] + "\n\n" +
                        "Collection Date: " +
                        Convert.ToDateTime(details["ExpectedBorrowDate"])
                        .ToString("dd MMM yyyy") + "\n\n" +
                        "Final Due Date: " +
                        Convert.ToDateTime(details["ExpectedReturnDate"])
                        .ToString("dd MMM yyyy") + "\n\n" +
                        "Purpose: " + details["Purpose"],
                        "Issue Details",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load issue details.\n\n" + ex.Message,
                    "Details Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // ISSUE SELECTED EQUIPMENT
        //

        private void btnIssueSelected_Click(
            object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 2)
            {
                MessageBox.Show("Access denied.");

                return;
            }

            if (issueEquipmentDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a reserved asset.");

                return;
            }

            DataRowView row =
                issueEquipmentDataGridView.SelectedRows[0].DataBoundItem
                as DataRowView;

            if (row == null)
            {
                return;
            }

            if (Convert.ToString(row["IssueStatus"]) != "Reserved")
            {
                MessageBox.Show("This asset is not ready to issue.");

                return;
            }

            int requestID = Convert.ToInt32(row["RequestID"]);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to issue all reserved equipment " +
                "for Request ID: " + requestID + "?\n\n" +
                "The selected request will be issued to the borrower.",
                "Confirm Equipment Issue",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            IssueRequest(requestID);
        }

        //
        // PROCESS EQUIPMENT ISSUE
        //

        private void IssueRequest(int requestID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        SqlCommand checkRequest = new SqlCommand(
                            "SELECT ExpectedReturnDate " +
                            "FROM BorrowRequests WITH (UPDLOCK, HOLDLOCK) " +
                            "WHERE RequestID = @id " +
                            "AND RequestStatus = 'Approved'",
                            con, transaction);

                        checkRequest.Parameters.AddWithValue(
                            "@id", requestID);

                        object dueDate = checkRequest.ExecuteScalar();

                        if (dueDate == null)
                        {
                            throw new Exception(
                                "This borrow request is not approved.");
                        }

                        SqlCommand checkReservations = new SqlCommand(
                            "SELECT COUNT(*) " +
                            "FROM AssetReservations R " +
                            "INNER JOIN Assets A " +
                            "ON R.AssetID = A.AssetID " +
                            "INNER JOIN BorrowRequestItems I " +
                            "ON R.RequestItemID = I.RequestItemID " +
                            "WHERE I.RequestID = @id " +
                            "AND R.ReservationStatus = 'Active' " +
                            "AND A.AssetStatus = 'Available' " +
                            "AND A.ConditionStatus = 'Good'",
                            con, transaction);

                        checkReservations.Parameters.AddWithValue(
                            "@id", requestID);

                        int reservedCount = Convert.ToInt32(
                            checkReservations.ExecuteScalar());

                        if (reservedCount == 0)
                        {
                            throw new Exception(
                                "No active reserved equipment is available.");
                        }

                        SqlCommand checkExisting = new SqlCommand(
                            "SELECT COUNT(*) " +
                            "FROM BorrowTransactions " +
                            "WHERE RequestID = @id",
                            con, transaction);

                        checkExisting.Parameters.AddWithValue(
                            "@id", requestID);

                        if (Convert.ToInt32(
                            checkExisting.ExecuteScalar()) > 0)
                        {
                            throw new Exception(
                                "This request has already been issued.");
                        }

                        SqlCommand createTransaction = new SqlCommand(
                            "INSERT INTO BorrowTransactions " +
                            "(RequestID, IssuedBy, IssueDate, DueDate, " +
                            "TransactionStatus, IssueRemarks) " +
                            "VALUES " +
                            "(@requestID, @issuedBy, SYSDATETIME(), " +
                            "@dueDate, 'Active', @remarks); " +
                            "SELECT SCOPE_IDENTITY();",
                            con, transaction);

                        createTransaction.Parameters.AddWithValue(
                            "@requestID", requestID);

                        createTransaction.Parameters.AddWithValue(
                            "@issuedBy", Login.LoggedInUserID);

                        createTransaction.Parameters.AddWithValue(
                            "@dueDate", Convert.ToDateTime(dueDate));

                        createTransaction.Parameters.AddWithValue(
                            "@remarks",
                            "Equipment issued by Equipment Officer.");

                        int transactionID = Convert.ToInt32(
                            createTransaction.ExecuteScalar());

                        SqlCommand insertItems = new SqlCommand(
                            "INSERT INTO BorrowTransactionItems " +
                            "(TransactionID, RequestItemID, AssetID, IssueCondition) " +
                            "SELECT " +
                            "@transactionID, " +
                            "R.RequestItemID, " +
                            "R.AssetID, " +
                            "A.ConditionStatus " +
                            "FROM AssetReservations R " +
                            "INNER JOIN Assets A " +
                            "ON R.AssetID = A.AssetID " +
                            "INNER JOIN BorrowRequestItems I " +
                            "ON R.RequestItemID = I.RequestItemID " +
                            "WHERE I.RequestID = @requestID " +
                            "AND R.ReservationStatus = 'Active' " +
                            "AND A.AssetStatus = 'Available' " +
                            "AND A.ConditionStatus = 'Good'",
                            con, transaction);

                        insertItems.Parameters.AddWithValue(
                            "@transactionID", transactionID);

                        insertItems.Parameters.AddWithValue(
                            "@requestID", requestID);

                        int insertedItems = insertItems.ExecuteNonQuery();

                        if (insertedItems != reservedCount)
                        {
                            throw new Exception(
                                "Unable to issue all reserved equipment.");
                        }

                        SqlCommand updateAssets = new SqlCommand(
                            "UPDATE A " +
                            "SET A.AssetStatus = 'Borrowed' " +
                            "FROM Assets A " +
                            "INNER JOIN AssetReservations R " +
                            "ON A.AssetID = R.AssetID " +
                            "INNER JOIN BorrowRequestItems I " +
                            "ON R.RequestItemID = I.RequestItemID " +
                            "WHERE I.RequestID = @requestID " +
                            "AND R.ReservationStatus = 'Active' " +
                            "AND A.AssetStatus = 'Available' " +
                            "AND A.ConditionStatus = 'Good'",
                            con, transaction);

                        updateAssets.Parameters.AddWithValue(
                            "@requestID", requestID);

                        int updatedAssets = updateAssets.ExecuteNonQuery();

                        if (updatedAssets != reservedCount)
                        {
                            throw new Exception(
                                "Unable to update asset status.");
                        }

                        SqlCommand updateReservations = new SqlCommand(
                            "UPDATE R " +
                            "SET R.ReservationStatus = 'Issued' " +
                            "FROM AssetReservations R " +
                            "INNER JOIN BorrowRequestItems I " +
                            "ON R.RequestItemID = I.RequestItemID " +
                            "WHERE I.RequestID = @requestID " +
                            "AND R.ReservationStatus = 'Active'",
                            con, transaction);

                        updateReservations.Parameters.AddWithValue(
                            "@requestID", requestID);

                        int updatedReservations =
                            updateReservations.ExecuteNonQuery();

                        if (updatedReservations != reservedCount)
                        {
                            throw new Exception(
                                "Unable to update reservation status.");
                        }

                        transaction.Commit();

                        MessageBox.Show(
                            "Equipment Issued Successfully!\n\n" +
                            "Request ID: " + requestID + "\n" +
                            "Transaction ID: " + transactionID + "\n" +
                            "Total Assets Issued: " + insertedItems,
                            "Issue Successful",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch
                    {
                        transaction.Rollback();

                        throw;
                    }
                }

                LoadCounts();

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Equipment Issue Failed",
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
