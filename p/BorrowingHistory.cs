
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace p
{
    public partial class BorrowingHistory : Form
    {
        private string connectionString =
            "Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;" +
            "Initial Catalog=AssetFlowDB;" +
            "User ID=sa;Password=YOUR_SQL_PASSWORD;TrustServerCertificate=True;";

        private bool isLoading = false;

        public BorrowingHistory()
        {
            InitializeComponent();

            btnRefreshHistory.Click += btnRefreshHistory_Click;
            btnViewDetails.Click += btnViewDetails_Click;

            txtSearchHistory.TextChanged += txtSearchHistory_TextChanged;
            cmbReturnStatus.SelectedIndexChanged += cmbReturnStatus_SelectedIndexChanged;
            cmbDateRange.SelectedIndexChanged += cmbDateRange_SelectedIndexChanged;

            borrowingHistoryDataGridView.SelectionChanged +=
                borrowingHistoryDataGridView_SelectionChanged;
        }

        //
        // FORM LOAD
        //

        private void BorrowingHistory_Load(object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 3)
            {
                MessageBox.Show("Access denied.");
                BorrowingHistoryContentPanel.Enabled = false;
                return;
            }

            isLoading = true;

            cmbReturnStatus.SelectedIndex = 0;
            cmbDateRange.SelectedIndex = 0;

            borrowingHistoryDataGridView.AutoGenerateColumns = false;
            borrowingHistoryDataGridView.ReadOnly = true;
            borrowingHistoryDataGridView.MultiSelect = false;
            borrowingHistoryDataGridView.AllowUserToAddRows = false;
            borrowingHistoryDataGridView.AllowUserToDeleteRows = false;

            borrowingHistoryDataGridView.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            borrowingHistoryDataGridView.RowHeadersVisible = false;

            borrowingHistoryDataGridView.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // ADD HIDDEN TRANSACTION ITEM ID COLUMN

            if (!borrowingHistoryDataGridView.Columns.Contains(
                "colTransactionItemID"))
            {
                DataGridViewTextBoxColumn hiddenColumn =
                    new DataGridViewTextBoxColumn();

                hiddenColumn.Name = "colTransactionItemID";
                hiddenColumn.DataPropertyName = "TransactionItemID";
                hiddenColumn.Visible = false;

                borrowingHistoryDataGridView.Columns.Add(hiddenColumn);
            }

            // BIND DESIGNER COLUMNS

            colBorrowingID.DataPropertyName = "TransactionID";
            colAssetID.DataPropertyName = "AssetID";
            colEquipmentName.DataPropertyName = "EquipmentName";
            colIssueDate.DataPropertyName = "IssueDate";
            colDueDate.DataPropertyName = "DueDate";
            colActualReturnDate.DataPropertyName = "ReturnedAt";
            colReturnCondition.DataPropertyName = "ReturnCondition";
            colReturnStatus.DataPropertyName = "ReturnStatus";

            colIssueDate.DefaultCellStyle.Format = "dd MMM yyyy";
            colDueDate.DefaultCellStyle.Format = "dd MMM yyyy";
            colActualReturnDate.DefaultCellStyle.Format = "dd MMM yyyy hh:mm tt";

            isLoading = false;

            LoadSummary();
            LoadHistory();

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

                    COUNT(DISTINCT BT.TransactionID) AS TotalBorrowings,

                    SUM(CASE
                        WHEN BTI.ItemStatus = 'Returned'
                        AND BTI.ReturnedAt IS NOT NULL
                        AND CAST(BTI.ReturnedAt AS DATE)
                            <= CAST(BT.DueDate AS DATE)
                        THEN 1 ELSE 0
                    END) AS OnTimeReturns,

                    SUM(CASE
                        WHEN BTI.ItemStatus = 'Returned'
                        AND BTI.ReturnedAt IS NOT NULL
                        AND CAST(BTI.ReturnedAt AS DATE)
                            > CAST(BT.DueDate AS DATE)
                        THEN 1 ELSE 0
                    END) AS LateReturns

                    FROM BorrowTransactions BT

                    INNER JOIN BorrowRequests BR
                        ON BT.RequestID = BR.RequestID

                    INNER JOIN BorrowTransactionItems BTI
                        ON BT.TransactionID = BTI.TransactionID

                    WHERE BR.BorrowerID = @borrowerID;
                    ";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@borrowerID", Login.LoggedInUserID);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblTotalBorrowingsCount.Text =
                            reader["TotalBorrowings"].ToString();

                        lblOnTimeReturnsCount.Text =
                            reader["OnTimeReturns"] == DBNull.Value
                            ? "0"
                            : reader["OnTimeReturns"].ToString();

                        lblLateReturnsCount.Text =
                            reader["LateReturns"] == DBNull.Value
                            ? "0"
                            : reader["LateReturns"].ToString();
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load borrowing summary.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // LOAD BORROWING HISTORY TABLE
        //

        private void LoadHistory()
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

                        BT.TransactionID,

                        BTI.TransactionItemID,

                        BTI.AssetID,

                        A.AssetCode,

                        E.EquipmentName,

                        BT.IssueDate,

                        BT.DueDate,

                        BTI.ReturnedAt,

                        BTI.ReturnCondition,

                        CASE

                            WHEN BTI.ItemStatus = 'Returned'
                            AND BTI.ReturnedAt IS NOT NULL
                            AND CAST(BTI.ReturnedAt AS DATE)
                                <= CAST(BT.DueDate AS DATE)
                                THEN 'Returned On Time'

                            WHEN BTI.ItemStatus = 'Returned'
                                THEN 'Returned Late'

                            WHEN CAST(BT.DueDate AS DATE)
                                < CAST(GETDATE() AS DATE)
                                THEN 'Overdue'

                            ELSE 'Currently Issued'

                        END AS ReturnStatus

                    FROM BorrowTransactions BT

                    INNER JOIN BorrowRequests BR
                        ON BT.RequestID = BR.RequestID

                    INNER JOIN BorrowTransactionItems BTI
                        ON BT.TransactionID = BTI.TransactionID

                    INNER JOIN Assets A
                        ON BTI.AssetID = A.AssetID

                    INNER JOIN Equipment E
                        ON A.EquipmentID = E.EquipmentID

                    WHERE BR.BorrowerID = @borrowerID

                    AND (
                        CAST(BT.TransactionID AS NVARCHAR(20)) LIKE @search

                        OR CAST(BTI.AssetID AS NVARCHAR(20)) LIKE @search

                        OR A.AssetCode LIKE @search

                        OR E.EquipmentName LIKE @search
                    )
                    ";

                    // RETURN STATUS FILTER

                    if (cmbReturnStatus.Text == "Returned On Time")
                    {
                        query += @"
                        AND BTI.ItemStatus = 'Returned'
                        AND BTI.ReturnedAt IS NOT NULL
                        AND CAST(BTI.ReturnedAt AS DATE)
                            <= CAST(BT.DueDate AS DATE)";
                    }
                    else if (cmbReturnStatus.Text == "Returned Late")
                    {
                        query += @"
                        AND BTI.ItemStatus = 'Returned'
                        AND BTI.ReturnedAt IS NOT NULL
                        AND CAST(BTI.ReturnedAt AS DATE)
                            > CAST(BT.DueDate AS DATE)";
                    }

                    // DATE RANGE FILTER

                    if (cmbDateRange.Text == "Last 30 Days")
                    {
                        query += " AND BT.IssueDate >= @dateFrom";
                    }
                    else if (cmbDateRange.Text == "Last 90 Days")
                    {
                        query += " AND BT.IssueDate >= @dateFrom";
                    }
                    else if (cmbDateRange.Text == "This Year")
                    {
                        query += " AND BT.IssueDate >= @dateFrom";
                    }

                    query += @"
                    ORDER BY BT.IssueDate DESC,
                             BT.TransactionID DESC";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@borrowerID", Login.LoggedInUserID);

                    cmd.Parameters.AddWithValue(
                        "@search",
                        "%" + txtSearchHistory.Text.Trim() + "%");

                    if (cmbDateRange.Text == "Last 30 Days")
                    {
                        cmd.Parameters.AddWithValue(
                            "@dateFrom", DateTime.Today.AddDays(-30));
                    }
                    else if (cmbDateRange.Text == "Last 90 Days")
                    {
                        cmd.Parameters.AddWithValue(
                            "@dateFrom", DateTime.Today.AddDays(-90));
                    }
                    else if (cmbDateRange.Text == "This Year")
                    {
                        cmd.Parameters.AddWithValue(
                            "@dateFrom",
                            new DateTime(DateTime.Today.Year, 1, 1));
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    borrowingHistoryDataGridView.DataSource = null;

                    borrowingHistoryDataGridView.DataSource = dt;

                    // HIDE INTERNAL COLUMN

                    borrowingHistoryDataGridView.Columns[
                        "colTransactionItemID"].Visible = false;

                    // DATE FORMATS

                    colIssueDate.DefaultCellStyle.Format = "dd MMM yyyy";
                    colDueDate.DefaultCellStyle.Format = "dd MMM yyyy";

                    colActualReturnDate.DefaultCellStyle.Format =
                        "dd MMM yyyy hh:mm tt";

                    // SELECT FIRST ROW

                    if (borrowingHistoryDataGridView.Rows.Count > 0)
                    {
                        borrowingHistoryDataGridView.ClearSelection();

                        borrowingHistoryDataGridView.Rows[0].Selected = true;

                        borrowingHistoryDataGridView.CurrentCell =
                            borrowingHistoryDataGridView.Rows[0]
                            .Cells["colBorrowingID"];
                    }
                    else
                    {
                        borrowingHistoryDataGridView.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load borrowing history.\n\n" + ex.Message,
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
        // SEARCH
        //

        private void txtSearchHistory_TextChanged(
            object sender, EventArgs e)
        {
            LoadHistory();
        }

        //
        // RETURN STATUS FILTER
        //

        private void cmbReturnStatus_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadHistory();
        }

        //
        // DATE RANGE FILTER
        //

        private void cmbDateRange_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadHistory();
        }

        //
        // REFRESH
        //

        private void btnRefreshHistory_Click(
            object sender, EventArgs e)
        {
            isLoading = true;

            txtSearchHistory.Clear();

            cmbReturnStatus.SelectedIndex = 0;

            cmbDateRange.SelectedIndex = 0;

            isLoading = false;

            LoadSummary();
            LoadHistory();
        }

        //
        // GET SELECTED RECORD
        //

        private DataRow GetSelectedRecord()
        {
            if (borrowingHistoryDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please select a borrowing record.");
                return null;
            }

            DataRowView row =
                borrowingHistoryDataGridView.CurrentRow.DataBoundItem
                as DataRowView;

            return row == null ? null : row.Row;
        }

        //
        // UPDATE BUTTON
        //

        private void UpdateButtons()
        {
            btnViewDetails.Enabled =
                borrowingHistoryDataGridView.CurrentRow != null;
        }

        private void borrowingHistoryDataGridView_SelectionChanged(
            object sender, EventArgs e)
        {
            UpdateButtons();
        }

        //
        // VIEW DETAILS
        //

        private void btnViewDetails_Click(
            object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 3)
            {
                MessageBox.Show("Access denied.");
                return;
            }

            DataRow row = GetSelectedRecord();

            if (row == null)
                return;

            int itemID =
                Convert.ToInt32(row["TransactionItemID"]);

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"
                    SELECT

                        BT.TransactionID,
                        BT.RequestID,
                        BT.IssuedBy,
                        BT.IssueDate,
                        BT.DueDate,
                        BT.TransactionStatus,
                        BT.IssueRemarks,

                        BTI.TransactionItemID,
                        BTI.AssetID,
                        A.AssetCode,
                        E.EquipmentName,
                        E.Brand,
                        E.Model,

                        BTI.IssueCondition,
                        BTI.ReturnCondition,
                        BTI.ReturnedAt,
                        BTI.ReceivedBy,
                        BTI.ItemStatus,
                        BTI.ReturnRemarks

                    FROM BorrowTransactions BT

                    INNER JOIN BorrowRequests BR
                        ON BT.RequestID = BR.RequestID

                    INNER JOIN BorrowTransactionItems BTI
                        ON BT.TransactionID = BTI.TransactionID

                    INNER JOIN Assets A
                        ON BTI.AssetID = A.AssetID

                    INNER JOIN Equipment E
                        ON A.EquipmentID = E.EquipmentID

                    WHERE BTI.TransactionItemID = @itemID

                    AND BR.BorrowerID = @borrowerID;
                    ";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@itemID", itemID);

                    cmd.Parameters.AddWithValue(
                        "@borrowerID", Login.LoggedInUserID);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (!reader.Read())
                    {
                        reader.Close();
                        MessageBox.Show("Record not found.");
                        return;
                    }

                    StringBuilder details = new StringBuilder();

                    details.AppendLine("BORROWING DETAILS");
                    details.AppendLine("------------------------------");

                    details.AppendLine(
                        "Borrowing ID: " + reader["TransactionID"]);

                    details.AppendLine(
                        "Request ID: " + reader["RequestID"]);

                    details.AppendLine(
                        "Transaction Item ID: " + reader["TransactionItemID"]);

                    details.AppendLine(
                        "Asset Code: " + reader["AssetCode"]);

                    details.AppendLine(
                        "Equipment: " + reader["EquipmentName"]);

                    details.AppendLine(
                        "Brand: " + reader["Brand"]);

                    details.AppendLine(
                        "Model: " + reader["Model"]);

                    details.AppendLine();

                    details.AppendLine("ISSUE INFORMATION");
                    details.AppendLine("------------------------------");

                    details.AppendLine(
                        "Issue Date: " +
                        Convert.ToDateTime(reader["IssueDate"])
                        .ToString("dd MMM yyyy hh:mm tt"));

                    details.AppendLine(
                        "Due Date: " +
                        Convert.ToDateTime(reader["DueDate"])
                        .ToString("dd MMM yyyy"));

                    details.AppendLine(
                        "Issue Condition: " + reader["IssueCondition"]);

                    details.AppendLine();

                    details.AppendLine("RETURN INFORMATION");
                    details.AppendLine("------------------------------");

                    details.AppendLine(
                        "Return Date: " +
                        (reader["ReturnedAt"] == DBNull.Value
                        ? "Not Returned Yet"
                        : Convert.ToDateTime(reader["ReturnedAt"])
                        .ToString("dd MMM yyyy hh:mm tt")));

                    details.AppendLine(
                        "Return Condition: " +
                        (reader["ReturnCondition"] == DBNull.Value
                        ? "Not Returned Yet"
                        : reader["ReturnCondition"].ToString()));

                    details.AppendLine(
                        "Item Status: " + reader["ItemStatus"]);

                    details.AppendLine(
                        "Transaction Status: " + reader["TransactionStatus"]);

                    details.AppendLine(
                        "Issue Remarks: " +
                        (reader["IssueRemarks"] == DBNull.Value
                        ? "None"
                        : reader["IssueRemarks"].ToString()));

                    details.AppendLine(
                        "Return Remarks: " +
                        (reader["ReturnRemarks"] == DBNull.Value
                        ? "None"
                        : reader["ReturnRemarks"].ToString()));

                    reader.Close();

                    MessageBox.Show(
                        details.ToString(),
                        "Borrowing Details",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load details.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // BACK TO DASHBOARD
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
