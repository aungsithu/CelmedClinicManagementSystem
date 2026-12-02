using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;
using iText.IO.Font;
using iText.IO.Image;
using SystemPath = System.IO.Path;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Draw;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;

namespace ClinicManagementSystem.DAL
{
    public static class InvoiceGenerator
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

        public static string GenerateInvoice(Billing billing)
        {
            string fileName = $"Receipt_{billing.BillingID}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            string outputDir = SystemPath.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                "ClinicReceipts");
            Directory.CreateDirectory(outputDir);
            string filePath = SystemPath.Combine(outputDir, fileName);

            using var writer = new PdfWriter(filePath);
            using var pdf = new PdfDocument(writer);
            using var document = new Document(pdf, PageSize.A4);
            document.SetMargins(30, 40, 30, 40);

            var bold = GetBoldFont();
            var normal = GetNormalFont();

            // ── HEADER: Logo + Clinic Info ───────────────────
            var headerTable = new Table(UnitValue.CreatePercentArray(new float[] { 20, 80 }))
                .UseAllAvailableWidth()
                .SetMarginBottom(4);

            var logoCell = new Cell().SetBorder(Border.NO_BORDER)
                .SetVerticalAlignment(VerticalAlignment.MIDDLE);
            string logoPath = SystemPath.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "celmed_logo.png");
            if (File.Exists(logoPath))
            {
                var logo = new iText.Layout.Element.Image(ImageDataFactory.Create(logoPath))
                    .SetWidth(65).SetHeight(65);
                logoCell.Add(logo);
            }
            headerTable.AddCell(logoCell);

            var infoCell = new Cell().SetBorder(Border.NO_BORDER)
                .SetPaddingLeft(8);
            infoCell.Add(new Paragraph(AppSettings.ClinicNameTh)
                .SetFont(normal).SetFontSize(9).SetMarginBottom(1));
            infoCell.Add(new Paragraph(AppSettings.LicenseNumber)
                .SetFont(normal).SetFontSize(9).SetMarginBottom(1));
            infoCell.Add(new Paragraph(AppSettings.AddressTh)
                .SetFont(normal).SetFontSize(9).SetMarginBottom(1));
            infoCell.Add(new Paragraph($"โทรศัพท์ {AppSettings.Phone}")
                .SetFont(normal).SetFontSize(9));
            headerTable.AddCell(infoCell);
            document.Add(headerTable);

            // ── TITLE ─────────────────────────────────────────
            document.Add(new Paragraph("ใบเสร็จรับเงิน/ RECEIPT")
                .SetFont(bold).SetFontSize(16)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetMarginTop(6).SetMarginBottom(10));

            // ── RECEIPT NO + DATE ROW ─────────────────────────
            string receiptNo = $"RE-{billing.BillingID:D7}";
            var topInfoTable = new Table(UnitValue.CreatePercentArray(new float[] { 50, 50 }))
                .UseAllAvailableWidth().SetMarginBottom(6);

            var dateCell = new Cell().SetBorder(Border.NO_BORDER);
            dateCell.Add(new Paragraph($"วันที่/DATE  ............{billing.BillingDate:dd/MM/yyyy}............")
                .SetFont(normal).SetFontSize(10));
            topInfoTable.AddCell(dateCell);

            var receiptNoCell = new Cell().SetBorder(Border.NO_BORDER)
                .SetTextAlignment(TextAlignment.RIGHT);
            receiptNoCell.Add(new Paragraph($"เลขที่ใบเสร็จรับเงิน/NO.  .....{receiptNo}.....")
                .SetFont(bold).SetFontSize(10));
            topInfoTable.AddCell(receiptNoCell);
            document.Add(topInfoTable);

            // ── PATIENT INFO ──────────────────────────────────
            // Get patient details from billing
            var patientDAL = new PatientDAL();
            var patient = patientDAL.GetAllPatients()
                .FirstOrDefault(p => p.PatientID == billing.PatientID);

            string patientCode = patient != null ? $"63-{patient.PatientID:D6}" : "-";
            string patientName = billing.PatientName ?? "-";
            string address = patient?.Address ?? "-";
            string phone = patient?.Phone ?? "-";

            void AddDottedRow(string label, string value)
            {
                string dotted = value.PadRight(60, '.').Substring(0, Math.Max(value.Length, 50));
                document.Add(new Paragraph($"{label}  {value}")
                    .SetFont(normal).SetFontSize(10)
                    .SetBorderBottom(new DottedBorder(1))
                    .SetMarginBottom(4));
            }

            // Patient code + name on same row
            var patRow = new Table(UnitValue.CreatePercentArray(new float[] { 35, 65 }))
                .UseAllAvailableWidth().SetMarginBottom(4);
            var codeCell = new Cell().SetBorder(Border.NO_BORDER)
                .SetBorderBottom(new SolidBorder(0.5f));
            codeCell.Add(new Paragraph($"รหัสคนไข้  {patientCode}")
                .SetFont(normal).SetFontSize(10));
            patRow.AddCell(codeCell);
            var nameCell = new Cell().SetBorder(Border.NO_BORDER)
                .SetBorderBottom(new SolidBorder(0.5f)).SetPaddingLeft(10);
            nameCell.Add(new Paragraph($"ชื่อคนไข้/NAME  {patientName}")
                .SetFont(normal).SetFontSize(10));
            patRow.AddCell(nameCell);
            document.Add(patRow);

