using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Models;
using Guna.UI2.WinForms;

namespace ClinicManagementSystem.Forms
{
    public class PatientDetailForm : Form
    {
        private readonly Patient _patient;
        private readonly string _currentRole;
        private readonly PatientDAL _patientDAL = new();
        private readonly AppointmentDAL _apptDAL = new();
        private readonly PrescriptionDAL _prescDAL = new();
        private readonly BillingDAL _billingDAL = new();
        private readonly DrugDAL _drugDAL = new();
        private readonly LabOrderDAL _labDAL = new();
        private readonly PackageDAL _packageDAL = new();
        private readonly ActivityLogDAL _logDAL = new();
        private readonly MedicalCertificateDAL _medCertDAL = new();
        private DataGridView dgvMedCert = new();

        // Grids
        private DataGridView dgvPrescriptions = new();
        private DataGridView dgvLab = new();
        private DataGridView dgvPackages = new();
        private DataGridView dgvAppointments = new();
        private DataGridView dgvBilling = new();

        // Header labels
        private Label lblName = new();
        private Label lblInfo = new();
        private Label lblHN = new();

        private readonly Color HeaderBg = Color.FromArgb(30, 41, 59);
        private readonly Color PrimaryColor = Color.FromArgb(33, 150, 243);
        private readonly Color SuccessColor = Color.FromArgb(76, 175, 80);
        private readonly Color WarningColor = Color.FromArgb(255, 152, 0);
        private readonly Color DangerColor = Color.FromArgb(244, 67, 54);
        private readonly Color PurpleColor = Color.FromArgb(103, 58, 183);

        public PatientDetailForm(Patient patient, string currentRole)
        {
            _patient = patient;
            _currentRole = currentRole;

            this.Text = $"👤 {patient.FullName}";
            this.Size = new Size(1200, 750);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Leelawadee UI", 9);
            this.MinimumSize = new Size(900, 600);
            this.WindowState = FormWindowState.Maximized;

            BuildUI();
            LoadAllData();
        }

        private void BuildUI()
        {
            // ── TOP PATIENT HEADER ────────────────────────
            var topHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = HeaderBg,
                Padding = new Padding(20, 10, 20, 10)
            };

