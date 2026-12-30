
namespace p
{
    partial class OfficerMaintenance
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.OfficerMaintenanceHeaderPanel = new System.Windows.Forms.Panel();
            this.lblMaintenanceHeaderTitle = new System.Windows.Forms.Label();
            this.OfficerMaintenanceContentPanel = new System.Windows.Forms.Panel();
            this.lblMaintenanceDescription = new System.Windows.Forms.Label();
            this.panelTotalTickets = new System.Windows.Forms.Panel();
            this.panelTotalTicketsColor = new System.Windows.Forms.Panel();
            this.lblTotalTicketsTitle = new System.Windows.Forms.Label();
            this.lblTotalTicketsCount = new System.Windows.Forms.Label();
            this.panelOpenTickets = new System.Windows.Forms.Panel();
            this.panelOpenTicketsColor = new System.Windows.Forms.Panel();
            this.lblOpenTicketsTitle = new System.Windows.Forms.Label();
            this.lblOpenTicketsCount = new System.Windows.Forms.Label();
            this.panelInProgress = new System.Windows.Forms.Panel();
            this.panelInProgressColor = new System.Windows.Forms.Panel();
            this.lblInProgressTitle = new System.Windows.Forms.Label();
            this.lblInProgressCount = new System.Windows.Forms.Label();
            this.panelAwaitingInspection = new System.Windows.Forms.Panel();
            this.panelAwaitingInspectionColor = new System.Windows.Forms.Panel();
            this.lblAwaitingInspectionTitle = new System.Windows.Forms.Label();
            this.lblAwaitingInspectionCount = new System.Windows.Forms.Label();
            this.lblSearchTicket = new System.Windows.Forms.Label();
            this.txtSearchTicket = new System.Windows.Forms.TextBox();
            this.lblMaintenanceStatus = new System.Windows.Forms.Label();
            this.cmbMaintenanceStatus = new System.Windows.Forms.ComboBox();
            this.lblTechnician = new System.Windows.Forms.Label();
            this.cmbTechnician = new System.Windows.Forms.ComboBox();
            this.btnRefreshMaintenance = new System.Windows.Forms.Button();
            this.btnNewTicket = new System.Windows.Forms.Button();
            this.panelMaintenanceTableCard = new System.Windows.Forms.Panel();
            this.maintenanceDataGridView = new System.Windows.Forms.DataGridView();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnViewDetails = new System.Windows.Forms.Button();
            this.btnAssignTechnician = new System.Windows.Forms.Button();
            this.btnVerifyClose = new System.Windows.Forms.Button();
            this.OfficerMaintenanceHeaderPanel.SuspendLayout();
            this.OfficerMaintenanceContentPanel.SuspendLayout();
            this.panelTotalTickets.SuspendLayout();
            this.panelOpenTickets.SuspendLayout();
            this.panelInProgress.SuspendLayout();
            this.panelAwaitingInspection.SuspendLayout();
            this.panelMaintenanceTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.maintenanceDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // OfficerMaintenanceHeaderPanel
            // 
            this.OfficerMaintenanceHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.OfficerMaintenanceHeaderPanel.Controls.Add(this.lblMaintenanceHeaderTitle);
            this.OfficerMaintenanceHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.OfficerMaintenanceHeaderPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OfficerMaintenanceHeaderPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.OfficerMaintenanceHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.OfficerMaintenanceHeaderPanel.Name = "OfficerMaintenanceHeaderPanel";
            this.OfficerMaintenanceHeaderPanel.Size = new System.Drawing.Size(970, 58);
            this.OfficerMaintenanceHeaderPanel.TabIndex = 0;
            // 
            // lblMaintenanceHeaderTitle
            // 
            this.lblMaintenanceHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblMaintenanceHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaintenanceHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblMaintenanceHeaderTitle.Location = new System.Drawing.Point(20, 0);
            this.lblMaintenanceHeaderTitle.Name = "lblMaintenanceHeaderTitle";
            this.lblMaintenanceHeaderTitle.Size = new System.Drawing.Size(930, 58);
            this.lblMaintenanceHeaderTitle.TabIndex = 0;
            this.lblMaintenanceHeaderTitle.Text = "Maintenance Management";
            this.lblMaintenanceHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMaintenanceHeaderTitle.UseMnemonic = false;
            this.lblMaintenanceHeaderTitle.Click += new System.EventHandler(this.lblMaintenanceHeaderTitle_Click);
            // 
            // OfficerMaintenanceContentPanel
            // 
            this.OfficerMaintenanceContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.OfficerMaintenanceContentPanel.Controls.Add(this.lblMaintenanceDescription);
            this.OfficerMaintenanceContentPanel.Controls.Add(this.panelTotalTickets);
            this.OfficerMaintenanceContentPanel.Controls.Add(this.panelOpenTickets);
            this.OfficerMaintenanceContentPanel.Controls.Add(this.panelInProgress);
            this.OfficerMaintenanceContentPanel.Controls.Add(this.panelAwaitingInspection);
            this.OfficerMaintenanceContentPanel.Controls.Add(this.lblSearchTicket);
            this.OfficerMaintenanceContentPanel.Controls.Add(this.txtSearchTicket);
            this.OfficerMaintenanceContentPanel.Controls.Add(this.lblMaintenanceStatus);
            this.OfficerMaintenanceContentPanel.Controls.Add(this.cmbMaintenanceStatus);
            this.OfficerMaintenanceContentPanel.Controls.Add(this.lblTechnician);
            this.OfficerMaintenanceContentPanel.Controls.Add(this.cmbTechnician);
            this.OfficerMaintenanceContentPanel.Controls.Add(this.btnRefreshMaintenance);
            this.OfficerMaintenanceContentPanel.Controls.Add(this.btnNewTicket);
            this.OfficerMaintenanceContentPanel.Controls.Add(this.panelMaintenanceTableCard);
            this.OfficerMaintenanceContentPanel.Controls.Add(this.btnBack);
            this.OfficerMaintenanceContentPanel.Controls.Add(this.btnViewDetails);
            this.OfficerMaintenanceContentPanel.Controls.Add(this.btnAssignTechnician);
            this.OfficerMaintenanceContentPanel.Controls.Add(this.btnVerifyClose);
            this.OfficerMaintenanceContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.OfficerMaintenanceContentPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OfficerMaintenanceContentPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.OfficerMaintenanceContentPanel.Location = new System.Drawing.Point(0, 58);
            this.OfficerMaintenanceContentPanel.Name = "OfficerMaintenanceContentPanel";
            this.OfficerMaintenanceContentPanel.Size = new System.Drawing.Size(970, 528);
            this.OfficerMaintenanceContentPanel.TabIndex = 1;
            // 
            // lblMaintenanceDescription
            // 
            this.lblMaintenanceDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblMaintenanceDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaintenanceDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblMaintenanceDescription.Location = new System.Drawing.Point(18, 8);
            this.lblMaintenanceDescription.Name = "lblMaintenanceDescription";
            this.lblMaintenanceDescription.Size = new System.Drawing.Size(934, 22);
            this.lblMaintenanceDescription.TabIndex = 0;
            this.lblMaintenanceDescription.Text = "Manage maintenance tickets, assign technicians and review repair progress.";
            this.lblMaintenanceDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMaintenanceDescription.UseMnemonic = false;
            // 
            // panelTotalTickets
            // 
            this.panelTotalTickets.BackColor = System.Drawing.Color.White;
            this.panelTotalTickets.Controls.Add(this.panelTotalTicketsColor);
            this.panelTotalTickets.Controls.Add(this.lblTotalTicketsTitle);
            this.panelTotalTickets.Controls.Add(this.lblTotalTicketsCount);
            this.panelTotalTickets.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelTotalTickets.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelTotalTickets.Location = new System.Drawing.Point(14, 38);
            this.panelTotalTickets.Name = "panelTotalTickets";
            this.panelTotalTickets.Size = new System.Drawing.Size(220, 68);
            this.panelTotalTickets.TabIndex = 1;
            // 
            // panelTotalTicketsColor
            // 
            this.panelTotalTicketsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.panelTotalTicketsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelTotalTicketsColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelTotalTicketsColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelTotalTicketsColor.Location = new System.Drawing.Point(0, 0);
            this.panelTotalTicketsColor.Name = "panelTotalTicketsColor";
            this.panelTotalTicketsColor.Size = new System.Drawing.Size(5, 68);
            this.panelTotalTicketsColor.TabIndex = 0;
            // 
            // lblTotalTicketsTitle
            // 
            this.lblTotalTicketsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalTicketsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalTicketsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblTotalTicketsTitle.Location = new System.Drawing.Point(15, 7);
            this.lblTotalTicketsTitle.Name = "lblTotalTicketsTitle";
            this.lblTotalTicketsTitle.Size = new System.Drawing.Size(201, 19);
            this.lblTotalTicketsTitle.TabIndex = 1;
            this.lblTotalTicketsTitle.Text = "Total Tickets";
            this.lblTotalTicketsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTotalTicketsTitle.UseMnemonic = false;
            // 
            // lblTotalTicketsCount
            // 
            this.lblTotalTicketsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalTicketsCount.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalTicketsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblTotalTicketsCount.Location = new System.Drawing.Point(14, 26);
            this.lblTotalTicketsCount.Name = "lblTotalTicketsCount";
            this.lblTotalTicketsCount.Size = new System.Drawing.Size(202, 41);
            this.lblTotalTicketsCount.TabIndex = 2;
            this.lblTotalTicketsCount.Text = "0";
            this.lblTotalTicketsCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTotalTicketsCount.UseMnemonic = false;
            // 
            // panelOpenTickets
            // 
            this.panelOpenTickets.BackColor = System.Drawing.Color.White;
            this.panelOpenTickets.Controls.Add(this.panelOpenTicketsColor);
            this.panelOpenTickets.Controls.Add(this.lblOpenTicketsTitle);
            this.panelOpenTickets.Controls.Add(this.lblOpenTicketsCount);
            this.panelOpenTickets.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelOpenTickets.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelOpenTickets.Location = new System.Drawing.Point(250, 38);
            this.panelOpenTickets.Name = "panelOpenTickets";
            this.panelOpenTickets.Size = new System.Drawing.Size(220, 68);
            this.panelOpenTickets.TabIndex = 2;
            // 
            // panelOpenTicketsColor
            // 
            this.panelOpenTicketsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.panelOpenTicketsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelOpenTicketsColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelOpenTicketsColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelOpenTicketsColor.Location = new System.Drawing.Point(0, 0);
            this.panelOpenTicketsColor.Name = "panelOpenTicketsColor";
            this.panelOpenTicketsColor.Size = new System.Drawing.Size(5, 68);
            this.panelOpenTicketsColor.TabIndex = 0;
            // 
            // lblOpenTicketsTitle
            // 
            this.lblOpenTicketsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblOpenTicketsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOpenTicketsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblOpenTicketsTitle.Location = new System.Drawing.Point(15, 7);
            this.lblOpenTicketsTitle.Name = "lblOpenTicketsTitle";
            this.lblOpenTicketsTitle.Size = new System.Drawing.Size(201, 19);
            this.lblOpenTicketsTitle.TabIndex = 1;
            this.lblOpenTicketsTitle.Text = "Open Tickets";
            this.lblOpenTicketsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblOpenTicketsTitle.UseMnemonic = false;
            // 
            // lblOpenTicketsCount
            // 
            this.lblOpenTicketsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblOpenTicketsCount.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOpenTicketsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblOpenTicketsCount.Location = new System.Drawing.Point(14, 26);
            this.lblOpenTicketsCount.Name = "lblOpenTicketsCount";
            this.lblOpenTicketsCount.Size = new System.Drawing.Size(202, 41);
            this.lblOpenTicketsCount.TabIndex = 2;
            this.lblOpenTicketsCount.Text = "0";
            this.lblOpenTicketsCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblOpenTicketsCount.UseMnemonic = false;
            // 
            // panelInProgress
            // 
            this.panelInProgress.BackColor = System.Drawing.Color.White;
            this.panelInProgress.Controls.Add(this.panelInProgressColor);
            this.panelInProgress.Controls.Add(this.lblInProgressTitle);
            this.panelInProgress.Controls.Add(this.lblInProgressCount);
            this.panelInProgress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelInProgress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelInProgress.Location = new System.Drawing.Point(486, 38);
            this.panelInProgress.Name = "panelInProgress";
            this.panelInProgress.Size = new System.Drawing.Size(220, 68);
            this.panelInProgress.TabIndex = 3;
            // 
            // panelInProgressColor
            // 
            this.panelInProgressColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(50)))), ((int)(((byte)(149)))));
            this.panelInProgressColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelInProgressColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelInProgressColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelInProgressColor.Location = new System.Drawing.Point(0, 0);
            this.panelInProgressColor.Name = "panelInProgressColor";
            this.panelInProgressColor.Size = new System.Drawing.Size(5, 68);
            this.panelInProgressColor.TabIndex = 0;
            // 
            // lblInProgressTitle
            // 
            this.lblInProgressTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblInProgressTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInProgressTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblInProgressTitle.Location = new System.Drawing.Point(15, 7);
            this.lblInProgressTitle.Name = "lblInProgressTitle";
            this.lblInProgressTitle.Size = new System.Drawing.Size(201, 19);
            this.lblInProgressTitle.TabIndex = 1;
            this.lblInProgressTitle.Text = "In Progress";
            this.lblInProgressTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblInProgressTitle.UseMnemonic = false;
            // 
            // lblInProgressCount
            // 
            this.lblInProgressCount.BackColor = System.Drawing.Color.Transparent;
            this.lblInProgressCount.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInProgressCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblInProgressCount.Location = new System.Drawing.Point(14, 26);
            this.lblInProgressCount.Name = "lblInProgressCount";
            this.lblInProgressCount.Size = new System.Drawing.Size(202, 41);
            this.lblInProgressCount.TabIndex = 2;
            this.lblInProgressCount.Text = "0";
            this.lblInProgressCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblInProgressCount.UseMnemonic = false;
            // 
            // panelAwaitingInspection
            // 
            this.panelAwaitingInspection.BackColor = System.Drawing.Color.White;
            this.panelAwaitingInspection.Controls.Add(this.panelAwaitingInspectionColor);
            this.panelAwaitingInspection.Controls.Add(this.lblAwaitingInspectionTitle);
            this.panelAwaitingInspection.Controls.Add(this.lblAwaitingInspectionCount);
            this.panelAwaitingInspection.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelAwaitingInspection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelAwaitingInspection.Location = new System.Drawing.Point(722, 38);
            this.panelAwaitingInspection.Name = "panelAwaitingInspection";
            this.panelAwaitingInspection.Size = new System.Drawing.Size(220, 68);
            this.panelAwaitingInspection.TabIndex = 4;
            // 
            // panelAwaitingInspectionColor
            // 
            this.panelAwaitingInspectionColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.panelAwaitingInspectionColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelAwaitingInspectionColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelAwaitingInspectionColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelAwaitingInspectionColor.Location = new System.Drawing.Point(0, 0);
            this.panelAwaitingInspectionColor.Name = "panelAwaitingInspectionColor";
            this.panelAwaitingInspectionColor.Size = new System.Drawing.Size(5, 68);
            this.panelAwaitingInspectionColor.TabIndex = 0;
            // 
            // lblAwaitingInspectionTitle
            // 
            this.lblAwaitingInspectionTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblAwaitingInspectionTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAwaitingInspectionTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblAwaitingInspectionTitle.Location = new System.Drawing.Point(15, 7);
            this.lblAwaitingInspectionTitle.Name = "lblAwaitingInspectionTitle";
            this.lblAwaitingInspectionTitle.Size = new System.Drawing.Size(201, 19);
            this.lblAwaitingInspectionTitle.TabIndex = 1;
            this.lblAwaitingInspectionTitle.Text = "Awaiting Inspection";
            this.lblAwaitingInspectionTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAwaitingInspectionTitle.UseMnemonic = false;
            // 
            // lblAwaitingInspectionCount
            // 
            this.lblAwaitingInspectionCount.BackColor = System.Drawing.Color.Transparent;
            this.lblAwaitingInspectionCount.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAwaitingInspectionCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblAwaitingInspectionCount.Location = new System.Drawing.Point(14, 26);
            this.lblAwaitingInspectionCount.Name = "lblAwaitingInspectionCount";
            this.lblAwaitingInspectionCount.Size = new System.Drawing.Size(202, 41);
            this.lblAwaitingInspectionCount.TabIndex = 2;
            this.lblAwaitingInspectionCount.Text = "0";
            this.lblAwaitingInspectionCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAwaitingInspectionCount.UseMnemonic = false;
            // 
            // lblSearchTicket
            // 
            this.lblSearchTicket.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchTicket.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchTicket.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblSearchTicket.Location = new System.Drawing.Point(14, 112);
            this.lblSearchTicket.Name = "lblSearchTicket";
            this.lblSearchTicket.Size = new System.Drawing.Size(155, 22);
            this.lblSearchTicket.TabIndex = 5;
            this.lblSearchTicket.Text = "Search Ticket";
            this.lblSearchTicket.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSearchTicket.UseMnemonic = false;
            // 
            // txtSearchTicket
            // 
            this.txtSearchTicket.AccessibleName = "Search tickets by ticket ID, asset ID, equipment or technician";
            this.txtSearchTicket.BackColor = System.Drawing.Color.White;
            this.txtSearchTicket.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchTicket.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchTicket.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtSearchTicket.Location = new System.Drawing.Point(14, 137);
            this.txtSearchTicket.MaxLength = 100;
            this.txtSearchTicket.Name = "txtSearchTicket";
            this.txtSearchTicket.Size = new System.Drawing.Size(240, 25);
            this.txtSearchTicket.TabIndex = 6;
            // 
            // lblMaintenanceStatus
            // 
            this.lblMaintenanceStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblMaintenanceStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaintenanceStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblMaintenanceStatus.Location = new System.Drawing.Point(270, 112);
            this.lblMaintenanceStatus.Name = "lblMaintenanceStatus";
            this.lblMaintenanceStatus.Size = new System.Drawing.Size(155, 22);
            this.lblMaintenanceStatus.TabIndex = 7;
            this.lblMaintenanceStatus.Text = "Status";
            this.lblMaintenanceStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMaintenanceStatus.UseMnemonic = false;
            // 
            // cmbMaintenanceStatus
            // 
            this.cmbMaintenanceStatus.AccessibleName = "Ticket status";
            this.cmbMaintenanceStatus.BackColor = System.Drawing.Color.White;
            this.cmbMaintenanceStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaintenanceStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMaintenanceStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbMaintenanceStatus.FormattingEnabled = true;
            this.cmbMaintenanceStatus.Items.AddRange(new object[] {
            "All Status",
            "Open",
            "In Progress",
            "Repaired",
            "Closed"});
            this.cmbMaintenanceStatus.Location = new System.Drawing.Point(270, 137);
            this.cmbMaintenanceStatus.Name = "cmbMaintenanceStatus";
            this.cmbMaintenanceStatus.Size = new System.Drawing.Size(160, 25);
            this.cmbMaintenanceStatus.TabIndex = 8;
            // 
            // lblTechnician
            // 
            this.lblTechnician.BackColor = System.Drawing.Color.Transparent;
            this.lblTechnician.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTechnician.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblTechnician.Location = new System.Drawing.Point(442, 112);
            this.lblTechnician.Name = "lblTechnician";
            this.lblTechnician.Size = new System.Drawing.Size(155, 22);
            this.lblTechnician.TabIndex = 9;
            this.lblTechnician.Text = "Technician";
            this.lblTechnician.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTechnician.UseMnemonic = false;
            // 
            // cmbTechnician
            // 
            this.cmbTechnician.AccessibleName = "Technician";
            this.cmbTechnician.BackColor = System.Drawing.Color.White;
            this.cmbTechnician.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTechnician.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTechnician.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbTechnician.FormattingEnabled = true;
            this.cmbTechnician.Items.AddRange(new object[] {
            "All Technicians",
            "Unassigned"});
            this.cmbTechnician.Location = new System.Drawing.Point(442, 137);
            this.cmbTechnician.Name = "cmbTechnician";
            this.cmbTechnician.Size = new System.Drawing.Size(170, 25);
            this.cmbTechnician.TabIndex = 10;
            // 
            // btnRefreshMaintenance
            // 
            this.btnRefreshMaintenance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.btnRefreshMaintenance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshMaintenance.FlatAppearance.BorderSize = 0;
            this.btnRefreshMaintenance.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            this.btnRefreshMaintenance.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(71)))), ((int)(((byte)(125)))));
            this.btnRefreshMaintenance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshMaintenance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshMaintenance.ForeColor = System.Drawing.Color.White;
            this.btnRefreshMaintenance.Location = new System.Drawing.Point(627, 134);
            this.btnRefreshMaintenance.Name = "btnRefreshMaintenance";
            this.btnRefreshMaintenance.Size = new System.Drawing.Size(90, 32);
            this.btnRefreshMaintenance.TabIndex = 11;
            this.btnRefreshMaintenance.Text = "Refresh";
            this.btnRefreshMaintenance.UseVisualStyleBackColor = false;
            // 
            // btnNewTicket
            // 
            this.btnNewTicket.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNewTicket.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.btnNewTicket.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNewTicket.FlatAppearance.BorderSize = 0;
            this.btnNewTicket.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.btnNewTicket.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(91)))), ((int)(((byte)(40)))));
            this.btnNewTicket.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewTicket.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNewTicket.ForeColor = System.Drawing.Color.White;
            this.btnNewTicket.Location = new System.Drawing.Point(826, 134);
            this.btnNewTicket.Name = "btnNewTicket";
            this.btnNewTicket.Size = new System.Drawing.Size(130, 32);
            this.btnNewTicket.TabIndex = 12;
            this.btnNewTicket.Text = "+ New Ticket";
            this.btnNewTicket.UseVisualStyleBackColor = false;
            this.btnNewTicket.Click += new System.EventHandler(this.btnNewTicket_Click);
            // 
            // panelMaintenanceTableCard
            // 
            this.panelMaintenanceTableCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelMaintenanceTableCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.panelMaintenanceTableCard.Controls.Add(this.maintenanceDataGridView);
            this.panelMaintenanceTableCard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelMaintenanceTableCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelMaintenanceTableCard.Location = new System.Drawing.Point(14, 179);
            this.panelMaintenanceTableCard.Name = "panelMaintenanceTableCard";
            this.panelMaintenanceTableCard.Size = new System.Drawing.Size(942, 262);
            this.panelMaintenanceTableCard.TabIndex = 13;
            // 
            // maintenanceDataGridView
            // 
            this.maintenanceDataGridView.AccessibleName = "Maintenance tickets";
            this.maintenanceDataGridView.AllowUserToAddRows = false;
            this.maintenanceDataGridView.AllowUserToDeleteRows = false;
            this.maintenanceDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.White;
            this.maintenanceDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.maintenanceDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.maintenanceDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.maintenanceDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.maintenanceDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.maintenanceDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.Padding = new System.Windows.Forms.Padding(6, 0, 3, 0);
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.maintenanceDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.maintenanceDataGridView.ColumnHeadersHeight = 35;
            this.maintenanceDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle9.Padding = new System.Windows.Forms.Padding(6, 0, 3, 0);
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.maintenanceDataGridView.DefaultCellStyle = dataGridViewCellStyle9;
            this.maintenanceDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.maintenanceDataGridView.EnableHeadersVisualStyles = false;
            this.maintenanceDataGridView.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maintenanceDataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.maintenanceDataGridView.Location = new System.Drawing.Point(0, 0);
            this.maintenanceDataGridView.MultiSelect = false;
            this.maintenanceDataGridView.Name = "maintenanceDataGridView";
            this.maintenanceDataGridView.ReadOnly = true;
            this.maintenanceDataGridView.RowHeadersVisible = false;
            this.maintenanceDataGridView.RowTemplate.Height = 34;
            this.maintenanceDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.maintenanceDataGridView.Size = new System.Drawing.Size(942, 262);
            this.maintenanceDataGridView.TabIndex = 0;
            this.maintenanceDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.maintenanceDataGridView_CellContentClick);
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(65)))), ((int)(((byte)(72)))));
            this.btnBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(83)))), ((int)(((byte)(92)))));
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(14, 459);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(110, 38);
            this.btnBack.TabIndex = 14;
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
            this.btnViewDetails.Location = new System.Drawing.Point(560, 459);
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Size = new System.Drawing.Size(110, 38);
            this.btnViewDetails.TabIndex = 15;
            this.btnViewDetails.Text = "View Details";
            this.btnViewDetails.UseVisualStyleBackColor = false;
            // 
            // btnAssignTechnician
            // 
            this.btnAssignTechnician.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAssignTechnician.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.btnAssignTechnician.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAssignTechnician.FlatAppearance.BorderSize = 0;
            this.btnAssignTechnician.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            this.btnAssignTechnician.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(71)))), ((int)(((byte)(125)))));
            this.btnAssignTechnician.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssignTechnician.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAssignTechnician.ForeColor = System.Drawing.Color.White;
            this.btnAssignTechnician.Location = new System.Drawing.Point(680, 459);
            this.btnAssignTechnician.Name = "btnAssignTechnician";
            this.btnAssignTechnician.Size = new System.Drawing.Size(130, 38);
            this.btnAssignTechnician.TabIndex = 16;
            this.btnAssignTechnician.Text = "Assign Technician";
            this.btnAssignTechnician.UseVisualStyleBackColor = false;
            this.btnAssignTechnician.Click += new System.EventHandler(this.btnAssignTechnician_Click);
            // 
            // btnVerifyClose
            // 
            this.btnVerifyClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVerifyClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(69)))));
            this.btnVerifyClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVerifyClose.FlatAppearance.BorderSize = 0;
            this.btnVerifyClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(66)))), ((int)(((byte)(42)))));
            this.btnVerifyClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(85)))), ((int)(((byte)(54)))));
            this.btnVerifyClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerifyClose.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerifyClose.ForeColor = System.Drawing.Color.White;
            this.btnVerifyClose.Location = new System.Drawing.Point(820, 459);
            this.btnVerifyClose.Name = "btnVerifyClose";
            this.btnVerifyClose.Size = new System.Drawing.Size(136, 38);
            this.btnVerifyClose.TabIndex = 17;
            this.btnVerifyClose.Text = "Verify & Close";
            this.btnVerifyClose.UseMnemonic = false;
            this.btnVerifyClose.UseVisualStyleBackColor = false;
            // 
            // OfficerMaintenance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.CancelButton = this.btnBack;
            this.ClientSize = new System.Drawing.Size(970, 586);
            this.Controls.Add(this.OfficerMaintenanceContentPanel);
            this.Controls.Add(this.OfficerMaintenanceHeaderPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OfficerMaintenance";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetFlow — Maintenance Management";
            this.Load += new System.EventHandler(this.OfficerMaintenance_Load_1);
            this.OfficerMaintenanceHeaderPanel.ResumeLayout(false);
            this.OfficerMaintenanceContentPanel.ResumeLayout(false);
            this.OfficerMaintenanceContentPanel.PerformLayout();
            this.panelTotalTickets.ResumeLayout(false);
            this.panelOpenTickets.ResumeLayout(false);
            this.panelInProgress.ResumeLayout(false);
            this.panelAwaitingInspection.ResumeLayout(false);
            this.panelMaintenanceTableCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.maintenanceDataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel OfficerMaintenanceHeaderPanel;
        private System.Windows.Forms.Panel OfficerMaintenanceContentPanel;
        private System.Windows.Forms.Label lblMaintenanceHeaderTitle;
        private System.Windows.Forms.Label lblMaintenanceDescription;
        private System.Windows.Forms.Panel panelTotalTickets;
        private System.Windows.Forms.Panel panelTotalTicketsColor;
        private System.Windows.Forms.Label lblTotalTicketsTitle;
        private System.Windows.Forms.Label lblTotalTicketsCount;
        private System.Windows.Forms.Panel panelOpenTickets;
        private System.Windows.Forms.Panel panelOpenTicketsColor;
        private System.Windows.Forms.Label lblOpenTicketsTitle;
        private System.Windows.Forms.Label lblOpenTicketsCount;
        private System.Windows.Forms.Panel panelInProgress;
        private System.Windows.Forms.Panel panelInProgressColor;
        private System.Windows.Forms.Label lblInProgressTitle;
        private System.Windows.Forms.Label lblInProgressCount;
        private System.Windows.Forms.Panel panelAwaitingInspection;
        private System.Windows.Forms.Panel panelAwaitingInspectionColor;
        private System.Windows.Forms.Label lblAwaitingInspectionTitle;
        private System.Windows.Forms.Label lblAwaitingInspectionCount;
        private System.Windows.Forms.Label lblSearchTicket;
        private System.Windows.Forms.TextBox txtSearchTicket;
        private System.Windows.Forms.Label lblMaintenanceStatus;
        private System.Windows.Forms.ComboBox cmbMaintenanceStatus;
        private System.Windows.Forms.Label lblTechnician;
        private System.Windows.Forms.ComboBox cmbTechnician;
        private System.Windows.Forms.Button btnRefreshMaintenance;
        private System.Windows.Forms.Button btnNewTicket;
        private System.Windows.Forms.Panel panelMaintenanceTableCard;
        private System.Windows.Forms.DataGridView maintenanceDataGridView;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnViewDetails;
        private System.Windows.Forms.Button btnAssignTechnician;
        private System.Windows.Forms.Button btnVerifyClose;
    }
}



