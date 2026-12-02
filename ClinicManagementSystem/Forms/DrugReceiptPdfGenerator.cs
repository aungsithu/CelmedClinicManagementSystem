using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ClinicManagementSystem.Models;
using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Database;

// Alias to avoid ambiguity with System.Drawing.Color
using QColor = QuestPDF.Infrastructure.Color;

namespace ClinicManagementSystem.Forms
{
    public static class DrugReceiptPdfGenerator
    {
        public static string Generate(Patient patient, List<Prescription> prescriptions)
        {
            QuestPDF.Settings.License = LicenseType.Community;
            QuestPDF.Settings.UseEnvironmentFonts = true; // Use system fonts including Thai

            var drugDAL = new DrugDAL();
            var allDrugs = drugDAL.GetAllDrugs();

            // Build line items
            var items = new List<(string name, string dosage, int qty,
                                   decimal price, decimal total)>();
            decimal grandTotal = 0;

            foreach (var rx in prescriptions)
            {
                var drug = allDrugs.FirstOrDefault(d => d.DrugID == rx.DrugID);
                decimal price = drug?.SellPrice > 0 ? drug.SellPrice :
                                drug?.UnitPrice > 0 ? drug.UnitPrice : 0;
                int qty = rx.DrugQty > 0 ? rx.DrugQty : 1;
                decimal total = price * qty;
                grandTotal += total;
                items.Add((rx.MedicineName, rx.Dosage ?? "", qty, price, total));
            }

            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                "ClinicReceipts");
            Directory.CreateDirectory(dir);

            string path = Path.Combine(dir,
                $"DrugReceipt_{patient.PatientID}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");

            string clinicName = AppSettings.ClinicName;

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(15, Unit.Millimetre);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Tahoma"));

                    page.Header().Element(ComposeHeader);
                    page.Content().Element(ComposeContent);
                    page.Footer().Element(ComposeFooter);

                    void ComposeHeader(IContainer c)
                    {
                        c.Column(col =>
                        {
                            // Clinic name
                            col.Item().AlignCenter()
                               .Text(clinicName)
                               .Bold().FontSize(18)
                               .FontColor(QColor.FromHex("#1e2941"));

                            col.Item().AlignCenter()
                               .Text("ใบสั่งยา / Drug Receipt")
                               .FontSize(12).FontColor(QColor.FromHex("#666666"));

                            col.Item().PaddingTop(5).LineHorizontal(2)
                               .LineColor(QColor.FromHex("#1e2941"));

                            // Patient info
                            col.Item().PaddingTop(8).Row(row =>
                            {
                                row.RelativeItem().Column(inner =>
                                {
                                    inner.Item().Text(t =>
                                    {
                                        t.Span("ผู้ป่วย / Patient: ").Bold();
                                        t.Span(patient.FullName);
                                    });
                                    inner.Item().Text(t =>
                                    {
                                        t.Span("Patient ID: ").Bold();
                                        t.Span(patient.PatientID.ToString());
                                    });
                                });
                                row.RelativeItem().Column(inner =>
                                {
                                    inner.Item().AlignRight().Text(t =>
                                    {
                                        t.Span("วันที่ / Date: ").Bold();
                                        t.Span(DateTime.Now.ToString("dd MMM yyyy HH:mm"));
                                    });
                                    inner.Item().AlignRight().Text(t =>
                                    {
                                        t.Span("สถานะ / Status: ").Bold();
                                        t.Span("⏳ Pending Payment")
                                         .FontColor(QColor.FromHex("#856404"));
                                    });
                                });
                            });

                            col.Item().PaddingTop(5).LineHorizontal(1)
                               .LineColor(QColor.FromHex("#e2e8f0"));
                        });
                    }

