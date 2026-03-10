using ClosedXML.Excel;
using LabelPrint.Model;
using System.Collections.Generic;
using System.Linq;

namespace LabelPrint.Helper
{
    public static class ExcelHelper
    {
        public static List<Material> ReadDropdown(string filePath)
        {
            var list = new List<Material>();

            using var workbook = new XLWorkbook(filePath);
            var ws = workbook.Worksheet(1);

            foreach (var row in ws.RowsUsed().Skip(1))
            {
                list.Add(new Material
                {
                    Description = row.Cell(2).GetString(),
                    MatCode = row.Cell(3).GetString(),
                    IsActive = row.Cell(4).GetValue<bool>()
                });
            }

            return list;
        }
    }
}
