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
    public partial class FS_EditCode : Form
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private string module;
        private string code;

        public FS_EditCode(string group = null, string item = null)
        {
            InitializeComponent();

            module = group;
            code = item;
        }

        private void FS_EditCode_Load(object sender, EventArgs e)
        {
            Init_SetControl();
            
            if (module == null || code == null)
            {
                label_TITLE_MAIN.Text = "코드 등록";
            }
            else
            {
                // 코드값이 있으면 수정모드
                label_TITLE_MAIN.Text = "코드 수정";
                Init_LoadCodeData(module, code);
                comboBox_GP.Enabled = false;
                textBox_NC.BackColor = Color.White;
                textBox_NC.ReadOnly = true;
            }

            // Form 명칭
            this.Text = label_TITLE_MAIN.Text;

            // 이벤트 추가
            new WinFormHelper.Event.FormMoveHelper(this, Image_Header);
            Image_Exit.Click += new EventHandler(Btn_Exit_Click);
            Btn_Apply.Click += new EventHandler(Btn_Apply_Click);
            Btn_Close.Click += new EventHandler(Btn_Exit_Click);
            comboBox_GP.SelectionChangeCommitted += new EventHandler(comboBox_SelectionChangeCommitted);
        }

        private void Init_SetControl()
        {
            string sql_list;
            DataSet ds_list;

            // ComboBox 설정: 구분
            sql_list = " SELECT MODULE, CODE, DESC_KOR, DESC_ENG, DESC_SHT "
                     + " FROM " + Variable.T_CD_MST + ""
                     + " WHERE MODULE = 'MODULE' AND DEL_FLAG = 'N' "
                     + " ORDER BY CAST(SORT_ORDER AS INTEGER) ";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            new WinFormHelper.Control.ComboBoxHelper(comboBox_GP, ds_list, "CODE", "DESC_KOR", "전체");

            // ComboBox 설정: 사용여부
            sql_list = " SELECT MODULE, CODE, DESC_KOR, DESC_ENG, DESC_SHT "
                     + " FROM " + Variable.T_CD_MST + ""
                     + " WHERE MODULE = 'CODE_STATE' AND DEL_FLAG = 'N' ";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            new WinFormHelper.Control.ComboBoxHelper(comboBox_State, ds_list, "CODE", "DESC_KOR");
        }

        private void Init_LoadCodeData(string group, string item)
        {
            string sql_list;
            DataSet ds_list;

            sql_list = " SELECT MODULE, CODE, DESC_KOR, DESC_ENG, DESC_SHT, DEL_FLAG "
                     + " FROM " + Variable.T_CD_MST + ""
                     + " WHERE MODULE = '" + module + "' AND CODE = '" + code + "' ";
            ds_list = (DataSet)conn.LoadQuery(sql_list);

            comboBox_GP.SelectedValue = ds_list.Tables[0].Rows[0]["MODULE"].ToString();
            textBox_NC.Text = ds_list.Tables[0].Rows[0]["CODE"].ToString();
            textBox_NK.Text = ds_list.Tables[0].Rows[0]["DESC_KOR"].ToString();
            textBox_NE.Text = ds_list.Tables[0].Rows[0]["DESC_ENG"].ToString();
            textBox_NT.Text = ds_list.Tables[0].Rows[0]["DESC_SHT"].ToString();
            comboBox_State.SelectedValue = ds_list.Tables[0].Rows[0]["DEL_FLAG"].ToString();
        }

        private bool fn_SaveValidation()
        {
            string sql_list;

            if (comboBox_GP.SelectedIndex == 0) { MessageBox.Show("필수값을 입력하세요", "알림"); return false; }
            if (textBox_NC.Text.Trim() == "") { MessageBox.Show("필수값을 입력하세요", "알림"); return false; }

            // 중복 데이터 확인
            if (module == null || code == null)
            {
                sql_list = " SELECT * FROM " + Variable.T_CD_MST + " "
                     + " WHERE MODULE = '" + comboBox_GP.SelectedValue + "' AND CODE = '" + textBox_NC.Text + "' ";
                DataSet ds = (DataSet)conn.LoadQuery(sql_list);
                if (ds.Tables[0].Rows.Count > 0) { MessageBox.Show("중복된 정보가 있는지 확인하세요", "알림"); return false; }
            }

            return true;
        }

        private void fn_SaveCodeData()
        {
            string sql_save;

            sql_save = " INSERT OR REPLACE INTO " + Variable.T_CD_MST + " "
                     + " SELECT "
                     + "  '" + comboBox_GP.SelectedValue + "',"
                     + "  '" + textBox_NC.Text + "',"
                     + "  '" + textBox_NK.Text + "',"
                     + "  '" + textBox_NE.Text + "',"
                     + "  '" + textBox_NT.Text + "',"
                     + "  (SELECT ATTRIBUTE1 FROM " + Variable.T_CD_MST + " WHERE MODULE = '" + module + "' AND CODE = '" + code + "' AND DEL_FLAG = 'N'), "
                     + "  (SELECT ATTRIBUTE2 FROM " + Variable.T_CD_MST + " WHERE MODULE = '" + module + "' AND CODE = '" + code + "' AND DEL_FLAG = 'N'), "
                     + "  (SELECT ATTRIBUTE3 FROM " + Variable.T_CD_MST + " WHERE MODULE = '" + module + "' AND CODE = '" + code + "' AND DEL_FLAG = 'N'), "
                     + "  (SELECT ATTRIBUTE4 FROM " + Variable.T_CD_MST + " WHERE MODULE = '" + module + "' AND CODE = '" + code + "' AND DEL_FLAG = 'N'), "
                     + "  (SELECT ATTRIBUTE5 FROM " + Variable.T_CD_MST + " WHERE MODULE = '" + module + "' AND CODE = '" + code + "' AND DEL_FLAG = 'N'), "
                     + "  (SELECT REMARKS FROM " + Variable.T_CD_MST + " WHERE MODULE = '" + module + "' AND CODE = '" + code + "' AND DEL_FLAG = 'N'), "
                     + "  (CASE WHEN (SELECT SORT_ORDER FROM " + Variable.T_CD_MST + " WHERE MODULE = '" + module + "' AND CODE = '" + code + "') IS NULL "
                     + "        THEN (SELECT MAX(SORT_ORDER)+1 FROM " + Variable.T_CD_MST + " WHERE MODULE = '" + comboBox_GP.SelectedValue + "') " 
                     + "        ELSE (SELECT SORT_ORDER FROM " + Variable.T_CD_MST + " WHERE MODULE = '" + module + "' AND CODE = '" + code + "') END), "
                     + "  '" + comboBox_State.SelectedValue + "', "
                     + "  (SELECT REG_DATE FROM " + Variable.T_CD_MST + " WHERE MODULE = '" + module + "' AND CODE = '" + code + "' AND DEL_FLAG = 'N'), "
                     + "  '" + DateTime.Now.ToString("yyyy-MM-dd") + "'";
            conn.SaveQuery(sql_save);
        }

        private void Btn_Apply_Click(object sender, EventArgs e)
        {
            if (!fn_SaveValidation()) { return; }
            fn_SaveCodeData();
            MessageBox.Show("저장되었습니다", "알림");

            DialogResult = DialogResult.Yes;
            this.Close();
        }

        private void Btn_Exit_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.No;
            this.Close();
        }

        private void comboBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ComboBox box = (ComboBox)sender;
            if (box.SelectedIndex == 0) { return; }

            // Control 초기화
            textBox_NC.Text = "";
            textBox_NC.ReadOnly = false;
            textBox_NC.MaxLength = 10;

            // 구분
            if (box.SelectedIndex == 1)
            {
                textBox_NC.MaxLength = 2;
            }

            // 대분류
            if (box.SelectedIndex == 2)
            {
                textBox_NC.ReadOnly = true;
            }

            // 중분류
            if (box.SelectedIndex == 3)
            {
                textBox_NC.MaxLength = 2;
            }
        }
    }
}
