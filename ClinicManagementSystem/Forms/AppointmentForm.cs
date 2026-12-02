using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Models;

namespace ClinicManagementSystem.Forms
{
    public class AppointmentForm : Form
    {
        private readonly AppointmentDAL _dal = new();
        private readonly PatientDAL _patientDAL = new();
        private readonly DoctorDAL _doctorDAL = new();

        private readonly Appointment? _existing;

        private ComboBox cboPatient = new();
        private ComboBox cboDoctor = new();
        private DateTimePicker dtpDate = new();
        private TextBox txtReason = new();
        private TextBox txtNotes = new();
        private ComboBox cboStatus = new();

        // Add mode
        public AppointmentForm(DateTime? preselectedDate = null)
        {
            _existing = null;
            BuildUI("Add Appointment", preselectedDate ?? DateTime.Now);
        }

        // Edit mode
        public AppointmentForm(Appointment existing)
        {
            _existing = existing;
            BuildUI("Edit Appointment", existing.AppointmentDate);
        }
        public AppointmentForm(int patientID) : this()
        {
            // Pre-select patient
            if (cboPatient != null)
                cboPatient.SelectedValue = patientID;
        }
        private void BuildUI(string title, DateTime date)
        {
            this.Text = title;
            this.Size = new Size(450, 420);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            // Header
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(30, 41, 59)
            };
            header.Controls.Add(new Label
            {
                Text = _existing == null
                    ? "➕  New Appointment"
                    : "✏️  Edit Appointment",
                Font = new Font("Leelawadee UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0)
            });

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Padding = new Padding(15, 10, 15, 10),
                AutoSize = true
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            // Patient
            var patients = _patientDAL.GetAllPatients();
            cboPatient.DataSource = patients;
            cboPatient.DisplayMember = "FullName";
            cboPatient.ValueMember = "PatientID";
            cboPatient.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPatient.Font = new Font("Leelawadee UI", 9);

            // Doctor
            var doctors = _doctorDAL.GetAllDoctors();
            cboDoctor.DataSource = doctors;
            cboDoctor.DisplayMember = "FullName";
            cboDoctor.ValueMember = "DoctorID";
            cboDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDoctor.Font = new Font("Leelawadee UI", 9);

            // Date
            dtpDate.Format = DateTimePickerFormat.Custom;
            dtpDate.CustomFormat = "yyyy-MM-dd HH:mm";
            dtpDate.ShowUpDown = true;
            dtpDate.Value = date;
            dtpDate.Font = new Font("Leelawadee UI", 9);

            // Reason
            txtReason.Font = new Font("Leelawadee UI", 9);

            // Notes
            txtNotes.Font = new Font("Leelawadee UI", 9);

            // Status (edit mode only)
            cboStatus.Items.AddRange(new[] { "Scheduled", "Completed", "Cancelled" });
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Font = new Font("Leelawadee UI", 9);
            cboStatus.SelectedIndex = 0;

            AddRow(layout, "Patient *", cboPatient);
            AddRow(layout, "Doctor *", cboDoctor);
            AddRow(layout, "Date & Time *", dtpDate);
            AddRow(layout, "Reason", txtReason);
            AddRow(layout, "Notes", txtNotes);

            if (_existing != null)
                AddRow(layout, "Status", cboStatus);

            // Pre-fill if editing
            if (_existing != null)
            {
                cboPatient.SelectedValue = _existing.PatientID;
                cboDoctor.SelectedValue = _existing.DoctorID;
                txtReason.Text = _existing.Reason;
                txtNotes.Text = _existing.Notes;
                cboStatus.SelectedItem = _existing.Status;
            }

            // Footer buttons
            var btnSave = new Button
            {
                Text = _existing == null ? "💾  Save" : "💾  Update",
                Width = 110,
                Height = 35,
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold)
            };
            var btnCancel = new Button
            {
                Text = "Cancel",
                Width = 90,
                Height = 35,
                Font = new Font("Leelawadee UI", 9)
            };
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            var btnPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                Dock = DockStyle.Bottom,
                Height = 50,
                Padding = new Padding(10, 8, 10, 8),
                BackColor = Color.FromArgb(248, 250, 252)
            };
            btnPanel.Controls.AddRange(new Control[] { btnCancel, btnSave });

            this.Controls.Add(layout);
            this.Controls.Add(btnPanel);
            this.Controls.Add(header);
        }

        private void AddRow(TableLayoutPanel layout, string label, Control control)
        {
            control.Width = 240;
            layout.Controls.Add(new Label
            {
                Text = label,
                TextAlign = ContentAlignment.MiddleRight,
                Width = 120,
                Height = 32,
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(71, 85, 105)
            });
            layout.Controls.Add(control);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (cboPatient.SelectedItem == null || cboDoctor.SelectedItem == null)
            {
                MessageBox.Show("Please select patient and doctor!",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_existing == null)
            {
                // ── ADD MODE ──
                var a = new Appointment
                {
                    PatientID = (int)cboPatient.SelectedValue!,
                    DoctorID = (int)cboDoctor.SelectedValue!,
                    AppointmentDate = dtpDate.Value,
                    Reason = txtReason.Text.Trim(),
                    Status = "Scheduled",
                    Notes = txtNotes.Text.Trim()
                };
                int newID = _dal.AddAppointment(a);

                // Auto sync to Google Calendar if connected
                if (Database.GoogleCalendarService.IsConnected)
                {
                    _ = Task.Run(async () =>
                    {
                        a.AppointmentID = newID;
                        var gid = await Database.GoogleCalendarService.CreateEventAsync(a);
                        if (gid != null)
                            _dal.SaveGoogleEventID(newID, gid);
                    });
                }
            }
            else
            {
                // ── EDIT MODE ──
                var a = new Appointment
                {
                    AppointmentID = _existing.AppointmentID,
                    PatientID = (int)cboPatient.SelectedValue!,
                    DoctorID = (int)cboDoctor.SelectedValue!,
                    AppointmentDate = dtpDate.Value,
                    Reason = txtReason.Text.Trim(),
                    Status = cboStatus.SelectedItem?.ToString() ?? "Scheduled",
                    Notes = txtNotes.Text.Trim()
                };
                _dal.UpdateAppointment(a);

                // Auto sync update to Google Calendar if connected
                if (Database.GoogleCalendarService.IsConnected &&
                    !string.IsNullOrEmpty(_existing.GoogleEventID))
                {
                    _ = Task.Run(async () =>
                    {
                        await Database.GoogleCalendarService
                            .UpdateEventAsync(_existing.GoogleEventID!, a);
                    });
                }
            }

            DialogResult = DialogResult.OK;
            Close();
        }

    }
}