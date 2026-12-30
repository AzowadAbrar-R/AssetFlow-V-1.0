using System;
using System.Drawing;
using System.Windows.Forms;

namespace p
{
    partial class TechnicianDashboard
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
            this.TechnicianSidebarPanel = new System.Windows.Forms.Panel();
            this.picAssetFlowLogo = new System.Windows.Forms.PictureBox();
            this.TechnecianbtnAssignedTickets = new System.Windows.Forms.Button();
            this.TechnecianbtnOngoingMaintenance = new System.Windows.Forms.Button();
            this.TechnecianbtnCompletedMaintenance = new System.Windows.Forms.Button();
            this.TechnecianbtnMaintenanceHistory = new System.Windows.Forms.Button();
            this.btnlogout = new System.Windows.Forms.Button();
            this.TechnicianMainPanel = new System.Windows.Forms.Panel();
            this.TechnicianContentPanel = new System.Windows.Forms.Panel();
            this.TechnicianlblWelcome = new System.Windows.Forms.Label();
            this.TechnicianlblSubtitle = new System.Windows.Forms.Label();
            this.TechnicianpanelAssigned = new System.Windows.Forms.Panel();
            this.TechnicianpanelAssignedStrip = new System.Windows.Forms.Panel();
            this.TechnicianlblAssignedTitle = new System.Windows.Forms.Label();
            this.TechnicianlblAssignedCount = new System.Windows.Forms.Label();
            this.TechnicianpanelPending = new System.Windows.Forms.Panel();
            this.TechnicianpanelPendingStrip = new System.Windows.Forms.Panel();
            this.TechnicianlblPendingTitle = new System.Windows.Forms.Label();
            this.TechnicianlblPendingCount = new System.Windows.Forms.Label();
            this.TechnicianpanelInProgress = new System.Windows.Forms.Panel();
            this.TechnicianpanelInProgressStrip = new System.Windows.Forms.Panel();
            this.TechnicianlblInProgressTitle = new System.Windows.Forms.Label();
            this.TechnicianlblInProgressCount = new System.Windows.Forms.Label();
            this.TechnicianpanelCompleted = new System.Windows.Forms.Panel();
            this.TechnicianpanelCompletedStrip = new System.Windows.Forms.Panel();
            this.TechnicianlblCompletedTitle = new System.Windows.Forms.Label();
            this.TechnicianlblCompletedCount = new System.Windows.Forms.Label();
            this.TechnicianlblRecentTickets = new System.Windows.Forms.Label();
            this.TechnicianbtnViewAllTickets = new System.Windows.Forms.Button();
            this.TechniciandgvRecentTickets = new System.Windows.Forms.DataGridView();
            this.TechnicianHeaderPanel = new System.Windows.Forms.Panel();
            this.TechnicianHeaderTitlelbl = new System.Windows.Forms.Label();
            this.TechnicianProfilepic = new System.Windows.Forms.PictureBox();
            this.TechnicianlblProfileName = new System.Windows.Forms.Label();
            this.TechnicianSidebarPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAssetFlowLogo)).BeginInit();
            this.TechnicianMainPanel.SuspendLayout();
            this.TechnicianContentPanel.SuspendLayout();
            this.TechnicianpanelAssigned.SuspendLayout();
            this.TechnicianpanelPending.SuspendLayout();
            this.TechnicianpanelInProgress.SuspendLayout();
            this.TechnicianpanelCompleted.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TechniciandgvRecentTickets)).BeginInit();
            this.TechnicianHeaderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TechnicianProfilepic)).BeginInit();
            this.SuspendLayout();
            // 
            // TechnicianSidebarPanel
            // 
            this.TechnicianSidebarPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianSidebarPanel.Controls.Add(this.picAssetFlowLogo);
            this.TechnicianSidebarPanel.Controls.Add(this.TechnecianbtnAssignedTickets);
            this.TechnicianSidebarPanel.Controls.Add(this.TechnecianbtnOngoingMaintenance);
            this.TechnicianSidebarPanel.Controls.Add(this.TechnecianbtnCompletedMaintenance);
            this.TechnicianSidebarPanel.Controls.Add(this.TechnecianbtnMaintenanceHistory);
            this.TechnicianSidebarPanel.Controls.Add(this.btnlogout);
            this.TechnicianSidebarPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.TechnicianSidebarPanel.Location = new System.Drawing.Point(0, 0);
            this.TechnicianSidebarPanel.Name = "TechnicianSidebarPanel";
            this.TechnicianSidebarPanel.Size = new System.Drawing.Size(200, 625);
            this.TechnicianSidebarPanel.TabIndex = 0;
            // 
            // picAssetFlowLogo
            // 
            this.picAssetFlowLogo.Image = global::p.Properties.Resources.Logo;
            this.picAssetFlowLogo.Location = new System.Drawing.Point(25, 20);
            this.picAssetFlowLogo.Name = "picAssetFlowLogo";
            this.picAssetFlowLogo.Size = new System.Drawing.Size(150, 120);
            this.picAssetFlowLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAssetFlowLogo.TabIndex = 8;
            this.picAssetFlowLogo.TabStop = false;
            // 
            // TechnecianbtnAssignedTickets
            // 
            this.TechnecianbtnAssignedTickets.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnecianbtnAssignedTickets.Cursor = System.Windows.Forms.Cursors.Hand;
            this.TechnecianbtnAssignedTickets.FlatAppearance.BorderSize = 0;
            this.TechnecianbtnAssignedTickets.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.TechnecianbtnAssignedTickets.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(89)))));
            this.TechnecianbtnAssignedTickets.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TechnecianbtnAssignedTickets.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.TechnecianbtnAssignedTickets.ForeColor = System.Drawing.Color.White;
            this.TechnecianbtnAssignedTickets.Location = new System.Drawing.Point(10, 256);
            this.TechnecianbtnAssignedTickets.Name = "TechnecianbtnAssignedTickets";
            this.TechnecianbtnAssignedTickets.Size = new System.Drawing.Size(180, 42);
            this.TechnecianbtnAssignedTickets.TabIndex = 3;
            this.TechnecianbtnAssignedTickets.Text = "Assigned Tickets";
            this.TechnecianbtnAssignedTickets.UseVisualStyleBackColor = false;
            this.TechnecianbtnAssignedTickets.Click += new System.EventHandler(this.TechnecianbtnAssignedTickets_Click_2);
            // 
            // TechnecianbtnOngoingMaintenance
            // 
            this.TechnecianbtnOngoingMaintenance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnecianbtnOngoingMaintenance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.TechnecianbtnOngoingMaintenance.FlatAppearance.BorderSize = 0;
            this.TechnecianbtnOngoingMaintenance.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.TechnecianbtnOngoingMaintenance.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(89)))));
            this.TechnecianbtnOngoingMaintenance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TechnecianbtnOngoingMaintenance.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.TechnecianbtnOngoingMaintenance.ForeColor = System.Drawing.Color.White;
            this.TechnecianbtnOngoingMaintenance.Location = new System.Drawing.Point(10, 304);
            this.TechnecianbtnOngoingMaintenance.Name = "TechnecianbtnOngoingMaintenance";
            this.TechnecianbtnOngoingMaintenance.Size = new System.Drawing.Size(180, 42);
            this.TechnecianbtnOngoingMaintenance.TabIndex = 4;
            this.TechnecianbtnOngoingMaintenance.Text = "Ongoing Maintenance";
            this.TechnecianbtnOngoingMaintenance.UseVisualStyleBackColor = false;
            this.TechnecianbtnOngoingMaintenance.Click += new System.EventHandler(this.TechnecianbtnOngoingMaintenance_Click_1);
            // 
            // TechnecianbtnCompletedMaintenance
            // 
            this.TechnecianbtnCompletedMaintenance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnecianbtnCompletedMaintenance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.TechnecianbtnCompletedMaintenance.FlatAppearance.BorderSize = 0;
            this.TechnecianbtnCompletedMaintenance.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.TechnecianbtnCompletedMaintenance.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(89)))));
            this.TechnecianbtnCompletedMaintenance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TechnecianbtnCompletedMaintenance.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.TechnecianbtnCompletedMaintenance.ForeColor = System.Drawing.Color.White;
            this.TechnecianbtnCompletedMaintenance.Location = new System.Drawing.Point(10, 352);
            this.TechnecianbtnCompletedMaintenance.Name = "TechnecianbtnCompletedMaintenance";
            this.TechnecianbtnCompletedMaintenance.Size = new System.Drawing.Size(180, 42);
            this.TechnecianbtnCompletedMaintenance.TabIndex = 5;
            this.TechnecianbtnCompletedMaintenance.Text = "Completed Maintenance";
            this.TechnecianbtnCompletedMaintenance.UseVisualStyleBackColor = false;
            this.TechnecianbtnCompletedMaintenance.Click += new System.EventHandler(this.TechnecianbtnCompletedMaintenance_Click_1);
            // 
            // TechnecianbtnMaintenanceHistory
            // 
            this.TechnecianbtnMaintenanceHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnecianbtnMaintenanceHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.TechnecianbtnMaintenanceHistory.FlatAppearance.BorderSize = 0;
            this.TechnecianbtnMaintenanceHistory.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.TechnecianbtnMaintenanceHistory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(89)))));
            this.TechnecianbtnMaintenanceHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TechnecianbtnMaintenanceHistory.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.TechnecianbtnMaintenanceHistory.ForeColor = System.Drawing.Color.White;
            this.TechnecianbtnMaintenanceHistory.Location = new System.Drawing.Point(10, 400);
            this.TechnecianbtnMaintenanceHistory.Name = "TechnecianbtnMaintenanceHistory";
            this.TechnecianbtnMaintenanceHistory.Size = new System.Drawing.Size(180, 42);
            this.TechnecianbtnMaintenanceHistory.TabIndex = 6;
            this.TechnecianbtnMaintenanceHistory.Text = "Maintenance History";
            this.TechnecianbtnMaintenanceHistory.UseVisualStyleBackColor = false;
            this.TechnecianbtnMaintenanceHistory.Click += new System.EventHandler(this.TechnecianbtnMaintenanceHistory_Click_1);
            // 
            // btnlogout
            // 
            this.btnlogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnlogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.btnlogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnlogout.FlatAppearance.BorderSize = 0;
            this.btnlogout.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(65)))), ((int)(((byte)(72)))));
            this.btnlogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(83)))), ((int)(((byte)(92)))));
            this.btnlogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnlogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnlogout.ForeColor = System.Drawing.Color.White;
            this.btnlogout.Location = new System.Drawing.Point(10, 563);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Size = new System.Drawing.Size(180, 42);
            this.btnlogout.TabIndex = 7;
            this.btnlogout.Text = "Logout";
            this.btnlogout.UseVisualStyleBackColor = false;
            // 
            // TechnicianMainPanel
            // 
            this.TechnicianMainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.TechnicianMainPanel.Controls.Add(this.TechnicianContentPanel);
            this.TechnicianMainPanel.Controls.Add(this.TechnicianHeaderPanel);
            this.TechnicianMainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TechnicianMainPanel.Location = new System.Drawing.Point(200, 0);
            this.TechnicianMainPanel.Name = "TechnicianMainPanel";
            this.TechnicianMainPanel.Size = new System.Drawing.Size(786, 625);
            this.TechnicianMainPanel.TabIndex = 1;
            // 
            // TechnicianContentPanel
            // 
            this.TechnicianContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.TechnicianContentPanel.Controls.Add(this.TechnicianlblWelcome);
            this.TechnicianContentPanel.Controls.Add(this.TechnicianlblSubtitle);
            this.TechnicianContentPanel.Controls.Add(this.TechnicianpanelAssigned);
            this.TechnicianContentPanel.Controls.Add(this.TechnicianpanelPending);
            this.TechnicianContentPanel.Controls.Add(this.TechnicianpanelInProgress);
            this.TechnicianContentPanel.Controls.Add(this.TechnicianpanelCompleted);
            this.TechnicianContentPanel.Controls.Add(this.TechnicianlblRecentTickets);
            this.TechnicianContentPanel.Controls.Add(this.TechnicianbtnViewAllTickets);
            this.TechnicianContentPanel.Controls.Add(this.TechniciandgvRecentTickets);
            this.TechnicianContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TechnicianContentPanel.Location = new System.Drawing.Point(0, 60);
            this.TechnicianContentPanel.Name = "TechnicianContentPanel";
            this.TechnicianContentPanel.Size = new System.Drawing.Size(786, 565);
            this.TechnicianContentPanel.TabIndex = 1;
            // 
            // TechnicianlblWelcome
            // 
            this.TechnicianlblWelcome.AutoSize = true;
            this.TechnicianlblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblWelcome.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblWelcome.Location = new System.Drawing.Point(20, 10);
            this.TechnicianlblWelcome.Name = "TechnicianlblWelcome";
            this.TechnicianlblWelcome.Size = new System.Drawing.Size(293, 37);
            this.TechnicianlblWelcome.TabIndex = 0;
            this.TechnicianlblWelcome.Text = "Welcome, Technician!";
            // 
            // TechnicianlblSubtitle
            // 
            this.TechnicianlblSubtitle.AutoSize = true;
            this.TechnicianlblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TechnicianlblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.TechnicianlblSubtitle.Location = new System.Drawing.Point(22, 49);
            this.TechnicianlblSubtitle.Name = "TechnicianlblSubtitle";
            this.TechnicianlblSubtitle.Size = new System.Drawing.Size(359, 19);
            this.TechnicianlblSubtitle.TabIndex = 1;
            this.TechnicianlblSubtitle.Text = "Monitor your assigned tickets and maintenance activities.";
            // 
            // TechnicianpanelAssigned
            // 
            this.TechnicianpanelAssigned.BackColor = System.Drawing.Color.White;
            this.TechnicianpanelAssigned.Controls.Add(this.TechnicianpanelAssignedStrip);
            this.TechnicianpanelAssigned.Controls.Add(this.TechnicianlblAssignedTitle);
            this.TechnicianpanelAssigned.Controls.Add(this.TechnicianlblAssignedCount);
            this.TechnicianpanelAssigned.Location = new System.Drawing.Point(20, 80);
            this.TechnicianpanelAssigned.Name = "TechnicianpanelAssigned";
            this.TechnicianpanelAssigned.Size = new System.Drawing.Size(177, 95);
            this.TechnicianpanelAssigned.TabIndex = 2;
            // 
            // TechnicianpanelAssignedStrip
            // 
            this.TechnicianpanelAssignedStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianpanelAssignedStrip.Dock = System.Windows.Forms.DockStyle.Left;
            this.TechnicianpanelAssignedStrip.Location = new System.Drawing.Point(0, 0);
            this.TechnicianpanelAssignedStrip.Name = "TechnicianpanelAssignedStrip";
            this.TechnicianpanelAssignedStrip.Size = new System.Drawing.Size(5, 95);
            this.TechnicianpanelAssignedStrip.TabIndex = 0;
            // 
            // TechnicianlblAssignedTitle
            // 
            this.TechnicianlblAssignedTitle.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblAssignedTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblAssignedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.TechnicianlblAssignedTitle.Location = new System.Drawing.Point(13, 10);
            this.TechnicianlblAssignedTitle.Name = "TechnicianlblAssignedTitle";
            this.TechnicianlblAssignedTitle.Size = new System.Drawing.Size(156, 35);
            this.TechnicianlblAssignedTitle.TabIndex = 1;
            this.TechnicianlblAssignedTitle.Text = "Assigned Tickets";
            // 
            // TechnicianlblAssignedCount
            // 
            this.TechnicianlblAssignedCount.AutoSize = true;
            this.TechnicianlblAssignedCount.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblAssignedCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblAssignedCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblAssignedCount.Location = new System.Drawing.Point(12, 43);
            this.TechnicianlblAssignedCount.Name = "TechnicianlblAssignedCount";
            this.TechnicianlblAssignedCount.Size = new System.Drawing.Size(40, 47);
            this.TechnicianlblAssignedCount.TabIndex = 2;
            this.TechnicianlblAssignedCount.Text = "0";
            // 
            // TechnicianpanelPending
            // 
            this.TechnicianpanelPending.BackColor = System.Drawing.Color.White;
            this.TechnicianpanelPending.Controls.Add(this.TechnicianpanelPendingStrip);
            this.TechnicianpanelPending.Controls.Add(this.TechnicianlblPendingTitle);
            this.TechnicianpanelPending.Controls.Add(this.TechnicianlblPendingCount);
            this.TechnicianpanelPending.Location = new System.Drawing.Point(209, 80);
            this.TechnicianpanelPending.Name = "TechnicianpanelPending";
            this.TechnicianpanelPending.Size = new System.Drawing.Size(177, 95);
            this.TechnicianpanelPending.TabIndex = 3;
            // 
            // TechnicianpanelPendingStrip
            // 
            this.TechnicianpanelPendingStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.TechnicianpanelPendingStrip.Dock = System.Windows.Forms.DockStyle.Left;
            this.TechnicianpanelPendingStrip.Location = new System.Drawing.Point(0, 0);
            this.TechnicianpanelPendingStrip.Name = "TechnicianpanelPendingStrip";
            this.TechnicianpanelPendingStrip.Size = new System.Drawing.Size(5, 95);
            this.TechnicianpanelPendingStrip.TabIndex = 0;
            // 
            // TechnicianlblPendingTitle
            // 
            this.TechnicianlblPendingTitle.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblPendingTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblPendingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.TechnicianlblPendingTitle.Location = new System.Drawing.Point(13, 10);
            this.TechnicianlblPendingTitle.Name = "TechnicianlblPendingTitle";
            this.TechnicianlblPendingTitle.Size = new System.Drawing.Size(156, 35);
            this.TechnicianlblPendingTitle.TabIndex = 1;
            this.TechnicianlblPendingTitle.Text = "Pending Maintenance";
            // 
            // TechnicianlblPendingCount
            // 
            this.TechnicianlblPendingCount.AutoSize = true;
            this.TechnicianlblPendingCount.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblPendingCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblPendingCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.TechnicianlblPendingCount.Location = new System.Drawing.Point(12, 43);
            this.TechnicianlblPendingCount.Name = "TechnicianlblPendingCount";
            this.TechnicianlblPendingCount.Size = new System.Drawing.Size(40, 47);
            this.TechnicianlblPendingCount.TabIndex = 2;
            this.TechnicianlblPendingCount.Text = "0";
            // 
            // TechnicianpanelInProgress
            // 
            this.TechnicianpanelInProgress.BackColor = System.Drawing.Color.White;
            this.TechnicianpanelInProgress.Controls.Add(this.TechnicianpanelInProgressStrip);
            this.TechnicianpanelInProgress.Controls.Add(this.TechnicianlblInProgressTitle);
            this.TechnicianpanelInProgress.Controls.Add(this.TechnicianlblInProgressCount);
            this.TechnicianpanelInProgress.Location = new System.Drawing.Point(398, 80);
            this.TechnicianpanelInProgress.Name = "TechnicianpanelInProgress";
            this.TechnicianpanelInProgress.Size = new System.Drawing.Size(177, 95);
            this.TechnicianpanelInProgress.TabIndex = 4;
            // 
            // TechnicianpanelInProgressStrip
            // 
            this.TechnicianpanelInProgressStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.TechnicianpanelInProgressStrip.Dock = System.Windows.Forms.DockStyle.Left;
            this.TechnicianpanelInProgressStrip.Location = new System.Drawing.Point(0, 0);
            this.TechnicianpanelInProgressStrip.Name = "TechnicianpanelInProgressStrip";
            this.TechnicianpanelInProgressStrip.Size = new System.Drawing.Size(5, 95);
            this.TechnicianpanelInProgressStrip.TabIndex = 0;
            // 
            // TechnicianlblInProgressTitle
            // 
            this.TechnicianlblInProgressTitle.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblInProgressTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblInProgressTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.TechnicianlblInProgressTitle.Location = new System.Drawing.Point(13, 10);
            this.TechnicianlblInProgressTitle.Name = "TechnicianlblInProgressTitle";
            this.TechnicianlblInProgressTitle.Size = new System.Drawing.Size(156, 35);
            this.TechnicianlblInProgressTitle.TabIndex = 1;
            this.TechnicianlblInProgressTitle.Text = "In Progress";
            // 
            // TechnicianlblInProgressCount
            // 
            this.TechnicianlblInProgressCount.AutoSize = true;
            this.TechnicianlblInProgressCount.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblInProgressCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblInProgressCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.TechnicianlblInProgressCount.Location = new System.Drawing.Point(12, 43);
            this.TechnicianlblInProgressCount.Name = "TechnicianlblInProgressCount";
            this.TechnicianlblInProgressCount.Size = new System.Drawing.Size(40, 47);
            this.TechnicianlblInProgressCount.TabIndex = 2;
            this.TechnicianlblInProgressCount.Text = "0";
            // 
            // TechnicianpanelCompleted
            // 
            this.TechnicianpanelCompleted.BackColor = System.Drawing.Color.White;
            this.TechnicianpanelCompleted.Controls.Add(this.TechnicianpanelCompletedStrip);
            this.TechnicianpanelCompleted.Controls.Add(this.TechnicianlblCompletedTitle);
            this.TechnicianpanelCompleted.Controls.Add(this.TechnicianlblCompletedCount);
            this.TechnicianpanelCompleted.Location = new System.Drawing.Point(587, 80);
            this.TechnicianpanelCompleted.Name = "TechnicianpanelCompleted";
            this.TechnicianpanelCompleted.Size = new System.Drawing.Size(179, 95);
            this.TechnicianpanelCompleted.TabIndex = 5;
            // 
            // TechnicianpanelCompletedStrip
            // 
            this.TechnicianpanelCompletedStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.TechnicianpanelCompletedStrip.Dock = System.Windows.Forms.DockStyle.Left;
            this.TechnicianpanelCompletedStrip.Location = new System.Drawing.Point(0, 0);
            this.TechnicianpanelCompletedStrip.Name = "TechnicianpanelCompletedStrip";
            this.TechnicianpanelCompletedStrip.Size = new System.Drawing.Size(5, 95);
            this.TechnicianpanelCompletedStrip.TabIndex = 0;
            // 
            // TechnicianlblCompletedTitle
            // 
            this.TechnicianlblCompletedTitle.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblCompletedTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblCompletedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.TechnicianlblCompletedTitle.Location = new System.Drawing.Point(13, 10);
            this.TechnicianlblCompletedTitle.Name = "TechnicianlblCompletedTitle";
            this.TechnicianlblCompletedTitle.Size = new System.Drawing.Size(158, 35);
            this.TechnicianlblCompletedTitle.TabIndex = 1;
            this.TechnicianlblCompletedTitle.Text = "Completed";
            // 
            // TechnicianlblCompletedCount
            // 
            this.TechnicianlblCompletedCount.AutoSize = true;
            this.TechnicianlblCompletedCount.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblCompletedCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblCompletedCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.TechnicianlblCompletedCount.Location = new System.Drawing.Point(12, 43);
            this.TechnicianlblCompletedCount.Name = "TechnicianlblCompletedCount";
            this.TechnicianlblCompletedCount.Size = new System.Drawing.Size(40, 47);
            this.TechnicianlblCompletedCount.TabIndex = 2;
            this.TechnicianlblCompletedCount.Text = "0";
            // 
            // TechnicianlblRecentTickets
            // 
            this.TechnicianlblRecentTickets.AutoSize = true;
            this.TechnicianlblRecentTickets.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblRecentTickets.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblRecentTickets.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblRecentTickets.Location = new System.Drawing.Point(20, 194);
            this.TechnicianlblRecentTickets.Name = "TechnicianlblRecentTickets";
            this.TechnicianlblRecentTickets.Size = new System.Drawing.Size(223, 25);
            this.TechnicianlblRecentTickets.TabIndex = 6;
            this.TechnicianlblRecentTickets.Text = "Recent Assigned Tickets";
            // 
            // TechnicianbtnViewAllTickets
            // 
            this.TechnicianbtnViewAllTickets.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.TechnicianbtnViewAllTickets.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianbtnViewAllTickets.Cursor = System.Windows.Forms.Cursors.Hand;
            this.TechnicianbtnViewAllTickets.FlatAppearance.BorderSize = 0;
            this.TechnicianbtnViewAllTickets.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.TechnicianbtnViewAllTickets.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(89)))));
            this.TechnicianbtnViewAllTickets.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TechnicianbtnViewAllTickets.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianbtnViewAllTickets.ForeColor = System.Drawing.Color.White;
            this.TechnicianbtnViewAllTickets.Location = new System.Drawing.Point(616, 190);
            this.TechnicianbtnViewAllTickets.Name = "TechnicianbtnViewAllTickets";
            this.TechnicianbtnViewAllTickets.Size = new System.Drawing.Size(150, 34);
            this.TechnicianbtnViewAllTickets.TabIndex = 7;
            this.TechnicianbtnViewAllTickets.Text = "View All Tickets";
            this.TechnicianbtnViewAllTickets.UseVisualStyleBackColor = false;
            // 
            // TechniciandgvRecentTickets
            // 
            this.TechniciandgvRecentTickets.AllowUserToAddRows = false;
            this.TechniciandgvRecentTickets.AllowUserToDeleteRows = false;
            this.TechniciandgvRecentTickets.AllowUserToResizeColumns = false;
            this.TechniciandgvRecentTickets.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(226)))), ((int)(((byte)(211)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechniciandgvRecentTickets.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.TechniciandgvRecentTickets.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TechniciandgvRecentTickets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.TechniciandgvRecentTickets.BackgroundColor = System.Drawing.Color.White;
            this.TechniciandgvRecentTickets.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TechniciandgvRecentTickets.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.TechniciandgvRecentTickets.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.TechniciandgvRecentTickets.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.TechniciandgvRecentTickets.ColumnHeadersHeight = 38;
            this.TechniciandgvRecentTickets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(226)))), ((int)(((byte)(211)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.TechniciandgvRecentTickets.DefaultCellStyle = dataGridViewCellStyle3;
            this.TechniciandgvRecentTickets.EnableHeadersVisualStyles = false;
            this.TechniciandgvRecentTickets.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.TechniciandgvRecentTickets.Location = new System.Drawing.Point(20, 235);
            this.TechniciandgvRecentTickets.MultiSelect = false;
            this.TechniciandgvRecentTickets.Name = "TechniciandgvRecentTickets";
            this.TechniciandgvRecentTickets.ReadOnly = true;
            this.TechniciandgvRecentTickets.RowHeadersVisible = false;
            this.TechniciandgvRecentTickets.RowTemplate.Height = 34;
            this.TechniciandgvRecentTickets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.TechniciandgvRecentTickets.Size = new System.Drawing.Size(746, 310);
            this.TechniciandgvRecentTickets.TabIndex = 8;
            // 
            // TechnicianHeaderPanel
            // 
            this.TechnicianHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianHeaderPanel.Controls.Add(this.TechnicianHeaderTitlelbl);
            this.TechnicianHeaderPanel.Controls.Add(this.TechnicianProfilepic);
            this.TechnicianHeaderPanel.Controls.Add(this.TechnicianlblProfileName);
            this.TechnicianHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.TechnicianHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.TechnicianHeaderPanel.Name = "TechnicianHeaderPanel";
            this.TechnicianHeaderPanel.Size = new System.Drawing.Size(786, 60);
            this.TechnicianHeaderPanel.TabIndex = 0;
            // 
            // TechnicianHeaderTitlelbl
            // 
            this.TechnicianHeaderTitlelbl.AutoSize = true;
            this.TechnicianHeaderTitlelbl.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianHeaderTitlelbl.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.TechnicianHeaderTitlelbl.ForeColor = System.Drawing.Color.White;
            this.TechnicianHeaderTitlelbl.Location = new System.Drawing.Point(20, 15);
            this.TechnicianHeaderTitlelbl.Name = "TechnicianHeaderTitlelbl";
            this.TechnicianHeaderTitlelbl.Size = new System.Drawing.Size(240, 30);
            this.TechnicianHeaderTitlelbl.TabIndex = 0;
            this.TechnicianHeaderTitlelbl.Text = "Technician Dashboard";
            // 
            // TechnicianProfilepic
            // 
            this.TechnicianProfilepic.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.TechnicianProfilepic.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianProfilepic.Location = new System.Drawing.Point(548, 12);
            this.TechnicianProfilepic.Name = "TechnicianProfilepic";
            this.TechnicianProfilepic.Size = new System.Drawing.Size(36, 36);
            this.TechnicianProfilepic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.TechnicianProfilepic.TabIndex = 1;
            this.TechnicianProfilepic.TabStop = false;
            // 
            // TechnicianlblProfileName
            // 
            this.TechnicianlblProfileName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.TechnicianlblProfileName.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblProfileName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblProfileName.ForeColor = System.Drawing.Color.White;
            this.TechnicianlblProfileName.Location = new System.Drawing.Point(592, 17);
            this.TechnicianlblProfileName.Name = "TechnicianlblProfileName";
            this.TechnicianlblProfileName.Size = new System.Drawing.Size(184, 26);
            this.TechnicianlblProfileName.TabIndex = 2;
            this.TechnicianlblProfileName.Text = "Maintenance Technician";
            this.TechnicianlblProfileName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TechnicianDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.ClientSize = new System.Drawing.Size(986, 625);
            this.Controls.Add(this.TechnicianMainPanel);
            this.Controls.Add(this.TechnicianSidebarPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TechnicianDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetFlow - Maintenance Technician Dashboard";
            this.TechnicianSidebarPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picAssetFlowLogo)).EndInit();
            this.TechnicianMainPanel.ResumeLayout(false);
            this.TechnicianContentPanel.ResumeLayout(false);
            this.TechnicianContentPanel.PerformLayout();
            this.TechnicianpanelAssigned.ResumeLayout(false);
            this.TechnicianpanelAssigned.PerformLayout();
            this.TechnicianpanelPending.ResumeLayout(false);
            this.TechnicianpanelPending.PerformLayout();
            this.TechnicianpanelInProgress.ResumeLayout(false);
            this.TechnicianpanelInProgress.PerformLayout();
            this.TechnicianpanelCompleted.ResumeLayout(false);
            this.TechnicianpanelCompleted.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TechniciandgvRecentTickets)).EndInit();
            this.TechnicianHeaderPanel.ResumeLayout(false);
            this.TechnicianHeaderPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TechnicianProfilepic)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel TechnicianSidebarPanel;
        private Button TechnecianbtnAssignedTickets;
        private Button TechnecianbtnOngoingMaintenance;
        private Button TechnecianbtnCompletedMaintenance;
        private Button TechnecianbtnMaintenanceHistory;
        private Button btnlogout;

        private Panel TechnicianMainPanel;
        private Panel TechnicianHeaderPanel;
        private Label TechnicianHeaderTitlelbl;
        private PictureBox TechnicianProfilepic;
        private Label TechnicianlblProfileName;

        private Panel TechnicianContentPanel;
        private Label TechnicianlblWelcome;
        private Label TechnicianlblSubtitle;

        private Panel TechnicianpanelAssigned;
        private Panel TechnicianpanelAssignedStrip;
        private Label TechnicianlblAssignedTitle;
        private Label TechnicianlblAssignedCount;

        private Panel TechnicianpanelPending;
        private Panel TechnicianpanelPendingStrip;
        private Label TechnicianlblPendingTitle;
        private Label TechnicianlblPendingCount;

        private Panel TechnicianpanelInProgress;
        private Panel TechnicianpanelInProgressStrip;
        private Label TechnicianlblInProgressTitle;
        private Label TechnicianlblInProgressCount;

        private Panel TechnicianpanelCompleted;
        private Panel TechnicianpanelCompletedStrip;
        private Label TechnicianlblCompletedTitle;
        private Label TechnicianlblCompletedCount;

        private Label TechnicianlblRecentTickets;
        private Button TechnicianbtnViewAllTickets;
        private DataGridView TechniciandgvRecentTickets;
        private PictureBox picAssetFlowLogo;
    }
}