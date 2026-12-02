using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;

namespace ClinicManagementSystem.Forms
{
    public class MedicalCertificateForm : Form
    {
        private readonly MedicalCertificateDAL _dal = new();
        private readonly PatientDAL _patDAL = new();
        private readonly DoctorDAL _docDAL = new();
        private readonly Patient? _preselectedPatient;

        // Fields
        private ComboBox cboPatient = new();
        private ComboBox cboDoctor = new();
        private DateTimePicker dtpExam = new();
        private TextBox txtDiag = new();
        private TextBox txtDiagTh = new();
        private NumericUpDown nudDays = new();
        private DateTimePicker dtpFrom = new();
        private DateTimePicker dtpTo = new();
        private ComboBox cboPurpose = new();
        private TextBox txtBP = new();
        private TextBox txtPulse = new();
        private TextBox txtWeight = new();
        private TextBox txtHeight = new();
        private TextBox txtTemp = new();
        private TextBox txtRemarks = new();
        private TextBox txtRemarksTh = new();
        private Label lblCertNo = new();

        public MedicalCertificate? IssuedCert { get; private set; }

        public MedicalCertificateForm(Patient? patient = null)
        {
            _preselectedPatient = patient;
            Text = "📄  Medical Certificate / ใบรับรองแพทย์";
            Size = new Size(750, 700);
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
                Text = "📄  Medical Certificate / ใบรับรองแพทย์",
                Font = new Font("Leelawadee UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            });

            // Cert No bar
            var pnlCertNo = new Panel
            {
                Dock = DockStyle.Top,
                Height = 35,
                BackColor = Color.FromArgb(241, 245, 249),
                Padding = new Padding(15, 8, 0, 0)
            };
            lblCertNo = new Label
            {
                Text = "Cert No: Loading...",
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                AutoSize = true
            };
            pnlCertNo.Controls.Add(lblCertNo);

            // Scroll panel for all fields
            var scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(15, 10, 15, 10)
            };

            var layout = new TableLayoutPanel
            {
                ColumnCount = 2,
                AutoSize = true,
                Width = 700,
                Padding = new Padding(0)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            // Patient & Doctor
            cboPatient = MakeCombo();
            cboDoctor = MakeCombo();
            dtpExam = MakeDatePicker();
            cboPurpose = MakeCombo();
            cboPurpose.Items.AddRange(new[] {
                "Sick Leave", "General Purpose", "Insurance",
                "School/University", "Work Permit", "Driving License", "Other" });
            cboPurpose.SelectedIndex = 0;

            layout.Controls.Add(MakeField("Patient / คนไข้", cboPatient), 0, 0);
            layout.Controls.Add(MakeField("Doctor / แพทย์", cboDoctor), 1, 0);
            layout.Controls.Add(MakeField("Exam Date / วันตรวจ", dtpExam), 0, 1);
            layout.Controls.Add(MakeField("Purpose / วัตถุประสงค์", cboPurpose), 1, 1);

            // Vitals section
            var lblVitals = MakeSectionLabel("🩺  Vital Signs / สัญญาณชีพ");
            layout.Controls.Add(lblVitals, 0, 2);
            layout.SetColumnSpan(lblVitals, 2);

            txtBP = MakeTextBox(); txtPulse = MakeTextBox();
            txtWeight = MakeTextBox(); txtHeight = MakeTextBox();
            txtTemp = MakeTextBox();

            layout.Controls.Add(MakeField("Blood Pressure / ความดัน (mmHg)", txtBP), 0, 3);
            layout.Controls.Add(MakeField("Pulse / ชีพจร (bpm)", txtPulse), 1, 3);
            layout.Controls.Add(MakeField("Weight / น้ำหนัก (kg)", txtWeight), 0, 4);
            layout.Controls.Add(MakeField("Height / ส่วนสูง (cm)", txtHeight), 1, 4);
            layout.Controls.Add(MakeField("Temperature / อุณหภูมิ (°C)", txtTemp), 0, 5);

            // Diagnosis section
            var lblDiag = MakeSectionLabel("📋  Diagnosis / การวินิจฉัย");
            layout.Controls.Add(lblDiag, 0, 6);
            layout.SetColumnSpan(lblDiag, 2);

            txtDiag = MakeTextBox(60);
            txtDiagTh = MakeTextBox(60);

            layout.Controls.Add(MakeField("Diagnosis (English)", txtDiag), 0, 7);
            layout.Controls.Add(MakeField("การวินิจฉัย (ภาษาไทย)", txtDiagTh), 1, 7);

            // Rest days section
            var lblRest = MakeSectionLabel("🛏️  Rest Period / ระยะพักฟื้น");
            layout.Controls.Add(lblRest, 0, 8);
            layout.SetColumnSpan(lblRest, 2);

            nudDays = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 365,
                Value = 0,
                Font = new Font("Leelawadee UI", 9),
                Dock = DockStyle.Fill
            };
            nudDays.ValueChanged += (s, e) =>
            {
                if (nudDays.Value > 0)
                {
                    dtpFrom.Value = DateTime.Today;
                    dtpTo.Value = DateTime.Today.AddDays((double)nudDays.Value - 1);
                }
            };

            dtpFrom = MakeDatePicker();
            dtpTo = MakeDatePicker();

            layout.Controls.Add(MakeField("Rest Days / จำนวนวันพัก", nudDays), 0, 9);
            layout.Controls.Add(MakeField("From / ตั้งแต่วันที่", dtpFrom), 0, 10);
            layout.Controls.Add(MakeField("To / ถึงวันที่", dtpTo), 1, 10);

            // Remarks section
            var lblRem = MakeSectionLabel("📝  Remarks / หมายเหตุ");
            layout.Controls.Add(lblRem, 0, 11);
            layout.SetColumnSpan(lblRem, 2);

            txtRemarks = MakeTextBox(80);
            txtRemarksTh = MakeTextBox(80);

            layout.Controls.Add(MakeField("Remarks (English)", txtRemarks), 0, 12);
            layout.Controls.Add(MakeField("หมายเหตุ (ภาษาไทย)", txtRemarksTh), 1, 12);

            scroll.Controls.Add(layout);

            // Footer
            var footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 55,
                BackColor = Color.FromArgb(248, 250, 252)
            };

