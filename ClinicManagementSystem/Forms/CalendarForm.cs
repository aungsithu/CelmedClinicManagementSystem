using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;
using Guna.UI2.WinForms;

namespace ClinicManagementSystem.Forms
{
    public class CalendarForm : Form
    {
        private readonly AppointmentDAL _dal = new();
        private readonly ActivityLogDAL _logDAL = new();
        private readonly GoogleEventDAL _googleEventDAL = new();
        private readonly string _currentRole;

        private DateTime _currentMonth = new(DateTime.Now.Year, DateTime.Now.Month, 1);
        private List<Appointment> _appointments = new();
        private List<GoogleCalendarEvent> _googleEvents = new();
        private Panel _calendarGrid = new();
        private DataGridView _dgvDay = new();
        private DataGridView _dgvGoogle = new();
        private Panel _pnlGoogle = new();
        private Label lblMonthYear = new();
        private Label lblSelectedDate = new();
        private DateTime _selectedDate = DateTime.Today;
        private System.Windows.Forms.Timer _syncTimer = new();

        private readonly Color StatusScheduled = Color.FromArgb(33, 150, 243);
        private readonly Color StatusCompleted = Color.FromArgb(76, 175, 80);
        private readonly Color StatusCancelled = Color.FromArgb(244, 67, 54);
        private readonly Color WeekendColor = Color.FromArgb(254, 242, 242);
        private readonly Color TodayColor = Color.FromArgb(219, 234, 254);
        private readonly Color SelectedColor = Color.FromArgb(33, 150, 243);
        private readonly Color HeaderBg = Color.FromArgb(30, 41, 59);

        private Guna2Button btnGoogleConnect = new();
        private Guna2Button btnGoogleSync = new();

