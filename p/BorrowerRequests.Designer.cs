namespace p
{
    partial class BorrowerRequests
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
            this.BorrowerRequestsHeaderPanel = new System.Windows.Forms.Panel();
            this.lblBorrowerRequestsHeaderTitle = new System.Windows.Forms.Label();
            this.BorrowerRequestsContentPanel = new System.Windows.Forms.Panel();
            this.lblBorrowerRequestsDescription = new System.Windows.Forms.Label();
            this.panelTotalRequests = new System.Windows.Forms.Panel();
            this.panelTotalRequestsColor = new System.Windows.Forms.Panel();
            this.lblTotalRequestsTitle = new System.Windows.Forms.Label();
            this.lblTotalRequestsCount = new System.Windows.Forms.Label();
            this.panelPendingRequests = new System.Windows.Forms.Panel();
            this.panelPendingRequestsColor = new System.Windows.Forms.Panel();
            this.lblPendingRequestsTitle = new System.Windows.Forms.Label();
            this.lblPendingRequestsCount = new System.Windows.Forms.Label();
            this.panelApprovedRequests = new System.Windows.Forms.Panel();
            this.panelApprovedRequestsColor = new System.Windows.Forms.Panel();
            this.lblApprovedRequestsTitle = new System.Windows.Forms.Label();
            this.lblApprovedRequestsCount = new System.Windows.Forms.Label();
            this.panelRejectedRequests = new System.Windows.Forms.Panel();
            this.panelRejectedRequestsColor = new System.Windows.Forms.Panel();
            this.lblRejectedRequestsTitle = new System.Windows.Forms.Label();
            this.lblRejectedRequestsCount = new System.Windows.Forms.Label();
            this.lblSearchRequest = new System.Windows.Forms.Label();
            this.txtSearchRequest = new System.Windows.Forms.TextBox();
            this.lblRequestStatus = new System.Windows.Forms.Label();
            this.cmbRequestStatus = new System.Windows.Forms.ComboBox();
            this.lblRequestDateRange = new System.Windows.Forms.Label();
            this.cmbRequestDateRange = new System.Windows.Forms.ComboBox();
            this.btnRefreshRequests = new System.Windows.Forms.Button();
            this.panelBorrowRequestTableCard = new System.Windows.Forms.Panel();
            this.borrowerRequestsDataGridView = new System.Windows.Forms.DataGridView();
            this.colRequestID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBorrowerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEquipmentItems = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubmittedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCollectionDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProposedReturnDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnViewDetails = new System.Windows.Forms.Button();
            this.btnApproveRequest = new System.Windows.Forms.Button();
            this.btnRejectRequest = new System.Windows.Forms.Button();
            this.BorrowerRequestsHeaderPanel.SuspendLayout();
            this.BorrowerRequestsContentPanel.SuspendLayout();
            this.panelTotalRequests.SuspendLayout();
            this.panelPendingRequests.SuspendLayout();
            this.panelApprovedRequests.SuspendLayout();
            this.panelRejectedRequests.SuspendLayout();
            this.panelBorrowRequestTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.borrowerRequestsDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // BorrowerRequestsHeaderPanel
            // 
            this.BorrowerRequestsHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.BorrowerRequestsHeaderPanel.Controls.Add(this.lblBorrowerRequestsHeaderTitle);
            this.BorrowerRequestsHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.BorrowerRequestsHeaderPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BorrowerRequestsHeaderPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.BorrowerRequestsHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.BorrowerRequestsHeaderPanel.Name = "BorrowerRequestsHeaderPanel";
            this.BorrowerRequestsHeaderPanel.Size = new System.Drawing.Size(970, 58);
            this.BorrowerRequestsHeaderPanel.TabIndex = 0;
            // 
            // lblBorrowerRequestsHeaderTitle
            // 
            this.lblBorrowerRequestsHeaderTitle.AutoSize = true;
            this.lblBorrowerRequestsHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblBorrowerRequestsHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBorrowerRequestsHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblBorrowerRequestsHeaderTitle.Location = new System.Drawing.Point(20, 12);
            this.lblBorrowerRequestsHeaderTitle.Name = "lblBorrowerRequestsHeaderTitle";
            this.lblBorrowerRequestsHeaderTitle.Size = new System.Drawing.Size(188, 30);
            this.lblBorrowerRequestsHeaderTitle.TabIndex = 0;
            this.lblBorrowerRequestsHeaderTitle.Text = "Borrow Requests";
            this.lblBorrowerRequestsHeaderTitle.UseMnemonic = false;
            // 
            // BorrowerRequestsContentPanel
            // 
            this.BorrowerRequestsContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.BorrowerRequestsContentPanel.Controls.Add(this.lblBorrowerRequestsDescription);
            this.BorrowerRequestsContentPanel.Controls.Add(this.panelTotalRequests);
            this.BorrowerRequestsContentPanel.Controls.Add(this.panelPendingRequests);
            this.BorrowerRequestsContentPanel.Controls.Add(this.panelApprovedRequests);
            this.BorrowerRequestsContentPanel.Controls.Add(this.panelRejectedRequests);
            this.BorrowerRequestsContentPanel.Controls.Add(this.lblSearchRequest);
            this.BorrowerRequestsContentPanel.Controls.Add(this.txtSearchRequest);
            this.BorrowerRequestsContentPanel.Controls.Add(this.lblRequestStatus);
            this.BorrowerRequestsContentPanel.Controls.Add(this.cmbRequestStatus);
            this.BorrowerRequestsContentPanel.Controls.Add(this.lblRequestDateRange);
            this.BorrowerRequestsContentPanel.Controls.Add(this.cmbRequestDateRange);
            this.BorrowerRequestsContentPanel.Controls.Add(this.btnRefreshRequests);
            this.BorrowerRequestsContentPanel.Controls.Add(this.panelBorrowRequestTableCard);
            this.BorrowerRequestsContentPanel.Controls.Add(this.btnBack);
            this.BorrowerRequestsContentPanel.Controls.Add(this.btnViewDetails);
            this.BorrowerRequestsContentPanel.Controls.Add(this.btnApproveRequest);
            this.BorrowerRequestsContentPanel.Controls.Add(this.btnRejectRequest);
            this.BorrowerRequestsContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BorrowerRequestsContentPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BorrowerRequestsContentPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.BorrowerRequestsContentPanel.Location = new System.Drawing.Point(0, 58);
            this.BorrowerRequestsContentPanel.Name = "BorrowerRequestsContentPanel";
            this.BorrowerRequestsContentPanel.Size = new System.Drawing.Size(970, 528);
            this.BorrowerRequestsContentPanel.TabIndex = 1;
            // 
            // lblBorrowerRequestsDescription
            // 
            this.lblBorrowerRequestsDescription.AutoSize = true;
            this.lblBorrowerRequestsDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblBorrowerRequestsDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBorrowerRequestsDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblBorrowerRequestsDescription.Location = new System.Drawing.Point(18, 10);
            this.lblBorrowerRequestsDescription.Name = "lblBorrowerRequestsDescription";
            this.lblBorrowerRequestsDescription.Size = new System.Drawing.Size(341, 15);
            this.lblBorrowerRequestsDescription.TabIndex = 0;
            this.lblBorrowerRequestsDescription.Text = "Review borrower requests and manage equipment reservations.";
            this.lblBorrowerRequestsDescription.UseMnemonic = false;
            // 
            // panelTotalRequests
            // 
            this.panelTotalRequests.BackColor = System.Drawing.Color.White;
            this.panelTotalRequests.Controls.Add(this.panelTotalRequestsColor);
            this.panelTotalRequests.Controls.Add(this.lblTotalRequestsTitle);
            this.panelTotalRequests.Controls.Add(this.lblTotalRequestsCount);
            this.panelTotalRequests.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelTotalRequests.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelTotalRequests.Location = new System.Drawing.Point(14, 38);
            this.panelTotalRequests.Name = "panelTotalRequests";
            this.panelTotalRequests.Size = new System.Drawing.Size(220, 68);
            this.panelTotalRequests.TabIndex = 1;
            // 
            // panelTotalRequestsColor
            // 
            this.panelTotalRequestsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.panelTotalRequestsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelTotalRequestsColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelTotalRequestsColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelTotalRequestsColor.Location = new System.Drawing.Point(0, 0);
            this.panelTotalRequestsColor.Name = "panelTotalRequestsColor";
            this.panelTotalRequestsColor.Size = new System.Drawing.Size(5, 68);
            this.panelTotalRequestsColor.TabIndex = 0;
            // 
            // lblTotalRequestsTitle
            // 
            this.lblTotalRequestsTitle.AutoSize = true;
            this.lblTotalRequestsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalRequestsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRequestsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblTotalRequestsTitle.Location = new System.Drawing.Point(16, 8);
            this.lblTotalRequestsTitle.Name = "lblTotalRequestsTitle";
            this.lblTotalRequestsTitle.Size = new System.Drawing.Size(83, 15);
            this.lblTotalRequestsTitle.TabIndex = 1;
            this.lblTotalRequestsTitle.Text = "Total Requests";
            this.lblTotalRequestsTitle.UseMnemonic = false;
            // 
            // lblTotalRequestsCount
            // 
            this.lblTotalRequestsCount.AutoSize = true;
            this.lblTotalRequestsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalRequestsCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRequestsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblTotalRequestsCount.Location = new System.Drawing.Point(16, 29);
            this.lblTotalRequestsCount.Name = "lblTotalRequestsCount";
            this.lblTotalRequestsCount.Size = new System.Drawing.Size(35, 41);
            this.lblTotalRequestsCount.TabIndex = 2;
            this.lblTotalRequestsCount.Text = "0";
            this.lblTotalRequestsCount.UseMnemonic = false;
            // 
            // panelPendingRequests
            // 
            this.panelPendingRequests.BackColor = System.Drawing.Color.White;
            this.panelPendingRequests.Controls.Add(this.panelPendingRequestsColor);
            this.panelPendingRequests.Controls.Add(this.lblPendingRequestsTitle);
            this.panelPendingRequests.Controls.Add(this.lblPendingRequestsCount);
            this.panelPendingRequests.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelPendingRequests.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelPendingRequests.Location = new System.Drawing.Point(250, 38);
            this.panelPendingRequests.Name = "panelPendingRequests";
            this.panelPendingRequests.Size = new System.Drawing.Size(220, 68);
            this.panelPendingRequests.TabIndex = 2;
            // 
            // panelPendingRequestsColor
            // 
            this.panelPendingRequestsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.panelPendingRequestsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelPendingRequestsColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelPendingRequestsColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelPendingRequestsColor.Location = new System.Drawing.Point(0, 0);
            this.panelPendingRequestsColor.Name = "panelPendingRequestsColor";
            this.panelPendingRequestsColor.Size = new System.Drawing.Size(5, 68);
            this.panelPendingRequestsColor.TabIndex = 0;
            // 
            // lblPendingRequestsTitle
            // 
            this.lblPendingRequestsTitle.AutoSize = true;
            this.lblPendingRequestsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPendingRequestsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendingRequestsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblPendingRequestsTitle.Location = new System.Drawing.Point(16, 8);
            this.lblPendingRequestsTitle.Name = "lblPendingRequestsTitle";
            this.lblPendingRequestsTitle.Size = new System.Drawing.Size(101, 15);
            this.lblPendingRequestsTitle.TabIndex = 1;
            this.lblPendingRequestsTitle.Text = "Pending Requests";
            this.lblPendingRequestsTitle.UseMnemonic = false;
            // 
            // lblPendingRequestsCount
            // 
            this.lblPendingRequestsCount.AutoSize = true;
            this.lblPendingRequestsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblPendingRequestsCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendingRequestsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblPendingRequestsCount.Location = new System.Drawing.Point(16, 29);
            this.lblPendingRequestsCount.Name = "lblPendingRequestsCount";
            this.lblPendingRequestsCount.Size = new System.Drawing.Size(35, 41);
            this.lblPendingRequestsCount.TabIndex = 2;
            this.lblPendingRequestsCount.Text = "0";
            this.lblPendingRequestsCount.UseMnemonic = false;
            // 
            // panelApprovedRequests
            // 
            this.panelApprovedRequests.BackColor = System.Drawing.Color.White;
            this.panelApprovedRequests.Controls.Add(this.panelApprovedRequestsColor);
            this.panelApprovedRequests.Controls.Add(this.lblApprovedRequestsTitle);
            this.panelApprovedRequests.Controls.Add(this.lblApprovedRequestsCount);
            this.panelApprovedRequests.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelApprovedRequests.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelApprovedRequests.Location = new System.Drawing.Point(486, 38);
            this.panelApprovedRequests.Name = "panelApprovedRequests";
            this.panelApprovedRequests.Size = new System.Drawing.Size(220, 68);
            this.panelApprovedRequests.TabIndex = 3;
            // 
            // panelApprovedRequestsColor
            // 
            this.panelApprovedRequestsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(69)))));
            this.panelApprovedRequestsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelApprovedRequestsColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelApprovedRequestsColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelApprovedRequestsColor.Location = new System.Drawing.Point(0, 0);
            this.panelApprovedRequestsColor.Name = "panelApprovedRequestsColor";
            this.panelApprovedRequestsColor.Size = new System.Drawing.Size(5, 68);
            this.panelApprovedRequestsColor.TabIndex = 0;
            // 
            // lblApprovedRequestsTitle
            // 
            this.lblApprovedRequestsTitle.AutoSize = true;
            this.lblApprovedRequestsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblApprovedRequestsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApprovedRequestsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblApprovedRequestsTitle.Location = new System.Drawing.Point(16, 8);
            this.lblApprovedRequestsTitle.Name = "lblApprovedRequestsTitle";
            this.lblApprovedRequestsTitle.Size = new System.Drawing.Size(109, 15);
            this.lblApprovedRequestsTitle.TabIndex = 1;
            this.lblApprovedRequestsTitle.Text = "Approved Requests";
            this.lblApprovedRequestsTitle.UseMnemonic = false;
            // 
            // lblApprovedRequestsCount
            // 
            this.lblApprovedRequestsCount.AutoSize = true;
            this.lblApprovedRequestsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblApprovedRequestsCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApprovedRequestsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblApprovedRequestsCount.Location = new System.Drawing.Point(16, 29);
            this.lblApprovedRequestsCount.Name = "lblApprovedRequestsCount";
            this.lblApprovedRequestsCount.Size = new System.Drawing.Size(35, 41);
            this.lblApprovedRequestsCount.TabIndex = 2;
            this.lblApprovedRequestsCount.Text = "0";
            this.lblApprovedRequestsCount.UseMnemonic = false;
            // 
            // panelRejectedRequests
            // 
            this.panelRejectedRequests.BackColor = System.Drawing.Color.White;
            this.panelRejectedRequests.Controls.Add(this.panelRejectedRequestsColor);
            this.panelRejectedRequests.Controls.Add(this.lblRejectedRequestsTitle);
            this.panelRejectedRequests.Controls.Add(this.lblRejectedRequestsCount);
            this.panelRejectedRequests.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelRejectedRequests.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelRejectedRequests.Location = new System.Drawing.Point(722, 38);
            this.panelRejectedRequests.Name = "panelRejectedRequests";
            this.panelRejectedRequests.Size = new System.Drawing.Size(220, 68);
            this.panelRejectedRequests.TabIndex = 4;
            // 
            // panelRejectedRequestsColor
            // 
            this.panelRejectedRequestsColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(35)))), ((int)(((byte)(24)))));
            this.panelRejectedRequestsColor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelRejectedRequestsColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelRejectedRequestsColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelRejectedRequestsColor.Location = new System.Drawing.Point(0, 0);
            this.panelRejectedRequestsColor.Name = "panelRejectedRequestsColor";
            this.panelRejectedRequestsColor.Size = new System.Drawing.Size(5, 68);
            this.panelRejectedRequestsColor.TabIndex = 0;
            // 
            // lblRejectedRequestsTitle
            // 
            this.lblRejectedRequestsTitle.AutoSize = true;
            this.lblRejectedRequestsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblRejectedRequestsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRejectedRequestsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblRejectedRequestsTitle.Location = new System.Drawing.Point(16, 8);
            this.lblRejectedRequestsTitle.Name = "lblRejectedRequestsTitle";
            this.lblRejectedRequestsTitle.Size = new System.Drawing.Size(102, 15);
            this.lblRejectedRequestsTitle.TabIndex = 1;
            this.lblRejectedRequestsTitle.Text = "Rejected Requests";
            this.lblRejectedRequestsTitle.UseMnemonic = false;
            // 
            // lblRejectedRequestsCount
            // 
            this.lblRejectedRequestsCount.AutoSize = true;
            this.lblRejectedRequestsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblRejectedRequestsCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRejectedRequestsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblRejectedRequestsCount.Location = new System.Drawing.Point(16, 29);
            this.lblRejectedRequestsCount.Name = "lblRejectedRequestsCount";
            this.lblRejectedRequestsCount.Size = new System.Drawing.Size(35, 41);
            this.lblRejectedRequestsCount.TabIndex = 2;
            this.lblRejectedRequestsCount.Text = "0";
            this.lblRejectedRequestsCount.UseMnemonic = false;
            // 
            // lblSearchRequest
            // 
            this.lblSearchRequest.AutoSize = true;
            this.lblSearchRequest.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchRequest.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchRequest.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblSearchRequest.Location = new System.Drawing.Point(14, 119);
            this.lblSearchRequest.Name = "lblSearchRequest";
            this.lblSearchRequest.Size = new System.Drawing.Size(94, 15);
            this.lblSearchRequest.TabIndex = 5;
            this.lblSearchRequest.Text = "Search Request";
            this.lblSearchRequest.UseMnemonic = false;
            // 
            // txtSearchRequest
            // 
            this.txtSearchRequest.AccessibleName = "Search by request ID, borrower name or email";
            this.txtSearchRequest.BackColor = System.Drawing.Color.White;
            this.txtSearchRequest.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchRequest.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchRequest.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtSearchRequest.Location = new System.Drawing.Point(14, 138);
            this.txtSearchRequest.Name = "txtSearchRequest";
            this.txtSearchRequest.Size = new System.Drawing.Size(270, 23);
            this.txtSearchRequest.TabIndex = 6;
            // 
            // lblRequestStatus
            // 
            this.lblRequestStatus.AutoSize = true;
            this.lblRequestStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblRequestStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRequestStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblRequestStatus.Location = new System.Drawing.Point(304, 119);
            this.lblRequestStatus.Name = "lblRequestStatus";
            this.lblRequestStatus.Size = new System.Drawing.Size(42, 15);
            this.lblRequestStatus.TabIndex = 7;
            this.lblRequestStatus.Text = "Status";
            this.lblRequestStatus.UseMnemonic = false;
            // 
            // cmbRequestStatus
            // 
            this.cmbRequestStatus.AccessibleName = "Status";
            this.cmbRequestStatus.BackColor = System.Drawing.Color.White;
            this.cmbRequestStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRequestStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbRequestStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbRequestStatus.FormattingEnabled = true;
            this.cmbRequestStatus.Items.AddRange(new object[] {
            "All Status",
            "Pending",
            "Approved",
            "Rejected"});
            this.cmbRequestStatus.Location = new System.Drawing.Point(304, 138);
            this.cmbRequestStatus.Name = "cmbRequestStatus";
            this.cmbRequestStatus.Size = new System.Drawing.Size(190, 23);
            this.cmbRequestStatus.TabIndex = 8;
            // 
            // lblRequestDateRange
            // 
            this.lblRequestDateRange.AutoSize = true;
            this.lblRequestDateRange.BackColor = System.Drawing.Color.Transparent;
            this.lblRequestDateRange.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRequestDateRange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblRequestDateRange.Location = new System.Drawing.Point(514, 119);
            this.lblRequestDateRange.Name = "lblRequestDateRange";
            this.lblRequestDateRange.Size = new System.Drawing.Size(72, 15);
            this.lblRequestDateRange.TabIndex = 9;
            this.lblRequestDateRange.Text = "Date Range";
            this.lblRequestDateRange.UseMnemonic = false;
            // 
            // cmbRequestDateRange
            // 
            this.cmbRequestDateRange.AccessibleName = "Date range";
            this.cmbRequestDateRange.BackColor = System.Drawing.Color.White;
            this.cmbRequestDateRange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRequestDateRange.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbRequestDateRange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbRequestDateRange.FormattingEnabled = true;
            this.cmbRequestDateRange.Items.AddRange(new object[] {
            "All Time",
            "Last 30 Days",
            "Last 90 Days",
            "This Year"});
            this.cmbRequestDateRange.Location = new System.Drawing.Point(514, 138);
            this.cmbRequestDateRange.Name = "cmbRequestDateRange";
            this.cmbRequestDateRange.Size = new System.Drawing.Size(190, 23);
            this.cmbRequestDateRange.TabIndex = 10;
            // 
            // btnRefreshRequests
            // 
            this.btnRefreshRequests.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshRequests.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            this.btnRefreshRequests.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshRequests.FlatAppearance.BorderSize = 0;
            this.btnRefreshRequests.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            this.btnRefreshRequests.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(71)))), ((int)(((byte)(125)))));
            this.btnRefreshRequests.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshRequests.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshRequests.ForeColor = System.Drawing.Color.White;
            this.btnRefreshRequests.Location = new System.Drawing.Point(826, 138);
            this.btnRefreshRequests.Name = "btnRefreshRequests";
            this.btnRefreshRequests.Size = new System.Drawing.Size(130, 32);
            this.btnRefreshRequests.TabIndex = 11;
            this.btnRefreshRequests.Text = "Refresh";
            this.btnRefreshRequests.UseVisualStyleBackColor = false;
            // 
            // panelBorrowRequestTableCard
            // 
            this.panelBorrowRequestTableCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelBorrowRequestTableCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.panelBorrowRequestTableCard.Controls.Add(this.borrowerRequestsDataGridView);
            this.panelBorrowRequestTableCard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelBorrowRequestTableCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.panelBorrowRequestTableCard.Location = new System.Drawing.Point(14, 179);
            this.panelBorrowRequestTableCard.Name = "panelBorrowRequestTableCard";
            this.panelBorrowRequestTableCard.Size = new System.Drawing.Size(942, 255);
            this.panelBorrowRequestTableCard.TabIndex = 12;
            // 
            // borrowerRequestsDataGridView
            // 
            this.borrowerRequestsDataGridView.AccessibleName = "Borrow requests";
            this.borrowerRequestsDataGridView.AllowUserToAddRows = false;
            this.borrowerRequestsDataGridView.AllowUserToDeleteRows = false;
            this.borrowerRequestsDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.borrowerRequestsDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.borrowerRequestsDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.borrowerRequestsDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.borrowerRequestsDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.borrowerRequestsDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.borrowerRequestsDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(6, 0, 3, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.borrowerRequestsDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.borrowerRequestsDataGridView.ColumnHeadersHeight = 35;
            this.borrowerRequestsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.borrowerRequestsDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRequestID,
            this.colBorrowerName,
            this.colEquipmentItems,
            this.colTotalQuantity,
            this.colSubmittedDate,
            this.colCollectionDate,
            this.colProposedReturnDate,
            this.colStatus});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(6, 0, 3, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.borrowerRequestsDataGridView.DefaultCellStyle = dataGridViewCellStyle3;
            this.borrowerRequestsDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.borrowerRequestsDataGridView.EnableHeadersVisualStyles = false;
            this.borrowerRequestsDataGridView.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.borrowerRequestsDataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.borrowerRequestsDataGridView.Location = new System.Drawing.Point(0, 0);
            this.borrowerRequestsDataGridView.MultiSelect = false;
            this.borrowerRequestsDataGridView.Name = "borrowerRequestsDataGridView";
            this.borrowerRequestsDataGridView.ReadOnly = true;
            this.borrowerRequestsDataGridView.RowHeadersVisible = false;
            this.borrowerRequestsDataGridView.RowTemplate.Height = 30;
            this.borrowerRequestsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.borrowerRequestsDataGridView.Size = new System.Drawing.Size(942, 255);
            this.borrowerRequestsDataGridView.TabIndex = 0;
            // 
            // colRequestID
            // 
            this.colRequestID.FillWeight = 90F;
            this.colRequestID.HeaderText = "Request ID";
            this.colRequestID.MinimumWidth = 68;
            this.colRequestID.Name = "colRequestID";
            this.colRequestID.ReadOnly = true;
            this.colRequestID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colBorrowerName
            // 
            this.colBorrowerName.FillWeight = 114F;
            this.colBorrowerName.HeaderText = "Borrower";
            this.colBorrowerName.MinimumWidth = 68;
            this.colBorrowerName.Name = "colBorrowerName";
            this.colBorrowerName.ReadOnly = true;
            this.colBorrowerName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colEquipmentItems
            // 
            this.colEquipmentItems.FillWeight = 157F;
            this.colEquipmentItems.HeaderText = "Equipment Items";
            this.colEquipmentItems.MinimumWidth = 68;
            this.colEquipmentItems.Name = "colEquipmentItems";
            this.colEquipmentItems.ReadOnly = true;
            this.colEquipmentItems.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colTotalQuantity
            // 
            this.colTotalQuantity.FillWeight = 83F;
            this.colTotalQuantity.HeaderText = "Quantity";
            this.colTotalQuantity.MinimumWidth = 68;
            this.colTotalQuantity.Name = "colTotalQuantity";
            this.colTotalQuantity.ReadOnly = true;
            this.colTotalQuantity.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSubmittedDate
            // 
            this.colSubmittedDate.FillWeight = 120F;
            this.colSubmittedDate.HeaderText = "Submitted Date";
            this.colSubmittedDate.MinimumWidth = 68;
            this.colSubmittedDate.Name = "colSubmittedDate";
            this.colSubmittedDate.ReadOnly = true;
            this.colSubmittedDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colCollectionDate
            // 
            this.colCollectionDate.FillWeight = 118F;
            this.colCollectionDate.HeaderText = "Collection Date";
            this.colCollectionDate.MinimumWidth = 68;
            this.colCollectionDate.Name = "colCollectionDate";
            this.colCollectionDate.ReadOnly = true;
            this.colCollectionDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colProposedReturnDate
            // 
            this.colProposedReturnDate.FillWeight = 135F;
            this.colProposedReturnDate.HeaderText = "Proposed Return";
            this.colProposedReturnDate.MinimumWidth = 68;
            this.colProposedReturnDate.Name = "colProposedReturnDate";
            this.colProposedReturnDate.ReadOnly = true;
            this.colProposedReturnDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 125F;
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
            this.btnViewDetails.Location = new System.Drawing.Point(550, 454);
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Size = new System.Drawing.Size(120, 38);
            this.btnViewDetails.TabIndex = 14;
            this.btnViewDetails.Text = "View Details";
            this.btnViewDetails.UseVisualStyleBackColor = false;
            // 
            // btnApproveRequest
            // 
            this.btnApproveRequest.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApproveRequest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(69)))));
            this.btnApproveRequest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApproveRequest.Enabled = false;
            this.btnApproveRequest.FlatAppearance.BorderSize = 0;
            this.btnApproveRequest.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(66)))), ((int)(((byte)(42)))));
            this.btnApproveRequest.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(85)))), ((int)(((byte)(54)))));
            this.btnApproveRequest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApproveRequest.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApproveRequest.ForeColor = System.Drawing.Color.White;
            this.btnApproveRequest.Location = new System.Drawing.Point(680, 454);
            this.btnApproveRequest.Name = "btnApproveRequest";
            this.btnApproveRequest.Size = new System.Drawing.Size(130, 38);
            this.btnApproveRequest.TabIndex = 15;
            this.btnApproveRequest.Text = "Approve";
            this.btnApproveRequest.UseVisualStyleBackColor = false;
            this.btnApproveRequest.Click += new System.EventHandler(this.btnApproveRequest_Click_1);
            // 
            // btnRejectRequest
            // 
            this.btnRejectRequest.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRejectRequest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(35)))), ((int)(((byte)(24)))));
            this.btnRejectRequest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRejectRequest.Enabled = false;
            this.btnRejectRequest.FlatAppearance.BorderSize = 0;
            this.btnRejectRequest.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(116)))), ((int)(((byte)(21)))), ((int)(((byte)(15)))));
            this.btnRejectRequest.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.btnRejectRequest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRejectRequest.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRejectRequest.ForeColor = System.Drawing.Color.White;
            this.btnRejectRequest.Location = new System.Drawing.Point(820, 454);
            this.btnRejectRequest.Name = "btnRejectRequest";
            this.btnRejectRequest.Size = new System.Drawing.Size(136, 38);
            this.btnRejectRequest.TabIndex = 16;
            this.btnRejectRequest.Text = "Reject";
            this.btnRejectRequest.UseVisualStyleBackColor = false;
            // 
            // BorrowerRequests
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.ClientSize = new System.Drawing.Size(970, 586);
            this.Controls.Add(this.BorrowerRequestsContentPanel);
            this.Controls.Add(this.BorrowerRequestsHeaderPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BorrowerRequests";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetFlow — Borrow Requests";
            this.Load += new System.EventHandler(this.BorrowerRequests_Load);
            this.BorrowerRequestsHeaderPanel.ResumeLayout(false);
            this.BorrowerRequestsHeaderPanel.PerformLayout();
            this.BorrowerRequestsContentPanel.ResumeLayout(false);
            this.BorrowerRequestsContentPanel.PerformLayout();
            this.panelTotalRequests.ResumeLayout(false);
            this.panelTotalRequests.PerformLayout();
            this.panelPendingRequests.ResumeLayout(false);
            this.panelPendingRequests.PerformLayout();
            this.panelApprovedRequests.ResumeLayout(false);
            this.panelApprovedRequests.PerformLayout();
            this.panelRejectedRequests.ResumeLayout(false);
            this.panelRejectedRequests.PerformLayout();
            this.panelBorrowRequestTableCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.borrowerRequestsDataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel BorrowerRequestsHeaderPanel;
        private System.Windows.Forms.Panel BorrowerRequestsContentPanel;
        private System.Windows.Forms.Label lblBorrowerRequestsHeaderTitle;
        private System.Windows.Forms.Label lblBorrowerRequestsDescription;
        private System.Windows.Forms.Panel panelTotalRequests;
        private System.Windows.Forms.Panel panelTotalRequestsColor;
        private System.Windows.Forms.Label lblTotalRequestsTitle;
        private System.Windows.Forms.Label lblTotalRequestsCount;
        private System.Windows.Forms.Panel panelPendingRequests;
        private System.Windows.Forms.Panel panelPendingRequestsColor;
        private System.Windows.Forms.Label lblPendingRequestsTitle;
        private System.Windows.Forms.Label lblPendingRequestsCount;
        private System.Windows.Forms.Panel panelApprovedRequests;
        private System.Windows.Forms.Panel panelApprovedRequestsColor;
        private System.Windows.Forms.Label lblApprovedRequestsTitle;
        private System.Windows.Forms.Label lblApprovedRequestsCount;
        private System.Windows.Forms.Panel panelRejectedRequests;
        private System.Windows.Forms.Panel panelRejectedRequestsColor;
        private System.Windows.Forms.Label lblRejectedRequestsTitle;
        private System.Windows.Forms.Label lblRejectedRequestsCount;
        private System.Windows.Forms.Label lblSearchRequest;
        private System.Windows.Forms.TextBox txtSearchRequest;
        private System.Windows.Forms.Label lblRequestStatus;
        private System.Windows.Forms.ComboBox cmbRequestStatus;
        private System.Windows.Forms.Label lblRequestDateRange;
        private System.Windows.Forms.ComboBox cmbRequestDateRange;
        private System.Windows.Forms.Button btnRefreshRequests;
        private System.Windows.Forms.Panel panelBorrowRequestTableCard;
        private System.Windows.Forms.DataGridView borrowerRequestsDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRequestID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBorrowerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEquipmentItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotalQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubmittedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCollectionDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProposedReturnDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnViewDetails;
        private System.Windows.Forms.Button btnApproveRequest;
        private System.Windows.Forms.Button btnRejectRequest;
    }
}


