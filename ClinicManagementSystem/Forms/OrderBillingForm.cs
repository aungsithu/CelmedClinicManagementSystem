using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Models;
using ClinicManagementSystem.Database;
using Guna.UI2.WinForms;

namespace ClinicManagementSystem.Forms
{
    public class OrderBillingForm : Form
    {
        private readonly Patient _patient;
        private readonly string _currentRole;
        private readonly OrderSessionDAL _sessionDAL = new();
        private readonly DrugDAL _drugDAL = new();
        private readonly LabOrderDAL _labDAL = new();
        private readonly PackageDAL _pkgDAL = new();
        private readonly BillingDAL _billingDAL = new();
        private readonly PrescriptionDAL _prescDAL = new();
        private readonly DoctorDAL _doctorDAL = new();
        private readonly ActivityLogDAL _logDAL = new();

        private OrderSession? _session;
        private List<OrderItem> _items = new();

        // Grid
        private DataGridView dgvItems = new();

        // Summary labels
        private Label lblDrugTotal = new();
        private Label lblLabTotal = new();
        private Label lblPkgTotal = new();
        private Label lblDiscount = new();
        private Label lblGrandTotal = new();
        private Label lblNetTotal = new();

        // Discount input
        private Guna2TextBox txtDiscountTotal = new();
        private ComboBox cboDoctor = new();

        private readonly Color HeaderBg = Color.FromArgb(30, 41, 59);
        private readonly Color PrimaryColor = Color.FromArgb(33, 150, 243);
        private readonly Color SuccessColor = Color.FromArgb(76, 175, 80);
        private readonly Color WarningColor = Color.FromArgb(255, 152, 0);
        private readonly Color DangerColor = Color.FromArgb(244, 67, 54);
        private readonly Color PurpleColor = Color.FromArgb(103, 58, 183);

        public OrderBillingForm(Patient patient, string currentRole)
        {
            _patient = patient;
            _currentRole = currentRole;

            this.Text = $"📋 Orders & Billing — {patient.FullName}";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Leelawadee UI", 9);
            this.MinimumSize = new Size(900, 600);

            // Get or create open session
            _session = _sessionDAL.GetOpenSession(patient.PatientID);

            BuildUI();
            LoadItems();
        }

        private void BuildUI()
        {
            // ── Header ────────────────────────────────────
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = HeaderBg,
                Padding = new Padding(15, 8, 15, 8)
            };
            header.Controls.Add(new Label
            {
                Text = $"📋  Orders & Billing — {_patient.FullName}  (ID: #{_patient.PatientID})",
                Font = new Font("Leelawadee UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Left,
                Width = 600,
                TextAlign = ContentAlignment.MiddleLeft
            });

            // Session info
            var lblSession = new Label
            {
                Text = _session != null
                    ? $"📌 Visit: {_session.SessionDate:dd MMM yyyy HH:mm} (Open)"
                    : "📌 New Visit",
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(148, 163, 184),
                Dock = DockStyle.Right,
                Width = 250,
                TextAlign = ContentAlignment.MiddleRight
            };
            header.Controls.Add(lblSession);

            // ── Doctor selector ───────────────────────────
            var doctorBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 42,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(10, 5, 10, 5)
            };
            doctorBar.Controls.Add(new Label
            {
                Text = "🩺  แพทย์ / Doctor:",
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(10, 10),
                AutoSize = true
            });
            cboDoctor = new ComboBox
            {
                Location = new Point(140, 6),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Leelawadee UI", 9)
            };
            var doctors = _doctorDAL.GetAllDoctors();
            cboDoctor.DataSource = doctors;
            cboDoctor.DisplayMember = "FullName";
            cboDoctor.ValueMember = "DoctorID";
            doctorBar.Controls.Add(cboDoctor);

            // New session button
            var btnNewSession = new Guna2Button
            {
                Text = "➕  New Visit",
                Width = 100,
                Height = 28,
                FillColor = PrimaryColor,
                ForeColor = Color.White,
                BorderRadius = 5,
                Font = new Font("Leelawadee UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(400, 7)
            };
            btnNewSession.Click += (s, e) =>
            {
                if (MessageBox.Show(
                    "Start a new visit? Current open items will be saved.",
                    "New Visit", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int docID = (int)(cboDoctor.SelectedValue ?? 0);
                    _session = null;
                    int sid = _sessionDAL.CreateSession(
                        _patient.PatientID, docID, _currentRole);
                    _session = _sessionDAL.GetOpenSession(_patient.PatientID);
                    LoadItems();
                }
            };
            doctorBar.Controls.Add(btnNewSession);

            // ── Add item toolbar ──────────────────────────
            var addBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 48,
                BackColor = Color.White,
                Padding = new Padding(8, 6, 8, 6)
            };
            var addFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.White
            };

