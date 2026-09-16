using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SQLiteHelper
{
    public class Variable
    {
        // DATABASE PATH 관련
        public static string DB_NAME { get; set; }
        public static string USE_DB_PATH { get; set; }
        public static string USE_DB_SOURCE { get; set; }
        public static string SYS_DB_PATH { get; set; }
        public static string SYS_DB_SOURCE { get; set; }

        // DATABASE CONNECT 관련
        public static string ConnectionPath { get; set; }
        public static bool DB_PASSWORD_FLAG { get; set; }
        public static string DB_PASSWORD_Y { get; set; }
        public static string DB_PASSWORD_N { get; set; }

        // DATABASE 저장 테이블 목록
        public static string[] STORE_TABLE { get; set; }
    }
}
