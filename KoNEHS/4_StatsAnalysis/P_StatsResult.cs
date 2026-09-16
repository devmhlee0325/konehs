using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FarPoint.Win.Spread;

namespace KoNEHS
{
    public partial class P_StatsResult : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private FM_Main fm_main;
        DataTable age0, age1, age2, age3, age4;
        string[] m_Group;

        // 컬럼명(번호)
        private int column_NO = 0;
        private int column_CB = 1;
        private int column_MD = 2;
        private int column_NK = 3;
        private int column_NA = 4;
        private int column_NT = 5;
        private int column_UN = 6;
        private int[][] column_list;
        private int[] columnA = new int[] { 7, 8, 9, 10, 11, 12, 13 };
        private int[] columnB = new int[] { 14, 15, 16, 17, 18, 19, 20 };
        private int[] columnC = new int[] { 21, 22, 23, 24, 25, 26, 27 };
        private int[] columnD = new int[] { 28, 29, 30, 31, 32, 33, 34 };
        private int[] columnE = new int[] { 35, 36, 37, 38, 39, 40, 41 };

        public P_StatsResult()
        {
            InitializeComponent();
        }

        private void P_StatsResult_Load(object sender, EventArgs e)
        {
            // 상위 Form 지정
            fm_main = (FM_Main)ParentForm;

            // 컨트롤 초기화
            label_Title.Text = "데이터 분석결과";
            Btn_List.Visible = false;

            //기본정보 생성
            Init_List();

            //계산식
            fn_CalculationFormula();

            // 버튼 이벤트 추가
            Btn_List.Click += new EventHandler(Btn_List_Click);
            Btn_Home.Click += new EventHandler(Btn_Home_Click);
            Btn_Excel.Click += new EventHandler(Btn_Excel_Click);

            // 체크박스 이벤트 추가
            CK_Total.CheckedChanged += new EventHandler(CheckBox_CheckedChanged);
            CK_Infants.CheckedChanged += new EventHandler(CheckBox_CheckedChanged);
            CK_Elementary.CheckedChanged += new EventHandler(CheckBox_CheckedChanged);
            CK_MiddleHigh.CheckedChanged += new EventHandler(CheckBox_CheckedChanged);
            CK_Adult.CheckedChanged += new EventHandler(CheckBox_CheckedChanged);
            CK_AVG.CheckedChanged += new EventHandler(CheckBox_CheckedChanged);
            CK_STD.CheckedChanged += new EventHandler(CheckBox_CheckedChanged);
            CK_GEO.CheckedChanged += new EventHandler(CheckBox_CheckedChanged);
            CK_25P.CheckedChanged += new EventHandler(CheckBox_CheckedChanged);
            CK_50P.CheckedChanged += new EventHandler(CheckBox_CheckedChanged);
            CK_75P.CheckedChanged += new EventHandler(CheckBox_CheckedChanged);
            CK_95P.CheckedChanged += new EventHandler(CheckBox_CheckedChanged);
        }

        private void Init_List()
        {   
            SheetView sheet = fpSpread_StatsResult_Sheet1;

            // 변수 설정
            column_list = new int[][] { columnA, columnB, columnC, columnD, columnE };

            //측정항목 불러오기
            string sql_list = " SELECT NULL, "
                + " (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CLS_B' AND MTRL_CLS_B = MR.MTRL_CLS_B) AS MTRL_CLS_B, "
                + " (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = MR.MTRL_MEDIA) AS MTRL_MEDIA, "
                + " (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CODE' AND MTRL_CODE = MR.MTRL_CODE) AS MTRL_CODE_KOR, "
                + " (SELECT DESC_SHT FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CODE' AND MTRL_CODE = MR.MTRL_CODE) AS MTRL_CODE_SHT, "
                + " (SELECT ATTRIBUTE1 FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CODE' AND MTRL_CODE = MR.MTRL_CODE AND MTRL_MEDIA = MR.MTRL_MEDIA) AS MTRL_ATTR, "
                + " (SELECT UNIT FROM " + Variable.T_MTRL_STD + " WHERE MTRL_CODE = MR.MTRL_CODE) AS UNIT, "
                + " NULL, NULL, NULL, NULL, NULL, NULL, NULL, "
                + " NULL, NULL, NULL, NULL, NULL, NULL, NULL, "
                + " NULL, NULL, NULL, NULL, NULL, NULL, NULL, "
                + " NULL, NULL, NULL, NULL, NULL, NULL, NULL, "
                + " NULL, NULL, NULL, NULL, NULL, NULL, NULL "
                + " FROM " + Variable.T_MTRL_MSR + " MR ";
            DataSet ds = (DataSet)conn.LoadQuery(sql_list);
            sheet.DataSource = ds;

            m_Group = new string[ds.Tables[0].Rows.Count];
            for (int row = 0; row < ds.Tables[0].Rows.Count; row++)
            {
                //m_Group[row] = ds.Tables[0].Rows[row]["MTRL_CODE_KOR"].ToString();
                m_Group[row] = ds.Tables[0].Rows[row]["MTRL_ATTR"].ToString().Replace("'", "｀");
            }

            // 시트 디자인
            Init_SheetDesign(sheet);
        }

