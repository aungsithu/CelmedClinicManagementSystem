using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Models;
using Guna.UI2.WinForms;

namespace ClinicManagementSystem.Forms
{
    public class DrugForm : Form
    {
        private readonly DrugDAL _dal = new();
        private readonly Drug? _existing;

        private Guna2TextBox txtCode = new();
        private Guna2TextBox txtName = new();
        private Guna2TextBox txtNameTh = new();
        private Guna2TextBox txtUnit = new();
        private Guna2TextBox txtCost = new();
        private Guna2TextBox txtSell = new();
        private Guna2TextBox txtMinStock = new();
        private Guna2TextBox txtStock = new();
        private Guna2TextBox txtDesc = new();
        private ComboBox cboCategory = new();

        public DrugForm(Drug? drug = null)
        {
            _existing = drug;
            this.Text = drug == null ? "➕ Add Drug" : "✏️ Edit Drug";
            this.Size = new Size(500, 580);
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
                BackColor = Color.FromArgb(30, 41, 59)
            };
            header.Controls.Add(new Label
            {
                Text = "💊  Drug / Medicine Information",
                ForeColor = Color.White,
                Font = new Font("Leelawadee UI", 12, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            });

            var scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                AutoScrollMinSize = new Size(0, 0), // no horizontal scroll
                Padding = new Padding(20, 15, 20, 10)
            };
            scroll.HorizontalScroll.Maximum = 0;
            scroll.HorizontalScroll.Enabled = false;
            scroll.HorizontalScroll.Visible = false;
            scroll.AutoScroll = false;
            scroll.VerticalScroll.Enabled = true;
            scroll.VerticalScroll.Visible = true;
            scroll.AutoScroll = true;

            cboCategory.Items.AddRange(new[] {
                "Antibiotic", "Painkiller", "Antihistamine", "Antacid",
                "Vitamin", "Diabetes", "Hypertension", "Cardiac",
                "Dermatology", "Antibiotic Eye/Ear", "Other" });
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Width = 430;
            cboCategory.Font = new Font("Leelawadee UI", 10);

            SetupTxt(txtCode, "e.g. MED001", 440, 38);
            SetupTxt(txtName, "Drug name (EN)", 440, 38);
            SetupTxt(txtNameTh, "ชื่อยา (ไทย)", 440, 38);
            SetupTxt(txtUnit, "Tablet/Capsule/ml", 140, 38);
            SetupTxt(txtCost, "0.00", 140, 38);
            SetupTxt(txtSell, "0.00", 140, 38);
            SetupTxt(txtMinStock, "10", 210, 38);
            SetupTxt(txtStock, "0", 210, 38);
            SetupTxt(txtDesc, "", 430, 65, true);

            int y = 10;

            AddLbl(scroll, "รหัสยา / Drug Code *", ref y);
            txtCode.Location = new Point(20, y);
            scroll.Controls.Add(txtCode); y += 48;

            AddLbl(scroll, "ชื่อยา / Drug Name (EN) *", ref y);
            txtName.Location = new Point(20, y);
            scroll.Controls.Add(txtName); y += 48;

            AddLbl(scroll, "ชื่อยา (ภาษาไทย)", ref y);
            txtNameTh.Location = new Point(20, y);
            scroll.Controls.Add(txtNameTh); y += 48;

            AddLbl(scroll, "หมวดหมู่ / Category", ref y);
            cboCategory.Location = new Point(20, y);
            scroll.Controls.Add(cboCategory); y += 46;

            AddLbl(scroll, "หน่วย / Unit  |  ราคาทุน / Cost  |  ราคาขาย / Sell", ref y);
            txtUnit.Location = new Point(20, y);
            txtCost.Location = new Point(175, y);
            txtSell.Location = new Point(330, y);
            scroll.Controls.Add(txtUnit);
            scroll.Controls.Add(txtCost);
            scroll.Controls.Add(txtSell); y += 48;

            AddLbl(scroll, "สต็อกขั้นต่ำ / Min Stock  |  สต็อกปัจจุบัน / Current Stock", ref y);
            txtMinStock.Location = new Point(20, y);
            txtStock.Location = new Point(235, y);
            scroll.Controls.Add(txtMinStock);
            scroll.Controls.Add(txtStock); y += 48;

            AddLbl(scroll, "รายละเอียด / Description", ref y);
            txtDesc.Location = new Point(20, y);
            scroll.Controls.Add(txtDesc); y += 75;

            if (_existing != null)
            {
                txtCode.Text = _existing.DrugCode;
                txtName.Text = _existing.DrugName;
                txtNameTh.Text = _existing.DrugNameTh;
                cboCategory.Text = _existing.Category;
                txtUnit.Text = _existing.Unit;
                txtCost.Text = _existing.UnitPrice.ToString();
                txtSell.Text = _existing.SellPrice.ToString();
                txtMinStock.Text = _existing.MinStock.ToString();
                txtStock.Text = _existing.CurrentStock.ToString();
                txtDesc.Text = _existing.Description;
            }

            var btnSave = new Guna2Button
            {
                Text = "💾  Save",
                Width = 130,
                Height = 40,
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

            this.Controls.Add(scroll);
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
            if (string.IsNullOrWhiteSpace(txtCode.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Drug Code and Name are required!",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string code = txtCode.Text.Trim();
            string desc = txtDesc.Text.Trim();

            // Auto-save the code as "Old ID: XXXX" in Description if not already there
            if (!desc.Contains("Old ID:") && !string.IsNullOrEmpty(code))
                desc = $"Old ID: {code}";
            var d = new Drug
            {
                DrugCode = txtCode.Text.Trim(),
                DrugName = txtName.Text.Trim(),
                DrugNameTh = txtNameTh.Text.Trim(),
                Category = cboCategory.Text,
                Unit = txtUnit.Text.Trim(),
                UnitPrice = decimal.TryParse(txtCost.Text, out var c) ? c : 0,
                SellPrice = decimal.TryParse(txtSell.Text, out var s) ? s : 0,
                MinStock = int.TryParse(txtMinStock.Text, out var m) ? m : 10,
                CurrentStock = int.TryParse(txtStock.Text, out var st) ? st : 0,
                Description = desc   // ← change this line only
            };

            if (_existing == null)
                _dal.AddDrug(d);
            else
            {
                d.DrugID = _existing.DrugID;
                _dal.UpdateDrug(d);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}