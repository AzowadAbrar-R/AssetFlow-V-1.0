using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace p
{
    public partial class EditUser : Form
    {
        private int userID;
        private int originalRoleID;

        public EditUser()
        {
            InitializeComponent();

            this.Load -= EditUser_Load;
            this.Load += EditUser_Load;

            btnBack.Click -= btnBack_Click;
            btnBack.Click += btnBack_Click;

            btnSaveChanges.Click -= btnSaveChanges_Click;
            btnSaveChanges.Click += btnSaveChanges_Click;
        }

        public EditUser(int selectedUserID) : this()
        {
            userID = selectedUserID;
        }

        private void EditUser_Load(object sender, EventArgs e)
        {
            btnSaveChanges.Enabled = false;

            txtUserID.ReadOnly = true;

            cmbAccountStatus.Items.Clear();

            cmbAccountStatus.Items.Add("Active");
            cmbAccountStatus.Items.Add("Inactive");

            if (Login.LoggedInRoleID != 1 ||
                userID == 0 ||
                userID == Login.LoggedInUserID)
            {
                MessageBox.Show("Invalid user or access denied.");
                return;
            }

            LoadRoles();

            LoadUserData();
        }

        private void LoadRoles()
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT RoleID, RoleName FROM Roles WHERE RoleID != 1 ORDER BY RoleID", con);

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();

            da.Fill(dt);

            con.Close();

            cmbUserRole.DisplayMember = "RoleName";

            cmbUserRole.ValueMember = "RoleID";

            cmbUserRole.DataSource = dt;
        }

        private void LoadUserData()
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT UserID, FullName, Email, Phone, RoleID, IsActive FROM Users WHERE UserID = @id AND RoleID != 1", con);

            cmd.Parameters.AddWithValue("@id", userID);

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();

            da.Fill(dt);

            con.Close();

            if (dt.Rows.Count > 0)
            {
                txtUserID.Text = dt.Rows[0]["UserID"].ToString();

                txtFullName.Text = dt.Rows[0]["FullName"].ToString();

                txtEmail.Text = dt.Rows[0]["Email"].ToString();

                txtPhone.Text = dt.Rows[0]["Phone"].ToString();

                originalRoleID = Convert.ToInt32(
                    dt.Rows[0]["RoleID"]);

                cmbUserRole.SelectedValue = originalRoleID;

                bool isActive = Convert.ToBoolean(
                    dt.Rows[0]["IsActive"]);

                if (isActive == true)
                {
                    cmbAccountStatus.SelectedItem = "Active";
                }
                else
                {
                    cmbAccountStatus.SelectedItem = "Inactive";
                }

                btnSaveChanges.Enabled = true;
            }
            else
            {
                MessageBox.Show("User record not found.");

                btnSaveChanges.Enabled = false;
            }
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 1 ||
                userID == 0 ||
                userID == Login.LoggedInUserID)
            {
                MessageBox.Show("Access denied.");
                return;
            }

            string fullName = txtFullName.Text.Trim();

            string email = txtEmail.Text.Trim();

            string phone = txtPhone.Text.Trim();

            if (fullName == "" || email == "" || phone == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Please enter a valid email address.");

                txtEmail.Focus();

                return;
            }

            if (!Regex.IsMatch(phone, @"^01[0-9]{9}$"))
            {
                MessageBox.Show("Please enter a valid 11-digit phone number.");

                txtPhone.Focus();

                return;
            }

            if (cmbUserRole.SelectedIndex == -1 ||
                cmbAccountStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please select user role and account status.");
                return;
            }

            int roleID = Convert.ToInt32(
                cmbUserRole.SelectedValue);

            if (roleID == 1)
            {
                MessageBox.Show("Administrator role cannot be assigned here.");
                return;
            }

            bool isActive;

            if (cmbAccountStatus.Text == "Active")
            {
                isActive = true;
            }
            else
            {
                isActive = false;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to save these changes?",
                "Confirm Changes",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            SqlCommand checkEmail = new SqlCommand(
                "SELECT COUNT(*) FROM Users WHERE Email = @email AND UserID != @id", con);

            checkEmail.Parameters.AddWithValue("@email", email);

            checkEmail.Parameters.AddWithValue("@id", userID);

            int emailCount = Convert.ToInt32(
                checkEmail.ExecuteScalar());

            if (emailCount > 0)
            {
                con.Close();

                MessageBox.Show("This email address is already in use.");

                txtEmail.Focus();

                return;
            }

            if (roleID != originalRoleID)
            {
                SqlCommand checkWork = new SqlCommand(
                    "SELECT " +

                    "(SELECT COUNT(*) FROM BorrowRequests " +
                    "WHERE BorrowerID = @id AND RequestStatus IN ('Pending', 'Approved', 'Partially Issued')) + " +

                    "(SELECT COUNT(*) FROM vw_ActiveBorrowings " +
                    "WHERE BorrowerID = @id) + " +

                    "(SELECT COUNT(*) FROM MaintenanceTickets " +
                    "WHERE AssignedTechnicianID = @id " +
                    "AND TicketStatus IN ('Pending', 'Assigned', 'In Progress')) + " +

                    "(SELECT COUNT(*) FROM MaintenanceRecords " +
                    "WHERE TechnicianID = @id AND HandoverStatus != 'Received') + " +

                    "(SELECT COUNT(*) FROM EquipmentDemands " +
                    "WHERE BorrowerID = @id AND DemandStatus IN ('Submitted', 'Under Review', 'Approved', 'Forwarded')) + " +

                    "(SELECT COUNT(*) FROM ProcurementDemands " +
                    "WHERE RequestedBy = @id AND ProcurementStatus IN ('Pending', 'Under Review', 'Approved', 'Partially Fulfilled'))", con);

                checkWork.Parameters.AddWithValue("@id", userID);

                int activeWork = Convert.ToInt32(
                    checkWork.ExecuteScalar());

                if (activeWork > 0)
                {
                    con.Close();

                    MessageBox.Show(
                        "User role cannot be changed because this user has ongoing activities.");

                    return;
                }
            }

            SqlCommand cmd = new SqlCommand(
                "UPDATE Users SET FullName = @name, Email = @email, Phone = @phone, RoleID = @role, IsActive = @status WHERE UserID = @id AND RoleID != 1 AND RoleID = @oldRole", con);

            cmd.Parameters.AddWithValue("@name", fullName);

            cmd.Parameters.AddWithValue("@email", email);

            cmd.Parameters.AddWithValue("@phone", phone);

            cmd.Parameters.AddWithValue("@role", roleID);

            cmd.Parameters.AddWithValue("@status", isActive);

            cmd.Parameters.AddWithValue("@id", userID);

            cmd.Parameters.AddWithValue("@oldRole", originalRoleID);

            int rows = cmd.ExecuteNonQuery();

            con.Close();

            if (rows > 0)
            {
                MessageBox.Show(
                    "User information updated successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;

                this.Close();
            }
            else
            {
                MessageBox.Show("User information could not be updated.");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;

            this.Close();
        }
    }
}