namespace p
{
    partial class AddEquipment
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
            this.pnlAddEquipmentHeader = new System.Windows.Forms.Panel();
            this.lblAddEquipmentHeaderTitle = new System.Windows.Forms.Label();
            this.AddEquipmentContentPanel = new System.Windows.Forms.Panel();
            this.panelAddEquipmentCard = new System.Windows.Forms.Panel();
            this.lblEquipmentInformationTitle = new System.Windows.Forms.Label();
            this.lblEquipmentInformationDescription = new System.Windows.Forms.Label();
            this.lblEquipmentName = new System.Windows.Forms.Label();
            this.txtEquipmentName = new System.Windows.Forms.TextBox();
            this.lblEquipmentCategory = new System.Windows.Forms.Label();
            this.cmbEquipmentCategory = new System.Windows.Forms.ComboBox();
            this.lblEquipmentModel = new System.Windows.Forms.Label();
            this.txtEquipmentModel = new System.Windows.Forms.TextBox();
            this.lblEquipmentQuantity = new System.Windows.Forms.Label();
            this.numEquipmentQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblEquipmentLocation = new System.Windows.Forms.Label();
            this.txtEquipmentLocation = new System.Windows.Forms.TextBox();
            this.lblEquipmentDescription = new System.Windows.Forms.Label();
            this.txtEquipmentDescription = new System.Windows.Forms.TextBox();
            this.lblAssetIDNote = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSaveEquipment = new System.Windows.Forms.Button();
            this.lblAddEquipmentDescription = new System.Windows.Forms.Label();
            this.pnlAddEquipmentHeader.SuspendLayout();
            this.AddEquipmentContentPanel.SuspendLayout();
            this.panelAddEquipmentCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numEquipmentQuantity)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlAddEquipmentHeader
            // 
            this.pnlAddEquipmentHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.pnlAddEquipmentHeader.Controls.Add(this.lblAddEquipmentHeaderTitle);
            this.pnlAddEquipmentHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAddEquipmentHeader.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlAddEquipmentHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.pnlAddEquipmentHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlAddEquipmentHeader.Name = "pnlAddEquipmentHeader";
            this.pnlAddEquipmentHeader.Size = new System.Drawing.Size(970, 58);
            this.pnlAddEquipmentHeader.TabIndex = 0;
            // 
            // lblAddEquipmentHeaderTitle
            // 
            this.lblAddEquipmentHeaderTitle.AutoSize = true;
            this.lblAddEquipmentHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblAddEquipmentHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddEquipmentHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblAddEquipmentHeaderTitle.Location = new System.Drawing.Point(20, 12);
            this.lblAddEquipmentHeaderTitle.Name = "lblAddEquipmentHeaderTitle";
            this.lblAddEquipmentHeaderTitle.Size = new System.Drawing.Size(228, 30);
            this.lblAddEquipmentHeaderTitle.TabIndex = 0;
            this.lblAddEquipmentHeaderTitle.Text = "Add New Equipment";
            this.lblAddEquipmentHeaderTitle.UseMnemonic = false;
            // 
            // AddEquipmentContentPanel
            // 
            this.AddEquipmentContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.AddEquipmentContentPanel.Controls.Add(this.panelAddEquipmentCard);
            this.AddEquipmentContentPanel.Controls.Add(this.lblAddEquipmentDescription);
            this.AddEquipmentContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AddEquipmentContentPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddEquipmentContentPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.AddEquipmentContentPanel.Location = new System.Drawing.Point(0, 58);
            this.AddEquipmentContentPanel.Name = "AddEquipmentContentPanel";
            this.AddEquipmentContentPanel.Size = new System.Drawing.Size(970, 528);
            this.AddEquipmentContentPanel.TabIndex = 1;
            // 
            // panelAddEquipmentCard
            // 
            this.panelAddEquipmentCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelAddEquipmentCard.BackColor = System.Drawing.Color.White;
            this.panelAddEquipmentCard.Controls.Add(this.lblEquipmentInformationTitle);
            this.panelAddEquipmentCard.Controls.Add(this.lblEquipmentInformationDescription);
            this.panelAddEquipmentCard.Controls.Add(this.lblEquipmentName);
            this.panelAddEquipmentCard.Controls.Add(this.txtEquipmentName);
            this.panelAddEquipmentCard.Controls.Add(this.lblEquipmentCategory);
            this.panelAddEquipmentCard.Controls.Add(this.cmbEquipmentCategory);
            this.panelAddEquipmentCard.Controls.Add(this.lblEquipmentModel);
            this.panelAddEquipmentCard.Controls.Add(this.txtEquipmentModel);
            this.panelAddEquipmentCard.Controls.Add(this.lblEquipmentQuantity);
            this.panelAddEquipmentCard.Controls.Add(this.numEquipmentQuantity);
            this.panelAddEquipmentCard.Controls.Add(this.lblEquipmentLocation);
            this.panelAddEquipmentCard.Controls.Add(this.txtEquipmentLocation);
            this.panelAddEquipmentCard.Controls.Add(this.lblEquipmentDescription);
            this.panelAddEquipmentCard.Controls.Add(this.txtEquipmentDescription);
            this.panelAddEquipmentCard.Controls.Add(this.lblAssetIDNote);
            this.panelAddEquipmentCard.Controls.Add(this.btnCancel);
            this.panelAddEquipmentCard.Controls.Add(this.btnSaveEquipment);
            this.panelAddEquipmentCard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelAddEquipmentCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelAddEquipmentCard.Location = new System.Drawing.Point(18, 36);
            this.panelAddEquipmentCard.Name = "panelAddEquipmentCard";
            this.panelAddEquipmentCard.Size = new System.Drawing.Size(934, 474);
            this.panelAddEquipmentCard.TabIndex = 0;
            // 
            // lblEquipmentInformationTitle
            // 
            this.lblEquipmentInformationTitle.AutoSize = true;
            this.lblEquipmentInformationTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblEquipmentInformationTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEquipmentInformationTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblEquipmentInformationTitle.Location = new System.Drawing.Point(22, 16);
            this.lblEquipmentInformationTitle.Name = "lblEquipmentInformationTitle";
            this.lblEquipmentInformationTitle.Size = new System.Drawing.Size(211, 25);
            this.lblEquipmentInformationTitle.TabIndex = 0;
            this.lblEquipmentInformationTitle.Text = "Equipment Information";
            this.lblEquipmentInformationTitle.UseMnemonic = false;
            // 
            // lblEquipmentInformationDescription
            // 
            this.lblEquipmentInformationDescription.AutoSize = true;
            this.lblEquipmentInformationDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblEquipmentInformationDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEquipmentInformationDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblEquipmentInformationDescription.Location = new System.Drawing.Point(22, 44);
            this.lblEquipmentInformationDescription.Name = "lblEquipmentInformationDescription";
            this.lblEquipmentInformationDescription.Size = new System.Drawing.Size(290, 15);
            this.lblEquipmentInformationDescription.TabIndex = 1;
            this.lblEquipmentInformationDescription.Text = "Enter the equipment details to register it in AssetFlow.";
            this.lblEquipmentInformationDescription.UseMnemonic = false;
            // 
            // lblEquipmentName
            // 
            this.lblEquipmentName.AutoSize = true;
            this.lblEquipmentName.BackColor = System.Drawing.Color.Transparent;
            this.lblEquipmentName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEquipmentName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblEquipmentName.Location = new System.Drawing.Point(22, 82);
            this.lblEquipmentName.Name = "lblEquipmentName";
            this.lblEquipmentName.Size = new System.Drawing.Size(125, 17);
            this.lblEquipmentName.TabIndex = 2;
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
            this.txtEquipmentName.Location = new System.Drawing.Point(22, 102);
            this.txtEquipmentName.MaxLength = 100;
            this.txtEquipmentName.Name = "txtEquipmentName";
            this.txtEquipmentName.Size = new System.Drawing.Size(430, 25);
            this.txtEquipmentName.TabIndex = 3;
            // 
            // lblEquipmentCategory
            // 
            this.lblEquipmentCategory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEquipmentCategory.AutoSize = true;
            this.lblEquipmentCategory.BackColor = System.Drawing.Color.Transparent;
            this.lblEquipmentCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEquipmentCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblEquipmentCategory.Location = new System.Drawing.Point(482, 82);
            this.lblEquipmentCategory.Name = "lblEquipmentCategory";
            this.lblEquipmentCategory.Size = new System.Drawing.Size(74, 17);
            this.lblEquipmentCategory.TabIndex = 4;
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
            "Select Category",
            "Computer",
            "Electronics",
            "Laboratory Equipment",
            "Audio / Video",
            "Other"});
            this.cmbEquipmentCategory.Location = new System.Drawing.Point(482, 102);
            this.cmbEquipmentCategory.Name = "cmbEquipmentCategory";
            this.cmbEquipmentCategory.Size = new System.Drawing.Size(430, 25);
            this.cmbEquipmentCategory.TabIndex = 5;
            // 
            // lblEquipmentModel
            // 
            this.lblEquipmentModel.AutoSize = true;
            this.lblEquipmentModel.BackColor = System.Drawing.Color.Transparent;
            this.lblEquipmentModel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEquipmentModel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblEquipmentModel.Location = new System.Drawing.Point(22, 154);
            this.lblEquipmentModel.Name = "lblEquipmentModel";
            this.lblEquipmentModel.Size = new System.Drawing.Size(57, 17);
            this.lblEquipmentModel.TabIndex = 6;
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
            this.txtEquipmentModel.Location = new System.Drawing.Point(22, 174);
            this.txtEquipmentModel.MaxLength = 100;
            this.txtEquipmentModel.Name = "txtEquipmentModel";
            this.txtEquipmentModel.Size = new System.Drawing.Size(430, 25);
            this.txtEquipmentModel.TabIndex = 7;
            // 
            // lblEquipmentQuantity
            // 
            this.lblEquipmentQuantity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEquipmentQuantity.AutoSize = true;
            this.lblEquipmentQuantity.BackColor = System.Drawing.Color.Transparent;
            this.lblEquipmentQuantity.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEquipmentQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblEquipmentQuantity.Location = new System.Drawing.Point(482, 154);
            this.lblEquipmentQuantity.Name = "lblEquipmentQuantity";
            this.lblEquipmentQuantity.Size = new System.Drawing.Size(72, 17);
            this.lblEquipmentQuantity.TabIndex = 8;
            this.lblEquipmentQuantity.Text = "Quantity *";
            this.lblEquipmentQuantity.UseMnemonic = false;
            // 
            // numEquipmentQuantity
            // 
            this.numEquipmentQuantity.AccessibleName = "Quantity, required";
            this.numEquipmentQuantity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numEquipmentQuantity.BackColor = System.Drawing.Color.White;
            this.numEquipmentQuantity.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numEquipmentQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.numEquipmentQuantity.Location = new System.Drawing.Point(482, 174);
            this.numEquipmentQuantity.Maximum = new decimal(new int[] {
            999,
            0,
            0,
            0});
            this.numEquipmentQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numEquipmentQuantity.Name = "numEquipmentQuantity";
            this.numEquipmentQuantity.Size = new System.Drawing.Size(200, 25);
            this.numEquipmentQuantity.TabIndex = 9;
            this.numEquipmentQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numEquipmentQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblEquipmentLocation
            // 
            this.lblEquipmentLocation.AutoSize = true;
            this.lblEquipmentLocation.BackColor = System.Drawing.Color.Transparent;
            this.lblEquipmentLocation.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEquipmentLocation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblEquipmentLocation.Location = new System.Drawing.Point(22, 226);
            this.lblEquipmentLocation.Name = "lblEquipmentLocation";
            this.lblEquipmentLocation.Size = new System.Drawing.Size(71, 17);
            this.lblEquipmentLocation.TabIndex = 10;
            this.lblEquipmentLocation.Text = "Location *";
            this.lblEquipmentLocation.UseMnemonic = false;
            // 
            // txtEquipmentLocation
            // 
            this.txtEquipmentLocation.AccessibleName = "Location, required";
            this.txtEquipmentLocation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEquipmentLocation.BackColor = System.Drawing.Color.White;
            this.txtEquipmentLocation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEquipmentLocation.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEquipmentLocation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtEquipmentLocation.Location = new System.Drawing.Point(22, 246);
            this.txtEquipmentLocation.MaxLength = 150;
            this.txtEquipmentLocation.Name = "txtEquipmentLocation";
            this.txtEquipmentLocation.Size = new System.Drawing.Size(890, 25);
            this.txtEquipmentLocation.TabIndex = 11;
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
            this.lblEquipmentDescription.TabIndex = 12;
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
            this.txtEquipmentDescription.TabIndex = 13;
            // 
            // lblAssetIDNote
            // 
            this.lblAssetIDNote.AutoSize = true;
            this.lblAssetIDNote.BackColor = System.Drawing.Color.Transparent;
            this.lblAssetIDNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAssetIDNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblAssetIDNote.Location = new System.Drawing.Point(22, 401);
            this.lblAssetIDNote.Name = "lblAssetIDNote";
            this.lblAssetIDNote.Size = new System.Drawing.Size(383, 15);
            this.lblAssetIDNote.TabIndex = 14;
            this.lblAssetIDNote.Text = "Unique Asset IDs will be generated automatically for each physical unit.";
            this.lblAssetIDNote.UseMnemonic = false;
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
            this.btnCancel.Location = new System.Drawing.Point(22, 426);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(145, 36);
            this.btnCancel.TabIndex = 15;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSaveEquipment
            // 
            this.btnSaveEquipment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveEquipment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.btnSaveEquipment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveEquipment.FlatAppearance.BorderSize = 0;
            this.btnSaveEquipment.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.btnSaveEquipment.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(91)))), ((int)(((byte)(40)))));
            this.btnSaveEquipment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveEquipment.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveEquipment.ForeColor = System.Drawing.Color.White;
            this.btnSaveEquipment.Location = new System.Drawing.Point(740, 426);
            this.btnSaveEquipment.Name = "btnSaveEquipment";
            this.btnSaveEquipment.Size = new System.Drawing.Size(172, 36);
            this.btnSaveEquipment.TabIndex = 16;
            this.btnSaveEquipment.Text = "Save Equipment";
            this.btnSaveEquipment.UseVisualStyleBackColor = false;
            // 
            // lblAddEquipmentDescription
            // 
            this.lblAddEquipmentDescription.AutoSize = true;
            this.lblAddEquipmentDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblAddEquipmentDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddEquipmentDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblAddEquipmentDescription.Location = new System.Drawing.Point(18, 10);
            this.lblAddEquipmentDescription.Name = "lblAddEquipmentDescription";
            this.lblAddEquipmentDescription.Size = new System.Drawing.Size(346, 15);
            this.lblAddEquipmentDescription.TabIndex = 1;
            this.lblAddEquipmentDescription.Text = "Register new equipment and add physical units to the inventory.";
            this.lblAddEquipmentDescription.UseMnemonic = false;
            // 
            // AddEquipment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(970, 586);
            this.Controls.Add(this.AddEquipmentContentPanel);
            this.Controls.Add(this.pnlAddEquipmentHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddEquipment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetFlow — Add Equipment";
            this.Load += new System.EventHandler(this.AddEquipment_Load);
            this.pnlAddEquipmentHeader.ResumeLayout(false);
            this.pnlAddEquipmentHeader.PerformLayout();
            this.AddEquipmentContentPanel.ResumeLayout(false);
            this.AddEquipmentContentPanel.PerformLayout();
            this.panelAddEquipmentCard.ResumeLayout(false);
            this.panelAddEquipmentCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numEquipmentQuantity)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlAddEquipmentHeader;
        private System.Windows.Forms.Panel AddEquipmentContentPanel;
        private System.Windows.Forms.Panel panelAddEquipmentCard;
        private System.Windows.Forms.Label lblAddEquipmentHeaderTitle;
        private System.Windows.Forms.Label lblAddEquipmentDescription;
        private System.Windows.Forms.Label lblEquipmentInformationTitle;
        private System.Windows.Forms.Label lblEquipmentInformationDescription;
        private System.Windows.Forms.Label lblEquipmentName;
        private System.Windows.Forms.TextBox txtEquipmentName;
        private System.Windows.Forms.Label lblEquipmentCategory;
        private System.Windows.Forms.ComboBox cmbEquipmentCategory;
        private System.Windows.Forms.Label lblEquipmentModel;
        private System.Windows.Forms.TextBox txtEquipmentModel;
        private System.Windows.Forms.Label lblEquipmentQuantity;
        private System.Windows.Forms.NumericUpDown numEquipmentQuantity;
        private System.Windows.Forms.Label lblEquipmentLocation;
        private System.Windows.Forms.TextBox txtEquipmentLocation;
        private System.Windows.Forms.Label lblEquipmentDescription;
        private System.Windows.Forms.TextBox txtEquipmentDescription;
        private System.Windows.Forms.Label lblAssetIDNote;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSaveEquipment;
    }
}




