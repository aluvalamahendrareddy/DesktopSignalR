using DesktopAppSingnalR.Data;
using DesktopAppSingnalR.Models;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.EntityFrameworkCore;

namespace DesktopAppSingnalR
{
    public partial class ChatForm : Form
    {
        private HubConnection _hubConnection;
        private UserModel _currentUser;
        public bool IsLogout { get; private set; } = false;

        private bool _isUpdatingList = false;
        private List<UserModel> _allUsers = new List<UserModel>();
        private UserModel _selectedUser = null;
        private Queue<ChatMessage> _offlineQueue = new Queue<ChatMessage>();
        private System.Windows.Forms.Timer _reconnectTimer;
        private HashSet<string> _recentMessages = new HashSet<string>();

        public ChatForm(HubConnection hubConnection, UserModel currentUser)
        {
            InitializeComponent();
            _hubConnection = hubConnection;
            _currentUser = currentUser;
            this.Text = $"SignalRChats - {currentUser.Name}" + (hubConnection.State != HubConnectionState.Connected ? " [OFFLINE]" : "");

            _reconnectTimer = new System.Windows.Forms.Timer();
            _reconnectTimer.Interval = 5000;
            _reconnectTimer.Tick += async (s, e) =>
            {
                if (_hubConnection.State == HubConnectionState.Disconnected)
                {
                    try
                    {
                        await _hubConnection.StartAsync();
                        await HandleReconnection();
                    }
                    catch { }
                }
            };
            _reconnectTimer.Start();

            lblMyName.Text = currentUser.Name;
            SetupSignalR();
        }

        protected override async void OnFormClosing(FormClosingEventArgs e)
        {
            if (_reconnectTimer != null)
            {
                _reconnectTimer.Stop();
                _reconnectTimer.Dispose();
                _reconnectTimer = null;
            }

            if (!IsLogout && _hubConnection != null)
            {
                // Explicitly stop on close to ensure server marks us as offline immediately
                try { await _hubConnection.StopAsync(); } catch { }
            }

            base.OnFormClosing(e);
        }

        private async void BtnLogout_Click(object sender, EventArgs e)
        {
            IsLogout = true;
            if (_hubConnection != null)
            {
                try { await _hubConnection.StopAsync(); } catch { }
            }
            this.Close();
        }

        private void LstContacts_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            e.DrawBackground();

            var user = (UserModel)lstContacts.Items[e.Index];
            Brush textBrush = ((e.State & DrawItemState.Selected) == DrawItemState.Selected) ? Brushes.White : Brushes.Black;
            Brush secondaryBrush = user.IsOnline ? Brushes.SeaGreen : Brushes.Gray;
            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected) secondaryBrush = Brushes.WhiteSmoke;

            string statusText = user.IsOnline ? "Online" : "Offline";

            // Draw Name
            e.Graphics.DrawString(user.Name, new Font("Segoe UI", 12, FontStyle.Bold), textBrush, e.Bounds.Left + 15, e.Bounds.Top + 10);

            // Draw Status
            e.Graphics.DrawString(statusText, new Font("Segoe UI", 9), secondaryBrush, e.Bounds.Left + 15, e.Bounds.Top + 35);

            // Draw Last Message Time (Top Right)
            if (user.LastMessageTime.HasValue)
            {
                string timeStr = user.LastMessageTime.Value.ToLocalTime().ToString("hh:mm tt");
                var timeSize = e.Graphics.MeasureString(timeStr, new Font("Segoe UI", 8));
                e.Graphics.DrawString(timeStr, new Font("Segoe UI", 8), secondaryBrush, e.Bounds.Right - timeSize.Width - 10, e.Bounds.Top + 15);
            }

            // Draw Unread Badge (Bottom Right)
            if (user.UnreadCount > 0)
            {
                int badgeSize = 22;
                int badgeX = e.Bounds.Right - badgeSize - 10;
                int badgeY = e.Bounds.Top + 30;

                using (var badgeBrush = new SolidBrush(Color.FromArgb(37, 211, 102)))
                {
                    e.Graphics.FillEllipse(badgeBrush, badgeX, badgeY, badgeSize, badgeSize);
                }

                string countStr = user.UnreadCount.ToString();
                var countSize = e.Graphics.MeasureString(countStr, new Font("Segoe UI", 8, FontStyle.Bold));
                e.Graphics.DrawString(countStr, new Font("Segoe UI", 8, FontStyle.Bold), Brushes.White,
                    badgeX + (badgeSize - countSize.Width) / 2,
                    badgeY + (badgeSize - countSize.Height) / 2);
            }

