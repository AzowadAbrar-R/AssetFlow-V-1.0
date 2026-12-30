using System.Drawing;
using System.Windows.Forms;

namespace p
{
    partial class AdminDashboard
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.AdminSidebarPanel = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnDemands = new System.Windows.Forms.Button();
            this.btnInventory = new System.Windows.Forms.Button();
            this.btnCreateStaff = new System.Windows.Forms.Button();
            this.btnManageUsers = new System.Windows.Forms.Button();
            this.btnStaffRequests = new System.Windows.Forms.Button();
            this.picAssetFlowLogo = new System.Windows.Forms.PictureBox();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.AdmincontentPanel = new System.Windows.Forms.Panel();
            this.staffRequestsDataGridView = new System.Windows.Forms.DataGridView();
            this.lblPendingStaffRequests = new System.Windows.Forms.Label();
            this.panelEquipmentDemands = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panelTotalEquipment = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panelStaffRequests = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panelTotalUsers = new System.Windows.Forms.Panel();
            this.lblTotalUsersTitle = new System.Windows.Forms.Label();
            this.lblTotalUsersCount = new System.Windows.Forms.Label();
            this.panelUsersColor = new System.Windows.Forms.Panel();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.AdminHeaderPanel = new System.Windows.Forms.Panel();
            this.lblUserID = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.AdminSidebarPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAssetFlowLogo)).BeginInit();
            this.mainPanel.SuspendLayout();
            this.AdmincontentPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.staffRequestsDataGridView)).BeginInit();
            this.panelEquipmentDemands.SuspendLayout();
            this.panelTotalEquipment.SuspendLayout();
            this.panelStaffRequests.SuspendLayout();
            this.panelTotalUsers.SuspendLayout();
            this.AdminHeaderPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // AdminSidebarPanel
            // 
            this.AdminSidebarPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.AdminSidebarPanel.Controls.Add(this.btnLogout);
            this.AdminSidebarPanel.Controls.Add(this.btnDemands);
            this.AdminSidebarPanel.Controls.Add(this.btnInventory);
            this.AdminSidebarPanel.Controls.Add(this.btnCreateStaff);
            this.AdminSidebarPanel.Controls.Add(this.btnManageUsers);
            this.AdminSidebarPanel.Controls.Add(this.btnStaffRequests);
            this.AdminSidebarPanel.Controls.Add(this.picAssetFlowLogo);
            this.AdminSidebarPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.AdminSidebarPanel.Location = new System.Drawing.Point(0, 0);
            this.AdminSidebarPanel.Margin = new System.Windows.Forms.Padding(2);
            this.AdminSidebarPanel.Name = "AdminSidebarPanel";
            this.AdminSidebarPanel.Size = new System.Drawing.Size(164, 586);
            this.AdminSidebarPanel.TabIndex = 12;
            this.AdminSidebarPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.AdminSidebarPanel_Paint);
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
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(9, 529);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(2);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnLogout.Size = new System.Drawing.Size(148, 36);
            this.btnLogout.TabIndex = 12;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnDemands
            // 
            this.btnDemands.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDemands.FlatAppearance.BorderSize = 0;
            this.btnDemands.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.btnDemands.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(89)))));
            this.btnDemands.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDemands.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDemands.ForeColor = System.Drawing.Color.White;
            this.btnDemands.Location = new System.Drawing.Point(8, 456);
            this.btnDemands.Margin = new System.Windows.Forms.Padding(2);
            this.btnDemands.Name = "btnDemands";
            this.btnDemands.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnDemands.Size = new System.Drawing.Size(150, 39);
            this.btnDemands.TabIndex = 11;
            this.btnDemands.Text = "Equipment Demands";
            this.btnDemands.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDemands.UseVisualStyleBackColor = false;
            this.btnDemands.Click += new System.EventHandler(this.btnDemands_Click);
            // 
            // btnInventory
            // 
            this.btnInventory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInventory.FlatAppearance.BorderSize = 0;
            this.btnInventory.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.btnInventory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(89)))));
            this.btnInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnInventory.ForeColor = System.Drawing.Color.White;
            this.btnInventory.Location = new System.Drawing.Point(8, 408);
            this.btnInventory.Margin = new System.Windows.Forms.Padding(2);
            this.btnInventory.Name = "btnInventory";
            this.btnInventory.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnInventory.Size = new System.Drawing.Size(150, 39);
            this.btnInventory.TabIndex = 10;
            this.btnInventory.Text = "Equipment Inventory";
            this.btnInventory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInventory.UseVisualStyleBackColor = false;
            this.btnInventory.Click += new System.EventHandler(this.btnInventory_Click);
            // 
            // btnCreateStaff
            // 
            this.btnCreateStaff.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateStaff.FlatAppearance.BorderSize = 0;
            this.btnCreateStaff.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.btnCreateStaff.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(89)))));
            this.btnCreateStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateStaff.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold);
            this.btnCreateStaff.ForeColor = System.Drawing.Color.White;
            this.btnCreateStaff.Location = new System.Drawing.Point(8, 361);
            this.btnCreateStaff.Margin = new System.Windows.Forms.Padding(2);
            this.btnCreateStaff.Name = "btnCreateStaff";
            this.btnCreateStaff.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnCreateStaff.Size = new System.Drawing.Size(150, 39);
            this.btnCreateStaff.TabIndex = 9;
            this.btnCreateStaff.Text = "Create User";
            this.btnCreateStaff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCreateStaff.UseVisualStyleBackColor = false;
            this.btnCreateStaff.Click += new System.EventHandler(this.btnCreateStaff_Click);
            // 
            // btnManageUsers
            // 
            this.btnManageUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnManageUsers.FlatAppearance.BorderSize = 0;
            this.btnManageUsers.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.btnManageUsers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(89)))));
            this.btnManageUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageUsers.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold);
            this.btnManageUsers.ForeColor = System.Drawing.Color.White;
            this.btnManageUsers.Location = new System.Drawing.Point(8, 314);
            this.btnManageUsers.Margin = new System.Windows.Forms.Padding(2);
            this.btnManageUsers.Name = "btnManageUsers";
            this.btnManageUsers.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnManageUsers.Size = new System.Drawing.Size(150, 39);
            this.btnManageUsers.TabIndex = 8;
            this.btnManageUsers.Text = "Manage Users";
            this.btnManageUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnManageUsers.UseVisualStyleBackColor = false;
            this.btnManageUsers.Click += new System.EventHandler(this.btnManageUsers_Click);
            // 
            // btnStaffRequests
            // 
            this.btnStaffRequests.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStaffRequests.FlatAppearance.BorderSize = 0;
            this.btnStaffRequests.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.btnStaffRequests.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(89)))));
            this.btnStaffRequests.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStaffRequests.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold);
            this.btnStaffRequests.ForeColor = System.Drawing.Color.White;
            this.btnStaffRequests.Location = new System.Drawing.Point(8, 266);
            this.btnStaffRequests.Margin = new System.Windows.Forms.Padding(2);
            this.btnStaffRequests.Name = "btnStaffRequests";
            this.btnStaffRequests.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnStaffRequests.Size = new System.Drawing.Size(150, 39);
            this.btnStaffRequests.TabIndex = 7;
            this.btnStaffRequests.Text = "Staff Requests";
            this.btnStaffRequests.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStaffRequests.UseVisualStyleBackColor = false;
            this.btnStaffRequests.Click += new System.EventHandler(this.btnStaffRequests_Click);
            // 
            // picAssetFlowLogo
            // 
            this.picAssetFlowLogo.Image = global::p.Properties.Resources.Logo;
            this.picAssetFlowLogo.InitialImage = global::p.Properties.Resources.Logo;
            this.picAssetFlowLogo.Location = new System.Drawing.Point(2, 15);
            this.picAssetFlowLogo.Margin = new System.Windows.Forms.Padding(2);
            this.picAssetFlowLogo.Name = "picAssetFlowLogo";
            this.picAssetFlowLogo.Size = new System.Drawing.Size(155, 110);
            this.picAssetFlowLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAssetFlowLogo.TabIndex = 0;
            this.picAssetFlowLogo.TabStop = false;
            this.picAssetFlowLogo.Click += new System.EventHandler(this.picAssetFlowLogo_Click);
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.mainPanel.Controls.Add(this.AdmincontentPanel);
            this.mainPanel.Controls.Add(this.AdminHeaderPanel);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(164, 0);
            this.mainPanel.Margin = new System.Windows.Forms.Padding(2);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(806, 586);
            this.mainPanel.TabIndex = 14;
            this.mainPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.mainPanel_Paint);
            // 
            // AdmincontentPanel
            // 
            this.AdmincontentPanel.BackColor = System.Drawing.Color.Transparent;
            this.AdmincontentPanel.Controls.Add(this.staffRequestsDataGridView);
            this.AdmincontentPanel.Controls.Add(this.lblPendingStaffRequests);
            this.AdmincontentPanel.Controls.Add(this.panelEquipmentDemands);
            this.AdmincontentPanel.Controls.Add(this.panelTotalEquipment);
            this.AdmincontentPanel.Controls.Add(this.panelStaffRequests);
            this.AdmincontentPanel.Controls.Add(this.panelTotalUsers);
            this.AdmincontentPanel.Controls.Add(this.lblDescription);
            this.AdmincontentPanel.Controls.Add(this.lblWelcome);
            this.AdmincontentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AdmincontentPanel.Location = new System.Drawing.Point(0, 52);
            this.AdmincontentPanel.Margin = new System.Windows.Forms.Padding(2);
            this.AdmincontentPanel.Name = "AdmincontentPanel";
            this.AdmincontentPanel.Padding = new System.Windows.Forms.Padding(12, 13, 12, 13);
            this.AdmincontentPanel.Size = new System.Drawing.Size(806, 534);
            this.AdmincontentPanel.TabIndex = 14;
            this.AdmincontentPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.AdmincontentPanel_Paint);
            // 
            // staffRequestsDataGridView
            // 
            this.staffRequestsDataGridView.AllowUserToAddRows = false;
            this.staffRequestsDataGridView.AllowUserToDeleteRows = false;
            this.staffRequestsDataGridView.AllowUserToResizeRows = false;
            this.staffRequestsDataGridView.AllowUserToResizeColumns = false;
            this.staffRequestsDataGridView.AllowUserToOrderColumns = false;

            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(244, 246, 248);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(40, 52, 77);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(244, 246, 248);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(40, 52, 77);

            this.staffRequestsDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;

            this.staffRequestsDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));

            this.staffRequestsDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.staffRequestsDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.staffRequestsDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.staffRequestsDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.staffRequestsDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;

            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(40, 52, 77);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(40, 52, 77);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;

            this.staffRequestsDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.staffRequestsDataGridView.ColumnHeadersHeight = 40;
            this.staffRequestsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(40, 52, 77);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(40, 52, 77);
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;

            this.staffRequestsDataGridView.DefaultCellStyle = dataGridViewCellStyle3;
            this.staffRequestsDataGridView.EnableHeadersVisualStyles = false;
            this.staffRequestsDataGridView.GridColor = System.Drawing.Color.FromArgb(227, 232, 236);
            this.staffRequestsDataGridView.Location = new System.Drawing.Point(16, 218);
            this.staffRequestsDataGridView.Margin = new System.Windows.Forms.Padding(2);
            this.staffRequestsDataGridView.MultiSelect = false;
            this.staffRequestsDataGridView.Name = "staffRequestsDataGridView";
            this.staffRequestsDataGridView.ReadOnly = true;
            this.staffRequestsDataGridView.RowHeadersVisible = false;
            this.staffRequestsDataGridView.RowTemplate.Height = 32;
            this.staffRequestsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.staffRequestsDataGridView.Size = new System.Drawing.Size(760, 290);
            this.staffRequestsDataGridView.TabIndex = 7;
            this.staffRequestsDataGridView.TabStop = false;
            this.staffRequestsDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.staffRequestsDataGridView_CellContentClick);
            // 
            // lblPendingStaffRequests
            // 
            this.lblPendingStaffRequests.AutoSize = true;
            this.lblPendingStaffRequests.BackColor = System.Drawing.Color.Transparent;
            this.lblPendingStaffRequests.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblPendingStaffRequests.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblPendingStaffRequests.Location = new System.Drawing.Point(16, 179);
            this.lblPendingStaffRequests.Name = "lblPendingStaffRequests";
            this.lblPendingStaffRequests.Size = new System.Drawing.Size(217, 25);
            this.lblPendingStaffRequests.TabIndex = 6;
            this.lblPendingStaffRequests.Text = "Pending Staff Requests";
            this.lblPendingStaffRequests.Click += new System.EventHandler(this.lblPendingStaffRequests_Click);
            // 
            // panelEquipmentDemands
            // 
            this.panelEquipmentDemands.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelEquipmentDemands.Controls.Add(this.label5);
            this.panelEquipmentDemands.Controls.Add(this.label6);
            this.panelEquipmentDemands.Controls.Add(this.panel3);
            this.panelEquipmentDemands.Location = new System.Drawing.Point(596, 85);
            this.panelEquipmentDemands.Margin = new System.Windows.Forms.Padding(2);
            this.panelEquipmentDemands.Name = "panelEquipmentDemands";
            this.panelEquipmentDemands.Size = new System.Drawing.Size(180, 81);
            this.panelEquipmentDemands.TabIndex = 5;
            this.panelEquipmentDemands.Paint += new System.Windows.Forms.PaintEventHandler(this.panelEquipmentDemands_Paint);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.label5.Location = new System.Drawing.Point(11, 8);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(105, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Equipment Demands";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 25.8F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.label6.Location = new System.Drawing.Point(11, 31);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(40, 47);
            this.label6.TabIndex = 3;
            this.label6.Text = "0";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(50)))), ((int)(((byte)(149)))));
            this.panel3.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Margin = new System.Windows.Forms.Padding(2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(4, 81);
            this.panel3.TabIndex = 0;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // panelTotalEquipment
            // 
            this.panelTotalEquipment.BackColor = System.Drawing.Color.White;
            this.panelTotalEquipment.Controls.Add(this.label1);
            this.panelTotalEquipment.Controls.Add(this.label2);
            this.panelTotalEquipment.Controls.Add(this.panel2);
            this.panelTotalEquipment.Location = new System.Drawing.Point(208, 85);
            this.panelTotalEquipment.Margin = new System.Windows.Forms.Padding(2);
            this.panelTotalEquipment.Name = "panelTotalEquipment";
            this.panelTotalEquipment.Size = new System.Drawing.Size(180, 81);
            this.panelTotalEquipment.TabIndex = 4;
            this.panelTotalEquipment.TabStop = true;
            this.panelTotalEquipment.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTotalEquipment_Paint);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.label1.Location = new System.Drawing.Point(11, 8);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Total Equipment";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 25.8F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.label2.Location = new System.Drawing.Point(11, 31);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 47);
            this.label2.TabIndex = 3;
            this.label2.Text = "0";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(69)))));
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(4, 81);
            this.panel2.TabIndex = 0;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // panelStaffRequests
            // 
            this.panelStaffRequests.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelStaffRequests.Controls.Add(this.label3);
            this.panelStaffRequests.Controls.Add(this.label4);
            this.panelStaffRequests.Controls.Add(this.panel4);
            this.panelStaffRequests.Location = new System.Drawing.Point(402, 85);
            this.panelStaffRequests.Margin = new System.Windows.Forms.Padding(2);
            this.panelStaffRequests.Name = "panelStaffRequests";
            this.panelStaffRequests.Size = new System.Drawing.Size(180, 81);
            this.panelStaffRequests.TabIndex = 4;
            this.panelStaffRequests.Paint += new System.Windows.Forms.PaintEventHandler(this.panelStaffRequests_Paint);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.label3.Location = new System.Drawing.Point(11, 8);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(119, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Pending Staff Requests";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 25.8F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.label4.Location = new System.Drawing.Point(11, 31);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(40, 47);
            this.label4.TabIndex = 3;
            this.label4.Text = "0";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.panel4.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Margin = new System.Windows.Forms.Padding(2);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(4, 81);
            this.panel4.TabIndex = 0;
            this.panel4.Paint += new System.Windows.Forms.PaintEventHandler(this.panel4_Paint);
            // 
            // panelTotalUsers
            // 
            this.panelTotalUsers.BackColor = System.Drawing.Color.White;
            this.panelTotalUsers.Controls.Add(this.lblTotalUsersTitle);
            this.panelTotalUsers.Controls.Add(this.lblTotalUsersCount);
            this.panelTotalUsers.Controls.Add(this.panelUsersColor);
            this.panelTotalUsers.Location = new System.Drawing.Point(16, 85);
            this.panelTotalUsers.Margin = new System.Windows.Forms.Padding(2);
            this.panelTotalUsers.Name = "panelTotalUsers";
            this.panelTotalUsers.Size = new System.Drawing.Size(180, 81);
            this.panelTotalUsers.TabIndex = 3;
            this.panelTotalUsers.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTotalUsers_Paint);
            // 
            // lblTotalUsersTitle
            // 
            this.lblTotalUsersTitle.AutoSize = true;
            this.lblTotalUsersTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalUsersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblTotalUsersTitle.Location = new System.Drawing.Point(11, 8);
            this.lblTotalUsersTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalUsersTitle.Name = "lblTotalUsersTitle";
            this.lblTotalUsersTitle.Size = new System.Drawing.Size(61, 13);
            this.lblTotalUsersTitle.TabIndex = 4;
            this.lblTotalUsersTitle.Text = "Total Users";
            this.lblTotalUsersTitle.Click += new System.EventHandler(this.lblTotalUsersTitle_Click);
            // 
            // lblTotalUsersCount
            // 
            this.lblTotalUsersCount.AutoSize = true;
            this.lblTotalUsersCount.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalUsersCount.Font = new System.Drawing.Font("Segoe UI", 25.8F, System.Drawing.FontStyle.Bold);
            this.lblTotalUsersCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblTotalUsersCount.Location = new System.Drawing.Point(11, 31);
            this.lblTotalUsersCount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalUsersCount.Name = "lblTotalUsersCount";
            this.lblTotalUsersCount.Size = new System.Drawing.Size(40, 47);
            this.lblTotalUsersCount.TabIndex = 3;
            this.lblTotalUsersCount.Text = "0";
            this.lblTotalUsersCount.Click += new System.EventHandler(this.lblTotalUsersCount_Click);
            // 
            // panelUsersColor
            // 
            this.panelUsersColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.panelUsersColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelUsersColor.Location = new System.Drawing.Point(0, 0);
            this.panelUsersColor.Margin = new System.Windows.Forms.Padding(2);
            this.panelUsersColor.Name = "panelUsersColor";
            this.panelUsersColor.Size = new System.Drawing.Size(4, 81);
            this.panelUsersColor.TabIndex = 0;
            this.panelUsersColor.Paint += new System.Windows.Forms.PaintEventHandler(this.panelUsersColor_Paint);
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblDescription.Location = new System.Drawing.Point(18, 49);
            this.lblDescription.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(333, 20);
            this.lblDescription.TabIndex = 2;
            this.lblDescription.Text = "Manage users, equipment and approval requests.";
            this.lblDescription.Click += new System.EventHandler(this.lblDescription_Click);
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblWelcome.Location = new System.Drawing.Point(16, 10);
            this.lblWelcome.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(371, 41);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome, Administrator!";
            this.lblWelcome.Click += new System.EventHandler(this.lblWelcome_Click);
            // 
            // AdminHeaderPanel
            // 
            this.AdminHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.AdminHeaderPanel.Controls.Add(this.lblUserID);
            this.AdminHeaderPanel.Controls.Add(this.lblUserName);
            this.AdminHeaderPanel.Controls.Add(this.lblHeaderTitle);
            this.AdminHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.AdminHeaderPanel.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.AdminHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.AdminHeaderPanel.Margin = new System.Windows.Forms.Padding(2);
            this.AdminHeaderPanel.Name = "AdminHeaderPanel";
            this.AdminHeaderPanel.Size = new System.Drawing.Size(806, 52);
            this.AdminHeaderPanel.TabIndex = 13;
            this.AdminHeaderPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.AdminHeaderPanel_Paint);
            // 
            // lblUserID
            // 
            this.lblUserID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserID.BackColor = System.Drawing.Color.Transparent;
            this.lblUserID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUserID.ForeColor = System.Drawing.Color.White;
            this.lblUserID.Location = new System.Drawing.Point(513, 29);
            this.lblUserID.Name = "lblUserID";
            this.lblUserID.Size = new System.Drawing.Size(272, 20);
            this.lblUserID.TabIndex = 4;
            this.lblUserID.Text = "User ID:";
            this.lblUserID.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblUserName
            // 
            this.lblUserName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserName.BackColor = System.Drawing.Color.Transparent;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblUserName.ForeColor = System.Drawing.Color.White;
            this.lblUserName.Location = new System.Drawing.Point(513, 4);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(272, 25);
            this.lblUserName.TabIndex = 3;
            this.lblUserName.Text = "Full Name";
            this.lblUserName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(15, 9);
            this.lblHeaderTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(277, 30);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Administrator Dashboard";
            this.lblHeaderTitle.Click += new System.EventHandler(this.lblHeaderTitle_Click);
            // 
            // AdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(970, 586);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.AdminSidebarPanel);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "AdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetFlow - Administrator Dashboard";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.AdminSidebarPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picAssetFlowLogo)).EndInit();
            this.mainPanel.ResumeLayout(false);
            this.AdmincontentPanel.ResumeLayout(false);
            this.AdmincontentPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.staffRequestsDataGridView)).EndInit();
            this.panelEquipmentDemands.ResumeLayout(false);
            this.panelEquipmentDemands.PerformLayout();
            this.panelTotalEquipment.ResumeLayout(false);
            this.panelTotalEquipment.PerformLayout();
            this.panelStaffRequests.ResumeLayout(false);
            this.panelStaffRequests.PerformLayout();
            this.panelTotalUsers.ResumeLayout(false);
            this.panelTotalUsers.PerformLayout();
            this.AdminHeaderPanel.ResumeLayout(false);
            this.AdminHeaderPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel AdminSidebarPanel;
        private Button btnLogout;
        private Button btnDemands;
        private Button btnInventory;
        private Button btnCreateStaff;
        private Button btnManageUsers;
        private Button btnStaffRequests;
        private PictureBox picAssetFlowLogo;
        private Panel mainPanel;
        private Panel AdmincontentPanel;
        private DataGridView staffRequestsDataGridView;
        private Label lblPendingStaffRequests;
        private Panel panelEquipmentDemands;
        private Label label5;
        private Label label6;
        private Panel panel3;
        private Panel panelTotalEquipment;
        private Label label1;
        private Label label2;
        private Panel panel2;
        private Panel panelStaffRequests;
        private Label label3;
        private Label label4;
        private Panel panel4;
        private Panel panelTotalUsers;
        private Label lblTotalUsersTitle;
        private Label lblTotalUsersCount;
        private Panel panelUsersColor;
        private Label lblDescription;
        private Label lblWelcome;
        private Panel AdminHeaderPanel;
        private Label lblHeaderTitle;
        private Label lblUserID;
        private Label lblUserName;
    }
}