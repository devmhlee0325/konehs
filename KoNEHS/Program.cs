using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Data.SQLite;

namespace KoNEHS
{
    static class Program
    {
        // 경로 관련
        public static string RESOURCE_DIR = "../../Database/";
        public static string RESOURCE_SYS_DIR = "../System/Database/";
        public static string RESOURCE_IMG_DIR = "../Upload/Images/";

        // DATABASE 관련
        public static string DATABASE_NAME = "KoNEHS_v2.db";
        public static string DATABASE_SOURCE = "Data Source=" + Application.StartupPath + "/" + Program.RESOURCE_DIR + Program.DATABASE_NAME + ";";
        public static string DATABASE_SYSTEM = "Data Source=" + Application.StartupPath + "/" + Program.RESOURCE_SYS_DIR + Program.DATABASE_NAME + ";";
        public static string DATABASE_PASSWORD_Y = "REDACTED";
        public static string DATABASE_PASSWORD_N = "";
#if DEBUG
        public static bool DATABASE_PASSWORD_FLAG = false;
#else
        public static bool DATABASE_PASSWORD_FLAG = true;
#endif

        /// <summary>
        /// 해당 애플리케이션의 주 진입점입니다.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // DLL 관련내용 입력
            InputVariable();

            // DB 검색: 버전 1.0.0 이후에는 DBUpdate 사용
            //new SQLiteHelper.SQLiteCopyDB().DBCopy();
            //new SQLiteHelper.SQLiteCopyDB().DBUpdate();
            new SQLiteHelper.SQLiteUpdateDB().DBUpdate();

            // 로그인 처리
#if DEBUG
            Application.Run(new FM_Main());
#else
                        DialogResult dr = new FS_LoginForm().ShowDialog();
                        if (dr == DialogResult.Yes) { Application.Run(new FM_Main()); }
#endif
        }

        static void InputVariable()
        {
            // Database 관련내용 입력
            SQLiteHelper.Variable.DB_NAME = DATABASE_NAME;
            SQLiteHelper.Variable.USE_DB_PATH = RESOURCE_DIR;
            SQLiteHelper.Variable.USE_DB_SOURCE = "Data Source=" + Application.StartupPath + "/" + Program.RESOURCE_DIR + @"\" + DATABASE_NAME + ";";
            SQLiteHelper.Variable.SYS_DB_PATH = RESOURCE_SYS_DIR;
            SQLiteHelper.Variable.SYS_DB_SOURCE = "Data Source=" + Application.StartupPath + "/" + Program.RESOURCE_SYS_DIR + @"\" + DATABASE_NAME + ";";
            SQLiteHelper.Variable.ConnectionPath = SQLiteHelper.Variable.USE_DB_SOURCE;
            SQLiteHelper.Variable.DB_PASSWORD_FLAG = DATABASE_PASSWORD_FLAG;
            SQLiteHelper.Variable.DB_PASSWORD_Y = "REDACTED";
            SQLiteHelper.Variable.DB_PASSWORD_N = "";
            SQLiteHelper.Variable.STORE_TABLE = new string[] { Variable.T_CD_MST, Variable.T_MTRL_OPIN, Variable.T_MTRL_INF, Variable.T_MTRL_STD, Variable.T_RPT_MST };

            // SPREAD 관련내용 입력
            SpreadHelper.Variable.BACKCOLOR_CORNER = System.Drawing.Color.GhostWhite;
            SpreadHelper.Variable.BACKCOLOR_COLUMN = System.Drawing.Color.GhostWhite; //System.Drawing.Color.SteelBlue;
            SpreadHelper.Variable.FORECOLOR_COLUMN = System.Drawing.Color.Black;
            SpreadHelper.Variable.BACKCOLOR_CHECKROW = System.Drawing.Color.Honeydew;
            SpreadHelper.Variable.BACKCOLOR_ROW = System.Drawing.Color.White;
            SpreadHelper.Variable.FORECOLOR_ROW = System.Drawing.Color.Black;
            //SpreadHelper.Variable.FONT_COLUMN = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            //SpreadHelper.Variable.FONT_ROW = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            SpreadHelper.Variable.FONT_CELL = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
        }
    }

    [SQLiteFunction("significant", 2, FunctionType.Scalar)]
    public class SQLiteSignificantExtension : SQLiteFunction
    {
        public override object Invoke(object[] args)
        {
            // 변수 설정
            double value = 0; int digit = 0;

            // 예외처리: 형식이 맞지 않으면 NULL 반환
            try { value = Convert.ToDouble(args[0]); } catch { return null; }
            try { digit = Convert.ToInt32(args[1]); } catch { return value; }

            // 유효자리수 처리
            double scale = Math.Pow(10, Math.Floor(Math.Log10(Math.Abs(value))) + 1);

            //scale = 0 일 때 예외처리 필요
            double calValue = 0;

            if (scale == 0)
                calValue = 0;
            else
                calValue = scale * Math.Round(value / scale, digit);

            return Convert.ToDecimal(calValue);
        }
    }
}
