using System;
using System.Drawing;
using System.Windows.Forms;

namespace p
{
    partial class CompletedMaintenance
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
            this.TechnicianCompletedHeaderPanel = new System.Windows.Forms.Panel();
            this.TechnicianCompletedHeaderTitlelbl = new System.Windows.Forms.Label();
            this.TechnicianCompletedContentPanel = new System.Windows.Forms.Panel();
            this.TechnicianlblCompletedSubtitle = new System.Windows.Forms.Label();
            this.TechnicianpanelTotalCompleted = new System.Windows.Forms.Panel();
            this.TechnicianpanelTotalCompletedStrip = new System.Windows.Forms.Panel();
            this.TechnicianlblTotalCompletedTitle = new System.Windows.Forms.Label();
            this.TechnicianlblTotalCompletedCount = new System.Windows.Forms.Label();
            this.TechnicianpanelMonthlyCompleted = new System.Windows.Forms.Panel();
            this.TechnicianpanelMonthlyCompletedStrip = new System.Windows.Forms.Panel();
            this.TechnicianlblMonthlyCompletedTitle = new System.Windows.Forms.Label();
            this.TechnicianlblMonthlyCompletedCount = new System.Windows.Forms.Label();
            this.TechnicianpanelTodayCompleted = new System.Windows.Forms.Panel();
            this.TechnicianpanelTodayCompletedStrip = new System.Windows.Forms.Panel();
            this.TechnicianlblTodayCompletedTitle = new System.Windows.Forms.Label();
            this.TechnicianlblTodayCompletedCount = new System.Windows.Forms.Label();
            this.TechnicianpanelFilterBar = new System.Windows.Forms.Panel();
            this.TechnicianlblSearch = new System.Windows.Forms.Label();
            this.TechniciantxtSearchCompleted = new System.Windows.Forms.TextBox();
            this.TechnicianlblPeriod = new System.Windows.Forms.Label();
            this.TechniciancmbPeriodFilter = new System.Windows.Forms.ComboBox();
            this.TechnicianbtnResetFilter = new System.Windows.Forms.Button();
            this.TechniciandgvCompletedMaintenance = new System.Windows.Forms.DataGridView();
            this.TechnicianpanelMaintenanceDetails = new System.Windows.Forms.Panel();
            this.TechnicianlblMaintenanceDetailsTitle = new System.Windows.Forms.Label();
            this.TechnicianlblDetailTicketId = new System.Windows.Forms.Label();
            this.TechnicianlblDetailAssetId = new System.Windows.Forms.Label();
            this.TechnicianlblDetailEquipmentName = new System.Windows.Forms.Label();
            this.TechnicianlblDetailCompletedDate = new System.Windows.Forms.Label();
            this.TechnicianlblDetailStatus = new System.Windows.Forms.Label();
            this.TechnicianlblDetailCondition = new System.Windows.Forms.Label();
            this.TechnicianlblRepairNotes = new System.Windows.Forms.Label();
            this.TechnicianbtnBack = new System.Windows.Forms.Button();
            this.TechnicianbtnViewFullDetails = new System.Windows.Forms.Button();
            this.TechnicianCompletedHeaderPanel.SuspendLayout();
            this.TechnicianCompletedContentPanel.SuspendLayout();
            this.TechnicianpanelTotalCompleted.SuspendLayout();
            this.TechnicianpanelMonthlyCompleted.SuspendLayout();
            this.TechnicianpanelTodayCompleted.SuspendLayout();
            this.TechnicianpanelFilterBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TechniciandgvCompletedMaintenance)).BeginInit();
            this.TechnicianpanelMaintenanceDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // TechnicianCompletedHeaderPanel
            // 
            this.TechnicianCompletedHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianCompletedHeaderPanel.Controls.Add(this.TechnicianCompletedHeaderTitlelbl);
            this.TechnicianCompletedHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.TechnicianCompletedHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.TechnicianCompletedHeaderPanel.Name = "TechnicianCompletedHeaderPanel";
            this.TechnicianCompletedHeaderPanel.Size = new System.Drawing.Size(986, 60);
            this.TechnicianCompletedHeaderPanel.TabIndex = 0;
            // 
            // TechnicianCompletedHeaderTitlelbl
            // 
            this.TechnicianCompletedHeaderTitlelbl.AutoSize = true;
            this.TechnicianCompletedHeaderTitlelbl.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianCompletedHeaderTitlelbl.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.TechnicianCompletedHeaderTitlelbl.ForeColor = System.Drawing.Color.White;
            this.TechnicianCompletedHeaderTitlelbl.Location = new System.Drawing.Point(20, 13);
            this.TechnicianCompletedHeaderTitlelbl.Name = "TechnicianCompletedHeaderTitlelbl";
            this.TechnicianCompletedHeaderTitlelbl.Size = new System.Drawing.Size(293, 32);
            this.TechnicianCompletedHeaderTitlelbl.TabIndex = 0;
            this.TechnicianCompletedHeaderTitlelbl.Text = "Completed Maintenance";
            // 
            // TechnicianCompletedContentPanel
            // 
            this.TechnicianCompletedContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.TechnicianCompletedContentPanel.Controls.Add(this.TechnicianlblCompletedSubtitle);
            this.TechnicianCompletedContentPanel.Controls.Add(this.TechnicianpanelTotalCompleted);
            this.TechnicianCompletedContentPanel.Controls.Add(this.TechnicianpanelMonthlyCompleted);
            this.TechnicianCompletedContentPanel.Controls.Add(this.TechnicianpanelTodayCompleted);
            this.TechnicianCompletedContentPanel.Controls.Add(this.TechnicianpanelFilterBar);
            this.TechnicianCompletedContentPanel.Controls.Add(this.TechniciandgvCompletedMaintenance);
            this.TechnicianCompletedContentPanel.Controls.Add(this.TechnicianpanelMaintenanceDetails);
            this.TechnicianCompletedContentPanel.Controls.Add(this.TechnicianbtnBack);
            this.TechnicianCompletedContentPanel.Controls.Add(this.TechnicianbtnViewFullDetails);
            this.TechnicianCompletedContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TechnicianCompletedContentPanel.Location = new System.Drawing.Point(0, 60);
            this.TechnicianCompletedContentPanel.Name = "TechnicianCompletedContentPanel";
            this.TechnicianCompletedContentPanel.Size = new System.Drawing.Size(986, 565);
            this.TechnicianCompletedContentPanel.TabIndex = 1;
            // 
            // TechnicianlblCompletedSubtitle
            // 
            this.TechnicianlblCompletedSubtitle.AutoSize = true;
            this.TechnicianlblCompletedSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblCompletedSubtitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.TechnicianlblCompletedSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.TechnicianlblCompletedSubtitle.Location = new System.Drawing.Point(20, 12);
            this.TechnicianlblCompletedSubtitle.Name = "TechnicianlblCompletedSubtitle";
            this.TechnicianlblCompletedSubtitle.Size = new System.Drawing.Size(365, 20);
            this.TechnicianlblCompletedSubtitle.TabIndex = 0;
            this.TechnicianlblCompletedSubtitle.Text = "View completed maintenance tasks and repair details.";
            // 
            // TechnicianpanelTotalCompleted
            // 
            this.TechnicianpanelTotalCompleted.BackColor = System.Drawing.Color.White;
            this.TechnicianpanelTotalCompleted.Controls.Add(this.TechnicianpanelTotalCompletedStrip);
            this.TechnicianpanelTotalCompleted.Controls.Add(this.TechnicianlblTotalCompletedTitle);
            this.TechnicianpanelTotalCompleted.Controls.Add(this.TechnicianlblTotalCompletedCount);
            this.TechnicianpanelTotalCompleted.Location = new System.Drawing.Point(20, 45);
            this.TechnicianpanelTotalCompleted.Name = "TechnicianpanelTotalCompleted";
            this.TechnicianpanelTotalCompleted.Size = new System.Drawing.Size(306, 80);
            this.TechnicianpanelTotalCompleted.TabIndex = 1;
            // 
            // TechnicianpanelTotalCompletedStrip
            // 
            this.TechnicianpanelTotalCompletedStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianpanelTotalCompletedStrip.Dock = System.Windows.Forms.DockStyle.Left;
            this.TechnicianpanelTotalCompletedStrip.Location = new System.Drawing.Point(0, 0);
            this.TechnicianpanelTotalCompletedStrip.Name = "TechnicianpanelTotalCompletedStrip";
            this.TechnicianpanelTotalCompletedStrip.Size = new System.Drawing.Size(5, 80);
            this.TechnicianpanelTotalCompletedStrip.TabIndex = 0;
            // 
            // TechnicianlblTotalCompletedTitle
            // 
            this.TechnicianlblTotalCompletedTitle.AutoSize = true;
            this.TechnicianlblTotalCompletedTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblTotalCompletedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.TechnicianlblTotalCompletedTitle.Location = new System.Drawing.Point(15, 9);
            this.TechnicianlblTotalCompletedTitle.Name = "TechnicianlblTotalCompletedTitle";
            this.TechnicianlblTotalCompletedTitle.Size = new System.Drawing.Size(124, 20);
            this.TechnicianlblTotalCompletedTitle.TabIndex = 1;
            this.TechnicianlblTotalCompletedTitle.Text = "Total Completed";
            // 
            // TechnicianlblTotalCompletedCount
            // 
            this.TechnicianlblTotalCompletedCount.AutoSize = true;
            this.TechnicianlblTotalCompletedCount.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblTotalCompletedCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblTotalCompletedCount.Location = new System.Drawing.Point(14, 29);
            this.TechnicianlblTotalCompletedCount.Name = "TechnicianlblTotalCompletedCount";
            this.TechnicianlblTotalCompletedCount.Size = new System.Drawing.Size(40, 46);
            this.TechnicianlblTotalCompletedCount.TabIndex = 2;
            this.TechnicianlblTotalCompletedCount.Text = "0";
            // 
            // TechnicianpanelMonthlyCompleted
            // 
            this.TechnicianpanelMonthlyCompleted.BackColor = System.Drawing.Color.White;
            this.TechnicianpanelMonthlyCompleted.Controls.Add(this.TechnicianpanelMonthlyCompletedStrip);
            this.TechnicianpanelMonthlyCompleted.Controls.Add(this.TechnicianlblMonthlyCompletedTitle);
            this.TechnicianpanelMonthlyCompleted.Controls.Add(this.TechnicianlblMonthlyCompletedCount);
            this.TechnicianpanelMonthlyCompleted.Location = new System.Drawing.Point(340, 45);
            this.TechnicianpanelMonthlyCompleted.Name = "TechnicianpanelMonthlyCompleted";
            this.TechnicianpanelMonthlyCompleted.Size = new System.Drawing.Size(306, 80);
            this.TechnicianpanelMonthlyCompleted.TabIndex = 2;
            // 
            // TechnicianpanelMonthlyCompletedStrip
            // 
            this.TechnicianpanelMonthlyCompletedStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.TechnicianpanelMonthlyCompletedStrip.Dock = System.Windows.Forms.DockStyle.Left;
            this.TechnicianpanelMonthlyCompletedStrip.Location = new System.Drawing.Point(0, 0);
            this.TechnicianpanelMonthlyCompletedStrip.Name = "TechnicianpanelMonthlyCompletedStrip";
            this.TechnicianpanelMonthlyCompletedStrip.Size = new System.Drawing.Size(5, 80);
            this.TechnicianpanelMonthlyCompletedStrip.TabIndex = 0;
            // 
            // TechnicianlblMonthlyCompletedTitle
            // 
            this.TechnicianlblMonthlyCompletedTitle.AutoSize = true;
            this.TechnicianlblMonthlyCompletedTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblMonthlyCompletedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.TechnicianlblMonthlyCompletedTitle.Location = new System.Drawing.Point(15, 9);
            this.TechnicianlblMonthlyCompletedTitle.Name = "TechnicianlblMonthlyCompletedTitle";
            this.TechnicianlblMonthlyCompletedTitle.Size = new System.Drawing.Size(169, 20);
            this.TechnicianlblMonthlyCompletedTitle.TabIndex = 1;
            this.TechnicianlblMonthlyCompletedTitle.Text = "Completed This Month";
            // 
            // TechnicianlblMonthlyCompletedCount
            // 
            this.TechnicianlblMonthlyCompletedCount.AutoSize = true;
            this.TechnicianlblMonthlyCompletedCount.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblMonthlyCompletedCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.TechnicianlblMonthlyCompletedCount.Location = new System.Drawing.Point(14, 29);
            this.TechnicianlblMonthlyCompletedCount.Name = "TechnicianlblMonthlyCompletedCount";
            this.TechnicianlblMonthlyCompletedCount.Size = new System.Drawing.Size(40, 46);
            this.TechnicianlblMonthlyCompletedCount.TabIndex = 2;
            this.TechnicianlblMonthlyCompletedCount.Text = "0";
            // 
            // TechnicianpanelTodayCompleted
            // 
            this.TechnicianpanelTodayCompleted.BackColor = System.Drawing.Color.White;
            this.TechnicianpanelTodayCompleted.Controls.Add(this.TechnicianpanelTodayCompletedStrip);
            this.TechnicianpanelTodayCompleted.Controls.Add(this.TechnicianlblTodayCompletedTitle);
            this.TechnicianpanelTodayCompleted.Controls.Add(this.TechnicianlblTodayCompletedCount);
            this.TechnicianpanelTodayCompleted.Location = new System.Drawing.Point(660, 45);
            this.TechnicianpanelTodayCompleted.Name = "TechnicianpanelTodayCompleted";
            this.TechnicianpanelTodayCompleted.Size = new System.Drawing.Size(306, 80);
            this.TechnicianpanelTodayCompleted.TabIndex = 3;
            // 
            // TechnicianpanelTodayCompletedStrip
            // 
            this.TechnicianpanelTodayCompletedStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.TechnicianpanelTodayCompletedStrip.Dock = System.Windows.Forms.DockStyle.Left;
            this.TechnicianpanelTodayCompletedStrip.Location = new System.Drawing.Point(0, 0);
            this.TechnicianpanelTodayCompletedStrip.Name = "TechnicianpanelTodayCompletedStrip";
            this.TechnicianpanelTodayCompletedStrip.Size = new System.Drawing.Size(5, 80);
            this.TechnicianpanelTodayCompletedStrip.TabIndex = 0;
            // 
            // TechnicianlblTodayCompletedTitle
            // 
            this.TechnicianlblTodayCompletedTitle.AutoSize = true;
            this.TechnicianlblTodayCompletedTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblTodayCompletedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.TechnicianlblTodayCompletedTitle.Location = new System.Drawing.Point(15, 9);
            this.TechnicianlblTodayCompletedTitle.Name = "TechnicianlblTodayCompletedTitle";
            this.TechnicianlblTodayCompletedTitle.Size = new System.Drawing.Size(131, 20);
            this.TechnicianlblTodayCompletedTitle.TabIndex = 1;
            this.TechnicianlblTodayCompletedTitle.Text = "Completed Today";
            // 
            // TechnicianlblTodayCompletedCount
            // 
            this.TechnicianlblTodayCompletedCount.AutoSize = true;
            this.TechnicianlblTodayCompletedCount.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblTodayCompletedCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.TechnicianlblTodayCompletedCount.Location = new System.Drawing.Point(14, 29);
            this.TechnicianlblTodayCompletedCount.Name = "TechnicianlblTodayCompletedCount";
            this.TechnicianlblTodayCompletedCount.Size = new System.Drawing.Size(40, 46);
            this.TechnicianlblTodayCompletedCount.TabIndex = 2;
            this.TechnicianlblTodayCompletedCount.Text = "0";
            // 
            // TechnicianpanelFilterBar
            // 
            this.TechnicianpanelFilterBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TechnicianpanelFilterBar.BackColor = System.Drawing.Color.White;
            this.TechnicianpanelFilterBar.Controls.Add(this.TechnicianlblSearch);
            this.TechnicianpanelFilterBar.Controls.Add(this.TechniciantxtSearchCompleted);
            this.TechnicianpanelFilterBar.Controls.Add(this.TechnicianlblPeriod);
            this.TechnicianpanelFilterBar.Controls.Add(this.TechniciancmbPeriodFilter);
            this.TechnicianpanelFilterBar.Controls.Add(this.TechnicianbtnResetFilter);
            this.TechnicianpanelFilterBar.Location = new System.Drawing.Point(20, 138);
            this.TechnicianpanelFilterBar.Name = "TechnicianpanelFilterBar";
            this.TechnicianpanelFilterBar.Size = new System.Drawing.Size(946, 50);
            this.TechnicianpanelFilterBar.TabIndex = 4;
            // 
            // TechnicianlblSearch
            // 
            this.TechnicianlblSearch.AutoSize = true;
            this.TechnicianlblSearch.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblSearch.Location = new System.Drawing.Point(15, 16);
            this.TechnicianlblSearch.Name = "TechnicianlblSearch";
            this.TechnicianlblSearch.Size = new System.Drawing.Size(58, 19);
            this.TechnicianlblSearch.TabIndex = 0;
            this.TechnicianlblSearch.Text = "Search:";
            // 
            // TechniciantxtSearchCompleted
            // 
            this.TechniciantxtSearchCompleted.BackColor = System.Drawing.Color.White;
            this.TechniciantxtSearchCompleted.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TechniciantxtSearchCompleted.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.TechniciantxtSearchCompleted.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechniciantxtSearchCompleted.Location = new System.Drawing.Point(85, 11);
            this.TechniciantxtSearchCompleted.Name = "TechniciantxtSearchCompleted";
            this.TechniciantxtSearchCompleted.Size = new System.Drawing.Size(390, 27);
            this.TechniciantxtSearchCompleted.TabIndex = 1;
            // 
            // TechnicianlblPeriod
            // 
            this.TechnicianlblPeriod.AutoSize = true;
            this.TechnicianlblPeriod.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblPeriod.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblPeriod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblPeriod.Location = new System.Drawing.Point(495, 16);
            this.TechnicianlblPeriod.Name = "TechnicianlblPeriod";
            this.TechnicianlblPeriod.Size = new System.Drawing.Size(58, 19);
            this.TechnicianlblPeriod.TabIndex = 2;
            this.TechnicianlblPeriod.Text = "Period:";
            // 
            // TechniciancmbPeriodFilter
            // 
            this.TechniciancmbPeriodFilter.BackColor = System.Drawing.Color.White;
            this.TechniciancmbPeriodFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.TechniciancmbPeriodFilter.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.TechniciancmbPeriodFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechniciancmbPeriodFilter.FormattingEnabled = true;
            this.TechniciancmbPeriodFilter.Items.AddRange(new object[] {
            "All Time",
            "Today",
            "This Week",
            "This Month",
            "This Year"});
            this.TechniciancmbPeriodFilter.Location = new System.Drawing.Point(565, 11);
            this.TechniciancmbPeriodFilter.Name = "TechniciancmbPeriodFilter";
            this.TechniciancmbPeriodFilter.Size = new System.Drawing.Size(230, 28);
            this.TechniciancmbPeriodFilter.TabIndex = 3;
            // 
            // TechnicianbtnResetFilter
            // 
            this.TechnicianbtnResetFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.TechnicianbtnResetFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.TechnicianbtnResetFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.TechnicianbtnResetFilter.FlatAppearance.BorderSize = 0;
            this.TechnicianbtnResetFilter.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(65)))), ((int)(((byte)(72)))));
            this.TechnicianbtnResetFilter.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(83)))), ((int)(((byte)(92)))));
            this.TechnicianbtnResetFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TechnicianbtnResetFilter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianbtnResetFilter.ForeColor = System.Drawing.Color.White;
            this.TechnicianbtnResetFilter.Location = new System.Drawing.Point(815, 9);
            this.TechnicianbtnResetFilter.Name = "TechnicianbtnResetFilter";
            this.TechnicianbtnResetFilter.Size = new System.Drawing.Size(115, 32);
            this.TechnicianbtnResetFilter.TabIndex = 4;
            this.TechnicianbtnResetFilter.Text = "Reset";
            this.TechnicianbtnResetFilter.UseVisualStyleBackColor = false;
            // 
            // TechniciandgvCompletedMaintenance
            // 
            this.TechniciandgvCompletedMaintenance.AllowUserToAddRows = false;
            this.TechniciandgvCompletedMaintenance.AllowUserToDeleteRows = false;
            this.TechniciandgvCompletedMaintenance.AllowUserToResizeColumns = false;
            this.TechniciandgvCompletedMaintenance.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(226)))), ((int)(((byte)(211)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechniciandgvCompletedMaintenance.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.TechniciandgvCompletedMaintenance.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TechniciandgvCompletedMaintenance.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.TechniciandgvCompletedMaintenance.BackgroundColor = System.Drawing.Color.White;
            this.TechniciandgvCompletedMaintenance.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TechniciandgvCompletedMaintenance.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.TechniciandgvCompletedMaintenance.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.TechniciandgvCompletedMaintenance.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.TechniciandgvCompletedMaintenance.ColumnHeadersHeight = 38;
            this.TechniciandgvCompletedMaintenance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(226)))), ((int)(((byte)(211)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.TechniciandgvCompletedMaintenance.DefaultCellStyle = dataGridViewCellStyle3;
            this.TechniciandgvCompletedMaintenance.EnableHeadersVisualStyles = false;
            this.TechniciandgvCompletedMaintenance.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.TechniciandgvCompletedMaintenance.Location = new System.Drawing.Point(20, 200);
            this.TechniciandgvCompletedMaintenance.MultiSelect = false;
            this.TechniciandgvCompletedMaintenance.Name = "TechniciandgvCompletedMaintenance";
            this.TechniciandgvCompletedMaintenance.ReadOnly = true;
            this.TechniciandgvCompletedMaintenance.RowHeadersVisible = false;
            this.TechniciandgvCompletedMaintenance.RowTemplate.Height = 32;
            this.TechniciandgvCompletedMaintenance.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.TechniciandgvCompletedMaintenance.Size = new System.Drawing.Size(946, 165);
            this.TechniciandgvCompletedMaintenance.TabIndex = 5;
            // 
            // TechnicianpanelMaintenanceDetails
            // 
            this.TechnicianpanelMaintenanceDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TechnicianpanelMaintenanceDetails.BackColor = System.Drawing.Color.White;
            this.TechnicianpanelMaintenanceDetails.Controls.Add(this.TechnicianlblMaintenanceDetailsTitle);
            this.TechnicianpanelMaintenanceDetails.Controls.Add(this.TechnicianlblDetailTicketId);
            this.TechnicianpanelMaintenanceDetails.Controls.Add(this.TechnicianlblDetailAssetId);
            this.TechnicianpanelMaintenanceDetails.Controls.Add(this.TechnicianlblDetailEquipmentName);
            this.TechnicianpanelMaintenanceDetails.Controls.Add(this.TechnicianlblDetailCompletedDate);
            this.TechnicianpanelMaintenanceDetails.Controls.Add(this.TechnicianlblDetailStatus);
            this.TechnicianpanelMaintenanceDetails.Controls.Add(this.TechnicianlblDetailCondition);
            this.TechnicianpanelMaintenanceDetails.Controls.Add(this.TechnicianlblRepairNotes);
            this.TechnicianpanelMaintenanceDetails.Location = new System.Drawing.Point(20, 377);
            this.TechnicianpanelMaintenanceDetails.Name = "TechnicianpanelMaintenanceDetails";
            this.TechnicianpanelMaintenanceDetails.Size = new System.Drawing.Size(946, 121);
            this.TechnicianpanelMaintenanceDetails.TabIndex = 6;
            // 
            // TechnicianlblMaintenanceDetailsTitle
            // 
            this.TechnicianlblMaintenanceDetailsTitle.AutoSize = true;
            this.TechnicianlblMaintenanceDetailsTitle.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblMaintenanceDetailsTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblMaintenanceDetailsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblMaintenanceDetailsTitle.Location = new System.Drawing.Point(15, 6);
            this.TechnicianlblMaintenanceDetailsTitle.Name = "TechnicianlblMaintenanceDetailsTitle";
            this.TechnicianlblMaintenanceDetailsTitle.Size = new System.Drawing.Size(186, 25);
            this.TechnicianlblMaintenanceDetailsTitle.TabIndex = 0;
            this.TechnicianlblMaintenanceDetailsTitle.Text = "Maintenance Details";
            // 
            // TechnicianlblDetailTicketId
            // 
            this.TechnicianlblDetailTicketId.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblDetailTicketId.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblDetailTicketId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblDetailTicketId.Location = new System.Drawing.Point(15, 35);
            this.TechnicianlblDetailTicketId.Name = "TechnicianlblDetailTicketId";
            this.TechnicianlblDetailTicketId.Size = new System.Drawing.Size(280, 22);
            this.TechnicianlblDetailTicketId.TabIndex = 1;
            this.TechnicianlblDetailTicketId.Text = "Ticket ID: -";
            // 
            // TechnicianlblDetailAssetId
            // 
            this.TechnicianlblDetailAssetId.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblDetailAssetId.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblDetailAssetId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblDetailAssetId.Location = new System.Drawing.Point(325, 35);
            this.TechnicianlblDetailAssetId.Name = "TechnicianlblDetailAssetId";
            this.TechnicianlblDetailAssetId.Size = new System.Drawing.Size(280, 22);
            this.TechnicianlblDetailAssetId.TabIndex = 2;
            this.TechnicianlblDetailAssetId.Text = "Asset ID: -";
            // 
            // TechnicianlblDetailEquipmentName
            // 
            this.TechnicianlblDetailEquipmentName.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblDetailEquipmentName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblDetailEquipmentName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblDetailEquipmentName.Location = new System.Drawing.Point(635, 35);
            this.TechnicianlblDetailEquipmentName.Name = "TechnicianlblDetailEquipmentName";
            this.TechnicianlblDetailEquipmentName.Size = new System.Drawing.Size(295, 22);
            this.TechnicianlblDetailEquipmentName.TabIndex = 3;
            this.TechnicianlblDetailEquipmentName.Text = "Equipment: -";
            // 
            // TechnicianlblDetailCompletedDate
            // 
            this.TechnicianlblDetailCompletedDate.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblDetailCompletedDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TechnicianlblDetailCompletedDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.TechnicianlblDetailCompletedDate.Location = new System.Drawing.Point(15, 59);
            this.TechnicianlblDetailCompletedDate.Name = "TechnicianlblDetailCompletedDate";
            this.TechnicianlblDetailCompletedDate.Size = new System.Drawing.Size(300, 22);
            this.TechnicianlblDetailCompletedDate.TabIndex = 4;
            this.TechnicianlblDetailCompletedDate.Text = "Completed Date: -";
            // 
            // TechnicianlblDetailStatus
            // 
            this.TechnicianlblDetailStatus.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblDetailStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblDetailStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.TechnicianlblDetailStatus.Location = new System.Drawing.Point(325, 59);
            this.TechnicianlblDetailStatus.Name = "TechnicianlblDetailStatus";
            this.TechnicianlblDetailStatus.Size = new System.Drawing.Size(280, 22);
            this.TechnicianlblDetailStatus.TabIndex = 5;
            this.TechnicianlblDetailStatus.Text = "Status: -";
            // 
            // TechnicianlblDetailCondition
            // 
            this.TechnicianlblDetailCondition.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblDetailCondition.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblDetailCondition.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblDetailCondition.Location = new System.Drawing.Point(635, 59);
            this.TechnicianlblDetailCondition.Name = "TechnicianlblDetailCondition";
            this.TechnicianlblDetailCondition.Size = new System.Drawing.Size(295, 22);
            this.TechnicianlblDetailCondition.TabIndex = 6;
            this.TechnicianlblDetailCondition.Text = "Condition: -";
            // 
            // TechnicianlblRepairNotes
            // 
            this.TechnicianlblRepairNotes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TechnicianlblRepairNotes.AutoEllipsis = true;
            this.TechnicianlblRepairNotes.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblRepairNotes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TechnicianlblRepairNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblRepairNotes.Location = new System.Drawing.Point(15, 85);
            this.TechnicianlblRepairNotes.Name = "TechnicianlblRepairNotes";
            this.TechnicianlblRepairNotes.Size = new System.Drawing.Size(915, 28);
            this.TechnicianlblRepairNotes.TabIndex = 7;
            this.TechnicianlblRepairNotes.Text = "Repair Notes: Select a completed ticket from the list above.";
            // 
            // TechnicianbtnBack
            // 
            this.TechnicianbtnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.TechnicianbtnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.TechnicianbtnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.TechnicianbtnBack.FlatAppearance.BorderSize = 0;
            this.TechnicianbtnBack.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(65)))), ((int)(((byte)(72)))));
            this.TechnicianbtnBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(83)))), ((int)(((byte)(92)))));
            this.TechnicianbtnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TechnicianbtnBack.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.TechnicianbtnBack.ForeColor = System.Drawing.Color.White;
            this.TechnicianbtnBack.Location = new System.Drawing.Point(20, 510);
            this.TechnicianbtnBack.Name = "TechnicianbtnBack";
            this.TechnicianbtnBack.Size = new System.Drawing.Size(125, 40);
            this.TechnicianbtnBack.TabIndex = 7;
            this.TechnicianbtnBack.Text = "Back";
            this.TechnicianbtnBack.UseVisualStyleBackColor = false;
            this.TechnicianbtnBack.Click += new System.EventHandler(this.TechnicianbtnBack_Click);
            // 
            // TechnicianbtnViewFullDetails
            // 
            this.TechnicianbtnViewFullDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.TechnicianbtnViewFullDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianbtnViewFullDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.TechnicianbtnViewFullDetails.FlatAppearance.BorderSize = 0;
            this.TechnicianbtnViewFullDetails.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.TechnicianbtnViewFullDetails.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(89)))));
            this.TechnicianbtnViewFullDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TechnicianbtnViewFullDetails.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.TechnicianbtnViewFullDetails.ForeColor = System.Drawing.Color.White;
            this.TechnicianbtnViewFullDetails.Location = new System.Drawing.Point(746, 510);
            this.TechnicianbtnViewFullDetails.Name = "TechnicianbtnViewFullDetails";
            this.TechnicianbtnViewFullDetails.Size = new System.Drawing.Size(220, 40);
            this.TechnicianbtnViewFullDetails.TabIndex = 8;
            this.TechnicianbtnViewFullDetails.Text = "View Full Details";
            this.TechnicianbtnViewFullDetails.UseVisualStyleBackColor = false;
            // 
            // CompletedMaintenance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.ClientSize = new System.Drawing.Size(986, 625);
            this.Controls.Add(this.TechnicianCompletedContentPanel);
            this.Controls.Add(this.TechnicianCompletedHeaderPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CompletedMaintenance";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetFlow - Completed Maintenance";
            this.Load += new System.EventHandler(this.CompletedMaintenance_Load);
            this.TechnicianCompletedHeaderPanel.ResumeLayout(false);
            this.TechnicianCompletedHeaderPanel.PerformLayout();
            this.TechnicianCompletedContentPanel.ResumeLayout(false);
            this.TechnicianCompletedContentPanel.PerformLayout();
            this.TechnicianpanelTotalCompleted.ResumeLayout(false);
            this.TechnicianpanelTotalCompleted.PerformLayout();
            this.TechnicianpanelMonthlyCompleted.ResumeLayout(false);
            this.TechnicianpanelMonthlyCompleted.PerformLayout();
            this.TechnicianpanelTodayCompleted.ResumeLayout(false);
            this.TechnicianpanelTodayCompleted.PerformLayout();
            this.TechnicianpanelFilterBar.ResumeLayout(false);
            this.TechnicianpanelFilterBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TechniciandgvCompletedMaintenance)).EndInit();
            this.TechnicianpanelMaintenanceDetails.ResumeLayout(false);
            this.TechnicianpanelMaintenanceDetails.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel TechnicianCompletedHeaderPanel;
        private Panel TechnicianCompletedContentPanel;

        private Label TechnicianCompletedHeaderTitlelbl;
        private Label TechnicianlblCompletedSubtitle;

        private Panel TechnicianpanelTotalCompleted;
        private Panel TechnicianpanelTotalCompletedStrip;
        private Label TechnicianlblTotalCompletedTitle;
        private Label TechnicianlblTotalCompletedCount;

        private Panel TechnicianpanelMonthlyCompleted;
        private Panel TechnicianpanelMonthlyCompletedStrip;
        private Label TechnicianlblMonthlyCompletedTitle;
        private Label TechnicianlblMonthlyCompletedCount;

        private Panel TechnicianpanelTodayCompleted;
        private Panel TechnicianpanelTodayCompletedStrip;
        private Label TechnicianlblTodayCompletedTitle;
        private Label TechnicianlblTodayCompletedCount;

        private Panel TechnicianpanelFilterBar;
        private Label TechnicianlblSearch;
        private TextBox TechniciantxtSearchCompleted;
        private Label TechnicianlblPeriod;
        private ComboBox TechniciancmbPeriodFilter;
        private Button TechnicianbtnResetFilter;

        private DataGridView TechniciandgvCompletedMaintenance;

        private Panel TechnicianpanelMaintenanceDetails;
        private Label TechnicianlblMaintenanceDetailsTitle;
        private Label TechnicianlblDetailTicketId;
        private Label TechnicianlblDetailAssetId;
        private Label TechnicianlblDetailEquipmentName;
        private Label TechnicianlblDetailCompletedDate;
        private Label TechnicianlblDetailStatus;
        private Label TechnicianlblDetailCondition;
        private Label TechnicianlblRepairNotes;

        private Button TechnicianbtnBack;
        private Button TechnicianbtnViewFullDetails;
    }
}