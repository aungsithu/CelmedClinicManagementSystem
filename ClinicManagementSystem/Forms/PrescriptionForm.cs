using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Models;
using Guna.UI2.WinForms;

namespace ClinicManagementSystem.Forms
{
    public class PrescriptionForm : Form
    {
        private readonly PrescriptionDAL _dal = new();
        private readonly DoctorDAL _doctorDAL = new();
        private readonly DrugDAL _drugDAL = new();
        private readonly Prescription? _existing;
        private readonly int _patientId;
        private readonly string _patientName;

        // Drug search
        private Guna2TextBox txtDrugSearch = new();
        private ListBox lstDrugResults = new();
        private int _selectedDrugID = 0;
        private Guna2TextBox txtQty = new();
        private Label lblStockInfo = new();

        // Other fields
        private Guna2TextBox txtMedicine = new();
        private Guna2TextBox txtDosage = new();
        private ComboBox cboFrequency = new();
        private Guna2TextBox txtDuration = new();
        private Guna2TextBox txtInstructions = new();
        private Guna2TextBox txtNotes = new();
        private ComboBox cboDoctor = new();
        private DateTimePicker dtpDate = new();

        // Drug list for stock lookup
        private List<Drug> _drugs = new();

        public PrescriptionForm(int patientId, string patientName,
            Prescription? existing = null)
        {
            _patientId = patientId;
            _patientName = patientName;
            _existing = existing;

            this.Text = existing == null ? "Add Prescription" : "Edit Prescription";
            this.Size = new Size(520, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Leelawadee UI", 10);

            BuildUI();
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
            headerPanel.Controls.Add(new Label
            {
                Text = $"💊 Prescription — {_patientName}",
                ForeColor = Color.White,
                Font = new Font("Leelawadee UI", 12, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            });

            // Form content
            var formPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 15, 20, 10),
                BackColor = Color.White,
                AutoScroll = true
            };

            // Load doctors
            var doctors = _doctorDAL.GetAllDoctors();
            cboDoctor.DataSource = doctors;
            cboDoctor.DisplayMember = "FullName";
            cboDoctor.ValueMember = "DoctorID";
            cboDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDoctor.Width = 440;
            cboDoctor.Height = 36;
            cboDoctor.Font = new Font("Leelawadee UI", 10);

            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Width = 440;
            dtpDate.Font = new Font("Leelawadee UI", 10);

            // Drug autocomplete search (Thai + English)
            _drugs = _drugDAL.GetAllDrugs();

            txtDrugSearch = new Guna2TextBox
            {
                PlaceholderText = "🔍  พิมพ์ค้นหายา / Search drug (Thai/Eng)...",
                Width = 440,
                Height = 38,
                Font = new Font("Leelawadee UI", 10),
                BorderRadius = 6,
                BorderColor = Color.FromArgb(103, 58, 183),
                FillColor = Color.FromArgb(248, 250, 252)
            };

            lstDrugResults = new ListBox
            {
                Width = 440,
                Height = 0,
                Font = new Font("Leelawadee UI", 9),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false,
                BackColor = Color.White
            };

            txtDrugSearch.TextChanged += (s, e) =>
            {
                string keyword = txtDrugSearch.Text.Trim().ToLower();
                lstDrugResults.Items.Clear();

                if (string.IsNullOrEmpty(keyword))
                {
                    lstDrugResults.Visible = false;
                    lstDrugResults.Height = 0;
                    _selectedDrugID = 0;
                    lblStockInfo.Text = "";
                    return;
                }

                var matches = _drugs.Where(d =>
                    d.DrugName.ToLower().Contains(keyword) ||
                    (d.GenericName ?? "").ToLower().Contains(keyword) ||
                    (d.DrugCode ?? "").ToLower().Contains(keyword)
                ).Take(8).ToList();

                if (matches.Count == 0)
                {
                    lstDrugResults.Visible = false;
                    lstDrugResults.Height = 0;
                    _selectedDrugID = 0;
                    lblStockInfo.Text = "⚠️  ไม่พบในคลัง — บันทึกแบบ Manual";
                    lblStockInfo.ForeColor = Color.FromArgb(255, 152, 0);
                    return;
                }

                foreach (var d in matches)
                    lstDrugResults.Items.Add(
                        $"{d.DrugName}  [{d.Unit}]  ฿{d.UnitPrice:N0}  " +
                        $"Stock:{d.CurrentStock}  |ID:{d.DrugID}");

                lstDrugResults.Height = Math.Min(matches.Count * 22 + 8, 180);
                lstDrugResults.Visible = true;
                lstDrugResults.BringToFront();
            };

            lstDrugResults.Click += (s, e) =>
            {
                if (lstDrugResults.SelectedItem == null) return;
                string sel = lstDrugResults.SelectedItem.ToString()!;
                string idStr = sel.Split("|ID:").Last().Trim();
                if (int.TryParse(idStr, out int drugID))
                {
                    _selectedDrugID = drugID;
                    var drug = _drugs.FirstOrDefault(d => d.DrugID == drugID);
                    if (drug != null)
                    {
                        txtDrugSearch.Text = drug.DrugName;
                        txtMedicine.Text = drug.DrugName;
                        UpdateStockLabel(drug);
                    }
                }
                lstDrugResults.Visible = false;
                lstDrugResults.Height = 0;
            };

            // Stock info label
            lblStockInfo = new Label
            {
                Text = "",
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(76, 175, 80),
                AutoSize = true
            };

            // Qty
            SetupTxt(txtQty, "จำนวน / Quantity", 100, 38);
            txtQty.Text = "1";

            // Other fields
            SetupTxt(txtMedicine, "ชื่อยา / Medicine name *", 440, 38);
            SetupTxt(txtDosage, "ขนาดยา / Dosage (e.g. 500mg)", 440, 38);

            // Frequency dropdown
            cboFrequency.Width = 440;
            cboFrequency.Height = 38;
            cboFrequency.Font = new Font("Leelawadee UI", 10);
            cboFrequency.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFrequency.Items.AddRange(new[]
            {
                "วันละ 1 ครั้ง / 1 time per day",
                "วันละ 2 ครั้ง / 2 times per day",
                "วันละ 3 ครั้ง / 3 times per day",
                "วันละ 4 ครั้ง / 4 times per day",
                "วันละ 5 ครั้ง / 5 times per day",
                "ทุก 4 ชั่วโมง / Every 4 hours",
                "ทุก 6 ชั่วโมง / Every 6 hours",
                "ทุก 8 ชั่วโมง / Every 8 hours",
                "ทุก 12 ชั่วโมง / Every 12 hours",
                "เมื่อมีอาการ / When needed (PRN)",
                "ก่อนอาหาร / Before meals",
                "หลังอาหาร / After meals",
                "ก่อนนอน / Before bedtime",
            });
            cboFrequency.SelectedIndex = 0;
            SetupTxt(txtDuration, "ระยะเวลา / Duration (e.g. 7 วัน)", 440, 38);
            SetupTxt(txtInstructions, "วิธีใช้ / Instructions", 440, 70, true);
            SetupTxt(txtNotes, "หมายเหตุ / Notes", 440, 70, true);

            int y = 10;

            // Doctor
            formPanel.Controls.Add(MakeLabel("แพทย์ผู้สั่งยา / Doctor *", y)); y += 25;
            cboDoctor.Location = new Point(20, y);
            formPanel.Controls.Add(cboDoctor); y += 46;

            // Date
            formPanel.Controls.Add(MakeLabel("วันที่สั่งยา / Date *", y)); y += 25;
            dtpDate.Location = new Point(20, y);
            formPanel.Controls.Add(dtpDate); y += 46;

            // ── Drug from inventory ──────────────────────
            var drugHeader = new Panel
            {
                Location = new Point(20, y),
                Width = 440,
                Height = 30,
                BackColor = Color.FromArgb(237, 231, 246)
            };
            drugHeader.Controls.Add(new Label
            {
                Text = "💊  เลือกยาจากคลัง / Pick from Drug Inventory",
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(103, 58, 183),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            });
            formPanel.Controls.Add(drugHeader); y += 34;

            txtDrugSearch.Location = new Point(20, y);
            formPanel.Controls.Add(txtDrugSearch); y += 42;

            lstDrugResults.Location = new Point(20, y);
            formPanel.Controls.Add(lstDrugResults);
            lstDrugResults.BringToFront();

            // Stock info + qty on same row
            lblStockInfo.Location = new Point(20, y);
            formPanel.Controls.Add(lblStockInfo);

            var lblQty = MakeLabel("จำนวน:", y);
            lblQty.Location = new Point(260, y);
            formPanel.Controls.Add(lblQty); y += 22;

            txtQty.Location = new Point(260, y);
            formPanel.Controls.Add(txtQty); y += 48;

            // ── Manual entry ─────────────────────────────
            var manualHeader = new Panel
            {
                Location = new Point(20, y),
                Width = 440,
                Height = 30,
                BackColor = Color.FromArgb(232, 245, 253)
            };
            manualHeader.Controls.Add(new Label
            {
                Text = "📝  พิมพ์รายละเอียดยา / Manual Details",
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 150, 243),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            });
            formPanel.Controls.Add(manualHeader); y += 34;

