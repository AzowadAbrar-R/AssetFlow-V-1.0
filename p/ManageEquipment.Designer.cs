namespace p
{
    partial class ManageEquipment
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
            this.ManageEquipmentHeaderPanel = new System.Windows.Forms.Panel();
            this.lblManageEquipmentHeaderTitle = new System.Windows.Forms.Label();
            this.ManageEquipmentContentPanel = new System.Windows.Forms.Panel();
            this.lblManageEquipmentDescription = new System.Windows.Forms.Label();
            this.panelTotalUnits = new System.Windows.Forms.Panel();
            this.panelTotalUnitsColor = new System.Windows.Forms.Panel();
            this.lblTotalUnitsTitle = new System.Windows.Forms.Label();
            this.lblTotalUnitsCount = new System.Windows.Forms.Label();
            this.panelAvailableUnits = new System.Windows.Forms.Panel();
            this.panelAvailableUnitsColor = new System.Windows.Forms.Panel();
            this.lblAvailableUnitsTitle = new System.Windows.Forms.Label();
            this.lblAvailableUnitsCount = new System.Windows.Forms.Label();
            this.panelIssuedUnits = new System.Windows.Forms.Panel();
            this.panelIssuedUnitsColor = new System.Windows.Forms.Panel();
            this.lblIssuedUnitsTitle = new System.Windows.Forms.Label();
            this.lblIssuedUnitsCount = new System.Windows.Forms.Label();
            this.panelMaintenanceUnits = new System.Windows.Forms.Panel();
            this.panelMaintenanceUnitsColor = new System.Windows.Forms.Panel();
            this.lblMaintenanceUnitsTitle = new System.Windows.Forms.Label();
            this.lblMaintenanceUnitsCount = new System.Windows.Forms.Label();
            this.lblSearchEquipment = new System.Windows.Forms.Label();
            this.txtSearchEquipment = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbEquipmentCategory = new System.Windows.Forms.ComboBox();
            this.lblEquipmentStatus = new System.Windows.Forms.Label();
            this.cmbEquipmentStatus = new System.Windows.Forms.ComboBox();
            this.btnRefreshEquipment = new System.Windows.Forms.Button();
            this.panelEquipmentTableCard = new System.Windows.Forms.Panel();
            this.lblEmptyInventoryHint = new System.Windows.Forms.Label();
            this.equipmentInventoryDataGridView = new System.Windows.Forms.DataGridView();
            this.colAssetID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEquipmentName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLocation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCondition = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnViewEquipmentDetails = new System.Windows.Forms.Button();
            this.btnEditEquipment = new System.Windows.Forms.Button();
            this.btnAddEquipment = new System.Windows.Forms.Button();
            this.ManageEquipmentHeaderPanel.SuspendLayout();
            this.ManageEquipmentContentPanel.SuspendLayout();
            this.panelTotalUnits.SuspendLayout();
            this.panelAvailableUnits.SuspendLayout();
            this.panelIssuedUnits.SuspendLayout();
            this.panelMaintenanceUnits.SuspendLayout();
            this.panelEquipmentTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.equipmentInventoryDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // ManageEquipmentHeaderPanel
            // 
            this.ManageEquipmentHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.ManageEquipmentHeaderPanel.Controls.Add(this.lblManageEquipmentHeaderTitle);
            this.ManageEquipmentHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.ManageEquipmentHeaderPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ManageEquipmentHeaderPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.ManageEquipmentHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.ManageEquipmentHeaderPanel.Name = "ManageEquipmentHeaderPanel";
            this.ManageEquipmentHeaderPanel.Size = new System.Drawing.Size(970, 58);
            this.ManageEquipmentHeaderPanel.TabIndex = 0;
            // 
            // lblManageEquipmentHeaderTitle
            // 
            this.lblManageEquipmentHeaderTitle.AutoSize = true;
            this.lblManageEquipmentHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblManageEquipmentHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblManageEquipmentHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblManageEquipmentHeaderTitle.Location = new System.Drawing.Point(20, 12);
            this.lblManageEquipmentHeaderTitle.Name = "lblManageEquipmentHeaderTitle";
            this.lblManageEquipmentHeaderTitle.Size = new System.Drawing.Size(216, 30);
            this.lblManageEquipmentHeaderTitle.TabIndex = 0;
            this.lblManageEquipmentHeaderTitle.Text = "Manage Equipment";
            this.lblManageEquipmentHeaderTitle.UseMnemonic = false;
            // 
            // ManageEquipmentContentPanel
            // 
            this.ManageEquipmentContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.ManageEquipmentContentPanel.Controls.Add(this.lblManageEquipmentDescription);
            this.ManageEquipmentContentPanel.Controls.Add(this.panelTotalUnits);
            this.ManageEquipmentContentPanel.Controls.Add(this.panelAvailableUnits);
            this.ManageEquipmentContentPanel.Controls.Add(this.panelIssuedUnits);
            this.ManageEquipmentContentPanel.Controls.Add(this.panelMaintenanceUnits);
            this.ManageEquipmentContentPanel.Controls.Add(this.lblSearchEquipment);
            this.ManageEquipmentContentPanel.Controls.Add(this.txtSearchEquipment);
            this.ManageEquipmentContentPanel.Controls.Add(this.lblCategory);
            this.ManageEquipmentContentPanel.Controls.Add(this.cmbEquipmentCategory);
            this.ManageEquipmentContentPanel.Controls.Add(this.lblEquipmentStatus);
            this.ManageEquipmentContentPanel.Controls.Add(this.cmbEquipmentStatus);
            this.ManageEquipmentContentPanel.Controls.Add(this.btnRefreshEquipment);
            this.ManageEquipmentContentPanel.Controls.Add(this.panelEquipmentTableCard);
            this.ManageEquipmentContentPanel.Controls.Add(this.btnBack);
            this.ManageEquipmentContentPanel.Controls.Add(this.btnViewEquipmentDetails);
            this.ManageEquipmentContentPanel.Controls.Add(this.btnEditEquipment);
            this.ManageEquipmentContentPanel.Controls.Add(this.btnAddEquipment);
            this.ManageEquipmentContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ManageEquipmentContentPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ManageEquipmentContentPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.ManageEquipmentContentPanel.Location = new System.Drawing.Point(0, 58);
            this.ManageEquipmentContentPanel.Name = "ManageEquipmentContentPanel";
            this.ManageEquipmentContentPanel.Size = new System.Drawing.Size(970, 528);
            this.ManageEquipmentContentPanel.TabIndex = 1;
            this.ManageEquipmentContentPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.ManageEquipmentContentPanel_Paint);
            // 
            // lblManageEquipmentDescription
            // 
            this.lblManageEquipmentDescription.AutoSize = true;
            this.lblManageEquipmentDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblManageEquipmentDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblManageEquipmentDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblManageEquipmentDescription.Location = new System.Drawing.Point(18, 10);
            this.lblManageEquipmentDescription.Name = "lblManageEquipmentDescription";
            this.lblManageEquipmentDescription.Size = new System.Drawing.Size(360, 15);
            this.lblManageEquipmentDescription.TabIndex = 0;
            this.lblManageEquipmentDescription.Text = "Register, update and monitor equipment inventory and availability.";
            this.lblManageEquipmentDescription.UseMnemonic = false;
            // 
            // panelTotalUnits
            // 
            this.panelTotalUnits.BackColor = System.Drawing.Color.White;
            this.panelTotalUnits.Controls.Add(this.panelTotalUnitsColor);
            this.panelTotalUnits.Controls.Add(this.lblTotalUnitsTitle);
            this.panelTotalUnits.Controls.Add(this.lblTotalUnitsCount);
            this.panelTotalUnits.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelTotalUnits.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelTotalUnits.Location = new System.Drawing.Point(14, 38);
            this.panelTotalUnits.Name = "panelTotalUnits";
            this.panelTotalUnits.Size = new System.Drawing.Size(220, 68);
            this.panelTotalUnits.TabIndex = 1;
            // 
            // panelTotalUnitsColor
            // 
            this.panelTotalUnitsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.panelTotalUnitsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelTotalUnitsColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelTotalUnitsColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelTotalUnitsColor.Location = new System.Drawing.Point(0, 0);
            this.panelTotalUnitsColor.Name = "panelTotalUnitsColor";
            this.panelTotalUnitsColor.Size = new System.Drawing.Size(5, 68);
            this.panelTotalUnitsColor.TabIndex = 0;
            // 
            // lblTotalUnitsTitle
            // 
            this.lblTotalUnitsTitle.AutoSize = true;
            this.lblTotalUnitsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalUnitsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalUnitsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblTotalUnitsTitle.Location = new System.Drawing.Point(16, 8);
            this.lblTotalUnitsTitle.Name = "lblTotalUnitsTitle";
            this.lblTotalUnitsTitle.Size = new System.Drawing.Size(63, 15);
            this.lblTotalUnitsTitle.TabIndex = 1;
            this.lblTotalUnitsTitle.Text = "Total Units";
            this.lblTotalUnitsTitle.UseMnemonic = false;
            // 
            // lblTotalUnitsCount
            // 
            this.lblTotalUnitsCount.AutoSize = true;
            this.lblTotalUnitsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalUnitsCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalUnitsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblTotalUnitsCount.Location = new System.Drawing.Point(16, 26);
            this.lblTotalUnitsCount.Name = "lblTotalUnitsCount";
            this.lblTotalUnitsCount.Size = new System.Drawing.Size(35, 41);
            this.lblTotalUnitsCount.TabIndex = 2;
            this.lblTotalUnitsCount.Text = "0";
            this.lblTotalUnitsCount.UseMnemonic = false;
            // 
            // panelAvailableUnits
            // 
            this.panelAvailableUnits.BackColor = System.Drawing.Color.White;
            this.panelAvailableUnits.Controls.Add(this.panelAvailableUnitsColor);
            this.panelAvailableUnits.Controls.Add(this.lblAvailableUnitsTitle);
            this.panelAvailableUnits.Controls.Add(this.lblAvailableUnitsCount);
            this.panelAvailableUnits.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelAvailableUnits.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelAvailableUnits.Location = new System.Drawing.Point(250, 38);
            this.panelAvailableUnits.Name = "panelAvailableUnits";
            this.panelAvailableUnits.Size = new System.Drawing.Size(220, 68);
            this.panelAvailableUnits.TabIndex = 2;
            // 
            // panelAvailableUnitsColor
            // 
            this.panelAvailableUnitsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(69)))));
            this.panelAvailableUnitsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelAvailableUnitsColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelAvailableUnitsColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelAvailableUnitsColor.Location = new System.Drawing.Point(0, 0);
            this.panelAvailableUnitsColor.Name = "panelAvailableUnitsColor";
            this.panelAvailableUnitsColor.Size = new System.Drawing.Size(5, 68);
            this.panelAvailableUnitsColor.TabIndex = 0;
            // 
            // lblAvailableUnitsTitle
            // 
            this.lblAvailableUnitsTitle.AutoSize = true;
            this.lblAvailableUnitsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblAvailableUnitsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvailableUnitsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblAvailableUnitsTitle.Location = new System.Drawing.Point(16, 8);
            this.lblAvailableUnitsTitle.Name = "lblAvailableUnitsTitle";
            this.lblAvailableUnitsTitle.Size = new System.Drawing.Size(85, 15);
            this.lblAvailableUnitsTitle.TabIndex = 1;
            this.lblAvailableUnitsTitle.Text = "Available Units";
            this.lblAvailableUnitsTitle.UseMnemonic = false;
            // 
            // lblAvailableUnitsCount
            // 
            this.lblAvailableUnitsCount.AutoSize = true;
            this.lblAvailableUnitsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblAvailableUnitsCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvailableUnitsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblAvailableUnitsCount.Location = new System.Drawing.Point(16, 26);
            this.lblAvailableUnitsCount.Name = "lblAvailableUnitsCount";
            this.lblAvailableUnitsCount.Size = new System.Drawing.Size(35, 41);
            this.lblAvailableUnitsCount.TabIndex = 2;
            this.lblAvailableUnitsCount.Text = "0";
            this.lblAvailableUnitsCount.UseMnemonic = false;
            // 
            // panelIssuedUnits
            // 
            this.panelIssuedUnits.BackColor = System.Drawing.Color.White;
            this.panelIssuedUnits.Controls.Add(this.panelIssuedUnitsColor);
            this.panelIssuedUnits.Controls.Add(this.lblIssuedUnitsTitle);
            this.panelIssuedUnits.Controls.Add(this.lblIssuedUnitsCount);
            this.panelIssuedUnits.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelIssuedUnits.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelIssuedUnits.Location = new System.Drawing.Point(486, 38);
            this.panelIssuedUnits.Name = "panelIssuedUnits";
            this.panelIssuedUnits.Size = new System.Drawing.Size(220, 68);
            this.panelIssuedUnits.TabIndex = 3;
            // 
            // panelIssuedUnitsColor
            // 
            this.panelIssuedUnitsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.panelIssuedUnitsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelIssuedUnitsColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelIssuedUnitsColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelIssuedUnitsColor.Location = new System.Drawing.Point(0, 0);
            this.panelIssuedUnitsColor.Name = "panelIssuedUnitsColor";
            this.panelIssuedUnitsColor.Size = new System.Drawing.Size(5, 68);
            this.panelIssuedUnitsColor.TabIndex = 0;
            // 
            // lblIssuedUnitsTitle
            // 
            this.lblIssuedUnitsTitle.AutoSize = true;
            this.lblIssuedUnitsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblIssuedUnitsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIssuedUnitsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblIssuedUnitsTitle.Location = new System.Drawing.Point(16, 8);
            this.lblIssuedUnitsTitle.Name = "lblIssuedUnitsTitle";
            this.lblIssuedUnitsTitle.Size = new System.Drawing.Size(70, 15);
            this.lblIssuedUnitsTitle.TabIndex = 1;
            this.lblIssuedUnitsTitle.Text = "Issued Units";
            this.lblIssuedUnitsTitle.UseMnemonic = false;
            // 
            // lblIssuedUnitsCount
            // 
            this.lblIssuedUnitsCount.AutoSize = true;
            this.lblIssuedUnitsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblIssuedUnitsCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIssuedUnitsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblIssuedUnitsCount.Location = new System.Drawing.Point(16, 26);
            this.lblIssuedUnitsCount.Name = "lblIssuedUnitsCount";
            this.lblIssuedUnitsCount.Size = new System.Drawing.Size(35, 41);
            this.lblIssuedUnitsCount.TabIndex = 2;
            this.lblIssuedUnitsCount.Text = "0";
            this.lblIssuedUnitsCount.UseMnemonic = false;
            // 
            // panelMaintenanceUnits
            // 
            this.panelMaintenanceUnits.BackColor = System.Drawing.Color.White;
            this.panelMaintenanceUnits.Controls.Add(this.panelMaintenanceUnitsColor);
            this.panelMaintenanceUnits.Controls.Add(this.lblMaintenanceUnitsTitle);
            this.panelMaintenanceUnits.Controls.Add(this.lblMaintenanceUnitsCount);
            this.panelMaintenanceUnits.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelMaintenanceUnits.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelMaintenanceUnits.Location = new System.Drawing.Point(722, 38);
            this.panelMaintenanceUnits.Name = "panelMaintenanceUnits";
            this.panelMaintenanceUnits.Size = new System.Drawing.Size(220, 68);
            this.panelMaintenanceUnits.TabIndex = 4;
            // 
            // panelMaintenanceUnitsColor
            // 
            this.panelMaintenanceUnitsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(50)))), ((int)(((byte)(149)))));
            this.panelMaintenanceUnitsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMaintenanceUnitsColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelMaintenanceUnitsColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelMaintenanceUnitsColor.Location = new System.Drawing.Point(0, 0);
            this.panelMaintenanceUnitsColor.Name = "panelMaintenanceUnitsColor";
            this.panelMaintenanceUnitsColor.Size = new System.Drawing.Size(5, 68);
            this.panelMaintenanceUnitsColor.TabIndex = 0;
            // 
            // lblMaintenanceUnitsTitle
            // 
            this.lblMaintenanceUnitsTitle.AutoSize = true;
            this.lblMaintenanceUnitsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblMaintenanceUnitsTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaintenanceUnitsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblMaintenanceUnitsTitle.Location = new System.Drawing.Point(16, 8);
            this.lblMaintenanceUnitsTitle.Name = "lblMaintenanceUnitsTitle";
            this.lblMaintenanceUnitsTitle.Size = new System.Drawing.Size(111, 15);
            this.lblMaintenanceUnitsTitle.TabIndex = 1;
            this.lblMaintenanceUnitsTitle.Text = "Under Maintenance";
            this.lblMaintenanceUnitsTitle.UseMnemonic = false;
            // 
            // lblMaintenanceUnitsCount
            // 
            this.lblMaintenanceUnitsCount.AutoSize = true;
            this.lblMaintenanceUnitsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblMaintenanceUnitsCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaintenanceUnitsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblMaintenanceUnitsCount.Location = new System.Drawing.Point(16, 26);
            this.lblMaintenanceUnitsCount.Name = "lblMaintenanceUnitsCount";
            this.lblMaintenanceUnitsCount.Size = new System.Drawing.Size(35, 41);
            this.lblMaintenanceUnitsCount.TabIndex = 2;
            this.lblMaintenanceUnitsCount.Text = "0";
            this.lblMaintenanceUnitsCount.UseMnemonic = false;
            // 
            // lblSearchEquipment
            // 
            this.lblSearchEquipment.AutoSize = true;
            this.lblSearchEquipment.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchEquipment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchEquipment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblSearchEquipment.Location = new System.Drawing.Point(14, 119);
            this.lblSearchEquipment.Name = "lblSearchEquipment";
            this.lblSearchEquipment.Size = new System.Drawing.Size(108, 15);
            this.lblSearchEquipment.TabIndex = 5;
            this.lblSearchEquipment.Text = "Search Equipment";
            this.lblSearchEquipment.UseMnemonic = false;
            // 
            // txtSearchEquipment
            // 
            this.txtSearchEquipment.AccessibleName = "Search by asset ID, equipment name or model";
            this.txtSearchEquipment.BackColor = System.Drawing.Color.White;
            this.txtSearchEquipment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchEquipment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchEquipment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtSearchEquipment.Location = new System.Drawing.Point(14, 138);
            this.txtSearchEquipment.Name = "txtSearchEquipment";
            this.txtSearchEquipment.Size = new System.Drawing.Size(270, 23);
            this.txtSearchEquipment.TabIndex = 6;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.BackColor = System.Drawing.Color.Transparent;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblCategory.Location = new System.Drawing.Point(304, 119);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(57, 15);
            this.lblCategory.TabIndex = 7;
            this.lblCategory.Text = "Category";
            this.lblCategory.UseMnemonic = false;
            // 
            // cmbEquipmentCategory
            // 
            this.cmbEquipmentCategory.AccessibleName = "Demand Type";
            this.cmbEquipmentCategory.BackColor = System.Drawing.Color.White;
            this.cmbEquipmentCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEquipmentCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEquipmentCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbEquipmentCategory.FormattingEnabled = true;
            this.cmbEquipmentCategory.Items.AddRange(new object[] {
            "All Categories",
            "Computer",
            "Electronics",
            "Laboratory Equipment",
            "Audio / Video",
            "Other"});
            this.cmbEquipmentCategory.Location = new System.Drawing.Point(304, 138);
            this.cmbEquipmentCategory.Name = "cmbEquipmentCategory";
            this.cmbEquipmentCategory.Size = new System.Drawing.Size(190, 23);
            this.cmbEquipmentCategory.TabIndex = 8;
            // 
            // lblEquipmentStatus
            // 
            this.lblEquipmentStatus.AutoSize = true;
            this.lblEquipmentStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblEquipmentStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEquipmentStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblEquipmentStatus.Location = new System.Drawing.Point(514, 119);
            this.lblEquipmentStatus.Name = "lblEquipmentStatus";
            this.lblEquipmentStatus.Size = new System.Drawing.Size(42, 15);
            this.lblEquipmentStatus.TabIndex = 9;
            this.lblEquipmentStatus.Text = "Status";
            this.lblEquipmentStatus.UseMnemonic = false;
            // 
            // cmbEquipmentStatus
            // 
            this.cmbEquipmentStatus.AccessibleName = "Status";
            this.cmbEquipmentStatus.BackColor = System.Drawing.Color.White;
            this.cmbEquipmentStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEquipmentStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEquipmentStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbEquipmentStatus.FormattingEnabled = true;
            this.cmbEquipmentStatus.Items.AddRange(new object[] {
            "All Status",
            "Available",
            "Reserved",
            "Issued",
            "Under Maintenance"});
            this.cmbEquipmentStatus.Location = new System.Drawing.Point(514, 138);
            this.cmbEquipmentStatus.Name = "cmbEquipmentStatus";
            this.cmbEquipmentStatus.Size = new System.Drawing.Size(190, 23);
            this.cmbEquipmentStatus.TabIndex = 10;
            // 
            // btnRefreshEquipment
            // 
            this.btnRefreshEquipment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshEquipment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.btnRefreshEquipment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshEquipment.FlatAppearance.BorderSize = 0;
            this.btnRefreshEquipment.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            this.btnRefreshEquipment.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(71)))), ((int)(((byte)(125)))));
            this.btnRefreshEquipment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshEquipment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshEquipment.ForeColor = System.Drawing.Color.White;
            this.btnRefreshEquipment.Location = new System.Drawing.Point(826, 138);
            this.btnRefreshEquipment.Name = "btnRefreshEquipment";
            this.btnRefreshEquipment.Size = new System.Drawing.Size(130, 32);
            this.btnRefreshEquipment.TabIndex = 11;
            this.btnRefreshEquipment.Text = "Refresh";
            this.btnRefreshEquipment.UseVisualStyleBackColor = false;
            // 
            // panelEquipmentTableCard
            // 
            this.panelEquipmentTableCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelEquipmentTableCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.panelEquipmentTableCard.Controls.Add(this.lblEmptyInventoryHint);
            this.panelEquipmentTableCard.Controls.Add(this.equipmentInventoryDataGridView);
            this.panelEquipmentTableCard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelEquipmentTableCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelEquipmentTableCard.Location = new System.Drawing.Point(14, 179);
            this.panelEquipmentTableCard.Name = "panelEquipmentTableCard";
            this.panelEquipmentTableCard.Size = new System.Drawing.Size(942, 255);
            this.panelEquipmentTableCard.TabIndex = 12;
            // 
            // lblEmptyInventoryHint
            // 
            this.lblEmptyInventoryHint.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblEmptyInventoryHint.BackColor = System.Drawing.Color.White;
            this.lblEmptyInventoryHint.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmptyInventoryHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblEmptyInventoryHint.Location = new System.Drawing.Point(291, 132);
            this.lblEmptyInventoryHint.Name = "lblEmptyInventoryHint";
            this.lblEmptyInventoryHint.Size = new System.Drawing.Size(360, 26);
            this.lblEmptyInventoryHint.TabIndex = 0;
            this.lblEmptyInventoryHint.Text = "Equipment inventory records will appear here.";
            this.lblEmptyInventoryHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmptyInventoryHint.UseMnemonic = false;
            // 
            // equipmentInventoryDataGridView
            // 
            this.equipmentInventoryDataGridView.AccessibleName = "Equipment inventory";
            this.equipmentInventoryDataGridView.AllowUserToAddRows = false;
            this.equipmentInventoryDataGridView.AllowUserToDeleteRows = false;
            this.equipmentInventoryDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.White;
            this.equipmentInventoryDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.equipmentInventoryDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.equipmentInventoryDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.equipmentInventoryDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.equipmentInventoryDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.equipmentInventoryDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.Padding = new System.Windows.Forms.Padding(6, 0, 3, 0);
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.equipmentInventoryDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.equipmentInventoryDataGridView.ColumnHeadersHeight = 36;
            this.equipmentInventoryDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.equipmentInventoryDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colAssetID,
            this.colEquipmentName,
            this.colCategory,
            this.colModel,
            this.colLocation,
            this.colCondition,
            this.colStatus});
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle9.Padding = new System.Windows.Forms.Padding(6, 0, 3, 0);
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.equipmentInventoryDataGridView.DefaultCellStyle = dataGridViewCellStyle9;
            this.equipmentInventoryDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.equipmentInventoryDataGridView.EnableHeadersVisualStyles = false;
            this.equipmentInventoryDataGridView.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.equipmentInventoryDataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.equipmentInventoryDataGridView.Location = new System.Drawing.Point(0, 0);
            this.equipmentInventoryDataGridView.MultiSelect = false;
            this.equipmentInventoryDataGridView.Name = "equipmentInventoryDataGridView";
            this.equipmentInventoryDataGridView.ReadOnly = true;
            this.equipmentInventoryDataGridView.RowHeadersVisible = false;
            this.equipmentInventoryDataGridView.RowTemplate.Height = 30;
            this.equipmentInventoryDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.equipmentInventoryDataGridView.Size = new System.Drawing.Size(942, 255);
            this.equipmentInventoryDataGridView.TabIndex = 1;
            this.equipmentInventoryDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.equipmentInventoryDataGridView_CellContentClick);
            // 
            // colAssetID
            // 
            this.colAssetID.FillWeight = 92F;
            this.colAssetID.HeaderText = "Asset ID";
            this.colAssetID.MinimumWidth = 68;
            this.colAssetID.Name = "colAssetID";
            this.colAssetID.ReadOnly = true;
            this.colAssetID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colEquipmentName
            // 
            this.colEquipmentName.FillWeight = 157F;
            this.colEquipmentName.HeaderText = "Equipment Name";
            this.colEquipmentName.MinimumWidth = 68;
            this.colEquipmentName.Name = "colEquipmentName";
            this.colEquipmentName.ReadOnly = true;
            this.colEquipmentName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colCategory
            // 
            this.colCategory.FillWeight = 151F;
            this.colCategory.HeaderText = "Category";
            this.colCategory.MinimumWidth = 68;
            this.colCategory.Name = "colCategory";
            this.colCategory.ReadOnly = true;
            this.colCategory.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colModel
            // 
            this.colModel.FillWeight = 131F;
            this.colModel.HeaderText = "Model";
            this.colModel.MinimumWidth = 68;
            this.colModel.Name = "colModel";
            this.colModel.ReadOnly = true;
            this.colModel.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colLocation
            // 
            this.colLocation.FillWeight = 130F;
            this.colLocation.HeaderText = "Location";
            this.colLocation.MinimumWidth = 68;
            this.colLocation.Name = "colLocation";
            this.colLocation.ReadOnly = true;
            this.colLocation.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colCondition
            // 
            this.colCondition.FillWeight = 121F;
            this.colCondition.HeaderText = "Condition";
            this.colCondition.MinimumWidth = 68;
            this.colCondition.Name = "colCondition";
            this.colCondition.ReadOnly = true;
            this.colCondition.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 160F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 68;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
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
            this.btnBack.TabIndex = 13;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnViewEquipmentDetails
            // 
            this.btnViewEquipmentDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewEquipmentDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.btnViewEquipmentDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewEquipmentDetails.FlatAppearance.BorderSize = 0;
            this.btnViewEquipmentDetails.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            this.btnViewEquipmentDetails.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(71)))), ((int)(((byte)(125)))));
            this.btnViewEquipmentDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewEquipmentDetails.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewEquipmentDetails.ForeColor = System.Drawing.Color.White;
            this.btnViewEquipmentDetails.Location = new System.Drawing.Point(560, 454);
            this.btnViewEquipmentDetails.Name = "btnViewEquipmentDetails";
            this.btnViewEquipmentDetails.Size = new System.Drawing.Size(120, 38);
            this.btnViewEquipmentDetails.TabIndex = 14;
            this.btnViewEquipmentDetails.Text = "View Details";
            this.btnViewEquipmentDetails.UseVisualStyleBackColor = false;
            // 
            // btnEditEquipment
            // 
            this.btnEditEquipment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditEquipment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.btnEditEquipment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditEquipment.FlatAppearance.BorderSize = 0;
            this.btnEditEquipment.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            this.btnEditEquipment.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(71)))), ((int)(((byte)(125)))));
            this.btnEditEquipment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditEquipment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditEquipment.ForeColor = System.Drawing.Color.White;
            this.btnEditEquipment.Location = new System.Drawing.Point(690, 454);
            this.btnEditEquipment.Name = "btnEditEquipment";
            this.btnEditEquipment.Size = new System.Drawing.Size(125, 38);
            this.btnEditEquipment.TabIndex = 15;
            this.btnEditEquipment.Text = "Edit Equipment";
            this.btnEditEquipment.UseVisualStyleBackColor = false;
            this.btnEditEquipment.Click += new System.EventHandler(this.btnEditEquipment_Click);
            // 
            // btnAddEquipment
            // 
            this.btnAddEquipment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddEquipment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.btnAddEquipment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddEquipment.FlatAppearance.BorderSize = 0;
            this.btnAddEquipment.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.btnAddEquipment.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(91)))), ((int)(((byte)(40)))));
            this.btnAddEquipment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddEquipment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddEquipment.ForeColor = System.Drawing.Color.White;
            this.btnAddEquipment.Location = new System.Drawing.Point(825, 454);
            this.btnAddEquipment.Name = "btnAddEquipment";
            this.btnAddEquipment.Size = new System.Drawing.Size(131, 38);
            this.btnAddEquipment.TabIndex = 16;
            this.btnAddEquipment.Text = "Add Equipment";
            this.btnAddEquipment.UseVisualStyleBackColor = false;
            this.btnAddEquipment.Click += new System.EventHandler(this.btnAddEquipment_Click);
            // 
            // ManageEquipment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.ClientSize = new System.Drawing.Size(970, 586);
            this.Controls.Add(this.ManageEquipmentContentPanel);
            this.Controls.Add(this.ManageEquipmentHeaderPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ManageEquipment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetFlow - Manage Equipment";
            this.Load += new System.EventHandler(this.ManageEquipment_Load);
            this.ManageEquipmentHeaderPanel.ResumeLayout(false);
            this.ManageEquipmentHeaderPanel.PerformLayout();
            this.ManageEquipmentContentPanel.ResumeLayout(false);
            this.ManageEquipmentContentPanel.PerformLayout();
            this.panelTotalUnits.ResumeLayout(false);
            this.panelTotalUnits.PerformLayout();
            this.panelAvailableUnits.ResumeLayout(false);
            this.panelAvailableUnits.PerformLayout();
            this.panelIssuedUnits.ResumeLayout(false);
            this.panelIssuedUnits.PerformLayout();
            this.panelMaintenanceUnits.ResumeLayout(false);
            this.panelMaintenanceUnits.PerformLayout();
            this.panelEquipmentTableCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.equipmentInventoryDataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel ManageEquipmentHeaderPanel;
        private System.Windows.Forms.Panel ManageEquipmentContentPanel;
        private System.Windows.Forms.Label lblManageEquipmentHeaderTitle;
        private System.Windows.Forms.Label lblManageEquipmentDescription;
        private System.Windows.Forms.Panel panelTotalUnits;
        private System.Windows.Forms.Panel panelTotalUnitsColor;
        private System.Windows.Forms.Label lblTotalUnitsTitle;
        private System.Windows.Forms.Label lblTotalUnitsCount;
        private System.Windows.Forms.Panel panelAvailableUnits;
        private System.Windows.Forms.Panel panelAvailableUnitsColor;
        private System.Windows.Forms.Label lblAvailableUnitsTitle;
        private System.Windows.Forms.Label lblAvailableUnitsCount;
        private System.Windows.Forms.Panel panelIssuedUnits;
        private System.Windows.Forms.Panel panelIssuedUnitsColor;
        private System.Windows.Forms.Label lblIssuedUnitsTitle;
        private System.Windows.Forms.Label lblIssuedUnitsCount;
        private System.Windows.Forms.Panel panelMaintenanceUnits;
        private System.Windows.Forms.Panel panelMaintenanceUnitsColor;
        private System.Windows.Forms.Label lblMaintenanceUnitsTitle;
        private System.Windows.Forms.Label lblMaintenanceUnitsCount;
        private System.Windows.Forms.Label lblSearchEquipment;
        private System.Windows.Forms.TextBox txtSearchEquipment;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbEquipmentCategory;
        private System.Windows.Forms.Label lblEquipmentStatus;
        private System.Windows.Forms.ComboBox cmbEquipmentStatus;
        private System.Windows.Forms.Button btnRefreshEquipment;
        private System.Windows.Forms.Panel panelEquipmentTableCard;
        private System.Windows.Forms.DataGridView equipmentInventoryDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAssetID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEquipmentName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLocation;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCondition;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Label lblEmptyInventoryHint;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnViewEquipmentDetails;
        private System.Windows.Forms.Button btnEditEquipment;
        private System.Windows.Forms.Button btnAddEquipment;
    }
}




