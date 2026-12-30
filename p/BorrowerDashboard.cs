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
    public partial class BorrowerDashboard : Form
    {
        public BorrowerDashboard()
        {
            InitializeComponent();
        }

        void LoadData()
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT * FROM vw_BorrowerDashboard WHERE BorrowerID=@id", con);
                

            cmd.Parameters.AddWithValue("@id", Login.LoggedInUserID);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            con.Close();

            if (dt.Rows.Count > 0)
            {
                lblPendingRequestsCount.Text =
                    dt.Rows[0]["PendingRequests"].ToString();

                lblApprovedRequestsCount.Text =
                    dt.Rows[0]["ApprovedRequests"].ToString();

                lblCurrentlyBorrowedCount.Text =
                    dt.Rows[0]["CurrentlyBorrowed"].ToString();

                lblOverdueEquipmentCount.Text =
                    dt.Rows[0]["OverdueEquipment"].ToString();
            }
        }

        void LoadRecentRequests()
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;TrustServerCertificate=True;");

            con.Open();

            SqlCommand cmd = new SqlCommand( "SELECT TOP 5 RequestID, RequestDate, ExpectedReturnDate, TotalRequestedQuantity, RequestStatus FROM vw_BorrowRequests WHERE BorrowerID=@id ORDER BY RequestDate DESC, RequestID DESC", con);

               
            cmd.Parameters.AddWithValue("@id", Login.LoggedInUserID);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            con.Close();

            myRecentRequestsDataGridView.DataSource = dt;
        }

        private void BorrowerSidebarPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnEquipmentDemands_Click(object sender, EventArgs e)
        {

        }

        private void btnBorrowingHistory_Click(object sender, EventArgs e)
        {

        }

        private void btnReturnsDamageReports_Click(object sender, EventArgs e)
        {

        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {

        }

        private void btnReturnsDamageReports_Click_1(object sender, EventArgs e)
        {
            Returns_DamageReports returnsDamageReports = new Returns_DamageReports();
            returnsDamageReports.Show();
            this.Hide();
        }

        private void btnEquipmentDemands_Click_1(object sender, EventArgs e)
        {
            BorrowerEquipmentDemands borrowerEquipmentDemands = new BorrowerEquipmentDemands();
            borrowerEquipmentDemands.Show();
            this.Hide();
        }

        private void btnMyCart_Click(object sender, EventArgs e)
        {
            MyCart myCartForm = new MyCart();
            myCartForm.Show();
            this.Hide();
        }

        private void btnMyRequests_Click(object sender, EventArgs e)
        {
            MyRequests myRequestsForm = new MyRequests();
            myRequestsForm.Show();
            this.Hide();
        }

        private void btnEquipmentCatalogue_Click(object sender, EventArgs e)
        {
            EquipmentCatalogue equipmentCatalogueForm = new EquipmentCatalogue();
            equipmentCatalogueForm.Show();
            this.Hide();
        }

        private void btnMyBorrowedEquipment_Click(object sender, EventArgs e)
        {
            MyBorrowedEquipment single = new MyBorrowedEquipment();
            single.Show();
            this.Hide();
        }

        private void btnBorrowingHistory_Click_1(object sender, EventArgs e)
        {
            BorrowingHistory borrowingHistoryForm = new BorrowingHistory();
            borrowingHistoryForm.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Login.LoggedInUserID = 0;
            Login.LoggedInFullName = "";
            Login.LoggedInRoleID = 0;

            Login loginForm = new Login();
            loginForm.Show();
            this.Hide();
        }

        private void BorrowerDashboard_Load(object sender, EventArgs e)
        {
            lblUserName.Text = Login.LoggedInFullName;
            lblUserID.Text = "User ID: " + Login.LoggedInUserID;

            LoadData();
            LoadRecentRequests();
        }

        private void myRecentRequestsDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnViewAllRequests_Click(object sender, EventArgs e)
        {

        }
    }
}