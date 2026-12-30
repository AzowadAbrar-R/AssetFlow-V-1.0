using System;
using System.Drawing;
using System.Windows.Forms;

namespace p
{
    partial class MaintenanceHistory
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
            this.TechnicianHistoryHeaderPanel = new System.Windows.Forms.Panel();
            this.TechnicianlblHistoryHeaderTitle = new System.Windows.Forms.Label();
            this.TechnicianHistoryContentPanel = new System.Windows.Forms.Panel();
            this.TechnicianlblHistorySubtitle = new System.Windows.Forms.Label();
            this.TechnicianpanelHistoryFilter = new System.Windows.Forms.Panel();
            this.TechnicianlblHistoryFilter = new System.Windows.Forms.Label();
            this.TechniciancmbHistoryResultFilter = new System.Windows.Forms.ComboBox();
            this.TechnicianlblSearchHistory = new System.Windows.Forms.Label();
            this.TechniciantxtSearchHistory = new System.Windows.Forms.TextBox();
            this.TechnicianbtnResetHistory = new System.Windows.Forms.Button();
            this.TechniciandgvMaintenanceHistory = new System.Windows.Forms.DataGridView();
            this.TechnicianpanelCompletedDetails = new System.Windows.Forms.Panel();
            this.TechnicianlblHistoryTitle = new System.Windows.Forms.Label();
            this.TechnicianlblHistTicketId = new System.Windows.Forms.Label();
            this.TechnicianlblHistAssetId = new System.Windows.Forms.Label();
            this.TechnicianlblHistEquipment = new System.Windows.Forms.Label();
            this.TechnicianlblHistCompletionDate = new System.Windows.Forms.Label();
            this.TechnicianlblHistTestingResult = new System.Windows.Forms.Label();
            this.TechnicianlblHistPartsReplaced = new System.Windows.Forms.Label();
            this.TechnicianlblHistProblemDesc = new System.Windows.Forms.Label();
            this.TechnicianlblHistRepairDetails = new System.Windows.Forms.Label();
            this.TechnicianbtnBack = new System.Windows.Forms.Button();
            this.TechnicianHistoryHeaderPanel.SuspendLayout();
            this.TechnicianHistoryContentPanel.SuspendLayout();
            this.TechnicianpanelHistoryFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TechniciandgvMaintenanceHistory)).BeginInit();
            this.TechnicianpanelCompletedDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // TechnicianHistoryHeaderPanel
            // 
            this.TechnicianHistoryHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianHistoryHeaderPanel.Controls.Add(this.TechnicianlblHistoryHeaderTitle);
            this.TechnicianHistoryHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.TechnicianHistoryHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.TechnicianHistoryHeaderPanel.Name = "TechnicianHistoryHeaderPanel";
            this.TechnicianHistoryHeaderPanel.Size = new System.Drawing.Size(986, 60);
            this.TechnicianHistoryHeaderPanel.TabIndex = 0;
            // 
            // TechnicianlblHistoryHeaderTitle
            // 
            this.TechnicianlblHistoryHeaderTitle.AutoSize = true;
            this.TechnicianlblHistoryHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblHistoryHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblHistoryHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.TechnicianlblHistoryHeaderTitle.Location = new System.Drawing.Point(20, 13);
            this.TechnicianlblHistoryHeaderTitle.Name = "TechnicianlblHistoryHeaderTitle";
            this.TechnicianlblHistoryHeaderTitle.Size = new System.Drawing.Size(253, 32);
            this.TechnicianlblHistoryHeaderTitle.TabIndex = 0;
            this.TechnicianlblHistoryHeaderTitle.Text = "Maintenance History";
            // 
            // TechnicianHistoryContentPanel
            // 
            this.TechnicianHistoryContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.TechnicianHistoryContentPanel.Controls.Add(this.TechnicianlblHistorySubtitle);
            this.TechnicianHistoryContentPanel.Controls.Add(this.TechnicianpanelHistoryFilter);
            this.TechnicianHistoryContentPanel.Controls.Add(this.TechniciandgvMaintenanceHistory);
            this.TechnicianHistoryContentPanel.Controls.Add(this.TechnicianpanelCompletedDetails);
            this.TechnicianHistoryContentPanel.Controls.Add(this.TechnicianbtnBack);
            this.TechnicianHistoryContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TechnicianHistoryContentPanel.Location = new System.Drawing.Point(0, 60);
            this.TechnicianHistoryContentPanel.Name = "TechnicianHistoryContentPanel";
            this.TechnicianHistoryContentPanel.Size = new System.Drawing.Size(986, 565);
            this.TechnicianHistoryContentPanel.TabIndex = 1;
            // 
            // TechnicianlblHistorySubtitle
            // 
            this.TechnicianlblHistorySubtitle.AutoSize = true;
            this.TechnicianlblHistorySubtitle.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblHistorySubtitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.TechnicianlblHistorySubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.TechnicianlblHistorySubtitle.Location = new System.Drawing.Point(20, 12);
            this.TechnicianlblHistorySubtitle.Name = "TechnicianlblHistorySubtitle";
            this.TechnicianlblHistorySubtitle.Size = new System.Drawing.Size(464, 20);
            this.TechnicianlblHistorySubtitle.TabIndex = 0;
            this.TechnicianlblHistorySubtitle.Text = "View previous maintenance records, repair details and testing results.";
            // 
            // TechnicianpanelHistoryFilter
            // 
            this.TechnicianpanelHistoryFilter.BackColor = System.Drawing.Color.White;
            this.TechnicianpanelHistoryFilter.Controls.Add(this.TechnicianlblHistoryFilter);
            this.TechnicianpanelHistoryFilter.Controls.Add(this.TechniciancmbHistoryResultFilter);
            this.TechnicianpanelHistoryFilter.Controls.Add(this.TechnicianlblSearchHistory);
            this.TechnicianpanelHistoryFilter.Controls.Add(this.TechniciantxtSearchHistory);
            this.TechnicianpanelHistoryFilter.Controls.Add(this.TechnicianbtnResetHistory);
            this.TechnicianpanelHistoryFilter.Location = new System.Drawing.Point(20, 45);
            this.TechnicianpanelHistoryFilter.Name = "TechnicianpanelHistoryFilter";
            this.TechnicianpanelHistoryFilter.Size = new System.Drawing.Size(946, 55);
            this.TechnicianpanelHistoryFilter.TabIndex = 1;
            // 
            // TechnicianlblHistoryFilter
            // 
            this.TechnicianlblHistoryFilter.AutoSize = true;
            this.TechnicianlblHistoryFilter.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblHistoryFilter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblHistoryFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblHistoryFilter.Location = new System.Drawing.Point(15, 18);
            this.TechnicianlblHistoryFilter.Name = "TechnicianlblHistoryFilter";
            this.TechnicianlblHistoryFilter.Size = new System.Drawing.Size(53, 19);
            this.TechnicianlblHistoryFilter.TabIndex = 0;
            this.TechnicianlblHistoryFilter.Text = "Result:";
            // 
            // TechniciancmbHistoryResultFilter
            // 
            this.TechniciancmbHistoryResultFilter.BackColor = System.Drawing.Color.White;
            this.TechniciancmbHistoryResultFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.TechniciancmbHistoryResultFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TechniciancmbHistoryResultFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechniciancmbHistoryResultFilter.FormattingEnabled = true;
            this.TechniciancmbHistoryResultFilter.Items.AddRange(new object[] {
            "All",
            "Repaired",
            "Unrepairable"});
            this.TechniciancmbHistoryResultFilter.Location = new System.Drawing.Point(80, 14);
            this.TechniciancmbHistoryResultFilter.Name = "TechniciancmbHistoryResultFilter";
            this.TechniciancmbHistoryResultFilter.Size = new System.Drawing.Size(190, 25);
            this.TechniciancmbHistoryResultFilter.TabIndex = 1;
            // 
            // TechnicianlblSearchHistory
            // 
            this.TechnicianlblSearchHistory.AutoSize = true;
            this.TechnicianlblSearchHistory.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblSearchHistory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblSearchHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblSearchHistory.Location = new System.Drawing.Point(290, 18);
            this.TechnicianlblSearchHistory.Name = "TechnicianlblSearchHistory";
            this.TechnicianlblSearchHistory.Size = new System.Drawing.Size(58, 19);
            this.TechnicianlblSearchHistory.TabIndex = 2;
            this.TechnicianlblSearchHistory.Text = "Search:";
            // 
            // TechniciantxtSearchHistory
            // 
            this.TechniciantxtSearchHistory.BackColor = System.Drawing.Color.White;
            this.TechniciantxtSearchHistory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TechniciantxtSearchHistory.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.TechniciantxtSearchHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechniciantxtSearchHistory.Location = new System.Drawing.Point(355, 13);
            this.TechniciantxtSearchHistory.Name = "TechniciantxtSearchHistory";
            this.TechniciantxtSearchHistory.Size = new System.Drawing.Size(420, 27);
            this.TechniciantxtSearchHistory.TabIndex = 3;
            // 
            // TechnicianbtnResetHistory
            // 
            this.TechnicianbtnResetHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.TechnicianbtnResetHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.TechnicianbtnResetHistory.FlatAppearance.BorderSize = 0;
            this.TechnicianbtnResetHistory.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(65)))), ((int)(((byte)(72)))));
            this.TechnicianbtnResetHistory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(83)))), ((int)(((byte)(92)))));
            this.TechnicianbtnResetHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TechnicianbtnResetHistory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianbtnResetHistory.ForeColor = System.Drawing.Color.White;
            this.TechnicianbtnResetHistory.Location = new System.Drawing.Point(795, 10);
            this.TechnicianbtnResetHistory.Name = "TechnicianbtnResetHistory";
            this.TechnicianbtnResetHistory.Size = new System.Drawing.Size(135, 35);
            this.TechnicianbtnResetHistory.TabIndex = 4;
            this.TechnicianbtnResetHistory.Text = "Reset";
            this.TechnicianbtnResetHistory.UseVisualStyleBackColor = false;
            // 
            // TechniciandgvMaintenanceHistory
            // 
            this.TechniciandgvMaintenanceHistory.AllowUserToAddRows = false;
            this.TechniciandgvMaintenanceHistory.AllowUserToDeleteRows = false;
            this.TechniciandgvMaintenanceHistory.AllowUserToResizeColumns = false;
            this.TechniciandgvMaintenanceHistory.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(226)))), ((int)(((byte)(211)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechniciandgvMaintenanceHistory.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.TechniciandgvMaintenanceHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.TechniciandgvMaintenanceHistory.BackgroundColor = System.Drawing.Color.White;
            this.TechniciandgvMaintenanceHistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TechniciandgvMaintenanceHistory.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.TechniciandgvMaintenanceHistory.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.TechniciandgvMaintenanceHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.TechniciandgvMaintenanceHistory.ColumnHeadersHeight = 38;
            this.TechniciandgvMaintenanceHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(226)))), ((int)(((byte)(211)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.TechniciandgvMaintenanceHistory.DefaultCellStyle = dataGridViewCellStyle3;
            this.TechniciandgvMaintenanceHistory.EnableHeadersVisualStyles = false;
            this.TechniciandgvMaintenanceHistory.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.TechniciandgvMaintenanceHistory.Location = new System.Drawing.Point(20, 112);
            this.TechniciandgvMaintenanceHistory.MultiSelect = false;
            this.TechniciandgvMaintenanceHistory.Name = "TechniciandgvMaintenanceHistory";
            this.TechniciandgvMaintenanceHistory.ReadOnly = true;
            this.TechniciandgvMaintenanceHistory.RowHeadersVisible = false;
            this.TechniciandgvMaintenanceHistory.RowTemplate.Height = 34;
            this.TechniciandgvMaintenanceHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.TechniciandgvMaintenanceHistory.Size = new System.Drawing.Size(946, 180);
            this.TechniciandgvMaintenanceHistory.TabIndex = 2;
            // 
            // TechnicianpanelCompletedDetails
            // 
            this.TechnicianpanelCompletedDetails.BackColor = System.Drawing.Color.White;
            this.TechnicianpanelCompletedDetails.Controls.Add(this.TechnicianlblHistoryTitle);
            this.TechnicianpanelCompletedDetails.Controls.Add(this.TechnicianlblHistTicketId);
            this.TechnicianpanelCompletedDetails.Controls.Add(this.TechnicianlblHistAssetId);
            this.TechnicianpanelCompletedDetails.Controls.Add(this.TechnicianlblHistEquipment);
            this.TechnicianpanelCompletedDetails.Controls.Add(this.TechnicianlblHistCompletionDate);
            this.TechnicianpanelCompletedDetails.Controls.Add(this.TechnicianlblHistTestingResult);
            this.TechnicianpanelCompletedDetails.Controls.Add(this.TechnicianlblHistPartsReplaced);
            this.TechnicianpanelCompletedDetails.Controls.Add(this.TechnicianlblHistProblemDesc);
            this.TechnicianpanelCompletedDetails.Controls.Add(this.TechnicianlblHistRepairDetails);
            this.TechnicianpanelCompletedDetails.Location = new System.Drawing.Point(20, 305);
            this.TechnicianpanelCompletedDetails.Name = "TechnicianpanelCompletedDetails";
            this.TechnicianpanelCompletedDetails.Size = new System.Drawing.Size(946, 193);
            this.TechnicianpanelCompletedDetails.TabIndex = 3;
            // 
            // TechnicianlblHistoryTitle
            // 
            this.TechnicianlblHistoryTitle.AutoSize = true;
            this.TechnicianlblHistoryTitle.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblHistoryTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblHistoryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblHistoryTitle.Location = new System.Drawing.Point(15, 8);
            this.TechnicianlblHistoryTitle.Name = "TechnicianlblHistoryTitle";
            this.TechnicianlblHistoryTitle.Size = new System.Drawing.Size(251, 25);
            this.TechnicianlblHistoryTitle.TabIndex = 0;
            this.TechnicianlblHistoryTitle.Text = "Maintenance Record Details";
            // 
            // TechnicianlblHistTicketId
            // 
            this.TechnicianlblHistTicketId.AutoEllipsis = true;
            this.TechnicianlblHistTicketId.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblHistTicketId.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblHistTicketId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblHistTicketId.Location = new System.Drawing.Point(15, 40);
            this.TechnicianlblHistTicketId.Name = "TechnicianlblHistTicketId";
            this.TechnicianlblHistTicketId.Size = new System.Drawing.Size(270, 24);
            this.TechnicianlblHistTicketId.TabIndex = 1;
            this.TechnicianlblHistTicketId.Text = "Ticket ID: -";
            // 
            // TechnicianlblHistAssetId
            // 
            this.TechnicianlblHistAssetId.AutoEllipsis = true;
            this.TechnicianlblHistAssetId.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblHistAssetId.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblHistAssetId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblHistAssetId.Location = new System.Drawing.Point(310, 40);
            this.TechnicianlblHistAssetId.Name = "TechnicianlblHistAssetId";
            this.TechnicianlblHistAssetId.Size = new System.Drawing.Size(280, 24);
            this.TechnicianlblHistAssetId.TabIndex = 2;
            this.TechnicianlblHistAssetId.Text = "Asset ID: -";
            // 
            // TechnicianlblHistEquipment
            // 
            this.TechnicianlblHistEquipment.AutoEllipsis = true;
            this.TechnicianlblHistEquipment.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblHistEquipment.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblHistEquipment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblHistEquipment.Location = new System.Drawing.Point(610, 40);
            this.TechnicianlblHistEquipment.Name = "TechnicianlblHistEquipment";
            this.TechnicianlblHistEquipment.Size = new System.Drawing.Size(320, 24);
            this.TechnicianlblHistEquipment.TabIndex = 3;
            this.TechnicianlblHistEquipment.Text = "Equipment: -";
            // 
            // TechnicianlblHistCompletionDate
            // 
            this.TechnicianlblHistCompletionDate.AutoEllipsis = true;
            this.TechnicianlblHistCompletionDate.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblHistCompletionDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TechnicianlblHistCompletionDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.TechnicianlblHistCompletionDate.Location = new System.Drawing.Point(15, 70);
            this.TechnicianlblHistCompletionDate.Name = "TechnicianlblHistCompletionDate";
            this.TechnicianlblHistCompletionDate.Size = new System.Drawing.Size(270, 24);
            this.TechnicianlblHistCompletionDate.TabIndex = 4;
            this.TechnicianlblHistCompletionDate.Text = "Completion Date: -";
            // 
            // TechnicianlblHistTestingResult
            // 
            this.TechnicianlblHistTestingResult.AutoEllipsis = true;
            this.TechnicianlblHistTestingResult.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblHistTestingResult.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblHistTestingResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.TechnicianlblHistTestingResult.Location = new System.Drawing.Point(310, 70);
            this.TechnicianlblHistTestingResult.Name = "TechnicianlblHistTestingResult";
            this.TechnicianlblHistTestingResult.Size = new System.Drawing.Size(280, 24);
            this.TechnicianlblHistTestingResult.TabIndex = 5;
            this.TechnicianlblHistTestingResult.Text = "Testing Result: -";
            // 
            // TechnicianlblHistPartsReplaced
            // 
            this.TechnicianlblHistPartsReplaced.AutoEllipsis = true;
            this.TechnicianlblHistPartsReplaced.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblHistPartsReplaced.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TechnicianlblHistPartsReplaced.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblHistPartsReplaced.Location = new System.Drawing.Point(610, 70);
            this.TechnicianlblHistPartsReplaced.Name = "TechnicianlblHistPartsReplaced";
            this.TechnicianlblHistPartsReplaced.Size = new System.Drawing.Size(320, 24);
            this.TechnicianlblHistPartsReplaced.TabIndex = 6;
            this.TechnicianlblHistPartsReplaced.Text = "Parts Replaced: -";
            // 
            // TechnicianlblHistProblemDesc
            // 
            this.TechnicianlblHistProblemDesc.AutoEllipsis = true;
            this.TechnicianlblHistProblemDesc.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblHistProblemDesc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TechnicianlblHistProblemDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblHistProblemDesc.Location = new System.Drawing.Point(15, 103);
            this.TechnicianlblHistProblemDesc.Name = "TechnicianlblHistProblemDesc";
            this.TechnicianlblHistProblemDesc.Size = new System.Drawing.Size(915, 38);
            this.TechnicianlblHistProblemDesc.TabIndex = 7;
            this.TechnicianlblHistProblemDesc.Text = "Problem Description: Select a maintenance record from the table above.";
            // 
            // TechnicianlblHistRepairDetails
            // 
            this.TechnicianlblHistRepairDetails.AutoEllipsis = true;
            this.TechnicianlblHistRepairDetails.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblHistRepairDetails.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TechnicianlblHistRepairDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblHistRepairDetails.Location = new System.Drawing.Point(15, 146);
            this.TechnicianlblHistRepairDetails.Name = "TechnicianlblHistRepairDetails";
            this.TechnicianlblHistRepairDetails.Size = new System.Drawing.Size(915, 38);
            this.TechnicianlblHistRepairDetails.TabIndex = 8;
            this.TechnicianlblHistRepairDetails.Text = "Repair Details: -";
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
            this.TechnicianbtnBack.TabIndex = 4;
            this.TechnicianbtnBack.Text = "Back";
            this.TechnicianbtnBack.UseVisualStyleBackColor = false;
            this.TechnicianbtnBack.Click += new System.EventHandler(this.TechnicianbtnBack_Click);
            // 
            // MaintenanceHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.ClientSize = new System.Drawing.Size(986, 625);
            this.Controls.Add(this.TechnicianHistoryContentPanel);
            this.Controls.Add(this.TechnicianHistoryHeaderPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MaintenanceHistory";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetFlow - Maintenance History";
            this.Load += new System.EventHandler(this.MaintenanceHistory_Load);
            this.TechnicianHistoryHeaderPanel.ResumeLayout(false);
            this.TechnicianHistoryHeaderPanel.PerformLayout();
            this.TechnicianHistoryContentPanel.ResumeLayout(false);
            this.TechnicianHistoryContentPanel.PerformLayout();
            this.TechnicianpanelHistoryFilter.ResumeLayout(false);
            this.TechnicianpanelHistoryFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TechniciandgvMaintenanceHistory)).EndInit();
            this.TechnicianpanelCompletedDetails.ResumeLayout(false);
            this.TechnicianpanelCompletedDetails.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel TechnicianHistoryHeaderPanel;
        private Panel TechnicianHistoryContentPanel;

        private Label TechnicianlblHistoryHeaderTitle;
        private Label TechnicianlblHistorySubtitle;

        private Panel TechnicianpanelHistoryFilter;
        private Label TechnicianlblHistoryFilter;
        private ComboBox TechniciancmbHistoryResultFilter;
        private Label TechnicianlblSearchHistory;
        private TextBox TechniciantxtSearchHistory;
        private Button TechnicianbtnResetHistory;

        private DataGridView TechniciandgvMaintenanceHistory;

        private Panel TechnicianpanelCompletedDetails;
        private Label TechnicianlblHistoryTitle;
        private Label TechnicianlblHistTicketId;
        private Label TechnicianlblHistAssetId;
        private Label TechnicianlblHistEquipment;
        private Label TechnicianlblHistTestingResult;
        private Label TechnicianlblHistCompletionDate;
        private Label TechnicianlblHistPartsReplaced;
        private Label TechnicianlblHistProblemDesc;
        private Label TechnicianlblHistRepairDetails;

        private Button TechnicianbtnBack;
    }
}