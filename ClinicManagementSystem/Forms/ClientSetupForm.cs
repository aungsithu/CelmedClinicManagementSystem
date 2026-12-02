using ClinicManagementSystem.Database;
using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;

namespace ClinicManagementSystem.Forms
{
    public class ClientSetupForm : Form
    {
        private Guna2TextBox txtServerIP = new();
        private Guna2TextBox txtDatabase = new();
        private Guna2TextBox txtUsername = new();
        private Guna2TextBox txtPassword = new();
        private Label lblStatus = new();

        public ClientSetupForm()
        {
            Text = "🔌  Connect to Clinic Server";
            Size = new Size(480, 420);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;
            Font = new Font("Leelawadee UI", 10);
            BuildUI();
            LoadCurrent();
        }

        private void BuildUI()
        {
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(30, 41, 59)
            };
            header.Controls.Add(new Label
            {
                Text = "🔌  Connect to Clinic Server / เชื่อมต่อเซิร์ฟเวอร์",
                Font = new Font("Leelawadee UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0)
            });

            var infoBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(232, 244, 253),
                Padding = new Padding(15, 8, 15, 0)
            };
            infoBar.Controls.Add(new Label
            {
                Text = "ℹ️  Enter the IP address of the main clinic PC (server).\n" +
                       "Ask your admin for the server IP and credentials.",
                Font = new Font("Leelawadee UI", 8),
                ForeColor = Color.FromArgb(2, 84, 153),
                Dock = DockStyle.Fill
            });

            var scroll = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25, 15, 25, 10),
                AutoScroll = true,
                BackColor = Color.White
            };

            int y = 15;
            void AddField(string label, Guna2TextBox txt,
                bool isPassword = false)
            {
                scroll.Controls.Add(new Label
                {
                    Text = label,
                    Location = new Point(0, y),
                    AutoSize = true,
                    Font = new Font("Leelawadee UI", 9),
                    ForeColor = Color.FromArgb(71, 85, 105)
                });
                y += 22;
                txt.Location = new Point(0, y);
                txt.Width = 400;
                txt.Height = 38;
                txt.Font = new Font("Leelawadee UI", 10);
                txt.BorderRadius = 6;
                txt.BorderColor = Color.FromArgb(203, 213, 225);
                txt.FillColor = Color.FromArgb(248, 250, 252);
                if (isPassword)
                {
                    txt.UseSystemPasswordChar = true;
                }
                scroll.Controls.Add(txt);
                y += 50;
            }

            AddField("🖥️  Server IP Address (e.g. 192.168.1.100)", txtServerIP);
            AddField("🗄️  Database Name (default: ClinicDB)", txtDatabase);
            AddField("👤  SQL Username (default: sa)", txtUsername);
            AddField("🔑  SQL Password", txtPassword, isPassword: true);

            // Status label
            lblStatus = new Label
            {
                Location = new Point(0, y),
                Width = 400,
                Height = 30,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 116, 139),
                Text = ""
            };
            scroll.Controls.Add(lblStatus);

            var footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 58,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(15, 10, 15, 10)
            };

            var btnTest = new Guna2Button
            {
                Text = "🔍  Test Connection",
                Width = 160,
                Height = 36,
                FillColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(15, 11)
            };
            btnTest.Click += BtnTest_Click;

            var btnSave = new Guna2Button
            {
                Text = "💾  Save & Connect",
                Width = 160,
                Height = 36,
                FillColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(185, 11)
            };
            btnSave.Click += BtnSave_Click;

            var btnCancel = new Button
            {
                Text = "Cancel",
                Width = 80,
                Height = 36,
                Location = new Point(355, 11),
                Font = new Font("Leelawadee UI", 9)
            };
            btnCancel.Click += (s, e) => Close();

            footer.Controls.AddRange(new Control[] { btnTest, btnSave, btnCancel });

            Controls.Add(scroll);
            Controls.Add(footer);
            Controls.Add(infoBar);
            Controls.Add(header);
        }

        private void LoadCurrent()
        {
            // Pre-fill from existing connection string
            try
            {
                var builder = new SqlConnectionStringBuilder(LocalConfig.ConnectionString);
                string server = builder.DataSource;
                // Extract IP from server string (e.g. "192.168.1.100\SQLEXPRESS,1433")
                txtServerIP.Text = server.Split('\\')[0].Split(',')[0];
                txtDatabase.Text = builder.InitialCatalog;
                txtUsername.Text = builder.UserID;
                txtPassword.Text = builder.Password;
            }
            catch
            {
                txtDatabase.Text = "ClinicDB";
                txtUsername.Text = "sa";
            }
        }

        private string BuildConnectionString()
        {
            string ip = txtServerIP.Text.Trim();
            string db = txtDatabase.Text.Trim();
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text;

            return $"Server={ip}\\SQLEXPRESS,1433;" +
                   $"Database={db};" +
                   $"User Id={user};" +
                   $"Password={pass};" +
                   $"TrustServerCertificate=True;" +
                   $"Connection Timeout=10;";
        }

        private void BtnTest_Click(object? sender, EventArgs e)
        {
            lblStatus.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatus.Text = "⏳  Testing connection...";
            Application.DoEvents();

            try
            {
                string connStr = BuildConnectionString();
                using var conn = new SqlConnection(connStr);
                conn.Open();
                lblStatus.ForeColor = Color.FromArgb(76, 175, 80);
                lblStatus.Text = $"✅  Connected! Server: {conn.ServerVersion}";
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Color.FromArgb(244, 67, 54);
                lblStatus.Text = $"❌  Failed: {ex.Message}";
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServerIP.Text))
            {
                MessageBox.Show("Please enter the server IP address!",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Test first
            BtnTest_Click(sender, e);
            if (!lblStatus.Text.StartsWith("✅"))
            {
                if (MessageBox.Show(
                    "Connection test failed. Save anyway?",
                    "Warning", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) == DialogResult.No)
                    return;
            }

            // Save connection string
            LocalConfig.Save(BuildConnectionString(), true, false);
            AppSettings.Reload();

            MessageBox.Show(
                "✅  Connection saved!\n\nThe app will now use this server.\nRestart the app to apply changes.",
                "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}