            e.DrawFocusRectangle();
        }

        private async Task HandleReconnection()
        {
            if (this.IsDisposed || this.Disposing) return;

            Invoke((MethodInvoker)(() =>
            {
                if (!this.IsDisposed) this.Text = $"SignalRChats - {_currentUser.Name}";
            }));

            // Re-register with the hub so the server knows who is on this new connectionId
            try { await _hubConnection.InvokeAsync("ReRegister", _currentUser.Id); } catch { }

            // Refresh everything on reconnect
            await RefreshAllData();

            // Process offline queue
            while (_offlineQueue.Count > 0)
            {
                var m = _offlineQueue.Dequeue();
                try
                {
                    await _hubConnection.InvokeAsync("SendPrivateMessage", m.ReceiverId, m.Content);
                }
                catch
                {
                    _offlineQueue.Enqueue(m);
                    break;
                }
            }
        }

        private async void SetupSignalR()
        {
            if (_hubConnection != null)
            {
                _hubConnection.On<ChatMessage>("ReceiveMessage", async message =>
                {
                    if (this.IsDisposed || this.Disposing) return;

                    if (_selectedUser != null &&
                        ((message.SenderId == _selectedUser.Id && message.ReceiverId == _currentUser.Id) ||
                         (message.SenderId == _currentUser.Id && message.ReceiverId == _selectedUser.Id)))
                    {
                        if (message.SenderId == _selectedUser.Id)
                        {
                            await _hubConnection.InvokeAsync("MarkMessagesAsRead", _selectedUser.Id);
                            message.IsRead = true;
                        }
                        Invoke((MethodInvoker)(() => { if (!this.IsDisposed) AppendMessage(message); }));
                    }
                    else if (message.ReceiverId == _currentUser.Id)
                    {
                        Invoke((MethodInvoker)(() =>
                        {
                            if (this.IsDisposed) return;
                            var sender = _allUsers.FirstOrDefault(u => u.Id == message.SenderId);
                            if (sender != null)
                            {
                                sender.UnreadCount++;
                                sender.LastMessageTime = message.Timestamp;
                                UpdateContactList(txtSearch.Text);
                            }
                        }));
                    }
                });

                _hubConnection.On<string, bool, DateTime?>("UserStatusChanged", (userId, isOnline, lastSeen) =>
                {
                    if (this.IsDisposed || this.Disposing) return;
                    Invoke((MethodInvoker)(() =>
                    {
                        if (this.IsDisposed) return;
                        var userInst = _allUsers.FirstOrDefault(u => u.Id == userId);
                        if (userInst != null)
                        {
                            userInst.IsOnline = isOnline;
                            userInst.LastSeen = lastSeen;

                            if (_selectedUser != null && _selectedUser.Id == userId)
                            {
                                _selectedUser.IsOnline = isOnline;
                                _selectedUser.LastSeen = lastSeen;
                                UpdateChatHeaderInfo();
                            }

                            UpdateContactList(txtSearch.Text);
                        }
                    }));
                });

                _hubConnection.On<string>("MessagesMarkedAsRead", async readerId =>
                {
                    if (this.IsDisposed || this.Disposing) return;
                    if (_selectedUser != null && _selectedUser.Id == readerId)
                    {
                        var history = await LoadHistoryFromDb(_selectedUser.Id);
                        Invoke((MethodInvoker)(() =>
                        {
                            if (this.IsDisposed) return;
                            rtfChat.Clear();
                            _recentMessages.Clear();
                            foreach (var msg in history)
                            {
                                AppendMessage(msg);
                            }
                        }));
                    }
                });

                _hubConnection.Reconnected += async (connectionId) =>
                {
                    await HandleReconnection();
                };

                _hubConnection.Closed += (err) =>
                {
                    if (!this.IsDisposed && !this.Disposing)
                    {
                        Invoke((MethodInvoker)(() =>
                        {
                            if (!this.IsDisposed) this.Text = $"SignalRChats - {_currentUser.Name} [OFFLINE]";
                        }));
                    }
                    return Task.CompletedTask;
                };
            }

            try
            {
                if (_hubConnection != null && _hubConnection.State == HubConnectionState.Connected)
                {
                    _allUsers = await _hubConnection.InvokeAsync<List<UserModel>>("GetUsersForChat");
                }
                else
                {
                    using (var db = new UserDbContext())
                    {
                        _allUsers = await db.Users.ToListAsync();
                    }
                }
                UpdateContactList("");
            }
            catch (Exception ex)
            {
                await RefreshAllData();
            }
        }

        private async Task RefreshAllData()
        {
            try
            {
                if (_hubConnection != null && _hubConnection.State == HubConnectionState.Connected)
                {
                    _allUsers = await _hubConnection.InvokeAsync<List<UserModel>>("GetUsersForChat");
                }
                else
                {
                    using (var db = new UserDbContext())
                    {
                        _allUsers = await db.Users.ToListAsync();
                    }
                }
                // Get history if someone is selected
                List<ChatMessage> history = null;
                if (_selectedUser != null)
                {
                    history = await LoadHistoryFromDb(_selectedUser.Id);
                }

                Invoke((MethodInvoker)(() =>
                {
                    UpdateContactList(txtSearch.Text);
                    if (_selectedUser != null)
                    {
                        UpdateChatHeaderInfo();
                        if (history != null)
                        {
                            rtfChat.Clear();
                            foreach (var msg in history)
                            {
                                AppendMessage(msg);
                            }
                        }
                    }
                }));
            }
            catch { }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            UpdateContactList(txtSearch.Text);
        }

        private void UpdateContactList(string filter)
        {
            if (_isUpdatingList) return;
            _isUpdatingList = true;
            try
            {
                var filtered = _allUsers
                    .Where(u => u.Id != _currentUser.Id)
                    .Where(u => string.IsNullOrEmpty(filter) || u.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
                    .OrderByDescending(u => u.LastMessageTime ?? DateTime.MinValue)
                    .ToList();

                lstContacts.DataSource = null; // force refresh
                lstContacts.DisplayMember = "Name";
                lstContacts.DataSource = filtered;

                if (_selectedUser != null)
                {
                    // Try to keep selection
                    for (int i = 0; i < lstContacts.Items.Count; i++)
                    {
                        if (((UserModel)lstContacts.Items[i]).Id == _selectedUser.Id)
                        {
                            lstContacts.SelectedIndex = i;
                            break;
                        }
                    }
                }
                else
                {
                    lstContacts.ClearSelected();
                }
            }
            finally
            {
                _isUpdatingList = false;
            }
        }

        private async void LstContacts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingList) return;

            if (lstContacts.SelectedItem is UserModel user)
            {
                _selectedUser = user;
                _selectedUser.UnreadCount = 0; // Clear locally immediately
                UpdateContactList(txtSearch.Text); // Refresh to clear badge

                UpdateChatHeaderInfo();
                txtMessage.Enabled = true;
                btnSend.Enabled = true;
                rtfChat.Clear();

                try
                {
                    if (_hubConnection != null && _hubConnection.State == HubConnectionState.Connected)
                    {
                        await _hubConnection.InvokeAsync("MarkMessagesAsRead", user.Id);
                    }
                    else
                    {
                        await MarkMessagesAsReadLocally(user.Id);
                    }

                    var history = await LoadHistoryFromDb(user.Id);
                    foreach (var msg in history)
                    {
                        AppendMessage(msg);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load chat history: " + ex.Message);
                }
            }
        }

        private async Task<List<ChatMessage>> LoadHistoryFromDb(string otherUserId)
        {
            using (var db = new UserDbContext())
            {
                return await db.Messages
                    .Where(m => (m.SenderId == _currentUser.Id && m.ReceiverId == otherUserId) ||
                                (m.SenderId == otherUserId && m.ReceiverId == _currentUser.Id))
                    .OrderBy(m => m.Timestamp)
                    .ToListAsync();
            }
        }

        private async Task MarkMessagesAsReadLocally(string senderId)
        {
            using (var db = new UserDbContext())
            {
                var unread = await db.Messages
                    .Where(m => m.SenderId == senderId && m.ReceiverId == _currentUser.Id && !m.IsRead)
                    .ToListAsync();
                if (unread.Any())
                {
                    foreach (var m in unread) m.IsRead = true;
                    await db.SaveChangesAsync();
                }
            }
        }

        private void UpdateChatHeaderInfo()
        {
            if (_selectedUser == null) return;
            string statusStr = _selectedUser.IsOnline ? "Online" : $"Last seen: {(_selectedUser.LastSeen?.ToLocalTime().ToString() ?? "Unknown")}";
            lblChatHeader.Text = $" Chatting with {_selectedUser.Name}\n ({statusStr})";
        }

        private async void BtnSend_Click(object sender, EventArgs e)
        {
            await SendMessage();
        }

        private async void TxtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await SendMessage();
            }
        }

        private async Task SendMessage()
        {
            var text = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(text) || _selectedUser == null) return;

            txtMessage.Clear();
            var msgObj = new ChatMessage { Content = text, SenderId = _currentUser.Id, ReceiverId = _selectedUser.Id, Timestamp = DateTime.UtcNow, IsRead = false };

            // Always save to Local DB first to ensure persistence
            try
            {
                using (var db = new UserDbContext())
                {
                    db.Messages.Add(msgObj);
                    await db.SaveChangesAsync();
                }

                // Update local UI state
                if (_selectedUser != null)
                {
                    _selectedUser.LastMessageTime = msgObj.Timestamp;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
                return;
            }

            if (_hubConnection == null || _hubConnection.State != HubConnectionState.Connected)
            {
                _offlineQueue.Enqueue(msgObj);
                AppendMessage(msgObj);
                return;
            }

            try
            {
                await _hubConnection.InvokeAsync("SendPrivateMessage", _selectedUser.Id, text);
            }
            catch
            {
                _offlineQueue.Enqueue(msgObj);
                AppendMessage(msgObj);
            }
        }

        private void AppendMessage(ChatMessage message)
        {
            if (string.IsNullOrEmpty(message.MessageId)) message.MessageId = Guid.NewGuid().ToString();

            if (_recentMessages.Contains(message.MessageId)) return;

            _recentMessages.Add(message.MessageId);
            if (_recentMessages.Count > 1000) _recentMessages.Clear();

            bool isMe = message.SenderId == _currentUser.Id;
            var time = message.Timestamp.ToLocalTime().ToString("hh:mm tt");

            string tickStr = "";
            if (isMe)
            {
                if (message.IsRead) tickStr = " ✓✓";
                else if (_selectedUser != null && _selectedUser.IsOnline) tickStr = " ✓✓";
                else tickStr = " ✓";
            }

            rtfChat.SelectionAlignment = isMe ? HorizontalAlignment.Right : HorizontalAlignment.Left;

            rtfChat.SelectionIndent = isMe ? 50 : 10;
            rtfChat.SelectionRightIndent = isMe ? 10 : 50;

            rtfChat.SelectionFont = new Font("Segoe UI", 10, FontStyle.Bold);
            rtfChat.SelectionColor = isMe ? Color.FromArgb(0, 168, 132) : Color.FromArgb(83, 106, 120);
            rtfChat.AppendText(isMe ? "You" : $"{_selectedUser.Name}");

            rtfChat.SelectionFont = new Font("Segoe UI", 8, FontStyle.Regular);
            rtfChat.SelectionColor = Color.Gray;
            rtfChat.AppendText(!isMe ? $" [{time}]\n" : "\n");

            rtfChat.SelectionFont = new Font("Segoe UI", 11, FontStyle.Regular);
            rtfChat.SelectionColor = Color.Black;
            rtfChat.AppendText($"{message.Content}\n");

            if (isMe)
            {
                rtfChat.SelectionFont = new Font("Segoe UI", 8, FontStyle.Regular);
                rtfChat.SelectionColor = message.IsRead ? Color.DeepSkyBlue : Color.Gray;
                rtfChat.AppendText($"{time}{tickStr}\n");
            }
            rtfChat.AppendText("\n");

            rtfChat.SelectionIndent = 0;
            rtfChat.SelectionRightIndent = 0;
            rtfChat.SelectionAlignment = HorizontalAlignment.Left;

            rtfChat.ScrollToCaret();
        }
    }
}