            // Address row
            var addrRow = new Table(UnitValue.CreatePercentArray(new float[] { 100 }))
                .UseAllAvailableWidth().SetMarginBottom(4);
            var addrCell2 = new Cell().SetBorder(Border.NO_BORDER)
                .SetBorderBottom(new SolidBorder(0.5f));
            addrCell2.Add(new Paragraph($"ที่อยู่/ADDRESS  {address}")
                .SetFont(normal).SetFontSize(10));
            addrRow.AddCell(addrCell2);
            document.Add(addrRow);

            // Phone row
            var phoneRow = new Table(UnitValue.CreatePercentArray(new float[] { 100 }))
                .UseAllAvailableWidth().SetMarginBottom(12);
            var phoneCell2 = new Cell().SetBorder(Border.NO_BORDER)
                .SetBorderBottom(new SolidBorder(0.5f));
            phoneCell2.Add(new Paragraph($"เบอร์โทรศัพท์/TEL.  {phone}")
                .SetFont(normal).SetFontSize(10));
            phoneRow.AddCell(phoneCell2);
            document.Add(phoneRow);

            // ── ITEMS TABLE ───────────────────────────────────
            var itemTable = new Table(UnitValue.CreatePercentArray(
                new float[] { 8, 15, 40, 12, 12, 13 }))
                .UseAllAvailableWidth().SetMarginBottom(0);

            // Header row
            string[] headers = { "ลำดับ\nItem", "รหัส\nCode", "รายการ\nDescription",
                                  "จำนวน\nQuantity", "ราคาต่อหน่วย\nPrice/Unit", "ราคารวม\nAmount" };
            foreach (var h in headers)
            {
                itemTable.AddHeaderCell(
                    new Cell().SetBackgroundColor(ColorConstants.WHITE)
                        .SetBorder(new SolidBorder(0.5f))
                        .SetPaddingTop(4).SetPaddingBottom(4)
                        .SetPaddingLeft(4).SetPaddingRight(4)
                        .SetTextAlignment(TextAlignment.CENTER)
                        .Add(new Paragraph(h).SetFont(bold).SetFontSize(9).SetMultipliedLeading(1)));
            }

            // Get billing items — use description field or create from billing amount
            var billingDAL = new BillingDAL();
            var billingDetails = billingDAL.GetBillingById(billing.BillingID);

            // Try to get prescription items for this billing
            var prescDAL = new PrescriptionDAL();
            var rxItems = prescDAL.GetByPatient(billing.PatientID).ToList();

            decimal subtotal = 0;
            int itemNo = 1;

            if (rxItems.Any())
            {
                // REPLACE WITH:
                foreach (var rx in rxItems)
                {
                    subtotal += billing.Amount;

                    itemTable.AddCell(MakeItemCell(normal, itemNo.ToString(), TextAlignment.CENTER));
                    itemTable.AddCell(MakeItemCell(normal, "-", TextAlignment.CENTER));
                    itemTable.AddCell(MakeItemCell(normal, rx.MedicineName ?? "ค่าบริการทางการแพทย์", TextAlignment.LEFT));
                    itemTable.AddCell(MakeItemCell(normal, rx.DrugQty.ToString(), TextAlignment.CENTER));
                    itemTable.AddCell(MakeItemCell(normal, $"{billing.Amount:N2}", TextAlignment.RIGHT));
                    itemTable.AddCell(MakeItemCell(normal, $"{billing.Amount:N2}", TextAlignment.RIGHT));
                    itemNo++;
                    break; // one line per billing for now
                }
            }
            else
            {
                // Fallback — show billing amount as single item
                subtotal = billing.Amount;
                subtotal = billing.Amount;
                itemTable.AddCell(MakeItemCell(normal, "1", TextAlignment.CENTER));
                itemTable.AddCell(MakeItemCell(normal, "-", TextAlignment.CENTER));
                itemTable.AddCell(MakeItemCell(normal, "ค่าบริการทางการแพทย์ / Medical Service",
                    TextAlignment.LEFT));
                itemTable.AddCell(MakeItemCell(normal, "1", TextAlignment.CENTER));
                itemTable.AddCell(MakeItemCell(normal, $"{billing.Amount:N2}",
                    TextAlignment.RIGHT));
                itemTable.AddCell(MakeItemCell(normal, $"{billing.Amount:N2}",
                    TextAlignment.RIGHT));
            }
            

            document.Add(itemTable);

            // ── TOTALS ────────────────────────────────────────
            decimal discount = subtotal - billing.Amount;
            decimal remaining = billing.Amount - billing.PaidAmount;

