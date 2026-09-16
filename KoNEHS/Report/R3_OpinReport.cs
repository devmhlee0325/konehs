using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;

namespace KoNEHS.Report
{
    public partial class R3_OpinReport : DevExpress.XtraReports.UI.XtraReport
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private string FILE_NO { get; set; }
        private string SRVY_ID { get; set; }
        private string UR_CODE { get; set; }

        public R3_OpinReport()
        {
            InitializeComponent();

            // 컨트롤 설정
            Init_SetControl();

            // 데이터 설정
            Init_ReportInfo();

            Init_OpinStrReport();
        }

        public R3_OpinReport(string file_no, string id)
        {
            InitializeComponent();

            if (file_no != null) { FILE_NO = file_no; } else { FILE_NO = ""; }
            if (id != null) { SRVY_ID = id; } else { SRVY_ID = ""; }

            // 컨트롤 설정
            Init_SetControl();

            // 데이터 설정
            Init_ReportInfo();

            Init_OpinStrReport();

            // 폰트 설정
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

        private void Init_ReportInfo()
        {
            string sql_list = "";
            DataSet ds_list;

            // 레포트 관련내용 조회
            sql_list = " SELECT MODULE, DESC_KOR FROM " + Variable.T_RPT_MST;
            ds_list = (DataSet)conn.LoadQuery(sql_list);

            xrLabel_SubTitle.Text = ds_list.Tables[0].Rows[7]["DESC_KOR"].ToString().Substring(0, ds_list.Tables[0].Rows[7]["DESC_KOR"].ToString().Length - 1);

            // 예외처리: 조사자 ID가 있는경우 진행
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

            xrLabel_SRVY_ID.Text = SRVY_ID;
            xrLabel_SRVY_DATE.Text = ds_list.Tables[0].Rows[0]["SRVY_DATE"].ToString();
            xrLabel_ADDRESS.Text = addr;
            xrLabel_NAME.Text = ds_list.Tables[0].Rows[0]["NAME"].ToString();
            xrLabel_AGE.Text = ds_list.Tables[0].Rows[0]["AGE"].ToString();

            string gender = ds_list.Tables[0].Rows[0]["GENDER"].ToString();

            if (gender == "F")
                gender = "여성";
            else if (gender == "M")
                gender = "남성";

            xrLabel_GENDER.Text = gender;
        }

        private void Init_OpinStrReport()
        {
            DataSet ds_list;

            // 결과 쿼리문 호출
            string sql_list = "";
            string urCode = string.IsNullOrWhiteSpace(UR_CODE) ? GetSurveyUrCode() : UR_CODE;
            sql_list = Models.SQL.SRVY_REPORT(SRVY_ID, FILE_NO, urCode);
            ds_list = (DataSet)conn.LoadQuery(sql_list);

            if (ds_list != null && ds_list.Tables[0].Rows.Count > 0)
            {
                //StringBuilder content = new StringBuilder();

                R3_ResultOpinStr content_table = new R3_ResultOpinStr();
                content_table.ContentSet(ds_list.Tables[0]);
                xrPanel2.SizeF = new SizeF(777f, content_table.xrTable1.HeightF);
                xrPanel2.Controls.Add(content_table.xrTable1);               
                //xrPictureBox5.HeightF = xrPanel2.HeightF + 25;
                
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

        private void ReportFontSet()
        {
            xrLabel_SubTitle.Font = FontManager.customFont(20, ExtFontStyle.ExtraBold);
            xrLabel_SubTitle2.Font = FontManager.customFont(11, ExtFontStyle.SemiBold);
            xrLabel_SubTitle3.Font = FontManager.customFont(11, ExtFontStyle.SemiBold);
            xrLabel_SubTitle4.Font = FontManager.customFont(11, ExtFontStyle.SemiBold);

            xrLabel_SRVY_ID.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            xrLabel_SRVY_DATE.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            xrLabel_ADDRESS.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            xrLabel_NAME.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            xrLabel_AGE.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            xrLabel_GENDER.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);

            xrTableCell1.Font = FontManager.customFont(10, ExtFontStyle.Light);
            xrTableCell2.Font = FontManager.customFont(10, ExtFontStyle.Light);
            xrTableCell3.Font = FontManager.customFont(10, ExtFontStyle.Light);
            xrTableCell4.Font = FontManager.customFont(10, ExtFontStyle.Light);

            xrPageInfo1.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
        }
    }
}
