namespace p
{
    partial class EquipmentInventory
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
            this.EquipmentHeaderPanel = new System.Windows.Forms.Panel();
            this.lblEquipmentInventoryTitle = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.EquipmentContentPanel = new System.Windows.Forms.Panel();
            this.lblEquipmentDescription = new System.Windows.Forms.Label();
            this.panelAvailableEquipment = new System.Windows.Forms.Panel();
            this.lblAvailableEquipmentCount = new System.Windows.Forms.Label();
            this.lblAvailableEquipmentTitle = new System.Windows.Forms.Label();
            this.panelAvailableColor = new System.Windows.Forms.Panel();
            this.panelIssuedEquipment = new System.Windows.Forms.Panel();
            this.lblIssuedEquipmentCount = new System.Windows.Forms.Label();
            this.lblIssuedEquipmentTitle = new System.Windows.Forms.Label();
            this.panelIssuedColor = new System.Windows.Forms.Panel();
            this.panelUnderMaintenance = new System.Windows.Forms.Panel();
            this.lblMaintenanceCount = new System.Windows.Forms.Label();
            this.lblMaintenanceTitle = new System.Windows.Forms.Label();
            this.panelMaintenanceColor = new System.Windows.Forms.Panel();
            this.lblSearchEquipment = new System.Windows.Forms.Label();
            this.txtSearchEquipment = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.equipmentDataGridView = new System.Windows.Forms.DataGridView();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnViewDetails = new System.Windows.Forms.Button();
            this.EquipmentHeaderPanel.SuspendLayout();
            this.panel1.SuspendLayout();
            this.EquipmentContentPanel.SuspendLayout();
            this.panelAvailableEquipment.SuspendLayout();
            this.panelIssuedEquipment.SuspendLayout();
            this.panelUnderMaintenance.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.equipmentDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // EquipmentHeaderPanel
            // 
            this.EquipmentHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.EquipmentHeaderPanel.Controls.Add(this.lblEquipmentInventoryTitle);
            this.EquipmentHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.EquipmentHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.EquipmentHeaderPanel.Name = "EquipmentHeaderPanel";
            this.EquipmentHeaderPanel.Size = new System.Drawing.Size(970, 64);
            this.EquipmentHeaderPanel.TabIndex = 1;
            // 
            // lblEquipmentInventoryTitle
            // 
            this.lblEquipmentInventoryTitle.AutoSize = true;
            this.lblEquipmentInventoryTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblEquipmentInventoryTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblEquipmentInventoryTitle.ForeColor = System.Drawing.Color.White;
            this.lblEquipmentInventoryTitle.Location = new System.Drawing.Point(20, 14);
            this.lblEquipmentInventoryTitle.Name = "lblEquipmentInventoryTitle";
            this.lblEquipmentInventoryTitle.Size = new System.Drawing.Size(241, 31);
            this.lblEquipmentInventoryTitle.TabIndex = 0;
            this.lblEquipmentInventoryTitle.Text = "Equipment Inventory";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.EquipmentContentPanel);
            this.panel1.Controls.Add(this.EquipmentHeaderPanel);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(970, 586);
            this.panel1.TabIndex = 0;
            // 
            // EquipmentContentPanel
            // 
            this.EquipmentContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.EquipmentContentPanel.Controls.Add(this.lblEquipmentDescription);
            this.EquipmentContentPanel.Controls.Add(this.panelAvailableEquipment);
            this.EquipmentContentPanel.Controls.Add(this.panelIssuedEquipment);
            this.EquipmentContentPanel.Controls.Add(this.panelUnderMaintenance);
            this.EquipmentContentPanel.Controls.Add(this.lblSearchEquipment);
            this.EquipmentContentPanel.Controls.Add(this.txtSearchEquipment);
            this.EquipmentContentPanel.Controls.Add(this.lblCategory);
            this.EquipmentContentPanel.Controls.Add(this.cmbCategory);
            this.EquipmentContentPanel.Controls.Add(this.lblStatus);
            this.EquipmentContentPanel.Controls.Add(this.cmbStatus);
            this.EquipmentContentPanel.Controls.Add(this.btnRefresh);
            this.EquipmentContentPanel.Controls.Add(this.equipmentDataGridView);
            this.EquipmentContentPanel.Controls.Add(this.btnBack);
            this.EquipmentContentPanel.Controls.Add(this.btnViewDetails);
            this.EquipmentContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.EquipmentContentPanel.Location = new System.Drawing.Point(0, 64);
            this.EquipmentContentPanel.Name = "EquipmentContentPanel";
            this.EquipmentContentPanel.Size = new System.Drawing.Size(970, 522);
            this.EquipmentContentPanel.TabIndex = 2;
            // 
            // lblEquipmentDescription
            // 
            this.lblEquipmentDescription.AutoSize = true;
            this.lblEquipmentDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblEquipmentDescription.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblEquipmentDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblEquipmentDescription.Location = new System.Drawing.Point(20, 12);
            this.lblEquipmentDescription.Name = "lblEquipmentDescription";
            this.lblEquipmentDescription.Size = new System.Drawing.Size(452, 20);
            this.lblEquipmentDescription.TabIndex = 0;
            this.lblEquipmentDescription.Text = "View and monitor all registered equipment and their current status.";
            // 
            // panelAvailableEquipment
            // 
            this.panelAvailableEquipment.BackColor = System.Drawing.Color.White;
            this.panelAvailableEquipment.Controls.Add(this.lblAvailableEquipmentCount);
            this.panelAvailableEquipment.Controls.Add(this.lblAvailableEquipmentTitle);
            this.panelAvailableEquipment.Controls.Add(this.panelAvailableColor);
            this.panelAvailableEquipment.Location = new System.Drawing.Point(20, 46);
            this.panelAvailableEquipment.Name = "panelAvailableEquipment";
            this.panelAvailableEquipment.Size = new System.Drawing.Size(252, 80);
            this.panelAvailableEquipment.TabIndex = 1;
            // 
            // lblAvailableEquipmentCount
            // 
            this.lblAvailableEquipmentCount.AutoSize = true;
            this.lblAvailableEquipmentCount.BackColor = System.Drawing.Color.Transparent;
            this.lblAvailableEquipmentCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblAvailableEquipmentCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblAvailableEquipmentCount.Location = new System.Drawing.Point(20, 32);
            this.lblAvailableEquipmentCount.Name = "lblAvailableEquipmentCount";
            this.lblAvailableEquipmentCount.Size = new System.Drawing.Size(40, 47);
            this.lblAvailableEquipmentCount.TabIndex = 2;
            this.lblAvailableEquipmentCount.Text = "0";
            // 
            // lblAvailableEquipmentTitle
            // 
            this.lblAvailableEquipmentTitle.AutoSize = true;
            this.lblAvailableEquipmentTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblAvailableEquipmentTitle.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblAvailableEquipmentTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblAvailableEquipmentTitle.Location = new System.Drawing.Point(20, 8);
            this.lblAvailableEquipmentTitle.Name = "lblAvailableEquipmentTitle";
            this.lblAvailableEquipmentTitle.Size = new System.Drawing.Size(152, 21);
            this.lblAvailableEquipmentTitle.TabIndex = 1;
            this.lblAvailableEquipmentTitle.Text = "Available Equipment";
            // 
            // panelAvailableColor
            // 
            this.panelAvailableColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(69)))));
            this.panelAvailableColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelAvailableColor.Location = new System.Drawing.Point(0, 0);
            this.panelAvailableColor.Name = "panelAvailableColor";
            this.panelAvailableColor.Size = new System.Drawing.Size(5, 80);
            this.panelAvailableColor.TabIndex = 0;
            // 
            // panelIssuedEquipment
            // 
            this.panelIssuedEquipment.BackColor = System.Drawing.Color.White;
            this.panelIssuedEquipment.Controls.Add(this.lblIssuedEquipmentCount);
            this.panelIssuedEquipment.Controls.Add(this.lblIssuedEquipmentTitle);
            this.panelIssuedEquipment.Controls.Add(this.panelIssuedColor);
            this.panelIssuedEquipment.Location = new System.Drawing.Point(370, 46);
            this.panelIssuedEquipment.Name = "panelIssuedEquipment";
            this.panelIssuedEquipment.Size = new System.Drawing.Size(238, 80);
            this.panelIssuedEquipment.TabIndex = 2;
            this.panelIssuedEquipment.Paint += new System.Windows.Forms.PaintEventHandler(this.panelIssuedEquipment_Paint);
            // 
            // lblIssuedEquipmentCount
            // 
            this.lblIssuedEquipmentCount.AutoSize = true;
            this.lblIssuedEquipmentCount.BackColor = System.Drawing.Color.Transparent;
            this.lblIssuedEquipmentCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblIssuedEquipmentCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblIssuedEquipmentCount.Location = new System.Drawing.Point(20, 32);
            this.lblIssuedEquipmentCount.Name = "lblIssuedEquipmentCount";
            this.lblIssuedEquipmentCount.Size = new System.Drawing.Size(40, 47);
            this.lblIssuedEquipmentCount.TabIndex = 2;
            this.lblIssuedEquipmentCount.Text = "0";
            // 
            // lblIssuedEquipmentTitle
            // 
            this.lblIssuedEquipmentTitle.AutoSize = true;
            this.lblIssuedEquipmentTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblIssuedEquipmentTitle.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblIssuedEquipmentTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblIssuedEquipmentTitle.Location = new System.Drawing.Point(20, 8);
            this.lblIssuedEquipmentTitle.Name = "lblIssuedEquipmentTitle";
            this.lblIssuedEquipmentTitle.Size = new System.Drawing.Size(133, 21);
            this.lblIssuedEquipmentTitle.TabIndex = 1;
            this.lblIssuedEquipmentTitle.Text = "Issued Equipment";
            // 
            // panelIssuedColor
            // 
            this.panelIssuedColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.panelIssuedColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelIssuedColor.Location = new System.Drawing.Point(0, 0);
            this.panelIssuedColor.Name = "panelIssuedColor";
            this.panelIssuedColor.Size = new System.Drawing.Size(5, 80);
            this.panelIssuedColor.TabIndex = 0;
            // 
            // panelUnderMaintenance
            // 
            this.panelUnderMaintenance.BackColor = System.Drawing.Color.White;
            this.panelUnderMaintenance.Controls.Add(this.lblMaintenanceCount);
            this.panelUnderMaintenance.Controls.Add(this.lblMaintenanceTitle);
            this.panelUnderMaintenance.Controls.Add(this.panelMaintenanceColor);
            this.panelUnderMaintenance.Location = new System.Drawing.Point(706, 46);
            this.panelUnderMaintenance.Name = "panelUnderMaintenance";
            this.panelUnderMaintenance.Size = new System.Drawing.Size(238, 80);
            this.panelUnderMaintenance.TabIndex = 3;
            // 
            // lblMaintenanceCount
            // 
            this.lblMaintenanceCount.AutoSize = true;
            this.lblMaintenanceCount.BackColor = System.Drawing.Color.Transparent;
            this.lblMaintenanceCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblMaintenanceCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblMaintenanceCount.Location = new System.Drawing.Point(20, 32);
            this.lblMaintenanceCount.Name = "lblMaintenanceCount";
            this.lblMaintenanceCount.Size = new System.Drawing.Size(40, 47);
            this.lblMaintenanceCount.TabIndex = 2;
            this.lblMaintenanceCount.Text = "0";
            // 
            // lblMaintenanceTitle
            // 
            this.lblMaintenanceTitle.AutoSize = true;
            this.lblMaintenanceTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblMaintenanceTitle.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblMaintenanceTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblMaintenanceTitle.Location = new System.Drawing.Point(20, 8);
            this.lblMaintenanceTitle.Name = "lblMaintenanceTitle";
            this.lblMaintenanceTitle.Size = new System.Drawing.Size(146, 21);
            this.lblMaintenanceTitle.TabIndex = 1;
            this.lblMaintenanceTitle.Text = "Under Maintenance";
            // 
            // panelMaintenanceColor
            // 
            this.panelMaintenanceColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(50)))), ((int)(((byte)(149)))));
            this.panelMaintenanceColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMaintenanceColor.Location = new System.Drawing.Point(0, 0);
            this.panelMaintenanceColor.Name = "panelMaintenanceColor";
            this.panelMaintenanceColor.Size = new System.Drawing.Size(5, 80);
            this.panelMaintenanceColor.TabIndex = 0;
            // 
            // lblSearchEquipment
            // 
            this.lblSearchEquipment.AutoSize = true;
            this.lblSearchEquipment.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchEquipment.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSearchEquipment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblSearchEquipment.Location = new System.Drawing.Point(20, 150);
            this.lblSearchEquipment.Name = "lblSearchEquipment";
            this.lblSearchEquipment.Size = new System.Drawing.Size(135, 20);
            this.lblSearchEquipment.TabIndex = 4;
            this.lblSearchEquipment.Text = "Search Equipment";
            // 
            // txtSearchEquipment
            // 
            this.txtSearchEquipment.BackColor = System.Drawing.Color.White;
            this.txtSearchEquipment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchEquipment.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtSearchEquipment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtSearchEquipment.Location = new System.Drawing.Point(20, 176);
            this.txtSearchEquipment.Name = "txtSearchEquipment";
            this.txtSearchEquipment.Size = new System.Drawing.Size(241, 29);
            this.txtSearchEquipment.TabIndex = 5;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.BackColor = System.Drawing.Color.Transparent;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblCategory.Location = new System.Drawing.Point(296, 150);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(73, 20);
            this.lblCategory.TabIndex = 6;
            this.lblCategory.Text = "Category";
            // 
            // cmbCategory
            // 
            this.cmbCategory.BackColor = System.Drawing.Color.White;
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Items.AddRange(new object[] {
            "All Categories",
            "Computer",
            "Electronics",
            "Laboratory Equipment",
            "Audio / Video",
            "Other"});
            this.cmbCategory.Location = new System.Drawing.Point(296, 176);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(220, 29);
            this.cmbCategory.TabIndex = 7;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblStatus.Location = new System.Drawing.Point(564, 148);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(53, 20);
            this.lblStatus.TabIndex = 8;
            this.lblStatus.Text = "Status";
            // 
            // cmbStatus
            // 
            this.cmbStatus.BackColor = System.Drawing.Color.White;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "All Status",
            "Available",
            "Reserved",
            "Issued",
            "Overdue",
            "Under Maintenance"});
            this.cmbStatus.Location = new System.Drawing.Point(560, 176);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(220, 29);
            this.cmbStatus.TabIndex = 9;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            this.btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(71)))), ((int)(((byte)(125)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(820, 176);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(130, 35);
            this.btnRefresh.TabIndex = 10;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            // 
            // equipmentDataGridView
            // 
            this.equipmentDataGridView.AllowUserToAddRows = false;
            this.equipmentDataGridView.AllowUserToDeleteRows = false;
            this.equipmentDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            this.equipmentDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.equipmentDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.equipmentDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.equipmentDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.equipmentDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.equipmentDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.equipmentDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.equipmentDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.equipmentDataGridView.ColumnHeadersHeight = 40;
            this.equipmentDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.equipmentDataGridView.DefaultCellStyle = dataGridViewCellStyle6;
            this.equipmentDataGridView.EnableHeadersVisualStyles = false;
            this.equipmentDataGridView.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.equipmentDataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.equipmentDataGridView.Location = new System.Drawing.Point(20, 229);
            this.equipmentDataGridView.MultiSelect = false;
            this.equipmentDataGridView.Name = "equipmentDataGridView";
            this.equipmentDataGridView.ReadOnly = true;
            this.equipmentDataGridView.RowHeadersVisible = false;
            this.equipmentDataGridView.RowTemplate.Height = 36;
            this.equipmentDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.equipmentDataGridView.Size = new System.Drawing.Size(930, 199);
            this.equipmentDataGridView.TabIndex = 11;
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
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(20, 453);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(172, 42);
            this.btnBack.TabIndex = 12;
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
            this.btnViewDetails.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnViewDetails.ForeColor = System.Drawing.Color.White;
            this.btnViewDetails.Location = new System.Drawing.Point(778, 453);
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Size = new System.Drawing.Size(172, 42);
            this.btnViewDetails.TabIndex = 13;
            this.btnViewDetails.Text = "View Details";
            this.btnViewDetails.UseVisualStyleBackColor = false;
            // 
            // EquipmentInventory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(970, 586);
            this.Controls.Add(this.panel1);
            this.Name = "EquipmentInventory";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EquipmentInventory";
            this.Load += new System.EventHandler(this.EquipmentInventory_Load);
            this.EquipmentHeaderPanel.ResumeLayout(false);
            this.EquipmentHeaderPanel.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.EquipmentContentPanel.ResumeLayout(false);
            this.EquipmentContentPanel.PerformLayout();
            this.panelAvailableEquipment.ResumeLayout(false);
            this.panelAvailableEquipment.PerformLayout();
            this.panelIssuedEquipment.ResumeLayout(false);
            this.panelIssuedEquipment.PerformLayout();
            this.panelUnderMaintenance.ResumeLayout(false);
            this.panelUnderMaintenance.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.equipmentDataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel EquipmentHeaderPanel;
        private System.Windows.Forms.Label lblEquipmentInventoryTitle;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel EquipmentContentPanel;
        private System.Windows.Forms.Label lblEquipmentDescription;
        private System.Windows.Forms.Panel panelAvailableEquipment;
        private System.Windows.Forms.Label lblAvailableEquipmentCount;
        private System.Windows.Forms.Label lblAvailableEquipmentTitle;
        private System.Windows.Forms.Panel panelAvailableColor;
        private System.Windows.Forms.Panel panelIssuedEquipment;
        private System.Windows.Forms.Label lblIssuedEquipmentCount;
        private System.Windows.Forms.Label lblIssuedEquipmentTitle;
        private System.Windows.Forms.Panel panelIssuedColor;
        private System.Windows.Forms.Panel panelUnderMaintenance;
        private System.Windows.Forms.Label lblMaintenanceCount;
        private System.Windows.Forms.Label lblMaintenanceTitle;
        private System.Windows.Forms.Panel panelMaintenanceColor;
        private System.Windows.Forms.Label lblSearchEquipment;
        private System.Windows.Forms.TextBox txtSearchEquipment;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView equipmentDataGridView;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnViewDetails;
    }
}