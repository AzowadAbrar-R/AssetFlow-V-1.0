using System;
using System.Drawing;
using System.Windows.Forms;

namespace p
{
    partial class AssignedTickets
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
            this.TechnicianAssignedHeaderPanel = new System.Windows.Forms.Panel();
            this.TechnicianAssignedHeaderTitlelbl = new System.Windows.Forms.Label();
            this.TechnicianAssignedContentPanel = new System.Windows.Forms.Panel();
            this.TechnicianlblAssignedSubtitle = new System.Windows.Forms.Label();
            this.TechnicianpanelFilterBar = new System.Windows.Forms.Panel();
            this.technicianlblStatusFilter = new System.Windows.Forms.Label();
            this.TechniciancmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.TechniciantxtSearchTicket = new System.Windows.Forms.TextBox();
            this.TechnicianbtnResetFilter = new System.Windows.Forms.Button();
            this.TechniciandgvAssignedTickets = new System.Windows.Forms.DataGridView();
            this.TechnicianpanelTicketDetails = new System.Windows.Forms.Panel();
            this.TechnicianlblTicketDetailsTitle = new System.Windows.Forms.Label();
            this.TechnicianlblDetailTicketId = new System.Windows.Forms.Label();
            this.technicianlblDetailAssetId = new System.Windows.Forms.Label();
            this.technicianlblDetailEquipmentName = new System.Windows.Forms.Label();
            this.technicianlblDetailAssignedDate = new System.Windows.Forms.Label();
            this.technicianlblDetailStatus = new System.Windows.Forms.Label();
            this.technicianlblDetailProblem = new System.Windows.Forms.Label();
            this.TechnicianbtnBack = new System.Windows.Forms.Button();
            this.technicianbtnbtnStartMaintenance = new System.Windows.Forms.Button();
            this.TechnicianAssignedHeaderPanel.SuspendLayout();
            this.TechnicianAssignedContentPanel.SuspendLayout();
            this.TechnicianpanelFilterBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TechniciandgvAssignedTickets)).BeginInit();
            this.TechnicianpanelTicketDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // TechnicianAssignedHeaderPanel
            // 
            this.TechnicianAssignedHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianAssignedHeaderPanel.Controls.Add(this.TechnicianAssignedHeaderTitlelbl);
            this.TechnicianAssignedHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.TechnicianAssignedHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.TechnicianAssignedHeaderPanel.Name = "TechnicianAssignedHeaderPanel";
            this.TechnicianAssignedHeaderPanel.Size = new System.Drawing.Size(986, 60);
            this.TechnicianAssignedHeaderPanel.TabIndex = 0;
            // 
            // TechnicianAssignedHeaderTitlelbl
            // 
            this.TechnicianAssignedHeaderTitlelbl.AutoSize = true;
            this.TechnicianAssignedHeaderTitlelbl.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianAssignedHeaderTitlelbl.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.TechnicianAssignedHeaderTitlelbl.ForeColor = System.Drawing.Color.White;
            this.TechnicianAssignedHeaderTitlelbl.Location = new System.Drawing.Point(20, 13);
            this.TechnicianAssignedHeaderTitlelbl.Name = "TechnicianAssignedHeaderTitlelbl";
            this.TechnicianAssignedHeaderTitlelbl.Size = new System.Drawing.Size(359, 32);
            this.TechnicianAssignedHeaderTitlelbl.TabIndex = 0;
            this.TechnicianAssignedHeaderTitlelbl.Text = "Assigned Maintenance Tickets";
            // 
            // TechnicianAssignedContentPanel
            // 
            this.TechnicianAssignedContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.TechnicianAssignedContentPanel.Controls.Add(this.TechnicianlblAssignedSubtitle);
            this.TechnicianAssignedContentPanel.Controls.Add(this.TechnicianpanelFilterBar);
            this.TechnicianAssignedContentPanel.Controls.Add(this.TechniciandgvAssignedTickets);
            this.TechnicianAssignedContentPanel.Controls.Add(this.TechnicianpanelTicketDetails);
            this.TechnicianAssignedContentPanel.Controls.Add(this.TechnicianbtnBack);
            this.TechnicianAssignedContentPanel.Controls.Add(this.technicianbtnbtnStartMaintenance);
            this.TechnicianAssignedContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TechnicianAssignedContentPanel.Location = new System.Drawing.Point(0, 60);
            this.TechnicianAssignedContentPanel.Name = "TechnicianAssignedContentPanel";
            this.TechnicianAssignedContentPanel.Size = new System.Drawing.Size(986, 565);
            this.TechnicianAssignedContentPanel.TabIndex = 1;
            // 
            // TechnicianlblAssignedSubtitle
            // 
            this.TechnicianlblAssignedSubtitle.AutoSize = true;
            this.TechnicianlblAssignedSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblAssignedSubtitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.TechnicianlblAssignedSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.TechnicianlblAssignedSubtitle.Location = new System.Drawing.Point(20, 15);
            this.TechnicianlblAssignedSubtitle.Name = "TechnicianlblAssignedSubtitle";
            this.TechnicianlblAssignedSubtitle.Size = new System.Drawing.Size(422, 20);
            this.TechnicianlblAssignedSubtitle.TabIndex = 0;
            this.TechnicianlblAssignedSubtitle.Text = "View assigned tickets, verify equipment and start maintenance.";
            // 
            // TechnicianpanelFilterBar
            // 
            this.TechnicianpanelFilterBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TechnicianpanelFilterBar.BackColor = System.Drawing.Color.White;
            this.TechnicianpanelFilterBar.Controls.Add(this.technicianlblStatusFilter);
            this.TechnicianpanelFilterBar.Controls.Add(this.TechniciancmbStatusFilter);
            this.TechnicianpanelFilterBar.Controls.Add(this.TechniciantxtSearchTicket);
            this.TechnicianpanelFilterBar.Controls.Add(this.TechnicianbtnResetFilter);
            this.TechnicianpanelFilterBar.Location = new System.Drawing.Point(20, 50);
            this.TechnicianpanelFilterBar.Name = "TechnicianpanelFilterBar";
            this.TechnicianpanelFilterBar.Size = new System.Drawing.Size(946, 50);
            this.TechnicianpanelFilterBar.TabIndex = 1;
            // 
            // technicianlblStatusFilter
            // 
            this.technicianlblStatusFilter.AutoSize = true;
            this.technicianlblStatusFilter.BackColor = System.Drawing.Color.Transparent;
            this.technicianlblStatusFilter.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.technicianlblStatusFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.technicianlblStatusFilter.Location = new System.Drawing.Point(15, 15);
            this.technicianlblStatusFilter.Name = "technicianlblStatusFilter";
            this.technicianlblStatusFilter.Size = new System.Drawing.Size(57, 20);
            this.technicianlblStatusFilter.TabIndex = 0;
            this.technicianlblStatusFilter.Text = "Status:";
            // 
            // TechniciancmbStatusFilter
            // 
            this.TechniciancmbStatusFilter.BackColor = System.Drawing.Color.White;
            this.TechniciancmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.TechniciancmbStatusFilter.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.TechniciancmbStatusFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechniciancmbStatusFilter.FormattingEnabled = true;
            this.TechniciancmbStatusFilter.Items.AddRange(new object[] {
            "All",
            "Pending",
            "Assigned",
            "In Progress"});
            this.TechniciancmbStatusFilter.Location = new System.Drawing.Point(85, 11);
            this.TechniciancmbStatusFilter.Name = "TechniciancmbStatusFilter";
            this.TechniciancmbStatusFilter.Size = new System.Drawing.Size(190, 28);
            this.TechniciancmbStatusFilter.TabIndex = 1;
            // 
            // TechniciantxtSearchTicket
            // 
            this.TechniciantxtSearchTicket.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TechniciantxtSearchTicket.BackColor = System.Drawing.Color.White;
            this.TechniciantxtSearchTicket.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TechniciantxtSearchTicket.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.TechniciantxtSearchTicket.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechniciantxtSearchTicket.Location = new System.Drawing.Point(295, 11);
            this.TechniciantxtSearchTicket.Name = "TechniciantxtSearchTicket";
            this.TechniciantxtSearchTicket.Size = new System.Drawing.Size(500, 27);
            this.TechniciantxtSearchTicket.TabIndex = 2;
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
            this.TechnicianbtnResetFilter.TabIndex = 3;
            this.TechnicianbtnResetFilter.Text = "Reset";
            this.TechnicianbtnResetFilter.UseVisualStyleBackColor = false;
            // 
            // TechniciandgvAssignedTickets
            // 
            this.TechniciandgvAssignedTickets.AllowUserToAddRows = false;
            this.TechniciandgvAssignedTickets.AllowUserToDeleteRows = false;
            this.TechniciandgvAssignedTickets.AllowUserToResizeColumns = false;
            this.TechniciandgvAssignedTickets.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(226)))), ((int)(((byte)(211)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechniciandgvAssignedTickets.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.TechniciandgvAssignedTickets.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TechniciandgvAssignedTickets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.TechniciandgvAssignedTickets.BackgroundColor = System.Drawing.Color.White;
            this.TechniciandgvAssignedTickets.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TechniciandgvAssignedTickets.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.TechniciandgvAssignedTickets.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.TechniciandgvAssignedTickets.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.TechniciandgvAssignedTickets.ColumnHeadersHeight = 40;
            this.TechniciandgvAssignedTickets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(226)))), ((int)(((byte)(211)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.TechniciandgvAssignedTickets.DefaultCellStyle = dataGridViewCellStyle3;
            this.TechniciandgvAssignedTickets.EnableHeadersVisualStyles = false;
            this.TechniciandgvAssignedTickets.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.TechniciandgvAssignedTickets.Location = new System.Drawing.Point(20, 115);
            this.TechniciandgvAssignedTickets.MultiSelect = false;
            this.TechniciandgvAssignedTickets.Name = "TechniciandgvAssignedTickets";
            this.TechniciandgvAssignedTickets.ReadOnly = true;
            this.TechniciandgvAssignedTickets.RowHeadersVisible = false;
            this.TechniciandgvAssignedTickets.RowTemplate.Height = 35;
            this.TechniciandgvAssignedTickets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.TechniciandgvAssignedTickets.Size = new System.Drawing.Size(946, 220);
            this.TechniciandgvAssignedTickets.TabIndex = 2;
            // 
            // TechnicianpanelTicketDetails
            // 
            this.TechnicianpanelTicketDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TechnicianpanelTicketDetails.BackColor = System.Drawing.Color.White;
            this.TechnicianpanelTicketDetails.Controls.Add(this.TechnicianlblTicketDetailsTitle);
            this.TechnicianpanelTicketDetails.Controls.Add(this.TechnicianlblDetailTicketId);
            this.TechnicianpanelTicketDetails.Controls.Add(this.technicianlblDetailAssetId);
            this.TechnicianpanelTicketDetails.Controls.Add(this.technicianlblDetailEquipmentName);
            this.TechnicianpanelTicketDetails.Controls.Add(this.technicianlblDetailAssignedDate);
            this.TechnicianpanelTicketDetails.Controls.Add(this.technicianlblDetailStatus);
            this.TechnicianpanelTicketDetails.Controls.Add(this.technicianlblDetailProblem);
            this.TechnicianpanelTicketDetails.Location = new System.Drawing.Point(20, 350);
            this.TechnicianpanelTicketDetails.Name = "TechnicianpanelTicketDetails";
            this.TechnicianpanelTicketDetails.Size = new System.Drawing.Size(946, 145);
            this.TechnicianpanelTicketDetails.TabIndex = 3;
            // 
            // TechnicianlblTicketDetailsTitle
            // 
            this.TechnicianlblTicketDetailsTitle.AutoSize = true;
            this.TechnicianlblTicketDetailsTitle.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblTicketDetailsTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblTicketDetailsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblTicketDetailsTitle.Location = new System.Drawing.Point(15, 8);
            this.TechnicianlblTicketDetailsTitle.Name = "TechnicianlblTicketDetailsTitle";
            this.TechnicianlblTicketDetailsTitle.Size = new System.Drawing.Size(127, 25);
            this.TechnicianlblTicketDetailsTitle.TabIndex = 0;
            this.TechnicianlblTicketDetailsTitle.Text = "Ticket Details";
            // 
            // TechnicianlblDetailTicketId
            // 
            this.TechnicianlblDetailTicketId.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblDetailTicketId.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblDetailTicketId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblDetailTicketId.Location = new System.Drawing.Point(15, 38);
            this.TechnicianlblDetailTicketId.Name = "TechnicianlblDetailTicketId";
            this.TechnicianlblDetailTicketId.Size = new System.Drawing.Size(250, 24);
            this.TechnicianlblDetailTicketId.TabIndex = 1;
            this.TechnicianlblDetailTicketId.Text = "Ticket ID: -";
            // 
            // technicianlblDetailAssetId
            // 
            this.technicianlblDetailAssetId.BackColor = System.Drawing.Color.Transparent;
            this.technicianlblDetailAssetId.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.technicianlblDetailAssetId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.technicianlblDetailAssetId.Location = new System.Drawing.Point(280, 38);
            this.technicianlblDetailAssetId.Name = "technicianlblDetailAssetId";
            this.technicianlblDetailAssetId.Size = new System.Drawing.Size(250, 24);
            this.technicianlblDetailAssetId.TabIndex = 2;
            this.technicianlblDetailAssetId.Text = "Asset ID: -";
            // 
            // technicianlblDetailEquipmentName
            // 
            this.technicianlblDetailEquipmentName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.technicianlblDetailEquipmentName.BackColor = System.Drawing.Color.Transparent;
            this.technicianlblDetailEquipmentName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.technicianlblDetailEquipmentName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.technicianlblDetailEquipmentName.Location = new System.Drawing.Point(550, 38);
            this.technicianlblDetailEquipmentName.Name = "technicianlblDetailEquipmentName";
            this.technicianlblDetailEquipmentName.Size = new System.Drawing.Size(380, 24);
            this.technicianlblDetailEquipmentName.TabIndex = 3;
            this.technicianlblDetailEquipmentName.Text = "Equipment: -";
            // 
            // technicianlblDetailAssignedDate
            // 
            this.technicianlblDetailAssignedDate.BackColor = System.Drawing.Color.Transparent;
            this.technicianlblDetailAssignedDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.technicianlblDetailAssignedDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.technicianlblDetailAssignedDate.Location = new System.Drawing.Point(15, 67);
            this.technicianlblDetailAssignedDate.Name = "technicianlblDetailAssignedDate";
            this.technicianlblDetailAssignedDate.Size = new System.Drawing.Size(350, 24);
            this.technicianlblDetailAssignedDate.TabIndex = 4;
            this.technicianlblDetailAssignedDate.Text = "Assigned Date: -";
            // 
            // technicianlblDetailStatus
            // 
            this.technicianlblDetailStatus.BackColor = System.Drawing.Color.Transparent;
            this.technicianlblDetailStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.technicianlblDetailStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.technicianlblDetailStatus.Location = new System.Drawing.Point(550, 67);
            this.technicianlblDetailStatus.Name = "technicianlblDetailStatus";
            this.technicianlblDetailStatus.Size = new System.Drawing.Size(380, 24);
            this.technicianlblDetailStatus.TabIndex = 5;
            this.technicianlblDetailStatus.Text = "Current Status: -";
            // 
            // technicianlblDetailProblem
            // 
            this.technicianlblDetailProblem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.technicianlblDetailProblem.BackColor = System.Drawing.Color.Transparent;
            this.technicianlblDetailProblem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.technicianlblDetailProblem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.technicianlblDetailProblem.Location = new System.Drawing.Point(15, 98);
            this.technicianlblDetailProblem.Name = "technicianlblDetailProblem";
            this.technicianlblDetailProblem.Size = new System.Drawing.Size(915, 40);
            this.technicianlblDetailProblem.TabIndex = 6;
            this.technicianlblDetailProblem.Text = "Reported Problem: Select a ticket from the list above.";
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
            // technicianbtnbtnStartMaintenance
            // 
            this.technicianbtnbtnStartMaintenance.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.technicianbtnbtnStartMaintenance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.technicianbtnbtnStartMaintenance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.technicianbtnbtnStartMaintenance.FlatAppearance.BorderSize = 0;
            this.technicianbtnbtnStartMaintenance.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(62)))), ((int)(((byte)(18)))));
            this.technicianbtnbtnStartMaintenance.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.technicianbtnbtnStartMaintenance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.technicianbtnbtnStartMaintenance.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.technicianbtnbtnStartMaintenance.ForeColor = System.Drawing.Color.White;
            this.technicianbtnbtnStartMaintenance.Location = new System.Drawing.Point(716, 510);
            this.technicianbtnbtnStartMaintenance.Name = "technicianbtnbtnStartMaintenance";
            this.technicianbtnbtnStartMaintenance.Size = new System.Drawing.Size(250, 40);
            this.technicianbtnbtnStartMaintenance.TabIndex = 5;
            this.technicianbtnbtnStartMaintenance.Text = "Start Maintenance";
            this.technicianbtnbtnStartMaintenance.UseVisualStyleBackColor = false;
            // 
            // AssignedTickets
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.ClientSize = new System.Drawing.Size(986, 625);
            this.Controls.Add(this.TechnicianAssignedContentPanel);
            this.Controls.Add(this.TechnicianAssignedHeaderPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AssignedTickets";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetFlow - Assigned Tickets";
            this.TechnicianAssignedHeaderPanel.ResumeLayout(false);
            this.TechnicianAssignedHeaderPanel.PerformLayout();
            this.TechnicianAssignedContentPanel.ResumeLayout(false);
            this.TechnicianAssignedContentPanel.PerformLayout();
            this.TechnicianpanelFilterBar.ResumeLayout(false);
            this.TechnicianpanelFilterBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TechniciandgvAssignedTickets)).EndInit();
            this.TechnicianpanelTicketDetails.ResumeLayout(false);
            this.TechnicianpanelTicketDetails.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel TechnicianAssignedHeaderPanel;
        private Panel TechnicianAssignedContentPanel;

        private Label TechnicianAssignedHeaderTitlelbl;
        private Label TechnicianlblAssignedSubtitle;

        private Panel TechnicianpanelFilterBar;
        private Label technicianlblStatusFilter;
        private ComboBox TechniciancmbStatusFilter;
        private TextBox TechniciantxtSearchTicket;
        private Button TechnicianbtnResetFilter;

        private DataGridView TechniciandgvAssignedTickets;

        private Panel TechnicianpanelTicketDetails;
        private Label TechnicianlblTicketDetailsTitle;
        private Label TechnicianlblDetailTicketId;
        private Label technicianlblDetailAssetId;
        private Label technicianlblDetailEquipmentName;
        private Label technicianlblDetailAssignedDate;
        private Label technicianlblDetailStatus;
        private Label technicianlblDetailProblem;

        private Button TechnicianbtnBack;
        private Button technicianbtnbtnStartMaintenance;
    }
}