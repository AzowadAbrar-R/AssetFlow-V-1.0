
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
    public partial class Login : Form


    {
        public static int LoggedInUserID;
        public static string LoggedInFullName;
        public static int LoggedInRoleID;
        public Login()
        {
            InitializeComponent();
        }

        private void LoginglinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Signup single = new Signup();
            single.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (logintextBox1.Text == "" || loginPasswordtextBox2.Text == "")
            {
                MessageBox.Show("Please enter User ID and Password.");
                return;
            }

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;");

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Users WHERE UserID=@id AND Password=@password AND IsActive=1", con);

            cmd.Parameters.AddWithValue("@id", logintextBox1.Text);
            cmd.Parameters.AddWithValue("@password", loginPasswordtextBox2.Text);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            con.Close();

            if (dt.Rows.Count > 0)
            {
                LoggedInUserID = Convert.ToInt32(dt.Rows[0]["UserID"]);
                LoggedInFullName = dt.Rows[0]["FullName"].ToString();
                LoggedInRoleID = Convert.ToInt32(dt.Rows[0]["RoleID"]);

                int roleID = Convert.ToInt32(dt.Rows[0]["RoleID"]);

                if (roleID == 1)
                {
                    AdminDashboard single = new AdminDashboard();
                    single.Show();
                    this.Hide();
                }
                else if (roleID == 2)
                {
                    EquipmentOfficerDashboard single = new EquipmentOfficerDashboard();
                    single.Show();
                    this.Hide();
                }
                else if (roleID == 3)
                {
                    BorrowerDashboard single = new BorrowerDashboard();
                    single.Show();
                    this.Hide();
                }
                else if (roleID == 4)
                {
                    TechnicianDashboard single = new TechnicianDashboard();
                    single.Show();
                    this.Hide();
                }
            }
            else
            {
                MessageBox.Show("Invalid User ID or Password.");
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
