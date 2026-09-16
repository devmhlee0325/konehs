using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;
using System.Drawing;
using System.Text.RegularExpressions;
using FarPoint.Win.Spread;

namespace SpreadHelper
{
    /// <summary>
    /// 
    /// </summary>
    public class ExportHelper
    {
        /// <summary>
        /// SHEET EXCEL 저장(바탕화면)
        /// </summary>
        /// <param name="spread">SHEET</param>
        /// <param name="filename">EXCEL 파일명</param>
        /// <param name="password">패스워드</param>
        /// <returns>알림문구 반환</returns>
        public string ExcelSaveDesktop(FpSpread spread, string filename, string password = null)
        {
            // 알림문구 선언
            string str_alert = "";

            // FileName 전처리
            Regex pattern = new Regex(@"[\/:*?<>|]");
            filename = pattern.Replace(filename, "_");

            // 셀 잠금 해제
            for (int cnt = 0; cnt < spread.Sheets.Count; cnt++) { spread.Sheets[cnt].Protect = false; }
            TabStripPolicy Option_TabStrip = spread.TabStripPolicy;
            ScrollBarPolicy Option_VScroll = spread.VerticalScrollBarPolicy;
            ScrollBarPolicy Option_HScroll = spread.HorizontalScrollBarPolicy;

            spread.TabStripPolicy = TabStripPolicy.Always;
            spread.VerticalScrollBarPolicy = ScrollBarPolicy.Always;
            spread.HorizontalScrollBarPolicy = ScrollBarPolicy.Always;

            for (int cnt = 0; cnt < spread.Sheets.Count; cnt++)
            {
                // BORDER 설정
                FarPoint.Win.ComplexBorderSide border_side = new FarPoint.Win.ComplexBorderSide(Color.Gray, 1);
                FarPoint.Win.ComplexBorder border = new FarPoint.Win.ComplexBorder(border_side, border_side, border_side, border_side);
                spread.Sheets[cnt].ColumnHeader.Cells.Get(0, 0, spread.Sheets[cnt].ColumnHeader.Rows.Count - 1, spread.Sheets[cnt].ColumnHeader.Columns.Count - 1).Border = border;
                spread.Sheets[cnt].Cells.Get(0, 0, spread.Sheets[cnt].Rows.Count - 1, spread.Sheets[cnt].Columns.Count - 1).Border = border;
            }

            // 엑셀 저장 실행
            try
            {
                spread.SaveExcel(Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop) + "\\" + filename + ".xls", FarPoint.Excel.ExcelSaveFlags.SaveCustomColumnHeaders, password);
                //MessageBox.Show("파일이 바탕화면에 저장되었습니다\n파일명: " + filename, "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
                str_alert = "파일이 바탕화면에 저장되었습니다\n파일명: " + filename;
            }
            catch (ApplicationException ae)
            {
                //MessageBox.Show("같은 이름의 엑셀파일이 열려있는지 확인하세요", "오류");
                str_alert = "오류가 발생하였습니다\n같은 이름의 엑셀파일이 열려있는지 확인하세요";
            }
            catch (Exception ee)
            {
                //MessageBox.Show("오류: " + ee.ToString());
                str_alert = "오류가 발생하였습니다\n관리자에게 문의하세요\n\n" + ee.ToString();
            }

            // 셀 잠금 실행
            for (int cnt = 0; cnt < spread.Sheets.Count; cnt++) { spread.Sheets[cnt].Protect = true; }
            spread.TabStripPolicy = Option_TabStrip;
            spread.VerticalScrollBarPolicy = Option_VScroll;
            spread.HorizontalScrollBarPolicy = Option_HScroll;

            for (int cnt = 0; cnt < spread.Sheets.Count; cnt++)
            {
                // BORDER 설정 해제
                FarPoint.Win.ComplexBorderSide border_side = new FarPoint.Win.ComplexBorderSide(Color.Gray, 0);
                FarPoint.Win.ComplexBorder border = new FarPoint.Win.ComplexBorder(border_side, border_side, border_side, border_side);
                spread.Sheets[cnt].ColumnHeader.Cells.Get(0, 0, spread.Sheets[cnt].ColumnHeader.Rows.Count - 1, spread.Sheets[cnt].ColumnHeader.Columns.Count - 1).Border = border;
                spread.Sheets[cnt].Cells.Get(0, 0, spread.Sheets[cnt].Rows.Count - 1, spread.Sheets[cnt].Columns.Count - 1).Border = border;
            }

            //return spread;
            return str_alert;
        }

