namespace p
{
    partial class BorrowerEquipmentDemands
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.BorrowerDemandsHeaderPanel = new System.Windows.Forms.Panel();
            this.lblBorrowerDemandsHeaderTitle = new System.Windows.Forms.Label();
            this.BorrowerDemandsContentPanel = new System.Windows.Forms.Panel();
            this.lblBorrowerDemandsDescription = new System.Windows.Forms.Label();
            this.panelTotalDemands = new System.Windows.Forms.Panel();
            this.panelTotalDemandsColor = new System.Windows.Forms.Panel();
            this.lblTotalDemandsTitle = new System.Windows.Forms.Label();
            this.lblTotalDemandsCount = new System.Windows.Forms.Label();
            this.panelPendingDemands = new System.Windows.Forms.Panel();
            this.panelPendingDemandsColor = new System.Windows.Forms.Panel();
            this.lblPendingDemandsTitle = new System.Windows.Forms.Label();
            this.lblPendingDemandsCount = new System.Windows.Forms.Label();
            this.panelApprovedDemands = new System.Windows.Forms.Panel();
            this.panelApprovedDemandsColor = new System.Windows.Forms.Panel();
            this.lblApprovedDemandsTitle = new System.Windows.Forms.Label();
            this.lblApprovedDemandsCount = new System.Windows.Forms.Label();
            this.panelRejectedDemands = new System.Windows.Forms.Panel();
            this.panelRejectedDemandsColor = new System.Windows.Forms.Panel();
            this.lblRejectedDemandsTitle = new System.Windows.Forms.Label();
            this.lblRejectedDemandsCount = new System.Windows.Forms.Label();
            this.lblSearchDemand = new System.Windows.Forms.Label();
            this.txtSearchDemand = new System.Windows.Forms.TextBox();
            this.lblDemandType = new System.Windows.Forms.Label();
            this.cmbDemandType = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbDemandStatus = new System.Windows.Forms.ComboBox();
            this.btnRefreshDemands = new System.Windows.Forms.Button();
            this.borrowerDemandsDataGridView = new System.Windows.Forms.DataGridView();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnViewDemandDetails = new System.Windows.Forms.Button();
            this.btnNewDemand = new System.Windows.Forms.Button();
            this.BorrowerDemandsHeaderPanel.SuspendLayout();
            this.BorrowerDemandsContentPanel.SuspendLayout();
            this.panelTotalDemands.SuspendLayout();
            this.panelPendingDemands.SuspendLayout();
            this.panelApprovedDemands.SuspendLayout();
            this.panelRejectedDemands.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.borrowerDemandsDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // BorrowerDemandsHeaderPanel
            // 
            this.BorrowerDemandsHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.BorrowerDemandsHeaderPanel.Controls.Add(this.lblBorrowerDemandsHeaderTitle);
            this.BorrowerDemandsHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.BorrowerDemandsHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.BorrowerDemandsHeaderPanel.Name = "BorrowerDemandsHeaderPanel";
            this.BorrowerDemandsHeaderPanel.Size = new System.Drawing.Size(970, 64);
            this.BorrowerDemandsHeaderPanel.TabIndex = 0;
            // 
            // lblBorrowerDemandsHeaderTitle
            // 
            this.lblBorrowerDemandsHeaderTitle.AutoSize = true;
            this.lblBorrowerDemandsHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblBorrowerDemandsHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBorrowerDemandsHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblBorrowerDemandsHeaderTitle.Location = new System.Drawing.Point(20, 14);
            this.lblBorrowerDemandsHeaderTitle.Name = "lblBorrowerDemandsHeaderTitle";
            this.lblBorrowerDemandsHeaderTitle.Size = new System.Drawing.Size(237, 31);
            this.lblBorrowerDemandsHeaderTitle.TabIndex = 0;
            this.lblBorrowerDemandsHeaderTitle.Text = "Equipment Demands";
            this.lblBorrowerDemandsHeaderTitle.UseMnemonic = false;
            // 
            // BorrowerDemandsContentPanel
            // 
            this.BorrowerDemandsContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.BorrowerDemandsContentPanel.Controls.Add(this.lblBorrowerDemandsDescription);
            this.BorrowerDemandsContentPanel.Controls.Add(this.panelTotalDemands);
            this.BorrowerDemandsContentPanel.Controls.Add(this.panelPendingDemands);
            this.BorrowerDemandsContentPanel.Controls.Add(this.panelApprovedDemands);
            this.BorrowerDemandsContentPanel.Controls.Add(this.panelRejectedDemands);
            this.BorrowerDemandsContentPanel.Controls.Add(this.lblSearchDemand);
            this.BorrowerDemandsContentPanel.Controls.Add(this.txtSearchDemand);
            this.BorrowerDemandsContentPanel.Controls.Add(this.lblDemandType);
            this.BorrowerDemandsContentPanel.Controls.Add(this.cmbDemandType);
            this.BorrowerDemandsContentPanel.Controls.Add(this.lblStatus);
            this.BorrowerDemandsContentPanel.Controls.Add(this.cmbDemandStatus);
            this.BorrowerDemandsContentPanel.Controls.Add(this.btnRefreshDemands);
            this.BorrowerDemandsContentPanel.Controls.Add(this.borrowerDemandsDataGridView);
            this.BorrowerDemandsContentPanel.Controls.Add(this.btnBack);
            this.BorrowerDemandsContentPanel.Controls.Add(this.btnViewDemandDetails);
            this.BorrowerDemandsContentPanel.Controls.Add(this.btnNewDemand);
            this.BorrowerDemandsContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BorrowerDemandsContentPanel.Location = new System.Drawing.Point(0, 64);
            this.BorrowerDemandsContentPanel.Name = "BorrowerDemandsContentPanel";
            this.BorrowerDemandsContentPanel.Size = new System.Drawing.Size(970, 522);
            this.BorrowerDemandsContentPanel.TabIndex = 1;
            // 
            // lblBorrowerDemandsDescription
            // 
            this.lblBorrowerDemandsDescription.AutoSize = true;
            this.lblBorrowerDemandsDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblBorrowerDemandsDescription.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBorrowerDemandsDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblBorrowerDemandsDescription.Location = new System.Drawing.Point(20, 9);
            this.lblBorrowerDemandsDescription.Name = "lblBorrowerDemandsDescription";
            this.lblBorrowerDemandsDescription.Size = new System.Drawing.Size(469, 20);
            this.lblBorrowerDemandsDescription.TabIndex = 0;
            this.lblBorrowerDemandsDescription.Text = "Request unavailable or new equipment and track your demand status.";
            // 
            // panelTotalDemands
            // 
            this.panelTotalDemands.BackColor = System.Drawing.Color.White;
            this.panelTotalDemands.Controls.Add(this.panelTotalDemandsColor);
            this.panelTotalDemands.Controls.Add(this.lblTotalDemandsTitle);
            this.panelTotalDemands.Controls.Add(this.lblTotalDemandsCount);
            this.panelTotalDemands.Location = new System.Drawing.Point(20, 40);
            this.panelTotalDemands.Name = "panelTotalDemands";
            this.panelTotalDemands.Size = new System.Drawing.Size(222, 85);
            this.panelTotalDemands.TabIndex = 1;
            // 
            // panelTotalDemandsColor
            // 
            this.panelTotalDemandsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.panelTotalDemandsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelTotalDemandsColor.Location = new System.Drawing.Point(0, 0);
            this.panelTotalDemandsColor.Name = "panelTotalDemandsColor";
            this.panelTotalDemandsColor.Size = new System.Drawing.Size(5, 85);
            this.panelTotalDemandsColor.TabIndex = 0;
            // 
            // lblTotalDemandsTitle
            // 
            this.lblTotalDemandsTitle.AutoSize = true;
            this.lblTotalDemandsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalDemandsTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalDemandsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblTotalDemandsTitle.Location = new System.Drawing.Point(15, 8);
            this.lblTotalDemandsTitle.Name = "lblTotalDemandsTitle";
            this.lblTotalDemandsTitle.Size = new System.Drawing.Size(109, 20);
            this.lblTotalDemandsTitle.TabIndex = 1;
            this.lblTotalDemandsTitle.Text = "Total Demands";
            // 
            // lblTotalDemandsCount
            // 
            this.lblTotalDemandsCount.AutoSize = true;
            this.lblTotalDemandsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalDemandsCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalDemandsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblTotalDemandsCount.Location = new System.Drawing.Point(14, 30);
            this.lblTotalDemandsCount.Name = "lblTotalDemandsCount";
            this.lblTotalDemandsCount.Size = new System.Drawing.Size(40, 47);
            this.lblTotalDemandsCount.TabIndex = 2;
            this.lblTotalDemandsCount.Text = "0";
            // 
            // panelPendingDemands
            // 
            this.panelPendingDemands.BackColor = System.Drawing.Color.White;
            this.panelPendingDemands.Controls.Add(this.panelPendingDemandsColor);
            this.panelPendingDemands.Controls.Add(this.lblPendingDemandsTitle);
            this.panelPendingDemands.Controls.Add(this.lblPendingDemandsCount);
            this.panelPendingDemands.Location = new System.Drawing.Point(256, 40);
            this.panelPendingDemands.Name = "panelPendingDemands";
            this.panelPendingDemands.Size = new System.Drawing.Size(222, 85);
            this.panelPendingDemands.TabIndex = 2;
            // 
            // panelPendingDemandsColor
            // 
            this.panelPendingDemandsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.panelPendingDemandsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelPendingDemandsColor.Location = new System.Drawing.Point(0, 0);
            this.panelPendingDemandsColor.Name = "panelPendingDemandsColor";
            this.panelPendingDemandsColor.Size = new System.Drawing.Size(5, 85);
            this.panelPendingDemandsColor.TabIndex = 0;
            // 
            // lblPendingDemandsTitle
            // 
            this.lblPendingDemandsTitle.AutoSize = true;
            this.lblPendingDemandsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPendingDemandsTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendingDemandsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblPendingDemandsTitle.Location = new System.Drawing.Point(15, 8);
            this.lblPendingDemandsTitle.Name = "lblPendingDemandsTitle";
            this.lblPendingDemandsTitle.Size = new System.Drawing.Size(129, 20);
            this.lblPendingDemandsTitle.TabIndex = 1;
            this.lblPendingDemandsTitle.Text = "Pending Demands";
            // 
            // lblPendingDemandsCount
            // 
            this.lblPendingDemandsCount.AutoSize = true;
            this.lblPendingDemandsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblPendingDemandsCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendingDemandsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblPendingDemandsCount.Location = new System.Drawing.Point(14, 30);
            this.lblPendingDemandsCount.Name = "lblPendingDemandsCount";
            this.lblPendingDemandsCount.Size = new System.Drawing.Size(40, 47);
            this.lblPendingDemandsCount.TabIndex = 2;
            this.lblPendingDemandsCount.Text = "0";
            // 
            // panelApprovedDemands
            // 
            this.panelApprovedDemands.BackColor = System.Drawing.Color.White;
            this.panelApprovedDemands.Controls.Add(this.panelApprovedDemandsColor);
            this.panelApprovedDemands.Controls.Add(this.lblApprovedDemandsTitle);
            this.panelApprovedDemands.Controls.Add(this.lblApprovedDemandsCount);
            this.panelApprovedDemands.Location = new System.Drawing.Point(492, 40);
            this.panelApprovedDemands.Name = "panelApprovedDemands";
            this.panelApprovedDemands.Size = new System.Drawing.Size(222, 85);
            this.panelApprovedDemands.TabIndex = 3;
            // 
            // panelApprovedDemandsColor
            // 
            this.panelApprovedDemandsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(69)))));
            this.panelApprovedDemandsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelApprovedDemandsColor.Location = new System.Drawing.Point(0, 0);
            this.panelApprovedDemandsColor.Name = "panelApprovedDemandsColor";
            this.panelApprovedDemandsColor.Size = new System.Drawing.Size(5, 85);
            this.panelApprovedDemandsColor.TabIndex = 0;
            // 
            // lblApprovedDemandsTitle
            // 
            this.lblApprovedDemandsTitle.AutoSize = true;
            this.lblApprovedDemandsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblApprovedDemandsTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApprovedDemandsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblApprovedDemandsTitle.Location = new System.Drawing.Point(15, 8);
            this.lblApprovedDemandsTitle.Name = "lblApprovedDemandsTitle";
            this.lblApprovedDemandsTitle.Size = new System.Drawing.Size(142, 20);
            this.lblApprovedDemandsTitle.TabIndex = 1;
            this.lblApprovedDemandsTitle.Text = "Approved Demands";
            // 
            // lblApprovedDemandsCount
            // 
            this.lblApprovedDemandsCount.AutoSize = true;
            this.lblApprovedDemandsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblApprovedDemandsCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApprovedDemandsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblApprovedDemandsCount.Location = new System.Drawing.Point(14, 30);
            this.lblApprovedDemandsCount.Name = "lblApprovedDemandsCount";
            this.lblApprovedDemandsCount.Size = new System.Drawing.Size(40, 47);
            this.lblApprovedDemandsCount.TabIndex = 2;
            this.lblApprovedDemandsCount.Text = "0";
            // 
            // panelRejectedDemands
            // 
            this.panelRejectedDemands.BackColor = System.Drawing.Color.White;
            this.panelRejectedDemands.Controls.Add(this.panelRejectedDemandsColor);
            this.panelRejectedDemands.Controls.Add(this.lblRejectedDemandsTitle);
            this.panelRejectedDemands.Controls.Add(this.lblRejectedDemandsCount);
            this.panelRejectedDemands.Location = new System.Drawing.Point(728, 40);
            this.panelRejectedDemands.Name = "panelRejectedDemands";
            this.panelRejectedDemands.Size = new System.Drawing.Size(222, 85);
            this.panelRejectedDemands.TabIndex = 4;
            // 
            // panelRejectedDemandsColor
            // 
            this.panelRejectedDemandsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(35)))), ((int)(((byte)(24)))));
            this.panelRejectedDemandsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelRejectedDemandsColor.Location = new System.Drawing.Point(0, 0);
            this.panelRejectedDemandsColor.Name = "panelRejectedDemandsColor";
            this.panelRejectedDemandsColor.Size = new System.Drawing.Size(5, 85);
            this.panelRejectedDemandsColor.TabIndex = 0;
            // 
            // lblRejectedDemandsTitle
            // 
            this.lblRejectedDemandsTitle.AutoSize = true;
            this.lblRejectedDemandsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblRejectedDemandsTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRejectedDemandsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblRejectedDemandsTitle.Location = new System.Drawing.Point(15, 8);
            this.lblRejectedDemandsTitle.Name = "lblRejectedDemandsTitle";
            this.lblRejectedDemandsTitle.Size = new System.Drawing.Size(134, 20);
            this.lblRejectedDemandsTitle.TabIndex = 1;
            this.lblRejectedDemandsTitle.Text = "Rejected Demands";
            // 
            // lblRejectedDemandsCount
            // 
            this.lblRejectedDemandsCount.AutoSize = true;
            this.lblRejectedDemandsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblRejectedDemandsCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRejectedDemandsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblRejectedDemandsCount.Location = new System.Drawing.Point(14, 30);
            this.lblRejectedDemandsCount.Name = "lblRejectedDemandsCount";
            this.lblRejectedDemandsCount.Size = new System.Drawing.Size(40, 47);
            this.lblRejectedDemandsCount.TabIndex = 2;
            this.lblRejectedDemandsCount.Text = "0";
            // 
            // lblSearchDemand
            // 
            this.lblSearchDemand.AutoSize = true;
            this.lblSearchDemand.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchDemand.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchDemand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblSearchDemand.Location = new System.Drawing.Point(20, 137);
            this.lblSearchDemand.Name = "lblSearchDemand";
            this.lblSearchDemand.Size = new System.Drawing.Size(118, 20);
            this.lblSearchDemand.TabIndex = 5;
            this.lblSearchDemand.Text = "Search Demand";
            // 
            // txtSearchDemand
            // 
            this.txtSearchDemand.AccessibleName = "Search by demand ID or equipment name";
            this.txtSearchDemand.BackColor = System.Drawing.Color.White;
            this.txtSearchDemand.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchDemand.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchDemand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtSearchDemand.Location = new System.Drawing.Point(20, 163);
            this.txtSearchDemand.Name = "txtSearchDemand";
            this.txtSearchDemand.Size = new System.Drawing.Size(300, 27);
            this.txtSearchDemand.TabIndex = 6;
            // 
            // lblDemandType
            // 
            this.lblDemandType.AutoSize = true;
            this.lblDemandType.BackColor = System.Drawing.Color.Transparent;
            this.lblDemandType.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDemandType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblDemandType.Location = new System.Drawing.Point(340, 137);
            this.lblDemandType.Name = "lblDemandType";
            this.lblDemandType.Size = new System.Drawing.Size(105, 20);
            this.lblDemandType.TabIndex = 7;
            this.lblDemandType.Text = "Demand Type";
            // 
            // cmbDemandType
            // 
            this.cmbDemandType.AccessibleName = "Demand Type";
            this.cmbDemandType.BackColor = System.Drawing.Color.White;
            this.cmbDemandType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDemandType.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDemandType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbDemandType.FormattingEnabled = true;
            this.cmbDemandType.Items.AddRange(new object[] {
            "All Types",
            "Existing Equipment",
            "New Equipment"});
            this.cmbDemandType.Location = new System.Drawing.Point(340, 163);
            this.cmbDemandType.Name = "cmbDemandType";
            this.cmbDemandType.Size = new System.Drawing.Size(200, 28);
            this.cmbDemandType.TabIndex = 8;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblStatus.Location = new System.Drawing.Point(560, 137);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(53, 20);
            this.lblStatus.TabIndex = 9;
            this.lblStatus.Text = "Status";
            // 
            // cmbDemandStatus
            // 
            this.cmbDemandStatus.AccessibleName = "Status";
            this.cmbDemandStatus.BackColor = System.Drawing.Color.White;
            this.cmbDemandStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDemandStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDemandStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbDemandStatus.FormattingEnabled = true;
            this.cmbDemandStatus.Items.AddRange(new object[] {
            "All Status",
            "Submitted",
            "Under Review",
            "Approved",
            "Rejected"});
            this.cmbDemandStatus.Location = new System.Drawing.Point(560, 163);
            this.cmbDemandStatus.Name = "cmbDemandStatus";
            this.cmbDemandStatus.Size = new System.Drawing.Size(200, 28);
            this.cmbDemandStatus.TabIndex = 10;
            // 
            // btnRefreshDemands
            // 
            this.btnRefreshDemands.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshDemands.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.btnRefreshDemands.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshDemands.FlatAppearance.BorderSize = 0;
            this.btnRefreshDemands.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            this.btnRefreshDemands.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(71)))), ((int)(((byte)(125)))));
            this.btnRefreshDemands.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshDemands.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshDemands.ForeColor = System.Drawing.Color.White;
            this.btnRefreshDemands.Location = new System.Drawing.Point(820, 160);
            this.btnRefreshDemands.Name = "btnRefreshDemands";
            this.btnRefreshDemands.Size = new System.Drawing.Size(130, 35);
            this.btnRefreshDemands.TabIndex = 11;
            this.btnRefreshDemands.Text = "Refresh";
            this.btnRefreshDemands.UseVisualStyleBackColor = false;
            // 
            // borrowerDemandsDataGridView
            // 
            this.borrowerDemandsDataGridView.AccessibleName = "Equipment demands";
            this.borrowerDemandsDataGridView.AllowUserToAddRows = false;
            this.borrowerDemandsDataGridView.AllowUserToDeleteRows = false;
            this.borrowerDemandsDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.borrowerDemandsDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.borrowerDemandsDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.borrowerDemandsDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.borrowerDemandsDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.borrowerDemandsDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.borrowerDemandsDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.borrowerDemandsDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(6, 0, 2, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.borrowerDemandsDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.borrowerDemandsDataGridView.ColumnHeadersHeight = 40;
            this.borrowerDemandsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(6, 0, 2, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.borrowerDemandsDataGridView.DefaultCellStyle = dataGridViewCellStyle3;
            this.borrowerDemandsDataGridView.EnableHeadersVisualStyles = false;
            this.borrowerDemandsDataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.borrowerDemandsDataGridView.Location = new System.Drawing.Point(20, 208);
            this.borrowerDemandsDataGridView.MultiSelect = false;
            this.borrowerDemandsDataGridView.Name = "borrowerDemandsDataGridView";
            this.borrowerDemandsDataGridView.ReadOnly = true;
            this.borrowerDemandsDataGridView.RowHeadersVisible = false;
            this.borrowerDemandsDataGridView.RowTemplate.Height = 36;
            this.borrowerDemandsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.borrowerDemandsDataGridView.Size = new System.Drawing.Size(930, 234);
            this.borrowerDemandsDataGridView.TabIndex = 12;
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(65)))), ((int)(((byte)(72)))));
            this.btnBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(83)))), ((int)(((byte)(92)))));
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(20, 460);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(172, 42);
            this.btnBack.TabIndex = 13;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            // 
            // btnViewDemandDetails
            // 
            this.btnViewDemandDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewDemandDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.btnViewDemandDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewDemandDetails.FlatAppearance.BorderSize = 0;
            this.btnViewDemandDetails.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            this.btnViewDemandDetails.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(71)))), ((int)(((byte)(125)))));
            this.btnViewDemandDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewDemandDetails.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewDemandDetails.ForeColor = System.Drawing.Color.White;
            this.btnViewDemandDetails.Location = new System.Drawing.Point(586, 460);
            this.btnViewDemandDetails.Name = "btnViewDemandDetails";
            this.btnViewDemandDetails.Size = new System.Drawing.Size(172, 42);
            this.btnViewDemandDetails.TabIndex = 14;
            this.btnViewDemandDetails.Text = "View Details";
            this.btnViewDemandDetails.UseVisualStyleBackColor = false;
            // 
            // btnNewDemand
            // 
            this.btnNewDemand.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNewDemand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.btnNewDemand.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNewDemand.FlatAppearance.BorderSize = 0;
            this.btnNewDemand.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.btnNewDemand.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(91)))), ((int)(((byte)(40)))));
            this.btnNewDemand.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewDemand.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNewDemand.ForeColor = System.Drawing.Color.White;
            this.btnNewDemand.Location = new System.Drawing.Point(778, 460);
            this.btnNewDemand.Name = "btnNewDemand";
            this.btnNewDemand.Size = new System.Drawing.Size(172, 42);
            this.btnNewDemand.TabIndex = 15;
            this.btnNewDemand.Text = "New Demand";
            this.btnNewDemand.UseVisualStyleBackColor = false;
            this.btnNewDemand.Click += new System.EventHandler(this.btnNewDemand_Click);
            // 
            // BorrowerEquipmentDemands
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.ClientSize = new System.Drawing.Size(970, 586);
            this.Controls.Add(this.BorrowerDemandsContentPanel);
            this.Controls.Add(this.BorrowerDemandsHeaderPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BorrowerEquipmentDemands";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetFlow — Equipment Demands";
            this.Load += new System.EventHandler(this.BorrowerEquipmentDemands_Load);
            this.BorrowerDemandsHeaderPanel.ResumeLayout(false);
            this.BorrowerDemandsHeaderPanel.PerformLayout();
            this.BorrowerDemandsContentPanel.ResumeLayout(false);
            this.BorrowerDemandsContentPanel.PerformLayout();
            this.panelTotalDemands.ResumeLayout(false);
            this.panelTotalDemands.PerformLayout();
            this.panelPendingDemands.ResumeLayout(false);
            this.panelPendingDemands.PerformLayout();
            this.panelApprovedDemands.ResumeLayout(false);
            this.panelApprovedDemands.PerformLayout();
            this.panelRejectedDemands.ResumeLayout(false);
            this.panelRejectedDemands.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.borrowerDemandsDataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel BorrowerDemandsHeaderPanel;
        private System.Windows.Forms.Label lblBorrowerDemandsHeaderTitle;
        private System.Windows.Forms.Panel BorrowerDemandsContentPanel;
        private System.Windows.Forms.Label lblBorrowerDemandsDescription;
        private System.Windows.Forms.Panel panelTotalDemands;
        private System.Windows.Forms.Panel panelTotalDemandsColor;
        private System.Windows.Forms.Label lblTotalDemandsTitle;
        private System.Windows.Forms.Label lblTotalDemandsCount;
        private System.Windows.Forms.Panel panelPendingDemands;
        private System.Windows.Forms.Panel panelPendingDemandsColor;
        private System.Windows.Forms.Label lblPendingDemandsTitle;
        private System.Windows.Forms.Label lblPendingDemandsCount;
        private System.Windows.Forms.Panel panelApprovedDemands;
        private System.Windows.Forms.Panel panelApprovedDemandsColor;
        private System.Windows.Forms.Label lblApprovedDemandsTitle;
        private System.Windows.Forms.Label lblApprovedDemandsCount;
        private System.Windows.Forms.Panel panelRejectedDemands;
        private System.Windows.Forms.Panel panelRejectedDemandsColor;
        private System.Windows.Forms.Label lblRejectedDemandsTitle;
        private System.Windows.Forms.Label lblRejectedDemandsCount;
        private System.Windows.Forms.Label lblSearchDemand;
        private System.Windows.Forms.TextBox txtSearchDemand;
        private System.Windows.Forms.Label lblDemandType;
        private System.Windows.Forms.ComboBox cmbDemandType;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbDemandStatus;
        private System.Windows.Forms.Button btnRefreshDemands;
        private System.Windows.Forms.DataGridView borrowerDemandsDataGridView;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnViewDemandDetails;
        private System.Windows.Forms.Button btnNewDemand;
    }
}


