using ClosedXML.Excel;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class IngredientExportService
    {
        public async Task ExportToExcel(List<Ingredient> details, string filePath)
        {
            await Task.Run(() =>
            {
                var wb = new XLWorkbook();
                var ws = wb.Worksheets.Add("HoaDon");

                ws.Cell(1, 1).Value = "Danh sách nguyên liệu sắp hết";
                ws.Cell(1, 1).Style.Font.Bold = true;

                ws.Cell(5, 1).Value = "Tên";
                ws.Cell(5, 2).Value = "Số lượng";

                int row = 6;
                foreach (var d in details)
                {
                    ws.Cell(row, 1).Value = d.IngredientName;
                    ws.Cell(row, 2).Value = d.Quantity;
                    row++;
                }

                ws.Columns().AdjustToContents();
                wb.SaveAs(filePath);
            });
        }
    }
}
