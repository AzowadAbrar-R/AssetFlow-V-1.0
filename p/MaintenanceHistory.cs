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
    public partial class MaintenanceHistory : Form
    {
        string conStr = "Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;";

        public MaintenanceHistory()
        {
            InitializeComponent();

            this.Load += MaintenanceHistory_Load;
            this.TechniciancmbHistoryResultFilter.SelectedIndexChanged += TechniciancmbHistoryResultFilter_SelectedIndexChanged;
            this.TechniciantxtSearchHistory.TextChanged += TechniciantxtSearchHistory_TextChanged;
            this.TechnicianbtnResetHistory.Click += TechnicianbtnResetHistory_Click;
            this.TechniciandgvMaintenanceHistory.CellClick += TechniciandgvMaintenanceHistory_CellClick;
        }

        private void MaintenanceHistory_Load(object sender, EventArgs e)
        {
            TechniciancmbHistoryResultFilter.SelectedIndex = 0;
            LoadHistory();
        }

        private void LoadHistory()
        {
            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            string result = TechniciancmbHistoryResultFilter.Text;
            string search = TechniciantxtSearchHistory.Text.Trim();

            SqlCommand cmd;

            if (result == "All" && search == "")
            {
                cmd = new SqlCommand(
                    "SELECT TicketID, AssetCode, EquipmentName, TestingResult, HandoverStatus, CompletedAt, PartsReplaced, ProblemDescription, RepairDetails FROM vw_MaintenanceHistory WHERE TechnicianID=@techId ORDER BY UpdatedAt DESC", con);
                cmd.Parameters.AddWithValue("@techId", Login.LoggedInUserID);
            }
            else if (result != "All" && search == "")
            {
                cmd = new SqlCommand(
                    "SELECT TicketID, AssetCode, EquipmentName, TestingResult, HandoverStatus, CompletedAt, PartsReplaced, ProblemDescription, RepairDetails FROM vw_MaintenanceHistory WHERE TechnicianID=@techId AND TestingResult=@result ORDER BY UpdatedAt DESC", con);
                cmd.Parameters.AddWithValue("@techId", Login.LoggedInUserID);
                cmd.Parameters.AddWithValue("@result", result);
            }
            else if (result == "All" && search != "")
            {
                cmd = new SqlCommand(
                    "SELECT TicketID, AssetCode, EquipmentName, TestingResult, HandoverStatus, CompletedAt, PartsReplaced, ProblemDescription, RepairDetails FROM vw_MaintenanceHistory WHERE TechnicianID=@techId AND (CAST(TicketID AS NVARCHAR) LIKE @search OR AssetCode LIKE @search OR EquipmentName LIKE @search) ORDER BY UpdatedAt DESC", con);
                cmd.Parameters.AddWithValue("@techId", Login.LoggedInUserID);
                cmd.Parameters.AddWithValue("@search", "%" + search + "%");
            }
            else
            {
                cmd = new SqlCommand(
                    "SELECT TicketID, AssetCode, EquipmentName, TestingResult, HandoverStatus, CompletedAt, PartsReplaced, ProblemDescription, RepairDetails FROM vw_MaintenanceHistory WHERE TechnicianID=@techId AND TestingResult=@result AND (CAST(TicketID AS NVARCHAR) LIKE @search OR AssetCode LIKE @search OR EquipmentName LIKE @search) ORDER BY UpdatedAt DESC", con);
                cmd.Parameters.AddWithValue("@techId", Login.LoggedInUserID);
                cmd.Parameters.AddWithValue("@result", result);
                cmd.Parameters.AddWithValue("@search", "%" + search + "%");
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            con.Close();

            TechniciandgvMaintenanceHistory.DataSource = dt;
        }

        private void ClearDetails()
        {
            TechnicianlblHistTicketId.Text = "Ticket ID: -";
            TechnicianlblHistAssetId.Text = "Asset ID: -";
            TechnicianlblHistEquipment.Text = "Equipment: -";
            TechnicianlblHistCompletionDate.Text = "Completion Date: -";
            TechnicianlblHistTestingResult.Text = "Testing Result: -";
            TechnicianlblHistPartsReplaced.Text = "Parts Replaced: -";
            TechnicianlblHistProblemDesc.Text = "Problem Description: Select a maintenance record from the table above.";
            TechnicianlblHistRepairDetails.Text = "Repair Details: -";
        }

        private void TechniciancmbHistoryResultFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadHistory();
        }

        private void TechniciantxtSearchHistory_TextChanged(object sender, EventArgs e)
        {
            LoadHistory();
        }

        private void TechnicianbtnResetHistory_Click(object sender, EventArgs e)
        {
            TechniciancmbHistoryResultFilter.SelectedIndex = 0;
            TechniciantxtSearchHistory.Clear();
            ClearDetails();
            LoadHistory();
        }

        private void TechniciandgvMaintenanceHistory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = TechniciandgvMaintenanceHistory.Rows[e.RowIndex];

                TechnicianlblHistTicketId.Text = "Ticket ID: " + row.Cells["TicketID"].Value.ToString();
                TechnicianlblHistAssetId.Text = "Asset ID: " + row.Cells["AssetCode"].Value.ToString();
                TechnicianlblHistEquipment.Text = "Equipment: " + row.Cells["EquipmentName"].Value.ToString();
                TechnicianlblHistCompletionDate.Text = "Completion Date: " + row.Cells["CompletedAt"].Value.ToString();
                TechnicianlblHistTestingResult.Text = "Testing Result: " + row.Cells["TestingResult"].Value.ToString();
                TechnicianlblHistPartsReplaced.Text = "Parts Replaced: " + row.Cells["PartsReplaced"].Value.ToString();
                TechnicianlblHistProblemDesc.Text = "Problem Description: " + row.Cells["ProblemDescription"].Value.ToString();
                TechnicianlblHistRepairDetails.Text = "Repair Details: " + row.Cells["RepairDetails"].Value.ToString();
            }
        }

        private void TechnicianbtnBack_Click(object sender, EventArgs e)
        {
            TechnicianDashboard technicianDashboardForm = new TechnicianDashboard();
            technicianDashboardForm.Show();
            this.Hide();
        }
    }
}