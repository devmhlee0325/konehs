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
using static KoNEHS.FS_DownloadForm;

namespace KoNEHS
{
    public partial class P1_SourceEditor : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private int column_CK = 0;
        private int column_NO = 1;
        private int column_NUM = 2;
        private int column_GC = 3;
        private int column_GN = 4;
        private int column_FN = 5;
        private int column_RN = 6;
        private int column_RD = 7;
        private int column_RM = 8;
        private int column_BTS = 9;
        private int column_BTE = 10;
        private int column_BTD = 11;

        private int columnA_SN = 3;
        private int columnA_NK = 4;
        private int columnA_SD = 5;
        private int columnA_AG = 6;
        private int columnA_SX = 7;
        private int columnA_ZP = 8;
        private int columnA_AD = 9;
        private int columnA_BTE = 10;
        private int columnA_BTD = 11;

        private int columnB_BA = 6;
        private int columnB_BQ = 7;
        private int columnB_UA = 8;
        private int columnB_UQ = 9;
        private int columnB_BTE = 10;
        private int columnB_BTD = 11;

        private string file_stage;
        private string file_no;
        private const int fix_column = 4;

        public P1_SourceEditor()
        {
            InitializeComponent();
        }

        public P1_SourceEditor(string f_stage, string f_no)
        {
            InitializeComponent();
            file_stage = f_stage;
            file_no = f_no;
        }

        private void P1_SourceEditor_Load(object sender, EventArgs e)
        {
            Init_SourceList();

            // 시트 초기화: 조사자 시트 숨김
            if (file_stage == null) { Panel_InvestList.Visible = false; }
            else { Init_InvestList(file_stage); }

            // 이벤트 추가
            Tab_Basic.Click += new EventHandler(Tab_Click);
            Tab_Sample.Click += new EventHandler(Tab_Click);
            Tab_EH.Click += new EventHandler(Tab_Click);
            Tab_CE.Click += new EventHandler(Tab_Click);
            Btn_Update.Click += new EventHandler(Btn_Update_Click);
            Btn_Apply.Click += new EventHandler(Btn_Apply_Click);
            Btn_Excel.Click += new EventHandler(Btn_Excel_Click);
            Btn_Cancel.Click += new EventHandler(Btn_Cancel_Click);

            // 시트 이벤트 추가
            new SpreadHelper.SpreadEvent(fpSpread_SourceList).Event_ButtonOnerow(column_CK, column_BTS);
            new SpreadHelper.SpreadEvent(fpSpread_InvestList, false).Event_CellOnerow(column_CK);
            fpSpread_SourceList.ButtonClicked += new EditorNotifyEventHandler(fpSpread_ButtonClicked);
            fpSpread_InvestList.ButtonClicked += new EditorNotifyEventHandler(fpSpreadB_ButtonClicked);

            // Control 활성/비활성
            Btn_Update.Visible = false;
            Btn_Apply.Visible = false;
            Btn_Cancel.Visible = false;
        }

        private void Init_SourceList()
        {
            SheetView sheet = fpSpread_SourceList_Sheet1;

            string sql_list = "";
            sql_list = " SELECT NULL, NULL, FILE_NO, FILE_STAGE, "
                     + "  (SELECT DESC_KOR FROM " + Variable.T_CD_MST + " WHERE MODULE = 'SRVY_STAGE' AND CODE = FILE_STAGE), "
                     + "  FILE_NAME, REG_NAME, "
                     + "  (CASE WHEN UPD_DATE IS NULL THEN REG_DATE ELSE UPD_DATE END) AS REG_DATE, "
                     + "  REMARKS, NULL, NULL, NULL "
                     + " FROM " + Variable.T_SRVY_FILE + " "
                     + " WHERE DEL_FLAG = 'N' "
                     + " ORDER BY FILE_NO DESC ";
            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);
            sheet.DataSource = ds_list;

            // 시트 디자인
            Init_SheetDesign(sheet);

