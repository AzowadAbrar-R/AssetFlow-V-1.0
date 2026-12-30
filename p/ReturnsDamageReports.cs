
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace p
{
    public partial class Returns_DamageReports : Form
    {
        string connectionString = "Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;";

        private bool isLoading = false;

        public Returns_DamageReports()
        {
            InitializeComponent();

            // CONNECT BUTTON EVENTS

            btnRefreshReports.Click -= btnRefreshReports_Click;
            btnRefreshReports.Click += btnRefreshReports_Click;

            btnViewDetails.Click -= btnViewDetails_Click;
            btnViewDetails.Click += btnViewDetails_Click;

            btnNewReturnRequest.Click -= btnNewReturnRequest_Click;
            btnNewReturnRequest.Click += btnNewReturnRequest_Click;

            btnReportDamage.Click -= btnReportDamage_Click;
            btnReportDamage.Click += btnReportDamage_Click;

            btnBack.Click -= btnBack_Click;
            btnBack.Click += btnBack_Click;

            // CONNECT SEARCH AND FILTER EVENTS

            txtSearchReport.TextChanged -= txtSearchReport_TextChanged;
            txtSearchReport.TextChanged += txtSearchReport_TextChanged;

            cmbReportType.SelectedIndexChanged -= cmbReportType_SelectedIndexChanged;
            cmbReportType.SelectedIndexChanged += cmbReportType_SelectedIndexChanged;

            cmbReportStatus.SelectedIndexChanged -= cmbReportStatus_SelectedIndexChanged;
            cmbReportStatus.SelectedIndexChanged += cmbReportStatus_SelectedIndexChanged;

            // CONNECT GRID EVENT

            returnsDamageDataGridView.SelectionChanged +=
                returnsDamageDataGridView_SelectionChanged;
        }

        //
        // FORM LOAD
        //

        private void Returns_DamageReports_Load(object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 3)
            {
                MessageBox.Show("Access denied.");

                ReturnsDamageContentPanel.Enabled = false;

                return;
            }

            isLoading = true;

            cmbReportType.SelectedIndex = 0;

            cmbReportStatus.SelectedIndex = 0;

            // DATAGRIDVIEW SETTINGS

            returnsDamageDataGridView.AutoGenerateColumns = true;

            returnsDamageDataGridView.ReadOnly = true;

            returnsDamageDataGridView.MultiSelect = false;

            returnsDamageDataGridView.AllowUserToAddRows = false;

            returnsDamageDataGridView.AllowUserToDeleteRows = false;

            returnsDamageDataGridView.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            returnsDamageDataGridView.RowHeadersVisible = false;

            returnsDamageDataGridView.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            returnsDamageDataGridView.EnableHeadersVisualStyles = false;

            returnsDamageDataGridView.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(40, 52, 77);

            returnsDamageDataGridView.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            returnsDamageDataGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(40, 52, 77);

            returnsDamageDataGridView.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Color.White;

            returnsDamageDataGridView.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(36, 90, 154);

            returnsDamageDataGridView.DefaultCellStyle.SelectionForeColor =
                Color.White;

            isLoading = false;

            LoadSummary();

            LoadReports();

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

                    (
                        SELECT COUNT(*)
                        FROM BorrowTransactionItems BTI
                        INNER JOIN BorrowTransactions BT
                            ON BTI.TransactionID = BT.TransactionID
                        INNER JOIN BorrowRequests BR
                            ON BT.RequestID = BR.RequestID
                        WHERE BR.BorrowerID = @userID
                        AND BTI.ReturnRemarks LIKE 'Return Requested:%'
                    ) AS TotalReturnRequests,

                    (
                        SELECT COUNT(*)
                        FROM BorrowTransactionItems BTI
                        INNER JOIN BorrowTransactions BT
                            ON BTI.TransactionID = BT.TransactionID
                        INNER JOIN BorrowRequests BR
                            ON BT.RequestID = BR.RequestID
                        WHERE BR.BorrowerID = @userID
                        AND BTI.ReturnRemarks LIKE 'Return Requested:%'
                        AND BTI.ItemStatus = 'Issued'
                    ) AS PendingReturns,

                    (
                        SELECT COUNT(*)
                        FROM DamageReports
                        WHERE ReportedBy = @userID
                    ) AS TotalDamageReports,

                    (
                        SELECT COUNT(*)
                        FROM DamageReports
                        WHERE ReportedBy = @userID
                        AND ReportStatus IN ('Pending', 'Under Review')
                    ) AS OpenDamageReports;
                    ";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@userID", Login.LoggedInUserID);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblTotalReturnRequestsCount.Text =
                            reader["TotalReturnRequests"].ToString();

                        lblPendingReturnsCount.Text =
                            reader["PendingReturns"].ToString();

                        lblTotalDamageReportsCount.Text =
                            reader["TotalDamageReports"].ToString();

                        lblOpenDamageReportsCount.Text =
                            reader["OpenDamageReports"].ToString();
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load report summary.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // LOAD RETURN REQUESTS AND DAMAGE REPORTS
        //

        private void LoadReports()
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

                    string query = @"

                    SELECT *
                    FROM
                    (
                        -- RETURN REQUESTS

                        SELECT

                            'RET-' + CAST(BTI.TransactionItemID AS NVARCHAR(20))
                                AS ReportID,

                            'Return Request' AS ReportType,

                            BTI.TransactionItemID,

                            CAST(NULL AS INT) AS DamageReportID,

                            BTI.AssetID,

                            A.AssetCode,

                            E.EquipmentName,

                            COALESCE(BTI.ReturnedAt, BT.IssueDate)
                                AS ReportDate,

                            BTI.ReturnRemarks AS Description,

                            CASE
                                WHEN BTI.ItemStatus = 'Returned'
                                    THEN 'Returned'
                                ELSE 'Pending'
                            END AS ReportStatus,

                            CAST(NULL AS NVARCHAR(30)) AS Severity,

                            BTI.ReturnCondition

                        FROM BorrowTransactionItems BTI

                        INNER JOIN BorrowTransactions BT
                            ON BTI.TransactionID = BT.TransactionID

                        INNER JOIN BorrowRequests BR
                            ON BT.RequestID = BR.RequestID

                        INNER JOIN Assets A
                            ON BTI.AssetID = A.AssetID

                        INNER JOIN Equipment E
                            ON A.EquipmentID = E.EquipmentID

                        WHERE BR.BorrowerID = @userID

                        AND BTI.ReturnRemarks LIKE 'Return Requested:%'


                        UNION ALL


                        -- DAMAGE REPORTS

                        SELECT

                            'DMG-' + CAST(D.DamageReportID AS NVARCHAR(20))
                                AS ReportID,

                            'Damage Report' AS ReportType,

                            D.TransactionItemID,

                            D.DamageReportID,

                            D.AssetID,

                            A.AssetCode,

                            E.EquipmentName,

                            D.ReportDate,

                            D.DamageDescription AS Description,

                            D.ReportStatus,

                            D.Severity,

                            BTI.ReturnCondition

                        FROM DamageReports D

                        INNER JOIN Assets A
                            ON D.AssetID = A.AssetID

                        INNER JOIN Equipment E
                            ON A.EquipmentID = E.EquipmentID

                        LEFT JOIN BorrowTransactionItems BTI
                            ON D.TransactionItemID = BTI.TransactionItemID

                        WHERE D.ReportedBy = @userID

                    ) AS Reports

                    WHERE
                    (
                        ReportID LIKE @search

                        OR AssetCode LIKE @search

                        OR EquipmentName LIKE @search

                        OR Description LIKE @search
                    )
                    ";

                    // REPORT TYPE FILTER

                    if (cmbReportType.Text != "All Types")
                    {
                        query += " AND ReportType = @reportType";
                    }

                    // STATUS FILTER

                    if (cmbReportStatus.Text != "All Status")
                    {
                        query += " AND ReportStatus = @status";
                    }

                    query += " ORDER BY ReportDate DESC, ReportID DESC";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@userID", Login.LoggedInUserID);

                    cmd.Parameters.AddWithValue(
                        "@search",
                        "%" + txtSearchReport.Text.Trim() + "%");

                    if (cmbReportType.Text != "All Types")
                    {
                        cmd.Parameters.AddWithValue(
                            "@reportType", cmbReportType.Text);
                    }

                    if (cmbReportStatus.Text != "All Status")
                    {
                        cmd.Parameters.AddWithValue(
                            "@status", cmbReportStatus.Text);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    // BIND DATAGRIDVIEW

                    returnsDamageDataGridView.DataSource = null;

                    returnsDamageDataGridView.DataSource = dt;

                    // COLUMN HEADERS

                    returnsDamageDataGridView.Columns["ReportID"].HeaderText =
                        "Report ID";

                    returnsDamageDataGridView.Columns["ReportType"].HeaderText =
                        "Report Type";

                    returnsDamageDataGridView.Columns["AssetCode"].HeaderText =
                        "Asset Code";

                    returnsDamageDataGridView.Columns["EquipmentName"].HeaderText =
                        "Equipment";

                    returnsDamageDataGridView.Columns["ReportDate"].HeaderText =
                        "Report Date";

                    returnsDamageDataGridView.Columns["Description"].HeaderText =
                        "Description";

                    returnsDamageDataGridView.Columns["ReportStatus"].HeaderText =
                        "Status";

                    returnsDamageDataGridView.Columns["Severity"].HeaderText =
                        "Severity";

                    returnsDamageDataGridView.Columns["ReturnCondition"].HeaderText =
                        "Return Condition";

                    // HIDE INTERNAL COLUMNS

                    returnsDamageDataGridView.Columns["TransactionItemID"].Visible = false;

                    returnsDamageDataGridView.Columns["DamageReportID"].Visible = false;

                    returnsDamageDataGridView.Columns["AssetID"].Visible = false;

                    // DATE FORMAT

                    returnsDamageDataGridView.Columns["ReportDate"]
                        .DefaultCellStyle.Format = "dd MMM yyyy";

                    // COLUMN WIDTH

                    returnsDamageDataGridView.Columns["ReportID"].FillWeight = 75;

                    returnsDamageDataGridView.Columns["ReportType"].FillWeight = 105;

                    returnsDamageDataGridView.Columns["AssetCode"].FillWeight = 85;

                    returnsDamageDataGridView.Columns["EquipmentName"].FillWeight = 110;

                    returnsDamageDataGridView.Columns["ReportDate"].FillWeight = 95;

                    returnsDamageDataGridView.Columns["Description"].FillWeight = 150;

                    returnsDamageDataGridView.Columns["ReportStatus"].FillWeight = 90;

                    // SELECT FIRST ROW

                    if (returnsDamageDataGridView.Rows.Count > 0)
                    {
                        returnsDamageDataGridView.ClearSelection();

                        returnsDamageDataGridView.Rows[0].Selected = true;

                        returnsDamageDataGridView.CurrentCell =
                            returnsDamageDataGridView.Rows[0]
                            .Cells["ReportID"];
                    }
                    else
                    {
                        returnsDamageDataGridView.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load returns and damage reports.\n\n" + ex.Message,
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
        // SEARCH REPORT
        //

        private void txtSearchReport_TextChanged(
            object sender, EventArgs e)
        {
            LoadReports();
        }

        //
        // REPORT TYPE FILTER
        //

        private void cmbReportType_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadReports();
        }

        //
        // REPORT STATUS FILTER
        //

        private void cmbReportStatus_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadReports();
        }

        //
        // REFRESH REPORTS
        //

        private void btnRefreshReports_Click(
            object sender, EventArgs e)
        {
            isLoading = true;

            txtSearchReport.Clear();

            cmbReportType.SelectedIndex = 0;

            cmbReportStatus.SelectedIndex = 0;

            isLoading = false;

            LoadSummary();

            LoadReports();
        }

        //
        // GET SELECTED REPORT
        //

        private DataRow GetSelectedReport()
        {
            if (returnsDamageDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please select a report first.");

                return null;
            }

            DataRowView row =
                returnsDamageDataGridView.CurrentRow.DataBoundItem
                as DataRowView;

            if (row == null)
            {
                MessageBox.Show("Unable to read selected report.");

                return null;
            }

            return row.Row;
        }

        //
        // UPDATE BUTTONS
        //

        private void UpdateButtons()
        {
            bool hasSelection =
                returnsDamageDataGridView.CurrentRow != null;

            btnViewDetails.Enabled = hasSelection;

            btnNewReturnRequest.Enabled =
                Login.LoggedInRoleID == 3;

            btnReportDamage.Enabled =
                Login.LoggedInRoleID == 3;
        }

        private void returnsDamageDataGridView_SelectionChanged(
            object sender, EventArgs e)
        {
            UpdateButtons();
        }

        //
        // VIEW REPORT DETAILS
        //

        private void btnViewDetails_Click(
            object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 3)
            {
                MessageBox.Show("Access denied.");

                return;
            }

            DataRow row = GetSelectedReport();

            if (row == null)
            {
                return;
            }

            StringBuilder details = new StringBuilder();

            details.AppendLine("REPORT DETAILS");

            details.AppendLine("------------------------------");

            details.AppendLine("Report ID: " + row["ReportID"]);

            details.AppendLine("Report Type: " + row["ReportType"]);

            details.AppendLine("Asset ID: " + row["AssetID"]);

            details.AppendLine("Asset Code: " + row["AssetCode"]);

            details.AppendLine("Equipment: " + row["EquipmentName"]);

            details.AppendLine(
                "Report Date: " +
                Convert.ToDateTime(row["ReportDate"])
                .ToString("dd MMM yyyy hh:mm tt"));

            details.AppendLine("Status: " + row["ReportStatus"]);

            details.AppendLine();

            if (row["Severity"] != DBNull.Value)
            {
                details.AppendLine("Severity: " + row["Severity"]);
            }

            if (row["ReturnCondition"] != DBNull.Value)
            {
                details.AppendLine(
                    "Return Condition: " + row["ReturnCondition"]);
            }

            details.AppendLine();

            details.AppendLine("DESCRIPTION / REMARKS");

            details.AppendLine("------------------------------");

            details.AppendLine(
                row["Description"] == DBNull.Value
                ? "No description available."
                : row["Description"].ToString());

            MessageBox.Show(
                details.ToString(),
                "Report Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        //
        // NEW RETURN REQUEST
        //

        private void btnNewReturnRequest_Click(
            object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 3)
            {
                MessageBox.Show("Access denied.");

                return;
            }

            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    // LOAD BORROWER'S ISSUED EQUIPMENT

                    string query = @"
                    SELECT
                        BTI.TransactionItemID,

                        A.AssetID,

                        A.AssetCode,

                        E.EquipmentName,

                        E.Model,

                        BT.DueDate,

                        CONCAT(
                            E.EquipmentName,
                            ' - ',
                            A.AssetCode,
                            ' - Due: ',
                            CONVERT(VARCHAR(11), BT.DueDate, 106)
                        ) AS EquipmentDetails

                    FROM BorrowTransactionItems BTI

                    INNER JOIN BorrowTransactions BT
                        ON BTI.TransactionID = BT.TransactionID

                    INNER JOIN BorrowRequests BR
                        ON BT.RequestID = BR.RequestID

                    INNER JOIN Assets A
                        ON BTI.AssetID = A.AssetID

                    INNER JOIN Equipment E
                        ON A.EquipmentID = E.EquipmentID

                    WHERE BR.BorrowerID = @userID

                    AND BTI.ItemStatus = 'Issued'

                    AND BT.TransactionStatus IN
                    ('Active', 'Partially Returned')

                    AND (
                        BTI.ReturnRemarks IS NULL
                        OR BTI.ReturnRemarks NOT LIKE 'Return Requested:%'
                    )

                    ORDER BY BT.DueDate;
                    ";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@userID", Login.LoggedInUserID);

                    DataTable dt = new DataTable();

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show(
                            "You have no equipment available for a new return request.\n\n" +
                            "All equipment may already have a pending return request.",

                            "No Equipment Available",

                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        return;
                    }

                    // CREATE RETURN REQUEST DIALOG

                    using (Form dialog = new Form())
                    {
                        dialog.Text = "New Equipment Return Request";

                        dialog.Size = new Size(500, 230);

                        dialog.StartPosition =
                            FormStartPosition.CenterParent;

                        dialog.FormBorderStyle =
                            FormBorderStyle.FixedDialog;

                        dialog.MaximizeBox = false;

                        dialog.MinimizeBox = false;

                        dialog.BackColor =
                            Color.FromArgb(227, 232, 236);

                        Label lblTitle = new Label();

                        lblTitle.Text = "Select Equipment to Return";

                        lblTitle.Font =
                            new Font("Segoe UI", 12, FontStyle.Bold);

                        lblTitle.Location = new Point(20, 20);

                        lblTitle.AutoSize = true;

                        ComboBox cmbEquipment = new ComboBox();

                        cmbEquipment.DropDownStyle =
                            ComboBoxStyle.DropDownList;

                        cmbEquipment.DataSource = dt;

                        cmbEquipment.DisplayMember = "EquipmentDetails";

                        cmbEquipment.ValueMember = "TransactionItemID";

                        cmbEquipment.Location = new Point(20, 65);

                        cmbEquipment.Size = new Size(440, 30);

                        Label lblInfo = new Label();

                        lblInfo.Text =
                            "The Equipment Officer will be notified.";

                        lblInfo.Location = new Point(20, 110);

                        lblInfo.AutoSize = true;

                        Button btnSubmit = new Button();

                        btnSubmit.Text = "Submit Request";

                        btnSubmit.DialogResult = DialogResult.OK;

                        btnSubmit.Location = new Point(290, 145);

                        btnSubmit.Size = new Size(170, 38);

                        btnSubmit.BackColor =
                            Color.FromArgb(31, 107, 69);

                        btnSubmit.ForeColor = Color.White;

                        btnSubmit.FlatStyle = FlatStyle.Flat;

                        btnSubmit.FlatAppearance.BorderSize = 0;

                        btnSubmit.Font =
                            new Font("Segoe UI", 9, FontStyle.Bold);

                        Button btnCancel = new Button();

                        btnCancel.Text = "Cancel";

                        btnCancel.DialogResult = DialogResult.Cancel;

                        btnCancel.Location = new Point(175, 145);

                        btnCancel.Size = new Size(100, 38);

                        btnCancel.FlatStyle = FlatStyle.Flat;

                        dialog.Controls.Add(lblTitle);

                        dialog.Controls.Add(cmbEquipment);

                        dialog.Controls.Add(lblInfo);

                        dialog.Controls.Add(btnSubmit);

                        dialog.Controls.Add(btnCancel);

                        dialog.AcceptButton = btnSubmit;

                        dialog.CancelButton = btnCancel;

                        if (dialog.ShowDialog(this) != DialogResult.OK)
                        {
                            return;
                        }

                        int transactionItemID =
                            Convert.ToInt32(cmbEquipment.SelectedValue);

                        SubmitReturnRequest(transactionItemID);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to open return request.\n\n" + ex.Message,
                        "Return Request Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        //
        // SAVE RETURN REQUEST
        //

        private void SubmitReturnRequest(int transactionItemID)
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlTransaction transaction =
                        con.BeginTransaction();

                    try
                    {
                        // VERIFY SELECTED EQUIPMENT

                        SqlCommand check = new SqlCommand(
                            "SELECT COUNT(*) " +

                            "FROM BorrowTransactionItems BTI " +

                            "INNER JOIN BorrowTransactions BT " +
                            "ON BTI.TransactionID = BT.TransactionID " +

                            "INNER JOIN BorrowRequests BR " +
                            "ON BT.RequestID = BR.RequestID " +

                            "WHERE BTI.TransactionItemID = @itemID " +

                            "AND BR.BorrowerID = @userID " +

                            "AND BTI.ItemStatus = 'Issued' " +

                            "AND BT.TransactionStatus IN ('Active', 'Partially Returned') " +

                            "AND (BTI.ReturnRemarks IS NULL " +
                            "OR BTI.ReturnRemarks NOT LIKE 'Return Requested:%')",

                            con, transaction);

                        check.Parameters.AddWithValue(
                            "@itemID", transactionItemID);

                        check.Parameters.AddWithValue(
                            "@userID", Login.LoggedInUserID);

                        if (Convert.ToInt32(check.ExecuteScalar()) != 1)
                        {
                            throw new Exception(
                                "Selected equipment is not eligible for a new return request.");
                        }

                        // SAVE RETURN REQUEST

                        SqlCommand update = new SqlCommand(
                            "UPDATE BorrowTransactionItems " +

                            "SET ReturnRemarks = @remarks " +

                            "WHERE TransactionItemID = @itemID",

                            con, transaction);

                        update.Parameters.AddWithValue(
                            "@remarks",
                            "Return Requested: " +
                            DateTime.Now.ToString("dd MMM yyyy hh:mm tt"));

                        update.Parameters.AddWithValue(
                            "@itemID", transactionItemID);

                        if (update.ExecuteNonQuery() != 1)
                        {
                            throw new Exception(
                                "Unable to save return request.");
                        }

                        // NOTIFY EQUIPMENT OFFICERS

                        string notificationQuery = @"
                        INSERT INTO Notifications
                        (
                            UserID,
                            Title,
                            Message,
                            CreatedAt,
                            IsRead
                        )
                        SELECT
                            UserID,
                            @title,
                            @message,
                            SYSDATETIME(),
                            0
                        FROM Users
                        WHERE RoleID = 2
                        AND IsActive = 1;
                        ";

                        SqlCommand notify = new SqlCommand(
                            notificationQuery, con, transaction);

                        notify.Parameters.AddWithValue(
                            "@title", "New Equipment Return Request");

                        notify.Parameters.AddWithValue(
                            "@message",
                            "Borrower ID: " + Login.LoggedInUserID +
                            " submitted a return request for Transaction Item ID: " +
                            transactionItemID);

                        notify.ExecuteNonQuery();

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();

                        throw;
                    }
                }

                MessageBox.Show(
                    "Return request submitted successfully!\n\n" +

                    "The Equipment Officer has been notified.\n\n" +

                    "Please hand over the equipment to the officer.",

                    "Return Request Submitted",

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadSummary();

                LoadReports();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to submit return request.\n\n" + ex.Message,
                    "Return Request Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // OPEN DAMAGE REPORT FORM
        //

        private void btnReportDamage_Click(
            object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 3)
            {
                MessageBox.Show("Access denied.");

                return;
            }

            DamageReport damageReportForm = new DamageReport();

            damageReportForm.Show();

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
