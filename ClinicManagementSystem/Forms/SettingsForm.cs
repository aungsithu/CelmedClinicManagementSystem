using ClinicManagementSystem.DAL;
using Guna.UI2.WinForms;
using ClinicManagementSystem.Database;

namespace ClinicManagementSystem.Forms
{
    public class SettingsForm : Form
    {
        private readonly SettingsDAL _dal = new();

        private Guna2TextBox txtClinicName = new();
        private Guna2TextBox txtClinicNameTh = new();
        private Guna2TextBox txtAddress = new();
        private Guna2TextBox txtAddressTh = new();
        private Guna2TextBox txtPhone = new();
        private Guna2TextBox txtEmail = new();
        private Guna2TextBox txtWebsite = new();
        private Guna2TextBox txtTaxId = new();
        private Guna2TextBox txtFooter = new();
        private Guna2TextBox txtFooterTh = new();
        private Guna2TextBox txtHours = new();
        private Guna2TextBox txtLicenseNumber = new();
        private PictureBox picLogo = new();
        private ComboBox cboPrinter = new();
        private ComboBox cboLabelPrinter = new();
        private Guna2TextBox txtLabelWidth = new();
        private Guna2TextBox txtLabelHeight = new();
        private string _logoPath = "";

        public SettingsForm()
        {
            this.Text = "⚙️ Clinic Settings";
            this.Size = new Size(650, 720);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Leelawadee UI", 10);
            BuildUI();
            LoadSettings();
        }

        private void BuildUI()
        {
            // Header
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(30, 41, 59)
            };
            header.Controls.Add(new Label
            {
                Text = "⚙️  Clinic Settings / ตั้งค่าคลินิก",
                ForeColor = Color.White,
                Font = new Font("Leelawadee UI", 13, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            });

            // Scroll panel
            var scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(25, 15, 25, 15)
            };

            int y = 15;

            // ── LOGO ─────────────────────────────────────
            AddSectionLabel(scroll, "🖼️  Clinic Logo / โลโก้คลินิก", ref y);

            picLogo = new PictureBox
            {
                Location = new Point(25, y),
                Size = new Size(120, 120),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(248, 250, 252)
            };
            scroll.Controls.Add(picLogo);

