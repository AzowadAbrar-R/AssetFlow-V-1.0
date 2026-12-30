namespace p
{
    partial class CreateUser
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.CreateUserContentPanel = new System.Windows.Forms.Panel();
            this.lblCreateUserDescription = new System.Windows.Forms.Label();
            this.panelCreateUserCard = new System.Windows.Forms.Panel();
            this.lblAccountSectionTitle = new System.Windows.Forms.Label();
            this.lblAccountSectionDescription = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPhoneNumber = new System.Windows.Forms.Label();
            this.txtPhoneNumber = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.lblRoleNote = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnCreateUser = new System.Windows.Forms.Button();
            this.CreateUserHeaderPanel = new System.Windows.Forms.Panel();
            this.lblCreateUserTitle = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.CreateUserContentPanel.SuspendLayout();
            this.panelCreateUserCard.SuspendLayout();
            this.CreateUserHeaderPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.CreateUserContentPanel);
            this.panel1.Controls.Add(this.CreateUserHeaderPanel);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(970, 586);
            this.panel1.TabIndex = 0;
            // 
            // CreateUserContentPanel
            // 
            this.CreateUserContentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.CreateUserContentPanel.Controls.Add(this.lblCreateUserDescription);
            this.CreateUserContentPanel.Controls.Add(this.panelCreateUserCard);
            this.CreateUserContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CreateUserContentPanel.Location = new System.Drawing.Point(0, 64);
            this.CreateUserContentPanel.Name = "CreateUserContentPanel";
            this.CreateUserContentPanel.Size = new System.Drawing.Size(970, 522);
            this.CreateUserContentPanel.TabIndex = 2;
            // 
            // lblCreateUserDescription
            // 
            this.lblCreateUserDescription.AutoSize = true;
            this.lblCreateUserDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblCreateUserDescription.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblCreateUserDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblCreateUserDescription.Location = new System.Drawing.Point(20, 12);
            this.lblCreateUserDescription.Name = "lblCreateUserDescription";
            this.lblCreateUserDescription.Size = new System.Drawing.Size(368, 20);
            this.lblCreateUserDescription.TabIndex = 0;
            this.lblCreateUserDescription.Text = "Create a staff account and assign the appropriate role.";
            // 
            // panelCreateUserCard
            // 
            this.panelCreateUserCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelCreateUserCard.BackColor = System.Drawing.Color.White;
            this.panelCreateUserCard.Controls.Add(this.lblAccountSectionTitle);
            this.panelCreateUserCard.Controls.Add(this.lblAccountSectionDescription);
            this.panelCreateUserCard.Controls.Add(this.lblFullName);
            this.panelCreateUserCard.Controls.Add(this.txtFullName);
            this.panelCreateUserCard.Controls.Add(this.lblEmail);
            this.panelCreateUserCard.Controls.Add(this.txtEmail);
            this.panelCreateUserCard.Controls.Add(this.lblPhoneNumber);
            this.panelCreateUserCard.Controls.Add(this.txtPhoneNumber);
            this.panelCreateUserCard.Controls.Add(this.lblRole);
            this.panelCreateUserCard.Controls.Add(this.cmbRole);
            this.panelCreateUserCard.Controls.Add(this.lblPassword);
            this.panelCreateUserCard.Controls.Add(this.txtPassword);
            this.panelCreateUserCard.Controls.Add(this.lblConfirmPassword);
            this.panelCreateUserCard.Controls.Add(this.txtConfirmPassword);
            this.panelCreateUserCard.Controls.Add(this.lblRoleNote);
            this.panelCreateUserCard.Controls.Add(this.btnBack);
            this.panelCreateUserCard.Controls.Add(this.btnCreateUser);
            this.panelCreateUserCard.Location = new System.Drawing.Point(17, 44);
            this.panelCreateUserCard.Name = "panelCreateUserCard";
            this.panelCreateUserCard.Size = new System.Drawing.Size(930, 458);
            this.panelCreateUserCard.TabIndex = 1;
            this.panelCreateUserCard.Paint += new System.Windows.Forms.PaintEventHandler(this.panelCreateUserCard_Paint);
            // 
            // lblAccountSectionTitle
            // 
            this.lblAccountSectionTitle.AutoSize = true;
            this.lblAccountSectionTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblAccountSectionTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblAccountSectionTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblAccountSectionTitle.Location = new System.Drawing.Point(25, 20);
            this.lblAccountSectionTitle.Name = "lblAccountSectionTitle";
            this.lblAccountSectionTitle.Size = new System.Drawing.Size(246, 25);
            this.lblAccountSectionTitle.TabIndex = 0;
            this.lblAccountSectionTitle.Text = "Staff Account Information";
            // 
            // lblAccountSectionDescription
            // 
            this.lblAccountSectionDescription.AutoSize = true;
            this.lblAccountSectionDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblAccountSectionDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAccountSectionDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblAccountSectionDescription.Location = new System.Drawing.Point(25, 50);
            this.lblAccountSectionDescription.Name = "lblAccountSectionDescription";
            this.lblAccountSectionDescription.Size = new System.Drawing.Size(385, 19);
            this.lblAccountSectionDescription.TabIndex = 1;
            this.lblAccountSectionDescription.Text = "Enter the staff member\'s details and select an authorized role.";
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.BackColor = System.Drawing.Color.Transparent;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblFullName.Location = new System.Drawing.Point(25, 92);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(80, 20);
            this.lblFullName.TabIndex = 2;
            this.lblFullName.Text = "Full Name";
            this.lblFullName.Click += new System.EventHandler(this.lblFullName_Click);
            // 
            // txtFullName
            // 
            this.txtFullName.AccessibleDescription = "Enter full name";
            this.txtFullName.AccessibleName = "Full Name";
            this.txtFullName.BackColor = System.Drawing.Color.White;
            this.txtFullName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtFullName.Location = new System.Drawing.Point(26, 118);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(343, 29);
            this.txtFullName.TabIndex = 3;
            this.txtFullName.TextChanged += new System.EventHandler(this.txtFullName_TextChanged);
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblEmail.Location = new System.Drawing.Point(563, 93);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(108, 20);
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "Email Address";
            this.lblEmail.Click += new System.EventHandler(this.lblEmail_Click);
            // 
            // txtEmail
            // 
            this.txtEmail.AccessibleDescription = "Enter email address";
            this.txtEmail.AccessibleName = "Email Address";
            this.txtEmail.BackColor = System.Drawing.Color.White;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtEmail.Location = new System.Drawing.Point(560, 118);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(343, 29);
            this.txtEmail.TabIndex = 5;
            this.txtEmail.TextChanged += new System.EventHandler(this.txtEmail_TextChanged);
            // 
            // lblPhoneNumber
            // 
            this.lblPhoneNumber.AutoSize = true;
            this.lblPhoneNumber.BackColor = System.Drawing.Color.Transparent;
            this.lblPhoneNumber.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPhoneNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblPhoneNumber.Location = new System.Drawing.Point(25, 175);
            this.lblPhoneNumber.Name = "lblPhoneNumber";
            this.lblPhoneNumber.Size = new System.Drawing.Size(115, 20);
            this.lblPhoneNumber.TabIndex = 6;
            this.lblPhoneNumber.Text = "Phone Number";
            // 
            // txtPhoneNumber
            // 
            this.txtPhoneNumber.AccessibleDescription = "Enter phone number";
            this.txtPhoneNumber.AccessibleName = "Phone Number";
            this.txtPhoneNumber.BackColor = System.Drawing.Color.White;
            this.txtPhoneNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhoneNumber.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtPhoneNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtPhoneNumber.Location = new System.Drawing.Point(26, 201);
            this.txtPhoneNumber.Name = "txtPhoneNumber";
            this.txtPhoneNumber.Size = new System.Drawing.Size(343, 29);
            this.txtPhoneNumber.TabIndex = 7;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.BackColor = System.Drawing.Color.Transparent;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblRole.Location = new System.Drawing.Point(563, 176);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(85, 20);
            this.lblRole.TabIndex = 8;
            this.lblRole.Text = "Select Role";
            this.lblRole.Click += new System.EventHandler(this.lblRole_Click);
            // 
            // cmbRole
            // 
            this.cmbRole.AccessibleName = "Select Role";
            this.cmbRole.BackColor = System.Drawing.Color.White;
            this.cmbRole.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.ItemHeight = 30;
            this.cmbRole.Items.AddRange(new object[] {
            "Select Role",
            "Equipment Officer",
            "Maintenance Technician"});
            this.cmbRole.Location = new System.Drawing.Point(560, 201);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(343, 36);
            this.cmbRole.TabIndex = 9;
            this.cmbRole.SelectedIndexChanged += new System.EventHandler(this.cmbRole_SelectedIndexChanged);
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblPassword.Location = new System.Drawing.Point(25, 258);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(76, 20);
            this.lblPassword.TabIndex = 10;
            this.lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            this.txtPassword.AccessibleDescription = "Enter password";
            this.txtPassword.AccessibleName = "Password";
            this.txtPassword.BackColor = System.Drawing.Color.White;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtPassword.Location = new System.Drawing.Point(26, 284);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(343, 29);
            this.txtPassword.TabIndex = 11;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.lblConfirmPassword.Location = new System.Drawing.Point(561, 259);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(137, 20);
            this.lblConfirmPassword.TabIndex = 12;
            this.lblConfirmPassword.Text = "Confirm Password";
            this.lblConfirmPassword.Click += new System.EventHandler(this.lblConfirmPassword_Click);
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.AccessibleDescription = "Confirm password";
            this.txtConfirmPassword.AccessibleName = "Confirm Password";
            this.txtConfirmPassword.BackColor = System.Drawing.Color.White;
            this.txtConfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.txtConfirmPassword.Location = new System.Drawing.Point(560, 284);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(343, 29);
            this.txtConfirmPassword.TabIndex = 13;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            this.txtConfirmPassword.TextChanged += new System.EventHandler(this.txtConfirmPassword_TextChanged);
            // 
            // lblRoleNote
            // 
            this.lblRoleNote.AutoSize = true;
            this.lblRoleNote.BackColor = System.Drawing.Color.Transparent;
            this.lblRoleNote.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRoleNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.lblRoleNote.Location = new System.Drawing.Point(25, 341);
            this.lblRoleNote.Name = "lblRoleNote";
            this.lblRoleNote.Size = new System.Drawing.Size(392, 19);
            this.lblRoleNote.TabIndex = 14;
            this.lblRoleNote.Text = "Available roles: Equipment Officer and Maintenance Technician.";
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(101)))), ((int)(((byte)(110)))));
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(65)))), ((int)(((byte)(72)))));
            this.btnBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(83)))), ((int)(((byte)(92)))));
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(526, 385);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(172, 42);
            this.btnBack.TabIndex = 15;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnCreateUser
            // 
            this.btnCreateUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCreateUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(105)))), ((int)(((byte)(49)))));
            this.btnCreateUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateUser.FlatAppearance.BorderSize = 0;
            this.btnCreateUser.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(49)))), ((int)(((byte)(13)))));
            this.btnCreateUser.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(62)))), ((int)(((byte)(18)))));
            this.btnCreateUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateUser.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCreateUser.ForeColor = System.Drawing.Color.White;
            this.btnCreateUser.Location = new System.Drawing.Point(718, 385);
            this.btnCreateUser.Name = "btnCreateUser";
            this.btnCreateUser.Size = new System.Drawing.Size(172, 42);
            this.btnCreateUser.TabIndex = 16;
            this.btnCreateUser.Text = "Create User";
            this.btnCreateUser.UseVisualStyleBackColor = false;
            // 
            // CreateUserHeaderPanel
            // 
            this.CreateUserHeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(77)))));
            this.CreateUserHeaderPanel.Controls.Add(this.lblCreateUserTitle);
            this.CreateUserHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.CreateUserHeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.CreateUserHeaderPanel.Name = "CreateUserHeaderPanel";
            this.CreateUserHeaderPanel.Size = new System.Drawing.Size(970, 64);
            this.CreateUserHeaderPanel.TabIndex = 1;
            // 
            // lblCreateUserTitle
            // 
            this.lblCreateUserTitle.AutoSize = true;
            this.lblCreateUserTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblCreateUserTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblCreateUserTitle.ForeColor = System.Drawing.Color.White;
            this.lblCreateUserTitle.Location = new System.Drawing.Point(20, 14);
            this.lblCreateUserTitle.Name = "lblCreateUserTitle";
            this.lblCreateUserTitle.Size = new System.Drawing.Size(136, 31);
            this.lblCreateUserTitle.TabIndex = 0;
            this.lblCreateUserTitle.Text = "Create User";
            // 
            // CreateUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(970, 586);
            this.Controls.Add(this.panel1);
            this.Name = "CreateUser";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CreateUser";
            this.Load += new System.EventHandler(this.CreateUser_Load);
            this.panel1.ResumeLayout(false);
            this.CreateUserContentPanel.ResumeLayout(false);
            this.CreateUserContentPanel.PerformLayout();
            this.panelCreateUserCard.ResumeLayout(false);
            this.panelCreateUserCard.PerformLayout();
            this.CreateUserHeaderPanel.ResumeLayout(false);
            this.CreateUserHeaderPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel CreateUserContentPanel;
        private System.Windows.Forms.Label lblCreateUserDescription;
        private System.Windows.Forms.Panel panelCreateUserCard;
        private System.Windows.Forms.Label lblAccountSectionTitle;
        private System.Windows.Forms.Label lblAccountSectionDescription;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPhoneNumber;
        private System.Windows.Forms.TextBox txtPhoneNumber;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Label lblRoleNote;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnCreateUser;
        private System.Windows.Forms.Panel CreateUserHeaderPanel;
        private System.Windows.Forms.Label lblCreateUserTitle;
    }
}