namespace p
{
    partial class IssueEquipment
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
            this.IssueEquipmentHeaderPanel = new System.Windows.Forms.Panel();
            this.lblIssueEquipmentHeaderTitle = new System.Windows.Forms.Label();
            this.IssueEquipmentContentPanel = new System.Windows.Forms.Panel();
            this.lblIssueEquipmentDescription = new System.Windows.Forms.Label();
            this.panelReadyToIssue = new System.Windows.Forms.Panel();
            this.panelReadyToIssueColor = new System.Windows.Forms.Panel();
            this.lblReadyToIssueTitle = new System.Windows.Forms.Label();
            this.lblReadyToIssueCount = new System.Windows.Forms.Label();
            this.panelIssuedToday = new System.Windows.Forms.Panel();
            this.panelIssuedTodayColor = new System.Windows.Forms.Panel();
            this.lblIssuedTodayTitle = new System.Windows.Forms.Label();
            this.lblIssuedTodayCount = new System.Windows.Forms.Label();
            this.panelCurrentlyIssued = new System.Windows.Forms.Panel();
            this.panelCurrentlyIssuedColor = new System.Windows.Forms.Panel();
            this.lblCurrentlyIssuedTitle = new System.Windows.Forms.Label();
            this.lblCurrentlyIssuedCount = new System.Windows.Forms.Label();
            this.lblSearchIssueRecord = new System.Windows.Forms.Label();
            this.txtSearchIssueRecord = new System.Windows.Forms.TextBox();
            this.lblIssueStatus = new System.Windows.Forms.Label();
            this.cmbIssueStatus = new System.Windows.Forms.ComboBox();
            this.btnRefreshIssue = new System.Windows.Forms.Button();
            this.panelIssueTableCard = new System.Windows.Forms.Panel();
            this.issueEquipmentDataGridView = new System.Windows.Forms.DataGridView();
            this.colRequestID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBorrowerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAssetID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEquipmentName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCollectionDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFinalDueDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIssueStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnViewIssueDetails = new System.Windows.Forms.Button();
            this.btnIssueSelected = new System.Windows.Forms.Button();
            this.IssueEquipmentHeaderPanel.SuspendLayout();
            this.IssueEquipmentContentPanel.SuspendLayout();
            this.panelReadyToIssue.SuspendLayout();
            this.panelIssuedToday.SuspendLayout();
            this.panelCurrentlyIssued.SuspendLayout();
            this.panelIssueTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.issueEquipmentDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // IssueEquipmentHeaderPanel
            // 
            this.IssueEquipmentHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.IssueEquipmentHeaderPanel.Controls.Add(this.lblIssueEquipmentHeaderTitle);
            this.IssueEquipmentHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.IssueEquipmentHeaderPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IssueEquipmentHeaderPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.IssueEquipmentHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.IssueEquipmentHeaderPanel.Name = "IssueEquipmentHeaderPanel";
            this.IssueEquipmentHeaderPanel.Size = new System.Drawing.Size(970, 58);
            this.IssueEquipmentHeaderPanel.TabIndex = 0;
            // 
            // lblIssueEquipmentHeaderTitle
            // 
            this.lblIssueEquipmentHeaderTitle.AutoSize = true;
            this.lblIssueEquipmentHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblIssueEquipmentHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIssueEquipmentHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblIssueEquipmentHeaderTitle.Location = new System.Drawing.Point(20, 12);
            this.lblIssueEquipmentHeaderTitle.Name = "lblIssueEquipmentHeaderTitle";
            this.lblIssueEquipmentHeaderTitle.Size = new System.Drawing.Size(184, 30);
            this.lblIssueEquipmentHeaderTitle.TabIndex = 0;
            this.lblIssueEquipmentHeaderTitle.Text = "Issue Equipment";
            this.lblIssueEquipmentHeaderTitle.UseMnemonic = false;
            // 
            // IssueEquipmentContentPanel
            // 
            this.IssueEquipmentContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.IssueEquipmentContentPanel.Controls.Add(this.lblIssueEquipmentDescription);
            this.IssueEquipmentContentPanel.Controls.Add(this.panelReadyToIssue);
            this.IssueEquipmentContentPanel.Controls.Add(this.panelIssuedToday);
            this.IssueEquipmentContentPanel.Controls.Add(this.panelCurrentlyIssued);
            this.IssueEquipmentContentPanel.Controls.Add(this.lblSearchIssueRecord);
            this.IssueEquipmentContentPanel.Controls.Add(this.txtSearchIssueRecord);
            this.IssueEquipmentContentPanel.Controls.Add(this.lblIssueStatus);
            this.IssueEquipmentContentPanel.Controls.Add(this.cmbIssueStatus);
            this.IssueEquipmentContentPanel.Controls.Add(this.btnRefreshIssue);
            this.IssueEquipmentContentPanel.Controls.Add(this.panelIssueTableCard);
            this.IssueEquipmentContentPanel.Controls.Add(this.btnBack);
            this.IssueEquipmentContentPanel.Controls.Add(this.btnViewIssueDetails);
            this.IssueEquipmentContentPanel.Controls.Add(this.btnIssueSelected);
            this.IssueEquipmentContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.IssueEquipmentContentPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IssueEquipmentContentPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.IssueEquipmentContentPanel.Location = new System.Drawing.Point(0, 58);
            this.IssueEquipmentContentPanel.Name = "IssueEquipmentContentPanel";
            this.IssueEquipmentContentPanel.Size = new System.Drawing.Size(970, 528);
            this.IssueEquipmentContentPanel.TabIndex = 1;
            // 
            // lblIssueEquipmentDescription
            // 
            this.lblIssueEquipmentDescription.AutoSize = true;
            this.lblIssueEquipmentDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblIssueEquipmentDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIssueEquipmentDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblIssueEquipmentDescription.Location = new System.Drawing.Point(18, 10);
            this.lblIssueEquipmentDescription.Name = "lblIssueEquipmentDescription";
            this.lblIssueEquipmentDescription.Size = new System.Drawing.Size(330, 15);
            this.lblIssueEquipmentDescription.TabIndex = 0;
            this.lblIssueEquipmentDescription.Text = "Verify reserved equipment and record handover to borrowers.";
            this.lblIssueEquipmentDescription.UseMnemonic = false;
            // 
            // panelReadyToIssue
            // 
            this.panelReadyToIssue.BackColor = System.Drawing.Color.White;
            this.panelReadyToIssue.Controls.Add(this.panelReadyToIssueColor);
            this.panelReadyToIssue.Controls.Add(this.lblReadyToIssueTitle);
            this.panelReadyToIssue.Controls.Add(this.lblReadyToIssueCount);
            this.panelReadyToIssue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelReadyToIssue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelReadyToIssue.Location = new System.Drawing.Point(14, 38);
            this.panelReadyToIssue.Name = "panelReadyToIssue";
            this.panelReadyToIssue.Size = new System.Drawing.Size(300, 68);
            this.panelReadyToIssue.TabIndex = 1;
            // 
            // panelReadyToIssueColor
            // 
            this.panelReadyToIssueColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.panelReadyToIssueColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelReadyToIssueColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelReadyToIssueColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelReadyToIssueColor.Location = new System.Drawing.Point(0, 0);
            this.panelReadyToIssueColor.Name = "panelReadyToIssueColor";
            this.panelReadyToIssueColor.Size = new System.Drawing.Size(5, 68);
            this.panelReadyToIssueColor.TabIndex = 0;
            // 
            // lblReadyToIssueTitle
            // 
            this.lblReadyToIssueTitle.AutoSize = true;
            this.lblReadyToIssueTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblReadyToIssueTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReadyToIssueTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblReadyToIssueTitle.Location = new System.Drawing.Point(18, 8);
            this.lblReadyToIssueTitle.Name = "lblReadyToIssueTitle";
            this.lblReadyToIssueTitle.Size = new System.Drawing.Size(98, 19);
            this.lblReadyToIssueTitle.TabIndex = 1;
            this.lblReadyToIssueTitle.Text = "Ready to Issue";
            this.lblReadyToIssueTitle.UseMnemonic = false;
            // 
            // lblReadyToIssueCount
            // 
            this.lblReadyToIssueCount.AutoSize = true;
            this.lblReadyToIssueCount.BackColor = System.Drawing.Color.Transparent;
            this.lblReadyToIssueCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReadyToIssueCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblReadyToIssueCount.Location = new System.Drawing.Point(18, 25);
            this.lblReadyToIssueCount.Name = "lblReadyToIssueCount";
            this.lblReadyToIssueCount.Size = new System.Drawing.Size(35, 41);
            this.lblReadyToIssueCount.TabIndex = 2;
            this.lblReadyToIssueCount.Text = "0";
            this.lblReadyToIssueCount.UseMnemonic = false;
            // 
            // panelIssuedToday
            // 
            this.panelIssuedToday.BackColor = System.Drawing.Color.White;
            this.panelIssuedToday.Controls.Add(this.panelIssuedTodayColor);
            this.panelIssuedToday.Controls.Add(this.lblIssuedTodayTitle);
            this.panelIssuedToday.Controls.Add(this.lblIssuedTodayCount);
            this.panelIssuedToday.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelIssuedToday.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelIssuedToday.Location = new System.Drawing.Point(335, 38);
            this.panelIssuedToday.Name = "panelIssuedToday";
            this.panelIssuedToday.Size = new System.Drawing.Size(300, 68);
            this.panelIssuedToday.TabIndex = 2;
            // 
            // panelIssuedTodayColor
            // 
            this.panelIssuedTodayColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(69)))));
            this.panelIssuedTodayColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelIssuedTodayColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelIssuedTodayColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelIssuedTodayColor.Location = new System.Drawing.Point(0, 0);
            this.panelIssuedTodayColor.Name = "panelIssuedTodayColor";
            this.panelIssuedTodayColor.Size = new System.Drawing.Size(5, 68);
            this.panelIssuedTodayColor.TabIndex = 0;
            // 
            // lblIssuedTodayTitle
            // 
            this.lblIssuedTodayTitle.AutoSize = true;
            this.lblIssuedTodayTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblIssuedTodayTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIssuedTodayTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblIssuedTodayTitle.Location = new System.Drawing.Point(18, 8);
            this.lblIssuedTodayTitle.Name = "lblIssuedTodayTitle";
            this.lblIssuedTodayTitle.Size = new System.Drawing.Size(88, 19);
            this.lblIssuedTodayTitle.TabIndex = 1;
            this.lblIssuedTodayTitle.Text = "Issued Today";
            this.lblIssuedTodayTitle.UseMnemonic = false;
            // 
            // lblIssuedTodayCount
            // 
            this.lblIssuedTodayCount.AutoSize = true;
            this.lblIssuedTodayCount.BackColor = System.Drawing.Color.Transparent;
            this.lblIssuedTodayCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIssuedTodayCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblIssuedTodayCount.Location = new System.Drawing.Point(18, 25);
            this.lblIssuedTodayCount.Name = "lblIssuedTodayCount";
            this.lblIssuedTodayCount.Size = new System.Drawing.Size(35, 41);
            this.lblIssuedTodayCount.TabIndex = 2;
            this.lblIssuedTodayCount.Text = "0";
            this.lblIssuedTodayCount.UseMnemonic = false;
            // 
            // panelCurrentlyIssued
            // 
            this.panelCurrentlyIssued.BackColor = System.Drawing.Color.White;
            this.panelCurrentlyIssued.Controls.Add(this.panelCurrentlyIssuedColor);
            this.panelCurrentlyIssued.Controls.Add(this.lblCurrentlyIssuedTitle);
            this.panelCurrentlyIssued.Controls.Add(this.lblCurrentlyIssuedCount);
            this.panelCurrentlyIssued.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelCurrentlyIssued.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelCurrentlyIssued.Location = new System.Drawing.Point(656, 38);
            this.panelCurrentlyIssued.Name = "panelCurrentlyIssued";
            this.panelCurrentlyIssued.Size = new System.Drawing.Size(300, 68);
            this.panelCurrentlyIssued.TabIndex = 3;
            // 
            // panelCurrentlyIssuedColor
            // 
            this.panelCurrentlyIssuedColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.panelCurrentlyIssuedColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelCurrentlyIssuedColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelCurrentlyIssuedColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelCurrentlyIssuedColor.Location = new System.Drawing.Point(0, 0);
            this.panelCurrentlyIssuedColor.Name = "panelCurrentlyIssuedColor";
            this.panelCurrentlyIssuedColor.Size = new System.Drawing.Size(5, 68);
            this.panelCurrentlyIssuedColor.TabIndex = 0;
            // 
            // lblCurrentlyIssuedTitle
            // 
            this.lblCurrentlyIssuedTitle.AutoSize = true;
            this.lblCurrentlyIssuedTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblCurrentlyIssuedTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentlyIssuedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblCurrentlyIssuedTitle.Location = new System.Drawing.Point(18, 8);
            this.lblCurrentlyIssuedTitle.Name = "lblCurrentlyIssuedTitle";
            this.lblCurrentlyIssuedTitle.Size = new System.Drawing.Size(109, 19);
            this.lblCurrentlyIssuedTitle.TabIndex = 1;
            this.lblCurrentlyIssuedTitle.Text = "Currently Issued";
            this.lblCurrentlyIssuedTitle.UseMnemonic = false;
            // 
            // lblCurrentlyIssuedCount
            // 
            this.lblCurrentlyIssuedCount.AutoSize = true;
            this.lblCurrentlyIssuedCount.BackColor = System.Drawing.Color.Transparent;
            this.lblCurrentlyIssuedCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentlyIssuedCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblCurrentlyIssuedCount.Location = new System.Drawing.Point(18, 25);
            this.lblCurrentlyIssuedCount.Name = "lblCurrentlyIssuedCount";
            this.lblCurrentlyIssuedCount.Size = new System.Drawing.Size(35, 41);
            this.lblCurrentlyIssuedCount.TabIndex = 2;
            this.lblCurrentlyIssuedCount.Text = "0";
            this.lblCurrentlyIssuedCount.UseMnemonic = false;
            // 
            // lblSearchIssueRecord
            // 
            this.lblSearchIssueRecord.AutoSize = true;
            this.lblSearchIssueRecord.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchIssueRecord.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchIssueRecord.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblSearchIssueRecord.Location = new System.Drawing.Point(14, 119);
            this.lblSearchIssueRecord.Name = "lblSearchIssueRecord";
            this.lblSearchIssueRecord.Size = new System.Drawing.Size(119, 15);
            this.lblSearchIssueRecord.TabIndex = 4;
            this.lblSearchIssueRecord.Text = "Search Issue Record";
            this.lblSearchIssueRecord.UseMnemonic = false;
            // 
            // txtSearchIssueRecord
            // 
            this.txtSearchIssueRecord.AccessibleName = "Search by request ID, borrower name, asset ID or equipment name";
            this.txtSearchIssueRecord.BackColor = System.Drawing.Color.White;
            this.txtSearchIssueRecord.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchIssueRecord.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchIssueRecord.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtSearchIssueRecord.Location = new System.Drawing.Point(14, 138);
            this.txtSearchIssueRecord.Name = "txtSearchIssueRecord";
            this.txtSearchIssueRecord.Size = new System.Drawing.Size(365, 23);
            this.txtSearchIssueRecord.TabIndex = 5;
            // 
            // lblIssueStatus
            // 
            this.lblIssueStatus.AutoSize = true;
            this.lblIssueStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblIssueStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIssueStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblIssueStatus.Location = new System.Drawing.Point(405, 119);
            this.lblIssueStatus.Name = "lblIssueStatus";
            this.lblIssueStatus.Size = new System.Drawing.Size(42, 15);
            this.lblIssueStatus.TabIndex = 6;
            this.lblIssueStatus.Text = "Status";
            this.lblIssueStatus.UseMnemonic = false;
            // 
            // cmbIssueStatus
            // 
            this.cmbIssueStatus.AccessibleName = "Status";
            this.cmbIssueStatus.BackColor = System.Drawing.Color.White;
            this.cmbIssueStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIssueStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbIssueStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbIssueStatus.FormattingEnabled = true;
            this.cmbIssueStatus.Items.AddRange(new object[] {
            "All Status",
            "Reserved",
            "Issued"});
            this.cmbIssueStatus.Location = new System.Drawing.Point(405, 138);
            this.cmbIssueStatus.Name = "cmbIssueStatus";
            this.cmbIssueStatus.Size = new System.Drawing.Size(240, 23);
            this.cmbIssueStatus.TabIndex = 7;
            // 
            // btnRefreshIssue
            // 
            this.btnRefreshIssue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshIssue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.btnRefreshIssue.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshIssue.FlatAppearance.BorderSize = 0;
            this.btnRefreshIssue.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            this.btnRefreshIssue.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(71)))), ((int)(((byte)(125)))));
            this.btnRefreshIssue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshIssue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshIssue.ForeColor = System.Drawing.Color.White;
            this.btnRefreshIssue.Location = new System.Drawing.Point(826, 138);
            this.btnRefreshIssue.Name = "btnRefreshIssue";
            this.btnRefreshIssue.Size = new System.Drawing.Size(130, 32);
            this.btnRefreshIssue.TabIndex = 8;
            this.btnRefreshIssue.Text = "Refresh";
            this.btnRefreshIssue.UseVisualStyleBackColor = false;
            // 
            // panelIssueTableCard
            // 
            this.panelIssueTableCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelIssueTableCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.panelIssueTableCard.Controls.Add(this.issueEquipmentDataGridView);
            this.panelIssueTableCard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelIssueTableCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelIssueTableCard.Location = new System.Drawing.Point(14, 179);
            this.panelIssueTableCard.Name = "panelIssueTableCard";
            this.panelIssueTableCard.Size = new System.Drawing.Size(942, 255);
            this.panelIssueTableCard.TabIndex = 9;
            // 
            // issueEquipmentDataGridView
            // 
            this.issueEquipmentDataGridView.AccessibleName = "Issue records";
            this.issueEquipmentDataGridView.AllowUserToAddRows = false;
            this.issueEquipmentDataGridView.AllowUserToDeleteRows = false;
            this.issueEquipmentDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.issueEquipmentDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.issueEquipmentDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.issueEquipmentDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.issueEquipmentDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.issueEquipmentDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.issueEquipmentDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(6, 0, 3, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.issueEquipmentDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.issueEquipmentDataGridView.ColumnHeadersHeight = 36;
            this.issueEquipmentDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.issueEquipmentDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRequestID,
            this.colBorrowerName,
            this.colAssetID,
            this.colEquipmentName,
            this.colCollectionDate,
            this.colFinalDueDate,
            this.colIssueStatus});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(6, 0, 3, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.issueEquipmentDataGridView.DefaultCellStyle = dataGridViewCellStyle3;
            this.issueEquipmentDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.issueEquipmentDataGridView.EnableHeadersVisualStyles = false;
            this.issueEquipmentDataGridView.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.issueEquipmentDataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.issueEquipmentDataGridView.Location = new System.Drawing.Point(0, 0);
            this.issueEquipmentDataGridView.MultiSelect = false;
            this.issueEquipmentDataGridView.Name = "issueEquipmentDataGridView";
            this.issueEquipmentDataGridView.ReadOnly = true;
            this.issueEquipmentDataGridView.RowHeadersVisible = false;
            this.issueEquipmentDataGridView.RowTemplate.Height = 32;
            this.issueEquipmentDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.issueEquipmentDataGridView.Size = new System.Drawing.Size(942, 255);
            this.issueEquipmentDataGridView.TabIndex = 0;
            // 
            // colRequestID
            // 
            this.colRequestID.FillWeight = 101F;
            this.colRequestID.HeaderText = "Request ID";
            this.colRequestID.MinimumWidth = 68;
            this.colRequestID.Name = "colRequestID";
            this.colRequestID.ReadOnly = true;
            this.colRequestID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colBorrowerName
            // 
            this.colBorrowerName.FillWeight = 122F;
            this.colBorrowerName.HeaderText = "Borrower";
            this.colBorrowerName.MinimumWidth = 68;
            this.colBorrowerName.Name = "colBorrowerName";
            this.colBorrowerName.ReadOnly = true;
            this.colBorrowerName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colAssetID
            // 
            this.colAssetID.FillWeight = 110F;
            this.colAssetID.HeaderText = "Asset ID";
            this.colAssetID.MinimumWidth = 68;
            this.colAssetID.Name = "colAssetID";
            this.colAssetID.ReadOnly = true;
            this.colAssetID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colEquipmentName
            // 
            this.colEquipmentName.FillWeight = 150F;
            this.colEquipmentName.HeaderText = "Equipment";
            this.colEquipmentName.MinimumWidth = 68;
            this.colEquipmentName.Name = "colEquipmentName";
            this.colEquipmentName.ReadOnly = true;
            this.colEquipmentName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colCollectionDate
            // 
            this.colCollectionDate.FillWeight = 155F;
            this.colCollectionDate.HeaderText = "Collection Date";
            this.colCollectionDate.MinimumWidth = 68;
            this.colCollectionDate.Name = "colCollectionDate";
            this.colCollectionDate.ReadOnly = true;
            this.colCollectionDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colFinalDueDate
            // 
            this.colFinalDueDate.FillWeight = 170F;
            this.colFinalDueDate.HeaderText = "Final Due Date";
            this.colFinalDueDate.MinimumWidth = 68;
            this.colFinalDueDate.Name = "colFinalDueDate";
            this.colFinalDueDate.ReadOnly = true;
            this.colFinalDueDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colIssueStatus
            // 
            this.colIssueStatus.FillWeight = 134F;
            this.colIssueStatus.HeaderText = "Status";
            this.colIssueStatus.MinimumWidth = 68;
            this.colIssueStatus.Name = "colIssueStatus";
            this.colIssueStatus.ReadOnly = true;
            this.colIssueStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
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
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(14, 454);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(120, 38);
            this.btnBack.TabIndex = 10;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnViewIssueDetails
            // 
            this.btnViewIssueDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewIssueDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.btnViewIssueDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewIssueDetails.FlatAppearance.BorderSize = 0;
            this.btnViewIssueDetails.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            this.btnViewIssueDetails.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(71)))), ((int)(((byte)(125)))));
            this.btnViewIssueDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewIssueDetails.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewIssueDetails.ForeColor = System.Drawing.Color.White;
            this.btnViewIssueDetails.Location = new System.Drawing.Point(690, 454);
            this.btnViewIssueDetails.Name = "btnViewIssueDetails";
            this.btnViewIssueDetails.Size = new System.Drawing.Size(125, 38);
            this.btnViewIssueDetails.TabIndex = 11;
            this.btnViewIssueDetails.Text = "View Details";
            this.btnViewIssueDetails.UseVisualStyleBackColor = false;
            // 
            // btnIssueSelected
            // 
            this.btnIssueSelected.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnIssueSelected.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(69)))));
            this.btnIssueSelected.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIssueSelected.Enabled = false;
            this.btnIssueSelected.FlatAppearance.BorderSize = 0;
            this.btnIssueSelected.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(66)))), ((int)(((byte)(42)))));
            this.btnIssueSelected.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(85)))), ((int)(((byte)(54)))));
            this.btnIssueSelected.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIssueSelected.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIssueSelected.ForeColor = System.Drawing.Color.White;
            this.btnIssueSelected.Location = new System.Drawing.Point(825, 454);
            this.btnIssueSelected.Name = "btnIssueSelected";
            this.btnIssueSelected.Size = new System.Drawing.Size(131, 38);
            this.btnIssueSelected.TabIndex = 12;
            this.btnIssueSelected.Text = "Issue Selected";
            this.btnIssueSelected.UseVisualStyleBackColor = false;
            // 
            // IssueEquipment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.ClientSize = new System.Drawing.Size(970, 586);
            this.Controls.Add(this.IssueEquipmentContentPanel);
            this.Controls.Add(this.IssueEquipmentHeaderPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "IssueEquipment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetFlow — Issue Equipment";
            this.Load += new System.EventHandler(this.IssueEquipment_Load);
            this.IssueEquipmentHeaderPanel.ResumeLayout(false);
            this.IssueEquipmentHeaderPanel.PerformLayout();
            this.IssueEquipmentContentPanel.ResumeLayout(false);
            this.IssueEquipmentContentPanel.PerformLayout();
            this.panelReadyToIssue.ResumeLayout(false);
            this.panelReadyToIssue.PerformLayout();
            this.panelIssuedToday.ResumeLayout(false);
            this.panelIssuedToday.PerformLayout();
            this.panelCurrentlyIssued.ResumeLayout(false);
            this.panelCurrentlyIssued.PerformLayout();
            this.panelIssueTableCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.issueEquipmentDataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel IssueEquipmentHeaderPanel;
        private System.Windows.Forms.Panel IssueEquipmentContentPanel;
        private System.Windows.Forms.Label lblIssueEquipmentHeaderTitle;
        private System.Windows.Forms.Label lblIssueEquipmentDescription;
        private System.Windows.Forms.Panel panelReadyToIssue;
        private System.Windows.Forms.Panel panelReadyToIssueColor;
        private System.Windows.Forms.Label lblReadyToIssueTitle;
        private System.Windows.Forms.Label lblReadyToIssueCount;
        private System.Windows.Forms.Panel panelIssuedToday;
        private System.Windows.Forms.Panel panelIssuedTodayColor;
        private System.Windows.Forms.Label lblIssuedTodayTitle;
        private System.Windows.Forms.Label lblIssuedTodayCount;
        private System.Windows.Forms.Panel panelCurrentlyIssued;
        private System.Windows.Forms.Panel panelCurrentlyIssuedColor;
        private System.Windows.Forms.Label lblCurrentlyIssuedTitle;
        private System.Windows.Forms.Label lblCurrentlyIssuedCount;
        private System.Windows.Forms.Label lblSearchIssueRecord;
        private System.Windows.Forms.TextBox txtSearchIssueRecord;
        private System.Windows.Forms.Label lblIssueStatus;
        private System.Windows.Forms.ComboBox cmbIssueStatus;
        private System.Windows.Forms.Button btnRefreshIssue;
        private System.Windows.Forms.Panel panelIssueTableCard;
        private System.Windows.Forms.DataGridView issueEquipmentDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRequestID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBorrowerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAssetID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEquipmentName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCollectionDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFinalDueDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIssueStatus;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnViewIssueDetails;
        private System.Windows.Forms.Button btnIssueSelected;
    }
}

