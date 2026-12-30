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
    public partial class Signup : Form
    {
        public Signup()
        {
            InitializeComponent();

            roleComboBox.Items.Clear();

            roleComboBox.Items.Add("Borrower");
            roleComboBox.Items.Add("Equipment Officer");
            roleComboBox.Items.Add("Maintenance Technician");

            roleComboBox.Enabled = true;

            roleComboBox.DropDownStyle = ComboBoxStyle.DropDownList;

            roleComboBox.SelectedIndexChanged -= roleComboBox_SelectedIndexChanged;
            roleComboBox.SelectedIndexChanged += roleComboBox_SelectedIndexChanged;

            roleComboBox.SelectedIndex = 0;

            passwordTextBox.Enabled = true;
            confirmPasswordTextBox.Enabled = true;

            passwordTextBox.UseSystemPasswordChar = true;
            confirmPasswordTextBox.UseSystemPasswordChar = true;

            signUpButton.Text = "Sign Up";
        }

        private void loginLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Hide();
        }

        private void fullNameTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void roleComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (roleComboBox.Text == "Borrower")
            {
                signUpButton.Text = "Sign Up";
            }
            else
            {
                signUpButton.Text = "Send Request";
            }
        }

        private void passwordTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void signUpButton_Click(object sender, EventArgs e)
        {
            if (fullNameTextBox.Text.Trim() == "" ||
                emailTextBox.Text.Trim() == "" ||
                phoneTextBox.Text.Trim() == "" ||
                passwordTextBox.Text == "" ||
                confirmPasswordTextBox.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (!emailTextBox.Text.Contains("@") ||
                !emailTextBox.Text.Contains("."))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            if (phoneTextBox.Text.Trim().Length != 11 ||
                !phoneTextBox.Text.Trim().All(char.IsDigit))
            {
                MessageBox.Show("Please enter an 11-digit phone number.");
                return;
            }

            if (passwordTextBox.Text.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters long.");
                return;
            }

            if (passwordTextBox.Text != confirmPasswordTextBox.Text)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            int roleID = 0;

            int isActive = 0;

            if (roleComboBox.Text == "Borrower")
            {
                roleID = 3;
                isActive = 1;
            }
            else if (roleComboBox.Text == "Equipment Officer")
            {
                roleID = 2;
                isActive = 0;
            }
            else if (roleComboBox.Text == "Maintenance Technician")
            {
                roleID = 4;
                isActive = 0;
            }

            if (roleID == 0)
            {
                MessageBox.Show("Please select a valid role.");
                return;
            }

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            SqlCommand check = new SqlCommand(
                "SELECT UserID FROM Users WHERE Email=@email OR Username=@email", con);

            check.Parameters.AddWithValue("@email", emailTextBox.Text.Trim());

            SqlDataAdapter da = new SqlDataAdapter(check);

            DataTable dt = new DataTable();

            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                con.Close();

                MessageBox.Show("This email is already registered.");

                return;
            }

            SqlTransaction transaction = con.BeginTransaction();

            int userID = 0;

            try
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Users " +
                    "(FullName, Username, Password, Email, Phone, RoleID, IsActive) " +
                    "VALUES " +
                    "(@name, @username, @password, @email, @phone, @roleID, @isActive); " +
                    "SELECT SCOPE_IDENTITY();", con, transaction);

                cmd.Parameters.AddWithValue("@name", fullNameTextBox.Text.Trim());

                cmd.Parameters.AddWithValue("@username", emailTextBox.Text.Trim());

                cmd.Parameters.AddWithValue("@password", passwordTextBox.Text);

                cmd.Parameters.AddWithValue("@email", emailTextBox.Text.Trim());

                cmd.Parameters.AddWithValue("@phone", phoneTextBox.Text.Trim());

                cmd.Parameters.AddWithValue("@roleID", roleID);

                cmd.Parameters.AddWithValue("@isActive", isActive);

                userID = Convert.ToInt32(cmd.ExecuteScalar());

                if (roleID == 2 || roleID == 4)
                {
                    SqlCommand request = new SqlCommand(
                        "INSERT INTO StaffRequests " +
                        "(UserID, FullName, Email, Phone, RoleID, RequestStatus) " +
                        "VALUES " +
                        "(@userID, @name, @email, @phone, @roleID, 'Pending')",
                        con, transaction);

                    request.Parameters.AddWithValue("@userID", userID);

                    request.Parameters.AddWithValue("@name", fullNameTextBox.Text.Trim());

                    request.Parameters.AddWithValue("@email", emailTextBox.Text.Trim());

                    request.Parameters.AddWithValue("@phone", phoneTextBox.Text.Trim());

                    request.Parameters.AddWithValue("@roleID", roleID);

                    request.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch (Exception)
            {
                transaction.Rollback();

                MessageBox.Show(
                    "Registration failed. Please try again.",
                    "Registration Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }
            finally
            {
                con.Close();
            }

            if (roleID == 3)
            {
                MessageBox.Show(
                    "Registration Successful!\n\n" +
                    "Your User ID is: " + userID + "\n\n" +
                    "Please save your User ID for future login.",
                    "Account Created Successfully",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    "Registration Request Submitted Successfully!\n\n" +
                    "Your User ID is: " + userID + "\n\n" +
                    "Requested Role: " + roleComboBox.Text + "\n\n" +
                    "Your account is pending administrator approval.\n\n" +
                    "You can log in after your account is approved.",
                    "Request Submitted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            Login loginForm = new Login();
            loginForm.Show();
            this.Hide();
        }

        private void confirmPasswordTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void Signup_Load(object sender, EventArgs e)
        {

        }
    }
}