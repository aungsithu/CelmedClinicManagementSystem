using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Models;
using Guna.UI2.WinForms;

namespace ClinicManagementSystem.Forms
{
    public class PatientPrescriptionsForm : Form
    {
        private readonly PrescriptionDAL _dal;
        private readonly Patient _patient;
        private readonly string _currentRole;
        private DataGridView dgv = new();

        public PatientPrescriptionsForm(Patient patient, string currentRole)
        {
            _patient = patient;
            _currentRole = currentRole;
            _dal = new PrescriptionDAL();

            this.Text = $"💊 Prescriptions — {patient.FullName}";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Segoe UI", 10);

            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            // Header
            var headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(30, 41, 59)
            };

            var lblTitle = new Label
            {
                Text = $"💊  ใบสั่งยา / Prescriptions",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Dock = DockStyle.Left,
                Width = 400,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0)
            };

            var lblPatient = new Label
            {
                Text = $"ผู้ป่วย / Patient: {_patient.FullName}",
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 10),
                Dock = DockStyle.Right,
                Width = 350,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 15, 0)
            };

            headerPanel.Controls.Add(lblPatient);
            headerPanel.Controls.Add(lblTitle);

            // Toolbar
            var toolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            var btnFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.White
            };

            if (_currentRole == "Superadmin" || _currentRole == "Admin")
            {
                var btnAdd = MakeBtn("➕  เพิ่มยา / Add", Color.FromArgb(33, 150, 243));
                btnAdd.Click += (s, e) =>
                {
                    var f = new PrescriptionForm(_patient.PatientID, _patient.FullName);
                    if (f.ShowDialog() == DialogResult.OK) LoadData();
                };

                var btnEdit = MakeBtn("✏️  แก้ไข / Edit", Color.FromArgb(255, 152, 0));
                btnEdit.Click += (s, e) =>
                {
                    if (dgv.CurrentRow?.DataBoundItem is Prescription p)
                    {
                        var f = new PrescriptionForm(_patient.PatientID, _patient.FullName, p);
                        if (f.ShowDialog() == DialogResult.OK) LoadData();
                    }
                };

                btnFlow.Controls.AddRange(new Control[] { btnAdd, btnEdit });
            }

            if (_currentRole == "Superadmin")
            {
                var btnDelete = MakeBtn("🗑️  ลบ / Delete", Color.FromArgb(244, 67, 54));
                btnDelete.Click += (s, e) =>
                {
                    if (dgv.CurrentRow?.DataBoundItem is Prescription p)
                    {
                        if (MessageBox.Show(
                            $"ลบใบสั่งยา {p.MedicineName}?\nDelete prescription for {p.MedicineName}?",
                            "ยืนยัน / Confirm",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning) == DialogResult.Yes)
                        {
                            _dal.Delete(p.PrescriptionID);
                            LoadData();
                        }
                    }
                };
                btnFlow.Controls.Add(btnDelete);
            }

            // Print button for all roles
            // Print single prescription
            var btnPrint = MakeBtn("🖨️  พิมพ์ / Print", Color.FromArgb(76, 175, 80));
            btnPrint.Click += (s, e) =>
            {
                if (dgv.CurrentRow?.DataBoundItem is Prescription p)
                    PrintPrescription(p);
                else
                    MessageBox.Show("กรุณาเลือกรายการยา / Please select a prescription!",
                        "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };

            // NEW: Print drug receipt with total price
            var btnReceipt = MakeBtn("🧾  Drug Receipt", Color.FromArgb(33, 150, 243));
            btnReceipt.Click += (s, e) => PrintDrugReceipt();

            btnFlow.Controls.AddRange(new Control[] { btnPrint, btnReceipt });
            btnFlow.Controls.Add(btnPrint);

            toolbar.Controls.Add(btnFlow);

            // Grid
            dgv = new DataGridView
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
                RowTemplate = { Height = 40 },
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
                Font = new Font("Leelawadee UI", 9),
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Color.FromArgb(30, 64, 175),
            };
            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(8, 0, 0, 0),
                Font = new Font("Leelawadee UI", 9),
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Color.FromArgb(30, 64, 175),
            };

            this.Controls.Add(dgv);
            this.Controls.Add(toolbar);
            this.Controls.Add(headerPanel);
        }

        private void LoadData()
        {
            dgv.DataSource = _dal.GetByPatient(_patient.PatientID);

            // Set column widths for better readability
            if (dgv.Columns.Count == 0) return;

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.Width = col.HeaderText switch
                {
                    "MedicineName" => 220,
                    "PatientName" => 150,
                    "DoctorName" => 150,
                    "Dosage" => 100,
                    "Frequency" => 120,
                    "Duration" => 80,
                    "Instructions" => 180,
                    "Notes" => 150,
                    "PrescribedDate" => 110,
                    "PrescriptionID" => 55,
                    _ => 70
                };

                // Hide unnecessary columns
                if (col.HeaderText is "DrugID" or "DrugQty"
                    or "StockDeducted" or "AppointmentID"
                    or "PatientID" or "DoctorID")
                    col.Visible = false;
            }
        }

        private void PrintPrescription(Prescription p)
        {
            try
            {
                string path = PrescriptionPdfGenerator.Generate(p, _patient);
                if (MessageBox.Show(
                    $"บันทึกสำเร็จ / Saved!\n\n{path}\n\nเปิดเอกสาร / Open now?",
                    "สำเร็จ / Success ✅",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = path,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"เกิดข้อผิดพลาด / Error:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Guna2Button MakeBtn(string text, Color color) => new()
        {
            Text = text,
            Height = 36,
            AutoSize = true,
            FillColor = color,
            ForeColor = Color.White,
            BorderRadius = 6,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Padding = new Padding(12, 0, 12, 0),
            Margin = new Padding(0, 2, 8, 0)
        };
        private void PrintDrugReceipt()
        {
            var prescriptions = _dal.GetByPatient(_patient.PatientID)
                .Where(p => !p.StockDeducted) // only pending ones
                .ToList();

            if (prescriptions.Count == 0)
            {
                // Show all if no pending
                prescriptions = _dal.GetByPatient(_patient.PatientID).ToList();
            }

            if (prescriptions.Count == 0)
            {
                MessageBox.Show("ไม่มีรายการยา / No prescriptions found!",
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Generate PDF receipt
            try
            {
                string path = DrugReceiptPdfGenerator.Generate(_patient, prescriptions);
                if (MessageBox.Show(
                    $"✅  Drug receipt generated!\n\nOpen now?",
                    "Receipt Ready",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(
                        new System.Diagnostics.ProcessStartInfo
                        { FileName = path, UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating receipt:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}