using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;
using iText.IO.Font;
using iText.IO.Image;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using SystemPath = System.IO.Path;

namespace ClinicManagementSystem.DAL
{
    public static class DrugLabelGenerator
    {
        private static string FontsPath =>
            SystemPath.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fonts");

        private static PdfFont GetNormalFont() =>
            PdfFontFactory.CreateFont(
                SystemPath.Combine(FontsPath, "Sarabun-Regular.ttf"),
                PdfEncodings.IDENTITY_H);

        private static PdfFont GetBoldFont() =>
            PdfFontFactory.CreateFont(
                SystemPath.Combine(FontsPath, "Sarabun-Bold.ttf"),
                PdfEncodings.IDENTITY_H);

        // mm to points conversion (1mm = 2.8346 pt)
        private static float MmToPt(float mm) => mm * 2.8346f;

        public static string GenerateLabel(Prescription rx)
        {
            float widthMm = AppSettings.LabelWidthMm;
            float heightMm = AppSettings.LabelHeightMm;

            string fileName = $"Label_{rx.PrescriptionID}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            string outputDir = SystemPath.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                "DrugLabels");
            Directory.CreateDirectory(outputDir);
            string filePath = SystemPath.Combine(outputDir, fileName);

            var pageSize = new PageSize(MmToPt(widthMm), MmToPt(heightMm));

            using var writer = new PdfWriter(filePath);
            using var pdf = new PdfDocument(writer);
            using var doc = new Document(pdf, pageSize);
            doc.SetMargins(6, 8, 6, 8);

            var bold = GetBoldFont();
            var normal = GetNormalFont();

            // ── CLINIC NAME ───────────────────────────────
            string logoPath = SystemPath.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "Resources", "celmed_logo.png");

            if (File.Exists(logoPath))
            {
                var headerTable = new Table(UnitValue.CreatePercentArray(new float[] { 20, 80 }))
                    .UseAllAvailableWidth().SetMarginBottom(2);

                var logoCell = new Cell().SetBorder(Border.NO_BORDER)
                    .SetVerticalAlignment(VerticalAlignment.MIDDLE);
                var logo = new iText.Layout.Element.Image(ImageDataFactory.Create(logoPath))
                    .SetWidth(MmToPt(10)).SetHeight(MmToPt(10));
                logoCell.Add(logo);
                headerTable.AddCell(logoCell);

                var nameCell = new Cell().SetBorder(Border.NO_BORDER);
                nameCell.Add(new Paragraph(AppSettings.ClinicName)
                    .SetFont(bold).SetFontSize(8).SetMarginBottom(0));
                nameCell.Add(new Paragraph(AppSettings.AddressTh)
                    .SetFont(normal).SetFontSize(6).SetMarginBottom(0));
                nameCell.Add(new Paragraph($"โทร {AppSettings.Phone}")
                    .SetFont(normal).SetFontSize(6));
                headerTable.AddCell(nameCell);
                doc.Add(headerTable);
            }
            else
            {
                doc.Add(new Paragraph(AppSettings.ClinicName)
                    .SetFont(bold).SetFontSize(9).SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(1));
                doc.Add(new Paragraph($"{AppSettings.AddressTh}  โทร {AppSettings.Phone}")
                    .SetFont(normal).SetFontSize(6).SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(2));
            }

            // Divider
            doc.Add(new LineSeparator(
                new iText.Kernel.Pdf.Canvas.Draw.SolidLine(0.5f))
                .SetMarginBottom(3));

            // ── PATIENT NAME ──────────────────────────────
            doc.Add(new Paragraph(rx.PatientName)
                .SetFont(bold).SetFontSize(11)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetMarginBottom(2));

            // ── DRUG NAME ─────────────────────────────────
            doc.Add(new Paragraph(rx.MedicineName)
                .SetFont(bold).SetFontSize(13)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetMarginBottom(1));

            // ── DOSAGE ────────────────────────────────────
            if (!string.IsNullOrWhiteSpace(rx.Dosage))
                doc.Add(new Paragraph(rx.Dosage)
                    .SetFont(bold).SetFontSize(11)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(1));

            // ── FREQUENCY ─────────────────────────────────
            if (!string.IsNullOrWhiteSpace(rx.Frequency))
                doc.Add(new Paragraph(rx.Frequency)
                    .SetFont(normal).SetFontSize(10)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(1));

            // ── INSTRUCTIONS ──────────────────────────────
            if (!string.IsNullOrWhiteSpace(rx.Instructions))
                doc.Add(new Paragraph(rx.Instructions)
                    .SetFont(normal).SetFontSize(9)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(1));

            // ── QTY + DATE ────────────────────────────────
            var footerTable = new Table(UnitValue.CreatePercentArray(new float[] { 50, 50 }))
                .UseAllAvailableWidth().SetMarginTop(3);

            footerTable.AddCell(new Cell().SetBorder(Border.NO_BORDER)
                .Add(new Paragraph($"จำนวน: {rx.DrugQty} {(string.IsNullOrEmpty(rx.Notes) ? "" : rx.Notes)}")
                    .SetFont(normal).SetFontSize(8)));

            footerTable.AddCell(new Cell().SetBorder(Border.NO_BORDER)
                .SetTextAlignment(TextAlignment.RIGHT)
                .Add(new Paragraph($"วันที่: {rx.PrescribedDate:dd/MM/yyyy}")
                    .SetFont(normal).SetFontSize(8)));

            doc.Add(footerTable);

            return filePath;
        }

        public static void PrintLabel(Prescription rx)
        {
            string pdfPath = GenerateLabel(rx);
            string printerName = AppSettings.LabelPrinter;

            if (string.IsNullOrEmpty(printerName))
            {
                // No label printer set — just open PDF
                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo
                    { FileName = pdfPath, UseShellExecute = true });
                return;
            }

            // Try SumatraPDF for silent printing
            string sumatraPath = SystemPath.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SumatraPDF", "SumatraPDF.exe");

            if (File.Exists(sumatraPath))
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = sumatraPath,
                    Arguments = $"-print-to \"{printerName}\" -silent \"{pdfPath}\"",
                    CreateNoWindow = true,
                    UseShellExecute = false
                });
            }
            else
            {
                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo
                    { FileName = pdfPath, UseShellExecute = true });
            }
        }

        // Print multiple labels at once
        public static void PrintLabels(List<Prescription> prescriptions)
        {
            foreach (var rx in prescriptions)
                PrintLabel(rx);
        }
    }
}