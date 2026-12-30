
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace p
{
    public partial class ReturnEquipment : Form
    {
        string connectionString = "Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;";

        private bool isLoading = false;

        public ReturnEquipment()
        {
            InitializeComponent();

            // CONNECT FORM EVENTS

            this.Load -= ReturnEquipment_Load;
            this.Load += ReturnEquipment_Load;

            // CONNECT BUTTON EVENTS

            btnRefreshReturns.Click -= btnRefreshReturns_Click;
            btnRefreshReturns.Click += btnRefreshReturns_Click;

            btnViewReturnDetails.Click -= btnViewReturnDetails_Click;
            btnViewReturnDetails.Click += btnViewReturnDetails_Click;

            // CONNECT RECEIVE RETURN EVENT

            btnReceiveReturn.Click -= btnNewReturnRequest_Click;
            btnReceiveReturn.Click -= btnReceiveReturn_Click;
            btnReceiveReturn.Click += btnReceiveReturn_Click;

            // CONNECT DATAGRIDVIEW EVENTS

            returnEquipmentDataGridView.SelectionChanged -=
                returnEquipmentDataGridView_SelectionChanged;

            returnEquipmentDataGridView.SelectionChanged +=
                returnEquipmentDataGridView_SelectionChanged;

            // CONNECT SEARCH AND FILTER EVENTS

            txtSearchReturn.TextChanged -= txtSearchReturn_TextChanged;
            txtSearchReturn.TextChanged += txtSearchReturn_TextChanged;

            cmbReturnStatus.SelectedIndexChanged -=
                cmbReturnStatus_SelectedIndexChanged;

            cmbReturnStatus.SelectedIndexChanged +=
                cmbReturnStatus_SelectedIndexChanged;

            // SET BUTTON CURSOR

            btnBack.Cursor = Cursors.Hand;
            btnRefreshReturns.Cursor = Cursors.Hand;
            btnViewReturnDetails.Cursor = Cursors.Hand;
            btnReceiveReturn.Cursor = Cursors.Hand;
        }

        //
        // FORM LOAD
        //

        private void ReturnEquipment_Load(object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 2)
            {
                MessageBox.Show("Access denied.");

                ReturnEquipmentContentPanel.Enabled = false;

                return;
            }

            isLoading = true;

            cmbReturnStatus.SelectedIndex = 0;

            returnEquipmentDataGridView.AutoGenerateColumns = false;

            returnEquipmentDataGridView.ReadOnly = true;

            returnEquipmentDataGridView.MultiSelect = false;

            returnEquipmentDataGridView.AllowUserToAddRows = false;

            returnEquipmentDataGridView.AllowUserToDeleteRows = false;

            returnEquipmentDataGridView.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            returnEquipmentDataGridView.RowHeadersVisible = false;

            returnEquipmentDataGridView.EnableHeadersVisualStyles = false;

            returnEquipmentDataGridView.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(40, 52, 77);

            returnEquipmentDataGridView.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            returnEquipmentDataGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(40, 52, 77);

            returnEquipmentDataGridView.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Color.White;

            returnEquipmentDataGridView.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(36, 90, 154);

            returnEquipmentDataGridView.DefaultCellStyle.SelectionForeColor =
                Color.White;

            isLoading = false;

            LoadCounts();

            LoadData();

            UpdateButtons();
        }

        //
        // LOAD RETURN SUMMARY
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
                        "FROM BorrowTransactionItems I " +
                        "INNER JOIN BorrowTransactions T " +
                        "ON I.TransactionID = T.TransactionID " +
                        "WHERE I.ItemStatus = 'Issued' " +
                        "AND I.ReturnedAt IS NULL) AS PendingReturns, " +

                        "(SELECT COUNT(*) " +
                        "FROM BorrowTransactionItems I " +
                        "INNER JOIN BorrowTransactions T " +
                        "ON I.TransactionID = T.TransactionID " +
                        "WHERE I.ItemStatus = 'Issued' " +
                        "AND I.ReturnedAt IS NULL " +
                        "AND T.DueDate < SYSDATETIME()) AS OverdueEquipment, " +

                        "(SELECT COUNT(*) " +
                        "FROM BorrowTransactionItems " +
                        "WHERE ItemStatus = 'Returned' " +
                        "AND ReturnedAt IS NOT NULL " +
                        "AND CAST(ReturnedAt AS DATE) = CAST(GETDATE() AS DATE)) " +
                        "AS ReturnedToday";

                    SqlCommand cmd = new SqlCommand(query, con);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblPendingReturnsCount.Text =
                            reader["PendingReturns"].ToString();

                        lblOverdueEquipmentCount.Text =
                            reader["OverdueEquipment"].ToString();

                        lblReturnedTodayCount.Text =
                            reader["ReturnedToday"].ToString();
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load return summary.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // LOAD RETURN RECORDS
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

                        "I.TransactionItemID AS ReturnID, " +

                        "T.TransactionID, " +

                        "T.RequestID, " +

                        "U.FullName AS BorrowerName, " +

                        "A.AssetID, " +

                        "E.EquipmentName, " +

                        "T.IssueDate, " +

                        "T.DueDate, " +

                        "BR.RequestDate, " +

                        "I.ItemStatus, " +

                        "I.IssueCondition, " +

                        "I.ReturnCondition, " +

                        "I.ReturnedAt, " +

                        "I.ReturnRemarks, " +

                        "I.ReceivedBy, " +

                        "CASE " +

                        "WHEN I.ItemStatus = 'Returned' " +
                        "THEN 'Returned' " +

                        "WHEN T.DueDate < SYSDATETIME() " +
                        "THEN 'Overdue' " +

                        "ELSE 'Issued' END AS ReturnStatus " +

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
                        "ON A.EquipmentID = E.EquipmentID) AS ReturnList " +

                        "WHERE " +

                        "(CAST(ReturnID AS NVARCHAR(20)) LIKE @search " +
                        "OR CAST(RequestID AS NVARCHAR(20)) LIKE @search " +
                        "OR BorrowerName LIKE @search " +
                        "OR CAST(AssetID AS NVARCHAR(20)) LIKE @search " +
                        "OR EquipmentName LIKE @search)";

                    if (cmbReturnStatus.Text != "All Status")
                    {
                        query += " AND ReturnStatus = @status";
                    }

                    query += " ORDER BY ReturnID DESC";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@search",
                        "%" + txtSearchReturn.Text.Trim() + "%");

                    if (cmbReturnStatus.Text != "All Status")
                    {
                        cmd.Parameters.AddWithValue(
                            "@status", cmbReturnStatus.Text);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    // SET DATAGRIDVIEW DATA SOURCE

                    returnEquipmentDataGridView.DataSource = null;

                    colReturnID.DataPropertyName = "ReturnID";

                    colBorrowerName.DataPropertyName = "BorrowerName";

                    colAssetID.DataPropertyName = "AssetID";

                    colEquipmentName.DataPropertyName = "EquipmentName";

                    colIssueDate.DataPropertyName = "IssueDate";

                    colDueDate.DataPropertyName = "DueDate";

                    colReturnRequestDate.DataPropertyName = "RequestDate";

                    colReturnStatus.DataPropertyName = "ReturnStatus";

                    returnEquipmentDataGridView.DataSource = dt;

                    // SET DATE FORMAT

                    colIssueDate.DefaultCellStyle.Format = "dd MMM yyyy";

                    colDueDate.DefaultCellStyle.Format = "dd MMM yyyy";

                    colReturnRequestDate.DefaultCellStyle.Format = "dd MMM yyyy";

                    // SET COLUMN WIDTH

                    colReturnID.FillWeight = 75;

                    colBorrowerName.FillWeight = 110;

                    colAssetID.FillWeight = 75;

                    colEquipmentName.FillWeight = 120;

                    colIssueDate.FillWeight = 95;

                    colDueDate.FillWeight = 95;

                    colReturnRequestDate.FillWeight = 105;

                    colReturnStatus.FillWeight = 100;

                    // SELECT FIRST ROW

                    if (returnEquipmentDataGridView.Rows.Count > 0)
                    {
                        returnEquipmentDataGridView.ClearSelection();

                        returnEquipmentDataGridView.Rows[0].Selected = true;

                        returnEquipmentDataGridView.CurrentCell =
                            returnEquipmentDataGridView.Rows[0]
                            .Cells["colReturnID"];
                    }
                    else
                    {
                        returnEquipmentDataGridView.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load return records.\n\n" + ex.Message,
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
        // SEARCH RETURN RECORD
        //

        private void txtSearchReturn_TextChanged(
            object sender, EventArgs e)
        {
            LoadData();
        }

        //
        // FILTER RETURN STATUS
        //

        private void cmbReturnStatus_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadData();
        }

        //
        // REFRESH RETURN RECORDS
        //

        private void btnRefreshReturns_Click(
            object sender, EventArgs e)
        {
            isLoading = true;

            txtSearchReturn.Clear();

            cmbReturnStatus.SelectedIndex = 0;

            isLoading = false;

            LoadCounts();

            LoadData();
        }

        //
        // GET SELECTED RETURN RECORD
        //

        private DataRow GetSelectedReturn()
        {
            if (returnEquipmentDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please select a return record.");

                return null;
            }

            DataRowView row =
                returnEquipmentDataGridView.CurrentRow.DataBoundItem
                as DataRowView;

            if (row == null)
            {
                MessageBox.Show("Unable to read selected return record.");

                return null;
            }

            return row.Row;
        }

        //
        // UPDATE BUTTON STATUS
        //

        private void UpdateButtons()
        {
            btnViewReturnDetails.Enabled = false;

            btnReceiveReturn.Enabled = false;

            if (returnEquipmentDataGridView.CurrentRow == null)
            {
                return;
            }

            DataRowView row =
                returnEquipmentDataGridView.CurrentRow.DataBoundItem
                as DataRowView;

            if (row == null)
            {
                return;
            }

            string status =
                Convert.ToString(row["ReturnStatus"]);

            btnViewReturnDetails.Enabled = true;

            if (status == "Issued" || status == "Overdue")
            {
                btnReceiveReturn.Enabled = true;
            }
        }

        private void returnEquipmentDataGridView_SelectionChanged(
            object sender, EventArgs e)
        {
            UpdateButtons();
        }

        //
        // VIEW RETURN DETAILS
        //

        private void btnViewReturnDetails_Click(
            object sender, EventArgs e)
        {
            DataRow row = GetSelectedReturn();

            if (row == null)
            {
                return;
            }

            string details =
                "Return ID: " + row["ReturnID"] + "\n\n" +

                "Transaction ID: " + row["TransactionID"] + "\n\n" +

                "Request ID: " + row["RequestID"] + "\n\n" +

                "Borrower: " + row["BorrowerName"] + "\n\n" +

                "Asset ID: " + row["AssetID"] + "\n\n" +

                "Equipment: " + row["EquipmentName"] + "\n\n" +

                "Issue Date: " +
                Convert.ToDateTime(row["IssueDate"])
                .ToString("dd MMM yyyy") + "\n\n" +

                "Due Date: " +
                Convert.ToDateTime(row["DueDate"])
                .ToString("dd MMM yyyy") + "\n\n" +

                "Request Date: " +
                Convert.ToDateTime(row["RequestDate"])
                .ToString("dd MMM yyyy") + "\n\n" +

                "Issue Condition: " + row["IssueCondition"] + "\n\n" +

                "Return Status: " + row["ReturnStatus"];

            if (row["ReturnCondition"] != DBNull.Value)
            {
                details +=
                    "\n\nReturn Condition: " +
                    row["ReturnCondition"];
            }

            if (row["ReturnedAt"] != DBNull.Value)
            {
                details +=
                    "\n\nReturned At: " +
                    Convert.ToDateTime(row["ReturnedAt"])
                    .ToString("dd MMM yyyy hh:mm tt");
            }

            if (row["ReturnRemarks"] != DBNull.Value)
            {
                details +=
                    "\n\nReturn Remarks: " +
                    row["ReturnRemarks"];
            }

            MessageBox.Show(
                details,
                "Return Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        //
        // RECEIVE RETURN
        //

        private void btnReceiveReturn_Click(
            object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 2)
            {
                MessageBox.Show("Access denied.");

                return;
            }

            DataRow row = GetSelectedReturn();

            if (row == null)
            {
                return;
            }

            string status =
                Convert.ToString(row["ReturnStatus"]);

            if (status != "Issued" && status != "Overdue")
            {
                MessageBox.Show(
                    "This equipment has already been returned.");

                return;
            }

            int returnID = Convert.ToInt32(row["ReturnID"]);

            int transactionID =
                Convert.ToInt32(row["TransactionID"]);

            int assetID = Convert.ToInt32(row["AssetID"]);

            string equipmentName =
                Convert.ToString(row["EquipmentName"]);

            // SELECT RETURN CONDITION

            DialogResult conditionResult = MessageBox.Show(
                "Equipment: " + equipmentName + "\n\n" +

                "Select the physical condition of the returned equipment.\n\n" +

                "YES = Good Condition\n" +

                "NO = Unrepairable\n\n" +

                "CANCEL = Cancel Return",

                "Equipment Condition Inspection",

                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (conditionResult == DialogResult.Cancel)
            {
                return;
            }

            string returnCondition;

            string assetStatus;

            string remarks;

            if (conditionResult == DialogResult.Yes)
            {
                returnCondition = "Good";

                assetStatus = "Available";

                remarks = "Equipment returned in good condition.";
            }
            else
            {
                returnCondition = "Unrepairable";

                assetStatus = "Under Maintenance";

                remarks = "Equipment returned in unrepairable condition. Maintenance inspection required.";
            }

            DialogResult confirm = MessageBox.Show(
                "Confirm equipment return?\n\n" +

                "Equipment: " + equipmentName + "\n\n" +

                "Return Condition: " + returnCondition + "\n\n" +

                "New Asset Status: " + assetStatus,

                "Confirm Return",

                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            ProcessReturn(
                returnID,
                transactionID,
                assetID,
                returnCondition,
                assetStatus,
                remarks);
        }

        //
        // PROCESS EQUIPMENT RETURN
        //

        private void ProcessReturn(
            int returnID,
            int transactionID,
            int assetID,
            string returnCondition,
            string assetStatus,
            string remarks)
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        // UPDATE RETURN ITEM

                        SqlCommand updateItem = new SqlCommand(
                            "UPDATE BorrowTransactionItems " +

                            "SET ReturnCondition = @condition, " +

                            "ReturnedAt = SYSDATETIME(), " +

                            "ReceivedBy = @receivedBy, " +

                            "ItemStatus = 'Returned', " +

                            "ReturnRemarks = @remarks " +

                            "WHERE TransactionItemID = @returnID " +

                            "AND TransactionID = @transactionID " +

                            "AND ItemStatus = 'Issued' " +

                            "AND ReturnedAt IS NULL",

                            con, transaction);

                        updateItem.Parameters.AddWithValue(
                            "@condition", returnCondition);

                        updateItem.Parameters.AddWithValue(
                            "@receivedBy", Login.LoggedInUserID);

                        updateItem.Parameters.AddWithValue(
                            "@remarks", remarks);

                        updateItem.Parameters.AddWithValue(
                            "@returnID", returnID);

                        updateItem.Parameters.AddWithValue(
                            "@transactionID", transactionID);

                        int itemUpdated = updateItem.ExecuteNonQuery();

                        if (itemUpdated != 1)
                        {
                            throw new Exception(
                                "Return record could not be updated. " +
                                "It may already have been returned.");
                        }

                        // UPDATE ASSET STATUS

                        SqlCommand updateAsset = new SqlCommand(
                            "UPDATE Assets " +

                            "SET AssetStatus = @assetStatus, " +

                            "ConditionStatus = @condition " +

                            "WHERE AssetID = @assetID " +

                            "AND AssetStatus = 'Borrowed'",

                            con, transaction);

                        updateAsset.Parameters.AddWithValue(
                            "@assetStatus", assetStatus);

                        updateAsset.Parameters.AddWithValue(
                            "@condition", returnCondition);

                        updateAsset.Parameters.AddWithValue(
                            "@assetID", assetID);

                        int assetUpdated = updateAsset.ExecuteNonQuery();

                        if (assetUpdated != 1)
                        {
                            throw new Exception(
                                "Asset status could not be updated.");
                        }

                        // CHECK REMAINING ISSUED ITEMS

                        SqlCommand checkRemaining = new SqlCommand(
                            "SELECT COUNT(*) " +

                            "FROM BorrowTransactionItems " +

                            "WHERE TransactionID = @transactionID " +

                            "AND ItemStatus = 'Issued' " +

                            "AND ReturnedAt IS NULL",

                            con, transaction);

                        checkRemaining.Parameters.AddWithValue(
                            "@transactionID", transactionID);

                        int remainingItems =
                            Convert.ToInt32(
                                checkRemaining.ExecuteScalar());

                        // UPDATE TRANSACTION STATUS

                        string transactionStatus;

                        if (remainingItems == 0)
                        {
                            transactionStatus = "Returned";
                        }
                        else
                        {
                            transactionStatus = "Partially Returned";
                        }

                        SqlCommand updateTransaction = new SqlCommand(
                            "UPDATE BorrowTransactions " +

                            "SET TransactionStatus = @status " +

                            "WHERE TransactionID = @transactionID",

                            con, transaction);

                        updateTransaction.Parameters.AddWithValue(
                            "@status", transactionStatus);

                        updateTransaction.Parameters.AddWithValue(
                            "@transactionID", transactionID);

                        updateTransaction.ExecuteNonQuery();

                        // COMMIT TRANSACTION

                        transaction.Commit();

                        MessageBox.Show(
                            "Equipment Returned Successfully!\n\n" +

                            "Return ID: " + returnID + "\n\n" +

                            "Asset ID: " + assetID + "\n\n" +

                            "Return Condition: " + returnCondition + "\n\n" +

                            "Asset Status: " + assetStatus + "\n\n" +

                            "Transaction Status: " + transactionStatus,

                            "Return Successful",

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
                    "Unable to receive equipment return.\n\n" + ex.Message,
                    "Return Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // COMPATIBILITY WITH DESIGNER EVENT
        //

        private void btnNewReturnRequest_Click(
            object sender, EventArgs e)
        {
            btnReceiveReturn_Click(sender, e);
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