        private void Init_SheetDesign(SheetView sheet)
        {
            new SpreadHelper.SpreadDesign(sheet, true);
            new SpreadHelper.SpreadFunc().InputRowNumber(sheet, column_NO);

            // 컬럼해더 선언
            sheet.ColumnHeader.RowCount = 2;
            sheet.ColumnHeader.Rows.Get(1).Height = 40F;

            // 첫번째 Header 병합 및 명칭 선언
            sheet.AddColumnHeaderSpanCell(0, 0, 1, column_UN + 1);
            sheet.ColumnHeader.Cells.Get(0, 0).Value = "항목 정보";

            sheet.AddColumnHeaderSpanCell(0, columnA[0], 1, columnB[0] - columnA[0]);
            sheet.ColumnHeader.Cells.Get(0, columnA[0]).Value = "전체(0세 이상)";

            sheet.AddColumnHeaderSpanCell(0, columnB[0], 1, columnC[0] - columnB[0]);
            sheet.ColumnHeader.Cells.Get(0, columnB[0]).Value = "영유아(3~5세)";

            sheet.AddColumnHeaderSpanCell(0, columnC[0], 1, columnD[0] - columnC[0]);
            sheet.ColumnHeader.Cells.Get(0, columnC[0]).Value = "초등학생(6~12세)";

            sheet.AddColumnHeaderSpanCell(0, columnD[0], 1, columnE[0] - columnD[0]);
            sheet.ColumnHeader.Cells.Get(0, columnD[0]).Value = "중고등학생(13~18세)";

            sheet.AddColumnHeaderSpanCell(0, columnE[0], 1, columnE[6] - columnE[0] + 1);
            sheet.ColumnHeader.Cells.Get(0, columnE[0]).Value = "성인(19세 이상)";


            //sheet.ColumnHeader.Columns[0, column_UN].BackColor = Color.Azure;
            sheet.ColumnHeader.Columns[columnA[0], columnA[6]].BackColor = Color.WhiteSmoke; //Color.LightSteelBlue;
            sheet.ColumnHeader.Columns[columnB[0], columnB[6]].BackColor = Color.Ivory; //Color.LightGray;
            sheet.ColumnHeader.Columns[columnC[0], columnC[6]].BackColor = Color.Honeydew; //Color.PapayaWhip;
            sheet.ColumnHeader.Columns[columnD[0], columnD[6]].BackColor = Color.Azure; //Color.LightPink;
            sheet.ColumnHeader.Columns[columnE[0], columnE[6]].BackColor = Color.LavenderBlush; //Color.Khaki;

            // 컬럼명 설정            
            sheet.ColumnHeader.Cells.Get(1, column_NO).Text = "번호";
            sheet.ColumnHeader.Cells.Get(1, column_CB).Text = "대분류";
            sheet.ColumnHeader.Cells.Get(1, column_MD).Text = "검체 구분";
            sheet.ColumnHeader.Cells.Get(1, column_NK).Text = "항목명";
            sheet.ColumnHeader.Cells.Get(1, column_NA).Text = "약어";
            sheet.ColumnHeader.Cells.Get(1, column_NT).Text = "등록명";
            sheet.ColumnHeader.Cells.Get(1, column_UN).Text = "단위";
            for (int row = 0; row < column_list.Length; row++)
            {
                //sheet.ColumnHeader.Cells.Get(1, column_list[row][0]).Text = "산술평균";
                //sheet.ColumnHeader.Cells.Get(1, column_list[row][1]).Text = "STD";
                //sheet.ColumnHeader.Cells.Get(1, column_list[row][2]).Text = "기하평균";
                //sheet.ColumnHeader.Cells.Get(1, column_list[row][3]).Text = "Lower";
                //sheet.ColumnHeader.Cells.Get(1, column_list[row][4]).Text = "Upper";
                //sheet.ColumnHeader.Cells.Get(1, column_list[row][5]).Text = "P Value";
                //sheet.ColumnHeader.Cells.Get(1, column_list[row][6]).Text = "95th";

                sheet.ColumnHeader.Cells.Get(1, column_list[row][0]).Text = "산술평균";
                sheet.ColumnHeader.Cells.Get(1, column_list[row][1]).Text = "기하평균";
                sheet.ColumnHeader.Cells.Get(1, column_list[row][2]).Text = "STD";
                sheet.ColumnHeader.Cells.Get(1, column_list[row][3]).Text = "25th";
                sheet.ColumnHeader.Cells.Get(1, column_list[row][4]).Text = "50th";
                sheet.ColumnHeader.Cells.Get(1, column_list[row][5]).Text = "75th";
                sheet.ColumnHeader.Cells.Get(1, column_list[row][6]).Text = "95th";
            }

            // 전체 컬럼 잠금
            sheet.Columns.Get(0, sheet.Columns.Count - 1).Locked = true;

            fn_CheckOption(sheet);

            sheet.Columns.Get(column_NO).Width = 55;
            sheet.Columns.Get(column_CB).Width = 100;
            sheet.Columns.Get(column_MD).Width = 75;
            sheet.Columns.Get(column_NK).Width = 150;
            sheet.Columns.Get(column_NA).Visible = false;
            sheet.Columns.Get(column_NT).Width = 75;
            sheet.Columns.Get(column_UN).Width = 60;

            // 일부 컬럼 왼쪽정렬
            sheet.Columns.Get(column_NK).CellPadding = new CellPadding(5, 0, 5, 0);
            sheet.Columns.Get(column_NK).HorizontalAlignment = CellHorizontalAlignment.General;
            sheet.Columns.Get(column_NT).CellPadding = new CellPadding(5, 0, 5, 0);
            sheet.Columns.Get(column_NT).HorizontalAlignment = CellHorizontalAlignment.General;

            // 툴팁 관련
            sheet.FpSpread.TextTipPolicy = FarPoint.Win.Spread.TextTipPolicy.Floating;
            sheet.FpSpread.TextTipDelay = 100;

            // 컬럼 자동조절
            // new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet);

            //Sheet 컬럼 고정 
            sheet.FrozenColumnCount = columnA[0];

            // 스크롤 생성
            new SpreadHelper.SpreadDesign().SheetVScroll14(sheet);
        }

