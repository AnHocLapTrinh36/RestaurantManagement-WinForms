using Application.Interfaces;
using ClosedXML.Excel;
using Domain.Entities;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;

using System.Linq;

namespace Services
{
    public class InvoiceExportService 
    {
        public void ExportToExcel(List<InvoiceDetail> details, Invoice invoice, string filePath)
        {
            var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("HoaDon");

            // Thông tin chung
            ws.Cell(1, 1).Value = "HÓA ĐƠN THANH TOÁN";
            ws.Cell(1, 1).Style.Font.Bold = true;

            ws.Cell(2, 1).Value = "Bàn:";
            ws.Cell(2, 2).Value = invoice.Table?.TableName;

            ws.Cell(3, 1).Value = "Ngày:";
            ws.Cell(3, 2).Value = invoice.CreatedDate.ToString("dd/MM/yyyy HH:mm");

            // Header
            ws.Cell(5, 1).Value = "Món";
            ws.Cell(5, 2).Value = "Số lượng";
            ws.Cell(5, 3).Value = "Đơn giá";
            ws.Cell(5, 4).Value = "Thành tiền";

            int row = 6;
            foreach (var d in details)
            {
                ws.Cell(row, 1).Value = d.Food?.FoodName;
                ws.Cell(row, 2).Value = d.Quantity;
                ws.Cell(row, 3).Value = d.Price;
                ws.Cell(row, 4).Value = d.Quantity * d.Price;
                row++;
            }

            ws.Cell(row, 3).Value = "Tổng:";
            ws.Cell(row, 4).Value = details.Sum(x => x.Quantity * x.Price);

            ws.Columns().AdjustToContents();
            wb.SaveAs(filePath);
        }

        public void ExportToPdf(List<InvoiceDetail> details, Invoice invoice, string filePath)
        {
            using (var writer = new PdfWriter(filePath))
            using (var pdf = new PdfDocument(writer))
            using (var doc = new Document(pdf))
            {
                doc.Add(new Paragraph("HÓA ĐƠN THANH TOÁN").SetFontSize(16));
                doc.Add(new Paragraph($"Bàn: {invoice.Table?.TableName}"));
                doc.Add(new Paragraph($"Ngày: {invoice.CreatedDate:dd/MM/yyyy HH:mm}"));
                doc.Add(new Paragraph(" "));

                var table = new Table(4);
                table.AddHeaderCell("Món");
                table.AddHeaderCell("Số lượng");
                table.AddHeaderCell("Đơn giá");
                table.AddHeaderCell("Thành tiền");

                foreach (var d in details)
                {
                    table.AddCell(d.Food?.FoodName ?? "");
                    table.AddCell(d.Quantity.ToString());
                    table.AddCell(d.Price.ToString("N0"));
                    table.AddCell((d.Quantity * d.Price).ToString("N0"));
                }

                decimal total = details.Sum(x => x.Quantity * x.Price);
                table.AddCell("");
                table.AddCell("");
                table.AddCell("Tổng");
                table.AddCell(total.ToString("N0"));

                doc.Add(table);
            }
        }
    }
}
