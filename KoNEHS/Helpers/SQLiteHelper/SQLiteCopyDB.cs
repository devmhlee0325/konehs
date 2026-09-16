using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using System.Data;
using System.Windows.Forms;

namespace SQLiteHelper
{
    public class SQLiteUpdateDB
    {
        // DB 연결
        SQLQueryExecute conn_use;
        SQLQueryExecute conn_sys;

        /// <summary>버전관리 테이블 명칭</summary>
        public string verInfoTable { get; set; } = "Z_VERSION_INFO";
        /// <summary>버전관리 테이블 메인버전 컬럼 명칭</summary>
        public string verInfoMajorColumn { get; set; } = "VERSION";
        /// <summary>버전관리 테이블 상세버전 컬럼 명칭</summary>
        public string verInfoMinorColumn { get; set; } = "VERSION_NO";
        /// <summary>버전관리 테이블 쿼리문 컬럼 명칭</summary>
        public string verInfoQueryColumn { get; set; } = "STR_QUERY";
        /// <summary>사용자 변경 컬럼 명칭</summary>
        public string regUserColumn { get; set; } = "FRST_REG_USR";
        /// <summary>시스템 사용자 이름</summary>
        public string regUserName { get; set; } = "USER";

        /// <summary>
        /// System Database/Use Database 비교
        /// </summary>
        public SQLiteUpdateDB()
        {
            // DB 연결
            conn_use = new SQLQueryExecute(Variable.USE_DB_SOURCE);
            conn_sys = new SQLQueryExecute(Variable.SYS_DB_SOURCE);
        }

        /// <summary>
        /// Database 버전 비교
        /// </summary>
        public (bool, string) DBUpdate()
        {
            CopyDatabase();

            // SYSTEM 테이블에 VERSION 정보 비교
            // SYSTEM 테이블보다 VERSION 정보 적거나, 버전이 낮으면 DB 전체 교체
            if (CompareDatabaseVersionClear() == false)
            {
                // 안정적인 실행을 위해 데이터베이스 초기화가 필요합니다\n데이터베이스 초기화를 진행하시겠습니까?\n\n(주의: 이전에 저장한 정보들은 저장되지 않습니다)
                // 안정적인 실행을 위해 데이터베이스 업데이트가 필요합니다\n데이터베이스 업데이트를 실행하시겠습니까?\n\n(이전에 저장한 정보들은 저장되지 않습니다
                DialogResult dr = MessageBox.Show("A database update is required for stable execution. Do you want to execute the database update?\n\n(Previously saved information will not be preserved)", "notice", MessageBoxButtons.YesNo);
                if (dr.ToString() == "Yes") { return ChagneDatabase(); }
                //else { Application.Exit(); } // 강제 종료
            }

            // SYSTEM 테이블에 VERSION 정보 비교
            // SYSTEM 테이블의 컬럼 수 비교
            if (CompareDatabaseVersion() == false)
            {
                // 안정적인 실행을 위해 데이터베이스 업데이트가 필요합니다\nn데이터베이스 업데이트를 실행하시겠습니까?
                // A database update is required for stable execution. Do you want to execute the database update?
                return UpdateDatabaseVersion(regUserColumn, regUserName);
            }

            // 작업 없음
            return (true, string.Empty);
        }

        /// <summary>
        /// Database 일치 비교
        /// </summary>
        public (bool, string) DBChange()
        {
            CopyDatabase();

            // SYSTEM 테이블에 대한 컬럼 수 비교
            if (CompareDatabaseTable() == false)
            {
                // 현재DB와 시스템DB의 테이블 형식이 다릅니다\n신규DB를 설치하겠습니까?\n\n(설치하지 않으면 오류가 발생할 수 있습니다
                // 안정적인 실행을 위해 데이터베이스 업데이트가 필요합니다\n데이터베이스 업데이트를 실행하시겠습니까?\n\n(이전에 저장한 정보들은 저장되지 않습니다
                DialogResult dr = MessageBox.Show("A database update is required for stable execution. Do you want to execute the database update?\n\n(Previously saved information will not be preserved)", "notice", MessageBoxButtons.YesNo);
                if (dr.ToString() == "Yes") { return ChagneDatabase(); }
            }

            // 작업 없음
            return (true, string.Empty);
        }

