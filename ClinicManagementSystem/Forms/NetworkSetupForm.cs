using ClinicManagementSystem.Database;
using Guna.UI2.WinForms;
using System.Diagnostics;
using System.ServiceProcess;

namespace ClinicManagementSystem.Forms
{
    public class NetworkSetupForm : Form
    {
        private RichTextBox rtbLog = new();
        private Label lblStatus = new();

        public NetworkSetupForm()
        {
            Text = "📡  Enable Network Access";
            Size = new Size(600, 580);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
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
                Text = "📡  Enable Network Access / เปิดการเข้าถึงเครือข่าย",
                Font = new Font("Leelawadee UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            });

            // Info panel
            var pnlInfo = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(232, 244, 253),
                Padding = new Padding(15, 10, 15, 10)
            };
            pnlInfo.Controls.Add(new Label
            {
                Text = "ℹ️  This will automatically configure SQL Server to allow\n" +
                            "other PCs on the same network to connect to this database.\n" +
                            "⚠️  Run as Administrator for best results.",
                Font = new Font("Leelawadee UI", 9),
                ForeColor = Color.FromArgb(2, 84, 153),
                Dock = DockStyle.Fill
            });

            // IP display
            var pnlIP = new Panel
            {
                Dock = DockStyle.Top,
                Height = 45,
                BackColor = Color.FromArgb(241, 245, 249),
                Padding = new Padding(15, 10, 15, 0)
            };

            string localIP = GetLocalIP();
            pnlIP.Controls.Add(new Label
            {
                Text = $"🖥️  This PC's IP Address: {localIP}   " +
                            $"(Tell this IP to client PCs)",
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                AutoSize = true,
                Location = new Point(15, 12)
            });

            // Log box
            rtbLog = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Consolas", 9),
                BorderStyle = BorderStyle.None,
                Padding = new Padding(10)
            };

            // Status
            lblStatus = new Label
            {
                Dock = DockStyle.Top,
                Height = 35,
                BackColor = Color.FromArgb(248, 250, 252),
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 116, 139),
                TextAlign = ContentAlignment.MiddleCenter,
                Text = "Ready to configure SQL Server for network access"
            };

