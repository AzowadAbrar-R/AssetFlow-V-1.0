namespace p
{
    partial class StaffRequests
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.StaffContentPanel = new System.Windows.Forms.Panel();
            this.lblStaffRequestsDescription = new System.Windows.Forms.Label();
            this.lblSearchApplicant = new System.Windows.Forms.Label();
            this.txtSearchApplicant = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.staffRequestsDataGridView = new System.Windows.Forms.DataGridView();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnViewDetails = new System.Windows.Forms.Button();
            this.btnApprove = new System.Windows.Forms.Button();
            this.btnReject = new System.Windows.Forms.Button();
            this.StaffHeaderPanel = new System.Windows.Forms.Panel();
            this.lblStaffRequestsTitle = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.StaffContentPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.staffRequestsDataGridView)).BeginInit();
            this.StaffHeaderPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.StaffContentPanel);
            this.panel1.Controls.Add(this.StaffHeaderPanel);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(970, 586);
            this.panel1.TabIndex = 0;
            // 
            // StaffContentPanel
            // 
            this.StaffContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.StaffContentPanel.Controls.Add(this.lblStaffRequestsDescription);
            this.StaffContentPanel.Controls.Add(this.lblSearchApplicant);
            this.StaffContentPanel.Controls.Add(this.txtSearchApplicant);
            this.StaffContentPanel.Controls.Add(this.lblStatus);
            this.StaffContentPanel.Controls.Add(this.cmbStatus);
            this.StaffContentPanel.Controls.Add(this.btnRefresh);
            this.StaffContentPanel.Controls.Add(this.staffRequestsDataGridView);
            this.StaffContentPanel.Controls.Add(this.btnBack);
            this.StaffContentPanel.Controls.Add(this.btnViewDetails);
            this.StaffContentPanel.Controls.Add(this.btnApprove);
            this.StaffContentPanel.Controls.Add(this.btnReject);
            this.StaffContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.StaffContentPanel.Location = new System.Drawing.Point(0, 52);
            this.StaffContentPanel.Margin = new System.Windows.Forms.Padding(2);
            this.StaffContentPanel.Name = "StaffContentPanel";
            this.StaffContentPanel.Size = new System.Drawing.Size(970, 534);
            this.StaffContentPanel.TabIndex = 2;
            // 
            // lblStaffRequestsDescription
            // 
            this.lblStaffRequestsDescription.AutoSize = true;
            this.lblStaffRequestsDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblStaffRequestsDescription.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblStaffRequestsDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblStaffRequestsDescription.Location = new System.Drawing.Point(15, 10);
            this.lblStaffRequestsDescription.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStaffRequestsDescription.Name = "lblStaffRequestsDescription";
            this.lblStaffRequestsDescription.Size = new System.Drawing.Size(318, 20);
            this.lblStaffRequestsDescription.TabIndex = 0;
            this.lblStaffRequestsDescription.Text = "Review and manage staff registration requests.";
            // 
            // lblSearchApplicant
            // 
            this.lblSearchApplicant.AutoSize = true;
            this.lblSearchApplicant.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchApplicant.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSearchApplicant.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblSearchApplicant.Location = new System.Drawing.Point(15, 41);
            this.lblSearchApplicant.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSearchApplicant.Name = "lblSearchApplicant";
            this.lblSearchApplicant.Size = new System.Drawing.Size(126, 20);
            this.lblSearchApplicant.TabIndex = 1;
            this.lblSearchApplicant.Text = "Search Applicant";
            // 
            // txtSearchApplicant
            // 
            this.txtSearchApplicant.AccessibleName = "Search Applicant";
            this.txtSearchApplicant.BackColor = System.Drawing.Color.White;
            this.txtSearchApplicant.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchApplicant.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtSearchApplicant.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtSearchApplicant.Location = new System.Drawing.Point(15, 62);
            this.txtSearchApplicant.Margin = new System.Windows.Forms.Padding(2);
            this.txtSearchApplicant.Name = "txtSearchApplicant";
            this.txtSearchApplicant.Size = new System.Drawing.Size(274, 29);
            this.txtSearchApplicant.TabIndex = 2;
            this.txtSearchApplicant.TextChanged += new System.EventHandler(this.txtSearchApplicant_TextChanged_1);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblStatus.Location = new System.Drawing.Point(308, 41);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(53, 20);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = "Status";
            // 
            // cmbStatus
            // 
            this.cmbStatus.AccessibleName = "Status";
            this.cmbStatus.BackColor = System.Drawing.Color.White;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "All Status",
            "Pending",
            "Approved",
            "Rejected"});
            this.cmbStatus.Location = new System.Drawing.Point(308, 62);
            this.cmbStatus.Margin = new System.Windows.Forms.Padding(2);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(181, 29);
            this.cmbStatus.TabIndex = 4;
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
            this.btnRefresh.Location = new System.Drawing.Point(858, 59);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(2);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(98, 28);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // staffRequestsDataGridView
            // 
            this.staffRequestsDataGridView.AccessibleName = "Staff registration requests";
            this.staffRequestsDataGridView.AllowUserToAddRows = false;
            this.staffRequestsDataGridView.AllowUserToDeleteRows = false;
            this.staffRequestsDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(249)))));
            this.staffRequestsDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.staffRequestsDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.staffRequestsDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.staffRequestsDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.staffRequestsDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.staffRequestsDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.staffRequestsDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.staffRequestsDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.staffRequestsDataGridView.ColumnHeadersHeight = 40;
            this.staffRequestsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(90)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.staffRequestsDataGridView.DefaultCellStyle = dataGridViewCellStyle3;
            this.staffRequestsDataGridView.EnableHeadersVisualStyles = false;
            this.staffRequestsDataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.staffRequestsDataGridView.Location = new System.Drawing.Point(15, 114);
            this.staffRequestsDataGridView.Margin = new System.Windows.Forms.Padding(2);
            this.staffRequestsDataGridView.MultiSelect = false;
            this.staffRequestsDataGridView.Name = "staffRequestsDataGridView";
            this.staffRequestsDataGridView.ReadOnly = true;
            this.staffRequestsDataGridView.RowHeadersVisible = false;
            this.staffRequestsDataGridView.RowHeadersWidth = 51;
            this.staffRequestsDataGridView.RowTemplate.Height = 36;
            this.staffRequestsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.staffRequestsDataGridView.Size = new System.Drawing.Size(940, 349);
            this.staffRequestsDataGridView.TabIndex = 6;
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
            this.btnBack.Location = new System.Drawing.Point(15, 483);
            this.btnBack.Margin = new System.Windows.Forms.Padding(2);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(129, 34);
            this.btnBack.TabIndex = 7;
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
            this.btnViewDetails.Location = new System.Drawing.Point(538, 483);
            this.btnViewDetails.Margin = new System.Windows.Forms.Padding(2);
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Size = new System.Drawing.Size(129, 34);
            this.btnViewDetails.TabIndex = 8;
            this.btnViewDetails.Text = "View Details";
            this.btnViewDetails.UseVisualStyleBackColor = false;
            // 
            // btnApprove
            // 
            this.btnApprove.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApprove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(107)))), ((int)(((byte)(69)))));
            this.btnApprove.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApprove.FlatAppearance.BorderSize = 0;
            this.btnApprove.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(66)))), ((int)(((byte)(42)))));
            this.btnApprove.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(85)))), ((int)(((byte)(54)))));
            this.btnApprove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApprove.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnApprove.ForeColor = System.Drawing.Color.White;
            this.btnApprove.Location = new System.Drawing.Point(682, 483);
            this.btnApprove.Margin = new System.Windows.Forms.Padding(2);
            this.btnApprove.Name = "btnApprove";
            this.btnApprove.Size = new System.Drawing.Size(129, 34);
            this.btnApprove.TabIndex = 9;
            this.btnApprove.Text = "Approve";
            this.btnApprove.UseVisualStyleBackColor = false;
            // 
            // btnReject
            // 
            this.btnReject.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReject.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(35)))), ((int)(((byte)(24)))));
            this.btnReject.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReject.FlatAppearance.BorderSize = 0;
            this.btnReject.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(116)))), ((int)(((byte)(21)))), ((int)(((byte)(15)))));
            this.btnReject.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.btnReject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReject.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnReject.ForeColor = System.Drawing.Color.White;
            this.btnReject.Location = new System.Drawing.Point(826, 483);
            this.btnReject.Margin = new System.Windows.Forms.Padding(2);
            this.btnReject.Name = "btnReject";
            this.btnReject.Size = new System.Drawing.Size(129, 34);
            this.btnReject.TabIndex = 10;
            this.btnReject.Text = "Reject";
            this.btnReject.UseVisualStyleBackColor = false;
            // 
            // StaffHeaderPanel
            // 
            this.StaffHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.StaffHeaderPanel.Controls.Add(this.lblStaffRequestsTitle);
            this.StaffHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.StaffHeaderPanel.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.StaffHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.StaffHeaderPanel.Margin = new System.Windows.Forms.Padding(2);
            this.StaffHeaderPanel.Name = "StaffHeaderPanel";
            this.StaffHeaderPanel.Size = new System.Drawing.Size(970, 52);
            this.StaffHeaderPanel.TabIndex = 1;
            // 
            // lblStaffRequestsTitle
            // 
            this.lblStaffRequestsTitle.AutoSize = true;
            this.lblStaffRequestsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblStaffRequestsTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblStaffRequestsTitle.ForeColor = System.Drawing.Color.White;
            this.lblStaffRequestsTitle.Location = new System.Drawing.Point(15, 11);
            this.lblStaffRequestsTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStaffRequestsTitle.Name = "lblStaffRequestsTitle";
            this.lblStaffRequestsTitle.Size = new System.Drawing.Size(303, 31);
            this.lblStaffRequestsTitle.TabIndex = 0;
            this.lblStaffRequestsTitle.Text = "Staff Registration Requests";
            // 
            // StaffRequests
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(970, 586);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "StaffRequests";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "StaffRequests";
            this.Load += new System.EventHandler(this.StaffRequests_Load);
            this.panel1.ResumeLayout(false);
            this.StaffContentPanel.ResumeLayout(false);
            this.StaffContentPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.staffRequestsDataGridView)).EndInit();
            this.StaffHeaderPanel.ResumeLayout(false);
            this.StaffHeaderPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel StaffContentPanel;
        private System.Windows.Forms.Label lblStaffRequestsDescription;
        private System.Windows.Forms.Label lblSearchApplicant;
        private System.Windows.Forms.TextBox txtSearchApplicant;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView staffRequestsDataGridView;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnViewDetails;
        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.Button btnReject;
        private System.Windows.Forms.Panel StaffHeaderPanel;
        private System.Windows.Forms.Label lblStaffRequestsTitle;
    }
}