        private void CopyDatabase()
        {
            string copy;
            FileInfo copy_info;

            // DB 확인: 경로나 DB파일이 없는 경우
            // [System > Database]에 있는 DB를 [Database] 경로로 복사

            // 1. 경로 확인
            string folderPath = Path.Combine(Application.StartupPath, Variable.USE_DB_PATH);
            DirectoryInfo folder = new DirectoryInfo(folderPath);
            if (folder.Exists == false)
            {
                // 1-1. 경로 생성
                folder.Create();
            }

            // 데이터베이스 경로 설정
            string sys_directory = Path.Combine(Application.StartupPath, Variable.SYS_DB_PATH);
            string use_directory = Path.Combine(Application.StartupPath, Variable.USE_DB_PATH);
            string sys_file_path = Path.Combine(sys_directory, Variable.DB_NAME);
            string use_file_path = Path.Combine(use_directory, Variable.DB_NAME);

            // 2. 파일 확인
            FileInfo file = new FileInfo(use_file_path);
            if (file.Exists == false)
            {
                // 2-1. 파일 복사: DB 파일
                copy_info = new FileInfo(sys_file_path);
                copy_info.CopyTo(use_file_path);

                // 2-2. 파일 복사: SQLITE3 프로그램
                copy = Path.Combine(sys_directory, @"sqlite3.exe");
                copy_info = new FileInfo(copy);
                copy_info.CopyTo(Path.Combine(use_directory, @"sqlite3.exe"), true);
            }
        }

        private (bool, string) ChagneDatabase()
        {
            // 데이터베이스 경로 설정
            string sys_file_path = Path.Combine(Variable.SYS_DB_PATH, Variable.DB_NAME);
            string use_file_path = Path.Combine(Variable.USE_DB_PATH, Variable.DB_NAME);

            // DB 복사/붙여넣기
            FileInfo copy_info = new FileInfo(sys_file_path);
            copy_info.CopyTo(use_file_path, true);

            // 데이터베이스 업데이트 완료
            return (true, "Database update completed");
        }

