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
    public partial class CompletedMaintenance : Form
    {
        string conStr = "Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;";

        DataGridViewRow selectedRow = null;

        public CompletedMaintenance()
        {
            InitializeComponent();

            this.Load += CompletedMaintenance_Load;
            this.TechniciantxtSearchCompleted.TextChanged += TechniciantxtSearchCompleted_TextChanged;
            this.TechniciancmbPeriodFilter.SelectedIndexChanged += TechniciancmbPeriodFilter_SelectedIndexChanged;
            this.TechnicianbtnResetFilter.Click += TechnicianbtnResetFilter_Click;
            this.TechniciandgvCompletedMaintenance.CellClick += TechniciandgvCompletedMaintenance_CellClick;
            this.TechnicianbtnViewFullDetails.Click += TechnicianbtnViewFullDetails_Click;
        }

        private void CompletedMaintenance_Load(object sender, EventArgs e)
        {
            TechniciancmbPeriodFilter.SelectedIndex = 0;
            LoadSummaryCards();
            LoadCompletedTickets();
        }

        private void LoadSummaryCards()
        {
            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand cmdTotal = new SqlCommand(
                "SELECT COUNT(*) FROM vw_MaintenanceHistory WHERE TechnicianID=@techId AND TicketStatus='Completed'", con);
            cmdTotal.Parameters.AddWithValue("@techId", Login.LoggedInUserID);
            TechnicianlblTotalCompletedCount.Text = cmdTotal.ExecuteScalar().ToString();

            SqlCommand cmdMonth = new SqlCommand(
                "SELECT COUNT(*) FROM vw_MaintenanceHistory WHERE TechnicianID=@techId AND TicketStatus='Completed' AND MONTH(CompletedAt)=MONTH(GETDATE()) AND YEAR(CompletedAt)=YEAR(GETDATE())", con);
            cmdMonth.Parameters.AddWithValue("@techId", Login.LoggedInUserID);
            TechnicianlblMonthlyCompletedCount.Text = cmdMonth.ExecuteScalar().ToString();

            SqlCommand cmdToday = new SqlCommand(
                "SELECT COUNT(*) FROM vw_MaintenanceHistory WHERE TechnicianID=@techId AND TicketStatus='Completed' AND CAST(CompletedAt AS DATE)=CAST(GETDATE() AS DATE)", con);
            cmdToday.Parameters.AddWithValue("@techId", Login.LoggedInUserID);
            TechnicianlblTodayCompletedCount.Text = cmdToday.ExecuteScalar().ToString();

            con.Close();
        }

        private void LoadCompletedTickets()
        {
            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            string period = TechniciancmbPeriodFilter.Text;
            string search = "%" + TechniciantxtSearchCompleted.Text.Trim() + "%";

            SqlCommand cmd;

            if (period == "Today")
            {
                cmd = new SqlCommand(
                    "SELECT TicketID, AssetCode, EquipmentName, TestingResult, HandoverStatus, CompletedAt, TicketStatus, ProblemDescription, Diagnosis, RepairDetails, PartsReplaced, TestingNotes FROM vw_MaintenanceHistory WHERE TechnicianID=@techId AND TicketStatus='Completed' AND CAST(CompletedAt AS DATE)=CAST(GETDATE() AS DATE) AND (CAST(TicketID AS NVARCHAR) LIKE @search OR AssetCode LIKE @search OR EquipmentName LIKE @search) ORDER BY CompletedAt DESC", con);
            }
            else if (period == "This Week")
            {
                cmd = new SqlCommand(
                    "SELECT TicketID, AssetCode, EquipmentName, TestingResult, HandoverStatus, CompletedAt, TicketStatus, ProblemDescription, Diagnosis, RepairDetails, PartsReplaced, TestingNotes FROM vw_MaintenanceHistory WHERE TechnicianID=@techId AND TicketStatus='Completed' AND CompletedAt >= DATEADD(DAY, -7, GETDATE()) AND (CAST(TicketID AS NVARCHAR) LIKE @search OR AssetCode LIKE @search OR EquipmentName LIKE @search) ORDER BY CompletedAt DESC", con);
            }
            else if (period == "This Month")
            {
                cmd = new SqlCommand(
                    "SELECT TicketID, AssetCode, EquipmentName, TestingResult, HandoverStatus, CompletedAt, TicketStatus, ProblemDescription, Diagnosis, RepairDetails, PartsReplaced, TestingNotes FROM vw_MaintenanceHistory WHERE TechnicianID=@techId AND TicketStatus='Completed' AND MONTH(CompletedAt)=MONTH(GETDATE()) AND YEAR(CompletedAt)=YEAR(GETDATE()) AND (CAST(TicketID AS NVARCHAR) LIKE @search OR AssetCode LIKE @search OR EquipmentName LIKE @search) ORDER BY CompletedAt DESC", con);
            }
            else if (period == "This Year")
            {
                cmd = new SqlCommand(
                    "SELECT TicketID, AssetCode, EquipmentName, TestingResult, HandoverStatus, CompletedAt, TicketStatus, ProblemDescription, Diagnosis, RepairDetails, PartsReplaced, TestingNotes FROM vw_MaintenanceHistory WHERE TechnicianID=@techId AND TicketStatus='Completed' AND YEAR(CompletedAt)=YEAR(GETDATE()) AND (CAST(TicketID AS NVARCHAR) LIKE @search OR AssetCode LIKE @search OR EquipmentName LIKE @search) ORDER BY CompletedAt DESC", con);
            }
            else
            {
                cmd = new SqlCommand(
                    "SELECT TicketID, AssetCode, EquipmentName, TestingResult, HandoverStatus, CompletedAt, TicketStatus, ProblemDescription, Diagnosis, RepairDetails, PartsReplaced, TestingNotes FROM vw_MaintenanceHistory WHERE TechnicianID=@techId AND TicketStatus='Completed' AND (CAST(TicketID AS NVARCHAR) LIKE @search OR AssetCode LIKE @search OR EquipmentName LIKE @search) ORDER BY CompletedAt DESC", con);
            }

            cmd.Parameters.AddWithValue("@techId", Login.LoggedInUserID);
            cmd.Parameters.AddWithValue("@search", search);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            con.Close();

            TechniciandgvCompletedMaintenance.DataSource = dt;
        }

        private void ClearDetails()
        {
            selectedRow = null;
            TechnicianlblDetailTicketId.Text = "Ticket ID: -";
            TechnicianlblDetailAssetId.Text = "Asset ID: -";
            TechnicianlblDetailEquipmentName.Text = "Equipment: -";
            TechnicianlblDetailCompletedDate.Text = "Completed Date: -";
            TechnicianlblDetailStatus.Text = "Status: -";
            TechnicianlblDetailCondition.Text = "Condition: -";
            TechnicianlblRepairNotes.Text = "Repair Notes: Select a completed ticket from the list above.";
        }

        private void TechniciantxtSearchCompleted_TextChanged(object sender, EventArgs e)
        {
            LoadCompletedTickets();
        }

        private void TechniciancmbPeriodFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCompletedTickets();
        }

        private void TechnicianbtnResetFilter_Click(object sender, EventArgs e)
        {
            TechniciantxtSearchCompleted.Clear();
            TechniciancmbPeriodFilter.SelectedIndex = 0;
            ClearDetails();
            LoadCompletedTickets();
        }

        private void TechniciandgvCompletedMaintenance_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedRow = TechniciandgvCompletedMaintenance.Rows[e.RowIndex];

                TechnicianlblDetailTicketId.Text = "Ticket ID: " + selectedRow.Cells["TicketID"].Value.ToString();
                TechnicianlblDetailAssetId.Text = "Asset ID: " + selectedRow.Cells["AssetCode"].Value.ToString();
                TechnicianlblDetailEquipmentName.Text = "Equipment: " + selectedRow.Cells["EquipmentName"].Value.ToString();
                TechnicianlblDetailCompletedDate.Text = "Completed Date: " + selectedRow.Cells["CompletedAt"].Value.ToString();
                TechnicianlblDetailStatus.Text = "Status: " + selectedRow.Cells["TicketStatus"].Value.ToString() + " (" + selectedRow.Cells["HandoverStatus"].Value.ToString() + ")";
                TechnicianlblDetailCondition.Text = "Condition: " + selectedRow.Cells["TestingResult"].Value.ToString();
                TechnicianlblRepairNotes.Text = "Repair Notes: " + selectedRow.Cells["RepairDetails"].Value.ToString();
            }
        }

        private void TechnicianbtnViewFullDetails_Click(object sender, EventArgs e)
        {
            if (selectedRow == null)
            {
                MessageBox.Show("Please select a completed ticket first.");
                return;
            }

            string details =
                "Ticket ID: " + selectedRow.Cells["TicketID"].Value.ToString() + "\n" +
                "Asset Code: " + selectedRow.Cells["AssetCode"].Value.ToString() + "\n" +
                "Equipment: " + selectedRow.Cells["EquipmentName"].Value.ToString() + "\n" +
                "Problem: " + selectedRow.Cells["ProblemDescription"].Value.ToString() + "\n" +
                "Diagnosis: " + selectedRow.Cells["Diagnosis"].Value.ToString() + "\n" +
                "Repair Details: " + selectedRow.Cells["RepairDetails"].Value.ToString() + "\n" +
                "Parts Replaced: " + selectedRow.Cells["PartsReplaced"].Value.ToString() + "\n" +
                "Testing Result: " + selectedRow.Cells["TestingResult"].Value.ToString() + "\n" +
                "Testing Notes: " + selectedRow.Cells["TestingNotes"].Value.ToString() + "\n" +
                "Handover Status: " + selectedRow.Cells["HandoverStatus"].Value.ToString() + "\n" +
                "Completed Date: " + selectedRow.Cells["CompletedAt"].Value.ToString();

            MessageBox.Show(details, "Full Maintenance Details");
        }

        private void TechnicianbtnBack_Click(object sender, EventArgs e)
        {
            TechnicianDashboard technicianDashboardForm = new TechnicianDashboard();
            technicianDashboardForm.Show();
            this.Hide();
        }
    }
}