        public CalendarForm(string currentRole)
        {
            _currentRole = currentRole;
            this.Text = "📅 Appointment Calendar";
            this.Size = new Size(1400, 720);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Leelawadee UI", 9);
            this.MinimumSize = new Size(1000, 600);
            BuildUI();
            LoadMonth();

            // Auto-sync every 5 minutes if connected
            _syncTimer.Interval = 5 * 60 * 1000; // 5 minutes
            _syncTimer.Tick += async (s, e) =>
            {
                if (!GoogleCalendarService.IsConnected) return;
                try
                {
                    var from = new DateTime(_currentMonth.Year, 1, 1);
                    var to = new DateTime(_currentMonth.Year, 12, 31);
                    var fresh = await GoogleCalendarService.GetEventsAsync(from, to);
                    if (fresh.Count > 0)
                        _googleEventDAL.UpsertEvents(fresh);

                    _googleEvents = fresh
                        .Where(g => g.StartTime.Year == _currentMonth.Year &&
                                    g.StartTime.Month == _currentMonth.Month)
                        .ToList();

                    if (IsHandleCreated)
                        Invoke(() =>
                        {
                            DrawCalendar();
                            LoadDayAppointments(_selectedDate);
                        });
                }
                catch { }
            };
            _syncTimer.Start();
            // Auto-connect on startup if token already saved
            _ = Task.Run(async () =>
            {
                bool ok = await GoogleCalendarService.ConnectAsync();
                if (ok && IsHandleCreated)
                    Invoke(() =>
                    {
                        btnGoogleConnect.Text = "✅  Connected";
                        btnGoogleConnect.FillColor = Color.FromArgb(76, 175, 80);
                        btnGoogleSync.Enabled = true;
                        LoadMonth(); // refresh immediately with live data
                    });
            });
        }
        // ← ADD HERE, between constructor and BuildUI()
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _syncTimer.Stop();
            _syncTimer.Dispose();
            base.OnFormClosed(e);
        }
        private Color GetGoogleColor(string colorId) => colorId switch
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
            _ => Color.FromArgb(100, 116, 139)  // Default → neutral gray (calendar default)
        };

        private void BuildUI()
        {
            // ── LEFT: Calendar ─────────────────────────────
            var leftPanel = new Panel
            {
                Width = 750,
                Dock = DockStyle.Left,
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            var navPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = HeaderBg,
                Padding = new Padding(0)
            };

            var btnPrev = new Guna2Button
            {
                Text = "◀",
                Width = 45,
                Height = 55,
                Dock = DockStyle.Left,
                FillColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.White,
                BorderRadius = 0,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnPrev.Click += (s, e) => { _currentMonth = _currentMonth.AddMonths(-1); LoadMonth(); };

            var btnNext = new Guna2Button
            {
                Text = "▶",
                Width = 45,
                Height = 55,
                Dock = DockStyle.Right,
                FillColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.White,
                BorderRadius = 0,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnNext.Click += (s, e) => { _currentMonth = _currentMonth.AddMonths(1); LoadMonth(); };

            var btnToday = new Guna2Button
            {
                Text = "วันนี้ / Today",
                Width = 120,
                Height = 35,
                Dock = DockStyle.Right,
                FillColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 10, 8, 10)
            };
            btnToday.Click += (s, e) =>
            {
                _currentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                _selectedDate = DateTime.Today;
                LoadMonth();
            };

            lblMonthYear = new Label
            {
                Text = "",
                Font = new Font("Leelawadee UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };

            // Order matters for Dock: add Fill last
            navPanel.Controls.Add(btnNext);
            navPanel.Controls.Add(btnToday);
            navPanel.Controls.Add(btnPrev);
            navPanel.Controls.Add(lblMonthYear);

            // Day headers
            var dayHeaderPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 35,
                BackColor = Color.FromArgb(248, 250, 252)
            };
            string[] dayNames = { "อา/Sun", "จ/Mon", "อ/Tue", "พ/Wed", "พฤ/Thu", "ศ/Fri", "ส/Sat" };
            int dayW = 104;
            for (int i = 0; i < 7; i++)
            {
                dayHeaderPanel.Controls.Add(new Label
                {
                    Text = dayNames[i],
                    Width = dayW,
                    Height = 35,
                    Location = new Point(i * dayW, 0),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Leelawadee UI", 8, FontStyle.Bold),
                    ForeColor = i == 0 || i == 6
                        ? Color.FromArgb(220, 53, 69)
                        : Color.FromArgb(71, 85, 105)
                });
            }

            _calendarGrid = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            leftPanel.Controls.Add(_calendarGrid);
            leftPanel.Controls.Add(dayHeaderPanel);
            leftPanel.Controls.Add(navPanel);

            // ── RIGHT: Day detail ──────────────────────────
            var rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            var rightHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = HeaderBg,
                Padding = new Padding(15, 0, 10, 0)
            };

            lblSelectedDate = new Label
            {
                Text = $"📋 {DateTime.Today:dddd, dd MMMM yyyy}",
                Font = new Font("Leelawadee UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Left,
                Width = 280,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var btnAdd = new Guna2Button
            {
                Text = "+ Add",
                Width = 80,
                Height = 34,
                FillColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Dock = DockStyle.Right,
                Margin = new Padding(0, 10, 0, 10)
            };
            btnAdd.Click += (s, e) =>
            {
                var f = new AppointmentForm(_selectedDate);
                if (f.ShowDialog() == DialogResult.OK) LoadMonth();
            };

            rightHeader.Controls.Add(lblSelectedDate);
            rightHeader.Controls.Add(btnAdd);

            // Legend
            var legendPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 32,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(10, 5, 0, 0)
            };
            int lx = 10;
            foreach (var (label, color) in new[]
            {
                ("Scheduled", StatusScheduled),
                ("Completed", StatusCompleted),
                ("Cancelled", StatusCancelled)
            })
            {
                legendPanel.Controls.Add(new Panel
                {
                    Width = 12,
                    Height = 12,
                    BackColor = color,
                    Location = new Point(lx, 8)
                });
                legendPanel.Controls.Add(new Label
                {
                    Text = label,
                    Location = new Point(lx + 16, 2),
                    AutoSize = true,
                    Font = new Font("Leelawadee UI", 8),
                    ForeColor = Color.FromArgb(71, 85, 105)
                });
                lx += 100;
            }
            // Google legend entry
            legendPanel.Controls.Add(new Panel
            {
                Width = 12,
                Height = 12,
                BackColor = Color.FromArgb(103, 58, 183),
                Location = new Point(lx, 8)
            });
            legendPanel.Controls.Add(new Label
            {
                Text = "Google Calendar",
                Location = new Point(lx + 16, 2),
                AutoSize = true,
                Font = new Font("Leelawadee UI", 8),
                ForeColor = Color.FromArgb(71, 85, 105)
            });

            // ── Action toolbar ─────────────────────────────
            var actionPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = Color.White,
                Padding = new Padding(5, 6, 5, 6)
            };

            var btnComplete = MakeActionBtn("✅  Complete", Color.FromArgb(76, 175, 80));
            var btnCancel = MakeActionBtn("❌  Cancel", Color.FromArgb(244, 67, 54));
            var btnEdit = MakeActionBtn("✏️  Edit", Color.FromArgb(255, 152, 0));
            var btnDelete = MakeActionBtn("🗑️  Delete", Color.FromArgb(100, 116, 139));
            var btnReschedule = MakeActionBtn("📅  Reschedule", Color.FromArgb(103, 58, 183));

            btnComplete.Click += (s, e) => ChangeStatus("Completed");
            btnCancel.Click += (s, e) => CancelAppointment();
            btnEdit.Click += (s, e) => EditAppointment();
            btnDelete.Click += (s, e) => DeleteAppointment();
            btnReschedule.Click += (s, e) => RescheduleAppointment();

            btnGoogleConnect = new Guna2Button
            {
                Text = "🔗 Google",
                Width = 90,
                Height = 34,
                FillColor = Color.FromArgb(52, 168, 83),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 6, 0)
            };
            btnGoogleSync = new Guna2Button
            {
                Text = "🔄 Sync",
                Width = 80,
                Height = 34,
                FillColor = Color.FromArgb(66, 133, 244),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 6, 0)
            };

            btnGoogleSync.Enabled = GoogleCalendarService.IsConnected;
            if (GoogleCalendarService.IsConnected)
            {
                btnGoogleConnect.Text = "✅  Connected";
                btnGoogleConnect.FillColor = Color.FromArgb(76, 175, 80);
            }

            btnGoogleConnect.Click += async (s, e) =>
            {
                bool ok = await GoogleCalendarService.ConnectAsync();
                if (ok)
                {
                    btnGoogleConnect.Text = "✅  Connected";
                    btnGoogleConnect.FillColor = Color.FromArgb(76, 175, 80);
                    btnGoogleSync.Enabled = true;
                    MessageBox.Show(
                        "✅  Connected to Google Calendar!\nClick '🔄 Sync' to sync the whole year.",
                        "Connected!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            btnGoogleSync.Click += async (s, e) => await SyncGoogleCalendar();

            var actionFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.White,
                Padding = new Padding(0)
            };
            actionFlow.Controls.AddRange(new Control[]
            {
                btnEdit, btnComplete, btnCancel, btnReschedule, btnDelete,
                btnGoogleConnect, btnGoogleSync
            });
            actionPanel.Controls.Add(actionFlow);

            // ── App Appointments DGV ──────────────────────
            _dgvDay = new DataGridView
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
                RowTemplate = { Height = 38 }
            };
            _dgvDay.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = Color.FromArgb(71, 85, 105),
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Padding = new Padding(8, 0, 0, 0),
                SelectionBackColor = Color.FromArgb(248, 250, 252),
                SelectionForeColor = Color.FromArgb(71, 85, 105)
            };
            _dgvDay.DefaultCellStyle = new DataGridViewCellStyle
            {
                Padding = new Padding(8, 0, 0, 0),
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Color.FromArgb(30, 64, 175)
            };
            _dgvDay.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (_dgvDay.Rows[e.RowIndex].DataBoundItem is not Appointment appt) return;

                var popup = new Form
                {
                    Text = "📅 Appointment Details",
                    Size = new Size(520, 480),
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
                    BackColor = Color.FromArgb(30, 41, 59)
                };
                header.Controls.Add(new Label
                {
                    Text = "📅  Appointment Details",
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
                        Size = new Size(320, 28),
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
                    cy += 12;
                }

                var statusColor =
                    appt.Status == "Completed" ? Color.FromArgb(76, 175, 80) :
                    appt.Status == "Cancelled" ? Color.FromArgb(244, 67, 54) :
                    Color.FromArgb(33, 150, 243);

                AddRow("🆔  Appt ID", appt.AppointmentID.ToString());
                AddRow("👤  Patient", appt.PatientName);
                AddRow("🩺  Doctor", appt.DoctorName);
                AddDivider();
                AddRow("📅  Date", appt.AppointmentDate.ToString("dddd, dd MMM yyyy"));
                AddRow("🕐  Time", appt.AppointmentDate.ToString("HH:mm"));
                AddRow("📋  Reason", appt.Reason);
                AddRow("✅  Status", appt.Status, statusColor);
                AddDivider();
                AddRow("📝  Notes", appt.Notes);

                // Action buttons
                var btnComplete = new Guna.UI2.WinForms.Guna2Button
                {
                    Text = "✅  Complete",
                    Width = 110,
                    Height = 34,
                    FillColor = Color.FromArgb(76, 175, 80),
                    ForeColor = Color.White,
                    BorderRadius = 6,
                    Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    Location = new Point(0, cy + 10),
                    Enabled = appt.Status != "Completed"
                };
                btnComplete.Click += (_, __) =>
                {
                    _dal.UpdateStatus(appt.AppointmentID, "Completed", "");
                    popup.Close();
                    LoadMonth();
                };

                var btnCancel = new Guna.UI2.WinForms.Guna2Button
                {
                    Text = "❌  Cancel",
                    Width = 100,
                    Height = 34,
                    FillColor = Color.FromArgb(244, 67, 54),
                    ForeColor = Color.White,
                    BorderRadius = 6,
                    Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    Location = new Point(118, cy + 10),
                    Enabled = appt.Status != "Cancelled"
                };
                btnCancel.Click += (_, __) =>
                {
                    _dal.UpdateStatus(appt.AppointmentID, "Cancelled", "");
                    popup.Close();
                    LoadMonth();
                };

                var btnClose = new Guna.UI2.WinForms.Guna2Button
                {
                    Text = "Close",
                    Width = 90,
                    Height = 34,
                    FillColor = Color.FromArgb(100, 116, 139),
                    ForeColor = Color.White,
                    BorderRadius = 6,
                    Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    Location = new Point(226, cy + 10)
                };
                btnClose.Click += (_, __) => popup.Close();

                content.Controls.Add(btnComplete);
                content.Controls.Add(btnCancel);
                content.Controls.Add(btnClose);
                popup.Controls.Add(content);
                popup.Controls.Add(header);
                popup.ShowDialog(this);
            };

            _dgvDay.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (_dgvDay.Rows[e.RowIndex].DataBoundItem is Appointment a)
                {
                    _dgvDay.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                        a.Status == "Completed" ? Color.FromArgb(240, 253, 244) :
                        a.Status == "Cancelled" ? Color.FromArgb(254, 242, 242) :
                        Color.White;
                }
            };

            // Right-click context menu
            var ctxMenu = new ContextMenuStrip { Font = new Font("Leelawadee UI", 9) };
            var menuEdit = new ToolStripMenuItem("✏️  Edit Appointment");
            var menuComplete = new ToolStripMenuItem("✅  Mark as Completed");
            var menuCancel = new ToolStripMenuItem("❌  Cancel Appointment");
            var menuReschedule = new ToolStripMenuItem("📅  Reschedule");
            var menuDelete = new ToolStripMenuItem("🗑️  Delete");
            menuEdit.Click += (s, e) => EditAppointment();
            menuComplete.Click += (s, e) => ChangeStatus("Completed");
            menuCancel.Click += (s, e) => CancelAppointment();
            menuReschedule.Click += (s, e) => RescheduleAppointment();
            menuDelete.Click += (s, e) => DeleteAppointment();
            ctxMenu.Items.AddRange(new ToolStripItem[]
            {
                menuEdit, new ToolStripSeparator(),
                menuComplete, menuCancel, menuReschedule,
                new ToolStripSeparator(), menuDelete
            });
            _dgvDay.ContextMenuStrip = ctxMenu;
            ctxMenu.Opening += (s, e) =>
            {
                bool has = _dgvDay.CurrentRow != null;
                foreach (ToolStripItem item in ctxMenu.Items) item.Enabled = has;
                if (_dgvDay.CurrentRow?.DataBoundItem is Appointment appt)
                {
                    menuComplete.Enabled = appt.Status != "Completed";
                    menuCancel.Enabled = appt.Status != "Cancelled";
                    menuReschedule.Enabled = appt.Status == "Scheduled";
                }
            };

            // ── Google Events panel at bottom ─────────────
            _pnlGoogle = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Visible = true
            };
            var pnlGoogleHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 28,
                BackColor = Color.FromArgb(103, 58, 183)
            };
            pnlGoogleHeader.Controls.Add(new Label
            {
                Text = "🟣  Google Calendar Events",
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            });

            _dgvGoogle = new DataGridView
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
                RowTemplate = { Height = 36 }
            };
            _dgvGoogle.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(237, 231, 246),
                ForeColor = Color.FromArgb(103, 58, 183),
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Padding = new Padding(8, 0, 0, 0),
                SelectionBackColor = Color.FromArgb(237, 231, 246),
                SelectionForeColor = Color.FromArgb(103, 58, 183)
            };
            _dgvGoogle.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (_dgvGoogle.Rows[e.RowIndex].DataBoundItem is GoogleCalendarEvent gEvt)
                {
                    var c = GetGoogleColor(gEvt.ColorId);
                    _dgvGoogle.Rows[e.RowIndex].DefaultCellStyle.BackColor = c;
                    _dgvGoogle.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;
                    _dgvGoogle.Rows[e.RowIndex].DefaultCellStyle.SelectionBackColor =
                        Color.FromArgb(Math.Min(c.R + 30, 255), Math.Min(c.G + 30, 255), Math.Min(c.B + 30, 255));
                    _dgvGoogle.Rows[e.RowIndex].DefaultCellStyle.SelectionForeColor = Color.White;
                }
            };
            _dgvGoogle.AutoGenerateColumns = false;
            _dgvGoogle.Columns.Clear();
            _dgvGoogle.Columns.AddRange(
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "🕐 Time",
                    DataPropertyName = "DisplayTime",
                    Width = 70
                },
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Title / รายการ",
                    DataPropertyName = "Title",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                },
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "End",
                    DataPropertyName = "EndTime",
                    Width = 80,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "HH:mm" }
                },
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Location",
                    DataPropertyName = "Location",
                    Width = 100
                }
            );

            // Double-click to see full event details
            _dgvGoogle.CellDoubleClick += (s, e) =>
                       
            {
                if (e.RowIndex < 0) return;
                if (_dgvGoogle.Rows[e.RowIndex].DataBoundItem is not GoogleCalendarEvent gEvt) return;

                var popup = new Form
                {
                    Text = "Google Calendar Event",
                    Size = new Size(480, 420),
                    StartPosition = FormStartPosition.CenterParent,
                    BackColor = Color.White,
                    FormBorderStyle = FormBorderStyle.FixedSingle,
                    MaximizeBox = false,
                    MinimizeBox = false,
                    Font = new Font("Leelawadee UI", 9)
                };

                // Purple header bar
                var eventColor = GetGoogleColor(gEvt.ColorId);

                // Thin color strip
                var strip = new Panel { Dock = DockStyle.Top, Height = 6, BackColor = eventColor };
                popup.Controls.Add(strip);

                // Content area
                var content = new Panel
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(20, 15, 20, 10)
                };

                // Title
                var lblTitle = new Label
                {
                    Text = gEvt.Title,
                    Font = new Font("Leelawadee UI", 11, FontStyle.Bold),
                    ForeColor = Color.FromArgb(30, 41, 59),
                    Dock = DockStyle.Top,
                    Height = 50,
                    AutoEllipsis = false
                };

                var divider = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 1,
                    BackColor = Color.FromArgb(226, 232, 240),
                    Margin = new Padding(0, 5, 0, 5)
                };

                // Info rows
                var infoPanel = new TableLayoutPanel
                {
                    Dock = DockStyle.Top,
                    Height = 130,
                    ColumnCount = 2,
                    RowCount = 4,
                    BackColor = Color.FromArgb(248, 250, 252),
                    Padding = new Padding(10),
                    CellBorderStyle = TableLayoutPanelCellBorderStyle.None
                };
                infoPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
                infoPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

                void AddRow(int row, string icon, string val)
                {
                    infoPanel.Controls.Add(new Label
                    {
                        Text = icon,
                        Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                        ForeColor = Color.FromArgb(103, 58, 183),
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleLeft
                    }, 0, row);
                    infoPanel.Controls.Add(new Label
                    {
                        Text = val,
                        Font = new Font("Leelawadee UI", 9),
                        ForeColor = Color.FromArgb(30, 41, 59),
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleLeft
                    }, 1, row);
                }

                AddRow(0, "🕐  Start", gEvt.StartTime.ToString("ddd dd MMM yyyy  HH:mm"));
                AddRow(1, "🕑  End", gEvt.EndTime.ToString("ddd dd MMM yyyy  HH:mm"));
                AddRow(2, "📍  Location", string.IsNullOrEmpty(gEvt.Location) ? "—" : gEvt.Location);
                AddRow(3, "🎨  Color ID", gEvt.ColorId == "0" || string.IsNullOrEmpty(gEvt.ColorId) ? "Default" : $"#{gEvt.ColorId}");

                // Notes box
                var notesLabel = new Label
                {
                    Text = "📝  Notes",
                    Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                    ForeColor = Color.FromArgb(103, 58, 183),
                    Dock = DockStyle.Top,
                    Height = 22
                };
                var notesBox = new RichTextBox
                {
                    Text = string.IsNullOrEmpty(gEvt.Notes) ? "(No notes)" : gEvt.Notes,
                    Font = new Font("Leelawadee UI", 9),
                    ForeColor = Color.FromArgb(71, 85, 105),
                    BackColor = Color.FromArgb(248, 250, 252),
                    BorderStyle = BorderStyle.None,
                    ReadOnly = true,
                    Dock = DockStyle.Fill,
                    ScrollBars = RichTextBoxScrollBars.Vertical
                };

                // Close button
                var btnClose = new Guna2Button
                {
                    Text = "Close",
                    Width = 100,
                    Height = 34,
                    FillColor = eventColor,
                    ForeColor = Color.White,
                    BorderRadius = 6,
                    Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                    Dock = DockStyle.Bottom,
                    Cursor = Cursors.Hand
                };
                btnClose.Click += (_, __) => popup.Close();

                content.Controls.Add(notesBox);
                content.Controls.Add(notesLabel);
                content.Controls.Add(infoPanel);
                content.Controls.Add(divider);
                content.Controls.Add(lblTitle);

                popup.Controls.Add(content);
                popup.Controls.Add(btnClose);
                popup.ShowDialog(this);
            };

            // Show event title in header when row selected
            _dgvGoogle.SelectionChanged += (s, e) =>
            {
                if (_dgvGoogle.CurrentRow?.DataBoundItem is GoogleCalendarEvent gEvt)
                    lblSelectedDate.Text =
                        $"📋  {_selectedDate:dddd, dd MMMM yyyy}  |  🟣 {gEvt.Title}";
            };

            _pnlGoogle.Controls.Add(_dgvGoogle);
            _pnlGoogle.Controls.Add(pnlGoogleHeader);

            // Toggle button for manual appointments
            var btnToggleManual = new Guna2Button
            {
                Text = "👁  Show Clinic Appointments",
                Height = 30,
                AutoSize = true,
                FillColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Dock = DockStyle.Top,
                Padding = new Padding(10, 0, 10, 0)
            };

            var pnlManual = new Panel
            {
                Dock = DockStyle.Top,
                Height = 0, // hidden by default
                BackColor = Color.White
            };
            pnlManual.Controls.Add(_dgvDay);
            pnlManual.Controls.Add(actionPanel);

            btnToggleManual.Click += (s, e) =>
            {
                bool showing = pnlManual.Height > 0;
                pnlManual.Height = showing ? 0 : 200;
                btnToggleManual.Text = showing
                    ? "👁  Show Clinic Appointments"
                    : "🙈  Hide Clinic Appointments";
            };

            rightPanel.Controls.Add(_pnlGoogle);
            rightPanel.Controls.Add(pnlManual);
            rightPanel.Controls.Add(btnToggleManual);
            rightPanel.Controls.Add(legendPanel);
            rightPanel.Controls.Add(rightHeader);

            this.Controls.Add(rightPanel);
            this.Controls.Add(leftPanel);
        }

        // ── Action Methods ────────────────────────────────

        private Appointment? GetSelectedAppointment() =>
            _dgvDay.CurrentRow?.DataBoundItem as Appointment;

        private void ChangeStatus(string status)
        {
            var appt = GetSelectedAppointment();
            if (appt == null) { ShowWarning("Please select an appointment first!"); return; }
            if (appt.Status == status) { ShowWarning($"Appointment is already {status}!"); return; }

            if (MessageBox.Show(
                $"Mark appointment for {appt.PatientName} as {status}?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                == DialogResult.Yes)
            {
                _dal.UpdateStatus(appt.AppointmentID, status, "");
                _logDAL.Log("UPDATE", "Appointment",
                    $"Status changed to {status}: {appt.PatientName}");
                if (GoogleCalendarService.IsConnected && !string.IsNullOrEmpty(appt.GoogleEventID))
                {
                    appt.Status = status;
                    _ = Task.Run(async () =>
                        await GoogleCalendarService.UpdateEventAsync(appt.GoogleEventID!, appt));
                }
                LoadMonth();
            }
        }

        private void CancelAppointment()
        {
            var appt = GetSelectedAppointment();
            if (appt == null) { ShowWarning("Please select an appointment first!"); return; }
            if (appt.Status == "Cancelled") { ShowWarning("Already cancelled!"); return; }

            string reason = Microsoft.VisualBasic.Interaction.InputBox(
                $"Cancel appointment for {appt.PatientName}?\n\nReason / เหตุผล:",
                "❌  Cancel Appointment",
                "Patient requested cancellation");
            if (string.IsNullOrWhiteSpace(reason)) return;

            _dal.UpdateStatus(appt.AppointmentID, "Cancelled", reason);
            _logDAL.Log("UPDATE", "Appointment",
                $"Cancelled: {appt.PatientName} — Reason: {reason}");
            if (GoogleCalendarService.IsConnected && !string.IsNullOrEmpty(appt.GoogleEventID))
            {
                appt.Status = "Cancelled";
                _ = Task.Run(async () =>
                    await GoogleCalendarService.UpdateEventAsync(appt.GoogleEventID!, appt));
            }
            LoadMonth();
            MessageBox.Show(
                $"✅  Cancelled!\nPatient: {appt.PatientName}\nReason: {reason}",
                "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void EditAppointment()
        {
            var appt = GetSelectedAppointment();
            if (appt == null) { ShowWarning("Please select an appointment first!"); return; }
            if (appt.Status == "Cancelled") { ShowWarning("Cannot edit a cancelled appointment!"); return; }
            var f = new AppointmentForm(appt);
            if (f.ShowDialog() == DialogResult.OK)
            {
                _logDAL.Log("UPDATE", "Appointment", $"Edited: {appt.PatientName}");
                LoadMonth();
            }
        }

        private void RescheduleAppointment()
        {
            var appt = GetSelectedAppointment();
            if (appt == null) { ShowWarning("Please select an appointment first!"); return; }
            if (appt.Status != "Scheduled") { ShowWarning("Only Scheduled appointments can be rescheduled!"); return; }
            var f = new AppointmentForm(appt);
            if (f.ShowDialog() == DialogResult.OK)
            {
                _logDAL.Log("UPDATE", "Appointment", $"Rescheduled: {appt.PatientName}");
                LoadMonth();
            }
        }

        private void DeleteAppointment()
        {
            if (_currentRole != "Superadmin")
            { ShowWarning("Only Superadmin can delete appointments!"); return; }

            var appt = GetSelectedAppointment();
            if (appt == null) { ShowWarning("Please select an appointment first!"); return; }

            if (MessageBox.Show(
                $"⚠️  Permanently delete appointment for {appt.PatientName}?\nThis cannot be undone!",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                == DialogResult.Yes)
            {
                if (GoogleCalendarService.IsConnected && !string.IsNullOrEmpty(appt.GoogleEventID))
                    _ = Task.Run(async () =>
                        await GoogleCalendarService.DeleteEventAsync(appt.GoogleEventID!));
                _dal.DeleteAppointment(appt.AppointmentID);
                _logDAL.Log("DELETE", "Appointment", $"Deleted: {appt.PatientName}");
                LoadMonth();
            }
        }

        // ── Sync whole year from Google Calendar ──────────
        private async Task SyncGoogleCalendar()
        {
            if (!GoogleCalendarService.IsConnected)
            {
                ShowWarning("Please connect to Google Calendar first!");
                return;
            }
            try
            {
                btnGoogleSync.Enabled = false;
                btnGoogleSync.Text = "⏳ Syncing...";

                // Pull WHOLE YEAR from Google
                var from = new DateTime(_currentMonth.Year, 1, 1);   // Jan 1
                var to = new DateTime(_currentMonth.Year, 12, 31); // Dec 31

                _googleEvents = await GoogleCalendarService.GetEventsAsync(from, to);

                // Save all to DB
                if (_googleEvents.Count > 0)
                    _googleEventDAL.UpsertEvents(_googleEvents);

                // Filter to current month for display
                var monthEvents = _googleEvents
                    .Where(g => g.StartTime.Year == _currentMonth.Year &&
                                g.StartTime.Month == _currentMonth.Month)
                    .ToList();
                _googleEvents = monthEvents;

                DrawCalendar();
                LoadDayAppointments(_selectedDate);

                MessageBox.Show(
                    $"✅  Synced whole year {_currentMonth.Year}!\n" +
                    $"Total events saved: {monthEvents.Count} this month.",
                    "Sync Complete", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sync failed:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGoogleSync.Enabled = true;
                btnGoogleSync.Text = "🔄 Sync";
            }
        }

        private void ShowWarning(string msg) =>
            MessageBox.Show(msg, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private Guna2Button MakeActionBtn(string text, Color color) =>
            new Guna2Button
            {
                Text = text,
                Height = 34,
                AutoSize = true,
                FillColor = color,
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Padding = new Padding(10, 0, 10, 0),
                Margin = new Padding(0, 0, 6, 0)
            };

        // ── Calendar Drawing ──────────────────────────────

        private void LoadMonth()
        {
            _appointments = _dal.GetByMonth(_currentMonth.Year, _currentMonth.Month);
            lblMonthYear.Text = _currentMonth.ToString("MMMM yyyy");

            // Load cached Google events from DB for whole year → filter to current month
            _googleEvents = _googleEventDAL.GetByYear(_currentMonth.Year)
                .Where(g => g.StartTime.Month == _currentMonth.Month)
                .ToList();

            // Show cached data immediately
            DrawCalendar();
            LoadDayAppointments(_selectedDate);

            // Refresh from Google in background if connected
            if (GoogleCalendarService.IsConnected)
            {
                var from = new DateTime(_currentMonth.Year, 1, 1);
                var to = new DateTime(_currentMonth.Year, 12, 31);
                _ = Task.Run(async () =>
                {
                    try
                    {
                        var fresh = await GoogleCalendarService.GetEventsAsync(from, to);
                        if (fresh.Count > 0)
                            _googleEventDAL.UpsertEvents(fresh);

                        // Filter to current month for display
                        var monthFresh = fresh
                            .Where(g => g.StartTime.Year == _currentMonth.Year &&
                                        g.StartTime.Month == _currentMonth.Month)
                            .ToList();
                        _googleEvents = monthFresh;

                        if (IsHandleCreated)
                            Invoke(() =>
                            {
                                DrawCalendar();
                                LoadDayAppointments(_selectedDate);
                            });
                    }
                    catch { }
                });
            }
        }

        private void DrawCalendar()
        {
            _calendarGrid.Controls.Clear();

            int year = _currentMonth.Year;
            int month = _currentMonth.Month;
            int daysInMonth = DateTime.DaysInMonth(year, month);
            int firstDayOfWeek = (int)new DateTime(year, month, 1).DayOfWeek;

            int cellW = 104, cellH = 95;
            int row = 0, col = firstDayOfWeek;

            for (int day = 1; day <= daysInMonth; day++)
            {
                var date = new DateTime(year, month, day);
                bool isToday = date == DateTime.Today;
                bool isSelected = date == _selectedDate;
                bool isWeekend = date.DayOfWeek == DayOfWeek.Sunday ||
                                 date.DayOfWeek == DayOfWeek.Saturday;

                var dayAppts = _appointments.Where(a => a.AppointmentDate.Date == date).ToList();
                var dayGoogle = _googleEvents.Where(g => g.StartTime.Date == date).ToList();

                var cell = new Panel
                {
                    Width = cellW - 2,
                    Height = cellH - 2,
                    Location = new Point(col * cellW + 1, row * cellH + 1),
                    BackColor = isSelected ? Color.FromArgb(239, 246, 255) :
                                isToday ? TodayColor :
                                isWeekend ? WeekendColor :
                                Color.White,
                    Cursor = Cursors.Hand,
                    Tag = date
                };

                cell.Paint += (s, e) =>
                {
                    var p = (Panel)s!;
                    var borderColor = isSelected ? SelectedColor :
                                      isToday ? Color.FromArgb(147, 197, 253) :
                                      Color.FromArgb(226, 232, 240);
                    using var pen = new Pen(borderColor, isSelected || isToday ? 2 : 1);
                    e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
                };

                cell.Controls.Add(new Label
                {
                    Text = day.ToString(),
                    Font = isToday
                        ? new Font("Segoe UI", 11, FontStyle.Bold)
                        : new Font("Segoe UI", 10),
                    ForeColor = isSelected ? SelectedColor :
                                isToday ? Color.FromArgb(30, 64, 175) :
                                isWeekend ? Color.FromArgb(220, 53, 69) :
                                Color.FromArgb(30, 41, 59),
                    Location = new Point(6, 4),
                    AutoSize = true
                });

                int dotY = 28;

                // App appointment chips
                foreach (var appt in dayAppts.Take(3))
                {
                    var apptColor = appt.Status == "Completed" ? StatusCompleted :
                                    appt.Status == "Cancelled" ? StatusCancelled :
                                    StatusScheduled;
                    cell.Controls.Add(new Label
                    {
                        Text = $"  {appt.AppointmentDate:HH:mm} {appt.PatientName}",
                        Location = new Point(4, dotY),
                        Width = cellW - 12,
                        Height = 18,
                        Font = new Font("Leelawadee UI", 7),
                        ForeColor = Color.White,
                        BackColor = apptColor,
                        TextAlign = ContentAlignment.MiddleLeft,
                        Tag = appt
                    });
                    dotY += 20;
                }
                if (dayAppts.Count > 3)
                    cell.Controls.Add(new Label
                    {
                        Text = $"+{dayAppts.Count - 3} more",
                        Location = new Point(4, dotY),
                        AutoSize = true,
                        Font = new Font("Leelawadee UI", 7),
                        ForeColor = Color.FromArgb(100, 116, 139)
                    });

                // Google Calendar event chips (purple)
                foreach (var gEvt in dayGoogle.Take(2))
                {
                    var gColor = GetGoogleColor(gEvt.ColorId);
                    cell.Controls.Add(new Label
                    {
                        Text = $"  {gEvt.DisplayTime} {gEvt.Title}",
                        Location = new Point(4, dotY),
                        Width = cellW - 12,
                        Height = 18,
                        Font = new Font("Leelawadee UI", 7),
                        ForeColor = Color.White,
                        BackColor = gColor,
                        TextAlign = ContentAlignment.MiddleLeft,
                        Tag = gEvt
                    });
                    dotY += 20;
                }
                if (dayGoogle.Count > 2)
                    cell.Controls.Add(new Label
                    {
                        Text = $"+{dayGoogle.Count - 2} Google",
                        Location = new Point(4, dotY),
                        AutoSize = true,
                        Font = new Font("Leelawadee UI", 7),
                        ForeColor = Color.FromArgb(103, 58, 183)
                    });

                void CellClick(object? s, EventArgs e)
                {
                    _selectedDate = date;
                    LoadMonth();
                }
                cell.Click += CellClick;
                foreach (Control c in cell.Controls)
                    c.Click += CellClick;

                _calendarGrid.Controls.Add(cell);
                col++;
                if (col > 6) { col = 0; row++; }
            }
        }

        private void LoadDayAppointments(DateTime date)
        {
            lblSelectedDate.Text = $"📋  {date:dddd, dd MMMM yyyy}";
            _dgvDay.DataSource = _appointments
                .Where(a => a.AppointmentDate.Date == date.Date).ToList();

            if (_dgvGoogle != null)
            {
                var dayGoogleEvents = _googleEvents
                    .Where(g => g.StartTime.Date == date.Date).ToList();
                _dgvGoogle.DataSource = dayGoogleEvents;
                _pnlGoogle.Visible = true;
            }
        }
    }
}