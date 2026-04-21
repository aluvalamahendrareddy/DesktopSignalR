using DesktopAppSingnalR.Data;
using DesktopAppSingnalR.Models;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.EntityFrameworkCore;

namespace DesktopAppSingnalR
{
    public partial class LoginForm : Form
    {
        private HubConnection _hubConnection;

        public LoginForm()
        {
            InitializeComponent();
            txtEmail.Text = "mahendra@email";
            txtPassword.Text = "mahendra@123";
        }

        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            btnLogin.Enabled = false;
            lblMessage.Text = "Connecting...";
            lblMessage.ForeColor = Color.Blue;

            // Dispose old connection if exists
            if (_hubConnection != null)
            {
                try { await _hubConnection.DisposeAsync(); } catch { }
                _hubConnection = null;
            }

            try
            {
                // Note: The Web App is running on localhost:5259 for HTTP and localhost:7191 for HTTPS (or 60805/44358 in IIS Express)
                // If it fails to connect, make sure the URL matches the launch profile. We try to use the one from Form1.
                _hubConnection = new HubConnectionBuilder()
                    .WithUrl("https://localhost:44358/userHub", options =>
                    {
                        options.HttpMessageHandlerFactory = (message) =>
                        {
                            if (message is System.Net.Http.HttpClientHandler clientHandler)
                                clientHandler.ServerCertificateCustomValidationCallback +=
                                    (s, certificate, chain, sslPolicyErrors) => { return true; };
                            return message;
                        };
                    })
                    .WithAutomaticReconnect()
                    .Build();

                await _hubConnection.StartAsync();

                var user = await _hubConnection.InvokeAsync<UserModel>("Login", txtEmail.Text.Trim(), txtPassword.Text);

                if (user != null)
                {
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = "Login successful!";

                    var chatForm = new ChatForm(_hubConnection, user);
                    this.Hide();
                    chatForm.FormClosed += (s, args) =>
                    {
                        if (chatForm.IsLogout)
                        {
                            this.Show();
                            btnLogin.Enabled = true;
                            lblMessage.Text = "Logged out successfully.";
                            lblMessage.ForeColor = Color.Blue;
                        }
                        else
                        {
                            this.Close();
                        }
                    };
                    chatForm.Show();
                }
                else
                {
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = "Invalid email or password.";
                    if (_hubConnection != null) await _hubConnection.StopAsync();
                    btnLogin.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                // If main fail, try local login but keep the hub connection object for later use
                await TryLocalLogin();
            }
        }

        private async Task TryLocalLogin()
        {
            lblMessage.Text = "Server offline. Checking Local DB...";
            lblMessage.ForeColor = Color.Orange;

            // Initialize the hub connection anyway so ChatForm can use it to reconnect later
            if (_hubConnection == null)
            {
                _hubConnection = new HubConnectionBuilder()
                    .WithUrl("https://localhost:44358/userHub", options =>
                    {
                        options.HttpMessageHandlerFactory = (message) =>
                        {
                            if (message is System.Net.Http.HttpClientHandler clientHandler)
                                clientHandler.ServerCertificateCustomValidationCallback +=
                                    (s, certificate, chain, sslPolicyErrors) => { return true; };
                            return message;
                        };
                    })
                    .WithAutomaticReconnect()
                    .Build();
            }

            try
            {
                using (var db = new UserDbContext())
                {
                    var email = txtEmail.Text.Trim();
                    var password = txtPassword.Text;
                    var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email && u.Password == password);

                    if (user != null)
                    {
                        lblMessage.ForeColor = Color.Green;
                        lblMessage.Text = "Login successful (Offline Mode)";

                        var chatForm = new ChatForm(_hubConnection, user);
                        this.Hide();
                        chatForm.FormClosed += (s, args) =>
                        {
                            if (chatForm.IsLogout)
                            {
                                this.Show();
                                btnLogin.Enabled = true;
                                lblMessage.Text = "Logged out successfully.";
                                lblMessage.ForeColor = Color.Blue;
                            }
                            else
                            {
                                this.Close();
                            }
                        };
                        chatForm.Show();
                    }
                    else
                    {
                        lblMessage.ForeColor = Color.Red;
                        lblMessage.Text = "Invalid email or password (Offline).";
                        btnLogin.Enabled = true;
                    }
                }
            }
            catch (Exception dbEx)
            {
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "Fatal Error: Database not found.";
                btnLogin.Enabled = true;
            }
        }

        private async Task FallbackConnectionAsync()
        {
            _hubConnection = new HubConnectionBuilder()
                .WithUrl("https://localhost:7191/userHub", options =>
                {
                    options.HttpMessageHandlerFactory = (message) =>
                    {
                        if (message is System.Net.Http.HttpClientHandler clientHandler)
                            clientHandler.ServerCertificateCustomValidationCallback +=
                                (s, certificate, chain, sslPolicyErrors) => { return true; };
                        return message;
                    };
                })
                .WithAutomaticReconnect()
                .Build();

            await _hubConnection.StartAsync();

            var user = await _hubConnection.InvokeAsync<UserModel>("Login", txtEmail.Text.Trim(), txtPassword.Text);

            if (user != null)
            {
                lblMessage.ForeColor = Color.Green;
                lblMessage.Text = "Login successful!";

                var chatForm = new ChatForm(_hubConnection, user);
                this.Hide();
                chatForm.FormClosed += (s, args) =>
                {
                    if (chatForm.IsLogout)
                    {
                        this.Show();
                        btnLogin.Enabled = true;
                        lblMessage.Text = "Logged out successfully.";
                        lblMessage.ForeColor = Color.Blue;
                    }
                    else
                    {
                        this.Close();
                    }
                };
                chatForm.Show();
            }
            else
            {
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "Invalid email or password.";
                await _hubConnection.StopAsync();
                btnLogin.Enabled = true;
            }
        }
    }
}
