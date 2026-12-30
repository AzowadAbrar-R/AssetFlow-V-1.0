using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace p
{
    public partial class AssignedTickets : Form
    {
        string conStr = "Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;";

        int selectedTicketId = 0;
        int selectedAssetId = 0;
        string selectedStatus = "";

        public AssignedTickets()
        {
            InitializeComponent();

            this.Load += AssignedTickets_Load;
            this.TechniciancmbStatusFilter.SelectedIndexChanged += TechniciancmbStatusFilter_SelectedIndexChanged;
            this.TechniciantxtSearchTicket.TextChanged += TechniciantxtSearchTicket_TextChanged;
            this.TechnicianbtnResetFilter.Click += TechnicianbtnResetFilter_Click;
            this.TechniciandgvAssignedTickets.CellClick += TechniciandgvAssignedTickets_CellClick;
            this.technicianbtnbtnStartMaintenance.Click += technicianbtnbtnStartMaintenance_Click;
        }

        private void AssignedTickets_Load(object sender, EventArgs e)
        {
            TechniciancmbStatusFilter.SelectedIndex = 0;
            LoadTickets();
        }

        private void LoadTickets()
        {
            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            string status = TechniciancmbStatusFilter.Text;
            string search = TechniciantxtSearchTicket.Text.Trim();

            SqlCommand cmd;

            if (status == "All" && search == "")
            {
                cmd = new SqlCommand(
                    "SELECT TicketID, AssetID, AssetCode, EquipmentName, Priority, TicketStatus, AssignedAt, ProblemDescription FROM vw_MaintenanceTickets WHERE AssignedTechnicianID=@techId AND TicketStatus IN ('Pending', 'Assigned', 'In Progress') ORDER BY CreatedAt DESC", con);
                cmd.Parameters.AddWithValue("@techId", Login.LoggedInUserID);
            }
            else if (status != "All" && search == "")
            {
                cmd = new SqlCommand(
                    "SELECT TicketID, AssetID, AssetCode, EquipmentName, Priority, TicketStatus, AssignedAt, ProblemDescription FROM vw_MaintenanceTickets WHERE AssignedTechnicianID=@techId AND TicketStatus=@status ORDER BY CreatedAt DESC", con);
                cmd.Parameters.AddWithValue("@techId", Login.LoggedInUserID);
                cmd.Parameters.AddWithValue("@status", status);
            }
            else if (status == "All" && search != "")
            {
                cmd = new SqlCommand(
                    "SELECT TicketID, AssetID, AssetCode, EquipmentName, Priority, TicketStatus, AssignedAt, ProblemDescription FROM vw_MaintenanceTickets WHERE AssignedTechnicianID=@techId AND TicketStatus IN ('Pending', 'Assigned', 'In Progress') AND (CAST(TicketID AS NVARCHAR) LIKE @search OR AssetCode LIKE @search OR EquipmentName LIKE @search) ORDER BY CreatedAt DESC", con);
                cmd.Parameters.AddWithValue("@techId", Login.LoggedInUserID);
                cmd.Parameters.AddWithValue("@search", "%" + search + "%");
            }
            else
            {
                cmd = new SqlCommand(
                    "SELECT TicketID, AssetID, AssetCode, EquipmentName, Priority, TicketStatus, AssignedAt, ProblemDescription FROM vw_MaintenanceTickets WHERE AssignedTechnicianID=@techId AND TicketStatus=@status AND (CAST(TicketID AS NVARCHAR) LIKE @search OR AssetCode LIKE @search OR EquipmentName LIKE @search) ORDER BY CreatedAt DESC", con);
                cmd.Parameters.AddWithValue("@techId", Login.LoggedInUserID);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@search", "%" + search + "%");
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            con.Close();

            TechniciandgvAssignedTickets.DataSource = dt;
        }

        private void ClearDetails()
        {
            selectedTicketId = 0;
            selectedAssetId = 0;
            selectedStatus = "";

            TechnicianlblDetailTicketId.Text = "Ticket ID: -";
            technicianlblDetailAssetId.Text = "Asset ID: -";
            technicianlblDetailEquipmentName.Text = "Equipment: -";
            technicianlblDetailAssignedDate.Text = "Assigned Date: -";
            technicianlblDetailStatus.Text = "Current Status: -";
            technicianlblDetailProblem.Text = "Reported Problem: Select a ticket from the list above.";
        }

        private void TechniciancmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTickets();
        }

        private void TechniciantxtSearchTicket_TextChanged(object sender, EventArgs e)
        {
            LoadTickets();
        }

        private void TechnicianbtnResetFilter_Click(object sender, EventArgs e)
        {
            TechniciancmbStatusFilter.SelectedIndex = 0;
            TechniciantxtSearchTicket.Clear();
            ClearDetails();
            LoadTickets();
        }

        private void TechniciandgvAssignedTickets_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = TechniciandgvAssignedTickets.Rows[e.RowIndex];

                selectedTicketId = Convert.ToInt32(row.Cells["TicketID"].Value);
                selectedAssetId = Convert.ToInt32(row.Cells["AssetID"].Value);
                selectedStatus = row.Cells["TicketStatus"].Value.ToString();

                TechnicianlblDetailTicketId.Text = "Ticket ID: " + row.Cells["TicketID"].Value.ToString();
                technicianlblDetailAssetId.Text = "Asset ID: " + row.Cells["AssetCode"].Value.ToString();
                technicianlblDetailEquipmentName.Text = "Equipment: " + row.Cells["EquipmentName"].Value.ToString();
                technicianlblDetailAssignedDate.Text = "Assigned Date: " + row.Cells["AssignedAt"].Value.ToString();
                technicianlblDetailStatus.Text = "Current Status: " + selectedStatus;
                technicianlblDetailProblem.Text = "Reported Problem: " + row.Cells["ProblemDescription"].Value.ToString();
            }
        }

        private void technicianbtnbtnStartMaintenance_Click(object sender, EventArgs e)
        {
            if (selectedTicketId == 0)
            {
                MessageBox.Show("Please select a ticket first.");
                return;
            }

            if (selectedStatus == "In Progress")
            {
                MessageBox.Show("This ticket is already In Progress.");
                return;
            }

            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand cmd1 = new SqlCommand("UPDATE MaintenanceTickets SET TicketStatus='In Progress', StartedAt=SYSDATETIME(), AssignedAt=ISNULL(AssignedAt, SYSDATETIME()) WHERE TicketID=@tid", con);
            cmd1.Parameters.AddWithValue("@tid", selectedTicketId);
            cmd1.ExecuteNonQuery();

            SqlCommand cmd2 = new SqlCommand("UPDATE Assets SET AssetStatus='Under Maintenance' WHERE AssetID=@aid", con);
            cmd2.Parameters.AddWithValue("@aid", selectedAssetId);
            cmd2.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Maintenance started! Ticket is now In Progress.");
            ClearDetails();
            LoadTickets();
        }

        private void TechnicianbtnBack_Click(object sender, EventArgs e)
        {
            TechnicianDashboard technicianDashboardForm = new TechnicianDashboard();
            technicianDashboardForm.Show();
            this.Hide();
        }
    }
}