        private (bool, string) UpdateDatabaseVersion(string regUserColumn, string regUserName)
        {
            bool isComplete = true;
            string alertText = string.Empty;
            try
            {
                // DB 정보 조회
                DataSet ds_sys = (DataSet)conn_sys.LoadQuery($"SELECT {verInfoMajorColumn}, {verInfoMinorColumn}, {verInfoQueryColumn} FROM {verInfoTable} ORDER BY {verInfoMajorColumn}, {verInfoMinorColumn};");
                DataSet ds_use = (DataSet)conn_use.LoadQuery($"SELECT MAX({verInfoMajorColumn}) AS {verInfoMajorColumn}, {verInfoMinorColumn} FROM {verInfoTable};");

                // 변수 설정
                string ver_use = $"{ds_use.Tables[0].Rows[0][verInfoMajorColumn]}.{ds_use.Tables[0].Rows[0][verInfoMinorColumn]}";
                int cnt_succ = 0, cnt_fail = 0;

                // SYS 데이터베이스 연결
                conn_use.RunQuery($"ATTACH '{Variable.SYS_DB_PATH}{Variable.DB_NAME}' AS SYS;");

                foreach (var table in Variable.STORE_TABLE)
                {
                    try
                    {
                        // regUserColumn이 실제 테이블의 열로 존재하는지 확인
                        bool columnExists = isValidColumn(table, regUserColumn);

                        // 기존 테이블에서 reg_user != 'system' 데이터를 임시 테이블에 저장
                        if (columnExists == true)
                        {
                            string tempTable = table + "_temp";
                            conn_use.RunQuery($"CREATE TABLE {tempTable} AS SELECT * FROM {table} WHERE {regUserColumn}='{regUserName}';");
                        }

                        // 기존 테이블 삭제
                        conn_use.RunQuery($"DROP TABLE IF EXISTS {table};");

                        // SYS 데이터베이스의 테이블 구조를 복사하여 새 테이블 생성
                        DataSet ds_load = (DataSet)conn_sys.LoadQuery($"SELECT SQL FROM SQLITE_MASTER WHERE NAME='{table}';");
                        string createTableSQL = ds_load.Tables[0].Rows[0]["SQL"].ToString();
                        conn_use.RunQuery(createTableSQL);

                        // SYS 데이터베이스에서 새로운 데이터를 가져와 삽입
                        conn_use.RunQuery(
                            $"ATTACH '{Variable.SYS_DB_PATH}{Variable.DB_NAME}' AS SYS;" +
                            $"INSERT INTO {table} SELECT * FROM SYS.{table};"
                            );

                        // 기존 데이터(임시 테이블) 병합
                        if (columnExists == true)
                        {
                            string tempTable = table + "_temp";
                            conn_use.RunQuery($"INSERT OR IGNORE INTO {table} SELECT * FROM {tempTable};");
                            conn_use.RunQuery($"DROP TABLE {tempTable};"); // 임시 테이블 삭제
                        }
                    }
                    catch (Exception ex)
                    {
                        // 테이블 처리 중 에러 로그 저장
                        isComplete = false;
                        alertText += $"Error updating table {table}: {ex.Message}" + Environment.NewLine;
                    }
                }

                // SYS 데이터베이스 분리
                //conn_use.RunQuery("DETACH DATABASE SYS;");

                // 버전 정보 업데이트
                foreach (DataRow row in ds_sys.Tables[0].Rows)
                {
                    string ver_sys = row[verInfoMajorColumn] + "." + row[verInfoMinorColumn];
                    if (ver_sys.CompareTo(ver_use) > 0)
                    {
                        string str_query = row[verInfoQueryColumn].ToString();
                        string sql_ver = $" INSERT INTO {verInfoTable} ({verInfoMajorColumn}, {verInfoMinorColumn}, {verInfoQueryColumn}, REG_DATE)"
                                       + $" VALUES ('{row[verInfoMajorColumn]}', '{row[verInfoMinorColumn]}', '{str_query}', '{DateTime.Now:yyyy-MM-dd}');";
                        try
                        {
                            conn_use.SaveQuery(sql_ver);
                            conn_use.SaveQuery(str_query);
                            cnt_succ++;
                        }
                        catch (Exception ex)
                        {
                            cnt_fail++;
                            alertText += $"Error updating version {ver_sys}: {ex.Message}" + Environment.NewLine;
                        }
                    }
                }

                // 결과 출력
                string finalVersion = ((DataSet)conn_use.LoadQuery($"SELECT MAX({verInfoMajorColumn}) AS {verInfoMajorColumn} FROM {verInfoTable};"))
                                        .Tables[0].Rows[0][verInfoMajorColumn].ToString();
                alertText += cnt_succ > 0
                    ? $"Database update completed. Version {finalVersion} (Success: {cnt_succ} / Failure: {cnt_fail})"
                    : $"Database update failed (Errors: {cnt_fail})" + Environment.NewLine;
            }
            catch (Exception ex)
            {
                // 전체 프로세스 중 에러 로그 저장
                isComplete = false;
                alertText += $"Error in database update process: {ex.Message}" + Environment.NewLine;
            }

            return (isComplete, alertText);
        }
        private bool isValidColumn(string tableName, string columnName)
        {
            // 테이블에서 해당 열(column)이 존재하는지 확인
            DataSet ds_check = (DataSet)conn_use.LoadQuery($"PRAGMA table_info({tableName});");
            foreach (DataRow row in ds_check.Tables[0].Rows)
            {
                if (row["name"].ToString() == columnName)
                {
                    return true; // 해당 열이 테이블에 존재
                }
            }
            return false; // 존재하지 않음
        }

        private bool CompareDatabaseVersion()
        {
            try
            {
                // DB 정보 조회
                DataSet ds_sys = (DataSet)conn_sys.LoadQuery($"SELECT MAX({verInfoMajorColumn}) AS {verInfoMajorColumn}, {verInfoMinorColumn} FROM {verInfoTable}; ");
                DataSet ds_use = (DataSet)conn_use.LoadQuery($"SELECT MAX({verInfoMajorColumn}) AS {verInfoMajorColumn}, {verInfoMinorColumn} FROM {verInfoTable}; ");

                // 버전정보 입력
                string ver_sys = ds_sys.Tables[0].Rows[0][verInfoMajorColumn].ToString() + "." + ds_sys.Tables[0].Rows[0][verInfoMinorColumn].ToString();
                string ver_use = ds_use.Tables[0].Rows[0][verInfoMajorColumn].ToString() + "." + ds_use.Tables[0].Rows[0][verInfoMinorColumn].ToString();

                if (ver_sys == ver_use) { }
                else { return false; }
            }
            catch (Exception ex) { return false; }

            return true;
        }

