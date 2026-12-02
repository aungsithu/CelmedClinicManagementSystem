using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Models;
using Guna.UI2.WinForms;

namespace ClinicManagementSystem.Forms
{
    public class ActivityLogForm : Form
    {
        private readonly ActivityLogDAL _dal = new();
        private DataGridView dgv = new();
        private TextBox txtSearch = new();
        private ComboBox cboModule = new();
        private ComboBox cboAction = new();
        private DateTimePicker dtpFrom = new();
        private DateTimePicker dtpTo = new();
        private Label lblCount = new();

        public ActivityLogForm()
        {
            this.Text = "📋 Activity Logs";
            this.Size = new Size(1100, 680);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Leelawadee UI", 9);
            BuildUI();
            LoadLogs();
        }

        private void BuildUI()
        {
            // ── HEADER ──────────────────────────────────
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = Color.FromArgb(30, 41, 59)
            };
            header.Controls.Add(new Label
            {
                Text = "📋  Activity Logs / บันทึกกิจกรรม",
                ForeColor = Color.White,
                Font = new Font("Leelawadee UI", 13, FontStyle.Bold),
                Dock = DockStyle.Left,
                Width = 400,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0)
            });

            lblCount = new Label
            {
                Text = "",
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Leelawadee UI", 9),
                Dock = DockStyle.Right,
                Width = 200,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 15, 0)
            };
            header.Controls.Add(lblCount);

            // ── FILTER BAR ───────────────────────────────
            var filterPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.White,
                Padding = new Padding(10, 8, 10, 8)
            };
            filterPanel.Paint += (s, e) =>
            {
                if (s is Panel p)
                    e.Graphics.DrawRectangle(new Pen(Color.FromArgb(226, 232, 240)),
                        0, 0, p.Width - 1, p.Height - 1);
            };

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.White
            };

            // Search
            txtSearch = new TextBox
            {
                Width = 200,
                Height = 32,
                Font = new Font("Leelawadee UI", 9),
                PlaceholderText = "🔍 Search...",
                Margin = new Padding(0, 2, 8, 0)
            };
            txtSearch.TextChanged += (s, e) => LoadLogs();

            // Module filter
            cboModule = new ComboBox
            {
                Width = 130,
                Height = 32,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Leelawadee UI", 9),
                Margin = new Padding(0, 2, 8, 0)
            };
            cboModule.Items.AddRange(new[] {
                "All", "Patient", "Doctor", "Appointment",
                "Billing", "Prescription", "User", "System" });
            cboModule.SelectedIndex = 0;
            cboModule.SelectedIndexChanged += (s, e) => LoadLogs();

            // Action filter
            cboAction = new ComboBox
            {
                Width = 120,
                Height = 32,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Leelawadee UI", 9),
                Margin = new Padding(0, 2, 8, 0)
            };
            cboAction.Items.AddRange(new[] {
                "All", "LOGIN", "LOGOUT", "CREATE", "UPDATE", "DELETE", "PRINT", "EXPORT" });
            cboAction.SelectedIndex = 0;
            cboAction.SelectedIndexChanged += (s, e) => LoadLogs();

            // Date from
            flow.Controls.Add(new Label
            {
                Text = "From:",
                AutoSize = true,
                Margin = new Padding(0, 8, 4, 0),
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(71, 85, 105)
            });
            dtpFrom = new DateTimePicker
            {
                Width = 120,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddDays(-30),
                Margin = new Padding(0, 2, 8, 0),
                Font = new Font("Leelawadee UI", 9)
            };
            dtpFrom.ValueChanged += (s, e) => LoadLogs();

            flow.Controls.Add(new Label
            {
                Text = "To:",
                AutoSize = true,
                Margin = new Padding(0, 8, 4, 0),
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(71, 85, 105)
            });
            dtpTo = new DateTimePicker
            {
                Width = 120,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today,
                Margin = new Padding(0, 2, 8, 0),
                Font = new Font("Leelawadee UI", 9)
            };
            dtpTo.ValueChanged += (s, e) => LoadLogs();

            // Clear old logs button
            var btnClear = new Guna2Button
            {
                Text = "🗑️ Clear Old (90d)",
                Height = 34,
                AutoSize = true,
                FillColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 2, 0, 0)
            };
            btnClear.Click += (s, e) =>
            {
                if (MessageBox.Show(
                    "Delete logs older than 90 days?",
                    "Confirm", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    _dal.ClearOldLogs(90);
                    LoadLogs();
                    MessageBox.Show("Old logs cleared!", "Done",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            flow.Controls.AddRange(new Control[]
            {
                txtSearch, cboModule, cboAction,
                dtpFrom, dtpTo, btnClear
            });
            filterPanel.Controls.Add(flow);

            // ── GRID ─────────────────────────────────────
            dgv = new DataGridView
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
                RowTemplate = { Height = 36 },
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

            // Color rows by action
            dgv.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgv.Rows[e.RowIndex].DataBoundItem is ActivityLog log)
                {
                    var color = log.Action switch
                    {
                        "LOGIN" => Color.FromArgb(240, 253, 244),
                        "LOGOUT" => Color.FromArgb(248, 250, 252),
                        "CREATE" => Color.FromArgb(239, 246, 255),
                        "DELETE" => Color.FromArgb(254, 242, 242),
                        "UPDATE" => Color.FromArgb(255, 251, 235),
                        "PRINT" => Color.FromArgb(245, 243, 255),
                        _ => Color.White
                    };
                    dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = color;
                }
            };

            this.Controls.Add(dgv);
            this.Controls.Add(filterPanel);
            this.Controls.Add(header);
        }

        private void LoadLogs()
        {
            var logs = _dal.GetLogs(
                search: txtSearch.Text,
                module: cboModule.SelectedItem?.ToString() ?? "All",
                action: cboAction.SelectedItem?.ToString() ?? "All",
                from: dtpFrom.Value.Date,
                to: dtpTo.Value.Date
            );
            dgv.DataSource = logs;
            lblCount.Text = $"Total: {logs.Count} records";
        }
    }
}