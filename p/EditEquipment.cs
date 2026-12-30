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
    public partial class EditEquipment : Form
    {
        public EditEquipment()
        {
            InitializeComponent();
        }

        private void lblEditEquipmentHeaderTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ManageEquipment manageEquipmentForm = new ManageEquipment();
            manageEquipmentForm.Show();
            this.Hide();
        }
    }
}
