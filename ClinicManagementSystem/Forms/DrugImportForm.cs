using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Models;
using Guna.UI2.WinForms;
using System.Text;

namespace ClinicManagementSystem.Forms
{
    public class DrugImportForm : Form
    {
        private readonly DrugDAL _drugDAL = new();
        private DataGridView dgvPreview = new();
        private Label lblStatus = new();
        private List<Drug> _importData = new();

        public DrugImportForm()
        {
            this.Text = "💊 Import Drug Inventory";
            this.Size = new Size(900, 620);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.Font = new Font("Leelawadee UI", 9);
            this.MinimumSize = new Size(700, 500);
            BuildUI();
        }

        private void BuildUI()
        {
            // Header
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(30, 41, 59)
            };
            header.Controls.Add(new Label
            {
                Text = "💊  Import Drug Inventory from Excel / CSV",
                Font = new Font("Leelawadee UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            });

            // Toolbar
            var toolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(10, 8, 10, 8)
            };

            var btnDownloadTemplate = new Guna2Button
            {
                Text = "📥  Download Template",
                Width = 160,
                Height = 36,
                FillColor = Color.FromArgb(103, 58, 183),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(10, 9)
            };
            btnDownloadTemplate.Click += BtnDownloadTemplate_Click;

            var btnSelectFile = new Guna2Button
            {
                Text = "📂  Select Excel / CSV",
                Width = 150,
                Height = 36,
                FillColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(178, 9)
            };
            btnSelectFile.Click += BtnSelectFile_Click;

            var btnImport = new Guna2Button
            {
                Text = "✅  Import to Database",
                Width = 160,
                Height = 36,
                FillColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(336, 9),
                Enabled = false,
                Tag = "btnImport"
            };
            btnImport.Click += BtnImport_Click;

            lblStatus = new Label
            {
                Text = "ℹ️  Download the template first, fill in your drug data, then select the file to import.",
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(510, 14),
                AutoSize = true
            };

            toolbar.Controls.AddRange(new Control[]
                { btnDownloadTemplate, btnSelectFile, btnImport, lblStatus });

            // Preview grid
            dgvPreview = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                EnableHeadersVisualStyles = false,
                Font = new Font("Leelawadee UI", 9),
                GridColor = Color.FromArgb(226, 232, 240),
                RowTemplate = { Height = 36 }
            };
            dgvPreview.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = Color.FromArgb(71, 85, 105),
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                SelectionBackColor = Color.FromArgb(248, 250, 252),
                SelectionForeColor = Color.FromArgb(71, 85, 105)
            };

            // Bottom button
            var btnPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(10, 8, 10, 8),
                BackColor = Color.FromArgb(248, 250, 252)
            };
            var btnClose = new Guna2Button
            {
                Text = "Close",
                Width = 100,
                Height = 34,
                FillColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => Close();
            btnPanel.Controls.Add(btnClose);

            this.Controls.Add(dgvPreview);
            this.Controls.Add(btnPanel);
            this.Controls.Add(toolbar);
            this.Controls.Add(header);
        }