            var totalsTable = new Table(UnitValue.CreatePercentArray(new float[] { 55, 45 }))
                .UseAllAvailableWidth().SetMarginBottom(20);
            totalsTable.AddCell(new Cell().SetBorder(Border.NO_BORDER));

            var rightTotals = new Table(UnitValue.CreatePercentArray(new float[] { 50, 50 }))
                .UseAllAvailableWidth();

            AddTotalRow(rightTotals, normal, bold, "รวมราคา", $"{subtotal:N2}", false);
            AddTotalRow(rightTotals, normal, bold, "ส่วนลด", $"{discount:N2}", false);
            AddTotalRow(rightTotals, normal, bold, "คงเหลือ", $"{billing.Amount:N2}", false);
            AddTotalRow(rightTotals, normal, bold, "ภาษี", "0.00", false);
            AddTotalRow(rightTotals, bold, bold, "รวมสุทธิ", $"{billing.Amount:N2}", true);

            totalsTable.AddCell(new Cell().SetBorder(Border.NO_BORDER).Add(rightTotals));
            document.Add(totalsTable);

            // ── SIGNATURE ROW ─────────────────────────────────
            document.Add(new Paragraph(" ").SetMarginTop(40));
            var sigTable = new Table(UnitValue.CreatePercentArray(new float[] { 50, 50 }))
                .UseAllAvailableWidth().SetMarginTop(20);

            var sigLeft = new Cell().SetBorder(Border.NO_BORDER)
                .SetTextAlignment(TextAlignment.CENTER);
            sigLeft.Add(new Paragraph("................................................")
                .SetFont(normal).SetFontSize(10).SetMarginBottom(4));
            sigLeft.Add(new Paragraph("ผู้จ่ายเงิน")
                .SetFont(normal).SetFontSize(10));
            sigTable.AddCell(sigLeft);

            var sigRight = new Cell().SetBorder(Border.NO_BORDER)
                .SetTextAlignment(TextAlignment.CENTER);
            sigRight.Add(new Paragraph("................................................")
                .SetFont(normal).SetFontSize(10).SetMarginBottom(4));
            sigRight.Add(new Paragraph("ผู้รับเงิน")
                .SetFont(normal).SetFontSize(10));
            sigTable.AddCell(sigRight);
            document.Add(sigTable);

            return filePath;
        }
        public static void PrintDirect(Billing billing)
        {
            string printerName = AppSettings.DefaultPrinter;
            string pdfPath = GenerateInvoice(billing);

            if (string.IsNullOrEmpty(printerName))
            {
                // No default printer — just open the PDF
                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo
                    { FileName = pdfPath, UseShellExecute = true });
                return;
            }

            // Print silently to default printer using Adobe Reader or SumatraPDF
            // Try SumatraPDF first (silent print), fall back to shell print
            string sumatraPath = SystemPath.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SumatraPDF", "SumatraPDF.exe");

            if (File.Exists(sumatraPath))
            {
                // Silent print via SumatraPDF
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = sumatraPath,
                    Arguments = $"-print-to \"{printerName}\" \"{pdfPath}\"",
                    CreateNoWindow = true,
                    UseShellExecute = false
                });
            }
            else
            {
                // Fallback — open PDF and let user print manually
                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo
                    { FileName = pdfPath, UseShellExecute = true });
                MessageBox.Show(
                    $"PDF opened. Please print manually.\n\nTip: Install SumatraPDF for auto-printing to:\n{printerName}",
                    "Print", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static Cell MakeItemCell(PdfFont font, string text, TextAlignment align) =>
            new Cell().SetBorder(new SolidBorder(0.5f))
                .SetPaddingTop(3).SetPaddingBottom(3)
                .SetPaddingLeft(4).SetPaddingRight(4)
                .SetTextAlignment(align)
                .Add(new Paragraph(text).SetFont(font).SetFontSize(9).SetMultipliedLeading(1));

        private static void AddTotalRow(Table table, PdfFont labelFont, PdfFont valueFont,
                string label, string value, bool highlight)
        {
            var bg = highlight
                ? (iText.Kernel.Colors.Color)ColorConstants.LIGHT_GRAY
                : ColorConstants.WHITE;

            table.AddCell(new Cell().SetBorder(new SolidBorder(0.5f))
                .SetBackgroundColor(bg)
                .SetPaddingTop(3).SetPaddingBottom(3).SetPaddingLeft(5).SetPaddingRight(5)
                .Add(new Paragraph(label).SetFont(labelFont).SetFontSize(9).SetMultipliedLeading(1)));

            table.AddCell(new Cell().SetBorder(new SolidBorder(0.5f))
                .SetBackgroundColor(bg)
                .SetPaddingTop(3).SetPaddingBottom(3).SetPaddingLeft(5).SetPaddingRight(5)
                .SetTextAlignment(TextAlignment.RIGHT)
                .Add(new Paragraph(value).SetFont(valueFont).SetFontSize(9).SetMultipliedLeading(1)));
        }
    }
}