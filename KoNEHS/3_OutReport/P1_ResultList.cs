using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using DevExpress.Pdf;
using FarPoint.Win.Spread;
using KoNEHS._3_OutReport.P2_ResultDetailFactory;
using KoNEHS.Report;
using DevExpress.XtraPrinting;
using DevExpress.XtraEditors;

namespace KoNEHS
{
    public partial class P1_ResultList : XtraUserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private int column_CK = 0;
        private int column_NO = 1;
        private int column_FN = 2;
        private int column_SC = 3;
        private int column_SN = 4;
        private int column_SD = 5;
        private int column_NK = 6;
        private int column_AG = 7;
        private int column_SX = 8;
        private int column_ZP = 9;
        private int column_AD = 10;
        private int column_BD = 11;

        int C_PAGE = 0;
        int T_PAGE = 0;

        public P1_ResultList()
        {
            InitializeComponent();
        }

        private void P1_ResultList_Load(object sender, EventArgs e)
        {
            Init_SetControl();
            Init_InvestList();

            // 이벤트 추가
            new SpreadHelper.SpreadEvent(fpSpread_InvestList).Event_CheckHeader(column_CK);
            Btn_SaveAllPDF.Click += new EventHandler(Btn_SaveAllPDF_Click);
            Btn_Search.Click += new EventHandler(Btn_Search_Click);
            textBox_Source.KeyPress += new KeyPressEventHandler(textBox_KeyPress);
            textBox_RegNo.KeyPress += new KeyPressEventHandler(textBox_KeyPress);
            textBox_Name.KeyPress += new KeyPressEventHandler(textBox_KeyPress);

            // 시트 이벤트
            //new SpreadHelper.SpreadEvent(fpSpread_InvestList).Event_CellOnerow(column_CK);
            new SpreadHelper.SpreadEvent(fpSpread_InvestList).Event_CellOverlap(column_CK);
            fpSpread_InvestList.ButtonClicked += new EditorNotifyEventHandler(this.fpSpread_ButtonClicked);
        }

        private void Init_SetControl()
        {
            dateTimePicker_Start.Value = DateTime.Now.AddYears(-10);
            dateTimePicker_End.Value = DateTime.Now;

            Init_Page();
        }

        private void Init_Page()
        {
            string sql_list = "";

            sql_list = " SELECT count(*) AS COUNT"
                     + " FROM " + Variable.T_SRVY_INF + " S "
                     + " INNER JOIN " + Variable.T_SRVY_FILE + " SF ON S.FILE_NO = SF.FILE_NO AND SF.DEL_FLAG = 'N' "
                     + " WHERE S.DEL_FLAG = 'N' "
                     + "  AND FILE_NAME LIKE '%" + textBox_Source.Text + "%' "
                     + "  AND SRVY_ID LIKE '%" + textBox_RegNo.Text + "%' "
                     + "  AND NAME LIKE '%" + textBox_Name.Text + "%' "
                     + "  AND SRVY_DATE >= '" + dateTimePicker_Start.Value.ToString("yyyy-MM-dd") + "' "
                     + "  AND SRVY_DATE <= '" + dateTimePicker_End.Value.ToString("yyyy-MM-dd") + "' ";

            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);
            int rowcnt = int.Parse(ds_list.Tables[0].Rows[0]["COUNT"].ToString());
            double quotient = System.Math.Truncate(rowcnt / 100.0);
            double remainder = rowcnt % 100.0;

            if (remainder != 0)
            {                
                Total_Page.Text = string.Format("{0}", quotient + 1);
                Current_Page.Text = (C_PAGE + 1).ToString();
            }
            else
            {
                Total_Page.Text = string.Format("{0}", quotient);
                Current_Page.Text = "0";
            }

            T_PAGE = int.Parse(Total_Page.Text);

