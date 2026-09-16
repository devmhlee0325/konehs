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
    public partial class P1_SetOpinion : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        P2_SetOpinion P2_SETOPIN;

        private int column_CK = 0;
        private int column_NO = 1;
        private int column_MC = 2;
        private int column_MD = 3;
        private int column_GA = 4;
        private int column_GB = 5;
        private int column_GC = 6;
        private int column_NK = 7;
        private int column_NE = 8;
        private int column_NT = 9;
        private int column_DF = 10;
        private int column_BT = 11;

        public P1_SetOpinion()
        {
            InitializeComponent();
        }

        private void P1_SetOpinion_Load(object sender, EventArgs e)
        {
            Init_SetControl();
            Init_CodeList();

            // 이벤트 추가
            Btn_RegHazard.Click += new EventHandler(Btn_RegHazard_Click);
            Btn_Search.Click += new EventHandler(Btn_Search_Click);
            textBox_Search.KeyPress += new KeyPressEventHandler(textBox_KeyPress);
            comboBox1.SelectionChangeCommitted += new EventHandler(comboBox_SelectionChangeCommitted);

            // 시트 이벤트
            new SpreadHelper.SpreadEvent(fpSpread_CodeList).Event_CellOnerow(column_CK);
            fpSpread_CodeList.ButtonClicked += new EditorNotifyEventHandler(fpSpread_ButtonClicked);
        }

        private void Init_SetControl(int depth = 0)
        {
            string sql_list = "";
            DataSet ds_list;

            // 구분
            if (depth < 1)
            {
                sql_list = " SELECT MODULE, MTRL_CLS_A, DESC_KOR FROM " + Variable.T_MTRL_INF
                         + " WHERE MODULE = 'MTRL_CLS_A' AND DEL_FLAG = 'N' "
                         + " ORDER BY CAST(SORT_ORDER AS INTEGER)";
                ds_list = (DataSet)conn.LoadQuery(sql_list);
                new WinFormHelper.Control.ComboBoxHelper(comboBox1, ds_list, "MTRL_CLS_A", "DESC_KOR", "전체");
            }
            // 분류
            if (depth < 2)
            {
                sql_list = " SELECT MODULE, MTRL_CLS_B, DESC_KOR FROM " + Variable.T_MTRL_INF
                         + " WHERE MODULE = 'MTRL_CLS_B' AND DEL_FLAG = 'N' "
                         + "  AND MTRL_CLS_A LIKE '%" + comboBox1.SelectedValue + "%' "
                         + " ORDER BY CAST(SORT_ORDER AS INTEGER)";
                ds_list = (DataSet)conn.LoadQuery(sql_list);
                new WinFormHelper.Control.ComboBoxHelper(comboBox2, ds_list, "MTRL_CLS_B", "DESC_KOR", "전체");
            }

            // 시료
            sql_list = " SELECT MODULE, MTRL_MEDIA, DESC_KOR FROM " + Variable.T_MTRL_INF
                     + " WHERE MODULE = 'MTRL_MEDIA' AND DEL_FLAG = 'N' "
                     + " ORDER BY CAST(SORT_ORDER AS INTEGER)";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            new WinFormHelper.Control.ComboBoxHelper(comboBox3, ds_list, "MTRL_MEDIA", "DESC_KOR", "전체");

            // 사용여부
            sql_list = " SELECT MODULE, ATTRIBUTE1, DESC_KOR FROM " + Variable.T_CD_MST
                     + " WHERE MODULE = 'CODE_STATE' AND DEL_FLAG = 'N' "
                     + " ORDER BY CAST(SORT_ORDER AS INTEGER)";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            new WinFormHelper.Control.ComboBoxHelper(comboBox4, ds_list, "ATTRIBUTE1", "ATTRIBUTE1", "전체");
        }

        private void Init_CodeList()
        {
            SheetView sheet = fpSpread_CodeList_Sheet1;
            string sql_list;

            sql_list = " SELECT NULL, NULL, MO.MTRL_CODE, MO.MTRL_MEDIA, "
                     + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CLS_A' AND MTRL_CLS_A = M.MTRL_CLS_A AND DEL_FLAG = 'N') AS MTRL_CLS_A, "
                     + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CLS_B' AND MTRL_CLS_B = M.MTRL_CLS_B AND DEL_FLAG = 'N') AS MTRL_CLS_B, "
                     + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = M.MTRL_MEDIA AND DEL_FLAG = 'N') AS MTRL_MEDIA, "
                     + "  M.DESC_KOR, M.DESC_ENG, M.DESC_SHT, "
                     + "  (CASE WHEN MR.MTRL_CODE IS NULL THEN 'N' ELSE 'Y' END) AS 'STATE_NAME', "
                     + "  NULL "
                     + " FROM " + Variable.T_MTRL_OPIN + " MO "
                     + " INNER JOIN " + Variable.T_MTRL_INF + " M ON MO.MTRL_CODE = M.MTRL_CODE AND MO.MTRL_MEDIA = M.MTRL_MEDIA AND M.DEL_FLAG = 'N' "
                     + " LEFT OUTER JOIN " + Variable.T_MTRL_MSR + " MR ON M.MTRL_CODE = MR.MTRL_CODE AND M.MTRL_MEDIA = MR.MTRL_MEDIA "
                     + " WHERE 1=1 "
                     + "  AND M.MTRL_CLS_A LIKE '%" + comboBox1.SelectedValue + "%' "
                     + "  AND M.MTRL_CLS_B LIKE '%" + comboBox2.SelectedValue + "%' "
                     + "  AND M.MTRL_MEDIA LIKE '%" + comboBox3.SelectedValue + "%' "
                     + "  AND STATE_NAME LIKE '%" + comboBox4.SelectedValue + "%' "
                     + "  AND (M.DESC_KOR LIKE '%" + textBox_Search.Text + "%' OR M.DESC_ENG LIKE '%" + textBox_Search.Text + "%' OR M.DESC_SHT LIKE '%" + textBox_Search.Text + "%')"
                     + " ORDER BY (CASE WHEN M.MTRL_CLS_A = '' THEN 1 ELSE 0 END), "
                     + "  (SELECT CAST(SORT_ORDER AS INTEGER) FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CLS_A' AND MTRL_CLS_A = M.MTRL_CLS_A), M.MTRL_CLS_B, "
                     + "  (SELECT CAST(SORT_ORDER AS INTEGER) FROM " + Variable.T_CD_MST + " WHERE MODULE = 'MODULE' AND CODE = M.MODULE), M.MTRL_CODE, "
                     + "  (SELECT CAST(SORT_ORDER AS INTEGER) FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = M.MTRL_MEDIA) ";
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
            new SpreadHelper.SpreadFunc().AddSheetButton(sheet, column_BT, Properties.Resources.Preview_16x16);

            // 컬럼명 설정
            sheet.ColumnHeader.Cells.Get(0, column_CK).Text = "선택";
            sheet.ColumnHeader.Cells.Get(0, column_NO).Text = "번호";
            sheet.ColumnHeader.Cells.Get(0, column_GA).Text = "구분";
            sheet.ColumnHeader.Cells.Get(0, column_GB).Text = "분류";
            sheet.ColumnHeader.Cells.Get(0, column_GC).Text = "시료구분";
            sheet.ColumnHeader.Cells.Get(0, column_NK).Text = "항목명(국문)";
            sheet.ColumnHeader.Cells.Get(0, column_NE).Text = "항목명(영문)";
            sheet.ColumnHeader.Cells.Get(0, column_NT).Text = "항목명(약어)";
            sheet.ColumnHeader.Cells.Get(0, column_DF).Text = "사용여부";
            sheet.ColumnHeader.Cells.Get(0, column_BT).Text = "수정";

            // 컬럼 너비 설정
            //sheet.Columns.Get(column_CK).Width = 40;
            sheet.Columns.Get(column_CK).Visible = false;
            sheet.Columns.Get(column_MC).Visible = false;
            sheet.Columns.Get(column_MD).Visible = false;
            sheet.Columns.Get(column_DF).Visible = false;
            sheet.Columns.Get(column_NO).Width = 55;
            sheet.Columns.Get(column_BT).Width = 45;

            // 컬럼 너비 설정(비율)
            sheet.Columns.Get(column_GA).Width = 15F;
            sheet.Columns.Get(column_GB).Width = 15F;
            sheet.Columns.Get(column_GC).Width = 7.5F;
            sheet.Columns.Get(column_NK).Width = 20F;
            sheet.Columns.Get(column_NE).Width = 20F;
            sheet.Columns.Get(column_NT).Width = 15;
            //sheet.Columns.Get(column_DF).Width = 7.5F;

            // 컬럼 자동조절 고정컬럼
            sheet.Columns.Get(column_NO).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(column_BT).Tag = Variable.FIX_COLUMN;

            // 컬럼 자동조절
            //new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet, column_NO + 1, column_DF, 100);
            new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet);

            // 스크롤 생성
            new SpreadHelper.SpreadDesign().SheetVScroll14(sheet);

            // 일부 컬럼 왼쪽정렬
            sheet.Columns.Get(column_NK).CellPadding = new CellPadding(5, 0, 5, 0);
            sheet.Columns.Get(column_NE).CellPadding = new CellPadding(5, 0, 5, 0);
            sheet.Columns.Get(column_NK).HorizontalAlignment = CellHorizontalAlignment.General;
            sheet.Columns.Get(column_NE).HorizontalAlignment = CellHorizontalAlignment.General;
        }

        private void Btn_Search_Click(object sender, EventArgs e)
        {
            Init_CodeList();
        }

        private void textBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (Int32)Keys.Enter)
            {
                Btn_Search_Click(sender, e);
            }
        }

        private void Btn_RegHazard_Click(object sender, EventArgs e)
        {
            P2_SETOPIN = new P2_SetOpinion();
            P_SetReport P0 = (P_SetReport)this.Parent.Parent;
            P0.GoPanel(P2_SETOPIN);
        }

        private void fpSpread_ButtonClicked(object sender, EditorNotifyEventArgs e)
        {
            SheetView sheet = fpSpread_CodeList_Sheet1;
            string material_code = sheet.Cells.Get(e.Row, column_MC).Text;
            string media_code = sheet.Cells.Get(e.Row, column_MD).Text;
            P2_SETOPIN = new P2_SetOpinion(material_code, media_code);

            P_SetReport P0 = (P_SetReport)this.Parent.Parent;
            P0.GoPanel(P2_SETOPIN);
        }
        private void comboBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ComboBox box = (ComboBox)sender;
            if (box.SelectedIndex == 0) { return; }

            int depth = 0;
            if (box.Name == comboBox1.Name) { depth = 1; }
            if (box.Name == comboBox2.Name) { depth = 2; }
            Init_SetControl(depth);
        }
    }
}
