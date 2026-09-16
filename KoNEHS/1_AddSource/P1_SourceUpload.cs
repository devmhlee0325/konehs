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
using Excel = Microsoft.Office.Interop.Excel;
using System.Data.OleDb;

namespace KoNEHS
{
    public partial class P1_SourceUpload : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private int column_CK = 0;
        private int column_NO = 1;
        private int column_NUM = 2;
        private int column_FG = 3;
        private int column_FN = 4;
        private int column_RN = 5;
        private int column_RD = 6;
        private int column_RM = 7;
        private int column_BT = 8;

        private string FILE_NO = "";

        public P1_SourceUpload()
        {
            InitializeComponent();
        }

        private void P1_SourceUpload_Load(object sender, EventArgs e)
        {
            Init_SetControl();
            Init_SourceList();

            // 이벤트 추가
            Btn_Stage.Click += new EventHandler(Btn_Stage_Click);
            Btn_Form.Click += new EventHandler(Btn_Form_Click);
            Btn_LoadFile.Click += new EventHandler(Btn_LoadFile_Click);
            Btn_Search.Click += new EventHandler(Btn_Search_Click);
            textBox_UserName.KeyPress += new KeyPressEventHandler(textBox_KeyPress);

            // 시트 이벤트
            new SpreadHelper.SpreadEvent(fpSpread_SourceList).Event_CellOnerow(column_CK);
            fpSpread_SourceList.ButtonClicked += new EditorNotifyEventHandler(this.fpSpread_ButtonClicked);
        }

        private void Init_SetControl()
        {
            string sql_list;
            DataSet ds_list;

            // ComboBox 설정: 조사 기수
            sql_list = " SELECT MODULE, CODE, DESC_KOR, DESC_ENG, DESC_SHT "
                     + " FROM " + Variable.T_CD_MST + ""
                     + " WHERE MODULE = 'SRVY_STAGE' AND DEL_FLAG = 'N' "
                     + " ORDER BY CAST(SORT_ORDER AS INTEGER) ";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            new WinFormHelper.Control.ComboBoxHelper(comboBox_SG, ds_list, "CODE", "DESC_KOR", "전체");
        }

        private void Init_SourceList()
        {
            SheetView sheet = fpSpread_SourceList_Sheet1;
            string sql_list = "";

            sql_list = " SELECT NULL, NULL, FILE_NO, FILE_STAGE, "
                     + "  (SELECT DESC_KOR FROM " + Variable.T_CD_MST + " WHERE MODULE = 'SRVY_STAGE' AND CODE = FILE_STAGE), "
                     + "  REG_NAME, "
                     + "  (CASE WHEN UPD_DATE IS NULL THEN REG_DATE ELSE UPD_DATE END) AS REG_DATE, "
                     + "  REMARKS, NULL "
                     + " FROM " + Variable.T_SRVY_FILE + " "
                     + " WHERE FILE_STAGE LIKE '%" + comboBox_SG.SelectedValue + "%' AND REG_NAME LIKE '%" + textBox_UserName.Text + "%' "
                     + "  AND DEL_FLAG = 'N' "
                     + " ORDER BY FILE_NO DESC ";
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
            //new SpreadHelper.SpreadFunc().AddCheckBoxColumn(sheet, column_CK);
            new SpreadHelper.SpreadFunc().InputRowNumber(sheet, column_NO);
            new SpreadHelper.SpreadFunc().AddSheetButton(sheet, column_BT, Properties.Resources.Search_16x16);

            // 컬럼명 설정
            sheet.ColumnHeader.Cells.Get(0, column_CK).Text = "선택";
            sheet.ColumnHeader.Cells.Get(0, column_NO).Text = "번호";
            sheet.ColumnHeader.Cells.Get(0, column_NUM).Text = "파일번호";
            sheet.ColumnHeader.Cells.Get(0, column_FN).Text = "조사 기수";
            sheet.ColumnHeader.Cells.Get(0, column_RN).Text = "등록자";
            sheet.ColumnHeader.Cells.Get(0, column_RD).Text = "파일등록일";
            sheet.ColumnHeader.Cells.Get(0, column_RM).Text = "추가정보";
            sheet.ColumnHeader.Cells.Get(0, column_BT).Text = "조회";

            // 컬럼 너비 설정
            //sheet.Columns.Get(column_CK).Width = 40;
            sheet.Columns.Get(column_CK).Visible = false;
            sheet.Columns.Get(column_FG).Visible = false;
            sheet.Columns.Get(column_NUM).Visible = false;
            sheet.Columns.Get(column_NO).Width = 55;
            sheet.Columns.Get(column_FN).Width = 100;
            sheet.Columns.Get(column_RN).Width = 100;
            sheet.Columns.Get(column_RD).Width = 50;
            sheet.Columns.Get(column_RM).Width = 100;
            sheet.Columns.Get(column_BT).Width = 45;

            // 컬럼 자동조절 고정컬럼
            sheet.Columns.Get(column_NO).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(column_BT).Tag = Variable.FIX_COLUMN;

            // 컬럼 자동조절
            //new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet, column_NO + 1, column_RM, 100);
            new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet);

            // 스크롤 생성
            new SpreadHelper.SpreadDesign().SheetVScroll14(sheet);
        }

        private void Btn_Search_Click(object sender, EventArgs e)
        {
            Init_SourceList();
        }

        private void textBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (Int32)Keys.Enter)
            {
                Btn_Search_Click(sender, e);
            }
        }

        private void Btn_Stage_Click(object sender, EventArgs e)
        {
            new FS_SearchStage().ShowDialog();
            Init_SourceList(); // 시트 초기화
        }

        private void Btn_Form_Click(object sender, EventArgs e)
        {
            new FS_DownloadForm().ShowDialog();
            //new FS_SetMeasure(FormType.FormatDown).ShowDialog();
        }

        private void Btn_LoadFile_Click(object sender, EventArgs e)
        {
            DialogResult dr = new FS_FileUploadSetting().ShowDialog();
            if (dr == DialogResult.Yes)
            {
                // 시트 초기화
                Init_SourceList();
                MessageBox.Show(new Form { TopMost = true }, "업로드가 완료되었습니다", "알림");
            }
        }

        private void fpSpread_ButtonClicked(object sender, EditorNotifyEventArgs e)
        {
            SheetView sheet = fpSpread_SourceList_Sheet1;
            string f_stage = sheet.Cells.Get(e.Row, column_FG).Text;
            string f_no = sheet.Cells.Get(e.Row, column_NUM).Text;
            P_AddSource P0 = (P_AddSource)this.Parent.Parent;
            P0.GoEditor(f_stage, f_no);
        }
    }
}