            var btnPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 320,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 10, 15, 0),
                WrapContents = false
            };

            var btnCancel = new Button
            {
                Text = "Cancel",
                Size = new Size(100, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = Color.FromArgb(71, 85, 105),
                Font = new Font("Leelawadee UI", 9),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 8, 0)
            };
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            var btnSave = new Button
            {
                Text = "✅  Issue Certificate",
                Size = new Size(170, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnPanel.Controls.Add(btnCancel);
            btnPanel.Controls.Add(btnSave);
            footer.Controls.Add(btnPanel);

            Controls.AddRange(new Control[] { scroll, pnlCertNo, header, footer });
        }

        private void LoadData()
        {
            lblCertNo.Text = $"Cert No: {_dal.GenerateCertNo()}";

            cboPatient.DataSource = _patDAL.GetAllPatients();
            cboPatient.DisplayMember = "FullName";
            cboPatient.ValueMember = "PatientID";

            cboDoctor.DataSource = _docDAL.GetAllDoctors();
            cboDoctor.DisplayMember = "FullName";
            cboDoctor.ValueMember = "DoctorID";
            cboDoctor.SelectedValue = 5; // Default: นายแพทย์พัฒนา เต็งอำนวย

            if (_preselectedPatient != null)
            {
                cboPatient.SelectedValue = _preselectedPatient.PatientID;
                cboPatient.Enabled = false;
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (cboPatient.SelectedItem is not Patient pat)
            { MessageBox.Show("Please select a patient!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (cboDoctor.SelectedItem is not Doctor doc)
            { MessageBox.Show("Please select a doctor!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (string.IsNullOrWhiteSpace(txtDiag.Text))
            { MessageBox.Show("Please enter diagnosis!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            var cert = new MedicalCertificate
            {
                CertNo = _dal.GenerateCertNo(),
                PatientID = pat.PatientID,
                DoctorID = doc.DoctorID,
                ExamDate = dtpExam.Value,
                Diagnosis = txtDiag.Text.Trim(),
                DiagnosisTh = txtDiagTh.Text.Trim(),
                RestDays = (int)nudDays.Value,
                RestFrom = nudDays.Value > 0 ? dtpFrom.Value : null,
                RestTo = nudDays.Value > 0 ? dtpTo.Value : null,
                Purpose = cboPurpose.SelectedItem?.ToString() ?? "",
                BloodPressure = txtBP.Text.Trim(),
                Pulse = txtPulse.Text.Trim(),
                Weight = txtWeight.Text.Trim(),
                Height = txtHeight.Text.Trim(),
                Temperature = txtTemp.Text.Trim(),
                Remarks = txtRemarks.Text.Trim(),
                RemarksTh = txtRemarksTh.Text.Trim()
            };

            int newID = _dal.Create(cert, 1);
            cert.CertID = newID;
            IssuedCert = _dal.GetByID(newID);

            DialogResult = DialogResult.OK;
            Close();
        }

        // ── Helpers ──────────────────────────────────────
        private ComboBox MakeCombo() => new()
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Leelawadee UI", 9)
        };

        private TextBox MakeTextBox(int height = 28) => new()
        {
            Dock = DockStyle.Fill,
            Font = new Font("Leelawadee UI", 9),
            Height = height,
            Multiline = height > 30
        };

        private DateTimePicker MakeDatePicker() => new()
        {
            Dock = DockStyle.Fill,
            Format = DateTimePickerFormat.Short,
            Font = new Font("Leelawadee UI", 9),
            Value = DateTime.Today
        };

        private Label MakeSectionLabel(string text) => new()
        {
            Text = text,
            Font = new Font("Leelawadee UI", 10, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Dock = DockStyle.Fill,
            Height = 32,
            Padding = new Padding(0, 10, 0, 0)
        };

        private Panel MakeField(string label, Control ctrl)
        {
            var p = new Panel { Dock = DockStyle.Fill, Padding = new Padding(5, 3, 5, 3), Height = 60 };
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