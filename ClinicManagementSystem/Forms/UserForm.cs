using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Models;
using Guna.UI2.WinForms;

namespace ClinicManagementSystem.Forms
{
    public class UserForm : Form
    {
        private readonly UserDAL _dal = new();
        private readonly AppUser? _existing;

        private Guna2TextBox txtFullName = new();
        private Guna2TextBox txtUsername = new();
        private Guna2TextBox txtPassword = new();
        private ComboBox cboRole = new();

        public UserForm(AppUser? user = null)
        {
            _existing = user;
            this.Text = user == null ? "Add User" : "Edit User";
            this.Size = new Size(420, 360);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            BuildUI();
        }

        private void BuildUI()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Padding = new Padding(20),
                AutoSize = true
            };

            cboRole.Items.AddRange(new[] { "Superadmin", "Admin", "User" });
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Width = 220;
            cboRole.Height = 38;

            SetupTxt(txtFullName);
            SetupTxt(txtUsername);
            SetupTxt(txtPassword);
            txtPassword.PasswordChar = '●';

            AddRow(layout, "Full Name *", txtFullName);
            AddRow(layout, "Username *", txtUsername);
            AddRow(layout, "Password *", txtPassword);
            AddRow(layout, "Role *", cboRole);

            if (_existing != null)
            {
                txtFullName.Text = _existing.FullName;
                txtUsername.Text = _existing.Username;
                txtPassword.Text = _existing.Password;
                cboRole.Text = _existing.Role;
            }
            else
            {
                cboRole.Text = "User";
            }

            var btnSave = new Guna2Button
            {
                Text = "💾 Save",
                Width = 110,
                Height = 38,
                FillColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            var btnCancel = new Button { Text = "Cancel", Width = 90, Height = 38 };

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            var btnPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                Dock = DockStyle.Bottom,
                Height = 55,
                Padding = new Padding(15, 8, 15, 8)
            };
            btnPanel.Controls.AddRange(new Control[] { btnCancel, btnSave });

            this.Controls.Add(layout);
            this.Controls.Add(btnPanel);
        }

        private void SetupTxt(Guna2TextBox txt)
        {
            txt.Width = 220;
            txt.Height = 38;
            txt.Font = new Font("Segoe UI", 10);
            txt.BorderRadius = 6;
            txt.BorderColor = Color.FromArgb(203, 213, 225);
            txt.FillColor = Color.FromArgb(248, 250, 252);
        }

        private void AddRow(TableLayoutPanel layout, string label, Control control)
        {
            layout.Controls.Add(new Label
            {
                Text = label,
                TextAlign = ContentAlignment.MiddleRight,
                Width = 110,
                Height = 45,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(71, 85, 105)
            });
            layout.Controls.Add(control);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(cboRole.Text))
            {
                MessageBox.Show("All fields are required!", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var u = new AppUser
            {
                FullName = txtFullName.Text.Trim(),
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                Role = cboRole.Text,
            };

            if (_existing == null)
                _dal.AddUser(u);
            else
            {
                u.UserID = _existing.UserID;
                _dal.UpdateUser(u);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}