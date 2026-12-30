namespace p
{
    partial class Maintenance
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.TechnicianMaintenanceHeaderPanel = new System.Windows.Forms.Panel();
            this.lblTechnicianMaintenanceTitle = new System.Windows.Forms.Label();
            this.TechnicianMaintenanceContentPanel = new System.Windows.Forms.Panel();
            this.lblTechnicianMaintenanceDescription = new System.Windows.Forms.Label();
            this.panelAssignedTickets = new System.Windows.Forms.Panel();
            this.panelAssignedTicketsColor = new System.Windows.Forms.Panel();
            this.lblAssignedTicketsTitle = new System.Windows.Forms.Label();
            this.lblAssignedTicketsCount = new System.Windows.Forms.Label();
            this.panelTechnicianInProgress = new System.Windows.Forms.Panel();
            this.panelTechnicianInProgressColor = new System.Windows.Forms.Panel();
            this.lblTechnicianInProgressTitle = new System.Windows.Forms.Label();
            this.lblTechnicianInProgressCount = new System.Windows.Forms.Label();
            this.panelRepairedTickets = new System.Windows.Forms.Panel();
            this.panelRepairedTicketsColor = new System.Windows.Forms.Panel();
            this.lblRepairedTicketsTitle = new System.Windows.Forms.Label();
            this.lblRepairedTicketsCount = new System.Windows.Forms.Label();
            this.panelUnrepairableTickets = new System.Windows.Forms.Panel();
            this.panelUnrepairableTicketsColor = new System.Windows.Forms.Panel();
            this.lblUnrepairableTicketsTitle = new System.Windows.Forms.Label();
            this.lblUnrepairableTicketsCount = new System.Windows.Forms.Label();
            this.lblSearchTechnicianTicket = new System.Windows.Forms.Label();
            this.txtSearchTechnicianTicket = new System.Windows.Forms.TextBox();
            this.lblTechnicianStatus = new System.Windows.Forms.Label();
            this.cmbTechnicianStatus = new System.Windows.Forms.ComboBox();
            this.btnRefreshTechnicianTickets = new System.Windows.Forms.Button();
            this.panelTechnicianTicketCard = new System.Windows.Forms.Panel();
            this.technicianTicketsDataGridView = new System.Windows.Forms.DataGridView();
            this.colTicketID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAssetID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEquipmentName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProblemCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAssignedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpdatedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTicketStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnViewTechnicianDetails = new System.Windows.Forms.Button();
            this.btnStartWork = new System.Windows.Forms.Button();
            this.btnSubmitRepairResult = new System.Windows.Forms.Button();
            this.TechnicianMaintenanceHeaderPanel.SuspendLayout();
            this.TechnicianMaintenanceContentPanel.SuspendLayout();
            this.panelAssignedTickets.SuspendLayout();
            this.panelTechnicianInProgress.SuspendLayout();
            this.panelRepairedTickets.SuspendLayout();
            this.panelUnrepairableTickets.SuspendLayout();
            this.panelTechnicianTicketCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.technicianTicketsDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // TechnicianMaintenanceHeaderPanel
            // 
            this.TechnicianMaintenanceHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianMaintenanceHeaderPanel.Controls.Add(this.lblTechnicianMaintenanceTitle);
            this.TechnicianMaintenanceHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.TechnicianMaintenanceHeaderPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TechnicianMaintenanceHeaderPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianMaintenanceHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.TechnicianMaintenanceHeaderPanel.Name = "TechnicianMaintenanceHeaderPanel";
            this.TechnicianMaintenanceHeaderPanel.Size = new System.Drawing.Size(970, 58);
            this.TechnicianMaintenanceHeaderPanel.TabIndex = 0;
            // 
            // lblTechnicianMaintenanceTitle
            // 
            this.lblTechnicianMaintenanceTitle.AutoSize = true;
            this.lblTechnicianMaintenanceTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTechnicianMaintenanceTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTechnicianMaintenanceTitle.ForeColor = System.Drawing.Color.White;
            this.lblTechnicianMaintenanceTitle.Location = new System.Drawing.Point(20, 12);
            this.lblTechnicianMaintenanceTitle.Name = "lblTechnicianMaintenanceTitle";
            this.lblTechnicianMaintenanceTitle.Size = new System.Drawing.Size(147, 30);
            this.lblTechnicianMaintenanceTitle.TabIndex = 0;
            this.lblTechnicianMaintenanceTitle.Text = "Maintenance";
            this.lblTechnicianMaintenanceTitle.UseMnemonic = false;
            // 
            // TechnicianMaintenanceContentPanel
            // 
            this.TechnicianMaintenanceContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.TechnicianMaintenanceContentPanel.Controls.Add(this.lblTechnicianMaintenanceDescription);
            this.TechnicianMaintenanceContentPanel.Controls.Add(this.panelAssignedTickets);
            this.TechnicianMaintenanceContentPanel.Controls.Add(this.panelTechnicianInProgress);
            this.TechnicianMaintenanceContentPanel.Controls.Add(this.panelRepairedTickets);
            this.TechnicianMaintenanceContentPanel.Controls.Add(this.panelUnrepairableTickets);
            this.TechnicianMaintenanceContentPanel.Controls.Add(this.lblSearchTechnicianTicket);
            this.TechnicianMaintenanceContentPanel.Controls.Add(this.txtSearchTechnicianTicket);
            this.TechnicianMaintenanceContentPanel.Controls.Add(this.lblTechnicianStatus);
            this.TechnicianMaintenanceContentPanel.Controls.Add(this.cmbTechnicianStatus);
            this.TechnicianMaintenanceContentPanel.Controls.Add(this.btnRefreshTechnicianTickets);
            this.TechnicianMaintenanceContentPanel.Controls.Add(this.panelTechnicianTicketCard);
            this.TechnicianMaintenanceContentPanel.Controls.Add(this.btnBack);
            this.TechnicianMaintenanceContentPanel.Controls.Add(this.btnViewTechnicianDetails);
            this.TechnicianMaintenanceContentPanel.Controls.Add(this.btnStartWork);
            this.TechnicianMaintenanceContentPanel.Controls.Add(this.btnSubmitRepairResult);
            this.TechnicianMaintenanceContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TechnicianMaintenanceContentPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TechnicianMaintenanceContentPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianMaintenanceContentPanel.Location = new System.Drawing.Point(0, 58);
            this.TechnicianMaintenanceContentPanel.Name = "TechnicianMaintenanceContentPanel";
            this.TechnicianMaintenanceContentPanel.Size = new System.Drawing.Size(970, 528);
            this.TechnicianMaintenanceContentPanel.TabIndex = 1;
            // 
            // lblTechnicianMaintenanceDescription
            // 
            this.lblTechnicianMaintenanceDescription.AutoSize = true;
            this.lblTechnicianMaintenanceDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblTechnicianMaintenanceDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTechnicianMaintenanceDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblTechnicianMaintenanceDescription.Location = new System.Drawing.Point(18, 10);
            this.lblTechnicianMaintenanceDescription.Name = "lblTechnicianMaintenanceDescription";
            this.lblTechnicianMaintenanceDescription.Size = new System.Drawing.Size(337, 15);
            this.lblTechnicianMaintenanceDescription.TabIndex = 0;
            this.lblTechnicianMaintenanceDescription.Text = "View assigned repair tickets and update maintenance progress.";
            this.lblTechnicianMaintenanceDescription.UseMnemonic = false;
            // 
            // panelAssignedTickets
            // 
            this.panelAssignedTickets.BackColor = System.Drawing.Color.White;
            this.panelAssignedTickets.Controls.Add(this.panelAssignedTicketsColor);
            this.panelAssignedTickets.Controls.Add(this.lblAssignedTicketsTitle);
            this.panelAssignedTickets.Controls.Add(this.lblAssignedTicketsCount);
            this.panelAssignedTickets.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelAssignedTickets.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelAssignedTickets.Location = new System.Drawing.Point(14, 38);
            this.panelAssignedTickets.Name = "panelAssignedTickets";
            this.panelAssignedTickets.Size = new System.Drawing.Size(220, 68);
            this.panelAssignedTickets.TabIndex = 1;
            // 
            // panelAssignedTicketsColor
            // 
            this.panelAssignedTicketsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.panelAssignedTicketsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelAssignedTicketsColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelAssignedTicketsColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelAssignedTicketsColor.Location = new System.Drawing.Point(0, 0);
            this.panelAssignedTicketsColor.Name = "panelAssignedTicketsColor";
            this.panelAssignedTicketsColor.Size = new System.Drawing.Size(5, 68);
            this.panelAssignedTicketsColor.TabIndex = 0;
            // 
            // lblAssignedTicketsTitle
            // 
            this.lblAssignedTicketsTitle.AutoSize = true;
            this.lblAssignedTicketsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblAssignedTicketsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAssignedTicketsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblAssignedTicketsTitle.Location = new System.Drawing.Point(16, 8);
            this.lblAssignedTicketsTitle.Name = "lblAssignedTicketsTitle";
            this.lblAssignedTicketsTitle.Size = new System.Drawing.Size(95, 15);
            this.lblAssignedTicketsTitle.TabIndex = 1;
            this.lblAssignedTicketsTitle.Text = "Assigned Tickets";
            this.lblAssignedTicketsTitle.UseMnemonic = false;
            // 
            // lblAssignedTicketsCount
            // 
            this.lblAssignedTicketsCount.AutoSize = true;
            this.lblAssignedTicketsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblAssignedTicketsCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAssignedTicketsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblAssignedTicketsCount.Location = new System.Drawing.Point(16, 26);
            this.lblAssignedTicketsCount.Name = "lblAssignedTicketsCount";
            this.lblAssignedTicketsCount.Size = new System.Drawing.Size(35, 41);
            this.lblAssignedTicketsCount.TabIndex = 2;
            this.lblAssignedTicketsCount.Text = "0";
            this.lblAssignedTicketsCount.UseMnemonic = false;
            // 
            // panelTechnicianInProgress
            // 
            this.panelTechnicianInProgress.BackColor = System.Drawing.Color.White;
            this.panelTechnicianInProgress.Controls.Add(this.panelTechnicianInProgressColor);
            this.panelTechnicianInProgress.Controls.Add(this.lblTechnicianInProgressTitle);
            this.panelTechnicianInProgress.Controls.Add(this.lblTechnicianInProgressCount);
            this.panelTechnicianInProgress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelTechnicianInProgress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelTechnicianInProgress.Location = new System.Drawing.Point(250, 38);
            this.panelTechnicianInProgress.Name = "panelTechnicianInProgress";
            this.panelTechnicianInProgress.Size = new System.Drawing.Size(220, 68);
            this.panelTechnicianInProgress.TabIndex = 2;
            // 
            // panelTechnicianInProgressColor
            // 
            this.panelTechnicianInProgressColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(50)))), ((int)(((byte)(149)))));
            this.panelTechnicianInProgressColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelTechnicianInProgressColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelTechnicianInProgressColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelTechnicianInProgressColor.Location = new System.Drawing.Point(0, 0);
            this.panelTechnicianInProgressColor.Name = "panelTechnicianInProgressColor";
            this.panelTechnicianInProgressColor.Size = new System.Drawing.Size(5, 68);
            this.panelTechnicianInProgressColor.TabIndex = 0;
            // 
            // lblTechnicianInProgressTitle
            // 
            this.lblTechnicianInProgressTitle.AutoSize = true;
            this.lblTechnicianInProgressTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTechnicianInProgressTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTechnicianInProgressTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblTechnicianInProgressTitle.Location = new System.Drawing.Point(16, 8);
            this.lblTechnicianInProgressTitle.Name = "lblTechnicianInProgressTitle";
            this.lblTechnicianInProgressTitle.Size = new System.Drawing.Size(65, 15);
            this.lblTechnicianInProgressTitle.TabIndex = 1;
            this.lblTechnicianInProgressTitle.Text = "In Progress";
            this.lblTechnicianInProgressTitle.UseMnemonic = false;
            // 
            // lblTechnicianInProgressCount
            // 
            this.lblTechnicianInProgressCount.AutoSize = true;
            this.lblTechnicianInProgressCount.BackColor = System.Drawing.Color.Transparent;
            this.lblTechnicianInProgressCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTechnicianInProgressCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblTechnicianInProgressCount.Location = new System.Drawing.Point(16, 26);
            this.lblTechnicianInProgressCount.Name = "lblTechnicianInProgressCount";
            this.lblTechnicianInProgressCount.Size = new System.Drawing.Size(35, 41);
            this.lblTechnicianInProgressCount.TabIndex = 2;
            this.lblTechnicianInProgressCount.Text = "0";
            this.lblTechnicianInProgressCount.UseMnemonic = false;
            // 
            // panelRepairedTickets
            // 
            this.panelRepairedTickets.BackColor = System.Drawing.Color.White;
            this.panelRepairedTickets.Controls.Add(this.panelRepairedTicketsColor);
            this.panelRepairedTickets.Controls.Add(this.lblRepairedTicketsTitle);
            this.panelRepairedTickets.Controls.Add(this.lblRepairedTicketsCount);
            this.panelRepairedTickets.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelRepairedTickets.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelRepairedTickets.Location = new System.Drawing.Point(486, 38);
            this.panelRepairedTickets.Name = "panelRepairedTickets";
            this.panelRepairedTickets.Size = new System.Drawing.Size(220, 68);
            this.panelRepairedTickets.TabIndex = 3;
            // 
            // panelRepairedTicketsColor
            // 
            this.panelRepairedTicketsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(69)))));
            this.panelRepairedTicketsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelRepairedTicketsColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelRepairedTicketsColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelRepairedTicketsColor.Location = new System.Drawing.Point(0, 0);
            this.panelRepairedTicketsColor.Name = "panelRepairedTicketsColor";
            this.panelRepairedTicketsColor.Size = new System.Drawing.Size(5, 68);
            this.panelRepairedTicketsColor.TabIndex = 0;
            // 
            // lblRepairedTicketsTitle
            // 
            this.lblRepairedTicketsTitle.AutoSize = true;
            this.lblRepairedTicketsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblRepairedTicketsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRepairedTicketsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblRepairedTicketsTitle.Location = new System.Drawing.Point(16, 8);
            this.lblRepairedTicketsTitle.Name = "lblRepairedTicketsTitle";
            this.lblRepairedTicketsTitle.Size = new System.Drawing.Size(53, 15);
            this.lblRepairedTicketsTitle.TabIndex = 1;
            this.lblRepairedTicketsTitle.Text = "Repaired";
            this.lblRepairedTicketsTitle.UseMnemonic = false;
            // 
            // lblRepairedTicketsCount
            // 
            this.lblRepairedTicketsCount.AutoSize = true;
            this.lblRepairedTicketsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblRepairedTicketsCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRepairedTicketsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblRepairedTicketsCount.Location = new System.Drawing.Point(16, 26);
            this.lblRepairedTicketsCount.Name = "lblRepairedTicketsCount";
            this.lblRepairedTicketsCount.Size = new System.Drawing.Size(35, 41);
            this.lblRepairedTicketsCount.TabIndex = 2;
            this.lblRepairedTicketsCount.Text = "0";
            this.lblRepairedTicketsCount.UseMnemonic = false;
            // 
            // panelUnrepairableTickets
            // 
            this.panelUnrepairableTickets.BackColor = System.Drawing.Color.White;
            this.panelUnrepairableTickets.Controls.Add(this.panelUnrepairableTicketsColor);
            this.panelUnrepairableTickets.Controls.Add(this.lblUnrepairableTicketsTitle);
            this.panelUnrepairableTickets.Controls.Add(this.lblUnrepairableTicketsCount);
            this.panelUnrepairableTickets.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelUnrepairableTickets.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelUnrepairableTickets.Location = new System.Drawing.Point(722, 38);
            this.panelUnrepairableTickets.Name = "panelUnrepairableTickets";
            this.panelUnrepairableTickets.Size = new System.Drawing.Size(220, 68);
            this.panelUnrepairableTickets.TabIndex = 4;
            // 
            // panelUnrepairableTicketsColor
            // 
            this.panelUnrepairableTicketsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(35)))), ((int)(((byte)(24)))));
            this.panelUnrepairableTicketsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelUnrepairableTicketsColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelUnrepairableTicketsColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelUnrepairableTicketsColor.Location = new System.Drawing.Point(0, 0);
            this.panelUnrepairableTicketsColor.Name = "panelUnrepairableTicketsColor";
            this.panelUnrepairableTicketsColor.Size = new System.Drawing.Size(5, 68);
            this.panelUnrepairableTicketsColor.TabIndex = 0;
            // 
            // lblUnrepairableTicketsTitle
            // 
            this.lblUnrepairableTicketsTitle.AutoSize = true;
            this.lblUnrepairableTicketsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblUnrepairableTicketsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnrepairableTicketsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblUnrepairableTicketsTitle.Location = new System.Drawing.Point(16, 8);
            this.lblUnrepairableTicketsTitle.Name = "lblUnrepairableTicketsTitle";
            this.lblUnrepairableTicketsTitle.Size = new System.Drawing.Size(74, 15);
            this.lblUnrepairableTicketsTitle.TabIndex = 1;
            this.lblUnrepairableTicketsTitle.Text = "Unrepairable";
            this.lblUnrepairableTicketsTitle.UseMnemonic = false;
            // 
            // lblUnrepairableTicketsCount
            // 
            this.lblUnrepairableTicketsCount.AutoSize = true;
            this.lblUnrepairableTicketsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblUnrepairableTicketsCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnrepairableTicketsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblUnrepairableTicketsCount.Location = new System.Drawing.Point(16, 26);
            this.lblUnrepairableTicketsCount.Name = "lblUnrepairableTicketsCount";
            this.lblUnrepairableTicketsCount.Size = new System.Drawing.Size(35, 41);
            this.lblUnrepairableTicketsCount.TabIndex = 2;
            this.lblUnrepairableTicketsCount.Text = "0";
            this.lblUnrepairableTicketsCount.UseMnemonic = false;
            // 
            // lblSearchTechnicianTicket
            // 
            this.lblSearchTechnicianTicket.AutoSize = true;
            this.lblSearchTechnicianTicket.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchTechnicianTicket.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchTechnicianTicket.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblSearchTechnicianTicket.Location = new System.Drawing.Point(14, 119);
            this.lblSearchTechnicianTicket.Name = "lblSearchTechnicianTicket";
            this.lblSearchTechnicianTicket.Size = new System.Drawing.Size(83, 15);
            this.lblSearchTechnicianTicket.TabIndex = 5;
            this.lblSearchTechnicianTicket.Text = "Search Ticket";
            this.lblSearchTechnicianTicket.UseMnemonic = false;
            // 
            // txtSearchTechnicianTicket
            // 
            this.txtSearchTechnicianTicket.AccessibleName = "Search by ticket ID, asset ID or equipment name";
            this.txtSearchTechnicianTicket.BackColor = System.Drawing.Color.White;
            this.txtSearchTechnicianTicket.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchTechnicianTicket.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchTechnicianTicket.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtSearchTechnicianTicket.Location = new System.Drawing.Point(14, 138);
            this.txtSearchTechnicianTicket.Name = "txtSearchTechnicianTicket";
            this.txtSearchTechnicianTicket.Size = new System.Drawing.Size(270, 30);
            this.txtSearchTechnicianTicket.TabIndex = 6;
            // 
            // lblTechnicianStatus
            // 
            this.lblTechnicianStatus.AutoSize = true;
            this.lblTechnicianStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblTechnicianStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTechnicianStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblTechnicianStatus.Location = new System.Drawing.Point(304, 119);
            this.lblTechnicianStatus.Name = "lblTechnicianStatus";
            this.lblTechnicianStatus.Size = new System.Drawing.Size(42, 15);
            this.lblTechnicianStatus.TabIndex = 7;
            this.lblTechnicianStatus.Text = "Status";
            this.lblTechnicianStatus.UseMnemonic = false;
            // 
            // cmbTechnicianStatus
            // 
            this.cmbTechnicianStatus.AccessibleName = "Ticket status";
            this.cmbTechnicianStatus.BackColor = System.Drawing.Color.White;
            this.cmbTechnicianStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTechnicianStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTechnicianStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbTechnicianStatus.FormattingEnabled = true;
            this.cmbTechnicianStatus.Items.AddRange(new object[] {
            "All Status",
            "Assigned",
            "In Progress",
            "Repaired",
            "Unrepairable"});
            this.cmbTechnicianStatus.Location = new System.Drawing.Point(304, 138);
            this.cmbTechnicianStatus.Name = "cmbTechnicianStatus";
            this.cmbTechnicianStatus.Size = new System.Drawing.Size(190, 23);
            this.cmbTechnicianStatus.TabIndex = 8;
            // 
            // btnRefreshTechnicianTickets
            // 
            this.btnRefreshTechnicianTickets.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshTechnicianTickets.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.btnRefreshTechnicianTickets.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshTechnicianTickets.FlatAppearance.BorderSize = 0;
            this.btnRefreshTechnicianTickets.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            this.btnRefreshTechnicianTickets.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(71)))), ((int)(((byte)(125)))));
            this.btnRefreshTechnicianTickets.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshTechnicianTickets.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshTechnicianTickets.ForeColor = System.Drawing.Color.White;
            this.btnRefreshTechnicianTickets.Location = new System.Drawing.Point(826, 138);
            this.btnRefreshTechnicianTickets.Name = "btnRefreshTechnicianTickets";
            this.btnRefreshTechnicianTickets.Size = new System.Drawing.Size(130, 32);
            this.btnRefreshTechnicianTickets.TabIndex = 9;
            this.btnRefreshTechnicianTickets.Text = "Refresh";
            this.btnRefreshTechnicianTickets.UseVisualStyleBackColor = false;
            // 
            // panelTechnicianTicketCard
            // 
            this.panelTechnicianTicketCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelTechnicianTicketCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.panelTechnicianTicketCard.Controls.Add(this.technicianTicketsDataGridView);
            this.panelTechnicianTicketCard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelTechnicianTicketCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelTechnicianTicketCard.Location = new System.Drawing.Point(14, 179);
            this.panelTechnicianTicketCard.Name = "panelTechnicianTicketCard";
            this.panelTechnicianTicketCard.Size = new System.Drawing.Size(942, 255);
            this.panelTechnicianTicketCard.TabIndex = 10;
            // 
            // technicianTicketsDataGridView
            // 
            this.technicianTicketsDataGridView.AccessibleName = "My maintenance tickets";
            this.technicianTicketsDataGridView.AllowUserToAddRows = false;
            this.technicianTicketsDataGridView.AllowUserToDeleteRows = false;
            this.technicianTicketsDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            this.technicianTicketsDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.technicianTicketsDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.technicianTicketsDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.technicianTicketsDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.technicianTicketsDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.technicianTicketsDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Padding = new System.Windows.Forms.Padding(6, 0, 3, 0);
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.technicianTicketsDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.technicianTicketsDataGridView.ColumnHeadersHeight = 35;
            this.technicianTicketsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.technicianTicketsDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTicketID,
            this.colAssetID,
            this.colEquipmentName,
            this.colProblemCategory,
            this.colAssignedDate,
            this.colUpdatedDate,
            this.colTicketStatus});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle6.Padding = new System.Windows.Forms.Padding(6, 0, 3, 0);
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.technicianTicketsDataGridView.DefaultCellStyle = dataGridViewCellStyle6;
            this.technicianTicketsDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.technicianTicketsDataGridView.EnableHeadersVisualStyles = false;
            this.technicianTicketsDataGridView.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.technicianTicketsDataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.technicianTicketsDataGridView.Location = new System.Drawing.Point(0, 0);
            this.technicianTicketsDataGridView.MultiSelect = false;
            this.technicianTicketsDataGridView.Name = "technicianTicketsDataGridView";
            this.technicianTicketsDataGridView.ReadOnly = true;
            this.technicianTicketsDataGridView.RowHeadersVisible = false;
            this.technicianTicketsDataGridView.RowTemplate.Height = 30;
            this.technicianTicketsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.technicianTicketsDataGridView.Size = new System.Drawing.Size(942, 255);
            this.technicianTicketsDataGridView.TabIndex = 0;
            // 
            // colTicketID
            // 
            this.colTicketID.FillWeight = 90F;
            this.colTicketID.HeaderText = "Ticket ID";
            this.colTicketID.MinimumWidth = 70;
            this.colTicketID.Name = "colTicketID";
            this.colTicketID.ReadOnly = true;
            this.colTicketID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colAssetID
            // 
            this.colAssetID.FillWeight = 98F;
            this.colAssetID.HeaderText = "Asset ID";
            this.colAssetID.MinimumWidth = 75;
            this.colAssetID.Name = "colAssetID";
            this.colAssetID.ReadOnly = true;
            this.colAssetID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colEquipmentName
            // 
            this.colEquipmentName.FillWeight = 155F;
            this.colEquipmentName.HeaderText = "Equipment";
            this.colEquipmentName.MinimumWidth = 100;
            this.colEquipmentName.Name = "colEquipmentName";
            this.colEquipmentName.ReadOnly = true;
            this.colEquipmentName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colProblemCategory
            // 
            this.colProblemCategory.FillWeight = 145F;
            this.colProblemCategory.HeaderText = "Problem";
            this.colProblemCategory.MinimumWidth = 100;
            this.colProblemCategory.Name = "colProblemCategory";
            this.colProblemCategory.ReadOnly = true;
            this.colProblemCategory.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colAssignedDate
            // 
            this.colAssignedDate.FillWeight = 160F;
            this.colAssignedDate.HeaderText = "Assigned Date";
            this.colAssignedDate.MinimumWidth = 108;
            this.colAssignedDate.Name = "colAssignedDate";
            this.colAssignedDate.ReadOnly = true;
            this.colAssignedDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colUpdatedDate
            // 
            this.colUpdatedDate.FillWeight = 164F;
            this.colUpdatedDate.HeaderText = "Updated Date";
            this.colUpdatedDate.MinimumWidth = 105;
            this.colUpdatedDate.Name = "colUpdatedDate";
            this.colUpdatedDate.ReadOnly = true;
            this.colUpdatedDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colTicketStatus
            // 
            this.colTicketStatus.FillWeight = 130F;
            this.colTicketStatus.HeaderText = "Status";
            this.colTicketStatus.MinimumWidth = 104;
            this.colTicketStatus.Name = "colTicketStatus";
            this.colTicketStatus.ReadOnly = true;
            this.colTicketStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.btnBack.CausesValidation = false;
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(65)))), ((int)(((byte)(72)))));
            this.btnBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(83)))), ((int)(((byte)(92)))));
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(14, 454);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(120, 38);
            this.btnBack.TabIndex = 11;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            // 
            // btnViewTechnicianDetails
            // 
            this.btnViewTechnicianDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewTechnicianDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.btnViewTechnicianDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewTechnicianDetails.FlatAppearance.BorderSize = 0;
            this.btnViewTechnicianDetails.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            this.btnViewTechnicianDetails.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(71)))), ((int)(((byte)(125)))));
            this.btnViewTechnicianDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewTechnicianDetails.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewTechnicianDetails.ForeColor = System.Drawing.Color.White;
            this.btnViewTechnicianDetails.Location = new System.Drawing.Point(550, 454);
            this.btnViewTechnicianDetails.Name = "btnViewTechnicianDetails";
            this.btnViewTechnicianDetails.Size = new System.Drawing.Size(120, 38);
            this.btnViewTechnicianDetails.TabIndex = 12;
            this.btnViewTechnicianDetails.Text = "View Details";
            this.btnViewTechnicianDetails.UseVisualStyleBackColor = false;
            // 
            // btnStartWork
            // 
            this.btnStartWork.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnStartWork.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(50)))), ((int)(((byte)(149)))));
            this.btnStartWork.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStartWork.FlatAppearance.BorderSize = 0;
            this.btnStartWork.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(27)))), ((int)(((byte)(89)))));
            this.btnStartWork.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(38)))), ((int)(((byte)(120)))));
            this.btnStartWork.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartWork.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStartWork.ForeColor = System.Drawing.Color.White;
            this.btnStartWork.Location = new System.Drawing.Point(680, 454);
            this.btnStartWork.Name = "btnStartWork";
            this.btnStartWork.Size = new System.Drawing.Size(130, 38);
            this.btnStartWork.TabIndex = 13;
            this.btnStartWork.Text = "Start Work";
            this.btnStartWork.UseVisualStyleBackColor = false;
            // 
            // btnSubmitRepairResult
            // 
            this.btnSubmitRepairResult.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSubmitRepairResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(69)))));
            this.btnSubmitRepairResult.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubmitRepairResult.FlatAppearance.BorderSize = 0;
            this.btnSubmitRepairResult.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(66)))), ((int)(((byte)(42)))));
            this.btnSubmitRepairResult.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(85)))), ((int)(((byte)(54)))));
            this.btnSubmitRepairResult.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmitRepairResult.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmitRepairResult.ForeColor = System.Drawing.Color.White;
            this.btnSubmitRepairResult.Location = new System.Drawing.Point(820, 454);
            this.btnSubmitRepairResult.Name = "btnSubmitRepairResult";
            this.btnSubmitRepairResult.Size = new System.Drawing.Size(136, 38);
            this.btnSubmitRepairResult.TabIndex = 14;
            this.btnSubmitRepairResult.Text = "Submit Result";
            this.btnSubmitRepairResult.UseVisualStyleBackColor = false;
            // 
            // Maintenance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.CancelButton = this.btnBack;
            this.ClientSize = new System.Drawing.Size(970, 586);
            this.Controls.Add(this.TechnicianMaintenanceContentPanel);
            this.Controls.Add(this.TechnicianMaintenanceHeaderPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Maintenance";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetFlow — Maintenance";
            this.TechnicianMaintenanceHeaderPanel.ResumeLayout(false);
            this.TechnicianMaintenanceHeaderPanel.PerformLayout();
            this.TechnicianMaintenanceContentPanel.ResumeLayout(false);
            this.TechnicianMaintenanceContentPanel.PerformLayout();
            this.panelAssignedTickets.ResumeLayout(false);
            this.panelAssignedTickets.PerformLayout();
            this.panelTechnicianInProgress.ResumeLayout(false);
            this.panelTechnicianInProgress.PerformLayout();
            this.panelRepairedTickets.ResumeLayout(false);
            this.panelRepairedTickets.PerformLayout();
            this.panelUnrepairableTickets.ResumeLayout(false);
            this.panelUnrepairableTickets.PerformLayout();
            this.panelTechnicianTicketCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.technicianTicketsDataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel TechnicianMaintenanceHeaderPanel;
        private System.Windows.Forms.Panel TechnicianMaintenanceContentPanel;
        private System.Windows.Forms.Label lblTechnicianMaintenanceTitle;
        private System.Windows.Forms.Label lblTechnicianMaintenanceDescription;
        private System.Windows.Forms.Panel panelAssignedTickets;
        private System.Windows.Forms.Panel panelAssignedTicketsColor;
        private System.Windows.Forms.Label lblAssignedTicketsTitle;
        private System.Windows.Forms.Label lblAssignedTicketsCount;
        private System.Windows.Forms.Panel panelTechnicianInProgress;
        private System.Windows.Forms.Panel panelTechnicianInProgressColor;
        private System.Windows.Forms.Label lblTechnicianInProgressTitle;
        private System.Windows.Forms.Label lblTechnicianInProgressCount;
        private System.Windows.Forms.Panel panelRepairedTickets;
        private System.Windows.Forms.Panel panelRepairedTicketsColor;
        private System.Windows.Forms.Label lblRepairedTicketsTitle;
        private System.Windows.Forms.Label lblRepairedTicketsCount;
        private System.Windows.Forms.Panel panelUnrepairableTickets;
        private System.Windows.Forms.Panel panelUnrepairableTicketsColor;
        private System.Windows.Forms.Label lblUnrepairableTicketsTitle;
        private System.Windows.Forms.Label lblUnrepairableTicketsCount;
        private System.Windows.Forms.Label lblSearchTechnicianTicket;
        private System.Windows.Forms.TextBox txtSearchTechnicianTicket;
        private System.Windows.Forms.Label lblTechnicianStatus;
        private System.Windows.Forms.ComboBox cmbTechnicianStatus;
        private System.Windows.Forms.Button btnRefreshTechnicianTickets;
        private System.Windows.Forms.Panel panelTechnicianTicketCard;
        private System.Windows.Forms.DataGridView technicianTicketsDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTicketID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAssetID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEquipmentName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProblemCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAssignedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpdatedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTicketStatus;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnViewTechnicianDetails;
        private System.Windows.Forms.Button btnStartWork;
        private System.Windows.Forms.Button btnSubmitRepairResult;
    }
}