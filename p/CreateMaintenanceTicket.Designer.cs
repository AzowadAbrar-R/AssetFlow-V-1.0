namespace p
{
    partial class CreateMaintenanceTicket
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
            this.CreateMaintenanceHeaderPanel = new System.Windows.Forms.Panel();
            this.lblCreateMaintenanceHeaderTitle = new System.Windows.Forms.Label();
            this.CreateMaintenanceContentPanel = new System.Windows.Forms.Panel();
            this.panelCreateMaintenanceCard = new System.Windows.Forms.Panel();
            this.lblMaintenanceInformationTitle = new System.Windows.Forms.Label();
            this.lblMaintenanceInformationDescription = new System.Windows.Forms.Label();
            this.lblAssetID = new System.Windows.Forms.Label();
            this.cmbAssetID = new System.Windows.Forms.ComboBox();
            this.lblEquipmentName = new System.Windows.Forms.Label();
            this.txtEquipmentName = new System.Windows.Forms.TextBox();
            this.lblEquipmentCategory = new System.Windows.Forms.Label();
            this.txtEquipmentCategory = new System.Windows.Forms.TextBox();
            this.lblEquipmentModel = new System.Windows.Forms.Label();
            this.txtEquipmentModel = new System.Windows.Forms.TextBox();
            this.lblProblemCategory = new System.Windows.Forms.Label();
            this.cmbProblemCategory = new System.Windows.Forms.ComboBox();
            this.lblAssignTechnician = new System.Windows.Forms.Label();
            this.cmbTechnician = new System.Windows.Forms.ComboBox();
            this.lblProblemDescription = new System.Windows.Forms.Label();
            this.txtProblemDescription = new System.Windows.Forms.TextBox();
            this.lblMaintenanceNote = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnCreateTicket = new System.Windows.Forms.Button();
            this.lblCreateMaintenanceDescription = new System.Windows.Forms.Label();
            this.CreateMaintenanceHeaderPanel.SuspendLayout();
            this.CreateMaintenanceContentPanel.SuspendLayout();
            this.panelCreateMaintenanceCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // CreateMaintenanceHeaderPanel
            // 
            this.CreateMaintenanceHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.CreateMaintenanceHeaderPanel.Controls.Add(this.lblCreateMaintenanceHeaderTitle);
            this.CreateMaintenanceHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.CreateMaintenanceHeaderPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CreateMaintenanceHeaderPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.CreateMaintenanceHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.CreateMaintenanceHeaderPanel.Name = "CreateMaintenanceHeaderPanel";
            this.CreateMaintenanceHeaderPanel.Size = new System.Drawing.Size(970, 58);
            this.CreateMaintenanceHeaderPanel.TabIndex = 0;
            // 
            // lblCreateMaintenanceHeaderTitle
            // 
            this.lblCreateMaintenanceHeaderTitle.AutoSize = true;
            this.lblCreateMaintenanceHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblCreateMaintenanceHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreateMaintenanceHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblCreateMaintenanceHeaderTitle.Location = new System.Drawing.Point(20, 12);
            this.lblCreateMaintenanceHeaderTitle.Name = "lblCreateMaintenanceHeaderTitle";
            this.lblCreateMaintenanceHeaderTitle.Size = new System.Drawing.Size(290, 30);
            this.lblCreateMaintenanceHeaderTitle.TabIndex = 0;
            this.lblCreateMaintenanceHeaderTitle.Text = "Create Maintenance Ticket";
            this.lblCreateMaintenanceHeaderTitle.UseMnemonic = false;
            // 
            // CreateMaintenanceContentPanel
            // 
            this.CreateMaintenanceContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.CreateMaintenanceContentPanel.Controls.Add(this.panelCreateMaintenanceCard);
            this.CreateMaintenanceContentPanel.Controls.Add(this.lblCreateMaintenanceDescription);
            this.CreateMaintenanceContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CreateMaintenanceContentPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CreateMaintenanceContentPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.CreateMaintenanceContentPanel.Location = new System.Drawing.Point(0, 58);
            this.CreateMaintenanceContentPanel.Name = "CreateMaintenanceContentPanel";
            this.CreateMaintenanceContentPanel.Size = new System.Drawing.Size(970, 528);
            this.CreateMaintenanceContentPanel.TabIndex = 1;
            // 
            // panelCreateMaintenanceCard
            // 
            this.panelCreateMaintenanceCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelCreateMaintenanceCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.panelCreateMaintenanceCard.Controls.Add(this.lblMaintenanceInformationTitle);
            this.panelCreateMaintenanceCard.Controls.Add(this.lblMaintenanceInformationDescription);
            this.panelCreateMaintenanceCard.Controls.Add(this.lblAssetID);
            this.panelCreateMaintenanceCard.Controls.Add(this.cmbAssetID);
            this.panelCreateMaintenanceCard.Controls.Add(this.lblEquipmentName);
            this.panelCreateMaintenanceCard.Controls.Add(this.txtEquipmentName);
            this.panelCreateMaintenanceCard.Controls.Add(this.lblEquipmentCategory);
            this.panelCreateMaintenanceCard.Controls.Add(this.txtEquipmentCategory);
            this.panelCreateMaintenanceCard.Controls.Add(this.lblEquipmentModel);
            this.panelCreateMaintenanceCard.Controls.Add(this.txtEquipmentModel);
            this.panelCreateMaintenanceCard.Controls.Add(this.lblProblemCategory);
            this.panelCreateMaintenanceCard.Controls.Add(this.cmbProblemCategory);
            this.panelCreateMaintenanceCard.Controls.Add(this.lblAssignTechnician);
            this.panelCreateMaintenanceCard.Controls.Add(this.cmbTechnician);
            this.panelCreateMaintenanceCard.Controls.Add(this.lblProblemDescription);
            this.panelCreateMaintenanceCard.Controls.Add(this.txtProblemDescription);
            this.panelCreateMaintenanceCard.Controls.Add(this.lblMaintenanceNote);
            this.panelCreateMaintenanceCard.Controls.Add(this.btnCancel);
            this.panelCreateMaintenanceCard.Controls.Add(this.btnCreateTicket);
            this.panelCreateMaintenanceCard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelCreateMaintenanceCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelCreateMaintenanceCard.Location = new System.Drawing.Point(18, 36);
            this.panelCreateMaintenanceCard.Name = "panelCreateMaintenanceCard";
            this.panelCreateMaintenanceCard.Size = new System.Drawing.Size(934, 474);
            this.panelCreateMaintenanceCard.TabIndex = 0;
            // 
            // lblMaintenanceInformationTitle
            // 
            this.lblMaintenanceInformationTitle.AutoSize = true;
            this.lblMaintenanceInformationTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblMaintenanceInformationTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaintenanceInformationTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblMaintenanceInformationTitle.Location = new System.Drawing.Point(22, 16);
            this.lblMaintenanceInformationTitle.Name = "lblMaintenanceInformationTitle";
            this.lblMaintenanceInformationTitle.Size = new System.Drawing.Size(287, 25);
            this.lblMaintenanceInformationTitle.TabIndex = 0;
            this.lblMaintenanceInformationTitle.Text = "Maintenance Ticket Information";
            this.lblMaintenanceInformationTitle.UseMnemonic = false;
            // 
            // lblMaintenanceInformationDescription
            // 
            this.lblMaintenanceInformationDescription.AutoSize = true;
            this.lblMaintenanceInformationDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblMaintenanceInformationDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaintenanceInformationDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblMaintenanceInformationDescription.Location = new System.Drawing.Point(22, 44);
            this.lblMaintenanceInformationDescription.Name = "lblMaintenanceInformationDescription";
            this.lblMaintenanceInformationDescription.Size = new System.Drawing.Size(360, 15);
            this.lblMaintenanceInformationDescription.TabIndex = 1;
            this.lblMaintenanceInformationDescription.Text = "Select damaged equipment and provide details about the problem.";
            this.lblMaintenanceInformationDescription.UseMnemonic = false;
            // 
            // lblAssetID
            // 
            this.lblAssetID.AutoSize = true;
            this.lblAssetID.BackColor = System.Drawing.Color.Transparent;
            this.lblAssetID.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAssetID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblAssetID.Location = new System.Drawing.Point(22, 80);
            this.lblAssetID.Name = "lblAssetID";
            this.lblAssetID.Size = new System.Drawing.Size(69, 17);
            this.lblAssetID.TabIndex = 2;
            this.lblAssetID.Text = "Asset ID *";
            this.lblAssetID.UseMnemonic = false;
            // 
            // cmbAssetID
            // 
            this.cmbAssetID.AccessibleName = "Asset ID, required";
            this.cmbAssetID.BackColor = System.Drawing.Color.White;
            this.cmbAssetID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAssetID.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbAssetID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbAssetID.FormattingEnabled = true;
            this.cmbAssetID.Items.AddRange(new object[] {
            "Select Asset ID"});
            this.cmbAssetID.Location = new System.Drawing.Point(22, 100);
            this.cmbAssetID.Name = "cmbAssetID";
            this.cmbAssetID.Size = new System.Drawing.Size(430, 25);
            this.cmbAssetID.TabIndex = 3;
            // 
            // lblEquipmentName
            // 
            this.lblEquipmentName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEquipmentName.AutoSize = true;
            this.lblEquipmentName.BackColor = System.Drawing.Color.Transparent;
            this.lblEquipmentName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEquipmentName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblEquipmentName.Location = new System.Drawing.Point(482, 80);
            this.lblEquipmentName.Name = "lblEquipmentName";
            this.lblEquipmentName.Size = new System.Drawing.Size(115, 17);
            this.lblEquipmentName.TabIndex = 4;
            this.lblEquipmentName.Text = "Equipment Name";
            this.lblEquipmentName.UseMnemonic = false;
            // 
            // txtEquipmentName
            // 
            this.txtEquipmentName.AccessibleName = "Equipment name, read only";
            this.txtEquipmentName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEquipmentName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(249)))));
            this.txtEquipmentName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEquipmentName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEquipmentName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.txtEquipmentName.Location = new System.Drawing.Point(482, 100);
            this.txtEquipmentName.Name = "txtEquipmentName";
            this.txtEquipmentName.ReadOnly = true;
            this.txtEquipmentName.Size = new System.Drawing.Size(430, 32);
            this.txtEquipmentName.TabIndex = 5;
            this.txtEquipmentName.TabStop = false;
            // 
            // lblEquipmentCategory
            // 
            this.lblEquipmentCategory.AutoSize = true;
            this.lblEquipmentCategory.BackColor = System.Drawing.Color.Transparent;
            this.lblEquipmentCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEquipmentCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblEquipmentCategory.Location = new System.Drawing.Point(22, 146);
            this.lblEquipmentCategory.Name = "lblEquipmentCategory";
            this.lblEquipmentCategory.Size = new System.Drawing.Size(64, 17);
            this.lblEquipmentCategory.TabIndex = 6;
            this.lblEquipmentCategory.Text = "Category";
            this.lblEquipmentCategory.UseMnemonic = false;
            // 
            // txtEquipmentCategory
            // 
            this.txtEquipmentCategory.AccessibleName = "Equipment category, read only";
            this.txtEquipmentCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(249)))));
            this.txtEquipmentCategory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEquipmentCategory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEquipmentCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.txtEquipmentCategory.Location = new System.Drawing.Point(22, 166);
            this.txtEquipmentCategory.Name = "txtEquipmentCategory";
            this.txtEquipmentCategory.ReadOnly = true;
            this.txtEquipmentCategory.Size = new System.Drawing.Size(430, 32);
            this.txtEquipmentCategory.TabIndex = 7;
            this.txtEquipmentCategory.TabStop = false;
            // 
            // lblEquipmentModel
            // 
            this.lblEquipmentModel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEquipmentModel.AutoSize = true;
            this.lblEquipmentModel.BackColor = System.Drawing.Color.Transparent;
            this.lblEquipmentModel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEquipmentModel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblEquipmentModel.Location = new System.Drawing.Point(482, 146);
            this.lblEquipmentModel.Name = "lblEquipmentModel";
            this.lblEquipmentModel.Size = new System.Drawing.Size(47, 17);
            this.lblEquipmentModel.TabIndex = 8;
            this.lblEquipmentModel.Text = "Model";
            this.lblEquipmentModel.UseMnemonic = false;
            // 
            // txtEquipmentModel
            // 
            this.txtEquipmentModel.AccessibleName = "Equipment model, read only";
            this.txtEquipmentModel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEquipmentModel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(249)))));
            this.txtEquipmentModel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEquipmentModel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEquipmentModel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.txtEquipmentModel.Location = new System.Drawing.Point(482, 166);
            this.txtEquipmentModel.Name = "txtEquipmentModel";
            this.txtEquipmentModel.ReadOnly = true;
            this.txtEquipmentModel.Size = new System.Drawing.Size(430, 32);
            this.txtEquipmentModel.TabIndex = 9;
            this.txtEquipmentModel.TabStop = false;
            // 
            // lblProblemCategory
            // 
            this.lblProblemCategory.AutoSize = true;
            this.lblProblemCategory.BackColor = System.Drawing.Color.Transparent;
            this.lblProblemCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProblemCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblProblemCategory.Location = new System.Drawing.Point(22, 212);
            this.lblProblemCategory.Name = "lblProblemCategory";
            this.lblProblemCategory.Size = new System.Drawing.Size(130, 17);
            this.lblProblemCategory.TabIndex = 10;
            this.lblProblemCategory.Text = "Problem Category *";
            this.lblProblemCategory.UseMnemonic = false;
            // 
            // cmbProblemCategory
            // 
            this.cmbProblemCategory.AccessibleName = "Problem category, required";
            this.cmbProblemCategory.BackColor = System.Drawing.Color.White;
            this.cmbProblemCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProblemCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbProblemCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbProblemCategory.FormattingEnabled = true;
            this.cmbProblemCategory.Items.AddRange(new object[] {
            "Select Problem Category",
            "Physical Damage",
            "Power Issue",
            "Display Issue",
            "Hardware Problem",
            "Connection Issue",
            "Other"});
            this.cmbProblemCategory.Location = new System.Drawing.Point(22, 232);
            this.cmbProblemCategory.Name = "cmbProblemCategory";
            this.cmbProblemCategory.Size = new System.Drawing.Size(430, 25);
            this.cmbProblemCategory.TabIndex = 11;
            // 
            // lblAssignTechnician
            // 
            this.lblAssignTechnician.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAssignTechnician.AutoSize = true;
            this.lblAssignTechnician.BackColor = System.Drawing.Color.Transparent;
            this.lblAssignTechnician.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAssignTechnician.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblAssignTechnician.Location = new System.Drawing.Point(482, 212);
            this.lblAssignTechnician.Name = "lblAssignTechnician";
            this.lblAssignTechnician.Size = new System.Drawing.Size(128, 17);
            this.lblAssignTechnician.TabIndex = 12;
            this.lblAssignTechnician.Text = "Assign Technician *";
            this.lblAssignTechnician.UseMnemonic = false;
            // 
            // cmbTechnician
            // 
            this.cmbTechnician.AccessibleName = "Choose a technician or Assign Later";
            this.cmbTechnician.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbTechnician.BackColor = System.Drawing.Color.White;
            this.cmbTechnician.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTechnician.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTechnician.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbTechnician.FormattingEnabled = true;
            this.cmbTechnician.Items.AddRange(new object[] {
            "Select Technician",
            "Assign Later",
            "Maintenance Technician 1",
            "Maintenance Technician 2",
            "Maintenance Technician 3"});
            this.cmbTechnician.Location = new System.Drawing.Point(482, 232);
            this.cmbTechnician.Name = "cmbTechnician";
            this.cmbTechnician.Size = new System.Drawing.Size(430, 25);
            this.cmbTechnician.TabIndex = 13;
            // 
            // lblProblemDescription
            // 
            this.lblProblemDescription.AutoSize = true;
            this.lblProblemDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblProblemDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProblemDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblProblemDescription.Location = new System.Drawing.Point(22, 278);
            this.lblProblemDescription.Name = "lblProblemDescription";
            this.lblProblemDescription.Size = new System.Drawing.Size(145, 17);
            this.lblProblemDescription.TabIndex = 14;
            this.lblProblemDescription.Text = "Problem Description *";
            this.lblProblemDescription.UseMnemonic = false;
            // 
            // txtProblemDescription
            // 
            this.txtProblemDescription.AcceptsReturn = true;
            this.txtProblemDescription.AccessibleName = "Problem description, required";
            this.txtProblemDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProblemDescription.BackColor = System.Drawing.Color.White;
            this.txtProblemDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProblemDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProblemDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtProblemDescription.Location = new System.Drawing.Point(22, 298);
            this.txtProblemDescription.MaxLength = 1000;
            this.txtProblemDescription.Multiline = true;
            this.txtProblemDescription.Name = "txtProblemDescription";
            this.txtProblemDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtProblemDescription.Size = new System.Drawing.Size(890, 72);
            this.txtProblemDescription.TabIndex = 15;
            // 
            // lblMaintenanceNote
            // 
            this.lblMaintenanceNote.AutoSize = true;
            this.lblMaintenanceNote.BackColor = System.Drawing.Color.Transparent;
            this.lblMaintenanceNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaintenanceNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblMaintenanceNote.Location = new System.Drawing.Point(22, 382);
            this.lblMaintenanceNote.Name = "lblMaintenanceNote";
            this.lblMaintenanceNote.Size = new System.Drawing.Size(425, 15);
            this.lblMaintenanceNote.TabIndex = 16;
            this.lblMaintenanceNote.Text = "The selected equipment will be marked Under Maintenance after ticket creation.";
            this.lblMaintenanceNote.UseMnemonic = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.btnCancel.CausesValidation = false;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(65)))), ((int)(((byte)(72)))));
            this.btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(83)))), ((int)(((byte)(92)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(22, 412);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(145, 36);
            this.btnCancel.TabIndex = 17;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnCreateTicket
            // 
            this.btnCreateTicket.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCreateTicket.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.btnCreateTicket.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateTicket.FlatAppearance.BorderSize = 0;
            this.btnCreateTicket.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.btnCreateTicket.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(91)))), ((int)(((byte)(40)))));
            this.btnCreateTicket.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateTicket.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateTicket.ForeColor = System.Drawing.Color.White;
            this.btnCreateTicket.Location = new System.Drawing.Point(740, 412);
            this.btnCreateTicket.Name = "btnCreateTicket";
            this.btnCreateTicket.Size = new System.Drawing.Size(172, 36);
            this.btnCreateTicket.TabIndex = 18;
            this.btnCreateTicket.Text = "Create Ticket";
            this.btnCreateTicket.UseVisualStyleBackColor = false;
            // 
            // lblCreateMaintenanceDescription
            // 
            this.lblCreateMaintenanceDescription.AutoSize = true;
            this.lblCreateMaintenanceDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblCreateMaintenanceDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreateMaintenanceDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblCreateMaintenanceDescription.Location = new System.Drawing.Point(18, 10);
            this.lblCreateMaintenanceDescription.Name = "lblCreateMaintenanceDescription";
            this.lblCreateMaintenanceDescription.Size = new System.Drawing.Size(376, 15);
            this.lblCreateMaintenanceDescription.TabIndex = 1;
            this.lblCreateMaintenanceDescription.Text = "Create a repair ticket and assign a technician for damaged equipment.";
            this.lblCreateMaintenanceDescription.UseMnemonic = false;
            // 
            // CreateMaintenanceTicket
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(970, 586);
            this.Controls.Add(this.CreateMaintenanceContentPanel);
            this.Controls.Add(this.CreateMaintenanceHeaderPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CreateMaintenanceTicket";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetFlow — Create Maintenance Ticket";
            this.CreateMaintenanceHeaderPanel.ResumeLayout(false);
            this.CreateMaintenanceHeaderPanel.PerformLayout();
            this.CreateMaintenanceContentPanel.ResumeLayout(false);
            this.CreateMaintenanceContentPanel.PerformLayout();
            this.panelCreateMaintenanceCard.ResumeLayout(false);
            this.panelCreateMaintenanceCard.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel CreateMaintenanceHeaderPanel;
        private System.Windows.Forms.Panel CreateMaintenanceContentPanel;
        private System.Windows.Forms.Panel panelCreateMaintenanceCard;
        private System.Windows.Forms.Label lblCreateMaintenanceHeaderTitle;
        private System.Windows.Forms.Label lblCreateMaintenanceDescription;
        private System.Windows.Forms.Label lblMaintenanceInformationTitle;
        private System.Windows.Forms.Label lblMaintenanceInformationDescription;
        private System.Windows.Forms.Label lblAssetID;
        private System.Windows.Forms.ComboBox cmbAssetID;
        private System.Windows.Forms.Label lblEquipmentName;
        private System.Windows.Forms.TextBox txtEquipmentName;
        private System.Windows.Forms.Label lblEquipmentCategory;
        private System.Windows.Forms.TextBox txtEquipmentCategory;
        private System.Windows.Forms.Label lblEquipmentModel;
        private System.Windows.Forms.TextBox txtEquipmentModel;
        private System.Windows.Forms.Label lblProblemCategory;
        private System.Windows.Forms.ComboBox cmbProblemCategory;
        private System.Windows.Forms.Label lblAssignTechnician;
        private System.Windows.Forms.ComboBox cmbTechnician;
        private System.Windows.Forms.Label lblProblemDescription;
        private System.Windows.Forms.TextBox txtProblemDescription;
        private System.Windows.Forms.Label lblMaintenanceNote;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnCreateTicket;
    }
}




