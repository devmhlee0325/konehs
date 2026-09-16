using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Globalization;

namespace ExcelHelper
{
    /// <summary>
    /// 
    /// </summary>
    public class LoadExcel
    {
        /// <summary>
        /// 
        /// </summary>
        public LoadExcel() { }

        // Excel 데이터를 DataTable로 변환
        public DataTable OpenXmlWorkbook(string path, int sheet_no = 0, bool f_clean = true)
        {
            DataTable dt = new DataTable();

            using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(path, false))
            {
                WorkbookPart workbookPart = spreadsheetDocument.WorkbookPart;
                Sheet sheet = workbookPart.Workbook.Sheets.GetFirstChild<Sheet>();
                string relationshipId = sheet.Id.Value;
                WorksheetPart worksheetPart = (WorksheetPart)spreadsheetDocument.WorkbookPart.GetPartById(relationshipId);
                Worksheet worksheet = worksheetPart.Worksheet;
                SheetData sheetData = worksheet.GetFirstChild<SheetData>();

                bool isFirstRow = true;
                foreach (Row r in sheetData.Elements<Row>())
                {
                    DataRow tempRow = dt.NewRow();
                    int colIndex = 0;

                    foreach (Cell c in r.Elements<Cell>())
                    {
                        string cellValue = GetFormattedCellValue(spreadsheetDocument, c);

                        if (isFirstRow)
                        {
                            // Add columns to DataTable
                            dt.Columns.Add(cellValue);
                        }
                        else
                        {
                            tempRow[colIndex] = cellValue;
                        }
                        colIndex++;
                    }

                    if (!isFirstRow)
                    {
                        dt.Rows.Add(tempRow);
                    }

                    isFirstRow = false; // Skip header after first iteration
                }
            }

            if (f_clean)
            {
                dt = CleanDataTable(dt);
            }

            return dt;
        }

        // 셀 값 가져오기 및 형식 처리
        private string GetFormattedCellValue(SpreadsheetDocument document, Cell cell)
        {
            string value = cell.CellValue?.InnerText ?? string.Empty;

            if (cell.DataType != null && cell.DataType.Value == CellValues.SharedString)
            {
                // 셀이 공유 문자열로 저장된 경우
                return document.WorkbookPart.SharedStringTablePart.SharedStringTable
                    .Elements<SharedStringItem>()
                    .ElementAt(int.Parse(value)).InnerText;
            }
            else if (IsCellDateFormatted(document, cell))
            {
                // 날짜 형식인 경우
                double oaDate;
                if (double.TryParse(value, out oaDate))
                {
                    DateTime date = DateTime.FromOADate(oaDate);
                    return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                }
            }
            else if (cell.DataType == null)
            {
                // 일반 숫자나 텍스트 처리 (셀 유형이 명시되지 않은 경우)
                return value;
            }

            return value;
        }

        // 셀이 날짜 형식인지 확인
        private bool IsCellDateFormatted(SpreadsheetDocument document, Cell cell)
        {
            if (cell.StyleIndex == null)
                return false;

            var stylesPart = document.WorkbookPart.WorkbookStylesPart;
            var cellFormat = (CellFormat)stylesPart.Stylesheet.CellFormats
                .ElementAt((int)cell.StyleIndex.Value);

            if (cellFormat.NumberFormatId != null)
            {
                // Excel에서 14 ~ 22는 날짜 형식을 의미
                uint[] dateFormatIds = { 14, 15, 16, 17, 18, 19, 20, 21, 22 };
                if (Array.Exists(dateFormatIds, id => id == cellFormat.NumberFormatId.Value))
                {
                    return true;
                }
            }
            return false;
        }

        // DataTable 정리 메서드
        private DataTable CleanDataTable(DataTable dt_excel)
        {
            for (int col = dt_excel.Columns.Count - 1; col >= 0; col--)
            {
                bool f_pass = false;
                for (int row = dt_excel.Rows.Count - 1; row >= 0; row--)
                {
                    if (dt_excel.Rows[row][col].ToString().Trim().Length > 0) { f_pass = true; break; }
                }
                if (!f_pass) { dt_excel.Columns.RemoveAt(col); }
            }

            for (int row = dt_excel.Rows.Count - 1; row >= 0; row--)
            {
                bool f_pass = false;
                for (int col = dt_excel.Columns.Count - 1; col >= 0; col--)
                {
                    if (dt_excel.Rows[row][col].ToString().Trim().Length > 0) { f_pass = true; break; }
                }
                if (!f_pass) { dt_excel.Rows.RemoveAt(row); }
            }

            return dt_excel;
        }
    }
}
