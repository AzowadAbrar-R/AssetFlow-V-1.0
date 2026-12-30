namespace p
{
    partial class EditEquipment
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
            this.EditEquipmentHeaderPanel = new System.Windows.Forms.Panel();
            this.lblEditEquipmentHeaderTitle = new System.Windows.Forms.Label();
            this.EditEquipmentContentPanel = new System.Windows.Forms.Panel();
            this.panelEditEquipmentCard = new System.Windows.Forms.Panel();
            this.lblEditInformationTitle = new System.Windows.Forms.Label();
            this.lblEditInformationDescription = new System.Windows.Forms.Label();
            this.lblAssetID = new System.Windows.Forms.Label();
            this.txtAssetID = new System.Windows.Forms.TextBox();
            this.lblCurrentStatus = new System.Windows.Forms.Label();
            this.txtCurrentStatus = new System.Windows.Forms.TextBox();
            this.lblEquipmentName = new System.Windows.Forms.Label();
            this.txtEquipmentName = new System.Windows.Forms.TextBox();
            this.lblEquipmentCategory = new System.Windows.Forms.Label();
            this.cmbEquipmentCategory = new System.Windows.Forms.ComboBox();
            this.lblEquipmentModel = new System.Windows.Forms.Label();
            this.txtEquipmentModel = new System.Windows.Forms.TextBox();
            this.lblEquipmentLocation = new System.Windows.Forms.Label();
            this.txtEquipmentLocation = new System.Windows.Forms.TextBox();
            this.lblEquipmentDescription = new System.Windows.Forms.Label();
            this.txtEquipmentDescription = new System.Windows.Forms.TextBox();
            this.lblEditEquipmentNote = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSaveChanges = new System.Windows.Forms.Button();
            this.lblEditEquipmentDescription = new System.Windows.Forms.Label();
            this.EditEquipmentHeaderPanel.SuspendLayout();
            this.EditEquipmentContentPanel.SuspendLayout();
            this.panelEditEquipmentCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // EditEquipmentHeaderPanel
            // 
            this.EditEquipmentHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.EditEquipmentHeaderPanel.Controls.Add(this.lblEditEquipmentHeaderTitle);
            this.EditEquipmentHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.EditEquipmentHeaderPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EditEquipmentHeaderPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.EditEquipmentHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.EditEquipmentHeaderPanel.Name = "EditEquipmentHeaderPanel";
            this.EditEquipmentHeaderPanel.Size = new System.Drawing.Size(970, 58);
            this.EditEquipmentHeaderPanel.TabIndex = 0;
            // 
            // lblEditEquipmentHeaderTitle
            // 
            this.lblEditEquipmentHeaderTitle.AutoSize = true;
            this.lblEditEquipmentHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblEditEquipmentHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEditEquipmentHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblEditEquipmentHeaderTitle.Location = new System.Drawing.Point(20, 12);
            this.lblEditEquipmentHeaderTitle.Name = "lblEditEquipmentHeaderTitle";
            this.lblEditEquipmentHeaderTitle.Size = new System.Drawing.Size(173, 30);
            this.lblEditEquipmentHeaderTitle.TabIndex = 0;
            this.lblEditEquipmentHeaderTitle.Text = "Edit Equipment";
            this.lblEditEquipmentHeaderTitle.UseMnemonic = false;
            this.lblEditEquipmentHeaderTitle.Click += new System.EventHandler(this.lblEditEquipmentHeaderTitle_Click);
            // 
            // EditEquipmentContentPanel
            // 
            this.EditEquipmentContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.EditEquipmentContentPanel.Controls.Add(this.panelEditEquipmentCard);
            this.EditEquipmentContentPanel.Controls.Add(this.lblEditEquipmentDescription);
            this.EditEquipmentContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.EditEquipmentContentPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EditEquipmentContentPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.EditEquipmentContentPanel.Location = new System.Drawing.Point(0, 58);
            this.EditEquipmentContentPanel.Name = "EditEquipmentContentPanel";
            this.EditEquipmentContentPanel.Size = new System.Drawing.Size(970, 528);
            this.EditEquipmentContentPanel.TabIndex = 1;
            // 
            // panelEditEquipmentCard
            // 
            this.panelEditEquipmentCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelEditEquipmentCard.BackColor = System.Drawing.Color.White;
            this.panelEditEquipmentCard.Controls.Add(this.lblEditInformationTitle);
            this.panelEditEquipmentCard.Controls.Add(this.lblEditInformationDescription);
            this.panelEditEquipmentCard.Controls.Add(this.lblAssetID);
            this.panelEditEquipmentCard.Controls.Add(this.txtAssetID);
            this.panelEditEquipmentCard.Controls.Add(this.lblCurrentStatus);
            this.panelEditEquipmentCard.Controls.Add(this.txtCurrentStatus);
            this.panelEditEquipmentCard.Controls.Add(this.lblEquipmentName);
            this.panelEditEquipmentCard.Controls.Add(this.txtEquipmentName);
            this.panelEditEquipmentCard.Controls.Add(this.lblEquipmentCategory);
            this.panelEditEquipmentCard.Controls.Add(this.cmbEquipmentCategory);
            this.panelEditEquipmentCard.Controls.Add(this.lblEquipmentModel);
            this.panelEditEquipmentCard.Controls.Add(this.txtEquipmentModel);
            this.panelEditEquipmentCard.Controls.Add(this.lblEquipmentLocation);
            this.panelEditEquipmentCard.Controls.Add(this.txtEquipmentLocation);
            this.panelEditEquipmentCard.Controls.Add(this.lblEquipmentDescription);
            this.panelEditEquipmentCard.Controls.Add(this.txtEquipmentDescription);
            this.panelEditEquipmentCard.Controls.Add(this.lblEditEquipmentNote);
            this.panelEditEquipmentCard.Controls.Add(this.btnCancel);
            this.panelEditEquipmentCard.Controls.Add(this.btnSaveChanges);
            this.panelEditEquipmentCard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelEditEquipmentCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelEditEquipmentCard.Location = new System.Drawing.Point(18, 36);
            this.panelEditEquipmentCard.Name = "panelEditEquipmentCard";
            this.panelEditEquipmentCard.Size = new System.Drawing.Size(934, 474);
            this.panelEditEquipmentCard.TabIndex = 0;
            // 
            // lblEditInformationTitle
            // 
            this.lblEditInformationTitle.AutoSize = true;
            this.lblEditInformationTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblEditInformationTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEditInformationTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblEditInformationTitle.Location = new System.Drawing.Point(22, 16);
            this.lblEditInformationTitle.Name = "lblEditInformationTitle";
            this.lblEditInformationTitle.Size = new System.Drawing.Size(249, 25);
            this.lblEditInformationTitle.TabIndex = 0;
            this.lblEditInformationTitle.Text = "Edit Equipment Information";
            this.lblEditInformationTitle.UseMnemonic = false;
            // 
            // lblEditInformationDescription
            // 
            this.lblEditInformationDescription.AutoSize = true;
            this.lblEditInformationDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblEditInformationDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEditInformationDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblEditInformationDescription.Location = new System.Drawing.Point(22, 44);
            this.lblEditInformationDescription.Name = "lblEditInformationDescription";
            this.lblEditInformationDescription.Size = new System.Drawing.Size(247, 15);
            this.lblEditInformationDescription.TabIndex = 1;
            this.lblEditInformationDescription.Text = "Modify the selected equipment details below.";
            this.lblEditInformationDescription.UseMnemonic = false;
            // 
            // lblAssetID
            // 
            this.lblAssetID.AutoSize = true;
            this.lblAssetID.BackColor = System.Drawing.Color.Transparent;
            this.lblAssetID.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAssetID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblAssetID.Location = new System.Drawing.Point(22, 82);
            this.lblAssetID.Name = "lblAssetID";
            this.lblAssetID.Size = new System.Drawing.Size(136, 17);
            this.lblAssetID.TabIndex = 2;
            this.lblAssetID.Text = "Asset ID (Read Only)";
            this.lblAssetID.UseMnemonic = false;
            // 
            // txtAssetID
            // 
            this.txtAssetID.AccessibleName = "Asset ID, read only";
            this.txtAssetID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(249)))));
            this.txtAssetID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAssetID.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAssetID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.txtAssetID.Location = new System.Drawing.Point(22, 102);
            this.txtAssetID.Name = "txtAssetID";
            this.txtAssetID.ReadOnly = true;
            this.txtAssetID.Size = new System.Drawing.Size(430, 25);
            this.txtAssetID.TabIndex = 3;
            this.txtAssetID.TabStop = false;
            // 
            // lblCurrentStatus
            // 
            this.lblCurrentStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCurrentStatus.AutoSize = true;
            this.lblCurrentStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblCurrentStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblCurrentStatus.Location = new System.Drawing.Point(482, 82);
            this.lblCurrentStatus.Name = "lblCurrentStatus";
            this.lblCurrentStatus.Size = new System.Drawing.Size(173, 17);
            this.lblCurrentStatus.TabIndex = 4;
            this.lblCurrentStatus.Text = "Current Status (Read Only)";
            this.lblCurrentStatus.UseMnemonic = false;
            // 
            // txtCurrentStatus
            // 
            this.txtCurrentStatus.AccessibleName = "Current Status, read only";
            this.txtCurrentStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCurrentStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(249)))));
            this.txtCurrentStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCurrentStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCurrentStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.txtCurrentStatus.Location = new System.Drawing.Point(482, 102);
            this.txtCurrentStatus.Name = "txtCurrentStatus";
            this.txtCurrentStatus.ReadOnly = true;
            this.txtCurrentStatus.Size = new System.Drawing.Size(430, 25);
            this.txtCurrentStatus.TabIndex = 5;
            this.txtCurrentStatus.TabStop = false;
            // 
            // lblEquipmentName
            // 
            this.lblEquipmentName.AutoSize = true;
            this.lblEquipmentName.BackColor = System.Drawing.Color.Transparent;
            this.lblEquipmentName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEquipmentName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblEquipmentName.Location = new System.Drawing.Point(22, 154);
            this.lblEquipmentName.Name = "lblEquipmentName";
            this.lblEquipmentName.Size = new System.Drawing.Size(125, 17);
            this.lblEquipmentName.TabIndex = 6;
            this.lblEquipmentName.Text = "Equipment Name *";
            this.lblEquipmentName.UseMnemonic = false;
            // 
            // txtEquipmentName
            // 
            this.txtEquipmentName.AccessibleName = "Equipment name, required";
            this.txtEquipmentName.BackColor = System.Drawing.Color.White;
            this.txtEquipmentName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEquipmentName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEquipmentName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtEquipmentName.Location = new System.Drawing.Point(22, 174);
            this.txtEquipmentName.MaxLength = 100;
            this.txtEquipmentName.Name = "txtEquipmentName";
            this.txtEquipmentName.Size = new System.Drawing.Size(430, 25);
            this.txtEquipmentName.TabIndex = 7;
            // 
            // lblEquipmentCategory
            // 
            this.lblEquipmentCategory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEquipmentCategory.AutoSize = true;
            this.lblEquipmentCategory.BackColor = System.Drawing.Color.Transparent;
            this.lblEquipmentCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEquipmentCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblEquipmentCategory.Location = new System.Drawing.Point(482, 154);
            this.lblEquipmentCategory.Name = "lblEquipmentCategory";
            this.lblEquipmentCategory.Size = new System.Drawing.Size(74, 17);
            this.lblEquipmentCategory.TabIndex = 8;
            this.lblEquipmentCategory.Text = "Category *";
            this.lblEquipmentCategory.UseMnemonic = false;
            // 
            // cmbEquipmentCategory
            // 
            this.cmbEquipmentCategory.AccessibleName = "Equipment category, required";
            this.cmbEquipmentCategory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbEquipmentCategory.BackColor = System.Drawing.Color.White;
            this.cmbEquipmentCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEquipmentCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEquipmentCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbEquipmentCategory.FormattingEnabled = true;
            this.cmbEquipmentCategory.Items.AddRange(new object[] {
            "Computer",
            "Electronics",
            "Laboratory Equipment",
            "Audio / Video",
            "Other"});
            this.cmbEquipmentCategory.Location = new System.Drawing.Point(482, 174);
            this.cmbEquipmentCategory.Name = "cmbEquipmentCategory";
            this.cmbEquipmentCategory.Size = new System.Drawing.Size(430, 25);
            this.cmbEquipmentCategory.TabIndex = 9;
            // 
            // lblEquipmentModel
            // 
            this.lblEquipmentModel.AutoSize = true;
            this.lblEquipmentModel.BackColor = System.Drawing.Color.Transparent;
            this.lblEquipmentModel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEquipmentModel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblEquipmentModel.Location = new System.Drawing.Point(22, 226);
            this.lblEquipmentModel.Name = "lblEquipmentModel";
            this.lblEquipmentModel.Size = new System.Drawing.Size(57, 17);
            this.lblEquipmentModel.TabIndex = 10;
            this.lblEquipmentModel.Text = "Model *";
            this.lblEquipmentModel.UseMnemonic = false;
            // 
            // txtEquipmentModel
            // 
            this.txtEquipmentModel.AccessibleName = "Model, required";
            this.txtEquipmentModel.BackColor = System.Drawing.Color.White;
            this.txtEquipmentModel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEquipmentModel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEquipmentModel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtEquipmentModel.Location = new System.Drawing.Point(22, 246);
            this.txtEquipmentModel.MaxLength = 100;
            this.txtEquipmentModel.Name = "txtEquipmentModel";
            this.txtEquipmentModel.Size = new System.Drawing.Size(430, 25);
            this.txtEquipmentModel.TabIndex = 11;
            // 
            // lblEquipmentLocation
            // 
            this.lblEquipmentLocation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEquipmentLocation.AutoSize = true;
            this.lblEquipmentLocation.BackColor = System.Drawing.Color.Transparent;
            this.lblEquipmentLocation.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEquipmentLocation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblEquipmentLocation.Location = new System.Drawing.Point(482, 226);
            this.lblEquipmentLocation.Name = "lblEquipmentLocation";
            this.lblEquipmentLocation.Size = new System.Drawing.Size(71, 17);
            this.lblEquipmentLocation.TabIndex = 12;
            this.lblEquipmentLocation.Text = "Location *";
            this.lblEquipmentLocation.UseMnemonic = false;
            // 
            // txtEquipmentLocation
            // 
            this.txtEquipmentLocation.AccessibleName = "Location, required";
            this.txtEquipmentLocation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEquipmentLocation.BackColor = System.Drawing.Color.White;
            this.txtEquipmentLocation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEquipmentLocation.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEquipmentLocation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtEquipmentLocation.Location = new System.Drawing.Point(482, 246);
            this.txtEquipmentLocation.MaxLength = 150;
            this.txtEquipmentLocation.Name = "txtEquipmentLocation";
            this.txtEquipmentLocation.Size = new System.Drawing.Size(430, 25);
            this.txtEquipmentLocation.TabIndex = 13;
            // 
            // lblEquipmentDescription
            // 
            this.lblEquipmentDescription.AutoSize = true;
            this.lblEquipmentDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblEquipmentDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEquipmentDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblEquipmentDescription.Location = new System.Drawing.Point(22, 296);
            this.lblEquipmentDescription.Name = "lblEquipmentDescription";
            this.lblEquipmentDescription.Size = new System.Drawing.Size(150, 17);
            this.lblEquipmentDescription.TabIndex = 14;
            this.lblEquipmentDescription.Text = "Equipment Description";
            this.lblEquipmentDescription.UseMnemonic = false;
            // 
            // txtEquipmentDescription
            // 
            this.txtEquipmentDescription.AcceptsReturn = true;
            this.txtEquipmentDescription.AccessibleName = "Equipment description, optional";
            this.txtEquipmentDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEquipmentDescription.BackColor = System.Drawing.Color.White;
            this.txtEquipmentDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEquipmentDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEquipmentDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtEquipmentDescription.Location = new System.Drawing.Point(22, 316);
            this.txtEquipmentDescription.MaxLength = 500;
            this.txtEquipmentDescription.Multiline = true;
            this.txtEquipmentDescription.Name = "txtEquipmentDescription";
            this.txtEquipmentDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtEquipmentDescription.Size = new System.Drawing.Size(890, 72);
            this.txtEquipmentDescription.TabIndex = 15;
            // 
            // lblEditEquipmentNote
            // 
            this.lblEditEquipmentNote.AutoSize = true;
            this.lblEditEquipmentNote.BackColor = System.Drawing.Color.Transparent;
            this.lblEditEquipmentNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEditEquipmentNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblEditEquipmentNote.Location = new System.Drawing.Point(22, 401);
            this.lblEditEquipmentNote.Name = "lblEditEquipmentNote";
            this.lblEditEquipmentNote.Size = new System.Drawing.Size(353, 15);
            this.lblEditEquipmentNote.TabIndex = 16;
            this.lblEditEquipmentNote.Text = "Asset ID and Equipment Status cannot be modified from this form.";
            this.lblEditEquipmentNote.UseMnemonic = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.btnCancel.CausesValidation = false;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(65)))), ((int)(((byte)(72)))));
            this.btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(83)))), ((int)(((byte)(92)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(22, 426);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(145, 36);
            this.btnCancel.TabIndex = 17;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSaveChanges
            // 
            this.btnSaveChanges.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveChanges.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(69)))));
            this.btnSaveChanges.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveChanges.FlatAppearance.BorderSize = 0;
            this.btnSaveChanges.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(66)))), ((int)(((byte)(42)))));
            this.btnSaveChanges.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(85)))), ((int)(((byte)(54)))));
            this.btnSaveChanges.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveChanges.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveChanges.ForeColor = System.Drawing.Color.White;
            this.btnSaveChanges.Location = new System.Drawing.Point(740, 426);
            this.btnSaveChanges.Name = "btnSaveChanges";
            this.btnSaveChanges.Size = new System.Drawing.Size(172, 36);
            this.btnSaveChanges.TabIndex = 18;
            this.btnSaveChanges.Text = "Save Changes";
            this.btnSaveChanges.UseVisualStyleBackColor = false;
            // 
            // lblEditEquipmentDescription
            // 
            this.lblEditEquipmentDescription.AutoSize = true;
            this.lblEditEquipmentDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblEditEquipmentDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEditEquipmentDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblEditEquipmentDescription.Location = new System.Drawing.Point(18, 10);
            this.lblEditEquipmentDescription.Name = "lblEditEquipmentDescription";
            this.lblEditEquipmentDescription.Size = new System.Drawing.Size(288, 15);
            this.lblEditEquipmentDescription.TabIndex = 1;
            this.lblEditEquipmentDescription.Text = "Update equipment information and inventory details.";
            this.lblEditEquipmentDescription.UseMnemonic = false;
            // 
            // EditEquipment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.ClientSize = new System.Drawing.Size(970, 586);
            this.Controls.Add(this.EditEquipmentContentPanel);
            this.Controls.Add(this.EditEquipmentHeaderPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EditEquipment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetFlow — Edit Equipment";
            this.EditEquipmentHeaderPanel.ResumeLayout(false);
            this.EditEquipmentHeaderPanel.PerformLayout();
            this.EditEquipmentContentPanel.ResumeLayout(false);
            this.EditEquipmentContentPanel.PerformLayout();
            this.panelEditEquipmentCard.ResumeLayout(false);
            this.panelEditEquipmentCard.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel EditEquipmentHeaderPanel;
        private System.Windows.Forms.Panel EditEquipmentContentPanel;
        private System.Windows.Forms.Panel panelEditEquipmentCard;
        private System.Windows.Forms.Label lblEditEquipmentHeaderTitle;
        private System.Windows.Forms.Label lblEditEquipmentDescription;
        private System.Windows.Forms.Label lblEditInformationTitle;
        private System.Windows.Forms.Label lblEditInformationDescription;
        private System.Windows.Forms.Label lblAssetID;
        private System.Windows.Forms.TextBox txtAssetID;
        private System.Windows.Forms.Label lblCurrentStatus;
        private System.Windows.Forms.TextBox txtCurrentStatus;
        private System.Windows.Forms.Label lblEquipmentName;
        private System.Windows.Forms.TextBox txtEquipmentName;
        private System.Windows.Forms.Label lblEquipmentCategory;
        private System.Windows.Forms.ComboBox cmbEquipmentCategory;
        private System.Windows.Forms.Label lblEquipmentModel;
        private System.Windows.Forms.TextBox txtEquipmentModel;
        private System.Windows.Forms.Label lblEquipmentLocation;
        private System.Windows.Forms.TextBox txtEquipmentLocation;
        private System.Windows.Forms.Label lblEquipmentDescription;
        private System.Windows.Forms.TextBox txtEquipmentDescription;
        private System.Windows.Forms.Label lblEditEquipmentNote;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSaveChanges;
    }
}



