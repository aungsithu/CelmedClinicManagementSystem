using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Models;

namespace ClinicManagementSystem.Forms
{
    public class LabOrderForm : Form
    {
        private readonly LabOrderDAL _dal = new();
        private readonly PatientDAL _patDAL = new();
        private readonly DoctorDAL _docDAL = new();

        private ComboBox cboPatient = new();
        private ComboBox cboDoctor = new();
        private ComboBox cboCategory = new();
        private TextBox txtNotes = new();
        private Label lblOrderNo = new();
        private Label lblTotal = new();
        private DataGridView _dgvTests = new();
        private List<LabTest> _filteredTests = new();

        private CheckedListBox clbTests = new();
        private List<LabTest> _allTests = new();

        public List<LabTest> SelectedTests { get; private set; } = new();
        public LabOrder? CreatedOrder { get; private set; }

        private readonly Patient? _preselectedPatient;

        public LabOrderForm(Patient? preselectedPatient = null)
        {
            _preselectedPatient = preselectedPatient;

            Text = "🧪  New Lab Order / สั่งตรวจแล็บ";
            Size = new Size(750, 650);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            BuildUI();
            LoadData();
        }


        private void BuildUI()
        {
            // Header
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(30, 41, 59)
            };
            header.Controls.Add(new Label
            {
                Text = "🧪  New Lab Order",
                Font = new Font("Leelawadee UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            });

            // Order No
            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(15, 10, 15, 0) };
            lblOrderNo = new Label
            {
                Text = "Order No: Loading...",
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                AutoSize = true,
                Location = new Point(15, 12)
            };
            pnlTop.Controls.Add(lblOrderNo);

            // Fields
            var pnlFields = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 120,
                ColumnCount = 2,
                Padding = new Padding(15, 5, 15, 5)
            };
            pnlFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            pnlFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            cboPatient = MakeCombo(); cboDoctor = MakeCombo();
            txtNotes = new TextBox { Font = new Font("Leelawadee UI", 9), Dock = DockStyle.Fill };

            pnlFields.Controls.Add(MakeField("Patient / คนไข้", cboPatient), 0, 0);
            pnlFields.Controls.Add(MakeField("Doctor / แพทย์", cboDoctor), 1, 0);
            pnlFields.Controls.Add(MakeField("Notes / หมายเหตุ", txtNotes), 0, 1);

            // Category filter
            var pnlCat = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(15, 8, 15, 0) };
            cboCategory = new ComboBox
            {
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Leelawadee UI", 9),
                Location = new Point(15, 8)
            };
            cboCategory.SelectedIndexChanged += (s, e) => FilterTests();
            pnlCat.Controls.Add(new Label
            {
                Text = "Filter by category:",
                Location = new Point(15, 11),
                AutoSize = true,
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(71, 85, 105)
            });
            cboCategory.Location = new Point(130, 8);
            pnlCat.Controls.Add(cboCategory);

