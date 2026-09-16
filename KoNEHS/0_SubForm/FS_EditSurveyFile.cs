using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KoNEHS
{
    public partial class FS_EditSurveyFile : Form
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private string file_stage;
        private string file_no;

        public FS_EditSurveyFile(string fid, string no)
        {
            InitializeComponent();

            file_stage = fid;
            file_no = no;
        }

        private void FS_EditSurveyFile_Load(object sender, EventArgs e)
        {
            Init_SetControl();
            Init_LoadSurveyData();

            // Form 명칭
            this.Text = label_TITLE_MAIN.Text;

            // 이벤트 추가
            Btn_Update.Click += new EventHandler(Btn_Update_Click);
            Btn_Close.Click += new EventHandler(Btn_Close_Click);
            Image_Exit.Click += new EventHandler(Btn_Close_Click);
        }

        private void Init_SetControl()
        {
            string sql_list;
            DataSet ds_list;

            // ComboBox 설정: 조사 차수/기수
            sql_list = " SELECT MODULE, CODE, DESC_KOR, DESC_ENG, DESC_SHT "
                     + " FROM " + Variable.T_CD_MST + ""
                     + " WHERE MODULE = 'SRVY_STAGE' AND DEL_FLAG = 'N' "
                     + " ORDER BY CAST(SORT_ORDER AS INTEGER) ";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            new WinFormHelper.Control.ComboBoxHelper(comboBox_SG, ds_list, "CODE", "DESC_KOR", "전체");

            // Control 설정
            textBox_FN.ReadOnly = true;
            comboBox_SG.Enabled = false;
        }

        private void Init_LoadSurveyData()
        {
            string sql_list = "";

            sql_list = " SELECT FILE_NO, FILE_STAGE, FILE_NAME, REG_NAME, REMARKS, "
                     + "  (CASE WHEN UPD_DATE IS NULL THEN REG_DATE ELSE UPD_DATE END) AS REG_DATE "
                     + " FROM " + Variable.T_SRVY_FILE + " "
                     + " WHERE FILE_STAGE = '" + file_stage + "' AND DEL_FLAG = 'N' AND FILE_NO = '" + file_no + "'";
            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);

            textBox_FN.Text = ds_list.Tables[0].Rows[0]["FILE_NAME"].ToString();
            comboBox_SG.SelectedValue = ds_list.Tables[0].Rows[0]["FILE_STAGE"].ToString();
            textBox_RN.Text = ds_list.Tables[0].Rows[0]["REG_NAME"].ToString();
            dateTimePicker1.Text = ds_list.Tables[0].Rows[0]["REG_DATE"].ToString();
            textBox_RK.Text = ds_list.Tables[0].Rows[0]["REMARKS"].ToString();
        }

        private void fn_SaveSurveyData()
        {
            string sql_save = "";

            sql_save = " INSERT OR REPLACE INTO " + Variable.T_SRVY_FILE + "  "
                     + " SELECT FILE_NO, FILE_STAGE, FILE_NAME, "
                     + "  '" + textBox_RN.Text + "', "
                     + "  '" + textBox_RK.Text + "', "
                     + "  SORT_ORDER, DEL_FLAG, REG_DATE, "
                     + "  '" + dateTimePicker1.Text + "' "
                     + " FROM " + Variable.T_SRVY_FILE + " "
                     + " WHERE FILE_STAGE = '" + file_stage + "' AND DEL_FLAG = 'N' AND FILE_NO = '" + file_no + "'";
            conn.SaveQuery(sql_save);
        }

        private void Btn_Update_Click(object sender, EventArgs e)
        {
            // 데이터 저장
            fn_SaveSurveyData();

            // 저장 후 종료
            DialogResult = DialogResult.Yes;
            this.Close();
        }

        private void Btn_Close_Click(object sender, EventArgs e)
        {
            // 종료
            DialogResult = DialogResult.No;
            this.Close();
        }
    }
}
