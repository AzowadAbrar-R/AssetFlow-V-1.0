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
    public partial class ManageUsers : Form
    {
        public static int SelectedUserID = 0;

        public ManageUsers()
        {
            InitializeComponent();

            txtSearchUser.TextChanged += txtSearchUser_TextChanged;

            cmbUserRole.SelectedIndexChanged += cmbUserRole_SelectedIndexChanged;

            btnViewDetails.Click += btnViewDetails_Click;

            btnDeactivate.Click += btnDeactivate_Click;

            staffDataGridView.SelectionChanged +=
                staffDataGridView_SelectionChanged;
        }

        // FORM LOAD

        private void ManageUsers_Load(object sender, EventArgs e)
        {
            this.Text = "AssetFlow - Manage Users";

            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            this.MaximizeBox = false;

            this.MinimizeBox = false;

            staffDataGridView.AutoGenerateColumns = true;

            LoadRoles();

            LoadData();
        }

        // LOAD USER ROLES

        private void LoadRoles()
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT RoleName FROM Roles ORDER BY RoleID", con);

            DataTable dt = new DataTable();

            da.Fill(dt);

            con.Close();

            cmbUserRole.Items.Clear();

            cmbUserRole.Items.Add("All Roles");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                cmbUserRole.Items.Add(
                    dt.Rows[i]["RoleName"].ToString());
            }

            cmbUserRole.SelectedIndex = 0;
        }

        // LOAD AND SEARCH USERS

        private void LoadData()
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            string search = txtSearchUser.Text.Trim();

            string role = cmbUserRole.Text;

            string query = @"
                SELECT
                    UserID,
                    FullName,
                    Email,
                    Phone,
                    RoleName,
                    UserStatus
                FROM vw_UserDetails
                WHERE
                    (
                        CAST(UserID AS NVARCHAR(20)) LIKE @search
                        OR FullName LIKE @search
                        OR Email LIKE @search
                        OR Phone LIKE @search
                    )";

            if (role != "" && role != "All Roles")
            {
                query = query + " AND RoleName = @role";
            }

            query = query + " ORDER BY UserID";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@search", "%" + search + "%");

            if (role != "" && role != "All Roles")
            {
                cmd.Parameters.AddWithValue("@role", role);
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();

            da.Fill(dt);

            staffDataGridView.DataSource = dt;

            // COLUMN HEADERS

            staffDataGridView.Columns["UserID"].HeaderText = "User ID";

            staffDataGridView.Columns["FullName"].HeaderText = "Full Name";

            staffDataGridView.Columns["Email"].HeaderText = "Email";

            staffDataGridView.Columns["Phone"].HeaderText = "Phone";

            staffDataGridView.Columns["RoleName"].HeaderText = "User Role";

            staffDataGridView.Columns["UserStatus"].HeaderText = "Status";

            // COLUMN WIDTH

            staffDataGridView.Columns["UserID"].FillWeight = 65;

            staffDataGridView.Columns["FullName"].FillWeight = 110;

            staffDataGridView.Columns["Email"].FillWeight = 150;

            staffDataGridView.Columns["Phone"].FillWeight = 100;

            staffDataGridView.Columns["RoleName"].FillWeight = 140;

            staffDataGridView.Columns["UserStatus"].FillWeight = 65;

            con.Close();

            staffDataGridView.ClearSelection();

            btnDeactivate.Text = "Deactivate";

            btnDeactivate.BackColor = Color.FromArgb(180, 35, 24);

            btnDeactivate.Enabled = false;

            btnEditUser.Enabled = false;

            btnViewDetails.Enabled = false;
        }

        // SEARCH USER

        private void txtSearchUser_TextChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        // FILTER BY ROLE

        private void cmbUserRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        // REFRESH

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearchUser.Clear();

            LoadRoles();

            LoadData();
        }

        // SELECT USER

        private void staffDataGridView_SelectionChanged(
            object sender, EventArgs e)
        {
            if (staffDataGridView.SelectedRows.Count == 0)
            {
                btnDeactivate.Enabled = false;

                btnEditUser.Enabled = false;

                btnViewDetails.Enabled = false;

                return;
            }

            if (!staffDataGridView.Columns.Contains("UserStatus"))
            {
                return;
            }

            if (staffDataGridView.SelectedRows[0].Cells["UserStatus"].Value == null)
            {
                return;
            }

            string status = staffDataGridView.SelectedRows[0]
                .Cells["UserStatus"].Value.ToString();

            btnViewDetails.Enabled = true;

            btnEditUser.Enabled = true;

            btnDeactivate.Enabled = true;

            if (status == "Active")
            {
                btnDeactivate.Text = "Deactivate";

                btnDeactivate.BackColor = Color.FromArgb(180, 35, 24);
            }
            else
            {
                btnDeactivate.Text = "Activate";

                btnDeactivate.BackColor = Color.FromArgb(25, 135, 84);
            }

            int userID = Convert.ToInt32(
                staffDataGridView.SelectedRows[0].Cells["UserID"].Value);

            string role = staffDataGridView.SelectedRows[0]
                .Cells["RoleName"].Value.ToString();

            // PROTECT ADMIN ACCOUNT

            if (userID == Login.LoggedInUserID ||
                role == "System Administrator")
            {
                btnDeactivate.Enabled = false;

                btnEditUser.Enabled = false;
            }
        }

        // VIEW USER DETAILS

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (staffDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user first.");

                return;
            }

            int userID = Convert.ToInt32(
                staffDataGridView.SelectedRows[0].Cells["UserID"].Value);

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM vw_UserDetails WHERE UserID = @id", con);

            cmd.Parameters.AddWithValue("@id", userID);

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();

            da.Fill(dt);

            con.Close();

            if (dt.Rows.Count > 0)
            {
                string details =
                    "User ID: " + dt.Rows[0]["UserID"] + "\n\n" +

                    "Full Name: " + dt.Rows[0]["FullName"] + "\n\n" +

                    "Username: " + dt.Rows[0]["Username"] + "\n\n" +

                    "Email: " + dt.Rows[0]["Email"] + "\n\n" +

                    "Phone: " + dt.Rows[0]["Phone"] + "\n\n" +

                    "User Role: " + dt.Rows[0]["RoleName"] + "\n\n" +

                    "Status: " + dt.Rows[0]["UserStatus"] + "\n\n" +

                    "Created Date: " +
                    Convert.ToDateTime(dt.Rows[0]["CreatedAt"])
                    .ToString("dd MMM yyyy");

                MessageBox.Show(
                    details,
                    "User Details",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("User record not found.");

                LoadData();
            }
        }

        // ACTIVATE OR DEACTIVATE USER

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            if (staffDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user first.");

                return;
            }

            int userID = Convert.ToInt32(
                staffDataGridView.SelectedRows[0].Cells["UserID"].Value);

            string fullName = staffDataGridView.SelectedRows[0]
                .Cells["FullName"].Value.ToString();

            string role = staffDataGridView.SelectedRows[0]
                .Cells["RoleName"].Value.ToString();

            string status = staffDataGridView.SelectedRows[0]
                .Cells["UserStatus"].Value.ToString();

            if (userID == Login.LoggedInUserID ||
                role == "System Administrator")
            {
                MessageBox.Show(
                    "Administrator accounts cannot be changed here.");

                return;
            }

            bool newStatus;

            string action;

            if (status == "Active")
            {
                newStatus = false;

                action = "deactivate";
            }
            else
            {
                newStatus = true;

                action = "activate";
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to " + action +
                " the account of " + fullName + "?",
                "Confirm Action",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                return;
            }

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "UPDATE Users SET IsActive = @status WHERE UserID = @id AND RoleID != 1 AND IsActive != @status",
                con);

            cmd.Parameters.AddWithValue("@status", newStatus);

            cmd.Parameters.AddWithValue("@id", userID);

            int rows = cmd.ExecuteNonQuery();

            con.Close();

            if (rows > 0)
            {
                if (newStatus == true)
                {
                    MessageBox.Show(
                        "User account activated successfully.");
                }
                else
                {
                    MessageBox.Show(
                        "User account deactivated successfully.");
                }
            }
            else
            {
                MessageBox.Show("No changes were made.");
            }

            LoadData();
        }

        // EDIT USER

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            if (staffDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user first.");

                return;
            }

            int selectedUserID = Convert.ToInt32(
                staffDataGridView.SelectedRows[0].Cells["UserID"].Value);

            string role = staffDataGridView.SelectedRows[0]
                .Cells["RoleName"].Value.ToString();

            if (selectedUserID == Login.LoggedInUserID ||
                role == "System Administrator")
            {
                MessageBox.Show(
                    "Administrator accounts cannot be edited here.");

                return;
            }

            EditUser editUserForm = new EditUser(selectedUserID);

            if (editUserForm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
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
