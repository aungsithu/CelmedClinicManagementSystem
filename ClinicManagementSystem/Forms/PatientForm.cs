using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Models;

namespace ClinicManagementSystem.Forms
{
    public class PatientForm : Form
    {
        private readonly PatientDAL _dal = new();
        private readonly Patient? _existing;

        private TextBox txtName = new();
        private DateTimePicker dtpDOB = new();
        private ComboBox cboGender = new();
        private TextBox txtPhone = new();
        private TextBox txtEmail = new();
        private TextBox txtAddress = new();
        private ComboBox cboBloodType = new();

        public PatientForm(Patient? patient = null)
        {
            _existing = patient;
            this.Text = patient == null ? "Add Patient" : "Edit Patient";
            this.Size = new Size(420, 420);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Padding = new Padding(15),
                AutoSize = true
            };

            cboGender.Items.AddRange(new[] { "Male", "Female", "Other" });
            cboBloodType.Items.AddRange(new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });

            AddRow(layout, "Full Name *", txtName);
            AddRow(layout, "Date of Birth", dtpDOB);
            AddRow(layout, "Gender", cboGender);
            AddRow(layout, "Phone", txtPhone);
            AddRow(layout, "Email", txtEmail);
            AddRow(layout, "Address", txtAddress);
            AddRow(layout, "Blood Type", cboBloodType);

            var btnSave = new Button { Text = "💾 Save", Width = 100, Height = 35, BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnCancel = new Button { Text = "Cancel", Width = 100, Height = 35 };
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            var btnPanel = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Bottom, Height = 45, Padding = new Padding(10, 5, 10, 5) };
            btnPanel.Controls.AddRange(new Control[] { btnCancel, btnSave });

            if (patient != null)
            {
                txtName.Text = patient.FullName;
                dtpDOB.Value = patient.DateOfBirth ?? DateTime.Today;
                cboGender.Text = patient.Gender;
                txtPhone.Text = patient.Phone;
                txtEmail.Text = patient.Email;
                txtAddress.Text = patient.Address;
                cboBloodType.Text = patient.BloodType;
            }

            this.Controls.Add(layout);
            this.Controls.Add(btnPanel);
        }

        private void AddRow(TableLayoutPanel layout, string label, Control control)
        {
            control.Width = 220;
            layout.Controls.Add(new Label { Text = label, TextAlign = ContentAlignment.MiddleRight, Width = 120, Height = 30 });
            layout.Controls.Add(control);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Full name is required!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var p = new Patient
            {
                FullName = txtName.Text.Trim(),
                DateOfBirth = dtpDOB.Value.Date,
                Gender = cboGender.Text,
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                BloodType = cboBloodType.Text,
            };

            if (_existing == null)
                _dal.AddPatient(p);
            else
            {
                p.PatientID = _existing.PatientID;
                _dal.UpdatePatient(p);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}