
namespace p
{
    partial class EquipmentOfficerEquipmentDemands
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();

            this.OfficerDemandsHeaderPanel = new System.Windows.Forms.Panel();
            this.lblOfficerDemandsTitle = new System.Windows.Forms.Label();
            this.OfficerDemandsContentPanel = new System.Windows.Forms.Panel();

            this.btnCreateProcurementDemand = new System.Windows.Forms.Button();
            this.btnNotifyBorrower = new System.Windows.Forms.Button();
            this.btnCheckAvailability = new System.Windows.Forms.Button();
            this.btnViewDemandDetails = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();

            this.officerDemandsDataGridView = new System.Windows.Forms.DataGridView();

            this.btnRefreshDemands = new System.Windows.Forms.Button();

            this.cmbDemandStatus = new System.Windows.Forms.ComboBox();
            this.cmbDemandType = new System.Windows.Forms.ComboBox();

            this.txtSearchDemand = new System.Windows.Forms.TextBox();

            this.lblDemandStatus = new System.Windows.Forms.Label();
            this.lblDemandType = new System.Windows.Forms.Label();
            this.lblSearchDemand = new System.Windows.Forms.Label();

            this.pnlProcurementDemands = new System.Windows.Forms.Panel();
            this.lblProcurementDemandsCount = new System.Windows.Forms.Label();
            this.lblProcurementDemands = new System.Windows.Forms.Label();
            this.pnlProcurementStrip = new System.Windows.Forms.Panel();

            this.pnlAvailabilityChecked = new System.Windows.Forms.Panel();
            this.lblAvailabilityCheckedCount = new System.Windows.Forms.Label();
            this.lblAvailabilityChecked = new System.Windows.Forms.Label();
            this.pnlAvailabilityStrip = new System.Windows.Forms.Panel();

            this.pnlPendingDemands = new System.Windows.Forms.Panel();
            this.lblPendingDemandsCount = new System.Windows.Forms.Label();
            this.lblPendingDemands = new System.Windows.Forms.Label();
            this.pnlPendingDemandsStrip = new System.Windows.Forms.Panel();

            this.pnlTotalDemands = new System.Windows.Forms.Panel();
            this.lblTotalDemandsCount = new System.Windows.Forms.Label();
            this.lblTotalDemands = new System.Windows.Forms.Label();
            this.pnlTotalDemandsStrip = new System.Windows.Forms.Panel();

            this.lblOfficerDemandsDescription = new System.Windows.Forms.Label();

