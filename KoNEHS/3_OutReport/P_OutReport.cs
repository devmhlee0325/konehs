using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KoNEHS._3_OutReport.P2_ResultDetailFactory;

namespace KoNEHS
{
    public partial class P_OutReport : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private FM_Main fm_main;

        private P1_ResultList P1_RESULTLIST;
        private P1_Preview P1_PREVREPORT;

        private int now_page = 1;

        private string FILE_NO { get; set; }
        private string SRVY_ID { get; set; }

        public P_OutReport()
        {
            InitializeComponent();
        }

        private void P_OutReport_Load(object sender, EventArgs e)
        {
            // 상위 Form 지정
            fm_main = (FM_Main)ParentForm;

            // 모든메뉴 초기화
            Init_Menu();

            // 초기 페이지
            fn_PageView(now_page);

            // 이벤트 추가
            LeftMenu01.Click += new EventHandler(LeftMenu_Click);
            Btn_List.Click += new EventHandler(Btn_List_Click);
            Btn_Home.Click += new EventHandler(Btn_Home_Click);

            // Control 활성/비활성
            Btn_Home.Visible = true;
            Btn_List.Visible = false;
        }

        public void GoPanel(UserControl panel, int page)
        {
            Btn_Home.Visible = false; Btn_List.Visible = true;
            new WinFormHelper.Control.PanelHelper(this.ParentForm, Panel_Sub1, panel);
            fn_LeftMenuDesign(page);
        }

        private void Init_Menu()
        {
            P1_RESULTLIST = new P1_ResultList();
            P1_PREVREPORT = new P1_Preview();
        }

        private void fn_PageView(int page)
        {
            if (page == 1) { new WinFormHelper.Control.PanelHelper(this.ParentForm, Panel_Sub1, P1_RESULTLIST); Btn_Home.Visible = true; Btn_List.Visible = false; }
            if (page == 2) { new WinFormHelper.Control.PanelHelper(this.ParentForm, Panel_Sub1, P1_PREVREPORT); Btn_Home.Visible = false; Btn_List.Visible = true; }

            // Control 설정
            fn_SetControl(page);

            // 버튼 디자인
            fn_LeftMenuDesign(page);
        }

        private void fn_SetControl(int page)
        {
            // TITLE 설정
            if (page == 1) { label_Title.Text = LeftMenu01.Text; }
            if (page == 2) { label_Title.Text = LeftMenu02.Text; }
        }

        private void fn_LeftMenuDesign(int page)
        {
            // 버튼 초기화
            DevExpress.XtraEditors.SimpleButton[] buttons = new DevExpress.XtraEditors.SimpleButton[] { LeftMenu01, LeftMenu02 };
            for (int row = 0; row < buttons.Length; row++)
            {
                buttons[row].Appearance.BackColor = Variable.Color_LeftBasic1;
                buttons[row].Appearance.BackColor2 = Variable.Color_LeftBasic2;
                buttons[row].Appearance.ForeColor = Variable.Color_ForeBasic;
                buttons[row].Appearance.Font = Variable.Font_LeftBasic;
                buttons[row].Image = Properties.Resources.ico_arrow_off;
            }

            // 버튼 선택 디자인
            switch (page)
            {
                case 1:
                    buttons[0].Appearance.BackColor = Variable.Color_LeftPoint1;
                    buttons[0].Appearance.BackColor2 = Variable.Color_LeftPoint2;
                    buttons[0].Appearance.ForeColor = Variable.Color_ForePoint;
                    buttons[0].Appearance.Font = Variable.Font_LeftPoint;
                    buttons[0].Image = Properties.Resources.ico_arrow_on;
                    break;
                case 2:
                    buttons[1].Appearance.BackColor = Variable.Color_LeftPoint1;
                    buttons[1].Appearance.BackColor2 = Variable.Color_LeftPoint2;
                    buttons[1].Appearance.ForeColor = Variable.Color_ForePoint;
                    buttons[1].Appearance.Font = Variable.Font_LeftPoint;
                    buttons[1].Image = Properties.Resources.ico_arrow_on;
                    break;
            }

            // 버튼 상태 설정
            fn_LeftMenuState(9);
        }

        private void fn_LeftMenuState(int page)
        {
            if (page > 0) { LeftMenu01.Enabled = true; }
            if (page > 1) { LeftMenu02.Enabled = true; }
        }

        private void LeftMenu_Click(object sender, EventArgs e)
        {
            DevExpress.XtraEditors.SimpleButton button = (DevExpress.XtraEditors.SimpleButton)sender;

            if (button.Name == LeftMenu01.Name) { fn_PageView(1); }
            if (button.Name == LeftMenu02.Name) { fn_PageView(2); }
        }

        private void Btn_List_Click(object sender, EventArgs e)
        {
            //var result = MessageBox.Show("데이터 수정을 취소하시")

            var state = ResultDetailFactory.GetState();

            if (state.GetType() == typeof(TextBoxResultDetail))
            {
                var result = MessageBox.Show("데이터 수정을 취소하시겠습니까?", "[알림]", MessageBoxButtons.YesNo);
                if(result == DialogResult.Yes)
                    fn_PageView(1);
            }
            else
                fn_PageView(1);
        }

        private void Btn_Home_Click(object sender, EventArgs e)
        {
            fm_main.Init();
        }

        protected override CreateParams CreateParams { get { CreateParams cp = base.CreateParams; cp.ExStyle |= 0x02000000; return cp; } }  // 탭 부분 깜빡임 제거
    }
}
