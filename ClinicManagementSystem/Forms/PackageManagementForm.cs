using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Models;
using Guna.UI2.WinForms;

namespace ClinicManagementSystem.Forms
{
    public class PackageManagementForm : Form
    {
        private readonly PackageDAL _dal = new();
        private readonly ActivityLogDAL _log = new();

        private DataGridView dgvTreatments = new();
        private DataGridView dgvPackages = new();
        private DataGridView dgvPatientPackages = new();
        private DataGridView dgvUsageHistory = new();

        public PackageManagementForm()
        {
            this.Text = "📦 Treatment Packages / คอร์สการรักษา";
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Leelawadee UI", 9);
            this.WindowState = FormWindowState.Maximized;
            BuildUI();
            LoadData();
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
                Text = "📦  Treatment Packages / คอร์สการรักษา",
                ForeColor = Color.White,
                Font = new Font("Leelawadee UI", 13, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            });

            var tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Leelawadee UI", 10)
            };

            var tabTreatments = new TabPage("🏥  Treatments / หัตถการ");
            var tabPackages = new TabPage("📦  Packages / แพ็คเกจ");
            var tabSold = new TabPage("👤  Patient Packages / คอร์สลูกค้า");

            tabTreatments.Controls.Add(BuildTreatmentsTab());
            tabPackages.Controls.Add(BuildPackagesTab());
            tabSold.Controls.Add(BuildPatientPackagesTab());

            tabs.TabPages.AddRange(new[] { tabTreatments, tabPackages, tabSold });

