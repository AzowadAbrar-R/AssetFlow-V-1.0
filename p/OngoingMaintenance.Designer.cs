using System;
using System.Drawing;
using System.Windows.Forms;

namespace p
{
    partial class OngoingMaintenance
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.TechnicianOngoingHeaderPanel = new System.Windows.Forms.Panel();
            this.TechnicianlblOngoingHeaderTitle = new System.Windows.Forms.Label();
            this.TechnicianOngoingContentPanel = new System.Windows.Forms.Panel();
            this.TechnicianlblOngoingSubtitle = new System.Windows.Forms.Label();
            this.TechniciandgvOngoingTickets = new System.Windows.Forms.DataGridView();
            this.TechnicianpanelOngoingTicketDetails = new System.Windows.Forms.Panel();
            this.TechnicianlblOngoingTitle = new System.Windows.Forms.Label();
            this.TechnicianlblSelectedTicketInfo = new System.Windows.Forms.Label();
            this.technicianlblDetailProblem = new System.Windows.Forms.Label();
            this.TechnicianlblDiagnosis = new System.Windows.Forms.Label();
            this.TechniciantxtDiagnosis = new System.Windows.Forms.TextBox();
            this.TechnicianlblRepairDetails = new System.Windows.Forms.Label();
            this.TechniciantxtRepairDetails = new System.Windows.Forms.TextBox();
            this.TechnicianlblPartsReplaced = new System.Windows.Forms.Label();
            this.TechniciantxtPartsReplaced = new System.Windows.Forms.TextBox();
            this.TechnicianlblWorkDate = new System.Windows.Forms.Label();
            this.TechniciandtpWorkDate = new System.Windows.Forms.DateTimePicker();
            this.TechnicianlblTestingResult = new System.Windows.Forms.Label();
            this.TechniciancmbTestingResult = new System.Windows.Forms.ComboBox();
            this.TechnicianlblTestingNotes = new System.Windows.Forms.Label();
            this.TechniciantxtTestingNotes = new System.Windows.Forms.TextBox();
            this.TechnicianbtnBack = new System.Windows.Forms.Button();
            this.TechnicianbtnSaveProgress = new System.Windows.Forms.Button();
            this.TechnicianbtnRecordRepairedHandover = new System.Windows.Forms.Button();
            this.TechnicianbtnMarkUnrepairable = new System.Windows.Forms.Button();
            this.TechnicianOngoingHeaderPanel.SuspendLayout();
            this.TechnicianOngoingContentPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TechniciandgvOngoingTickets)).BeginInit();
            this.TechnicianpanelOngoingTicketDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // TechnicianOngoingHeaderPanel
            // 
            this.TechnicianOngoingHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianOngoingHeaderPanel.Controls.Add(this.TechnicianlblOngoingHeaderTitle);
            this.TechnicianOngoingHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.TechnicianOngoingHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.TechnicianOngoingHeaderPanel.Name = "TechnicianOngoingHeaderPanel";
            this.TechnicianOngoingHeaderPanel.Size = new System.Drawing.Size(986, 60);
            this.TechnicianOngoingHeaderPanel.TabIndex = 0;
            // 
            // TechnicianlblOngoingHeaderTitle
            // 
            this.TechnicianlblOngoingHeaderTitle.AutoSize = true;
            this.TechnicianlblOngoingHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblOngoingHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblOngoingHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.TechnicianlblOngoingHeaderTitle.Location = new System.Drawing.Point(20, 13);
            this.TechnicianlblOngoingHeaderTitle.Name = "TechnicianlblOngoingHeaderTitle";
            this.TechnicianlblOngoingHeaderTitle.Size = new System.Drawing.Size(269, 32);
            this.TechnicianlblOngoingHeaderTitle.TabIndex = 0;
            this.TechnicianlblOngoingHeaderTitle.Text = "Ongoing Maintenance";
            // 
            // TechnicianOngoingContentPanel
            // 
            this.TechnicianOngoingContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.TechnicianOngoingContentPanel.Controls.Add(this.TechnicianlblOngoingSubtitle);
            this.TechnicianOngoingContentPanel.Controls.Add(this.TechniciandgvOngoingTickets);
            this.TechnicianOngoingContentPanel.Controls.Add(this.TechnicianpanelOngoingTicketDetails);
            this.TechnicianOngoingContentPanel.Controls.Add(this.TechnicianbtnBack);
            this.TechnicianOngoingContentPanel.Controls.Add(this.TechnicianbtnSaveProgress);
            this.TechnicianOngoingContentPanel.Controls.Add(this.TechnicianbtnRecordRepairedHandover);
            this.TechnicianOngoingContentPanel.Controls.Add(this.TechnicianbtnMarkUnrepairable);
            this.TechnicianOngoingContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TechnicianOngoingContentPanel.Location = new System.Drawing.Point(0, 60);
            this.TechnicianOngoingContentPanel.Name = "TechnicianOngoingContentPanel";
            this.TechnicianOngoingContentPanel.Size = new System.Drawing.Size(986, 565);
            this.TechnicianOngoingContentPanel.TabIndex = 1;
            // 
            // TechnicianlblOngoingSubtitle
            // 
            this.TechnicianlblOngoingSubtitle.AutoSize = true;
            this.TechnicianlblOngoingSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblOngoingSubtitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.TechnicianlblOngoingSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.TechnicianlblOngoingSubtitle.Location = new System.Drawing.Point(20, 12);
            this.TechnicianlblOngoingSubtitle.Name = "TechnicianlblOngoingSubtitle";
            this.TechnicianlblOngoingSubtitle.Size = new System.Drawing.Size(432, 20);
            this.TechnicianlblOngoingSubtitle.TabIndex = 0;
            this.TechnicianlblOngoingSubtitle.Text = "Record repair progress, testing results and equipment handover.";
            // 
            // TechniciandgvOngoingTickets
            // 
            this.TechniciandgvOngoingTickets.AllowUserToAddRows = false;
            this.TechniciandgvOngoingTickets.AllowUserToDeleteRows = false;
            this.TechniciandgvOngoingTickets.AllowUserToResizeColumns = false;
            this.TechniciandgvOngoingTickets.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(226)))), ((int)(((byte)(211)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechniciandgvOngoingTickets.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.TechniciandgvOngoingTickets.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TechniciandgvOngoingTickets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.TechniciandgvOngoingTickets.BackgroundColor = System.Drawing.Color.White;
            this.TechniciandgvOngoingTickets.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TechniciandgvOngoingTickets.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.TechniciandgvOngoingTickets.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.TechniciandgvOngoingTickets.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.TechniciandgvOngoingTickets.ColumnHeadersHeight = 36;
            this.TechniciandgvOngoingTickets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(226)))), ((int)(((byte)(211)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.TechniciandgvOngoingTickets.DefaultCellStyle = dataGridViewCellStyle3;
            this.TechniciandgvOngoingTickets.EnableHeadersVisualStyles = false;
            this.TechniciandgvOngoingTickets.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.TechniciandgvOngoingTickets.Location = new System.Drawing.Point(20, 45);
            this.TechniciandgvOngoingTickets.MultiSelect = false;
            this.TechniciandgvOngoingTickets.Name = "TechniciandgvOngoingTickets";
            this.TechniciandgvOngoingTickets.ReadOnly = true;
            this.TechniciandgvOngoingTickets.RowHeadersVisible = false;
            this.TechniciandgvOngoingTickets.RowTemplate.Height = 32;
            this.TechniciandgvOngoingTickets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.TechniciandgvOngoingTickets.Size = new System.Drawing.Size(946, 145);
            this.TechniciandgvOngoingTickets.TabIndex = 1;
            // 
            // TechnicianpanelOngoingTicketDetails
            // 
            this.TechnicianpanelOngoingTicketDetails.BackColor = System.Drawing.Color.White;
            this.TechnicianpanelOngoingTicketDetails.Controls.Add(this.TechnicianlblOngoingTitle);
            this.TechnicianpanelOngoingTicketDetails.Controls.Add(this.TechnicianlblSelectedTicketInfo);
            this.TechnicianpanelOngoingTicketDetails.Controls.Add(this.technicianlblDetailProblem);
            this.TechnicianpanelOngoingTicketDetails.Controls.Add(this.TechnicianlblDiagnosis);
            this.TechnicianpanelOngoingTicketDetails.Controls.Add(this.TechniciantxtDiagnosis);
            this.TechnicianpanelOngoingTicketDetails.Controls.Add(this.TechnicianlblRepairDetails);
            this.TechnicianpanelOngoingTicketDetails.Controls.Add(this.TechniciantxtRepairDetails);
            this.TechnicianpanelOngoingTicketDetails.Controls.Add(this.TechnicianlblPartsReplaced);
            this.TechnicianpanelOngoingTicketDetails.Controls.Add(this.TechniciantxtPartsReplaced);
            this.TechnicianpanelOngoingTicketDetails.Controls.Add(this.TechnicianlblWorkDate);
            this.TechnicianpanelOngoingTicketDetails.Controls.Add(this.TechniciandtpWorkDate);
            this.TechnicianpanelOngoingTicketDetails.Controls.Add(this.TechnicianlblTestingResult);
            this.TechnicianpanelOngoingTicketDetails.Controls.Add(this.TechniciancmbTestingResult);
            this.TechnicianpanelOngoingTicketDetails.Controls.Add(this.TechnicianlblTestingNotes);
            this.TechnicianpanelOngoingTicketDetails.Controls.Add(this.TechniciantxtTestingNotes);
            this.TechnicianpanelOngoingTicketDetails.Location = new System.Drawing.Point(20, 203);
            this.TechnicianpanelOngoingTicketDetails.Name = "TechnicianpanelOngoingTicketDetails";
            this.TechnicianpanelOngoingTicketDetails.Size = new System.Drawing.Size(946, 295);
            this.TechnicianpanelOngoingTicketDetails.TabIndex = 2;
            // 
            // TechnicianlblOngoingTitle
            // 
            this.TechnicianlblOngoingTitle.AutoSize = true;
            this.TechnicianlblOngoingTitle.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblOngoingTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblOngoingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblOngoingTitle.Location = new System.Drawing.Point(15, 8);
            this.TechnicianlblOngoingTitle.Name = "TechnicianlblOngoingTitle";
            this.TechnicianlblOngoingTitle.Size = new System.Drawing.Size(237, 25);
            this.TechnicianlblOngoingTitle.TabIndex = 0;
            this.TechnicianlblOngoingTitle.Text = "Maintenance Work Details";
            // 
            // TechnicianlblSelectedTicketInfo
            // 
            this.TechnicianlblSelectedTicketInfo.AutoEllipsis = true;
            this.TechnicianlblSelectedTicketInfo.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblSelectedTicketInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblSelectedTicketInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblSelectedTicketInfo.Location = new System.Drawing.Point(15, 36);
            this.TechnicianlblSelectedTicketInfo.Name = "TechnicianlblSelectedTicketInfo";
            this.TechnicianlblSelectedTicketInfo.Size = new System.Drawing.Size(915, 22);
            this.TechnicianlblSelectedTicketInfo.TabIndex = 1;
            this.TechnicianlblSelectedTicketInfo.Text = "Active Ticket: -  |  Asset ID: -  |  Equipment: -";
            // 
            // technicianlblDetailProblem
            // 
            this.technicianlblDetailProblem.AutoEllipsis = true;
            this.technicianlblDetailProblem.BackColor = System.Drawing.Color.Transparent;
            this.technicianlblDetailProblem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.technicianlblDetailProblem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.technicianlblDetailProblem.Location = new System.Drawing.Point(15, 60);
            this.technicianlblDetailProblem.Name = "technicianlblDetailProblem";
            this.technicianlblDetailProblem.Size = new System.Drawing.Size(915, 22);
            this.technicianlblDetailProblem.TabIndex = 2;
            this.technicianlblDetailProblem.Text = "Reported Problem: Select an ongoing ticket from the list above.";
            // 
            // TechnicianlblDiagnosis
            // 
            this.TechnicianlblDiagnosis.AutoSize = true;
            this.TechnicianlblDiagnosis.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblDiagnosis.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblDiagnosis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblDiagnosis.Location = new System.Drawing.Point(15, 87);
            this.TechnicianlblDiagnosis.Name = "TechnicianlblDiagnosis";
            this.TechnicianlblDiagnosis.Size = new System.Drawing.Size(191, 19);
            this.TechnicianlblDiagnosis.TabIndex = 3;
            this.TechnicianlblDiagnosis.Text = "Diagnosis (Identified Fault):";
            // 
            // TechniciantxtDiagnosis
            // 
            this.TechniciantxtDiagnosis.BackColor = System.Drawing.Color.White;
            this.TechniciantxtDiagnosis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TechniciantxtDiagnosis.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TechniciantxtDiagnosis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechniciantxtDiagnosis.Location = new System.Drawing.Point(15, 109);
            this.TechniciantxtDiagnosis.Multiline = true;
            this.TechniciantxtDiagnosis.Name = "TechniciantxtDiagnosis";
            this.TechniciantxtDiagnosis.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.TechniciantxtDiagnosis.Size = new System.Drawing.Size(440, 48);
            this.TechniciantxtDiagnosis.TabIndex = 4;
            // 
            // TechnicianlblRepairDetails
            // 
            this.TechnicianlblRepairDetails.AutoSize = true;
            this.TechnicianlblRepairDetails.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblRepairDetails.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblRepairDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblRepairDetails.Location = new System.Drawing.Point(15, 164);
            this.TechnicianlblRepairDetails.Name = "TechnicianlblRepairDetails";
            this.TechnicianlblRepairDetails.Size = new System.Drawing.Size(106, 19);
            this.TechnicianlblRepairDetails.TabIndex = 5;
            this.TechnicianlblRepairDetails.Text = "Repair Details:";
            // 
            // TechniciantxtRepairDetails
            // 
            this.TechniciantxtRepairDetails.BackColor = System.Drawing.Color.White;
            this.TechniciantxtRepairDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TechniciantxtRepairDetails.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TechniciantxtRepairDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechniciantxtRepairDetails.Location = new System.Drawing.Point(15, 186);
            this.TechniciantxtRepairDetails.Multiline = true;
            this.TechniciantxtRepairDetails.Name = "TechniciantxtRepairDetails";
            this.TechniciantxtRepairDetails.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.TechniciantxtRepairDetails.Size = new System.Drawing.Size(440, 48);
            this.TechniciantxtRepairDetails.TabIndex = 6;
            // 
            // TechnicianlblPartsReplaced
            // 
            this.TechnicianlblPartsReplaced.AutoSize = true;
            this.TechnicianlblPartsReplaced.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblPartsReplaced.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblPartsReplaced.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblPartsReplaced.Location = new System.Drawing.Point(15, 241);
            this.TechnicianlblPartsReplaced.Name = "TechnicianlblPartsReplaced";
            this.TechnicianlblPartsReplaced.Size = new System.Drawing.Size(113, 19);
            this.TechnicianlblPartsReplaced.TabIndex = 7;
            this.TechnicianlblPartsReplaced.Text = "Replaced Parts:";
            // 
            // TechniciantxtPartsReplaced
            // 
            this.TechniciantxtPartsReplaced.BackColor = System.Drawing.Color.White;
            this.TechniciantxtPartsReplaced.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TechniciantxtPartsReplaced.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TechniciantxtPartsReplaced.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechniciantxtPartsReplaced.Location = new System.Drawing.Point(15, 263);
            this.TechniciantxtPartsReplaced.Name = "TechniciantxtPartsReplaced";
            this.TechniciantxtPartsReplaced.Size = new System.Drawing.Size(440, 25);
            this.TechniciantxtPartsReplaced.TabIndex = 8;
            // 
            // TechnicianlblWorkDate
            // 
            this.TechnicianlblWorkDate.AutoSize = true;
            this.TechnicianlblWorkDate.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblWorkDate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblWorkDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblWorkDate.Location = new System.Drawing.Point(480, 87);
            this.TechnicianlblWorkDate.Name = "TechnicianlblWorkDate";
            this.TechnicianlblWorkDate.Size = new System.Drawing.Size(143, 19);
            this.TechnicianlblWorkDate.TabIndex = 9;
            this.TechnicianlblWorkDate.Text = "Repair / Work Date:";
            // 
            // TechniciandtpWorkDate
            // 
            this.TechniciandtpWorkDate.CustomFormat = "dd/MM/yyyy";
            this.TechniciandtpWorkDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TechniciandtpWorkDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.TechniciandtpWorkDate.Location = new System.Drawing.Point(480, 109);
            this.TechniciandtpWorkDate.Name = "TechniciandtpWorkDate";
            this.TechniciandtpWorkDate.Size = new System.Drawing.Size(210, 25);
            this.TechniciandtpWorkDate.TabIndex = 10;
            // 
            // TechnicianlblTestingResult
            // 
            this.TechnicianlblTestingResult.AutoSize = true;
            this.TechnicianlblTestingResult.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblTestingResult.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblTestingResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblTestingResult.Location = new System.Drawing.Point(710, 87);
            this.TechnicianlblTestingResult.Name = "TechnicianlblTestingResult";
            this.TechnicianlblTestingResult.Size = new System.Drawing.Size(104, 19);
            this.TechnicianlblTestingResult.TabIndex = 11;
            this.TechnicianlblTestingResult.Text = "Testing Result:";
            // 
            // TechniciancmbTestingResult
            // 
            this.TechniciancmbTestingResult.BackColor = System.Drawing.Color.White;
            this.TechniciancmbTestingResult.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.TechniciancmbTestingResult.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TechniciancmbTestingResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechniciancmbTestingResult.FormattingEnabled = true;
            this.TechniciancmbTestingResult.Items.AddRange(new object[] {
            "In Progress",
            "Repaired",
            "Unrepairable"});
            this.TechniciancmbTestingResult.Location = new System.Drawing.Point(710, 109);
            this.TechniciancmbTestingResult.Name = "TechniciancmbTestingResult";
            this.TechniciancmbTestingResult.Size = new System.Drawing.Size(220, 25);
            this.TechniciancmbTestingResult.TabIndex = 12;
            // 
            // TechnicianlblTestingNotes
            // 
            this.TechnicianlblTestingNotes.AutoSize = true;
            this.TechnicianlblTestingNotes.BackColor = System.Drawing.Color.Transparent;
            this.TechnicianlblTestingNotes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianlblTestingNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechnicianlblTestingNotes.Location = new System.Drawing.Point(480, 145);
            this.TechnicianlblTestingNotes.Name = "TechnicianlblTestingNotes";
            this.TechnicianlblTestingNotes.Size = new System.Drawing.Size(257, 19);
            this.TechnicianlblTestingNotes.TabIndex = 13;
            this.TechnicianlblTestingNotes.Text = "Testing Notes / Unrepairable Reason:";
            // 
            // TechniciantxtTestingNotes
            // 
            this.TechniciantxtTestingNotes.BackColor = System.Drawing.Color.White;
            this.TechniciantxtTestingNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TechniciantxtTestingNotes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TechniciantxtTestingNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.TechniciantxtTestingNotes.Location = new System.Drawing.Point(480, 168);
            this.TechniciantxtTestingNotes.Multiline = true;
            this.TechniciantxtTestingNotes.Name = "TechniciantxtTestingNotes";
            this.TechniciantxtTestingNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.TechniciantxtTestingNotes.Size = new System.Drawing.Size(450, 120);
            this.TechniciantxtTestingNotes.TabIndex = 14;
            // 
            // TechnicianbtnBack
            // 
            this.TechnicianbtnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.TechnicianbtnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.TechnicianbtnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.TechnicianbtnBack.FlatAppearance.BorderSize = 0;
            this.TechnicianbtnBack.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(65)))), ((int)(((byte)(72)))));
            this.TechnicianbtnBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(83)))), ((int)(((byte)(92)))));
            this.TechnicianbtnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TechnicianbtnBack.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.TechnicianbtnBack.ForeColor = System.Drawing.Color.White;
            this.TechnicianbtnBack.Location = new System.Drawing.Point(20, 510);
            this.TechnicianbtnBack.Name = "TechnicianbtnBack";
            this.TechnicianbtnBack.Size = new System.Drawing.Size(125, 40);
            this.TechnicianbtnBack.TabIndex = 3;
            this.TechnicianbtnBack.Text = "Back";
            this.TechnicianbtnBack.UseVisualStyleBackColor = false;
            this.TechnicianbtnBack.Click += new System.EventHandler(this.TechnicianbtnBack_Click);
            // 
            // TechnicianbtnSaveProgress
            // 
            this.TechnicianbtnSaveProgress.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.TechnicianbtnSaveProgress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.TechnicianbtnSaveProgress.Cursor = System.Windows.Forms.Cursors.Hand;
            this.TechnicianbtnSaveProgress.FlatAppearance.BorderSize = 0;
            this.TechnicianbtnSaveProgress.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(62)))), ((int)(((byte)(18)))));
            this.TechnicianbtnSaveProgress.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(71)))), ((int)(((byte)(20)))));
            this.TechnicianbtnSaveProgress.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TechnicianbtnSaveProgress.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.TechnicianbtnSaveProgress.ForeColor = System.Drawing.Color.White;
            this.TechnicianbtnSaveProgress.Location = new System.Drawing.Point(300, 510);
            this.TechnicianbtnSaveProgress.Name = "TechnicianbtnSaveProgress";
            this.TechnicianbtnSaveProgress.Size = new System.Drawing.Size(180, 40);
            this.TechnicianbtnSaveProgress.TabIndex = 4;
            this.TechnicianbtnSaveProgress.Text = "Save Progress";
            this.TechnicianbtnSaveProgress.UseVisualStyleBackColor = false;
            // 
            // TechnicianbtnRecordRepairedHandover
            // 
            this.TechnicianbtnRecordRepairedHandover.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.TechnicianbtnRecordRepairedHandover.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.TechnicianbtnRecordRepairedHandover.Cursor = System.Windows.Forms.Cursors.Hand;
            this.TechnicianbtnRecordRepairedHandover.FlatAppearance.BorderSize = 0;
            this.TechnicianbtnRecordRepairedHandover.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(90)))), ((int)(((byte)(55)))));
            this.TechnicianbtnRecordRepairedHandover.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(110)))), ((int)(((byte)(69)))));
            this.TechnicianbtnRecordRepairedHandover.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TechnicianbtnRecordRepairedHandover.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianbtnRecordRepairedHandover.ForeColor = System.Drawing.Color.White;
            this.TechnicianbtnRecordRepairedHandover.Location = new System.Drawing.Point(492, 510);
            this.TechnicianbtnRecordRepairedHandover.Name = "TechnicianbtnRecordRepairedHandover";
            this.TechnicianbtnRecordRepairedHandover.Size = new System.Drawing.Size(225, 40);
            this.TechnicianbtnRecordRepairedHandover.TabIndex = 5;
            this.TechnicianbtnRecordRepairedHandover.Text = "Repaired & Handover";
            this.TechnicianbtnRecordRepairedHandover.UseMnemonic = false;
            this.TechnicianbtnRecordRepairedHandover.UseVisualStyleBackColor = false;
            // 
            // TechnicianbtnMarkUnrepairable
            // 
            this.TechnicianbtnMarkUnrepairable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.TechnicianbtnMarkUnrepairable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.TechnicianbtnMarkUnrepairable.Cursor = System.Windows.Forms.Cursors.Hand;
            this.TechnicianbtnMarkUnrepairable.FlatAppearance.BorderSize = 0;
            this.TechnicianbtnMarkUnrepairable.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(145)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.TechnicianbtnMarkUnrepairable.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.TechnicianbtnMarkUnrepairable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TechnicianbtnMarkUnrepairable.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TechnicianbtnMarkUnrepairable.ForeColor = System.Drawing.Color.White;
            this.TechnicianbtnMarkUnrepairable.Location = new System.Drawing.Point(729, 510);
            this.TechnicianbtnMarkUnrepairable.Name = "TechnicianbtnMarkUnrepairable";
            this.TechnicianbtnMarkUnrepairable.Size = new System.Drawing.Size(237, 40);
            this.TechnicianbtnMarkUnrepairable.TabIndex = 6;
            this.TechnicianbtnMarkUnrepairable.Text = "Unrepairable & Handover";
            this.TechnicianbtnMarkUnrepairable.UseMnemonic = false;
            this.TechnicianbtnMarkUnrepairable.UseVisualStyleBackColor = false;
            // 
            // OngoingMaintenance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.ClientSize = new System.Drawing.Size(986, 625);
            this.Controls.Add(this.TechnicianOngoingContentPanel);
            this.Controls.Add(this.TechnicianOngoingHeaderPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OngoingMaintenance";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetFlow - Ongoing Maintenance";
            this.Load += new System.EventHandler(this.OngoingMaintenance_Load);
            this.TechnicianOngoingHeaderPanel.ResumeLayout(false);
            this.TechnicianOngoingHeaderPanel.PerformLayout();
            this.TechnicianOngoingContentPanel.ResumeLayout(false);
            this.TechnicianOngoingContentPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TechniciandgvOngoingTickets)).EndInit();
            this.TechnicianpanelOngoingTicketDetails.ResumeLayout(false);
            this.TechnicianpanelOngoingTicketDetails.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel TechnicianOngoingHeaderPanel;
        private Panel TechnicianOngoingContentPanel;

        private Label TechnicianlblOngoingHeaderTitle;
        private Label TechnicianlblOngoingSubtitle;

        private DataGridView TechniciandgvOngoingTickets;

        private Panel TechnicianpanelOngoingTicketDetails;
        private Label TechnicianlblOngoingTitle;
        private Label TechnicianlblSelectedTicketInfo;
        private Label technicianlblDetailProblem;

        private Label TechnicianlblDiagnosis;
        private TextBox TechniciantxtDiagnosis;

        private Label TechnicianlblRepairDetails;
        private TextBox TechniciantxtRepairDetails;

        private Label TechnicianlblPartsReplaced;
        private TextBox TechniciantxtPartsReplaced;

        private Label TechnicianlblWorkDate;
        private DateTimePicker TechniciandtpWorkDate;

        private Label TechnicianlblTestingResult;
        private ComboBox TechniciancmbTestingResult;

        private Label TechnicianlblTestingNotes;
        private TextBox TechniciantxtTestingNotes;

        private Button TechnicianbtnBack;
        private Button TechnicianbtnSaveProgress;
        private Button TechnicianbtnRecordRepairedHandover;
        private Button TechnicianbtnMarkUnrepairable;
    }
}