            var btnAddDrug = MakeBtn("💊  Add Drug", PrimaryColor);
            var btnAddLab = MakeBtn("🧪  Add Lab Test", Color.FromArgb(2, 136, 209));
            var btnAddPkg = MakeBtn("📦  Add Package", PurpleColor);
            var btnAddTx = MakeBtn("🏥  Add Treatment", Color.FromArgb(0, 150, 136));
            var btnRemove = MakeBtn("🗑️  Remove Item", DangerColor);

            btnAddDrug.Click += BtnAddDrug_Click;
            btnAddLab.Click += BtnAddLab_Click;
            btnAddPkg.Click += BtnAddPkg_Click;
            btnAddTx.Click += BtnAddTx_Click;
            btnRemove.Click += (s, e) =>
            {
                if (dgvItems.CurrentRow?.DataBoundItem is OrderItem item)
                {
                    _sessionDAL.RemoveItem(item.ItemID);
                    LoadItems();
                }
                else MessageBox.Show("Please select an item!",
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };

            addFlow.Controls.AddRange(new Control[]
                { btnAddDrug, btnAddLab, btnAddPkg, btnAddTx, btnRemove });
            addBar.Controls.Add(addFlow);

            // ── Main split: items + summary ───────────────
            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 700,
                BackColor = Color.FromArgb(226, 232, 240)
            };

