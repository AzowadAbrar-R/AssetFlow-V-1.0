namespace p
{
    partial class MyBorrowedEquipment
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.BorrowedEquipmentHeaderPanel = new System.Windows.Forms.Panel();
            this.lblBorrowedEquipmentHeaderTitle = new System.Windows.Forms.Label();
            this.BorrowedEquipmentContentPanel = new System.Windows.Forms.Panel();
            this.butViewDetails = new System.Windows.Forms.Button();
            this.lblBorrowedEquipmentDescription = new System.Windows.Forms.Label();
            this.panelTotalBorrowed = new System.Windows.Forms.Panel();
            this.panelTotalBorrowedColor = new System.Windows.Forms.Panel();
            this.lblTotalBorrowedTitle = new System.Windows.Forms.Label();
            this.lblTotalBorrowedCount = new System.Windows.Forms.Label();
            this.panelDueSoon = new System.Windows.Forms.Panel();
            this.panelDueSoonColor = new System.Windows.Forms.Panel();
            this.lblDueSoonTitle = new System.Windows.Forms.Label();
            this.lblDueSoonCount = new System.Windows.Forms.Label();
            this.panelOverdue = new System.Windows.Forms.Panel();
            this.panelOverdueColor = new System.Windows.Forms.Panel();
            this.lblOverdueTitle = new System.Windows.Forms.Label();
            this.lblOverdueCount = new System.Windows.Forms.Label();
            this.panelReturnRequested = new System.Windows.Forms.Panel();
            this.panelReturnRequestedColor = new System.Windows.Forms.Panel();
            this.lblReturnRequestedTitle = new System.Windows.Forms.Label();
            this.lblReturnRequestedCount = new System.Windows.Forms.Label();
            this.lblSearchEquipment = new System.Windows.Forms.Label();
            this.txtSearchBorrowedEquipment = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbBorrowedEquipmentStatus = new System.Windows.Forms.ComboBox();
            this.btnRefreshBorrowedEquipment = new System.Windows.Forms.Button();
            this.myBorrowedEquipmentDataGridView = new System.Windows.Forms.DataGridView();
            this.btnRequestReturn = new System.Windows.Forms.Button();
            this.btnReportDamage = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.BorrowedEquipmentHeaderPanel.SuspendLayout();
            this.BorrowedEquipmentContentPanel.SuspendLayout();
            this.panelTotalBorrowed.SuspendLayout();
            this.panelDueSoon.SuspendLayout();
            this.panelOverdue.SuspendLayout();
            this.panelReturnRequested.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.myBorrowedEquipmentDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // BorrowedEquipmentHeaderPanel
            // 
            this.BorrowedEquipmentHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.BorrowedEquipmentHeaderPanel.Controls.Add(this.lblBorrowedEquipmentHeaderTitle);
            this.BorrowedEquipmentHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.BorrowedEquipmentHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.BorrowedEquipmentHeaderPanel.Name = "BorrowedEquipmentHeaderPanel";
            this.BorrowedEquipmentHeaderPanel.Size = new System.Drawing.Size(970, 64);
            this.BorrowedEquipmentHeaderPanel.TabIndex = 0;
            // 
            // lblBorrowedEquipmentHeaderTitle
            // 
            this.lblBorrowedEquipmentHeaderTitle.AutoSize = true;
            this.lblBorrowedEquipmentHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblBorrowedEquipmentHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBorrowedEquipmentHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblBorrowedEquipmentHeaderTitle.Location = new System.Drawing.Point(20, 14);
            this.lblBorrowedEquipmentHeaderTitle.Name = "lblBorrowedEquipmentHeaderTitle";
            this.lblBorrowedEquipmentHeaderTitle.Size = new System.Drawing.Size(282, 31);
            this.lblBorrowedEquipmentHeaderTitle.TabIndex = 0;
            this.lblBorrowedEquipmentHeaderTitle.Text = "My Borrowed Equipment";
            // 
            // BorrowedEquipmentContentPanel
            // 
            this.BorrowedEquipmentContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.BorrowedEquipmentContentPanel.Controls.Add(this.btnBack);
            this.BorrowedEquipmentContentPanel.Controls.Add(this.butViewDetails);
            this.BorrowedEquipmentContentPanel.Controls.Add(this.lblBorrowedEquipmentDescription);
            this.BorrowedEquipmentContentPanel.Controls.Add(this.panelTotalBorrowed);
            this.BorrowedEquipmentContentPanel.Controls.Add(this.panelDueSoon);
            this.BorrowedEquipmentContentPanel.Controls.Add(this.panelOverdue);
            this.BorrowedEquipmentContentPanel.Controls.Add(this.panelReturnRequested);
            this.BorrowedEquipmentContentPanel.Controls.Add(this.lblSearchEquipment);
            this.BorrowedEquipmentContentPanel.Controls.Add(this.txtSearchBorrowedEquipment);
            this.BorrowedEquipmentContentPanel.Controls.Add(this.lblStatus);
            this.BorrowedEquipmentContentPanel.Controls.Add(this.cmbBorrowedEquipmentStatus);
            this.BorrowedEquipmentContentPanel.Controls.Add(this.btnRefreshBorrowedEquipment);
            this.BorrowedEquipmentContentPanel.Controls.Add(this.myBorrowedEquipmentDataGridView);
            this.BorrowedEquipmentContentPanel.Controls.Add(this.btnRequestReturn);
            this.BorrowedEquipmentContentPanel.Controls.Add(this.btnReportDamage);
            this.BorrowedEquipmentContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BorrowedEquipmentContentPanel.Location = new System.Drawing.Point(0, 64);
            this.BorrowedEquipmentContentPanel.Name = "BorrowedEquipmentContentPanel";
            this.BorrowedEquipmentContentPanel.Size = new System.Drawing.Size(970, 522);
            this.BorrowedEquipmentContentPanel.TabIndex = 1;
            // 
            // butViewDetails
            // 
            this.butViewDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.butViewDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.butViewDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.butViewDetails.FlatAppearance.BorderSize = 0;
            this.butViewDetails.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            this.butViewDetails.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(71)))), ((int)(((byte)(125)))));
            this.butViewDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.butViewDetails.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.butViewDetails.ForeColor = System.Drawing.Color.White;
            this.butViewDetails.Location = new System.Drawing.Point(406, 460);
            this.butViewDetails.Name = "butViewDetails";
            this.butViewDetails.Size = new System.Drawing.Size(172, 42);
            this.butViewDetails.TabIndex = 15;
            this.butViewDetails.Text = "View Details";
            this.butViewDetails.UseVisualStyleBackColor = false;
            // 
            // lblBorrowedEquipmentDescription
            // 
            this.lblBorrowedEquipmentDescription.AutoSize = true;
            this.lblBorrowedEquipmentDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblBorrowedEquipmentDescription.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBorrowedEquipmentDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblBorrowedEquipmentDescription.Location = new System.Drawing.Point(20, 9);
            this.lblBorrowedEquipmentDescription.Name = "lblBorrowedEquipmentDescription";
            this.lblBorrowedEquipmentDescription.Size = new System.Drawing.Size(408, 20);
            this.lblBorrowedEquipmentDescription.TabIndex = 0;
            this.lblBorrowedEquipmentDescription.Text = "View your borrowed equipment, due dates and return status.";
            // 
            // panelTotalBorrowed
            // 
            this.panelTotalBorrowed.BackColor = System.Drawing.Color.White;
            this.panelTotalBorrowed.Controls.Add(this.panelTotalBorrowedColor);
            this.panelTotalBorrowed.Controls.Add(this.lblTotalBorrowedTitle);
            this.panelTotalBorrowed.Controls.Add(this.lblTotalBorrowedCount);
            this.panelTotalBorrowed.Location = new System.Drawing.Point(20, 40);
            this.panelTotalBorrowed.Name = "panelTotalBorrowed";
            this.panelTotalBorrowed.Size = new System.Drawing.Size(222, 85);
            this.panelTotalBorrowed.TabIndex = 1;
            // 
            // panelTotalBorrowedColor
            // 
            this.panelTotalBorrowedColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.panelTotalBorrowedColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelTotalBorrowedColor.Location = new System.Drawing.Point(0, 0);
            this.panelTotalBorrowedColor.Name = "panelTotalBorrowedColor";
            this.panelTotalBorrowedColor.Size = new System.Drawing.Size(5, 85);
            this.panelTotalBorrowedColor.TabIndex = 0;
            // 
            // lblTotalBorrowedTitle
            // 
            this.lblTotalBorrowedTitle.AutoSize = true;
            this.lblTotalBorrowedTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalBorrowedTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalBorrowedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblTotalBorrowedTitle.Location = new System.Drawing.Point(15, 8);
            this.lblTotalBorrowedTitle.Name = "lblTotalBorrowedTitle";
            this.lblTotalBorrowedTitle.Size = new System.Drawing.Size(111, 20);
            this.lblTotalBorrowedTitle.TabIndex = 1;
            this.lblTotalBorrowedTitle.Text = "Total Borrowed";
            // 
            // lblTotalBorrowedCount
            // 
            this.lblTotalBorrowedCount.AutoSize = true;
            this.lblTotalBorrowedCount.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalBorrowedCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalBorrowedCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblTotalBorrowedCount.Location = new System.Drawing.Point(14, 30);
            this.lblTotalBorrowedCount.Name = "lblTotalBorrowedCount";
            this.lblTotalBorrowedCount.Size = new System.Drawing.Size(40, 47);
            this.lblTotalBorrowedCount.TabIndex = 2;
            this.lblTotalBorrowedCount.Text = "0";
            // 
            // panelDueSoon
            // 
            this.panelDueSoon.BackColor = System.Drawing.Color.White;
            this.panelDueSoon.Controls.Add(this.panelDueSoonColor);
            this.panelDueSoon.Controls.Add(this.lblDueSoonTitle);
            this.panelDueSoon.Controls.Add(this.lblDueSoonCount);
            this.panelDueSoon.Location = new System.Drawing.Point(256, 40);
            this.panelDueSoon.Name = "panelDueSoon";
            this.panelDueSoon.Size = new System.Drawing.Size(222, 85);
            this.panelDueSoon.TabIndex = 2;
            // 
            // panelDueSoonColor
            // 
            this.panelDueSoonColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.panelDueSoonColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelDueSoonColor.Location = new System.Drawing.Point(0, 0);
            this.panelDueSoonColor.Name = "panelDueSoonColor";
            this.panelDueSoonColor.Size = new System.Drawing.Size(5, 85);
            this.panelDueSoonColor.TabIndex = 0;
            // 
            // lblDueSoonTitle
            // 
            this.lblDueSoonTitle.AutoSize = true;
            this.lblDueSoonTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblDueSoonTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDueSoonTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblDueSoonTitle.Location = new System.Drawing.Point(15, 8);
            this.lblDueSoonTitle.Name = "lblDueSoonTitle";
            this.lblDueSoonTitle.Size = new System.Drawing.Size(74, 20);
            this.lblDueSoonTitle.TabIndex = 1;
            this.lblDueSoonTitle.Text = "Due Soon";
            // 
            // lblDueSoonCount
            // 
            this.lblDueSoonCount.AutoSize = true;
            this.lblDueSoonCount.BackColor = System.Drawing.Color.Transparent;
            this.lblDueSoonCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDueSoonCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblDueSoonCount.Location = new System.Drawing.Point(14, 30);
            this.lblDueSoonCount.Name = "lblDueSoonCount";
            this.lblDueSoonCount.Size = new System.Drawing.Size(40, 47);
            this.lblDueSoonCount.TabIndex = 2;
            this.lblDueSoonCount.Text = "0";
            // 
            // panelOverdue
            // 
            this.panelOverdue.BackColor = System.Drawing.Color.White;
            this.panelOverdue.Controls.Add(this.panelOverdueColor);
            this.panelOverdue.Controls.Add(this.lblOverdueTitle);
            this.panelOverdue.Controls.Add(this.lblOverdueCount);
            this.panelOverdue.Location = new System.Drawing.Point(492, 40);
            this.panelOverdue.Name = "panelOverdue";
            this.panelOverdue.Size = new System.Drawing.Size(222, 85);
            this.panelOverdue.TabIndex = 3;
            // 
            // panelOverdueColor
            // 
            this.panelOverdueColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(35)))), ((int)(((byte)(24)))));
            this.panelOverdueColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelOverdueColor.Location = new System.Drawing.Point(0, 0);
            this.panelOverdueColor.Name = "panelOverdueColor";
            this.panelOverdueColor.Size = new System.Drawing.Size(5, 85);
            this.panelOverdueColor.TabIndex = 0;
            // 
            // lblOverdueTitle
            // 
            this.lblOverdueTitle.AutoSize = true;
            this.lblOverdueTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblOverdueTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOverdueTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblOverdueTitle.Location = new System.Drawing.Point(15, 8);
            this.lblOverdueTitle.Name = "lblOverdueTitle";
            this.lblOverdueTitle.Size = new System.Drawing.Size(141, 20);
            this.lblOverdueTitle.TabIndex = 1;
            this.lblOverdueTitle.Text = "Overdue Equipment";
            // 
            // lblOverdueCount
            // 
            this.lblOverdueCount.AutoSize = true;
            this.lblOverdueCount.BackColor = System.Drawing.Color.Transparent;
            this.lblOverdueCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOverdueCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblOverdueCount.Location = new System.Drawing.Point(14, 30);
            this.lblOverdueCount.Name = "lblOverdueCount";
            this.lblOverdueCount.Size = new System.Drawing.Size(40, 47);
            this.lblOverdueCount.TabIndex = 2;
            this.lblOverdueCount.Text = "0";
            // 
            // panelReturnRequested
            // 
            this.panelReturnRequested.BackColor = System.Drawing.Color.White;
            this.panelReturnRequested.Controls.Add(this.panelReturnRequestedColor);
            this.panelReturnRequested.Controls.Add(this.lblReturnRequestedTitle);
            this.panelReturnRequested.Controls.Add(this.lblReturnRequestedCount);
            this.panelReturnRequested.Location = new System.Drawing.Point(728, 40);
            this.panelReturnRequested.Name = "panelReturnRequested";
            this.panelReturnRequested.Size = new System.Drawing.Size(222, 85);
            this.panelReturnRequested.TabIndex = 4;
            // 
            // panelReturnRequestedColor
            // 
            this.panelReturnRequestedColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(50)))), ((int)(((byte)(149)))));
            this.panelReturnRequestedColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelReturnRequestedColor.Location = new System.Drawing.Point(0, 0);
            this.panelReturnRequestedColor.Name = "panelReturnRequestedColor";
            this.panelReturnRequestedColor.Size = new System.Drawing.Size(5, 85);
            this.panelReturnRequestedColor.TabIndex = 0;
            // 
            // lblReturnRequestedTitle
            // 
            this.lblReturnRequestedTitle.AutoSize = true;
            this.lblReturnRequestedTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblReturnRequestedTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReturnRequestedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblReturnRequestedTitle.Location = new System.Drawing.Point(15, 8);
            this.lblReturnRequestedTitle.Name = "lblReturnRequestedTitle";
            this.lblReturnRequestedTitle.Size = new System.Drawing.Size(126, 20);
            this.lblReturnRequestedTitle.TabIndex = 1;
            this.lblReturnRequestedTitle.Text = "Return Requested";
            // 
            // lblReturnRequestedCount
            // 
            this.lblReturnRequestedCount.AutoSize = true;
            this.lblReturnRequestedCount.BackColor = System.Drawing.Color.Transparent;
            this.lblReturnRequestedCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReturnRequestedCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblReturnRequestedCount.Location = new System.Drawing.Point(14, 30);
            this.lblReturnRequestedCount.Name = "lblReturnRequestedCount";
            this.lblReturnRequestedCount.Size = new System.Drawing.Size(40, 47);
            this.lblReturnRequestedCount.TabIndex = 2;
            this.lblReturnRequestedCount.Text = "0";
            // 
            // lblSearchEquipment
            // 
            this.lblSearchEquipment.AutoSize = true;
            this.lblSearchEquipment.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchEquipment.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchEquipment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblSearchEquipment.Location = new System.Drawing.Point(20, 137);
            this.lblSearchEquipment.Name = "lblSearchEquipment";
            this.lblSearchEquipment.Size = new System.Drawing.Size(135, 20);
            this.lblSearchEquipment.TabIndex = 5;
            this.lblSearchEquipment.Text = "Search Equipment";
            // 
            // txtSearchBorrowedEquipment
            // 
            this.txtSearchBorrowedEquipment.AccessibleName = "Search by asset ID, equipment name or model";
            this.txtSearchBorrowedEquipment.BackColor = System.Drawing.Color.White;
            this.txtSearchBorrowedEquipment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchBorrowedEquipment.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchBorrowedEquipment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtSearchBorrowedEquipment.Location = new System.Drawing.Point(20, 163);
            this.txtSearchBorrowedEquipment.Name = "txtSearchBorrowedEquipment";
            this.txtSearchBorrowedEquipment.Size = new System.Drawing.Size(300, 27);
            this.txtSearchBorrowedEquipment.TabIndex = 6;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblStatus.Location = new System.Drawing.Point(340, 137);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(53, 20);
            this.lblStatus.TabIndex = 7;
            this.lblStatus.Text = "Status";
            // 
            // cmbBorrowedEquipmentStatus
            // 
            this.cmbBorrowedEquipmentStatus.AccessibleName = "Status";
            this.cmbBorrowedEquipmentStatus.BackColor = System.Drawing.Color.White;
            this.cmbBorrowedEquipmentStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBorrowedEquipmentStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbBorrowedEquipmentStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbBorrowedEquipmentStatus.FormattingEnabled = true;
            this.cmbBorrowedEquipmentStatus.Items.AddRange(new object[] {
            "All Status",
            "Issued",
            "Return Requested",
            "Overdue"});
            this.cmbBorrowedEquipmentStatus.Location = new System.Drawing.Point(340, 163);
            this.cmbBorrowedEquipmentStatus.Name = "cmbBorrowedEquipmentStatus";
            this.cmbBorrowedEquipmentStatus.Size = new System.Drawing.Size(220, 28);
            this.cmbBorrowedEquipmentStatus.TabIndex = 8;
            // 
            // btnRefreshBorrowedEquipment
            // 
            this.btnRefreshBorrowedEquipment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshBorrowedEquipment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.btnRefreshBorrowedEquipment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshBorrowedEquipment.FlatAppearance.BorderSize = 0;
            this.btnRefreshBorrowedEquipment.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            this.btnRefreshBorrowedEquipment.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(71)))), ((int)(((byte)(125)))));
            this.btnRefreshBorrowedEquipment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshBorrowedEquipment.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshBorrowedEquipment.ForeColor = System.Drawing.Color.White;
            this.btnRefreshBorrowedEquipment.Location = new System.Drawing.Point(820, 160);
            this.btnRefreshBorrowedEquipment.Name = "btnRefreshBorrowedEquipment";
            this.btnRefreshBorrowedEquipment.Size = new System.Drawing.Size(130, 35);
            this.btnRefreshBorrowedEquipment.TabIndex = 9;
            this.btnRefreshBorrowedEquipment.Text = "Refresh";
            this.btnRefreshBorrowedEquipment.UseVisualStyleBackColor = false;
            // 
            // myBorrowedEquipmentDataGridView
            // 
            this.myBorrowedEquipmentDataGridView.AccessibleName = "My borrowed equipment";
            this.myBorrowedEquipmentDataGridView.AllowUserToAddRows = false;
            this.myBorrowedEquipmentDataGridView.AllowUserToDeleteRows = false;
            this.myBorrowedEquipmentDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.myBorrowedEquipmentDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.myBorrowedEquipmentDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.myBorrowedEquipmentDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.myBorrowedEquipmentDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.myBorrowedEquipmentDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.myBorrowedEquipmentDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.myBorrowedEquipmentDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(6, 0, 2, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.myBorrowedEquipmentDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.myBorrowedEquipmentDataGridView.ColumnHeadersHeight = 40;
            this.myBorrowedEquipmentDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(6, 0, 2, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.myBorrowedEquipmentDataGridView.DefaultCellStyle = dataGridViewCellStyle3;
            this.myBorrowedEquipmentDataGridView.EnableHeadersVisualStyles = false;
            this.myBorrowedEquipmentDataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.myBorrowedEquipmentDataGridView.Location = new System.Drawing.Point(20, 208);
            this.myBorrowedEquipmentDataGridView.MultiSelect = false;
            this.myBorrowedEquipmentDataGridView.Name = "myBorrowedEquipmentDataGridView";
            this.myBorrowedEquipmentDataGridView.ReadOnly = true;
            this.myBorrowedEquipmentDataGridView.RowHeadersVisible = false;
            this.myBorrowedEquipmentDataGridView.RowTemplate.Height = 36;
            this.myBorrowedEquipmentDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.myBorrowedEquipmentDataGridView.Size = new System.Drawing.Size(930, 234);
            this.myBorrowedEquipmentDataGridView.TabIndex = 10;
            // 
            // btnRequestReturn
            // 
            this.btnRequestReturn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRequestReturn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(69)))));
            this.btnRequestReturn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRequestReturn.Enabled = false;
            this.btnRequestReturn.FlatAppearance.BorderSize = 0;
            this.btnRequestReturn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(66)))), ((int)(((byte)(42)))));
            this.btnRequestReturn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(85)))), ((int)(((byte)(54)))));
            this.btnRequestReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRequestReturn.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRequestReturn.ForeColor = System.Drawing.Color.White;
            this.btnRequestReturn.Location = new System.Drawing.Point(592, 460);
            this.btnRequestReturn.Name = "btnRequestReturn";
            this.btnRequestReturn.Size = new System.Drawing.Size(172, 42);
            this.btnRequestReturn.TabIndex = 13;
            this.btnRequestReturn.Text = "Request Return";
            this.btnRequestReturn.UseVisualStyleBackColor = false;
            // 
            // btnReportDamage
            // 
            this.btnReportDamage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReportDamage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(35)))), ((int)(((byte)(24)))));
            this.btnReportDamage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReportDamage.Enabled = false;
            this.btnReportDamage.FlatAppearance.BorderSize = 0;
            this.btnReportDamage.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(116)))), ((int)(((byte)(21)))), ((int)(((byte)(15)))));
            this.btnReportDamage.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.btnReportDamage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReportDamage.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReportDamage.ForeColor = System.Drawing.Color.White;
            this.btnReportDamage.Location = new System.Drawing.Point(778, 460);
            this.btnReportDamage.Name = "btnReportDamage";
            this.btnReportDamage.Size = new System.Drawing.Size(172, 42);
            this.btnReportDamage.TabIndex = 14;
            this.btnReportDamage.Text = "Report Damage";
            this.btnReportDamage.UseVisualStyleBackColor = false;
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
            this.btnBack.TabIndex = 16;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            // 
            // MyBorrowedEquipment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.ClientSize = new System.Drawing.Size(970, 586);
            this.Controls.Add(this.BorrowedEquipmentContentPanel);
            this.Controls.Add(this.BorrowedEquipmentHeaderPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MyBorrowedEquipment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetFlow — My Borrowed Equipment";
            this.Load += new System.EventHandler(this.MyBorrowedEquipment_Load);
            this.BorrowedEquipmentHeaderPanel.ResumeLayout(false);
            this.BorrowedEquipmentHeaderPanel.PerformLayout();
            this.BorrowedEquipmentContentPanel.ResumeLayout(false);
            this.BorrowedEquipmentContentPanel.PerformLayout();
            this.panelTotalBorrowed.ResumeLayout(false);
            this.panelTotalBorrowed.PerformLayout();
            this.panelDueSoon.ResumeLayout(false);
            this.panelDueSoon.PerformLayout();
            this.panelOverdue.ResumeLayout(false);
            this.panelOverdue.PerformLayout();
            this.panelReturnRequested.ResumeLayout(false);
            this.panelReturnRequested.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.myBorrowedEquipmentDataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel BorrowedEquipmentHeaderPanel;
        private System.Windows.Forms.Label lblBorrowedEquipmentHeaderTitle;
        private System.Windows.Forms.Panel BorrowedEquipmentContentPanel;
        private System.Windows.Forms.Label lblBorrowedEquipmentDescription;
        private System.Windows.Forms.Panel panelTotalBorrowed;
        private System.Windows.Forms.Panel panelTotalBorrowedColor;
        private System.Windows.Forms.Label lblTotalBorrowedTitle;
        private System.Windows.Forms.Label lblTotalBorrowedCount;
        private System.Windows.Forms.Panel panelDueSoon;
        private System.Windows.Forms.Panel panelDueSoonColor;
        private System.Windows.Forms.Label lblDueSoonTitle;
        private System.Windows.Forms.Label lblDueSoonCount;
        private System.Windows.Forms.Panel panelOverdue;
        private System.Windows.Forms.Panel panelOverdueColor;
        private System.Windows.Forms.Label lblOverdueTitle;
        private System.Windows.Forms.Label lblOverdueCount;
        private System.Windows.Forms.Panel panelReturnRequested;
        private System.Windows.Forms.Panel panelReturnRequestedColor;
        private System.Windows.Forms.Label lblReturnRequestedTitle;
        private System.Windows.Forms.Label lblReturnRequestedCount;
        private System.Windows.Forms.Label lblSearchEquipment;
        private System.Windows.Forms.TextBox txtSearchBorrowedEquipment;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbBorrowedEquipmentStatus;
        private System.Windows.Forms.Button btnRefreshBorrowedEquipment;
        private System.Windows.Forms.DataGridView myBorrowedEquipmentDataGridView;
        private System.Windows.Forms.Button btnRequestReturn;
        private System.Windows.Forms.Button btnReportDamage;
        private System.Windows.Forms.Button butViewDetails;
        private System.Windows.Forms.Button btnBack;
    }
}