            this.Controls.Add(tabs);
            this.Controls.Add(header);
        }

        // ── TREATMENTS TAB ────────────────────────────────
        private Panel BuildTreatmentsTab()
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var toolbar = MakeToolbar();
            var flow = MakeFlow();

            var btnAdd = MakeBtn("➕  Add Treatment", Color.FromArgb(33, 150, 243));
            var btnEdit = MakeBtn("✏️  Edit", Color.FromArgb(255, 152, 0));
            var btnDelete = MakeBtn("🗑️  Delete", Color.FromArgb(244, 67, 54));

            btnAdd.Click += (s, e) =>
            {
                var f = new TreatmentForm();
                if (f.ShowDialog() == DialogResult.OK) LoadData();
            };
            btnEdit.Click += (s, e) =>
            {
                if (dgvTreatments.CurrentRow?.DataBoundItem is Treatment t)
                {
                    var f = new TreatmentForm(t);
                    if (f.ShowDialog() == DialogResult.OK) LoadData();
                }
            };
            btnDelete.Click += (s, e) =>
            {
                if (dgvTreatments.CurrentRow?.DataBoundItem is Treatment t)
                    if (MessageBox.Show($"Delete {t.TreatmentName}?", "Confirm",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    { _dal.DeleteTreatment(t.TreatmentID); LoadData(); }
            };

            flow.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete });
            toolbar.Controls.Add(flow);
            dgvTreatments = MakeGrid();
            panel.Controls.Add(dgvTreatments);
            panel.Controls.Add(toolbar);
            return panel;
        }

        // ── PACKAGES TAB ──────────────────────────────────
        private Panel BuildPackagesTab()
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var toolbar = MakeToolbar();
            var flow = MakeFlow();

            var btnAdd = MakeBtn("➕  Add Package", Color.FromArgb(103, 58, 183));
            var btnEdit = MakeBtn("✏️  Edit", Color.FromArgb(255, 152, 0));
            var btnDelete = MakeBtn("🗑️  Delete", Color.FromArgb(244, 67, 54));

            btnAdd.Click += (s, e) =>
            {
                var f = new PackageForm();
                if (f.ShowDialog() == DialogResult.OK) LoadData();
            };
            btnEdit.Click += (s, e) =>
            {
                if (dgvPackages.CurrentRow?.DataBoundItem is Package p)
                {
                    var f = new PackageForm(p);
                    if (f.ShowDialog() == DialogResult.OK) LoadData();
                }
            };
            btnDelete.Click += (s, e) =>
            {
                if (dgvPackages.CurrentRow?.DataBoundItem is Package p)
                    if (MessageBox.Show($"Delete {p.PackageName}?", "Confirm",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    { _dal.DeletePackage(p.PackageID); LoadData(); }
            };

            flow.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete });
            toolbar.Controls.Add(flow);
            dgvPackages = MakeGrid();
            panel.Controls.Add(dgvPackages);
            panel.Controls.Add(toolbar);
            return panel;
        }

        // ── PATIENT PACKAGES TAB ──────────────────────────
        private Panel BuildPatientPackagesTab()
        {
            var splitContainer = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 350,
                BackColor = Color.FromArgb(241, 245, 249)
            };

            // Top: Patient packages list
            var topPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var toolbar = MakeToolbar();
            var flow = MakeFlow();

            var cboStatus = new ComboBox
            {
                Width = 120,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Leelawadee UI", 9),
                Margin = new Padding(0, 2, 8, 0)
            };
            cboStatus.Items.AddRange(new[] { "All", "Active", "Completed", "Expired" });
            cboStatus.SelectedIndex = 0;
            cboStatus.SelectedIndexChanged += (s, e) =>
                dgvPatientPackages.DataSource =
                    _dal.GetPatientPackages(0, cboStatus.SelectedItem?.ToString() ?? "All");

            var btnUse = MakeBtn("✂️  Use Session", Color.FromArgb(33, 150, 243));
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
                    var f = new UseSessionForm(pp);
                    if (f.ShowDialog() == DialogResult.OK)
                    {
                        _log.Log("UPDATE", "Package",
                            $"Used session for {pp.PatientName}: {pp.PackageName}");
                        LoadData();
                    }
                }
            };

            flow.Controls.Add(new Label
            {
                Text = "Status:",
                AutoSize = true,
                Margin = new Padding(0, 8, 4, 0),
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(71, 85, 105)
            });
            flow.Controls.Add(cboStatus);
            flow.Controls.Add(btnUse);
            toolbar.Controls.Add(flow);

            dgvPatientPackages = MakeGrid();
            dgvPatientPackages.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgvPatientPackages.Rows[e.RowIndex].DataBoundItem
                    is PatientPackage pp)
                {
                    var color =
                        pp.Status == "Completed" ? Color.FromArgb(232, 245, 233) :
                        pp.Status == "Expired" ? Color.FromArgb(255, 235, 238) :
                        pp.RemainingSessions <= 2 ? Color.FromArgb(255, 248, 225) :
                        Color.White;
                    dgvPatientPackages.Rows[e.RowIndex].DefaultCellStyle.BackColor = color;
                }
            };
            dgvPatientPackages.SelectionChanged += (s, e) =>
            {
                if (dgvPatientPackages.CurrentRow?.DataBoundItem is PatientPackage pp)
                    dgvUsageHistory.DataSource = _dal.GetUsageHistory(pp.PatientPackageID);
            };

            topPanel.Controls.Add(dgvPatientPackages);
            topPanel.Controls.Add(toolbar);

            // Bottom: Usage history
            var bottomPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            bottomPanel.Controls.Add(new Label
            {
                Text = "📋  Session Usage History / ประวัติการใช้คอร์ส",
                Font = new Font("Leelawadee UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Dock = DockStyle.Top,
                Height = 30,
                Padding = new Padding(10, 5, 0, 0)
            });
            dgvUsageHistory = MakeGrid();
            bottomPanel.Controls.Add(dgvUsageHistory);

            splitContainer.Panel1.Controls.Add(topPanel);
            splitContainer.Panel2.Controls.Add(bottomPanel);

            return new Panel
            {
                Dock = DockStyle.Fill,
                Controls = { splitContainer }
            };
        }

        private void LoadData()
        {
            dgvTreatments.DataSource = _dal.GetAllTreatments();
            dgvPackages.DataSource = _dal.GetAllPackages();
            dgvPatientPackages.DataSource = _dal.GetPatientPackages();
        }

        // ── HELPERS ───────────────────────────────────────
        private Panel MakeToolbar()
        {
            var t = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.White,
                Padding = new Padding(10)
            };
            return t;
        }

        private FlowLayoutPanel MakeFlow() => new()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.White
        };

        private Guna2Button MakeBtn(string text, Color color) => new()
        {
            Text = text,
            Height = 36,
            AutoSize = true,
            FillColor = color,
            ForeColor = Color.White,
            BorderRadius = 6,
            Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Padding = new Padding(10, 0, 10, 0),
            Margin = new Padding(0, 2, 8, 0)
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
                RowTemplate = { Height = 38 },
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