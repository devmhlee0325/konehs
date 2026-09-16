using DevExpress.XtraEditors;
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
    public partial class FS_LoginForm : Form
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private string str_id = "";
        private string str_pw = "";

        public FS_LoginForm()
        {
            InitializeComponent();

            // 초기값 입력
            str_id = textBox_ID.Text;
            str_pw = textBox_PW.Text;

            // 폰트 설정
            textBox_ID.ForeColor = Color.Gray;
            textBox_PW.ForeColor = Color.Gray;
        }

        private void FS_LoginForm_Load(object sender, EventArgs e)
        {
            // 이벤트 정의
            //textBox_ID.Click += new EventHandler(textbox_ID_Enter);
            //textBox_ID.Enter += new EventHandler(textbox_ID_Enter);
            textBox_PW.Enter += new EventHandler(textbox_PW_Enter);
            textBox_ID.KeyPress += new KeyPressEventHandler(textbox_Enter);
            textBox_PW.KeyPress += new KeyPressEventHandler(textbox_Enter);
            Image_Login.Click += new EventHandler(Image_Login_Click);
            Image_Exit.Click += new EventHandler(Image_Exit_Click);
            pictureBox_User.Click += new EventHandler(pictureBox_User_Click);

            // Form 명칭
            this.Text = "KoNEHS 로그인";

            // 컨트롤 설정
            
            new WinFormHelper.Control.TextBoxHelper().Hint(textBox_PW, "비밀번호");

            // FORM MOVE 관련
            new WinFormHelper.Event.FormMoveHelper(this, Image_Header);
                        
            checkEdit1.Checked = Properties.Settings.Default.IS_SAVE_ID;
            if(checkEdit1.Checked)
                textBox_ID.Text = Properties.Settings.Default.LOGIN_ID;
            else
                new WinFormHelper.Control.TextBoxHelper().Hint(textBox_ID, "아이디");
        }

        private bool Validation_Login()
        {
            // 빈칸 검증
            if (textBox_ID.Text.Trim() == "" || textBox_ID.Text.Trim() == str_id) { MessageBox.Show("아이디를 입력하세요", "알림"); return false; }
            if (textBox_PW.Text.Trim() == "" || textBox_PW.Text.Trim() == str_pw) { MessageBox.Show("비밀번호를 입력하세요", "알림"); return false; }

            // 계정 검증
            string sql_login = "SELECT USER_ID, PASSWORD, DEL_FLAG FROM Z_USER_MST WHERE USER_ID = '" + textBox_ID.Text.Trim() + "' COLLATE NOCASE AND DEL_FLAG = 'N' ";
            DataSet ds_login = (DataSet)conn.LoadQuery(sql_login);
            if (ds_login.Tables[0].Rows.Count == 0) { MessageBox.Show("일치하는 계정이 없습니다", "알림"); return false; }
            if (ds_login.Tables[0].Rows[0]["PASSWORD"].ToString() != textBox_PW.Text.Trim()) { MessageBox.Show("비밀번호가 맞지 않습니다", "알림"); return false; }

            return true;
        }

        private void pictureBox_User_Click(object sender, EventArgs e)
        {
            if (Validation_Login())
            {
                DialogResult dr = new FS_LoginAccount().ShowDialog();
                if (dr == DialogResult.Yes)
                {
                    if (checkEdit1.Checked)
                        Properties.Settings.Default.LOGIN_ID = textBox_ID.Text;
                    else
                        Properties.Settings.Default.LOGIN_ID = "";

                    Properties.Settings.Default.IS_SAVE_ID = checkEdit1.Checked;
                    Properties.Settings.Default.Save();

                    DialogResult = DialogResult.Yes;
                    this.Close();
                }
            }
        }

        private void Image_Login_Click(object sender, EventArgs e)
        {
            if (Validation_Login())
            {
                if(checkEdit1.Checked)                
                    Properties.Settings.Default.LOGIN_ID = textBox_ID.Text; 
                else
                    Properties.Settings.Default.LOGIN_ID = "";

                Properties.Settings.Default.IS_SAVE_ID = checkEdit1.Checked;
                Properties.Settings.Default.Save();

                DialogResult = DialogResult.Yes;
                this.Visible = false;
            }
        }

        private void Image_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textbox_ID_Enter(object sender, EventArgs e)
        {
            textBox_ID.Clear();
            textBox_ID.ForeColor = Color.Black;
        }

        private void textbox_PW_Enter(object sender, EventArgs e)
        {
            textBox_PW.Clear();
            textBox_PW.ForeColor = Color.Black;
            textBox_PW.PasswordChar = '●';
        }

        private void textbox_Enter(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r') { Image_Login_Click(sender, e); }
        }
    }
}