                    void ComposeContent(IContainer c)
                    {
                        c.PaddingTop(10).Column(col =>
                        {
                            // Drug table
                            col.Item().Table(table =>
                            {
                                // Columns
                                table.ColumnsDefinition(cols =>
                                {
                                    cols.ConstantColumn(30);  // #
                                    cols.RelativeColumn(4);   // Drug Name
                                    cols.RelativeColumn(2);   // Dosage
                                    cols.ConstantColumn(40);  // Qty
                                    cols.ConstantColumn(70);  // Unit Price
                                    cols.ConstantColumn(75);  // Total
                                });

                                // Header
                                table.Header(header =>
                                {
                                    var headerStyle = TextStyle.Default
                                        .FontSize(10).Bold()
                                        .FontColor(Colors.White);

                                    header.Cell().Background(QColor.FromHex("#1e2941"))
                                          .Padding(5).AlignCenter()
                                          .Text("#").Style(headerStyle);
                                    header.Cell().Background(QColor.FromHex("#1e2941"))
                                          .Padding(5)
                                          .Text("ชื่อยา / Drug Name").Style(headerStyle);
                                    header.Cell().Background(QColor.FromHex("#1e2941"))
                                          .Padding(5)
                                          .Text("วิธีใช้ / Dosage").Style(headerStyle);
                                    header.Cell().Background(QColor.FromHex("#1e2941"))
                                          .Padding(5).AlignCenter()
                                          .Text("จำนวน / Qty").Style(headerStyle);
                                    header.Cell().Background(QColor.FromHex("#1e2941"))
                                          .Padding(5).AlignRight()
                                          .Text("ราคา/หน่วย").Style(headerStyle);
                                    header.Cell().Background(QColor.FromHex("#1e2941"))
                                          .Padding(5).AlignRight()
                                          .Text("รวม / Total").Style(headerStyle);
                                });

                                // Rows
                                int no = 1;
                                foreach (var (name, dosage, qty, price, total) in items)
                                {
                                    var bg = no % 2 == 0
                                        ? QColor.FromHex("#f8fafc")
                                        : Colors.White;

                                    table.Cell().Background(bg).Padding(5)
                                         .AlignCenter().Text(no.ToString());
                                    table.Cell().Background(bg).Padding(5)
                                         .Text(name);
                                    table.Cell().Background(bg).Padding(5)
                                         .Text(dosage);
                                    table.Cell().Background(bg).Padding(5)
                                         .AlignCenter().Text(qty.ToString());
                                    table.Cell().Background(bg).Padding(5)
                                         .AlignRight()
                                         .Text(price > 0 ? $"฿{price:N2}" : "-");
                                    table.Cell().Background(bg).Padding(5)
                                         .AlignRight()
                                         .Text(total > 0 ? $"฿{total:N2}" : "-");
                                    no++;
                                }

                                // Total row
                                table.Cell().ColumnSpan(5)
                                     .Background(QColor.FromHex("#f0f9ff"))
                                     .Padding(8).AlignRight()
                                     .Text("รวมทั้งหมด / Grand Total")
                                     .Bold().FontSize(11);
                                table.Cell()
                                     .Background(QColor.FromHex("#f0f9ff"))
                                     .Padding(8).AlignRight()
                                     .Text($"฿{grandTotal:N2}")
                                     .Bold().FontSize(12)
                                     .FontColor(QColor.FromHex("#1e2941"));
                            });

                            // Payment note box
                            col.Item().PaddingTop(20)
                               .Border(1).BorderColor(QColor.FromHex("#FFC107"))
                               .Background(QColor.FromHex("#FFF8E1"))
                               .Padding(10).Column(note =>
                               {
                                   note.Item().Text("⚠️  หมายเหตุ / Note:")
                                       .Bold().FontColor(QColor.FromHex("#856404"));
                                   note.Item().PaddingTop(4)
                                       .Text("ใบรับเงินนี้ยังไม่ได้รับชำระเงิน กรุณาชำระเงินที่เคาน์เตอร์")
                                       .FontColor(QColor.FromHex("#856404"));
                                   note.Item()
                                       .Text("This is a PENDING receipt. Please pay at the counter.")
                                       .FontColor(QColor.FromHex("#856404"));
                               });

                            // Signature area
                            col.Item().PaddingTop(30).Row(row =>
                            {
                                row.RelativeItem().Column(sig =>
                                {
                                    sig.Item().LineHorizontal(1).LineColor(QColor.FromHex("#ccc"));
                                    sig.Item().PaddingTop(4).AlignCenter()
                                       .Text("ลายเซ็นเภสัชกร / Pharmacist Signature");
                                });
                                row.ConstantItem(40);
                                row.RelativeItem().Column(sig =>
                                {
                                    sig.Item().LineHorizontal(1).LineColor(QColor.FromHex("#ccc"));
                                    sig.Item().PaddingTop(4).AlignCenter()
                                       .Text("ลายเซ็นผู้รับยา / Patient Signature");
                                });
                            });
                        });
                    }

                    void ComposeFooter(IContainer c)
                    {
                        c.Column(col =>
                        {
                            col.Item().LineHorizontal(1).LineColor(QColor.FromHex("#e2e8f0"));
                            col.Item().PaddingTop(5).Row(row =>
                            {
                                row.RelativeItem().AlignLeft()
                                   .Text($"พิมพ์เมื่อ: {DateTime.Now:dd/MM/yyyy HH:mm:ss}")
                                   .FontSize(8).FontColor(Colors.Grey.Medium);
                                row.RelativeItem().AlignCenter()
                                   .Text(clinicName)
                                   .FontSize(8).FontColor(Colors.Grey.Medium);
                                row.RelativeItem().AlignRight()
                                   .Text(t =>
                                   {
                                       t.Span("หน้า ").FontSize(8).FontColor(Colors.Grey.Medium);
                                       t.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Medium);
                                       t.Span(" / ").FontSize(8).FontColor(Colors.Grey.Medium);
                                       t.TotalPages().FontSize(8).FontColor(Colors.Grey.Medium);
                                   });
                            });
                        });
                    }
                });
            }).GeneratePdf(path);

            return path;
        }
    }
}