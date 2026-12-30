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
    public partial class MyBorrowedEquipment : Form
    {
        string connectionString = "Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;";

        private bool isLoading = false;

        public MyBorrowedEquipment()
        {
            InitializeComponent();

            // CONNECT BUTTON EVENTS

            btnRefreshBorrowedEquipment.Click -= btnRefreshBorrowedEquipment_Click;
            btnRefreshBorrowedEquipment.Click += btnRefreshBorrowedEquipment_Click;

            butViewDetails.Click -= butViewDetails_Click;
            butViewDetails.Click += butViewDetails_Click;

            btnRequestReturn.Click -= btnRequestReturn_Click;
            btnRequestReturn.Click += btnRequestReturn_Click;

            btnReportDamage.Click -= btnReportDamage_Click;
            btnReportDamage.Click += btnReportDamage_Click;

            btnBack.Click -= btnBack_Click;
            btnBack.Click += btnBack_Click;

            // CONNECT SEARCH AND FILTER EVENTS

            txtSearchBorrowedEquipment.TextChanged -=
                txtSearchBorrowedEquipment_TextChanged;

            txtSearchBorrowedEquipment.TextChanged +=
                txtSearchBorrowedEquipment_TextChanged;

            cmbBorrowedEquipmentStatus.SelectedIndexChanged -=
                cmbBorrowedEquipmentStatus_SelectedIndexChanged;

            cmbBorrowedEquipmentStatus.SelectedIndexChanged +=
                cmbBorrowedEquipmentStatus_SelectedIndexChanged;

            // CONNECT DATAGRIDVIEW EVENTS

            myBorrowedEquipmentDataGridView.SelectionChanged +=
                myBorrowedEquipmentDataGridView_SelectionChanged;
        }

        //
        // FORM LOAD
        //

        private void MyBorrowedEquipment_Load(object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 3)
            {
                MessageBox.Show("Access denied.");

                BorrowedEquipmentContentPanel.Enabled = false;

                return;
            }

            isLoading = true;

            // SET DEFAULT STATUS

            cmbBorrowedEquipmentStatus.SelectedIndex = 0;

            // SET DATAGRIDVIEW

            myBorrowedEquipmentDataGridView.AutoGenerateColumns = true;

            myBorrowedEquipmentDataGridView.ReadOnly = true;

            myBorrowedEquipmentDataGridView.MultiSelect = false;

            myBorrowedEquipmentDataGridView.AllowUserToAddRows = false;

            myBorrowedEquipmentDataGridView.AllowUserToDeleteRows = false;

            myBorrowedEquipmentDataGridView.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            myBorrowedEquipmentDataGridView.RowHeadersVisible = false;

            myBorrowedEquipmentDataGridView.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            myBorrowedEquipmentDataGridView.EnableHeadersVisualStyles = false;

            myBorrowedEquipmentDataGridView.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(40, 52, 77);

            myBorrowedEquipmentDataGridView.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            myBorrowedEquipmentDataGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(40, 52, 77);

            myBorrowedEquipmentDataGridView.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Color.White;

            myBorrowedEquipmentDataGridView.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(36, 90, 154);

            myBorrowedEquipmentDataGridView.DefaultCellStyle.SelectionForeColor =
                Color.White;

            isLoading = false;

            LoadCounts();

            LoadData();

            UpdateButtons();
        }

        //
        // LOAD BORROWED EQUIPMENT SUMMARY
        //

        private void LoadCounts()
        {
            try
            {
                using (SqlConnection con =new SqlConnection(connectionString))
                    
                {
                    con.Open();

                    string query =
                        "SELECT " +

                        "COUNT(*) AS TotalBorrowed, " +

                        "SUM(CASE " +

                        "WHEN BT.DueDate >= CAST(GETDATE() AS DATE) " +

                        "AND BT.DueDate < DATEADD(DAY, 4, CAST(GETDATE() AS DATE)) " +

                        "THEN 1 ELSE 0 END) AS DueSoon, " +

                        "SUM(CASE " +

                        "WHEN BT.DueDate < CAST(GETDATE() AS DATE) " +

                        "THEN 1 ELSE 0 END) AS Overdue, " +

                        "SUM(CASE " +

                        "WHEN BTI.ReturnRemarks LIKE 'Return Requested:%' " +

                        "THEN 1 ELSE 0 END) AS ReturnRequested " +

                        "FROM BorrowTransactions BT " +

                        "INNER JOIN BorrowRequests BR " +

                        "ON BT.RequestID = BR.RequestID " +

                        "INNER JOIN BorrowTransactionItems BTI " +

                        "ON BT.TransactionID = BTI.TransactionID " +

                        "WHERE BR.BorrowerID = @borrowerID " +

                        "AND BTI.ItemStatus = 'Issued' " +

                        "AND BT.TransactionStatus IN ('Active', 'Partially Returned')";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@borrowerID", Login.LoggedInUserID);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblTotalBorrowedCount.Text =
                            reader["TotalBorrowed"].ToString();

                        lblDueSoonCount.Text =
                            reader["DueSoon"] == DBNull.Value
                            ? "0"
                            : reader["DueSoon"].ToString();

                        lblOverdueCount.Text =
                            reader["Overdue"] == DBNull.Value
                            ? "0"
                            : reader["Overdue"].ToString();

                        lblReturnRequestedCount.Text =
                            reader["ReturnRequested"] == DBNull.Value
                            ? "0"
                            : reader["ReturnRequested"].ToString();
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load borrowed equipment summary.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // LOAD BORROWED EQUIPMENT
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

                        "BT.TransactionID, " +

                        "BTI.TransactionItemID, " +

                        "BTI.AssetID, " +

                        "A.AssetCode, " +

                        "E.EquipmentName, " +

                        "E.Brand, " +

                        "E.Model, " +

                        "BT.IssueDate, " +

                        "BT.DueDate, " +

                        "BT.TransactionStatus, " +

                        "BTI.IssueCondition, " +

                        "BTI.ReturnCondition, " +

                        "BTI.ReturnedAt, " +

                        "BTI.ReturnRemarks, " +

                        "BTI.ItemStatus, " +

                        "CASE " +

                        "WHEN BTI.ReturnRemarks LIKE 'Return Requested:%' " +

                        "THEN 'Return Requested' " +

                        "WHEN BT.DueDate < CAST(GETDATE() AS DATE) " +

                        "THEN 'Overdue' " +

                        "ELSE 'Issued' END AS DisplayStatus " +

                        "FROM BorrowTransactions BT " +

                        "INNER JOIN BorrowRequests BR " +

                        "ON BT.RequestID = BR.RequestID " +

                        "INNER JOIN BorrowTransactionItems BTI " +

                        "ON BT.TransactionID = BTI.TransactionID " +

                        "INNER JOIN Assets A " +

                        "ON BTI.AssetID = A.AssetID " +

                        "INNER JOIN Equipment E " +

                        "ON A.EquipmentID = E.EquipmentID " +

                        "WHERE BR.BorrowerID = @borrowerID " +

                        "AND BTI.ItemStatus = 'Issued' " +

                        "AND BT.TransactionStatus IN ('Active', 'Partially Returned') " +

                        ") AS BorrowedList " +

                        "WHERE " +

                        "(EquipmentName LIKE @search " +

                        "OR AssetCode LIKE @search " +

                        "OR ISNULL(Brand, '') LIKE @search " +

                        "OR ISNULL(Model, '') LIKE @search " +

                        "OR CAST(AssetID AS NVARCHAR(20)) LIKE @search)";

                    // STATUS FILTER

                    if (cmbBorrowedEquipmentStatus.Text != "All Status")
                    {
                        query += " AND DisplayStatus = @status";
                    }

                    query += " ORDER BY DueDate ASC";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@borrowerID", Login.LoggedInUserID);

                    cmd.Parameters.AddWithValue(
                        "@search",
                        "%" + txtSearchBorrowedEquipment.Text.Trim() + "%");

                    if (cmbBorrowedEquipmentStatus.Text != "All Status")
                    {
                        cmd.Parameters.AddWithValue(
                            "@status", cmbBorrowedEquipmentStatus.Text);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    // SET DATAGRIDVIEW DATA SOURCE

                    myBorrowedEquipmentDataGridView.DataSource = null;

                    myBorrowedEquipmentDataGridView.DataSource = dt;

                    // SET COLUMN HEADERS

                    myBorrowedEquipmentDataGridView.Columns["TransactionID"].HeaderText =
                        "Transaction ID";

                    myBorrowedEquipmentDataGridView.Columns["TransactionItemID"].HeaderText =
                        "Transaction Item ID";

                    myBorrowedEquipmentDataGridView.Columns["AssetCode"].HeaderText =
                        "Asset Code";

                    myBorrowedEquipmentDataGridView.Columns["EquipmentName"].HeaderText =
                        "Equipment";

                    myBorrowedEquipmentDataGridView.Columns["Brand"].HeaderText =
                        "Brand";

                    myBorrowedEquipmentDataGridView.Columns["Model"].HeaderText =
                        "Model";

                    myBorrowedEquipmentDataGridView.Columns["IssueDate"].HeaderText =
                        "Issue Date";

                    myBorrowedEquipmentDataGridView.Columns["DueDate"].HeaderText =
                        "Due Date";

                    myBorrowedEquipmentDataGridView.Columns["IssueCondition"].HeaderText =
                        "Issue Condition";

                    myBorrowedEquipmentDataGridView.Columns["DisplayStatus"].HeaderText =
                        "Status";

                    // SET DATE FORMAT

                    myBorrowedEquipmentDataGridView.Columns["IssueDate"]
                        .DefaultCellStyle.Format = "dd MMM yyyy";

                    myBorrowedEquipmentDataGridView.Columns["DueDate"]
                        .DefaultCellStyle.Format = "dd MMM yyyy";

                    // HIDE INTERNAL COLUMNS

                    myBorrowedEquipmentDataGridView.Columns["AssetID"].Visible = false;

                    myBorrowedEquipmentDataGridView.Columns["TransactionStatus"].Visible = false;

                    myBorrowedEquipmentDataGridView.Columns["ReturnCondition"].Visible = false;

                    myBorrowedEquipmentDataGridView.Columns["ReturnedAt"].Visible = false;

                    myBorrowedEquipmentDataGridView.Columns["ReturnRemarks"].Visible = false;

                    myBorrowedEquipmentDataGridView.Columns["ItemStatus"].Visible = false;

                    // SET COLUMN WIDTH

                    myBorrowedEquipmentDataGridView.Columns["TransactionID"].FillWeight = 70;

                    myBorrowedEquipmentDataGridView.Columns["TransactionItemID"].Visible = false;

                    myBorrowedEquipmentDataGridView.Columns["AssetCode"].FillWeight = 85;

                    myBorrowedEquipmentDataGridView.Columns["EquipmentName"].FillWeight = 115;

                    myBorrowedEquipmentDataGridView.Columns["Brand"].FillWeight = 75;

                    myBorrowedEquipmentDataGridView.Columns["Model"].FillWeight = 90;

                    myBorrowedEquipmentDataGridView.Columns["IssueDate"].FillWeight = 90;

                    myBorrowedEquipmentDataGridView.Columns["DueDate"].FillWeight = 90;

                    myBorrowedEquipmentDataGridView.Columns["IssueCondition"].FillWeight = 85;

                    myBorrowedEquipmentDataGridView.Columns["DisplayStatus"].FillWeight = 100;

                    // SELECT FIRST ROW

                    if (myBorrowedEquipmentDataGridView.Rows.Count > 0)
                    {
                        myBorrowedEquipmentDataGridView.ClearSelection();

                        myBorrowedEquipmentDataGridView.Rows[0].Selected = true;

                        myBorrowedEquipmentDataGridView.CurrentCell =
                            myBorrowedEquipmentDataGridView.Rows[0]
                            .Cells["EquipmentName"];
                    }
                    else
                    {
                        myBorrowedEquipmentDataGridView.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load borrowed equipment.\n\n" + ex.Message,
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
        // SEARCH BORROWED EQUIPMENT
        //

        private void txtSearchBorrowedEquipment_TextChanged(
            object sender, EventArgs e)
        {
            LoadData();
        }

        //
        // FILTER BORROWED EQUIPMENT STATUS
        //

        private void cmbBorrowedEquipmentStatus_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadData();
        }

        //
        // REFRESH BORROWED EQUIPMENT
        //

        private void btnRefreshBorrowedEquipment_Click(
            object sender, EventArgs e)
        {
            isLoading = true;

            txtSearchBorrowedEquipment.Clear();

            cmbBorrowedEquipmentStatus.SelectedIndex = 0;

            isLoading = false;

            LoadCounts();

            LoadData();
        }

        //
        // GET SELECTED BORROWED EQUIPMENT
        //

        private DataRow GetSelectedEquipment()
        {
            if (myBorrowedEquipmentDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please select borrowed equipment first.");

                return null;
            }

            DataRowView row =
                myBorrowedEquipmentDataGridView.CurrentRow.DataBoundItem
                as DataRowView;

            if (row == null)
            {
                MessageBox.Show("Unable to read selected equipment.");

                return null;
            }

            return row.Row;
        }

        //
        // UPDATE BUTTON STATUS
        //

        private void UpdateButtons()
        {
            butViewDetails.Enabled = false;

            btnRequestReturn.Enabled = false;

            btnReportDamage.Enabled = false;

            DataRow row = GetSelectedRowWithoutMessage();

            if (row == null)
            {
                return;
            }

            string status = Convert.ToString(row["DisplayStatus"]);

            butViewDetails.Enabled = true;

            if (status == "Issued" || status == "Overdue")
            {
                btnRequestReturn.Enabled = true;

                btnReportDamage.Enabled = true;
            }
        }

        private DataRow GetSelectedRowWithoutMessage()
        {
            if (myBorrowedEquipmentDataGridView.CurrentRow == null)
            {
                return null;
            }

            DataRowView row =
                myBorrowedEquipmentDataGridView.CurrentRow.DataBoundItem
                as DataRowView;

            return row == null ? null : row.Row;
        }

        private void myBorrowedEquipmentDataGridView_SelectionChanged(
            object sender, EventArgs e)
        {
            UpdateButtons();
        }

        //
        // VIEW BORROWED EQUIPMENT DETAILS
        //

        private void butViewDetails_Click(
            object sender, EventArgs e)
        {
            DataRow row = GetSelectedEquipment();

            if (row == null)
            {
                return;
            }

            StringBuilder details = new StringBuilder();

            details.AppendLine("BORROWED EQUIPMENT DETAILS");

            details.AppendLine("------------------------------");

            details.AppendLine(
                "Transaction ID: " + row["TransactionID"]);

            details.AppendLine(
                "Transaction Item ID: " + row["TransactionItemID"]);

            details.AppendLine(
                "Asset ID: " + row["AssetID"]);

            details.AppendLine(
                "Asset Code: " + row["AssetCode"]);

            details.AppendLine(
                "Equipment: " + row["EquipmentName"]);

            details.AppendLine(
                "Brand: " + row["Brand"]);

            details.AppendLine(
                "Model: " + row["Model"]);

            details.AppendLine(
                "Issue Date: " +
                Convert.ToDateTime(row["IssueDate"])
                .ToString("dd MMM yyyy"));

            details.AppendLine(
                "Due Date: " +
                Convert.ToDateTime(row["DueDate"])
                .ToString("dd MMM yyyy"));

            details.AppendLine(
                "Issue Condition: " + row["IssueCondition"]);

            details.AppendLine(
                "Current Status: " + row["DisplayStatus"]);

            details.AppendLine(
                "Return Remarks: " +
                (row["ReturnRemarks"] == DBNull.Value
                ? "None"
                : row["ReturnRemarks"].ToString()));

            MessageBox.Show(
                details.ToString(),
                "Borrowed Equipment Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        //
        // SEND NOTIFICATION TO EQUIPMENT OFFICERS
        //

        private void NotifyEquipmentOfficers(
            SqlConnection con,
            SqlTransaction transaction,
            string title,
            string message)
        {
            string query =
                "INSERT INTO Notifications " +

                "(UserID, Title, Message, CreatedAt, IsRead) " +

                "SELECT UserID, @title, @message, SYSDATETIME(), 0 " +

                "FROM Users " +

                "WHERE RoleID = 2 AND IsActive = 1";

            SqlCommand cmd = new SqlCommand(
                query, con, transaction);

            cmd.Parameters.AddWithValue("@title", title);

            cmd.Parameters.AddWithValue("@message", message);

            cmd.ExecuteNonQuery();
        }

        //
        // REQUEST EQUIPMENT RETURN
        //

        private void btnRequestReturn_Click(
            object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 3)
            {
                MessageBox.Show("Access denied.");

                return;
            }

            DataRow row = GetSelectedEquipment();

            if (row == null)
            {
                return;
            }

            string status = Convert.ToString(row["DisplayStatus"]);

            if (status == "Return Requested")
            {
                MessageBox.Show(
                    "Return has already been requested for this equipment.");

                return;
            }

            int transactionItemID =
                Convert.ToInt32(row["TransactionItemID"]);

            int assetID =
                Convert.ToInt32(row["AssetID"]);

            int transactionID =
                Convert.ToInt32(row["TransactionID"]);

            DialogResult result = MessageBox.Show(
                "Do you want to request return for this equipment?\n\n" +

                "Equipment: " + row["EquipmentName"] + "\n\n" +

                "Asset Code: " + row["AssetCode"] + "\n\n" +

                "Due Date: " +
                Convert.ToDateTime(row["DueDate"])
                .ToString("dd MMM yyyy"),

                "Confirm Return Request",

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
                        con.BeginTransaction();

                    try
                    {
                        // VERIFY BORROWED ITEM

                        SqlCommand check = new SqlCommand(
                            "SELECT COUNT(*) " +

                            "FROM BorrowTransactionItems BTI " +

                            "INNER JOIN BorrowTransactions BT " +

                            "ON BTI.TransactionID = BT.TransactionID " +

                            "INNER JOIN BorrowRequests BR " +

                            "ON BT.RequestID = BR.RequestID " +

                            "WHERE BTI.TransactionItemID = @itemID " +

                            "AND BTI.AssetID = @assetID " +

                            "AND BR.BorrowerID = @borrowerID " +

                            "AND BTI.ItemStatus = 'Issued' " +

                            "AND BT.TransactionStatus IN ('Active', 'Partially Returned')",

                            con, transaction);

                        check.Parameters.AddWithValue(
                            "@itemID", transactionItemID);

                        check.Parameters.AddWithValue(
                            "@assetID", assetID);

                        check.Parameters.AddWithValue(
                            "@borrowerID", Login.LoggedInUserID);

                        if (Convert.ToInt32(check.ExecuteScalar()) != 1)
                        {
                            throw new Exception(
                                "This borrowed equipment is no longer eligible for return request.");
                        }

                        // UPDATE RETURN REMARKS

                        SqlCommand update = new SqlCommand(
                            "UPDATE BorrowTransactionItems " +

                            "SET ReturnRemarks = @remarks " +

                            "WHERE TransactionItemID = @itemID " +

                            "AND ItemStatus = 'Issued'",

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
                                "Unable to submit return request.");
                        }

                        // NOTIFY EQUIPMENT OFFICERS

                        NotifyEquipmentOfficers(
                            con,
                            transaction,
                            "Equipment Return Request",

                            "Borrower ID: " + Login.LoggedInUserID +
                            " requested return of " +
                            row["EquipmentName"] +
                            " (Asset Code: " + row["AssetCode"] +
                            "). Transaction ID: " + transactionID);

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

                    "Equipment: " + row["EquipmentName"] + "\n\n" +

                    "Asset Code: " + row["AssetCode"] + "\n\n" +

                    "The Equipment Officer has been notified.\n\n" +

                    "The equipment will remain issued until it is physically received.",

                    "Return Request Submitted",

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadCounts();

                LoadData();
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
        // REPORT EQUIPMENT DAMAGE
        //

        private void btnReportDamage_Click(
            object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 3)
            {
                MessageBox.Show("Access denied.");

                return;
            }

            DataRow row = GetSelectedEquipment();

            if (row == null)
            {
                return;
            }

            int transactionItemID =
                Convert.ToInt32(row["TransactionItemID"]);

            int assetID =
                Convert.ToInt32(row["AssetID"]);

            string damageDescription;

            if (!ShowDamageDescriptionDialog(out damageDescription))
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
                        con.BeginTransaction();

                    try
                    {
                        // VERIFY BORROWED ITEM

                        SqlCommand check = new SqlCommand(
                            "SELECT COUNT(*) " +

                            "FROM BorrowTransactionItems BTI " +

                            "INNER JOIN BorrowTransactions BT " +

                            "ON BTI.TransactionID = BT.TransactionID " +

                            "INNER JOIN BorrowRequests BR " +

                            "ON BT.RequestID = BR.RequestID " +

                            "WHERE BTI.TransactionItemID = @itemID " +

                            "AND BTI.AssetID = @assetID " +

                            "AND BR.BorrowerID = @borrowerID " +

                            "AND BTI.ItemStatus = 'Issued' " +

                            "AND BT.TransactionStatus IN ('Active', 'Partially Returned')",

                            con, transaction);

                        check.Parameters.AddWithValue(
                            "@itemID", transactionItemID);

                        check.Parameters.AddWithValue(
                            "@assetID", assetID);

                        check.Parameters.AddWithValue(
                            "@borrowerID", Login.LoggedInUserID);

                        if (Convert.ToInt32(check.ExecuteScalar()) != 1)
                        {
                            throw new Exception(
                                "This equipment is not currently issued to you.");
                        }

                        // CHECK EXISTING DAMAGE REPORT

                        SqlCommand duplicateCheck = new SqlCommand(
                            "SELECT COUNT(*) " +

                            "FROM DamageReports " +

                            "WHERE TransactionItemID = @itemID " +

                            "AND ReportStatus IN ('Pending', 'Under Review')",

                            con, transaction);

                        duplicateCheck.Parameters.AddWithValue(
                            "@itemID", transactionItemID);

                        if (Convert.ToInt32(
                            duplicateCheck.ExecuteScalar()) > 0)
                        {
                            throw new Exception(
                                "A pending damage report already exists for this equipment.");
                        }

                        // INSERT DAMAGE REPORT

                        SqlCommand insert = new SqlCommand(
                            "INSERT INTO DamageReports " +

                            "(AssetID, TransactionItemID, ReportedBy, " +

                            "DamageDescription, Severity, ReportStatus) " +

                            "VALUES " +

                            "(@assetID, @itemID, @reportedBy, " +

                            "@description, 'Medium', 'Pending')",

                            con, transaction);

                        insert.Parameters.AddWithValue(
                            "@assetID", assetID);

                        insert.Parameters.AddWithValue(
                            "@itemID", transactionItemID);

                        insert.Parameters.AddWithValue(
                            "@reportedBy", Login.LoggedInUserID);

                        insert.Parameters.AddWithValue(
                            "@description", damageDescription);

                        insert.ExecuteNonQuery();

                        // NOTIFY EQUIPMENT OFFICERS

                        NotifyEquipmentOfficers(
                            con,
                            transaction,
                            "New Equipment Damage Report",

                            "Borrower ID: " + Login.LoggedInUserID +
                            " reported damage to " +
                            row["EquipmentName"] +
                            " (Asset Code: " + row["AssetCode"] +
                            "). Please review the damage report.");

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();

                        throw;
                    }
                }

                MessageBox.Show(
                    "Damage report submitted successfully!\n\n" +

                    "Equipment: " + row["EquipmentName"] + "\n\n" +

                    "Asset Code: " + row["AssetCode"] + "\n\n" +

                    "Severity: Medium\n\n" +

                    "Report Status: Pending\n\n" +

                    "The Equipment Officer has been notified.",

                    "Damage Report Submitted",

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to submit damage report.\n\n" + ex.Message,
                    "Damage Report Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // DAMAGE DESCRIPTION INPUT DIALOG
        //

        private bool ShowDamageDescriptionDialog(
            out string description)
        {
            description = "";

            using (Form dialog = new Form())
            {
                dialog.Text = "Report Equipment Damage";

                dialog.Size = new Size(480, 290);

                dialog.StartPosition = FormStartPosition.CenterParent;

                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;

                dialog.MaximizeBox = false;

                dialog.MinimizeBox = false;

                dialog.BackColor = Color.FromArgb(227, 232, 236);

                Label title = new Label();

                title.Text = "Describe the Equipment Damage";

                title.Font = new Font("Segoe UI", 12, FontStyle.Bold);

                title.ForeColor = Color.FromArgb(40, 52, 77);

                title.Location = new Point(20, 18);

                title.AutoSize = true;

                TextBox txtDescription = new TextBox();

                txtDescription.Multiline = true;

                txtDescription.ScrollBars = ScrollBars.Vertical;

                txtDescription.Font = new Font("Segoe UI", 10);

                txtDescription.Location = new Point(20, 55);

                txtDescription.Size = new Size(420, 115);

                Button btnSubmit = new Button();

                btnSubmit.Text = "Submit Report";

                btnSubmit.DialogResult = DialogResult.OK;

                btnSubmit.BackColor = Color.FromArgb(180, 35, 24);

                btnSubmit.ForeColor = Color.White;

                btnSubmit.FlatStyle = FlatStyle.Flat;

                btnSubmit.FlatAppearance.BorderSize = 0;

                btnSubmit.Font = new Font("Segoe UI", 10, FontStyle.Bold);

                btnSubmit.Size = new Size(140, 38);

                btnSubmit.Location = new Point(300, 190);

                Button btnCancel = new Button();

                btnCancel.Text = "Cancel";

                btnCancel.DialogResult = DialogResult.Cancel;

                btnCancel.Size = new Size(110, 38);

                btnCancel.Location = new Point(180, 190);

                btnCancel.Font = new Font("Segoe UI", 10, FontStyle.Bold);

                btnCancel.FlatStyle = FlatStyle.Flat;

                dialog.Controls.Add(title);

                dialog.Controls.Add(txtDescription);

                dialog.Controls.Add(btnSubmit);

                dialog.Controls.Add(btnCancel);

                dialog.AcceptButton = btnSubmit;

                dialog.CancelButton = btnCancel;

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return false;
                }

                if (string.IsNullOrWhiteSpace(txtDescription.Text) ||
                    txtDescription.Text.Trim().Length < 5)
                {
                    MessageBox.Show(
                        "Please enter a meaningful damage description (at least 5 characters).",

                        "Required Information",

                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                description = txtDescription.Text.Trim();

                return true;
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