            // 외부에서 진입시 검색된 ROW 표시
            if (!(file_stage == null))
            {
                int checkrow = -1;
                for (int row = 0; row < sheet.Rows.Count; row++)
                {
                    if (sheet.Cells.Get(row, column_NUM).Text == file_no) { checkrow = row; }
                }
                sheet.Rows.Get(checkrow).BackColor = SpreadHelper.Variable.BACKCOLOR_ROW;
            }
        }

        private void Init_InvestList(string stage = null)
        {
            // 시트 초기화
            fpSpread_InvestList.Sheets.Clear();
            SheetView sheetA = new SheetView();
            SheetView sheetB = new SheetView();
            SheetView sheetC = new SheetView();
            SheetView sheetD = new SheetView();
            fpSpread_InvestList.Sheets.Add(sheetA);
            fpSpread_InvestList.Sheets.Add(sheetB);
            fpSpread_InvestList.Sheets.Add(sheetC);
            fpSpread_InvestList.Sheets.Add(sheetD);

            // 조사자 시트 활성화
            Panel_InvestList.Visible = true;
            
            // 시트내용 초기화
            Init_InvestInfoList(sheetA, sheetB, stage);
            Init_InvestDetailList(sheetC, "EH", stage);
            Init_InvestDetailList(sheetD, "CE", stage);

            // 탭 초기화
            Tab_Click(Tab_Basic, EventArgs.Empty);
        }

        private void Init_InvestInfoList(SheetView sheetA, SheetView sheetB, string stage)
        {
            string sql_list = "";
            DataSet ds_list;

            // 기본정보
            sql_list = " SELECT NULL, NULL, FILE_NO, SRVY_ID, NAME, SRVY_DATE, AGE, GENDER, ZIP, ADDRESS, NULL, NULL "
                     + " FROM " + Variable.T_SRVY_INF + ""
                     + " WHERE FILE_STAGE = '" + stage + "' AND DEL_FLAG = 'N' AND FILE_NO = '" + file_no + "' "
                     + " ORDER BY SORT_ORDER ";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            sheetA.DataSource = ds_list;

            // 시료채취현황
            sql_list = " SELECT NULL, NULL, FILE_NO, SRVY_ID, NAME, SRVY_DATE, UR_AT, UR_QY, BL_AT, BL_QY, NULL, NULL "
                     + " FROM " + Variable.T_SRVY_INF + ""
                     + " WHERE FILE_STAGE = '" + stage + "' AND DEL_FLAG = 'N' AND FILE_NO = '" + file_no + "' "
                     + " ORDER BY SORT_ORDER ";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            sheetB.DataSource = ds_list;

            // 시트 디자인
            Init_SheetDesignA(sheetA);
            Init_SheetDesignB(sheetB);

            // 데이터 건수 체크
            label_CountValue.Text = String.Format("{0:#,###;-0;0}", ds_list.Tables[0].Rows.Count);
        }

        private void Init_InvestDetailList(SheetView sheet, string cls_a_code, string stage, bool edit_flag = false)
        {
            string sql_list = "";
            DataSet ds_list;

            // 환경유해인자/임상결과 물질 조회
            DataSet ds_result = (DataSet)conn.LoadQuery(Models.SQL.SRVY_RESULT(stage, cls_a_code));
            var dr_result = ds_result.Tables[0].Select();

            // 버튼 설정
            DevExpress.XtraEditors.SimpleButton devbtn = cls_a_code == "EH" ? Tab_EH : cls_a_code == "CE" ? Tab_CE : null;
            if (dr_result.Length == 0) { devbtn.Enabled = false; } else { devbtn.Enabled = true; }

            // 결과값 출력
            int colspan = 0;
            sql_list = " SELECT NULL, NULL, SRVY_ID, NAME ";
            for (int row = 0; row < dr_result.Length; row++)
            {
                if (row == colspan)
                {
                    colspan = dr_result[0].Table.Select("GPB_CODE = '" + dr_result[row].ItemArray[1].ToString() + "'").Length;
                    sheet.AddColumnHeaderSpanCell(0, row + fix_column, 1, colspan);
                    sheet.ColumnHeader.Cells.Get(0, row + fix_column).Text = dr_result[row].ItemArray[5].ToString();
                    colspan = colspan + row;
                }
                string mtrl_name = dr_result[row].ItemArray[7].ToString() + "\n(" + dr_result[row].ItemArray[6].ToString() + ")";
                string excel_name = dr_result[row].ItemArray[3].ToString();
                string mtrl_unit = dr_result[row].ItemArray[9].ToString();
                string mtrl_media = dr_result[row].ItemArray[2].ToString();
                string str_value = edit_flag == false ? "significant(VALUE, 3)||' " + mtrl_unit + "'" : "VALUE";
                sql_list += ",(SELECT " + str_value + " FROM " + Variable.T_SRVY_DET + " WHERE FILE_STAGE = S.FILE_STAGE AND SRVY_ID = S.SRVY_ID AND MTRL_CODE = '" + excel_name + "' AND MTRL_MEDIA = '" + mtrl_media + "') AS '" + mtrl_name + "'";
            } 
            sql_list += " FROM " + Variable.T_SRVY_INF + " S "
                      + " WHERE FILE_STAGE = '" + stage + "' AND DEL_FLAG = 'N' AND FILE_NO = '" + file_no + "'"
                      + " ORDER BY SORT_ORDER ";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            sheet.DataSource = ds_list;

            // 예외 처리(값이 없으면 종료)
            if (fix_column > sheet.Columns.Count - 1) { return; }

            // 시트 디자인
            Init_SheetDesignDetail(sheet);

            // Edit 설정
            sheet.Columns.Get(fix_column, sheet.Columns.Count - 1).Locked = !edit_flag;
        }

        private void Init_SheetDesign(SheetView sheet)
        {
            new SpreadHelper.SpreadDesign(sheet);
            //new SpreadHelper.SpreadFunc().AddCheckBoxColumn(sheet, column_CK);
            new SpreadHelper.SpreadFunc().InputRowNumber(sheet, column_NO);
            new SpreadHelper.SpreadFunc().AddSheetButton(sheet, column_BTS, Properties.Resources.Search_16x16);
            new SpreadHelper.SpreadFunc().AddSheetButton(sheet, column_BTE, Properties.Resources.Edit_16x16);
            new SpreadHelper.SpreadFunc().AddSheetButton(sheet, column_BTD, Properties.Resources.Trash_16x16);

            // 컬럼명 설정
            sheet.ColumnHeader.Cells.Get(0, column_NO).Text = "번호";
            sheet.ColumnHeader.Cells.Get(0, column_NUM).Text = "파일번호";
            sheet.ColumnHeader.Cells.Get(0, column_GN).Text = "조사기수";
            sheet.ColumnHeader.Cells.Get(0, column_RD).Text = "파일 등록일";
            sheet.ColumnHeader.Cells.Get(0, column_RN).Text = "등록자";
            sheet.ColumnHeader.Cells.Get(0, column_RM).Text = "추가정보";
            sheet.ColumnHeader.Cells.Get(0, column_BTS).Text = "조회";
            sheet.ColumnHeader.Cells.Get(0, column_BTE).Text = "수정";
            sheet.ColumnHeader.Cells.Get(0, column_BTD).Text = "삭제";

            // 컬럼 너비 설정
            //sheet.Columns.Get(column_CK).Width = 40;
            sheet.Columns.Get(column_CK).Visible = false;
            sheet.Columns.Get(column_NUM).Visible = false;
            sheet.Columns.Get(column_GC).Visible = false;
            sheet.Columns.Get(column_FN).Visible = false;
            sheet.Columns.Get(column_NO).Width = 55;
            sheet.Columns.Get(column_BTS).Width = 45;
            sheet.Columns.Get(column_BTE).Width = 45;
            sheet.Columns.Get(column_BTD).Width = 45;

            // 컬럼 자동조절 고정컬럼
            sheet.Columns.Get(column_NO).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(column_BTS).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(column_BTE).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(column_BTD).Tag = Variable.FIX_COLUMN;

            // 컬럼 자동조절
            //new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet, column_NO + 1, column_RM, 190);
            new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet);

            // 스크롤 생성
            new SpreadHelper.SpreadDesign().SheetVScroll14(sheet);
        }

        private void Init_SheetDesignA(SheetView sheet)
        {
            new SpreadHelper.SpreadDesign(sheet);
            new SpreadHelper.SpreadFunc().InputRowNumber(sheet, column_NO);
            new SpreadHelper.SpreadFunc().AddSheetButton(sheet, columnA_BTE, Properties.Resources.Edit_16x16);
            new SpreadHelper.SpreadFunc().AddSheetButton(sheet, columnA_BTD, Properties.Resources.Trash_16x16);

            // 컬럼명 설정
            sheet.ColumnHeader.Cells.Get(0, column_NO).Text = "번호";
            sheet.ColumnHeader.Cells.Get(0, column_NUM).Text = "파일번호";
            sheet.ColumnHeader.Cells.Get(0, columnA_SN).Text = "등록번호";
            sheet.ColumnHeader.Cells.Get(0, columnA_NK).Text = "성명";
            sheet.ColumnHeader.Cells.Get(0, columnA_SD).Text = "조사일자";            
            sheet.ColumnHeader.Cells.Get(0, columnA_AG).Text = "연령";
            sheet.ColumnHeader.Cells.Get(0, columnA_SX).Text = "성별";
            sheet.ColumnHeader.Cells.Get(0, columnA_ZP).Text = "우편번호";
            sheet.ColumnHeader.Cells.Get(0, columnA_AD).Text = "주소";
            sheet.ColumnHeader.Cells.Get(0, columnA_BTE).Text = "수정";
            sheet.ColumnHeader.Cells.Get(0, columnA_BTD).Text = "삭제";
            
            // 컬럼 너비 설정
            //sheet.Columns.Get(column_CK).Width = 40;
            sheet.Columns.Get(column_CK).Visible = false;
            sheet.Columns.Get(column_NO).Width = 60;
            sheet.Columns.Get(column_NUM).Visible = false;
            sheet.Columns.Get(columnA_SN).Width = 100;
            sheet.Columns.Get(columnA_SD).Width = 100;
            sheet.Columns.Get(columnA_NK).Width = 70;
            sheet.Columns.Get(columnA_ZP).Width = 75;
            sheet.Columns.Get(columnA_BTE).Width = 45;
            sheet.Columns.Get(columnA_BTD).Width = 45; 
            sheet.Columns.Get(columnA_AG).Width = 10; //비율
            sheet.Columns.Get(columnA_SX).Width = 10; //비율            
            sheet.Columns.Get(columnA_AD).Width = 98; //비율

            // 컬럼 자동조절 고정컬럼
            sheet.Columns.Get(column_NO).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(columnA_SN).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(columnA_SD).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(columnA_NK).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(columnA_BTE).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(columnA_BTD).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(columnA_ZP).Tag = Variable.FIX_COLUMN;

            //우측 정렬
            sheet.Columns.Get(columnA_AD).HorizontalAlignment = CellHorizontalAlignment.Left;

            // 컬럼 자동조절
            //new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet, columnA_AG, columnA_AD, 405);
            new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet);

            // 스크롤 생성
            new SpreadHelper.SpreadDesign().SheetVScroll14(sheet);

            // 시트 디자인
            //fpSpread_InvestList.VerticalScrollBarPolicy = ScrollBarPolicy.Always;
        }

        private void Init_SheetDesignB(SheetView sheet)
        {
            new SpreadHelper.SpreadDesign(sheet);
            new SpreadHelper.SpreadFunc().InputRowNumber(sheet, column_NO);
            new SpreadHelper.SpreadFunc().AddSheetButton(sheet, columnB_BTE, Properties.Resources.Edit_16x16);
            new SpreadHelper.SpreadFunc().AddSheetButton(sheet, columnB_BTD, Properties.Resources.Trash_16x16);

            // 컬럼명 설정
            sheet.ColumnHeader.Cells.Get(0, column_NO).Text = "번호";
            sheet.ColumnHeader.Cells.Get(0, column_NUM).Text = "파일번호";
            sheet.ColumnHeader.Cells.Get(0, columnA_SN).Text = "등록번호";
            sheet.ColumnHeader.Cells.Get(0, columnA_SD).Text = "조사일자";
            sheet.ColumnHeader.Cells.Get(0, columnA_NK).Text = "성명";
            sheet.ColumnHeader.Cells.Get(0, columnB_BA).Text = "채뇨여부";
            sheet.ColumnHeader.Cells.Get(0, columnB_BQ).Text = "채뇨량(ml)";
            sheet.ColumnHeader.Cells.Get(0, columnB_UA).Text = "채혈여부";
            sheet.ColumnHeader.Cells.Get(0, columnB_UQ).Text = "채혈량(ml)";
            sheet.ColumnHeader.Cells.Get(0, columnB_BTE).Text = "수정";
            sheet.ColumnHeader.Cells.Get(0, columnB_BTD).Text = "삭제";

            // 컬럼 너비 설정
            //sheet.Columns.Get(column_CK).Width = 40;
            sheet.Columns.Get(column_CK).Visible = false;
            sheet.Columns.Get(column_NO).Width = 60;
            sheet.Columns.Get(column_NUM).Visible = false;
            sheet.Columns.Get(columnA_SN).Width = 100;
            sheet.Columns.Get(columnA_SD).Width = 100;
            sheet.Columns.Get(columnA_NK).Width = 100;
            sheet.Columns.Get(columnB_BTE).Width = 45;
            sheet.Columns.Get(columnB_BTD).Width = 45;
            sheet.Columns.Get(columnB_BA).Width = 25; //비율
            sheet.Columns.Get(columnB_BQ).Width = 25; //비율
            sheet.Columns.Get(columnB_UA).Width = 25; //비율
            sheet.Columns.Get(columnB_UQ).Width = 25; //비율

            // 컬럼 자동조절 고정컬럼
            sheet.Columns.Get(column_NO).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(columnA_SN).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(columnA_SD).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(columnA_NK).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(columnB_BTE).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(columnB_BTD).Tag = Variable.FIX_COLUMN;

            // 컬럼 자동조절
            //new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet, columnB_BA, columnB_UQ, 405);
            new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet);

            // 스크롤 생성
            new SpreadHelper.SpreadDesign().SheetVScroll14(sheet);

            // 시트 디자인
            //fpSpread_InvestList.VerticalScrollBarPolicy = ScrollBarPolicy.Always;
        }

        private void Init_SheetDesignDetail(SheetView sheet) 
        {
            new SpreadHelper.SpreadDesign(sheet, true);
            new SpreadHelper.SpreadFunc().InputRowNumber(sheet, column_NO);

            // 컬럼해더 설정
            sheet.ColumnHeader.RowCount = 2;
            sheet.ColumnHeader.Rows.Get(0).Height = 23F;
            sheet.ColumnHeader.Rows.Get(1).Height = 32F;
            sheet.AddColumnHeaderSpanCell(0, 1, 2, 1);
            sheet.AddColumnHeaderSpanCell(0, 2, 2, 1);
            sheet.AddColumnHeaderSpanCell(0, 3, 2, 1);

            // 컬럼명 설정
            sheet.ColumnHeader.Cells.Get(0, column_NO).Text = "번호";
            //sheet.ColumnHeader.Cells.Get(0, column_NUM).Text = "파일번호";
            sheet.ColumnHeader.Cells.Get(0, columnA_SN-1).Text = "등록번호";
            sheet.ColumnHeader.Cells.Get(0, columnA_NK-1).Text = "성명";

            // 컬럼 너비 설정
            sheet.Columns.Get(0, fix_column-1).Locked = true;
            sheet.Columns.Get(column_CK).Visible = false;
            sheet.Columns.Get(column_NO).Width = 60;
            //sheet.Columns.Get(column_NUM).Visible = false;
            sheet.Columns.Get(columnA_SN-1).Width = 100;
            sheet.Columns.Get(columnA_NK-1).Width = 100;
            sheet.Columns.Get(fix_column, sheet.Columns.Count - 1).Width = 150;
            sheet.Columns.Get(column_NO, sheet.Columns.Count - 1).HorizontalAlignment = CellHorizontalAlignment.Center;

            // 컬럼 자동조절 고정컬럼
            sheet.Columns.Get(0, sheet.Columns.Count - 1).Tag = Variable.FIX_COLUMN;

            // 스크롤 생성
            new SpreadHelper.SpreadDesign().SheetVScroll14(sheet);

            // 시트 디자인
            fpSpread_InvestList.VerticalScrollBarPolicy = ScrollBarPolicy.Always;
        }

        private void fn_TabDecor(DevExpress.XtraEditors.SimpleButton button, bool flag)
        {
            if (flag)
            {
                button.Appearance.BackColor = Color.FromArgb(55, 105, 135);
                button.Appearance.BackColor2 = Color.FromArgb(55, 70, 80);
                button.Appearance.ForeColor = Color.WhiteSmoke;
            }
            else
            {
                button.Appearance.BackColor = Color.White;
                button.Appearance.BackColor2 = Color.FromArgb(228, 232, 234);
                button.Appearance.ForeColor = Color.Black;
            }
        }

        private void fn_EditSheet(SheetView sheet, string cls_a, bool edit_flag)
        {
            // 해당 SHEET 수정모드 전환
            Init_InvestDetailList(sheet, cls_a, file_stage, edit_flag);
        }

        private void Btn_Search_Click(object sender, EventArgs e)
        {
            int check_cnt = new SpreadHelper.SpreadInfo().CheckCount(fpSpread_SourceList_Sheet1, column_CK);

            if (check_cnt == 1) { Init_InvestList(); }
            else if (check_cnt < 1) { MessageBox.Show("자료원을 선택하세요", "알림"); }
            else { MessageBox.Show("자료원을 하나만 선택하세요", "알림"); }
        }

        private void Tab_Click(object sender, EventArgs e)
        {
            FpSpread spread = fpSpread_InvestList;
            DevExpress.XtraEditors.SimpleButton button = (DevExpress.XtraEditors.SimpleButton)sender;

            fn_TabDecor(Tab_Basic, false);
            fn_TabDecor(Tab_Sample, false);
            fn_TabDecor(Tab_EH, false);
            fn_TabDecor(Tab_CE, false);

            if (button.Name.Equals(Tab_Basic.Name)) { spread.ActiveSheetIndex = 0; fn_TabDecor(Tab_Basic, true); Btn_Update.Visible = false; Btn_Apply.Visible = false; Btn_Cancel.Visible = false; Btn_Excel.Visible = true; }
            if (button.Name.Equals(Tab_Sample.Name)) { spread.ActiveSheetIndex = 1; fn_TabDecor(Tab_Sample, true); Btn_Update.Visible = false; Btn_Apply.Visible = false; Btn_Cancel.Visible = false; Btn_Excel.Visible = true; }
            if (button.Name.Equals(Tab_EH.Name)) { spread.ActiveSheetIndex = 2; fn_TabDecor(Tab_EH, true); Btn_Update.Visible = true; Btn_Apply.Visible = false; Btn_Cancel.Visible = false; Btn_Excel.Visible = true; fn_EditSheet(spread.ActiveSheet, "EH", false); }
            if (button.Name.Equals(Tab_CE.Name)) { spread.ActiveSheetIndex = 3; fn_TabDecor(Tab_CE, true); Btn_Update.Visible = true; Btn_Apply.Visible = false; Btn_Cancel.Visible = false; Btn_Excel.Visible = true; fn_EditSheet(spread.ActiveSheet, "CE", false); }
            
        }

        private void Btn_Update_Click(object sender, EventArgs e)
        {
            SheetView sheet = fpSpread_InvestList.ActiveSheet;
            string cls_a = null;

            if (sheet.SheetName == fpSpread_InvestList_Sheet3.SheetName) { cls_a = "EH"; }
            if (sheet.SheetName == fpSpread_InvestList_Sheet4.SheetName) { cls_a = "CE"; }
            
            // 버튼 활성화
            //Btn_Update.Visible = false;
            updateState = 0x01;
            UpdateStateChange(updateState);

            fn_EditSheet(sheet, cls_a, true);
        }

        byte updateState = 0x00;
        private void UpdateStateChange(byte state)
        {
            if (state == 0x00)
            {
                Btn_Apply.Visible = false;
                Btn_Cancel.Visible = false;
                Btn_Update.Visible = true;
                Btn_Excel.Visible = true;
            }
            else if (state == 0x01)
            {
                Btn_Apply.Visible = true;
                Btn_Cancel.Visible = true;
                Btn_Update.Visible = false;
                Btn_Excel.Visible = false;
            }
        }

        private void Btn_Apply_Click(object sender, EventArgs e)
        {
            SheetView sheet = fpSpread_InvestList.ActiveSheet;
            string sql_save = "", sql_default = "";
            int sql_number = 0;
            string cls_a = null;

            if (sheet.SheetName == fpSpread_InvestList_Sheet3.SheetName) { cls_a = "EH"; }
            if (sheet.SheetName == fpSpread_InvestList_Sheet4.SheetName) { cls_a = "CE"; }

            // 저장 알고리즘 적용
            DataSet ds_res = (DataSet)conn.LoadQuery(Models.SQL.SRVY_RESULT(file_stage, cls_a));
            var dr_res = ds_res.Tables[0].Select();

            string sql_det = "SELECT FILE_NO, FILE_STAGE, SRVY_ID, MTRL_CODE, VALUE, REMARKS, SORT_ORDER, DEL_FLAG, REG_DATE, MTRL_MEDIA FROM " + Variable.T_SRVY_DET + " WHERE FILE_STAGE = '" + file_stage + "'";
            DataSet ds_det = (DataSet)conn.LoadQuery(sql_det);

            DevExpressHelper.Loading.Open();
            sql_default = "INSERT OR REPLACE INTO " + Variable.T_SRVY_DET + " VALUES ";
            sql_save += sql_default;
            for (int row = 0; row < sheet.Rows.Count; row++)
            {
                //string srvy_id = sheet.Cells.Get(row, column_GC).Text;
                string srvy_id = sheet.Cells.Get(row, 2).Text;
                for (int col = fix_column; col < sheet.Columns.Count; col++)
                {
                    var dr_det = ds_det.Tables[0].Select("SRVY_ID = '" + srvy_id + "' AND MTRL_CODE = '" + dr_res[col - fix_column].ItemArray[10].ToString() + "' AND MTRL_MEDIA = '" + dr_res[col - fix_column].ItemArray[11].ToString() + "'");
                    sql_save += "('" + dr_det[0].ItemArray[0].ToString() + "', "
                              + " '" + dr_det[0].ItemArray[1].ToString() + "', "
                              + " '" + dr_det[0].ItemArray[2].ToString() + "', "
                              + " '" + dr_det[0].ItemArray[3].ToString() + "', "
                              + " '" + sheet.Cells.Get(row, col).Text + "', "
                              + " '" + dr_det[0].ItemArray[5].ToString() + "', "
                              + " '" + dr_det[0].ItemArray[6].ToString() + "', "
                              + " '" + dr_det[0].ItemArray[7].ToString() + "', "
                              + " '" + dr_det[0].ItemArray[8].ToString() + "', "
                              + " STRFTIME('%Y-%m-%d', 'NOW', 'LOCALTIME'), "
                              + " '" + dr_det[0].ItemArray[9].ToString() + "'),";
                    sql_number++;

                    // 분할저장
                    sql_save = new SQLiteHelper.SQLQueryDivide().Save(sql_save, sql_default, row, sheet.Rows.Count, 2000);
                    if (sql_save.Equals(sql_default)) { sql_number = 0; }
                }
            }
            sql_save = sql_save.Substring(0, sql_save.Length - 1);
            if (sql_number > 0) { conn.SaveQuery(sql_save); }
            DevExpressHelper.Loading.Close();

            MessageBox.Show("저장되었습니다", "알림");

            // 버튼 활성화
            //Btn_Update.Visible = true;
            updateState = 0x00;
            UpdateStateChange(updateState);

            fn_EditSheet(sheet, cls_a, false);
        }

        private void Btn_Excel_Click(object sender, EventArgs e)
        {
            string sql_list = "";
            DataSet ds_list, ds_mtrl, ds_xlsx;

            // 물질목록 확인
            sql_list = " SELECT SD.MTRL_CODE FROM " + Variable.T_SRVY_DET + " SD "
                     + " LEFT OUTER JOIN " + Variable.T_MTRL_INF + " M ON M.MODULE = 'MTRL_CODE' AND SD.MTRL_CODE = M.MTRL_CODE "
                     + " WHERE SD.FILE_STAGE = '" + file_stage + "' "
                     + " GROUP BY SD.MTRL_CODE "
                     + " ORDER BY (CASE WHEN M.MTRL_CLS_A = '' OR M.MTRL_CLS_A IS NULL THEN 1 ELSE 0 END), "
                     + "  (SELECT CAST(SORT_ORDER AS INTEGER) FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CLS_A' AND MTRL_CLS_A = M.MTRL_CLS_A), M.MTRL_CLS_B, "
                     + "  (SELECT CAST(SORT_ORDER AS INTEGER) FROM " + Variable.T_CD_MST + " WHERE MODULE = 'MODULE' AND CODE = M.MODULE), M.MTRL_CODE, "
                     + "  (SELECT CAST(SORT_ORDER AS INTEGER) FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = M.MTRL_MEDIA) ";
            ds_mtrl = (DataSet)conn.LoadQuery(sql_list);

            // 엑셀 데이터 추출
            sql_list = " SELECT AREA AS '지역코드', SRVY_ID AS 'ID', SRVY_DATE AS '조사날짜', "
                     + "  NAME AS '이름', AGE AS '나이', "
                     + "  COALESCE(NULLIF(UR_CODE, ''), CASE "
                     + "    WHEN AGE <> '' AND AGE NOT GLOB '*[^0-9]*' AND CAST(AGE AS INTEGER) >= 0 AND CAST(AGE AS INTEGER) <= 5 THEN 'S06' "
                     + "    WHEN AGE <> '' AND AGE NOT GLOB '*[^0-9]*' AND CAST(AGE AS INTEGER) >= 6 AND CAST(AGE AS INTEGER) <= 12 THEN 'S03' "
                     + "    WHEN AGE <> '' AND AGE NOT GLOB '*[^0-9]*' AND CAST(AGE AS INTEGER) >= 13 AND CAST(AGE AS INTEGER) <= 18 THEN 'S04' "
                     + "    WHEN AGE <> '' AND AGE NOT GLOB '*[^0-9]*' AND CAST(AGE AS INTEGER) >= 19 THEN 'S05' "
                     + "    ELSE 'S00' END) AS '대상자구분', "
                     + "  GENDER AS '성별', ZIP AS '우편번호', ADDRESS AS '주소', " 
                     + "  UR_AT AS '채뇨여부', UR_QY AS '채뇨량(ml)', BL_AT AS '채혈여부', BL_QY AS '채혈량(ml)' ";
            for (int row = 0; row < ds_mtrl.Tables[0].Rows.Count; row++)
            {
                string mtrl_code = ds_mtrl.Tables[0].Rows[row]["MTRL_CODE"].ToString();
                sql_list += ",(SELECT VALUE FROM " + Variable.T_SRVY_DET + " WHERE FILE_STAGE = S.FILE_STAGE AND SRVY_ID = S.SRVY_ID AND MTRL_CODE = '" + mtrl_code + "') AS '" + mtrl_code + "'";
            }
            sql_list += " FROM " + Variable.T_SRVY_INF + " S WHERE S.FILE_STAGE = '" + file_stage + "' AND FILE_NO = '" + file_no + "' ";
            ds_xlsx = (DataSet)conn.LoadQuery(sql_list);


            //Column Header Format Load
            List<ExcelFormat> list = new List<ExcelFormat>();

            sql_list = " SELECT CODE, DESC_KOR, DESC_KOR FROM " + Variable.T_CD_MST
                     + " WHERE MODULE = 'SRVY_EXCEL_NAME' AND DEL_FLAG = 'N' "
                     + " ORDER BY CAST(SORT_ORDER AS INTEGER)";
            var defaultHeader = (DataTable)conn.LoadQueryTable(sql_list);

            foreach(DataRow row in defaultHeader.Rows)
            {
                ExcelFormat format = new ExcelFormat
                {
                    Code = row.ItemArray[0].ToString(),
                    Summary = row.ItemArray[1].ToString(),
                    Name = row.ItemArray[2].ToString()
                };

                list.Add(format);
            }

            sql_list = " SELECT M.MTRL_MEDIA || '_' || SD.MTRL_CODE AS COL01,  M.MTRL_MEDIA || '_' || M.DESC_SHT AS COL02, '(' || M2.DESC_KOR || ') ' || M.DESC_KOR AS COL03 "
                     + " FROM T_SRVY_DET SD  "
                     + " LEFT OUTER JOIN T_MTRL_MST M ON M.MODULE = 'MTRL_CODE' AND SD.MTRL_CODE = M.MTRL_CODE  "
                     + " LEFT OUTER JOIN T_MTRL_MST M2 ON M2.MODULE = 'MTRL_MEDIA' AND M.MTRL_MEDIA = M2.MTRL_MEDIA  "
                     + $" WHERE SD.FILE_STAGE = '{file_stage}'  AND SD.FILE_NO = '{file_no}'  "
                     + " GROUP BY SD.MTRL_CODE   "
                     + " ORDER BY "
                     + " (CASE WHEN M.MTRL_CLS_A = '' OR M.MTRL_CLS_A IS NULL THEN 1 ELSE 0 END),  "
                     + " (SELECT CAST(SORT_ORDER AS INTEGER) FROM T_MTRL_MST WHERE MODULE = 'MTRL_CLS_A' AND MTRL_CLS_A = M.MTRL_CLS_A),  "
                     + "  M.MTRL_CLS_B, "
                     + " (SELECT CAST(SORT_ORDER AS INTEGER) FROM Z_CODE_MST WHERE MODULE = 'MODULE' AND CODE = M.MODULE), M.MTRL_CODE, "
                     + " (SELECT CAST(SORT_ORDER AS INTEGER) FROM T_MTRL_MST WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = M.MTRL_MEDIA) ";
            var headerFormat = (DataTable)conn.LoadQueryTable(sql_list);

            foreach (DataRow row in headerFormat.Rows)
            {
                ExcelFormat format = new ExcelFormat
                {
                    Code = row.ItemArray[0].ToString(),
                    Summary = row.ItemArray[1].ToString(),
                    Name = row.ItemArray[2].ToString()
                };

                list.Add(format);
            }

            DataTable excelDataTable = new DataTable();

            foreach (var formatItem in list)
                excelDataTable.Columns.Add(formatItem.Code, typeof(string));


            if (list.Count > 0)
            {
                DataRow summaryRow = excelDataTable.NewRow();
                foreach (var formatItem in list)
                    summaryRow[formatItem.Code] = formatItem.Summary;

                excelDataTable.Rows.Add(summaryRow);

                DataRow nameRow = excelDataTable.NewRow();
                foreach (var formatItem in list)
                    nameRow[formatItem.Code] = formatItem.Name;

                excelDataTable.Rows.Add(nameRow);
            }


            // 외부 루프: DataRow를 for 문으로 반복
            for (int i = 0; i < ds_xlsx.Tables[0].Rows.Count; i++)
            {
                DataRow row = ds_xlsx.Tables[0].Rows[i]; // 인덱스로 현재 DataRow 가져오기

                DataRow newRow = excelDataTable.NewRow(); // excelDataTable에 속할 새로운 DataRow 생성

                // 내부 루프: DataColumn을 for 문으로 반복 (인덱스 사용)

                // 복사할 컬럼 수를 결정합니다. 원본과 대상 중 더 작은 컬럼 수를 사용합니다.
                // 이렇게 해야 인덱스 범위를 벗어나는 오류를 방지할 수 있습니다.
                int columnsToCopy = Math.Min(ds_xlsx.Tables[0].Columns.Count, excelDataTable.Columns.Count);

                for (int j = 0; j < columnsToCopy; j++)
                {
                    // j 인덱스를 사용하여 원본 row의 값에 접근하고,
                    // j 인덱스를 사용하여 새로운 newRow에 값을 설정합니다.
                    newRow[j] = row[j];
                }

                // 데이터를 모두 복사한 새로운 행을 excelDataTable에 추가합니다.
                excelDataTable.Rows.Add(newRow);
            }


            // 스프레드 생성
            FpSpread xlsx = new FpSpread();
            SheetView sheetview = new SheetView();
            xlsx.Sheets.Add(sheetview);
            xlsx.DataSource = excelDataTable;

            // 엑셀 출력
            sql_list = "SELECT FILE_NAME FROM " + Variable.T_SRVY_FILE + " WHERE FILE_STAGE = '" + file_stage + "' AND FILE_NO = '" + file_no + "' ";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            string file_name = ds_list.Tables[0].Rows[0]["FILE_NAME"].ToString();
            string str_alert = new SpreadHelper.ExportHelper().ExcelSaveDialog(xlsx, file_name);
            if (string.IsNullOrEmpty(str_alert) == false) { MessageBox.Show("저장되었습니다", "알림"); }
        }

        private void Btn_Cancel_Click(object sender, EventArgs e)
        {
            FpSpread spread = fpSpread_InvestList;

            if (spread.ActiveSheetIndex == 2) { fn_EditSheet(spread.ActiveSheet, "EH", false); UpdateStateChange(0x00); }
            if (spread.ActiveSheetIndex == 3) { fn_EditSheet(spread.ActiveSheet, "CE", false); UpdateStateChange(0x00); }
        }

        private void fpSpread_ButtonClicked(object sender, EditorNotifyEventArgs e)
        {
            SheetView sheet = fpSpread_SourceList_Sheet1;

            if (e.Column == column_BTS)
            {
                file_stage = sheet.Cells.Get(e.Row, column_GC).Text;
                file_no = sheet.Cells.Get(e.Row, column_NUM).Text;
                Init_InvestList(file_stage);
            }
            if (e.Column == column_BTE)
            {
                file_stage = sheet.Cells.Get(e.Row, column_GC).Text;
                file_no = sheet.Cells.Get(e.Row, column_NUM).Text;
                DialogResult dr = new FS_EditSurveyFile(file_stage, file_no).ShowDialog();
                if (dr == DialogResult.Yes)
                {
                    MessageBox.Show("수정이 완료되었습니다", "알림");
                    Init_SourceList();
                }
            }
            if (e.Column == column_BTD)
            {
                file_no = sheet.Cells.Get(e.Row, column_NUM).Text;
                file_stage = sheet.Cells.Get(e.Row, column_GC).Text;
                DialogResult dr = MessageBox.Show("정말로 삭제하시겠습니까?", "알림", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    string sql_delete = "";
                    sql_delete = "DELETE FROM " + Variable.T_SRVY_DET + " WHERE FILE_STAGE = '" + file_stage + "' AND FILE_NO = '" + file_no + "';"
                               + "DELETE FROM " + Variable.T_SRVY_INF + " WHERE FILE_STAGE = '" + file_stage + "' AND FILE_NO = '" + file_no + "';"
                               + "DELETE FROM " + Variable.T_SRVY_FILE + " WHERE FILE_STAGE = '" + file_stage + "' AND FILE_NO = '" + file_no + "';";
                    conn.SaveQuery(sql_delete);

                    MessageBox.Show("자료원이 삭제되었습니다", "알림");
                    Init_SourceList();
                    Init_InvestList();
                }
            }
        }

        private void fpSpreadB_ButtonClicked(object sender, EditorNotifyEventArgs e)
        {
            SheetView sheet = fpSpread_InvestList.ActiveSheet;
            string survey_id = sheet.Cells.Get(e.Row, columnA_SN).Text;

            if (e.Column == columnB_BTE && sheet.SheetName == fpSpread_InvestList_Sheet1.SheetName)
            {
                DialogResult dr = new FS_EditSurveyUser(file_stage, survey_id, file_no).ShowDialog();
                if (dr == DialogResult.Yes) { Init_InvestList(file_stage); }
            }
            if (e.Column == columnB_BTE && sheet.SheetName == fpSpread_InvestList_Sheet2.SheetName)
            {
                DialogResult dr = new FS_EditSurveySample(file_stage, survey_id, file_no).ShowDialog();
                if (dr == DialogResult.Yes) { Init_InvestList(file_stage); }
            }

            if (e.Column == columnB_BTD)
            {
                string srvy_id = sheet.Cells.Get(e.Row, column_GC).Text;
                DialogResult dr = MessageBox.Show(srvy_id + " 정보를 삭제하시겠습니까?", "알림", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    conn.SaveQuery("DELETE FROM " + Variable.T_SRVY_INF + " WHERE FILE_STAGE = '" + file_stage + "' AND SRVY_ID = '" + srvy_id + "' AND FILE_NO = '" + file_no + "'");
                    conn.SaveQuery("DELETE FROM " + Variable.T_SRVY_DET + " WHERE FILE_STAGE = '" + file_stage + "' AND SRVY_ID = '" + srvy_id + "' AND FILE_NO = '" + file_no + "'");

                    MessageBox.Show("삭제되었습니다", "알림");
                    Init_InvestList(file_stage);
                }
            }
        }
    }
}
