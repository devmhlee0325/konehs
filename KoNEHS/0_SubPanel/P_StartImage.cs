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
    public partial class P_StartImage : UserControl
    {
        public P_StartImage()
        {
            InitializeComponent();
        }

        private void P_StartImage_Load(object sender, EventArgs e)
        {
            // 투명화
            label_VersionInfo.Parent = this.pictureBox_Start;
            label_VersionDate.Parent = this.pictureBox_Start;

            // 버전정보 계산
            System.Version assemblyVersion = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
            DateTime buildDate = new DateTime(2000, 1, 1).AddDays(assemblyVersion.Build).AddSeconds(assemblyVersion.Revision * 2);

            // 버전정보, 날짜 출력
            label_VersionInfo.Text = "Version " + assemblyVersion.ToString() + "";
            label_VersionDate.Text = "Last Build " + buildDate.ToString("yyyy.MM.dd") + "";
        }

        protected override CreateParams CreateParams { get { CreateParams cp = base.CreateParams; cp.ExStyle |= 0x02000000; return cp; } }  // 탭 부분 깜빡임 제거
    }
}
