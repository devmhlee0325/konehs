using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

using System.Data;
using KoNEHS.Report;
using System.Text;
using System.Collections.Generic;

namespace KoNEHS
{
    public partial class R1_Report : DevExpress.XtraReports.UI.XtraReport
    {
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // 1) 모든 XRPictureBox의 ImageSource/Image 해제
                foreach (var pic in GetAllControls<XRPictureBox>())
                    DisposeImage(pic);

                // 2) 디자이너 추가 ImageResources 해제
                foreach (var imgItem in this.ImageResources)
                {
                    try { imgItem.ImageSource?.Dispose(); }
                    catch { }
                }
                this.ImageResources.Clear();

                // (이전 버전에서 직접 PrintingSystem.Dispose() 호출은 제거)
            }

            // ★ base.Dispose 호출을 try–catch 로 감싸서 NRE를 무시 ★
            try
            {
                base.Dispose(disposing);
            }
            catch (NullReferenceException ex)
            {
                // DevExpress 내부 ReleasePrintingSystemCore 중 발생하는 널 참조를 무시
                System.Diagnostics.Debug.WriteLine(
                    $"Suppressed NullReferenceException in R1_Report.Dispose: {ex.Message}");
            }
        }

        private void DisposeImage(XRPictureBox pic)
        {
            try { pic.ImageSource?.Dispose(); } catch { }
            try { pic.Image?.Dispose(); } catch { }
            pic.ImageSource = null;
            pic.Image = null;
        }

        private IEnumerable<T> GetAllControls<T>() where T : XRControl
        {
            // 스택을 사용하여 모든 컨트롤을 재귀적으로 순회합니다.
            var stack = new Stack<XRControl>();

            // 최상위 밴드들을 스택에 추가하여 탐색을 시작합니다.
            foreach (Band band in this.Bands)
            {
                stack.Push(band);
            }

            while (stack.Count > 0)
            {
                var control = stack.Pop();

                // 현재 컨트롤이 찾고자 하는 타입(T)과 일치하면 반환합니다.
                if (control is T t)
                {
                    yield return t;
                }

                // ★★★ SubBand 순회 로직 추가 ★★★
                // 현재 컨트롤이 Band 타입이라면, 그 안에 있는 SubBand들을 스택에 추가합니다.
                if (control is Band bandWithSubBands)
                {
                    foreach (Band subBand in bandWithSubBands.SubBands)
                    {
                        stack.Push(subBand);
                    }
                }

                // 현재 컨트롤의 자식 컨트롤들을 스택에 추가하여 계속 탐색합니다.
                foreach (XRControl child in control.Controls)
                {
                    stack.Push(child);
                }
            }
        }

            // DB 연결
            SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private string srvy_id;

        private string FILE_NO { get; set; }
        private string SRVY_ID { get; set; }
        private string UR_CODE { get; set; }

        private const int PANEL_HEIGHT = 163;
        private const int PANEL_HEIGHT_GAP = 5;
        private const int HEADER_HEIGHT = 31;
        private const int PANEL_WIDTH = 777;

        public R1_Report(string id = null)
        {
            InitializeComponent();
            Init_PageNumber();

            srvy_id = id;

            // 컨트롤 설정
            Init_SetControl();

            // 데이터 설정
            Init_ReportInfo();

            Init_ResultInfo();

            Init_ResultTable();
        }

        public R1_Report(string file_no, string id)
        {
            InitializeComponent();
            Init_PageNumber();

            if (file_no != null) { FILE_NO = file_no; } else { FILE_NO = ""; }
            if (id != null) { SRVY_ID = id; srvy_id = id; } else { SRVY_ID = ""; }

            // 컨트롤 설정
            Init_SetControl();

            // 데이터 설정
            Init_ReportInfo();

            Init_ResultInfo();

            Init_ResultTable();

            ReportFontSet();
        }

        private void Init_PageNumber()
        {
            xrPageInfo1.StartPageNumber = 0;
            xrPageInfo1.PrintOnPage += XrPageInfo1_PrintOnPage;
        }

        private void XrPageInfo1_PrintOnPage(object sender, PrintOnPageEventArgs e)
        {
            if (e.PageIndex == 0)
            {
                e.Cancel = true;
            }
        }

        private void Init_SetControl()
        {
            string sql_list = "";
            DataSet ds_list;

            // 레포트 관련내용 조회
            sql_list = " SELECT MODULE, FILE_NAME FROM " + Variable.T_RPT_MST
                     + " WHERE MODULE LIKE 'IMG%' ";
            ds_list = (DataSet)conn.LoadQuery(sql_list);

            if (!(ds_list.Tables[0].Rows[0]["FILE_NAME"].ToString() == "")) { try { new DevExpressHelper.Report.LoadImageHelper().LoadPictrueBox(xrPictureBox_TopMargin, Program.RESOURCE_IMG_DIR + ds_list.Tables[0].Rows[0]["FILE_NAME"].ToString()); } catch (Exception ex) { } }
            if (!(ds_list.Tables[0].Rows[1]["FILE_NAME"].ToString() == "")) { try { new DevExpressHelper.Report.LoadImageHelper().LoadPictrueBox(xrPictureBox_BottomMargin, Program.RESOURCE_IMG_DIR + ds_list.Tables[0].Rows[1]["FILE_NAME"].ToString()); } catch (Exception ex) { } }
            if (!(ds_list.Tables[0].Rows[2]["FILE_NAME"].ToString() == "")) { try { new DevExpressHelper.Report.LoadImageHelper().LoadPictrueBox(xrPictureBox_CoverMain, Program.RESOURCE_IMG_DIR + ds_list.Tables[0].Rows[2]["FILE_NAME"].ToString()); } catch (Exception ex) { } }
            if (!(ds_list.Tables[0].Rows[3]["FILE_NAME"].ToString() == "")) { try { new DevExpressHelper.Report.LoadImageHelper().LoadPictrueBox(xrPictureBox_CoverSub, Program.RESOURCE_IMG_DIR + ds_list.Tables[0].Rows[3]["FILE_NAME"].ToString()); } catch (Exception ex) { } }
            //if (!(ds_list.Tables[0].Rows[4]["FILE_NAME"].ToString() == "")) { try { new DevExpressHelper.Report.LoadImageHelper().LoadPictrueBox(xrPictureBox_Sample, Program.RESOURCE_IMG_DIR + ds_list.Tables[0].Rows[4]["FILE_NAME"].ToString()); } catch (Exception ex) { } }

            //// 라벨 설정
            //xrTableCell10.Text = "그래프" + Environment.NewLine + "보는 방법";
            //xrTableCell15.Text = "권고 및" + Environment.NewLine + "참고값";

            //// 레포트 디자인 설정
            //xrTableCell18.BeforePrint += DevExpressHelper.Report.ExportHelper.XRLabel_BeforePrintEvent;
            //xrTableCell22.BeforePrint += DevExpressHelper.Report.ExportHelper.XRLabel_BeforePrintEvent;
            //xrTableCell25.BeforePrint += DevExpressHelper.Report.ExportHelper.XRLabel_BeforePrintEvent;
            //xrTableCell27.BeforePrint += DevExpressHelper.Report.ExportHelper.XRLabel_BeforePrintEvent;
            //xrTableCell29.BeforePrint += DevExpressHelper.Report.ExportHelper.XRLabel_BeforePrintEvent;
            //xrTableCell32.BeforePrint += DevExpressHelper.Report.ExportHelper.XRLabel_BeforePrintEvent;
        }

        public void LoadPictrueBox(XRPictureBox pictureBox, string imagePath)
        {
            try
            {
                // 1. 이미지 파일이 존재하는지 확인합니다.
                if (!System.IO.File.Exists(imagePath)) return;

                // 2. 이미지 파일을 byte 배열로 완전히 읽어 메모리에 복사합니다.
                byte[] imageBytes = System.IO.File.ReadAllBytes(imagePath);

                // 3. byte 배열을 사용하여 새로운 ImageSource 객체를 생성하고 할당합니다.
                // 이 방식은 원본 파일이나 다른 객체와의 참조를 완전히 끊어주므로 가장 안전합니다.
                pictureBox.ImageSource = new DevExpress.XtraPrinting.Drawing.ImageSource(imageBytes);
            }
            catch (Exception ex)
            {
                // 이미지 로딩 중 오류 발생 시, 로그를 남기는 것이 좋습니다.
                System.Diagnostics.Debug.WriteLine($"Image load failed for {imagePath}: {ex.Message}");
            }
        }

        private void ReportFontSet()
        {
            xrTableCell1.Font = FontManager.customFont(10, ExtFontStyle.Light);
            xrTableCell2.Font = FontManager.customFont(10, ExtFontStyle.Light);
            xrTableCell3.Font = FontManager.customFont(10, ExtFontStyle.Light);
            xrTableCell4.Font = FontManager.customFont(10, ExtFontStyle.Light);

            //xrLabel_MainTitle1.Font = FontManager.customFont(23, ExtFontStyle.ExtraBold);
            //xrLabel_MainTitle2.Font = FontManager.customFont(40, ExtFontStyle.ExtraBold);
            xrLabel_MainText.Font = FontManager.customFont(10, ExtFontStyle.Light);

            xrTableCell5.Font = FontManager.customFont(10, ExtFontStyle.Light);
            xrTableCell6.Font = FontManager.customFont(10, ExtFontStyle.Light);
            xrTableCell7.Font = FontManager.customFont(10, ExtFontStyle.Light);
            xrTableCell8.Font = FontManager.customFont(10, ExtFontStyle.Light);

            xrPageInfo1.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);

            //xrLabel_SubTitle.Font = FontManager.customFont(20, ExtFontStyle.ExtraBold);
            //xrLabel_SubTitle2.Font = FontManager.customFont(11, ExtFontStyle.SemiBold);
            //xrLabel_SubTitle3.Font = FontManager.customFont(11, ExtFontStyle.SemiBold);
            //xrLabel_SubTitle4.Font = FontManager.customFont(11, ExtFontStyle.SemiBold);

            //xrLabel_SRVY_ID.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            //xrLabel_SRVY_DATE.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            //xrLabel_ADDRESS.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            //xrLabel_NAME.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            //xrLabel_AGE.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            //xrLabel_GENDER.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);

            xrLabel1.Font = FontManager.customFont(16, ExtFontStyle.ExtraBold);
            xrLabel2.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            xrLabel3.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            xrLabel4.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            xrLabel5.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            xrLabel6.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            xrLabel7.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);

            xrLabel_LastText.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
        }

        private void Init_ReportInfo()
        {
            string sql_list = "";
            DataSet ds_list;

            // 레포트 관련내용 조회
            sql_list = " SELECT MODULE, DESC_KOR FROM " + Variable.T_RPT_MST;
            ds_list = (DataSet)conn.LoadQuery(sql_list);

            // 1.메인텍스트 입력
            xrLabel_MainTitle1.Text = ds_list.Tables[0].Rows[2]["DESC_KOR"].ToString();
            xrLabel_MainTitle2.Text = ds_list.Tables[0].Rows[3]["DESC_KOR"].ToString();
            xrLabel_MainText.Text = ds_list.Tables[0].Rows[5]["DESC_KOR"].ToString();            

            // 2.등록번호/발송일자 입력
            xrTableCell2.Text = SRVY_ID;
            xrTableCell4.Text = DateTime.Now.ToString("yyyy. MM. dd.");

            // 예외처리: 조사자 ID가 있는경우 진행
            if (srvy_id == null) { return; }

            // 조사자정보 조회
            sql_list = " SELECT SRVY_ID, ADDRESS, NAME, ZIP, SRVY_DATE, AGE, UR_CODE, GENDER FROM " + Variable.T_SRVY_INF
                     + " WHERE SRVY_ID = '" + SRVY_ID + "' ";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            UR_CODE = Models.SQL.GetUrCodeBySubject(ds_list.Tables[0].Rows[0]["UR_CODE"].ToString(), ds_list.Tables[0].Rows[0]["AGE"].ToString());

            // 3.조사자정보 입력
            xrTableCell5.Text = SRVY_ID;

            string addr = ds_list.Tables[0].Rows[0]["ADDRESS"].ToString();

            if (addr.Length > 62)
            { 
                for(int cnt = 62; cnt > 0; cnt--)
                {
                    if (addr[cnt] == ' ')
                    {
                        addr = addr.Insert(cnt + 1, "\n");
                        break; // 공백을 찾았으면 개행 삽입 후 루프 종료
                    }
                }
 
            }
            xrTableCell6.Text = addr;
            xrTableCell7.Text = ds_list.Tables[0].Rows[0]["NAME"].ToString() + " 귀하";
            xrTableCell8.Text = "우) " + ds_list.Tables[0].Rows[0]["ZIP"].ToString();
        }

        private void Init_ResultInfo()
        {
            string sql_list = "";
            DataSet ds_list;

            // 레포트 관련내용 조회
            sql_list = " SELECT MODULE, DESC_KOR FROM " + Variable.T_RPT_MST;
            ds_list = (DataSet)conn.LoadQuery(sql_list);

            //xrLabel_SubTitle.Text = ds_list.Tables[0].Rows[7]["DESC_KOR"].ToString().Substring(0, ds_list.Tables[0].Rows[7]["DESC_KOR"].ToString().Length - 1);
            xrLabel1.Text = ds_list.Tables[0].Rows[7]["DESC_KOR"].ToString();
            xrLabel_LastText.Text = ds_list.Tables[0].Rows[9]["DESC_KOR"].ToString();

            // 2.등록번호/발송일자 입력
            xrTableCell2.Text = SRVY_ID;
            xrTableCell4.Text = DateTime.Now.ToString("yyyy. MM. dd.");

            if (SRVY_ID == null) { return; }

            // 조사자정보 조회
            sql_list = " SELECT SRVY_ID, ADDRESS, NAME, ZIP, SRVY_DATE, AGE, UR_CODE, GENDER FROM " + Variable.T_SRVY_INF
                     + " WHERE SRVY_ID = '" + SRVY_ID + "' ";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            UR_CODE = Models.SQL.GetUrCodeBySubject(ds_list.Tables[0].Rows[0]["UR_CODE"].ToString(), ds_list.Tables[0].Rows[0]["AGE"].ToString());

            string addr = ds_list.Tables[0].Rows[0]["ADDRESS"].ToString();

            if (addr.Length > 62)
            {
                for (int cnt = 62; cnt > 0; cnt--)
                {
                    if (addr[cnt] == ' ')
                    {
                        addr = addr.Insert(cnt + 1, "\n");
                        break; // 공백을 찾았으면 개행 삽입 후 루프 종료
                    }
                }
            }

            //xrLabel_SRVY_ID.Text = SRVY_ID;
            //xrLabel_SRVY_DATE.Text = ds_list.Tables[0].Rows[0]["SRVY_DATE"].ToString();
            //xrLabel_ADDRESS.Text = addr;
            //xrLabel_NAME.Text = ds_list.Tables[0].Rows[0]["NAME"].ToString();
            //xrLabel_AGE.Text = ds_list.Tables[0].Rows[0]["AGE"].ToString();

            xrLabel4.Text = SRVY_ID;
            xrLabel2.Text = ds_list.Tables[0].Rows[0]["SRVY_DATE"].ToString();
            xrLabel3.Text = addr;
            xrLabel5.Text = ds_list.Tables[0].Rows[0]["NAME"].ToString();
            xrLabel7.Text = ds_list.Tables[0].Rows[0]["AGE"].ToString() + " (" + Models.SQL.GetUrName(UR_CODE) + ")";

            string gender = ds_list.Tables[0].Rows[0]["GENDER"].ToString();

            if (gender == "F")
                gender = "여성";
            else if (gender == "M")
                gender = "남성";

            //xrLabel_GENDER.Text = gender;
            xrLabel6.Text = gender;
        }

        private void Init_ResultTable()
        {
            string sql_list = "";
            DataSet ds_list;
            if (SRVY_ID == null) { return; }

            string urCode = string.IsNullOrWhiteSpace(UR_CODE) ? GetSurveyUrCode() : UR_CODE;
            // 결과 쿼리문 호출
            sql_list = Models.SQL.SRVY_REPORT(SRVY_ID, FILE_NO, urCode);
            ds_list = (DataSet)conn.LoadQuery(sql_list);

            // 물질분류반복 확인변수
            string MTRL_GROUP = "";
            int HEADER_HEIGHT_ADD = 0;
            //int PANEL_HEIGHT_ACCUMULATE = 0;

            DataTable originalTable = ds_list.Tables[0];
            int totalRows = originalTable.Rows.Count;
            int chunkSize = 22; // 한 SubBand에 들어갈 최대 Row 개수

            for(int i = 0; i < totalRows; i += chunkSize)
            {
                if(i != 0)
                    chunkSize = 30;
                // 현재 청크에 해당하는 DataTable 생성
                DataTable chunkTable = originalTable.Clone();
                int rowsInChunk = Math.Min(chunkSize, totalRows - i); // 마지막 청크의 Row 개수 계산

                // 원본 DataTable에서 현재 청크의 Row들을 복사
                for (int j = i; j < i + rowsInChunk; j++)
                {
                    chunkTable.ImportRow(originalTable.Rows[j]);
                }

                // 새로운 R4_ResultTable 인스턴스 생성 및 데이터 설정
                R4_ResultTable panel_table = new R4_ResultTable();
                panel_table.TableSet(chunkTable);

                SubBand subBand = new SubBand()
                {
                    HeightF = 0,
                    Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0)
                };

                // 생성된 xrTable을 SubBand에 추가
                subBand.Controls.Add(panel_table.xrPanel1);

                if (i != 0)
                { 
                    subBand.PageBreak = PageBreak.BeforeBand;
                }

                Detail1.SubBands.Add(subBand);
            }
        }

        private string GetSurveyUrCode()
        {
            string sql = " SELECT AGE, UR_CODE FROM " + Variable.T_SRVY_INF
                       + " WHERE FILE_NO = '" + FILE_NO + "' AND SRVY_ID = '" + SRVY_ID + "' LIMIT 1 ";
            DataSet dsInfo = (DataSet)conn.LoadQuery(sql);
            if (dsInfo.Tables.Count == 0 || dsInfo.Tables[0].Rows.Count == 0)
                return "S00";

            DataRow row = dsInfo.Tables[0].Rows[0];
            return Models.SQL.GetUrCodeBySubject(row["UR_CODE"].ToString(), row["AGE"].ToString());
        }
    }
}
