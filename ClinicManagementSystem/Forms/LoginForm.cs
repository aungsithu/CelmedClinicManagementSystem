using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;
using Guna.UI2.WinForms;

namespace ClinicManagementSystem.Forms
{
    public class LoginForm : Form
    {
        private readonly UserDAL _dal = new();
        public AppUser? LoggedInUser { get; private set; }

        private Guna2TextBox txtUsername = new();
        private Guna2TextBox txtPassword = new();
        private Guna2Button btnLogin = new();
        private Label lblError = new();

        public LoginForm()
        {
            this.Text = AppSettings.ClinicName;
            this.Size = new Size(900, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            BuildUI();
        }

        private void BuildUI()
        {
            // ── LEFT: Branding panel ──────────────────────
            var leftPanel = new Panel
            {
                Width = 440,
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(15, 23, 42)
            };

            // Decorative top accent
            leftPanel.Controls.Add(new Panel
            {
                Width = 440,
                Height = 4,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(37, 99, 235)
            });

            // Logo circle
            var logoCircle = new Panel
            {
                Width = 80,
                Height = 80,
                Location = new Point(180, 130)
            };
            logoCircle.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode =
                    System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.FillEllipse(
                    new SolidBrush(Color.FromArgb(37, 99, 235)), 0, 0, 79, 79);
                e.Graphics.DrawString("🏥",
                    new Font("Segoe UI Emoji", 28),
                    Brushes.White,
                    new RectangleF(0, 0, 80, 80),
                    new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    });
            };

            // Try load logo image
            var logoPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "Resources", "celmed_logo.png");
            if (File.Exists(logoPath))
            {
                var pic = new PictureBox
                {
                    Image = Image.FromFile(logoPath),
                    Size = new Size(80, 80),
                    Location = new Point(180, 130),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Color.Transparent
                };
                leftPanel.Controls.Add(pic);
            }
            else
            {
                leftPanel.Controls.Add(logoCircle);
            }

            leftPanel.Controls.Add(new Label
            {
                Text = AppSettings.ClinicName,
                Font = new Font("Leelawadee UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(0, 225),
                Width = 440,
                Height = 40,
                TextAlign = ContentAlignment.MiddleCenter
            });

            leftPanel.Controls.Add(new Label
            {
                Text = "Clinic Management System",
                Font = new Font("Leelawadee UI", 10),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(0, 268),
                Width = 440,
                Height = 28,
                TextAlign = ContentAlignment.MiddleCenter
            });

            // Divider
            leftPanel.Controls.Add(new Panel
            {
                Location = new Point(80, 315),
                Size = new Size(280, 1),
                BackColor = Color.FromArgb(30, 41, 59)
            });

            // Feature bullets
            int fy = 330;
            foreach (var feat in new[]
            {
                "👤  Patient Management",
                "📅  Appointment Scheduling",
                "💊  Drug & Inventory Control",
                "💰  Billing & Revenue Tracking"
            })
            {
                leftPanel.Controls.Add(new Label
                {
                    Text = feat,
                    Font = new Font("Leelawadee UI", 9),
                    ForeColor = Color.FromArgb(148, 163, 184),
                    Location = new Point(80, fy),
                    AutoSize = true
                });
                fy += 28;
            }

            // Bottom version
            leftPanel.Controls.Add(new Label
            {
                Text = "v2.0  ·  2026",
                Font = new Font("Leelawadee UI", 8),
                ForeColor = Color.FromArgb(51, 65, 85),
                Location = new Point(0, 510),
                Width = 440,
                Height = 20,
                TextAlign = ContentAlignment.MiddleCenter
            });

            // ── RIGHT: Login form ─────────────────────────
            var rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(50, 0, 50, 0)
            };

            // Welcome text
            rightPanel.Controls.Add(new Label
            {
                Text = "Welcome back",
                Font = new Font("Leelawadee UI", 11),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(50, 100),
                AutoSize = true
            });

            rightPanel.Controls.Add(new Label
            {
                Text = "Sign in to continue",
                Font = new Font("Leelawadee UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Location = new Point(48, 128),
                AutoSize = true
            });

            // Username
            rightPanel.Controls.Add(new Label
            {
                Text = "Username",
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(50, 205),
                AutoSize = true
            });

            txtUsername.PlaceholderText = "Enter your username";
            txtUsername.Location = new Point(50, 225);
            txtUsername.Width = 360;
            txtUsername.Height = 44;
            txtUsername.Font = new Font("Leelawadee UI", 10);
            txtUsername.BorderRadius = 8;
            txtUsername.BorderColor = Color.FromArgb(226, 232, 240);
            txtUsername.FillColor = Color.FromArgb(248, 250, 252);
            rightPanel.Controls.Add(txtUsername);

            // Password
            rightPanel.Controls.Add(new Label
            {
                Text = "Password",
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(50, 285),
                AutoSize = true
            });

            txtPassword.PlaceholderText = "Enter your password";
            txtPassword.Location = new Point(50, 305);
            txtPassword.Width = 360;
            txtPassword.Height = 44;
            txtPassword.Font = new Font("Leelawadee UI", 10);
            txtPassword.PasswordChar = '●';
            txtPassword.BorderRadius = 8;
            txtPassword.BorderColor = Color.FromArgb(226, 232, 240);
            txtPassword.FillColor = Color.FromArgb(248, 250, 252);
            rightPanel.Controls.Add(txtPassword);

            // Error label
            lblError.Text = "";
            lblError.ForeColor = Color.FromArgb(220, 38, 38);
            lblError.Font = new Font("Leelawadee UI", 9);
            lblError.Location = new Point(50, 358);
            lblError.Size = new Size(360, 20);
            rightPanel.Controls.Add(lblError);

            // Login button
            btnLogin.Text = "Sign In →";
            btnLogin.Location = new Point(50, 385);
            btnLogin.Width = 360;
            btnLogin.Height = 46;
            btnLogin.Font = new Font("Leelawadee UI", 11, FontStyle.Bold);
            btnLogin.FillColor = Color.FromArgb(37, 99, 235);
            btnLogin.ForeColor = Color.White;
            btnLogin.BorderRadius = 8;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += BtnLogin_Click;
            rightPanel.Controls.Add(btnLogin);

            // Enter key support
            txtPassword.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) BtnLogin_Click(s, e);
            };
            txtUsername.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) txtPassword.Focus();
            };

            // Bottom note
            rightPanel.Controls.Add(new Label
            {
                Text = "Celmed Clinic · Confidential System",
                Font = new Font("Leelawadee UI", 8),
                ForeColor = Color.FromArgb(203, 213, 225),
                Location = new Point(50, 450),
                AutoSize = true
            });

            this.Controls.Add(rightPanel);
            this.Controls.Add(leftPanel);
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            lblError.Text = "";

            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblError.Text = "⚠️  Please enter username and password";
                return;
            }

            btnLogin.Text = "Signing in...";
            btnLogin.Enabled = false;

            var user = _dal.Login(txtUsername.Text.Trim(), txtPassword.Text.Trim());
            if (user != null)
            {
                LoggedInUser = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                lblError.Text = "⚠️  Invalid username or password";
                txtPassword.Text = "";
                txtPassword.Focus();
                btnLogin.Text = "Sign In →";
                btnLogin.Enabled = true;
            }
        }
    }
}