            formPanel.Controls.Add(MakeLabel("ชื่อยา / Medicine Name *", y)); y += 22;
            txtMedicine.Location = new Point(20, y);
            formPanel.Controls.Add(txtMedicine); y += 48;

            //formPanel.Controls.Add(MakeLabel("ขนาดยา / Dosage", y)); y += 22;
            //txtDosage.Location = new Point(20, y);
            //formPanel.Controls.Add(txtDosage); y += 48;
            txtDosage.Text = "";

            formPanel.Controls.Add(MakeLabel("ความถี่ / Frequency", y)); y += 22;
            cboFrequency.Location = new Point(20, y);
            formPanel.Controls.Add(cboFrequency); y += 48;

            formPanel.Controls.Add(MakeLabel("ระยะเวลา / Duration", y)); y += 22;
            txtDuration.Location = new Point(20, y);
            formPanel.Controls.Add(txtDuration); y += 48;

            formPanel.Controls.Add(MakeLabel("วิธีใช้ / Instructions", y)); y += 22;
            txtInstructions.Location = new Point(20, y);
            formPanel.Controls.Add(txtInstructions); y += 80;

            formPanel.Controls.Add(MakeLabel("หมายเหตุ / Notes", y)); y += 22;
            txtNotes.Location = new Point(20, y);
            formPanel.Controls.Add(txtNotes); y += 80;

