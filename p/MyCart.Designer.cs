namespace p
{
    partial class MyCart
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.MyCartHeaderPanel = new System.Windows.Forms.Panel();
            this.lblMyCartHeaderTitle = new System.Windows.Forms.Label();
            this.MyCartContentPanel = new System.Windows.Forms.Panel();
            this.lblMyCartDescription = new System.Windows.Forms.Label();
            this.panelCartCard = new System.Windows.Forms.Panel();
            this.lblSelectedEquipmentTitle = new System.Windows.Forms.Label();
            this.lblCartItemCount = new System.Windows.Forms.Label();
            this.lblEmptyCartHint = new System.Windows.Forms.Label();
            this.cartDataGridView = new System.Windows.Forms.DataGridView();
            this.colEquipmentName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAvailableUnits = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnRemoveSelected = new System.Windows.Forms.Button();
            this.btnClearCart = new System.Windows.Forms.Button();
            this.lblBorrowingDetailsTitle = new System.Windows.Forms.Label();
            this.lblBorrowingPurpose = new System.Windows.Forms.Label();
            this.txtBorrowingPurpose = new System.Windows.Forms.TextBox();
            this.lblCollectionDate = new System.Windows.Forms.Label();
            this.dtpCollectionDate = new System.Windows.Forms.DateTimePicker();
            this.lblProposedReturnDate = new System.Windows.Forms.Label();
            this.dtpProposedReturnDate = new System.Windows.Forms.DateTimePicker();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnSubmitBorrowRequest = new System.Windows.Forms.Button();
            this.MyCartHeaderPanel.SuspendLayout();
            this.MyCartContentPanel.SuspendLayout();
            this.panelCartCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cartDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // MyCartHeaderPanel
            // 
            this.MyCartHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.MyCartHeaderPanel.Controls.Add(this.lblMyCartHeaderTitle);
            this.MyCartHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.MyCartHeaderPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MyCartHeaderPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.MyCartHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.MyCartHeaderPanel.Name = "MyCartHeaderPanel";
            this.MyCartHeaderPanel.Size = new System.Drawing.Size(970, 58);
            this.MyCartHeaderPanel.TabIndex = 1;
            // 
            // lblMyCartHeaderTitle
            // 
            this.lblMyCartHeaderTitle.AutoSize = true;
            this.lblMyCartHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblMyCartHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMyCartHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblMyCartHeaderTitle.Location = new System.Drawing.Point(20, 12);
            this.lblMyCartHeaderTitle.Name = "lblMyCartHeaderTitle";
            this.lblMyCartHeaderTitle.Size = new System.Drawing.Size(97, 30);
            this.lblMyCartHeaderTitle.TabIndex = 0;
            this.lblMyCartHeaderTitle.Text = "My Cart";
            // 
            // MyCartContentPanel
            // 
            this.MyCartContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.MyCartContentPanel.Controls.Add(this.lblMyCartDescription);
            this.MyCartContentPanel.Controls.Add(this.panelCartCard);
            this.MyCartContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MyCartContentPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MyCartContentPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.MyCartContentPanel.Location = new System.Drawing.Point(0, 58);
            this.MyCartContentPanel.Name = "MyCartContentPanel";
            this.MyCartContentPanel.Size = new System.Drawing.Size(970, 528);
            this.MyCartContentPanel.TabIndex = 0;
            // 
            // lblMyCartDescription
            // 
            this.lblMyCartDescription.AutoSize = true;
            this.lblMyCartDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblMyCartDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMyCartDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblMyCartDescription.Location = new System.Drawing.Point(18, 10);
            this.lblMyCartDescription.Name = "lblMyCartDescription";
            this.lblMyCartDescription.Size = new System.Drawing.Size(344, 15);
            this.lblMyCartDescription.TabIndex = 0;
            this.lblMyCartDescription.Text = "Review selected equipment and submit your borrowing request.";
            // 
            // panelCartCard
            // 
            this.panelCartCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelCartCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.panelCartCard.Controls.Add(this.lblSelectedEquipmentTitle);
            this.panelCartCard.Controls.Add(this.lblCartItemCount);
            this.panelCartCard.Controls.Add(this.lblEmptyCartHint);
            this.panelCartCard.Controls.Add(this.cartDataGridView);
            this.panelCartCard.Controls.Add(this.btnRemoveSelected);
            this.panelCartCard.Controls.Add(this.btnClearCart);
            this.panelCartCard.Controls.Add(this.lblBorrowingDetailsTitle);
            this.panelCartCard.Controls.Add(this.lblBorrowingPurpose);
            this.panelCartCard.Controls.Add(this.txtBorrowingPurpose);
            this.panelCartCard.Controls.Add(this.lblCollectionDate);
            this.panelCartCard.Controls.Add(this.dtpCollectionDate);
            this.panelCartCard.Controls.Add(this.lblProposedReturnDate);
            this.panelCartCard.Controls.Add(this.dtpProposedReturnDate);
            this.panelCartCard.Controls.Add(this.btnBack);
            this.panelCartCard.Controls.Add(this.btnSubmitBorrowRequest);
            this.panelCartCard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelCartCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelCartCard.Location = new System.Drawing.Point(18, 36);
            this.panelCartCard.Name = "panelCartCard";
            this.panelCartCard.Size = new System.Drawing.Size(934, 474);
            this.panelCartCard.TabIndex = 1;
            // 
            // lblSelectedEquipmentTitle
            // 
            this.lblSelectedEquipmentTitle.AutoSize = true;
            this.lblSelectedEquipmentTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSelectedEquipmentTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedEquipmentTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblSelectedEquipmentTitle.Location = new System.Drawing.Point(20, 16);
            this.lblSelectedEquipmentTitle.Name = "lblSelectedEquipmentTitle";
            this.lblSelectedEquipmentTitle.Size = new System.Drawing.Size(181, 25);
            this.lblSelectedEquipmentTitle.TabIndex = 0;
            this.lblSelectedEquipmentTitle.Text = "Selected Equipment";
            // 
            // lblCartItemCount
            // 
            this.lblCartItemCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCartItemCount.AutoSize = true;
            this.lblCartItemCount.BackColor = System.Drawing.Color.Transparent;
            this.lblCartItemCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCartItemCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblCartItemCount.Location = new System.Drawing.Point(790, 20);
            this.lblCartItemCount.Name = "lblCartItemCount";
            this.lblCartItemCount.Size = new System.Drawing.Size(52, 15);
            this.lblCartItemCount.TabIndex = 1;
            this.lblCartItemCount.Text = "Items: 0";
            // 
            // lblEmptyCartHint
            // 
            this.lblEmptyCartHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEmptyCartHint.BackColor = System.Drawing.Color.White;
            this.lblEmptyCartHint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmptyCartHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(130)))), ((int)(((byte)(142)))));
            this.lblEmptyCartHint.Location = new System.Drawing.Point(20, 122);
            this.lblEmptyCartHint.Name = "lblEmptyCartHint";
            this.lblEmptyCartHint.Size = new System.Drawing.Size(894, 26);
            this.lblEmptyCartHint.TabIndex = 2;
            this.lblEmptyCartHint.Text = "Your selected equipment will appear here.";
            this.lblEmptyCartHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cartDataGridView
            // 
            this.cartDataGridView.AccessibleName = "Selected equipment";
            this.cartDataGridView.AllowUserToAddRows = false;
            this.cartDataGridView.AllowUserToDeleteRows = false;
            this.cartDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.cartDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.cartDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cartDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.cartDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.cartDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.cartDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.cartDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(8, 0, 3, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.cartDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.cartDataGridView.ColumnHeadersHeight = 34;
            this.cartDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.cartDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colEquipmentName,
            this.colCategory,
            this.colModel,
            this.colAvailableUnits,
            this.colQuantity});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(8, 0, 3, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.cartDataGridView.DefaultCellStyle = dataGridViewCellStyle3;
            this.cartDataGridView.EnableHeadersVisualStyles = false;
            this.cartDataGridView.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cartDataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.cartDataGridView.Location = new System.Drawing.Point(20, 48);
            this.cartDataGridView.MultiSelect = false;
            this.cartDataGridView.Name = "cartDataGridView";
            this.cartDataGridView.RowHeadersVisible = false;
            this.cartDataGridView.RowTemplate.Height = 30;
            this.cartDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.cartDataGridView.Size = new System.Drawing.Size(894, 145);
            this.cartDataGridView.TabIndex = 3;
            // 
            // colEquipmentName
            // 
            this.colEquipmentName.FillWeight = 222F;
            this.colEquipmentName.HeaderText = "Equipment Name";
            this.colEquipmentName.MinimumWidth = 68;
            this.colEquipmentName.Name = "colEquipmentName";
            this.colEquipmentName.ReadOnly = true;
            this.colEquipmentName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colCategory
            // 
            this.colCategory.FillWeight = 148F;
            this.colCategory.HeaderText = "Category";
            this.colCategory.MinimumWidth = 68;
            this.colCategory.Name = "colCategory";
            this.colCategory.ReadOnly = true;
            this.colCategory.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colModel
            // 
            this.colModel.FillWeight = 183F;
            this.colModel.HeaderText = "Model";
            this.colModel.MinimumWidth = 68;
            this.colModel.Name = "colModel";
            this.colModel.ReadOnly = true;
            this.colModel.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colAvailableUnits
            // 
            this.colAvailableUnits.FillWeight = 150F;
            this.colAvailableUnits.HeaderText = "Available Units";
            this.colAvailableUnits.MinimumWidth = 68;
            this.colAvailableUnits.Name = "colAvailableUnits";
            this.colAvailableUnits.ReadOnly = true;
            this.colAvailableUnits.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colQuantity
            // 
            this.colQuantity.FillWeight = 191F;
            this.colQuantity.HeaderText = "Quantity";
            this.colQuantity.MinimumWidth = 68;
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // btnRemoveSelected
            // 
            this.btnRemoveSelected.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(35)))), ((int)(((byte)(24)))));
            this.btnRemoveSelected.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveSelected.FlatAppearance.BorderSize = 0;
            this.btnRemoveSelected.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(116)))), ((int)(((byte)(21)))), ((int)(((byte)(15)))));
            this.btnRemoveSelected.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.btnRemoveSelected.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveSelected.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveSelected.ForeColor = System.Drawing.Color.White;
            this.btnRemoveSelected.Location = new System.Drawing.Point(20, 202);
            this.btnRemoveSelected.Name = "btnRemoveSelected";
            this.btnRemoveSelected.Size = new System.Drawing.Size(140, 32);
            this.btnRemoveSelected.TabIndex = 4;
            this.btnRemoveSelected.Text = "Remove Selected";
            this.btnRemoveSelected.UseVisualStyleBackColor = false;
            // 
            // btnClearCart
            // 
            this.btnClearCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.btnClearCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearCart.FlatAppearance.BorderSize = 0;
            this.btnClearCart.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(65)))), ((int)(((byte)(72)))));
            this.btnClearCart.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(83)))), ((int)(((byte)(92)))));
            this.btnClearCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearCart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearCart.ForeColor = System.Drawing.Color.White;
            this.btnClearCart.Location = new System.Drawing.Point(172, 202);
            this.btnClearCart.Name = "btnClearCart";
            this.btnClearCart.Size = new System.Drawing.Size(120, 32);
            this.btnClearCart.TabIndex = 5;
            this.btnClearCart.Text = "Clear Cart";
            this.btnClearCart.UseVisualStyleBackColor = false;
            // 
            // lblBorrowingDetailsTitle
            // 
            this.lblBorrowingDetailsTitle.AutoSize = true;
            this.lblBorrowingDetailsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblBorrowingDetailsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBorrowingDetailsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblBorrowingDetailsTitle.Location = new System.Drawing.Point(20, 248);
            this.lblBorrowingDetailsTitle.Name = "lblBorrowingDetailsTitle";
            this.lblBorrowingDetailsTitle.Size = new System.Drawing.Size(147, 21);
            this.lblBorrowingDetailsTitle.TabIndex = 6;
            this.lblBorrowingDetailsTitle.Text = "Borrowing Details";
            // 
            // lblBorrowingPurpose
            // 
            this.lblBorrowingPurpose.AutoSize = true;
            this.lblBorrowingPurpose.BackColor = System.Drawing.Color.Transparent;
            this.lblBorrowingPurpose.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBorrowingPurpose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblBorrowingPurpose.Location = new System.Drawing.Point(20, 276);
            this.lblBorrowingPurpose.Name = "lblBorrowingPurpose";
            this.lblBorrowingPurpose.Size = new System.Drawing.Size(136, 17);
            this.lblBorrowingPurpose.TabIndex = 7;
            this.lblBorrowingPurpose.Text = "Borrowing Purpose *";
            // 
            // txtBorrowingPurpose
            // 
            this.txtBorrowingPurpose.AccessibleName = "Borrowing purpose";
            this.txtBorrowingPurpose.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBorrowingPurpose.BackColor = System.Drawing.Color.White;
            this.txtBorrowingPurpose.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBorrowingPurpose.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBorrowingPurpose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtBorrowingPurpose.Location = new System.Drawing.Point(20, 295);
            this.txtBorrowingPurpose.MaxLength = 300;
            this.txtBorrowingPurpose.Multiline = true;
            this.txtBorrowingPurpose.Name = "txtBorrowingPurpose";
            this.txtBorrowingPurpose.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtBorrowingPurpose.Size = new System.Drawing.Size(894, 50);
            this.txtBorrowingPurpose.TabIndex = 8;
            // 
            // lblCollectionDate
            // 
            this.lblCollectionDate.AutoSize = true;
            this.lblCollectionDate.BackColor = System.Drawing.Color.Transparent;
            this.lblCollectionDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCollectionDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblCollectionDate.Location = new System.Drawing.Point(20, 359);
            this.lblCollectionDate.Name = "lblCollectionDate";
            this.lblCollectionDate.Size = new System.Drawing.Size(181, 17);
            this.lblCollectionDate.TabIndex = 9;
            this.lblCollectionDate.Text = "Requested Collection Date *";
            // 
            // dtpCollectionDate
            // 
            this.dtpCollectionDate.AccessibleName = "Requested collection date";
            this.dtpCollectionDate.CalendarForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.dtpCollectionDate.CalendarMonthBackground = System.Drawing.Color.White;
            this.dtpCollectionDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpCollectionDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.dtpCollectionDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpCollectionDate.Location = new System.Drawing.Point(20, 378);
            this.dtpCollectionDate.Name = "dtpCollectionDate";
            this.dtpCollectionDate.Size = new System.Drawing.Size(300, 23);
            this.dtpCollectionDate.TabIndex = 10;
            // 
            // lblProposedReturnDate
            // 
            this.lblProposedReturnDate.AutoSize = true;
            this.lblProposedReturnDate.BackColor = System.Drawing.Color.Transparent;
            this.lblProposedReturnDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProposedReturnDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblProposedReturnDate.Location = new System.Drawing.Point(520, 359);
            this.lblProposedReturnDate.Name = "lblProposedReturnDate";
            this.lblProposedReturnDate.Size = new System.Drawing.Size(154, 17);
            this.lblProposedReturnDate.TabIndex = 11;
            this.lblProposedReturnDate.Text = "Proposed Return Date *";
            // 
            // dtpProposedReturnDate
            // 
            this.dtpProposedReturnDate.AccessibleName = "Proposed return date";
            this.dtpProposedReturnDate.CalendarForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.dtpProposedReturnDate.CalendarMonthBackground = System.Drawing.Color.White;
            this.dtpProposedReturnDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpProposedReturnDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.dtpProposedReturnDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpProposedReturnDate.Location = new System.Drawing.Point(520, 378);
            this.dtpProposedReturnDate.Name = "dtpProposedReturnDate";
            this.dtpProposedReturnDate.Size = new System.Drawing.Size(300, 23);
            this.dtpProposedReturnDate.TabIndex = 12;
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
            this.btnBack.Location = new System.Drawing.Point(20, 424);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(150, 38);
            this.btnBack.TabIndex = 13;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnSubmitBorrowRequest
            // 
            this.btnSubmitBorrowRequest.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSubmitBorrowRequest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.btnSubmitBorrowRequest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubmitBorrowRequest.FlatAppearance.BorderSize = 0;
            this.btnSubmitBorrowRequest.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.btnSubmitBorrowRequest.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(91)))), ((int)(((byte)(40)))));
            this.btnSubmitBorrowRequest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmitBorrowRequest.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmitBorrowRequest.ForeColor = System.Drawing.Color.White;
            this.btnSubmitBorrowRequest.Location = new System.Drawing.Point(742, 424);
            this.btnSubmitBorrowRequest.Name = "btnSubmitBorrowRequest";
            this.btnSubmitBorrowRequest.Size = new System.Drawing.Size(172, 38);
            this.btnSubmitBorrowRequest.TabIndex = 14;
            this.btnSubmitBorrowRequest.Text = "Submit Borrow Request";
            this.btnSubmitBorrowRequest.UseVisualStyleBackColor = false;
            // 
            // MyCart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.ClientSize = new System.Drawing.Size(970, 586);
            this.Controls.Add(this.MyCartContentPanel);
            this.Controls.Add(this.MyCartHeaderPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MyCart";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetFlow — My Cart";
            this.Load += new System.EventHandler(this.MyCart_Load);
            this.MyCartHeaderPanel.ResumeLayout(false);
            this.MyCartHeaderPanel.PerformLayout();
            this.MyCartContentPanel.ResumeLayout(false);
            this.MyCartContentPanel.PerformLayout();
            this.panelCartCard.ResumeLayout(false);
            this.panelCartCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cartDataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel MyCartHeaderPanel;
        private System.Windows.Forms.Label lblMyCartHeaderTitle;
        private System.Windows.Forms.Panel MyCartContentPanel;
        private System.Windows.Forms.Label lblMyCartDescription;
        private System.Windows.Forms.Panel panelCartCard;
        private System.Windows.Forms.Label lblSelectedEquipmentTitle;
        private System.Windows.Forms.Label lblCartItemCount;
        private System.Windows.Forms.Label lblEmptyCartHint;
        private System.Windows.Forms.DataGridView cartDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEquipmentName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAvailableUnits;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
        private System.Windows.Forms.Button btnRemoveSelected;
        private System.Windows.Forms.Button btnClearCart;
        private System.Windows.Forms.Label lblBorrowingDetailsTitle;
        private System.Windows.Forms.Label lblBorrowingPurpose;
        private System.Windows.Forms.TextBox txtBorrowingPurpose;
        private System.Windows.Forms.Label lblCollectionDate;
        private System.Windows.Forms.DateTimePicker dtpCollectionDate;
        private System.Windows.Forms.Label lblProposedReturnDate;
        private System.Windows.Forms.DateTimePicker dtpProposedReturnDate;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnSubmitBorrowRequest;
    }
}
