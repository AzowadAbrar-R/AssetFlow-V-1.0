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
using System.Data.Sql;

namespace p
{
    public partial class OngoingMaintenance : Form
    {
        string conStr = "Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;";

        int selectedTicketId = 0;

        public OngoingMaintenance()
        {
            InitializeComponent();

            this.Load += OngoingMaintenance_Load;
            this.TechniciandgvOngoingTickets.CellClick += TechniciandgvOngoingTickets_CellClick;
            this.TechnicianbtnSaveProgress.Click += TechnicianbtnSaveProgress_Click;
            this.TechnicianbtnRecordRepairedHandover.Click += TechnicianbtnRecordRepairedHandover_Click;
            this.TechnicianbtnMarkUnrepairable.Click += TechnicianbtnMarkUnrepairable_Click;
        }

        private void OngoingMaintenance_Load(object sender, EventArgs e)
        {
            TechniciancmbTestingResult.SelectedIndex = 0;
            LoadOngoingTickets();
        }

        private void LoadOngoingTickets()
        {
            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT TicketID, AssetCode, EquipmentName, Priority, StartedAt, TicketStatus, ProblemDescription FROM vw_MaintenanceTickets WHERE AssignedTechnicianID=@techId AND TicketStatus='In Progress' ORDER BY StartedAt DESC", con);
            cmd.Parameters.AddWithValue("@techId", Login.LoggedInUserID);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            con.Close();

            TechniciandgvOngoingTickets.DataSource = dt;
        }

        private void ClearFields()
        {
            selectedTicketId = 0;
            TechnicianlblSelectedTicketInfo.Text = "Active Ticket: -  |  Asset ID: -  |  Equipment: -";
            technicianlblDetailProblem.Text = "Reported Problem: Select an ongoing ticket from the list above.";
            TechniciantxtDiagnosis.Clear();
            TechniciantxtRepairDetails.Clear();
            TechniciantxtPartsReplaced.Clear();
            TechniciandtpWorkDate.Value = DateTime.Today;
            TechniciancmbTestingResult.SelectedIndex = 0;
            TechniciantxtTestingNotes.Clear();
        }

        private void TechniciandgvOngoingTickets_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = TechniciandgvOngoingTickets.Rows[e.RowIndex];

                selectedTicketId = Convert.ToInt32(row.Cells["TicketID"].Value);

                TechnicianlblSelectedTicketInfo.Text = "Active Ticket: " + row.Cells["TicketID"].Value.ToString()
                    + "  |  Asset ID: " + row.Cells["AssetCode"].Value.ToString()
                    + "  |  Equipment: " + row.Cells["EquipmentName"].Value.ToString();

                technicianlblDetailProblem.Text = "Reported Problem: " + row.Cells["ProblemDescription"].Value.ToString();