            // Fill existing data
            if (_existing != null)
            {
                cboDoctor.SelectedValue = _existing.DoctorID;
                dtpDate.Value = _existing.PrescribedDate;
                txtMedicine.Text = _existing.MedicineName;
                txtDosage.Text = _existing.Dosage;
                if (!string.IsNullOrEmpty(_existing.Frequency))
                {
                    int idx = cboFrequency.Items.IndexOf(_existing.Frequency);
                    cboFrequency.SelectedIndex = idx >= 0 ? idx : 0;
                }
                txtDuration.Text = _existing.Duration;
                txtInstructions.Text = _existing.Instructions;
                txtNotes.Text = _existing.Notes;
            }

            // Buttons
            var btnSave = new Guna2Button
            {
                Text = "💾  บันทึก / Save",
                Width = 140,
                Height = 40,
                FillColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            var btnCancel = new Button
            {
                Text = "ยกเลิก / Cancel",
                Width = 120,
                Height = 40,
                Font = new Font("Leelawadee UI", 10)
            };
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            var btnPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                Dock = DockStyle.Bottom,
                Height = 55,
                Padding = new Padding(15, 8, 15, 8),
                BackColor = Color.FromArgb(248, 250, 252)
            };
            btnPanel.Controls.AddRange(new Control[] { btnCancel, btnSave });

