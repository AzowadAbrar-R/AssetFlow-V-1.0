namespace p
{
    partial class BorrowerDashboard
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.BorrowerContentPanel = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.panelPendingRequests = new System.Windows.Forms.Panel();
            this.panelPendingRequestsColor = new System.Windows.Forms.Panel();
            this.lblPendingRequestsTitle = new System.Windows.Forms.Label();
            this.lblPendingRequestsCount = new System.Windows.Forms.Label();
            this.panelApprovedRequests = new System.Windows.Forms.Panel();
            this.panelApprovedRequestsColor = new System.Windows.Forms.Panel();
            this.lblApprovedRequestsTitle = new System.Windows.Forms.Label();
            this.lblApprovedRequestsCount = new System.Windows.Forms.Label();
            this.panelCurrentlyBorrowed = new System.Windows.Forms.Panel();
            this.panelCurrentlyBorrowedColor = new System.Windows.Forms.Panel();
            this.lblCurrentlyBorrowedTitle = new System.Windows.Forms.Label();
            this.lblCurrentlyBorrowedCount = new System.Windows.Forms.Label();
            this.panelOverdueEquipment = new System.Windows.Forms.Panel();
            this.panelOverdueEquipmentColor = new System.Windows.Forms.Panel();
            this.lblOverdueEquipmentTitle = new System.Windows.Forms.Label();
            this.lblOverdueEquipmentCount = new System.Windows.Forms.Label();
            this.lblRecentRequestsTitle = new System.Windows.Forms.Label();
            this.btnViewAllRequests = new System.Windows.Forms.Button();
            this.myRecentRequestsDataGridView = new System.Windows.Forms.DataGridView();
            this.BorrowerHeaderPanel = new System.Windows.Forms.Panel();
            this.lblUserID = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblBorrowerHeaderTitle = new System.Windows.Forms.Label();
            this.BorrowerSidebarPanel = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnEquipmentDemands = new System.Windows.Forms.Button();
            this.btnReturnsDamageReports = new System.Windows.Forms.Button();
            this.btnBorrowingHistory = new System.Windows.Forms.Button();
            this.btnMyBorrowedEquipment = new System.Windows.Forms.Button();
            this.btnMyRequests = new System.Windows.Forms.Button();
            this.btnMyCart = new System.Windows.Forms.Button();
            this.btnEquipmentCatalogue = new System.Windows.Forms.Button();
            this.lblBorrowerRole = new System.Windows.Forms.Label();
            this.picAssetFlowLogo = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.BorrowerContentPanel.SuspendLayout();
            this.panelPendingRequests.SuspendLayout();
            this.panelApprovedRequests.SuspendLayout();
            this.panelCurrentlyBorrowed.SuspendLayout();
            this.panelOverdueEquipment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.myRecentRequestsDataGridView)).BeginInit();
            this.BorrowerHeaderPanel.SuspendLayout();
            this.BorrowerSidebarPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAssetFlowLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.panel1.Controls.Add(this.BorrowerContentPanel);
            this.panel1.Controls.Add(this.BorrowerHeaderPanel);
            this.panel1.Controls.Add(this.BorrowerSidebarPanel);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(970, 586);
            this.panel1.TabIndex = 0;
            // 
            // BorrowerContentPanel
            // 
            this.BorrowerContentPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.BorrowerContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.BorrowerContentPanel.Controls.Add(this.lblWelcome);
            this.BorrowerContentPanel.Controls.Add(this.lblDescription);
            this.BorrowerContentPanel.Controls.Add(this.panelPendingRequests);
            this.BorrowerContentPanel.Controls.Add(this.panelApprovedRequests);
            this.BorrowerContentPanel.Controls.Add(this.panelCurrentlyBorrowed);
            this.BorrowerContentPanel.Controls.Add(this.panelOverdueEquipment);
            this.BorrowerContentPanel.Controls.Add(this.lblRecentRequestsTitle);
            this.BorrowerContentPanel.Controls.Add(this.btnViewAllRequests);
            this.BorrowerContentPanel.Controls.Add(this.myRecentRequestsDataGridView);
            this.BorrowerContentPanel.Location = new System.Drawing.Point(164, 64);
            this.BorrowerContentPanel.Name = "BorrowerContentPanel";
            this.BorrowerContentPanel.Size = new System.Drawing.Size(806, 522);
            this.BorrowerContentPanel.TabIndex = 3;
            // 
            // lblWelcome
            // 
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblWelcome.Location = new System.Drawing.Point(23, 12);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(500, 35);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome to AssetFlow";
            // 
            // lblDescription
            // 
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblDescription.Location = new System.Drawing.Point(25, 48);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(750, 22);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Manage your equipment requests and borrowing activity.";
            // 
            // panelPendingRequests
            // 
            this.panelPendingRequests.BackColor = System.Drawing.Color.White;
            this.panelPendingRequests.Controls.Add(this.panelPendingRequestsColor);
            this.panelPendingRequests.Controls.Add(this.lblPendingRequestsTitle);
            this.panelPendingRequests.Controls.Add(this.lblPendingRequestsCount);
            this.panelPendingRequests.Location = new System.Drawing.Point(20, 85);
            this.panelPendingRequests.Name = "panelPendingRequests";
            this.panelPendingRequests.Size = new System.Drawing.Size(180, 81);
            this.panelPendingRequests.TabIndex = 2;
            // 
            // panelPendingRequestsColor
            // 
            this.panelPendingRequestsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.panelPendingRequestsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelPendingRequestsColor.Location = new System.Drawing.Point(0, 0);
            this.panelPendingRequestsColor.Name = "panelPendingRequestsColor";
            this.panelPendingRequestsColor.Size = new System.Drawing.Size(5, 81);
            this.panelPendingRequestsColor.TabIndex = 0;
            // 
            // lblPendingRequestsTitle
            // 
            this.lblPendingRequestsTitle.AutoSize = true;
            this.lblPendingRequestsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPendingRequestsTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPendingRequestsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblPendingRequestsTitle.Location = new System.Drawing.Point(15, 10);
            this.lblPendingRequestsTitle.Name = "lblPendingRequestsTitle";
            this.lblPendingRequestsTitle.Size = new System.Drawing.Size(112, 17);
            this.lblPendingRequestsTitle.TabIndex = 1;
            this.lblPendingRequestsTitle.Text = "Pending Requests";
            // 
            // lblPendingRequestsCount
            // 
            this.lblPendingRequestsCount.AutoSize = true;
            this.lblPendingRequestsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblPendingRequestsCount.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold);
            this.lblPendingRequestsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblPendingRequestsCount.Location = new System.Drawing.Point(11, 29);
            this.lblPendingRequestsCount.Name = "lblPendingRequestsCount";
            this.lblPendingRequestsCount.Size = new System.Drawing.Size(40, 46);
            this.lblPendingRequestsCount.TabIndex = 2;
            this.lblPendingRequestsCount.Text = "0";
            // 
            // panelApprovedRequests
            // 
            this.panelApprovedRequests.BackColor = System.Drawing.Color.White;
            this.panelApprovedRequests.Controls.Add(this.panelApprovedRequestsColor);
            this.panelApprovedRequests.Controls.Add(this.lblApprovedRequestsTitle);
            this.panelApprovedRequests.Controls.Add(this.lblApprovedRequestsCount);
            this.panelApprovedRequests.Location = new System.Drawing.Point(213, 85);
            this.panelApprovedRequests.Name = "panelApprovedRequests";
            this.panelApprovedRequests.Size = new System.Drawing.Size(180, 81);
            this.panelApprovedRequests.TabIndex = 3;
            // 
            // panelApprovedRequestsColor
            // 
            this.panelApprovedRequestsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(69)))));
            this.panelApprovedRequestsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelApprovedRequestsColor.Location = new System.Drawing.Point(0, 0);
            this.panelApprovedRequestsColor.Name = "panelApprovedRequestsColor";
            this.panelApprovedRequestsColor.Size = new System.Drawing.Size(5, 81);
            this.panelApprovedRequestsColor.TabIndex = 0;
            // 
            // lblApprovedRequestsTitle
            // 
            this.lblApprovedRequestsTitle.AutoSize = true;
            this.lblApprovedRequestsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblApprovedRequestsTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblApprovedRequestsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblApprovedRequestsTitle.Location = new System.Drawing.Point(15, 10);
            this.lblApprovedRequestsTitle.Name = "lblApprovedRequestsTitle";
            this.lblApprovedRequestsTitle.Size = new System.Drawing.Size(123, 17);
            this.lblApprovedRequestsTitle.TabIndex = 1;
            this.lblApprovedRequestsTitle.Text = "Approved Requests";
            // 
            // lblApprovedRequestsCount
            // 
            this.lblApprovedRequestsCount.AutoSize = true;
            this.lblApprovedRequestsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblApprovedRequestsCount.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold);
            this.lblApprovedRequestsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblApprovedRequestsCount.Location = new System.Drawing.Point(11, 29);
            this.lblApprovedRequestsCount.Name = "lblApprovedRequestsCount";
            this.lblApprovedRequestsCount.Size = new System.Drawing.Size(40, 46);
            this.lblApprovedRequestsCount.TabIndex = 2;
            this.lblApprovedRequestsCount.Text = "0";
            // 
            // panelCurrentlyBorrowed
            // 
            this.panelCurrentlyBorrowed.BackColor = System.Drawing.Color.White;
            this.panelCurrentlyBorrowed.Controls.Add(this.panelCurrentlyBorrowedColor);
            this.panelCurrentlyBorrowed.Controls.Add(this.lblCurrentlyBorrowedTitle);
            this.panelCurrentlyBorrowed.Controls.Add(this.lblCurrentlyBorrowedCount);
            this.panelCurrentlyBorrowed.Location = new System.Drawing.Point(406, 85);
            this.panelCurrentlyBorrowed.Name = "panelCurrentlyBorrowed";
            this.panelCurrentlyBorrowed.Size = new System.Drawing.Size(180, 81);
            this.panelCurrentlyBorrowed.TabIndex = 4;
            // 
            // panelCurrentlyBorrowedColor
            // 
            this.panelCurrentlyBorrowedColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.panelCurrentlyBorrowedColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelCurrentlyBorrowedColor.Location = new System.Drawing.Point(0, 0);
            this.panelCurrentlyBorrowedColor.Name = "panelCurrentlyBorrowedColor";
            this.panelCurrentlyBorrowedColor.Size = new System.Drawing.Size(5, 81);
            this.panelCurrentlyBorrowedColor.TabIndex = 0;
            // 
            // lblCurrentlyBorrowedTitle
            // 
            this.lblCurrentlyBorrowedTitle.AutoSize = true;
            this.lblCurrentlyBorrowedTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblCurrentlyBorrowedTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCurrentlyBorrowedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblCurrentlyBorrowedTitle.Location = new System.Drawing.Point(15, 10);
            this.lblCurrentlyBorrowedTitle.Name = "lblCurrentlyBorrowedTitle";
            this.lblCurrentlyBorrowedTitle.Size = new System.Drawing.Size(110, 15);
            this.lblCurrentlyBorrowedTitle.TabIndex = 1;
            this.lblCurrentlyBorrowedTitle.Text = "Currently Borrowed";
            // 
            // lblCurrentlyBorrowedCount
            // 
            this.lblCurrentlyBorrowedCount.AutoSize = true;
            this.lblCurrentlyBorrowedCount.BackColor = System.Drawing.Color.Transparent;
            this.lblCurrentlyBorrowedCount.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold);
            this.lblCurrentlyBorrowedCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblCurrentlyBorrowedCount.Location = new System.Drawing.Point(11, 29);
            this.lblCurrentlyBorrowedCount.Name = "lblCurrentlyBorrowedCount";
            this.lblCurrentlyBorrowedCount.Size = new System.Drawing.Size(40, 46);
            this.lblCurrentlyBorrowedCount.TabIndex = 2;
            this.lblCurrentlyBorrowedCount.Text = "0";
            // 
            // panelOverdueEquipment
            // 
            this.panelOverdueEquipment.BackColor = System.Drawing.Color.White;
            this.panelOverdueEquipment.Controls.Add(this.panelOverdueEquipmentColor);
            this.panelOverdueEquipment.Controls.Add(this.lblOverdueEquipmentTitle);
            this.panelOverdueEquipment.Controls.Add(this.lblOverdueEquipmentCount);
            this.panelOverdueEquipment.Location = new System.Drawing.Point(599, 85);
            this.panelOverdueEquipment.Name = "panelOverdueEquipment";
            this.panelOverdueEquipment.Size = new System.Drawing.Size(180, 81);
            this.panelOverdueEquipment.TabIndex = 5;
            // 
            // panelOverdueEquipmentColor
            // 
            this.panelOverdueEquipmentColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(35)))), ((int)(((byte)(24)))));
            this.panelOverdueEquipmentColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelOverdueEquipmentColor.Location = new System.Drawing.Point(0, 0);
            this.panelOverdueEquipmentColor.Name = "panelOverdueEquipmentColor";
            this.panelOverdueEquipmentColor.Size = new System.Drawing.Size(5, 81);
            this.panelOverdueEquipmentColor.TabIndex = 0;
            // 
            // lblOverdueEquipmentTitle
            // 
            this.lblOverdueEquipmentTitle.AutoSize = true;
            this.lblOverdueEquipmentTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblOverdueEquipmentTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblOverdueEquipmentTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblOverdueEquipmentTitle.Location = new System.Drawing.Point(15, 10);
            this.lblOverdueEquipmentTitle.Name = "lblOverdueEquipmentTitle";
            this.lblOverdueEquipmentTitle.Size = new System.Drawing.Size(113, 15);
            this.lblOverdueEquipmentTitle.TabIndex = 1;
            this.lblOverdueEquipmentTitle.Text = "Overdue Equipment";
            // 
            // lblOverdueEquipmentCount
            // 
            this.lblOverdueEquipmentCount.AutoSize = true;
            this.lblOverdueEquipmentCount.BackColor = System.Drawing.Color.Transparent;
            this.lblOverdueEquipmentCount.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold);
            this.lblOverdueEquipmentCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblOverdueEquipmentCount.Location = new System.Drawing.Point(11, 29);
            this.lblOverdueEquipmentCount.Name = "lblOverdueEquipmentCount";
            this.lblOverdueEquipmentCount.Size = new System.Drawing.Size(40, 46);
            this.lblOverdueEquipmentCount.TabIndex = 2;
            this.lblOverdueEquipmentCount.Text = "0";
            // 
            // lblRecentRequestsTitle
            // 
            this.lblRecentRequestsTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblRecentRequestsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblRecentRequestsTitle.Location = new System.Drawing.Point(24, 180);
            this.lblRecentRequestsTitle.Name = "lblRecentRequestsTitle";
            this.lblRecentRequestsTitle.Size = new System.Drawing.Size(300, 30);
            this.lblRecentRequestsTitle.TabIndex = 6;
            this.lblRecentRequestsTitle.Text = "Recent Requests";
            // 
            // btnViewAllRequests
            // 
            this.btnViewAllRequests.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewAllRequests.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.btnViewAllRequests.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewAllRequests.FlatAppearance.BorderSize = 0;
            this.btnViewAllRequests.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            this.btnViewAllRequests.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(71)))), ((int)(((byte)(125)))));
            this.btnViewAllRequests.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewAllRequests.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnViewAllRequests.ForeColor = System.Drawing.Color.White;
            this.btnViewAllRequests.Location = new System.Drawing.Point(682, 180);
            this.btnViewAllRequests.Name = "btnViewAllRequests";
            this.btnViewAllRequests.Size = new System.Drawing.Size(100, 28);
            this.btnViewAllRequests.TabIndex = 7;
            this.btnViewAllRequests.Text = "View All";
            this.btnViewAllRequests.UseVisualStyleBackColor = false;
            this.btnViewAllRequests.Click += new System.EventHandler(this.btnViewAllRequests_Click);
            // 
            // myRecentRequestsDataGridView
            // 
            this.myRecentRequestsDataGridView.AllowUserToAddRows = false;
            this.myRecentRequestsDataGridView.AllowUserToDeleteRows = false;
            this.myRecentRequestsDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(249)))));
            this.myRecentRequestsDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.myRecentRequestsDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.myRecentRequestsDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.myRecentRequestsDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.myRecentRequestsDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.myRecentRequestsDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.myRecentRequestsDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.myRecentRequestsDataGridView.ColumnHeadersHeight = 36;
            this.myRecentRequestsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.myRecentRequestsDataGridView.DefaultCellStyle = dataGridViewCellStyle9;
            this.myRecentRequestsDataGridView.EnableHeadersVisualStyles = false;
            this.myRecentRequestsDataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.myRecentRequestsDataGridView.Location = new System.Drawing.Point(24, 218);
            this.myRecentRequestsDataGridView.MultiSelect = false;
            this.myRecentRequestsDataGridView.Name = "myRecentRequestsDataGridView";
            this.myRecentRequestsDataGridView.ReadOnly = true;
            this.myRecentRequestsDataGridView.RowHeadersVisible = false;
            this.myRecentRequestsDataGridView.RowTemplate.Height = 32;
            this.myRecentRequestsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.myRecentRequestsDataGridView.Size = new System.Drawing.Size(758, 270);
            this.myRecentRequestsDataGridView.TabIndex = 8;
            this.myRecentRequestsDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.myRecentRequestsDataGridView_CellContentClick);
            // 
            // BorrowerHeaderPanel
            // 
            this.BorrowerHeaderPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.BorrowerHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.BorrowerHeaderPanel.Controls.Add(this.lblUserID);
            this.BorrowerHeaderPanel.Controls.Add(this.lblUserName);
            this.BorrowerHeaderPanel.Controls.Add(this.lblBorrowerHeaderTitle);
            this.BorrowerHeaderPanel.Location = new System.Drawing.Point(164, 0);
            this.BorrowerHeaderPanel.Name = "BorrowerHeaderPanel";
            this.BorrowerHeaderPanel.Size = new System.Drawing.Size(806, 64);
            this.BorrowerHeaderPanel.TabIndex = 2;
            // 
            // lblUserID
            // 
            this.lblUserID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserID.BackColor = System.Drawing.Color.Transparent;
            this.lblUserID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUserID.ForeColor = System.Drawing.Color.White;
            this.lblUserID.Location = new System.Drawing.Point(510, 35);
            this.lblUserID.Name = "lblUserID";
            this.lblUserID.Size = new System.Drawing.Size(272, 20);
            this.lblUserID.TabIndex = 2;
            this.lblUserID.Text = "User ID:";
            this.lblUserID.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblUserName
            // 
            this.lblUserName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserName.BackColor = System.Drawing.Color.Transparent;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblUserName.ForeColor = System.Drawing.Color.White;
            this.lblUserName.Location = new System.Drawing.Point(510, 10);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(272, 25);
            this.lblUserName.TabIndex = 1;
            this.lblUserName.Text = "Full Name";
            this.lblUserName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblBorrowerHeaderTitle
            // 
            this.lblBorrowerHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblBorrowerHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblBorrowerHeaderTitle.Location = new System.Drawing.Point(20, 16);
            this.lblBorrowerHeaderTitle.Name = "lblBorrowerHeaderTitle";
            this.lblBorrowerHeaderTitle.Size = new System.Drawing.Size(390, 32);
            this.lblBorrowerHeaderTitle.TabIndex = 0;
            this.lblBorrowerHeaderTitle.Text = "Borrower Dashboard";
            this.lblBorrowerHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // BorrowerSidebarPanel
            // 
            this.BorrowerSidebarPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.BorrowerSidebarPanel.Controls.Add(this.btnLogout);
            this.BorrowerSidebarPanel.Controls.Add(this.btnEquipmentDemands);
            this.BorrowerSidebarPanel.Controls.Add(this.btnReturnsDamageReports);
            this.BorrowerSidebarPanel.Controls.Add(this.btnBorrowingHistory);
            this.BorrowerSidebarPanel.Controls.Add(this.btnMyBorrowedEquipment);
            this.BorrowerSidebarPanel.Controls.Add(this.btnMyRequests);
            this.BorrowerSidebarPanel.Controls.Add(this.btnMyCart);
            this.BorrowerSidebarPanel.Controls.Add(this.btnEquipmentCatalogue);
            this.BorrowerSidebarPanel.Controls.Add(this.lblBorrowerRole);
            this.BorrowerSidebarPanel.Controls.Add(this.picAssetFlowLogo);
            this.BorrowerSidebarPanel.Location = new System.Drawing.Point(0, 0);
            this.BorrowerSidebarPanel.Name = "BorrowerSidebarPanel";
            this.BorrowerSidebarPanel.Size = new System.Drawing.Size(164, 586);
            this.BorrowerSidebarPanel.TabIndex = 1;
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(65)))), ((int)(((byte)(72)))));
            this.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(83)))), ((int)(((byte)(92)))));
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(8, 536);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnLogout.Size = new System.Drawing.Size(148, 38);
            this.btnLogout.TabIndex = 10;
            this.btnLogout.Text = "Logout";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnEquipmentDemands
            // 
            this.btnEquipmentDemands.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.btnEquipmentDemands.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEquipmentDemands.FlatAppearance.BorderSize = 0;
            this.btnEquipmentDemands.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.btnEquipmentDemands.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(89)))));
            this.btnEquipmentDemands.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEquipmentDemands.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this.btnEquipmentDemands.ForeColor = System.Drawing.Color.White;
            this.btnEquipmentDemands.Location = new System.Drawing.Point(8, 464);
            this.btnEquipmentDemands.Name = "btnEquipmentDemands";
            this.btnEquipmentDemands.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnEquipmentDemands.Size = new System.Drawing.Size(148, 36);
            this.btnEquipmentDemands.TabIndex = 9;
            this.btnEquipmentDemands.Text = "Equipment Demands";
            this.btnEquipmentDemands.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEquipmentDemands.UseVisualStyleBackColor = false;
            this.btnEquipmentDemands.Click += new System.EventHandler(this.btnEquipmentDemands_Click_1);
            // 
            // btnReturnsDamageReports
            // 
            this.btnReturnsDamageReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.btnReturnsDamageReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReturnsDamageReports.FlatAppearance.BorderSize = 0;
            this.btnReturnsDamageReports.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.btnReturnsDamageReports.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(89)))));
            this.btnReturnsDamageReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturnsDamageReports.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.btnReturnsDamageReports.ForeColor = System.Drawing.Color.White;
            this.btnReturnsDamageReports.Location = new System.Drawing.Point(8, 426);
            this.btnReturnsDamageReports.Name = "btnReturnsDamageReports";
            this.btnReturnsDamageReports.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnReturnsDamageReports.Size = new System.Drawing.Size(148, 36);
            this.btnReturnsDamageReports.TabIndex = 8;
            this.btnReturnsDamageReports.Text = "Returns and Damage Reports";
            this.btnReturnsDamageReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReturnsDamageReports.UseVisualStyleBackColor = false;
            this.btnReturnsDamageReports.Click += new System.EventHandler(this.btnReturnsDamageReports_Click_1);
            // 
            // btnBorrowingHistory
            // 
            this.btnBorrowingHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.btnBorrowingHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBorrowingHistory.FlatAppearance.BorderSize = 0;
            this.btnBorrowingHistory.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.btnBorrowingHistory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(89)))));
            this.btnBorrowingHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBorrowingHistory.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this.btnBorrowingHistory.ForeColor = System.Drawing.Color.White;
            this.btnBorrowingHistory.Location = new System.Drawing.Point(8, 388);
            this.btnBorrowingHistory.Name = "btnBorrowingHistory";
            this.btnBorrowingHistory.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnBorrowingHistory.Size = new System.Drawing.Size(148, 36);
            this.btnBorrowingHistory.TabIndex = 7;
            this.btnBorrowingHistory.Text = "Borrowing History";
            this.btnBorrowingHistory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBorrowingHistory.UseVisualStyleBackColor = false;
            this.btnBorrowingHistory.Click += new System.EventHandler(this.btnBorrowingHistory_Click_1);
            // 
            // btnMyBorrowedEquipment
            // 
            this.btnMyBorrowedEquipment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.btnMyBorrowedEquipment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMyBorrowedEquipment.FlatAppearance.BorderSize = 0;
            this.btnMyBorrowedEquipment.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.btnMyBorrowedEquipment.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(89)))));
            this.btnMyBorrowedEquipment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMyBorrowedEquipment.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnMyBorrowedEquipment.ForeColor = System.Drawing.Color.White;
            this.btnMyBorrowedEquipment.Location = new System.Drawing.Point(8, 350);
            this.btnMyBorrowedEquipment.Name = "btnMyBorrowedEquipment";
            this.btnMyBorrowedEquipment.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnMyBorrowedEquipment.Size = new System.Drawing.Size(148, 36);
            this.btnMyBorrowedEquipment.TabIndex = 6;
            this.btnMyBorrowedEquipment.Text = "My Borrowed Equipment";
            this.btnMyBorrowedEquipment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMyBorrowedEquipment.UseVisualStyleBackColor = false;
            this.btnMyBorrowedEquipment.Click += new System.EventHandler(this.btnMyBorrowedEquipment_Click);
            // 
            // btnMyRequests
            // 
            this.btnMyRequests.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.btnMyRequests.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMyRequests.FlatAppearance.BorderSize = 0;
            this.btnMyRequests.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.btnMyRequests.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(89)))));
            this.btnMyRequests.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMyRequests.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnMyRequests.ForeColor = System.Drawing.Color.White;
            this.btnMyRequests.Location = new System.Drawing.Point(8, 312);
            this.btnMyRequests.Name = "btnMyRequests";
            this.btnMyRequests.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnMyRequests.Size = new System.Drawing.Size(148, 36);
            this.btnMyRequests.TabIndex = 5;
            this.btnMyRequests.Text = "My Requests";
            this.btnMyRequests.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMyRequests.UseVisualStyleBackColor = false;
            this.btnMyRequests.Click += new System.EventHandler(this.btnMyRequests_Click);
            // 
            // btnMyCart
            // 
            this.btnMyCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.btnMyCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMyCart.FlatAppearance.BorderSize = 0;
            this.btnMyCart.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.btnMyCart.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(89)))));
            this.btnMyCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMyCart.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnMyCart.ForeColor = System.Drawing.Color.White;
            this.btnMyCart.Location = new System.Drawing.Point(8, 274);
            this.btnMyCart.Name = "btnMyCart";
            this.btnMyCart.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnMyCart.Size = new System.Drawing.Size(148, 36);
            this.btnMyCart.TabIndex = 4;
            this.btnMyCart.Text = "My Cart";
            this.btnMyCart.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMyCart.UseVisualStyleBackColor = false;
            this.btnMyCart.Click += new System.EventHandler(this.btnMyCart_Click);
            // 
            // btnEquipmentCatalogue
            // 
            this.btnEquipmentCatalogue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.btnEquipmentCatalogue.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEquipmentCatalogue.FlatAppearance.BorderSize = 0;
            this.btnEquipmentCatalogue.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.btnEquipmentCatalogue.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(89)))));
            this.btnEquipmentCatalogue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEquipmentCatalogue.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnEquipmentCatalogue.ForeColor = System.Drawing.Color.White;
            this.btnEquipmentCatalogue.Location = new System.Drawing.Point(8, 236);
            this.btnEquipmentCatalogue.Name = "btnEquipmentCatalogue";
            this.btnEquipmentCatalogue.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnEquipmentCatalogue.Size = new System.Drawing.Size(148, 36);
            this.btnEquipmentCatalogue.TabIndex = 3;
            this.btnEquipmentCatalogue.Text = "Equipment Catalogue";
            this.btnEquipmentCatalogue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEquipmentCatalogue.UseVisualStyleBackColor = false;
            this.btnEquipmentCatalogue.Click += new System.EventHandler(this.btnEquipmentCatalogue_Click);
            // 
            // lblBorrowerRole
            // 
            this.lblBorrowerRole.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblBorrowerRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.lblBorrowerRole.Location = new System.Drawing.Point(8, 119);
            this.lblBorrowerRole.Name = "lblBorrowerRole";
            this.lblBorrowerRole.Size = new System.Drawing.Size(148, 20);
            this.lblBorrowerRole.TabIndex = 1;
            this.lblBorrowerRole.Text = "BORROWER";
            this.lblBorrowerRole.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // picAssetFlowLogo
            // 
            this.picAssetFlowLogo.Image = global::p.Properties.Resources.Logo;
            this.picAssetFlowLogo.Location = new System.Drawing.Point(7, 8);
            this.picAssetFlowLogo.Name = "picAssetFlowLogo";
            this.picAssetFlowLogo.Size = new System.Drawing.Size(150, 108);
            this.picAssetFlowLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAssetFlowLogo.TabIndex = 0;
            this.picAssetFlowLogo.TabStop = false;
            // 
            // BorrowerDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.ClientSize = new System.Drawing.Size(970, 586);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BorrowerDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetFlow — Borrower Dashboard";
            this.Load += new System.EventHandler(this.BorrowerDashboard_Load);
            this.panel1.ResumeLayout(false);
            this.BorrowerContentPanel.ResumeLayout(false);
            this.panelPendingRequests.ResumeLayout(false);
            this.panelPendingRequests.PerformLayout();
            this.panelApprovedRequests.ResumeLayout(false);
            this.panelApprovedRequests.PerformLayout();
            this.panelCurrentlyBorrowed.ResumeLayout(false);
            this.panelCurrentlyBorrowed.PerformLayout();
            this.panelOverdueEquipment.ResumeLayout(false);
            this.panelOverdueEquipment.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.myRecentRequestsDataGridView)).EndInit();
            this.BorrowerHeaderPanel.ResumeLayout(false);
            this.BorrowerSidebarPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picAssetFlowLogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel BorrowerSidebarPanel;
        private System.Windows.Forms.Panel BorrowerHeaderPanel;
        private System.Windows.Forms.Panel BorrowerContentPanel;
        private System.Windows.Forms.PictureBox picAssetFlowLogo;
        private System.Windows.Forms.Label lblBorrowerRole;
        private System.Windows.Forms.Button btnEquipmentCatalogue;
        private System.Windows.Forms.Button btnMyCart;
        private System.Windows.Forms.Button btnMyRequests;
        private System.Windows.Forms.Button btnMyBorrowedEquipment;
        private System.Windows.Forms.Button btnBorrowingHistory;
        private System.Windows.Forms.Button btnReturnsDamageReports;
        private System.Windows.Forms.Button btnEquipmentDemands;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblBorrowerHeaderTitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel panelPendingRequests;
        private System.Windows.Forms.Panel panelPendingRequestsColor;
        private System.Windows.Forms.Label lblPendingRequestsTitle;
        private System.Windows.Forms.Label lblPendingRequestsCount;
        private System.Windows.Forms.Panel panelApprovedRequests;
        private System.Windows.Forms.Panel panelApprovedRequestsColor;
        private System.Windows.Forms.Label lblApprovedRequestsTitle;
        private System.Windows.Forms.Label lblApprovedRequestsCount;
        private System.Windows.Forms.Panel panelCurrentlyBorrowed;
        private System.Windows.Forms.Panel panelCurrentlyBorrowedColor;
        private System.Windows.Forms.Label lblCurrentlyBorrowedTitle;
        private System.Windows.Forms.Label lblCurrentlyBorrowedCount;
        private System.Windows.Forms.Panel panelOverdueEquipment;
        private System.Windows.Forms.Panel panelOverdueEquipmentColor;
        private System.Windows.Forms.Label lblOverdueEquipmentTitle;
        private System.Windows.Forms.Label lblOverdueEquipmentCount;
        private System.Windows.Forms.Label lblRecentRequestsTitle;
        private System.Windows.Forms.Button btnViewAllRequests;
        private System.Windows.Forms.DataGridView myRecentRequestsDataGridView;
        private System.Windows.Forms.Label lblUserID;
        private System.Windows.Forms.Label lblUserName;
    }
}
