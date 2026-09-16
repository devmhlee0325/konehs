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
    public partial class P_SetReport : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private FM_Main fm_main;
        private P1_SetCode P1_SETCODE;
        private P1_SetMaterial P1_SETMTRL;
        private P1_SetOpinion P1_SETOPIN;
        private P1_SetMeasureList P1_SETMSR;
        private P1_SetReport P1_SETRPT;

        private int now_page = 3;
        private int now_tab = 1;

        public P_SetReport()
        {
            InitializeComponent();
        }

        private void P_SetReport_Load(object sender, EventArgs e)
        {
            // 상위 Form 지정
            fm_main = (FM_Main)ParentForm;

            // 모든메뉴 초기화
            Init_Menu();

            // 초기 페이지
            fn_PageView(now_page, now_tab);

            // 이벤트 추가
            LeftMenu01.Click += new EventHandler(LeftMenu_Click);
            LeftMenu02.Click += new EventHandler(LeftMenu_Click);
            LeftMenu03.Click += new EventHandler(LeftMenu_Click);
            LeftMenu0301.Click += new EventHandler(LeftMenu_Click);
            LeftMenu0302.Click += new EventHandler(LeftMenu_Click);
            LeftMenu04.Click += new EventHandler(LeftMenu_Click);
            Btn_List.Click += new EventHandler(Btn_List_Click);
            Btn_Home.Click += new EventHandler(Btn_Home_Click);

            // Control 활성/비활성
            Btn_Home.Visible = true;
            Btn_List.Visible = false;
        }

        public void GoPanel(UserControl panel)
        { 
            Btn_Home.Visible = false; 
            Btn_List.Visible = true; 
            new WinFormHelper.Control.PanelHelper(this.ParentForm, Panel_Sub1, panel); 
        }

        private void Init_Menu()
        {
            P1_SETCODE = new P1_SetCode();
            P1_SETMTRL = new P1_SetMaterial();
            P1_SETOPIN = new P1_SetOpinion();
            P1_SETMSR = new P1_SetMeasureList();
            P1_SETRPT = new P1_SetReport();
        }

        private void fn_PageView(int page, int tab = 1)
        {
            Init_Menu();
            if (page == 1) { new WinFormHelper.Control.PanelHelper(this.ParentForm, Panel_Sub1, P1_SETCODE); }
            if (page == 2) { new WinFormHelper.Control.PanelHelper(this.ParentForm, Panel_Sub1, P1_SETMTRL); }
            if (page == 3) 
            { 
                if (tab == 1) { new WinFormHelper.Control.PanelHelper(this.ParentForm, Panel_Sub1, P1_SETMSR); }
                if (tab == 2) { new WinFormHelper.Control.PanelHelper(this.ParentForm, Panel_Sub1, P1_SETOPIN); }
            }
            if (page == 4) { new WinFormHelper.Control.PanelHelper(this.ParentForm, Panel_Sub1, P1_SETRPT); }

            // Control 설정
            fn_SetControl(page, tab);

            // 버튼 디자인
            fn_LeftMenuDesign(page, tab);

            // Control 활성/비활성
            Btn_Home.Visible = true;
            Btn_List.Visible = false;
        }

        private void fn_SetControl(int page, int tab = 1)
        {
            // TITLE 설정
            if (page == 1) { label_Title.Text = LeftMenu01.Text; }
            if (page == 2) { label_Title.Text = LeftMenu02.Text; }
            if (page == 3) 
            {
                if (tab == 1) { label_Title.Text = LeftMenu0301.Text; }
                if (tab == 2) { label_Title.Text = LeftMenu0302.Text; }   
            }
            if (page == 4) { label_Title.Text = LeftMenu04.Text; }
        }

        private void fn_LeftMenuDesign(int page, int tab = 1)
        {
            // 버튼 초기화
            fn_ButtonDesign(LeftMenu01, false);
            fn_ButtonDesign(LeftMenu02, false);
            fn_ButtonDesign(LeftMenu03, false);
            fn_ButtonDesign(LeftMenu0301, false, 1);
            fn_ButtonDesign(LeftMenu0302, false, 1);
            fn_ButtonDesign(LeftMenu04, false);

            // 버튼 선택 디자인
            if (page == 1) { fn_ButtonDesign(LeftMenu01, true); }
            if (page == 2) { fn_ButtonDesign(LeftMenu02, true); }
            if (page == 3) 
            {
                fn_ButtonDesign(LeftMenu03, true);
                if (tab == 1) { fn_ButtonDesign(LeftMenu0301, true, 1); }
                if (tab == 2) { fn_ButtonDesign(LeftMenu0302, true, 1); }
            }
            if (page == 4) { fn_ButtonDesign(LeftMenu04, true); }

            // 버튼 상태 설정
            fn_LeftMenuState(9);
        }

        private void fn_ButtonDesign(DevExpress.XtraEditors.SimpleButton btn, bool flag, int depth = 0)
        {
            // MAIN CONTENTS
            if (depth == 0)
            {
                if (flag)
                {
                    btn.Appearance.BackColor = Variable.Color_LeftPoint1;
                    btn.Appearance.BackColor2 = Variable.Color_LeftPoint2;
                    btn.Appearance.ForeColor = Variable.Color_ForePoint;
                    btn.Appearance.Font = Variable.Font_LeftPoint;
                    btn.Image = Properties.Resources.ico_arrow_on;
                }
                else
                {
                    btn.Appearance.BackColor = Variable.Color_LeftBasic1;
                    btn.Appearance.BackColor2 = Variable.Color_LeftBasic2;
                    btn.Appearance.ForeColor = Variable.Color_ForeBasic;
                    btn.Appearance.Font = Variable.Font_LeftBasic;
                    btn.Image = Properties.Resources.ico_arrow_off;
                }
            }

            // SUB CONTENTS
            if (depth == 1)
            {
                if (flag)
                {
                    btn.Appearance.BackColor = Variable.Color_LeftPoint3;
                    btn.Appearance.BackColor2 = Variable.Color_LeftPoint4;
                    btn.Appearance.Font = Variable.Font_LeftPoint2;
                    btn.Image = Properties.Resources.ico_arrow_on;
                }
                else
                {
                    btn.Appearance.BackColor = Variable.Color_LeftBasic1;
                    btn.Appearance.BackColor2 = Variable.Color_LeftBasic2;
                    btn.Appearance.Font = Variable.Font_LeftBasic2;
                    btn.Image = Properties.Resources.ico_arrow_off;
                }
            }
        }

        private void fn_LeftMenuState(int page)
        {
            if (page > 0) { LeftMenu01.Enabled = true; }
            if (page > 1) { LeftMenu02.Enabled = true; }
            if (page > 2) { LeftMenu03.Enabled = true; LeftMenu0301.Enabled = true; LeftMenu0302.Enabled = true; }
            if (page > 3) { LeftMenu04.Enabled = true; }
        }

        private void LeftMenu_Click(object sender, EventArgs e)
        {
            DevExpress.XtraEditors.SimpleButton button = (DevExpress.XtraEditors.SimpleButton)sender;

            if (button.Name == LeftMenu01.Name) { now_page = 1; fn_PageView(1); }
            if (button.Name == LeftMenu02.Name) { now_page = 2; fn_PageView(2); }
            if (button.Name == LeftMenu03.Name) { now_page = 3; fn_PageView(3); }
            if (button.Name == LeftMenu0301.Name) { now_page = 3; now_tab = 1; fn_PageView(3, 1); }
            if (button.Name == LeftMenu0302.Name) { now_page = 3; now_tab = 2; fn_PageView(3, 2); }
            if (button.Name == LeftMenu04.Name) { now_page = 4; fn_PageView(4); }
        }

        private void Btn_Home_Click(object sender, EventArgs e)
        {
            fm_main.Init();
        }

        private void Btn_List_Click(object sender, EventArgs e)
        {
            fn_PageView(now_page, now_tab);
        }

        protected override CreateParams CreateParams { get { CreateParams cp = base.CreateParams; cp.ExStyle |= 0x02000000; return cp; } }  // 탭 부분 깜빡임 제거
    }
}
