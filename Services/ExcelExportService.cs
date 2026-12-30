using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Data;
using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace Chanel_Reports.Services
{
    public static class ExcelExportService
    {
        public static void ExportDataTable(
            DataTable dataTable,
            string filePath,
            string sheetName = "گزارش")
        {
            using var document = SpreadsheetDocument.Create(
                filePath,
                SpreadsheetDocumentType.Workbook);

            WorkbookPart workbookPart =
                document.AddWorkbookPart();

            workbookPart.Workbook = new Workbook();

            WorksheetPart worksheetPart =
                workbookPart.AddNewPart<WorksheetPart>();

            SheetData sheetData = new SheetData();

            worksheetPart.Worksheet = new Worksheet(
                new SheetViews(
                    new SheetView
                    {
                        WorkbookViewId = 0,
                        RightToLeft = true
                    }),
                sheetData);

            Sheets sheets =
                workbookPart.Workbook.AppendChild(new Sheets());

            sheets.Append(new Sheet
            {
                Id = workbookPart.GetIdOfPart(worksheetPart),
                SheetId = 1,
                Name = sheetName
            });

            // عنوان ستون‌ها
            Row headerRow = new Row();

            foreach (DataColumn column in dataTable.Columns)
            {
                headerRow.Append(CreateTextCell(column.ColumnName));
            }

            sheetData.Append(headerRow);

            // اطلاعات
            foreach (DataRow dataRow in dataTable.Rows)
            {
                Row row = new Row();

                foreach (DataColumn column in dataTable.Columns)
                {
                    row.Append(CreateCell(dataRow[column]));
                }

                sheetData.Append(row);
            }

            workbookPart.Workbook.Save();
        }

        private static Cell CreateTextCell(string? value)
        {
            return new Cell
            {
                DataType = CellValues.InlineString,
                InlineString = new InlineString(
                    new Text(value ?? string.Empty)
                    {
                        Space = SpaceProcessingModeValues.Preserve
                    })
            };
        }

        private static Cell CreateCell(object? value)
        {
            if (value == null || value == DBNull.Value)
                return new Cell();

            if (value is byte ||
                value is short ||
                value is int ||
                value is long ||
                value is decimal ||
                value is double ||
                value is float)
            {
                return new Cell
                {
                    DataType = CellValues.Number,
                    CellValue = new CellValue(
                        Convert.ToString(
                            value,
                            CultureInfo.InvariantCulture))
                };
            }

            return CreateTextCell(
                Convert.ToString(
                    value,
                    CultureInfo.CurrentCulture));
        }
    }
}