            // Avatar circle
            var avatar = new Panel
            {
                Width = 60,
                Height = 60,
                Location = new Point(20, 15),
                BackColor = Color.FromArgb(51, 65, 85)
            };
            avatar.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.FillEllipse(
                    new SolidBrush(Color.FromArgb(33, 150, 243)),
                    0, 0, 59, 59);
                string initial = _patient.FullName?.Length > 0
                    ? _patient.FullName[0].ToString().ToUpper() : "?";
                e.Graphics.DrawString(initial,
                    new Font("Segoe UI", 22, FontStyle.Bold),
                    Brushes.White,
                    new RectangleF(0, 0, 60, 60),
                    new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    });
            };

            // Patient name + info
            lblName = new Label
            {
                Text = _patient.FullName,
                Font = new Font("Leelawadee UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(95, 12),
                AutoSize = true
            };

            lblInfo = new Label
            {
                Text = $"📅 DOB: {_patient.DateOfBirth?.ToString("dd MMM yyyy") ?? "-"}   " +
                            $"⚧ {_patient.Gender ?? "-"}   " +
                            $"🩸 {_patient.BloodType ?? "-"}   " +
                            $"📞 {_patient.Phone ?? "-"}",
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(95, 42),
                AutoSize = true
            };

            lblHN = new Label
            {
                Text = $"Patient ID: #{_patient.PatientID}",
                Font = new Font("Leelawadee UI", 8),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(95, 62),
                AutoSize = true
            };

            // Action buttons in header
            var btnEdit = new Guna2Button
            {
                Text = "✏️  Edit Patient",
                Width = 110,
                Height = 32,
                FillColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(topHeader.Width - 240, 28),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnEdit.Click += (s, e) =>
            {
                var f = new PatientForm(_patient);
                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadAllData();
                    _logDAL.Log("UPDATE", "Patient", $"Edited: {_patient.FullName}");
                }
            };

            var btnClose = new Guna2Button
            {
                Text = "✕  Close",
                Width = 80,
                Height = 32,
                FillColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(topHeader.Width - 120, 28),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnClose.Click += (s, e) => Close();

            topHeader.Controls.AddRange(new Control[]
                { avatar, lblName, lblInfo, lblHN, btnEdit, btnClose });

            // ── MAIN TAB CONTROL ──────────────────────────
            var tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Leelawadee UI", 10),
                Padding = new Point(15, 5)
            };

            var tabOverview = new TabPage("👤  Overview");
            var tabOrders = new TabPage("📋  Orders");
            var tabAppointments = new TabPage("📅  Appointments");
            var tabBilling = new TabPage("💰  Billing");
            var tabMedCert = new TabPage("📄  Med Cert");

            tabOverview.BackColor = Color.White;
            tabOrders.BackColor = Color.White;
            tabAppointments.BackColor = Color.White;
            tabBilling.BackColor = Color.White;
            tabMedCert.BackColor = Color.White;

            BuildOverviewTab(tabOverview);
            BuildOrdersTab(tabOrders);
            BuildAppointmentsTab(tabAppointments);
            BuildBillingTab(tabBilling);
            BuildMedCertTab(tabMedCert);

            tabs.TabPages.AddRange(new[]
                { tabOverview, tabOrders, tabAppointments, tabBilling, tabMedCert });

            this.Controls.Add(tabs);
            this.Controls.Add(topHeader);
        }

        // ── OVERVIEW TAB ──────────────────────────────────
        private void BuildOverviewTab(TabPage tab)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = Color.White,
                AutoScroll = true
            };

            int y = 10;

            void AddSection(string title)
            {
                panel.Controls.Add(new Label
                {
                    Text = title,
                    Font = new Font("Leelawadee UI", 11, FontStyle.Bold),
                    ForeColor = Color.FromArgb(30, 41, 59),
                    Location = new Point(0, y),
                    AutoSize = true
                });
                y += 28;
                panel.Controls.Add(new Panel
                {
                    Location = new Point(0, y),
                    Size = new Size(800, 1),
                    BackColor = Color.FromArgb(226, 232, 240)
                });
                y += 10;
            }

            void AddRow(string label, string value)
            {
                panel.Controls.Add(new Label
                {
                    Text = label,
                    Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                    ForeColor = Color.FromArgb(100, 116, 139),
                    Location = new Point(10, y),
                    Size = new Size(160, 24),
                    TextAlign = ContentAlignment.MiddleLeft
                });
                panel.Controls.Add(new Label
                {
                    Text = value ?? "-",
                    Font = new Font("Leelawadee UI", 10),
                    ForeColor = Color.FromArgb(30, 41, 59),
                    Location = new Point(175, y),
                    Size = new Size(500, 24),
                    TextAlign = ContentAlignment.MiddleLeft
                });
                y += 30;
            }

            AddSection("👤  Personal Information");
            AddRow("Full Name", _patient.FullName);
            AddRow("Date of Birth", _patient.DateOfBirth?.ToString("dd MMMM yyyy") ?? "-");
            AddRow("Gender", _patient.Gender ?? "-");
            AddRow("Blood Type", _patient.BloodType ?? "-");
            y += 10;

            AddSection("📞  Contact Information");
            AddRow("Phone", _patient.Phone ?? "-");
            AddRow("Email", _patient.Email ?? "-");
            AddRow("Address", _patient.Address ?? "-");
            y += 10;

            AddSection("📋  System Information");
            AddRow("Patient ID", _patient.PatientID.ToString());
            AddRow("Notes / HN", _patient.Notes ?? "-");
            y += 10;

            // Quick stats row
            AddSection("📊  Quick Stats");
            var statsFlow = new FlowLayoutPanel
            {
                Location = new Point(0, y),
                Width = 800,
                Height = 80,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.White
            };

            void AddStat(string label, string value, Color color)
            {
                var card = new Panel
                {
                    Width = 140,
                    Height = 70,
                    BackColor = Color.White,
                    Margin = new Padding(0, 0, 15, 0)
                };
                card.Paint += (s, e) =>
                {
                    e.Graphics.FillRectangle(new SolidBrush(color), 0, 0, 4, card.Height);
                    using var pen = new Pen(Color.FromArgb(226, 232, 240));
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                };
                card.Controls.Add(new Label
                {
                    Text = value,
                    Font = new Font("Segoe UI", 20, FontStyle.Bold),
                    ForeColor = color,
                    Location = new Point(15, 8),
                    AutoSize = true
                });
                card.Controls.Add(new Label
                {
                    Text = label,
                    Font = new Font("Leelawadee UI", 8),
                    ForeColor = Color.FromArgb(100, 116, 139),
                    Location = new Point(15, 42),
                    AutoSize = true
                });
                statsFlow.Controls.Add(card);
            }

            // Will be populated in LoadAllData
            AddStat("Appointments", "...", PrimaryColor);
            AddStat("Prescriptions", "...", SuccessColor);
            AddStat("Lab Orders", "...", WarningColor);
            AddStat("Billing", "...", DangerColor);

            panel.Controls.Add(statsFlow);
            panel.Tag = statsFlow; // save ref for later update

            tab.Controls.Add(panel);
        }

        // ── ORDERS TAB ────────────────────────────────────
        private void BuildOrdersTab(TabPage tab)
        {
            
            var orderTabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Leelawadee UI", 9),
                Padding = new Point(12, 4)
            };

            var tabDrugs = new TabPage("💊  Drug Orders");
            var tabLab = new TabPage("🧪  Lab Orders");
            var tabPkg = new TabPage("📦  Packages");

            tabDrugs.BackColor = Color.White;
            tabLab.BackColor = Color.White;
            tabPkg.BackColor = Color.White;

            // ── DRUG ORDERS ───────────────────────────────
            var drugPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var drugToolbar = MakeToolbar();
            var drugFlow = MakeBtnFlow();

            var btnAddDrug = MakeBtn("➕  Add Drug", PrimaryColor);
            btnAddDrug.Click += (s, e) =>
            {
                var f = new PrescriptionForm(_patient.PatientID, _patient.FullName);
                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadPrescriptions();
                    _logDAL.Log("CREATE", "Prescription", $"Added prescription for: {_patient.FullName}");
                }
            };

            var btnAddDrugToBill = MakeBtn("💰  Add to Billing", SuccessColor);
            btnAddDrugToBill.Click += (s, e) =>
            {
                var todayRx = _prescDAL.GetByPatient(_patient.PatientID)
                    .Where(p => p.PrescribedDate.Date == DateTime.Today).ToList();
                if (todayRx.Count == 0)
                { ShowWarning("No drug orders today to bill!"); return; }

                decimal total = 0; // Price calculated from drug orders
                string names = string.Join(", ", todayRx.Select(p => p.MedicineName).Take(3));

                _billingDAL.AddBilling(new Billing
                {
                    PatientID = _patient.PatientID,
                    AppointmentID = 0,
                    Amount = total,
                    PaidAmount = 0,
                    Status = "Unpaid",
                    PaymentStatus = "Pending",
                    BillingDate = DateTime.Now,
                    ItemType = "Drug",
                    Notes = $"💊 {names}"
                });
                LoadBilling();
                MessageBox.Show("✅  Drug orders added to Billing tab!",
                    "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            var btnPrintRx = MakeBtn("🖨️  Print Rx", PurpleColor);
            btnPrintRx.Click += (s, e) =>
            {
                if (dgvPrescriptions.CurrentRow?.DataBoundItem is Prescription p)
                {
                    try
                    {
                        string path = PrescriptionPdfGenerator.Generate(p, _patient);
                        if (MessageBox.Show($"Open now?", "✅",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                            System.Diagnostics.Process.Start(
                                new System.Diagnostics.ProcessStartInfo
                                { FileName = path, UseShellExecute = true });
                    }
                    catch (Exception ex)
                    { MessageBox.Show($"Error:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
                else ShowWarning("Please select a prescription first!");
            };

            var btnDelRx = MakeBtn("🗑️  Delete", DangerColor);
            btnDelRx.Click += (s, e) =>
            {
                if (_currentRole != "Superadmin")
                { ShowWarning("Only Superadmin can delete!"); return; }
                if (dgvPrescriptions.CurrentRow?.DataBoundItem is Prescription p)
                    if (MessageBox.Show($"Delete {p.MedicineName}?", "Confirm",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        _prescDAL.Delete(p.PrescriptionID);
                        LoadPrescriptions();
                    }
            };

            var btnPrintLabel = MakeBtn("🏷️  Print Label", Color.FromArgb(103, 58, 183));
            btnPrintLabel.Click += (s, e) =>
            {
                if (dgvPrescriptions.CurrentRow?.DataBoundItem is not Prescription rx)
                { ShowWarning("Please select a prescription first!"); return; }
                try
                {
                    DrugLabelGenerator.PrintLabel(rx);
                    _logDAL.Log("PRINT", "Label", $"Printed label: {rx.MedicineName} for {_patient.FullName}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error printing label:\n{ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            var btnPrintAllLabels = MakeBtn("🏷️  All Labels", Color.FromArgb(63, 81, 181));
            btnPrintAllLabels.Click += (s, e) =>
            {
                var rxList = _prescDAL.GetByPatient(_patient.PatientID)
                    .Where(p => p.PrescribedDate.Date == DateTime.Today).ToList();
                if (!rxList.Any()) { ShowWarning("No prescriptions today!"); return; }
                if (MessageBox.Show($"Print {rxList.Count} label(s)?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    foreach (var rx in rxList)
                    {
                        try { DrugLabelGenerator.PrintLabel(rx); }
                        catch { }
                    }
                    _logDAL.Log("PRINT", "Label",
                        $"Printed {rxList.Count} labels for {_patient.FullName}");
                }
            };

            drugFlow.Controls.AddRange(new Control[]
                { btnAddDrug, btnAddDrugToBill, btnPrintRx, btnPrintLabel, btnPrintAllLabels, btnDelRx });
            drugToolbar.Controls.Add(drugFlow);

            dgvPrescriptions = MakeGrid();
            dgvPrescriptions.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgvPrescriptions.Rows[e.RowIndex].DataBoundItem is Prescription p)
                {
                    var f = new PrescriptionForm(_patient.PatientID, _patient.FullName, p);
                    if (f.ShowDialog() == DialogResult.OK) LoadPrescriptions();
                }
            };

            drugPanel.Controls.Add(dgvPrescriptions);
            drugPanel.Controls.Add(drugToolbar);
            tabDrugs.Controls.Add(drugPanel);

            // ── LAB ORDERS ────────────────────────────────
            var labPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var labToolbar = MakeToolbar();
            var labFlow = MakeBtnFlow();

            var btnAddLab = MakeBtn("➕  New Lab Order", PrimaryColor);
            btnAddLab.Click += (s, e) =>
            {
                var f = new LabOrderForm(_patient);
                if (f.ShowDialog() == DialogResult.OK && f.CreatedOrder != null)
                {
                    LoadLabOrders();
                    _logDAL.Log("CREATE", "LabOrder", $"Lab order for: {_patient.FullName}");
                }
            };

            var btnAddLabToBill = MakeBtn("💰  Add to Billing", SuccessColor);
            btnAddLabToBill.Click += (s, e) =>
            {
                if (dgvLab.CurrentRow?.DataBoundItem is not LabOrder o)
                { ShowWarning("Please select a lab order first!"); return; }

                var items = _labDAL.GetOrderItems(o.LabOrderID);
                decimal total = items.Sum(i => i.Price);
                if (total <= 0) { ShowWarning("This lab order has no price!"); return; }

                _billingDAL.AddBilling(new Billing
                {
                    PatientID = _patient.PatientID,
                    AppointmentID = 0,
                    Amount = total,
                    PaidAmount = 0,
                    Status = "Unpaid",
                    PaymentStatus = "Pending",
                    BillingDate = DateTime.Now,
                    ItemType = "Lab",
                    Notes = $"🧪 Lab Order #{o.OrderNo}"
                });
                LoadBilling();
                MessageBox.Show("✅  Lab order added to Billing tab!",
                    "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            var btnPrintLab = MakeBtn("🖨️  Print", PurpleColor);
            btnPrintLab.Click += (s, e) =>
            {
                if (dgvLab.CurrentRow?.DataBoundItem is LabOrder o)
                    LabOrderPdfGenerator.Print(o, _labDAL.GetOrderItems(o.LabOrderID));
                else ShowWarning("Please select a lab order first!");
            };

            var btnDeleteLab = MakeBtn("🗑️  Delete", DangerColor);
            btnDeleteLab.Click += (s, e) =>
            {
                if (dgvLab.CurrentRow?.DataBoundItem is not LabOrder o)
                { ShowWarning("Please select a lab order first!"); return; }
                if (MessageBox.Show(
                    $"Delete lab order {o.OrderNo}?\nThis will also remove it from the Lab Orders page.",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    _labDAL.DeleteOrder(o.LabOrderID);
                    _logDAL.Log("DELETE", "LabOrder", $"Deleted: {o.OrderNo} for {_patient.FullName}");
                    LoadLabOrders();
                    MessageBox.Show("✅ Lab order deleted successfully!", "Done",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            labFlow.Controls.AddRange(new Control[] { btnAddLab, btnAddLabToBill, btnPrintLab, btnDeleteLab });
            labToolbar.Controls.Add(labFlow);

            dgvLab = MakeGrid();
            labPanel.Controls.Add(dgvLab);
            labPanel.Controls.Add(labToolbar);
            tabLab.Controls.Add(labPanel);

            // ── PACKAGES ──────────────────────────────────
            var pkgPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var pkgToolbar = MakeToolbar();
            var pkgFlow = MakeBtnFlow();

            var btnAddPkg = MakeBtn("➕  Sell Package", PurpleColor);
            btnAddPkg.Click += (s, e) =>
            {
                var f = new SellPackageForm(_patient);
                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadPackages();
                    _logDAL.Log("CREATE", "Package", $"Sold package to: {_patient.FullName}");
                }
            };

            var btnAddPkgToBill = MakeBtn("💰  Add to Billing", SuccessColor);
            btnAddPkgToBill.Click += (s, e) =>
            {
                if (dgvPackages.CurrentRow?.DataBoundItem is not PatientPackage pp)
                { ShowWarning("Please select a package first!"); return; }

                _billingDAL.AddBilling(new Billing
                {
                    PatientID = _patient.PatientID,
                    AppointmentID = 0,
                    Amount = pp.PricePaid,
                    PaidAmount = 0,
                    Status = "Unpaid",
                    PaymentStatus = "Pending",
                    BillingDate = DateTime.Now,
                    ItemType = "Package",
                    Notes = $"📦 {pp.PackageName}"
                });
                LoadBilling();
                MessageBox.Show("✅  Package added to Billing tab!",
                    "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            var btnUseSession = MakeBtn("✂️  Use Session", WarningColor);
            btnUseSession.Click += (s, e) =>
            {
                if (dgvPackages.CurrentRow?.DataBoundItem is PatientPackage pp)
                {
                    if (pp.RemainingSessions <= 0)
                    { ShowWarning("No remaining sessions!"); return; }
                    var f = new UseSessionForm(pp);
                    if (f.ShowDialog() == DialogResult.OK) LoadPackages();
                }
                else ShowWarning("Please select a package first!");
            };

            pkgFlow.Controls.AddRange(new Control[]
                { btnAddPkg, btnAddPkgToBill, btnUseSession });
            pkgToolbar.Controls.Add(pkgFlow);

            dgvPackages = MakeGrid();
            pkgPanel.Controls.Add(dgvPackages);
            pkgPanel.Controls.Add(pkgToolbar);
            tabPkg.Controls.Add(pkgPanel);

            var tabHistory = new TabPage("🕐  Visit History");
            tabHistory.BackColor = Color.White;

            var histPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var dgvHistory = MakeGrid();

            var allRx = _prescDAL.GetByPatient(_patient.PatientID);
            var grouped = allRx
                .GroupBy(p => p.PrescribedDate.Date)
                .OrderByDescending(g => g.Key)
                .Select(g => new
                {
                    VisitDate = g.Key.ToString("dd MMM yyyy"),
                    RxCount = g.Count(),
                    Medicines = string.Join(", ", g.Select(x => x.MedicineName).Take(3))
                                + (g.Count() > 3 ? "..." : "")
                }).ToList();

            dgvHistory.DataSource = grouped;
            dgvHistory.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= grouped.Count) return;
                var row = grouped[e.RowIndex];
                DateTime visitDate = DateTime.ParseExact(
                    row.VisitDate, "dd MMM yyyy",
                    System.Globalization.CultureInfo.InvariantCulture);
                var rxForDate = allRx.Where(p => p.PrescribedDate.Date == visitDate).ToList();

                var popup = new Form
                {
                    Text = $"📋 Visit — {row.VisitDate}",
                    Size = new Size(900, 500),
                    StartPosition = FormStartPosition.CenterParent,
                    BackColor = Color.White,
                    Font = new Font("Leelawadee UI", 9)
                };
                var hdr = new Panel { Dock = DockStyle.Top, Height = 45, BackColor = HeaderBg };
                hdr.Controls.Add(new Label
                {
                    Text = $"📋  {row.VisitDate}  —  {row.RxCount} prescription(s)",
                    Font = new Font("Leelawadee UI", 11, FontStyle.Bold),
                    ForeColor = Color.White,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(15, 0, 0, 0)
                });
                var grid = MakeGrid();
                grid.DataSource = rxForDate;
                popup.Controls.Add(grid);
                popup.Controls.Add(hdr);
                popup.ShowDialog(this);
            };

            histPanel.Controls.Add(dgvHistory);
            tabHistory.Controls.Add(histPanel);

            orderTabs.TabPages.AddRange(new[] { tabDrugs, tabLab, tabPkg, tabHistory });

            // Add in correct order — Fill first then Top
            tab.Controls.Add(orderTabs);
        }

        // ── APPOINTMENTS TAB ──────────────────────────────
        private void BuildAppointmentsTab(TabPage tab)
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var toolbar = MakeToolbar();
            var flow = MakeBtnFlow();

            var btnAdd = MakeBtn("➕  Add Appointment", PrimaryColor);
            btnAdd.Click += (s, e) =>
            {
                var f = new AppointmentForm(_patient.PatientID);
                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadAppointments();
                    _logDAL.Log("CREATE", "Appointment",
                        $"Added appointment for: {_patient.FullName}");
                }
            };

            flow.Controls.Add(btnAdd);
            toolbar.Controls.Add(flow);

            dgvAppointments = MakeGrid();
            dgvAppointments.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgvAppointments.Rows[e.RowIndex].DataBoundItem is not Appointment appt) return;

                var popup = new Form
                {
                    Text = "📅 Appointment Details",
                    Size = new Size(500, 400),
                    StartPosition = FormStartPosition.CenterParent,
                    BackColor = Color.White,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    Font = new Font("Leelawadee UI", 10)
                };
                var hdr = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 50,
                    BackColor = HeaderBg
                };
                hdr.Controls.Add(new Label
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
                void AR(string lbl, string val, Color? vc = null)
                {
                    content.Controls.Add(new Label
                    {
                        Text = lbl,
                        Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                        ForeColor = Color.FromArgb(100, 116, 139),
                        Location = new Point(0, cy),
                        Size = new Size(140, 26),
                        TextAlign = ContentAlignment.MiddleLeft
                    });
                    content.Controls.Add(new Label
                    {
                        Text = val ?? "-",
                        Font = new Font("Leelawadee UI", 10),
                        ForeColor = vc ?? Color.FromArgb(30, 41, 59),
                        Location = new Point(145, cy),
                        Size = new Size(310, 26),
                        TextAlign = ContentAlignment.MiddleLeft
                    });
                    cy += 32;
                }
                var sc = appt.Status == "Completed" ? SuccessColor :
                         appt.Status == "Cancelled" ? DangerColor : PrimaryColor;
                AR("🩺  Doctor", appt.DoctorName);
                AR("📅  Date", appt.AppointmentDate.ToString("dddd, dd MMM yyyy"));
                AR("🕐  Time", appt.AppointmentDate.ToString("HH:mm"));
                AR("📋  Reason", appt.Reason);
                AR("✅  Status", appt.Status, sc);
                AR("📝  Notes", appt.Notes);

                var btnClose2 = new Guna2Button
                {
                    Text = "Close",
                    Width = 100,
                    Height = 34,
                    FillColor = Color.FromArgb(100, 116, 139),
                    ForeColor = Color.White,
                    BorderRadius = 6,
                    Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    Location = new Point(0, cy + 10)
                };
                btnClose2.Click += (_, __) => popup.Close();
                content.Controls.Add(btnClose2);
                popup.Controls.Add(content);
                popup.Controls.Add(hdr);
                popup.ShowDialog(this);
            };

            panel.Controls.Add(dgvAppointments);
            panel.Controls.Add(toolbar);
            tab.Controls.Add(panel);
        }

        // ── BILLING TAB ───────────────────────────────────
        private Panel _billingItemsPanel = new();
        private Label _lblDrugNet = new(), _lblLabNet = new(),
                      _lblPkgNet = new(), _lblSubtotal = new(),
                      _lblNet = new();
        private TextBox _txtDrugDiscPct = new(), _txtDrugDiscBaht = new();
        private TextBox _txtLabDiscPct = new(), _txtLabDiscBaht = new();
        private TextBox _txtPkgDiscPct = new(), _txtPkgDiscBaht = new();
        private DataGridView _dgvBillingHistory = new();

        private void BuildBillingTab(TabPage tab)
        {
            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 380,
                BackColor = Color.FromArgb(226, 232, 240)
            };

            var topPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var todayHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = Color.FromArgb(30, 41, 59)
            };
            todayHeader.Controls.Add(new Label
            {
                Text = "📋  Today's Bill — รายการวันนี้",
                Font = new Font("Leelawadee UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0)
            });

            var billSplit = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 620,
                BackColor = Color.FromArgb(226, 232, 240)
            };

            // LEFT: items grid
            dgvBilling = MakeGrid();
            dgvBilling.AutoGenerateColumns = false;
            dgvBilling.Columns.Clear();
            dgvBilling.Columns.AddRange(
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "ประเภท / Type",
                    DataPropertyName = "ItemType",
                    Width = 100
                },
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "รายการ / Item",
                    DataPropertyName = "Notes",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                },
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "ราคา / Amount",
                    DataPropertyName = "Amount",
                    Width = 130,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Format = "N2",
                        Alignment = DataGridViewContentAlignment.MiddleRight
                    }
                },
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "สถานะ",
                    DataPropertyName = "PaymentStatus",
                    Width = 80
                }
            );
            dgvBilling.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgvBilling.Rows[e.RowIndex].DataBoundItem is Billing b)
                    dgvBilling.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                        b.ItemType == "Drug" ? Color.FromArgb(240, 249, 255) :
                        b.ItemType == "Lab" ? Color.FromArgb(240, 253, 244) :
                        b.ItemType == "Package" ? Color.FromArgb(250, 245, 255) :
                        Color.White;
            };
            billSplit.Panel1.Controls.Add(dgvBilling);

            // RIGHT: Summary panel
            var summaryPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                AutoScroll = true,
                Padding = new Padding(10)
            };

            int sy = 8;

            void AddHeader(string text)
            {
                summaryPanel.Controls.Add(new Label
                {
                    Text = text,
                    Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                    ForeColor = Color.FromArgb(30, 41, 59),
                    Location = new Point(10, sy),
                    AutoSize = true
                });
                sy += 22;
            }

            void AddDivider(int thickness = 1)
            {
                summaryPanel.Controls.Add(new Panel
                {
                    Location = new Point(10, sy),
                    Size = new Size(280, thickness),
                    BackColor = thickness > 1
                        ? Color.FromArgb(30, 41, 59)
                        : Color.FromArgb(226, 232, 240)
                });
                sy += thickness + 6;
            }

            // Returns (subtotal label, disc% box, disc฿ box, net label)
            (Label sub, TextBox pct, TextBox baht, Label net) AddCategoryRow(
                string icon, string name, Color color)
            {
                // Icon + name
                summaryPanel.Controls.Add(new Label
                {
                    Text = $"{icon}  {name}",
                    Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                    ForeColor = color,
                    Location = new Point(10, sy),
                    AutoSize = true
                });

                // Subtotal value (right)
                var lblSub = new Label
                {
                    Text = "฿0.00",
                    Font = new Font("Leelawadee UI", 9),
                    ForeColor = Color.FromArgb(30, 41, 59),
                    Location = new Point(200, sy),
                    Size = new Size(90, 20),
                    TextAlign = ContentAlignment.MiddleRight
                };
                summaryPanel.Controls.Add(lblSub);
                sy += 24;

                // Discount row
                summaryPanel.Controls.Add(new Label
                {
                    Text = "  ส่วนลด %",
                    Font = new Font("Leelawadee UI", 8),
                    ForeColor = Color.FromArgb(100, 116, 139),
                    Location = new Point(10, sy),
                    AutoSize = true
                });
                var txtPct = new TextBox
                {
                    Text = "0",
                    Width = 45,
                    Height = 22,
                    Location = new Point(80, sy),
                    Font = new Font("Leelawadee UI", 8),
                    TextAlign = HorizontalAlignment.Right
                };
                summaryPanel.Controls.Add(new Label
                {
                    Text = "฿",
                    Font = new Font("Leelawadee UI", 8),
                    ForeColor = Color.FromArgb(100, 116, 139),
                    Location = new Point(130, sy),
                    AutoSize = true
                });
                var txtBaht = new TextBox
                {
                    Text = "0",
                    Width = 60,
                    Height = 22,
                    Location = new Point(143, sy),
                    Font = new Font("Leelawadee UI", 8),
                    TextAlign = HorizontalAlignment.Right
                };

                // Net label
                var lblNet = new Label
                {
                    Text = "฿0.00",
                    Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                    ForeColor = color,
                    Location = new Point(200, sy),
                    Size = new Size(90, 22),
                    TextAlign = ContentAlignment.MiddleRight
                };

                summaryPanel.Controls.AddRange(new Control[]
                    { txtPct, txtBaht, lblNet });
                sy += 28;

                return (lblSub, txtPct, txtBaht, lblNet);
            }

            AddHeader("💰  สรุปค่าใช้จ่าย / Billing Summary");
            AddDivider();

            var (drugSub, drugPct, drugBaht, drugNet) =
                AddCategoryRow("💊", "ยา / Drug", Color.FromArgb(2, 136, 209));
            _lblDrugNet = drugNet;
            _txtDrugDiscPct = drugPct;
            _txtDrugDiscBaht = drugBaht;

            AddDivider();
            var (labSub, labPct, labBaht, labNet) =
                AddCategoryRow("🧪", "แล็บ / Lab", Color.FromArgb(0, 150, 136));
            _lblLabNet = labNet;
            _txtLabDiscPct = labPct;
            _txtLabDiscBaht = labBaht;

            AddDivider();
            var (pkgSub, pkgPct, pkgBaht, pkgNet) =
                AddCategoryRow("📦", "แพ็คเกจ / Package", Color.FromArgb(103, 58, 183));
            _lblPkgNet = pkgNet;
            _txtPkgDiscPct = pkgPct;
            _txtPkgDiscBaht = pkgBaht;

            AddDivider(2);

            // Grand total
            summaryPanel.Controls.Add(new Label
            {
                Text = "ยอดสุทธิ / NET TOTAL",
                Font = new Font("Leelawadee UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(10, sy),
                AutoSize = true
            });
            _lblNet = new Label
            {
                Text = "฿0.00",
                Font = new Font("Leelawadee UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 150, 243),
                Location = new Point(120, sy - 3),
                Size = new Size(170, 28),
                TextAlign = ContentAlignment.MiddleRight
            };
            summaryPanel.Controls.Add(_lblNet);
            sy += 38;

            // Wire up discount handlers
            void WireDiscount(TextBox pct, TextBox baht, Func<decimal> getSubtotal)
            {
                pct.TextChanged += (s, e) =>
                {
                    baht.TextChanged -= (s2, e2) => { };
                    decimal sub = getSubtotal();
                    decimal.TryParse(pct.Text, out decimal p);
                    baht.Text = (sub * p / 100m).ToString("N2");
                    UpdateNetTotal();
                };
                baht.TextChanged += (s, e) =>
                {
                    decimal sub = getSubtotal();
                    decimal.TryParse(baht.Text.Replace(",", ""), out decimal b);
                    if (sub > 0) pct.Text = (b / sub * 100m).ToString("N1");
                    UpdateNetTotal();
                };
            }

            WireDiscount(drugPct, drugBaht,
                () => _billingDAL.GetTodayByPatient(_patient.PatientID)
                      .Where(b => b.ItemType == "Drug").Sum(b => b.Amount));
            WireDiscount(labPct, labBaht,
                () => _billingDAL.GetTodayByPatient(_patient.PatientID)
                      .Where(b => b.ItemType == "Lab").Sum(b => b.Amount));
            WireDiscount(pkgPct, pkgBaht,
                () => _billingDAL.GetTodayByPatient(_patient.PatientID)
                      .Where(b => b.ItemType == "Package").Sum(b => b.Amount));

            AddDivider();

            // Buttons
            var btnMarkPaid = new Guna2Button
            {
                Text = "✅  Mark as Paid",
                Width = 280,
                Height = 36,
                FillColor = SuccessColor,
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(10, sy)
            };
            btnMarkPaid.Click += BillingMarkPaid_Click;
            summaryPanel.Controls.Add(btnMarkPaid);
            sy += 44;

            var btnPrintInvoice = new Guna2Button
            {
                Text = "🖨️  Print Invoice",
                Width = 280,
                Height = 34,
                FillColor = PurpleColor,
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(10, sy)
            };
            btnPrintInvoice.Click += (s, e) =>
            {
                if (dgvBilling.CurrentRow?.DataBoundItem is not Billing bill)
                { ShowWarning("Select a record!"); return; }
                try
                {
                    var b = _billingDAL.GetBillingById(bill.BillingID);
                    if (b == null) return;
                    InvoiceGenerator.PrintDirect(b);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            summaryPanel.Controls.Add(btnPrintInvoice);
            sy += 44;

            var btnDeleteBill = new Guna2Button
            {
                Text = "🗑️  Delete Bill",
                Width = 280,
                Height = 34,
                FillColor = DangerColor,
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(10, sy)
            };
            btnDeleteBill.Click += (s, e) =>
            {
                if (dgvBilling.CurrentRow?.DataBoundItem is not Billing bill)
                { ShowWarning("Select a billing record!"); return; }
                if (MessageBox.Show($"Delete?\nAmount: ฿{bill.Amount:N2}",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    == DialogResult.Yes)
                {
                    _billingDAL.DeleteBilling(bill.BillingID);
                    LoadBilling();
                }
            };
            summaryPanel.Controls.Add(btnDeleteBill);

            billSplit.Panel2.Controls.Add(summaryPanel);
            topPanel.Controls.Add(billSplit);
            topPanel.Controls.Add(todayHeader);
            split.Panel1.Controls.Add(topPanel);

            // BOTTOM: History
            var botPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var histHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 30,
                BackColor = Color.FromArgb(51, 65, 85)
            };
            histHeader.Controls.Add(new Label
            {
                Text = "🕐  ประวัติการชำระ / Billing History",
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            });
            _dgvBillingHistory = MakeGrid();
            botPanel.Controls.Add(_dgvBillingHistory);
            botPanel.Controls.Add(histHeader);
            split.Panel2.Controls.Add(botPanel);

            tab.Controls.Add(split);
        }

        

        private decimal GetSubtotal()
        {
            var bills = _billingDAL.GetTodayByPatient(_patient.PatientID);
            return bills.Sum(b => b.Amount);
        }

        private void UpdateNetTotal()
        {
            var bills = _billingDAL.GetTodayByPatient(_patient.PatientID);

            decimal drugSub = bills.Where(b => b.ItemType == "Drug").Sum(b => b.Amount);
            decimal labSub = bills.Where(b => b.ItemType == "Lab").Sum(b => b.Amount);
            decimal pkgSub = bills.Where(b => b.ItemType == "Package").Sum(b => b.Amount);

            decimal.TryParse(_txtDrugDiscBaht.Text.Replace(",", ""), out decimal drugDisc);
            decimal.TryParse(_txtLabDiscBaht.Text.Replace(",", ""), out decimal labDisc);
            decimal.TryParse(_txtPkgDiscBaht.Text.Replace(",", ""), out decimal pkgDisc);

            decimal drugNet = Math.Max(0, drugSub - drugDisc);
            decimal labNet = Math.Max(0, labSub - labDisc);
            decimal pkgNet = Math.Max(0, pkgSub - pkgDisc);
            decimal net = drugNet + labNet + pkgNet;

            _lblDrugNet.Text = $"฿{drugNet:N2}";
            _lblLabNet.Text = $"฿{labNet:N2}";
            _lblPkgNet.Text = $"฿{pkgNet:N2}";
            _lblNet.Text = $"฿{net:N2}";
        }

        private void BillingMarkPaid_Click(object? sender, EventArgs e)
        {
            var todayBills = _billingDAL.GetTodayByPatient(_patient.PatientID)
                .Where(b => b.PaymentStatus != "Paid").ToList();

            if (todayBills.Count == 0)
            { ShowWarning("No pending bills today!"); return; }

            decimal.TryParse(_txtDrugDiscBaht.Text.Replace(",", ""), out decimal drugDisc);
            decimal.TryParse(_txtLabDiscBaht.Text.Replace(",", ""), out decimal labDisc);
            decimal.TryParse(_txtPkgDiscBaht.Text.Replace(",", ""), out decimal pkgDisc);
            decimal disc = drugDisc + labDisc + pkgDisc;
            decimal total = todayBills.Sum(b => b.Amount);
            decimal net = Math.Max(0, total - disc);

            if (MessageBox.Show(
                $"Confirm payment for ALL today's items?\n\n" +
                $"Subtotal:  ฿{total:N2}\n" +
                $"Discount:  ฿{disc:N2}\n" +
                $"NET TOTAL: ฿{net:N2}",
                "Confirm Payment",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                foreach (var bill in todayBills)
                    _billingDAL.UpdatePaymentStatus(bill.BillingID, "Paid");

                LoadBilling();
                MessageBox.Show(
                    $"✅  Payment confirmed!\nTotal paid: ฿{net:N2}",
                    "Paid", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ── Data Loading ──────────────────────────────────
        private void LoadAllData()
        {
            LoadPrescriptions();
            LoadLabOrders();
            LoadPackages();
            LoadAppointments();
            LoadBilling();
            LoadMedCerts();
            UpdateOverviewStats();
        }

        private void LoadPrescriptions()
        {
            var list = _prescDAL.GetByPatient(_patient.PatientID)
                .Where(p => p.PrescribedDate.Date == DateTime.Today)
                .ToList();
            dgvPrescriptions.DataSource = list;

            if (dgvPrescriptions.Columns.Count == 0) return;
            dgvPrescriptions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            foreach (DataGridViewColumn col in dgvPrescriptions.Columns)
            {
                col.Width = col.HeaderText switch
                {
                    "MedicineName" => 220,
                    "PatientName" => 140,
                    "DoctorName" => 140,
                    "Dosage" => 100,
                    "Frequency" => 110,
                    "Duration" => 80,
                    "Instructions" => 160,
                    "Notes" => 130,
                    "PrescribedDate" => 110,
                    _ => 65
                };
                if (col.HeaderText is "DrugID" or "DrugQty" or "StockDeducted"
                    or "AppointmentID" or "PatientID" or "DoctorID")
                    col.Visible = false;
            }
        }

        private void LoadLabOrders()
        {
            dgvLab.DataSource = _labDAL.GetByPatient(_patient.PatientID);
        }

        private void LoadPackages()
        {
            dgvPackages.DataSource = _packageDAL.GetPatientPackages(_patient.PatientID);
        }

        private void LoadAppointments()
        {
            dgvAppointments.DataSource = _apptDAL.GetByPatient(_patient.PatientID);
        }

        private void LoadBilling()
        {
            dgvBilling.DataSource = _billingDAL.GetTodayByPatient(_patient.PatientID);
            _dgvBillingHistory.DataSource = _billingDAL.GetByPatient(_patient.PatientID);
            UpdateNetTotal();
        }

        private void UpdateOverviewStats()
        {
            if (this.Controls.OfType<TabControl>().FirstOrDefault() is not TabControl tabs) return;
            var tabOv = tabs.TabPages[0];
            if (tabOv.Tag is not FlowLayoutPanel statsFlow) return;

            var cards = statsFlow.Controls.OfType<Panel>().ToList();
            if (cards.Count < 4) return;

            int apptCount = _apptDAL.GetByPatient(_patient.PatientID).Count;
            int rxCount = _prescDAL.GetByPatient(_patient.PatientID).Count;
            int labCount = _labDAL.GetByPatient(_patient.PatientID).Count;
            int billCount = _billingDAL.GetByPatient(_patient.PatientID).Count;

            void SetCard(Panel card, string val)
            {
                if (card.Controls.OfType<Label>().FirstOrDefault() is Label lbl)
                    lbl.Text = val;
            }
            SetCard(cards[0], apptCount.ToString());
            SetCard(cards[1], rxCount.ToString());
            SetCard(cards[2], labCount.ToString());
            SetCard(cards[3], billCount.ToString());
        }

        // ── Helpers ───────────────────────────────────────
        private void ShowWarning(string msg) =>
            MessageBox.Show(msg, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        private void BuildMedCertTab(TabPage tab)
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var toolbar = MakeToolbar();
            var flow = MakeBtnFlow();

            var btnNew = MakeBtn("➕  New Certificate", PrimaryColor);
            btnNew.Click += (s, e) =>
            {
                var f = new MedicalCertificateForm(_patient);
                if (f.ShowDialog() == DialogResult.OK && f.IssuedCert != null)
                {
                    _logDAL.Log("CREATE", "MedCert",
                        $"Issued: {f.IssuedCert.CertNo} for {_patient.FullName}");
                    MedicalCertificatePdfGenerator.Print(f.IssuedCert);
                    LoadMedCerts();
                }
            };

            var btnPrint = MakeBtn("🖨️  Print / Reprint", PurpleColor);
            btnPrint.Click += (s, e) =>
            {
                if (dgvMedCert.CurrentRow?.DataBoundItem is MedicalCertificate c)
                    MedicalCertificatePdfGenerator.Print(c);
                else ShowWarning("Please select a certificate!");
            };

            var btnDelete = MakeBtn("🗑️  Delete", DangerColor);
            btnDelete.Click += (s, e) =>
            {
                if (_currentRole != "Superadmin")
                { ShowWarning("Only Superadmin can delete!"); return; }
                if (dgvMedCert.CurrentRow?.DataBoundItem is MedicalCertificate c)
                    if (MessageBox.Show($"Delete certificate {c.CertNo}?", "Confirm",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        _medCertDAL.Delete(c.CertID);
                        LoadMedCerts();
                    }
            };

            flow.Controls.AddRange(new Control[] { btnNew, btnPrint, btnDelete });
            toolbar.Controls.Add(flow);

            dgvMedCert = MakeGrid();
            panel.Controls.Add(dgvMedCert);
            panel.Controls.Add(toolbar);
            tab.Controls.Add(panel);
        }

        private void LoadMedCerts()
        {
            dgvMedCert.DataSource = _medCertDAL.GetByPatient(_patient.PatientID);
        }
        private Panel MakeToolbar() => new Panel
        {
            Dock = DockStyle.Top,
            Height = 52,
            BackColor = Color.White,
            Padding = new Padding(8)
        };

        private FlowLayoutPanel MakeBtnFlow() => new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.White
        };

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

        private DataGridView MakeGrid() => new DataGridView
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
    }
}