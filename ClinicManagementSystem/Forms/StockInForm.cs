using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Models;
using Guna.UI2.WinForms;

namespace ClinicManagementSystem.Forms
{
    public class StockInForm : Form
    {
        private readonly DrugDAL _dal;
        private readonly Drug _drug;

        private Guna2TextBox txtQty = new();
        private Guna2TextBox txtBatch = new();
        private Guna2TextBox txtCost = new();
        private Guna2TextBox txtSupplier = new();
        private Guna2TextBox txtRemark = new();
        private DateTimePicker dtpExpiry = new();

        public StockInForm(Drug drug)
        {
            _drug = drug;
            _dal = new DrugDAL();
            this.Text = $"📦 Stock In — {drug.DrugName}";
            this.Size = new Size(460, 560);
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
                BackColor = Color.FromArgb(76, 175, 80)
            };
            header.Controls.Add(new Label
            {
                Text = $"📦  รับยาเข้า / Stock In\n{_drug.DrugName}",
                ForeColor = Color.White,
                Font = new Font("Leelawadee UI", 10, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            });

            // Current stock info
            var infoPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.FromArgb(232, 245, 233),
                Padding = new Padding(15, 10, 15, 5)
            };
            infoPanel.Controls.Add(new Label
            {
                Text = $"สต็อกปัจจุบัน / Current Stock: {_drug.CurrentStock} {_drug.Unit}",
                Font = new Font("Leelawadee UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 125, 50),
                AutoSize = true
            });

            var form = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 10, 20, 10),
                BackColor = Color.White,
                AutoScroll = true
            };

            SetupTxt(txtQty, "จำนวน *", 380, 38);
            SetupTxt(txtBatch, "Batch number", 380, 38);
            SetupTxt(txtCost, "0.00", 380, 38);
            SetupTxt(txtSupplier, "Supplier name", 380, 38);
            SetupTxt(txtRemark, "Remark", 380, 38);

            dtpExpiry.Width = 380;
            dtpExpiry.Format = DateTimePickerFormat.Short;
            dtpExpiry.Value = DateTime.Today.AddYears(1);
            dtpExpiry.Font = new Font("Leelawadee UI", 10);

            int y = 10;
            AddLbl(form, "จำนวนที่รับ / Quantity *", ref y);
            txtQty.Location = new Point(20, y); form.Controls.Add(txtQty); y += 48;

            AddLbl(form, "เลข Batch / Batch Number", ref y);
            txtBatch.Location = new Point(20, y); form.Controls.Add(txtBatch); y += 48;

            AddLbl(form, "วันหมดอายุ / Expiry Date *", ref y);
            dtpExpiry.Location = new Point(20, y); form.Controls.Add(dtpExpiry); y += 46;

            AddLbl(form, "ราคาทุน / Cost Price", ref y);
            txtCost.Location = new Point(20, y); form.Controls.Add(txtCost); y += 48;

            AddLbl(form, "ผู้จำหน่าย / Supplier", ref y);
            txtSupplier.Location = new Point(20, y); form.Controls.Add(txtSupplier); y += 48;

            AddLbl(form, "หมายเหตุ / Remark", ref y);
            txtRemark.Location = new Point(20, y); form.Controls.Add(txtRemark);

            var btnSave = new Guna2Button
            {
                Text = "📦  รับเข้า / Stock In",
                Width = 160,
                Height = 40,
                FillColor = Color.FromArgb(76, 175, 80),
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
            this.Controls.Add(infoPanel);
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

        private void SetupTxt(Guna2TextBox t, string ph, int w, int h)
        {
            t.PlaceholderText = ph;
            t.Width = w;
            t.Height = h;
            t.Font = new Font("Leelawadee UI", 10);
            t.BorderRadius = 6;
            t.BorderColor = Color.FromArgb(203, 213, 225);
            t.FillColor = Color.FromArgb(248, 250, 252);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtQty.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Please enter a valid quantity!",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal.TryParse(txtCost.Text, out decimal cost);

            _dal.StockIn(
                _drug.DrugID, qty,
                txtBatch.Text.Trim(),
                cost,
                dtpExpiry.Value.Date,
                txtSupplier.Text.Trim(),
                txtRemark.Text.Trim());

            MessageBox.Show(
                $"✅ รับยาเข้าสำเร็จ!\nAdded {qty} {_drug.Unit} to stock.",
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}