using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;

namespace KoNEHS.Report
{
    public partial class R4_ResultReport : DevExpress.XtraReports.UI.XtraReport
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);
        private string FILE_NO { get; set; }
        private string SRVY_ID { get; set; }
        private string UR_CODE { get; set; }
        public R4_ResultReport()
        {
            InitializeComponent();

            FILE_NO = null;
            SRVY_ID = null;

            // 컨트롤 설정
            Init_SetControl();
            Init_ReportInfo();
            Init_ChartReport();

            ReportFontSet();
        }

        public R4_ResultReport(string file_no, string id)
        {
            InitializeComponent();

            FILE_NO = file_no;
            SRVY_ID = id;

            // 컨트롤 설정
            Init_SetControl();
            Init_ReportInfo();
            Init_ChartReport();

            ReportFontSet();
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
        }

        private void ReportFontSet()
        {
            xrTableCell1.Font = FontManager.customFont(10, ExtFontStyle.Light);
            xrTableCell2.Font = FontManager.customFont(10, ExtFontStyle.Light);
            xrTableCell3.Font = FontManager.customFont(10, ExtFontStyle.Light);
            xrTableCell4.Font = FontManager.customFont(10, ExtFontStyle.Light);

            //xrTableCell17.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            //xrTableCell19.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            //xrTableCell20.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            //xrTableCell21.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            //xrTableCell22.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            //xrTableCell23.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            //xrTableCell31.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            //xrTableCell32.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);

            xrLabel1.Font = FontManager.customFont(16, ExtFontStyle.ExtraBold);            
            xrLabel2.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            xrLabel3.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            xrLabel4.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            xrLabel5.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            xrLabel6.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            xrLabel7.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);            

            xrLabel_LastText.Font = FontManager.customFont(9, ExtFontStyle.SemiBold);
        }

        private void Init_ReportInfo()
        {
            string sql_list = "";
            DataSet ds_list;

            // 레포트 관련내용 조회
            sql_list = " SELECT MODULE, DESC_KOR FROM " + Variable.T_RPT_MST;
            ds_list = (DataSet)conn.LoadQuery(sql_list);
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

            xrLabel4.Text = SRVY_ID;
            xrLabel2.Text = ds_list.Tables[0].Rows[0]["SRVY_DATE"].ToString();
            xrLabel3.Text = addr;
            xrLabel5.Text = ds_list.Tables[0].Rows[0]["NAME"].ToString();
            xrLabel7.Text = ds_list.Tables[0].Rows[0]["AGE"].ToString();

            string gender = ds_list.Tables[0].Rows[0]["GENDER"].ToString();

            if (gender == "F")
                gender = "여성";
            else if (gender == "M")
                gender = "남성";

            xrLabel6.Text = gender;
        }

        //private void Init_ChartReport()
        //{
        //    string sql_list = "";
        //    DataSet ds_list;
        //    if (SRVY_ID == null) { return; }

        //    string urCode = Models.SQL.GetUrCode(xrLabel7.Text);
        //    // 결과 쿼리문 호출
        //    sql_list = Models.SQL.SRVY_REPORT(SRVY_ID, FILE_NO, urCode);
        //    ds_list = (DataSet)conn.LoadQuery(sql_list);

        //    // 물질분류반복 확인변수
        //    string MTRL_GROUP = "";
        //    int HEADER_HEIGHT_ADD = 0;
        //    //int PANEL_HEIGHT_ACCUMULATE = 0;

        //    // HEADER PANEL 출력
        //    XRPanel panel_header = new XRPanel();
        //    panel_header.AnchorHorizontal = HorizontalAnchorStyles.Both;
        //    panel_header.LocationF = new PointF(0, 0);

        //    R4_ResultTable panel_table = new R4_ResultTable();
        //    panel_table.TableSet(ds_list.Tables[0]);

        //    panel_header.SizeF = new SizeF(777f, panel_table.xrTable1.HeightF);
        //    //panel.Controls.Add(header.xrTable_Column);
        //    panel_header.KeepTogether = false;
        //    panel_header.Controls.Add(panel_table.xrTable1);

        //    xrPanel_Chart.Controls.Add(panel_header);
        //}

        private void Init_ChartReport()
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

            // HEADER PANEL 출력
            XRPanel panel_header = new XRPanel();
            panel_header.AnchorHorizontal = HorizontalAnchorStyles.Both;
            panel_header.LocationF = new PointF(0, 0);

            R4_ResultTable panel_table = new R4_ResultTable();
            panel_table.TableSet(ds_list.Tables[0]);

            panel_header.SizeF = new SizeF(777f, panel_table.xrTable1.HeightF);
            //panel.Controls.Add(header.xrTable_Column);
            panel_header.KeepTogether = false;
            panel_header.Controls.Add(panel_table.xrPanel1);

            xrPanel_Chart.Controls.Add(panel_header);            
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
