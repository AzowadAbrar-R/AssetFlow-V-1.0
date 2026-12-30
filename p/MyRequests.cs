
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace p
{
    public partial class MyRequests : Form
    {
        string connectionString = "Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;";

        private bool isLoading = false;

        public MyRequests()
        {
            InitializeComponent();

            // CONNECT BUTTON EVENTS

            btnRefreshRequests.Click -= btnRefreshRequests_Click;
            btnRefreshRequests.Click += btnRefreshRequests_Click;

            btnViewDetails.Click -= btnViewDetails_Click;
            btnViewDetails.Click += btnViewDetails_Click;

            btnBack.Click -= btnBack_Click;
            btnBack.Click += btnBack_Click;

            // CONNECT SEARCH AND FILTER EVENTS

            txtSearchRequest.TextChanged -= txtSearchRequest_TextChanged;
            txtSearchRequest.TextChanged += txtSearchRequest_TextChanged;

            cmbRequestStatus.SelectedIndexChanged -= cmbRequestStatus_SelectedIndexChanged;
            cmbRequestStatus.SelectedIndexChanged += cmbRequestStatus_SelectedIndexChanged;

            // CONNECT DATAGRIDVIEW EVENT

            myRequestsDataGridView.SelectionChanged +=
                myRequestsDataGridView_SelectionChanged;

            // SET BUTTON CURSOR

            btnBack.Cursor = Cursors.Hand;
            btnRefreshRequests.Cursor = Cursors.Hand;
            btnViewDetails.Cursor = Cursors.Hand;
        }

        //
        // FORM LOAD
        //

        private void MyRequests_Load(object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 3)
            {
                MessageBox.Show("Access denied.");

                MyRequestsContentPanel.Enabled = false;

                return;
            }

            isLoading = true;

            // SET DEFAULT STATUS

            cmbRequestStatus.SelectedIndex = 0;

            // SET DATAGRIDVIEW

            myRequestsDataGridView.AutoGenerateColumns = true;

            myRequestsDataGridView.ReadOnly = true;

            myRequestsDataGridView.MultiSelect = false;

            myRequestsDataGridView.AllowUserToAddRows = false;

            myRequestsDataGridView.AllowUserToDeleteRows = false;

            myRequestsDataGridView.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            myRequestsDataGridView.RowHeadersVisible = false;

            myRequestsDataGridView.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            myRequestsDataGridView.EnableHeadersVisualStyles = false;

            myRequestsDataGridView.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(40, 52, 77);

            myRequestsDataGridView.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            myRequestsDataGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(40, 52, 77);

            myRequestsDataGridView.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Color.White;

            myRequestsDataGridView.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(36, 90, 154);

            myRequestsDataGridView.DefaultCellStyle.SelectionForeColor =
                Color.White;

            isLoading = false;

            LoadCounts();

            LoadData();

            UpdateButtons();
        }

        //
        // LOAD MY REQUEST SUMMARY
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

                        "SUM(CASE WHEN RequestStatus = 'Pending' " +
                        "THEN 1 ELSE 0 END) AS PendingRequests, " +

                        "SUM(CASE WHEN RequestStatus = 'Approved' " +
                        "THEN 1 ELSE 0 END) AS ApprovedRequests, " +

                        "SUM(CASE WHEN RequestStatus = 'Rejected' " +
                        "THEN 1 ELSE 0 END) AS RejectedRequests " +

                        "FROM BorrowRequests " +

                        "WHERE BorrowerID = @borrowerID";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@borrowerID", Login.LoggedInUserID);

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
        // LOAD MY BORROW REQUESTS
        //

        private void LoadData()
        {
            if (isLoading || Login.LoggedInRoleID != 3)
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

                        "R.RequestID, " +

                        "R.BorrowerName, " +

                        "R.RequestDate, " +

                        "R.ExpectedBorrowDate, " +

                        "R.ExpectedReturnDate, " +

                        "R.Purpose, " +

                        "R.RequestStatus, " +

                        "R.TotalRequestedQuantity, " +

                        "R.TotalApprovedQuantity, " +

                        "R.ReviewRemarks, " +

                        "R.ReviewedAt, " +

                        "R.ReviewedByName, " +

                        "CASE " +

                        "WHEN EXISTS " +

                        "(SELECT 1 FROM BorrowTransactions T " +

                        "WHERE T.RequestID = R.RequestID) " +

                        "THEN 'Issued' " +

                        "ELSE R.RequestStatus END AS DisplayStatus " +

                        "FROM vw_BorrowRequests R " +

                        "WHERE R.BorrowerID = @borrowerID) AS MyRequestList " +

                        "WHERE " +

                        "(CAST(RequestID AS NVARCHAR(20)) LIKE @search " +

                        "OR BorrowerName LIKE @search " +

                        "OR Purpose LIKE @search " +

                        "OR EXISTS " +

                        "(SELECT 1 FROM BorrowRequestItems I " +

                        "INNER JOIN Equipment E " +

                        "ON I.EquipmentID = E.EquipmentID " +

                        "WHERE I.RequestID = MyRequestList.RequestID " +

                        "AND E.EquipmentName LIKE @search))";

                    // FILTER REQUEST STATUS

                    if (cmbRequestStatus.Text != "All Status")
                    {
                        query += " AND DisplayStatus = @status";
                    }

                    query +=
                        " ORDER BY RequestDate DESC, RequestID DESC";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@borrowerID", Login.LoggedInUserID);

                    cmd.Parameters.AddWithValue(
                        "@search",
                        "%" + txtSearchRequest.Text.Trim() + "%");

                    if (cmbRequestStatus.Text != "All Status")
                    {
                        cmd.Parameters.AddWithValue(
                            "@status", cmbRequestStatus.Text);
                    }

                    SqlDataAdapter da =
                        new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    // SET DATAGRIDVIEW DATA SOURCE

                    myRequestsDataGridView.DataSource = null;

                    myRequestsDataGridView.DataSource = dt;

                    // SET COLUMN HEADERS

                    myRequestsDataGridView.Columns["RequestID"].HeaderText =
                        "Request ID";

                    myRequestsDataGridView.Columns["BorrowerName"].HeaderText =
                        "Borrower";

                    myRequestsDataGridView.Columns["RequestDate"].HeaderText =
                        "Submitted Date";

                    myRequestsDataGridView.Columns["ExpectedBorrowDate"].HeaderText =
                        "Collection Date";

                    myRequestsDataGridView.Columns["ExpectedReturnDate"].HeaderText =
                        "Proposed Return";

                    myRequestsDataGridView.Columns["Purpose"].HeaderText =
                        "Borrowing Purpose";

                    myRequestsDataGridView.Columns["DisplayStatus"].HeaderText =
                        "Status";

                    myRequestsDataGridView.Columns["TotalRequestedQuantity"].HeaderText =
                        "Requested Quantity";

                    myRequestsDataGridView.Columns["TotalApprovedQuantity"].HeaderText =
                        "Approved Quantity";

                    // SET DATE FORMAT

                    myRequestsDataGridView.Columns["RequestDate"]
                        .DefaultCellStyle.Format = "dd MMM yyyy";

                    myRequestsDataGridView.Columns["ExpectedBorrowDate"]
                        .DefaultCellStyle.Format = "dd MMM yyyy";

                    myRequestsDataGridView.Columns["ExpectedReturnDate"]
                        .DefaultCellStyle.Format = "dd MMM yyyy";

                    // HIDE INTERNAL COLUMNS

                    myRequestsDataGridView.Columns["RequestStatus"].Visible = false;

                    myRequestsDataGridView.Columns["ReviewRemarks"].Visible = false;

                    myRequestsDataGridView.Columns["ReviewedAt"].Visible = false;

                    myRequestsDataGridView.Columns["ReviewedByName"].Visible = false;

                    // SET COLUMN WIDTH

                    myRequestsDataGridView.Columns["RequestID"].FillWeight = 65;

                    myRequestsDataGridView.Columns["BorrowerName"].FillWeight = 95;

                    myRequestsDataGridView.Columns["RequestDate"].FillWeight = 95;

                    myRequestsDataGridView.Columns["ExpectedBorrowDate"].FillWeight = 105;

                    myRequestsDataGridView.Columns["ExpectedReturnDate"].FillWeight = 105;

                    myRequestsDataGridView.Columns["Purpose"].FillWeight = 130;

                    myRequestsDataGridView.Columns["DisplayStatus"].FillWeight = 90;

                    myRequestsDataGridView.Columns["TotalRequestedQuantity"].FillWeight = 85;

                    myRequestsDataGridView.Columns["TotalApprovedQuantity"].FillWeight = 85;

                    // SELECT FIRST ROW

                    if (myRequestsDataGridView.Rows.Count > 0)
                    {
                        myRequestsDataGridView.ClearSelection();

                        myRequestsDataGridView.Rows[0].Selected = true;

                        myRequestsDataGridView.CurrentCell =
                            myRequestsDataGridView.Rows[0]
                            .Cells["RequestID"];
                    }
                    else
                    {
                        myRequestsDataGridView.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load your requests.\n\n" + ex.Message,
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
        // SEARCH MY REQUESTS
        //

        private void txtSearchRequest_TextChanged(
            object sender, EventArgs e)
        {
            LoadData();
        }

        //
        // FILTER REQUEST STATUS
        //

        private void cmbRequestStatus_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadData();
        }

        //
        // REFRESH MY REQUESTS
        //

        private void btnRefreshRequests_Click(
            object sender, EventArgs e)
        {
            isLoading = true;

            txtSearchRequest.Clear();

            cmbRequestStatus.SelectedIndex = 0;

            isLoading = false;

            LoadCounts();

            LoadData();
        }

        //
        // GET SELECTED REQUEST
        //

        private DataRow GetSelectedRequest()
        {
            if (myRequestsDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please select a request first.");

                return null;
            }

            DataRowView row =
                myRequestsDataGridView.CurrentRow.DataBoundItem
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

            if (myRequestsDataGridView.CurrentRow == null)
            {
                return;
            }

            DataRowView row =
                myRequestsDataGridView.CurrentRow.DataBoundItem
                as DataRowView;

            if (row == null)
            {
                return;
            }

            btnViewDetails.Enabled = true;
        }

        private void myRequestsDataGridView_SelectionChanged(
            object sender, EventArgs e)
        {
            UpdateButtons();
        }

        //
        // VIEW MY REQUEST DETAILS
        //

        private void btnViewDetails_Click(
            object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 3)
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

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    // GET REQUEST DETAILS

                    string query =
                        "SELECT * " +

                        "FROM vw_BorrowRequests " +

                        "WHERE RequestID = @requestID " +

                        "AND BorrowerID = @borrowerID";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@requestID", requestID);

                    cmd.Parameters.AddWithValue(
                        "@borrowerID", Login.LoggedInUserID);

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

                    details.AppendLine("REQUEST INFORMATION");

                    details.AppendLine("------------------------------");

                    details.AppendLine(
                        "Request ID: " + row["RequestID"]);

                    details.AppendLine(
                        "Borrower: " + row["BorrowerName"]);

                    details.AppendLine(
                        "Request Date: " +
                        Convert.ToDateTime(row["RequestDate"])
                        .ToString("dd MMM yyyy"));

                    details.AppendLine(
                        "Collection Date: " +
                        Convert.ToDateTime(row["ExpectedBorrowDate"])
                        .ToString("dd MMM yyyy"));

                    details.AppendLine(
                        "Proposed Return Date: " +
                        Convert.ToDateTime(row["ExpectedReturnDate"])
                        .ToString("dd MMM yyyy"));

                    details.AppendLine(
                        "Borrowing Purpose: " + row["Purpose"]);

                    details.AppendLine(
                        "Requested Quantity: " +
                        row["TotalRequestedQuantity"]);

                    details.AppendLine(
                        "Approved Quantity: " +
                        row["TotalApprovedQuantity"]);

                    // CHECK ISSUED STATUS

                    SqlCommand issuedCommand = new SqlCommand(
                        "SELECT COUNT(*) " +
                        "FROM BorrowTransactions " +
                        "WHERE RequestID = @requestID",
                        con);

                    issuedCommand.Parameters.AddWithValue(
                        "@requestID", requestID);

                    bool isIssued =
                        Convert.ToInt32(
                            issuedCommand.ExecuteScalar()) > 0;

                    details.AppendLine(
                        "Status: " +
                        (isIssued ? "Issued" : row["RequestStatus"]));

                    details.AppendLine();

                    details.AppendLine("EQUIPMENT DETAILS");

                    details.AppendLine("------------------------------");

                    // GET REQUEST ITEMS

                    SqlCommand itemCommand = new SqlCommand(
                        "SELECT " +

                        "E.EquipmentName, " +

                        "E.Brand, " +

                        "E.Model, " +

                        "I.RequestedQuantity, " +

                        "I.ApprovedQuantity " +

                        "FROM BorrowRequestItems I " +

                        "INNER JOIN Equipment E " +

                        "ON I.EquipmentID = E.EquipmentID " +

                        "WHERE I.RequestID = @requestID",

                        con);

                    itemCommand.Parameters.AddWithValue(
                        "@requestID", requestID);

                    SqlDataReader reader =
                        itemCommand.ExecuteReader();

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

                    // REVIEW INFORMATION

                    if (row["ReviewedByName"] != DBNull.Value)
                    {
                        details.AppendLine(
                            "Reviewed By: " + row["ReviewedByName"]);
                    }

                    if (row["ReviewedAt"] != DBNull.Value)
                    {
                        details.AppendLine(
                            "Reviewed At: " +
                            Convert.ToDateTime(row["ReviewedAt"])
                            .ToString("dd MMM yyyy hh:mm tt"));
                    }

                    if (row["ReviewRemarks"] != DBNull.Value)
                    {
                        details.AppendLine(
                            "Review Remarks: " + row["ReviewRemarks"]);
                    }

                    MessageBox.Show(
                        details.ToString(),
                        "My Request Details",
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
