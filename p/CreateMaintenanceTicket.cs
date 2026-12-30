using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace p
{
    public partial class CreateMaintenanceTicket : Form
    {
        public CreateMaintenanceTicket()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            OfficerMaintenance officerMaintenanceForm = new OfficerMaintenance();
            officerMaintenanceForm.Show();
            this.Hide();
        }
    }
}
