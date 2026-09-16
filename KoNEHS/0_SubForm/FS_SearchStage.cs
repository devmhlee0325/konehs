using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using FarPoint.Win.Spread;

namespace KoNEHS
{
    public partial class FS_SearchStage : Form
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private int column_NO = 0;
        private int column_NC = 1;
        private int column_NK = 2;
        private int column_BE = 3;
        private int column_BD = 4;

        public FS_SearchStage()
        {
            InitializeComponent();
        }

        private void FS_SearchStage_Load(object sender, EventArgs e)
        {
            Init_SurveyStageList();

            // 이벤트 설정
            new WinFormHelper.Event.FormMoveHelper(this, Image_Header);
            Image_Exit.Click += new EventHandler(Image_Exit_Click);
            Btn_Add.Click += new EventHandler(Btn_Add_Click);
            Btn_Close.Click += new EventHandler(Image_Exit_Click);

            // 시트 이벤트
            fpSpread_CodeList.ButtonClicked += new EditorNotifyEventHandler(this.fpSpread_ButtonClicked);
        }

        private void Init_SurveyStageList()
        {
            string sql_list = "";

            sql_list = " SELECT NULL, CODE, DESC_KOR, NULL, NULL FROM " + Variable.T_CD_MST
                     + " WHERE MODULE = 'SRVY_STAGE' AND DEL_FLAG = 'N' ";
            DataSet ds = (DataSet)conn.LoadQuery(sql_list);
            fpSpread_CodeList.DataSource = ds;

            // 시트 디자인
            Init_SheetDesign(fpSpread_CodeList_Sheet1);
        }

        private void Init_SheetDesign(SheetView sheet)
        {
            new SpreadHelper.SpreadDesign(sheet);
            new SpreadHelper.SpreadFunc().InputRowNumber(sheet, column_NO);
            new SpreadHelper.SpreadFunc().AddSheetButton(sheet, column_BE, Properties.Resources.Edit_16x16);
            new SpreadHelper.SpreadFunc().AddSheetButton(sheet, column_BD, Properties.Resources.Trash_16x16);

            // 컬럼명 설정
            sheet.ColumnHeader.Cells.Get(0, column_NO).Text = "번호";
            sheet.ColumnHeader.Cells.Get(0, column_NC).Text = "코드";
            sheet.ColumnHeader.Cells.Get(0, column_NK).Text = "명칭";
            sheet.ColumnHeader.Cells.Get(0, column_BE).Text = "수정";
            sheet.ColumnHeader.Cells.Get(0, column_BD).Text = "삭제";

            sheet.Columns.Get(column_NO).Width = 55; // 고정
            sheet.Columns.Get(column_NC).Width = 20; // 비율
            sheet.Columns.Get(column_NK).Width = 80; // 비율
            sheet.Columns.Get(column_BE).Width = 45; // 고정
            sheet.Columns.Get(column_BD).Width = 45; // 고정

            // 컬럼 자동조절 고정컬럼
            sheet.Columns.Get(column_NO).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(column_BE).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(column_BD).Tag = Variable.FIX_COLUMN;

            // 컬럼 자동조절
            new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet);

            // 스크롤 생성
            new SpreadHelper.SpreadDesign().SheetVScroll14(sheet);
        }

        private void Image_Exit_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.No;
            this.Close();
        }

        private void Btn_Add_Click(object sender, EventArgs e)
        {
            DialogResult dr = new FS_EditSurveyStage(null).ShowDialog();
            if (dr == DialogResult.Yes)
            {
                Init_SurveyStageList(); // 초기화
                MessageBox.Show("추가가 완료되었습니다", "알림");
            }
        }

        private void fpSpread_ButtonClicked(object sender, EditorNotifyEventArgs e)
        {
            SheetView sheet = ((FpSpread)sender).ActiveSheet;
            string stage_code = sheet.Cells.Get(e.Row, column_NC).Text;
            string stage_name = sheet.Cells.Get(e.Row, column_NK).Text;

            if (e.Column == column_BE)
            {
                DialogResult dr = new FS_EditSurveyStage(stage_code).ShowDialog();
                if (dr == DialogResult.Yes)
                {
                    Init_SurveyStageList(); // 초기화
                    MessageBox.Show("수정이 완료되었습니다", "알림");
                }
            }
            if (e.Column == column_BD)
            {
                DialogResult dr = MessageBox.Show("정말로 삭제하시겠습니까?\n" + stage_name, "알림", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    string sql_save = "DELETE FROM " + Variable.T_CD_MST + " WHERE MODULE = 'SRVY_STAGE' AND CODE = '" + stage_code + "' ";
                    conn.SaveQuery(sql_save);
                    Init_SurveyStageList(); // 초기화
                    MessageBox.Show("삭제가 완료되었습니다", "알림");
                }
            }
        }
    }
}