                LoadSavedRecord(selectedTicketId);
            }
        }

        private void LoadSavedRecord(int ticketId)
        {
            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT Diagnosis, RepairDetails, PartsReplaced, WorkDate, TestingResult, TestingNotes FROM MaintenanceRecords WHERE TicketID=@tid", con);
            cmd.Parameters.AddWithValue("@tid", ticketId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            con.Close();

            if (dt.Rows.Count > 0)
            {
                TechniciantxtDiagnosis.Text = dt.Rows[0]["Diagnosis"].ToString();
                TechniciantxtRepairDetails.Text = dt.Rows[0]["RepairDetails"].ToString();
                TechniciantxtPartsReplaced.Text = dt.Rows[0]["PartsReplaced"].ToString();
                TechniciandtpWorkDate.Value = Convert.ToDateTime(dt.Rows[0]["WorkDate"]);
                TechniciancmbTestingResult.Text = dt.Rows[0]["TestingResult"].ToString();
                TechniciantxtTestingNotes.Text = dt.Rows[0]["TestingNotes"].ToString();
            }
            else
            {
                TechniciantxtDiagnosis.Clear();
                TechniciantxtRepairDetails.Clear();
                TechniciantxtPartsReplaced.Clear();
                TechniciandtpWorkDate.Value = DateTime.Today;
                TechniciancmbTestingResult.SelectedIndex = 0;
                TechniciantxtTestingNotes.Clear();
            }
        }

        private void TechnicianbtnSaveProgress_Click(object sender, EventArgs e)
        {
            if (selectedTicketId == 0)
            {
                MessageBox.Show("Please select an ongoing ticket first.");
                return;
            }

            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM MaintenanceRecords WHERE TicketID=@tid", con);
            checkCmd.Parameters.AddWithValue("@tid", selectedTicketId);
            int count = Convert.ToInt32(checkCmd.ExecuteScalar());

            if (count == 0)
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO MaintenanceRecords (TicketID, TechnicianID, Diagnosis, RepairDetails, PartsReplaced, TestingResult, TestingNotes, WorkDate, HandoverStatus, UpdatedAt) VALUES (@tid, @techId, @diag, @repair, @parts, @result, @notes, @wdate, 'Pending', SYSDATETIME())", con);
                cmd.Parameters.AddWithValue("@tid", selectedTicketId);
                cmd.Parameters.AddWithValue("@techId", Login.LoggedInUserID);
                cmd.Parameters.AddWithValue("@diag", TechniciantxtDiagnosis.Text);
                cmd.Parameters.AddWithValue("@repair", TechniciantxtRepairDetails.Text);
                cmd.Parameters.AddWithValue("@parts", TechniciantxtPartsReplaced.Text);
                cmd.Parameters.AddWithValue("@result", TechniciancmbTestingResult.Text);
                cmd.Parameters.AddWithValue("@notes", TechniciantxtTestingNotes.Text);
                cmd.Parameters.AddWithValue("@wdate", TechniciandtpWorkDate.Value.Date);
                cmd.ExecuteNonQuery();
            }
            else
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE MaintenanceRecords SET Diagnosis=@diag, RepairDetails=@repair, PartsReplaced=@parts, TestingResult=@result, TestingNotes=@notes, WorkDate=@wdate, UpdatedAt=SYSDATETIME() WHERE TicketID=@tid", con);
                cmd.Parameters.AddWithValue("@tid", selectedTicketId);
                cmd.Parameters.AddWithValue("@diag", TechniciantxtDiagnosis.Text);
                cmd.Parameters.AddWithValue("@repair", TechniciantxtRepairDetails.Text);
                cmd.Parameters.AddWithValue("@parts", TechniciantxtPartsReplaced.Text);
                cmd.Parameters.AddWithValue("@result", TechniciancmbTestingResult.Text);
                cmd.Parameters.AddWithValue("@notes", TechniciantxtTestingNotes.Text);
                cmd.Parameters.AddWithValue("@wdate", TechniciandtpWorkDate.Value.Date);
                cmd.ExecuteNonQuery();
            }

            con.Close();

            MessageBox.Show("Maintenance progress saved.");
        }

        private void TechnicianbtnRecordRepairedHandover_Click(object sender, EventArgs e)
        {
            if (selectedTicketId == 0)
            {
                MessageBox.Show("Please select an ongoing ticket first.");
                return;
            }

            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM MaintenanceRecords WHERE TicketID=@tid", con);
            checkCmd.Parameters.AddWithValue("@tid", selectedTicketId);
            int count = Convert.ToInt32(checkCmd.ExecuteScalar());

            if (count == 0)
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO MaintenanceRecords (TicketID, TechnicianID, Diagnosis, RepairDetails, PartsReplaced, TestingResult, TestingNotes, WorkDate, HandoverStatus, HandoverDate, UpdatedAt) VALUES (@tid, @techId, @diag, @repair, @parts, 'Repaired', @notes, @wdate, 'Handed Over', SYSDATETIME(), SYSDATETIME())", con);
                cmd.Parameters.AddWithValue("@tid", selectedTicketId);
                cmd.Parameters.AddWithValue("@techId", Login.LoggedInUserID);
                cmd.Parameters.AddWithValue("@diag", TechniciantxtDiagnosis.Text);
                cmd.Parameters.AddWithValue("@repair", TechniciantxtRepairDetails.Text);
                cmd.Parameters.AddWithValue("@parts", TechniciantxtPartsReplaced.Text);
                cmd.Parameters.AddWithValue("@notes", TechniciantxtTestingNotes.Text);
                cmd.Parameters.AddWithValue("@wdate", TechniciandtpWorkDate.Value.Date);
                cmd.ExecuteNonQuery();
            }
            else
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE MaintenanceRecords SET Diagnosis=@diag, RepairDetails=@repair, PartsReplaced=@parts, TestingResult='Repaired', TestingNotes=@notes, WorkDate=@wdate, HandoverStatus='Handed Over', HandoverDate=SYSDATETIME(), UpdatedAt=SYSDATETIME() WHERE TicketID=@tid", con);
                cmd.Parameters.AddWithValue("@tid", selectedTicketId);
                cmd.Parameters.AddWithValue("@diag", TechniciantxtDiagnosis.Text);
                cmd.Parameters.AddWithValue("@repair", TechniciantxtRepairDetails.Text);
                cmd.Parameters.AddWithValue("@parts", TechniciantxtPartsReplaced.Text);
                cmd.Parameters.AddWithValue("@notes", TechniciantxtTestingNotes.Text);
                cmd.Parameters.AddWithValue("@wdate", TechniciandtpWorkDate.Value.Date);
                cmd.ExecuteNonQuery();
            }

            SqlCommand cmdTicket = new SqlCommand("UPDATE MaintenanceTickets SET TicketStatus='Completed', CompletedAt=SYSDATETIME() WHERE TicketID=@tid", con);
            cmdTicket.Parameters.AddWithValue("@tid", selectedTicketId);
            cmdTicket.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Equipment marked as Repaired and Handed Over!");
            ClearFields();
            LoadOngoingTickets();
        }

        private void TechnicianbtnMarkUnrepairable_Click(object sender, EventArgs e)
        {
            if (selectedTicketId == 0)
            {
                MessageBox.Show("Please select an ongoing ticket first.");
                return;
            }

            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM MaintenanceRecords WHERE TicketID=@tid", con);
            checkCmd.Parameters.AddWithValue("@tid", selectedTicketId);
            int count = Convert.ToInt32(checkCmd.ExecuteScalar());

            if (count == 0)
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO MaintenanceRecords (TicketID, TechnicianID, Diagnosis, RepairDetails, PartsReplaced, TestingResult, TestingNotes, WorkDate, HandoverStatus, HandoverDate, UpdatedAt) VALUES (@tid, @techId, @diag, @repair, @parts, 'Unrepairable', @notes, @wdate, 'Handed Over', SYSDATETIME(), SYSDATETIME())", con);
                cmd.Parameters.AddWithValue("@tid", selectedTicketId);
                cmd.Parameters.AddWithValue("@techId", Login.LoggedInUserID);
                cmd.Parameters.AddWithValue("@diag", TechniciantxtDiagnosis.Text);
                cmd.Parameters.AddWithValue("@repair", TechniciantxtRepairDetails.Text);
                cmd.Parameters.AddWithValue("@parts", TechniciantxtPartsReplaced.Text);
                cmd.Parameters.AddWithValue("@notes", TechniciantxtTestingNotes.Text);
                cmd.Parameters.AddWithValue("@wdate", TechniciandtpWorkDate.Value.Date);
                cmd.ExecuteNonQuery();
            }
            else
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE MaintenanceRecords SET Diagnosis=@diag, RepairDetails=@repair, PartsReplaced=@parts, TestingResult='Unrepairable', TestingNotes=@notes, WorkDate=@wdate, HandoverStatus='Handed Over', HandoverDate=SYSDATETIME(), UpdatedAt=SYSDATETIME() WHERE TicketID=@tid", con);
                cmd.Parameters.AddWithValue("@tid", selectedTicketId);
                cmd.Parameters.AddWithValue("@diag", TechniciantxtDiagnosis.Text);
                cmd.Parameters.AddWithValue("@repair", TechniciantxtRepairDetails.Text);
                cmd.Parameters.AddWithValue("@parts", TechniciantxtPartsReplaced.Text);
                cmd.Parameters.AddWithValue("@notes", TechniciantxtTestingNotes.Text);
                cmd.Parameters.AddWithValue("@wdate", TechniciandtpWorkDate.Value.Date);
                cmd.ExecuteNonQuery();
            }

            SqlCommand cmdTicket = new SqlCommand("UPDATE MaintenanceTickets SET TicketStatus='Completed', CompletedAt=SYSDATETIME() WHERE TicketID=@tid", con);
            cmdTicket.Parameters.AddWithValue("@tid", selectedTicketId);
            cmdTicket.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Equipment marked as Unrepairable and Handed Over!");
            ClearFields();
            LoadOngoingTickets();
        }

        private void TechnicianbtnBack_Click(object sender, EventArgs e)
        {
            TechnicianDashboard technicianDashboardForm = new TechnicianDashboard();
            technicianDashboardForm.Show();
            this.Hide();
        }
    }
}