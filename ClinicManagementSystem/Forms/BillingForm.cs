using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Models;
using Guna.UI2.WinForms;

namespace ClinicManagementSystem.Forms
{
    public class BillingForm : Form
    {
        private readonly BillingDAL _dal = new();
        private readonly AppointmentDAL _appointmentDAL = new();

        private ComboBox cboAppointment = new();
        private TextBox txtAmount = new();
        private TextBox txtPaid = new();
        private ComboBox cboStatus = new();
        private ComboBox cboPayStatus = new();   // NEW: Pending / Paid / Waived

        private List<Appointment> _appointments = new();

        public BillingForm()
        {
            this.Text = "Add Bill";
            this.Size = new Size(450, 360);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Leelawadee UI", 10);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Padding = new Padding(15),
                AutoSize = true
            };

            _appointments = _appointmentDAL.GetAppointments();
            cboAppointment.DataSource = _appointments;
            cboAppointment.DisplayMember = "PatientName";
            cboAppointment.ValueMember = "AppointmentID";
            cboAppointment.Width = 220;

            // Billing type status (Unpaid/Partial/Paid)
            cboStatus.Items.AddRange(new[] { "Unpaid", "Partial", "Paid" });
            cboStatus.Text = "Unpaid";

            // Payment status — THIS controls stock deduction
            cboPayStatus.Items.AddRange(new[] { "Pending", "Paid", "Waived" });
            cboPayStatus.SelectedIndex = 0; // default = Pending
            cboPayStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPayStatus.Width = 220;
            cboPayStatus.Font = new Font("Leelawadee UI", 10);

            // Highlight pay status combobox
            cboPayStatus.SelectedIndexChanged += (s, e) =>
            {
                cboPayStatus.BackColor =
                    cboPayStatus.Text == "Paid" ? Color.FromArgb(240, 253, 244) :
                    cboPayStatus.Text == "Pending" ? Color.FromArgb(255, 251, 235) :
                    Color.FromArgb(241, 245, 249);
            };

            AddRow(layout, "Appointment *", cboAppointment);
            AddRow(layout, "Amount *", txtAmount);
            AddRow(layout, "Paid Amount", txtPaid);
            AddRow(layout, "Status", cboStatus);
            AddRow(layout, "💰 Payment Status", cboPayStatus);  // NEW ROW

            // Info label
            var lblInfo = new Label
            {
                Text = "ℹ️  Stock deducts only when Payment Status = Paid",
                Font = new Font("Leelawadee UI", 8),
                ForeColor = Color.FromArgb(100, 116, 139),
                Dock = DockStyle.Bottom,
                Height = 24,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var btnSave = new Guna2Button
            {
                Text = "💾  Save",
                Width = 100,
                Height = 35,
                FillColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            var btnCancel = new Button
            {
                Text = "Cancel",
                Width = 100,
                Height = 35,
                Font = new Font("Leelawadee UI", 10)
            };
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            var btnPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                Dock = DockStyle.Bottom,
                Height = 50,
                Padding = new Padding(10, 7, 10, 7)
            };
            btnPanel.Controls.AddRange(new Control[] { btnCancel, btnSave });

            this.Controls.Add(layout);
            this.Controls.Add(lblInfo);
            this.Controls.Add(btnPanel);
        }

        private void AddRow(TableLayoutPanel layout, string label, Control control)
        {
            control.Width = 220;
            layout.Controls.Add(new Label
            {
                Text = label,
                TextAlign = ContentAlignment.MiddleRight,
                Width = 120,
                Height = 30
            });
            layout.Controls.Add(control);
        }

        public BillingForm(Patient patient) : this()
        {
            // Pre-select patient's appointment if exists
            var appt = _appointments.FirstOrDefault(a => a.PatientID == patient.PatientID);
            if (appt != null)
                cboAppointment.SelectedValue = appt.AppointmentID;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (cboAppointment.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtAmount.Text))
            {
                MessageBox.Show("Please fill required fields!",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                MessageBox.Show("Invalid amount!",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal.TryParse(txtPaid.Text, out decimal paid);
            var appt = (Appointment)cboAppointment.SelectedItem!;

            var b = new Billing
            {
                AppointmentID = appt.AppointmentID,
                PatientID = appt.PatientID,
                Amount = amount,
                PaidAmount = paid,
                Status = cboStatus.Text,
                PaymentStatus = cboPayStatus.Text   // Pending / Paid / Waived
            };

            _dal.AddBilling(b);

            // If staff sets Paid immediately → deduct stock right now
            if (cboPayStatus.Text == "Paid")
            {
                DeductStockForPatient(appt.PatientID, b);
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void DeductStockForPatient(int patientID, Billing bill)
        {
            try
            {
                var prescDAL = new PrescriptionDAL();
                var drugDAL = new DrugDAL();
                var pending = prescDAL.GetPendingDrugDeductions(patientID);

                foreach (var rx in pending)
                {
                    bool ok = drugDAL.DeductStock(
                        rx.DrugID,
                        rx.DrugQty,
                        $"BILL-DIRECT");

                    if (ok)
                        prescDAL.MarkStockDeducted(rx.PrescriptionID);
                }
            }
            catch { /* silent — stock can be adjusted manually */ }
        }
    }
}