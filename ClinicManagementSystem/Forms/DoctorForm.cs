using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Models;

namespace ClinicManagementSystem.Forms
{
    public class DoctorForm : Form
    {
        private readonly DoctorDAL _dal = new();
        private readonly Doctor? _existing;

        private TextBox txtName = new();
        private TextBox txtSpecialty = new();
        private TextBox txtPhone = new();
        private TextBox txtEmail = new();

        public DoctorForm(Doctor? doctor = null)
        {
            _existing = doctor;
            this.Text = doctor == null ? "Add Doctor" : "Edit Doctor";
            this.Size = new Size(400, 300);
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

            AddRow(layout, "Full Name *", txtName);
            AddRow(layout, "Specialty", txtSpecialty);
            AddRow(layout, "Phone", txtPhone);
            AddRow(layout, "Email", txtEmail);

            var btnSave = new Button { Text = "💾 Save", Width = 100, Height = 35, BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnCancel = new Button { Text = "Cancel", Width = 100, Height = 35 };
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            var btnPanel = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Bottom, Height = 45, Padding = new Padding(10, 5, 10, 5) };
            btnPanel.Controls.AddRange(new Control[] { btnCancel, btnSave });

            if (doctor != null)
            {
                txtName.Text = doctor.FullName;
                txtSpecialty.Text = doctor.Specialty;
                txtPhone.Text = doctor.Phone;
                txtEmail.Text = doctor.Email;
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

            var d = new Doctor
            {
                FullName = txtName.Text.Trim(),
                Specialty = txtSpecialty.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
            };

            if (_existing == null)
                _dal.AddDoctor(d);
            else
            {
                d.DoctorID = _existing.DoctorID;
                _dal.UpdateDoctor(d);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}