        private void BtnDownloadTemplate_Click(object? sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog
            {
                Title = "Save Drug Import Template",
                FileName = "DrugImportTemplate.xlsx",
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                DefaultExt = "xlsx"
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            try
            {
                // Copy embedded template to chosen path
                string templatePath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Templates", "DrugImportTemplate.xlsx");

                if (File.Exists(templatePath))
                {
                    File.Copy(templatePath, dlg.FileName, true);
                }
                else
                {
                    // Generate template on the fly if not found
                    GenerateTemplate(dlg.FileName);
                }

                if (MessageBox.Show(
                    $"Template saved!\n\n{dlg.FileName}\n\nOpen now?",
                    "Template Ready ✅",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(
                        new System.Diagnostics.ProcessStartInfo
                        { FileName = dlg.FileName, UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving template:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateTemplate(string path)
        {
            // Generate a simple CSV template as fallback
            var sb = new StringBuilder();
            sb.AppendLine("DrugCode,DrugName,GenericName,Category,Unit,UnitPrice,SellPrice,MinStock,CurrentStock,Description");
            sb.AppendLine("DRG001,Paracetamol 500mg (100 tablets),Paracetamol,Pain Relief,กล่อง,35,50,10,100,ยาแก้ปวดลดไข้");
            sb.AppendLine("DRG002,Vitamin C 1000mg (30 capsules),Ascorbic Acid,Vitamins,กล่อง,180,250,5,50,วิตามินซี");
            File.WriteAllText(path.Replace(".xlsx", ".csv"), sb.ToString(), Encoding.UTF8);
        }

        private void BtnSelectFile_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Select Drug Import File",
                Filter = "Excel & CSV Files (*.xlsx;*.csv)|*.xlsx;*.csv|Excel (*.xlsx)|*.xlsx|CSV (*.csv)|*.csv"
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            try
            {
                lblStatus.Text = "⏳  Reading file...";
                lblStatus.ForeColor = Color.FromArgb(33, 150, 243);

                _importData = dlg.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase)
                    ? ReadCsv(dlg.FileName)
                    : ReadExcel(dlg.FileName);

                if (_importData.Count == 0)
                {
                    lblStatus.Text = "⚠️  No data found in file!";
                    lblStatus.ForeColor = Color.FromArgb(244, 67, 54);
                    return;
                }

                // Show preview
                dgvPreview.DataSource = _importData;

                lblStatus.Text = $"✅  {_importData.Count} drugs ready to import. Click 'Import to Database'.";
                lblStatus.ForeColor = Color.FromArgb(76, 175, 80);

                // Enable import button
                foreach (Control c in this.Controls)
                    if (c is Panel p)
                        foreach (Control b in p.Controls)
                            if (b is Guna2Button btn && btn.Tag?.ToString() == "btnImport")
                                btn.Enabled = true;
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"❌  Error reading file: {ex.Message}";
                lblStatus.ForeColor = Color.FromArgb(244, 67, 54);
            }
        }

        private List<Drug> ReadCsv(string path)
        {
            var drugs = new List<Drug>();
            var lines = File.ReadAllLines(path, Encoding.UTF8);
            if (lines.Length < 2) return drugs;

            // Skip header row
            for (int i = 1; i < lines.Length; i++)
            {
                var cols = lines[i].Split(',');
                if (cols.Length < 2) continue;
                string name = cols.Length > 1 ? cols[1].Trim() : "";
                if (string.IsNullOrEmpty(name)) continue;

                drugs.Add(new Drug
                {
                    DrugCode = cols.Length > 0 ? cols[0].Trim() : $"IMP{i:04d}",
                    DrugName = name,
                    GenericName = cols.Length > 2 ? cols[2].Trim() : "",
                    Category = cols.Length > 3 ? cols[3].Trim() : "General",
                    Unit = cols.Length > 4 ? cols[4].Trim() : "เม็ด",
                    UnitPrice = cols.Length > 5 && decimal.TryParse(cols[5].Trim(), out var p) ? p : 0,
                    SellPrice = cols.Length > 6 && decimal.TryParse(cols[6].Trim(), out var sp) ? sp : 0,
                    MinStock = cols.Length > 7 && int.TryParse(cols[7].Trim(), out var ms) ? ms : 10,
                    CurrentStock = cols.Length > 8 && int.TryParse(cols[8].Trim(), out var cs) ? cs : 0,
                    Description = cols.Length > 9 ? cols[9].Trim() : ""
                });
            }
            return drugs;
        }

        private List<Drug> ReadExcel(string path)
        {
            var drugs = new List<Drug>();
            // Use ClosedXML or NPOI — since we use EPPlus/ClosedXML in project
            // Fallback: convert to CSV via simple read
            // We'll use a basic approach reading the xlsx as text
            // NOTE: Requires ClosedXML NuGet package
            try
            {
                using var package = new OfficeOpenXml.ExcelPackage(new FileInfo(path));
                var ws = package.Workbook.Worksheets[0];
                int rows = ws.Dimension?.Rows ?? 0;
                if (rows < 4) return drugs; // header at row 3, data from row 4

                for (int r = 4; r <= rows; r++)
                {
                    string name = ws.Cells[r, 2].Text.Trim();
                    if (string.IsNullOrEmpty(name)) continue;

                    drugs.Add(new Drug
                    {
                        DrugCode = ws.Cells[r, 1].Text.Trim().Length > 0
                                       ? ws.Cells[r, 1].Text.Trim()
                                       : $"IMP{r:04d}",
                        DrugName = name,
                        GenericName = ws.Cells[r, 3].Text.Trim(),
                        Category = ws.Cells[r, 4].Text.Trim().Length > 0
                                       ? ws.Cells[r, 4].Text.Trim() : "General",
                        Unit = ws.Cells[r, 5].Text.Trim().Length > 0
                                       ? ws.Cells[r, 5].Text.Trim() : "เม็ด",
                        UnitPrice = decimal.TryParse(ws.Cells[r, 6].Text, out var p) ? p : 0,
                        SellPrice = decimal.TryParse(ws.Cells[r, 7].Text, out var sp) ? sp : 0,
                        MinStock = int.TryParse(ws.Cells[r, 8].Text, out var ms) ? ms : 10,
                        CurrentStock = int.TryParse(ws.Cells[r, 9].Text, out var cs) ? cs : 0,
                        Description = ws.Cells[r, 10].Text.Trim()
                    });
                }
            }
            catch
            {
                // If EPPlus not available, ask user to use CSV
                throw new Exception(
                    "Cannot read .xlsx directly.\nPlease save the file as CSV and try again,\nor install EPPlus NuGet package.");
            }
            return drugs;
        }

        private async void BtnImport_Click(object? sender, EventArgs e)
        {
            if (_importData.Count == 0) return;

            if (MessageBox.Show(
                $"Import {_importData.Count} drugs to database?\n\n" +
                $"⚠️  Drugs with existing DrugCode will be skipped.",
                "Confirm Import",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes) return;

            lblStatus.Text = "⏳  Importing...";
            lblStatus.ForeColor = Color.FromArgb(33, 150, 243);

            var (success, skipped, errors) = await Task.Run(
                () => _drugDAL.ImportDrugs(_importData));

            string msg = $"✅  Import complete!\n\n" +
                         $"Imported : {success} drugs\n" +
                         $"Skipped  : {skipped} (already exist)\n";
            if (errors.Count > 0)
                msg += $"Errors   : {errors.Count}\n\n" +
                       string.Join("\n", errors.Take(5));

            lblStatus.Text = $"✅  Done! {success} imported, {skipped} skipped, {errors.Count} errors.";
            lblStatus.ForeColor = Color.FromArgb(76, 175, 80);

            MessageBox.Show(msg, "Import Result",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
        }
    }
}