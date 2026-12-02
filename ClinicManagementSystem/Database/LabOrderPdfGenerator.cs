using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;
using iText.IO.Font;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;

namespace ClinicManagementSystem
{
    public static class LabOrderPdfGenerator
    {
        public static void Print(LabOrder order, List<LabOrderItem> items)
        {
            var path = Path.Combine(Path.GetTempPath(),
                $"LabOrder_{order.OrderNo}_{DateTime.Now:yyyyMMddHHmm}.pdf");

            var fontPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fonts", "Sarabun-Regular.ttf");
            var fontBoldPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fonts", "Sarabun-Bold.ttf");

            using var writer = new PdfWriter(path);
            using var pdf    = new PdfDocument(writer);
            using var doc    = new Document(pdf, iText.Kernel.Geom.PageSize.A4);

            var font     = PdfFontFactory.CreateFont(fontPath,     PdfEncodings.IDENTITY_H);
            var fontBold = PdfFontFactory.CreateFont(fontBoldPath, PdfEncodings.IDENTITY_H);

            doc.SetFont(font).SetFontSize(10);

            // Header
            var logoPathLab = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                "Resources", "celmed_logo.png");
            if (File.Exists(logoPathLab))
            {
                iText.Layout.Element.Image logo = new iText.Layout.Element.Image(
                iText.IO.Image.ImageDataFactory.Create(logoPathLab))
                .SetWidth(80)
                .SetHeight(80);
                logo.SetHorizontalAlignment(iText.Layout.Properties.HorizontalAlignment.CENTER);
                doc.Add(logo);
            }

            doc.Add(new Paragraph(Database.AppSettings.ClinicName.ToUpper())
                .SetFont(fontBold).SetFontSize(16).SetTextAlignment(TextAlignment.CENTER));
            doc.Add(new Paragraph(Database.AppSettings.Address)
                .SetFont(font).SetFontSize(9).SetTextAlignment(TextAlignment.CENTER)
                .SetFontColor(new iText.Kernel.Colors.DeviceRgb(100, 116, 139)));
            doc.Add(new Paragraph($"Tel: {Database.AppSettings.Get("clinic_phone")}  |  {Database.AppSettings.Get("clinic_email")}  |  {Database.AppSettings.Get("clinic_website")}")
                .SetFont(font).SetFontSize(9).SetTextAlignment(TextAlignment.CENTER)
                .SetFontColor(new iText.Kernel.Colors.DeviceRgb(100, 116, 139)));
            doc.Add(new Paragraph("LAB ORDER / ใบสั่งตรวจแล็บ")
                .SetFont(fontBold).SetFontSize(13).SetTextAlignment(TextAlignment.CENTER));
            doc.Add(new Paragraph(" "));

            // Order Info
            var infoTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 }))
                .SetWidth(UnitValue.CreatePercentValue(100));

            infoTable.AddCell(Cell("Order No:", fontBold));
            infoTable.AddCell(Cell(order.OrderNo, font));
            infoTable.AddCell(Cell("Date / วันที่:", fontBold));
            infoTable.AddCell(Cell(order.OrderDate.ToString("dd/MM/yyyy HH:mm"), font));
            infoTable.AddCell(Cell("Patient / คนไข้:", fontBold));
            infoTable.AddCell(Cell(order.PatientName, font));
            infoTable.AddCell(Cell("Doctor / แพทย์:", fontBold));
            infoTable.AddCell(Cell($"Dr. {order.DoctorName}", font));
            infoTable.AddCell(Cell("Status / สถานะ:", fontBold));
            infoTable.AddCell(Cell(order.Status, font));
            if (!string.IsNullOrEmpty(order.Notes))
            {
                infoTable.AddCell(Cell("Notes / หมายเหตุ:", fontBold));
                infoTable.AddCell(Cell(order.Notes, font));
            }
            doc.Add(infoTable);
            doc.Add(new Paragraph(" "));

            // Items table
            doc.Add(new Paragraph("Test Items / รายการตรวจ")
                .SetFont(fontBold).SetFontSize(12));

            var table = new Table(UnitValue.CreatePercentArray(new float[] { 12, 28, 28, 20, 12 }))
                .SetWidth(UnitValue.CreatePercentValue(100));

            foreach (var h in new[] { "Code", "Test Name", "ชื่อการตรวจ", "Result / ผล", "Flag" })
                table.AddHeaderCell(new Cell().Add(new Paragraph(h).SetFont(fontBold)));

            decimal total = 0;
            foreach (var i in items)
            {
                var flagColor = i.Flag == "Critical" ? new iText.Kernel.Colors.DeviceRgb(244, 67, 54)
                              : i.Flag == "High"     ? new iText.Kernel.Colors.DeviceRgb(255, 152, 0)
                              : i.Flag == "Low"      ? new iText.Kernel.Colors.DeviceRgb(33, 150, 243)
                              : null;

                table.AddCell(Cell(i.TestCode, font));
                table.AddCell(Cell(i.TestName, font));
                table.AddCell(Cell(i.TestNameTh, font));
                table.AddCell(Cell(i.Result, font));
                var flagCell = new Cell().Add(new Paragraph(i.Flag).SetFont(fontBold));
                if (flagColor != null) flagCell.SetFontColor(flagColor);
                table.AddCell(flagCell);
                total += i.Price;
            }
            doc.Add(table);

            // Total
            doc.Add(new Paragraph(" "));
            doc.Add(new Paragraph($"Total / ราคารวม: ฿{total:N2}")
                .SetFont(fontBold).SetFontSize(11)
                .SetTextAlignment(TextAlignment.RIGHT));

            // Signature
            doc.Add(new Paragraph("\n\n"));
            doc.Add(new Paragraph("Authorized by / ลงนามโดย: ____________________________")
                .SetTextAlignment(TextAlignment.RIGHT));

            doc.Close();
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(path)
                { UseShellExecute = true });
        }

        private static Cell Cell(string text, PdfFont font) =>
            new Cell().Add(new Paragraph(text).SetFont(font).SetFontSize(9));
    }
}