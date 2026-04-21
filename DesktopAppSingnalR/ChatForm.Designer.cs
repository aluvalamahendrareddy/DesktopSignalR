namespace DesktopAppSingnalR
{
    partial class ChatForm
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
            lstContacts = new ListBox();
            rtfChat = new RichTextBox();
            txtSearch = new TextBox();
            txtMessage = new TextBox();
            btnSend = new Button();
            lblChatHeader = new Label();
            splitContainer = new SplitContainer();
            pnlLeft = new Panel();
            pnlSearch = new Panel();
            pnlProfile = new Panel();
            lblMyName = new Label();
            btnLogout = new Button();
            pnlRight = new Panel();
            pnlInput = new Panel();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            pnlLeft.SuspendLayout();
            pnlSearch.SuspendLayout();
            pnlProfile.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlInput.SuspendLayout();
            SuspendLayout();
            // 
            // lstContacts
            // 
            lstContacts.BorderStyle = BorderStyle.None;
            lstContacts.DisplayMember = "Name";
            lstContacts.Dock = DockStyle.Fill;
            lstContacts.DrawMode = DrawMode.OwnerDrawFixed;
            lstContacts.Font = new Font("Segoe UI", 12F);
            lstContacts.ItemHeight = 60;
            lstContacts.Location = new Point(0, 120);
            lstContacts.Name = "lstContacts";
            lstContacts.Size = new Size(350, 580);
            lstContacts.TabIndex = 0;
            lstContacts.DrawItem += LstContacts_DrawItem;
            lstContacts.SelectedIndexChanged += LstContacts_SelectedIndexChanged;
            // 
            // rtfChat
            // 
            rtfChat.BackColor = Color.FromArgb(239, 234, 226);
            rtfChat.BorderStyle = BorderStyle.None;
            rtfChat.Dock = DockStyle.Fill;
            rtfChat.Font = new Font("Segoe UI", 11F);
            rtfChat.Location = new Point(0, 60);
            rtfChat.Name = "rtfChat";
            rtfChat.ReadOnly = true;
            rtfChat.Size = new Size(646, 562);
            rtfChat.TabIndex = 0;
            rtfChat.Text = "";
            // 
            // txtSearch
            // 
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Font = new Font("Segoe UI", 12F);
            txtSearch.Location = new Point(10, 10);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search contacts...";
            txtSearch.Size = new Size(330, 29);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            // 
            // txtMessage
            // 
            txtMessage.Enabled = false;
            txtMessage.Font = new Font("Segoe UI", 12F);
            txtMessage.Location = new Point(9, 18);
            txtMessage.Name = "txtMessage";
            txtMessage.PlaceholderText = "Type a message";
            txtMessage.Size = new Size(545, 29);
            txtMessage.TabIndex = 0;
            txtMessage.KeyDown += TxtMessage_KeyDown;
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.FromArgb(0, 168, 132);
            btnSend.Cursor = Cursors.Hand;
            btnSend.Enabled = false;
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSend.ForeColor = Color.White;
            btnSend.Location = new Point(563, 18);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(71, 32);
            btnSend.TabIndex = 1;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += BtnSend_Click;
            // 
            // lblChatHeader
            // 
            lblChatHeader.BackColor = Color.FromArgb(240, 242, 245);
            lblChatHeader.Dock = DockStyle.Top;
            lblChatHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblChatHeader.Location = new Point(0, 0);
            lblChatHeader.Name = "lblChatHeader";
            lblChatHeader.Padding = new Padding(10, 0, 0, 0);
            lblChatHeader.Size = new Size(646, 60);
            lblChatHeader.TabIndex = 2;
            lblChatHeader.Text = " Select a contact to start chatting";
            lblChatHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // splitContainer
            // 
            splitContainer.BackColor = Color.FromArgb(209, 215, 219);
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Location = new Point(0, 0);
            splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(pnlLeft);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(pnlRight);
            splitContainer.Size = new Size(1000, 700);
            splitContainer.SplitterDistance = 350;
            splitContainer.TabIndex = 0;
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.White;
            pnlLeft.Controls.Add(lstContacts);
            pnlLeft.Controls.Add(pnlSearch);
            pnlLeft.Controls.Add(pnlProfile);
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(350, 700);
            pnlLeft.TabIndex = 0;
            // 
            // pnlSearch
            // 
            pnlSearch.BackColor = Color.FromArgb(240, 242, 245);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Location = new Point(0, 60);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Padding = new Padding(10);
            pnlSearch.Size = new Size(350, 60);
            pnlSearch.TabIndex = 1;
            // 
            // pnlProfile
            // 
            pnlProfile.BackColor = Color.FromArgb(240, 242, 245);
            pnlProfile.Controls.Add(lblMyName);
            pnlProfile.Controls.Add(btnLogout);
            pnlProfile.Dock = DockStyle.Top;
            pnlProfile.Location = new Point(0, 0);
            pnlProfile.Name = "pnlProfile";
            pnlProfile.Padding = new Padding(15, 0, 15, 0);
            pnlProfile.Size = new Size(350, 60);
            pnlProfile.TabIndex = 2;
            // 
            // lblMyName
            // 
            lblMyName.Dock = DockStyle.Left;
            lblMyName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMyName.Location = new Point(15, 0);
            lblMyName.Name = "lblMyName";
            lblMyName.Size = new Size(200, 60);
            lblMyName.TabIndex = 0;
            lblMyName.Text = "My Profile";
            lblMyName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.Transparent;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLogout.ForeColor = Color.FromArgb(220, 53, 69);
            btnLogout.Location = new Point(245, 15);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(90, 30);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += BtnLogout_Click;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.FromArgb(239, 234, 226);
            pnlRight.Controls.Add(rtfChat);
            pnlRight.Controls.Add(pnlInput);
            pnlRight.Controls.Add(lblChatHeader);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(0, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(646, 700);
            pnlRight.TabIndex = 0;
            // 
            // pnlInput
            // 
            pnlInput.BackColor = Color.FromArgb(240, 242, 245);
            pnlInput.Controls.Add(txtMessage);
            pnlInput.Controls.Add(btnSend);
            pnlInput.Dock = DockStyle.Bottom;
            pnlInput.Location = new Point(0, 622);
            pnlInput.Name = "pnlInput";
            pnlInput.Padding = new Padding(15);
            pnlInput.Size = new Size(646, 78);
            pnlInput.TabIndex = 1;
            // 
            // ChatForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 700);
            Controls.Add(splitContainer);
            Name = "ChatForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SignalR Chats";
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            pnlProfile.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            pnlInput.ResumeLayout(false);
            pnlInput.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ListBox lstContacts;
        private System.Windows.Forms.RichTextBox rtfChat;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.Label lblChatHeader;
        private SplitContainer splitContainer;
        private Panel pnlLeft;
        private Panel pnlProfile;
        private Label lblMyName;
        private Button btnLogout;
        private Panel pnlSearch;
        private Panel pnlRight;
        private Panel pnlInput;
    }
}