            this.OfficerDemandsHeaderPanel.SuspendLayout();
            this.OfficerDemandsContentPanel.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.officerDemandsDataGridView)).BeginInit();

            this.pnlProcurementDemands.SuspendLayout();
            this.pnlAvailabilityChecked.SuspendLayout();
            this.pnlPendingDemands.SuspendLayout();
            this.pnlTotalDemands.SuspendLayout();

            this.SuspendLayout();

            //
            // OfficerDemandsHeaderPanel
            //

            this.OfficerDemandsHeaderPanel.BackColor =
                System.Drawing.Color.FromArgb(40, 52, 77);

            this.OfficerDemandsHeaderPanel.Controls.Add(
                this.lblOfficerDemandsTitle);

            this.OfficerDemandsHeaderPanel.Dock =
                System.Windows.Forms.DockStyle.Top;

            this.OfficerDemandsHeaderPanel.Location =
                new System.Drawing.Point(0, 0);

            this.OfficerDemandsHeaderPanel.Name =
                "OfficerDemandsHeaderPanel";

            this.OfficerDemandsHeaderPanel.Size =
                new System.Drawing.Size(986, 64);

            this.OfficerDemandsHeaderPanel.TabIndex = 0;

            //
            // lblOfficerDemandsTitle
            //

            this.lblOfficerDemandsTitle.AutoSize = true;

            this.lblOfficerDemandsTitle.BackColor =
                System.Drawing.Color.Transparent;

            this.lblOfficerDemandsTitle.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    17F,
                    System.Drawing.FontStyle.Bold,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.lblOfficerDemandsTitle.ForeColor =
                System.Drawing.Color.White;

            this.lblOfficerDemandsTitle.Location =
                new System.Drawing.Point(20, 14);

            this.lblOfficerDemandsTitle.Name =
                "lblOfficerDemandsTitle";

            this.lblOfficerDemandsTitle.Size =
                new System.Drawing.Size(237, 31);

            this.lblOfficerDemandsTitle.TabIndex = 0;

            this.lblOfficerDemandsTitle.Text =
                "Equipment Demands";

            //
            // OfficerDemandsContentPanel
            //

            this.OfficerDemandsContentPanel.BackColor =
                System.Drawing.Color.FromArgb(227, 232, 236);

            this.OfficerDemandsContentPanel.Controls.Add(
                this.btnCreateProcurementDemand);

            this.OfficerDemandsContentPanel.Controls.Add(
                this.btnNotifyBorrower);

            this.OfficerDemandsContentPanel.Controls.Add(
                this.btnCheckAvailability);

            this.OfficerDemandsContentPanel.Controls.Add(
                this.btnViewDemandDetails);

            this.OfficerDemandsContentPanel.Controls.Add(
                this.btnBack);

            this.OfficerDemandsContentPanel.Controls.Add(
                this.officerDemandsDataGridView);

            this.OfficerDemandsContentPanel.Controls.Add(
                this.btnRefreshDemands);

            this.OfficerDemandsContentPanel.Controls.Add(
                this.cmbDemandStatus);

            this.OfficerDemandsContentPanel.Controls.Add(
                this.cmbDemandType);

            this.OfficerDemandsContentPanel.Controls.Add(
                this.txtSearchDemand);

            this.OfficerDemandsContentPanel.Controls.Add(
                this.lblDemandStatus);

            this.OfficerDemandsContentPanel.Controls.Add(
                this.lblDemandType);

            this.OfficerDemandsContentPanel.Controls.Add(
                this.lblSearchDemand);

            this.OfficerDemandsContentPanel.Controls.Add(
                this.pnlProcurementDemands);

            this.OfficerDemandsContentPanel.Controls.Add(
                this.pnlAvailabilityChecked);

            this.OfficerDemandsContentPanel.Controls.Add(
                this.pnlPendingDemands);

            this.OfficerDemandsContentPanel.Controls.Add(
                this.pnlTotalDemands);

            this.OfficerDemandsContentPanel.Controls.Add(
                this.lblOfficerDemandsDescription);

            this.OfficerDemandsContentPanel.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.OfficerDemandsContentPanel.Location =
                new System.Drawing.Point(0, 64);

            this.OfficerDemandsContentPanel.Name =
                "OfficerDemandsContentPanel";

            this.OfficerDemandsContentPanel.Size =
                new System.Drawing.Size(986, 561);

            this.OfficerDemandsContentPanel.TabIndex = 1;

            //
            // btnCreateProcurementDemand
            //

            this.btnCreateProcurementDemand.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right));

            this.btnCreateProcurementDemand.BackColor =
                System.Drawing.Color.FromArgb(183, 71, 20);

            this.btnCreateProcurementDemand.Cursor =
                System.Windows.Forms.Cursors.Hand;

            this.btnCreateProcurementDemand.FlatAppearance.BorderSize = 0;

            this.btnCreateProcurementDemand.FlatAppearance.MouseDownBackColor =
                System.Drawing.Color.FromArgb(140, 49, 13);

            this.btnCreateProcurementDemand.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(166, 62, 18);

            this.btnCreateProcurementDemand.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnCreateProcurementDemand.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    11F,
                    System.Drawing.FontStyle.Bold,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.btnCreateProcurementDemand.ForeColor =
                System.Drawing.Color.White;

            this.btnCreateProcurementDemand.Location =
                new System.Drawing.Point(726, 505);

            this.btnCreateProcurementDemand.Name =
                "btnCreateProcurementDemand";

            this.btnCreateProcurementDemand.Size =
                new System.Drawing.Size(238, 42);

            this.btnCreateProcurementDemand.TabIndex = 17;

            this.btnCreateProcurementDemand.Text =
                "Create Procurement Demand";

            this.btnCreateProcurementDemand.UseVisualStyleBackColor = false;

            //
            // btnNotifyBorrower
            //

            this.btnNotifyBorrower.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right));

            this.btnNotifyBorrower.BackColor =
                System.Drawing.Color.FromArgb(91, 50, 149);

            this.btnNotifyBorrower.Cursor =
                System.Windows.Forms.Cursors.Hand;

            this.btnNotifyBorrower.FlatAppearance.BorderSize = 0;

            this.btnNotifyBorrower.FlatAppearance.MouseDownBackColor =
                System.Drawing.Color.FromArgb(58, 31, 99);

            this.btnNotifyBorrower.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(72, 38, 121);

            this.btnNotifyBorrower.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnNotifyBorrower.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    11F,
                    System.Drawing.FontStyle.Bold,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.btnNotifyBorrower.ForeColor =
                System.Drawing.Color.White;

            this.btnNotifyBorrower.Location =
                new System.Drawing.Point(554, 505);

            this.btnNotifyBorrower.Name =
                "btnNotifyBorrower";

            this.btnNotifyBorrower.Size =
                new System.Drawing.Size(160, 42);

            this.btnNotifyBorrower.TabIndex = 16;

            this.btnNotifyBorrower.Text =
                "Notify Borrower";

            this.btnNotifyBorrower.UseVisualStyleBackColor = false;

            //
            // btnCheckAvailability
            //

            this.btnCheckAvailability.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right));

            this.btnCheckAvailability.BackColor =
                System.Drawing.Color.FromArgb(31, 107, 69);

            this.btnCheckAvailability.Cursor =
                System.Windows.Forms.Cursors.Hand;

            this.btnCheckAvailability.FlatAppearance.BorderSize = 0;

            this.btnCheckAvailability.FlatAppearance.MouseDownBackColor =
                System.Drawing.Color.FromArgb(19, 66, 42);

            this.btnCheckAvailability.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(24, 85, 54);

            this.btnCheckAvailability.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnCheckAvailability.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    11F,
                    System.Drawing.FontStyle.Bold,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.btnCheckAvailability.ForeColor =
                System.Drawing.Color.White;

            this.btnCheckAvailability.Location =
                new System.Drawing.Point(372, 505);

            this.btnCheckAvailability.Name =
                "btnCheckAvailability";

            this.btnCheckAvailability.Size =
                new System.Drawing.Size(170, 42);

            this.btnCheckAvailability.TabIndex = 15;

            this.btnCheckAvailability.Text =
                "Check Availability";

            this.btnCheckAvailability.UseVisualStyleBackColor = false;

            //
            // btnViewDemandDetails
            //

            this.btnViewDemandDetails.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right));

            this.btnViewDemandDetails.BackColor =
                System.Drawing.Color.FromArgb(36, 90, 154);

            this.btnViewDemandDetails.Cursor =
                System.Windows.Forms.Cursors.Hand;

            this.btnViewDemandDetails.FlatAppearance.BorderSize = 0;

            this.btnViewDemandDetails.FlatAppearance.MouseDownBackColor =
                System.Drawing.Color.FromArgb(18, 55, 95);

            this.btnViewDemandDetails.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(25, 71, 125);

            this.btnViewDemandDetails.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnViewDemandDetails.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    11F,
                    System.Drawing.FontStyle.Bold,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.btnViewDemandDetails.ForeColor =
                System.Drawing.Color.White;

            this.btnViewDemandDetails.Location =
                new System.Drawing.Point(220, 505);

            this.btnViewDemandDetails.Name =
                "btnViewDemandDetails";

            this.btnViewDemandDetails.Size =
                new System.Drawing.Size(140, 42);

            this.btnViewDemandDetails.TabIndex = 14;

            this.btnViewDemandDetails.Text =
                "View Details";

            this.btnViewDemandDetails.UseVisualStyleBackColor = false;

            //
            // btnBack
            //

            this.btnBack.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left));

            this.btnBack.BackColor =
                System.Drawing.Color.FromArgb(95, 101, 110);

            this.btnBack.Cursor =
                System.Windows.Forms.Cursors.Hand;

            this.btnBack.FlatAppearance.BorderSize = 0;

            this.btnBack.FlatAppearance.MouseDownBackColor =
                System.Drawing.Color.FromArgb(60, 65, 72);

            this.btnBack.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(77, 83, 92);

            this.btnBack.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnBack.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    11F,
                    System.Drawing.FontStyle.Bold,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.btnBack.ForeColor =
                System.Drawing.Color.White;

            this.btnBack.Location =
                new System.Drawing.Point(20, 505);

            this.btnBack.Name = "btnBack";

            this.btnBack.Size =
                new System.Drawing.Size(125, 42);

            this.btnBack.TabIndex = 13;

            this.btnBack.Text = "Back";

            this.btnBack.UseVisualStyleBackColor = false;

            this.btnBack.Click +=
                new System.EventHandler(this.btnBack_Click);

            //
            // officerDemandsDataGridView
            //

            this.officerDemandsDataGridView.AccessibleName =
                "Equipment Demands";

            this.officerDemandsDataGridView.AllowUserToAddRows = false;

            this.officerDemandsDataGridView.AllowUserToDeleteRows = false;

            this.officerDemandsDataGridView.AllowUserToResizeRows = false;

            this.officerDemandsDataGridView.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));

            this.officerDemandsDataGridView.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.officerDemandsDataGridView.BackgroundColor =
                System.Drawing.Color.White;

            this.officerDemandsDataGridView.BorderStyle =
                System.Windows.Forms.BorderStyle.None;

            this.officerDemandsDataGridView.CellBorderStyle =
                System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;

            this.officerDemandsDataGridView.ColumnHeadersBorderStyle =
                System.Windows.Forms.DataGridViewHeaderBorderStyle.None;

            dataGridViewCellStyle1.Alignment =
                System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;

            dataGridViewCellStyle1.BackColor =
                System.Drawing.Color.FromArgb(40, 52, 77);

            dataGridViewCellStyle1.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Regular,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            dataGridViewCellStyle1.ForeColor =
                System.Drawing.Color.White;

            dataGridViewCellStyle1.SelectionBackColor =
                System.Drawing.Color.FromArgb(40, 52, 77);

            dataGridViewCellStyle1.SelectionForeColor =
                System.Drawing.Color.White;

            dataGridViewCellStyle1.WrapMode =
                System.Windows.Forms.DataGridViewTriState.True;

            this.officerDemandsDataGridView.ColumnHeadersDefaultCellStyle =
                dataGridViewCellStyle1;

            this.officerDemandsDataGridView.ColumnHeadersHeight = 40;

            this.officerDemandsDataGridView.ColumnHeadersHeightSizeMode =
                System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dataGridViewCellStyle2.Alignment =
                System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;

            dataGridViewCellStyle2.BackColor =
                System.Drawing.Color.White;

            dataGridViewCellStyle2.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Regular,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            dataGridViewCellStyle2.ForeColor =
                System.Drawing.Color.FromArgb(40, 52, 77);

            dataGridViewCellStyle2.SelectionBackColor =
                System.Drawing.Color.FromArgb(36, 90, 154);

            dataGridViewCellStyle2.SelectionForeColor =
                System.Drawing.Color.White;

            dataGridViewCellStyle2.WrapMode =
                System.Windows.Forms.DataGridViewTriState.False;

            this.officerDemandsDataGridView.DefaultCellStyle =
                dataGridViewCellStyle2;

            this.officerDemandsDataGridView.EnableHeadersVisualStyles = false;

            this.officerDemandsDataGridView.GridColor =
                System.Drawing.Color.FromArgb(227, 232, 236);

            this.officerDemandsDataGridView.Location =
                new System.Drawing.Point(20, 235);

            this.officerDemandsDataGridView.MultiSelect = false;

            this.officerDemandsDataGridView.Name =
                "officerDemandsDataGridView";

            this.officerDemandsDataGridView.ReadOnly = true;

            this.officerDemandsDataGridView.RowHeadersVisible = false;

            this.officerDemandsDataGridView.RowTemplate.Height = 36;

            this.officerDemandsDataGridView.RowTemplate.Resizable =
                System.Windows.Forms.DataGridViewTriState.False;

            this.officerDemandsDataGridView.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.officerDemandsDataGridView.Size =
                new System.Drawing.Size(944, 250);

            this.officerDemandsDataGridView.TabIndex = 12;

            //
            // btnRefreshDemands
            //

            this.btnRefreshDemands.BackColor =
                System.Drawing.Color.FromArgb(36, 90, 154);

            this.btnRefreshDemands.Cursor =
                System.Windows.Forms.Cursors.Hand;

            this.btnRefreshDemands.FlatAppearance.BorderSize = 0;

            this.btnRefreshDemands.FlatAppearance.MouseDownBackColor =
                System.Drawing.Color.FromArgb(18, 55, 95);

            this.btnRefreshDemands.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(25, 71, 125);

            this.btnRefreshDemands.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnRefreshDemands.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    11F,
                    System.Drawing.FontStyle.Bold,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.btnRefreshDemands.ForeColor =
                System.Drawing.Color.White;

            this.btnRefreshDemands.Location =
                new System.Drawing.Point(820, 180);

            this.btnRefreshDemands.Name =
                "btnRefreshDemands";

            this.btnRefreshDemands.Size =
                new System.Drawing.Size(144, 35);

            this.btnRefreshDemands.TabIndex = 11;

            this.btnRefreshDemands.Text = "Refresh";

            this.btnRefreshDemands.UseVisualStyleBackColor = false;

            //
            // cmbDemandStatus
            //

            this.cmbDemandStatus.AccessibleName = "Status";

            this.cmbDemandStatus.BackColor =
                System.Drawing.Color.White;

            this.cmbDemandStatus.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cmbDemandStatus.DropDownWidth = 252;

            this.cmbDemandStatus.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    12F,
                    System.Drawing.FontStyle.Regular,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.cmbDemandStatus.ForeColor =
                System.Drawing.Color.FromArgb(40, 52, 77);

            this.cmbDemandStatus.FormattingEnabled = true;

            this.cmbDemandStatus.Items.AddRange(new object[] {
                "All Status",
                "Pending",
                "Availability Checked",
                "Borrower Notified",
                "Referred for Procurement",
                "Approved",
                "Rejected"
            });

            this.cmbDemandStatus.Location =
                new System.Drawing.Point(580, 180);

            this.cmbDemandStatus.Name =
                "cmbDemandStatus";

            this.cmbDemandStatus.Size =
                new System.Drawing.Size(220, 29);

            this.cmbDemandStatus.TabIndex = 10;

            //
            // cmbDemandType
            //

            this.cmbDemandType.AccessibleName = "Demand Type";

            this.cmbDemandType.BackColor =
                System.Drawing.Color.White;

            this.cmbDemandType.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cmbDemandType.DropDownWidth = 252;

            this.cmbDemandType.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    12F,
                    System.Drawing.FontStyle.Regular,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.cmbDemandType.ForeColor =
                System.Drawing.Color.FromArgb(40, 52, 77);

            this.cmbDemandType.FormattingEnabled = true;

            this.cmbDemandType.Items.AddRange(new object[] {
                "All Types",
                "Unavailable Equipment",
                "New Equipment"
            });

            this.cmbDemandType.Location =
                new System.Drawing.Point(350, 180);

            this.cmbDemandType.Name =
                "cmbDemandType";

            this.cmbDemandType.Size =
                new System.Drawing.Size(210, 29);

            this.cmbDemandType.TabIndex = 9;

            //
            // txtSearchDemand
            //

            this.txtSearchDemand.AccessibleName =
                "Search Demand";

            this.txtSearchDemand.BackColor =
                System.Drawing.Color.White;

            this.txtSearchDemand.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.txtSearchDemand.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    12F,
                    System.Drawing.FontStyle.Regular,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.txtSearchDemand.ForeColor =
                System.Drawing.Color.FromArgb(40, 52, 77);

            this.txtSearchDemand.Location =
                new System.Drawing.Point(20, 180);

            this.txtSearchDemand.Name =
                "txtSearchDemand";

            this.txtSearchDemand.Size =
                new System.Drawing.Size(310, 29);

            this.txtSearchDemand.TabIndex = 8;

            //
            // lblDemandStatus
            //

            this.lblDemandStatus.AutoSize = true;

            this.lblDemandStatus.BackColor =
                System.Drawing.Color.Transparent;

            this.lblDemandStatus.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    11F,
                    System.Drawing.FontStyle.Bold,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.lblDemandStatus.ForeColor =
                System.Drawing.Color.FromArgb(40, 52, 77);

            this.lblDemandStatus.Location =
                new System.Drawing.Point(580, 155);

            this.lblDemandStatus.Name =
                "lblDemandStatus";

            this.lblDemandStatus.Size =
                new System.Drawing.Size(53, 20);

            this.lblDemandStatus.TabIndex = 7;

            this.lblDemandStatus.Text = "Status";

            //
            // lblDemandType
            //

            this.lblDemandType.AutoSize = true;

            this.lblDemandType.BackColor =
                System.Drawing.Color.Transparent;

            this.lblDemandType.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    11F,
                    System.Drawing.FontStyle.Bold,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.lblDemandType.ForeColor =
                System.Drawing.Color.FromArgb(40, 52, 77);

            this.lblDemandType.Location =
                new System.Drawing.Point(350, 155);

            this.lblDemandType.Name =
                "lblDemandType";

            this.lblDemandType.Size =
                new System.Drawing.Size(105, 20);

            this.lblDemandType.TabIndex = 6;

            this.lblDemandType.Text = "Demand Type";

            //
            // lblSearchDemand
            //

            this.lblSearchDemand.AutoSize = true;

            this.lblSearchDemand.BackColor =
                System.Drawing.Color.Transparent;

            this.lblSearchDemand.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    11F,
                    System.Drawing.FontStyle.Bold,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.lblSearchDemand.ForeColor =
                System.Drawing.Color.FromArgb(40, 52, 77);

            this.lblSearchDemand.Location =
                new System.Drawing.Point(20, 155);

            this.lblSearchDemand.Name =
                "lblSearchDemand";

            this.lblSearchDemand.Size =
                new System.Drawing.Size(118, 20);

            this.lblSearchDemand.TabIndex = 5;

            this.lblSearchDemand.Text = "Search Demand";

            //
            // pnlProcurementDemands
            //

            this.pnlProcurementDemands.BackColor =
                System.Drawing.Color.White;

            this.pnlProcurementDemands.Controls.Add(
                this.lblProcurementDemandsCount);

            this.pnlProcurementDemands.Controls.Add(
                this.lblProcurementDemands);

            this.pnlProcurementDemands.Controls.Add(
                this.pnlProcurementStrip);

            this.pnlProcurementDemands.Location =
                new System.Drawing.Point(740, 50);

            this.pnlProcurementDemands.Name =
                "pnlProcurementDemands";

            this.pnlProcurementDemands.Size =
                new System.Drawing.Size(224, 85);

            this.pnlProcurementDemands.TabIndex = 4;

            //
            // lblProcurementDemandsCount
            //

            this.lblProcurementDemandsCount.AutoSize = true;

            this.lblProcurementDemandsCount.BackColor =
                System.Drawing.Color.Transparent;

            this.lblProcurementDemandsCount.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    26F,
                    System.Drawing.FontStyle.Bold,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.lblProcurementDemandsCount.ForeColor =
                System.Drawing.Color.FromArgb(40, 52, 77);

            this.lblProcurementDemandsCount.Location =
                new System.Drawing.Point(15, 33);

            this.lblProcurementDemandsCount.Name =
                "lblProcurementDemandsCount";

            this.lblProcurementDemandsCount.Size =
                new System.Drawing.Size(40, 47);

            this.lblProcurementDemandsCount.TabIndex = 2;

            this.lblProcurementDemandsCount.Text = "0";

            //
            // lblProcurementDemands
            //

            this.lblProcurementDemands.AutoSize = true;

            this.lblProcurementDemands.BackColor =
                System.Drawing.Color.Transparent;

            this.lblProcurementDemands.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    11F,
                    System.Drawing.FontStyle.Regular,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.lblProcurementDemands.ForeColor =
                System.Drawing.Color.FromArgb(95, 101, 110);

            this.lblProcurementDemands.Location =
                new System.Drawing.Point(15, 10);

            this.lblProcurementDemands.Name =
                "lblProcurementDemands";

            this.lblProcurementDemands.Size =
                new System.Drawing.Size(177, 20);

            this.lblProcurementDemands.TabIndex = 1;

            this.lblProcurementDemands.Text =
                "Referred for Procurement";

            //
            // pnlProcurementStrip
            //

            this.pnlProcurementStrip.BackColor =
                System.Drawing.Color.FromArgb(91, 50, 149);

            this.pnlProcurementStrip.Dock =
                System.Windows.Forms.DockStyle.Left;

            this.pnlProcurementStrip.Location =
                new System.Drawing.Point(0, 0);

            this.pnlProcurementStrip.Name =
                "pnlProcurementStrip";

            this.pnlProcurementStrip.Size =
                new System.Drawing.Size(5, 85);

            this.pnlProcurementStrip.TabIndex = 0;

            //
            // pnlAvailabilityChecked
            //

            this.pnlAvailabilityChecked.BackColor =
                System.Drawing.Color.White;

            this.pnlAvailabilityChecked.Controls.Add(
                this.lblAvailabilityCheckedCount);

            this.pnlAvailabilityChecked.Controls.Add(
                this.lblAvailabilityChecked);

            this.pnlAvailabilityChecked.Controls.Add(
                this.pnlAvailabilityStrip);

            this.pnlAvailabilityChecked.Location =
                new System.Drawing.Point(500, 50);

            this.pnlAvailabilityChecked.Name =
                "pnlAvailabilityChecked";

            this.pnlAvailabilityChecked.Size =
                new System.Drawing.Size(224, 85);

            this.pnlAvailabilityChecked.TabIndex = 3;

            //
            // lblAvailabilityCheckedCount
            //

            this.lblAvailabilityCheckedCount.AutoSize = true;

            this.lblAvailabilityCheckedCount.BackColor =
                System.Drawing.Color.Transparent;

            this.lblAvailabilityCheckedCount.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    26F,
                    System.Drawing.FontStyle.Bold,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.lblAvailabilityCheckedCount.ForeColor =
                System.Drawing.Color.FromArgb(40, 52, 77);

            this.lblAvailabilityCheckedCount.Location =
                new System.Drawing.Point(15, 33);

            this.lblAvailabilityCheckedCount.Name =
                "lblAvailabilityCheckedCount";

            this.lblAvailabilityCheckedCount.Size =
                new System.Drawing.Size(40, 47);

            this.lblAvailabilityCheckedCount.TabIndex = 2;

            this.lblAvailabilityCheckedCount.Text = "0";

            //
            // lblAvailabilityChecked
            //

            this.lblAvailabilityChecked.AutoSize = true;

            this.lblAvailabilityChecked.BackColor =
                System.Drawing.Color.Transparent;

            this.lblAvailabilityChecked.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    11F,
                    System.Drawing.FontStyle.Regular,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.lblAvailabilityChecked.ForeColor =
                System.Drawing.Color.FromArgb(95, 101, 110);

            this.lblAvailabilityChecked.Location =
                new System.Drawing.Point(15, 10);

            this.lblAvailabilityChecked.Name =
                "lblAvailabilityChecked";

            this.lblAvailabilityChecked.Size =
                new System.Drawing.Size(143, 20);

            this.lblAvailabilityChecked.TabIndex = 1;

            this.lblAvailabilityChecked.Text =
                "Availability Checked";

            //
            // pnlAvailabilityStrip
            //

            this.pnlAvailabilityStrip.BackColor =
                System.Drawing.Color.FromArgb(31, 107, 69);

            this.pnlAvailabilityStrip.Dock =
                System.Windows.Forms.DockStyle.Left;

            this.pnlAvailabilityStrip.Location =
                new System.Drawing.Point(0, 0);

            this.pnlAvailabilityStrip.Name =
                "pnlAvailabilityStrip";

            this.pnlAvailabilityStrip.Size =
                new System.Drawing.Size(5, 85);

            this.pnlAvailabilityStrip.TabIndex = 0;

            //
            // pnlPendingDemands
            //

            this.pnlPendingDemands.BackColor =
                System.Drawing.Color.White;

            this.pnlPendingDemands.Controls.Add(
                this.lblPendingDemandsCount);

            this.pnlPendingDemands.Controls.Add(
                this.lblPendingDemands);

            this.pnlPendingDemands.Controls.Add(
                this.pnlPendingDemandsStrip);

            this.pnlPendingDemands.Location =
                new System.Drawing.Point(260, 50);

            this.pnlPendingDemands.Name =
                "pnlPendingDemands";

            this.pnlPendingDemands.Size =
                new System.Drawing.Size(224, 85);

            this.pnlPendingDemands.TabIndex = 2;

            //
            // lblPendingDemandsCount
            //

            this.lblPendingDemandsCount.AutoSize = true;

            this.lblPendingDemandsCount.BackColor =
                System.Drawing.Color.Transparent;

            this.lblPendingDemandsCount.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    26F,
                    System.Drawing.FontStyle.Bold,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.lblPendingDemandsCount.ForeColor =
                System.Drawing.Color.FromArgb(40, 52, 77);

            this.lblPendingDemandsCount.Location =
                new System.Drawing.Point(15, 33);

            this.lblPendingDemandsCount.Name =
                "lblPendingDemandsCount";

            this.lblPendingDemandsCount.Size =
                new System.Drawing.Size(40, 47);

            this.lblPendingDemandsCount.TabIndex = 2;

            this.lblPendingDemandsCount.Text = "0";

            //
            // lblPendingDemands
            //

            this.lblPendingDemands.AutoSize = true;

            this.lblPendingDemands.BackColor =
                System.Drawing.Color.Transparent;

            this.lblPendingDemands.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    11F,
                    System.Drawing.FontStyle.Regular,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.lblPendingDemands.ForeColor =
                System.Drawing.Color.FromArgb(95, 101, 110);

            this.lblPendingDemands.Location =
                new System.Drawing.Point(15, 10);

            this.lblPendingDemands.Name =
                "lblPendingDemands";

            this.lblPendingDemands.Size =
                new System.Drawing.Size(113, 20);

            this.lblPendingDemands.TabIndex = 1;

            this.lblPendingDemands.Text =
                "Pending Review";

            //
            // pnlPendingDemandsStrip
            //

            this.pnlPendingDemandsStrip.BackColor =
                System.Drawing.Color.FromArgb(183, 71, 20);

            this.pnlPendingDemandsStrip.Dock =
                System.Windows.Forms.DockStyle.Left;

            this.pnlPendingDemandsStrip.Location =
                new System.Drawing.Point(0, 0);

            this.pnlPendingDemandsStrip.Name =
                "pnlPendingDemandsStrip";

            this.pnlPendingDemandsStrip.Size =
                new System.Drawing.Size(5, 85);

            this.pnlPendingDemandsStrip.TabIndex = 0;

            //
            // pnlTotalDemands
            //

            this.pnlTotalDemands.BackColor =
                System.Drawing.Color.White;

            this.pnlTotalDemands.Controls.Add(
                this.lblTotalDemandsCount);

            this.pnlTotalDemands.Controls.Add(
                this.lblTotalDemands);

            this.pnlTotalDemands.Controls.Add(
                this.pnlTotalDemandsStrip);

            this.pnlTotalDemands.Location =
                new System.Drawing.Point(20, 50);

            this.pnlTotalDemands.Name =
                "pnlTotalDemands";

            this.pnlTotalDemands.Size =
                new System.Drawing.Size(224, 85);

            this.pnlTotalDemands.TabIndex = 1;

            //
            // lblTotalDemandsCount
            //

            this.lblTotalDemandsCount.AutoSize = true;

            this.lblTotalDemandsCount.BackColor =
                System.Drawing.Color.Transparent;

            this.lblTotalDemandsCount.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    26F,
                    System.Drawing.FontStyle.Bold,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.lblTotalDemandsCount.ForeColor =
                System.Drawing.Color.FromArgb(40, 52, 77);

            this.lblTotalDemandsCount.Location =
                new System.Drawing.Point(15, 33);

            this.lblTotalDemandsCount.Name =
                "lblTotalDemandsCount";

            this.lblTotalDemandsCount.Size =
                new System.Drawing.Size(40, 47);

            this.lblTotalDemandsCount.TabIndex = 2;

            this.lblTotalDemandsCount.Text = "0";

            //
            // lblTotalDemands
            //

            this.lblTotalDemands.AutoSize = true;

            this.lblTotalDemands.BackColor =
                System.Drawing.Color.Transparent;

            this.lblTotalDemands.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    11F,
                    System.Drawing.FontStyle.Regular,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.lblTotalDemands.ForeColor =
                System.Drawing.Color.FromArgb(95, 101, 110);

            this.lblTotalDemands.Location =
                new System.Drawing.Point(15, 10);

            this.lblTotalDemands.Name =
                "lblTotalDemands";

            this.lblTotalDemands.Size =
                new System.Drawing.Size(109, 20);

            this.lblTotalDemands.TabIndex = 1;

            this.lblTotalDemands.Text =
                "Total Demands";

            //
            // pnlTotalDemandsStrip
            //

            this.pnlTotalDemandsStrip.BackColor =
                System.Drawing.Color.FromArgb(36, 90, 154);

            this.pnlTotalDemandsStrip.Dock =
                System.Windows.Forms.DockStyle.Left;

            this.pnlTotalDemandsStrip.Location =
                new System.Drawing.Point(0, 0);

            this.pnlTotalDemandsStrip.Name =
                "pnlTotalDemandsStrip";

            this.pnlTotalDemandsStrip.Size =
                new System.Drawing.Size(5, 85);

            this.pnlTotalDemandsStrip.TabIndex = 0;

            //
            // lblOfficerDemandsDescription
            //

            this.lblOfficerDemandsDescription.AutoSize = true;

            this.lblOfficerDemandsDescription.BackColor =
                System.Drawing.Color.Transparent;

            this.lblOfficerDemandsDescription.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    11F,
                    System.Drawing.FontStyle.Regular,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.lblOfficerDemandsDescription.ForeColor =
                System.Drawing.Color.FromArgb(95, 101, 110);

            this.lblOfficerDemandsDescription.Location =
                new System.Drawing.Point(20, 12);

            this.lblOfficerDemandsDescription.Name =
                "lblOfficerDemandsDescription";

            this.lblOfficerDemandsDescription.Size =
                new System.Drawing.Size(535, 20);

            this.lblOfficerDemandsDescription.TabIndex = 0;

            this.lblOfficerDemandsDescription.Text =
                "Review borrower demands, check availability and submit procurement requests.";

            //
            // EquipmentOfficerEquipmentDemands
            //

            this.AutoScaleDimensions =
                new System.Drawing.SizeF(7F, 17F);

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.BackColor =
                System.Drawing.Color.FromArgb(227, 232, 236);

            this.ClientSize =
                new System.Drawing.Size(986, 625);

            this.Controls.Add(
                this.OfficerDemandsContentPanel);

            this.Controls.Add(
                this.OfficerDemandsHeaderPanel);

            this.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Regular,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.ForeColor =
                System.Drawing.Color.FromArgb(40, 52, 77);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.FixedSingle;

            this.MaximizeBox = false;

            this.MinimizeBox = false;

            this.Name =
                "EquipmentOfficerEquipmentDemands";

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Text =
                "AssetFlow — Equipment Demands";

            this.Load +=
                new System.EventHandler(
                    this.EquipmentOfficerEquipmentDemands_Load);

            this.OfficerDemandsHeaderPanel.ResumeLayout(false);

            this.OfficerDemandsHeaderPanel.PerformLayout();

            this.OfficerDemandsContentPanel.ResumeLayout(false);

            this.OfficerDemandsContentPanel.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(
                this.officerDemandsDataGridView)).EndInit();

            this.pnlProcurementDemands.ResumeLayout(false);

            this.pnlProcurementDemands.PerformLayout();

            this.pnlAvailabilityChecked.ResumeLayout(false);

            this.pnlAvailabilityChecked.PerformLayout();

            this.pnlPendingDemands.ResumeLayout(false);

            this.pnlPendingDemands.PerformLayout();

            this.pnlTotalDemands.ResumeLayout(false);

            this.pnlTotalDemands.PerformLayout();

            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel OfficerDemandsHeaderPanel;

        private System.Windows.Forms.Label lblOfficerDemandsTitle;

        private System.Windows.Forms.Panel OfficerDemandsContentPanel;

        private System.Windows.Forms.Label lblOfficerDemandsDescription;

        private System.Windows.Forms.Panel pnlTotalDemands;

        private System.Windows.Forms.Panel pnlTotalDemandsStrip;

        private System.Windows.Forms.Label lblTotalDemands;

        private System.Windows.Forms.Label lblTotalDemandsCount;

        private System.Windows.Forms.Panel pnlPendingDemands;

        private System.Windows.Forms.Panel pnlPendingDemandsStrip;

        private System.Windows.Forms.Label lblPendingDemands;

        private System.Windows.Forms.Label lblPendingDemandsCount;

        private System.Windows.Forms.Panel pnlAvailabilityChecked;

        private System.Windows.Forms.Panel pnlAvailabilityStrip;

        private System.Windows.Forms.Label lblAvailabilityChecked;

        private System.Windows.Forms.Label lblAvailabilityCheckedCount;

        private System.Windows.Forms.Panel pnlProcurementDemands;

        private System.Windows.Forms.Panel pnlProcurementStrip;

        private System.Windows.Forms.Label lblProcurementDemands;

        private System.Windows.Forms.Label lblProcurementDemandsCount;

        private System.Windows.Forms.Label lblSearchDemand;

        private System.Windows.Forms.Label lblDemandType;

        private System.Windows.Forms.Label lblDemandStatus;

        private System.Windows.Forms.TextBox txtSearchDemand;

        private System.Windows.Forms.ComboBox cmbDemandType;

        private System.Windows.Forms.ComboBox cmbDemandStatus;

        private System.Windows.Forms.Button btnRefreshDemands;

        private System.Windows.Forms.DataGridView officerDemandsDataGridView;

        private System.Windows.Forms.Button btnBack;

        private System.Windows.Forms.Button btnViewDemandDetails;

        private System.Windows.Forms.Button btnCheckAvailability;

        private System.Windows.Forms.Button btnNotifyBorrower;

        private System.Windows.Forms.Button btnCreateProcurementDemand;
    }
}
