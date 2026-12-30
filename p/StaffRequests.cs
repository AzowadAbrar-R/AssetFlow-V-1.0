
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
    public partial class StaffRequests : Form
    {
        public StaffRequests()
        {
            InitializeComponent();

            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;

            btnViewDetails.Click += btnViewDetails_Click;

            btnApprove.Click += btnApprove_Click;

            btnReject.Click += btnReject_Click;

            staffRequestsDataGridView.SelectionChanged +=
                staffRequestsDataGridView_SelectionChanged;
        }

        

        private void StaffRequests_Load(object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 1)
            {
                MessageBox.Show("Access denied.");
                StaffContentPanel.Enabled = false;
                return;
            }

            cmbStatus.SelectedIndex = 0;

            LoadData();
        }


        private void LoadData()
        {
            if (Login.LoggedInRoleID != 1)
            {
                return;
            }

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            string search = txtSearchApplicant.Text.Trim();

            string status = cmbStatus.Text;

            string query = @"
                SELECT
                    RequestID,UserID, FullName,Email,Phone,RoleName,RequestDate, RequestStatus
                FROM StaffRequests
                INNER JOIN Roles
                ON StaffRequests.RoleID = Roles.RoleID
                WHERE
                    FullName LIKE @search
                    OR Email LIKE @search
                    OR Phone LIKE @search
                    OR CAST(RequestID AS NVARCHAR) LIKE @search
                    OR CAST(UserID AS NVARCHAR) LIKE @search";

            if (status != "All Status" && status != "")
            {
                query = @"
                    SELECT RequestID, UserID,FullName,Email, Phone,RoleName, RequestDate,RequestStatus  
                    FROM StaffRequests
                    INNER JOIN Roles
                    ON StaffRequests.RoleID = Roles.RoleID
                    WHERE
                        (FullName LIKE @search
                        OR Email LIKE @search
                        OR Phone LIKE @search
                        OR CAST(RequestID AS NVARCHAR) LIKE @search
                        OR CAST(UserID AS NVARCHAR) LIKE @search)
                        AND RequestStatus = @status";
            }
            else
            {
                query = @"
                    SELECT RequestID,UserID,FullName,Email,Phone,RoleName, RequestDate,RequestStatus
                    FROM StaffRequests
                    INNER JOIN Roles
                    ON StaffRequests.RoleID = Roles.RoleID
                    WHERE
                        FullName LIKE @search
                        OR Email LIKE @search
                        OR Phone LIKE @search
                        OR CAST(RequestID AS NVARCHAR) LIKE @search
                        OR CAST(UserID AS NVARCHAR) LIKE @search";
            }

            query = query + " ORDER BY RequestDate DESC";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@search", "%" + search + "%");

            if (status != "All Status" && status != "")
            {
                cmd.Parameters.AddWithValue("@status", status);
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();

            da.Fill(dt);

            staffRequestsDataGridView.AutoGenerateColumns = true;

            staffRequestsDataGridView.DataSource = dt;

            // COLUMN HEADERS

            staffRequestsDataGridView.Columns["RequestID"].HeaderText = "Request ID";
            staffRequestsDataGridView.Columns["UserID"].HeaderText = "User ID";
            staffRequestsDataGridView.Columns["FullName"].HeaderText = "Full Name";
            staffRequestsDataGridView.Columns["Email"].HeaderText = "Email";
            staffRequestsDataGridView.Columns["Phone"].HeaderText = "Phone";
            staffRequestsDataGridView.Columns["RoleName"].HeaderText = "Requested Role";
            staffRequestsDataGridView.Columns["RequestDate"].HeaderText = "Request Date";
            staffRequestsDataGridView.Columns["RequestStatus"].HeaderText = "Status";

            staffRequestsDataGridView.Columns["UserID"].Visible = false;

            staffRequestsDataGridView.Columns["RequestDate"]
                .DefaultCellStyle.Format = "dd MMM yyyy";

            foreach (DataGridViewColumn column in staffRequestsDataGridView.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            staffRequestsDataGridView.ClearSelection();

            btnViewDetails.Enabled = false;
            btnApprove.Enabled = false;
            btnReject.Enabled = false;

            con.Close();
        }

        // SEARCH

        private void txtSearchApplicant_TextChanged_1(object sender, EventArgs e)
        {
            LoadData();
        }

        // STATUS FILTER

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        // REFRESH

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearchApplicant.Clear();

            cmbStatus.SelectedIndex = 0;

            LoadData();
        }

        // SELECT ROW

        private void staffRequestsDataGridView_SelectionChanged(
            object sender, EventArgs e)
        {
            btnViewDetails.Enabled = false;
            btnApprove.Enabled = false;
            btnReject.Enabled = false;

            if (staffRequestsDataGridView.SelectedRows.Count == 0)
            {
                return;
            }

            DataGridViewRow row =
                staffRequestsDataGridView.SelectedRows[0];

            string status =
                row.Cells["RequestStatus"].Value.ToString();

            btnViewDetails.Enabled = true;

            if (status == "Pending")
            {
                btnApprove.Enabled = true;
                btnReject.Enabled = true;
            }
        }

        // VIEW DETAILS

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (staffRequestsDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a staff request first.");
                return;
            }

            DataGridViewRow row =
                staffRequestsDataGridView.SelectedRows[0];

            string requestID = row.Cells["RequestID"].Value.ToString();

            string userID = "Not linked";

            if (row.Cells["UserID"].Value != DBNull.Value)
            {
                userID = row.Cells["UserID"].Value.ToString();
            }

            string fullName = row.Cells["FullName"].Value.ToString();
            string email = row.Cells["Email"].Value.ToString();
            string phone = row.Cells["Phone"].Value.ToString();
            string role = row.Cells["RoleName"].Value.ToString();

            string requestDate =
                Convert.ToDateTime(row.Cells["RequestDate"].Value)
                .ToString("dd MMM yyyy");

            string status = row.Cells["RequestStatus"].Value.ToString();

            MessageBox.Show(
                "Request ID: " + requestID + "\n\n" +
                "User ID: " + userID + "\n\n" +
                "Full Name: " + fullName + "\n\n" +
                "Email: " + email + "\n\n" +
                "Phone: " + phone + "\n\n" +
                "Requested Role: " + role + "\n\n" +
                "Request Date: " + requestDate + "\n\n" +
                "Status: " + status,
                "Staff Request Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // APPROVE REQUEST

        private void btnApprove_Click(object sender, EventArgs e)
        {
            UpdateRequestStatus("Approved", 1);
        }

        // REJECT REQUEST

        private void btnReject_Click(object sender, EventArgs e)
        {
            UpdateRequestStatus("Rejected", 0);
        }

        // UPDATE REQUEST STATUS

        private void UpdateRequestStatus(string newStatus, int isActive)
        {
            if (staffRequestsDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a staff request first.");
                return;
            }

            DataGridViewRow row =
                staffRequestsDataGridView.SelectedRows[0];

            int requestID =
                Convert.ToInt32(row.Cells["RequestID"].Value);

            string fullName =
                row.Cells["FullName"].Value.ToString();

            string currentStatus =
                row.Cells["RequestStatus"].Value.ToString();

            if (currentStatus != "Pending")
            {
                MessageBox.Show("Only pending requests can be reviewed.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to " + newStatus +
                " the request of " + fullName + "?",
                "Confirm Request",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            SqlCommand cmd1 = new SqlCommand(
                "SELECT UserID, RoleID FROM StaffRequests WHERE RequestID = @id",
                con);

            cmd1.Parameters.AddWithValue("@id", requestID);

            SqlDataAdapter da = new SqlDataAdapter(cmd1);

            DataTable dt = new DataTable();

            da.Fill(dt);

            int roleID = Convert.ToInt32(dt.Rows[0]["RoleID"]);

            if (roleID != 2 && roleID != 4)
            {
                MessageBox.Show("Invalid staff role.");
                con.Close();
                return;
            }

            if (dt.Rows[0]["UserID"] != DBNull.Value)
            {
                int userID = Convert.ToInt32(dt.Rows[0]["UserID"]);

                SqlCommand cmd2 = new SqlCommand(
                    "UPDATE Users SET IsActive = @active WHERE UserID = @id",
                    con);

                cmd2.Parameters.AddWithValue("@active", isActive);
                cmd2.Parameters.AddWithValue("@id", userID);

                cmd2.ExecuteNonQuery();
            }
            else if (newStatus == "Approved")
            {
                MessageBox.Show("This request is not linked to a user account.");
                con.Close();
                return;
            }

            SqlCommand cmd3 = new SqlCommand(
                "UPDATE StaffRequests SET RequestStatus = @status, ReviewedBy = @adminID, ReviewedAt = GETDATE() WHERE RequestID = @id",
                con);

            cmd3.Parameters.AddWithValue("@status", newStatus);
            cmd3.Parameters.AddWithValue("@adminID", Login.LoggedInUserID);
            cmd3.Parameters.AddWithValue("@id", requestID);

            cmd3.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Request " + newStatus + " successfully.");

            LoadData();
        }

        // BACK TO ADMIN DASHBOARD

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminDashboard adminDashboardForm = new AdminDashboard();

            adminDashboardForm.Show();

            this.Hide();
        }
    }
}
