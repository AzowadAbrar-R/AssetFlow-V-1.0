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
    public partial class TechnicianDashboard : Form
    {
        string conStr = "Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;";

        public TechnicianDashboard()
        {
            InitializeComponent();

            this.Load += TechnicianDashboard_Load;
            this.btnlogout.Click += btnlogout_Click;
            this.TechnicianbtnViewAllTickets.Click += TechnicianbtnViewAllTickets_Click;
        }

        private void TechnicianDashboard_Load(object sender, EventArgs e)
        {
            TechnicianlblWelcome.Text = "Welcome, " + Login.LoggedInFullName + "!";
            TechnicianlblProfileName.Text = Login.LoggedInFullName;

            LoadSummaryCards();
            LoadRecentTickets();
        }

        private void LoadSummaryCards()
        {
            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT AssignedTickets, PendingMaintenance, InProgress, Completed FROM vw_TechnicianDashboard WHERE TechnicianID=@id", con);
            cmd.Parameters.AddWithValue("@id", Login.LoggedInUserID);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            con.Close();

            if (dt.Rows.Count > 0)
            {
                TechnicianlblAssignedCount.Text = dt.Rows[0]["AssignedTickets"].ToString();
                TechnicianlblPendingCount.Text = dt.Rows[0]["PendingMaintenance"].ToString();
                TechnicianlblInProgressCount.Text = dt.Rows[0]["InProgress"].ToString();
                TechnicianlblCompletedCount.Text = dt.Rows[0]["Completed"].ToString();
            }
        }

        private void LoadRecentTickets()
        {
            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT TOP 10 TicketID, AssetCode, EquipmentName, Priority, TicketStatus, AssignedAt FROM vw_MaintenanceTickets WHERE AssignedTechnicianID=@id ORDER BY CreatedAt DESC", con);
            cmd.Parameters.AddWithValue("@id", Login.LoggedInUserID);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            con.Close();

            TechniciandgvRecentTickets.DataSource = dt;
        }

        private void TechnicianbtnViewAllTickets_Click(object sender, EventArgs e)
        {
            AssignedTickets assignedTicketsForm = new AssignedTickets();
            assignedTicketsForm.Show();
            this.Hide();
        }

        private void TechnecianbtnAssignedTickets_Click_2(object sender, EventArgs e)
        {
            AssignedTickets assignedTicketsForm = new AssignedTickets();
            assignedTicketsForm.Show();
            this.Hide();
        }

        private void TechnecianbtnOngoingMaintenance_Click_1(object sender, EventArgs e)
        {
            OngoingMaintenance ongoingMaintenanceForm = new OngoingMaintenance();
            ongoingMaintenanceForm.Show();
            this.Hide();
        }

        private void TechnecianbtnCompletedMaintenance_Click_1(object sender, EventArgs e)
        {
            CompletedMaintenance completedMaintenanceForm = new CompletedMaintenance();
            completedMaintenanceForm.Show();
            this.Hide();
        }

        private void TechnecianbtnMaintenanceHistory_Click_1(object sender, EventArgs e)
        {
            MaintenanceHistory maintenanceHistoryForm = new MaintenanceHistory();
            maintenanceHistoryForm.Show();
            this.Hide();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Hide();
        }
    }
}