        private bool CompareDatabaseVersionClear()
        {
            try
            {
                // DB 정보 조회
                DataSet ds_sys = (DataSet)conn_sys.LoadQuery($"SELECT MAX({verInfoMajorColumn}) AS {verInfoMajorColumn}, {verInfoMinorColumn} FROM {verInfoTable};");
                DataSet ds_use = (DataSet)conn_use.LoadQuery($"SELECT MAX({verInfoMajorColumn}) AS {verInfoMajorColumn}, {verInfoMinorColumn} FROM {verInfoTable};");

                // SYSTEM DB의 버전 이력 개수가 적으면 초기화
                //int sysCnt = ((DataTable)conn_sys.LoadQueryTable("SELECT * FROM Z_VERSION")).Rows.Count;
                //int useCnt = ((DataTable)conn_use.LoadQueryTable("SELECT * FROM Z_VERSION")).Rows.Count;
                //if (useCnt > sysCnt)
                //    return false;

                // SYSTEM DB 버전이 낮으면 초기화
                //int cnt_sys = Convert.ToInt32(ds_sys.Tables[0].Rows[0]["VERSION"].ToString());
                //int cnt_use = Convert.ToInt32(ds_use.Tables[0].Rows[0]["VERSION"].ToString());
                string[] cnt_sys = ds_sys.Tables[0].Rows[0][verInfoMajorColumn].ToString().Replace("V", "").Split('.');
                string[] cnt_use = ds_use.Tables[0].Rows[0][verInfoMajorColumn].ToString().Replace("V", "").Split('.');

                if (cnt_sys.Length >= 3 && cnt_use.Length >= 3)
                {
                    int sysMajor = Convert.ToInt32(cnt_sys[0]);
                    int sysMinor = Convert.ToInt32(cnt_sys[1]);
                    int sysRevision = Convert.ToInt32(cnt_sys[2]);
                    int useMajor = Convert.ToInt32(cnt_use[0]);
                    int useMinor = Convert.ToInt32(cnt_use[1]);
                    int useRevision = Convert.ToInt32(cnt_use[2]);

                    if (sysMajor <= useMajor)
                        if (sysMinor <= useMinor)
                            if (sysRevision < useRevision)
                                return false;
                }
            }
            catch (Exception ex) { return false; }

            return true;
        }

        private bool CompareDatabaseTable()
        {
            try
            {
                // 테이블 정보 조회
                DataSet ds_use = (DataSet)conn_use.LoadQuery("SELECT * FROM SQLITE_MASTER WHERE TYPE = 'table' ORDER BY NAME;");
                DataSet ds_sys = (DataSet)conn_sys.LoadQuery("SELECT * FROM SQLITE_MASTER WHERE TYPE = 'table' ORDER BY NAME;");

                // SYSTEM 테이블에 대한 컬럼 수 비교
                for (int row = 0; row < ds_sys.Tables[0].Rows.Count; row++)
                {
                    if (ds_sys.Tables[0].Rows[row]["sql"].ToString() == ds_use.Tables[0].Rows[row]["sql"].ToString()) { }
                    else { return false; }
                }
            }
            catch { return false; }

            return true;
        }
    }

    public class SQLiteCopyDB
    {
        // DB 연결
        SQLQueryExecute conn_use;
        SQLQueryExecute conn_sys;

        /// <summary>
        /// System Database/Use Database 비교
        /// </summary>
        public SQLiteCopyDB()
        {
            // DB 연결
            conn_use = new SQLQueryExecute(Variable.USE_DB_SOURCE);
            conn_sys = new SQLQueryExecute(Variable.SYS_DB_SOURCE);
        }

        /// <summary>
        /// Database 버전 비교
        /// </summary>
        public void DBUpdate()
        {
            FindDatabase();

            // SYSTEM 테이블에 VERSION 정보 비교
            // SYSTEM 테이블의 컬럼 수 비교
            if (fn_VersionCompare()) { }
            else
            {
                DialogResult dr = MessageBox.Show("현재DB와 시스템DB의 테이블 형식이 다릅니다\nDB 업데이트를 실행하시겠습니까?\n\n(업데이트를 실행하지 않으면 오류가 발생할 수 있습니다)", "알림", MessageBoxButtons.YesNo);
                if (dr.ToString() == "Yes")
                {
                    fn_RunTableQuery();
                }
            }
        }

