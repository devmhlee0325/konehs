using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;

namespace KoNEHS
{
    class Variable
    {
        // Database Table Name
        public static string T_MTRL_INF = "T_MTRL_MST";
        public static string T_MTRL_STD = "T_MTRL_STD";
        public static string T_MTRL_OPIN = "T_MTRL_OPIN";
        public static string T_MTRL_MSR = "T_MTRL_MSR";
        public static string T_SRVY_FILE = "T_SRVY_FILE";
        public static string T_SRVY_INF = "T_SRVY_INF";
        public static string T_SRVY_DET = "T_SRVY_DET";
        public static string T_RPT_MST = "T_RPT_MST";
        public static string T_CD_MST = "Z_CODE_MST";

        // CODE
        public static string USE_Y = "사용";
        public static string USE_N = "사용안함";

        public static string MTRL_GA = "MTRL_CLS_A";
        public static string MTRL_GB = "MTRL_CLS_B";
        public static string MTRL_MD = "MTRL_MEDIA";
        public static string MTRL_CD = "MTRL_CODE";

        // SpreadSheet 관련
        public static string FIX_COLUMN = "FIX";

        // Design
        public static Color Color_ForeBasic = Color.Black;
        public static Color Color_ForePoint = Color.GhostWhite;
        public static Color Color_LeftBasic1 = Color.FromArgb(241, 241, 254);
        public static Color Color_LeftBasic2 = Color.FromArgb(212, 212, 229);
        public static Color Color_LeftPoint1 = Color.FromArgb(93, 176, 94); //Color.FromArgb(211, 44, 136);
        public static Color Color_LeftPoint2 = Color.FromArgb(65, 148, 66); //Color.FromArgb(178, 42, 117);
        public static Color Color_LeftPoint3 = Color.FromArgb(176, 196, 222);
        public static Color Color_LeftPoint4 = Color.FromArgb(175, 208, 223);

        public static Font Font_LeftBasic = new Font("맑은 고딕", 9.75F, FontStyle.Regular);
        public static Font Font_LeftPoint = new Font("맑은 고딕", 9.75F, FontStyle.Bold);
        public static Font Font_LeftBasic2 = new Font("맑은 고딕", 9F, FontStyle.Regular);
        public static Font Font_LeftPoint2 = new Font("맑은 고딕", 9F, FontStyle.Bold);

        public static string OUTPUT_DIR = System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "..", "Output");
    }
}
