using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using System.Data;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace ExcelHelper
{
    /// <summary>
    /// 
    /// </summary>
    public class SaveExcel
    {
        /// <summary>
        /// DataTable을 엑셀 파일로 저장
        /// </summary>
        /// <param name="dt">저장할 데이터 형식: DataTable</param>
        /// <param name="path">엑셀 파일 저장 경로</param>
        public void SaveWorksheet(DataTable dt, string path)
        {
            try
            {
                // 파일이 이미 존재할 경우 삭제
                if (File.Exists(path)) { File.Delete(path); }

                // 엑셀 파일 생성
                using (SpreadsheetDocument document = SpreadsheetDocument.Create(path, SpreadsheetDocumentType.Workbook))
                {
                    // 워크북 생성
                    WorkbookPart workbookPart = document.AddWorkbookPart();
                    workbookPart.Workbook = new Workbook();

                    // 워크시트 생성
                    WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                    worksheetPart.Worksheet = new Worksheet(new SheetData());

                    // 시트 정보 설정
                    Sheets sheets = document.WorkbookPart.Workbook.AppendChild<Sheets>(new Sheets());
                    Sheet sheet = new Sheet()
                    {
                        Id = document.WorkbookPart.GetIdOfPart(worksheetPart),
                        SheetId = 1,
                        Name = "Sheet1"
                    };
                    sheets.Append(sheet);

                    // SheetData에 데이터 추가
                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();

                    // 열 헤더 추가
                    Row headerRow = new Row();
                    foreach (DataColumn column in dt.Columns)
                    {
                        Cell headerCell = new Cell
                        {
                            DataType = CellValues.String,
                            CellValue = new CellValue(column.ColumnName)
                        };
                        headerRow.AppendChild(headerCell);
                    }
                    sheetData.AppendChild(headerRow);

                    // 데이터 추가
                    foreach (DataRow dataRow in dt.Rows)
                    {
                        Row newRow = new Row();
                        foreach (var item in dataRow.ItemArray)
                        {
                            Cell newCell = new Cell
                            {
                                DataType = CellValues.String,
                                CellValue = new CellValue(item.ToString())
                            };
                            newRow.AppendChild(newCell);
                        }
                        sheetData.AppendChild(newRow);
                    }

                    // 워크북 저장
                    workbookPart.Workbook.Save();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("SaveExcel Exception\n" + ex.ToString());
            }
        }
    }
}