        private void fn_CheckOption(SheetView sheet)
        {
            CheckBox[] box_list = new CheckBox[] { CK_Total, CK_Infants, CK_Elementary, CK_MiddleHigh, CK_Adult};
            for (int row = 0; row < column_list.Length; row++)
            {
                if (box_list[row].Checked)
                {
                    sheet.Columns.Get(column_list[row][0]).Visible = CK_AVG.Checked;
                    sheet.Columns.Get(column_list[row][1]).Visible = CK_STD.Checked;
                    sheet.Columns.Get(column_list[row][2]).Visible = CK_GEO.Checked;
                    sheet.Columns.Get(column_list[row][3]).Visible = CK_25P.Checked;
                    sheet.Columns.Get(column_list[row][4]).Visible = CK_50P.Checked;
                    sheet.Columns.Get(column_list[row][5]).Visible = CK_75P.Checked;
                    sheet.Columns.Get(column_list[row][6]).Visible = CK_95P.Checked;
                }
                else
                {
                    sheet.Columns.Get(column_list[row][0]).Visible = false;
                    sheet.Columns.Get(column_list[row][1]).Visible = false;
                    sheet.Columns.Get(column_list[row][2]).Visible = false;
                    sheet.Columns.Get(column_list[row][3]).Visible = false;
                    sheet.Columns.Get(column_list[row][4]).Visible = false;
                    sheet.Columns.Get(column_list[row][5]).Visible = false;
                    sheet.Columns.Get(column_list[row][6]).Visible = false;
                }
            }
        }

