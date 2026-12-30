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
    public partial class SubmitEquipmentDemand : Form
    {
        public SubmitEquipmentDemand()
        {
            InitializeComponent();
        }

        private void SubmitEquipmentDemand_Load(object sender, EventArgs e)
        {
            
        
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            BorrowerEquipmentDemands borrowerEquipmentDemandsForm = new BorrowerEquipmentDemands();
            borrowerEquipmentDemandsForm.Show();
            this.Hide();
        }

        private void btnSubmitDemand_Click(object sender, EventArgs e)
        {
            
        }
    }
}
