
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
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();

            staffRequestsDataGridView.SelectionChanged += staffRequestsDataGridView_SelectionChanged;
               
        }

        // FORM LOAD

        private void Form1_Load(object sender, EventArgs e)
        {
            lblUserName.Text = Login.LoggedInFullName;
            lblUserID.Text = "User ID: " + Login.LoggedInUserID;

            LoadData();
            LoadStaffRequests();
        }

        // LOAD DASHBOARD DATA

        private void LoadData()
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            // LOAD DASHBOARD SUMMARY

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM vw_AdministratorDashboard", con);

            DataTable dt = new DataTable();

            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                lblTotalUsersCount.Text =
                    dt.Rows[0]["TotalActiveUsers"].ToString();

                label2.Text =
                    dt.Rows[0]["TotalEquipment"].ToString();

                label6.Text =
                    dt.Rows[0]["PendingProcurementDemands"].ToString();
            }

            // COUNT PENDING STAFF REQUESTS

            SqlDataAdapter da2 = new SqlDataAdapter(
                "SELECT * FROM StaffRequests WHERE RequestStatus = 'Pending'", con);

            DataTable dt2 = new DataTable();

            da2.Fill(dt2);

            label4.Text = dt2.Rows.Count.ToString();

            con.Close();
        }

        // LOAD STAFF REQUESTS

        private void LoadStaffRequests()
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            string query = @"
                SELECT TOP 5
                    RequestID,
                    FullName,
                    RoleName,
                    RequestDate,
                    RequestStatus

                FROM StaffRequests

                INNER JOIN Roles
                ON StaffRequests.RoleID = Roles.RoleID

                WHERE RequestStatus = 'Pending'

                ORDER BY RequestDate DESC";

            SqlDataAdapter da = new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            da.Fill(dt);

            staffRequestsDataGridView.DataSource = dt;

            // COLUMN HEADERS

            staffRequestsDataGridView.Columns["RequestID"].HeaderText =
                "Request ID";

            staffRequestsDataGridView.Columns["FullName"].HeaderText =
                "Full Name";

            staffRequestsDataGridView.Columns["RoleName"].HeaderText =
                "Requested Role";

            staffRequestsDataGridView.Columns["RequestDate"].HeaderText =
                "Request Date";

            staffRequestsDataGridView.Columns["RequestStatus"].HeaderText =
                "Status";

            // DATE FORMAT

            staffRequestsDataGridView.Columns["RequestDate"]
                .DefaultCellStyle.Format = "dd MMM yyyy";

            // DISABLE SORTING

            foreach (DataGridViewColumn column in staffRequestsDataGridView.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            staffRequestsDataGridView.ClearSelection();

            con.Close();
        }

        // DATAGRIDVIEW SELECTION

        private void staffRequestsDataGridView_SelectionChanged(
            object sender, EventArgs e)
        {
            if (staffRequestsDataGridView.SelectedCells.Count > 0)
            {
                staffRequestsDataGridView.ClearSelection();
            }
        }

        // MANAGE USERS

        private void btnManageUsers_Click(object sender, EventArgs e)
        {
            ManageUsers manageUsersForm = new ManageUsers();

            manageUsersForm.Show();

            this.Hide();
        }

        // STAFF REQUESTS

        private void btnStaffRequests_Click(object sender, EventArgs e)
        {
            StaffRequests staffRequestsForm = new StaffRequests();

            staffRequestsForm.Show();

            this.Hide();
        }

        // EQUIPMENT INVENTORY

        private void btnInventory_Click(object sender, EventArgs e)
        {
            EquipmentInventory equipmentInventoryForm = new EquipmentInventory();

            equipmentInventoryForm.Show();

            this.Hide();
        }

        // CREATE STAFF

        private void btnCreateStaff_Click(object sender, EventArgs e)
        {
            CreateUser createUserForm = new CreateUser();

            createUserForm.Show();

            this.Hide();
        }

        // EQUIPMENT DEMANDS

        private void btnDemands_Click(object sender, EventArgs e)
        {
            EquipmentDemands equipmentDemandsForm = new EquipmentDemands();

            equipmentDemandsForm.Show();

            this.Hide();
        }

        // LOGOUT

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Login.LoggedInUserID = 0;
            Login.LoggedInFullName = "";
            Login.LoggedInRoleID = 0;

            Login loginForm = new Login();

            loginForm.Show();

            this.Hide();
        }

        // VIEW ALL STAFF REQUESTS

        private void btnViewAllStaffRequests_Click(
            object sender, EventArgs e)
        {
            StaffRequests staffRequestsForm = new StaffRequests();

            staffRequestsForm.Show();

            this.Hide();
        }

        // DATAGRIDVIEW CELL CLICK

        private void staffRequestsDataGridView_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            staffRequestsDataGridView.ClearSelection();
        }

        // DESIGNER EVENTS

        private void AdmincontentPanel_Paint(object sender, PaintEventArgs e)
        {

        }
        private void AdminSidebarPanel_Paint(object sender, PaintEventArgs e)
        {

        }
        private void button2_Click(object sender, EventArgs e)
        {

        }
        private void picAssetFlowLogo_Click(object sender, EventArgs e)
        {

        }
        private void lblHeaderTitle_Click(object sender, EventArgs e)
        {

        }
        private void AdminHeaderPanel_Paint(object sender, PaintEventArgs e)
        {

        }
        private void lblPendingStaffRequests_Click(object sender, EventArgs e)
        {

        }
        private void panelEquipmentDemands_Paint(object sender, PaintEventArgs e)
        {

        }
        private void label5_Click(object sender, EventArgs e)
        {

        }
        private void label6_Click(object sender, EventArgs e)
        {

        }
        private void panel3_Paint(object sender, PaintEventArgs e)
        {
        }
        private void panelTotalEquipment_Paint(object sender, PaintEventArgs e)
        {
        }
        private void label1_Click(object sender, EventArgs e)
        {
        }
        private void label2_Click(object sender, EventArgs e)
        {
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {
        }
        private void panelStaffRequests_Paint(object sender, PaintEventArgs e)
        {

        }
        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }
        private void panelTotalUsers_Paint(object sender, PaintEventArgs e)
        {

        }
        private void lblTotalUsersTitle_Click(object sender, EventArgs e)
        {

        }
        private void lblTotalUsersCount_Click(object sender, EventArgs e)
        {

        }
        private void panelUsersColor_Paint(object sender, PaintEventArgs e)
        {

        }
        private void lblDescription_Click(object sender, EventArgs e)
        {
        }
        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }
        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
