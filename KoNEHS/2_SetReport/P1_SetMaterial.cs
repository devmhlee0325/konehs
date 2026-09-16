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
    public partial class P1_SetMaterial : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private int column_CK = 0;
        private int column_NO = 1;
        private int column_GM = 2;
        private int column_GA = 3;
        private int column_GB = 4;
        private int column_MC = 5;
        private int column_MD = 6;
        private int column_NA = 7;
        private int column_NB = 8;
        private int column_NC = 9;
        private int column_NK = 10;
        private int column_NE = 11;
        private int column_NT = 12;
        private int column_DF = 13;
        private int column_BTE = 14;
        private int column_BTD = 15;

        public P1_SetMaterial()
        {
            InitializeComponent();
        }

        private void P1_SetMaterial_Load(object sender, EventArgs e)
        {
            Init_SetControl();
            Init_MaterialList();

            // 이벤트 추가
            Btn_RegHazard.Click += new EventHandler(Btn_RegHazard_Click);
            Btn_Search.Click += new EventHandler(Btn_Search_Click);
            textBox_Search.KeyPress += new KeyPressEventHandler(textBox_Search_KeyPress);
            comboBox1.SelectionChangeCommitted += new EventHandler(comboBox_SelectionChangeCommitted);

            // 시트 이벤트
            new SpreadHelper.SpreadEvent(fpSpread_MaterialList).Event_CellOnerow(column_CK);
            fpSpread_MaterialList.ButtonClicked += new EditorNotifyEventHandler(fpSpread_ButtonClicked);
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

        private void Init_MaterialList()
        {
            SheetView sheet = fpSpread_MaterialList_Sheet1;
            string sql_list;
            
            sql_list = " SELECT NULL, NULL, M.MODULE, M.MTRL_CLS_A, M.MTRL_CLS_B, M.MTRL_CODE, M.MTRL_MEDIA, "
                     + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CLS_A' AND MTRL_CLS_A = M.MTRL_CLS_A),"
                     + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CLS_B' AND MTRL_CLS_B = M.MTRL_CLS_B),"
                     + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = M.MTRL_MEDIA), "
                     + "  DESC_KOR, DESC_ENG, DESC_SHT, "
                     + "  (CASE WHEN M.MTRL_CODE = '' THEN '' WHEN MR.MTRL_CODE IS NULL THEN 'N' ELSE 'Y' END) AS 'STATE_NAME', "
                     + " NULL, NULL "
                     + " FROM " + Variable.T_MTRL_INF + " M "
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
            new SpreadHelper.SpreadFunc().InputRowNumber(sheet, column_NO);
            new SpreadHelper.SpreadFunc().AddSheetButton(sheet, column_BTE, Properties.Resources.Edit_16x16);
            new SpreadHelper.SpreadFunc().AddSheetButton(sheet, column_BTD, Properties.Resources.Trash_16x16);

            // 컬럼명 설정
            sheet.ColumnHeader.Cells.Get(0, column_CK).Text = "선택";
            sheet.ColumnHeader.Cells.Get(0, column_NO).Text = "번호";
            sheet.ColumnHeader.Cells.Get(0, column_NA).Text = "구분";
            sheet.ColumnHeader.Cells.Get(0, column_NB).Text = "분류";
            sheet.ColumnHeader.Cells.Get(0, column_NC).Text = "시료";
            sheet.ColumnHeader.Cells.Get(0, column_NK).Text = "항목명(국문)";
            sheet.ColumnHeader.Cells.Get(0, column_NE).Text = "항목명(영문)";
            sheet.ColumnHeader.Cells.Get(0, column_NT).Text = "항목명(약어)";
            sheet.ColumnHeader.Cells.Get(0, column_DF).Text = "사용여부";
            sheet.ColumnHeader.Cells.Get(0, column_BTE).Text = "수정";
            sheet.ColumnHeader.Cells.Get(0, column_BTD).Text = "삭제";

            // 컬럼 너비 설정
            sheet.Columns.Get(column_CK).Visible = false;
            sheet.Columns.Get(column_GM).Visible = false;
            sheet.Columns.Get(column_GA).Visible = false;
            sheet.Columns.Get(column_GB).Visible = false;
            sheet.Columns.Get(column_MC).Visible = false;
            sheet.Columns.Get(column_MD).Visible = false;
            sheet.Columns.Get(column_DF).Visible = false;
            sheet.Columns.Get(column_NO).Width = 55;
            sheet.Columns.Get(column_BTE).Width = 45;
            sheet.Columns.Get(column_BTD).Width = 45;

            // 컬럼 너비 설정(비율)
            sheet.Columns.Get(column_NA).Width = 15F;
            sheet.Columns.Get(column_NB).Width = 15F;
            sheet.Columns.Get(column_NC).Width = 7.5F;
            sheet.Columns.Get(column_NK).Width = 20F;
            sheet.Columns.Get(column_NE).Width = 20F;
            sheet.Columns.Get(column_NT).Width = 15F;
            //sheet.Columns.Get(column_DF).Width = 7.5F;

            // 컬럼 자동조절 고정컬럼
            sheet.Columns.Get(column_NO).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(column_BTE).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(column_BTD).Tag = Variable.FIX_COLUMN;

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
            Init_MaterialList();
        }

        private void textBox_Search_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (Int32)Keys.Enter)
            {
                Btn_Search_Click(sender, e);
            }
        }

        private void Btn_RegHazard_Click(object sender, EventArgs e)
        {
            // Context Menu
            string[] desc = { "분류", "시료", "물질" };
            EventHandler[] eevent = { ContextMenuItemEvent2, ContextMenuItemEvent3, ContextMenuItemEvent4 };
            new WinFormHelper.Control.ContextMenuHelper().AddMenu(desc, eevent).Show(Btn_RegHazard, new Point(0, 30));
        }

        private void ContextMenuItemEvent1(object sender, EventArgs e) { DialogResult dr = new FS_EditMaterial(Variable.MTRL_GA, true).ShowDialog(); if (dr == DialogResult.Yes) { Init_MaterialList(); } }
        private void ContextMenuItemEvent2(object sender, EventArgs e) { DialogResult dr = new FS_EditMaterial(Variable.MTRL_GB, true).ShowDialog(); if (dr == DialogResult.Yes) { Init_MaterialList(); } }
        private void ContextMenuItemEvent3(object sender, EventArgs e) { DialogResult dr = new FS_EditMaterial(Variable.MTRL_MD, true).ShowDialog(); if (dr == DialogResult.Yes) { Init_MaterialList(); } }
        private void ContextMenuItemEvent4(object sender, EventArgs e) { DialogResult dr = new FS_EditMaterial(Variable.MTRL_CD, true).ShowDialog(); if (dr == DialogResult.Yes) { Init_MaterialList(); } }

        private void fpSpread_ButtonClicked(object sender, EditorNotifyEventArgs e)
        {
            SheetView sheet = fpSpread_MaterialList_Sheet1;
            string module_code = sheet.Cells.Get(e.Row, column_GM).Text;
            
            if (e.Column == column_BTE)
            {
                DialogResult dr = DialogResult.No;

                if (module_code == Variable.MTRL_GA) { dr = new FS_EditMaterial(module_code, false, sheet.Cells.Get(e.Row, column_GA).Text).ShowDialog(); }
                if (module_code == Variable.MTRL_GB) { dr = new FS_EditMaterial(module_code, false, sheet.Cells.Get(e.Row, column_GB).Text).ShowDialog(); }
                if (module_code == Variable.MTRL_MD) { dr = new FS_EditMaterial(module_code, false, sheet.Cells.Get(e.Row, column_MD).Text).ShowDialog(); }
                if (module_code == Variable.MTRL_CD) { dr = new FS_EditMaterial(module_code, false, sheet.Cells.Get(e.Row, column_MC).Text, sheet.Cells.Get(e.Row, column_MD).Text).ShowDialog(); }

                // 초기화
                if (dr == DialogResult.Yes) { Init_MaterialList(); }
            }

            if (e.Column == column_BTD)
            {
                if (module_code == Variable.MTRL_CD)
                {
                    string mtrl_code = sheet.Cells.Get(e.Row, column_MC).Text;
                    string mtrl_media = sheet.Cells.Get(e.Row, column_MD).Text;
                    string mtrl_name = sheet.Cells.Get(e.Row, column_NK).Text + "(" + sheet.Cells.Get(e.Row, column_NC).Text + ")";
                    DialogResult dr = MessageBox.Show(mtrl_name + "과 관련된 모든 정보를 삭제하시겠습니까?", "알림", MessageBoxButtons.YesNo);
                    if (dr == DialogResult.Yes)
                    {
                        conn.SaveQuery("DELETE FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CODE' AND MTRL_CODE = '" + mtrl_code + "' AND MTRL_MEDIA = '" + mtrl_media + "' ");
                        conn.SaveQuery("DELETE FROM " + Variable.T_MTRL_STD + " WHERE MTRL_CODE = '" + mtrl_code + "' AND MTRL_MEDIA = '" + mtrl_media + "' ");
                        conn.SaveQuery("DELETE FROM " + Variable.T_MTRL_OPIN + " WHERE MTRL_CODE = '" + mtrl_code + "' AND MTRL_MEDIA = '" + mtrl_media + "' ");
                        conn.SaveQuery("DELETE FROM " + Variable.T_MTRL_MSR + " WHERE MTRL_CODE = '" + mtrl_code + "' AND MTRL_MEDIA = '" + mtrl_media + "' ");

                        MessageBox.Show("삭제되었습니다", "알림");
                        Init_MaterialList();
                    }
                }
                else { MessageBox.Show("물질만 삭제 가능합니다", "알림"); }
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