        private void fn_CalculationFormula()
        {
            SheetView sheet = fpSpread_StatsResult_Sheet1;

            if (sheet.RowCount > 0)
            {
                string sql = " SELECT SI.AGE, ";
                for (int row = 0; row < sheet.RowCount; row++)
                {
                    // 쿼리문 오류 수정
                    string code = sheet.Cells.Get(row, column_NT).Text.Replace("'", "｀");
                    sql += "(SELECT VALUE FROM T_SRVY_DET WHERE MTRL_CODE = '" + code + "' AND FILE_STAGE = SI.FILE_STAGE AND SRVY_ID = SI.SRVY_ID ) AS '" + code + "',";
                }
                sql = sql.Substring(0, sql.Length - 1);
                sql += " FROM T_SRVY_INF SI ";

                DataSet ds = (DataSet)conn.LoadQuery(sql);
                fn_ClassifyByAge(ds); // 연령 별 데이터 입력

                // 엑셀 함수식 계산
                for (int old = 0; old < 5; old++)
                {
                    fn_ExcelFormula(old);
                }
            }
        }

        private void fn_ClassifyByAge(DataSet ds)
        {
            age0 = ds.Tables[0].Clone();
            age1 = ds.Tables[0].Clone();
            age2 = ds.Tables[0].Clone();
            age3 = ds.Tables[0].Clone();
            age4 = ds.Tables[0].Clone();

            for (int row = 0; row < ds.Tables[0].Rows.Count; row++)
            {
                int Age = int.Parse(ds.Tables[0].Rows[row]["AGE"].ToString());
                age0.Rows.Add(ds.Tables[0].Rows[row].ItemArray); //전체 연령

                if (0 <= Age && Age <= 5)   //영유아                
                {
                    age1.Rows.Add(ds.Tables[0].Rows[row].ItemArray);
                }
                else if (5 < Age && Age <= 12)  //초등학생                
                {
                    age2.Rows.Add(ds.Tables[0].Rows[row].ItemArray);
                }
                else if (12 < Age && Age <= 18) //중고등학생                
                {
                    age3.Rows.Add(ds.Tables[0].Rows[row].ItemArray);
                }
                else if (19 <= Age)  //성인                
                {
                    age4.Rows.Add(ds.Tables[0].Rows[row].ItemArray);
                }
            }
        }

