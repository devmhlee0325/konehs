using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SQLiteHelper
{
    public class SQLiteSingleton
    {
        private static readonly SQLiteSingleton _instance = new SQLiteSingleton();
        private static SQLiteHelper.SQLQueryExecute conn { get; set; }
        private static string DATABASE_SOURCE { get; set; }
        private static string DATABASE_SYSTEM { get; set; }

        public struct DBConnectStruct
        {
            // PATH 관련
            public string DATABASE_USE_DIR { get; set; }
            public string DATABASE_SYS_DIR { get; set; }
            public string DATABASE_NAME { get; set; }

            // DATABASE 관련
            public bool DATABASE_PASSWORD_FLAG { get; set; }
            public string DATABASE_PASSWORD { get; set; }
        }
        public struct DBUpdateStruct
        {
            public string VersionInfoTable { get; set; }
            public string VersionInfoMajorColumn { get; set; }
            public string VersionInfoMinorColumn { get; set; }
            public string VersionInfoQueryColumn { get; set; }
            public string RegUserColumn { get; set; }
            public string RegUserName { get; set; }
            public string[] StoreTables { get; set; }
        }

        /// <summary>
        /// 최초 실행시 Init(초기화) 함수 실행 할 것
        /// </summary>
        public static SQLiteSingleton Instance
        {
            get { return _instance; }
        }

        private SQLiteSingleton()
        {
            // 여기에 초기화 코드 추가
            Setup();
        }
        private void Setup()
        {

        }

        public void Init(DBConnectStruct connStructs)
        {
            // DATABASE 관련
            DATABASE_SOURCE = $"Data Source={System.IO.Path.Combine(Environment.CurrentDirectory, connStructs.DATABASE_USE_DIR, connStructs.DATABASE_NAME)}";
            DATABASE_SYSTEM = $"Data Source={System.IO.Path.Combine(Environment.CurrentDirectory, connStructs.DATABASE_SYS_DIR, connStructs.DATABASE_NAME)}";

            // SQLiteHelper 관련
            SQLiteHelper.Variable.DB_NAME = connStructs.DATABASE_NAME;
            SQLiteHelper.Variable.USE_DB_PATH = connStructs.DATABASE_USE_DIR;
            SQLiteHelper.Variable.USE_DB_SOURCE = DATABASE_SOURCE;
            SQLiteHelper.Variable.SYS_DB_PATH = connStructs.DATABASE_SYS_DIR;
            SQLiteHelper.Variable.SYS_DB_SOURCE = DATABASE_SYSTEM;
            SQLiteHelper.Variable.ConnectionPath = SQLiteHelper.Variable.USE_DB_SOURCE;
            SQLiteHelper.Variable.DB_PASSWORD_FLAG = connStructs.DATABASE_PASSWORD_FLAG;
            SQLiteHelper.Variable.DB_PASSWORD_Y = connStructs.DATABASE_PASSWORD;
            SQLiteHelper.Variable.DB_PASSWORD_N = string.Empty;

            // 연결 초기화
            conn = new SQLiteHelper.SQLQueryExecute(DATABASE_SOURCE);
        }

        public void DBUpdate(DBConnectStruct connStructs, DBUpdateStruct updateStructs)
        {
            // DB 검색
            //new SQLiteHelper.SQLiteCopyDB().DBCopy();
            //new SQLiteHelper.SQLiteCopyDB().DBUpdate();

            // SQLiteHelper 관련
            SQLiteHelper.Variable.STORE_TABLE = updateStructs.StoreTables;

            // 데이터베이스 업데이트
            SQLiteHelper.SQLiteUpdateDB initSQLite = new SQLiteHelper.SQLiteUpdateDB()
            {
                verInfoTable = updateStructs.VersionInfoTable,
                verInfoMajorColumn = updateStructs.VersionInfoMajorColumn,
                verInfoMinorColumn = updateStructs.VersionInfoMinorColumn,
                verInfoQueryColumn = updateStructs.VersionInfoQueryColumn,
                regUserColumn = updateStructs.RegUserColumn,
                regUserName = updateStructs.RegUserName
            };
            var updateDB = initSQLite.DBUpdate();
            if (updateDB.Item1 == false)
                MessageBox.Show(updateDB.Item2);
        }

        public object LoadQuery(string sql)
        {
            try
            {
                var returnVal = conn.LoadQueryTable(sql);
                return returnVal;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "SQLite Error"); }
            return new System.Data.DataTable();
        }

        public void SaveQuery(string sql)
        {
            try { conn.SaveQuery(sql); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "SQLite Error"); }
        }

        public void SaveDataTable(System.Data.DataTable dt, string tableName)
        {
            try { conn.SaveQueryDataTable(dt, tableName); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "SQLite Error"); }
        }

        public void DeleteQuery(string sql)
        {
            try { conn.SaveQuery(sql); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "SQLite Error"); }
        }

        public void UpdateQuery(string sql)
        {
            try { conn.SaveQuery(sql); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "SQLite Error"); }
        }
    }
}
