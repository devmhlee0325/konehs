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
    public partial class FM_Main : Form
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        public P_StartImage P_START;
        public P_AddSource P_ADDSOURCE;
        public P_SetReport P_SETREPORT;
        public P_OutReport P_OUTREPORT;
        public P_StatsResult P_STATS;

        public FM_Main()
        {
            InitializeComponent();

            // DevExpress 초기화
            new DevExpressHelper.Loading(this);
        }

        private void FM_Main_Load(object sender, EventArgs e)
        {
            // 시작 이미지
            fn_PageView(0);

            // 투명화
            pictureBox_Logo.Parent = Img_TopLogo;
            TopImgBtn01.Parent = Img_TopLine;
            TopImgBtn02.Parent = Img_TopLine;
            TopImgBtn03.Parent = Img_TopLine;
            TopImgBtn04.Parent = Img_TopLine;
            label_Menu01.Parent = TopImgBtn01;
            label_Menu02.Parent = TopImgBtn02;
            label_Menu03.Parent = TopImgBtn03;
            label_Menu04.Parent = TopImgBtn04;
            label_Menu01.Size = new Size(135, 20);
            label_Menu02.Size = new Size(135, 20);
            label_Menu03.Size = new Size(135, 20);
            label_Menu04.Size = new Size(135, 20);
            TopImgBtn01.Location = new Point(TopImgBtn01.Location.X - 500, TopImgBtn01.Location.Y);
            TopImgBtn02.Location = new Point(TopImgBtn02.Location.X - 500, TopImgBtn01.Location.Y);
            TopImgBtn03.Location = new Point(TopImgBtn03.Location.X - 500, TopImgBtn01.Location.Y);
            TopImgBtn04.Location = new Point(TopImgBtn04.Location.X - 500, TopImgBtn01.Location.Y);
            label_Menu01.Location = new Point(10, 11);
            label_Menu02.Location = new Point(10, 11);
            label_Menu03.Location = new Point(10, 11);
            label_Menu04.Location = new Point(10, 11);

            pictureBox_Logo.Click += new EventHandler(ImageLogo_Click);
            TopImgBtn01.Click += new EventHandler(TopImgBtn_Click); label_Menu01.Click += new EventHandler(TopLabel_Click);
            TopImgBtn02.Click += new EventHandler(TopImgBtn_Click); label_Menu02.Click += new EventHandler(TopLabel_Click);
            TopImgBtn03.Click += new EventHandler(TopImgBtn_Click); label_Menu03.Click += new EventHandler(TopLabel_Click);
            TopImgBtn04.Click += new EventHandler(TopImgBtn_Click); label_Menu04.Click += new EventHandler(TopLabel_Click);
        }

        public void Init() { fn_PageView(0); }

        private void Init_MenuDesign()
        {
            // TopMenu 초기화
            PictureBox[] boxs = new PictureBox[] { TopImgBtn01, TopImgBtn02, TopImgBtn03, TopImgBtn04 };
            Label[] labels = new Label[] { label_Menu01, label_Menu02, label_Menu03, label_Menu04 };
            for (int row = 0; row < boxs.Length; row++)
            {
                boxs[row].Image = Properties.Resources.bg_gnb_off;
                labels[row].Font = new Font("맑은 고딕", 10F, FontStyle.Regular);
                labels[row].ForeColor = Color.FromArgb(208, 255, 209);
            }
        }

        private void fn_PageView(int page)
        {
            if (page == 0) { P_START = new P_StartImage(); new WinFormHelper.Control.PanelHelper(this, Panel_Main, P_START); }
            if (page == 1) { P_ADDSOURCE = new P_AddSource(); new WinFormHelper.Control.PanelHelper(this, Panel_Main, P_ADDSOURCE); }
            if (page == 2) { P_SETREPORT = new P_SetReport(); new WinFormHelper.Control.PanelHelper(this, Panel_Main, P_SETREPORT); }
            if (page == 3) { P_OUTREPORT = new P_OutReport(); new WinFormHelper.Control.PanelHelper(this, Panel_Main, P_OUTREPORT); }
            if (page == 4) { P_STATS = new P_StatsResult(); new WinFormHelper.Control.PanelHelper(this, Panel_Main, P_STATS); }

            Init_MenuDesign();
        }

        private void ImageLogo_Click(object sender, EventArgs e)
        {
            fn_PageView(0);
        }

        private void TopImgBtn_Click(object sender, EventArgs e)
        {
            PictureBox box = (PictureBox)sender;

            if (box.Name == TopImgBtn01.Name) { fn_PageView(1); }
            if (box.Name == TopImgBtn02.Name) { fn_PageView(2); }
            if (box.Name == TopImgBtn03.Name) { fn_PageView(3); }
            if (box.Name == TopImgBtn04.Name) { fn_PageView(4); }

            // 클릭 이벤트
            TopImgBtn_ClickDesign(sender, e);
        }

        private void TopLabel_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            TopImgBtn_Click(label.Parent, e);
        }

        private void TopImgBtn_ClickDesign(object sender, EventArgs e)
        {
            PictureBox box = (PictureBox)sender;
            Label label = (Label)box.Controls[0];

            box.Image = Properties.Resources.bg_gnb_on;
            label.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(255, 255, 255);
        }
    }
}
