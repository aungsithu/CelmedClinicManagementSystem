using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;
using iText.IO.Font;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;

namespace ClinicManagementSystem
{
    public static class MedicalCertificatePdfGenerator
    {
        public static void Print(MedicalCertificate c)
        {
            var path = Path.Combine(Path.GetTempPath(),
                $"MedCert_{c.CertNo}_{DateTime.Now:yyyyMMddHHmm}.pdf");

            var fontPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fonts", "Sarabun-Regular.ttf");
            var fontBoldPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fonts", "Sarabun-Bold.ttf");

            using var writer = new PdfWriter(path);
            using var pdf = new PdfDocument(writer);
            using var doc = new Document(pdf, iText.Kernel.Geom.PageSize.A4);

            doc.SetMargins(40, 50, 40, 50);

            var font = PdfFontFactory.CreateFont(fontPath, PdfEncodings.IDENTITY_H);
            var fontBold = PdfFontFactory.CreateFont(fontBoldPath, PdfEncodings.IDENTITY_H);

            var navy = new DeviceRgb(30, 41, 59);
            var blue = new DeviceRgb(33, 150, 243);
            var gray = new DeviceRgb(100, 116, 139);
            var light = new DeviceRgb(241, 245, 249);

            // ── Clinic Header ────────────────────────────
            var headerTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 3 }))
                .SetWidth(UnitValue.CreatePercentValue(100))
                .SetBorder(Border.NO_BORDER);

            // Logo placeholder
            var logoCell = new Cell()
                .SetBorder(Border.NO_BORDER)
                .SetWidth(80).SetHeight(80)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetVerticalAlignment(VerticalAlignment.MIDDLE);

            var logoPathMC = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                "Resources", "celmed_logo.png");
            if (File.Exists(logoPathMC))
            {
                var logo = new iText.Layout.Element.Image(
                    iText.IO.Image.ImageDataFactory.Create(logoPathMC))
                    .SetWidth(75).SetHeight(75);
                logoCell.Add(logo);
            }
            else
            {
                logoCell.SetBackgroundColor(blue)
                    .Add(new Paragraph("🏥")
                        .SetFont(fontBold).SetFontSize(30)
                        .SetFontColor(ColorConstants.WHITE));
            }

            var clinicCell = new Cell()
                .SetBorder(Border.NO_BORDER)
                .SetPaddingLeft(15)
                .Add(new Paragraph(AppSettings.ClinicName.ToUpper())
                    .SetFont(fontBold).SetFontSize(16).SetFontColor(navy))
                .Add(new Paragraph(AppSettings.Address)
                    .SetFont(font).SetFontSize(9).SetFontColor(gray))
                .Add(new Paragraph($"Tel: {AppSettings.Get("clinic_phone")}  |  Email: {AppSettings.Get("clinic_email")}")
                    .SetFont(font).SetFontSize(9).SetFontColor(gray))
                .Add(new Paragraph($"Website: {AppSettings.Get("clinic_website")}  |  {AppSettings.Get("clinic_hours")}")
                    .SetFont(font).SetFontSize(9).SetFontColor(gray));

            headerTable.AddCell(logoCell);
            headerTable.AddCell(clinicCell);
            doc.Add(headerTable);

            // Blue divider
            doc.Add(new Table(1).SetWidth(UnitValue.CreatePercentValue(100))
                .AddCell(new Cell().SetHeight(4).SetBackgroundColor(blue).SetBorder(Border.NO_BORDER)));

            doc.Add(new Paragraph(" ").SetFontSize(5));

            // ── Certificate Title ────────────────────────
            var titleTable = new Table(1)
                .SetWidth(UnitValue.CreatePercentValue(100));
            titleTable.AddCell(new Cell()
                .SetBackgroundColor(navy)
                .SetBorder(Border.NO_BORDER)
                .SetPadding(8)
                .SetTextAlignment(TextAlignment.CENTER)
                .Add(new Paragraph("MEDICAL CERTIFICATE / ใบรับรองแพทย์")
                    .SetFont(fontBold).SetFontSize(14)
                    .SetFontColor(ColorConstants.WHITE)));
            doc.Add(titleTable);

            doc.Add(new Paragraph(" ").SetFontSize(5));

            // ── Cert Info Row ────────────────────────────
            var infoRow = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 }))
                .SetWidth(UnitValue.CreatePercentValue(100))
                .SetBorder(Border.NO_BORDER);

            infoRow.AddCell(new Cell().SetBorder(Border.NO_BORDER)
                .Add(new Paragraph($"Certificate No: {c.CertNo}")
                    .SetFont(fontBold).SetFontSize(10).SetFontColor(blue)));
            infoRow.AddCell(new Cell().SetBorder(Border.NO_BORDER)
                .SetTextAlignment(TextAlignment.RIGHT)
                .Add(new Paragraph($"Issue Date: {c.IssueDate:dd MMMM yyyy}")
                    .SetFont(font).SetFontSize(10).SetFontColor(gray)));
            doc.Add(infoRow);

            doc.Add(new Paragraph(" ").SetFontSize(5));

            // ── Patient Info ─────────────────────────────
            doc.Add(SectionHeader("PATIENT INFORMATION / ข้อมูลผู้ป่วย", fontBold, light, navy));

            var patTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 }))
                .SetWidth(UnitValue.CreatePercentValue(100));

            patTable.AddCell(InfoCell("Patient Name / ชื่อ-นามสกุล", c.PatientName, fontBold, font));
            patTable.AddCell(InfoCell("Date of Birth / วันเกิด", c.PatientDOB, fontBold, font));
            patTable.AddCell(InfoCell("Gender / เพศ", c.PatientGender, fontBold, font));
            patTable.AddCell(InfoCell("Exam Date / วันตรวจ", c.ExamDate.ToString("dd MMMM yyyy"), fontBold, font));
            doc.Add(patTable);

            // ── Vital Signs ──────────────────────────────
            if (!string.IsNullOrEmpty(c.BloodPressure) || !string.IsNullOrEmpty(c.Pulse))
            {
                doc.Add(new Paragraph(" ").SetFontSize(3));
                doc.Add(SectionHeader("VITAL SIGNS / สัญญาณชีพ", fontBold, light, navy));

                var vitalTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1, 1, 1, 1 }))
                    .SetWidth(UnitValue.CreatePercentValue(100));

                vitalTable.AddCell(InfoCell("BP (mmHg)", c.BloodPressure, fontBold, font));
                vitalTable.AddCell(InfoCell("Pulse (bpm)", c.Pulse, fontBold, font));
                vitalTable.AddCell(InfoCell("Weight (kg)", c.Weight, fontBold, font));
                vitalTable.AddCell(InfoCell("Height (cm)", c.Height, fontBold, font));
                vitalTable.AddCell(InfoCell("Temp (°C)", c.Temperature, fontBold, font));
                doc.Add(vitalTable);
            }

            // ── Diagnosis ────────────────────────────────
            doc.Add(new Paragraph(" ").SetFontSize(3));
            doc.Add(SectionHeader("DIAGNOSIS / การวินิจฉัย", fontBold, light, navy));

            var diagTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 }))
                .SetWidth(UnitValue.CreatePercentValue(100));
            diagTable.AddCell(InfoCell("Diagnosis (English)", c.Diagnosis, fontBold, font));
            diagTable.AddCell(InfoCell("การวินิจฉัย (ไทย)", c.DiagnosisTh, fontBold, font));
            doc.Add(diagTable);

            // ── Rest Period ──────────────────────────────
            if (c.RestDays > 0)
            {
                doc.Add(new Paragraph(" ").SetFontSize(3));
                doc.Add(SectionHeader("REST PERIOD / ระยะพักฟื้น", fontBold, light, navy));

                var restTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1, 1 }))
                    .SetWidth(UnitValue.CreatePercentValue(100));
                restTable.AddCell(InfoCell("Rest Days / จำนวนวันพัก", $"{c.RestDays} day(s)", fontBold, font));
                restTable.AddCell(InfoCell("From / ตั้งแต่", c.RestFrom?.ToString("dd/MM/yyyy") ?? "-", fontBold, font));
                restTable.AddCell(InfoCell("To / ถึง", c.RestTo?.ToString("dd/MM/yyyy") ?? "-", fontBold, font));
                doc.Add(restTable);
            }

            // ── Remarks ──────────────────────────────────
            if (!string.IsNullOrEmpty(c.Remarks))
            {
                doc.Add(new Paragraph(" ").SetFontSize(3));
                doc.Add(SectionHeader("REMARKS / หมายเหตุ", fontBold, light, navy));
                var remTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 }))
                    .SetWidth(UnitValue.CreatePercentValue(100));
                remTable.AddCell(InfoCell("Remarks", c.Remarks, fontBold, font));
                remTable.AddCell(InfoCell("หมายเหตุ", c.RemarksTh, fontBold, font));
                doc.Add(remTable);
            }

            // ── Purpose ──────────────────────────────────
            doc.Add(new Paragraph(" ").SetFontSize(5));
            doc.Add(new Paragraph($"This certificate is issued for: {c.Purpose}")
                .SetFont(fontBold).SetFontSize(10).SetFontColor(navy));

            // ── Signature ────────────────────────────────
            doc.Add(new Paragraph("\n\n"));
            var sigTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 }))
                .SetWidth(UnitValue.CreatePercentValue(100))
                .SetBorder(Border.NO_BORDER);

            sigTable.AddCell(new Cell().SetBorder(Border.NO_BORDER)
                .Add(new Paragraph($"Attending Physician / แพทย์ผู้ตรวจ")
                    .SetFont(font).SetFontSize(9).SetFontColor(gray))
                .Add(new Paragraph("\n\n_______________________________")
                    .SetFont(font).SetFontSize(10))
                .Add(new Paragraph($"Dr. {c.DoctorName}")
                    .SetFont(fontBold).SetFontSize(10).SetFontColor(navy))
                .Add(new Paragraph($"Date: {c.IssueDate:dd/MM/yyyy}")
                    .SetFont(font).SetFontSize(9).SetFontColor(gray)));

            sigTable.AddCell(new Cell().SetBorder(Border.NO_BORDER)
                .SetTextAlignment(TextAlignment.RIGHT)
                .Add(new Paragraph("Official Stamp / ตราประทับ")
                    .SetFont(font).SetFontSize(9).SetFontColor(gray))
                .Add(new Paragraph("\n\n\n")
                    .SetFont(font).SetFontSize(10))
                .Add(new Paragraph("[  CLINIC STAMP  ]")
                    .SetFont(fontBold).SetFontSize(9).SetFontColor(gray)));

            doc.Add(sigTable);

            // Blue footer line
            doc.Add(new Table(1).SetWidth(UnitValue.CreatePercentValue(100))
                .AddCell(new Cell().SetHeight(4).SetBackgroundColor(blue).SetBorder(Border.NO_BORDER)));
            doc.Add(new Paragraph("This document is computer generated and valid without signature stamp if verified electronically.")
                .SetFont(font).SetFontSize(7).SetFontColor(gray)
                .SetTextAlignment(TextAlignment.CENTER));

            doc.Close();

            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo(path) { UseShellExecute = true });
        }

        private static Table SectionHeader(string text, PdfFont fontBold, DeviceRgb bg, DeviceRgb fg)
        {
            var t = new Table(1).SetWidth(UnitValue.CreatePercentValue(100));
            t.AddCell(new Cell()
                .SetBackgroundColor(bg)
                .SetBorder(Border.NO_BORDER)
                .SetPadding(5)
                .Add(new Paragraph(text)
                    .SetFont(fontBold).SetFontSize(10).SetFontColor(fg)));
            return t;
        }

        private static Cell InfoCell(string label, string value, PdfFont fontBold, PdfFont font)
        {
            return new Cell()
                .SetPadding(6)
                .Add(new Paragraph(label)
                    .SetFont(fontBold).SetFontSize(8)
                    .SetFontColor(new DeviceRgb(100, 116, 139)))
                .Add(new Paragraph(string.IsNullOrEmpty(value) ? "-" : value)
                    .SetFont(font).SetFontSize(10));
        }
    }
}