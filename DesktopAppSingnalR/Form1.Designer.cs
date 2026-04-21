namespace DesktopAppSingnalR
{
    partial class Form1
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
            lblStatus = new Label();
            dataGridView = new DataGridView();
            groupBoxAdd = new GroupBox();
            btnAddUser = new Button();
            txtAddRole = new TextBox();
            lblAddRole = new Label();
            txtAddEmail = new TextBox();
            lblAddEmail = new Label();
            txtAddName = new TextBox();
            lblAddName = new Label();
            groupBoxEdit = new GroupBox();
            btnDeleteUser = new Button();
            btnUpdateUser = new Button();
            txtEditRole = new TextBox();
            lblEditRole = new Label();
            txtEditEmail = new TextBox();
            lblEditEmail = new Label();
            txtEditName = new TextBox();
            lblEditName = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            groupBoxAdd.SuspendLayout();
            groupBoxEdit.SuspendLayout();
            SuspendLayout();
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStatus.ForeColor = Color.Red;
            lblStatus.Location = new Point(12, 9);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(146, 19);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Status: Disconnected";
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.BackgroundColor = Color.White;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(12, 35);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new Size(760, 250);
            dataGridView.TabIndex = 1;
            dataGridView.SelectionChanged += DataGridView_SelectionChanged;
            // 
            // groupBoxAdd
            // 
            groupBoxAdd.Controls.Add(btnAddUser);
            groupBoxAdd.Controls.Add(txtAddRole);
            groupBoxAdd.Controls.Add(lblAddRole);
            groupBoxAdd.Controls.Add(txtAddEmail);
            groupBoxAdd.Controls.Add(lblAddEmail);
            groupBoxAdd.Controls.Add(txtAddName);
            groupBoxAdd.Controls.Add(lblAddName);
            groupBoxAdd.Location = new Point(12, 300);
            groupBoxAdd.Name = "groupBoxAdd";
            groupBoxAdd.Size = new Size(370, 170);
            groupBoxAdd.TabIndex = 2;
            groupBoxAdd.TabStop = false;
            groupBoxAdd.Text = "Add New User";
            // 
            // btnAddUser
            // 
            btnAddUser.Location = new Point(260, 130);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(80, 30);
            btnAddUser.TabIndex = 0;
            btnAddUser.Text = "Add User";
            btnAddUser.UseVisualStyleBackColor = true;
            btnAddUser.Click += BtnAddUser_Click;
            // 
            // txtAddRole
            // 
            txtAddRole.Location = new Point(80, 92);
            txtAddRole.Name = "txtAddRole";
            txtAddRole.Size = new Size(260, 23);
            txtAddRole.TabIndex = 1;
            // 
            // lblAddRole
            // 
            lblAddRole.AutoSize = true;
            lblAddRole.Location = new Point(20, 95);
            lblAddRole.Name = "lblAddRole";
            lblAddRole.Size = new Size(33, 15);
            lblAddRole.TabIndex = 2;
            lblAddRole.Text = "Role:";
            // 
            // txtAddEmail
            // 
            txtAddEmail.Location = new Point(80, 62);
            txtAddEmail.Name = "txtAddEmail";
            txtAddEmail.Size = new Size(260, 23);
            txtAddEmail.TabIndex = 3;
            // 
            // lblAddEmail
            // 
            lblAddEmail.AutoSize = true;
            lblAddEmail.Location = new Point(20, 65);
            lblAddEmail.Name = "lblAddEmail";
            lblAddEmail.Size = new Size(39, 15);
            lblAddEmail.TabIndex = 4;
            lblAddEmail.Text = "Email:";
            // 
            // txtAddName
            // 
            txtAddName.Location = new Point(80, 32);
            txtAddName.Name = "txtAddName";
            txtAddName.Size = new Size(260, 23);
            txtAddName.TabIndex = 5;
            // 
            // lblAddName
            // 
            lblAddName.AutoSize = true;
            lblAddName.Location = new Point(20, 35);
            lblAddName.Name = "lblAddName";
            lblAddName.Size = new Size(42, 15);
            lblAddName.TabIndex = 6;
            lblAddName.Text = "Name:";
            // 
            // groupBoxEdit
            // 
            groupBoxEdit.Controls.Add(btnDeleteUser);
            groupBoxEdit.Controls.Add(btnUpdateUser);
            groupBoxEdit.Controls.Add(txtEditRole);
            groupBoxEdit.Controls.Add(lblEditRole);
            groupBoxEdit.Controls.Add(txtEditEmail);
            groupBoxEdit.Controls.Add(lblEditEmail);
            groupBoxEdit.Controls.Add(txtEditName);
            groupBoxEdit.Controls.Add(lblEditName);
            groupBoxEdit.Location = new Point(400, 300);
            groupBoxEdit.Name = "groupBoxEdit";
            groupBoxEdit.Size = new Size(370, 170);
            groupBoxEdit.TabIndex = 3;
            groupBoxEdit.TabStop = false;
            groupBoxEdit.Text = "Update/Delete Selected Content";
            // 
            // btnDeleteUser
            // 
            btnDeleteUser.Enabled = false;
            btnDeleteUser.Location = new Point(260, 130);
            btnDeleteUser.Name = "btnDeleteUser";
            btnDeleteUser.Size = new Size(80, 30);
            btnDeleteUser.TabIndex = 0;
            btnDeleteUser.Text = "Delete";
            btnDeleteUser.UseVisualStyleBackColor = true;
            btnDeleteUser.Click += BtnDeleteUser_Click;
            // 
            // btnUpdateUser
            // 
            btnUpdateUser.Enabled = false;
            btnUpdateUser.Location = new Point(170, 130);
            btnUpdateUser.Name = "btnUpdateUser";
            btnUpdateUser.Size = new Size(80, 30);
            btnUpdateUser.TabIndex = 1;
            btnUpdateUser.Text = "Update";
            btnUpdateUser.UseVisualStyleBackColor = true;
            btnUpdateUser.Click += BtnUpdateUser_Click;
            // 
            // txtEditRole
            // 
            txtEditRole.Location = new Point(80, 92);
            txtEditRole.Name = "txtEditRole";
            txtEditRole.Size = new Size(260, 23);
            txtEditRole.TabIndex = 2;
            // 
            // lblEditRole
            // 
            lblEditRole.AutoSize = true;
            lblEditRole.Location = new Point(20, 95);
            lblEditRole.Name = "lblEditRole";
            lblEditRole.Size = new Size(33, 15);
            lblEditRole.TabIndex = 3;
            lblEditRole.Text = "Role:";
            // 
            // txtEditEmail
            // 
            txtEditEmail.Location = new Point(80, 62);
            txtEditEmail.Name = "txtEditEmail";
            txtEditEmail.Size = new Size(260, 23);
            txtEditEmail.TabIndex = 4;
            // 
            // lblEditEmail
            // 
            lblEditEmail.AutoSize = true;
            lblEditEmail.Location = new Point(20, 65);
            lblEditEmail.Name = "lblEditEmail";
            lblEditEmail.Size = new Size(39, 15);
            lblEditEmail.TabIndex = 5;
            lblEditEmail.Text = "Email:";
            // 
            // txtEditName
            // 
            txtEditName.Location = new Point(80, 32);
            txtEditName.Name = "txtEditName";
            txtEditName.Size = new Size(260, 23);
            txtEditName.TabIndex = 6;
            // 
            // lblEditName
            // 
            lblEditName.AutoSize = true;
            lblEditName.Location = new Point(20, 35);
            lblEditName.Name = "lblEditName";
            lblEditName.Size = new Size(42, 15);
            lblEditName.TabIndex = 7;
            lblEditName.Text = "Name:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 500);
            Controls.Add(groupBoxEdit);
            Controls.Add(groupBoxAdd);
            Controls.Add(dataGridView);
            Controls.Add(lblStatus);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SignalR Desktop App";
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            groupBoxAdd.ResumeLayout(false);
            groupBoxAdd.PerformLayout();
            groupBoxEdit.ResumeLayout(false);
            groupBoxEdit.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.GroupBox groupBoxAdd;
        private System.Windows.Forms.Label lblAddName;
        private System.Windows.Forms.TextBox txtAddName;
        private System.Windows.Forms.Label lblAddEmail;
        private System.Windows.Forms.TextBox txtAddEmail;
        private System.Windows.Forms.Label lblAddRole;
        private System.Windows.Forms.TextBox txtAddRole;
        private System.Windows.Forms.Button btnAddUser;
        
        private System.Windows.Forms.GroupBox groupBoxEdit;
        private System.Windows.Forms.Label lblEditName;
        private System.Windows.Forms.TextBox txtEditName;
        private System.Windows.Forms.Label lblEditEmail;
        private System.Windows.Forms.TextBox txtEditEmail;
        private System.Windows.Forms.Label lblEditRole;
        private System.Windows.Forms.TextBox txtEditRole;
        private System.Windows.Forms.Button btnUpdateUser;
        private System.Windows.Forms.Button btnDeleteUser;
    }
}