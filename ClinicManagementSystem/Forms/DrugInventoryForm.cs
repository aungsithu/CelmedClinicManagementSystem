using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Models;
using Guna.UI2.WinForms;

namespace ClinicManagementSystem.Forms
{
    public class DrugInventoryForm : Form
    {
        private readonly DrugDAL _dal = new();
        private readonly ActivityLogDAL _log = new();

        private DataGridView dgvDrugs = new();
        private DataGridView dgvBatches = new();
        private DataGridView dgvMovements = new();
        private TextBox txtSearch = new();
        private ComboBox cboFilter = new();
        private Label lblLowStock = new();
        private Label lblExpiring = new();

        public DrugInventoryForm()
        {
            this.Text = "💊 Drug Inventory / คลังยา";
            this.Size = new Size(1200, 750);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Leelawadee UI", 9);
            this.WindowState = FormWindowState.Maximized;
            BuildUI();
            LoadData();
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
                Text = "💊  Drug Inventory / คลังยา",
                ForeColor = Color.White,
                Font = new Font("Leelawadee UI", 13, FontStyle.Bold),
                Dock = DockStyle.Left,
                Width = 350,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0)
            });

            // Alert counts
            var alertPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 450,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.FromArgb(30, 41, 59),
                Padding = new Padding(0, 12, 15, 0)
            };

            lblLowStock = new Label
            {
                Text = "⚠️ Low Stock: 0",
                ForeColor = Color.FromArgb(255, 193, 7),
                Font = new Font("Leelawadee UI", 10, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 0, 20, 0)
            };
            lblExpiring = new Label
            {
                Text = "🔴 Expiring: 0",
                ForeColor = Color.FromArgb(255, 107, 107),
                Font = new Font("Leelawadee UI", 10, FontStyle.Bold),
                AutoSize = true
            };
            alertPanel.Controls.AddRange(new Control[] { lblLowStock, lblExpiring });
            header.Controls.Add(alertPanel);

            // ── TABS ────────────────────────────────────
            var tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Leelawadee UI", 10)
            };

            var tabDrugs = new TabPage("💊  Drug List / รายการยา");
            var tabBatches = new TabPage("📦  Batches & Expiry / Batch และวันหมดอายุ");
            var tabMovements = new TabPage("📋  Stock Movements / การเคลื่อนไหวสต็อก");

            tabDrugs.Controls.Add(BuildDrugsTab());
            tabBatches.Controls.Add(BuildBatchesTab());
            tabMovements.Controls.Add(BuildMovementsTab());

            tabs.TabPages.AddRange(new[] { tabDrugs, tabBatches, tabMovements });

            this.Controls.Add(tabs);
            this.Controls.Add(header);
        }

        // ── DRUGS TAB ────────────────────────────────────
        private Panel BuildDrugsTab()
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var toolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.White
            };

            txtSearch = new TextBox
            {
                Width = 220,
                Height = 32,
                Font = new Font("Leelawadee UI", 9),
                PlaceholderText = "🔍 Search drug...",
                Margin = new Padding(0, 2, 8, 0)
            };
            txtSearch.TextChanged += (s, e) => LoadDrugs();

            cboFilter = new ComboBox
            {
                Width = 130,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Leelawadee UI", 9),
                Margin = new Padding(0, 2, 8, 0)
            };
            cboFilter.Items.AddRange(new[] { "All", "LowStock", "OutOfStock" });
            cboFilter.SelectedIndex = 0;
            cboFilter.SelectedIndexChanged += (s, e) => LoadDrugs();

            var btnAdd = MakeBtn("➕  Add Drug", Color.FromArgb(33, 150, 243));
            var btnEdit = MakeBtn("✏️  Edit", Color.FromArgb(255, 152, 0));
            var btnDelete = MakeBtn("🗑️  Delete", Color.FromArgb(244, 67, 54));
            var btnStockIn = MakeBtn("📦  Stock In", Color.FromArgb(76, 175, 80));
            var btnAdjust = MakeBtn("⚖️  Adjust", Color.FromArgb(103, 58, 183));

            btnAdd.Click += (s, e) =>
            {
                var f = new DrugForm();
                if (f.ShowDialog() == DialogResult.OK)
                { _log.Log("CREATE", "Drug", "Added new drug"); LoadData(); }
            };
            btnEdit.Click += (s, e) =>
            {
                if (dgvDrugs.CurrentRow?.DataBoundItem is Drug d)
                {
                    var f = new DrugForm(d);
                    if (f.ShowDialog() == DialogResult.OK)
                    { _log.Log("UPDATE", "Drug", $"Updated drug: {d.DrugName}"); LoadData(); }
                }
            };
            btnDelete.Click += (s, e) =>
            {
                if (dgvDrugs.CurrentRow?.DataBoundItem is Drug d)
                    if (MessageBox.Show($"Delete {d.DrugName}?", "Confirm",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        _dal.DeleteDrug(d.DrugID); _log.Log("DELETE", "Drug",
                        $"Deleted drug: {d.DrugName}"); LoadData();
                    }
            };
            btnStockIn.Click += (s, e) =>
            {
                if (dgvDrugs.CurrentRow?.DataBoundItem is Drug d)
                {
                    var f = new StockInForm(d);
                    if (f.ShowDialog() == DialogResult.OK)
                    { _log.Log("CREATE", "Drug", $"Stock in for: {d.DrugName}"); LoadData(); }
                }
                else
                    MessageBox.Show("Please select a drug first!",
                        "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };
            btnAdjust.Click += (s, e) =>
            {
                if (dgvDrugs.CurrentRow?.DataBoundItem is Drug d)
                {
                    string input = Microsoft.VisualBasic.Interaction.InputBox(
                        $"Current Stock: {d.CurrentStock}\nEnter new stock quantity:",
                        "⚖️ Adjust Stock", d.CurrentStock.ToString());
                    if (int.TryParse(input, out int newQty) && newQty >= 0)
                    {
                        _dal.AdjustStock(d.DrugID, newQty, "Manual adjustment");
                        _log.Log("UPDATE", "Drug",
                            $"Adjusted stock for {d.DrugName}: {d.CurrentStock} → {newQty}");
                        LoadData();
                    }
                }
            };

            flow.Controls.AddRange(new Control[] {
                txtSearch, cboFilter, btnAdd, btnEdit,
                btnDelete, btnStockIn, btnAdjust });
            toolbar.Controls.Add(flow);

            dgvDrugs = MakeGrid();
            dgvDrugs.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgvDrugs.Rows[e.RowIndex].DataBoundItem is Drug d)
                {
                    var color =
                        d.CurrentStock <= 0 ? Color.FromArgb(255, 235, 238) :
                        d.CurrentStock <= d.MinStock ? Color.FromArgb(255, 248, 225) :
                        Color.White;
                    dgvDrugs.Rows[e.RowIndex].DefaultCellStyle.BackColor = color;
                }
            };

            panel.Controls.Add(dgvDrugs);
            panel.Controls.Add(toolbar);
            return panel;
        }

        // ── BATCHES TAB ──────────────────────────────────
        private Panel BuildBatchesTab()
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var toolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.White
            };

            var btnAll = MakeBtn("📋  All Batches", Color.FromArgb(33, 150, 243));
            var btnExpiring = MakeBtn("⚠️  Expiring (90d)", Color.FromArgb(255, 152, 0));
            var btnExpired = MakeBtn("🔴  Expired", Color.FromArgb(244, 67, 54));

            btnAll.Click += (s, e) => dgvBatches.DataSource = _dal.GetBatches();
            btnExpiring.Click += (s, e) => dgvBatches.DataSource = _dal.GetExpiringBatches(90);
            btnExpired.Click += (s, e) => dgvBatches.DataSource = _dal.GetExpiringBatches(0);

            flow.Controls.AddRange(new Control[] { btnAll, btnExpiring, btnExpired });
            toolbar.Controls.Add(flow);

            dgvBatches = MakeGrid();
            dgvBatches.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgvBatches.Rows[e.RowIndex].DataBoundItem is DrugBatch b)
                {
                    var color =
                        b.ExpiryDate < DateTime.Today ? Color.FromArgb(255, 205, 210) :
                        b.ExpiryDate < DateTime.Today.AddDays(90) ? Color.FromArgb(255, 248, 225) :
                        Color.White;
                    dgvBatches.Rows[e.RowIndex].DefaultCellStyle.BackColor = color;
                }
            };

            panel.Controls.Add(dgvBatches);
            panel.Controls.Add(toolbar);
            return panel;
        }

        // ── MOVEMENTS TAB ─────────────────────────────────
        private Panel BuildMovementsTab()
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            dgvMovements = MakeGrid();
            dgvMovements.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgvMovements.Rows[e.RowIndex].DataBoundItem
                    is DrugStockMovement m)
                {
                    var color =
                        m.MovementType == "IN" ? Color.FromArgb(232, 245, 233) :
                        m.MovementType == "OUT" ? Color.FromArgb(255, 235, 238) :
                        Color.FromArgb(255, 248, 225);
                    dgvMovements.Rows[e.RowIndex].DefaultCellStyle.BackColor = color;
                }
            };

            panel.Controls.Add(dgvMovements);
            return panel;
        }

        private void LoadData()
        {
            LoadDrugs();
            dgvBatches.DataSource = _dal.GetBatches();
            dgvMovements.DataSource = _dal.GetMovements();
            lblLowStock.Text = $"⚠️ Low Stock: {_dal.GetLowStockCount()}";
            lblExpiring.Text = $"🔴 Expiring: {_dal.GetExpiringCount()}";
        }

        private void LoadDrugs()
        {
            dgvDrugs.DataSource = _dal.GetAllDrugs(
                txtSearch.Text,
                cboFilter.SelectedItem?.ToString() ?? "All");
        }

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