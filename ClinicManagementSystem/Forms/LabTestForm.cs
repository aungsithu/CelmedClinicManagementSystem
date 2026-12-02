using ClinicManagementSystem.Models;

namespace ClinicManagementSystem.Forms
{
    public class LabTestForm : Form
    {
        public LabTest? Result { get; private set; }
        private readonly LabTest? _existing;

        private TextBox txtCode = new();
        private TextBox txtName = new();
        private TextBox txtNameTh = new();
        private TextBox txtCat = new();
        private TextBox txtPrice = new();
        private TextBox txtTurnaround = new();

        public LabTestForm(LabTest? existing = null)
        {
            _existing = existing;
            Text = existing == null ? "➕  Add Lab Test" : "✏️  Edit Lab Test";
            Size = new Size(420, 380);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Padding = new Padding(15),
                AutoSize = true
            };

            AddRow(layout, "Test Code *", txtCode);
            AddRow(layout, "Test Name (EN)*", txtName);
            AddRow(layout, "Test Name (TH)", txtNameTh);
            AddRow(layout, "Category *", txtCat);
            AddRow(layout, "Price (฿) *", txtPrice);
            AddRow(layout, "Turnaround (H)", txtTurnaround);

            if (existing != null)
            {
                txtCode.Text = existing.TestCode;
                txtName.Text = existing.TestName;
                txtNameTh.Text = existing.TestNameTh;
                txtCat.Text = existing.Category;
                txtPrice.Text = existing.Price.ToString("N2");
                txtTurnaround.Text = existing.TurnaroundH.ToString();
            }

            var btnSave = new Button
            {
                Text = "💾  Save",
                Width = 100,
                Height = 35,
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            var btnCancel = new Button { Text = "Cancel", Width = 100, Height = 35 };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            var btnPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                Dock = DockStyle.Bottom,
                Height = 50,
                Padding = new Padding(10, 5, 10, 5)
            };
            btnPanel.Controls.AddRange(new Control[] { btnCancel, btnSave });

            Controls.Add(layout);
            Controls.Add(btnPanel);
        }

        private void AddRow(TableLayoutPanel layout, string label, Control ctrl)
        {
            ctrl.Width = 220;
            layout.Controls.Add(new Label
            {
                Text = label,
                TextAlign = ContentAlignment.MiddleRight,
                Width = 130,
                Height = 30
            });
            layout.Controls.Add(ctrl);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtCat.Text))
            {
                MessageBox.Show("Code, Name and Category are required!",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Replace(",", ""), out decimal price))
            {
                MessageBox.Show("Please enter a valid price!",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Result = new LabTest
            {
                LabTestID = _existing?.LabTestID ?? 0,
                TestCode = txtCode.Text.Trim(),
                TestName = txtName.Text.Trim(),
                TestNameTh = txtNameTh.Text.Trim(),
                Category = txtCat.Text.Trim(),
                Price = price,
                TurnaroundH = int.TryParse(txtTurnaround.Text, out int h) ? h : 24,
                IsActive = true
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}