        //Excel함수 계산식
        private void fn_ExcelFormula(int Old)
        {
            SheetView sheet = fpSpread_StatsResult_Sheet1;
            DataTable dt_age = null;
            int RowCnt = 0; // 표본수
            int div_geomean = 100; // 기하평균 변수
            string str_group = "";

            int[] columns = new int[7];
            string[] results = new string[7];

            if (Old == 0) { dt_age = age0; columns = columnA; str_group = "전체"; }
            if (Old == 1) { dt_age = age1; columns = columnB; str_group = "영유아"; }
            if (Old == 2) { dt_age = age2; columns = columnC; str_group = "초등학생"; }
            if (Old == 3) { dt_age = age3; columns = columnD; str_group = "중고등학생"; }
            if (Old == 4) { dt_age = age4; columns = columnE; str_group = "성인"; }

            if (dt_age.Rows.Count > 0)
            {
                DevExpressHelper.Loading.Open();
                for (int group = 0; group < m_Group.Length; group++)
                {
                    RowCnt = 0; // 변수 초기화

                    // 임시 SHEET 초기화/작업ROW 설정
                    vSpread_Sheet.Reset();
                    vSpread_Sheet.RowCount = dt_age.Rows.Count;

                    // 로딩창 실행
                    DevExpressHelper.Loading.Text("잠시만 기다려 주세요(" + str_group + ")", "데이터 분석중 입니다...(" + (group + 1) + "/" + m_Group.Length + ")");

                    // 임시 SHEET 데이터 입력
                    for (int row = 0; row < dt_age.Rows.Count; row++)
                    {
                        vSpread_Sheet.Cells.Get(row, 0).Value = null;

                        // 컬럼값이 없으면 통과
                        if (m_Group[group] == "") { continue; }

                        if (dt_age.Rows[row][m_Group[group]].ToString() != "")
                        {
                            vSpread_Sheet.Cells.Get(RowCnt, 0).Value = double.Parse(dt_age.Rows[row][m_Group[group]].ToString());
                            vSpread_Sheet.Cells.Get(RowCnt, 1).Value = Math.Log(double.Parse(dt_age.Rows[row][m_Group[group]].ToString()));
                            RowCnt++;
                        }
                    }

                    // 데이터 없으면 통과
                    if (RowCnt == 0) { continue; }
                    vSpread_Sheet.RowCount = RowCnt;

                    // 임시 SHEET 계산식 적용 1차
                    //vSpread_Sheet.SetFormula(0, 2, string.Format("AVERAGE(A1:A{0})", RowCnt));
                    //vSpread_Sheet.SetFormula(0, 3, string.Format("STDEV(A1:A{0})", RowCnt));
                    //vSpread_Sheet.SetFormula(0, 4, string.Format("GEOMEAN(A1:A{0})", RowCnt));
                    //vSpread_Sheet.SetFormula(0, 5, string.Format("C1-CONFIDENCE(0.05,E1,COUNT(A1:A{0}))", RowCnt));
                    //vSpread_Sheet.SetFormula(0, 6, string.Format("C1+CONFIDENCE(0.05,E1,COUNT(A1:A{0}))", RowCnt));
                    //vSpread_Sheet.SetFormula(0, 7, string.Format("TDIST(C1, {0}, 2)", RowCnt - 1));
                    //vSpread_Sheet.SetFormula(0, 8, string.Format("PERCENTILE(A1:A{0}, 0.95)", RowCnt));

                    //// 임시 SHEET 계산식 적용 2차
                    //vSpread_Sheet.SetFormula(0, 2, string.Format("AVERAGE(A1:A{0})", RowCnt));
                    //vSpread_Sheet.SetFormula(0, 3, string.Format("STDEV(A1:A{0})", RowCnt));
                    //vSpread_Sheet.SetFormula(0, 4, string.Format("GEOMEAN(A1:A{0})", RowCnt));
                    //vSpread_Sheet.SetFormula(0, 5, string.Format("D1-(EXP(AVERAGE(B1:B{0}))-1)/SQRT(COUNT(B1:B{0}))*1.96", RowCnt));
                    //vSpread_Sheet.SetFormula(0, 6, string.Format("D1+(EXP(AVERAGE(B1:B{0}))-1)/SQRT(COUNT(B1:B{0}))*1.96", RowCnt));
                    //vSpread_Sheet.SetFormula(0, 7, string.Format("TDIST(C1, {0}, 2)", RowCnt - 1));
                    //vSpread_Sheet.SetFormula(0, 8, string.Format("PERCENTILE(A1:A{0}, 0.95)", RowCnt));

                    // 임시 SHEET 계산식 적용 3차
                    string str_geomean = "GEOMEAN(";
                    for (int row = 0; row <= RowCnt/div_geomean; row++)
                    {
                        if (row < RowCnt/div_geomean) { str_geomean += string.Format("GEOMEAN(A{0}:A{1}),", ((row*div_geomean)+1), ((row+1)*div_geomean)); }
                        else { str_geomean += string.Format("GEOMEAN(A{0}:A{1}))", ((row*div_geomean)+1), RowCnt); }
                    }
                    vSpread_Sheet.SetFormula(0, 2, string.Format("AVERAGE(A:A)", RowCnt));
                    vSpread_Sheet.SetFormula(0, 3, string.Format(str_geomean));
                    vSpread_Sheet.SetFormula(0, 4, string.Format("STDEV(A:A)", RowCnt));
                    vSpread_Sheet.SetFormula(0, 5, string.Format("PERCENTILE(A:A, 0.25)", RowCnt));
                    vSpread_Sheet.SetFormula(0, 6, string.Format("PERCENTILE(A:A, 0.50)", RowCnt));
                    vSpread_Sheet.SetFormula(0, 7, string.Format("PERCENTILE(A:A, 0.75)", RowCnt));
                    vSpread_Sheet.SetFormula(0, 8, string.Format("PERCENTILE(A:A, 0.95)", RowCnt));

                    // 메인 SHEET 데이터 입력
                    if (RowCnt > 0)
                    {
                        // results 변수에 값 입력
                        try { results[0] = Math.Round(double.Parse(vSpread_Sheet.Cells.Get(0, 2).Text), 3).ToString(); } catch { results[0] = "-"; }
                        try { results[1] = Math.Round(double.Parse(vSpread_Sheet.Cells.Get(0, 3).Text), 3).ToString(); } catch { results[1] = "-"; }
                        try { results[2] = Math.Round(double.Parse(vSpread_Sheet.Cells.Get(0, 4).Text), 3).ToString(); } catch { results[2] = "-"; }
                        try { results[3] = Math.Round(double.Parse(vSpread_Sheet.Cells.Get(0, 5).Text), 3).ToString(); } catch { results[3] = "-"; }
                        try { results[4] = Math.Round(double.Parse(vSpread_Sheet.Cells.Get(0, 6).Text), 3).ToString(); } catch { results[4] = "-"; }
                        try { results[5] = Math.Round(double.Parse(vSpread_Sheet.Cells.Get(0, 7).Text), 3).ToString(); } catch { results[5] = "-"; }
                        try { results[6] = Math.Round(double.Parse(vSpread_Sheet.Cells.Get(0, 8).Text), 3).ToString(); } catch { results[6] = "-"; }

                        // 메인 SHEET 데이터 입력
                        sheet.Cells.Get(group, columns[0]).Text = results[0].ToString();
                        sheet.Cells.Get(group, columns[1]).Text = results[1].ToString();
                        sheet.Cells.Get(group, columns[2]).Text = results[2].ToString();
                        sheet.Cells.Get(group, columns[3]).Text = results[3].ToString();
                        sheet.Cells.Get(group, columns[4]).Text = results[4].ToString();
                        sheet.Cells.Get(group, columns[5]).Text = results[5].ToString();
                        sheet.Cells.Get(group, columns[6]).Text = results[6].ToString();
                    }
                }
                DevExpressHelper.Loading.Close();
            }
        }

