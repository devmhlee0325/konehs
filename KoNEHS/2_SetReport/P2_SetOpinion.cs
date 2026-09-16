using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KoNEHS
{
    public partial class P2_SetOpinion : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private string material_code;
        private string media_code;

        private TextBox[,] textbox_std_list;
        private TextBox[] textbox_opin_list;
        private CheckBox[] checkbox_std_list;

        public P2_SetOpinion(string mtrl = null, string media = null)
        {
            InitializeComponent();

            material_code = mtrl;
            media_code = media;
        }

        private void P2_SetOpinion_Load(object sender, EventArgs e)
        {
            // 컨트롤 초기화
            textbox_std_list = new TextBox[,] {
                {  textBox_STDMIN_S00, textBox_STDMAX_S00, textBox_STDHBM1_S00, textBox_STDHBM2_S00, textBox_STDUNIT_S00 },
                {  textBox_STDMIN_S01, textBox_STDMAX_S01, textBox_STDHBM1_S01, textBox_STDHBM2_S01, textBox_STDUNIT_S01 }, 
                {  textBox_STDMIN_S02, textBox_STDMAX_S02,textBox_STDHBM1_S02, textBox_STDHBM2_S02,  textBox_STDUNIT_S02 }, 
                {  textBox_STDMIN_S03, textBox_STDMAX_S03, textBox_STDHBM1_S03, textBox_STDHBM2_S03, textBox_STDUNIT_S03 }, 
                {  textBox_STDMIN_S04, textBox_STDMAX_S04, textBox_STDHBM1_S04, textBox_STDHBM2_S04, textBox_STDUNIT_S04 }
            };

            textbox_opin_list = new TextBox[] {
                textBox_OPIN_NONE, textBox_OPIN_MIN, textBox_OPIN_MID, textBox_OPIN_MAX, textBox_OPIN_MIN_HBM1, textBox_OPIN_MIN_HBM2, textBox_OPIN_MAX_HBM2
            };
            checkbox_std_list = new CheckBox[] {
                checkBox_S00, checkBox_S01, checkBox_S02, checkBox_S03, checkBox_S04
            };
            fn_EditControl(false);

            Init_SetControl();
            Init_LoadOpinionData();
            Init_TextBoxReadOnlySet();

            // 이벤트 추가
            Btn_Edit.Click += new EventHandler(Btn_Edit_Click);
            Btn_Apply.Click += new EventHandler(Btn_Apply_Click);
            Btn_Close.Click += new EventHandler(Btn_Close_Click);
            comboBox1.SelectionChangeCommitted += new EventHandler(comboBox_SelectionChangeCommitted);
            comboBox2.SelectionChangeCommitted += new EventHandler(comboBox_SelectionChangeCommitted);
            comboBox3.SelectionChangeCommitted += new EventHandler(comboBox_SelectionChangeCommitted);
            comboBox4.SelectionChangeCommitted += new EventHandler(comboBox_SelectionChangeCommitted);

            checkBox_S00.CheckedChanged += new EventHandler(checkBox_Checked);
            checkBox_S01.CheckedChanged += new EventHandler(checkBox_Checked);
            checkBox_S02.CheckedChanged += new EventHandler(checkBox_Checked);
            checkBox_S03.CheckedChanged += new EventHandler(checkBox_Checked);
            checkBox_S04.CheckedChanged += new EventHandler(checkBox_Checked);            
        }

        private void Init_SetControl()
        {
            string sql_list = "";
            DataSet ds_list;

            if (material_code == null && media_code == null)
            {
                label_Group.Visible = false;
                label_MtrlName.Visible = false;
                Btn_Edit.Visible = false;
                Btn_Close.Visible = false;
                fn_EditControl(true);

                sql_list = " SELECT MA.MTRL_CLS_A, MA.DESC_KOR FROM " + Variable.T_MTRL_INF + " M "
                         + " LEFT OUTER JOIN " + Variable.T_MTRL_INF + " MA ON MA.MODULE = 'MTRL_CLS_A' AND M.MTRL_CLS_A = MA.MTRL_CLS_A "
                         + " WHERE M.MODULE = 'MTRL_CODE' AND M.DEL_FLAG = 'N' " 
                         + "  AND M.MTRL_CODE NOT IN (SELECT MTRL_CODE FROM " + Variable.T_MTRL_OPIN + ") "
                         + " GROUP BY MA.MTRL_CLS_A "
                         + " ORDER BY MA.SORT_ORDER ";
                ds_list = (DataSet)conn.LoadQuery(sql_list);
                new WinFormHelper.Control.ComboBoxHelper(comboBox1, ds_list, "MTRL_CLS_A", "DESC_KOR", "선택");
                new WinFormHelper.Control.ComboBoxHelper(comboBox2, "");
                new WinFormHelper.Control.ComboBoxHelper(comboBox3, "");
                new WinFormHelper.Control.ComboBoxHelper(comboBox4, "");
            }
            else
            {
                comboBox1.Visible = false;
                comboBox2.Visible = false;
                comboBox3.Visible = false;
                comboBox4.Visible = false;
            }
        }

        private void Init_TextBoxReadOnlySet()
        {
            for(int col = 0; col < checkbox_std_list.Length; col++)
            {
                if (checkbox_std_list[col].Checked)                
                    for(int num = 0; num < textbox_std_list.GetLength(1); num++)
                        textbox_std_list[col, num].ReadOnly = false;                 
                else                
                    for (int num = 0; num < textbox_std_list.GetLength(1); num++)
                        textbox_std_list[col, num].ReadOnly = true;              
            }
        }

        private void Init_LoadOpinionData()
        {
            // 신규등록일 경우 종료
            if (material_code == null && media_code == null) { return; }

            string sql_list;
            DataSet ds_list;

            sql_list = " SELECT *, T.MD1_NAME||'>'||T.MD2_NAME||'>'||T.MD3_NAME AS GROUP_NAME "
                     + " FROM ( "
                     + "  SELECT M.MTRL_CODE, MS.MTRL_MEDIA, M.DEL_FLAG, M.DESC_KOR AS MTRL_NAME, "
                     + "   (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CLS_A' AND MTRL_CLS_A = M.MTRL_CLS_A) AS MD1_NAME, "
                     + "   (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CLS_B' AND MTRL_CLS_B = M.MTRL_CLS_B) AS MD2_NAME, "
                     + "   (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = MS.MTRL_MEDIA) AS MD3_NAME, "
                     + "   MS.UNIT, MS.STD_HBM1, MS.STD_HBM2, MS.STD_REF, MS.STD_MAX, "
                     + "   MO.OPIN_NONE, MO.OPIN_MIN, MO.OPIN_MID, MO.OPIN_MAX, MO.OPIN_MIN_HBM1, MO.OPIN_MIN_HBM2, MO.OPIN_MAX_HBM2, MO.OPIN_MIN_REF, MO.OPIN_MAX_REF, MO.OPIN_ALL "
                     + "  FROM " + Variable.T_MTRL_INF + " M "
                     + "  INNER JOIN " + Variable.T_MTRL_STD + " MS ON M.MTRL_CODE = MS.MTRL_CODE "
                     + "  INNER JOIN " + Variable.T_MTRL_OPIN + " MO ON M.MTRL_CODE = MO.MTRL_CODE AND MS.MTRL_MEDIA = MO.MTRL_MEDIA "
                     + " ) T "
                     + " WHERE T.MTRL_CODE = '" + material_code + "' AND T.MTRL_MEDIA = '" + media_code + "' AND T.DEL_FLAG = 'N' ";
            ds_list = (DataSet)conn.LoadQuery(sql_list);

            if(ds_list != null && ds_list.Tables[0].Rows.Count > 0)
            {
                label_Group.Text = ds_list.Tables[0].Rows[0]["GROUP_NAME"].ToString();
                label_MtrlName.Text = ds_list.Tables[0].Rows[0]["MTRL_NAME"].ToString();
                textBox_STDUNIT_S00.Text = ds_list.Tables[0].Rows[0]["UNIT"].ToString();
                textBox_STDHBM1_S00.Text = ds_list.Tables[0].Rows[0]["STD_HBM1"].ToString();
                textBox_STDHBM2_S00.Text = ds_list.Tables[0].Rows[0]["STD_HBM2"].ToString();
                //textBox_STDREF_S00.Text = ds_list.Tables[0].Rows[0]["STD_REF"].ToString();
                textBox_STDMAX_S00.Text = ds_list.Tables[0].Rows[0]["STD_MAX"].ToString();
            }


            // 표준값 불러오기
            sql_list = " SELECT MS.MTRL_CODE,  MS.STD_MIN, MS.STD_MAX, MS.STD_HBM1, MS.STD_HBM2, MS.UNIT "
                     + " FROM " + Variable.T_CD_MST + " CM LEFT OUTER JOIN " + Variable.T_MTRL_STD + " MS ON MS.UR_CODE = CM.CODE AND MS.MTRL_CODE = '" + material_code + "' AND MS.MTRL_MEDIA = '" + media_code + "' AND MS.DEL_FLAG = 'N' "
                     + " WHERE CM.MODULE = 'MTRL_STD_UR' AND CM.DEL_FLAG = 'N' "
                     + " ORDER BY CM.SORT_ORDER ";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            for (int row = 0; row < ds_list.Tables[0].Rows.Count; row++)
            {
                // 체크박스
                if (ds_list.Tables[0].Rows[row]["MTRL_CODE"].ToString() == "") { checkbox_std_list[row].Checked = false; } else { checkbox_std_list[row].Checked = true; }

                for (int col = 0; col < textbox_std_list.GetLength(1); col++)
                {
                    if (ds_list.Tables[0].Rows[row][col + 1].ToString() == "-")
                        textbox_std_list[row, col].Text = "";
                    else
                        textbox_std_list[row, col].Text = ds_list.Tables[0].Rows[row][col+1].ToString();
                }
            }

            // 문구 불러오기
            sql_list = " SELECT MO.MTRL_CODE, MO.MTRL_MEDIA, MO.OPIN_NONE, MO.OPIN_MIN, MO.OPIN_MID, MO.OPIN_MAX, MO.OPIN_MIN_HBM1, MO.OPIN_MIN_HBM2, MO.OPIN_MAX_HBM2, MO.OPIN_MIN_REF, MO.OPIN_MAX_REF, MO.OPIN_ALL "
                     + " FROM " + Variable.T_MTRL_OPIN + " MO "
                     + " WHERE MO.MTRL_CODE = '" + material_code + "' AND MO.MTRL_MEDIA = '" + media_code + "' AND MO.DEL_FLAG = 'N' ";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            if (ds_list != null && ds_list.Tables[0].Rows.Count > 0)
            {
                textBox_OPIN_NONE.Text = ds_list.Tables[0].Rows[0]["OPIN_NONE"].ToString();
                textBox_OPIN_MIN.Text = ds_list.Tables[0].Rows[0]["OPIN_MIN"].ToString();
                textBox_OPIN_MID.Text = ds_list.Tables[0].Rows[0]["OPIN_MID"].ToString();
                textBox_OPIN_MAX.Text = ds_list.Tables[0].Rows[0]["OPIN_MAX"].ToString();
                textBox_OPIN_MIN_HBM1.Text = ds_list.Tables[0].Rows[0]["OPIN_MIN_HBM1"].ToString();
                textBox_OPIN_MIN_HBM2.Text = ds_list.Tables[0].Rows[0]["OPIN_MIN_HBM2"].ToString();
                textBox_OPIN_MAX_HBM2.Text = ds_list.Tables[0].Rows[0]["OPIN_MAX_HBM2"].ToString();
                //textBox_OPIN_MIN_REF.Text = ds_list.Tables[0].Rows[0]["OPIN_MIN_REF"].ToString();
                //textBox_OPIN_MAX_REF.Text = ds_list.Tables[0].Rows[0]["OPIN_MAX_REF"].ToString();
                //textBox_OPIN_ALL.Text = ds_list.Tables[0].Rows[0]["OPIN_ALL"].ToString();
            }

        }

        private void fn_EditControl(bool editflag)
        {
            if (editflag)
            {
                Btn_Apply.Visible = true;
                Btn_Close.Visible = true;
                Btn_Edit.Visible = false;
                for (int row = 0; row < textbox_std_list.GetLength(0); row++) { for (int col = 0; col < textbox_std_list.GetLength(1); col++) { textbox_std_list[row, col].Enabled = true; } }
                for (int row = 0; row < textbox_opin_list.Length; row++) { textbox_opin_list[row].Enabled = true; }
                for (int row = 0; row < checkbox_std_list.Length; row++) { checkbox_std_list[row].Enabled = true; }
            }
            else
            {
                Btn_Apply.Visible = false;
                Btn_Close.Visible = false;
                Btn_Edit.Visible = true;
                for (int row = 0; row < textbox_std_list.GetLength(0); row++) { for (int col = 0; col < textbox_std_list.GetLength(1); col++) { textbox_std_list[row, col].Enabled = false; } }
                for (int row = 0; row < textbox_opin_list.Length; row++) { textbox_opin_list[row].Enabled = false; }
                for (int row = 0; row < checkbox_std_list.Length; row++) { checkbox_std_list[row].Enabled = false; }
            }

            // 신규등록일 경우 버튼 제거
            if (material_code == null && media_code == null)
            {
                Btn_Close.Visible = false;
            }
        }

        private bool fn_Validation()
        {
            // 신규등록일 경우 ComboBox 입력 확인
            if (material_code == null && media_code == null)
            {
                if (comboBox1.SelectedIndex == 0) { MessageBox.Show("물질을 선택하세요", "알림"); return false; }
                if (comboBox2.SelectedIndex == 0) { MessageBox.Show("물질을 선택하세요", "알림"); return false; }
                if (comboBox3.SelectedIndex == 0) { MessageBox.Show("물질을 선택하세요", "알림"); return false; }
                if (comboBox4.SelectedIndex == 0) { MessageBox.Show("물질을 선택하세요", "알림"); return false; }

                // 코드 입력
                material_code = comboBox4.SelectedValue.ToString();
                media_code = comboBox3.SelectedValue.ToString();
            }

            // 기준치 필수값 확인
            for (int row = 0; row < checkbox_std_list.Length; row++)
            {
                if (checkbox_std_list[row].Checked)
                {
                    //if (textbox_std_list[row, 0].Text.Trim() == "") { MessageBox.Show("필수값을 입력하세요", "알림"); return false; }
                    //if (textbox_std_list[row, 1].Text.Trim() == "") { MessageBox.Show("필수값을 입력하세요", "알림"); return false; }
                    //if (textbox_std_list[row, 2].Text.Trim() == "") { MessageBox.Show("필수값을 입력하세요", "알림"); return false; }
                    //if (textbox_std_list[row, 3].Text.Trim() == "") { MessageBox.Show("필수값을 입력하세요", "알림"); return false; }
                    //if (textbox_std_list[row, 4].Text.Trim() == "") { MessageBox.Show("필수값을 입력하세요", "알림"); return false; }
                    //if (textbox_std_list[row, 5].Text.Trim() == "") { MessageBox.Show("필수값을 입력하세요", "알림"); return false; }
                }
            }

            return true;
        }

        private void fn_SaveOpinionData()
        {
            string sql_save = "";

            for (int row = 0; row < textbox_std_list.GetLength(0); row++)
            {
                // 체크된 경우만 저장
                if (checkbox_std_list[row].Checked)
                {

                    string hbm1 = textbox_std_list[row, 2].Text == "" ? "NULL" : "'" + textbox_std_list[row, 2].Text + "'";
                    string hbm2 = textbox_std_list[row, 3].Text == "" ? "NULL" : "'" + textbox_std_list[row, 3].Text + "'";
                    string minVal = textbox_std_list[row, 0].Text == "" ? "NULL" : "'" + textbox_std_list[row, 0].Text + "'";
                    string maxVal = textbox_std_list[row, 1].Text == "" ? "NULL" : "'" + textbox_std_list[row, 1].Text + "'";

                    sql_save += " INSERT OR REPLACE INTO " + Variable.T_MTRL_STD + " "
                              + " SELECT "
                              + "  '" + material_code + "',"
                              + "  '" + media_code + "',"
                              + "  (SELECT CODE FROM " + Variable.T_CD_MST + " WHERE MODULE = 'MTRL_STD_UR' AND SORT_ORDER = '" + row + "'),"
                              + "  '" + textbox_std_list[row, 4].Text + "',"
                              + $"  {hbm1},"
                              + $"  {hbm2},"
                              + "  NULL,"
                              + $"  {minVal},"
                              + $"  {maxVal},"
                              + "  (SELECT REMARKS FROM " + Variable.T_MTRL_STD + " WHERE MTRL_CODE = '" + material_code + "' AND MTRL_MEDIA = '" + media_code + "'),"
                              + "  (SELECT SORT_ORDER FROM " + Variable.T_MTRL_STD + " WHERE MTRL_CODE = '" + material_code + "' AND MTRL_MEDIA = '" + media_code + "'),"
                              + "  'N',"
                              + "  (SELECT REG_DATE FROM " + Variable.T_MTRL_STD + " WHERE MTRL_CODE = '" + material_code + "' AND MTRL_MEDIA = '" + media_code + "'),"
                              + "  '" + DateTime.Now.ToString("yyyy-MM-dd") + "';";
                }
                else { sql_save += " DELETE FROM " + Variable.T_MTRL_STD + " WHERE MTRL_CODE = '" + material_code + "' AND MTRL_MEDIA = '" + media_code + "' AND UR_CODE = (SELECT CODE FROM " + Variable.T_CD_MST + " WHERE MODULE = 'MTRL_STD_UR' AND SORT_ORDER = '" + row + "'); "; }
            }

            sql_save += " INSERT OR REPLACE INTO " + Variable.T_MTRL_OPIN + " "
                      + " SELECT "
                      + "  '" + material_code + "',"
                      + "  '" + media_code + "',"
                      + "  '" + textBox_OPIN_NONE.Text + "',"
                      + "  '" + textBox_OPIN_MIN.Text + "',"
                      + "  '" + textBox_OPIN_MID.Text + "',"
                      + "  '" + textBox_OPIN_MAX.Text + "',"
                      + "  '" + textBox_OPIN_MIN_HBM1.Text + "',"
                      + "  '" + textBox_OPIN_MIN_HBM2.Text + "',"
                      + "  '" + textBox_OPIN_MAX_HBM2.Text + "',"
                      + "  NULL,"
                      + "  NULL,"
                      + "  NULL,"
                      + "  (SELECT REMARKS FROM " + Variable.T_MTRL_OPIN + " WHERE MTRL_CODE = '" + material_code + "' AND MTRL_MEDIA = '" + media_code + "'),"
                      + "  (SELECT SORT_ORDER FROM " + Variable.T_MTRL_OPIN + " WHERE MTRL_CODE = '" + material_code + "' AND MTRL_MEDIA = '" + media_code + "'),"
                      + "  'N',"
                      + "  (SELECT REG_DATE FROM " + Variable.T_MTRL_OPIN + " WHERE MTRL_CODE = '" + material_code + "' AND MTRL_MEDIA = '" + media_code + "'),"
                      + "  '" + DateTime.Now.ToString("yyyy-MM-dd") + "';";
            conn.SaveQuery(sql_save);
        }

        private void Btn_Edit_Click(object sender, EventArgs e)
        {
            fn_EditControl(true);
            Init_LoadOpinionData();
        }

        private void Btn_Apply_Click(object sender, EventArgs e)
        {
            if (fn_Validation())
            {
                fn_EditControl(false);
                fn_SaveOpinionData();
                Init_LoadOpinionData();
                MessageBox.Show("저장되었습니다", "알림");
            }
        }

        private void Btn_Close_Click(object sender, EventArgs e)
        {
            fn_EditControl(false);
            Init_LoadOpinionData();
        }

        private void checkBox_Checked(object sender, EventArgs e)
        {
            CheckBox box = (CheckBox)sender;
            int check_row = -1;

            // 체크변수 입력(체크 해제)
            if (box.Name == checkbox_std_list[0].Name && box.Checked == false) { check_row = 0; }
            if (box.Name == checkbox_std_list[1].Name && box.Checked == false) { check_row = 1; }
            if (box.Name == checkbox_std_list[2].Name && box.Checked == false) { check_row = 2; }
            if (box.Name == checkbox_std_list[3].Name && box.Checked == false) { check_row = 3; }
            if (box.Name == checkbox_std_list[4].Name && box.Checked == false) { check_row = 4; }
            //if (box.Name == checkbox_std_list[5].Name && box.Checked == false) { check_row = 5; }
            Init_TextBoxReadOnlySet();
            // 예외처리
            if (check_row < 0) { return; }

            // 빈칸
            for (int col = 0; col < textbox_std_list.GetLength(1); col++)
            {
                textbox_std_list[check_row, col].Text = "";
            }
        }

        private void comboBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ComboBox box = (ComboBox)sender;
            if (box.SelectedIndex == 0) { return; }

            string sql_list = "";
            DataSet ds_list;

            if (box.Name == comboBox1.Name)
            {
                sql_list = " SELECT MB.MTRL_CLS_B, MB.DESC_KOR FROM " + Variable.T_MTRL_INF + " M "
                         + " LEFT OUTER JOIN " + Variable.T_MTRL_INF + " MB ON MB.MODULE = 'MTRL_CLS_B' AND M.MTRL_CLS_B = MB.MTRL_CLS_B "
                         + " WHERE M.MODULE = 'MTRL_CODE' AND MB.MTRL_CLS_A = '" + comboBox1.SelectedValue + "' AND M.DEL_FLAG = 'N' "
                         + "  AND M.MTRL_CODE NOT IN (SELECT MTRL_CODE FROM " + Variable.T_MTRL_OPIN + ") "
                         + " GROUP BY MB.MTRL_CLS_B "
                         + " ORDER BY MB.SORT_ORDER ";
                ds_list = (DataSet)conn.LoadQuery(sql_list);
                new WinFormHelper.Control.ComboBoxHelper(comboBox2, ds_list, "MTRL_CLS_B", "DESC_KOR", "선택");
                new WinFormHelper.Control.ComboBoxHelper(comboBox3, "");
                new WinFormHelper.Control.ComboBoxHelper(comboBox4, "");
            }
            if (box.Name == comboBox2.Name)
            {
                sql_list = " SELECT MD.MTRL_MEDIA, MD.DESC_KOR FROM " + Variable.T_MTRL_INF + " M "
                         + " LEFT OUTER JOIN " + Variable.T_MTRL_INF + " MD ON MD.MODULE = 'MTRL_MEDIA' AND M.MTRL_MEDIA = MD.MTRL_MEDIA "
                         + " WHERE M.MODULE = 'MTRL_CODE' AND M.MTRL_CLS_A = '" + comboBox1.SelectedValue + "' AND M.MTRL_CLS_B = '" + comboBox2.SelectedValue + "' AND M.DEL_FLAG = 'N' "
                         + "  AND M.MTRL_CODE NOT IN (SELECT MTRL_CODE FROM " + Variable.T_MTRL_OPIN + ") "
                         + " GROUP BY MD.MTRL_MEDIA "
                         + " ORDER BY MD.SORT_ORDER ";
                ds_list = (DataSet)conn.LoadQuery(sql_list);
                new WinFormHelper.Control.ComboBoxHelper(comboBox3, ds_list, "MTRL_MEDIA", "DESC_KOR", "선택");
                new WinFormHelper.Control.ComboBoxHelper(comboBox4, "");

                comboBox3.SelectedIndex = 1;
                comboBox_SelectionChangeCommitted(comboBox3, e);
            }
            if (box.Name == comboBox3.Name)
            {
                sql_list = " SELECT MTRL_CODE, DESC_KOR FROM " + Variable.T_MTRL_INF + " M "
                         + " WHERE MODULE = 'MTRL_CODE' AND MTRL_CLS_A = '" + comboBox1.SelectedValue + "' AND MTRL_CLS_B = '" + comboBox2.SelectedValue + "' AND MTRL_MEDIA = '" + comboBox3.SelectedValue + "' "
                         + "  AND MTRL_CODE NOT IN (SELECT MTRL_CODE FROM " + Variable.T_MTRL_OPIN + ") ";
                ds_list = (DataSet)conn.LoadQuery(sql_list);
                new WinFormHelper.Control.ComboBoxHelper(comboBox4, ds_list, "MTRL_CODE", "DESC_KOR", "선택");
            }
        }
    }
}
