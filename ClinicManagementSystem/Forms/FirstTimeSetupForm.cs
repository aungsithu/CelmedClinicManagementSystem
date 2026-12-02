using ClinicManagementSystem.Database;
using Guna.UI2.WinForms;

namespace ClinicManagementSystem.Forms
{
    public class FirstTimeSetupForm : Form
    {
        private Guna2TextBox txtServer = new();
        private Guna2TextBox txtDatabase = new();
        private Guna2TextBox txtUsername = new();
        private Guna2TextBox txtPassword = new();
        private RadioButton rdoWinAuth = new();
        private RadioButton rdoSqlAuth = new();
        private Label lblStatus = new();
        private bool _isServer = false;

        public FirstTimeSetupForm(bool isServer = false)
        {
            _isServer = isServer;
            Text = "🏥  Celmed Clinic — First Time Setup";
            Size = new Size(560, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ControlBox = false; // Can't close without completing setup
            BuildUI();
        }

        private void BuildUI()
        {
            // Header
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 120,
                BackColor = Color.FromArgb(30, 41, 59)
            };

            // Logo
            var logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                "Resources", "celmed_logo.png");
            if (File.Exists(logoPath))
            {
                var pic = new PictureBox
                {
                    Image = Image.FromFile(logoPath),
                    Size = new Size(70, 70),
                    Location = new Point(30, 25),
                    SizeMode = PictureBoxSizeMode.Zoom
                };
                header.Controls.Add(pic);
            }

            header.Controls.Add(new Label
            {
                Text = "Celmed Clinic",
                Font = new Font("Leelawadee UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(115, 25),
                AutoSize = true
            });
            header.Controls.Add(new Label
            {
                Text = "First Time Setup / ตั้งค่าครั้งแรก",
                Font = new Font("Leelawadee UI", 10),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(115, 62),
                AutoSize = true
            });
            header.Controls.Add(new Label
            {
                Text = "Step 1 of 1 — Database Connection",
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(115, 88),
                AutoSize = true
            });

            // Setup type selector
            var pnlType = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(241, 245, 249),
                Padding = new Padding(25, 15, 25, 0)
            };
            pnlType.Controls.Add(new Label
            {
                Text = "This PC is:",
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(25, 15),
                AutoSize = true
            });

            var rdoServer = new RadioButton
            {
                Text = "🖥️  Server PC (SQL Server installed here)",
                Font = new Font("Leelawadee UI", 9),
                Location = new Point(25, 35),
                AutoSize = true,
                Checked = _isServer
            };
            var rdoClient = new RadioButton
            {
                Text = "💻  Client PC (connects to server on network)",
                Font = new Font("Leelawadee UI", 9),
                Location = new Point(280, 35),
                AutoSize = true,
                Checked = !_isServer
            };

            rdoServer.CheckedChanged += (s, e) =>
            {
                _isServer = rdoServer.Checked;
                UpdateServerFields();
            };
            rdoClient.CheckedChanged += (s, e) =>
            {
                _isServer = rdoServer.Checked;
                UpdateServerFields();
            };

            pnlType.Controls.AddRange(new Control[] { rdoServer, rdoClient });

            // Form fields
            var scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(25, 15, 25, 15)
            };

            int y = 15;

            // PC Type hint
            var lblHint = new Label
            {
                Name = "lblHint",
                Text = _isServer
                    ? "💡 Server PC: Use Windows Authentication (recommended)"
                    : "💡 Client PC: Enter the Server PC's IP address below",
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(2, 136, 209),
                Location = new Point(0, y),
                AutoSize = true
            };
            scroll.Controls.Add(lblHint);
            y += 35;

            // Server field
            scroll.Controls.Add(MakeLabel("Server Address / ที่อยู่เซิร์ฟเวอร์", y));
            y += 22;
            txtServer = MakeTxt();
            txtServer.Location = new Point(0, y);
            txtServer.PlaceholderText = _isServer
                ? ".\\SQLEXPRESS  (local server)"
                : "192.168.1.100\\SQLEXPRESS";
            txtServer.Text = _isServer ? ".\\SQLEXPRESS" : "";
            scroll.Controls.Add(txtServer);
            y += 48;

            // Database field
            scroll.Controls.Add(MakeLabel("Database Name / ชื่อฐานข้อมูล", y));
            y += 22;
            txtDatabase = MakeTxt();
            txtDatabase.Location = new Point(0, y);
            txtDatabase.Text = "ClinicDB";
            scroll.Controls.Add(txtDatabase);
            y += 48;

            // Auth type
            scroll.Controls.Add(MakeLabel("Authentication Type / ประเภทการเข้าสู่ระบบ", y));
            y += 22;

            rdoWinAuth = new RadioButton
            {
                Text = "Windows Authentication (Server PC)",
                Font = new Font("Leelawadee UI", 9),
                Location = new Point(0, y),
                AutoSize = true,
                Checked = _isServer
            };
            rdoSqlAuth = new RadioButton
            {
                Text = "SQL Server Authentication (Client PC)",
                Font = new Font("Leelawadee UI", 9),
                Location = new Point(0, y + 28),
                AutoSize = true,
                Checked = !_isServer
            };
            rdoWinAuth.CheckedChanged += (s, e) => UpdateAuthFields(scroll);
            rdoSqlAuth.CheckedChanged += (s, e) => UpdateAuthFields(scroll);
            scroll.Controls.AddRange(new Control[] { rdoWinAuth, rdoSqlAuth });
            y += 65;