        private void Btn_List_Click(object sender, EventArgs e)
        {

        }

        private void Btn_Home_Click(object sender, EventArgs e)
        {
            fm_main.Init();
        }

        private void Btn_Excel_Click(object sender, EventArgs e)
        {
            FpSpread spread = fpSpread_StatsResult;
            SheetView sheet = fpSpread_StatsResult_Sheet1;

            // 엑셀다운로드명 작성
            string file_name = DateTime.Now.ToString("yyyyMMdd") + "_데이터분석결과";

            // 전체 컬럼 출력
            for (int col = 0; col < sheet.Columns.Count; col++)
            {
                sheet.Columns.Get(col).Visible = true;
            }

            // P Value 컬럼 삭제(역순)
            //sheet.Columns.Get(columnE[5]).Remove();
            //sheet.Columns.Get(columnD[5]).Remove();
            //sheet.Columns.Get(columnC[5]).Remove();
            //sheet.Columns.Get(columnB[5]).Remove();
            //sheet.Columns.Get(columnA[5]).Remove();

            // 엑셀저장 실행
            string str_alert = new SpreadHelper.ExportHelper().ExcelSaveDialog(spread, file_name);
            if (string.IsNullOrEmpty(str_alert) == false) { MessageBox.Show("저장되었습니다", "알림"); }

            // SHEET 초기화
            Init_List();
            fn_CalculationFormula();
        }

        private void CheckBox_CheckedChanged(object sender, EventArgs e)
        {
            Init_SheetDesign(fpSpread_StatsResult_Sheet1);
        }

        protected override CreateParams CreateParams { get { CreateParams cp = base.CreateParams; cp.ExStyle |= 0x02000000; return cp; } }  // 탭 부분 깜빡임 제거
    }
}