            // 데이터 건수 체크
            label_CountValue.Text = String.Format("{0:#,###;-0;0}", rowcnt);
        }

        private void Init_InvestList()
        {
            SheetView sheet = fpSpread_InvestList_Sheet1;
            string sql_list = "";

            sql_list = " SELECT NULL, NULL, S.FILE_NO, SF.FILE_NAME, S.SRVY_ID, S.SRVY_DATE, S.NAME, S.AGE, S.GENDER, S.ZIP, S.ADDRESS, NULL "
                     + " FROM " + Variable.T_SRVY_INF + " S "
                     + " INNER JOIN " + Variable.T_SRVY_FILE + " SF ON S.FILE_NO = SF.FILE_NO AND SF.DEL_FLAG = 'N' "
                     + " WHERE S.DEL_FLAG = 'N' "
                     + "  AND FILE_NAME LIKE '%" + textBox_Source.Text + "%' "
                     + "  AND SRVY_ID LIKE '%" + textBox_RegNo.Text + "%' "
                     + "  AND NAME LIKE '%" + textBox_Name.Text + "%' "
                     + $" AND DATE(S.SRVY_DATE) BETWEEN DATE('{dateTimePicker_Start.Value.ToString("yyyy-MM-dd")}') AND DATE('{dateTimePicker_End.Value.ToString("yyyy-MM-dd")}') "
                     //+ "  AND SRVY_DATE >= '" + dateTimePicker_Start.Value.ToString("yyyy-MM-dd") + "' "
                     //+ "  AND SRVY_DATE <= '" + dateTimePicker_End.Value.ToString("yyyy-MM-dd") + "' "
                     + " LIMIT 100 OFFSET " + (100 * C_PAGE).ToString();
            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);
            sheet.DataSource = ds_list;

            // 시트 디자인
            Init_SheetDesign(sheet);

            //// 데이터 건수 체크
            //label_CountValue.Text = String.Format("{0:#,###;-0;0}", ds_list.Tables[0].Rows.Count);
        }

        private void Init_SheetDesign(SheetView sheet)
        {
            new SpreadHelper.SpreadDesign(sheet);
            //new SpreadHelper.SpreadFunc().AddCheckBoxColumn(sheet, column_CK);
            new SpreadHelper.SpreadFunc().AddCheckBoxColumnHeader(sheet, column_CK, false);
            new SpreadHelper.SpreadFunc().InputRowNumber(sheet, column_NO);
            new SpreadHelper.SpreadFunc().AddSheetButton(sheet, column_BD, Properties.Resources.Preview_16x16);

            // 컬럼명 설정
            sheet.ColumnHeader.Cells.Get(0, column_CK).Text = "";
            sheet.ColumnHeader.Cells.Get(0, column_NO).Text = "번호";
            sheet.ColumnHeader.Cells.Get(0, column_SC).Text = "파일명";
            sheet.ColumnHeader.Cells.Get(0, column_SN).Text = "등록번호";
            sheet.ColumnHeader.Cells.Get(0, column_SD).Text = "조사일자";
            sheet.ColumnHeader.Cells.Get(0, column_NK).Text = "성명";
            sheet.ColumnHeader.Cells.Get(0, column_AG).Text = "연령";
            sheet.ColumnHeader.Cells.Get(0, column_SX).Text = "성별";
            sheet.ColumnHeader.Cells.Get(0, column_ZP).Text = "우편번호";
            sheet.ColumnHeader.Cells.Get(0, column_AD).Text = "주소";
            sheet.ColumnHeader.Cells.Get(0, column_BD).Text = "상세";

            // 컬럼 너비 설정
            sheet.Columns.Get(column_CK).Width = 40;
            sheet.Columns.Get(column_FN).Visible = false;
            sheet.Columns.Get(column_NO).Width = 55;
            sheet.Columns.Get(column_BD).Width = 45;

            // 컬럼 너비 설정(비율)
            sheet.Columns.Get(column_SC).Width = 15F;
            sheet.Columns.Get(column_SN).Width = 10F;
            sheet.Columns.Get(column_SD).Width = 10F;
            sheet.Columns.Get(column_NK).Width = 10F;
            sheet.Columns.Get(column_AG).Width = 5F;
            sheet.Columns.Get(column_SX).Width = 5F;
            sheet.Columns.Get(column_ZP).Width = 10F;
            sheet.Columns.Get(column_AD).Width = 30F;

            // 컬럼 자동조절 고정컬럼
            sheet.Columns.Get(column_CK).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(column_NO).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(column_BD).Tag = Variable.FIX_COLUMN;

            // 컬럼 자동조절
            //new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet, column_NO + 1, column_AD, 185);
            new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet);

            // 스크롤 생성
            new SpreadHelper.SpreadDesign().SheetVScroll14(sheet);

            // 일부 컬럼 왼쪽정렬
            sheet.Columns.Get(column_SC).CellPadding = new CellPadding(5, 0, 5, 0);
            sheet.Columns.Get(column_AD).CellPadding = new CellPadding(5, 0, 5, 0);
            sheet.Columns.Get(column_SC).HorizontalAlignment = CellHorizontalAlignment.General;
            sheet.Columns.Get(column_AD).HorizontalAlignment = CellHorizontalAlignment.General;
        }

        private void Btn_Search_Click(object sender, EventArgs e)
        {
            C_PAGE = 0;
            T_PAGE = 0;

            Init_Page();
            Init_InvestList();
        }

        private void textBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (Int32)Keys.Enter)
            {
                Btn_Search_Click(sender, e);
            }
        }

        //private void Btn_SaveAllPDF_Click(object sender, EventArgs e)
        //{
        //    SheetView sheet = fpSpread_InvestList_Sheet1;
        //    List<R1_Report> arr_rpt = new List<R1_Report>();
        //    int report_row = 0;

        //    // 1. 체크된 레포트 확인/예외처리
        //    if (new SpreadHelper.SpreadInfo().CheckCount(sheet, column_CK) < 1) { MessageBox.Show("선택된 항목이 없습니다", "알림"); return; }

        //    // 2. 체크된 레포트 저장(반복문) / Page 짝수로 맞춤
        //    DevExpress.XtraReports.UI.XtraReport report = new DevExpress.XtraReports.UI.XtraReport();
        //    for (int row = 0; row < sheet.Rows.Count; row++)
        //    {
        //        if (sheet.Cells.Get(row, column_CK).Text == "True")
        //        {
        //            string file_no = sheet.Cells.Get(row, column_FN).Text;
        //            string srvy_id = sheet.Cells.Get(row, column_SN).Text;
        //            arr_rpt.Add(new R1_Report(file_no, srvy_id));                    

        //            arr_rpt[report_row].CreateDocument();
        //            //var reportResult = new R4_ResultReport(file_no, srvy_id);
        //            //reportResult.CreateDocument();
        //            //arr_rpt[report_row].ModifyDocument(x => { x.AddPages(reportResult.Pages); });
        //            foreach (DevExpress.XtraPrinting.Page page in arr_rpt[report_row].Pages)
        //            {
        //                report.Pages.Add(page);
        //            }

        //            // 레포트 홀수인 경우 빈페이지 추가
        //            if (arr_rpt[report_row].Pages.Count % 2 == 1)
        //            {
        //                R1_ReportNone nonreport = new R1_ReportNone();
        //                nonreport.CreateDocument();
        //                report.Pages.Add(nonreport.Pages[0]);
        //            }

        //            // 페이지 넘버링 초기화
        //            report.PrintingSystem.ContinuousPageNumbering = false;

        //            report_row++;
        //        }
        //    }

        //    // 파일명 지정
        //    string filename = DateTime.Now.ToString("yyMMdd") + "_다운로드";

        //    // 3. Save Dialog 실행
        //    //new DevExpressHelper.Control.xtraReport().ExportPDF(report, filename);

        //    (bool saveFlag, string message) = new DevExpressHelper.Report.ExportHelper().ExportPDF(report, filename);
        //    if (saveFlag)
        //        MessageBox.Show(message, "알림");
        //}

        private void Btn_SaveAllPDF_Click(object sender, EventArgs e)
        {
            //GCCall();

            SheetView sheet = fpSpread_InvestList_Sheet1;

            // 1. 체크된 레포트 확인/예외처리
            if (new SpreadHelper.SpreadInfo().CheckCount(sheet, column_CK) < 1) { MessageBox.Show("처리할 항목이 선택되지 않았습니다.\n먼저 체크박스를 선택해 주세요", "알림"); return; }

            bool loadingOpened = false;
            try
            {
                // 2. 체크된 리스트 정리 및 필수 출력정보 확인
                List<int> checkedRows = GetCheckedRows(sheet);
                DataTable missingItems = GetMissingRequiredInfo(checkedRows);
                if (missingItems.Rows.Count > 0 && ConfirmMissingRequiredInfo(missingItems) == false)
                    return;

                DevExpressHelper.Loading.Open();
                loadingOpened = true;

                // 3. 다중파일 저장 및 병합
                bool result = SaveAllPDF(checkedRows);

                // 저장완료 알림
                if(result)
                    MessageBox.Show(new Form { TopMost = true }, "PDF 일괄 저장이 완료되었습니다", "알림");

            }
            catch(Exception ex)
            {
                // 저장완료 알림
                MessageBox.Show(new Form { TopMost = true }, $"PDF 일괄 저장 실패 : \n{ex}", "알림");
            }
            finally
            {
                if (loadingOpened)
                    DevExpressHelper.Loading.Close();
            }

        }

        private List<int> GetCheckedRows(SheetView sheet)
        {
            List<int> checkedRows = new List<int>();
            for (int row = 0; row < sheet.Rows.Count; row++)
            {
                if (sheet.Cells.Get(row, column_CK).Text == "True" && sheet.GetRowVisible(row) == true)
                    checkedRows.Add(row);
            }

            return checkedRows;
        }

        private DataTable GetMissingRequiredInfo(List<int> checkedRows)
        {
            SheetView sheet = fpSpread_InvestList_Sheet1;
            DataTable missingItems = Models.ReportRequiredInfoChecker.CreateMissingItemsTable();

            foreach (int row in checkedRows)
            {
                string file_no = sheet.Cells.Get(row, column_FN).Text;
                string srvy_id = sheet.Cells.Get(row, column_SN).Text;
                string age = sheet.Cells.Get(row, column_AG).Text;
                string urCode = GetSurveyUrCode(file_no, srvy_id, age);
                string subjectName = Models.SQL.GetUrName(urCode);

                string reportQuery = Models.SQL.SRVY_REPORT(srvy_id, file_no, urCode);
                DataSet dsReport = (DataSet)conn.LoadQuery(reportQuery);
                if (dsReport.Tables.Count < 1)
                    continue;

                DataTable rowMissingItems = Models.ReportRequiredInfoChecker.CollectMissingItems(dsReport.Tables[0], string.IsNullOrWhiteSpace(subjectName) ? age : subjectName);
                Models.ReportRequiredInfoChecker.MergeMissingItems(missingItems, rowMissingItems);
            }

            return missingItems;
        }

        private string GetSurveyUrCode(string fileNo, string srvyId, string age)
        {
            string sql = " SELECT AGE, UR_CODE FROM " + Variable.T_SRVY_INF
                       + " WHERE FILE_NO = '" + fileNo + "' AND SRVY_ID = '" + srvyId + "' LIMIT 1 ";
            DataSet dsInfo = (DataSet)conn.LoadQuery(sql);
            if (dsInfo.Tables.Count == 0 || dsInfo.Tables[0].Rows.Count == 0)
                return Models.SQL.GetUrCode(age);

            DataRow row = dsInfo.Tables[0].Rows[0];
            return Models.SQL.GetUrCodeBySubject(row["UR_CODE"].ToString(), row["AGE"].ToString());
        }

        private bool ConfirmMissingRequiredInfo(DataTable missingItems)
        {
            using (FS_ReportRequiredInfoWarning form = new FS_ReportRequiredInfoWarning(missingItems))
            {
                return form.ShowDialog(FindForm()) == DialogResult.Yes;
            }
        }

        private bool SaveAllPDF(List<int> checkedRows)
        {
            SheetView sheet = fpSpread_InvestList_Sheet1;


            // 파일명 지정
            string filename = DateTime.Now.ToString("yyMMdd") + "_다운로드";

            // Save Dialog 실행
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.InitialDirectory = Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop);
            saveFile.DefaultExt = "pdf";
            saveFile.Filter = "PDF (*.pdf)|*.pdf";
            saveFile.Title = "Save an Excel File";
            saveFile.FileName = filename;
            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                // 레포트 저장
                int rowIndex = 0;

                List<string> reportFiles = new List<string>();
                

                int cnt = 1;
                foreach (var row in checkedRows)
                {
                    string file_no = sheet.Cells.Get(row, column_FN).Text;
                    string srvy_id = sheet.Cells.Get(row, column_SN).Text;
                    //string surveyBatch = sheet.Cells.Get(row, column_SB).Text;
                    //string surveyRound = sheet.Cells.Get(row, column_SR).Text;                    

                    string reportPath = ExportPDF(file_no, srvy_id);
                    DevExpressHelper.Loading.Text($"{cnt}번째 PDF 처리 중... \n잠시만 기다려주세요.", "Loading ...");
                    reportFiles.Add(reportPath);

                    rowIndex++;
                    if (rowIndex % 10 == 0)
                    {
                        GCCall();
                    }

                    cnt++;
                }

                //레포트 병합
                using (PdfDocumentProcessor processor = new PdfDocumentProcessor())
                {
                    DevExpressHelper.Loading.Text($"PDF 병합 중... \n잠시만 기다려주세요.", "Loading ...");
                    //DevExpressHelper.LoadingScreen.Text("생성된 레포트를 병합하는 중입니다");
                    processor.CreateEmptyDocument();
                    foreach (var file in reportFiles)
                    {
                        processor.AppendDocument(file);
                    }
                    processor.SaveDocument(saveFile.FileName);
                }

                return true;
            }
            else
            {
                return false;
            }
        }

        private void GCCall()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect(); // 두 번 호출은 일반적인 패턴
            System.Threading.Thread.Sleep(300);
        }

        public string ExportPDF(string file_no, string srvy_id, bool isOverwrite = true)
        {
            // 폴더 생성
            string reportDir = System.IO.Path.Combine(Variable.OUTPUT_DIR, "Report", file_no);
            WinFormHelper.Function.FileHelper.CreateDirectory(reportDir);
            string reportPath = System.IO.Path.Combine(reportDir, $"{srvy_id}.pdf");

            // 레포트가 이미 존재하며 덮어쓰기 안하는 경우 통과
            if (System.IO.File.Exists(reportPath) == true && isOverwrite == false)
                return reportPath;

            // --- 여기부터 수정 ---

            // rpt 객체를 using 구문으로 감싸서 리소스를 자동 해제하도록 변경
            using (var rpt = new R1_Report(file_no, srvy_id))
            {
                // 레포트 생성 및 저장
                rpt.CreateDocument();
                new DevExpressHelper.Control.xtraReport().ExportPDF(rpt, reportPath);
            } // 이 블록을 벗어나는 순간 rpt.Dispose()가 자동으로 호출됩니다.

            // --- 여기까지 수정 ---

            return reportPath;
        }

        private void fpSpread_ButtonClicked(object sender, EditorNotifyEventArgs e)
        {
            SheetView sheet = fpSpread_InvestList_Sheet1;
            string file_no = sheet.Cells.Get(e.Row, column_FN).Text;
            string survey_id = sheet.Cells.Get(e.Row, column_SN).Text;

            // 상세
            if (e.Column == column_BD)
            {
                P_OutReport P0 = (P_OutReport)this.Parent.Parent;
                //P2_ResultDetail result = new P2_ResultDetail(file_no, survey_id);
                P2_ResultDetail result = ResultDetailFactory.Create("View", file_no, survey_id);
                P0.GoPanel(result, 1);
            }
        }

        private void Btn_LeftPage_Click(object sender, EventArgs e)
        {
            C_PAGE--;

            if (C_PAGE < 0)
                C_PAGE = 0;

            Current_Page.Text = (C_PAGE + 1).ToString();


            SheetView sheet = fpSpread_InvestList_Sheet1;
            Decor_AllCellCheck(sheet, 0, false);
            Init_InvestList();
        }

        private void Btn_RightPage_Click(object sender, EventArgs e)
        {
            C_PAGE++;
            if (T_PAGE < C_PAGE + 1)
            {
                C_PAGE = T_PAGE - 1;
                Current_Page.Text = (C_PAGE + 1).ToString();
                return;
            }

            Current_Page.Text = (C_PAGE + 1).ToString();

            SheetView sheet = fpSpread_InvestList_Sheet1;
            Decor_AllCellCheck(sheet, 0, false);
            Init_InvestList();
        }

        public void Decor_AllCellCheck(SheetView sheet, int col_ck, bool CheckAll = false)
        {
            Color RowsBackColor = CheckAll ? System.Drawing.Color.WhiteSmoke : Color.White;
            Color RowsForeColor = CheckAll ? System.Drawing.Color.Black : Color.Black;
            for (int row = 0; row < sheet.Rows.Count; row++)
            {
                if (sheet.Rows.Get(row).Visible)
                {
                    sheet.Cells.Get(row, col_ck).Value = CheckAll;
                    sheet.Rows.Get(row).BackColor = RowsBackColor;
                    sheet.Rows.Get(row).ForeColor = RowsForeColor;
                }
            }
        }
    }
}
