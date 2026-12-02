using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Models;

namespace ClinicManagementSystem.Forms
{
    public class LabResultForm : Form
    {
        private readonly LabOrderDAL _dal = new();
        private readonly LabOrder _order;
        private List<LabOrderItem> _items = new();
        private DataGridView dgv = new();

        public LabResultForm(LabOrder order)
        {
            _order = order;
            Text = $"🧪  Enter Results — {order.OrderNo}";
            Size = new Size(750, 500);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            BuildUI();
            LoadItems();
        }

        private void BuildUI()
        {
            var header = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(30, 41, 59) };
            header.Controls.Add(new Label
            {
                Text = $"Enter Lab Results — {_order.OrderNo} | {_order.PatientName}",
                Font = new Font("Leelawadee UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0)
            });

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                Font = new Font("Leelawadee UI", 9),
                RowTemplate = { Height = 38 }
            };

            // Columns
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Category", HeaderText = "Category", ReadOnly = true, FillWeight = 15 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "TestName", HeaderText = "Test Name", ReadOnly = true, FillWeight = 30 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "TestNameTh", HeaderText = "ชื่อการตรวจ", ReadOnly = true, FillWeight = 25 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Result", HeaderText = "Result / ผล", ReadOnly = false, FillWeight = 20 });

            var flagCol = new DataGridViewComboBoxColumn
            {
                Name = "Flag",
                HeaderText = "Flag",
                FillWeight = 10
            };
            flagCol.Items.AddRange("", "Normal", "High", "Low", "Critical");
            dgv.Columns.Add(flagCol);

            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "ItemID", Visible = false });

            var footer = new Panel { Dock = DockStyle.Bottom, Height = 55, BackColor = Color.FromArgb(248, 250, 252) };

            var btnSave = new Button
            {
                Text = "💾  Save Results",
                Location = new Point(530, 12),
                Size = new Size(130, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            var btnClose = new Button
            {
                Text = "Close",
                Location = new Point(430, 12),
                Size = new Size(90, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = Color.FromArgb(71, 85, 105),
                Font = new Font("Leelawadee UI", 9),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnClose.Click += (s, e) => Close();

            footer.Controls.AddRange(new Control[] { btnSave, btnClose });
            Controls.AddRange(new Control[] { dgv, header, footer });
        }

        private void LoadItems()
        {
            _items = _dal.GetOrderItems(_order.LabOrderID);
            dgv.Rows.Clear();
            foreach (var i in _items)
            {
                dgv.Rows.Add(i.Category, i.TestName, i.TestNameTh,
                             i.Result, i.Flag, i.ItemID);
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    int itemID = Convert.ToInt32(row.Cells["ItemID"].Value);
                    string result = row.Cells["Result"].Value?.ToString() ?? "";
                    string flag = row.Cells["Flag"].Value?.ToString() ?? "";
                    _dal.SaveResult(itemID, result, flag);
                }
                _dal.UpdateStatus(_order.LabOrderID, "Completed");
                MessageBox.Show("Results saved successfully! ✅",
                    "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}