using ClinicManagementSystem.Models;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace ClinicManagementSystem.DAL
{
    public static class ExcelExporter
    {
        // ── HELPERS ──────────────────────────────────────
        private static void StyleHeader(ExcelRange cell, string text,
            System.Drawing.Color bgColor)
        {
            cell.Value = text;
            cell.Style.Font.Bold = true;
            cell.Style.Font.Color.SetColor(System.Drawing.Color.White);
            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
            cell.Style.Fill.BackgroundColor.SetColor(bgColor);
            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
        }

        private static void StyleCell(ExcelRange cell, object? value,
            bool center = false, string? format = null)
        {
            cell.Value = value;
            if (format != null) cell.Style.Numberformat.Format = format;
            cell.Style.HorizontalAlignment = center
                ? ExcelHorizontalAlignment.Center
                : ExcelHorizontalAlignment.Left;
            cell.Style.Border.BorderAround(ExcelBorderStyle.Hair);
        }

        private static void AddTitle(ExcelWorksheet ws, string title,
            string subtitle, int cols)
        {
            ws.Cells[1, 1, 1, cols].Merge = true;
            ws.Cells[1, 1].Value = Database.AppSettings.ClinicName;
            ws.Cells[1, 1].Style.Font.Bold = true;
            ws.Cells[1, 1].Style.Font.Size = 14;
            ws.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            ws.Cells[2, 1, 2, cols].Merge = true;
            ws.Cells[2, 1].Value = title;
            ws.Cells[2, 1].Style.Font.Bold = true;
            ws.Cells[2, 1].Style.Font.Size = 12;
            ws.Cells[2, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            ws.Cells[3, 1, 3, cols].Merge = true;
            ws.Cells[3, 1].Value = subtitle;
            ws.Cells[3, 1].Style.Font.Size = 10;
            ws.Cells[3, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[3, 1].Style.Font.Color.SetColor(System.Drawing.Color.Gray);
        }

        // ── PATIENTS ─────────────────────────────────────
        public static string ExportPatients(List<Patient> patients)
        {
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using var pkg = new ExcelPackage();
            var ws = pkg.Workbook.Worksheets.Add("Patients");

            var headerColor = System.Drawing.Color.FromArgb(33, 150, 243);
            var altColor = System.Drawing.Color.FromArgb(235, 245, 255);

            AddTitle(ws, "Patient List / รายชื่อผู้ป่วย",
                $"Generated: {DateTime.Now:dd MMM yyyy HH:mm}", 9);

            var headers = new[] {
                "No.", "Patient ID", "Full Name / ชื่อ-นามสกุล",
                "Date of Birth", "Gender", "Phone", "Email",
                "Blood Type", "Address" };

            for (int i = 0; i < headers.Length; i++)
                StyleHeader(ws.Cells[5, i + 1], headers[i], headerColor);

            int row = 6;
            foreach (var p in patients)
            {
                bool alt = (row % 2 == 0);
                var rowCells = ws.Cells[row, 1, row, 9];
                if (alt)
                {
                    rowCells.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rowCells.Style.Fill.BackgroundColor.SetColor(altColor);
                }

                StyleCell(ws.Cells[row, 1], row - 5, true);
                StyleCell(ws.Cells[row, 2], p.PatientID, true);
                StyleCell(ws.Cells[row, 3], p.FullName);
                StyleCell(ws.Cells[row, 4],
                    p.DateOfBirth?.ToString("dd/MM/yyyy") ?? "-", true);
                StyleCell(ws.Cells[row, 5], p.Gender, true);
                StyleCell(ws.Cells[row, 6], p.Phone);
                StyleCell(ws.Cells[row, 7], p.Email);
                StyleCell(ws.Cells[row, 8], p.BloodType, true);
                StyleCell(ws.Cells[row, 9], p.Address);
                ws.Row(row).Height = 20;
                row++;
            }

            ws.Cells[row + 1, 1, row + 1, 9].Merge = true;
            ws.Cells[row + 1, 1].Value = $"Total Patients: {patients.Count}";
            ws.Cells[row + 1, 1].Style.Font.Bold = true;

            ws.Cells[5, 1, row, 9].AutoFitColumns();
            ws.Column(1).Width = 6;
            ws.Column(2).Width = 10;
            ws.Row(5).Height = 25;

            return SaveFile(pkg, "Patients");
        }

        // ── APPOINTMENTS ──────────────────────────────────
        public static string ExportAppointments(List<Appointment> appointments)
        {
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using var pkg = new ExcelPackage();
            var ws = pkg.Workbook.Worksheets.Add("Appointments");

            var headerColor = System.Drawing.Color.FromArgb(103, 58, 183);
            var altColor = System.Drawing.Color.FromArgb(243, 240, 255);

            AddTitle(ws, "Appointment List / รายการนัดหมาย",
                $"Generated: {DateTime.Now:dd MMM yyyy HH:mm}", 8);

            var headers = new[] {
                "No.", "Appt ID", "Patient Name", "Doctor Name",
                "Date & Time", "Reason", "Status", "Notes" };

            for (int i = 0; i < headers.Length; i++)
                StyleHeader(ws.Cells[5, i + 1], headers[i], headerColor);

            int row = 6;
            foreach (var a in appointments)
            {
                bool alt = (row % 2 == 0);
                var rowCells = ws.Cells[row, 1, row, 8];
                if (alt)
                {
                    rowCells.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rowCells.Style.Fill.BackgroundColor.SetColor(altColor);
                }

                var statusColor =
                    a.Status == "Completed" ? System.Drawing.Color.FromArgb(200, 230, 201) :
                    a.Status == "Cancelled" ? System.Drawing.Color.FromArgb(255, 205, 210) :
                    System.Drawing.Color.FromArgb(187, 222, 251);

                ws.Cells[row, 7].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[row, 7].Style.Fill.BackgroundColor.SetColor(statusColor);

                StyleCell(ws.Cells[row, 1], row - 5, true);
                StyleCell(ws.Cells[row, 2], a.AppointmentID, true);
                StyleCell(ws.Cells[row, 3], a.PatientName);
                StyleCell(ws.Cells[row, 4], a.DoctorName);
                StyleCell(ws.Cells[row, 5],
                    a.AppointmentDate.ToString("dd/MM/yyyy HH:mm"), true);
                StyleCell(ws.Cells[row, 6], a.Reason);
                StyleCell(ws.Cells[row, 7], a.Status, true);
                StyleCell(ws.Cells[row, 8], a.Notes);
                ws.Row(row).Height = 20;
                row++;
            }

            ws.Cells[row + 1, 1, row + 1, 8].Merge = true;
            ws.Cells[row + 1, 1].Value = $"Total Appointments: {appointments.Count}";
            ws.Cells[row + 1, 1].Style.Font.Bold = true;

            ws.Cells[5, 1, row, 8].AutoFitColumns();
            ws.Column(1).Width = 6;
            ws.Row(5).Height = 25;

            return SaveFile(pkg, "Appointments");
        }

        // ── BILLING ───────────────────────────────────────
        public static string ExportBilling(List<Billing> billings)
        {
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using var pkg = new ExcelPackage();
            var ws = pkg.Workbook.Worksheets.Add("Billing");

            var headerColor = System.Drawing.Color.FromArgb(244, 67, 54);
            var altColor = System.Drawing.Color.FromArgb(255, 235, 238);

            AddTitle(ws, "Billing Report / รายงานการเงิน",
                $"Generated: {DateTime.Now:dd MMM yyyy HH:mm}", 8);

            var headers = new[] {
                "No.", "Billing ID", "Patient Name",
                "Amount (฿)", "Paid (฿)", "Balance (฿)", "Status", "Date" };

            for (int i = 0; i < headers.Length; i++)
                StyleHeader(ws.Cells[5, i + 1], headers[i], headerColor);

            int row = 6;
            decimal total = 0;
            decimal paid = 0;
            decimal balance = 0;

            foreach (var b in billings)
            {
                bool alt = (row % 2 == 0);
                var rowCells = ws.Cells[row, 1, row, 8];
                if (alt)
                {
                    rowCells.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rowCells.Style.Fill.BackgroundColor.SetColor(altColor);
                }

                var statusColor =
                    b.Status == "Paid" ? System.Drawing.Color.FromArgb(200, 230, 201) :
                    b.Status == "Partial" ? System.Drawing.Color.FromArgb(255, 224, 178) :
                    System.Drawing.Color.FromArgb(255, 205, 210);

                ws.Cells[row, 7].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[row, 7].Style.Fill.BackgroundColor.SetColor(statusColor);

                decimal bal = b.Amount - b.PaidAmount;
                StyleCell(ws.Cells[row, 1], row - 5, true);
                StyleCell(ws.Cells[row, 2], b.BillingID, true);
                StyleCell(ws.Cells[row, 3], b.PatientName);
                StyleCell(ws.Cells[row, 4], (double)b.Amount, true, "#,##0.00");
                StyleCell(ws.Cells[row, 5], (double)b.PaidAmount, true, "#,##0.00");
                StyleCell(ws.Cells[row, 6], (double)bal, true, "#,##0.00");
                StyleCell(ws.Cells[row, 7], b.Status, true);
                StyleCell(ws.Cells[row, 8],
                    b.BillingDate.ToString("dd/MM/yyyy"), true);

                total += b.Amount;
                paid += b.PaidAmount;
                balance += bal;
                ws.Row(row).Height = 20;
                row++;
            }

            // Summary row
            row++;
            ws.Cells[row, 1, row, 3].Merge = true;
            ws.Cells[row, 1].Value = "TOTAL / รวม";
            ws.Cells[row, 1].Style.Font.Bold = true;
            ws.Cells[row, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
            ws.Cells[row, 1].Style.Fill.BackgroundColor.SetColor(
                System.Drawing.Color.FromArgb(30, 41, 59));
            ws.Cells[row, 1].Style.Font.Color.SetColor(System.Drawing.Color.White);
            ws.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            StyleCell(ws.Cells[row, 4], (double)total, true, "#,##0.00");
            StyleCell(ws.Cells[row, 5], (double)paid, true, "#,##0.00");
            StyleCell(ws.Cells[row, 6], (double)balance, true, "#,##0.00");
            ws.Cells[row, 4].Style.Font.Bold = true;
            ws.Cells[row, 5].Style.Font.Bold = true;
            ws.Cells[row, 6].Style.Font.Bold = true;
            ws.Row(row).Height = 22;

            ws.Cells[5, 1, row, 8].AutoFitColumns();
            ws.Column(1).Width = 6;
            ws.Row(5).Height = 25;

            return SaveFile(pkg, "Billing");
        }

        // ── PRESCRIPTIONS ─────────────────────────────────
        public static string ExportPrescriptions(List<Prescription> prescriptions)
        {
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using var pkg = new ExcelPackage();
            var ws = pkg.Workbook.Worksheets.Add("Prescriptions");

            var headerColor = System.Drawing.Color.FromArgb(76, 175, 80);
            var altColor = System.Drawing.Color.FromArgb(232, 245, 233);

            AddTitle(ws, "Prescription List / รายการใบสั่งยา",
                $"Generated: {DateTime.Now:dd MMM yyyy HH:mm}", 10);

            var headers = new[] {
                "No.", "RX ID", "Patient", "Doctor",
                "Medicine", "Dosage", "Frequency",
                "Duration", "Instructions", "Date" };

            for (int i = 0; i < headers.Length; i++)
                StyleHeader(ws.Cells[5, i + 1], headers[i], headerColor);

            int row = 6;
            foreach (var p in prescriptions)
            {
                bool alt = (row % 2 == 0);
                var rowCells = ws.Cells[row, 1, row, 10];
                if (alt)
                {
                    rowCells.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rowCells.Style.Fill.BackgroundColor.SetColor(altColor);
                }

                StyleCell(ws.Cells[row, 1], row - 5, true);
                StyleCell(ws.Cells[row, 2], p.PrescriptionID, true);
                StyleCell(ws.Cells[row, 3], p.PatientName);
                StyleCell(ws.Cells[row, 4], p.DoctorName);
                StyleCell(ws.Cells[row, 5], p.MedicineName);
                StyleCell(ws.Cells[row, 6], p.Dosage, true);
                StyleCell(ws.Cells[row, 7], p.Frequency);
                StyleCell(ws.Cells[row, 8], p.Duration);
                StyleCell(ws.Cells[row, 9], p.Instructions);
                StyleCell(ws.Cells[row, 10],
                    p.PrescribedDate.ToString("dd/MM/yyyy"), true);
                ws.Row(row).Height = 20;
                row++;
            }

            ws.Cells[row + 1, 1, row + 1, 10].Merge = true;
            ws.Cells[row + 1, 1].Value = $"Total Prescriptions: {prescriptions.Count}";
            ws.Cells[row + 1, 1].Style.Font.Bold = true;

            ws.Cells[5, 1, row, 10].AutoFitColumns();
            ws.Column(1).Width = 6;
            ws.Row(5).Height = 25;

            return SaveFile(pkg, "Prescriptions");
        }

        // ── SAVE FILE ─────────────────────────────────────
        private static string SaveFile(ExcelPackage pkg, string name)
        {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                "ClinicExports");
            Directory.CreateDirectory(dir);

            string path = Path.Combine(dir,
                $"{name}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
            pkg.SaveAs(new FileInfo(path));
            return path;
        }
    }
}