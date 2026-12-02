using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Models;
using Guna.UI2.WinForms;

namespace ClinicManagementSystem.Forms
{
    public class SellPackageForm : Form
    {
        private readonly PackageDAL _dal = new();
        private readonly DoctorDAL _doctorDAL = new();
        private readonly Patient _patient;

        private ComboBox cboPackage = new();
        private ComboBox cboDoctor = new();
        private DateTimePicker dtpStart = new();
        private Guna2TextBox txtPrice = new();
        private Guna2TextBox txtNotes = new();
        private Label lblInfo = new();

        public SellPackageForm(Patient patient)
        {
            _patient = patient;
            this.Text = $"📦 Sell Package — {patient.FullName}";
            this.Size = new Size(500, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Leelawadee UI", 10);
            BuildUI();
        }

        private void BuildUI()
        {
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(103, 58, 183)
            };
            header.Controls.Add(new Label
            {
                Text = $"📦  ขายคอร์ส / Sell Package\n{_patient.FullName}",
                ForeColor = Color.White,
                Font = new Font("Leelawadee UI", 11, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            });

            var form = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(20, 10, 20, 10),
                BackColor = Color.White
            };

            // Package combo
            var packages = _dal.GetAllPackages();
            cboPackage.DataSource = packages;
            cboPackage.DisplayMember = "PackageName";
            cboPackage.ValueMember = "PackageID";
            cboPackage.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPackage.Width = 440;
            cboPackage.Font = new Font("Leelawadee UI", 10);
            cboPackage.SelectedIndexChanged += CboPackage_Changed;

            // Doctor combo
            var doctors = _doctorDAL.GetAllDoctors();
            cboDoctor.DataSource = doctors;
            cboDoctor.DisplayMember = "FullName";
            cboDoctor.ValueMember = "DoctorID";
            cboDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDoctor.Width = 440;
            cboDoctor.Font = new Font("Leelawadee UI", 10);

            dtpStart.Width = 440;
            dtpStart.Format = DateTimePickerFormat.Short;
            dtpStart.Font = new Font("Leelawadee UI", 10);

            SetupTxt(txtPrice, "0.00", 440, 38);
            SetupTxt(txtNotes, "", 440, 65, true);

            // Package info label
            lblInfo = new Label
            {
                Width = 440,
                Height = 60,
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(71, 85, 105),
                BackColor = Color.FromArgb(241, 245, 249),
                Padding = new Padding(10, 8, 10, 8)
            };

            int y = 10;
            AddLbl(form, "แพ็คเกจ / Package *", ref y);
            cboPackage.Location = new Point(20, y);
            form.Controls.Add(cboPackage); y += 46;

            lblInfo.Location = new Point(20, y);
            form.Controls.Add(lblInfo); y += 70;

            AddLbl(form, "แพทย์ผู้รักษา / Doctor", ref y);
            cboDoctor.Location = new Point(20, y);
            form.Controls.Add(cboDoctor); y += 46;

            AddLbl(form, "วันที่ซื้อ / Purchase Date", ref y);
            dtpStart.Location = new Point(20, y);
            form.Controls.Add(dtpStart); y += 46;

            AddLbl(form, "ราคาที่จ่าย / Price Paid (฿)", ref y);
            txtPrice.Location = new Point(20, y);
            form.Controls.Add(txtPrice); y += 48;

            AddLbl(form, "หมายเหตุ / Notes", ref y);
            txtNotes.Location = new Point(20, y);
            form.Controls.Add(txtNotes);

            // Trigger initial info
            CboPackage_Changed(null, EventArgs.Empty);

            var btnSave = new Guna2Button
            {
                Text = "📦  ขาย / Sell Package",
                Width = 160,
                Height = 40,
                FillColor = Color.FromArgb(103, 58, 183),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            var btnCancel = new Button
            {
                Text = "Cancel",
                Width = 100,
                Height = 40,
                Font = new Font("Leelawadee UI", 9)
            };
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            var btnPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                Dock = DockStyle.Bottom,
                Height = 55,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(15, 8, 15, 8)
            };
            btnPanel.Controls.AddRange(new Control[] { btnCancel, btnSave });

            this.Controls.Add(form);
            this.Controls.Add(btnPanel);
            this.Controls.Add(header);
        }

        private void CboPackage_Changed(object? sender, EventArgs e)
        {
            if (cboPackage.SelectedItem is Package pkg)
            {
                lblInfo.Text =
                    $"📋 {pkg.TotalSessions} sessions  |  " +
                    $"⏰ Valid {pkg.ValidityDays} days  |  " +
                    $"💰 ฿{pkg.Price:N2}\n" +
                    $"{pkg.Description}";
                txtPrice.Text = pkg.Price.ToString("F2");
            }
        }

        private void AddLbl(Panel p, string text, ref int y)
        {
            p.Controls.Add(new Label
            {
                Text = text,
                Location = new Point(20, y),
                AutoSize = true,
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(71, 85, 105)
            });
            y += 22;
        }

        private void SetupTxt(Guna2TextBox t, string ph,
            int w, int h, bool multi = false)
        {
            t.PlaceholderText = ph;
            t.Width = w;
            t.Height = h;
            t.Font = new Font("Leelawadee UI", 10);
            t.BorderRadius = 6;
            t.BorderColor = Color.FromArgb(203, 213, 225);
            t.FillColor = Color.FromArgb(248, 250, 252);
            t.Multiline = multi;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (cboPackage.SelectedItem is not Package pkg)
            {
                MessageBox.Show("Please select a package!",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal.TryParse(txtPrice.Text, out decimal price);
            var startDate = dtpStart.Value.Date;
            var expiryDate = startDate.AddDays(pkg.ValidityDays);

            var pp = new PatientPackage
            {
                PatientID = _patient.PatientID,
                PackageID = pkg.PackageID,
                DoctorID = (int)(cboDoctor.SelectedValue ?? 0),
                TotalSessions = pkg.TotalSessions,
                RemainingSessions = pkg.TotalSessions,
                PurchaseDate = startDate,
                ExpiryDate = expiryDate,
                PricePaid = price,
                Notes = txtNotes.Text.Trim()
            };

            _dal.SellPackage(pp);

            MessageBox.Show(
                $"✅ ขายคอร์สสำเร็จ!\n" +
                $"Package: {pkg.PackageName}\n" +
                $"Sessions: {pkg.TotalSessions}\n" +
                $"Expiry: {expiryDate:dd MMM yyyy}\n" +
                $"Price: ฿{price:N2}",
                "สำเร็จ / Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}