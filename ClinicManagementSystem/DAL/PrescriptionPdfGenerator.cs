using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;
using ClinicManagementSystem.Database;
using iText.IO.Font;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;


namespace ClinicManagementSystem.DAL
{
    public static class PrescriptionPdfGenerator
    {
        private static readonly DeviceRgb PrimaryColor = new(33, 150, 243);
        private static readonly DeviceRgb DarkColor = new(30, 41, 59);
        private static readonly DeviceRgb GrayColor = new(100, 116, 139);
        private static readonly DeviceRgb LightGray = new(241, 245, 249);
        private static readonly DeviceRgb GreenColor = new(76, 175, 80);

        private static string FontsPath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fonts");

        private static PdfFont GetNormalFont() =>
            PdfFontFactory.CreateFont(
                Path.Combine(FontsPath, "Sarabun-Regular.ttf"),
                PdfEncodings.IDENTITY_H);

        private static PdfFont GetBoldFont() =>
            PdfFontFactory.CreateFont(
                Path.Combine(FontsPath, "Sarabun-Bold.ttf"),
                PdfEncodings.IDENTITY_H);

        public static string Generate(Prescription prescription, Patient patient)
        {
            string fileName = $"Prescription_{prescription.PrescriptionID}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            string outputDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                "ClinicPrescriptions");

            Directory.CreateDirectory(outputDir);
            string filePath = Path.Combine(outputDir, fileName);

            using var writer = new PdfWriter(filePath);
            using var pdf = new PdfDocument(writer);
            using var document = new Document(pdf, iText.Kernel.Geom.PageSize.A4);
            document.SetMargins(40, 40, 40, 40);

            var bold = GetBoldFont();
            var normal = GetNormalFont();

            // ── HEADER ──────────────────────────────────────
            var headerTable = new Table(UnitValue.CreatePercentArray(new float[] { 60, 40 }))
                .UseAllAvailableWidth();

            var clinicCell = new Cell().SetBorder(Border.NO_BORDER);
            clinicCell.Add(new Paragraph(AppSettings.ClinicName)
                .SetFont(bold).SetFontSize(22).SetFontColor(PrimaryColor));
            clinicCell.Add(new Paragraph(AppSettings.ClinicNameTh)
                .SetFont(normal).SetFontSize(11).SetFontColor(GrayColor));
            clinicCell.Add(new Paragraph(AppSettings.AddressTh)
                .SetFont(normal).SetFontSize(9).SetFontColor(GrayColor));
            clinicCell.Add(new Paragraph($"โทร: {AppSettings.Phone}")
                .SetFont(normal).SetFontSize(9).SetFontColor(GrayColor));
            headerTable.AddCell(clinicCell);

            var rxCell = new Cell().SetBorder(Border.NO_BORDER)
                .SetTextAlignment(TextAlignment.RIGHT);
            rxCell.Add(new Paragraph("ใบสั่งยา / PRESCRIPTION")
                .SetFont(bold).SetFontSize(18).SetFontColor(DarkColor));
            rxCell.Add(new Paragraph($"เลขที่ RX-{prescription.PrescriptionID:D5}")
                .SetFont(bold).SetFontSize(12).SetFontColor(PrimaryColor));
            rxCell.Add(new Paragraph($"วันที่: {prescription.PrescribedDate:dd MMM yyyy}")
                .SetFont(normal).SetFontSize(9).SetFontColor(GrayColor));
            headerTable.AddCell(rxCell);
            document.Add(headerTable);

            document.Add(new LineSeparator(new iText.Kernel.Pdf.Canvas.Draw.SolidLine(1.5f))
                .SetMarginTop(10).SetMarginBottom(20));

            // ── PATIENT & DOCTOR INFO ─────────────────────
            var infoTable = new Table(UnitValue.CreatePercentArray(new float[] { 50, 50 }))
                .UseAllAvailableWidth().SetMarginBottom(20);

            var patientCell = new Cell().SetBorder(Border.NO_BORDER)
                .SetBackgroundColor(LightGray).SetPadding(12);
            patientCell.Add(new Paragraph("ข้อมูลผู้ป่วย / PATIENT INFO")
                .SetFont(bold).SetFontSize(9).SetFontColor(GrayColor));
            patientCell.Add(new Paragraph(patient.FullName)
                .SetFont(bold).SetFontSize(14).SetFontColor(DarkColor));
            patientCell.Add(new Paragraph($"หมู่เลือด / Blood Type: {patient.BloodType}")
                .SetFont(normal).SetFontSize(9).SetFontColor(GrayColor));
            patientCell.Add(new Paragraph($"โทร / Phone: {patient.Phone}")
                .SetFont(normal).SetFontSize(9).SetFontColor(GrayColor));
            infoTable.AddCell(patientCell);

            var doctorCell = new Cell().SetBorder(Border.NO_BORDER)
                .SetBackgroundColor(LightGray).SetPadding(12)
                .SetTextAlignment(TextAlignment.RIGHT);
            doctorCell.Add(new Paragraph("แพทย์ผู้สั่งยา / PRESCRIBED BY")
                .SetFont(bold).SetFontSize(9).SetFontColor(GrayColor));
            doctorCell.Add(new Paragraph(prescription.DoctorName)
                .SetFont(bold).SetFontSize(14).SetFontColor(DarkColor));
            doctorCell.Add(new Paragraph($"วันที่สั่ง: {prescription.PrescribedDate:dd/MM/yyyy}")
                .SetFont(normal).SetFontSize(9).SetFontColor(GrayColor));
            infoTable.AddCell(doctorCell);
            document.Add(infoTable);

            // ── PRESCRIPTION TABLE ────────────────────────
            var rxTable = new Table(UnitValue.CreatePercentArray(
                new float[] { 25, 15, 20, 15, 25 }))
                .UseAllAvailableWidth().SetMarginBottom(20);

            foreach (var h in new[] {
                "ชื่อยา / Medicine",
                "ขนาด / Dosage",
                "ความถี่ / Frequency",
                "ระยะเวลา / Duration",
                "วิธีใช้ / Instructions" })
            {
                rxTable.AddHeaderCell(
                    new Cell().SetBackgroundColor(DarkColor).SetPadding(10)
                        .Add(new Paragraph(h).SetFont(bold).SetFontSize(9)
                            .SetFontColor(ColorConstants.WHITE)));
            }

            rxTable.AddCell(new Cell().SetPadding(10)
                .Add(new Paragraph(prescription.MedicineName)
                    .SetFont(bold).SetFontSize(10).SetFontColor(PrimaryColor)));
            rxTable.AddCell(new Cell().SetPadding(10)
                .Add(new Paragraph(prescription.Dosage)
                    .SetFont(normal).SetFontSize(10)));
            rxTable.AddCell(new Cell().SetPadding(10)
                .Add(new Paragraph(prescription.Frequency)
                    .SetFont(normal).SetFontSize(10)));
            rxTable.AddCell(new Cell().SetPadding(10)
                .Add(new Paragraph(prescription.Duration)
                    .SetFont(normal).SetFontSize(10)));
            rxTable.AddCell(new Cell().SetPadding(10)
                .Add(new Paragraph(prescription.Instructions)
                    .SetFont(normal).SetFontSize(10)));
            document.Add(rxTable);

            // ── NOTES ────────────────────────────────────
            if (!string.IsNullOrWhiteSpace(prescription.Notes))
            {
                var notesTable = new Table(UnitValue.CreatePercentArray(new float[] { 100 }))
                    .UseAllAvailableWidth().SetMarginBottom(20);
                var notesCell = new Cell().SetBackgroundColor(LightGray)
                    .SetPadding(12).SetBorder(Border.NO_BORDER);
                notesCell.Add(new Paragraph("หมายเหตุ / Notes")
                    .SetFont(bold).SetFontSize(10).SetFontColor(DarkColor));
                notesCell.Add(new Paragraph(prescription.Notes)
                    .SetFont(normal).SetFontSize(10).SetFontColor(GrayColor));
                notesTable.AddCell(notesCell);
                document.Add(notesTable);
            }

            // ── SIGNATURE ────────────────────────────────
            document.Add(new Paragraph("\n\n"));
            var sigTable = new Table(UnitValue.CreatePercentArray(new float[] { 50, 50 }))
                .UseAllAvailableWidth().SetMarginBottom(10);

            var patSigCell = new Cell().SetBorder(Border.NO_BORDER)
                .SetTextAlignment(TextAlignment.CENTER);
            patSigCell.Add(new Paragraph("____________________________")
                .SetFont(normal).SetFontSize(10));
            patSigCell.Add(new Paragraph("ลายเซ็นผู้ป่วย / Patient Signature")
                .SetFont(normal).SetFontSize(9).SetFontColor(GrayColor));
            sigTable.AddCell(patSigCell);

            var docSigCell = new Cell().SetBorder(Border.NO_BORDER)
                .SetTextAlignment(TextAlignment.CENTER);
            docSigCell.Add(new Paragraph("____________________________")
                .SetFont(normal).SetFontSize(10));
            docSigCell.Add(new Paragraph($"{prescription.DoctorName}")
                .SetFont(bold).SetFontSize(9).SetFontColor(DarkColor));
            docSigCell.Add(new Paragraph("ลายเซ็นแพทย์ / Doctor Signature")
                .SetFont(normal).SetFontSize(9).SetFontColor(GrayColor));
            sigTable.AddCell(docSigCell);
            document.Add(sigTable);

            // ── FOOTER ───────────────────────────────────
            document.Add(new LineSeparator(new iText.Kernel.Pdf.Canvas.Draw.SolidLine(0.5f))
                .SetMarginBottom(8));
            document.Add(new Paragraph("เอกสารนี้ออกโดยระบบคอมพิวเตอร์ ClinicMS / Computer-generated by ClinicMS")
                .SetFont(normal).SetFontSize(8).SetFontColor(GrayColor)
                .SetTextAlignment(TextAlignment.CENTER));

            return filePath;
        }
    }
}