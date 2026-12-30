namespace p
{
    partial class ReturnEquipment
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
            this.ReturnEquipmentHeaderPanel = new System.Windows.Forms.Panel();
            this.lblReturnEquipmentHeaderTitle = new System.Windows.Forms.Label();
            this.ReturnEquipmentContentPanel = new System.Windows.Forms.Panel();
            this.btnReceiveReturn = new System.Windows.Forms.Button();
            this.lblReturnEquipmentDescription = new System.Windows.Forms.Label();
            this.panelPendingReturns = new System.Windows.Forms.Panel();
            this.panelPendingReturnsColor = new System.Windows.Forms.Panel();
            this.lblPendingReturnsTitle = new System.Windows.Forms.Label();
            this.lblPendingReturnsCount = new System.Windows.Forms.Label();
            this.panelOverdueEquipment = new System.Windows.Forms.Panel();
            this.panelOverdueEquipmentColor = new System.Windows.Forms.Panel();
            this.lblOverdueEquipmentTitle = new System.Windows.Forms.Label();
            this.lblOverdueEquipmentCount = new System.Windows.Forms.Label();
            this.panelReturnedToday = new System.Windows.Forms.Panel();
            this.panelReturnedTodayColor = new System.Windows.Forms.Panel();
            this.lblReturnedTodayTitle = new System.Windows.Forms.Label();
            this.lblReturnedTodayCount = new System.Windows.Forms.Label();
            this.lblSearchReturn = new System.Windows.Forms.Label();
            this.txtSearchReturn = new System.Windows.Forms.TextBox();
            this.lblReturnStatus = new System.Windows.Forms.Label();
            this.cmbReturnStatus = new System.Windows.Forms.ComboBox();
            this.btnRefreshReturns = new System.Windows.Forms.Button();
            this.panelReturnTableCard = new System.Windows.Forms.Panel();
            this.returnEquipmentDataGridView = new System.Windows.Forms.DataGridView();
            this.colReturnID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBorrowerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAssetID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEquipmentName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIssueDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDueDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReturnRequestDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReturnStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnViewReturnDetails = new System.Windows.Forms.Button();
            this.ReturnEquipmentHeaderPanel.SuspendLayout();
            this.ReturnEquipmentContentPanel.SuspendLayout();
            this.panelPendingReturns.SuspendLayout();
            this.panelOverdueEquipment.SuspendLayout();
            this.panelReturnedToday.SuspendLayout();
            this.panelReturnTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.returnEquipmentDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // ReturnEquipmentHeaderPanel
            // 
            this.ReturnEquipmentHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.ReturnEquipmentHeaderPanel.Controls.Add(this.lblReturnEquipmentHeaderTitle);
            this.ReturnEquipmentHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.ReturnEquipmentHeaderPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReturnEquipmentHeaderPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.ReturnEquipmentHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.ReturnEquipmentHeaderPanel.Name = "ReturnEquipmentHeaderPanel";
            this.ReturnEquipmentHeaderPanel.Size = new System.Drawing.Size(970, 58);
            this.ReturnEquipmentHeaderPanel.TabIndex = 0;
            // 
            // lblReturnEquipmentHeaderTitle
            // 
            this.lblReturnEquipmentHeaderTitle.AutoSize = true;
            this.lblReturnEquipmentHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblReturnEquipmentHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReturnEquipmentHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblReturnEquipmentHeaderTitle.Location = new System.Drawing.Point(20, 12);
            this.lblReturnEquipmentHeaderTitle.Name = "lblReturnEquipmentHeaderTitle";
            this.lblReturnEquipmentHeaderTitle.Size = new System.Drawing.Size(201, 30);
            this.lblReturnEquipmentHeaderTitle.TabIndex = 0;
            this.lblReturnEquipmentHeaderTitle.Text = "Return Equipment";
            this.lblReturnEquipmentHeaderTitle.UseMnemonic = false;
            // 
            // ReturnEquipmentContentPanel
            // 
            this.ReturnEquipmentContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.ReturnEquipmentContentPanel.Controls.Add(this.btnReceiveReturn);
            this.ReturnEquipmentContentPanel.Controls.Add(this.lblReturnEquipmentDescription);
            this.ReturnEquipmentContentPanel.Controls.Add(this.panelPendingReturns);
            this.ReturnEquipmentContentPanel.Controls.Add(this.panelOverdueEquipment);
            this.ReturnEquipmentContentPanel.Controls.Add(this.panelReturnedToday);
            this.ReturnEquipmentContentPanel.Controls.Add(this.lblSearchReturn);
            this.ReturnEquipmentContentPanel.Controls.Add(this.txtSearchReturn);
            this.ReturnEquipmentContentPanel.Controls.Add(this.lblReturnStatus);
            this.ReturnEquipmentContentPanel.Controls.Add(this.cmbReturnStatus);
            this.ReturnEquipmentContentPanel.Controls.Add(this.btnRefreshReturns);
            this.ReturnEquipmentContentPanel.Controls.Add(this.panelReturnTableCard);
            this.ReturnEquipmentContentPanel.Controls.Add(this.btnBack);
            this.ReturnEquipmentContentPanel.Controls.Add(this.btnViewReturnDetails);
            this.ReturnEquipmentContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ReturnEquipmentContentPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReturnEquipmentContentPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.ReturnEquipmentContentPanel.Location = new System.Drawing.Point(0, 58);
            this.ReturnEquipmentContentPanel.Name = "ReturnEquipmentContentPanel";
            this.ReturnEquipmentContentPanel.Size = new System.Drawing.Size(970, 528);
            this.ReturnEquipmentContentPanel.TabIndex = 1;
            // 
            // btnReceiveReturn
            // 
            this.btnReceiveReturn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReceiveReturn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(69)))));
            this.btnReceiveReturn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReceiveReturn.FlatAppearance.BorderSize = 0;
            this.btnReceiveReturn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(66)))), ((int)(((byte)(42)))));
            this.btnReceiveReturn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(85)))), ((int)(((byte)(54)))));
            this.btnReceiveReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReceiveReturn.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReceiveReturn.ForeColor = System.Drawing.Color.White;
            this.btnReceiveReturn.Location = new System.Drawing.Point(825, 454);
            this.btnReceiveReturn.Name = "btnReceiveReturn";
            this.btnReceiveReturn.Size = new System.Drawing.Size(131, 38);
            this.btnReceiveReturn.TabIndex = 16;
            this.btnReceiveReturn.Text = "Receive Return";
            this.btnReceiveReturn.UseVisualStyleBackColor = false;
            this.btnReceiveReturn.Click += new System.EventHandler(this.btnNewReturnRequest_Click);
            // 
            // lblReturnEquipmentDescription
            // 
            this.lblReturnEquipmentDescription.AutoSize = true;
            this.lblReturnEquipmentDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblReturnEquipmentDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReturnEquipmentDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblReturnEquipmentDescription.Location = new System.Drawing.Point(18, 10);
            this.lblReturnEquipmentDescription.Name = "lblReturnEquipmentDescription";
            this.lblReturnEquipmentDescription.Size = new System.Drawing.Size(338, 15);
            this.lblReturnEquipmentDescription.TabIndex = 0;
            this.lblReturnEquipmentDescription.Text = "Receive returned equipment and inspect its physical condition.";
            this.lblReturnEquipmentDescription.UseMnemonic = false;
            // 
            // panelPendingReturns
            // 
            this.panelPendingReturns.BackColor = System.Drawing.Color.White;
            this.panelPendingReturns.Controls.Add(this.panelPendingReturnsColor);
            this.panelPendingReturns.Controls.Add(this.lblPendingReturnsTitle);
            this.panelPendingReturns.Controls.Add(this.lblPendingReturnsCount);
            this.panelPendingReturns.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelPendingReturns.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelPendingReturns.Location = new System.Drawing.Point(14, 38);
            this.panelPendingReturns.Name = "panelPendingReturns";
            this.panelPendingReturns.Size = new System.Drawing.Size(300, 68);
            this.panelPendingReturns.TabIndex = 1;
            // 
            // panelPendingReturnsColor
            // 
            this.panelPendingReturnsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.panelPendingReturnsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelPendingReturnsColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelPendingReturnsColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelPendingReturnsColor.Location = new System.Drawing.Point(0, 0);
            this.panelPendingReturnsColor.Name = "panelPendingReturnsColor";
            this.panelPendingReturnsColor.Size = new System.Drawing.Size(5, 68);
            this.panelPendingReturnsColor.TabIndex = 0;
            // 
            // lblPendingReturnsTitle
            // 
            this.lblPendingReturnsTitle.AutoSize = true;
            this.lblPendingReturnsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPendingReturnsTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendingReturnsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblPendingReturnsTitle.Location = new System.Drawing.Point(18, 8);
            this.lblPendingReturnsTitle.Name = "lblPendingReturnsTitle";
            this.lblPendingReturnsTitle.Size = new System.Drawing.Size(109, 19);
            this.lblPendingReturnsTitle.TabIndex = 1;
            this.lblPendingReturnsTitle.Text = "Pending Returns";
            this.lblPendingReturnsTitle.UseMnemonic = false;
            // 
            // lblPendingReturnsCount
            // 
            this.lblPendingReturnsCount.AutoSize = true;
            this.lblPendingReturnsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblPendingReturnsCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendingReturnsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblPendingReturnsCount.Location = new System.Drawing.Point(18, 26);
            this.lblPendingReturnsCount.Name = "lblPendingReturnsCount";
            this.lblPendingReturnsCount.Size = new System.Drawing.Size(35, 41);
            this.lblPendingReturnsCount.TabIndex = 2;
            this.lblPendingReturnsCount.Text = "0";
            this.lblPendingReturnsCount.UseMnemonic = false;
            // 
            // panelOverdueEquipment
            // 
            this.panelOverdueEquipment.BackColor = System.Drawing.Color.White;
            this.panelOverdueEquipment.Controls.Add(this.panelOverdueEquipmentColor);
            this.panelOverdueEquipment.Controls.Add(this.lblOverdueEquipmentTitle);
            this.panelOverdueEquipment.Controls.Add(this.lblOverdueEquipmentCount);
            this.panelOverdueEquipment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelOverdueEquipment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelOverdueEquipment.Location = new System.Drawing.Point(335, 38);
            this.panelOverdueEquipment.Name = "panelOverdueEquipment";
            this.panelOverdueEquipment.Size = new System.Drawing.Size(300, 68);
            this.panelOverdueEquipment.TabIndex = 2;
            // 
            // panelOverdueEquipmentColor
            // 
            this.panelOverdueEquipmentColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(35)))), ((int)(((byte)(24)))));
            this.panelOverdueEquipmentColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelOverdueEquipmentColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelOverdueEquipmentColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelOverdueEquipmentColor.Location = new System.Drawing.Point(0, 0);
            this.panelOverdueEquipmentColor.Name = "panelOverdueEquipmentColor";
            this.panelOverdueEquipmentColor.Size = new System.Drawing.Size(5, 68);
            this.panelOverdueEquipmentColor.TabIndex = 0;
            // 
            // lblOverdueEquipmentTitle
            // 
            this.lblOverdueEquipmentTitle.AutoSize = true;
            this.lblOverdueEquipmentTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblOverdueEquipmentTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOverdueEquipmentTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblOverdueEquipmentTitle.Location = new System.Drawing.Point(18, 8);
            this.lblOverdueEquipmentTitle.Name = "lblOverdueEquipmentTitle";
            this.lblOverdueEquipmentTitle.Size = new System.Drawing.Size(132, 19);
            this.lblOverdueEquipmentTitle.TabIndex = 1;
            this.lblOverdueEquipmentTitle.Text = "Overdue Equipment";
            this.lblOverdueEquipmentTitle.UseMnemonic = false;
            // 
            // lblOverdueEquipmentCount
            // 
            this.lblOverdueEquipmentCount.AutoSize = true;
            this.lblOverdueEquipmentCount.BackColor = System.Drawing.Color.Transparent;
            this.lblOverdueEquipmentCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOverdueEquipmentCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblOverdueEquipmentCount.Location = new System.Drawing.Point(18, 26);
            this.lblOverdueEquipmentCount.Name = "lblOverdueEquipmentCount";
            this.lblOverdueEquipmentCount.Size = new System.Drawing.Size(35, 41);
            this.lblOverdueEquipmentCount.TabIndex = 2;
            this.lblOverdueEquipmentCount.Text = "0";
            this.lblOverdueEquipmentCount.UseMnemonic = false;
            // 
            // panelReturnedToday
            // 
            this.panelReturnedToday.BackColor = System.Drawing.Color.White;
            this.panelReturnedToday.Controls.Add(this.panelReturnedTodayColor);
            this.panelReturnedToday.Controls.Add(this.lblReturnedTodayTitle);
            this.panelReturnedToday.Controls.Add(this.lblReturnedTodayCount);
            this.panelReturnedToday.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelReturnedToday.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelReturnedToday.Location = new System.Drawing.Point(656, 38);
            this.panelReturnedToday.Name = "panelReturnedToday";
            this.panelReturnedToday.Size = new System.Drawing.Size(300, 68);
            this.panelReturnedToday.TabIndex = 3;
            // 
            // panelReturnedTodayColor
            // 
            this.panelReturnedTodayColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(69)))));
            this.panelReturnedTodayColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelReturnedTodayColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelReturnedTodayColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelReturnedTodayColor.Location = new System.Drawing.Point(0, 0);
            this.panelReturnedTodayColor.Name = "panelReturnedTodayColor";
            this.panelReturnedTodayColor.Size = new System.Drawing.Size(5, 68);
            this.panelReturnedTodayColor.TabIndex = 0;
            // 
            // lblReturnedTodayTitle
            // 
            this.lblReturnedTodayTitle.AutoSize = true;
            this.lblReturnedTodayTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblReturnedTodayTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReturnedTodayTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblReturnedTodayTitle.Location = new System.Drawing.Point(18, 8);
            this.lblReturnedTodayTitle.Name = "lblReturnedTodayTitle";
            this.lblReturnedTodayTitle.Size = new System.Drawing.Size(105, 19);
            this.lblReturnedTodayTitle.TabIndex = 1;
            this.lblReturnedTodayTitle.Text = "Returned Today";
            this.lblReturnedTodayTitle.UseMnemonic = false;
            // 
            // lblReturnedTodayCount
            // 
            this.lblReturnedTodayCount.AutoSize = true;
            this.lblReturnedTodayCount.BackColor = System.Drawing.Color.Transparent;
            this.lblReturnedTodayCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReturnedTodayCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblReturnedTodayCount.Location = new System.Drawing.Point(18, 26);
            this.lblReturnedTodayCount.Name = "lblReturnedTodayCount";
            this.lblReturnedTodayCount.Size = new System.Drawing.Size(35, 41);
            this.lblReturnedTodayCount.TabIndex = 2;
            this.lblReturnedTodayCount.Text = "0";
            this.lblReturnedTodayCount.UseMnemonic = false;
            // 
            // lblSearchReturn
            // 
            this.lblSearchReturn.AutoSize = true;
            this.lblSearchReturn.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchReturn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchReturn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblSearchReturn.Location = new System.Drawing.Point(14, 119);
            this.lblSearchReturn.Name = "lblSearchReturn";
            this.lblSearchReturn.Size = new System.Drawing.Size(87, 15);
            this.lblSearchReturn.TabIndex = 4;
            this.lblSearchReturn.Text = "Search Return";
            this.lblSearchReturn.UseMnemonic = false;
            // 
            // txtSearchReturn
            // 
            this.txtSearchReturn.AccessibleName = "Search by return ID, borrower name, asset ID or equipment name";
            this.txtSearchReturn.BackColor = System.Drawing.Color.White;
            this.txtSearchReturn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchReturn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchReturn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtSearchReturn.Location = new System.Drawing.Point(14, 138);
            this.txtSearchReturn.Name = "txtSearchReturn";
            this.txtSearchReturn.Size = new System.Drawing.Size(365, 23);
            this.txtSearchReturn.TabIndex = 5;
            // 
            // lblReturnStatus
            // 
            this.lblReturnStatus.AutoSize = true;
            this.lblReturnStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblReturnStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReturnStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblReturnStatus.Location = new System.Drawing.Point(405, 119);
            this.lblReturnStatus.Name = "lblReturnStatus";
            this.lblReturnStatus.Size = new System.Drawing.Size(42, 15);
            this.lblReturnStatus.TabIndex = 6;
            this.lblReturnStatus.Text = "Status";
            this.lblReturnStatus.UseMnemonic = false;
            // 
            // cmbReturnStatus
            // 
            this.cmbReturnStatus.AccessibleName = "Status";
            this.cmbReturnStatus.BackColor = System.Drawing.Color.White;
            this.cmbReturnStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReturnStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbReturnStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbReturnStatus.FormattingEnabled = true;
            this.cmbReturnStatus.Items.AddRange(new object[] {
            "All Status",
            "Return Requested",
            "Issued",
            "Overdue",
            "Returned"});
            this.cmbReturnStatus.Location = new System.Drawing.Point(405, 138);
            this.cmbReturnStatus.Name = "cmbReturnStatus";
            this.cmbReturnStatus.Size = new System.Drawing.Size(240, 23);
            this.cmbReturnStatus.TabIndex = 7;
            // 
            // btnRefreshReturns
            // 
            this.btnRefreshReturns.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshReturns.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.btnRefreshReturns.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshReturns.FlatAppearance.BorderSize = 0;
            this.btnRefreshReturns.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            this.btnRefreshReturns.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(71)))), ((int)(((byte)(125)))));
            this.btnRefreshReturns.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshReturns.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshReturns.ForeColor = System.Drawing.Color.White;
            this.btnRefreshReturns.Location = new System.Drawing.Point(826, 138);
            this.btnRefreshReturns.Name = "btnRefreshReturns";
            this.btnRefreshReturns.Size = new System.Drawing.Size(130, 32);
            this.btnRefreshReturns.TabIndex = 8;
            this.btnRefreshReturns.Text = "Refresh";
            this.btnRefreshReturns.UseVisualStyleBackColor = false;
            // 
            // panelReturnTableCard
            // 
            this.panelReturnTableCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelReturnTableCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.panelReturnTableCard.Controls.Add(this.returnEquipmentDataGridView);
            this.panelReturnTableCard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelReturnTableCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelReturnTableCard.Location = new System.Drawing.Point(14, 179);
            this.panelReturnTableCard.Name = "panelReturnTableCard";
            this.panelReturnTableCard.Size = new System.Drawing.Size(942, 255);
            this.panelReturnTableCard.TabIndex = 9;
            // 
            // returnEquipmentDataGridView
            // 
            this.returnEquipmentDataGridView.AccessibleName = "Return records";
            this.returnEquipmentDataGridView.AllowUserToAddRows = false;
            this.returnEquipmentDataGridView.AllowUserToDeleteRows = false;
            this.returnEquipmentDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.returnEquipmentDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.returnEquipmentDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.returnEquipmentDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.returnEquipmentDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.returnEquipmentDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.returnEquipmentDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(6, 0, 3, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.returnEquipmentDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.returnEquipmentDataGridView.ColumnHeadersHeight = 35;
            this.returnEquipmentDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.returnEquipmentDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colReturnID,
            this.colBorrowerName,
            this.colAssetID,
            this.colEquipmentName,
            this.colIssueDate,
            this.colDueDate,
            this.colReturnRequestDate,
            this.colReturnStatus});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(6, 0, 3, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.returnEquipmentDataGridView.DefaultCellStyle = dataGridViewCellStyle3;
            this.returnEquipmentDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.returnEquipmentDataGridView.EnableHeadersVisualStyles = false;
            this.returnEquipmentDataGridView.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.returnEquipmentDataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.returnEquipmentDataGridView.Location = new System.Drawing.Point(0, 0);
            this.returnEquipmentDataGridView.MultiSelect = false;
            this.returnEquipmentDataGridView.Name = "returnEquipmentDataGridView";
            this.returnEquipmentDataGridView.ReadOnly = true;
            this.returnEquipmentDataGridView.RowHeadersVisible = false;
            this.returnEquipmentDataGridView.RowTemplate.Height = 30;
            this.returnEquipmentDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.returnEquipmentDataGridView.Size = new System.Drawing.Size(942, 255);
            this.returnEquipmentDataGridView.TabIndex = 0;
            // 
            // colReturnID
            // 
            this.colReturnID.FillWeight = 94F;
            this.colReturnID.HeaderText = "Return ID";
            this.colReturnID.MinimumWidth = 68;
            this.colReturnID.Name = "colReturnID";
            this.colReturnID.ReadOnly = true;
            this.colReturnID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colBorrowerName
            // 
            this.colBorrowerName.FillWeight = 118F;
            this.colBorrowerName.HeaderText = "Borrower";
            this.colBorrowerName.MinimumWidth = 68;
            this.colBorrowerName.Name = "colBorrowerName";
            this.colBorrowerName.ReadOnly = true;
            this.colBorrowerName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colAssetID
            // 
            this.colAssetID.FillWeight = 101F;
            this.colAssetID.HeaderText = "Asset ID";
            this.colAssetID.MinimumWidth = 68;
            this.colAssetID.Name = "colAssetID";
            this.colAssetID.ReadOnly = true;
            this.colAssetID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colEquipmentName
            // 
            this.colEquipmentName.FillWeight = 137F;
            this.colEquipmentName.HeaderText = "Equipment";
            this.colEquipmentName.MinimumWidth = 68;
            this.colEquipmentName.Name = "colEquipmentName";
            this.colEquipmentName.ReadOnly = true;
            this.colEquipmentName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colIssueDate
            // 
            this.colIssueDate.FillWeight = 108F;
            this.colIssueDate.HeaderText = "Issue Date";
            this.colIssueDate.MinimumWidth = 68;
            this.colIssueDate.Name = "colIssueDate";
            this.colIssueDate.ReadOnly = true;
            this.colIssueDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDueDate
            // 
            this.colDueDate.FillWeight = 107F;
            this.colDueDate.HeaderText = "Due Date";
            this.colDueDate.MinimumWidth = 68;
            this.colDueDate.Name = "colDueDate";
            this.colDueDate.ReadOnly = true;
            this.colDueDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colReturnRequestDate
            // 
            this.colReturnRequestDate.FillWeight = 133F;
            this.colReturnRequestDate.HeaderText = "Request Date";
            this.colReturnRequestDate.MinimumWidth = 68;
            this.colReturnRequestDate.Name = "colReturnRequestDate";
            this.colReturnRequestDate.ReadOnly = true;
            this.colReturnRequestDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colReturnStatus
            // 
            this.colReturnStatus.FillWeight = 144F;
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
            this.btnBack.Location = new System.Drawing.Point(14, 454);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(120, 38);
            this.btnBack.TabIndex = 10;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnViewReturnDetails
            // 
            this.btnViewReturnDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewReturnDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.btnViewReturnDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewReturnDetails.FlatAppearance.BorderSize = 0;
            this.btnViewReturnDetails.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            this.btnViewReturnDetails.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(71)))), ((int)(((byte)(125)))));
            this.btnViewReturnDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewReturnDetails.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewReturnDetails.ForeColor = System.Drawing.Color.White;
            this.btnViewReturnDetails.Location = new System.Drawing.Point(690, 454);
            this.btnViewReturnDetails.Name = "btnViewReturnDetails";
            this.btnViewReturnDetails.Size = new System.Drawing.Size(125, 38);
            this.btnViewReturnDetails.TabIndex = 11;
            this.btnViewReturnDetails.Text = "View Details";
            this.btnViewReturnDetails.UseVisualStyleBackColor = false;
            // 
            // ReturnEquipment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.ClientSize = new System.Drawing.Size(970, 586);
            this.Controls.Add(this.ReturnEquipmentContentPanel);
            this.Controls.Add(this.ReturnEquipmentHeaderPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReturnEquipment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetFlow — Return Equipment";
            this.Load += new System.EventHandler(this.ReturnEquipment_Load);
            this.ReturnEquipmentHeaderPanel.ResumeLayout(false);
            this.ReturnEquipmentHeaderPanel.PerformLayout();
            this.ReturnEquipmentContentPanel.ResumeLayout(false);
            this.ReturnEquipmentContentPanel.PerformLayout();
            this.panelPendingReturns.ResumeLayout(false);
            this.panelPendingReturns.PerformLayout();
            this.panelOverdueEquipment.ResumeLayout(false);
            this.panelOverdueEquipment.PerformLayout();
            this.panelReturnedToday.ResumeLayout(false);
            this.panelReturnedToday.PerformLayout();
            this.panelReturnTableCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.returnEquipmentDataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel ReturnEquipmentHeaderPanel;
        private System.Windows.Forms.Panel ReturnEquipmentContentPanel;
        private System.Windows.Forms.Label lblReturnEquipmentHeaderTitle;
        private System.Windows.Forms.Label lblReturnEquipmentDescription;
        private System.Windows.Forms.Panel panelPendingReturns;
        private System.Windows.Forms.Panel panelPendingReturnsColor;
        private System.Windows.Forms.Label lblPendingReturnsTitle;
        private System.Windows.Forms.Label lblPendingReturnsCount;
        private System.Windows.Forms.Panel panelOverdueEquipment;
        private System.Windows.Forms.Panel panelOverdueEquipmentColor;
        private System.Windows.Forms.Label lblOverdueEquipmentTitle;
        private System.Windows.Forms.Label lblOverdueEquipmentCount;
        private System.Windows.Forms.Panel panelReturnedToday;
        private System.Windows.Forms.Panel panelReturnedTodayColor;
        private System.Windows.Forms.Label lblReturnedTodayTitle;
        private System.Windows.Forms.Label lblReturnedTodayCount;
        private System.Windows.Forms.Label lblSearchReturn;
        private System.Windows.Forms.TextBox txtSearchReturn;
        private System.Windows.Forms.Label lblReturnStatus;
        private System.Windows.Forms.ComboBox cmbReturnStatus;
        private System.Windows.Forms.Button btnRefreshReturns;
        private System.Windows.Forms.Panel panelReturnTableCard;
        private System.Windows.Forms.DataGridView returnEquipmentDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReturnID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBorrowerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAssetID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEquipmentName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIssueDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDueDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReturnRequestDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReturnStatus;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnViewReturnDetails;
        private System.Windows.Forms.Button btnReceiveReturn;
    }
}



