namespace p
{
    partial class SubmitEquipmentDemand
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
            this.SubmitDemandHeaderPanel = new System.Windows.Forms.Panel();
            this.lblSubmitDemandHeaderTitle = new System.Windows.Forms.Label();
            this.SubmitDemandContentPanel = new System.Windows.Forms.Panel();
            this.panelSubmitDemandCard = new System.Windows.Forms.Panel();
            this.lblDemandInformationTitle = new System.Windows.Forms.Label();
            this.lblDemandInformationDescription = new System.Windows.Forms.Label();
            this.lblDemandType = new System.Windows.Forms.Label();
            this.cmbDemandType = new System.Windows.Forms.ComboBox();
            this.lblEquipmentCategory = new System.Windows.Forms.Label();
            this.cmbEquipmentCategory = new System.Windows.Forms.ComboBox();
            this.lblEquipmentName = new System.Windows.Forms.Label();
            this.cmbEquipmentName = new System.Windows.Forms.ComboBox();
            this.lblRequiredQuantity = new System.Windows.Forms.Label();
            this.numRequiredQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblRequiredDate = new System.Windows.Forms.Label();
            this.dtpRequiredDate = new System.Windows.Forms.DateTimePicker();
            this.lblDemandReason = new System.Windows.Forms.Label();
            this.txtDemandReason = new System.Windows.Forms.TextBox();
            this.lblDemandSubmissionNote = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnSubmitDemand = new System.Windows.Forms.Button();
            this.lblSubmitDemandDescription = new System.Windows.Forms.Label();
            this.SubmitDemandHeaderPanel.SuspendLayout();
            this.SubmitDemandContentPanel.SuspendLayout();
            this.panelSubmitDemandCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRequiredQuantity)).BeginInit();
            this.SuspendLayout();
            // 
            // SubmitDemandHeaderPanel
            // 
            this.SubmitDemandHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.SubmitDemandHeaderPanel.Controls.Add(this.lblSubmitDemandHeaderTitle);
            this.SubmitDemandHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.SubmitDemandHeaderPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SubmitDemandHeaderPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.SubmitDemandHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.SubmitDemandHeaderPanel.Name = "SubmitDemandHeaderPanel";
            this.SubmitDemandHeaderPanel.Size = new System.Drawing.Size(970, 58);
            this.SubmitDemandHeaderPanel.TabIndex = 0;
            // 
            // lblSubmitDemandHeaderTitle
            // 
            this.lblSubmitDemandHeaderTitle.AutoSize = true;
            this.lblSubmitDemandHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubmitDemandHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubmitDemandHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblSubmitDemandHeaderTitle.Location = new System.Drawing.Point(20, 12);
            this.lblSubmitDemandHeaderTitle.Name = "lblSubmitDemandHeaderTitle";
            this.lblSubmitDemandHeaderTitle.Size = new System.Drawing.Size(299, 30);
            this.lblSubmitDemandHeaderTitle.TabIndex = 0;
            this.lblSubmitDemandHeaderTitle.Text = "Submit Equipment Demand";
            this.lblSubmitDemandHeaderTitle.UseMnemonic = false;
            // 
            // SubmitDemandContentPanel
            // 
            this.SubmitDemandContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.SubmitDemandContentPanel.Controls.Add(this.panelSubmitDemandCard);
            this.SubmitDemandContentPanel.Controls.Add(this.lblSubmitDemandDescription);
            this.SubmitDemandContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SubmitDemandContentPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SubmitDemandContentPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.SubmitDemandContentPanel.Location = new System.Drawing.Point(0, 58);
            this.SubmitDemandContentPanel.Name = "SubmitDemandContentPanel";
            this.SubmitDemandContentPanel.Size = new System.Drawing.Size(970, 528);
            this.SubmitDemandContentPanel.TabIndex = 1;
            // 
            // panelSubmitDemandCard
            // 
            this.panelSubmitDemandCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelSubmitDemandCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.panelSubmitDemandCard.Controls.Add(this.lblDemandInformationTitle);
            this.panelSubmitDemandCard.Controls.Add(this.lblDemandInformationDescription);
            this.panelSubmitDemandCard.Controls.Add(this.lblDemandType);
            this.panelSubmitDemandCard.Controls.Add(this.cmbDemandType);
            this.panelSubmitDemandCard.Controls.Add(this.lblEquipmentCategory);
            this.panelSubmitDemandCard.Controls.Add(this.cmbEquipmentCategory);
            this.panelSubmitDemandCard.Controls.Add(this.lblEquipmentName);
            this.panelSubmitDemandCard.Controls.Add(this.cmbEquipmentName);
            this.panelSubmitDemandCard.Controls.Add(this.lblRequiredQuantity);
            this.panelSubmitDemandCard.Controls.Add(this.numRequiredQuantity);
            this.panelSubmitDemandCard.Controls.Add(this.lblRequiredDate);
            this.panelSubmitDemandCard.Controls.Add(this.dtpRequiredDate);
            this.panelSubmitDemandCard.Controls.Add(this.lblDemandReason);
            this.panelSubmitDemandCard.Controls.Add(this.txtDemandReason);
            this.panelSubmitDemandCard.Controls.Add(this.lblDemandSubmissionNote);
            this.panelSubmitDemandCard.Controls.Add(this.btnBack);
            this.panelSubmitDemandCard.Controls.Add(this.btnSubmitDemand);
            this.panelSubmitDemandCard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelSubmitDemandCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelSubmitDemandCard.Location = new System.Drawing.Point(18, 36);
            this.panelSubmitDemandCard.Name = "panelSubmitDemandCard";
            this.panelSubmitDemandCard.Size = new System.Drawing.Size(934, 474);
            this.panelSubmitDemandCard.TabIndex = 0;
            // 
            // lblDemandInformationTitle
            // 
            this.lblDemandInformationTitle.AutoSize = true;
            this.lblDemandInformationTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblDemandInformationTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDemandInformationTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblDemandInformationTitle.Location = new System.Drawing.Point(22, 16);
            this.lblDemandInformationTitle.Name = "lblDemandInformationTitle";
            this.lblDemandInformationTitle.Size = new System.Drawing.Size(287, 25);
            this.lblDemandInformationTitle.TabIndex = 0;
            this.lblDemandInformationTitle.Text = "Equipment Demand Information";
            this.lblDemandInformationTitle.UseMnemonic = false;
            // 
            // lblDemandInformationDescription
            // 
            this.lblDemandInformationDescription.AutoSize = true;
            this.lblDemandInformationDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblDemandInformationDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDemandInformationDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblDemandInformationDescription.Location = new System.Drawing.Point(22, 44);
            this.lblDemandInformationDescription.Name = "lblDemandInformationDescription";
            this.lblDemandInformationDescription.Size = new System.Drawing.Size(318, 15);
            this.lblDemandInformationDescription.TabIndex = 1;
            this.lblDemandInformationDescription.Text = "Provide the equipment details and explain why you need it.";
            this.lblDemandInformationDescription.UseMnemonic = false;
            // 
            // lblDemandType
            // 
            this.lblDemandType.AutoSize = true;
            this.lblDemandType.BackColor = System.Drawing.Color.Transparent;
            this.lblDemandType.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDemandType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblDemandType.Location = new System.Drawing.Point(22, 78);
            this.lblDemandType.Name = "lblDemandType";
            this.lblDemandType.Size = new System.Drawing.Size(103, 17);
            this.lblDemandType.TabIndex = 2;
            this.lblDemandType.Text = "Demand Type *";
            this.lblDemandType.UseMnemonic = false;
            // 
            // cmbDemandType
            // 
            this.cmbDemandType.AccessibleName = "Demand type, required";
            this.cmbDemandType.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbDemandType.BackColor = System.Drawing.Color.White;
            this.cmbDemandType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDemandType.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDemandType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbDemandType.FormattingEnabled = true;
            this.cmbDemandType.Items.AddRange(new object[] {
            "Select Demand Type",
            "Existing Equipment (Unavailable)",
            "New Equipment (Not Listed)"});
            this.cmbDemandType.Location = new System.Drawing.Point(22, 98);
            this.cmbDemandType.Name = "cmbDemandType";
            this.cmbDemandType.Size = new System.Drawing.Size(890, 25);
            this.cmbDemandType.TabIndex = 3;
            // 
            // lblEquipmentCategory
            // 
            this.lblEquipmentCategory.AutoSize = true;
            this.lblEquipmentCategory.BackColor = System.Drawing.Color.Transparent;
            this.lblEquipmentCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEquipmentCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblEquipmentCategory.Location = new System.Drawing.Point(22, 145);
            this.lblEquipmentCategory.Name = "lblEquipmentCategory";
            this.lblEquipmentCategory.Size = new System.Drawing.Size(145, 17);
            this.lblEquipmentCategory.TabIndex = 4;
            this.lblEquipmentCategory.Text = "Equipment Category *";
            this.lblEquipmentCategory.UseMnemonic = false;
            // 
            // cmbEquipmentCategory
            // 
            this.cmbEquipmentCategory.AccessibleName = "Equipment category, required";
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
            this.cmbEquipmentCategory.Location = new System.Drawing.Point(22, 165);
            this.cmbEquipmentCategory.Name = "cmbEquipmentCategory";
            this.cmbEquipmentCategory.Size = new System.Drawing.Size(430, 25);
            this.cmbEquipmentCategory.TabIndex = 5;
            // 
            // lblEquipmentName
            // 
            this.lblEquipmentName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEquipmentName.AutoSize = true;
            this.lblEquipmentName.BackColor = System.Drawing.Color.Transparent;
            this.lblEquipmentName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEquipmentName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblEquipmentName.Location = new System.Drawing.Point(482, 145);
            this.lblEquipmentName.Name = "lblEquipmentName";
            this.lblEquipmentName.Size = new System.Drawing.Size(125, 17);
            this.lblEquipmentName.TabIndex = 6;
            this.lblEquipmentName.Text = "Equipment Name *";
            this.lblEquipmentName.UseMnemonic = false;
            // 
            // cmbEquipmentName
            // 
            this.cmbEquipmentName.AccessibleName = "Equipment name, required";
            this.cmbEquipmentName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbEquipmentName.BackColor = System.Drawing.Color.White;
            this.cmbEquipmentName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEquipmentName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEquipmentName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbEquipmentName.FormattingEnabled = true;
            this.cmbEquipmentName.Items.AddRange(new object[] {
            "Enter or select Equipment Name"});
            this.cmbEquipmentName.Location = new System.Drawing.Point(482, 165);
            this.cmbEquipmentName.Name = "cmbEquipmentName";
            this.cmbEquipmentName.Size = new System.Drawing.Size(430, 25);
            this.cmbEquipmentName.TabIndex = 7;
            // 
            // lblRequiredQuantity
            // 
            this.lblRequiredQuantity.AutoSize = true;
            this.lblRequiredQuantity.BackColor = System.Drawing.Color.Transparent;
            this.lblRequiredQuantity.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRequiredQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblRequiredQuantity.Location = new System.Drawing.Point(22, 215);
            this.lblRequiredQuantity.Name = "lblRequiredQuantity";
            this.lblRequiredQuantity.Size = new System.Drawing.Size(131, 17);
            this.lblRequiredQuantity.TabIndex = 8;
            this.lblRequiredQuantity.Text = "Required Quantity *";
            this.lblRequiredQuantity.UseMnemonic = false;
            // 
            // numRequiredQuantity
            // 
            this.numRequiredQuantity.AccessibleName = "Required quantity, required";
            this.numRequiredQuantity.BackColor = System.Drawing.Color.White;
            this.numRequiredQuantity.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numRequiredQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.numRequiredQuantity.Location = new System.Drawing.Point(22, 235);
            this.numRequiredQuantity.Maximum = new decimal(new int[] {
            999,
            0,
            0,
            0});
            this.numRequiredQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numRequiredQuantity.Name = "numRequiredQuantity";
            this.numRequiredQuantity.Size = new System.Drawing.Size(200, 25);
            this.numRequiredQuantity.TabIndex = 9;
            this.numRequiredQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numRequiredQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblRequiredDate
            // 
            this.lblRequiredDate.AutoSize = true;
            this.lblRequiredDate.BackColor = System.Drawing.Color.Transparent;
            this.lblRequiredDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRequiredDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblRequiredDate.Location = new System.Drawing.Point(250, 215);
            this.lblRequiredDate.Name = "lblRequiredDate";
            this.lblRequiredDate.Size = new System.Drawing.Size(106, 17);
            this.lblRequiredDate.TabIndex = 10;
            this.lblRequiredDate.Text = "Required Date *";
            this.lblRequiredDate.UseMnemonic = false;
            // 
            // dtpRequiredDate
            // 
            this.dtpRequiredDate.AccessibleName = "Required date, required";
            this.dtpRequiredDate.CalendarForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.dtpRequiredDate.CalendarMonthBackground = System.Drawing.Color.White;
            this.dtpRequiredDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpRequiredDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpRequiredDate.Location = new System.Drawing.Point(250, 235);
            this.dtpRequiredDate.Name = "dtpRequiredDate";
            this.dtpRequiredDate.Size = new System.Drawing.Size(300, 23);
            this.dtpRequiredDate.TabIndex = 11;
            // 
            // lblDemandReason
            // 
            this.lblDemandReason.AutoSize = true;
            this.lblDemandReason.BackColor = System.Drawing.Color.Transparent;
            this.lblDemandReason.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDemandReason.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblDemandReason.Location = new System.Drawing.Point(22, 285);
            this.lblDemandReason.Name = "lblDemandReason";
            this.lblDemandReason.Size = new System.Drawing.Size(204, 17);
            this.lblDemandReason.TabIndex = 12;
            this.lblDemandReason.Text = "Purpose / Reason for Demand *";
            this.lblDemandReason.UseMnemonic = false;
            // 
            // txtDemandReason
            // 
            this.txtDemandReason.AcceptsReturn = true;
            this.txtDemandReason.AccessibleName = "Purpose or reason for demand, required";
            this.txtDemandReason.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDemandReason.BackColor = System.Drawing.Color.White;
            this.txtDemandReason.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDemandReason.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDemandReason.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtDemandReason.Location = new System.Drawing.Point(22, 306);
            this.txtDemandReason.MaxLength = 500;
            this.txtDemandReason.Multiline = true;
            this.txtDemandReason.Name = "txtDemandReason";
            this.txtDemandReason.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDemandReason.Size = new System.Drawing.Size(890, 85);
            this.txtDemandReason.TabIndex = 13;
            // 
            // lblDemandSubmissionNote
            // 
            this.lblDemandSubmissionNote.AutoSize = true;
            this.lblDemandSubmissionNote.BackColor = System.Drawing.Color.Transparent;
            this.lblDemandSubmissionNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDemandSubmissionNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblDemandSubmissionNote.Location = new System.Drawing.Point(22, 401);
            this.lblDemandSubmissionNote.Name = "lblDemandSubmissionNote";
            this.lblDemandSubmissionNote.Size = new System.Drawing.Size(328, 15);
            this.lblDemandSubmissionNote.TabIndex = 14;
            this.lblDemandSubmissionNote.Text = "Your demand will be sent to the Equipment Officer for review.";
            this.lblDemandSubmissionNote.UseMnemonic = false;
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.btnBack.CausesValidation = false;
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(65)))), ((int)(((byte)(72)))));
            this.btnBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(83)))), ((int)(((byte)(92)))));
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(22, 426);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(150, 38);
            this.btnBack.TabIndex = 15;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnSubmitDemand
            // 
            this.btnSubmitDemand.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSubmitDemand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.btnSubmitDemand.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubmitDemand.FlatAppearance.BorderSize = 0;
            this.btnSubmitDemand.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.btnSubmitDemand.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(91)))), ((int)(((byte)(40)))));
            this.btnSubmitDemand.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmitDemand.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmitDemand.ForeColor = System.Drawing.Color.White;
            this.btnSubmitDemand.Location = new System.Drawing.Point(740, 426);
            this.btnSubmitDemand.Name = "btnSubmitDemand";
            this.btnSubmitDemand.Size = new System.Drawing.Size(172, 38);
            this.btnSubmitDemand.TabIndex = 16;
            this.btnSubmitDemand.Text = "Submit Demand";
            this.btnSubmitDemand.UseVisualStyleBackColor = false;
            this.btnSubmitDemand.Click += new System.EventHandler(this.btnSubmitDemand_Click);
            // 
            // lblSubmitDemandDescription
            // 
            this.lblSubmitDemandDescription.AutoSize = true;
            this.lblSubmitDemandDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblSubmitDemandDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubmitDemandDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblSubmitDemandDescription.Location = new System.Drawing.Point(18, 10);
            this.lblSubmitDemandDescription.Name = "lblSubmitDemandDescription";
            this.lblSubmitDemandDescription.Size = new System.Drawing.Size(428, 15);
            this.lblSubmitDemandDescription.TabIndex = 1;
            this.lblSubmitDemandDescription.Text = "Request unavailable or new equipment for your academic and laboratory needs.";
            this.lblSubmitDemandDescription.UseMnemonic = false;
            // 
            // SubmitEquipmentDemand
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.ClientSize = new System.Drawing.Size(970, 586);
            this.Controls.Add(this.SubmitDemandContentPanel);
            this.Controls.Add(this.SubmitDemandHeaderPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SubmitEquipmentDemand";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetFlow — Submit Equipment Demand";
            this.SubmitDemandHeaderPanel.ResumeLayout(false);
            this.SubmitDemandHeaderPanel.PerformLayout();
            this.SubmitDemandContentPanel.ResumeLayout(false);
            this.SubmitDemandContentPanel.PerformLayout();
            this.panelSubmitDemandCard.ResumeLayout(false);
            this.panelSubmitDemandCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRequiredQuantity)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel SubmitDemandHeaderPanel;
        private System.Windows.Forms.Panel SubmitDemandContentPanel;
        private System.Windows.Forms.Panel panelSubmitDemandCard;
        private System.Windows.Forms.Label lblSubmitDemandHeaderTitle;
        private System.Windows.Forms.Label lblSubmitDemandDescription;
        private System.Windows.Forms.Label lblDemandInformationTitle;
        private System.Windows.Forms.Label lblDemandInformationDescription;
        private System.Windows.Forms.Label lblDemandType;
        private System.Windows.Forms.ComboBox cmbDemandType;
        private System.Windows.Forms.Label lblEquipmentCategory;
        private System.Windows.Forms.ComboBox cmbEquipmentCategory;
        private System.Windows.Forms.Label lblEquipmentName;
        private System.Windows.Forms.ComboBox cmbEquipmentName;
        private System.Windows.Forms.Label lblRequiredQuantity;
        private System.Windows.Forms.NumericUpDown numRequiredQuantity;
        private System.Windows.Forms.Label lblRequiredDate;
        private System.Windows.Forms.DateTimePicker dtpRequiredDate;
        private System.Windows.Forms.Label lblDemandReason;
        private System.Windows.Forms.TextBox txtDemandReason;
        private System.Windows.Forms.Label lblDemandSubmissionNote;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnSubmitDemand;
    }
}