            // Test checklist
            var pnlTests = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15, 5, 15, 5) };
            pnlTests.Controls.Add(new Label
            {
                Text = "Select Tests / เลือกรายการตรวจ:",
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 25,
                ForeColor = Color.FromArgb(30, 41, 59)
            });

            // Search box
            var txtSearch = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Leelawadee UI", 9),
                PlaceholderText = "🔍  Search test name or code..."
            };
            txtSearch.TextChanged += (s, e) => FilterTests(txtSearch.Text);

            // Use DataGridView instead of CheckedListBox
            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                EnableHeadersVisualStyles = false,
                Font = new Font("Leelawadee UI", 9),
                GridColor = Color.FromArgb(226, 232, 240),
                RowTemplate = { Height = 34 }
            };
            dgv.Columns.Add(new DataGridViewCheckBoxColumn
            {
                HeaderText = "✓",
                Width = 35,
                Name = "chk"
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Code",
                DataPropertyName = "TestCode",
                Width = 80
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Test Name",
                DataPropertyName = "TestName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Category",
                DataPropertyName = "Category",
                Width = 110
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Price (฿)",
                DataPropertyName = "Price",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N2",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                // Toggle checkbox on ANY cell click in the row
                bool cur = (bool)(_dgvTests.Rows[e.RowIndex].Cells["chk"].Value ?? false);
                _dgvTests.Rows[e.RowIndex].Cells["chk"].Value = !cur;
                UpdateTotal(_dgvTests);
            };

            // Store dgv reference at class level — add field at top of class:
            // private DataGridView _dgvTests = new();
            _dgvTests = dgv;

            pnlTests.Controls.Add(dgv);
            pnlTests.Controls.Add(txtSearch);

            // Footer
            var footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 55,
                BackColor = Color.FromArgb(248, 250, 252)
            };
            lblTotal = new Label
            {
                Text = "Total: ฿0.00",
                Font = new Font("Leelawadee UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(15, 15),
                AutoSize = true
            };

            var btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(430, 12),
                Size = new Size(90, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = Color.FromArgb(71, 85, 105),
                Font = new Font("Leelawadee UI", 9),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            var btnSave = new Button
            {
                Text = "✅  Create Order",
                Location = new Point(530, 12),
                Size = new Size(150, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            footer.Controls.AddRange(new Control[] { lblTotal, btnCancel, btnSave });

            Controls.AddRange(new Control[]
            {
                pnlTests, pnlCat, pnlFields, pnlTop, header, footer
            });
        }

        private void LoadData()
        {
            // Order No
            lblOrderNo.Text = $"Order No: {_dal.GenerateOrderNo()}";

            // Patients
            cboPatient.DataSource = _patDAL.GetAllPatients();
            cboPatient.DisplayMember = "FullName";
            cboPatient.ValueMember = "PatientID";

            // Doctors
            cboDoctor.DataSource = _docDAL.GetAllDoctors();
            cboDoctor.DisplayMember = "FullName";
            cboDoctor.ValueMember = "DoctorID";

            // Tests
            _allTests = _dal.GetAllLabTests();

            // Categories
            var cats = _dal.GetCategories();
            cboCategory.DataSource = cats;

            FilterTests();

            // ← ADD THIS BLOCK at the end:
            if (_preselectedPatient != null)
            {
                cboPatient.SelectedValue = _preselectedPatient.PatientID;
                cboPatient.Enabled = false; // lock — can't switch patient when opened from patient page
            }
        }

        private void FilterTests(string search = "")
        {
            var cat = cboCategory.SelectedItem?.ToString() ?? "All";

            _filteredTests = _allTests
                .Where(t =>
                    (cat == "All" || t.Category == cat) &&
                    (string.IsNullOrEmpty(search) ||
                     t.TestName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                     t.TestCode.Contains(search, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            _dgvTests.Rows.Clear();
            foreach (var t in _filteredTests)
            {
                int i = _dgvTests.Rows.Add(false, t.TestCode, t.TestName, t.Category, t.Price);
                _dgvTests.Rows[i].Tag = t; // store LabTest object in row tag
            }
            UpdateTotal(_dgvTests);
        }

        private void UpdateTotal(DataGridView dgv)
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if ((bool)(row.Cells["chk"].Value ?? false) && row.Tag is LabTest t)
                    total += t.Price;
            }
            lblTotal.Text = $"Total: ฿{total:N2}";
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (cboPatient.SelectedItem is not Patient pat)
            { MessageBox.Show("Please select a patient!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (cboDoctor.SelectedItem is not Doctor doc)
            { MessageBox.Show("Please select a doctor!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            SelectedTests = _dgvTests.Rows
                .OfType<DataGridViewRow>()
                .Where(r => (bool)(r.Cells["chk"].Value ?? false) && r.Tag is LabTest)
                .Select(r => (LabTest)r.Tag!)
                .ToList();

            if (SelectedTests.Count == 0)
            { MessageBox.Show("Please select at least one test!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            var order = new LabOrder
            {
                OrderNo = _dal.GenerateOrderNo(),
                PatientID = pat.PatientID,
                DoctorID = doc.DoctorID,
                Notes = txtNotes.Text.Trim()
            };

            int newID = _dal.CreateOrder(order, SelectedTests, 1);
            order.LabOrderID = newID;
            CreatedOrder = order;

            DialogResult = DialogResult.OK;
            Close();
        }

        private ComboBox MakeCombo() => new()
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Leelawadee UI", 9)
        };

        private Panel MakeField(string label, Control ctrl)
        {
            var p = new Panel { Dock = DockStyle.Fill, Padding = new Padding(5) };
            p.Controls.Add(ctrl);
            p.Controls.Add(new Label
            {
                Text = label,
                Dock = DockStyle.Top,
                Height = 20,
                Font = new Font("Leelawadee UI", 8),
                ForeColor = Color.FromArgb(100, 116, 139)
            });
            return p;
        }
    }
}