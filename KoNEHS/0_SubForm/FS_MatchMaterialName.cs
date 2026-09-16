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
    public partial class FS_MatchMaterialName : Form
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        string EXCEL_NAME;

        public FS_MatchMaterialName(string name)
        {
            InitializeComponent();

            EXCEL_NAME = name;
        }

        private void FS_MatchMaterialName_Load(object sender, EventArgs e)
        {
            // 컨트롤 초기화
            Init_SetControl();

            // 이벤트 적용
            Btn_Apply.Click += new EventHandler(Btn_Apply_Click);
            Btn_Close.Click += new EventHandler(Btn_Close_Click);
        }

        private void Init_SetControl()
        {
            string sql_list = "";
            DataSet ds_list;

            // 1. 엑셀 컬럼명 출력
            label_ExcelName.Text = EXCEL_NAME;

            // 2. ComboBox 초기화
            sql_list = " SELECT MTRL_CODE||','||MTRL_MEDIA AS CODE, "
                     + "  DESC_KOR||'('||(SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = M.MTRL_MEDIA)||')' AS NAME "
                     + " FROM " + Variable.T_MTRL_INF + " M "
                     + " WHERE M.MODULE = 'MTRL_CODE' "
                     + " ORDER BY (CASE WHEN M.MTRL_CLS_A = '' THEN 1 ELSE 0 END), "
                     + "  (SELECT CAST(SORT_ORDER AS INTEGER) FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CLS_A' AND MTRL_CLS_A = M.MTRL_CLS_A), M.MTRL_CLS_B, "
                     + "  (SELECT CAST(SORT_ORDER AS INTEGER) FROM " + Variable.T_CD_MST + " WHERE MODULE = 'MODULE' AND CODE = M.MODULE), M.MTRL_CODE, "
                     + "  (SELECT CAST(SORT_ORDER AS INTEGER) FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = M.MTRL_MEDIA) ";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            new WinFormHelper.Control.ComboBoxHelper(comboBox_MTRL, ds_list, "CODE", "NAME", "선택하세요");
        }

        private void Btn_Apply_Click(object sender, EventArgs e)
        {
            string sql_save = "";

            if (comboBox_MTRL.SelectedIndex == 0) { MessageBox.Show("물질을 선택하세요", "알림"); }
            else
            {
                // 물질/시료코드
                string mtrl_code = comboBox_MTRL.SelectedValue.ToString().Split(',')[0];
                string media_code = comboBox_MTRL.SelectedValue.ToString().Split(',')[1];

                // 해당 물질에 저장
                sql_save = " UPDATE " + Variable.T_MTRL_INF + " SET "
                         + "  ATTRIBUTE1 = '" + EXCEL_NAME + "' "
                         + " WHERE MODULE = 'MTRL_CODE' AND MTRL_CODE = '" + mtrl_code + "' AND MTRL_MEDIA = '" + media_code + "' ";
                conn.SaveQuery(sql_save);

                DialogResult = DialogResult.Yes;
                this.Close();
            }
        }

        private void Btn_Close_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.No;
            this.Close();
        }
    }
}
