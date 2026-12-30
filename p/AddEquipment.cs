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
    public partial class AddEquipment : Form
    {
        public AddEquipment()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ManageEquipment manageEquipmentForm = new ManageEquipment();
            manageEquipmentForm.Show();
            this.Hide();
        }

        private void AddEquipment_Load(object sender, EventArgs e)
        {

        }
    }
}
