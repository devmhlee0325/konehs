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
    public partial class FS_EditMaterial : Form
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private string group_code;
        private string mtrl_code;
        private string media_code;
        private bool new_flag;
        private string sort_order = "";
        private string state_code;

        public FS_EditMaterial(string gp, bool newflag, string mtrl = null, string media = null)
        {
            InitializeComponent();

            // 코드 입력
            group_code = gp;
            mtrl_code = (mtrl == null ? "" : mtrl);
            media_code = media;
            new_flag = newflag;
        }

        private void FS_EditMaterial_Load(object sender, EventArgs e)
        {
            Init_SetControl();
            Init_LoadMaterialData();

            // Form 명칭
            this.Text = label_TITLE_MAIN.Text;

            // 이벤트 추가
            new WinFormHelper.Event.FormMoveHelper(this, Image_Header);
            Btn_Add.Click += new EventHandler(Btn_Apply_Click);
            Btn_Apply.Click += new EventHandler(Btn_Apply_Click);
            Btn_Close.Click += new EventHandler(Btn_Close_Click);
            Image_Exit.Click += new EventHandler(Btn_Close_Click);
            comboBox_GA.SelectedIndexChanged += new EventHandler(comboBox_SelectionChangeCommitted);
            comboBox_GB.SelectedIndexChanged += new EventHandler(comboBox_SelectionChangeCommitted);
            comboBox_MD.SelectedIndexChanged += new EventHandler(comboBox_SelectionChangeCommitted);
            textBox_GA.KeyPress += new KeyPressEventHandler(KeyPress_String);
            textBox_MD.KeyPress += new KeyPressEventHandler(KeyPress_String);
        }
        public static void KeyPress_String(object sender, KeyPressEventArgs e)
        {
            if (!(Char.IsLetter(e.KeyChar)) && e.KeyChar != 8) // 키값 8번은 백스페이스 값   
            {
                e.Handled = true;
            }
        }

        private void Init_SetControl()
        {
            string sql_list = "";
            DataSet ds_list;

            // 컨트롤 설정
            if (group_code == Variable.MTRL_GA)
            {
                label_TITLE_MAIN.Text = "구분";
                label_GA.Text = label_GA.Text + " 코드";
                comboBox_GA.Visible = false;
                new WinFormHelper.Control.TableHelper().DeleteRow(tableLayoutPanel1, 7);
                new WinFormHelper.Control.TableHelper().DeleteRow(tableLayoutPanel1, 3);
                new WinFormHelper.Control.TableHelper().DeleteRow(tableLayoutPanel1, 2);
                new WinFormHelper.Control.TableHelper().DeleteRow(tableLayoutPanel1, 1);
                this.Height -= 140;
                fn_SetLable(label_Help, "※ 구분코드는 대문자(2자리)로 입력하세요");
            }
            if (group_code == Variable.MTRL_GB)
            {
                label_TITLE_MAIN.Text = "분류";
                label_GB.Text = label_GB.Text + " 코드";
                textBox_GA.Visible = false;
                comboBox_GB.Visible = false;
                new WinFormHelper.Control.TableHelper().DeleteRow(tableLayoutPanel1, 7);
                new WinFormHelper.Control.TableHelper().DeleteRow(tableLayoutPanel1, 3);
                new WinFormHelper.Control.TableHelper().DeleteRow(tableLayoutPanel1, 2);
                this.Height -= 105;
            }
            if (group_code == Variable.MTRL_MD)
            {
                label_TITLE_MAIN.Text = "시료";
                label_MD.Text = label_MD.Text + " 코드";
                comboBox_MD.Visible = false;
                new WinFormHelper.Control.TableHelper().DeleteRow(tableLayoutPanel1, 7);
                new WinFormHelper.Control.TableHelper().DeleteRow(tableLayoutPanel1, 3);
                new WinFormHelper.Control.TableHelper().DeleteRow(tableLayoutPanel1, 1);
                new WinFormHelper.Control.TableHelper().DeleteRow(tableLayoutPanel1, 0);
                this.Height -= 140;
                fn_SetLable(label_Help, "※ 시료 코드는 대문자(2자리)로 입력하세요");
            }
            if (group_code == Variable.MTRL_CD)
            {
                label_TITLE_MAIN.Text = "물질";
                textBox_GA.Visible = false;
                textBox_GB.Visible = false;
                textBox_MD.Visible = false;
                new WinFormHelper.Control.TableHelper().DeleteRow(tableLayoutPanel1, 7);
                new WinFormHelper.Control.TableHelper().DeleteRow(tableLayoutPanel1, 3);                
                this.Height -= 70;
            }

            // ComboBox 설정: 구분
            sql_list = "SELECT MTRL_CLS_A, DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CLS_A' AND DEL_FLAG = 'N' ORDER BY SORT_ORDER";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            new WinFormHelper.Control.ComboBoxHelper(comboBox_GA, ds_list, "MTRL_CLS_A", "DESC_KOR", "선택");

            // ComboBox 설정: 분류
            sql_list = "SELECT MTRL_CLS_B, DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CLS_B' AND DEL_FLAG = 'N' ORDER BY SORT_ORDER";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            new WinFormHelper.Control.ComboBoxHelper(comboBox_GB, ds_list, "MTRL_CLS_B", "DESC_KOR", "선택");

            // ComboBox 설정: 시료구분
            sql_list = "SELECT MTRL_MEDIA, DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_MEDIA' AND DEL_FLAG = 'N' ORDER BY SORT_ORDER";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            new WinFormHelper.Control.ComboBoxHelper(comboBox_MD, ds_list, "MTRL_MEDIA", "DESC_KOR", "선택");

            // ComboBox 설정: 사용여부
            sql_list = "SELECT CODE, DESC_KOR FROM " + Variable.T_CD_MST + " WHERE MODULE = 'CODE_STATE' AND DEL_FLAG = 'N' ORDER BY SORT_ORDER";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            new WinFormHelper.Control.ComboBoxHelper(comboBox_State, ds_list, "CODE", "DESC_KOR");

            // 버튼 설정
            if (new_flag) 
            { 
                label_TITLE_MAIN.Text += " 추가"; 
                Btn_Apply.Visible = false; 
                textBox_GB.Enabled = false;
                textBox_CD.Enabled = false;
            }
            else
            { 
                label_TITLE_MAIN.Text += " 설정"; 
                Btn_Add.Visible = false;
                flowLayoutPanel_GA.Enabled = false;
                flowLayoutPanel_GB.Enabled = false;
                flowLayoutPanel_MD.Enabled = false;
                //flowLayoutPanel_MC.Enabled = false;
                flowLayoutPanel_CD.Enabled = false;
            }

            // FORM 가운데 설정
            this.CenterToParent();
        }

        private void Init_LoadMaterialData()
        {
            // 예외처리: 신규일 경우 강제종료
            if (new_flag) { return; }

            string sql_list = "";
            DataTable dt_list;

            sql_list = " SELECT M.MTRL_CLS_A, M.MTRL_CLS_B, M.MTRL_CODE, M.MTRL_MEDIA, M.DESC_KOR, M.DESC_ENG, M.DESC_SHT, M.SORT_ORDER, "// M.DEL_FLAG, "
                     + "  (CASE WHEN MR.MTRL_CODE IS NULL THEN 'Y' ELSE 'N' END) "
                     + " FROM " + Variable.T_MTRL_INF + " M "
                     + " LEFT OUTER JOIN " + Variable.T_MTRL_MSR + " MR ON M.MTRL_CODE = MR.MTRL_CODE AND M.MTRL_MEDIA = MR.MTRL_MEDIA "
                     + " WHERE MODULE = '" + group_code + "' ";
            dt_list = (DataTable)conn.LoadQueryTable(sql_list);

            if (group_code == Variable.MTRL_GA)
            {
                var dr = dt_list.Select("MTRL_CLS_A = '" + mtrl_code + "'");
                textBox_GA.Text = dr[0].ItemArray[0].ToString();
                textBox_NK.Text = dr[0].ItemArray[4].ToString();
                textBox_NE.Text = dr[0].ItemArray[5].ToString();
                textBox_NT.Text = dr[0].ItemArray[6].ToString();
                sort_order = dr[0].ItemArray[7].ToString();
            }
            if (group_code == Variable.MTRL_GB)
            {
                var dr = dt_list.Select("MTRL_CLS_B = '" + mtrl_code + "'");
                comboBox_GA.SelectedValue = dr[0].ItemArray[0].ToString();
                textBox_GB.Text = dr[0].ItemArray[1].ToString();
                textBox_NK.Text = dr[0].ItemArray[4].ToString();
                textBox_NE.Text = dr[0].ItemArray[5].ToString();
                textBox_NT.Text = dr[0].ItemArray[6].ToString();
                sort_order = dr[0].ItemArray[7].ToString();
            }
            if (group_code == Variable.MTRL_MD)
            {
                var dr = dt_list.Select("MTRL_MEDIA = '" + mtrl_code + "'");
                textBox_MD.Text = dr[0].ItemArray[3].ToString();
                textBox_NK.Text = dr[0].ItemArray[4].ToString();
                textBox_NE.Text = dr[0].ItemArray[5].ToString();
                textBox_NT.Text = dr[0].ItemArray[6].ToString();
                sort_order = dr[0].ItemArray[7].ToString();
            }
            if (group_code == Variable.MTRL_CD)
            {
                var dr = dt_list.Select("MTRL_CODE = '" + mtrl_code + "' AND MTRL_MEDIA = '" + media_code + "'");
                comboBox_GA.SelectedValue = dr[0].ItemArray[0].ToString();
                comboBox_GB.SelectedValue = dr[0].ItemArray[1].ToString();
                comboBox_MD.SelectedValue = dr[0].ItemArray[3].ToString();
                textBox_CD.Text = dr[0].ItemArray[2].ToString();
                textBox_NK.Text = dr[0].ItemArray[4].ToString();
                textBox_NE.Text = dr[0].ItemArray[5].ToString();
                textBox_NT.Text = dr[0].ItemArray[6].ToString();
                sort_order = dr[0].ItemArray[7].ToString();
                comboBox_State.SelectedValue = dr[0].ItemArray[8].ToString();
            }
        }

        private bool fn_Validation(bool newflag)
        {
            string sql_list = "";
            DataSet ds_list;

            // 물질 수정일 경우 통과
            if (!newflag) { return true; }

            // 필수입력값 설정
            if (group_code == Variable.MTRL_GA)
            {
                if (textBox_GA.Text.Trim().Length == 0) { MessageBox.Show("[" + label_GA.Text + "] 필드를 입력하세요"); return false; }
                if (textBox_NK.Text.Trim().Length == 0) { MessageBox.Show("[" + label_NK.Text + "] 필드를 입력하세요"); return false; }

                // 구분코드 중복 확인
                sql_list = " SELECT MTRL_CLS_A FROM " + Variable.T_MTRL_INF + " "
                         + " WHERE MODULE = 'MTRL_CLS_A' AND MTRL_CLS_A = '" + textBox_GA.Text + "' ";
                ds_list = (DataSet)conn.LoadQuery(sql_list);
                if (ds_list.Tables[0].Rows.Count > 0) { MessageBox.Show(label_GA.Text + " 중복입니다", "알림"); return false; }
            }
            if (group_code == Variable.MTRL_GB)
            {
                if (comboBox_GA.SelectedIndex == 0) { MessageBox.Show("[" + label_GA.Text + "] 필드를 선택하세요"); return false; }
                if (textBox_NK.Text.Trim().Length == 0) { MessageBox.Show("[" + label_NK.Text + "] 필드를 입력하세요"); return false; }
            }
            if (group_code == Variable.MTRL_MD)
            {
                if (textBox_MD.Text.Trim().Length == 0) { MessageBox.Show("[" + label_MD.Text + "] 필드를 입력하세요"); return false; }
                if (textBox_NK.Text.Trim().Length == 0) { MessageBox.Show("[" + label_NK.Text + "] 필드를 입력하세요"); return false; }
                if (textBox_NT.Text.Trim().Length == 0) { MessageBox.Show("[" + label_NT.Text + "] 필드를 입력하세요"); return false; }

                // 시료구분코드 중복 확인
                sql_list = " SELECT MTRL_MEDIA FROM " + Variable.T_MTRL_INF + " "
                         + " WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = '" + textBox_MD.Text + "' ";
                ds_list = (DataSet)conn.LoadQuery(sql_list);
                if (ds_list.Tables[0].Rows.Count > 0) { MessageBox.Show(label_MD.Text + " 중복입니다", "알림"); return false; }
            }
            if (group_code == Variable.MTRL_CD)
            {
                if (comboBox_GA.SelectedIndex == 0) { MessageBox.Show("[" + label_GA.Text + "] 필드를 선택하세요"); return false; }
                if (comboBox_GB.SelectedIndex == 0) { MessageBox.Show("[" + label_GB.Text + "] 필드를 선택하세요"); return false; }
                if (comboBox_MD.SelectedIndex == 0) { MessageBox.Show("[" + label_MD.Text + "] 필드를 선택하세요"); return false; }
                if (textBox_NK.Text.Trim().Length == 0) { MessageBox.Show("[" + label_NK.Text + "] 필드를 입력하세요"); return false; }
                if (textBox_NT.Text.Trim().Length == 0) { MessageBox.Show("[" + label_NT.Text + "] 필드를 입력하세요"); return false; }

                // 물질코드 부여
                sql_list = " SELECT MTRL_CODE, DESC_KOR FROM " + Variable.T_MTRL_INF + " "
                         + " WHERE MODULE = '" + group_code + "' AND REPLACE(DESC_KOR, ' ','') = '" + textBox_NK.Text + "' ";
                ds_list = (DataSet)conn.LoadQuery(sql_list);
                if (ds_list.Tables[0].Rows.Count > 0) { mtrl_code = ds_list.Tables[0].Rows[0]["MTRL_CODE"].ToString(); }

                // 중복물질 확인
                sql_list = " SELECT MTRL_CLS_A, MTRL_CLS_B, MTRL_CODE, MTRL_MEDIA FROM " + Variable.T_MTRL_INF + " "
                         + " WHERE MTRL_CLS_A = '" + comboBox_GA.SelectedValue + "' "
                         + "   AND MTRL_CLS_B = '" + comboBox_GB.SelectedValue + "' "
                         + "   AND MTRL_MEDIA = '" + comboBox_MD.SelectedValue + "' "
                         + "   AND MTRL_CODE = '" + mtrl_code + "' ";
                ds_list = (DataSet)conn.LoadQuery(sql_list);
                if (ds_list.Tables[0].Rows.Count > 0) { MessageBox.Show("이미 등록된 물질입니다", "알림"); return false; }
            }

            // 항목명(국문) 중복 확인
            sql_list = " SELECT MTRL_CODE, DESC_KOR FROM " + Variable.T_MTRL_INF + " "
                     + " WHERE MODULE = '" + group_code + "' AND REPLACE(DESC_KOR, ' ','') = '" + textBox_NK.Text + "' ";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            if (ds_list.Tables[0].Rows.Count > 0 && !(group_code == Variable.MTRL_CD)) { MessageBox.Show("중복된 항목명 입니다"); return false; }



            // ATTRIBUTE1 중복 확인
            sql_list = " SELECT ATTRIBUTE1 FROM " + Variable.T_MTRL_INF + " "
                     + " WHERE MODULE = 'MTRL_CODE' AND ATTRIBUTE1 = '" + comboBox_MD.SelectedValue.ToString() + "_" + textBox_NT.Text + "' ";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            if(ds_list.Tables[0].Rows.Count > 0) { MessageBox.Show("중복된 약어가 존재합니다. 약어를 변경해주세요."); return false; }

            return true;
        }

        private void fn_SaveData()
        {
            string sql_save = "";
            string val_cls_a = "";
            string val_cls_b = "";
            string val_media = "";
            string val_mtrl = (group_code == Variable.MTRL_CD ? mtrl_code : "");

            if (flowLayoutPanel_GA.Visible)
            {
                if (comboBox_GA.Visible) { val_cls_a = comboBox_GA.SelectedValue.ToString(); }
                if (textBox_GA.Visible) { val_cls_a = textBox_GA.Text; }
            }
            if (flowLayoutPanel_GB.Visible)
            {
                if (comboBox_GB.Visible) { val_cls_b = comboBox_GB.SelectedValue.ToString(); }
                if (textBox_GB.Visible) { val_cls_b = textBox_GB.Text; }
            }
            if (flowLayoutPanel_MD.Visible)
            {
                if (comboBox_MD.Visible) { val_media = comboBox_MD.SelectedValue.ToString(); }
                if (textBox_MD.Visible) { val_media = textBox_MD.Text; }
            }
            //if(flowLayoutPanel_MC.Visible)
            //{
            //    if (comboBox_MN.Visible) {; }
            //    if (textBox_MN.Visible) {; }
            //}

            if (sort_order == "") { sort_order = fn_FindSortOrderMax(group_code, null, val_cls_b, val_media); }
            if (mtrl_code == "") { val_mtrl = fn_FindMtrlCode(group_code, mtrl_code, val_cls_a, val_cls_b); }

            sql_save = " INSERT OR REPLACE INTO " + Variable.T_MTRL_INF + " "
                     + "  (MODULE, MTRL_CLS_A, MTRL_CLS_B, MTRL_CODE, MTRL_MEDIA, DESC_KOR, DESC_ENG, DESC_SHT, ATTRIBUTE1, ATTRIBUTE2, ATTRIBUTE3, ATTRIBUTE4, ATTRIBUTE5, REMARKS, SORT_ORDER, DEL_FLAG, REG_DATE, UPD_DATE) "
                     + " SELECT '" + group_code + "', '" + val_cls_a + "', '" + val_cls_b + "', '" + val_mtrl + "', '" + val_media + "', '" + textBox_NK.Text + "', '" + textBox_NE.Text + "', '" + textBox_NT.Text + "', '" + val_media + "_" + textBox_NT.Text + "', "
                     //+ "  (SELECT ATTRIBUTE1 FROM " + Variable.T_MTRL_INF + " WHERE MODULE = '" + group_code + "' AND MTRL_CLS_A = '" + val_cls_a + "' AND MTRL_CLS_B = '" + val_cls_b + "' AND MTRL_MEDIA = '" + val_media + "' AND MTRL_CODE = '" + val_mtrl + "'), "
                     + "  (SELECT ATTRIBUTE2 FROM " + Variable.T_MTRL_INF + " WHERE MODULE = '" + group_code + "' AND MTRL_CLS_A = '" + val_cls_a + "' AND MTRL_CLS_B = '" + val_cls_b + "' AND MTRL_MEDIA = '" + val_media + "' AND MTRL_CODE = '" + val_mtrl + "'), "
                     + "  (SELECT ATTRIBUTE3 FROM " + Variable.T_MTRL_INF + " WHERE MODULE = '" + group_code + "' AND MTRL_CLS_A = '" + val_cls_a + "' AND MTRL_CLS_B = '" + val_cls_b + "' AND MTRL_MEDIA = '" + val_media + "' AND MTRL_CODE = '" + val_mtrl + "'), "
                     + "  (SELECT ATTRIBUTE4 FROM " + Variable.T_MTRL_INF + " WHERE MODULE = '" + group_code + "' AND MTRL_CLS_A = '" + val_cls_a + "' AND MTRL_CLS_B = '" + val_cls_b + "' AND MTRL_MEDIA = '" + val_media + "' AND MTRL_CODE = '" + val_mtrl + "'), "
                     + "  (SELECT ATTRIBUTE5 FROM " + Variable.T_MTRL_INF + " WHERE MODULE = '" + group_code + "' AND MTRL_CLS_A = '" + val_cls_a + "' AND MTRL_CLS_B = '" + val_cls_b + "' AND MTRL_MEDIA = '" + val_media + "' AND MTRL_CODE = '" + val_mtrl + "'), "
                     + "  (SELECT REMARKS FROM " + Variable.T_MTRL_INF + " WHERE MODULE = '" + group_code + "' AND MTRL_CLS_A = '" + val_cls_a + "' AND MTRL_CLS_B = '" + val_cls_b + "' AND MTRL_MEDIA = '" + val_media + "' AND MTRL_CODE = '" + val_mtrl + "'), "
                     + "  '" + sort_order + "', "
                     + "  'N', "
                     + "  (SELECT REG_DATE FROM " + Variable.T_MTRL_INF + " WHERE MODULE = '" + group_code + "' AND MTRL_CLS_A = '" + val_cls_a + "' AND MTRL_CLS_B = '" + val_cls_b + "' AND MTRL_MEDIA = '" + val_media + "' AND MTRL_CODE = '" + val_mtrl + "'), "
                     + "  '" + DateTime.Now.ToString("yyyy-MM-dd") + "'; ";

            // 사용여부 있으면 측정항목 테이블 추가
            if (comboBox_State.SelectedValue != null)
            {
                try { state_code = comboBox_State.SelectedValue.ToString(); } catch { }
                if (state_code == "N")
                {
                    sql_save += " INSERT OR REPLACE INTO " + Variable.T_MTRL_MSR
                              + "  (FILE_STAGE, MTRL_CLS_A, MTRL_CLS_B, MTRL_CODE, MTRL_MEDIA, REMARKS, SORT_ORDER, DEL_FLAG, REG_DATE, UPD_DATE) "
                              + " SELECT '', MTRL_CLS_A, MTRL_CLS_B, MTRL_CODE, MTRL_MEDIA, REMARKS, SORT_ORDER, 'N', STRFTIME('%Y-%m-%d', 'NOW', 'LOCALTIME'), STRFTIME('%Y-%m-%d', 'NOW', 'LOCALTIME') "
                              + " FROM " + Variable.T_MTRL_INF
                              + " WHERE MODULE = 'MTRL_CODE' AND MTRL_CODE = '" + val_mtrl + "' AND MTRL_MEDIA = '" + val_media + "'; ";
                }
                else
                {
                    sql_save += " DELETE FROM " + Variable.T_MTRL_MSR
                              + " WHERE MTRL_CODE = '" + val_mtrl + "' AND MTRL_MEDIA = '" + val_media + "'; ";
                }
            }


            sql_save += " INSERT OR REPLACE INTO " + Variable.T_MTRL_STD + " "
                        + " SELECT "
                        + "  '" + val_mtrl + "',"
                        + "  '" + val_media + "',"
                        + "  '',"
                        + "  NULL,"
                        + "  NULL,"
                        + "  NULL,"
                        + "  NULL,"
                        + "  NULL,"
                        + "  NULL,"
                        + "  (SELECT REMARKS FROM " + Variable.T_MTRL_STD + " WHERE MTRL_CODE = '" + val_mtrl + "' AND MTRL_MEDIA = '" + val_media + "'),"
                        + "  (SELECT SORT_ORDER FROM " + Variable.T_MTRL_STD + " WHERE MTRL_CODE = '" + val_mtrl + "' AND MTRL_MEDIA = '" + val_media + "'),"
                        + "  'N',"
                        + "  (SELECT REG_DATE FROM " + Variable.T_MTRL_STD + " WHERE MTRL_CODE = '" + val_mtrl + "' AND MTRL_MEDIA = '" + val_media + "'),"
                        + "  '" + DateTime.Now.ToString("yyyy-MM-dd") + "';";

            sql_save += " INSERT OR REPLACE INTO " + Variable.T_MTRL_OPIN + " "
                      + " SELECT "
                      + "  '" + val_mtrl + "',"
                      + "  '" + val_media + "',"
                      + "  NULL,"
                      + "  NULL,"
                      + "  NULL,"
                      + "  NULL,"
                      + "  NULL,"
                      + "  NULL,"
                      + "  NULL,"
                      + "  NULL,"
                      + "  NULL,"
                      + "  NULL,"
                      + "  (SELECT REMARKS FROM " + Variable.T_MTRL_OPIN + " WHERE MTRL_CODE = '" + val_mtrl + "' AND MTRL_MEDIA = '" + val_media + "'),"
                      + "  (SELECT SORT_ORDER FROM " + Variable.T_MTRL_OPIN + " WHERE MTRL_CODE = '" + val_mtrl + "' AND MTRL_MEDIA = '" + val_media + "'),"
                      + "  'N',"
                      + "  (SELECT REG_DATE FROM " + Variable.T_MTRL_OPIN + " WHERE MTRL_CODE = '" + val_mtrl + "' AND MTRL_MEDIA = '" + val_media + "'),"
                      + "  '" + DateTime.Now.ToString("yyyy-MM-dd") + "';";

            conn.SaveQuery(sql_save);
        }

        private string fn_FindClsACode(string code)
        {
            string sql_list = "SELECT SORT_ORDER FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CLS_A' AND MTRL_CLS_A = '" + code + "'";
            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);
            return ds_list.Tables[0].Rows[0][0].ToString();
        }

        private string fn_FindSortOrderMax(string md, string cls_a, string cls_b, string cls_md)
        {
            string sql_list = "SELECT IFNULL(MAX(CAST(SORT_ORDER AS INTEGER)), 0) + 1 FROM " + Variable.T_MTRL_INF + " WHERE MODULE = '" + md + "' AND MTRL_CLS_A LIKE '%" + cls_a + "%' AND MTRL_CLS_B LIKE '%" + cls_b + "%' AND MTRL_MEDIA LIKE '%" + cls_md + "%'";
            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);
            return ds_list.Tables[0].Rows[0][0].ToString();
        }

        private string fn_FindMtrlCode(string gp, string code, string mtrl_cls_a, string mtrl_cls_b)
        {
            string sql_list = "";
            DataSet ds_list;
            string mtrl_code = code;
            string mtrl_num = "";

            if (gp == Variable.MTRL_CD && code == "")
            {
                sql_list = " SELECT * FROM " + Variable.T_MTRL_INF
                         + " WHERE MODULE = '" + gp + "' AND MTRL_CLS_A = '" + mtrl_cls_a + "' AND MTRL_CLS_B = '" + mtrl_cls_b + "' ";
                ds_list = (DataSet)conn.LoadQuery(sql_list);
                mtrl_num = (ds_list.Tables[0].Rows.Count + 1).ToString().PadLeft(3, '0');
                mtrl_code = mtrl_cls_a + mtrl_cls_b.PadLeft(2, '0') + mtrl_num;
            }
            return mtrl_code;
        }

        private void fn_SetLable(Label label, string str)
        {
            if (!new_flag) return;
            label.Text = str;
            label.Visible = true;
        }

        private void Btn_Apply_Click(object sender, EventArgs e)
        {
            // Validation 처리
            if (fn_Validation(new_flag))
            {
                fn_SaveData();
                DialogResult = DialogResult.Yes;
                this.Close();
            }
        }

        private void Btn_Close_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.No;
            this.Close();
        }

        private void comboBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ComboBox box = (ComboBox)sender;
            if (box.SelectedIndex == 0) { return; }

            string sql_list = "";
            DataSet ds_list;

            // ComboBox 설정: 분류
            if (box.Name == comboBox_GA.Name)
            {
                sql_list = " SELECT MTRL_CLS_B, DESC_KOR, "
                         + "  (SELECT SORT_ORDER FROM " + Variable.T_MTRL_INF + " WHERE MODULE = '" + Variable.MTRL_GA + "' AND MTRL_CLS_A = M.MTRL_CLS_A) AS CLS_A_CODE, "
                         + "  (SELECT MAX(CAST(SORT_ORDER AS INTEGER)) + 1 FROM " + Variable.T_MTRL_INF + " WHERE MODULE = M.MODULE AND MTRL_CLS_A = M.MTRL_CLS_A) AS CLS_B_CODE "
                         + " FROM " + Variable.T_MTRL_INF + " M "
                         + " WHERE MODULE = 'MTRL_CLS_B' AND DEL_FLAG = 'N' "
                         + "  AND MTRL_CLS_A LIKE '%" + comboBox_GA.SelectedValue + "%' "
                         + " ORDER BY CAST(SORT_ORDER AS INTEGER)";
                ds_list = (DataSet)conn.LoadQuery(sql_list);
                new WinFormHelper.Control.ComboBoxHelper(comboBox_GB, ds_list, "MTRL_CLS_B", "DESC_KOR", "선택");

                // 분류코드 자동생성
                string clsa_code = fn_FindClsACode(comboBox_GA.SelectedValue.ToString());
                string clsb_code = fn_FindSortOrderMax(Variable.MTRL_GB, comboBox_GA.SelectedValue.ToString(), null, null);
                clsb_code = clsb_code.PadLeft(2, '0');
                textBox_GB.Text = clsa_code + clsb_code;
                textBox_CD.Text = "";
            }

            // ComboBox 설정: 시료선택 후 물질명 반영
            
            if (box.Name == comboBox_GB.Name)
            {
                string mtrl_cls_a = comboBox_GA.SelectedValue.ToString();
                string mtrl_cls_b = comboBox_GB.SelectedValue.ToString();
                textBox_CD.Text = fn_FindMtrlCode(group_code, mtrl_code, mtrl_cls_a, mtrl_cls_b);
            }

            //if(box.Name == comboBox_MD.Name)
            //{
            //    sql_list = " SELECT MTRL_CODE, DESC_KOR FROM " + Variable.T_MTRL_INF + " M "
            //             + " WHERE MODULE = 'MTRL_CODE' AND MTRL_CLS_A = '" + comboBox_GA.SelectedValue + "' AND MTRL_CLS_B = '" + comboBox_GB.SelectedValue + "' AND MTRL_MEDIA = '" + comboBox_MD.SelectedValue + "' "
            //             + "  AND MTRL_CODE NOT IN (SELECT MTRL_CODE FROM " + Variable.T_MTRL_OPIN + ") ";
            //    ds_list = (DataSet)conn.LoadQuery(sql_list);
            //    new WinFormHelper.Control.ComboBoxHelper(comboBox_MN, ds_list, "MTRL_CODE", "DESC_KOR", "선택");
            //}
        }
    }
}
