using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;
using Guna.UI2.WinForms;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace ClinicManagementSystem
{
    public partial class Form1 : Form
    {
        private readonly PatientDAL _patientDAL = new();
        private readonly DoctorDAL _doctorDAL = new();
        private readonly AppointmentDAL _appointmentDAL = new();
        private readonly BillingDAL _billingDAL = new();
        private readonly UserDAL _userDAL = new();
        private readonly ActivityLogDAL _logDAL = new();
        private readonly DrugDAL _drugDAL = new();
        private Panel _patientLeftPanel = new();

        private AppUser CurrentUser => Program.CurrentUser!;

        private readonly Color PrimaryColor = Color.FromArgb(33, 150, 243);
        private readonly Color SuccessColor = Color.FromArgb(76, 175, 80);
        private readonly Color WarningColor = Color.FromArgb(255, 152, 0);
        private readonly Color DangerColor = Color.FromArgb(244, 67, 54);
        private readonly Color SidebarColor = Color.FromArgb(30, 41, 59);
        private readonly Color SidebarHover = Color.FromArgb(51, 65, 85);
        private readonly Color ContentBg = Color.FromArgb(248, 250, 252);
        private readonly PackageDAL _packageDAL = new();
        private readonly LabOrderDAL _labDAL = new();
        private readonly MedicalCertificateDAL _medCertDAL = new();
        private readonly GoogleEventDAL _googleEventDAL = new();

        private Panel pnlDashboard = new();
        private Panel pnlPatients = new();
        private Panel pnlDoctors = new();
        private Panel pnlAppointments = new();
        private Panel pnlBilling = new();
        private Panel pnlUsers = new();
        private Panel contentPanel = new();
        private Label lblPageTitle = new();
        private Panel pnlDrugs = new();
        private Panel pnlPackages = new();
        private Panel pnlLabOrders = new();
        private Panel pnlMedCert = new();

        private DataGridView dgvPatients = new();
        private DataGridView dgvDoctors = new();
        private DataGridView dgvAppointments = new();
        private DataGridView dgvBilling = new();
        private DataGridView dgvUsers = new();
        private DataGridView dgvDrugs = new();
        private DataGridView dgvPackages = new();
        private DataGridView dgvTreatments = new();
        private DataGridView dgvPatientPackages = new();
        private DataGridView dgvLabOrders = new();
        private DataGridView dgvLabItems = new();
        private DataGridView dgvMedCert = new();

        private Label lblTotalPatients = new();
        private Label lblTotalDoctors = new();
        private Label lblTotalAppointments = new();
        private Label lblTotalBilling = new();

        private Button? _activeNavBtn = null;

        // Pagination
        private int _patPage = 1;
        private const int PatPageSize = 50;
        private int _patTotalPages = 1;
        private string _patSearch = "";
        private Label _lblPageInfo = new();
        private Button _btnPrevPage = new();
        private Button _btnNextPage = new();
        // Billing Pagination
        private int _billPage = 1;
        private const int BillPageSize = 50;
        private int _billTotalPages = 1;
        private string _billSearch = "";
        private Label _lblBillPageInfo = new();
        private Button _btnBillPrev = new();
        private Button _btnBillNext = new();
        // Drug Pagination
        private int _drugPage = 1;
        private const int DrugPageSize = 50;
        private int _drugTotalPages = 1;
        private string _drugSearch = "";
        private string _drugFilter = "All";
        private Label _lblDrugPageInfo = new();
        private Button _btnDrugPrev = new();
        private Button _btnDrugNext = new();

        public Form1()
        {
            InitializeComponent();
            this.Text = AppSettings.ClinicName;
            this.WindowState = FormWindowState.Maximized;
            this.MinimumSize = new Size(1100, 650);
            this.BackColor = ContentBg;
            this.Font = new Font("Segoe UI", 9);
            BuildLayout();
            LoadDashboard();
        }

        // ═══════════════════════════════════════════════════
        // LAYOUT
        // ═══════════════════════════════════════════════════
        private void BuildLayout()
        {
            var sidebar = BuildSidebar();

            var headerPanel = new Panel
            {
                Height = 52,
                Dock = DockStyle.Top,
                BackColor = Color.White,
                Padding = new Padding(20, 0, 20, 0)
            };
            headerPanel.Paint += (s, e) =>
                e.Graphics.DrawLine(new Pen(Color.FromArgb(226, 232, 240)),
                    0, headerPanel.Height - 1, headerPanel.Width, headerPanel.Height - 1);

            lblPageTitle = new Label
            {
                Text = "Dashboard",
                Font = new Font("Leelawadee UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            headerPanel.Controls.Add(lblPageTitle);

            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(0)
            };

            pnlDashboard = BuildDashboardPanel();
            pnlPatients = BuildPatientsPanel();
            pnlDoctors = BuildDoctorsPanel();
            pnlAppointments = BuildAppointmentsPanel();
            pnlBilling = BuildBillingPanel();
            pnlUsers = BuildUsersPanel();
            pnlDrugs = BuildDrugsPanel();
            pnlPackages = BuildPackagesPanel();
            pnlLabOrders = BuildLabOrdersPanel();
            pnlMedCert = BuildMedCertPanel();

            contentPanel.Controls.AddRange(new Control[]
            {
                pnlMedCert,pnlLabOrders,pnlPackages, pnlDrugs, pnlUsers, pnlBilling,
                pnlAppointments, pnlDoctors, pnlPatients, pnlDashboard
            });

            var mainWrapper = new Panel { Dock = DockStyle.Fill };
            mainWrapper.Controls.Add(contentPanel);
            mainWrapper.Controls.Add(headerPanel);

            this.Controls.Add(mainWrapper);
            this.Controls.Add(sidebar);

            ShowPanel(pnlDashboard, "Dashboard");
        }

        // ═══════════════════════════════════════════════════
        // SIDEBAR
        // ═══════════════════════════════════════════════════
        private Panel BuildSidebar()
        {
            var sidebar = new Panel
            {
                Width = 220,
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(15, 23, 42)
            };

            // ── Logo ─────────────────────────────────────────
            var logoPanel = new Panel
            {
                Height = 65,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(10, 15, 30)
            };
            var logoIcon = new Panel
            {
                Width = 34,
                Height = 34,
                Location = new Point(15, 16),
                BackColor = Color.FromArgb(37, 99, 235)
            };
            logoIcon.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(37, 99, 235)), 0, 0, 34, 34);
                e.Graphics.DrawString("🏥", new Font("Segoe UI Emoji", 14), Brushes.White,
                    new RectangleF(0, 0, 34, 34),
                    new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
            };
            logoPanel.Controls.AddRange(new Control[]
            {
        logoIcon,
        new Label
        {
            Text = AppSettings.ClinicName,
            Font = new Font("Leelawadee UI", 10, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(56, 14),
            Size = new Size(145, 20)
        },
        new Label
        {
            Text = "Management System",
            Font = new Font("Leelawadee UI", 7),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(56, 34),
            Size = new Size(145, 16)
        }
            });

            // ── User bar ─────────────────────────────────────
            var userBar = new Panel
            {
                Height = 100,
                Dock = DockStyle.Bottom,
                BackColor = Color.FromArgb(10, 15, 30)
            };
            userBar.Controls.Add(new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(220, 1),
                BackColor = Color.FromArgb(30, 41, 59)
            });
            var userAv = new Panel
            {
                Width = 36,
                Height = 36,
                Location = new Point(12, 14)
            };
            userAv.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.FillEllipse(new SolidBrush(Color.FromArgb(29, 78, 216)), 0, 0, 35, 35);
                string initials = string.Concat(
                    (CurrentUser.FullName ?? "?").Split(' ')
                    .Where(w => w.Length > 0).Take(2)
                    .Select(w => w[0].ToString().ToUpper()));
                e.Graphics.DrawString(initials,
                    new Font("Segoe UI", 11, FontStyle.Bold),
                    Brushes.White, new RectangleF(0, 0, 36, 36),
                    new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    });
            };
            userBar.Controls.AddRange(new Control[]
            {
    userAv,
    new Label
    {
        Text = CurrentUser.FullName,
        Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
        ForeColor = Color.FromArgb(226, 232, 240),
        Location = new Point(55, 14), Size = new Size(155, 18)
    },
    new Label
    {
        Text = CurrentUser.Role,
        Font = new Font("Leelawadee UI", 8),
        ForeColor = Color.FromArgb(100, 116, 139),
        Location = new Point(55, 32), Size = new Size(155, 16)
    }
            });
            var btnLogout = new Guna2Button
            {
                Text = "🚪  Logout",
                Location = new Point(12, 58),
                Width = 194,
                Height = 32,
                FillColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.FromArgb(148, 163, 184),
                BorderRadius = 6,
                BorderThickness = 0,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogout.MouseEnter += (s, e) =>
            {
                btnLogout.FillColor = Color.FromArgb(239, 68, 68);
                btnLogout.ForeColor = Color.White;
            };
            btnLogout.MouseLeave += (s, e) =>
            {
                btnLogout.FillColor = Color.FromArgb(30, 41, 59);
                btnLogout.ForeColor = Color.FromArgb(148, 163, 184);
            };
            btnLogout.Click += (s, e) =>
            {
                if (MessageBox.Show("Are you sure you want to logout?", "Logout",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _logDAL.Log("LOGOUT", "System", $"User {CurrentUser.Username} logged out");
                    Program.CurrentUser = null;
                    Application.Restart();
                }
            };
            userBar.Controls.Add(btnLogout);

            // ── Nav flow ─────────────────────────────────────
            var navFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(15, 23, 42),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(8, 8, 8, 8)
            };

            void AddSection(string title)
            {
                navFlow.Controls.Add(new Label
                {
                    Text = title.ToUpper(),
                    Font = new Font("Leelawadee UI", 8, FontStyle.Bold),
                    ForeColor = Color.FromArgb(71, 85, 105),
                    Size = new Size(196, 20),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(8, 0, 0, 0),
                    Margin = new Padding(0, 6, 0, 0)
                });
            }

            Button NavBtn(string emoji, string text, string key)
            {
                var btn = new Button
                {
                    Text = $"  {emoji}  {text}",
                    Size = new Size(196, 40),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.Transparent,
                    ForeColor = Color.FromArgb(148, 163, 184),
                    Font = new Font("Leelawadee UI", 10),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Cursor = Cursors.Hand,
                    Tag = key,
                    Margin = new Padding(0, 1, 0, 1)
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
                btn.Click += (s, e) =>
                {
                    if (_activeNavBtn != null)
                    {
                        _activeNavBtn.BackColor = Color.Transparent;
                        _activeNavBtn.ForeColor = Color.FromArgb(148, 163, 184);
                    }
                    btn.BackColor = Color.FromArgb(29, 78, 216);
                    btn.ForeColor = Color.White;
                    _activeNavBtn = btn;
                    switch (key)
                    {
                        case "dashboard": ShowPanel(pnlDashboard, "Dashboard"); LoadDashboard(); break;
                        case "patients": ShowPanel(pnlPatients, "Patients"); LoadPatients(); break;
                        case "doctors": ShowPanel(pnlDoctors, "Doctors"); LoadDoctors(); break;
                        case "appointments": ShowPanel(pnlAppointments, "Appointments"); LoadAppointments(); break;
                        case "billing": ShowPanel(pnlBilling, "Billing"); LoadBilling(); break;
                        case "drugs": ShowPanel(pnlDrugs, "Drug Inventory"); LoadDrugs(); break;
                        case "packages": ShowPanel(pnlPackages, "Packages"); LoadPackages(); break;
                        case "lab": ShowPanel(pnlLabOrders, "Lab Orders"); LoadLabOrders(); break;
                        case "medcert": ShowPanel(pnlMedCert, "Med Certificates"); LoadMedCerts(); break;
                        case "users": ShowPanel(pnlUsers, "User Management"); LoadUsers(); break;
                        case "logs": new Forms.ActivityLogForm().ShowDialog(); break;
                        case "settings": new Forms.SettingsForm().ShowDialog(); break;
                    }
                };
                navFlow.Controls.Add(btn);
                return btn;
            }

            AddSection("Main");
            var btnDash = NavBtn("🏠", "Dashboard", "dashboard");
            NavBtn("👤", "Patients", "patients");
            NavBtn("🩺", "Doctors", "doctors");
            NavBtn("📅", "Appointments", "appointments");
            AddSection("Finance");
            NavBtn("💰", "Billing", "billing");
            AddSection("Clinical");
            NavBtn("💊", "Drug Inventory", "drugs");
            NavBtn("📦", "Packages", "packages");
            NavBtn("🧪", "Lab Orders", "lab");
            NavBtn("📄", "Med Certificates", "medcert");
            if (CurrentUser.Role == "Superadmin")
            {
                AddSection("System");
                NavBtn("⚙️", "Users", "users");
                NavBtn("📋", "Activity Logs", "logs");
                NavBtn("🔧", "Settings", "settings");
            }

            btnDash.BackColor = Color.FromArgb(29, 78, 216);
            btnDash.ForeColor = Color.White;
            _activeNavBtn = btnDash;

            sidebar.Controls.Add(navFlow);
            sidebar.Controls.Add(userBar);
            sidebar.Controls.Add(logoPanel);
            return sidebar;
        }

        private void SetActiveNav(Button btn)
        {
            if (_activeNavBtn != null)
            {
                _activeNavBtn.BackColor = SidebarColor;
                _activeNavBtn.ForeColor = Color.FromArgb(148, 163, 184);
            }
            btn.BackColor = PrimaryColor;
            btn.ForeColor = Color.White;
            _activeNavBtn = btn;
        }

        private void ShowPanel(Panel panel, string title)
        {
            foreach (Control c in contentPanel.Controls)
                c.Visible = false;
            panel.Visible = true;
            lblPageTitle.Text = title;
        }

        private void ShowPanel(string key)
        {
            switch (key)
            {
                case "patients":
                    ShowPanel(pnlPatients, "Patients");
                    LoadPatients();
                    break;
            }
        }

        // ═══════════════════════════════════════════════════
        // DASHBOARD
        // ═══════════════════════════════════════════════════
        private Panel BuildDashboardPanel()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Visible = false, AutoScroll = true };

            // ── Stat Cards (full width top) ────────────────────
            var cardRow = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 85,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = ContentBg,
                Padding = new Padding(0, 5, 0, 5)
            };

            var cardDefs = new[]
            {
                ("👤  ผู้ป่วยทั้งหมด", "Total Patients",  PrimaryColor, lblTotalPatients),
                ("🩺  แพทย์ทั้งหมด",   "Total Doctors",   SuccessColor, lblTotalDoctors),
                ("📅  นัดหมายทั้งหมด", "Appointments",    WarningColor, lblTotalAppointments),
                ("💰  รายได้ทั้งหมด",  "Total Revenue",   DangerColor,  lblTotalBilling),
            };

            foreach (var (thaiTitle, engTitle, color, numLabel) in cardDefs)
            {
                var card = new Panel
                {
                    Width = 200,
                    Height = 75,
                    BackColor = Color.White,
                    Margin = new Padding(0, 0, 15, 0),
                    Cursor = Cursors.Hand
                };
                card.Paint += (s, e) =>
                {
                    e.Graphics.FillRectangle(new SolidBrush(color), 0, 0, 5, card.Height);
                    e.Graphics.DrawRectangle(new Pen(Color.FromArgb(226, 232, 240)),
                        0, 0, card.Width - 1, card.Height - 1);
                };
                card.Controls.Add(new Label { Text = thaiTitle, Font = new Font("Leelawadee UI", 8), ForeColor = Color.FromArgb(100, 116, 139), Location = new Point(15, 6), AutoSize = true });
                card.Controls.Add(new Label { Text = engTitle, Font = new Font("Leelawadee UI", 7), ForeColor = Color.FromArgb(148, 163, 184), Location = new Point(15, 20), AutoSize = true });
                numLabel.Font = new Font("Segoe UI", 18, FontStyle.Bold);
                numLabel.ForeColor = color;
                numLabel.Location = new Point(15, 35);
                numLabel.AutoSize = true;
                numLabel.Text = "0";
                card.Controls.Add(numLabel);
                cardRow.Controls.Add(card);
            }

            // ── Main body: Left = charts, Right = today events ──
            var bodyLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = ContentBg,
                Padding = new Padding(0, 8, 0, 0)
            };
            bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            bodyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // ── LEFT: Charts stacked ───────────────────────────
            var leftScroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = ContentBg, Padding = new Padding(0, 0, 6, 0) };

            // Revenue chart card
            var revenueCard = new Panel { Dock = DockStyle.Top, Height = 210, BackColor = Color.White, Margin = new Padding(0, 0, 0, 8) };
            revenueCard.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(Color.FromArgb(226, 232, 240)), 0, 0, revenueCard.Width - 1, revenueCard.Height - 1);
            revenueCard.Controls.Add(new Label { Text = "💰 Monthly Revenue (฿) / รายได้รายเดือน", Font = new Font("Leelawadee UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59), Location = new Point(15, 8), AutoSize = true });
            var revenueChart = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart { Location = new Point(10, 30), Size = new Size(100, 170), Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom, BackColor = Color.White };
            revenueCard.Controls.Add(revenueChart);
            revenueCard.Resize += (s, e) => revenueChart.Size = new Size(revenueCard.Width - 20, 170);

            // Appointment chart card
            var apptCard = new Panel { Dock = DockStyle.Top, Height = 210, BackColor = Color.White, Margin = new Padding(0, 8, 0, 8) };
            apptCard.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(Color.FromArgb(226, 232, 240)), 0, 0, apptCard.Width - 1, apptCard.Height - 1);
            apptCard.Controls.Add(new Label { Text = "📅 Monthly Appointments / นัดหมายรายเดือน", Font = new Font("Leelawadee UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59), Location = new Point(15, 8), AutoSize = true });
            var apptChart = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart { Location = new Point(10, 30), Size = new Size(100, 170), Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom, BackColor = Color.White };
            apptCard.Controls.Add(apptChart);
            apptCard.Resize += (s, e) => apptChart.Size = new Size(apptCard.Width - 20, 170);

            // Pie charts row
            var pieRow = new TableLayoutPanel { Dock = DockStyle.Top, Height = 210, ColumnCount = 2, RowCount = 1, BackColor = ContentBg, Margin = new Padding(0, 8, 0, 0) };
            pieRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            pieRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            pieRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var billingStatusCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0, 0, 4, 0) };
            billingStatusCard.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(Color.FromArgb(226, 232, 240)), 0, 0, billingStatusCard.Width - 1, billingStatusCard.Height - 1);
            billingStatusCard.Controls.Add(new Label { Text = "💰 Billing Status", Font = new Font("Leelawadee UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59), Location = new Point(10, 8), AutoSize = true });
            var billingPie = new LiveChartsCore.SkiaSharpView.WinForms.PieChart { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(5, 28, 5, 5) };
            billingStatusCard.Controls.Add(billingPie);

            var apptStatusCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(4, 0, 0, 0) };
            apptStatusCard.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(Color.FromArgb(226, 232, 240)), 0, 0, apptStatusCard.Width - 1, apptStatusCard.Height - 1);
            apptStatusCard.Controls.Add(new Label { Text = "📅 Appointment Status", Font = new Font("Leelawadee UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59), Location = new Point(10, 8), AutoSize = true });
            var apptStatusPie = new LiveChartsCore.SkiaSharpView.WinForms.PieChart { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(5, 28, 5, 5) };
            apptStatusCard.Controls.Add(apptStatusPie);

            pieRow.Controls.Add(billingStatusCard, 0, 0);
            pieRow.Controls.Add(apptStatusCard, 1, 0);

            leftScroll.Controls.Add(pieRow);
            leftScroll.Controls.Add(apptCard);
            leftScroll.Controls.Add(revenueCard);

            // ── RIGHT: Today appointments + Google Calendar ────
            var rightPanel = new Panel { Dock = DockStyle.Fill, BackColor = ContentBg, Padding = new Padding(6, 0, 0, 0) };

            // Today's clinic appointments
            var todayCard = new Panel { Dock = DockStyle.Top, Height = 220, BackColor = Color.White, Margin = new Padding(0, 0, 0, 8) };
            todayCard.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(Color.FromArgb(226, 232, 240)), 0, 0, todayCard.Width - 1, todayCard.Height - 1);
            todayCard.Controls.Add(new Label { Text = $"📋 วันนี้ / Today's Appointments — {DateTime.Now:dd MMM yyyy}", Font = new Font("Leelawadee UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59), Location = new Point(15, 8), AutoSize = true });
            var dgvToday = new DataGridView
            {
                Location = new Point(10, 30),
                Size = new Size(100, 180),
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                EnableHeadersVisualStyles = false,
                Font = new Font("Leelawadee UI", 9),
                GridColor = Color.FromArgb(226, 232, 240),
                RowTemplate = { Height = 34 }
            };
            dgvToday.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(248, 250, 252), ForeColor = Color.FromArgb(71, 85, 105), Font = new Font("Leelawadee UI", 9, FontStyle.Bold), Padding = new Padding(8, 0, 0, 0), SelectionBackColor = Color.FromArgb(248, 250, 252), SelectionForeColor = Color.FromArgb(71, 85, 105) };
            dgvToday.DefaultCellStyle = new DataGridViewCellStyle { Padding = new Padding(8, 0, 0, 0), SelectionBackColor = Color.FromArgb(219, 234, 254), SelectionForeColor = Color.FromArgb(30, 64, 175) };
            dgvToday.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgvToday.Rows[e.RowIndex].DataBoundItem is not Appointment appt) return;
                var patient = _patientDAL.GetAllPatients().FirstOrDefault(p => p.PatientID == appt.PatientID);
                if (patient == null) { MessageBox.Show("Patient not found!"); return; }
                ShowPanel(pnlPatients, "👤  Patients");
                LoadPatients();
                OpenPatientDetail(patient);
            };
            todayCard.Controls.Add(dgvToday);
            todayCard.Resize += (s, e) => dgvToday.Size = new Size(todayCard.Width - 20, todayCard.Height - 40);

            // Google Calendar today
            var googleTodayCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            googleTodayCard.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(Color.FromArgb(226, 232, 240)), 0, 0, googleTodayCard.Width - 1, googleTodayCard.Height - 1);
            var pnlGoogleHeader = new Panel { Dock = DockStyle.Top, Height = 32, BackColor = Color.FromArgb(103, 58, 183) };
            pnlGoogleHeader.Controls.Add(new Label { Text = $"🟣  Google Calendar — Today {DateTime.Now:dd MMM yyyy}", Font = new Font("Leelawadee UI", 9, FontStyle.Bold), ForeColor = Color.White, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0) });

            var dgvGoogleToday = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoGenerateColumns = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                EnableHeadersVisualStyles = false,
                Font = new Font("Leelawadee UI", 9),
                GridColor = Color.FromArgb(226, 232, 240),
                RowTemplate = { Height = 34 }
            };
            dgvGoogleToday.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(237, 231, 246), ForeColor = Color.FromArgb(103, 58, 183), Font = new Font("Leelawadee UI", 9, FontStyle.Bold), Padding = new Padding(8, 0, 0, 0), SelectionBackColor = Color.FromArgb(237, 231, 246), SelectionForeColor = Color.FromArgb(103, 58, 183) };
            dgvGoogleToday.Columns.AddRange(
                new DataGridViewTextBoxColumn { HeaderText = "🕐 Time", DataPropertyName = "DisplayTime", Width = 70 },
                new DataGridViewTextBoxColumn { HeaderText = "Title / รายการ", DataPropertyName = "Title", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
                new DataGridViewTextBoxColumn { HeaderText = "End", DataPropertyName = "EndTime", Width = 70, DefaultCellStyle = new DataGridViewCellStyle { Format = "HH:mm" } }
            );
            dgvGoogleToday.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgvGoogleToday.Rows[e.RowIndex].DataBoundItem is GoogleCalendarEvent gEvt)
                {
                    var c = GoogleColorMap(gEvt.ColorId);
                    dgvGoogleToday.Rows[e.RowIndex].DefaultCellStyle.BackColor = c;
                    dgvGoogleToday.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;
                    dgvGoogleToday.Rows[e.RowIndex].DefaultCellStyle.SelectionBackColor = Color.FromArgb(Math.Min(c.R + 30, 255), Math.Min(c.G + 30, 255), Math.Min(c.B + 30, 255));
                    dgvGoogleToday.Rows[e.RowIndex].DefaultCellStyle.SelectionForeColor = Color.White;
                }
            };
            dgvGoogleToday.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgvGoogleToday.Rows[e.RowIndex].DataBoundItem is not GoogleCalendarEvent gEvt) return;
                var allPatients = _patientDAL.GetAllPatients();
                Patient? matched = null;
                string title = gEvt.Title ?? "";
                foreach (var p in allPatients)
                {
                    if (string.IsNullOrEmpty(p.FullName)) continue;
                    var parts = p.FullName.Split(' ').Where(x => x.Length >= 4).OrderByDescending(x => x.Length);
                    foreach (var part in parts)
                        if (title.Contains(part, StringComparison.OrdinalIgnoreCase)) { matched = p; break; }
                    if (matched != null) break;
                }
                if (matched != null) { ShowPanel(pnlPatients, "👤  Patients"); LoadPatients(); OpenPatientDetail(matched); }
                else
                {
                    string searchName = Microsoft.VisualBasic.Interaction.InputBox($"Could not auto-match patient for:\n{gEvt.Title}\n\nEnter patient name to search:", "Search Patient", "");
                    if (!string.IsNullOrWhiteSpace(searchName)) { ShowPanel(pnlPatients, "👤  Patients"); LoadPatients(searchName); }
                }
            };

            googleTodayCard.Controls.Add(dgvGoogleToday);
            googleTodayCard.Controls.Add(pnlGoogleHeader);

            rightPanel.Controls.Add(googleTodayCard);
            rightPanel.Controls.Add(todayCard);

            bodyLayout.Controls.Add(leftScroll, 0, 0);
            bodyLayout.Controls.Add(rightPanel, 1, 0);

            panel.Tag = new object[] { revenueChart, apptChart, billingPie, apptStatusPie, dgvToday, dgvGoogleToday };

            panel.Controls.Add(bodyLayout);
            panel.Controls.Add(cardRow);
            return panel;
        }

        private void LoadDashboard()
        {
            int year = DateTime.Now.Year;

            lblTotalPatients.Text = _patientDAL.GetAllPatients().Count.ToString();
            lblTotalDoctors.Text = _doctorDAL.GetAllDoctors().Count.ToString();
            lblTotalAppointments.Text = _appointmentDAL.GetAppointments().Count.ToString();
            lblTotalBilling.Text = $"฿{_billingDAL.GetTotalRevenue():N0}";

            if (pnlDashboard.Tag is not object[] refs) return;

            var revenueChart = (LiveChartsCore.SkiaSharpView.WinForms.CartesianChart)refs[0];
            var apptChart = (LiveChartsCore.SkiaSharpView.WinForms.CartesianChart)refs[1];
            var billingPie = (LiveChartsCore.SkiaSharpView.WinForms.PieChart)refs[2];
            var apptStatusPie = (LiveChartsCore.SkiaSharpView.WinForms.PieChart)refs[3];
            var dgvToday = (DataGridView)refs[4];

            var months = new[] { "Jan","Feb","Mar","Apr","May","Jun",
                                  "Jul","Aug","Sep","Oct","Nov","Dec" };

            var monthlyRevenue = _billingDAL.GetMonthlyRevenue(year);
            var revenueValues = months.Select(m =>
                monthlyRevenue.ContainsKey(m) ? (double)monthlyRevenue[m] : 0).ToArray();

            revenueChart.Series = new LiveChartsCore.ISeries[]
            {
                new ColumnSeries<double>
                {
                    Name   = "Revenue (฿)",
                    Values = revenueValues,
                    Fill   = new SolidColorPaint(new SKColor(33, 150, 243, 200))
                }
            };
            revenueChart.XAxes = new[] { new Axis { Labels = months } };
            revenueChart.YAxes = new[] { new Axis { Name = "฿" } };

            var monthlyAppts = _appointmentDAL.GetMonthlyAppointments(year);
            var apptValues = months.Select(m =>
                monthlyAppts.ContainsKey(m) ? (double)monthlyAppts[m] : 0).ToArray();

            apptChart.Series = new LiveChartsCore.ISeries[]
            {
                new LineSeries<double>
                {
                    Name         = "Appointments",
                    Values       = apptValues,
                    Fill         = new SolidColorPaint(new SKColor(76, 175, 80, 80)),
                    Stroke       = new SolidColorPaint(new SKColor(76, 175, 80), 3),
                    GeometrySize = 8
                }
            };
            apptChart.XAxes = new[] { new Axis { Labels = months } };

            var billingStatus = _billingDAL.GetBillingStatusCount();
            billingPie.Series = new LiveChartsCore.ISeries[]
            {
                new PieSeries<double>
                {
                    Name   = "Paid",
                    Values = new double[] { billingStatus.GetValueOrDefault("Paid", 0) },
                    Fill   = new SolidColorPaint(new SKColor(76, 175, 80))
                },
                new PieSeries<double>
                {
                    Name   = "Partial",
                    Values = new double[] { billingStatus.GetValueOrDefault("Partial", 0) },
                    Fill   = new SolidColorPaint(new SKColor(255, 152, 0))
                },
                new PieSeries<double>
                {
                    Name   = "Unpaid",
                    Values = new double[] { billingStatus.GetValueOrDefault("Unpaid", 0) },
                    Fill   = new SolidColorPaint(new SKColor(244, 67, 54))
                }
            };

            var apptStatus = _appointmentDAL.GetAppointmentStatusCount();
            apptStatusPie.Series = new LiveChartsCore.ISeries[]
            {
                new PieSeries<double>
                {
                    Name   = "Scheduled",
                    Values = new double[] { apptStatus.GetValueOrDefault("Scheduled", 0) },
                    Fill   = new SolidColorPaint(new SKColor(33, 150, 243))
                },
                new PieSeries<double>
                {
                    Name   = "Completed",
                    Values = new double[] { apptStatus.GetValueOrDefault("Completed", 0) },
                    Fill   = new SolidColorPaint(new SKColor(76, 175, 80))
                },
                new PieSeries<double>
                {
                    Name   = "Cancelled",
                    Values = new double[] { apptStatus.GetValueOrDefault("Cancelled", 0) },
                    Fill   = new SolidColorPaint(new SKColor(244, 67, 54))
                }
            };

            dgvToday.DataSource = _appointmentDAL.GetTodayAppointments();

            if (refs.Length > 5 && refs[5] is DataGridView dgvGoogleToday2)
                dgvGoogleToday2.DataSource = _googleEventDAL.GetTodayEvents();
        }

        // ═══════════════════════════════════════════════════
        // PATIENTS
        // ═══════════════════════════════════════════════════
        private Panel BuildPatientsPanel()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Visible = false };

            // ── Split: left = list, right = detail ───────────
            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                BackColor = Color.White,
                Panel2MinSize = 0
            };


            // ── LEFT: Patient list ────────────────────────────
            _patientLeftPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var leftPanel = _patientLeftPanel;
            var toolbar = MakeToolbar();
            var btnFlow = MakeBtnFlow();

            var txtSearch = MakeSearchBox("🔍  Search by name or phone...");
            txtSearch.TextChanged += (s, e) => { _patPage = 1; LoadPatients(txtSearch.Text); };
            txtSearch.Tag = "patientSearch"; // tag for reference
            btnFlow.Controls.Add(txtSearch);

            if (CurrentUser.Role == "Superadmin" || CurrentUser.Role == "Admin")
            {
                var btnAdd = MakeBtn("➕  Add Patient", PrimaryColor);
                var btnEdit = MakeBtn("✏️  Edit", WarningColor);

                btnAdd.Click += (s, e) =>
                {
                    var f = new Forms.PatientForm();
                    if (f.ShowDialog() == DialogResult.OK)
                    {
                        _logDAL.Log("CREATE", "Patient", "Added new patient");
                        LoadPatients();
                    }
                };
                btnEdit.Click += (s, e) =>
                {
                    if (dgvPatients.CurrentRow?.DataBoundItem is Patient p)
                    {
                        var f = new Forms.PatientForm(p);
                        if (f.ShowDialog() == DialogResult.OK)
                        {
                            _logDAL.Log("UPDATE", "Patient", $"Updated patient: {p.FullName}");
                            LoadPatients();
                        }
                    }
                };
                btnFlow.Controls.AddRange(new Control[] { btnAdd, btnEdit });
            }

            if (CurrentUser.Role == "Superadmin")
            {
                var btnDelete = MakeBtn("🗑️  Delete", DangerColor);
                btnDelete.Click += (s, e) =>
                {
                    if (dgvPatients.CurrentRow?.DataBoundItem is Patient p)
                        if (MessageBox.Show($"Delete {p.FullName}?", "Confirm",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                        {
                            _patientDAL.DeletePatient(p.PatientID);
                            _logDAL.Log("DELETE", "Patient", $"Deleted patient: {p.FullName}");
                            LoadPatients();
                            ShowEmptyDetail(split.Panel2);
                        }
                };
                btnFlow.Controls.Add(btnDelete);

                var btnExport = MakeBtn("📤  Export Excel", Color.FromArgb(33, 101, 57));
                btnExport.Click += (s, e) =>
                {
                    try
                    {
                        var data = _appointmentDAL.GetAppointments();
                        string path = ExcelExporter.ExportAppointments(data);
                        _logDAL.Log("EXPORT", "Appointment",
                            $"Exported {data.Count} appointments to Excel");
                        if (MessageBox.Show($"Exported!\n\n{path}\n\nOpen now?",
                            "Excel Export ✅", MessageBoxButtons.YesNo,
                            MessageBoxIcon.Information) == DialogResult.Yes)
                        {
                            System.Diagnostics.Process.Start(
                                new System.Diagnostics.ProcessStartInfo
                                { FileName = path, UseShellExecute = true });
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Export error:\n{ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };
                btnFlow.Controls.Add(btnExport);
            }

            toolbar.Controls.Add(btnFlow);
            dgvPatients = MakeGrid();

            // Double click → open full patient page
            dgvPatients.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgvPatients.Rows[e.RowIndex].DataBoundItem is not Patient p) return;

                // Hide patient list, show detail inside same panel
                split.Panel1.Controls.Clear();

                var detailContainer = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

                // Back button
                var btnBack = new Guna.UI2.WinForms.Guna2Button
                {
                    Text = "◀  Back to Patients",
                    Width = 150,
                    Height = 32,
                    FillColor = Color.FromArgb(51, 65, 85),
                    ForeColor = Color.White,
                    BorderRadius = 6,
                    Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    Dock = DockStyle.Top
                };
                btnBack.Click += (s2, e2) =>
                {
                    split.Panel1.Controls.Clear();
                    split.Panel1.Controls.Add(_patientLeftPanel);
                    // Restore search term
                    var searchBox = _patientLeftPanel.Controls
                        .OfType<Panel>().FirstOrDefault()?.Controls
                        .OfType<FlowLayoutPanel>().FirstOrDefault()?.Controls
                        .OfType<TextBox>().FirstOrDefault(t => t.Tag?.ToString() == "patientSearch");
                    LoadPatients(searchBox?.Text ?? "");
                    ShowEmptyDetail(split.Panel2);
                };

                // Embed PatientDetailForm controls
                var detailForm = new Forms.PatientDetailForm(p, CurrentUser.Role);
                detailForm.TopLevel = false;
                detailForm.FormBorderStyle = FormBorderStyle.None;
                detailForm.Dock = DockStyle.Fill;
                detailForm.Visible = true;
                detailForm.WindowState = FormWindowState.Normal;

                detailContainer.Controls.Add(detailForm);
                detailContainer.Controls.Add(btnBack);

                split.Panel1.Controls.Add(detailContainer);
                detailForm.Show();
            };

            // Pagination bar
            var pageBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 42,
                BackColor = Color.White,
                Padding = new Padding(12, 6, 12, 6)
            };
            pageBar.Paint += (s, e) =>
                ((Panel)s!).CreateGraphics().DrawLine(
                    new Pen(Color.FromArgb(226, 232, 240)), 0, 0,
                    ((Panel)s!).Width, 0);

            _btnPrevPage = new Button
            {
                Text = "◀  Prev",
                Width = 80,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                Font = new Font("Leelawadee UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(12, 6)
            };
            _btnPrevPage.FlatAppearance.BorderSize = 0;
            _btnPrevPage.Click += (s, e) => { _patPage--; LoadPatients(_patSearch); };

            _btnNextPage = new Button
            {
                Text = "Next  ▶",
                Width = 80,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(29, 78, 216),
                ForeColor = Color.White,
                Font = new Font("Leelawadee UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(100, 6)
            };
            _btnNextPage.FlatAppearance.BorderSize = 0;
            _btnNextPage.Click += (s, e) => { _patPage++; LoadPatients(_patSearch); };

            _lblPageInfo = new Label
            {
                AutoSize = true,
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(192, 11)
            };

            pageBar.Controls.AddRange(new Control[] { _btnPrevPage, _btnNextPage, _lblPageInfo });

            leftPanel.Controls.Add(dgvPatients);
            leftPanel.Controls.Add(pageBar);
            leftPanel.Controls.Add(toolbar);
            split.Panel1.Controls.Add(leftPanel);

            // Hide right panel completely
            split.Panel2Collapsed = true;

            panel.Controls.Add(split);
            return panel;
        }

        private void OpenPatientDetail(Patient patient)
        {
            // Get the split container from patients panel
            var split = pnlPatients.Controls.OfType<SplitContainer>().FirstOrDefault();
            if (split == null) return;

            split.Panel1.Controls.Clear();
            var detailContainer = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            var btnBack = new Guna.UI2.WinForms.Guna2Button
            {
                Text = "◀  Back to Patients",
                Width = 150,
                Height = 32,
                FillColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Dock = DockStyle.Top
            };
            btnBack.Click += (s2, e2) =>
            {
                split.Panel1.Controls.Clear();
                split.Panel1.Controls.Add(_patientLeftPanel);
                var searchBox = _patientLeftPanel.Controls
                    .OfType<Panel>().FirstOrDefault()?.Controls
                    .OfType<FlowLayoutPanel>().FirstOrDefault()?.Controls
                    .OfType<TextBox>().FirstOrDefault(t => t.Tag?.ToString() == "patientSearch");
                LoadPatients(searchBox?.Text ?? "");
                ShowEmptyDetail(split.Panel2);
            };

            var detailForm = new Forms.PatientDetailForm(patient, CurrentUser.Role);
            detailForm.TopLevel = false;
            detailForm.FormBorderStyle = FormBorderStyle.None;
            detailForm.Dock = DockStyle.Fill;
            detailForm.Visible = true;
            detailForm.WindowState = FormWindowState.Normal;

            detailContainer.Controls.Add(detailForm);
            detailContainer.Controls.Add(btnBack);

            split.Panel1.Controls.Add(detailContainer);
            detailForm.Show();
        }

        private void ShowEmptyDetail(SplitterPanel panel)
        {
            panel.Controls.Clear();
            panel.BackColor = Color.FromArgb(248, 250, 252);
            panel.Controls.Add(new Label
            {
                Text = "👈  คลิกเพื่อดูข้อมูลผู้ป่วย\nSelect a patient to view details\n\n" +
                            "ดับเบิ้ลคลิกเพื่อเปิดหน้าเต็ม\nDouble-click to open full page",
                Font = new Font("Leelawadee UI", 11),
                ForeColor = Color.FromArgb(148, 163, 184),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            });
        }

        private void LoadPatientDetail(SplitterPanel panel, Patient patient)
        {
            panel.Controls.Clear();
            panel.BackColor = Color.White;

            var container = new Panel { Dock = DockStyle.Fill };

            // ── Header ────────────────────────────────────────
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 75,
                BackColor = Color.FromArgb(30, 41, 59),
                Padding = new Padding(12, 8, 12, 8)
            };

            var avatar = new Panel
            {
                Width = 48,
                Height = 48,
                Location = new Point(12, 14),
                BackColor = Color.Transparent
            };
            avatar.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.FillEllipse(new SolidBrush(Color.FromArgb(33, 150, 243)), 0, 0, 47, 47);
                string init = patient.FullName?.Length > 0
                    ? patient.FullName[0].ToString().ToUpper() : "?";
                e.Graphics.DrawString(init,
                    new Font("Segoe UI", 16, FontStyle.Bold), Brushes.White,
                    new RectangleF(0, 0, 48, 48),
                    new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    });
            };

            var lblName = new Label
            {
                Text = patient.FullName,
                Font = new Font("Leelawadee UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(70, 10),
                AutoSize = true
            };
            var lblSub = new Label
            {
                Text = $"ID: #{patient.PatientID}   " +
                            $"{(string.IsNullOrEmpty(patient.Gender) ? "" : patient.Gender + "   ")}" +
                            $"{patient.Phone ?? ""}",
                Font = new Font("Leelawadee UI", 8),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(70, 36),
                AutoSize = true
            };

            // Full page button
            var btnFull = new Guna.UI2.WinForms.Guna2Button
            {
                Text = "⛶  Full Page",
                Width = 95,
                Height = 28,
                FillColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                BorderRadius = 5,
                Font = new Font("Leelawadee UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnFull.Click += (s, e) =>
            {
                var f = new Forms.PatientDetailForm(patient, CurrentUser.Role);
                f.ShowDialog(this);
                LoadPatients();
            };
            // Position right side
            header.Controls.Add(btnFull);
            header.Resize += (s, e) =>
                btnFull.Location = new Point(header.Width - 110, 24);
            btnFull.Location = new Point(panel.Width - 110, 24);

            header.Controls.AddRange(new Control[] { avatar, lblName, lblSub });

            // ── Tabs ─────────────────────────────────────────
            var tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Leelawadee UI", 9),
                Padding = new Point(12, 4)
            };
            tabs.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabs.DrawItem += (s, e) =>
            {
                var tc = (TabControl)s!;
                var tab = tc.TabPages[e.Index];
                bool selected = tc.SelectedIndex == e.Index;

                // Background
                e.Graphics.FillRectangle(
                    new SolidBrush(selected
                        ? Color.FromArgb(37, 99, 235)
                        : Color.FromArgb(248, 250, 252)),
                    e.Bounds);

                // Bottom accent for selected
                if (selected)
                    e.Graphics.FillRectangle(
                        new SolidBrush(Color.FromArgb(29, 78, 216)),
                        e.Bounds.X, e.Bounds.Bottom - 3, e.Bounds.Width, 3);

                // Text
                var sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                e.Graphics.DrawString(
                    tab.Text,
                    new Font("Leelawadee UI", 9, FontStyle.Bold),
                    new SolidBrush(selected
                        ? Color.White
                        : Color.FromArgb(100, 116, 139)),
                    e.Bounds, sf);

                // Border bottom
                if (!selected)
                    e.Graphics.DrawLine(
                        new Pen(Color.FromArgb(226, 232, 240)),
                        e.Bounds.X, e.Bounds.Bottom - 1,
                        e.Bounds.Right, e.Bounds.Bottom - 1);
            };

            var tabOv = new TabPage("👤  Info");
            var tabOrd = new TabPage("📋  Orders");
            var tabAppt = new TabPage("📅  Appointments");
            var tabBill = new TabPage("💰  Billing");

            foreach (var t in new[] { tabOv, tabOrd, tabAppt, tabBill })
                t.BackColor = Color.White;

            // ── Info tab ─────────────────────────────────────
            var ovPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                AutoScroll = true,
                Padding = new Padding(15, 10, 15, 10)
            };
            int oy = 5;
            void OvRow(string lbl, string val)
            {
                ovPanel.Controls.Add(new Label
                {
                    Text = lbl,
                    Font = new Font("Leelawadee UI", 8, FontStyle.Bold),
                    ForeColor = Color.FromArgb(100, 116, 139),
                    Location = new Point(0, oy),
                    Size = new Size(120, 24),
                    TextAlign = ContentAlignment.MiddleLeft
                });
                ovPanel.Controls.Add(new Label
                {
                    Text = string.IsNullOrEmpty(val) ? "-" : val,
                    Font = new Font("Leelawadee UI", 9),
                    ForeColor = Color.FromArgb(30, 41, 59),
                    Location = new Point(125, oy),
                    Size = new Size(400, 24),
                    TextAlign = ContentAlignment.MiddleLeft
                });
                oy += 28;
            }
            OvRow("Full Name", patient.FullName);
            OvRow("Date of Birth", patient.DateOfBirth?.ToString("dd MMM yyyy") ?? "-");
            OvRow("Gender", patient.Gender);
            OvRow("Blood Type", patient.BloodType);
            OvRow("Phone", patient.Phone);
            OvRow("Email", patient.Email);
            OvRow("Address", patient.Address);
            OvRow("Notes / HN", patient.Notes);
            tabOv.Controls.Add(ovPanel);

            // ── Orders tab — message to open full page ────────
            var ordPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var btnOpenOrders = new Guna.UI2.WinForms.Guna2Button
            {
                Text = "📋  Open Orders (Drugs, Lab, Packages)",
                Width = 280,
                Height = 40,
                FillColor = Color.FromArgb(103, 58, 183),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.None
            };
            btnOpenOrders.Click += (s, e) =>
            {
                var f = new Forms.PatientDetailForm(patient, CurrentUser.Role);
                f.Show();
                // Switch to Orders tab
                foreach (TabPage tp in ((TabControl)f.Controls.OfType<TabControl>().First()).TabPages)
                    if (tp.Text.Contains("Orders"))
                    {
                        ((TabControl)f.Controls.OfType<TabControl>().First()).SelectedTab = tp;
                        break;
                    }
            };
            ordPanel.Controls.Add(new Label
            {
                Text = "💊  Drug Orders  |  🧪 Lab Orders  |  📦 Packages",
                Font = new Font("Leelawadee UI", 10),
                ForeColor = Color.FromArgb(100, 116, 139),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 60,
                Padding = new Padding(0, 15, 0, 0)
            });
            ordPanel.Controls.Add(btnOpenOrders);
            ordPanel.Resize += (s, e) =>
                btnOpenOrders.Location = new Point(
                    (ordPanel.Width - btnOpenOrders.Width) / 2,
                    (ordPanel.Height - btnOpenOrders.Height) / 2);
            tabOrd.Controls.Add(ordPanel);

            // ── Appointments tab ──────────────────────────────
            var apptToolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 46,
                BackColor = Color.White,
                Padding = new Padding(6)
            };
            var btnAddAppt = new Guna.UI2.WinForms.Guna2Button
            {
                Text = "➕  Add Appointment",
                Height = 32,
                AutoSize = true,
                FillColor = PrimaryColor,
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Padding = new Padding(10, 0, 10, 0)
            };
            btnAddAppt.Click += (s, e) =>
            {
                var f = new Forms.AppointmentForm(patient.PatientID);
                if (f.ShowDialog() == DialogResult.OK)
                    LoadPatientDetail(panel, patient);
            };
            var apptBtnFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.White
            };
            apptBtnFlow.Controls.Add(btnAddAppt);
            apptToolbar.Controls.Add(apptBtnFlow);

            var apptGrid = MakeSimpleGrid();
            apptGrid.DataSource = _appointmentDAL.GetByPatient(patient.PatientID);

            var apptPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            apptPanel.Controls.Add(apptGrid);
            apptPanel.Controls.Add(apptToolbar);
            tabAppt.Controls.Add(apptPanel);

            // ── Billing tab ───────────────────────────────────
            var billToolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 46,
                BackColor = Color.White,
                Padding = new Padding(6)
            };
            var billBtnFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.White
            };

            var btnAddBill = new Guna.UI2.WinForms.Guna2Button
            {
                Text = "➕  Add Bill",
                Height = 32,
                AutoSize = true,
                FillColor = PrimaryColor,
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Padding = new Padding(10, 0, 10, 0),
                Margin = new Padding(0, 0, 6, 0)
            };
            btnAddBill.Click += (s, e) =>
            {
                var f = new Forms.BillingForm(patient);
                if (f.ShowDialog() == DialogResult.OK)
                    LoadPatientDetail(panel, patient);
            };

            var btnMarkPaid = new Guna.UI2.WinForms.Guna2Button
            {
                Text = "💰  Mark Paid",
                Height = 32,
                AutoSize = true,
                FillColor = SuccessColor,
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Padding = new Padding(10, 0, 10, 0),
                Margin = new Padding(0, 0, 6, 0)
            };
            btnMarkPaid.Click += (s, e) =>
            {
                // find selected billing from the grid in this panel
                var billGrid2 = panel.Controls.OfType<Panel>()
                    .SelectMany(c => c.Controls.OfType<TabControl>())
                    .SelectMany(tc => tc.TabPages.OfType<TabPage>())
                    .SelectMany(tp => tp.Controls.OfType<Panel>())
                    .SelectMany(p2 => p2.Controls.OfType<DataGridView>())
                    .FirstOrDefault(g => g.DataSource is List<Billing>);

                if (billGrid2?.CurrentRow?.DataBoundItem is not Billing bill)
                { MessageBox.Show("Please select a billing record!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (bill.PaymentStatus == "Paid")
                { MessageBox.Show("Already paid!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                if (MessageBox.Show($"Confirm payment?\nAmount: ฿{bill.Amount:N2}",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _billingDAL.UpdatePaymentStatus(bill.BillingID, "Paid");
                    var prescDAL = new PrescriptionDAL();
                    var drugDAL = new DrugDAL();
                    foreach (var rx in prescDAL.GetPendingDrugDeductions(patient.PatientID))
                    {
                        if (drugDAL.DeductStock(rx.DrugID, rx.DrugQty, $"BILL-{bill.BillingID}"))
                            prescDAL.MarkStockDeducted(rx.PrescriptionID);
                    }
                    LoadPatientDetail(panel, patient);
                    MessageBox.Show("✅  Payment confirmed!", "Done",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            billBtnFlow.Controls.AddRange(new Control[] { btnAddBill, btnMarkPaid });
            billToolbar.Controls.Add(billBtnFlow);

            var billGrid = MakeSimpleGrid();
            billGrid.DataSource = _billingDAL.GetByPatient(patient.PatientID);
            billGrid.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (billGrid.Rows[e.RowIndex].DataBoundItem is Billing b)
                    billGrid.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                        b.PaymentStatus == "Paid" ? Color.FromArgb(240, 253, 244) :
                        b.PaymentStatus == "Pending" ? Color.FromArgb(255, 251, 235) :
                        Color.White;
            };

            var billPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            billPanel.Controls.Add(billGrid);
            billPanel.Controls.Add(billToolbar);
            tabBill.Controls.Add(billPanel);

            tabs.TabPages.AddRange(new[] { tabOv, tabOrd, tabAppt, tabBill });

            container.Controls.Add(tabs);
            container.Controls.Add(header);
            panel.Controls.Add(container);
        }

        private DataGridView MakeSimpleGrid() => new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            RowHeadersVisible = false,
            AllowUserToAddRows = false,
            AllowUserToResizeRows = false,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            EnableHeadersVisualStyles = false,
            Font = new Font("Leelawadee UI", 9),
            GridColor = Color.FromArgb(226, 232, 240),
            RowTemplate = { Height = 36 },
            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = Color.FromArgb(71, 85, 105),
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Padding = new Padding(8, 0, 0, 0),
                SelectionBackColor = Color.FromArgb(248, 250, 252),
                SelectionForeColor = Color.FromArgb(71, 85, 105)
            },
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Padding = new Padding(8, 0, 0, 0),
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Color.FromArgb(30, 64, 175)
            }
        };

        private void LoadPatients(string search = "")
        {
            _patSearch = search;
            int total = _patientDAL.GetPatientCount(search);
            _patTotalPages = (int)Math.Ceiling(total / (double)PatPageSize);
            if (_patTotalPages == 0) _patTotalPages = 1;
            if (_patPage > _patTotalPages) _patPage = _patTotalPages;
            if (_patPage < 1) _patPage = 1;

            dgvPatients.DataSource = _patientDAL.GetPatientsPaged(_patPage, PatPageSize, search);

            _lblPageInfo.Text = $"Page {_patPage} of {_patTotalPages}   ({total} patients)";
            _btnPrevPage.Enabled = _patPage > 1;
            _btnNextPage.Enabled = _patPage < _patTotalPages;
        }

        // ═══════════════════════════════════════════════════
        // DOCTORS
        // ═══════════════════════════════════════════════════
        private Panel BuildDoctorsPanel()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Visible = false };
            var toolbar = MakeToolbar();
            var btnFlow = MakeBtnFlow();

            if (CurrentUser.Role == "Superadmin")
            {
                var btnAdd = MakeBtn("➕  Add Doctor", PrimaryColor);
                var btnEdit = MakeBtn("✏️  Edit", WarningColor);
                var btnDelete = MakeBtn("🗑️  Deactivate", DangerColor);

                btnAdd.Click += (s, e) =>
                {
                    var f = new Forms.DoctorForm();
                    if (f.ShowDialog() == DialogResult.OK)
                    {
                        _logDAL.Log("CREATE", "Doctor", "Added new doctor");
                        LoadDoctors();
                    }
                };
                btnEdit.Click += (s, e) =>
                {
                    if (dgvDoctors.CurrentRow?.DataBoundItem is Doctor d)
                    {
                        var f = new Forms.DoctorForm(d);
                        if (f.ShowDialog() == DialogResult.OK)
                        {
                            _logDAL.Log("UPDATE", "Doctor", $"Updated doctor: {d.FullName}");
                            LoadDoctors();
                        }
                    }
                };
                btnDelete.Click += (s, e) =>
                {
                    if (dgvDoctors.CurrentRow?.DataBoundItem is Doctor d)
                        if (MessageBox.Show($"Deactivate Dr. {d.FullName}?", "Confirm",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                        {
                            _doctorDAL.DeleteDoctor(d.DoctorID);
                            _logDAL.Log("DELETE", "Doctor", $"Deactivated doctor: {d.FullName}");
                            LoadDoctors();
                        }
                };
                btnFlow.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete });
            }
            else
            {
                btnFlow.Controls.Add(new Label
                {
                    Text = "👁️  View only — requires Superadmin",
                    ForeColor = Color.FromArgb(100, 116, 139),
                    Font = new Font("Segoe UI", 9),
                    AutoSize = true,
                    Margin = new Padding(0, 8, 0, 0)
                });
            }

            toolbar.Controls.Add(btnFlow);
            dgvDoctors = MakeGrid();
            panel.Controls.Add(dgvDoctors);
            panel.Controls.Add(toolbar);
            return panel;
        }

        private void LoadDoctors() =>
            dgvDoctors.DataSource = _doctorDAL.GetAllDoctors();

        // ═══════════════════════════════════════════════════
        // APPOINTMENTS
        // ═══════════════════════════════════════════════════
        private Panel BuildAppointmentsPanel()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Visible = false };

            // Embed CalendarForm content directly
            var calendarHost = new Panel { Dock = DockStyle.Fill };

            panel.VisibleChanged += (s, e) =>
            {
                if (!panel.Visible) return;
                calendarHost.Controls.Clear();

                var f = new Forms.CalendarForm(CurrentUser.Role)
                {
                    TopLevel = false,
                    FormBorderStyle = FormBorderStyle.None,
                    Dock = DockStyle.Fill
                };
                calendarHost.Controls.Add(f);
                f.Show();
            };

            panel.Controls.Add(calendarHost);
            return panel;
        }

        private void LoadAppointments(string search = "") =>
            dgvAppointments.DataSource = _appointmentDAL.GetAppointments(search);

        // ═══════════════════════════════════════════════════
        // BILLING
        // ═══════════════════════════════════════════════════
        private Panel BuildBillingPanel()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Visible = false };
            var toolbar = MakeToolbar();
            var btnFlow = MakeBtnFlow();

            var txtSearch = MakeSearchBox("🔍  Search by patient name...");
            txtSearch.TextChanged += (s, e) => { _billPage = 1; LoadBilling(txtSearch.Text); };
            btnFlow.Controls.Add(txtSearch);

            if (CurrentUser.Role == "Superadmin")
            {
                var btnAdd = MakeBtn("➕  Add Bill", PrimaryColor);
                btnAdd.Click += (s, e) =>
                {
                    var f = new Forms.BillingForm();
                    if (f.ShowDialog() == DialogResult.OK)
                    {
                        _logDAL.Log("CREATE", "Billing", "Added new bill");
                        LoadBilling();
                    }
                };
                btnFlow.Controls.Add(btnAdd);
            }
            else
            {
                btnFlow.Controls.Add(new Label
                {
                    Text = "👁️  View only — requires Superadmin",
                    ForeColor = Color.FromArgb(100, 116, 139),
                    Font = new Font("Segoe UI", 9),
                    AutoSize = true,
                    Margin = new Padding(0, 8, 0, 0)
                });
            }

            // ── Mark as Paid button ───────────────────────────────
            var btnMarkPaid = MakeBtn("💰  Mark as Paid", Color.FromArgb(76, 175, 80));
            btnMarkPaid.Click += (s, e) =>
            {
                if (dgvBilling.CurrentRow?.DataBoundItem is not Billing bill)
                {
                    MessageBox.Show("Please select a billing record first!",
                        "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (bill.PaymentStatus == "Paid")
                {
                    MessageBox.Show("Already marked as Paid!",
                        "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (MessageBox.Show(
                    $"✅  Confirm payment received?\n\n" +
                    $"Patient : {bill.PatientName}\n" +
                    $"Amount  : ฿{bill.TotalAmount:N2}\n\n" +
                    $"⚠️  Drug stock will be deducted automatically.",
                    "Confirm Payment",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // 1. Mark billing as Paid
                    _billingDAL.UpdatePaymentStatus(bill.BillingID, "Paid");

                    // 2. Deduct stock for all pending prescriptions
                    var prescDAL = new PrescriptionDAL();
                    var drugDAL = new DrugDAL();
                    var pending = prescDAL.GetPendingDrugDeductions(bill.PatientID);

                    var successLog = new List<string>();
                    var failLog = new List<string>();
                    foreach (var rx in pending)
                    {
                        bool ok = drugDAL.DeductStock(
                            rx.DrugID, rx.DrugQty, $"BILL-{bill.BillingID}");
                        if (ok)
                        {
                            prescDAL.MarkStockDeducted(rx.PrescriptionID);
                            successLog.Add($"✅  {rx.MedicineName} x{rx.DrugQty}");
                        }
                        else
                            failLog.Add($"⚠️  {rx.MedicineName} x{rx.DrugQty} — สต็อกไม่พอ!");
                    }

                    // 3. Refresh grid
                    LoadBilling();

                    // 4. Summary popup
                    var summary = "";
                    if (successLog.Count > 0)
                        summary += "\n\n💊 Stock deducted:\n" + string.Join("\n", successLog);
                    if (failLog.Count > 0)
                        summary += "\n\n⚠️ Stock issues:\n" + string.Join("\n", failLog);
                    if (successLog.Count == 0 && failLog.Count == 0)
                        summary = "\n\n(No drug prescriptions linked)";

                    MessageBox.Show(
                        $"✅  Payment confirmed!\nPatient: {bill.PatientName}" + summary,
                        "Payment Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            var btnMarkPending = MakeBtn("⏳  Pending", Color.FromArgb(255, 152, 0));
            btnMarkPending.Click += (s, e) =>
            {
                if (dgvBilling.CurrentRow?.DataBoundItem is not Billing bill)
                {
                    MessageBox.Show("Please select a billing record first!",
                        "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (bill.PaymentStatus == "Pending")
                {
                    MessageBox.Show("Already Pending!", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (MessageBox.Show(
                    $"Set back to Pending?\nPatient: {bill.PatientName}",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    == DialogResult.Yes)
                {
                    _billingDAL.UpdatePaymentStatus(bill.BillingID, "Pending");
                    LoadBilling();
                }
            };

            var btnPrint = MakeBtn("🖨️  Print Invoice", SuccessColor);
            btnPrint.Click += (s, e) =>
            {
                if (dgvBilling.CurrentRow?.DataBoundItem is Billing b)
                {
                    try
                    {
                        var billing = _billingDAL.GetBillingById(b.BillingID);
                        if (billing == null) return;
                        _logDAL.Log("PRINT", "Billing", $"Printed invoice for: {billing.PatientName}");
                        InvoiceGenerator.PrintDirect(billing);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error generating invoice:\n{ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                    MessageBox.Show("Please select a billing record first!",
                        "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };
            btnFlow.Controls.Add(btnMarkPaid);
            btnFlow.Controls.Add(btnMarkPending);
            btnFlow.Controls.Add(btnPrint);
            if (CurrentUser.Role == "Superadmin")
            {
                var btnExport = MakeBtn("📤  Export Excel", Color.FromArgb(33, 101, 57));
                btnExport.Click += (s, e) =>
                {
                    try
                    {
                        var data = _billingDAL.GetAllBilling();
                        string path = ExcelExporter.ExportBilling(data);
                        _logDAL.Log("EXPORT", "Billing",
                            $"Exported {data.Count} billing records to Excel");
                        if (MessageBox.Show($"Exported!\n\n{path}\n\nOpen now?",
                            "Excel Export ✅", MessageBoxButtons.YesNo,
                            MessageBoxIcon.Information) == DialogResult.Yes)
                        {
                            System.Diagnostics.Process.Start(
                                new System.Diagnostics.ProcessStartInfo
                                { FileName = path, UseShellExecute = true });
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Export error:\n{ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };
                btnFlow.Controls.Add(btnExport);
            }

            toolbar.Controls.Add(btnFlow);
            dgvBilling = MakeGrid();

            dgvBilling.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgvBilling.Rows[e.RowIndex].DataBoundItem is not Billing bill) return;

                var popup = new Form
                {
                    Text = "💰 Billing Details",
                    Size = new Size(520, 450),
                    StartPosition = FormStartPosition.CenterParent,
                    BackColor = Color.White,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    Font = new Font("Leelawadee UI", 10)
                };

                var header = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 55,
                    BackColor = Color.FromArgb(33, 150, 243)
                };
                header.Controls.Add(new Label
                {
                    Text = "💰  Billing Details",
                    Font = new Font("Leelawadee UI", 11, FontStyle.Bold),
                    ForeColor = Color.White,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter
                });

                var content = new Panel
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(25, 15, 25, 10),
                    BackColor = Color.White,
                    AutoScroll = true
                };

                int cy = 10;
                void AddRow(string label, string value, Color? vc = null)
                {
                    content.Controls.Add(new Label
                    {
                        Text = label,
                        Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                        ForeColor = Color.FromArgb(100, 116, 139),
                        Location = new Point(0, cy),
                        Size = new Size(150, 28),
                        TextAlign = ContentAlignment.MiddleLeft
                    });
                    content.Controls.Add(new Label
                    {
                        Text = value ?? "-",
                        Font = new Font("Leelawadee UI", 10),
                        ForeColor = vc ?? Color.FromArgb(30, 41, 59),
                        Location = new Point(155, cy),
                        Size = new Size(310, 28),
                        TextAlign = ContentAlignment.MiddleLeft
                    });
                    cy += 35;
                }

                void AddDivider()
                {
                    content.Controls.Add(new Panel
                    {
                        Location = new Point(0, cy),
                        Size = new Size(460, 1),
                        BackColor = Color.FromArgb(226, 232, 240)
                    });
                    cy += 10;
                }

                var payColor =
                    bill.PaymentStatus == "Paid" ? Color.FromArgb(76, 175, 80) :
                    bill.PaymentStatus == "Pending" ? Color.FromArgb(255, 152, 0) :
                    Color.FromArgb(100, 116, 139);

                AddRow("🆔  Billing ID", bill.BillingID.ToString());
                AddRow("👤  Patient", bill.PatientName);
                AddDivider();
                AddRow("💵  Amount", $"฿{bill.Amount:N2}");
                AddRow("💰  Paid Amount", $"฿{bill.PaidAmount:N2}");
                AddRow("📊  Status", bill.Status);
                AddRow("💳  Payment", bill.PaymentStatus, payColor);
                AddDivider();
                AddRow("📅  Date", bill.BillingDate.ToString("dd MMM yyyy"));

                var btnPrint = new Guna.UI2.WinForms.Guna2Button
                {
                    Text = "🖨️  Print Invoice",
                    Width = 140,
                    Height = 36,
                    FillColor = Color.FromArgb(76, 175, 80),
                    ForeColor = Color.White,
                    BorderRadius = 6,
                    Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    Location = new Point(0, cy + 10)
                };
                btnPrint.Click += (_, __) =>
                {
                    try
                    {
                        var billing = _billingDAL.GetBillingById(bill.BillingID);
                        if (billing == null) return;
                        string path = InvoiceGenerator.GenerateInvoice(billing);
                        // Open PDF directly — no popup
                        System.Diagnostics.Process.Start(
                            new System.Diagnostics.ProcessStartInfo
                            { FileName = path, UseShellExecute = true });
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                var btnClose = new Guna.UI2.WinForms.Guna2Button
                {
                    Text = "Close",
                    Width = 100,
                    Height = 36,
                    FillColor = Color.FromArgb(100, 116, 139),
                    ForeColor = Color.White,
                    BorderRadius = 6,
                    Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    Location = new Point(150, cy + 10)
                };
                btnClose.Click += (_, __) => popup.Close();

                content.Controls.Add(btnPrint);
                content.Controls.Add(btnClose);
                popup.Controls.Add(content);
                popup.Controls.Add(header);
                popup.ShowDialog(this);
            };

            dgvBilling.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgvBilling.Rows[e.RowIndex].DataBoundItem is Billing b)
                {
                    dgvBilling.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                        b.PaymentStatus == "Paid" ? Color.FromArgb(240, 253, 244) :
                        b.PaymentStatus == "Pending" ? Color.FromArgb(255, 251, 235) :
                        b.PaymentStatus == "Waived" ? Color.FromArgb(241, 245, 249) :
                        Color.White;
                }
            };
            // Billing pagination bar
            var billPageBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 42,
                BackColor = Color.White,
                Padding = new Padding(12, 6, 12, 6)
            };
            billPageBar.Paint += (s, e) =>
                ((Panel)s!).CreateGraphics().DrawLine(
                    new Pen(Color.FromArgb(226, 232, 240)), 0, 0,
                    ((Panel)s!).Width, 0);

            _btnBillPrev = new Button
            {
                Text = "◀  Prev",
                Width = 80,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                Font = new Font("Leelawadee UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(12, 6)
            };
            _btnBillPrev.FlatAppearance.BorderSize = 0;
            _btnBillPrev.Click += (s, e) => { _billPage--; LoadBilling(_billSearch); };

            _btnBillNext = new Button
            {
                Text = "Next  ▶",
                Width = 80,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(29, 78, 216),
                ForeColor = Color.White,
                Font = new Font("Leelawadee UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(100, 6)
            };
            _btnBillNext.FlatAppearance.BorderSize = 0;
            _btnBillNext.Click += (s, e) => { _billPage++; LoadBilling(_billSearch); };

            _lblBillPageInfo = new Label
            {
                AutoSize = true,
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(192, 11)
            };

            billPageBar.Controls.AddRange(new Control[] { _btnBillPrev, _btnBillNext, _lblBillPageInfo });

            panel.Controls.Add(dgvBilling);
            panel.Controls.Add(billPageBar);
            panel.Controls.Add(toolbar);
            return panel;
        }

        private void LoadBilling(string search = "")
        {
            _billSearch = search;
            int total = _billingDAL.GetBillingCount(search);
            _billTotalPages = (int)Math.Ceiling(total / (double)BillPageSize);
            if (_billTotalPages == 0) _billTotalPages = 1;
            if (_billPage > _billTotalPages) _billPage = _billTotalPages;
            if (_billPage < 1) _billPage = 1;

            dgvBilling.DataSource = _billingDAL.GetBillingPaged(_billPage, BillPageSize, search);

            _lblBillPageInfo.Text = $"Page {_billPage} of {_billTotalPages}   ({total} records)";
            _btnBillPrev.Enabled = _billPage > 1;
            _btnBillNext.Enabled = _billPage < _billTotalPages;
        }
        // ═══════════════════════════════════════════════════
        // DRUGS PANEL
        // ═══════════════════════════════════════════════════
        private Panel BuildDrugsPanel()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Visible = false };

            // ── Alert bar ──────────────────────────────────
            var alertBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = Color.FromArgb(255, 248, 225),
                Padding = new Padding(15, 8, 15, 0),
                Tag = "alertbar"
            };
            var lblAlert = new Label
            {
                Text = "",
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(133, 77, 14),
                AutoSize = true,
                Tag = "lblalert"
            };
            alertBar.Controls.Add(lblAlert);
            alertBar.Visible = false;

            // ── Tabs ───────────────────────────────────────
            var tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Leelawadee UI", 10)
            };

            var tabDrugs = new TabPage("💊  Drug List / รายการยา");
            var tabBatches = new TabPage("📦  Batches & Expiry");
            var tabMovements = new TabPage("📋  Stock Movements");

            // Drug list tab
            var drugPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var drugToolbar = MakeToolbar();
            var drugFlow = MakeBtnFlow();

            var txtDrugSearch = MakeSearchBox("🔍  Search drug...");
            txtDrugSearch.TextChanged += (s, e) => { _drugPage = 1; LoadDrugs(txtDrugSearch.Text, _drugFilter); };

            var cboDrugFilter = new ComboBox
            {
                Width = 130,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Leelawadee UI", 9),
                Margin = new Padding(0, 3, 8, 0)
            };
            cboDrugFilter.Items.AddRange(new[] { "All", "LowStock", "OutOfStock" });
            cboDrugFilter.SelectedIndex = 0;
            cboDrugFilter.SelectedIndexChanged += (s, e) =>
                _drugPage = 1; LoadDrugs(txtDrugSearch.Text,
                    cboDrugFilter.SelectedItem?.ToString() ?? "All");

            if (CurrentUser.Role == "Superadmin" || CurrentUser.Role == "Admin")
            {
                var btnAdd = MakeBtn("➕  Add Drug", PrimaryColor);
                var btnEdit = MakeBtn("✏️  Edit", WarningColor);
                var btnDelete = MakeBtn("🗑️  Delete", DangerColor);
                var btnStockIn = MakeBtn("📦  Stock In", SuccessColor);
                var btnAdjust = MakeBtn("⚖️  Adjust Stock", Color.FromArgb(103, 58, 183));

                btnAdd.Click += (s, e) =>
                {
                    var f = new Forms.DrugForm();
                    if (f.ShowDialog() == DialogResult.OK)
                    { _logDAL.Log("CREATE", "Drug", "Added new drug"); LoadDrugs(); }
                };
                btnEdit.Click += (s, e) =>
                {
                    if (dgvDrugs.CurrentRow?.DataBoundItem is Drug d)
                    {
                        var f = new Forms.DrugForm(d);
                        if (f.ShowDialog() == DialogResult.OK)
                        { _logDAL.Log("UPDATE", "Drug", $"Updated: {d.DrugName}"); LoadDrugs(); }
                    }
                };
                btnDelete.Click += (s, e) =>
                {
                    if (dgvDrugs.CurrentRow?.DataBoundItem is Drug d)
                        if (MessageBox.Show($"Delete {d.DrugName}?", "Confirm",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                        { _drugDAL.DeleteDrug(d.DrugID); LoadDrugs(); }
                };
                btnStockIn.Click += (s, e) =>
                {
                    if (dgvDrugs.CurrentRow?.DataBoundItem is Drug d)
                    {
                        var f = new Forms.StockInForm(d);
                        if (f.ShowDialog() == DialogResult.OK)
                        { _logDAL.Log("CREATE", "Drug", $"Stock in: {d.DrugName}"); LoadDrugs(); }
                    }
                    else MessageBox.Show("Please select a drug first!",
                        "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                };
                btnAdjust.Click += (s, e) =>
                {
                    if (dgvDrugs.CurrentRow?.DataBoundItem is Drug d)
                    {
                        string input = Microsoft.VisualBasic.Interaction.InputBox(
                            $"Current: {d.CurrentStock}\nNew quantity:",
                            "⚖️ Adjust Stock", d.CurrentStock.ToString());
                        if (int.TryParse(input, out int qty) && qty >= 0)
                        { _drugDAL.AdjustStock(d.DrugID, qty, "Manual"); LoadDrugs(); }
                    }
                };

                var btnImportDrugs = MakeBtn("📥  Import Excel/CSV", Color.FromArgb(103, 58, 183));
                var btnDownloadTmpl = MakeBtn("📋  Download Template", Color.FromArgb(30, 41, 59));

                btnImportDrugs.Click += (s, e) =>
                {
                    var f = new Forms.DrugImportForm();
                    if (f.ShowDialog() == DialogResult.OK)
                        LoadDrugs();
                };

                btnDownloadTmpl.Click += (s, e) =>
                {
                    using var dlg = new SaveFileDialog
                    {
                        Title = "Save Drug Import Template",
                        FileName = "DrugImportTemplate.xlsx",
                        Filter = "Excel Files (*.xlsx)|*.xlsx",
                        DefaultExt = "xlsx"
                    };
                    if (dlg.ShowDialog() != DialogResult.OK) return;
                    try
                    {
                        string src = Path.Combine(
                            AppDomain.CurrentDomain.BaseDirectory,
                            "Templates", "DrugImportTemplate.xlsx");
                        if (File.Exists(src))
                            File.Copy(src, dlg.FileName, true);
                        MessageBox.Show($"Template saved!\n{dlg.FileName}",
                            "✅ Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        System.Diagnostics.Process.Start(
                            new System.Diagnostics.ProcessStartInfo
                            { FileName = dlg.FileName, UseShellExecute = true });
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                drugFlow.Controls.AddRange(new Control[] {
                txtDrugSearch, cboDrugFilter,
                btnAdd, btnEdit, btnDelete, btnStockIn, btnAdjust,
                btnImportDrugs, btnDownloadTmpl });
            }
            else
            {
                drugFlow.Controls.AddRange(new Control[] { txtDrugSearch, cboDrugFilter });
            }

            drugToolbar.Controls.Add(drugFlow);
            dgvDrugs = MakeGrid();
            dgvDrugs.AutoGenerateColumns = false;
            dgvDrugs.Columns.Clear();
            dgvDrugs.Columns.AddRange(
                new DataGridViewTextBoxColumn { HeaderText = "Drug Code", DataPropertyName = "DisplayCode", Width = 110 },
                new DataGridViewTextBoxColumn { HeaderText = "Drug Name", DataPropertyName = "DrugName", Width = 200 },
                new DataGridViewTextBoxColumn { HeaderText = "Drug Name (TH)", DataPropertyName = "DrugNameTh", Width = 150 },
                new DataGridViewTextBoxColumn { HeaderText = "Category", DataPropertyName = "Category", Width = 90 },
                new DataGridViewTextBoxColumn { HeaderText = "Unit", DataPropertyName = "Unit", Width = 70 },
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Unit Price",
                    DataPropertyName = "UnitPrice",
                    Width = 90,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
                },
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Sell Price",
                    DataPropertyName = "SellPrice",
                    Width = 90,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
                },
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Min Stock",
                    DataPropertyName = "MinStock",
                    Width = 80,
                    DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
                },
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Current Stock",
                    DataPropertyName = "CurrentStock",
                    Width = 100,
                    DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
                },
                new DataGridViewTextBoxColumn { HeaderText = "Stock Status", DataPropertyName = "StockStatus", Width = 100 }
            );
            dgvDrugs.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgvDrugs.Rows[e.RowIndex].DataBoundItem is Drug d)
                {
                    dgvDrugs.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                        d.CurrentStock <= 0 ? Color.FromArgb(255, 235, 238) :
                        d.CurrentStock <= d.MinStock ? Color.FromArgb(255, 248, 225) :
                        Color.White;
                }
            };
            // Drug pagination bar
            var drugPageBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 42,
                BackColor = Color.White,
                Padding = new Padding(12, 6, 12, 6)
            };
            drugPageBar.Paint += (s, e) =>
                ((Panel)s!).CreateGraphics().DrawLine(
                    new Pen(Color.FromArgb(226, 232, 240)), 0, 0,
                    ((Panel)s!).Width, 0);

            _btnDrugPrev = new Button
            {
                Text = "◀  Prev",
                Width = 80,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                Font = new Font("Leelawadee UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(12, 6)
            };
            _btnDrugPrev.FlatAppearance.BorderSize = 0;
            _btnDrugPrev.Click += (s, e) => { _drugPage--; LoadDrugs(_drugSearch, _drugFilter); };

            _btnDrugNext = new Button
            {
                Text = "Next  ▶",
                Width = 80,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(29, 78, 216),
                ForeColor = Color.White,
                Font = new Font("Leelawadee UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(100, 6)
            };
            _btnDrugNext.FlatAppearance.BorderSize = 0;
            _btnDrugNext.Click += (s, e) => { _drugPage++; LoadDrugs(_drugSearch, _drugFilter); };

            _lblDrugPageInfo = new Label
            {
                AutoSize = true,
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(192, 11)
            };

            drugPageBar.Controls.AddRange(new Control[] { _btnDrugPrev, _btnDrugNext, _lblDrugPageInfo });

            drugPanel.Controls.Add(dgvDrugs);
            drugPanel.Controls.Add(drugPageBar);
            drugPanel.Controls.Add(drugToolbar);
            tabDrugs.Controls.Add(drugPanel);

            // Batches tab
            var batchPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var batchToolbar = MakeToolbar();
            var batchFlow = MakeBtnFlow();
            var dgvBatches = new DataGridView();

            var btnAllBatch = MakeBtn("📋  All", PrimaryColor);
            var btnExpiring = MakeBtn("⚠️  Expiring 90d", WarningColor);
            var btnExpired = MakeBtn("🔴  Expired", DangerColor);

            btnAllBatch.Click += (s, e) => dgvBatches.DataSource = _drugDAL.GetBatches();
            btnExpiring.Click += (s, e) => dgvBatches.DataSource = _drugDAL.GetExpiringBatches(90);
            btnExpired.Click += (s, e) => dgvBatches.DataSource = _drugDAL.GetExpiringBatches(0);

            batchFlow.Controls.AddRange(new Control[] { btnAllBatch, btnExpiring, btnExpired });
            batchToolbar.Controls.Add(batchFlow);

            dgvBatches = MakeGrid();
            dgvBatches.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgvBatches.Rows[e.RowIndex].DataBoundItem is DrugBatch b)
                {
                    dgvBatches.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                        b.ExpiryDate < DateTime.Today ? Color.FromArgb(255, 205, 210) :
                        b.ExpiryDate < DateTime.Today.AddDays(90) ? Color.FromArgb(255, 248, 225) :
                        Color.White;
                }
            };
            batchPanel.Controls.Add(dgvBatches);
            batchPanel.Controls.Add(batchToolbar);
            tabBatches.Controls.Add(batchPanel);

            // Movements tab
            var movPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var dgvMovements = MakeGrid();
            dgvMovements.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgvMovements.Rows[e.RowIndex].DataBoundItem is DrugStockMovement m)
                {
                    dgvMovements.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                        m.MovementType == "IN" ? Color.FromArgb(232, 245, 233) :
                        m.MovementType == "OUT" ? Color.FromArgb(255, 235, 238) :
                        Color.FromArgb(255, 248, 225);
                }
            };
            movPanel.Controls.Add(dgvMovements);
            tabMovements.Controls.Add(movPanel);

            // Store refs in panel tag
            panel.Tag = new object[] { dgvBatches, dgvMovements, lblAlert, alertBar };

            tabs.TabPages.AddRange(new[] { tabDrugs, tabBatches, tabMovements });
            panel.Controls.Add(tabs);
            panel.Controls.Add(alertBar);
            return panel;
        }

        private void LoadDrugs(string search = "", string filter = "All")
        {
            _drugSearch = search;
            _drugFilter = filter;
            int total = _drugDAL.GetDrugCount(search, filter);
            _drugTotalPages = (int)Math.Ceiling(total / (double)DrugPageSize);
            if (_drugTotalPages == 0) _drugTotalPages = 1;
            if (_drugPage > _drugTotalPages) _drugPage = _drugTotalPages;
            if (_drugPage < 1) _drugPage = 1;

            dgvDrugs.DataSource = _drugDAL.GetDrugsPaged(_drugPage, DrugPageSize, search, filter);

            _lblDrugPageInfo.Text = $"Page {_drugPage} of {_drugTotalPages}   ({total} drugs)";
            _btnDrugPrev.Enabled = _drugPage > 1;
            _btnDrugNext.Enabled = _drugPage < _drugTotalPages;

            if (pnlDrugs.Tag is object[] refs)
            {
                var dgvBatches = (DataGridView)refs[0];
                var dgvMovements = (DataGridView)refs[1];
                var lblAlert = (Label)refs[2];
                var alertBar = (Panel)refs[3];

                dgvBatches.DataSource = _drugDAL.GetBatches();
                dgvMovements.DataSource = _drugDAL.GetMovements();

                int low = _drugDAL.GetLowStockCount();
                int expiring = _drugDAL.GetExpiringCount();

                if (low > 0 || expiring > 0)
                {
                    lblAlert.Text = $"⚠️  Low Stock: {low} items   |   🔴 Expiring (90d): {expiring} items";
                    alertBar.Visible = true;
                }
                else
                {
                    alertBar.Visible = false;
                }
            }
        }

        // ═══════════════════════════════════════════════════
        // PACKAGES PANEL
        // ═══════════════════════════════════════════════════
        private Panel BuildPackagesPanel()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Visible = false };

            var tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Leelawadee UI", 10)
            };

            var tabTreatments = new TabPage("🏥  Treatments / หัตถการ");
            var tabPackages = new TabPage("📦  Packages / แพ็คเกจ");
            var tabSold = new TabPage("👤  Patient Packages / คอร์สลูกค้า");

            // ── TREATMENTS TAB ──────────────────────────────
            var treatPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var treatToolbar = MakeToolbar();
            var treatFlow = MakeBtnFlow();

            if (CurrentUser.Role == "Superadmin" || CurrentUser.Role == "Admin")
            {
                var btnAddT = MakeBtn("➕  Add Treatment", PrimaryColor);
                var btnEditT = MakeBtn("✏️  Edit", WarningColor);
                var btnDeleteT = MakeBtn("🗑️  Delete", DangerColor);

                btnAddT.Click += (s, e) =>
                {
                    var f = new Forms.TreatmentForm();
                    if (f.ShowDialog() == DialogResult.OK) LoadPackages();
                };
                btnEditT.Click += (s, e) =>
                {
                    if (dgvTreatments.CurrentRow?.DataBoundItem is Treatment t)
                    {
                        var f = new Forms.TreatmentForm(t);
                        if (f.ShowDialog() == DialogResult.OK) LoadPackages();
                    }
                };
                btnDeleteT.Click += (s, e) =>
                {
                    if (dgvTreatments.CurrentRow?.DataBoundItem is Treatment t)
                        if (MessageBox.Show($"Delete {t.TreatmentName}?", "Confirm",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                        { _packageDAL.DeleteTreatment(t.TreatmentID); LoadPackages(); }
                };
                treatFlow.Controls.AddRange(new Control[] { btnAddT, btnEditT, btnDeleteT });
            }

            treatToolbar.Controls.Add(treatFlow);
            dgvTreatments = MakeGrid();
            treatPanel.Controls.Add(dgvTreatments);
            treatPanel.Controls.Add(treatToolbar);
            tabTreatments.Controls.Add(treatPanel);

            // ── PACKAGES TAB ────────────────────────────────
            var pkgPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var pkgToolbar = MakeToolbar();
            var pkgFlow = MakeBtnFlow();

            if (CurrentUser.Role == "Superadmin" || CurrentUser.Role == "Admin")
            {
                var btnAddP = MakeBtn("➕  Add Package", Color.FromArgb(103, 58, 183));
                var btnEditP = MakeBtn("✏️  Edit", WarningColor);
                var btnDeleteP = MakeBtn("🗑️  Delete", DangerColor);

                btnAddP.Click += (s, e) =>
                {
                    var f = new Forms.PackageForm();
                    if (f.ShowDialog() == DialogResult.OK) LoadPackages();
                };
                btnEditP.Click += (s, e) =>
                {
                    if (dgvPackages.CurrentRow?.DataBoundItem is Package p)
                    {
                        var f = new Forms.PackageForm(p);
                        if (f.ShowDialog() == DialogResult.OK) LoadPackages();
                    }
                };
                btnDeleteP.Click += (s, e) =>
                {
                    if (dgvPackages.CurrentRow?.DataBoundItem is Package p)
                        if (MessageBox.Show($"Delete {p.PackageName}?", "Confirm",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                        { _packageDAL.DeletePackage(p.PackageID); LoadPackages(); }
                };
                pkgFlow.Controls.AddRange(new Control[] { btnAddP, btnEditP, btnDeleteP });
            }

            pkgToolbar.Controls.Add(pkgFlow);
            dgvPackages = MakeGrid();
            pkgPanel.Controls.Add(dgvPackages);
            pkgPanel.Controls.Add(pkgToolbar);
            tabPackages.Controls.Add(pkgPanel);

            // ── PATIENT PACKAGES TAB ────────────────────────
            var splitContainer = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                BackColor = Color.FromArgb(226, 232, 240),
                Panel1MinSize = 0,
                Panel2MinSize = 0
            };
            splitContainer.VisibleChanged += (s, e) =>
            {
                if (splitContainer.Visible && splitContainer.Height > 200)
                    try { splitContainer.SplitterDistance = (int)(splitContainer.Height * 0.60); } catch { }
            };

            var topPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var topToolbar = MakeToolbar();
            var topFlow = MakeBtnFlow();

            var cboStatus = new ComboBox
            {
                Width = 120,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Leelawadee UI", 9),
                Margin = new Padding(0, 3, 8, 0)
            };
            cboStatus.Items.AddRange(new[] { "All", "Active", "Completed", "Expired" });
            cboStatus.SelectedIndex = 0;
            cboStatus.SelectedIndexChanged += (s, e) =>
                dgvPatientPackages.DataSource = _packageDAL.GetPatientPackages(
                    0, cboStatus.SelectedItem?.ToString() ?? "All");

            var btnUse = MakeBtn("✂️  Use Session", PrimaryColor);
            btnUse.Click += (s, e) =>
            {
                if (dgvPatientPackages.CurrentRow?.DataBoundItem is PatientPackage pp)
                {
                    if (pp.RemainingSessions <= 0)
                    {
                        MessageBox.Show("No remaining sessions!",
                            "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    var f = new Forms.UseSessionForm(pp);
                    if (f.ShowDialog() == DialogResult.OK)
                    {
                        _logDAL.Log("UPDATE", "Package",
                            $"Used session: {pp.PatientName} — {pp.PackageName}");
                        LoadPackages();
                    }
                }
                else MessageBox.Show("Please select a patient package!",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };

            topFlow.Controls.Add(new Label
            {
                Text = "Status:",
                AutoSize = true,
                Margin = new Padding(0, 8, 4, 0),
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(71, 85, 105)
            });
            topFlow.Controls.Add(cboStatus);
            topFlow.Controls.Add(btnUse);
            topToolbar.Controls.Add(topFlow);

            dgvPatientPackages = MakeGrid();
            dgvPatientPackages = MakeGrid();

            // Configure visible columns
            dgvPatientPackages.AutoGenerateColumns = false;
            dgvPatientPackages.Columns.Clear();
            dgvPatientPackages.Columns.AddRange(
                new DataGridViewTextBoxColumn { HeaderText = "Patient", DataPropertyName = "PatientName", Width = 160 },
                new DataGridViewTextBoxColumn { HeaderText = "Package", DataPropertyName = "PackageName", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
                new DataGridViewTextBoxColumn { HeaderText = "Total Sessions", DataPropertyName = "TotalSessions", Width = 100 },
                new DataGridViewTextBoxColumn { HeaderText = "Remaining", DataPropertyName = "RemainingSessions", Width = 90 },
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Price",
                    DataPropertyName = "PricePaid",
                    Width = 90,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
                },
                new DataGridViewTextBoxColumn { HeaderText = "Status", DataPropertyName = "Status", Width = 90 },
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Start Date",
                    DataPropertyName = "StartDate",
                    Width = 100,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
                },
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Expire Date",
                    DataPropertyName = "ExpiryDate",
                    Width = 100,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
                }
            );
            dgvPatientPackages.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgvPatientPackages.Rows[e.RowIndex].DataBoundItem is PatientPackage pp)
                {
                    dgvPatientPackages.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                        pp.Status == "Completed" ? Color.FromArgb(232, 245, 233) :
                        pp.Status == "Expired" ? Color.FromArgb(255, 235, 238) :
                        pp.RemainingSessions <= 2 ? Color.FromArgb(255, 248, 225) :
                        Color.White;
                }
            };

            // Usage history at bottom
            var dgvHistory = MakeGrid();
            dgvHistory.AutoGenerateColumns = false;
            dgvHistory.Columns.Clear();
            dgvHistory.Columns.AddRange(
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Date Used",
                    DataPropertyName = "UsedDate",
                    Width = 120,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
                },
                new DataGridViewTextBoxColumn { HeaderText = "Sessions Used", DataPropertyName = "SessionsUsed", Width = 110 },
                new DataGridViewTextBoxColumn { HeaderText = "Remaining After", DataPropertyName = "RemainingAfter", Width = 120 },
                new DataGridViewTextBoxColumn { HeaderText = "Notes", DataPropertyName = "Notes", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
                new DataGridViewTextBoxColumn { HeaderText = "Done By", DataPropertyName = "CreatedByName", Width = 110 }
            );
            dgvPatientPackages.SelectionChanged += (s, e) =>
            {
                if (dgvPatientPackages.CurrentRow?.DataBoundItem is PatientPackage pp)
                    dgvHistory.DataSource = _packageDAL.GetUsageHistory(pp.PatientPackageID);
            };

            topPanel.Controls.Add(dgvPatientPackages);
            topPanel.Controls.Add(topToolbar);

            var bottomPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            bottomPanel.Controls.Add(new Label
            {
                Text = "📋  Session Usage History",
                Font = new Font("Leelawadee UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Dock = DockStyle.Top,
                Height = 30,
                Padding = new Padding(10, 5, 0, 0)
            });
            bottomPanel.Controls.Add(dgvHistory);

            splitContainer.Panel1.Controls.Add(topPanel);
            splitContainer.Panel2.Controls.Add(bottomPanel);

            var soldPanel = new Panel { Dock = DockStyle.Fill };
            soldPanel.Controls.Add(splitContainer);
            tabSold.Controls.Add(soldPanel);

            tabs.TabPages.AddRange(new[] { tabTreatments, tabPackages, tabSold });
            panel.Controls.Add(tabs);
            return panel;
        }

        private void LoadPackages()
        {
            dgvTreatments.DataSource = _packageDAL.GetAllTreatments();
            dgvPackages.DataSource = _packageDAL.GetAllPackages();
            dgvPatientPackages.DataSource = _packageDAL.GetPatientPackages();
        }

        private Panel BuildLabOrdersPanel()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Visible = false };

            // ── Tab Control ──────────────────────────────────
            var tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Leelawadee UI", 9)
            };

            // ════════════════════════════════════════════════
            // TAB 1: Lab Orders
            // ════════════════════════════════════════════════
            var tabOrders = new TabPage
            {
                Text = "📋  Lab Orders",
                BackColor = Color.White,
                Padding = new Padding(0)
            };

            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                BackColor = Color.White,
                Panel2MinSize = 0,
                Panel1MinSize = 0
            };

            var topPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var toolbar = MakeToolbar();
            var btnFlow = MakeBtnFlow();

            var txtSearch = MakeSearchBox("🔍  Search orders...");
            txtSearch.TextChanged += (s, e) => LoadLabOrders(txtSearch.Text);

            var cboStatus = new ComboBox
            {
                Width = 130,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Leelawadee UI", 9),
                Margin = new Padding(0, 3, 8, 0)
            };
            cboStatus.Items.AddRange(new[] { "All", "Pending", "In Progress", "Completed" });
            cboStatus.SelectedIndex = 0;
            cboStatus.SelectedIndexChanged += (s, e) =>
                LoadLabOrders(txtSearch.Text, cboStatus.SelectedItem?.ToString() ?? "All");

            var btnNew = MakeBtn("➕  New Order", PrimaryColor);
            btnNew.Click += (s, e) =>
            {
                var f = new Forms.LabOrderForm();
                if (f.ShowDialog() == DialogResult.OK)
                {
                    _logDAL.Log("CREATE", "LabOrder", $"Order: {f.CreatedOrder?.OrderNo}");
                    LoadLabOrders();
                }
            };

            var btnResult = MakeBtn("📝  Enter Results", SuccessColor);
            btnResult.Click += (s, e) =>
            {
                if (dgvLabOrders.CurrentRow?.DataBoundItem is LabOrder o)
                {
                    var f = new Forms.LabResultForm(o);
                    if (f.ShowDialog() == DialogResult.OK)
                    {
                        _logDAL.Log("UPDATE", "LabOrder", $"Results saved: {o.OrderNo}");
                        LoadLabOrders();
                    }
                }
                else MessageBox.Show("Please select an order!",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };

            var btnPrint = MakeBtn("🖨️  Print", Color.FromArgb(103, 58, 183));
            btnPrint.Click += (s, e) =>
            {
                if (dgvLabOrders.CurrentRow?.DataBoundItem is LabOrder o)
                    LabOrderPdfGenerator.Print(o, _labDAL.GetOrderItems(o.LabOrderID));
                else MessageBox.Show("Please select an order!",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };

            var btnDelete = MakeBtn("🗑️  Delete", DangerColor);
            btnDelete.Click += (s, e) =>
            {
                if (dgvLabOrders.CurrentRow?.DataBoundItem is LabOrder o)
                    if (MessageBox.Show($"Delete order {o.OrderNo}?", "Confirm",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    { _labDAL.DeleteOrder(o.LabOrderID); LoadLabOrders(); }
            };

            btnFlow.Controls.AddRange(new Control[]
                { txtSearch, cboStatus, btnNew, btnResult, btnPrint, btnDelete });
            toolbar.Controls.Add(btnFlow);

            dgvLabOrders = MakeGrid();
            dgvLabOrders.SelectionChanged += (s, e) =>
            {
                if (dgvLabOrders.CurrentRow?.DataBoundItem is LabOrder o)
                    dgvLabItems.DataSource = _labDAL.GetOrderItems(o.LabOrderID);
            };
            dgvLabOrders.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgvLabOrders.Rows[e.RowIndex].DataBoundItem is not LabOrder o) return;
                (Color bg, Color fg) = o.Status switch
                {
                    "Pending" => (Color.FromArgb(255, 243, 205), Color.FromArgb(133, 77, 14)),
                    "In Progress" => (Color.FromArgb(219, 234, 254), Color.FromArgb(30, 64, 175)),
                    "Completed" => (Color.FromArgb(220, 252, 231), Color.FromArgb(21, 128, 61)),
                    _ => (Color.White, Color.FromArgb(30, 41, 59))
                };
                dgvLabOrders.Rows[e.RowIndex].DefaultCellStyle.BackColor = bg;
                dgvLabOrders.Rows[e.RowIndex].DefaultCellStyle.ForeColor = fg;
                dgvLabOrders.Rows[e.RowIndex].DefaultCellStyle.SelectionBackColor =
                    Color.FromArgb(Math.Max(bg.R - 20, 0), Math.Max(bg.G - 20, 0), Math.Max(bg.B - 20, 0));
                dgvLabOrders.Rows[e.RowIndex].DefaultCellStyle.SelectionForeColor = fg;
            };

            topPanel.Controls.Add(dgvLabOrders);
            topPanel.Controls.Add(toolbar);

            var botPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            botPanel.Controls.Add(new Label
            {
                Text = "📋  Test Items / รายการตรวจ",
                Font = new Font("Leelawadee UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Dock = DockStyle.Top,
                Height = 30,
                Padding = new Padding(10, 5, 0, 0)
            });
            dgvLabItems = MakeGrid();
            botPanel.Controls.Add(dgvLabItems);

            split.Panel1.Controls.Add(topPanel);
            split.Panel2.Controls.Add(botPanel);
            tabOrders.Controls.Add(split);

            // ════════════════════════════════════════════════
            // TAB 2: Lab Tests (Master List)
            // ════════════════════════════════════════════════
            var tabTests = new TabPage
            {
                Text = "🧪  Lab Tests",
                BackColor = Color.White
            };

            var testsPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var testsToolbar = MakeToolbar();
            var testsBtnFlow = MakeBtnFlow();

            var txtTestSearch = MakeSearchBox("🔍  Search test name or code...");
            var dgvTests = MakeGrid();

            txtTestSearch.TextChanged += (s, e) =>
            {
                string q = txtTestSearch.Text.ToLower();
                dgvTests.DataSource = _labDAL.GetAllLabTestsAdmin()
                    .Where(t => t.TestName.ToLower().Contains(q) ||
                                t.TestCode.ToLower().Contains(q) ||
                                t.Category.ToLower().Contains(q))
                    .ToList();
            };

            void LoadLabTests() =>
                dgvTests.DataSource = _labDAL.GetAllLabTestsAdmin();

            var btnAddTest = MakeBtn("➕  Add Test", PrimaryColor);
            btnAddTest.Click += (s, e) =>
            {
                var f = new Forms.LabTestForm();
                if (f.ShowDialog() == DialogResult.OK && f.Result != null)
                {
                    _labDAL.AddLabTest(f.Result);
                    _logDAL.Log("CREATE", "LabTest", $"Added: {f.Result.TestName}");
                    LoadLabTests();
                }
            };

            var btnEditTest = MakeBtn("✏️  Edit", WarningColor);
            btnEditTest.Click += (s, e) =>
            {
                if (dgvTests.CurrentRow?.DataBoundItem is not LabTest t)
                { MessageBox.Show("Please select a test!", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                var f = new Forms.LabTestForm(t);
                if (f.ShowDialog() == DialogResult.OK && f.Result != null)
                {
                    _labDAL.UpdateLabTest(f.Result);
                    _logDAL.Log("UPDATE", "LabTest", $"Updated: {t.TestName}");
                    LoadLabTests();
                }
            };

            var btnDeleteTest = MakeBtn("🗑️  Delete", DangerColor);
            btnDeleteTest.Click += (s, e) =>
            {
                if (dgvTests.CurrentRow?.DataBoundItem is not LabTest t)
                { MessageBox.Show("Please select a test!", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (MessageBox.Show($"Delete test '{t.TestName}'?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    _labDAL.DeleteLabTest(t.LabTestID);
                    _logDAL.Log("DELETE", "LabTest", $"Deleted: {t.TestName}");
                    LoadLabTests();
                }
            };

            testsBtnFlow.Controls.AddRange(new Control[]
                { txtTestSearch, btnAddTest, btnEditTest, btnDeleteTest });
            testsToolbar.Controls.Add(testsBtnFlow);

            testsPanel.Controls.Add(dgvTests);
            testsPanel.Controls.Add(testsToolbar);
            tabTests.Controls.Add(testsPanel);

            // wire up tab switch to load data
            tabs.Selected += (s, e) =>
            {
                if (tabs.SelectedTab == tabTests) LoadLabTests();
                if (tabs.SelectedTab == tabOrders) LoadLabOrders();
            };

            tabs.TabPages.Add(tabOrders);
            tabs.TabPages.Add(tabTests);
            panel.Controls.Add(tabs);
            return panel;
        }

        private void LoadLabOrders(string search = "", string status = "All")
        {
            dgvLabOrders.DataSource = _labDAL.GetAllOrders(search, status);
            dgvLabItems.DataSource = null;

            // Color code rows by status
            foreach (DataGridViewRow row in dgvLabOrders.Rows)
            {
                if (row.DataBoundItem is not LabOrder o) continue;
                (Color bg, Color fg) = o.Status switch
                {
                    "Pending" => (Color.FromArgb(255, 243, 205), Color.FromArgb(133, 77, 14)),
                    "In Progress" => (Color.FromArgb(219, 234, 254), Color.FromArgb(30, 64, 175)),
                    "Completed" => (Color.FromArgb(220, 252, 231), Color.FromArgb(21, 128, 61)),
                    _ => (Color.White, Color.FromArgb(30, 41, 59))
                };
                row.DefaultCellStyle.BackColor = bg;
                row.DefaultCellStyle.ForeColor = fg;
                row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(
                    Math.Min(bg.R - 20, 255), Math.Min(bg.G - 20, 255), Math.Min(bg.B - 20, 255));
                row.DefaultCellStyle.SelectionForeColor = fg;
            }
        }

        // ═══════════════════════════════════════════════════
        // Medical Cert Panel
        // ═══════════════════════════════════════════════════
        private Panel BuildMedCertPanel()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Visible = false };
            var toolbar = MakeToolbar();
            var btnFlow = MakeBtnFlow();

            var txtSearch = MakeSearchBox("🔍  Search certificates...");
            txtSearch.TextChanged += (s, e) => LoadMedCerts(txtSearch.Text);

            var btnNew = MakeBtn("➕  New Certificate", PrimaryColor);
            btnNew.Click += (s, e) =>
            {
                var f = new Forms.MedicalCertificateForm();
                if (f.ShowDialog() == DialogResult.OK && f.IssuedCert != null)
                {
                    _logDAL.Log("CREATE", "MedCert", $"Issued: {f.IssuedCert.CertNo}");
                    MedicalCertificatePdfGenerator.Print(f.IssuedCert);
                    LoadMedCerts();
                }
            };

            var btnPrint = MakeBtn("🖨️  Print / Reprint", Color.FromArgb(103, 58, 183));
            btnPrint.Click += (s, e) =>
            {
                if (dgvMedCert.CurrentRow?.DataBoundItem is MedicalCertificate c)
                    MedicalCertificatePdfGenerator.Print(c);
                else MessageBox.Show("Please select a certificate!",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };

            var btnDelete = MakeBtn("🗑️  Delete", DangerColor);
            btnDelete.Click += (s, e) =>
            {
                if (dgvMedCert.CurrentRow?.DataBoundItem is MedicalCertificate c)
                    if (MessageBox.Show($"Delete certificate {c.CertNo}?", "Confirm",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    { _medCertDAL.Delete(c.CertID); LoadMedCerts(); }
            };

            btnFlow.Controls.AddRange(new Control[] { txtSearch, btnNew, btnPrint, btnDelete });
            toolbar.Controls.Add(btnFlow);

            dgvMedCert = MakeGrid();
            panel.Controls.Add(dgvMedCert);
            panel.Controls.Add(toolbar);
            return panel;
        }

        private void LoadMedCerts(string search = "")
        {
            dgvMedCert.DataSource = _medCertDAL.GetAll(0, search);
        }

        // ═══════════════════════════════════════════════════
        // USERS
        // ═══════════════════════════════════════════════════
        private Panel BuildUsersPanel()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Visible = false };
            var toolbar = MakeToolbar();
            var btnFlow = MakeBtnFlow();

            var btnAdd = MakeBtn("➕  Add User", PrimaryColor);
            var btnEdit = MakeBtn("✏️  Edit", WarningColor);
            var btnDelete = MakeBtn("🗑️  Deactivate", DangerColor);

            btnAdd.Click += (s, e) =>
            {
                var f = new Forms.UserForm();
                if (f.ShowDialog() == DialogResult.OK)
                {
                    _logDAL.Log("CREATE", "User", "Added new user");
                    LoadUsers();
                }
            };
            btnEdit.Click += (s, e) =>
            {
                if (dgvUsers.CurrentRow?.DataBoundItem is AppUser u)
                {
                    var f = new Forms.UserForm(u);
                    if (f.ShowDialog() == DialogResult.OK)
                    {
                        _logDAL.Log("UPDATE", "User", $"Updated user: {u.Username}");
                        LoadUsers();
                    }
                }
            };
            btnDelete.Click += (s, e) =>
            {
                if (dgvUsers.CurrentRow?.DataBoundItem is AppUser u)
                {
                    if (u.UserID == CurrentUser.UserID)
                    {
                        MessageBox.Show("You cannot deactivate your own account!",
                            "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (MessageBox.Show($"Deactivate {u.FullName}?", "Confirm",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        _userDAL.DeleteUser(u.UserID);
                        _logDAL.Log("DELETE", "User", $"Deactivated user: {u.Username}");
                        LoadUsers();
                    }
                }
            };

            btnFlow.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete });
            toolbar.Controls.Add(btnFlow);
            dgvUsers = MakeGrid();
            panel.Controls.Add(dgvUsers);
            panel.Controls.Add(toolbar);
            return panel;
        }

        private void LoadUsers() =>
            dgvUsers.DataSource = _userDAL.GetAllUsers();

        // ═══════════════════════════════════════════════════
        // HELPERS
        // ═══════════════════════════════════════════════════
        private Panel MakeToolbar()
        {
            var t = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.White,
                Padding = new Padding(12, 10, 12, 10)
            };
            t.Paint += (s, e) =>
            {
                if (s is Panel p)
                    e.Graphics.DrawLine(
                        new Pen(Color.FromArgb(226, 232, 240)),
                        0, p.Height - 1, p.Width, p.Height - 1);
            };
            return t;
        }

        private FlowLayoutPanel MakeBtnFlow() => new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.White,
            Padding = new Padding(0)
        };

        private Guna2TextBox MakeSearchBox(string placeholder)
        {
            var txt = new Guna2TextBox
            {
                Width = 240,
                Height = 36,
                Font = new Font("Leelawadee UI", 9),
                PlaceholderText = placeholder,
                BorderRadius = 8,
                BorderColor = Color.FromArgb(226, 232, 240),
                FillColor = Color.FromArgb(248, 250, 252),
                Margin = new Padding(0, 0, 10, 0)
            };
            return txt;
        }

        private Guna2Button MakeBtn(string text, Color color)
        {
            var btn = new Guna2Button
            {
                Text = text,
                Height = 36,
                AutoSize = true,
                FillColor = color,
                ForeColor = Color.White,
                BorderRadius = 8,
                BorderThickness = 0,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Padding = new Padding(14, 0, 14, 0),
                Margin = new Padding(0, 0, 8, 0)
            };
            return btn;
        }

        private Color GoogleColorMap(string colorId) => colorId switch
        {
            "1" => Color.FromArgb(121, 134, 203), // Lavender
            "2" => Color.FromArgb(51, 182, 121), // Sage
            "3" => Color.FromArgb(142, 36, 170), // Grape (purple)
            "4" => Color.FromArgb(230, 124, 115), // Flamingo (pink-red)
            "5" => Color.FromArgb(246, 191, 38), // Banana (yellow)
            "6" => Color.FromArgb(244, 81, 30), // Tangerine (orange)
            "7" => Color.FromArgb(3, 155, 229), // Peacock (sky blue)
            "8" => Color.FromArgb(97, 97, 97), // Graphite
            "9" => Color.FromArgb(63, 81, 181), // Blueberry (dark blue)
            "10" => Color.FromArgb(11, 128, 67), // Basil (dark green)
            "11" => Color.FromArgb(213, 0, 0), // Tomato (red)
            _ => Color.FromArgb(100, 116, 139)  // Default gray
        };
        private DataGridView MakeGrid()
        {
            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                EnableHeadersVisualStyles = false,
                Font = new Font("Leelawadee UI", 9),
                GridColor = Color.FromArgb(226, 232, 240),
                RowTemplate = { Height = 40 },
            };
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = Color.FromArgb(71, 85, 105),
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Padding = new Padding(8, 0, 0, 0),
                SelectionBackColor = Color.FromArgb(248, 250, 252),
                SelectionForeColor = Color.FromArgb(71, 85, 105),
            };
            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                Padding = new Padding(8, 0, 0, 0),
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Color.FromArgb(30, 64, 175),
            };
            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(8, 0, 0, 0),
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Color.FromArgb(30, 64, 175),
            };
            return dgv;
        }
    }
}