        /// <summary>
        /// Database 일치 비교
        /// </summary>
        public void DBCopy()
        {
            FindDatabase();

            // SYSTEM 테이블에 대한 컬럼 수 비교
            if (fn_TableCompare()) { }
            else
            {
                DialogResult dr = MessageBox.Show("현재DB와 시스템DB의 테이블 형식이 다릅니다\n신규DB를 설치하겠습니까?\n\n(설치하지 않으면 오류가 발생할 수 있습니다)", "알림", MessageBoxButtons.YesNo);
                if (dr.ToString() == "Yes")
                {
                    // DB 복사/붙여넣기
                    FileInfo copy_info = new FileInfo(Variable.SYS_DB_PATH + Variable.DB_NAME);
                    copy_info.CopyTo(Variable.USE_DB_PATH + Variable.DB_NAME, true);

                    MessageBox.Show("신규DB가 설치되었습니다", "알림");
                }
            }
        }

        private void FindDatabase()
        {
            string copy;
            FileInfo copy_info;

            // DB 확인: 경로나 DB파일이 없는 경우
            // [System > Database]에 있는 DB를 [Database] 경로로 복사

            // 1. 경로 확인
            string folderPath = Application.StartupPath + "/" + Variable.USE_DB_PATH;
            DirectoryInfo folder = new DirectoryInfo(folderPath);
            if (folder.Exists == false)
            {
                // 1-1. 경로 생성
                folder.Create();
            }

            // 2. 파일 확인
            string path = Application.StartupPath + "/" + Variable.USE_DB_PATH;
            FileInfo file = new FileInfo(path + Variable.DB_NAME);
            if (file.Exists == false)
            {
                // 2-1. 파일 복사: DB 파일
                copy = Application.StartupPath + "/" + Variable.SYS_DB_PATH + Variable.DB_NAME;
                copy_info = new FileInfo(copy);
                copy_info.CopyTo(path + Variable.DB_NAME);

                // 2-2. 파일 복사: SQLITE3 프로그램
                copy = Application.StartupPath + "/" + Variable.SYS_DB_PATH + @"sqlite3.exe";
                copy_info = new FileInfo(copy);
                copy_info.CopyTo(path + @"sqlite3.exe", true);
            }
        }