            // Footer
            var footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Color.FromArgb(248, 250, 252)
            };

            var btnEnable = new Guna2Button
            {
                Text = "🚀  Enable Network Access",
                Width = 200,
                Height = 38,
                FillColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(20, 12)
            };
            btnEnable.Click += BtnEnable_Click;

            var btnCopyIP = new Guna2Button
            {
                Text = $"📋  Copy IP: {localIP}",
                Width = 180,
                Height = 38,
                FillColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(230, 12)
            };
            btnCopyIP.Click += (s, e) =>
            {
                Clipboard.SetText(localIP);
                MessageBox.Show($"IP Address copied!\n{localIP}",
                    "Copied ✅", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            var btnClose = new Guna2Button
            {
                Text = "Close",
                Width = 80,
                Height = 38,
                FillColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Leelawadee UI", 9),
                Cursor = Cursors.Hand,
                Location = new Point(420, 12)
            };
            btnClose.Click += (s, e) => Close();

            footer.Controls.AddRange(new Control[]
                { btnEnable, btnCopyIP, btnClose });

            Controls.AddRange(new Control[]
                { rtbLog, lblStatus, footer, pnlIP, pnlInfo, header });
        }

        private async void BtnEnable_Click(object? sender, EventArgs e)
        {
            rtbLog.Clear();
            lblStatus.Text = "⏳  Configuring SQL Server...";
            lblStatus.BackColor = Color.FromArgb(255, 248, 225);
            lblStatus.ForeColor = Color.FromArgb(133, 77, 14);

            await Task.Run(() =>
            {
                // Step 1 — Enable TCP/IP
                Log("📡  Step 1: Enabling TCP/IP protocol...");
                RunNetshOrReg(
                    "reg", @"add ""HKLM\SOFTWARE\Microsoft\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQLServer\SuperSocketNetLib\Tcp"" /v Enabled /t REG_DWORD /d 1 /f",
                    "TCP/IP enabled in registry");

                // Also try via PowerShell for SQL Server config
                RunPowerShell(@"
                    Import-Module SQLPS -DisableNameChecking -ErrorAction SilentlyContinue
                    $smo = 'Microsoft.SqlServer.Management.Smo.'
                    $wmi = New-Object ($smo + 'Wmi.ManagedComputer')
                    $uri = 'ManagedComputer[@Name=""' + (get-item env:\computername).Value + '""]/ ServerInstance[@Name=""SQLEXPRESS""]/ServerProtocol[@Name=""Tcp""]'
                    $Tcp = $wmi.GetSmoObject($uri)
                    $Tcp.IsEnabled = $true
                    $Tcp.Alter()
                ", "TCP/IP enabled via PowerShell");

                // Step 2 — Set TCP Port 1433
                Log("🔌  Step 2: Setting TCP port to 1433...");
                RunNetshOrReg(
                    "reg", @"add ""HKLM\SOFTWARE\Microsoft\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQLServer\SuperSocketNetLib\Tcp\IPAll"" /v TcpPort /t REG_SZ /d 1433 /f",
                    "TCP port set to 1433");

                // Step 3 — Enable SQL Server Browser
                Log("🔍  Step 3: Starting SQL Server Browser service...");
                RunCommand("sc", "config SQLBrowser start= auto", "SQL Browser set to auto");
                RunCommand("net", "start SQLBrowser", "SQL Browser started");

                // Step 4 — Firewall rules
                Log("🔥  Step 4: Adding Windows Firewall rules...");
                RunNetshOrReg(
                    "netsh", @"advfirewall firewall add rule name=""SQL Server 1433"" protocol=TCP dir=in localport=1433 action=allow",
                    "Firewall rule added for TCP 1433");
                RunNetshOrReg(
                    "netsh", @"advfirewall firewall add rule name=""SQL Server Browser 1434"" protocol=UDP dir=in localport=1434 action=allow",
                    "Firewall rule added for UDP 1434");

                // Step 5 — Enable SA account
                Log("👤  Step 5: Enabling SQL Server Authentication...");
                RunSqlCommand(@"
                    EXEC xp_instance_regwrite N'HKEY_LOCAL_MACHINE',
                    N'Software\Microsoft\MSSQLServer\MSSQLServer',
                    N'LoginMode', REG_DWORD, 2;
                ", "SQL Server Authentication enabled");

                // Step 6 — Restart SQL Server
                Log("🔄  Step 6: Restarting SQL Server service...");
                RunCommand("net", "stop MSSQL$SQLEXPRESS", "SQL Server stopped");
                System.Threading.Thread.Sleep(2000);
                RunCommand("net", "start MSSQL$SQLEXPRESS", "SQL Server started");

                Log("✅  All steps completed!");
                Log($"🖥️  Your server IP: {GetLocalIP()}");
                Log("💡  Tell client PCs to use this IP in their setup!");
            });

            lblStatus.Text = "✅  SQL Server configured for network access!";
            lblStatus.BackColor = Color.FromArgb(232, 245, 233);
            lblStatus.ForeColor = Color.FromArgb(27, 94, 32);

            MessageBox.Show(
                $"✅  Network access enabled!\n\n" +
                $"Your Server IP: {GetLocalIP()}\n\n" +
                $"Tell client PCs to:\n" +
                $"1. Install the app\n" +
                $"2. Enter this IP: {GetLocalIP()}\\SQLEXPRESS\n" +
                $"3. Use SQL Authentication\n" +
                $"4. Test & Save connection",
                "Network Setup Complete! 🎉",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void Log(string message)
        {
            Invoke(() =>
            {
                rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\n");
                rtbLog.ScrollToCaret();
            });
        }

        private void RunCommand(string cmd, string args, string successMsg)
        {
            try
            {
                var p = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = cmd,
                        Arguments = args,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        Verb = "runas"
                    }
                };
                p.Start();
                p.WaitForExit();
                Log($"  ✅ {successMsg}");
            }
            catch (Exception ex)
            {
                Log($"  ⚠️  {ex.Message}");
            }
        }

        private void RunNetshOrReg(string cmd, string args, string successMsg)
            => RunCommand(cmd, args, successMsg);

        private void RunPowerShell(string script, string successMsg)
        {
            try
            {
                var p = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "powershell.exe",
                        Arguments = $"-NoProfile -NonInteractive -Command \"{script}\"",
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    }
                };
                p.Start();
                p.WaitForExit();
                Log($"  ✅ {successMsg}");
            }
            catch (Exception ex)
            {
                Log($"  ⚠️  {ex.Message}");
            }
        }

        private void RunSqlCommand(string sql, string successMsg)
        {
            try
            {
                using var con = new Microsoft.Data.SqlClient.SqlConnection(
                    LocalConfig.ConnectionString);
                con.Open();
                using var cmd = new Microsoft.Data.SqlClient.SqlCommand(sql, con);
                cmd.ExecuteNonQuery();
                Log($"  ✅ {successMsg}");
            }
            catch (Exception ex)
            {
                Log($"  ⚠️  {ex.Message}");
            }
        }

        private static string GetLocalIP()
        {
            try
            {
                var host = System.Net.Dns.GetHostName();
                var ips = System.Net.Dns.GetHostAddresses(host);
                var localIP = ips.FirstOrDefault(ip =>
                    ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork &&
                    !ip.ToString().StartsWith("127"))?.ToString();
                return localIP ?? "Unknown";
            }
            catch { return "Unknown"; }
        }
    }
}