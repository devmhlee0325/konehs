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
    public partial class FS_EditSurveyStage : Form
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        string STAGE_CODE;

        public FS_EditSurveyStage(string code)
        {
            InitializeComponent();

            STAGE_CODE = code;
        }

        private void FS_EditSurveyStage_Load(object sender, EventArgs e)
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

            if (STAGE_CODE == null) { STAGE_CODE = new Fn_CodeManager().CreateStageCode(); } // new code 생성
            label_Code.Text = STAGE_CODE;

            sql_list = "SELECT CODE, DESC_KOR FROM " + Variable.T_CD_MST + " WHERE MODULE = 'SRVY_STAGE' AND CODE = '" + STAGE_CODE + "'";
            DataSet ds = (DataSet)conn.LoadQuery(sql_list);
            if (ds.Tables[0].Rows.Count == 0) { return; }
            textBox_Name.Text = ds.Tables[0].Rows[0]["DESC_KOR"].ToString();
        }

        private void Btn_Apply_Click(object sender, EventArgs e)
        {
            string sql_save = "";
            sql_save = " INSERT OR REPLACE INTO " + Variable.T_CD_MST + " (MODULE, CODE, DESC_KOR, DEL_FLAG, REG_DATE, UPD_DATE) "
                     + " SELECT "
                     + "  'SRVY_STAGE', "
                     + "  '" + STAGE_CODE + "', "
                     + "  '" + textBox_Name.Text.Trim() + "', "
                     + "  'N', "
                     + "  (SELECT REG_DATE FROM " + Variable.T_CD_MST + " WHERE MODULE = 'SRVY_STAGE' AND CODE = '" + STAGE_CODE + "'), "
                     + "  STRFTIME('%Y-%m-%d', 'NOW', 'LOCALTIME') ";
            conn.SaveQuery(sql_save);

            DialogResult = DialogResult.Yes;
            this.Close();
        }

        private void Btn_Close_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.No;
            this.Close();
        }
    }
}