        private void fn_RunTableQuery()
        {
            // DB 정보 조회
            DataSet ds_sys = (DataSet)conn_sys.LoadQuery("SELECT VERSION, VERSION_NO, STR_QUERY FROM Z_VERSION_INFO ORDER BY VERSION, VERSION_NO; ");
            DataSet ds_use = (DataSet)conn_use.LoadQuery("SELECT MAX(VERSION) AS VERSION, VERSION_NO FROM Z_VERSION_INFO; ");

            // 버전정보 입력
            string ver_use = ds_use.Tables[0].Rows[0]["VERSION"].ToString() + "." + ds_use.Tables[0].Rows[0]["VERSION_NO"].ToString();
            string ver_sys = "";
            string sql_ver = "";
            string sql_save = "";

            // 성공,실패 수 확인
            int cnt_succ = 0;
            int cnt_fail = 0;
            string str_err = "";

            // 데이터테이블(S/Z) 최신화
            // 테이블 생성 쿼리문
            sql_save = " ATTACH '" + Variable.SYS_DB_PATH + Variable.DB_NAME + "' AS SYS;";
            foreach (var table in Variable.STORE_TABLE)
            {
                // 테이블 삭제
                try { conn_use.RunQuery("DROP TABLE " + table + ";"); } catch { }

                // 테이블 생성 쿼리문 추가
                //sql_save += " CREATE TABLE " + table + " AS SELECT * FROM SYS." + table + "; ";
                DataSet ds_load = (DataSet)conn_sys.LoadQuery("SELECT SQL FROM SQLITE_MASTER WHERE NAME = '" + table + "' ");
                sql_save += ds_load.Tables[0].Rows[0]["SQL"].ToString() + "; ";
                sql_save += " INSERT OR REPLACE INTO " + table + " SELECT * FROM SYS." + table + "; ";
            }
            conn_use.RunQuery(sql_save);

            // 입력테이블(T) 최신화
            for (int row = 0; row < ds_sys.Tables[0].Rows.Count; row++)
            {
                // SYSDB의 버전정보 전체 조회
                ver_sys = ds_sys.Tables[0].Rows[row]["VERSION"].ToString() + "." + ds_sys.Tables[0].Rows[row]["VERSION_NO"].ToString();

                // SYSDB의 버전이 높을 때
                if (ver_sys.CompareTo(ver_use) > 0)
                {
                    // STR_QUERY 실행 후 버전정보 업그레이드
                    sql_ver = " INSERT INTO Z_VERSION_INFO (VERSION, VERSION_NO, STR_QUERY, REG_DATE) "
                            + " VALUES( "
                            + " '" + QueryManager.Validation.Insert(ds_sys.Tables[0].Rows[row]["VERSION"].ToString()) + "', "
                            + " '" + QueryManager.Validation.Insert(ds_sys.Tables[0].Rows[row]["VERSION_NO"].ToString()) + "', "
                            + " '" + QueryManager.Validation.Insert(ds_sys.Tables[0].Rows[row]["STR_QUERY"].ToString()) + "', "
                            + " '" + QueryManager.Validation.Insert(DateTime.Now.ToString("yyyy-MM-dd")) + "') ";
                    try
                    {
                        conn_use.SaveQuery(sql_ver);
                        conn_use.SaveQuery(ds_sys.Tables[0].Rows[row]["STR_QUERY"].ToString());
                        cnt_succ++;
                    }
                    catch (Exception err) { cnt_fail++; str_err = err.ToString(); }
                }
            }

            // 업그레이드 완료 후
            ds_use = (DataSet)conn_use.LoadQuery("SELECT MAX(VERSION) AS VERSION FROM Z_VERSION_INFO; ");
            ver_use = ds_use.Tables[0].Rows[0]["VERSION"].ToString();

            if (cnt_succ > 0)
            {
                MessageBox.Show("DB 업데이트가 완료되었습니다\n버전 " + ver_use + "\n(성공: " + cnt_succ + " / 실패: " + cnt_fail + ")", "알림");
            }
            else { MessageBox.Show("DB 업데이트가 실패하였습니다\n" + str_err, "알림"); }
        }

        private bool fn_VersionCompare()
        {
            try
            {
                // DB 정보 조회
                DataSet ds_sys = (DataSet)conn_sys.LoadQuery("SELECT MAX(VERSION) AS VERSION, VERSION_NO FROM Z_VERSION_INFO; ");
                DataSet ds_use = (DataSet)conn_use.LoadQuery("SELECT MAX(VERSION) AS VERSION, VERSION_NO FROM Z_VERSION_INFO; ");

                // 버전정보 입력
                string ver_sys = ds_sys.Tables[0].Rows[0]["VERSION"].ToString() + "." + ds_sys.Tables[0].Rows[0]["VERSION_NO"].ToString();
                string ver_use = ds_use.Tables[0].Rows[0]["VERSION"].ToString() + "." + ds_use.Tables[0].Rows[0]["VERSION_NO"].ToString();

                if (ver_sys == ver_use) { }
                else { return false; }
            }
            catch { return false; }

            return true;
        }

        private bool fn_TableCompare()
        {
            try
            {
                // 테이블 정보 조회
                DataSet ds_use = (DataSet)conn_use.LoadQuery("SELECT * FROM SQLITE_MASTER WHERE TYPE = 'table' ORDER BY NAME; ");
                DataSet ds_sys = (DataSet)conn_sys.LoadQuery("SELECT * FROM SQLITE_MASTER WHERE TYPE = 'table' ORDER BY NAME; ");

                // SYSTEM 테이블에 대한 컬럼 수 비교
                for (int row = 0; row < ds_sys.Tables[0].Rows.Count; row++)
                {
                    if (ds_sys.Tables[0].Rows[row]["sql"].ToString() == ds_use.Tables[0].Rows[row]["sql"].ToString()) { }
                    else { return false; }
                }
            }
            catch { return false; }

            return true;
        }
    }
}