            this.Controls.Add(formPanel);
            this.Controls.Add(btnPanel);
            this.Controls.Add(headerPanel);
        }

        // When drug is selected from dropdown → update stock info + auto-fill medicine name
        private void UpdateStockLabel(Drug drug)
        {
            if (drug.CurrentStock <= 0)
            {
                lblStockInfo.Text = $"⛔  สต็อก: หมด! (0 {drug.Unit})";
                lblStockInfo.ForeColor = Color.FromArgb(244, 67, 54);
            }
            else if (drug.CurrentStock <= drug.MinStock)
            {
                lblStockInfo.Text = $"⚠️  สต็อก: {drug.CurrentStock} {drug.Unit} (ใกล้หมด)";
                lblStockInfo.ForeColor = Color.FromArgb(255, 152, 0);
            }
            else
            {
                lblStockInfo.Text = $"✅  สต็อก: {drug.CurrentStock} {drug.Unit}";
                lblStockInfo.ForeColor = Color.FromArgb(76, 175, 80);
            }
        }

        private Label MakeLabel(string text, int y) => new()
        {
            Text = text,
            Location = new Point(20, y),
            AutoSize = true,
            Font = new Font("Leelawadee UI", 9),
            ForeColor = Color.FromArgb(71, 85, 105)
        };

        private void SetupTxt(Guna2TextBox txt, string placeholder,
            int width, int height, bool multiline = false)
        {
            txt.PlaceholderText = placeholder;
            txt.Width = width;
            txt.Height = height;
            txt.Font = new Font("Leelawadee UI", 10);
            txt.BorderRadius = 6;
            txt.BorderColor = Color.FromArgb(203, 213, 225);
            txt.FillColor = Color.FromArgb(248, 250, 252);
            if (multiline) txt.Multiline = true;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMedicine.Text))
            {
                MessageBox.Show("กรุณากรอกชื่อยา / Medicine name is required!",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Parse quantity
            if (!int.TryParse(txtQty.Text.Trim(), out int qty) || qty <= 0)
            {
                MessageBox.Show("กรุณากรอกจำนวนยาให้ถูกต้อง / Please enter a valid quantity!",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check stock if drug selected from inventory
            int selectedDrugID = _selectedDrugID;
            if (selectedDrugID > 0)
            {
                var drug = _drugs.FirstOrDefault(d => d.DrugID == selectedDrugID);
                if (drug != null && drug.CurrentStock < qty)
                {
                    MessageBox.Show(
                        $"⛔  ยา '{drug.DrugName}' สต็อกไม่เพียงพอ!\n" +
                        $"ต้องการ: {qty} {drug.Unit}\n" +
                        $"มีในคลัง: {drug.CurrentStock} {drug.Unit}\n\n" +
                        $"กรุณาเติมสต็อกก่อนสั่งยา",
                        "สต็อกไม่พอ / Insufficient Stock",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }

            // Save prescription
            var p = new Prescription
            {
                PatientID = _patientId,
                DoctorID = (int)cboDoctor.SelectedValue!,
                AppointmentID = 0,
                MedicineName = txtMedicine.Text.Trim(),
                Dosage = "",  // hidden — kept blank
                Frequency = cboFrequency.SelectedItem?.ToString() ?? "",
                Duration = txtDuration.Text.Trim(),
                Instructions = txtInstructions.Text.Trim(),
                Notes = txtNotes.Text.Trim(),
                PrescribedDate = dtpDate.Value
            };

            int newPrescriptionID;
            if (_existing == null)
                newPrescriptionID = _dal.Add(p);
            else
            {
                p.PrescriptionID = _existing.PrescriptionID;
                newPrescriptionID = _existing.PrescriptionID;
                _dal.Update(p);
            }

            // Stock will be deducted when billing is marked as Paid
            if (selectedDrugID > 0 && _existing == null)
            {
                // Save DrugID + Qty into Prescription for later deduction
                _dal.SaveDrugRef(newPrescriptionID, selectedDrugID, qty);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}