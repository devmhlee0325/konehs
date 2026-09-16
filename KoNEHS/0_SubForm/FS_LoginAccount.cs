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
    public partial class FS_LoginAccount : Form
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        public FS_LoginAccount()
        {
            InitializeComponent();
        }

        private void FS_LoginAccount_Load(object sender, EventArgs e)
        {
            // 이벤트 처리
            Btn_Update.Click += new EventHandler(Btn_Update_Click);
            Btn_Close.Click += new EventHandler(Btn_Close_Click);
            textBox_ID.KeyPress += new KeyPressEventHandler(textbox_Enter);
            textBox_PW.KeyPress += new KeyPressEventHandler(textbox_Enter);

            // PASSWORD BOX
            textBox_PW.PasswordChar = '●';

            // 계정정보 호출
            DataSet ds = (DataSet)conn.LoadQuery("SELECT USER_ID, PASSWORD FROM Z_USER_MST WHERE DEL_FLAG = 'N'");
            textBox_ID.Text = ds.Tables[0].Rows[0]["USER_ID"].ToString();
            textBox_PW.Text = ds.Tables[0].Rows[0]["PASSWORD"].ToString();

            // 포커스
            this.ActiveControl = textBox_ID;
        }

        private void fn_SaveAccount()
        {
            string sql_save = "DELETE FROM Z_USER_MST; " 
                            + "INSERT OR REPLACE INTO Z_USER_MST VALUES('" + textBox_ID.Text + "', '" + textBox_PW.Text + "', '', 'Y', 'N');";
            conn.SaveQuery(sql_save);

            MessageBox.Show("반영되었습니다", "알림");
        }

        private void Btn_Update_Click(object sender, EventArgs e)
        {
            fn_SaveAccount();
            DialogResult = DialogResult.Yes;
            this.Close();
        }

        private void Btn_Close_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.No;
            this.Close();
        }

        private void textbox_Enter(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r') { Btn_Update_Click(sender, e); }
        }
    }
}
