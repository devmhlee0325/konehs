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
    public partial class FS_EditSurveyUser : Form
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private string file_stage;
        private string survey_id;
        private string file_no;

        public FS_EditSurveyUser(string fid, string sid, string no)
        {
            InitializeComponent();

            file_stage = fid;
            survey_id = sid;
            file_no = no;
        }

        private void FS_EditSurveyUser_Load(object sender, EventArgs e)
        {
            Init_SetControl();
            Init_LoadSurveyData(survey_id);

            // Form 명칭
            this.Text = label_TITLE_MAIN.Text;

            // 이벤트 추가
            new WinFormHelper.Event.FormMoveHelper(this, Image_Header);
            Image_Exit.Click += new EventHandler(this.Image_Exit_Click);
            Btn_Update.Click += new EventHandler(this.Btn_Update_Click);
            Btn_Close.Click += new EventHandler(this.Image_Exit_Click);
        }

        private void Init_SetControl()
        {
            string sql_list;
            DataSet ds_list;

            // ComboBox 설정: 성별
            sql_list = " SELECT MODULE, CODE, DESC_KOR, DESC_ENG, DESC_SHT "
                     + " FROM " + Variable.T_CD_MST + ""
                     + " WHERE MODULE = 'SRVY_SEX' AND DEL_FLAG = 'N' "
                     + " ORDER BY CAST(SORT_ORDER AS INTEGER) ";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            new WinFormHelper.Control.ComboBoxHelper(comboBox_GD, ds_list, "CODE", "CODE", "전체");

            // 컨트롤 설정
            textBox_SID.ReadOnly = true;
        }

        private void Init_LoadSurveyData(string id)
        {
            string sql_list = "";

            sql_list = " SELECT SRVY_ID, SRVY_DATE, NAME, AGE, GENDER, ZIP, AREA, ADDRESS, BL_AT, BL_QY, UR_AT, UR_QY "
                     + " FROM " + Variable.T_SRVY_INF + " "
                     + " WHERE FILE_STAGE = '" + file_stage + "' AND SRVY_ID = '" + id + "' AND DEL_FLAG = 'N' AND FILE_NO = '" + file_no + "' ";
            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);

            textBox_SID.Text = ds_list.Tables[0].Rows[0]["SRVY_ID"].ToString();
            dateTimePicker1.Text = ds_list.Tables[0].Rows[0]["SRVY_DATE"].ToString();
            textBox_NAME.Text = ds_list.Tables[0].Rows[0]["NAME"].ToString();
            textBox_AGE.Text = ds_list.Tables[0].Rows[0]["AGE"].ToString();
            comboBox_GD.SelectedValue = ds_list.Tables[0].Rows[0]["GENDER"].ToString();
            textBox_ZIP.Text = ds_list.Tables[0].Rows[0]["ZIP"].ToString();
            textBox_ADDRESS.Text = ds_list.Tables[0].Rows[0]["ADDRESS"].ToString();
        }

        private void fn_SaveSurveyData()
        {
            string sql_save = "";

            sql_save = " UPDATE " + Variable.T_SRVY_INF + " SET "
                     + " SRVY_DATE = '" + dateTimePicker1.Text + "', "
                     + " NAME = '" + textBox_NAME.Text + "', "
                     + " AGE = '" + textBox_AGE.Text + "', "
                     + " GENDER = '" + comboBox_GD.SelectedValue + "', "
                     + " ZIP = '" + textBox_ZIP.Text + "', "
                     + " ADDRESS = '" + textBox_ADDRESS.Text + "', "
                     + " UPD_DATE = '" + DateTime.Now.ToString("yyyy-MM-dd") + "' "
                     + " WHERE FILE_STAGE = '" + file_stage + "' AND SRVY_ID = '" + survey_id + "' AND DEL_FLAG = 'N' AND FILE_NO = '" + file_no + "' ";
            conn.SaveQuery(sql_save);
        }

        private void Btn_Update_Click(object sender, EventArgs e)
        {
            fn_SaveSurveyData();
            MessageBox.Show("저장되었습니다", "알림");

            DialogResult = DialogResult.Yes;
            this.Close();
        }

        private void Image_Exit_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.No;
            this.Close();
        }
    }
}
