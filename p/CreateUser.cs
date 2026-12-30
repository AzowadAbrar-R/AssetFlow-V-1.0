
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
using System.Xml.Linq;

namespace p
{
    public partial class CreateUser : Form
    {
        public CreateUser()
        {
            InitializeComponent();

            btnCreateUser.Click += btnCreateUser_Click;
        }

        // FORM LOAD

        private void CreateUser_Load(object sender, EventArgs e)
        {
            this.Text = "AssetFlow - Create User";

            if (Login.LoggedInRoleID != 1)
            {
                MessageBox.Show("Access denied.");

                panelCreateUserCard.Enabled = false;

                return;
            }

            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbRole.Items.Clear();

            cmbRole.Items.Add("Select Role");

            cmbRole.Items.Add("Equipment Officer");

            cmbRole.Items.Add("Maintenance Technician");

            cmbRole.SelectedIndex = 0;

            txtPassword.UseSystemPasswordChar = true;

            txtConfirmPassword.UseSystemPasswordChar = true;

            txtFullName.MaxLength = 100;

            txtEmail.MaxLength = 50;

            txtPhoneNumber.MaxLength = 11;

            txtPassword.MaxLength = 255;

            txtConfirmPassword.MaxLength = 255;

            txtFullName.Focus();
        }

        // CREATE USER

        private void btnCreateUser_Click(object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 1)
            {
                MessageBox.Show("Access denied.");

                return;
            }

            // CHECK EMPTY FIELDS

            if (txtFullName.Text.Trim() == "" ||
                txtEmail.Text.Trim() == "" ||
                txtPhoneNumber.Text.Trim() == "" ||
                txtPassword.Text == "" ||
                txtConfirmPassword.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");

                return;
            }

            // CHECK EMAIL

            if (!txtEmail.Text.Contains("@") ||
                !txtEmail.Text.Contains("."))
            {
                MessageBox.Show("Please enter a valid email address.");

                return;
            }

            // CHECK PHONE NUMBER

            if (txtPhoneNumber.Text.Trim().Length != 11 ||
                !txtPhoneNumber.Text.Trim().All(char.IsDigit))
            {
                MessageBox.Show("Please enter an 11-digit phone number.");

                return;
            }

            // CHECK ROLE

            if (cmbRole.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select a staff role.");

                return;
            }

            // CHECK PASSWORD LENGTH

            if (txtPassword.Text.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters long.");

                return;
            }

            // CHECK PASSWORD MATCH

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.");

                return;
            }

            // GET ROLE ID

            int roleID = 0;

            if (cmbRole.Text == "Equipment Officer")
            {
                roleID = 2;
            }
            else if (cmbRole.Text == "Maintenance Technician")
            {
                roleID = 4;
            }

            if (roleID == 0)
            {
                MessageBox.Show("Please select a valid role.");

                return;
            }

            // CONFIRM ACCOUNT CREATION

            DialogResult result = MessageBox.Show(
                "Are you sure you want to create this staff account?",
                "Confirm Account Creation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            // DATABASE CONNECTION

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            // CHECK EXISTING EMAIL

            SqlCommand check = new SqlCommand(
                "SELECT * FROM Users WHERE Email = @email OR Username = @email",
                con);

            check.Parameters.AddWithValue(
                "@email", txtEmail.Text.Trim());

            SqlDataAdapter da = new SqlDataAdapter(check);

            DataTable dt = new DataTable();

            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("This email is already registered.");

                con.Close();

                return;
            }

            // INSERT NEW USER

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Users (FullName, Username, Password, Email, Phone, RoleID, IsActive) VALUES (@name, @username, @password, @email, @phone, @roleID, 1)",
                con);

            cmd.Parameters.AddWithValue(
                "@name", txtFullName.Text.Trim());

            cmd.Parameters.AddWithValue(
                "@username", txtEmail.Text.Trim());

            cmd.Parameters.AddWithValue(
                "@password", txtPassword.Text);

            cmd.Parameters.AddWithValue(
                "@email", txtEmail.Text.Trim());

            cmd.Parameters.AddWithValue(
                "@phone", txtPhoneNumber.Text.Trim());

            cmd.Parameters.AddWithValue(
                "@roleID", roleID);

            int rows = cmd.ExecuteNonQuery();

            con.Close();

            if (rows > 0)
            {
                MessageBox.Show(
                    "Staff Account Created Successfully!\n\n" +
                    "Full Name: " + txtFullName.Text.Trim() + "\n\n" +
                    "Email: " + txtEmail.Text.Trim() + "\n\n" +
                    "Role: " + cmbRole.Text + "\n\n" +
                    "Account Status: Active",
                    "Account Created Successfully",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearFields();
            }
            else
            {
                MessageBox.Show("Account creation failed.");
            }
        }

        // CLEAR FIELDS

        private void ClearFields()
        {
            txtFullName.Clear();

            txtEmail.Clear();

            txtPhoneNumber.Clear();

            txtPassword.Clear();

            txtConfirmPassword.Clear();

            cmbRole.SelectedIndex = 0;

            txtFullName.Focus();
        }

        // DESIGNER EVENTS

        private void panelCreateUserCard_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblEmail_Click(object sender, EventArgs e)
        {

        }

        private void lblRole_Click(object sender, EventArgs e)
        {

        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblConfirmPassword_Click(object sender, EventArgs e)
        {

        }

        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFullName_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblFullName_Click(object sender, EventArgs e)
        {

        }

        // BACK TO ADMIN DASHBOARD

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminDashboard ad = new AdminDashboard();

            ad.Show();

            this.Hide();
        }
    }
}