        /// <summary>
        /// SHEET EXCEL 이중 저장(DIALOG)
        /// </summary>
        /// <param name="spread">SHEET</param>
        /// <param name="filename">EXCEL 파일명</param>
        /// <returns>알림문구 반환</returns>
        public string ExcelSaveDialog_CopyRestore(FpSpread spread, string filename)
        {
            // 알림문구 선언
            string str_alert = "";

            // FileName 전처리
            Regex pattern = new Regex(@"[\/:*?<>|]");
            filename = pattern.Replace(filename, "_");

            // 셀 잠금 해제
            for (int cnt = 0; cnt < spread.Sheets.Count; cnt++) { spread.Sheets[cnt].Protect = false; }
            TabStripPolicy Option_TabStrip = spread.TabStripPolicy;
            ScrollBarPolicy Option_VScroll = spread.VerticalScrollBarPolicy;
            ScrollBarPolicy Option_HScroll = spread.HorizontalScrollBarPolicy;

            spread.TabStripPolicy = TabStripPolicy.Always;
            spread.VerticalScrollBarPolicy = ScrollBarPolicy.Always;
            spread.HorizontalScrollBarPolicy = ScrollBarPolicy.Always;

            for (int cnt = 0; cnt < spread.Sheets.Count; cnt++)
            {
                // BORDER 설정
                FarPoint.Win.ComplexBorderSide border_side = new FarPoint.Win.ComplexBorderSide(Color.Gray, 1);
                FarPoint.Win.ComplexBorder border = new FarPoint.Win.ComplexBorder(border_side, border_side, border_side, border_side);
                spread.Sheets[cnt].ColumnHeader.Cells.Get(0, 0, spread.Sheets[cnt].ColumnHeader.Rows.Count - 1, spread.Sheets[cnt].ColumnHeader.Columns.Count - 1).Border = border;
                spread.Sheets[cnt].Cells.Get(0, 0, spread.Sheets[cnt].Rows.Count - 1, spread.Sheets[cnt].Columns.Count - 1).Border = border;
            }

            // 엑셀 임시 저장 경로 설정
            string TempPath = System.Windows.Forms.Application.StartupPath + @"\temp";

            // 엑셀 저장 Dialog 생성
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            saveFile.DefaultExt = "xlsx";
            saveFile.Filter = "Excel Workbook(*.xlsx)|*.xlsx|All files (*.*)|*.*";
            saveFile.Title = "Save an Excel File";
            saveFile.FileName = filename;
            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    //spread.SaveExcel(saveFile.FileName, FarPoint.Excel.ExcelSaveFlags.UseOOXMLFormat | FarPoint.Excel.ExcelSaveFlags.SaveCustomColumnHeaders, password);
                    spread.SaveExcel(TempPath, FarPoint.Excel.ExcelSaveFlags.UseOOXMLFormat | FarPoint.Excel.ExcelSaveFlags.SaveCustomColumnHeaders);
                    //if (ExcelOpenAndSave(saveFile.FileName, TempPath))
                    //{
                    //    //MessageBox.Show("파일이 저장되었습니다.", "알림");
                    //    str_alert = "파일이 저장되었습니다";
                    //}
                    //else
                    //{
                    //    spread.SaveExcel(saveFile.FileName, FarPoint.Excel.ExcelSaveFlags.UseOOXMLFormat | FarPoint.Excel.ExcelSaveFlags.SaveCustomColumnHeaders);
                    //    str_alert = "파일이 저장되었습니다.\n\n이 파일을 웹사이트에 업로드 하기 전에\n파일을 엑셀로 열고 저장하여 주십시오";
                    //}
                    str_alert = "파일이 저장되었습니다";
                }
                catch (ApplicationException ae)
                {
                    //MessageBox.Show("같은 이름의 엑셀파일이 열려있는지 확인하세요", "오류");
                    str_alert = "오류가 발생하였습니다\n같은 이름의 엑셀파일이 열려있는지 확인하세요";
                }
                catch (Exception ex)
                {
                    //MessageBox.Show(ex.ToString(), "Error");
                    str_alert = "오류가 발생하였습니다\n관리자에게 문의하세요\n\n" + ex.ToString();
                }
            }

            // 셀 잠금 실행
            for (int cnt = 0; cnt < spread.Sheets.Count; cnt++) { spread.Sheets[cnt].Protect = true; }
            spread.TabStripPolicy = Option_TabStrip;
            spread.VerticalScrollBarPolicy = Option_VScroll;
            spread.HorizontalScrollBarPolicy = Option_HScroll;

            for (int cnt = 0; cnt < spread.Sheets.Count; cnt++)
            {
                // BORDER 설정 해제
                FarPoint.Win.ComplexBorderSide border_side = new FarPoint.Win.ComplexBorderSide(Color.Gray, 0);
                FarPoint.Win.ComplexBorder border = new FarPoint.Win.ComplexBorder(border_side, border_side, border_side, border_side);
                spread.Sheets[cnt].ColumnHeader.Cells.Get(0, 0, spread.Sheets[cnt].ColumnHeader.Rows.Count - 1, spread.Sheets[cnt].ColumnHeader.Columns.Count - 1).Border = border;
                spread.Sheets[cnt].Cells.Get(0, 0, spread.Sheets[cnt].Rows.Count - 1, spread.Sheets[cnt].Columns.Count - 1).Border = border;
            }

            return str_alert;
        }

        /// <summary>
        /// SHEET EXCEL 저장(DIALOG)
        /// </summary>
        /// <param name="spread">SHEET</param>
        /// <param name="filename">EXCEL 파일명</param>
        /// <param name="password">PASSWORD</param>
        /// <returns>알림문구 반환</returns>
        public string ExcelSaveDialog(FpSpread spread, string filename, string password = null)
        {
            // 알림문구 선언
            string str_alert = "";

            // FileName 전처리
            Regex pattern = new Regex(@"[\/:*?<>|]");
            filename = pattern.Replace(filename, "_");

            // 셀 잠금 해제
            for (int cnt = 0; cnt < spread.Sheets.Count; cnt++) { spread.Sheets[cnt].Protect = false; }
            TabStripPolicy Option_TabStrip = spread.TabStripPolicy;
            ScrollBarPolicy Option_VScroll = spread.VerticalScrollBarPolicy;
            ScrollBarPolicy Option_HScroll = spread.HorizontalScrollBarPolicy;

            spread.TabStripPolicy = TabStripPolicy.Always;
            spread.VerticalScrollBarPolicy = ScrollBarPolicy.Always;
            spread.HorizontalScrollBarPolicy = ScrollBarPolicy.Always;

            for (int cnt = 0; cnt < spread.Sheets.Count; cnt++)
            {
                // BORDER 설정
                FarPoint.Win.ComplexBorderSide border_side = new FarPoint.Win.ComplexBorderSide(Color.Gray, 1);
                FarPoint.Win.ComplexBorder border = new FarPoint.Win.ComplexBorder(border_side, border_side, border_side, border_side);
                spread.Sheets[cnt].ColumnHeader.Cells.Get(0, 0, spread.Sheets[cnt].ColumnHeader.Rows.Count - 1, spread.Sheets[cnt].ColumnHeader.Columns.Count - 1).Border = border;
                spread.Sheets[cnt].Cells.Get(0, 0, spread.Sheets[cnt].Rows.Count - 1, spread.Sheets[cnt].Columns.Count - 1).Border = border;
            }

            // 엑셀 저장 Dialog 생성
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            saveFile.DefaultExt = "xlsx";
            saveFile.Filter = "Excel Workbook(*.xlsx)|*.xlsx|All files (*.*)|*.*";
            saveFile.Title = "Save an Excel File";
            saveFile.FileName = filename;
            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    spread.SaveExcel(saveFile.FileName, FarPoint.Excel.ExcelSaveFlags.UseOOXMLFormat | FarPoint.Excel.ExcelSaveFlags.SaveCustomColumnHeaders, password);
                    //MessageBox.Show("파일이 저장되었습니다.", "알림");
                    str_alert = "파일이 저장되었습니다";
                }
                catch (ApplicationException ae)
                {
                    //MessageBox.Show("같은 이름의 엑셀파일이 열려있는지 확인하세요", "오류");
                    str_alert = "오류가 발생하였습니다\n같은 이름의 엑셀파일이 열려있는지 확인하세요";
                }
                catch (Exception ee)
                {
                    //MessageBox.Show("Error: " + ee.ToString());
                    str_alert = "오류가 발생하였습니다\n관리자에게 문의하세요\n\n" + ee.ToString();
                }
            }

            // 셀 잠금 실행
            for (int cnt = 0; cnt < spread.Sheets.Count; cnt++) { spread.Sheets[cnt].Protect = true; }
            spread.TabStripPolicy = Option_TabStrip;
            spread.VerticalScrollBarPolicy = Option_VScroll;
            spread.HorizontalScrollBarPolicy = Option_HScroll;

            for (int cnt = 0; cnt < spread.Sheets.Count; cnt++)
            {
                // BORDER 설정 해제
                FarPoint.Win.ComplexBorderSide border_side = new FarPoint.Win.ComplexBorderSide(Color.Gray, 0);
                FarPoint.Win.ComplexBorder border = new FarPoint.Win.ComplexBorder(border_side, border_side, border_side, border_side);
                spread.Sheets[cnt].ColumnHeader.Cells.Get(0, 0, spread.Sheets[cnt].ColumnHeader.Rows.Count - 1, spread.Sheets[cnt].ColumnHeader.Columns.Count - 1).Border = border;
                spread.Sheets[cnt].Cells.Get(0, 0, spread.Sheets[cnt].Rows.Count - 1, spread.Sheets[cnt].Columns.Count - 1).Border = border;
            }

            return str_alert;
        }

        /// <summary>
        /// SHEET CSV 저장(DIALOG)
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="filename">CSV 파일명</param>
        /// <returns>알림문구 반환</returns>
        public string CSVSaveDialog(SheetView sheet, string filename)
        {
            // 알림문구 선언
            string str_alert = "";

            // FileName 전처리
            Regex pattern = new Regex(@"[\/:*?<>|]");
            filename = pattern.Replace(filename, "_");

            // 엑셀 저장 Dialog 생성
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            saveFile.DefaultExt = "csv";
            saveFile.Filter = "Comma-separated values(*.csv)|*.csv";
            saveFile.Title = "Save an CSV File";
            saveFile.FileName = filename;
            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    sheet.SaveTextFile(saveFile.FileName, FarPoint.Win.Spread.TextFileFlags.Unformatted, FarPoint.Win.Spread.Model.IncludeHeaders.ColumnHeadersCustomOnly, "\n", ",", "\"");
                    //MessageBox.Show("파일이 저장되었습니다.", "알림");
                    str_alert = "파일이 저장되었습니다";
                }
                catch (ApplicationException ae)
                {
                    //MessageBox.Show("같은 이름의 엑셀파일이 열려있는지 확인하세요", "오류");
                    str_alert = "오류가 발생하였습니다\n같은 이름의 엑셀파일이 열려있는지 확인하세요";
                }
                catch (Exception ee)
                {
                    //MessageBox.Show("Error: " + ee.ToString());
                    str_alert = "오류가 발생하였습니다\n관리자에게 문의하세요\n\n" + ee.ToString();
                }
            }

            return str_alert;
        }



        //private void ExcelOpenAndSave(string save_path, string temp_path)
        //{
        //    Microsoft.Office.Interop.Excel.Application application = null;
        //    Microsoft.Office.Interop.Excel.Workbook workbook = null;

        //    try
        //    {
        //        //Excel 프로그램 실행
        //        application = new Microsoft.Office.Interop.Excel.Application();
        //        //Excel 화면 띄우기 옵션
        //        application.Visible = false;
        //        //파일로부터 불러오기
        //        workbook = application.Workbooks.Open(temp_path);
        //        //특정 경로에 엑셀 파일로 저장
        //        workbook.SaveAs(save_path, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookDefault);
        //    }
        //    catch (Exception ex) { MessageBox.Show(ex.Message); }
        //    finally
        //    {
        //        //변경점 저장하면서 닫기
        //        workbook.Close(true);
        //        //Excel 프로그램 종료
        //        application.Quit();
        //        //오브젝트 해제
        //        ReleaseExcelObject(workbook);
        //        ReleaseExcelObject(application);
        //    }
        //}

        //private bool ExcelOpenAndSave(string save_path, string temp_path)
        //{
        //    Microsoft.Office.Interop.Excel.Application application = null;
        //    Microsoft.Office.Interop.Excel.Workbook workbook = null;
        //    bool flag_save = false;

        //    try
        //    {
        //        //Excel 프로그램 실행
        //        application = new Microsoft.Office.Interop.Excel.Application();
        //        //Excel 화면 띄우기 옵션
        //        application.Visible = false;
        //        //파일로부터 불러오기
        //        workbook = application.Workbooks.Open(temp_path);
        //        //특정 경로에 엑셀 파일로 저장
        //        workbook.SaveAs(save_path, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookDefault);
        //        flag_save = true;
        //    }
        //    catch (InvalidCastException ex) { MessageBox.Show("Microsoft Excel 관련 문제가 발생하였습니다\n관리자에게 문의하시기 바랍니다\n\n" + ex.ToString(), "Error"); }
        //    catch (Exception ex) { MessageBox.Show(ex.Message); }
        //    finally
        //    {
        //        //변경점 저장하면서 닫기
        //        try { workbook.Close(true); } catch { }
        //        //Excel 프로그램 종료
        //        try { application.Quit(); } catch { }
        //        //오브젝트 해제
        //        try { ReleaseExcelObject(workbook); } catch { }
        //        try { ReleaseExcelObject(application); } catch { }
        //    }
        //    return flag_save;
        //}

        private void ReleaseExcelObject(object obj)
        {
            try
            {
                if (obj != null)
                {
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                    obj = null;
                }
            }
            catch (Exception ex) { obj = null; throw ex; }
            finally { GC.Collect(); }
        }
    }
}
