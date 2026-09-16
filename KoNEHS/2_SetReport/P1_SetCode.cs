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
    public partial class P1_SetCode : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private int column_CK = 0;
        private int column_NO = 1;
        private int column_GC = 2;
        private int column_GK = 3;
        private int column_NC = 4;
        private int column_NK = 5;
        private int column_NE = 6;
        private int column_NT = 7;
        private int column_DF = 8;
        private int column_BT = 9;

        public P1_SetCode()
        {
            InitializeComponent();
        }

        private void P1_SetCode_Load(object sender, EventArgs e)
        {
            Init_SetControl();
            Init_CodeList();

            // 이벤트 추가
            Btn_Search.Click += new EventHandler(Btn_Search_Click);
            Btn_RegHazard.Click += new EventHandler(Btn_RegHazard_Click);
            Btn_Excel.Click += new EventHandler(Btn_Excel_Click);
            textBox_Search.KeyPress += new KeyPressEventHandler(textBox_Search_KeyPress);

            // 시트 이벤트
            new SpreadHelper.SpreadEvent(fpSpread_CodeList).Event_CellOnerow(column_CK);
            fpSpread_CodeList.ButtonClicked += new EditorNotifyEventHandler(fpSpread_ButtonClicked);
        }

        private void Init_SetControl()
        {
            string sql_list = "";
            DataSet ds_list;

            // 구분
            sql_list = "SELECT MODULE, CODE, DESC_KOR FROM " + Variable.T_CD_MST + " WHERE MODULE = 'MODULE' AND DEL_FLAG = 'N' ORDER BY CAST(SORT_ORDER AS INTEGER)";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            new WinFormHelper.Control.ComboBoxHelper(comboBox1, ds_list, "CODE", "DESC_KOR", "전체");

            // 사용여부
            sql_list = "SELECT MODULE, ATTRIBUTE1, DESC_KOR FROM " + Variable.T_CD_MST + " WHERE MODULE = 'CODE_STATE' AND DEL_FLAG = 'N' ORDER BY CAST(SORT_ORDER AS INTEGER)";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            new WinFormHelper.Control.ComboBoxHelper(comboBox2, ds_list, "ATTRIBUTE1", "DESC_KOR", "전체");
        }

        private void Init_CodeList()
        {
            SheetView sheet = fpSpread_CodeList_Sheet1;
            string sql_list;

            sql_list = " SELECT NULL, NULL, MD.CODE, MD.DESC_KOR, CM.CODE, CM.DESC_KOR, CM.DESC_ENG, CM.DESC_SHT, "
                     + "  (SELECT ATTRIBUTE1 FROM " + Variable.T_CD_MST + " WHERE MODULE = 'CODE_STATE' AND CODE = CM.DEL_FLAG AND DEL_FLAG = 'N') AS STATE_NAME, NULL "
                     + " FROM " + Variable.T_CD_MST + " CM "
                     + " INNER JOIN " + Variable.T_CD_MST + " MD ON MD.MODULE = 'MODULE' AND CM.MODULE = MD.CODE AND MD.DEL_FLAG = 'N' "
                     + " WHERE 1=1 "
                     + "  AND MD.CODE LIKE '%" + comboBox1.SelectedValue + "%' "
                     + "  AND STATE_NAME LIKE '%" + comboBox2.SelectedValue + "%' "
                     + "  AND (CM.DESC_KOR LIKE '%" + textBox_Search.Text + "%' OR CM.DESC_ENG LIKE '%" + textBox_Search.Text + "%' OR CM.DESC_SHT LIKE '%" + textBox_Search.Text + "%') "
                     + " ORDER BY MD.SORT_ORDER, CM.SORT_ORDER ";
            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);
            sheet.DataSource = ds_list;

            // 시트 디자인
            Init_SheetDesign(sheet);

            // 데이터 건수 체크
            label_CountValue.Text = String.Format("{0:#,###;-0;0}", ds_list.Tables[0].Rows.Count);
        }

        private void Init_SheetDesign(SheetView sheet)
        {
            new SpreadHelper.SpreadDesign(sheet);
            //new SpreadHelper.SpreadFunc().AddCheckBoxColumnHeader(sheet, column_CK, false);
            //new SpreadHelper.SpreadFunc().AddCheckBoxColumn(sheet, column_CK);
            new SpreadHelper.SpreadFunc().InputRowNumber(sheet, column_NO);
            new SpreadHelper.SpreadFunc().AddSheetButton(sheet, column_BT, Properties.Resources.Edit_16x16);

            // 컬럼명 설정
            sheet.ColumnHeader.Cells.Get(0, column_CK).Text = "선택";
            sheet.ColumnHeader.Cells.Get(0, column_NO).Text = "번호";
            sheet.ColumnHeader.Cells.Get(0, column_GK).Text = "구분";
            sheet.ColumnHeader.Cells.Get(0, column_NC).Text = "코드";
            sheet.ColumnHeader.Cells.Get(0, column_NK).Text = "코드명(국문)";
            sheet.ColumnHeader.Cells.Get(0, column_NE).Text = "코드명(영문)";
            sheet.ColumnHeader.Cells.Get(0, column_NT).Text = "코드명(약어)";
            sheet.ColumnHeader.Cells.Get(0, column_DF).Text = "사용여부";
            sheet.ColumnHeader.Cells.Get(0, column_BT).Text = "수정";

            // 컬럼 너비 설정
            //sheet.Columns.Get(column_CK).Width = 40;
            sheet.Columns.Get(column_CK).Visible = false;
            sheet.Columns.Get(column_GC).Visible = false;
            sheet.Columns.Get(column_NO).Width = 55;
            sheet.Columns.Get(column_BT).Width = 45;

            // 컬럼 너비 설정(비율)
            sheet.Columns.Get(column_GK).Width = 20F;
            sheet.Columns.Get(column_NC).Width = 17.5F;
            sheet.Columns.Get(column_NK).Width = 20F;
            sheet.Columns.Get(column_NE).Width = 17.5F;
            sheet.Columns.Get(column_NT).Width = 17.5F;
            sheet.Columns.Get(column_DF).Width = 7.5F;

            // 컬럼 자동조절
            new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet, column_NO + 1, column_DF, 100);

            // 스크롤 생성
            new SpreadHelper.SpreadDesign().SheetVScroll14(sheet);
        }

        private void Btn_Search_Click(object sender, EventArgs e)
        {
            Init_CodeList();
        }

        private void Btn_RegHazard_Click(object sender, EventArgs e)
        {
            DialogResult dr = new FS_EditCode().ShowDialog();
            if (dr == DialogResult.Yes) { Init_CodeList(); }
        }

        private void Btn_Excel_Click(object sender, EventArgs e)
        {
            // 시트 정리
            SheetView sheet = fpSpread_CodeList_Sheet1;
            sheet.Columns.Get(column_GC).Remove();
            sheet.Columns.Get(column_CK).Remove();
            sheet.Columns.Get(column_BT).Remove();

            // 엑셀 다운로드
            string file_name = DateTime.Now.ToString("yyyy.MM.dd") + "_코드조회";
            string str_alert = new SpreadHelper.ExportHelper().ExcelSaveDialog(fpSpread_CodeList, file_name);
            if (string.IsNullOrEmpty(str_alert) == false) { MessageBox.Show("저장되었습니다", "알림"); }

            // 시트 초기화
            Init_CodeList();
        }

        private void textBox_Search_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (Int32)Keys.Enter)
            {
                Btn_Search_Click(sender, e);
            }
        }

        private void fpSpread_ButtonClicked(object sender, EditorNotifyEventArgs e)
        {
            SheetView sheet = fpSpread_CodeList_Sheet1;
            string group = sheet.Cells.Get(e.Row, column_GC).Text;
            string code = sheet.Cells.Get(e.Row, column_NC).Text;

            DialogResult dr = new FS_EditCode(group, code).ShowDialog();
            if (dr == DialogResult.Yes) { Init_CodeList(); }
        }
    }
}
