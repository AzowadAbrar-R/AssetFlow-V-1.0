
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
    public partial class EquipmentOfficerDashboard : Form
    {
        string connectionString = "Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;";

           
        public EquipmentOfficerDashboard()
        {
            InitializeComponent();

            
        }

        private void EquipmentOfficerDashboard_Load(object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 2)
            {
                MessageBox.Show("Access denied.");
                this.Close();
                return;
            }

            lblUserName.Text = Login.LoggedInFullName;
            lblUserID.Text = "User ID: " + Login.LoggedInUserID;

            lblWelcome_officer.Text = "Welcome, Equipment Officer!";

            LoadDashboardData();
            LoadPendingBorrowRequests();
        }

        //
        // LOAD DASHBOARD SUMMARY
        //

        private void LoadDashboardData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlCommand cmdTotal = new SqlCommand(
                        "SELECT COUNT(*) FROM Assets", con);

                    int totalEquipment =
                        Convert.ToInt32(cmdTotal.ExecuteScalar());

                    SqlCommand cmdAvailable = new SqlCommand(
                        "SELECT COUNT(*) FROM Assets WHERE AssetStatus = 'Available'",
                        con);

                    int availableEquipment =
                        Convert.ToInt32(cmdAvailable.ExecuteScalar());

                    SqlCommand cmdPending = new SqlCommand(
                        "SELECT COUNT(*) FROM BorrowRequests WHERE RequestStatus = 'Pending'",
                        con);

                    int pendingRequests =
                        Convert.ToInt32(cmdPending.ExecuteScalar());

                    SqlCommand cmdIssued = new SqlCommand(
                        "SELECT COUNT(*) FROM Assets WHERE AssetStatus = 'Borrowed'",
                        con);

                    int issuedEquipment =
                        Convert.ToInt32(cmdIssued.ExecuteScalar());

                    lblTotalUsersCount.Text = totalEquipment.ToString();

                    label2.Text = availableEquipment.ToString();

                    label4.Text = pendingRequests.ToString();

                    label6.Text = issuedEquipment.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load dashboard information.\n\n" + ex.Message,
                    "Dashboard Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        //
        // LOAD PENDING BORROW REQUESTS
        

        private void LoadPendingBorrowRequests()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query =
                        "SELECT TOP 5 " +
                        "RequestID, " +
                        "BorrowerName, " +
                        "CAST(TotalRequestedQuantity AS NVARCHAR(20)) + ' unit(s)' AS EquipmentItems, " +
                        "TotalRequestedQuantity AS TotalQuantity, " +
                        "RequestDate AS SubmittedDate, " +
                        "ExpectedBorrowDate AS CollectionDate, " +
                        "RequestStatus AS Status " +
                        "FROM vw_BorrowRequests " +
                        "WHERE RequestStatus = 'Pending' " +
                        "ORDER BY RequestDate DESC, RequestID DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    // AUTOMATICALLY GENERATE COLUMNS

                    staffRequestsDataGridView.AutoGenerateColumns = true;

                    staffRequestsDataGridView.DataSource = dt;

                    // COLUMN HEADERS

                    staffRequestsDataGridView.Columns["RequestID"].HeaderText =
                        "Request ID";

                    staffRequestsDataGridView.Columns["BorrowerName"].HeaderText =
                        "Borrower Name";

                    staffRequestsDataGridView.Columns["EquipmentItems"].HeaderText =
                        "Equipment Items";

                    staffRequestsDataGridView.Columns["TotalQuantity"].HeaderText =
                        "Total Quantity";

                    staffRequestsDataGridView.Columns["SubmittedDate"].HeaderText =
                        "Submitted Date";

                    staffRequestsDataGridView.Columns["CollectionDate"].HeaderText =
                        "Collection Date";

                    staffRequestsDataGridView.Columns["Status"].HeaderText =
                        "Status";

                    // DATE FORMAT

                    staffRequestsDataGridView.Columns["SubmittedDate"]
                        .DefaultCellStyle.Format = "dd MMM yyyy";

                    staffRequestsDataGridView.Columns["CollectionDate"]
                        .DefaultCellStyle.Format = "dd MMM yyyy";

                    // NAVY BLUE HEADER

                    staffRequestsDataGridView.EnableHeadersVisualStyles = false;

                    staffRequestsDataGridView.ColumnHeadersDefaultCellStyle.BackColor =
                        Color.FromArgb(40, 52, 77);

                    staffRequestsDataGridView.ColumnHeadersDefaultCellStyle.ForeColor =
                        Color.White;

                    staffRequestsDataGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                        Color.FromArgb(40, 52, 77);

                    staffRequestsDataGridView.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                        Color.White;

                    // ROW SELECTION

                    staffRequestsDataGridView.ReadOnly = true;

                    staffRequestsDataGridView.MultiSelect = false;

                    staffRequestsDataGridView.SelectionMode =
                        DataGridViewSelectionMode.FullRowSelect;

                    staffRequestsDataGridView.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load pending borrow requests.\n\n" + ex.Message,
                    "Request Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        //
        // VIEW ALL BORROW REQUESTS
        //

        private void btnViewAllStaffRequests_Click(object sender, EventArgs e)
        {
            BorrowerRequests borrowerRequestsForm = new BorrowerRequests();

            borrowerRequestsForm.Show();

            this.Hide();
        }

        //
        // MANAGE EQUIPMENT
        //

        private void btnManageEquipment_Click(object sender, EventArgs e)
        {
            ManageEquipment manageEquipmentForm = new ManageEquipment();

            manageEquipmentForm.Show();

            this.Hide();
        }

        //
        // BORROW REQUESTS
        //

        private void btnBorrowerReq_Click(object sender, EventArgs e)
        {
            BorrowerRequests borrowerRequestsForm = new BorrowerRequests();

            borrowerRequestsForm.Show();

            this.Hide();
        }

        //
        // ISSUE EQUIPMENT
        //

        private void btnIssueEquipment_Click(object sender, EventArgs e)
        {
            IssueEquipment issueEquipmentForm = new IssueEquipment();

            issueEquipmentForm.Show();

            this.Hide();
        }

        //
        // RETURN EQUIPMENT
        //

        private void btnRtrnEquipment_Click(object sender, EventArgs e)
        {
            ReturnEquipment returnEquipmentForm = new ReturnEquipment();

            returnEquipmentForm.Show();

            this.Hide();
        }

        //
        // EQUIPMENT DEMANDS
        //

        private void btnDemands_Click(object sender, EventArgs e)
        {
            EquipmentOfficerEquipmentDemands equipmentDemandsForm =
                new EquipmentOfficerEquipmentDemands();

            equipmentDemandsForm.Show();

            this.Hide();
        }

        //
        // MAINTENANCE
        //

        private void btnMaintenance_Click(object sender, EventArgs e)
        {
            OfficerMaintenance officerMaintenanceForm =
                new OfficerMaintenance();

            officerMaintenanceForm.Show();

            this.Hide();
        }

        //
        // LOGOUT
        //

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            Login.LoggedInUserID = 0;

            Login.LoggedInFullName = "";

            Login.LoggedInRoleID = 0;

            Login loginForm = new Login();

            loginForm.Show();

            this.Hide();
        }

        private void staffRequestsDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
