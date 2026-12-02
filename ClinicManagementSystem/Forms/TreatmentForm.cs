using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Models;
using Guna.UI2.WinForms;

namespace ClinicManagementSystem.Forms
{
    public class TreatmentForm : Form
    {
        private readonly PackageDAL _dal = new();
        private readonly Treatment? _existing;

        private Guna2TextBox txtCode = new();
        private Guna2TextBox txtName = new();
        private Guna2TextBox txtNameTh = new();
        private Guna2TextBox txtPrice = new();
        private Guna2TextBox txtDur = new();
        private Guna2TextBox txtDesc = new();
        private ComboBox cboCategory = new();

        public TreatmentForm(Treatment? t = null)
        {
            _existing = t;
            this.Text = t == null ? "➕ Add Treatment" : "✏️ Edit Treatment";
            this.Size = new Size(460, 460);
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
                Height = 50,
                BackColor = Color.FromArgb(33, 150, 243)
            };
            header.Controls.Add(new Label
            {
                Text = "🏥  Treatment / หัตถการ",
                ForeColor = Color.White,
                Font = new Font("Leelawadee UI", 12, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            });

            var form = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 10, 20, 10),
                BackColor = Color.White,
                AutoScroll = true
            };

            cboCategory.Items.AddRange(new[] {
                "Beauty", "Cosmetic", "Anti-Aging", "Dermatology",
                "General", "Other" });
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Width = 400;
            cboCategory.Font = new Font("Leelawadee UI", 10);

            SetupTxt(txtCode, "TR001", 400, 38);
            SetupTxt(txtName, "Treatment name", 400, 38);
            SetupTxt(txtNameTh, "ชื่อหัตถการ", 400, 38);
            SetupTxt(txtPrice, "0.00", 180, 38);
            SetupTxt(txtDur, "30", 180, 38);
            SetupTxt(txtDesc, "", 400, 65, true);

            int y = 10;
            AddLbl(form, "รหัส / Code *", ref y);
            txtCode.Location = new Point(20, y);
            form.Controls.Add(txtCode); y += 48;

            AddLbl(form, "ชื่อ / Name (EN) *", ref y);
            txtName.Location = new Point(20, y);
            form.Controls.Add(txtName); y += 48;

            AddLbl(form, "ชื่อ (ไทย)", ref y);
            txtNameTh.Location = new Point(20, y);
            form.Controls.Add(txtNameTh); y += 48;

            AddLbl(form, "หมวดหมู่ / Category", ref y);
            cboCategory.Location = new Point(20, y);
            form.Controls.Add(cboCategory); y += 46;

            AddLbl(form, "ราคา / Price (฿)  |  ระยะเวลา / Duration (min)", ref y);
            txtPrice.Location = new Point(20, y);
            txtDur.Location = new Point(215, y);
            form.Controls.Add(txtPrice);
            form.Controls.Add(txtDur); y += 48;

            AddLbl(form, "รายละเอียด / Description", ref y);
            txtDesc.Location = new Point(20, y);
            form.Controls.Add(txtDesc);

            if (_existing != null)
            {
                txtCode.Text = _existing.TreatmentCode;
                txtName.Text = _existing.TreatmentName;
                txtNameTh.Text = _existing.TreatmentNameTh;
                cboCategory.Text = _existing.Category;
                txtPrice.Text = _existing.Price.ToString();
                txtDur.Text = _existing.Duration.ToString();
                txtDesc.Text = _existing.Description;
            }

            var btnSave = new Guna2Button
            {
                Text = "💾  Save",
                Width = 120,
                Height = 38,
                FillColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            var btnCancel = new Button
            {
                Text = "Cancel",
                Width = 100,
                Height = 38,
                Font = new Font("Leelawadee UI", 9)
            };
            btnSave.Click += (s, e) => Save();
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

        private void SetupTxt(Guna2TextBox t, string ph, int w, int h, bool multi = false)
        {
            t.PlaceholderText = ph; t.Width = w; t.Height = h;
            t.Font = new Font("Leelawadee UI", 10);
            t.BorderRadius = 6;
            t.BorderColor = Color.FromArgb(203, 213, 225);
            t.FillColor = Color.FromArgb(248, 250, 252);
            t.Multiline = multi;
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Code and Name are required!",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var t = new Treatment
            {
                TreatmentCode = txtCode.Text.Trim(),
                TreatmentName = txtName.Text.Trim(),
                TreatmentNameTh = txtNameTh.Text.Trim(),
                Category = cboCategory.Text,
                Price = decimal.TryParse(txtPrice.Text, out var p) ? p : 0,
                Duration = int.TryParse(txtDur.Text, out var d) ? d : 30,
                Description = txtDesc.Text.Trim()
            };
            if (_existing == null) _dal.AddTreatment(t);
            else { t.TreatmentID = _existing.TreatmentID; _dal.UpdateTreatment(t); }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}