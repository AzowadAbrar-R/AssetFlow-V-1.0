namespace p
{
    partial class BorrowingHistory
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
            this.BorrowingHistoryHeaderPanel = new System.Windows.Forms.Panel();
            this.lblBorrowingHistoryHeaderTitle = new System.Windows.Forms.Label();
            this.BorrowingHistoryContentPanel = new System.Windows.Forms.Panel();
            this.lblBorrowingHistoryDescription = new System.Windows.Forms.Label();
            this.panelTotalBorrowings = new System.Windows.Forms.Panel();
            this.panelTotalBorrowingsColor = new System.Windows.Forms.Panel();
            this.lblTotalBorrowingsTitle = new System.Windows.Forms.Label();
            this.lblTotalBorrowingsCount = new System.Windows.Forms.Label();
            this.panelOnTimeReturns = new System.Windows.Forms.Panel();
            this.panelOnTimeReturnsColor = new System.Windows.Forms.Panel();
            this.lblOnTimeReturnsTitle = new System.Windows.Forms.Label();
            this.lblOnTimeReturnsCount = new System.Windows.Forms.Label();
            this.panelLateReturns = new System.Windows.Forms.Panel();
            this.panelLateReturnsColor = new System.Windows.Forms.Panel();
            this.lblLateReturnsTitle = new System.Windows.Forms.Label();
            this.lblLateReturnsCount = new System.Windows.Forms.Label();
            this.lblSearchHistory = new System.Windows.Forms.Label();
            this.txtSearchHistory = new System.Windows.Forms.TextBox();
            this.lblReturnStatus = new System.Windows.Forms.Label();
            this.cmbReturnStatus = new System.Windows.Forms.ComboBox();
            this.lblDateRange = new System.Windows.Forms.Label();
            this.cmbDateRange = new System.Windows.Forms.ComboBox();
            this.btnRefreshHistory = new System.Windows.Forms.Button();
            this.panelHistoryTableCard = new System.Windows.Forms.Panel();
            this.borrowingHistoryDataGridView = new System.Windows.Forms.DataGridView();
            this.colBorrowingID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAssetID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEquipmentName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIssueDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDueDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActualReturnDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReturnCondition = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReturnStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnViewDetails = new System.Windows.Forms.Button();
            this.BorrowingHistoryHeaderPanel.SuspendLayout();
            this.BorrowingHistoryContentPanel.SuspendLayout();
            this.panelTotalBorrowings.SuspendLayout();
            this.panelOnTimeReturns.SuspendLayout();
            this.panelLateReturns.SuspendLayout();
            this.panelHistoryTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.borrowingHistoryDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // BorrowingHistoryHeaderPanel
            // 
            this.BorrowingHistoryHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.BorrowingHistoryHeaderPanel.Controls.Add(this.lblBorrowingHistoryHeaderTitle);
            this.BorrowingHistoryHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.BorrowingHistoryHeaderPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BorrowingHistoryHeaderPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.BorrowingHistoryHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.BorrowingHistoryHeaderPanel.Name = "BorrowingHistoryHeaderPanel";
            this.BorrowingHistoryHeaderPanel.Size = new System.Drawing.Size(970, 58);
            this.BorrowingHistoryHeaderPanel.TabIndex = 0;
            // 
            // lblBorrowingHistoryHeaderTitle
            // 
            this.lblBorrowingHistoryHeaderTitle.AutoSize = true;
            this.lblBorrowingHistoryHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblBorrowingHistoryHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBorrowingHistoryHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblBorrowingHistoryHeaderTitle.Location = new System.Drawing.Point(20, 12);
            this.lblBorrowingHistoryHeaderTitle.Name = "lblBorrowingHistoryHeaderTitle";
            this.lblBorrowingHistoryHeaderTitle.Size = new System.Drawing.Size(205, 30);
            this.lblBorrowingHistoryHeaderTitle.TabIndex = 0;
            this.lblBorrowingHistoryHeaderTitle.Text = "Borrowing History";
            this.lblBorrowingHistoryHeaderTitle.UseMnemonic = false;
            // 
            // BorrowingHistoryContentPanel
            // 
            this.BorrowingHistoryContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.BorrowingHistoryContentPanel.Controls.Add(this.lblBorrowingHistoryDescription);
            this.BorrowingHistoryContentPanel.Controls.Add(this.panelTotalBorrowings);
            this.BorrowingHistoryContentPanel.Controls.Add(this.panelOnTimeReturns);
            this.BorrowingHistoryContentPanel.Controls.Add(this.panelLateReturns);
            this.BorrowingHistoryContentPanel.Controls.Add(this.lblSearchHistory);
            this.BorrowingHistoryContentPanel.Controls.Add(this.txtSearchHistory);
            this.BorrowingHistoryContentPanel.Controls.Add(this.lblReturnStatus);
            this.BorrowingHistoryContentPanel.Controls.Add(this.cmbReturnStatus);
            this.BorrowingHistoryContentPanel.Controls.Add(this.lblDateRange);
            this.BorrowingHistoryContentPanel.Controls.Add(this.cmbDateRange);
            this.BorrowingHistoryContentPanel.Controls.Add(this.btnRefreshHistory);
            this.BorrowingHistoryContentPanel.Controls.Add(this.panelHistoryTableCard);
            this.BorrowingHistoryContentPanel.Controls.Add(this.btnBack);
            this.BorrowingHistoryContentPanel.Controls.Add(this.btnViewDetails);
            this.BorrowingHistoryContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BorrowingHistoryContentPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BorrowingHistoryContentPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.BorrowingHistoryContentPanel.Location = new System.Drawing.Point(0, 58);
            this.BorrowingHistoryContentPanel.Name = "BorrowingHistoryContentPanel";
            this.BorrowingHistoryContentPanel.Size = new System.Drawing.Size(970, 528);
            this.BorrowingHistoryContentPanel.TabIndex = 1;
            // 
            // lblBorrowingHistoryDescription
            // 
            this.lblBorrowingHistoryDescription.AutoSize = true;
            this.lblBorrowingHistoryDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblBorrowingHistoryDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBorrowingHistoryDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblBorrowingHistoryDescription.Location = new System.Drawing.Point(18, 10);
            this.lblBorrowingHistoryDescription.Name = "lblBorrowingHistoryDescription";
            this.lblBorrowingHistoryDescription.Size = new System.Drawing.Size(347, 15);
            this.lblBorrowingHistoryDescription.TabIndex = 0;
            this.lblBorrowingHistoryDescription.Text = "Review your previous borrowing transactions and return records.";
            this.lblBorrowingHistoryDescription.UseMnemonic = false;
            // 
            // panelTotalBorrowings
            // 
            this.panelTotalBorrowings.BackColor = System.Drawing.Color.White;
            this.panelTotalBorrowings.Controls.Add(this.panelTotalBorrowingsColor);
            this.panelTotalBorrowings.Controls.Add(this.lblTotalBorrowingsTitle);
            this.panelTotalBorrowings.Controls.Add(this.lblTotalBorrowingsCount);
            this.panelTotalBorrowings.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelTotalBorrowings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelTotalBorrowings.Location = new System.Drawing.Point(14, 38);
            this.panelTotalBorrowings.Name = "panelTotalBorrowings";
            this.panelTotalBorrowings.Size = new System.Drawing.Size(300, 78);
            this.panelTotalBorrowings.TabIndex = 1;
            // 
            // panelTotalBorrowingsColor
            // 
            this.panelTotalBorrowingsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.panelTotalBorrowingsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelTotalBorrowingsColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelTotalBorrowingsColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelTotalBorrowingsColor.Location = new System.Drawing.Point(0, 0);
            this.panelTotalBorrowingsColor.Name = "panelTotalBorrowingsColor";
            this.panelTotalBorrowingsColor.Size = new System.Drawing.Size(5, 78);
            this.panelTotalBorrowingsColor.TabIndex = 0;
            // 
            // lblTotalBorrowingsTitle
            // 
            this.lblTotalBorrowingsTitle.AutoSize = true;
            this.lblTotalBorrowingsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalBorrowingsTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalBorrowingsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblTotalBorrowingsTitle.Location = new System.Drawing.Point(18, 10);
            this.lblTotalBorrowingsTitle.Name = "lblTotalBorrowingsTitle";
            this.lblTotalBorrowingsTitle.Size = new System.Drawing.Size(111, 19);
            this.lblTotalBorrowingsTitle.TabIndex = 1;
            this.lblTotalBorrowingsTitle.Text = "Total Borrowings";
            this.lblTotalBorrowingsTitle.UseMnemonic = false;
            // 
            // lblTotalBorrowingsCount
            // 
            this.lblTotalBorrowingsCount.AutoSize = true;
            this.lblTotalBorrowingsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalBorrowingsCount.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalBorrowingsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblTotalBorrowingsCount.Location = new System.Drawing.Point(18, 32);
            this.lblTotalBorrowingsCount.Name = "lblTotalBorrowingsCount";
            this.lblTotalBorrowingsCount.Size = new System.Drawing.Size(36, 42);
            this.lblTotalBorrowingsCount.TabIndex = 2;
            this.lblTotalBorrowingsCount.Text = "0";
            this.lblTotalBorrowingsCount.UseMnemonic = false;
            // 
            // panelOnTimeReturns
            // 
            this.panelOnTimeReturns.BackColor = System.Drawing.Color.White;
            this.panelOnTimeReturns.Controls.Add(this.panelOnTimeReturnsColor);
            this.panelOnTimeReturns.Controls.Add(this.lblOnTimeReturnsTitle);
            this.panelOnTimeReturns.Controls.Add(this.lblOnTimeReturnsCount);
            this.panelOnTimeReturns.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelOnTimeReturns.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelOnTimeReturns.Location = new System.Drawing.Point(335, 38);
            this.panelOnTimeReturns.Name = "panelOnTimeReturns";
            this.panelOnTimeReturns.Size = new System.Drawing.Size(300, 78);
            this.panelOnTimeReturns.TabIndex = 2;
            // 
            // panelOnTimeReturnsColor
            // 
            this.panelOnTimeReturnsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(69)))));
            this.panelOnTimeReturnsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelOnTimeReturnsColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelOnTimeReturnsColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelOnTimeReturnsColor.Location = new System.Drawing.Point(0, 0);
            this.panelOnTimeReturnsColor.Name = "panelOnTimeReturnsColor";
            this.panelOnTimeReturnsColor.Size = new System.Drawing.Size(5, 78);
            this.panelOnTimeReturnsColor.TabIndex = 0;
            // 
            // lblOnTimeReturnsTitle
            // 
            this.lblOnTimeReturnsTitle.AutoSize = true;
            this.lblOnTimeReturnsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblOnTimeReturnsTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOnTimeReturnsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblOnTimeReturnsTitle.Location = new System.Drawing.Point(18, 10);
            this.lblOnTimeReturnsTitle.Name = "lblOnTimeReturnsTitle";
            this.lblOnTimeReturnsTitle.Size = new System.Drawing.Size(114, 19);
            this.lblOnTimeReturnsTitle.TabIndex = 1;
            this.lblOnTimeReturnsTitle.Text = "On-Time Returns";
            this.lblOnTimeReturnsTitle.UseMnemonic = false;
            // 
            // lblOnTimeReturnsCount
            // 
            this.lblOnTimeReturnsCount.AutoSize = true;
            this.lblOnTimeReturnsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblOnTimeReturnsCount.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOnTimeReturnsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblOnTimeReturnsCount.Location = new System.Drawing.Point(18, 32);
            this.lblOnTimeReturnsCount.Name = "lblOnTimeReturnsCount";
            this.lblOnTimeReturnsCount.Size = new System.Drawing.Size(36, 42);
            this.lblOnTimeReturnsCount.TabIndex = 2;
            this.lblOnTimeReturnsCount.Text = "0";
            this.lblOnTimeReturnsCount.UseMnemonic = false;
            // 
            // panelLateReturns
            // 
            this.panelLateReturns.BackColor = System.Drawing.Color.White;
            this.panelLateReturns.Controls.Add(this.panelLateReturnsColor);
            this.panelLateReturns.Controls.Add(this.lblLateReturnsTitle);
            this.panelLateReturns.Controls.Add(this.lblLateReturnsCount);
            this.panelLateReturns.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelLateReturns.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelLateReturns.Location = new System.Drawing.Point(656, 38);
            this.panelLateReturns.Name = "panelLateReturns";
            this.panelLateReturns.Size = new System.Drawing.Size(300, 78);
            this.panelLateReturns.TabIndex = 3;
            // 
            // panelLateReturnsColor
            // 
            this.panelLateReturnsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.panelLateReturnsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLateReturnsColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelLateReturnsColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelLateReturnsColor.Location = new System.Drawing.Point(0, 0);
            this.panelLateReturnsColor.Name = "panelLateReturnsColor";
            this.panelLateReturnsColor.Size = new System.Drawing.Size(5, 78);
            this.panelLateReturnsColor.TabIndex = 0;
            // 
            // lblLateReturnsTitle
            // 
            this.lblLateReturnsTitle.AutoSize = true;
            this.lblLateReturnsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblLateReturnsTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLateReturnsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblLateReturnsTitle.Location = new System.Drawing.Point(18, 10);
            this.lblLateReturnsTitle.Name = "lblLateReturnsTitle";
            this.lblLateReturnsTitle.Size = new System.Drawing.Size(86, 19);
            this.lblLateReturnsTitle.TabIndex = 1;
            this.lblLateReturnsTitle.Text = "Late Returns";
            this.lblLateReturnsTitle.UseMnemonic = false;
            // 
            // lblLateReturnsCount
            // 
            this.lblLateReturnsCount.AutoSize = true;
            this.lblLateReturnsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblLateReturnsCount.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLateReturnsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblLateReturnsCount.Location = new System.Drawing.Point(18, 32);
            this.lblLateReturnsCount.Name = "lblLateReturnsCount";
            this.lblLateReturnsCount.Size = new System.Drawing.Size(36, 42);
            this.lblLateReturnsCount.TabIndex = 2;
            this.lblLateReturnsCount.Text = "0";
            this.lblLateReturnsCount.UseMnemonic = false;
            // 
            // lblSearchHistory
            // 
            this.lblSearchHistory.AutoSize = true;
            this.lblSearchHistory.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchHistory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblSearchHistory.Location = new System.Drawing.Point(14, 128);
            this.lblSearchHistory.Name = "lblSearchHistory";
            this.lblSearchHistory.Size = new System.Drawing.Size(88, 15);
            this.lblSearchHistory.TabIndex = 4;
            this.lblSearchHistory.Text = "Search History";
            this.lblSearchHistory.UseMnemonic = false;
            // 
            // txtSearchHistory
            // 
            this.txtSearchHistory.AccessibleName = "Search by borrowing ID, asset ID or equipment name";
            this.txtSearchHistory.BackColor = System.Drawing.Color.White;
            this.txtSearchHistory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchHistory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtSearchHistory.Location = new System.Drawing.Point(14, 148);
            this.txtSearchHistory.Name = "txtSearchHistory";
            this.txtSearchHistory.Size = new System.Drawing.Size(365, 23);
            this.txtSearchHistory.TabIndex = 5;
            // 
            // lblReturnStatus
            // 
            this.lblReturnStatus.AutoSize = true;
            this.lblReturnStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblReturnStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReturnStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblReturnStatus.Location = new System.Drawing.Point(405, 128);
            this.lblReturnStatus.Name = "lblReturnStatus";
            this.lblReturnStatus.Size = new System.Drawing.Size(84, 15);
            this.lblReturnStatus.TabIndex = 6;
            this.lblReturnStatus.Text = "Return Status";
            this.lblReturnStatus.UseMnemonic = false;
            // 
            // cmbReturnStatus
            // 
            this.cmbReturnStatus.AccessibleName = "Return status";
            this.cmbReturnStatus.BackColor = System.Drawing.Color.White;
            this.cmbReturnStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReturnStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbReturnStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbReturnStatus.FormattingEnabled = true;
            this.cmbReturnStatus.Items.AddRange(new object[] {
            "All Status",
            "Returned On Time",
            "Returned Late"});
            this.cmbReturnStatus.Location = new System.Drawing.Point(405, 148);
            this.cmbReturnStatus.Name = "cmbReturnStatus";
            this.cmbReturnStatus.Size = new System.Drawing.Size(240, 23);
            this.cmbReturnStatus.TabIndex = 7;
            // 
            // lblDateRange
            // 
            this.lblDateRange.AutoSize = true;
            this.lblDateRange.BackColor = System.Drawing.Color.Transparent;
            this.lblDateRange.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateRange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblDateRange.Location = new System.Drawing.Point(665, 128);
            this.lblDateRange.Name = "lblDateRange";
            this.lblDateRange.Size = new System.Drawing.Size(72, 15);
            this.lblDateRange.TabIndex = 8;
            this.lblDateRange.Text = "Date Range";
            this.lblDateRange.UseMnemonic = false;
            // 
            // cmbDateRange
            // 
            this.cmbDateRange.AccessibleName = "Date range";
            this.cmbDateRange.BackColor = System.Drawing.Color.White;
            this.cmbDateRange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDateRange.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDateRange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbDateRange.FormattingEnabled = true;
            this.cmbDateRange.Items.AddRange(new object[] {
            "All Time",
            "Last 30 Days",
            "Last 90 Days",
            "This Year"});
            this.cmbDateRange.Location = new System.Drawing.Point(665, 148);
            this.cmbDateRange.Name = "cmbDateRange";
            this.cmbDateRange.Size = new System.Drawing.Size(145, 23);
            this.cmbDateRange.TabIndex = 9;
            // 
            // btnRefreshHistory
            // 
            this.btnRefreshHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.btnRefreshHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshHistory.FlatAppearance.BorderSize = 0;
            this.btnRefreshHistory.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            this.btnRefreshHistory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(71)))), ((int)(((byte)(125)))));
            this.btnRefreshHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshHistory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshHistory.ForeColor = System.Drawing.Color.White;
            this.btnRefreshHistory.Location = new System.Drawing.Point(826, 148);
            this.btnRefreshHistory.Name = "btnRefreshHistory";
            this.btnRefreshHistory.Size = new System.Drawing.Size(130, 34);
            this.btnRefreshHistory.TabIndex = 10;
            this.btnRefreshHistory.Text = "Refresh";
            this.btnRefreshHistory.UseVisualStyleBackColor = false;
            // 
            // panelHistoryTableCard
            // 
            this.panelHistoryTableCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelHistoryTableCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.panelHistoryTableCard.Controls.Add(this.borrowingHistoryDataGridView);
            this.panelHistoryTableCard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelHistoryTableCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelHistoryTableCard.Location = new System.Drawing.Point(14, 195);
            this.panelHistoryTableCard.Name = "panelHistoryTableCard";
            this.panelHistoryTableCard.Size = new System.Drawing.Size(942, 269);
            this.panelHistoryTableCard.TabIndex = 11;
            // 
            // borrowingHistoryDataGridView
            // 
            this.borrowingHistoryDataGridView.AccessibleName = "Completed borrowing history";
            this.borrowingHistoryDataGridView.AllowUserToAddRows = false;
            this.borrowingHistoryDataGridView.AllowUserToDeleteRows = false;
            this.borrowingHistoryDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.borrowingHistoryDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.borrowingHistoryDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.borrowingHistoryDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.borrowingHistoryDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.borrowingHistoryDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.borrowingHistoryDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(6, 0, 3, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.borrowingHistoryDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.borrowingHistoryDataGridView.ColumnHeadersHeight = 36;
            this.borrowingHistoryDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.borrowingHistoryDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colBorrowingID,
            this.colAssetID,
            this.colEquipmentName,
            this.colIssueDate,
            this.colDueDate,
            this.colActualReturnDate,
            this.colReturnCondition,
            this.colReturnStatus});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(6, 0, 3, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.borrowingHistoryDataGridView.DefaultCellStyle = dataGridViewCellStyle3;
            this.borrowingHistoryDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.borrowingHistoryDataGridView.EnableHeadersVisualStyles = false;
            this.borrowingHistoryDataGridView.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.borrowingHistoryDataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.borrowingHistoryDataGridView.Location = new System.Drawing.Point(0, 0);
            this.borrowingHistoryDataGridView.MultiSelect = false;
            this.borrowingHistoryDataGridView.Name = "borrowingHistoryDataGridView";
            this.borrowingHistoryDataGridView.ReadOnly = true;
            this.borrowingHistoryDataGridView.RowHeadersVisible = false;
            this.borrowingHistoryDataGridView.RowTemplate.Height = 32;
            this.borrowingHistoryDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.borrowingHistoryDataGridView.Size = new System.Drawing.Size(942, 269);
            this.borrowingHistoryDataGridView.TabIndex = 0;
            // 
            // colBorrowingID
            // 
            this.colBorrowingID.FillWeight = 110F;
            this.colBorrowingID.HeaderText = "Borrowing ID";
            this.colBorrowingID.MinimumWidth = 68;
            this.colBorrowingID.Name = "colBorrowingID";
            this.colBorrowingID.ReadOnly = true;
            this.colBorrowingID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colAssetID
            // 
            this.colAssetID.FillWeight = 96F;
            this.colAssetID.HeaderText = "Asset ID";
            this.colAssetID.MinimumWidth = 68;
            this.colAssetID.Name = "colAssetID";
            this.colAssetID.ReadOnly = true;
            this.colAssetID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colEquipmentName
            // 
            this.colEquipmentName.FillWeight = 166F;
            this.colEquipmentName.HeaderText = "Equipment Name";
            this.colEquipmentName.MinimumWidth = 68;
            this.colEquipmentName.Name = "colEquipmentName";
            this.colEquipmentName.ReadOnly = true;
            this.colEquipmentName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colIssueDate
            // 
            this.colIssueDate.FillWeight = 106F;
            this.colIssueDate.HeaderText = "Issue Date";
            this.colIssueDate.MinimumWidth = 68;
            this.colIssueDate.Name = "colIssueDate";
            this.colIssueDate.ReadOnly = true;
            this.colIssueDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDueDate
            // 
            this.colDueDate.FillWeight = 99F;
            this.colDueDate.HeaderText = "Due Date";
            this.colDueDate.MinimumWidth = 68;
            this.colDueDate.Name = "colDueDate";
            this.colDueDate.ReadOnly = true;
            this.colDueDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colActualReturnDate
            // 
            this.colActualReturnDate.FillWeight = 116F;
            this.colActualReturnDate.HeaderText = "Return Date";
            this.colActualReturnDate.MinimumWidth = 68;
            this.colActualReturnDate.Name = "colActualReturnDate";
            this.colActualReturnDate.ReadOnly = true;
            this.colActualReturnDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colReturnCondition
            // 
            this.colReturnCondition.FillWeight = 122F;
            this.colReturnCondition.HeaderText = "Condition";
            this.colReturnCondition.MinimumWidth = 68;
            this.colReturnCondition.Name = "colReturnCondition";
            this.colReturnCondition.ReadOnly = true;
            this.colReturnCondition.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colReturnStatus
            // 
            this.colReturnStatus.FillWeight = 127F;
            this.colReturnStatus.HeaderText = "Status";
            this.colReturnStatus.MinimumWidth = 68;
            this.colReturnStatus.Name = "colReturnStatus";
            this.colReturnStatus.ReadOnly = true;
            this.colReturnStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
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
            this.btnBack.Location = new System.Drawing.Point(14, 480);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(130, 36);
            this.btnBack.TabIndex = 12;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnViewDetails
            // 
            this.btnViewDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.btnViewDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewDetails.FlatAppearance.BorderSize = 0;
            this.btnViewDetails.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            this.btnViewDetails.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(71)))), ((int)(((byte)(125)))));
            this.btnViewDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewDetails.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewDetails.ForeColor = System.Drawing.Color.White;
            this.btnViewDetails.Location = new System.Drawing.Point(806, 480);
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Size = new System.Drawing.Size(150, 36);
            this.btnViewDetails.TabIndex = 13;
            this.btnViewDetails.Text = "View Details";
            this.btnViewDetails.UseVisualStyleBackColor = false;
            // 
            // BorrowingHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.ClientSize = new System.Drawing.Size(970, 586);
            this.Controls.Add(this.BorrowingHistoryContentPanel);
            this.Controls.Add(this.BorrowingHistoryHeaderPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BorrowingHistory";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetFlow — Borrowing History";
            this.Load += new System.EventHandler(this.BorrowingHistory_Load);
            this.BorrowingHistoryHeaderPanel.ResumeLayout(false);
            this.BorrowingHistoryHeaderPanel.PerformLayout();
            this.BorrowingHistoryContentPanel.ResumeLayout(false);
            this.BorrowingHistoryContentPanel.PerformLayout();
            this.panelTotalBorrowings.ResumeLayout(false);
            this.panelTotalBorrowings.PerformLayout();
            this.panelOnTimeReturns.ResumeLayout(false);
            this.panelOnTimeReturns.PerformLayout();
            this.panelLateReturns.ResumeLayout(false);
            this.panelLateReturns.PerformLayout();
            this.panelHistoryTableCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.borrowingHistoryDataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel BorrowingHistoryHeaderPanel;
        private System.Windows.Forms.Label lblBorrowingHistoryHeaderTitle;
        private System.Windows.Forms.Panel BorrowingHistoryContentPanel;
        private System.Windows.Forms.Label lblBorrowingHistoryDescription;
        private System.Windows.Forms.Panel panelTotalBorrowings;
        private System.Windows.Forms.Panel panelTotalBorrowingsColor;
        private System.Windows.Forms.Label lblTotalBorrowingsTitle;
        private System.Windows.Forms.Label lblTotalBorrowingsCount;
        private System.Windows.Forms.Panel panelOnTimeReturns;
        private System.Windows.Forms.Panel panelOnTimeReturnsColor;
        private System.Windows.Forms.Label lblOnTimeReturnsTitle;
        private System.Windows.Forms.Label lblOnTimeReturnsCount;
        private System.Windows.Forms.Panel panelLateReturns;
        private System.Windows.Forms.Panel panelLateReturnsColor;
        private System.Windows.Forms.Label lblLateReturnsTitle;
        private System.Windows.Forms.Label lblLateReturnsCount;
        private System.Windows.Forms.Label lblSearchHistory;
        private System.Windows.Forms.TextBox txtSearchHistory;
        private System.Windows.Forms.Label lblReturnStatus;
        private System.Windows.Forms.ComboBox cmbReturnStatus;
        private System.Windows.Forms.Label lblDateRange;
        private System.Windows.Forms.ComboBox cmbDateRange;
        private System.Windows.Forms.Button btnRefreshHistory;
        private System.Windows.Forms.Panel panelHistoryTableCard;
        private System.Windows.Forms.DataGridView borrowingHistoryDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBorrowingID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAssetID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEquipmentName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIssueDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDueDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActualReturnDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReturnCondition;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReturnStatus;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnViewDetails;
    }
}
