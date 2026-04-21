using DesktopAppSingnalR.Data;
using DesktopAppSingnalR.Models;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

namespace DesktopAppSingnalR
{
    public partial class Form1 : Form
    {
        private HubConnection _hubConnection;
        private BindingList<UserModel> _usersList;
        private string _selectedUserId = string.Empty;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            _usersList = new BindingList<UserModel>();
            dataGridView.DataSource = _usersList;

            // Load initial state straight from shared Local Database
            await LoadDataFromLocalDbAsync();

            InitializeSignalR();
        }

        private async Task LoadDataFromLocalDbAsync()
        {
            try
            {
                using var context = new UserDbContext();
                var users = await context.Users.ToListAsync();
                Invoke(() =>
                {
                    _usersList.Clear();
                    foreach (var u in users)
                    {
                        _usersList.Add(u);
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to connect directly to the shared local database: {ex.Message}");
            }
        }

        #region SignalR Setup

        private async void InitializeSignalR()
        {
            _hubConnection = new HubConnectionBuilder()
                .WithUrl("https://localhost:44358/userHub", options =>
                {
                    // Bypass SSL validation for local development testing
                    options.HttpMessageHandlerFactory = (message) =>
                    {
                        if (message is System.Net.Http.HttpClientHandler clientHandler)
                            clientHandler.ServerCertificateCustomValidationCallback +=
                                (sender, certificate, chain, sslPolicyErrors) => { return true; };
                        return message;
                    };
                })
                .WithAutomaticReconnect()
                .Build();

            // Receive initial users from Hub. (Optional now since we load from DB, but ensures exact sync with Server)
            _hubConnection.On<IEnumerable<UserModel>>("InitializeUsers", (users) =>
            {
                Invoke(() =>
                {
                    _usersList.Clear();
                    foreach (var user in users)
                    {
                        _usersList.Add(user);
                    }
                });
            });

            // User Added
            _hubConnection.On<UserModel>("UserAdded", (user) =>
            {
                Invoke(() =>
                {
                    if (!_usersList.Any(u => u.Id == user.Id))
                        _usersList.Add(user);
                });
            });

            // User Updated
            _hubConnection.On<UserModel>("UserUpdated", (user) =>
            {
                Invoke(() =>
                {
                    var existing = _usersList.FirstOrDefault(u => u.Id == user.Id);
                    if (existing != null)
                    {
                        var index = _usersList.IndexOf(existing);
                        _usersList[index] = user;
                    }
                });
            });

            // User Deleted
            _hubConnection.On<string>("UserDeleted", (id) =>
            {
                Invoke(() =>
                {
                    var existing = _usersList.FirstOrDefault(u => u.Id == id);
                    if (existing != null)
                    {
                        _usersList.Remove(existing);
                    }
                });
            });

            // Connection closed
            _hubConnection.Closed += async (error) =>
            {
                Invoke(() =>
                {
                    lblStatus.Text = "Status: Disconnected. Operating exclusively on LocalDb.";
                    lblStatus.ForeColor = Color.Red;
                });

                await Task.Delay(2000);
                await ConnectWithRetryAsync();
            };

            await ConnectWithRetryAsync();
        }

        private async Task ConnectWithRetryAsync()
        {
            while (_hubConnection.State == HubConnectionState.Disconnected)
            {
                try
                {
                    Invoke(() =>
                    {
                        lblStatus.Text = "Status: Connecting to WebApp Hub...";
                        lblStatus.ForeColor = Color.Orange;
                    });

                    await _hubConnection.StartAsync();

                    Invoke(() =>
                    {
                        lblStatus.Text = "Status: Connected to Real-time Sync.";
                        lblStatus.ForeColor = Color.Green;
                    });

                    return; // exit retry loop if successful
                }
                catch (Exception ex)
                {
                    Invoke(() =>
                    {
                        lblStatus.Text = $"Status: Web API Offline. Writes executing safely via DB. ({ex.Message})";
                        lblStatus.ForeColor = Color.Red;
                    });
                    await Task.Delay(5000); // Wait 5 seconds before retrying
                }
            }
        }

        #endregion

        #region Grid Events

        private void DataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                var row = dataGridView.SelectedRows[0];

                _selectedUserId = row.Cells["Id"].Value?.ToString() ?? "";
                txtEditName.Text = row.Cells["Name"].Value?.ToString();
                txtEditEmail.Text = row.Cells["Email"].Value?.ToString();

                btnUpdateUser.Enabled = true;
                btnDeleteUser.Enabled = true;
            }
            else
            {
                ClearEditInputs();
            }
        }

        #endregion

        #region CRUD Operations

        private async void BtnAddUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddName.Text) || string.IsNullOrWhiteSpace(txtAddEmail.Text))
            {
                MessageBox.Show("Please fill out Name and Email before adding a user.");
                return;
            }

            var user = new UserModel
            {
                Id = GenerateId(16),
                Name = txtAddName.Text.Trim(),
                Email = txtAddEmail.Text.Trim(),
                Password = "ChangeMe123" // Default password
            };

            if (_hubConnection.State == HubConnectionState.Connected)
            {
                // Let the server push to DB and broadcast back
                await _hubConnection.InvokeAsync("AddUser", user);
            }
            else
            {
                // OFFLINE MODE: Save to Shared EF DB manually, update UI immediately.
                using var context = new UserDbContext();
                await context.Users.AddAsync(user);
                await context.SaveChangesAsync();

                _usersList.Add(user); // Optimistic updating
                MessageBox.Show("The Web App is Offline! Saved correctly to the shared local database directly.", "Offline Write Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            ClearAddInputs();
        }

        private async void BtnUpdateUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedUserId)) return;

            var user = new UserModel
            {
                Id = _selectedUserId,
                Name = txtEditName.Text.Trim(),
                Email = txtEditEmail.Text.Trim()
            };

            if (_hubConnection.State == HubConnectionState.Connected)
            {
                await _hubConnection.InvokeAsync("UpdateUser", user);
            }
            else
            {
                // OFFLINE MODE: Update Shared EF DB manually
                using var context = new UserDbContext();
                var existingDb = await context.Users.FindAsync(user.Id);
                if (existingDb != null)
                {
                    existingDb.Name = user.Name;
                    existingDb.Email = user.Email;
                    await context.SaveChangesAsync();
                }

                // Update UI optimistically
                var existingList = _usersList.FirstOrDefault(u => u.Id == user.Id);
                if (existingList != null)
                {
                    var index = _usersList.IndexOf(existingList);
                    _usersList[index] = user;
                }
                MessageBox.Show("The Web App is Offline! Changed directly via shared local database.", "Offline Write Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            ClearEditInputs();
        }

        private async void BtnDeleteUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedUserId)) return;

            if (_hubConnection.State == HubConnectionState.Connected)
            {
                await _hubConnection.InvokeAsync("DeleteUser", _selectedUserId);
            }
            else
            {
                // OFFLINE MODE: Delete from Shared EF DB Manually
                using var context = new UserDbContext();
                var existingDb = await context.Users.FindAsync(_selectedUserId);
                if (existingDb != null)
                {
                    context.Users.Remove(existingDb);
                    await context.SaveChangesAsync();
                }

                // Update UI Optimistically
                var existingList = _usersList.FirstOrDefault(u => u.Id == _selectedUserId);
                if (existingList != null)
                {
                    _usersList.Remove(existingList);
                }
                MessageBox.Show("The Web App is Offline! Record deleted directly via shared local database.", "Offline Write Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            ClearEditInputs();
        }

        #endregion

        #region Helpers

        private void ClearAddInputs()
        {
            txtAddName.Clear();
            txtAddEmail.Clear();
        }

        private void ClearEditInputs()
        {
            _selectedUserId = "";
            txtEditName.Clear();
            txtEditEmail.Clear();

            btnUpdateUser.Enabled = false;
            btnDeleteUser.Enabled = false;
            dataGridView.ClearSelection();
        }

        private string GenerateId(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        #endregion
    }
}