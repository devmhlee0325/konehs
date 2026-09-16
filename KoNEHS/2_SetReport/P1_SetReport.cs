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
    public partial class P1_SetReport : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        PictureBox[] picture_list;
        TextBox[] textbox_list;

        public P1_SetReport()
        {
            InitializeComponent();
        }

        private void P1_SetReport_Load(object sender, EventArgs e)
        {
            // 레포트 미리보기 초기화
            Init_SetReport();

            // 컨트롤 초기화
            Init_SetControl();

            // 컨트롤 미리보기
            Init_SetComponent();

            // 이벤트
            Btn_File01.Click += new EventHandler(Btn_File_Click);
            Btn_File02.Click += new EventHandler(Btn_File_Click);
            Btn_File03.Click += new EventHandler(Btn_File_Click);
            Btn_File04.Click += new EventHandler(Btn_File_Click);
            Btn_File05.Click += new EventHandler(Btn_File_Click);
            Btn_Text01.Click += new EventHandler(Btn_Text_Click);
            Btn_Text02.Click += new EventHandler(Btn_Text_Click);
            Btn_Text03.Click += new EventHandler(Btn_Text_Click);
            Btn_Text04.Click += new EventHandler(Btn_Text_Click);
            Btn_Text05.Click += new EventHandler(Btn_Text_Click);
        }

        private void Init_SetControl()
        {
            picture_list = new PictureBox[] { pictureBox1, pictureBox2, pictureBox3, pictureBox4, pictureBox5 };
            textbox_list = new TextBox[] { textBox1, textBox2, textBox3, textBox4, textBox5 };
        }

        private void Init_SetReport()
        {
            // 레포트 미리보기
            DevExpressHelper.Loading.Open();
            P2_ReportPreview report = new P2_ReportPreview();
            new WinFormHelper.Control.PanelHelper(this.ParentForm, panel1, report);
            DevExpressHelper.Loading.Close();
        }

        private void Init_SetComponent()
        {
            string sql_list = "";
            DataSet ds_list;

            // 레포트 관련내용 조회
            sql_list = " SELECT MODULE, REPLACE(DESC_KOR, '\n', '\r\n') AS DESC_KOR, FILE_NAME, CAST(SORT_ORDER AS INTEGER) AS SORT_ORDER "
                     + " FROM " + Variable.T_RPT_MST + "";
            ds_list = (DataSet)conn.LoadQuery(sql_list);

            // 예외처리
            if (ds_list.Tables[0].Rows.Count == 0) { return; }

            // 이미지 처리
            var dr_img = ds_list.Tables[0].Select("MODULE LIKE 'IMG%'", "SORT_ORDER");
            for (int row = 0; row < dr_img.Length; row++)
            {
                new WinFormHelper.Control.PictureBoxHelper().View(picture_list[row], Program.RESOURCE_IMG_DIR + dr_img[row].ItemArray[2].ToString());
            }
            
            // 텍스트 처리
            var dr_txt = ds_list.Tables[0].Select("MODULE LIKE 'STR%'", "SORT_ORDER");
            for (int row = 0; row < dr_txt.Length; row++)
            {
                textbox_list[row].Text = dr_txt[row].ItemArray[1].ToString();
            }
        }

        private bool fn_ImageLoad(PictureBox picture, string file_name, string module)
        {
            // 파일 불러오기 Form
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.DefaultExt = "jpg";
            openFile.Filter = "Image Files(*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
            openFile.ShowDialog();

            // 파일 불러오기 성공시
            if (openFile.FileName.Length > 0)
            {
                string new_filename = openFile.SafeFileName;
                fn_ImageClose(picture);
                new WinFormHelper.Control.PictureBoxHelper().Delete(Program.RESOURCE_IMG_DIR + "/", file_name); // 기존파일 제거
                new WinFormHelper.Control.PictureBoxHelper().Copy(Program.RESOURCE_IMG_DIR + "/", openFile.FileName, new_filename); // 지정된 폴더에 파일 복사
                new WinFormHelper.Control.PictureBoxHelper().View(picture, openFile.FileName); // 이미지, 파일명 출력

                conn.SaveQuery("UPDATE " + Variable.T_RPT_MST + " SET FILE_NAME = '" + new_filename + "' WHERE MODULE = '" + module + "'");
                return true;
            }
            return false;
        }

        private void fn_ImageClose(PictureBox picture)
        {
            //try { picture.Image.Dispose(); picture.Image = null; }
            //catch { }
            if (picture.Image != null)
            {
                picture.Image.Dispose();
                picture.Image = null;
            }
        }

        private void Btn_File_Click(object sender, EventArgs e)
        {
            DevExpress.XtraEditors.SimpleButton button = (DevExpress.XtraEditors.SimpleButton)sender;

            string sql_list = "";
            DataSet ds_list;
            bool load_flag = false;

            // 레포트 관련내용 조회
            sql_list = " SELECT MODULE, FILE_NAME "
                     + " FROM " + Variable.T_RPT_MST 
                     + " WHERE MODULE LIKE 'IMG%' "
                     + " ORDER BY CAST(SORT_ORDER AS INTEGER)";
            ds_list = (DataSet)conn.LoadQuery(sql_list);

            if (button.Name == Btn_File01.Name) { load_flag = fn_ImageLoad(picture_list[0], ds_list.Tables[0].Rows[0]["FILE_NAME"].ToString(), "IMG_TOP_MARGIN"); }
            if (button.Name == Btn_File02.Name) { load_flag = fn_ImageLoad(picture_list[1], ds_list.Tables[0].Rows[1]["FILE_NAME"].ToString(), "IMG_BTM_MARGIN"); }
            if (button.Name == Btn_File03.Name) { load_flag = fn_ImageLoad(picture_list[2], ds_list.Tables[0].Rows[2]["FILE_NAME"].ToString(), "IMG_MAIN_COVER"); }
            if (button.Name == Btn_File04.Name) { load_flag = fn_ImageLoad(picture_list[3], ds_list.Tables[0].Rows[3]["FILE_NAME"].ToString(), "IMG_SUB_COVER"); }
            if (button.Name == Btn_File05.Name) { load_flag = fn_ImageLoad(picture_list[4], ds_list.Tables[0].Rows[4]["FILE_NAME"].ToString(), "IMG_SAMPLE"); }

            if (load_flag)
            {
                // 레포트 미리보기 초기화
                Init_SetReport();
                MessageBox.Show("저장되었습니다", "알림");
            }
            
        }

        private void Btn_Text_Click(object sender, EventArgs e)
        {
            DevExpress.XtraEditors.SimpleButton button = (DevExpress.XtraEditors.SimpleButton)sender;

            if (button.Name == Btn_Text01.Name) { conn.SaveQuery("UPDATE " + Variable.T_RPT_MST + " SET DESC_KOR = '" + textBox1.Text.Replace("\r\n", "\n") + "' WHERE MODULE = 'STR_MAINTITLE1'"); }
            if (button.Name == Btn_Text02.Name) { conn.SaveQuery("UPDATE " + Variable.T_RPT_MST + " SET DESC_KOR = '" + textBox2.Text.Replace("\r\n", "\n") + "' WHERE MODULE = 'STR_MAINTITLE2'"); }
            if (button.Name == Btn_Text03.Name) { conn.SaveQuery("UPDATE " + Variable.T_RPT_MST + " SET DESC_KOR = '" + textBox3.Text.Replace("\r\n", "\n") + "' WHERE MODULE = 'STR_MAINTEXT'"); }
            if (button.Name == Btn_Text04.Name) { conn.SaveQuery("UPDATE " + Variable.T_RPT_MST + " SET DESC_KOR = '" + textBox4.Text.Replace("\r\n", "\n") + "' WHERE MODULE = 'STR_SUBTITLE'"); }
            if (button.Name == Btn_Text05.Name) { conn.SaveQuery("UPDATE " + Variable.T_RPT_MST + " SET DESC_KOR = '" + textBox5.Text.Replace("\r\n", "\n") + "' WHERE MODULE = 'STR_TELINFO'"); }

            // 레포트 미리보기 초기화
            Init_SetReport();
            MessageBox.Show("저장되었습니다", "알림");
        }
    }
}
