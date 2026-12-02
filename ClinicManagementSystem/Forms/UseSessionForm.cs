using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Models;
using Guna.UI2.WinForms;

namespace ClinicManagementSystem.Forms
{
    public class UseSessionForm : Form
    {
        private readonly PackageDAL _dal = new();
        private readonly DoctorDAL _doctorDAL = new();
        private readonly PatientPackage _pp;

        private ComboBox cboTreatment = new();
        private ComboBox cboDoctor = new();
        private Guna2TextBox txtNotes = new();

        public UseSessionForm(PatientPackage pp)
        {
            _pp = pp;
            this.Text = "✂️ Use Session";
            this.Size = new Size(460, 400);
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
                Height = 75,
                BackColor = Color.FromArgb(33, 150, 243)
            };
            header.Controls.Add(new Label
            {
                Text = $"✂️  ตัดครั้ง / Use Session\n" +
                            $"{_pp.PackageName}\n" +
                            $"เหลือ / Remaining: {_pp.RemainingSessions}/{_pp.TotalSessions}",
                ForeColor = Color.White,
                Font = new Font("Leelawadee UI", 10, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            });

            // Progress bar
            var progressPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 12,
                BackColor = Color.FromArgb(200, 230, 201)
            };
            float pct = _pp.TotalSessions > 0
                ? (float)_pp.UsedSessions / _pp.TotalSessions : 0;
            var progressFill = new Panel
            {
                Width = (int)(460 * pct),
                Height = 12,
                BackColor = Color.FromArgb(76, 175, 80),
                Dock = DockStyle.Left
            };
            progressPanel.Controls.Add(progressFill);

            var form = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 15, 20, 10),
                BackColor = Color.White
            };

            var treatments = new PackageDAL().GetAllTreatments();
            cboTreatment.DataSource = treatments;
            cboTreatment.DisplayMember = "TreatmentName";
            cboTreatment.ValueMember = "TreatmentID";
            cboTreatment.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTreatment.Width = 400;
            cboTreatment.Font = new Font("Leelawadee UI", 10);

            var doctors = _doctorDAL.GetAllDoctors();
            cboDoctor.DataSource = doctors;
            cboDoctor.DisplayMember = "FullName";
            cboDoctor.ValueMember = "DoctorID";
            cboDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDoctor.Width = 400;
            cboDoctor.Font = new Font("Leelawadee UI", 10);

            txtNotes.Width = 400;
            txtNotes.Height = 65;
            txtNotes.Font = new Font("Leelawadee UI", 10);
            txtNotes.BorderRadius = 6;
            txtNotes.BorderColor = Color.FromArgb(203, 213, 225);
            txtNotes.FillColor = Color.FromArgb(248, 250, 252);
            txtNotes.Multiline = true;

            int y = 10;
            AddLbl(form, "การรักษา / Treatment", ref y);
            cboTreatment.Location = new Point(20, y);
            form.Controls.Add(cboTreatment); y += 46;

            AddLbl(form, "แพทย์ / Doctor", ref y);
            cboDoctor.Location = new Point(20, y);
            form.Controls.Add(cboDoctor); y += 46;

            AddLbl(form, "หมายเหตุ / Notes", ref y);
            txtNotes.Location = new Point(20, y);
            form.Controls.Add(txtNotes);

            if (_pp.DoctorID > 0)
                cboDoctor.SelectedValue = _pp.DoctorID;

            var btnUse = new Guna2Button
            {
                Text = "✂️  ตัดครั้ง / Use Session",
                Width = 180,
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
            btnUse.Click += BtnUse_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            var btnPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                Dock = DockStyle.Bottom,
                Height = 55,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(15, 8, 15, 8)
            };
            btnPanel.Controls.AddRange(new Control[] { btnCancel, btnUse });

            this.Controls.Add(form);
            this.Controls.Add(btnPanel);
            this.Controls.Add(progressPanel);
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

        private void BtnUse_Click(object? sender, EventArgs e)
        {
            if (_pp.RemainingSessions <= 0)
            {
                MessageBox.Show("No remaining sessions!",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show(
                $"ตัดครั้งคอร์ส {_pp.PackageName}?\n" +
                $"เหลืออยู่: {_pp.RemainingSessions} ครั้ง\n" +
                $"หลังตัด: {_pp.RemainingSessions - 1} ครั้ง",
                "ยืนยัน / Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _dal.UseSession(
                    _pp.PatientPackageID,
                    (int)(cboTreatment.SelectedValue ?? 0),
                    (int)(cboDoctor.SelectedValue ?? 0),
                    txtNotes.Text.Trim());

                MessageBox.Show(
                    $"✅ ตัดครั้งสำเร็จ!\n" +
                    $"เหลือ: {_pp.RemainingSessions - 1} sessions",
                    "สำเร็จ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}