            var btnLogo = new Guna2Button
            {
                Text = "📁  Choose Logo",
                Location = new Point(160, y + 40),
                Width = 150,
                Height = 36,
                FillColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogo.Click += BtnLogo_Click;
            scroll.Controls.Add(btnLogo);

            var lblLogoNote = new Label
            {
                Text = "PNG, JPG supported\nRecommended: 200x200px",
                Location = new Point(160, y + 82),
                AutoSize = true,
                Font = new Font("Leelawadee UI", 8),
                ForeColor = Color.FromArgb(148, 163, 184)
            };
            scroll.Controls.Add(lblLogoNote);
            y += 140;

            // ── CLINIC INFO ───────────────────────────────
            AddSectionLabel(scroll, "🏥  Clinic Information / ข้อมูลคลินิก", ref y);

            AddField(scroll, "Clinic Name (EN)", txtClinicName, ref y);
            AddField(scroll, "ชื่อคลินิก (TH)", txtClinicNameTh, ref y);
            AddField(scroll, "ใบอนุญาตเลขที่ / License Number", txtLicenseNumber, ref y);
            AddField(scroll, "Address (EN)", txtAddress, ref y, 70, true);
            AddField(scroll, "ที่อยู่ (TH)", txtAddressTh, ref y, 70, true);
            AddField(scroll, "Phone / โทร", txtPhone, ref y);
            AddField(scroll, "Email", txtEmail, ref y);
            AddField(scroll, "Website", txtWebsite, ref y);
            AddField(scroll, "Tax ID / เลขภาษี", txtTaxId, ref y);
            AddField(scroll, "Opening Hours / เวลาทำการ", txtHours, ref y);

            // ── INVOICE SETTINGS ──────────────────────────
            AddSectionLabel(scroll, "🧾  Invoice / Receipt Settings", ref y);
            AddField(scroll, "Invoice Footer (EN)", txtFooter, ref y, 60, true);
            AddField(scroll, "ข้อความท้ายใบเสร็จ (TH)", txtFooterTh, ref y, 60, true);

            // ── PRINTER SETTINGS ──────────────────────────
            AddSectionLabel(scroll, "🖨️  Default Printer / เครื่องพิมพ์หลัก", ref y);

            scroll.Controls.Add(new Label
            {
                Text = "เครื่องพิมพ์ / Printer",
                Location = new Point(0, y),
                AutoSize = true,
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(71, 85, 105)
            });
            y += 22;

            cboPrinter = new ComboBox
            {
                Location = new Point(0, y),
                Width = 580,
                Height = 36,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Leelawadee UI", 10),
                BackColor = Color.White
            };
            cboPrinter.Items.Add("(None — open dialog each time)");
            foreach (string printer in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
                cboPrinter.Items.Add(printer);
            cboPrinter.SelectedIndex = 0;
            scroll.Controls.Add(cboPrinter);
            y += 48;

            scroll.Controls.Add(new Label
            {
                Text = "เลือกเครื่องพิมพ์สำหรับพิมพ์ใบเสร็จอัตโนมัติ / Select printer for auto-printing receipts",
                Location = new Point(0, y),
                AutoSize = true,
                Font = new Font("Leelawadee UI", 8),
                ForeColor = Color.FromArgb(100, 116, 139)
            });
            y += 30;

            // ── LABEL SETTINGS ────────────────────────────
            AddSectionLabel(scroll, "🏷️  Drug Label / ฉลากยา", ref y);

            scroll.Controls.Add(new Label
            {
                Text = "Label Printer / เครื่องพิมพ์ฉลาก",
                Location = new Point(0, y),
                AutoSize = true,
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(71, 85, 105)
            });
            y += 22;

            cboLabelPrinter = new ComboBox
            {
                Location = new Point(0, y),
                Width = 580,
                Height = 36,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Leelawadee UI", 10),
                BackColor = Color.White
            };
            cboLabelPrinter.Items.Add("(None — open dialog each time)");
            foreach (string printer in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
                cboLabelPrinter.Items.Add(printer);
            cboLabelPrinter.SelectedIndex = 0;
            scroll.Controls.Add(cboLabelPrinter);
            y += 48;

            // Label size row
            var sizePanel = new Panel
            {
                Location = new Point(0, y),
                Width = 580,
                Height = 60,
                BackColor = Color.White
            };

            sizePanel.Controls.Add(new Label
            {
                Text = "Label Width (mm)",
                Location = new Point(0, 0),
                AutoSize = true,
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(71, 85, 105)
            });
            txtLabelWidth = new Guna2TextBox
            {
                Location = new Point(0, 20),
                Width = 120,
                Height = 36,
                Font = new Font("Leelawadee UI", 10),
                BorderRadius = 6,
                BorderColor = Color.FromArgb(203, 213, 225),
                FillColor = Color.FromArgb(248, 250, 252),
                Text = "100"
            };
            sizePanel.Controls.Add(txtLabelWidth);

            sizePanel.Controls.Add(new Label
            {
                Text = "Label Height (mm)",
                Location = new Point(150, 0),
                AutoSize = true,
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(71, 85, 105)
            });
            txtLabelHeight = new Guna2TextBox
            {
                Location = new Point(150, 20),
                Width = 120,
                Height = 36,
                Font = new Font("Leelawadee UI", 10),
                BorderRadius = 6,
                BorderColor = Color.FromArgb(203, 213, 225),
                FillColor = Color.FromArgb(248, 250, 252),
                Text = "70"
            };
            sizePanel.Controls.Add(txtLabelHeight);

            sizePanel.Controls.Add(new Label
            {
                Text = "mm x mm (width x height of your label paper)",
                Location = new Point(290, 28),
                AutoSize = true,
                Font = new Font("Leelawadee UI", 8),
                ForeColor = Color.FromArgb(100, 116, 139)
            });

            scroll.Controls.Add(sizePanel);
            y += 70;

            // Buttons
            var btnPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                Dock = DockStyle.Bottom,
                Height = 58,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(15, 10, 15, 10)
            };

            var btnSave = new Guna2Button
            {
                Text = "💾  บันทึก / Save Settings",
                Width = 180,
                Height = 38,
                FillColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.Click += BtnSave_Click;

            var btnCancel = new Button
            {
                Text = "ยกเลิก / Cancel",
                Width = 130,
                Height = 38,
                Font = new Font("Leelawadee UI", 9)
            };
            btnCancel.Click += (s, e) => Close();

            var btnNetwork = new Guna2Button
            {
                Text = "📡  Network Setup",
                Width = 160,
                Height = 38,
                FillColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnNetwork.Click += (s, e) =>
            {
                // Show choice — are you the server or a client?
                var choice = MessageBox.Show(
                    "Are you setting up THIS PC as the SERVER?\n\n" +
                    "YES → Configure this PC as server (enable network access)\n" +
                    "NO  → Connect this PC to an existing server",
                    "Network Setup",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (choice == DialogResult.Yes)
                {
                    var f = new Forms.NetworkSetupForm();
                    f.ShowDialog();
                }
                else if (choice == DialogResult.No)
                {
                    var f = new Forms.ClientSetupForm();
                    f.ShowDialog();
                }
            };

            btnPanel.Controls.AddRange(new Control[] { btnCancel, btnSave, btnNetwork });

            this.Controls.Add(scroll);
            this.Controls.Add(btnPanel);
            this.Controls.Add(header);
        }

        private void AddSectionLabel(Panel parent, string text, ref int y)
        {
            var lbl = new Label
            {
                Text = text,
                Location = new Point(0, y),
                Width = 580,
                Height = 28,
                Font = new Font("Leelawadee UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                BackColor = Color.FromArgb(241, 245, 249),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 0, 0)
            };
            parent.Controls.Add(lbl);
            y += 35;
        }

        private void AddField(Panel parent, string label, Guna2TextBox txt,
            ref int y, int height = 38, bool multiline = false)
        {
            parent.Controls.Add(new Label
            {
                Text = label,
                Location = new Point(0, y),
                AutoSize = true,
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(71, 85, 105)
            });
            y += 22;

            txt.Location = new Point(0, y);
            txt.Width = 580;
            txt.Height = height;
            txt.Font = new Font("Leelawadee UI", 10);
            txt.BorderRadius = 6;
            txt.BorderColor = Color.FromArgb(203, 213, 225);
            txt.FillColor = Color.FromArgb(248, 250, 252);
            txt.Multiline = multiline;
            parent.Controls.Add(txt);
            y += height + 12;
        }

        private void LoadSettings()
        {
            var s = _dal.GetAll();

            txtClinicName.Text = s.GetValueOrDefault("clinic_name", "ClinicMS");
            txtClinicNameTh.Text = s.GetValueOrDefault("clinic_name_th", "คลินิกแพทย์");
            txtLicenseNumber.Text = s.GetValueOrDefault("license_number", "ใบอนุญาตเลขที่ 10101027060");
            txtAddress.Text = s.GetValueOrDefault("clinic_address", "");
            txtAddressTh.Text = s.GetValueOrDefault("clinic_address_th", "");
            txtPhone.Text = s.GetValueOrDefault("clinic_phone", "");
            txtEmail.Text = s.GetValueOrDefault("clinic_email", "");
            txtWebsite.Text = s.GetValueOrDefault("clinic_website", "");
            txtTaxId.Text = s.GetValueOrDefault("tax_id", "");
            txtFooter.Text = s.GetValueOrDefault("invoice_footer", "");
            txtLabelWidth.Text = s.GetValueOrDefault("label_width_mm", "100");
            txtLabelHeight.Text = s.GetValueOrDefault("label_height_mm", "70");
            txtFooterTh.Text = s.GetValueOrDefault("invoice_footer_th", "");
            txtHours.Text = s.GetValueOrDefault("clinic_hours", "Monday to Sunday: 9:00am to 5:00pm");

            _logoPath = s.GetValueOrDefault("clinic_logo", "");
            if (!string.IsNullOrEmpty(_logoPath) && File.Exists(_logoPath))
            {
                try { picLogo.Image = Image.FromFile(_logoPath); }
                catch { }
            }

            // Load saved printer
            string savedPrinter = s.GetValueOrDefault("default_printer", "");
            if (!string.IsNullOrEmpty(savedPrinter) && cboPrinter.Items.Contains(savedPrinter))
                cboPrinter.SelectedItem = savedPrinter;
            else
                cboPrinter.SelectedIndex = 0;
            string savedLabelPrinter = s.GetValueOrDefault("label_printer", "");
            if (!string.IsNullOrEmpty(savedLabelPrinter) && cboLabelPrinter.Items.Contains(savedLabelPrinter))
                cboLabelPrinter.SelectedItem = savedLabelPrinter;
            else
                cboLabelPrinter.SelectedIndex = 0;
        }

        private void BtnLogo_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Select Logo",
                Filter = "Image Files|*.png;*.jpg;*.jpeg;*.bmp"
            };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                _logoPath = dlg.FileName;
                picLogo.Image = Image.FromFile(_logoPath);
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            var settings = new Dictionary<string, string>
            {
                ["clinic_name"] = txtClinicName.Text.Trim(),
                ["clinic_name_th"] = txtClinicNameTh.Text.Trim(),
                ["license_number"] = txtLicenseNumber.Text.Trim(),
                ["clinic_address"] = txtAddress.Text.Trim(),
                ["clinic_address_th"] = txtAddressTh.Text.Trim(),
                ["clinic_phone"] = txtPhone.Text.Trim(),
                ["clinic_email"] = txtEmail.Text.Trim(),
                ["clinic_website"] = txtWebsite.Text.Trim(),
                ["tax_id"] = txtTaxId.Text.Trim(),
                ["invoice_footer"] = txtFooter.Text.Trim(),
                ["invoice_footer_th"] = txtFooterTh.Text.Trim(),
                ["clinic_logo"] = _logoPath,
                ["clinic_hours"] = txtHours.Text.Trim(),
                ["default_printer"] = cboPrinter.SelectedIndex > 0
                                            ? cboPrinter.SelectedItem?.ToString() ?? ""
                                            : "",
                ["label_printer"] = cboLabelPrinter.SelectedIndex > 0
                        ? cboLabelPrinter.SelectedItem?.ToString() ?? "" : "",
                ["label_width_mm"] = txtLabelWidth.Text.Trim(),
                ["label_height_mm"] = txtLabelHeight.Text.Trim(),
            };

            _dal.SaveAll(settings);
            AppSettings.Reload();

            MessageBox.Show(
                "บันทึกการตั้งค่าเรียบร้อย!\nSettings saved successfully!",
                "✅ Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}