            // LEFT: Items grid
            dgvItems = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                EnableHeadersVisualStyles = false,
                Font = new Font("Leelawadee UI", 9),
                GridColor = Color.FromArgb(226, 232, 240),
                RowTemplate = { Height = 38 },
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvItems.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Padding = new Padding(8, 0, 0, 0),
                SelectionBackColor = Color.FromArgb(30, 41, 59),
                SelectionForeColor = Color.White
            };
            dgvItems.DefaultCellStyle = new DataGridViewCellStyle
            {
                Padding = new Padding(8, 0, 0, 0),
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Color.FromArgb(30, 64, 175)
            };
            dgvItems.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgvItems.Rows[e.RowIndex].DataBoundItem is OrderItem item)
                {
                    dgvItems.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                        item.ItemType == "Drug" ? Color.FromArgb(240, 249, 255) :
                        item.ItemType == "Lab" ? Color.FromArgb(240, 253, 244) :
                        item.ItemType == "Package" ? Color.FromArgb(250, 245, 255) :
                        item.ItemType == "Treatment" ? Color.FromArgb(255, 251, 235) :
                        Color.White;
                }
            };
            split.Panel1.Controls.Add(dgvItems);

            // RIGHT: Summary panel
            var summaryPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            // Summary title
            summaryPanel.Controls.Add(new Label
            {
                Text = "💰  สรุปค่าใช้จ่าย\nBilling Summary",
                Font = new Font("Leelawadee UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(15, 10),
                AutoSize = true
            });

            // Divider
            summaryPanel.Controls.Add(new Panel
            {
                Location = new Point(15, 55),
                Size = new Size(250, 1),
                BackColor = Color.FromArgb(226, 232, 240)
            });

            int sy = 65;
            Label MakeSumLabel(string text, bool bold = false)
            {
                var lbl = new Label
                {
                    Text = text,
                    Font = bold
                        ? new Font("Leelawadee UI", 9, FontStyle.Bold)
                        : new Font("Leelawadee UI", 9),
                    ForeColor = Color.FromArgb(71, 85, 105),
                    Location = new Point(15, sy),
                    AutoSize = true
                };
                summaryPanel.Controls.Add(lbl);
                return lbl;
            }

            Label MakeSumValue(bool bold = false, Color? color = null)
            {
                var lbl = new Label
                {
                    Text = "฿0.00",
                    Font = bold
                        ? new Font("Leelawadee UI", 10, FontStyle.Bold)
                        : new Font("Leelawadee UI", 10),
                    ForeColor = color ?? Color.FromArgb(30, 41, 59),
                    Location = new Point(180, sy),
                    Size = new Size(110, 22),
                    TextAlign = ContentAlignment.MiddleRight
                };
                summaryPanel.Controls.Add(lbl);
                sy += 28;
                return lbl;
            }

            MakeSumLabel("💊  ยา / Drug");
            lblDrugTotal = MakeSumValue();

            MakeSumLabel("🧪  แล็บ / Lab");
            lblLabTotal = MakeSumValue();

            MakeSumLabel("📦  แพ็คเกจ / Package");
            lblPkgTotal = MakeSumValue();

            MakeSumLabel("🏥  หัตถการ / Treatment");
            lblGrandTotal = MakeSumValue();

            // Divider
            sy += 5;
            summaryPanel.Controls.Add(new Panel
            {
                Location = new Point(15, sy),
                Size = new Size(280, 1),
                BackColor = Color.FromArgb(226, 232, 240)
            });
            sy += 10;

            MakeSumLabel("รวม / Subtotal", true);
            lblGrandTotal = MakeSumValue(true);

            // Discount row
            summaryPanel.Controls.Add(new Label
            {
                Text = "ส่วนลด / Discount (฿)",
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(15, sy),
                AutoSize = true
            });
            txtDiscountTotal = new Guna2TextBox
            {
                Text = "0",
                Location = new Point(175, sy - 3),
                Width = 115,
                Height = 28,
                Font = new Font("Leelawadee UI", 9),
                BorderRadius = 4,
                TextAlign = HorizontalAlignment.Right
            };
            txtDiscountTotal.TextChanged += (s, e) => RecalcSummary();
            summaryPanel.Controls.Add(txtDiscountTotal);
            sy += 32;

            // Divider
            summaryPanel.Controls.Add(new Panel
            {
                Location = new Point(15, sy),
                Size = new Size(280, 2),
                BackColor = Color.FromArgb(30, 41, 59)
            });
            sy += 10;

            summaryPanel.Controls.Add(new Label
            {
                Text = "ยอดสุทธิ / NET TOTAL",
                Font = new Font("Leelawadee UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(15, sy),
                AutoSize = true
            });
            lblNetTotal = new Label
            {
                Text = "฿0.00",
                Font = new Font("Leelawadee UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 150, 243),
                Location = new Point(130, sy - 3),
                Size = new Size(160, 30),
                TextAlign = ContentAlignment.MiddleRight
            };
            summaryPanel.Controls.Add(lblNetTotal);
            sy += 40;

            // ── Action buttons ────────────────────────────
            summaryPanel.Controls.Add(new Panel
            {
                Location = new Point(15, sy),
                Size = new Size(280, 1),
                BackColor = Color.FromArgb(226, 232, 240)
            });
            sy += 10;

            var btnSaveBill = new Guna2Button
            {
                Text = "💾  Save Bill",
                Width = 280,
                Height = 40,
                FillColor = SuccessColor,
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(15, sy)
            };
            btnSaveBill.Click += BtnSaveBill_Click;
            summaryPanel.Controls.Add(btnSaveBill);
            sy += 48;

            var btnPrintReceipt = new Guna2Button
            {
                Text = "🖨️  Print Receipt",
                Width = 280,
                Height = 38,
                FillColor = PurpleColor,
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(15, sy)
            };
            btnPrintReceipt.Click += BtnPrintReceipt_Click;
            summaryPanel.Controls.Add(btnPrintReceipt);
            sy += 48;

            var btnMarkPaid = new Guna2Button
            {
                Text = "✅  Mark as Paid & Deduct Stock",
                Width = 280,
                Height = 38,
                FillColor = Color.FromArgb(2, 136, 209),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(15, sy)
            };
            btnMarkPaid.Click += BtnMarkPaid_Click;
            summaryPanel.Controls.Add(btnMarkPaid);

            split.Panel2.Controls.Add(summaryPanel);

            this.Controls.Add(split);
            this.Controls.Add(addBar);
            this.Controls.Add(doctorBar);
            this.Controls.Add(header);
        }

        // ── Load Items ────────────────────────────────────
        private void LoadItems()
        {
            if (_session == null)
            {
                dgvItems.DataSource = null;
                RecalcSummary();
                return;
            }

            _items = _sessionDAL.GetItems(_session.SessionID);

            // Build display columns manually
            dgvItems.Columns.Clear();
            dgvItems.AutoGenerateColumns = false;

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "ประเภท / Type",
                DataPropertyName = "ItemType",
                Width = 90
            });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "รายการ / Item",
                DataPropertyName = "ItemName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "จำนวน / Qty",
                DataPropertyName = "Qty",
                Width = 60
            });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "ราคา/หน่วย",
                DataPropertyName = "UnitPrice",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N2",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "ส่วนลด",
                DataPropertyName = "Discount",
                Width = 70,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N2",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "รวม / Total",
                DataPropertyName = "Total",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N2",
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Font = new Font("Leelawadee UI", 9, FontStyle.Bold)
                }
            });

            dgvItems.DataSource = _items;
            RecalcSummary();
        }

        private void RecalcSummary()
        {
            decimal drugTotal = _items.Where(i => i.ItemType == "Drug")
                                      .Sum(i => i.Total);
            decimal labTotal = _items.Where(i => i.ItemType == "Lab")
                                      .Sum(i => i.Total);
            decimal pkgTotal = _items.Where(i => i.ItemType == "Package")
                                      .Sum(i => i.Total);
            decimal txTotal = _items.Where(i => i.ItemType == "Treatment")
                                      .Sum(i => i.Total);
            decimal subtotal = drugTotal + labTotal + pkgTotal + txTotal;

            decimal.TryParse(txtDiscountTotal.Text, out decimal discount);
            decimal net = subtotal - discount;
            if (net < 0) net = 0;

            lblDrugTotal.Text = $"฿{drugTotal:N2}";
            lblLabTotal.Text = $"฿{labTotal:N2}";
            lblPkgTotal.Text = $"฿{pkgTotal:N2}";
            lblGrandTotal.Text = $"฿{subtotal:N2}";
            lblNetTotal.Text = $"฿{net:N2}";

            lblNetTotal.ForeColor = net > 0
                ? Color.FromArgb(33, 150, 243)
                : Color.FromArgb(100, 116, 139);
        }

        // ── Add Drug ──────────────────────────────────────
        private void BtnAddDrug_Click(object? sender, EventArgs e)
        {
            EnsureSession();
            if (_session == null) return;

            // Drug picker dialog
            var picker = new Form
            {
                Text = "💊 Select Drug",
                Size = new Size(700, 500),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.White,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                Font = new Font("Leelawadee UI", 9)
            };

            var searchBox = new TextBox
            {
                PlaceholderText = "🔍  Search drug...",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Leelawadee UI", 10)
            };

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                EnableHeadersVisualStyles = false,
                Font = new Font("Leelawadee UI", 9)
            };

            var allDrugs = _drugDAL.GetAllDrugs();
            grid.DataSource = allDrugs;

            searchBox.TextChanged += (s2, e2) =>
            {
                string kw = searchBox.Text.ToLower();
                grid.DataSource = allDrugs.Where(d =>
                    d.DrugName.ToLower().Contains(kw) ||
                    (d.GenericName ?? "").ToLower().Contains(kw)
                ).ToList();
            };

            // Qty + price row
            var bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 55,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(10, 8, 10, 8)
            };

            var txtQty = new TextBox
            {
                Text = "1",
                Width = 60,
                Location = new Point(10, 12),
                Font = new Font("Leelawadee UI", 10)
            };
            var txtDisc = new TextBox
            {
                Text = "0",
                Width = 70,
                Location = new Point(130, 12),
                Font = new Font("Leelawadee UI", 10)
            };

            bottomPanel.Controls.Add(new Label
            {
                Text = "จำนวน:",
                Location = new Point(10, 14),
                AutoSize = true
            });
            bottomPanel.Controls.Add(txtQty);
            bottomPanel.Controls.Add(new Label
            {
                Text = "ส่วนลด฿:",
                Location = new Point(85, 14),
                AutoSize = true
            });
            bottomPanel.Controls.Add(txtDisc);

            var btnAdd = new Guna2Button
            {
                Text = "➕  Add",
                Width = 90,
                Height = 32,
                FillColor = PrimaryColor,
                ForeColor = Color.White,
                BorderRadius = 5,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(215, 10)
            };
            btnAdd.Click += (s2, e2) =>
            {
                if (grid.CurrentRow?.DataBoundItem is not Drug drug) return;
                int.TryParse(txtQty.Text, out int qty);
                decimal.TryParse(txtDisc.Text, out decimal disc);
                if (qty <= 0) qty = 1;

                decimal price = drug.SellPrice > 0 ? drug.SellPrice : drug.UnitPrice;
                decimal total = (price * qty) - disc;

                _sessionDAL.AddItem(new OrderItem
                {
                    SessionID = _session!.SessionID,
                    ItemType = "Drug",
                    ItemName = drug.DrugName,
                    ItemCode = drug.DrugCode,
                    Qty = qty,
                    UnitPrice = price,
                    Discount = disc,
                    Total = total,
                    DrugID = drug.DrugID
                });

                // Also add prescription record
                _prescDAL.Add(new Prescription
                {
                    PatientID = _patient.PatientID,
                    DoctorID = (int)(cboDoctor.SelectedValue ?? 0),
                    AppointmentID = 0,
                    MedicineName = drug.DrugName,
                    PrescribedDate = DateTime.Now
                });

                LoadItems();
                picker.Close();
            };
            bottomPanel.Controls.Add(btnAdd);

            picker.Controls.Add(grid);
            picker.Controls.Add(bottomPanel);
            picker.Controls.Add(searchBox);
            picker.ShowDialog(this);
        }

        // ── Add Lab ───────────────────────────────────────
        private void BtnAddLab_Click(object? sender, EventArgs e)
        {
            EnsureSession();
            if (_session == null) return;

            var picker = new Form
            {
                Text = "🧪 Select Lab Test",
                Size = new Size(600, 450),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.White,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                Font = new Font("Leelawadee UI", 9)
            };

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                EnableHeadersVisualStyles = false,
                Font = new Font("Leelawadee UI", 9)
            };

            var labTests = _labDAL.GetAllTests();
            grid.DataSource = labTests;

            var btnPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(10, 8, 10, 8)
            };
            var btnAdd = new Guna2Button
            {
                Text = "➕  Add Lab Test",
                Width = 130,
                Height = 32,
                FillColor = Color.FromArgb(2, 136, 209),
                ForeColor = Color.White,
                BorderRadius = 5,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(10, 9)
            };
            btnAdd.Click += (s2, e2) =>
            {
                if (grid.CurrentRow?.DataBoundItem is not LabTest test) return;
                _sessionDAL.AddItem(new OrderItem
                {
                    SessionID = _session!.SessionID,
                    ItemType = "Lab",
                    ItemName = test.TestName,
                    ItemCode = test.TestCode,
                    Qty = 1,
                    UnitPrice = test.Price,
                    Discount = 0,
                    Total = test.Price
                });
                LoadItems();
                picker.Close();
            };
            btnPanel.Controls.Add(btnAdd);
            picker.Controls.Add(grid);
            picker.Controls.Add(btnPanel);
            picker.ShowDialog(this);
        }

        // ── Add Package ───────────────────────────────────
        private void BtnAddPkg_Click(object? sender, EventArgs e)
        {
            EnsureSession();
            if (_session == null) return;

            var picker = new Form
            {
                Text = "📦 Select Package",
                Size = new Size(600, 450),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.White,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                EnableHeadersVisualStyles = false,
                Font = new Font("Leelawadee UI", 9)
            };
            grid.DataSource = _pkgDAL.GetAllPackages();

            var btnPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(10, 8, 10, 8)
            };
            var btnAdd = new Guna2Button
            {
                Text = "➕  Add Package",
                Width = 130,
                Height = 32,
                FillColor = PurpleColor,
                ForeColor = Color.White,
                BorderRadius = 5,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(10, 9)
            };
            btnAdd.Click += (s2, e2) =>
            {
                if (grid.CurrentRow?.DataBoundItem is not Package pkg) return;
                _sessionDAL.AddItem(new OrderItem
                {
                    SessionID = _session!.SessionID,
                    ItemType = "Package",
                    ItemName = pkg.PackageName,
                    Qty = 1,
                    UnitPrice = pkg.Price,
                    Discount = 0,
                    Total = pkg.Price
                });
                LoadItems();
                picker.Close();
            };
            btnPanel.Controls.Add(btnAdd);
            picker.Controls.Add(grid);
            picker.Controls.Add(btnPanel);
            picker.ShowDialog(this);
        }

        // ── Add Treatment ─────────────────────────────────
        private void BtnAddTx_Click(object? sender, EventArgs e)
        {
            EnsureSession();
            if (_session == null) return;

            var picker = new Form
            {
                Text = "🏥 Select Treatment",
                Size = new Size(600, 450),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.White,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                EnableHeadersVisualStyles = false,
                Font = new Font("Leelawadee UI", 9)
            };
            grid.DataSource = _pkgDAL.GetAllTreatments();

            var btnPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(10, 8, 10, 8)
            };
            var btnAdd = new Guna2Button
            {
                Text = "➕  Add Treatment",
                Width = 140,
                Height = 32,
                FillColor = Color.FromArgb(0, 150, 136),
                ForeColor = Color.White,
                BorderRadius = 5,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(10, 9)
            };
            btnAdd.Click += (s2, e2) =>
            {
                if (grid.CurrentRow?.DataBoundItem is not Treatment tx) return;
                _sessionDAL.AddItem(new OrderItem
                {
                    SessionID = _session!.SessionID,
                    ItemType = "Treatment",
                    ItemName = tx.TreatmentName,
                    Qty = 1,
                    UnitPrice = tx.Price,
                    Discount = 0,
                    Total = tx.Price
                });
                LoadItems();
                picker.Close();
            };
            btnPanel.Controls.Add(btnAdd);
            picker.Controls.Add(grid);
            picker.Controls.Add(btnPanel);
            picker.ShowDialog(this);
        }

        // ── Save Bill ─────────────────────────────────────
        private void BtnSaveBill_Click(object? sender, EventArgs e)
        {
            if (_items.Count == 0)
            { MessageBox.Show("No items to bill!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            decimal.TryParse(txtDiscountTotal.Text, out decimal discount);
            decimal total = _items.Sum(i => i.Total);
            decimal net = total - discount;

            var billing = new Billing
            {
                PatientID = _patient.PatientID,
                AppointmentID = 0,
                Amount = net,
                PaidAmount = 0,
                Status = "Unpaid",
                PaymentStatus = "Pending",
                BillingDate = DateTime.Now
            };
            _billingDAL.AddBilling(billing);
            _logDAL.Log("CREATE", "Billing",
                $"Bill saved for {_patient.FullName} — ฿{net:N2}");

            MessageBox.Show(
                $"✅  Bill saved!\n\nTotal: ฿{net:N2}\nStatus: Pending Payment",
                "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
        }

        // ── Print Receipt ─────────────────────────────────
        private void BtnPrintReceipt_Click(object? sender, EventArgs e)
        {
            if (_items.Count == 0)
            { MessageBox.Show("No items!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            try
            {
                // Convert items to prescriptions for receipt generator
                var rxList = _items.Select(i => new Prescription
                {
                    MedicineName = $"[{i.ItemType}] {i.ItemName}",
                    DrugQty = i.Qty,
                    DrugID = i.DrugID
                }).ToList();

                string path = DrugReceiptPdfGenerator.Generate(_patient, rxList);
                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo
                    { FileName = path, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Mark as Paid ──────────────────────────────────
        private void BtnMarkPaid_Click(object? sender, EventArgs e)
        {
            if (_items.Count == 0)
            { MessageBox.Show("No items!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            decimal.TryParse(txtDiscountTotal.Text, out decimal discount);
            decimal total = _items.Sum(i => i.Total);
            decimal net = total - discount;

            if (MessageBox.Show(
                $"Confirm payment received?\n\nTotal: ฿{net:N2}",
                "Confirm Payment",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes) return;

            // Save billing as Paid
            var billing = new Billing
            {
                PatientID = _patient.PatientID,
                AppointmentID = 0,
                Amount = net,
                PaidAmount = net,
                Status = "Paid",
                PaymentStatus = "Paid",
                BillingDate = DateTime.Now
            };
            _billingDAL.AddBilling(billing);

            // Deduct drug stock
            var drugDAL = new DrugDAL();
            foreach (var item in _items.Where(i => i.ItemType == "Drug" && i.DrugID > 0))
            {
                drugDAL.DeductStock(item.DrugID, item.Qty, $"ORDER-{_session?.SessionID}");
            }

            // Close session
            if (_session != null)
                _sessionDAL.CloseSession(_session.SessionID);

            _logDAL.Log("CREATE", "Billing",
                $"Paid: {_patient.FullName} — ฿{net:N2}");

            MessageBox.Show(
                $"✅  Payment confirmed!\nTotal: ฿{net:N2}\nStock deducted automatically!",
                "Payment Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void EnsureSession()
        {
            if (_session != null) return;
            int docID = (int)(cboDoctor.SelectedValue ?? 0);
            _sessionDAL.CreateSession(_patient.PatientID, docID, _currentRole);
            _session = _sessionDAL.GetOpenSession(_patient.PatientID);
        }

        private Guna2Button MakeBtn(string text, Color color) => new Guna2Button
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
            Margin = new Padding(0, 0, 8, 0)
        };
    }
}