            // Username
            scroll.Controls.Add(MakeLabel("Username / ชื่อผู้ใช้ (SQL Auth)", y));
            y += 22;
            txtUsername = MakeTxt();
            txtUsername.Name = "txtUsername";
            txtUsername.Location = new Point(0, y);
            txtUsername.Text = "sa";
            txtUsername.Enabled = !_isServer;
            scroll.Controls.Add(txtUsername);
            y += 48;

            // Password
            scroll.Controls.Add(MakeLabel("Password / รหัสผ่าน (SQL Auth)", y));
            y += 22;
            txtPassword = MakeTxt();
            txtPassword.Name = "txtPassword";
            txtPassword.Location = new Point(0, y);
            txtPassword.PasswordChar = '●';
            txtPassword.Enabled = !_isServer;
            scroll.Controls.Add(txtPassword);
            y += 48;

            // Status
            lblStatus = new Label
            {
                Text = "",
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(76, 175, 80),
                Location = new Point(0, y),
                AutoSize = true
            };
            scroll.Controls.Add(lblStatus);

            // Footer buttons
            var footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 65,
                BackColor = Color.FromArgb(248, 250, 252)
            };

            var btnTest = new Guna2Button
            {
                Text = "🔌  Test Connection",
                Width = 160,
                Height = 38,
                FillColor = Color.FromArgb(2, 136, 209),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(25, 13)
            };
            btnTest.Click += BtnTest_Click;

            var btnSave = new Guna2Button
            {
                Text = "✅  Save & Start App",
                Width = 160,
                Height = 38,
                FillColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(195, 13)
            };
            btnSave.Click += BtnSave_Click;

            var btnExit = new Guna2Button
            {
                Text = "Exit",
                Width = 80,
                Height = 38,
                FillColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 9),
                Cursor = Cursors.Hand,
                Location = new Point(365, 13)
            };
            btnExit.Click += (s, e) => Application.Exit();

            footer.Controls.AddRange(new Control[] { btnTest, btnSave, btnExit });

            Controls.AddRange(new Control[]
                { scroll, footer, pnlType, header });
        }

        private void UpdateServerFields()
        {
            txtServer.Text = _isServer ? ".\\SQLEXPRESS" : "";
            txtServer.PlaceholderText = _isServer
                ? ".\\SQLEXPRESS"
                : "192.168.1.100\\SQLEXPRESS";
            rdoWinAuth.Checked = _isServer;
            rdoSqlAuth.Checked = !_isServer;
            txtUsername.Enabled = !_isServer;
            txtPassword.Enabled = !_isServer;
        }

        private void UpdateAuthFields(Panel scroll)
        {
            foreach (Control c in scroll.Controls)
            {
                if (c.Name == "txtUsername") c.Enabled = rdoSqlAuth.Checked;
                if (c.Name == "txtPassword") c.Enabled = rdoSqlAuth.Checked;
            }
        }

        private string BuildConnectionString()
        {
            if (rdoWinAuth.Checked)
                return $"Server={txtServer.Text.Trim()};" +
                       $"Database={txtDatabase.Text.Trim()};" +
                       $"Trusted_Connection=True;TrustServerCertificate=True;";
            else
                return $"Server={txtServer.Text.Trim()};" +
                       $"Database={txtDatabase.Text.Trim()};" +
                       $"User Id={txtUsername.Text.Trim()};" +
                       $"Password={txtPassword.Text.Trim()};" +
                       $"TrustServerCertificate=True;";
        }

        private void BtnTest_Click(object? sender, EventArgs e)
        {
            lblStatus.Text = "⏳  Testing connection...";
            lblStatus.ForeColor = Color.FromArgb(255, 152, 0);
            Application.DoEvents();

            bool ok = LocalConfig.TestConnection(BuildConnectionString());

            if (ok)
            {
                lblStatus.Text = "✅  Connection successful! Ready to save.";
                lblStatus.ForeColor = Color.FromArgb(76, 175, 80);
            }
            else
            {
                lblStatus.Text = "❌  Connection failed! Check IP address and credentials.";
                lblStatus.ForeColor = Color.FromArgb(244, 67, 54);
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServer.Text))
            {
                MessageBox.Show("Please enter server address!",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connStr = BuildConnectionString();
            bool ok = LocalConfig.TestConnection(connStr);

            if (!ok)
            {
                var result = MessageBox.Show(
                    "Connection test failed!\nSave anyway?",
                    "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result != DialogResult.Yes) return;
            }

            LocalConfig.Save(connStr, true, _isServer);

            MessageBox.Show(
                "✅  Setup complete!\nThe application will now start.",
                "Setup Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private Label MakeLabel(string text, int y) => new()
        {
            Text = text,
            Font = new Font("Leelawadee UI", 9),
            ForeColor = Color.FromArgb(71, 85, 105),
            Location = new Point(0, y),
            AutoSize = true
        };

        private Guna2TextBox MakeTxt() => new()
        {
            Width = 500,
            Height = 38,
            Font = new Font("Leelawadee UI", 10),
            BorderRadius = 6,
            BorderColor = Color.FromArgb(203, 213, 225),
            FillColor = Color.FromArgb(248, 250, 252)
        };
    }
}