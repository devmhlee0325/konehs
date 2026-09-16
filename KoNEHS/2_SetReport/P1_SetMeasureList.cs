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


    public partial class P1_SetMeasureList : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private int column_CK = 0;
        private int column_NO = 1;
        private int column_NA = 2;
        private int column_NB = 3;
        private int column_NC = 4;
        private int column_NK = 5;
        private int column_NE = 6;
        private int column_NT = 7;
        private int column_DF = 8;
        public P1_SetMeasureList()
        {
            InitializeComponent();
        }

        private void P1_SetMeasureList_Load(object sender, EventArgs e)
        {
            // 초기화
            Init_SetControl();
            Init_MeasureList();

            // 이벤트 설정
            Btn_Measure.Click += new EventHandler(Btn_Measure_Click);
            Btn_Search.Click += new EventHandler(Btn_Search_Click);
            textBox_Search.KeyPress += new KeyPressEventHandler(textBox_Search_KeyPress);
            comboBox1.SelectionChangeCommitted += new EventHandler(comboBox_SelectionChangeCommitted);

            // 시트 이벤트
            new SpreadHelper.SpreadEvent(fpSpread_MaterialList).Event_CellOnerow(column_CK);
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
        }

        private void Init_MeasureList()
        {
            SheetView sheet = fpSpread_MaterialList_Sheet1;
            string sql_list = "";

            sql_list = " SELECT NULL, NULL, "
                     + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CLS_A' AND MTRL_CLS_A = MR.MTRL_CLS_A),"
                     + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CLS_B' AND MTRL_CLS_B = MR.MTRL_CLS_B),"
                     + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = MR.MTRL_MEDIA), "
                     + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CODE' AND MTRL_CODE = MR.MTRL_CODE) AS DESC_KOR, "
                     + "  (SELECT DESC_ENG FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CODE' AND MTRL_CODE = MR.MTRL_CODE) AS DESC_ENG, "
                     + "  (SELECT DESC_SHT FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CODE' AND MTRL_CODE = MR.MTRL_CODE) AS DESC_SHT, "
                     + "  (CASE WHEN MR.MTRL_CODE IS NULL THEN 'N' ELSE 'Y' END) AS 'STATE_NAME' "
                     + " FROM " + Variable.T_MTRL_MSR + " MR "
                     + " WHERE 1=1 "
                     + "  AND MR.MTRL_CLS_A LIKE '%" + comboBox1.SelectedValue + "%' "
                     + "  AND MR.MTRL_CLS_B LIKE '%" + comboBox2.SelectedValue + "%' "
                     + "  AND MR.MTRL_MEDIA LIKE '%" + comboBox3.SelectedValue + "%' "
                     + $"  AND (DESC_KOR LIKE '%{textBox_Search.Text}%' OR DESC_ENG LIKE '%{textBox_Search.Text}%' OR DESC_SHT LIKE '%{textBox_Search.Text}%')"
                     + " ORDER BY (CASE WHEN MTRL_CLS_A = '' THEN 1 ELSE 0 END), "
                     + "  (SELECT CAST(SORT_ORDER AS INTEGER) FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CLS_A' AND MTRL_CLS_A = MR.MTRL_CLS_A), MR.MTRL_CLS_B, "
                     + "  (SELECT CAST(SORT_ORDER AS INTEGER) FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = MR.MTRL_MEDIA) ";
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
            new SpreadHelper.SpreadFunc().InputRowNumber(sheet, column_NO);

            // 컬럼명 설정
            sheet.ColumnHeader.Cells.Get(0, column_CK).Text = "선택";
            sheet.ColumnHeader.Cells.Get(0, column_NO).Text = "번호";
            sheet.ColumnHeader.Cells.Get(0, column_NA).Text = "구분";
            sheet.ColumnHeader.Cells.Get(0, column_NB).Text = "분류";
            sheet.ColumnHeader.Cells.Get(0, column_NC).Text = "시료구분";
            sheet.ColumnHeader.Cells.Get(0, column_NK).Text = "항목명(국문)";
            sheet.ColumnHeader.Cells.Get(0, column_NE).Text = "항목명(영문)";
            sheet.ColumnHeader.Cells.Get(0, column_NT).Text = "항목명(약어)";
            sheet.ColumnHeader.Cells.Get(0, column_DF).Text = "사용여부";

            // 컬럼 너비 설정
            sheet.Columns.Get(column_CK).Visible = false;
            sheet.Columns.Get(column_DF).Visible = false;
            sheet.Columns.Get(column_NO).Width = 55;

            // 컬럼 너비 설정(비율)
            sheet.Columns.Get(column_NA).Width = 15F;
            sheet.Columns.Get(column_NB).Width = 15F;
            sheet.Columns.Get(column_NC).Width = 7.5F;
            sheet.Columns.Get(column_NK).Width = 20F;
            sheet.Columns.Get(column_NE).Width = 20F;
            sheet.Columns.Get(column_NT).Width = 22.5F;
            //sheet.Columns.Get(column_DF).Width = 7.5F;

            // 컬럼 자동조절 고정컬럼
            sheet.Columns.Get(column_NO).Tag = Variable.FIX_COLUMN;

            // 컬럼 자동조절
            //new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet, column_NO + 1, column_DF, 55);
            new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet);

            // 스크롤 생성
            new SpreadHelper.SpreadDesign().SheetVScroll14(sheet);

            // 일부 컬럼 왼쪽정렬
            sheet.Columns.Get(column_NK).CellPadding = new CellPadding(5, 0, 5, 0);
            sheet.Columns.Get(column_NE).CellPadding = new CellPadding(5, 0, 5, 0);
            sheet.Columns.Get(column_NK).HorizontalAlignment = CellHorizontalAlignment.General;
            sheet.Columns.Get(column_NE).HorizontalAlignment = CellHorizontalAlignment.General;
        }

        private void Btn_Measure_Click(object sender, EventArgs e)
        {
            // 설정 창
            new FS_SetMeasure().ShowDialog();

            // 설정 후 초기화
            Init_MeasureList();
        }

        private void Btn_Search_Click(object sender, EventArgs e)
        {
            Init_MeasureList();
        }

        private void textBox_Search_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (Int32)Keys.Enter)
            {
                Btn_Search_Click(sender, e);
            }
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
