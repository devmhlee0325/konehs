using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using System.Collections;
using System.Windows.Forms;
using System.Diagnostics;
using System.Globalization;
using CsvHelper;

namespace SQLiteHelper
{
    /// <summary>
    /// SQLite CSV
    /// </summary>
    public class SQLQueryCSV
    {
        // DB 연결
        SQLQueryExecute conn = new SQLQueryExecute();

        /// <summary>
        /// CSV SQLite 업로드
        /// </summary>
        /// <param name="TABLE_LIST"></param>
        /// <param name="TABLE_NAME">테이블 명</param>
        /// <param name="condition">데이터 삭제 조건절</param>
        public SQLQueryCSV(ArrayList TABLE_LIST, string TABLE_NAME, string condition)
        {
            // 1. CSV 파일 생성
            SaveFileDialog saveFile = ConvertCSV(TABLE_LIST, TABLE_NAME);

            // 2. SQLite 데이터 삭제
            conn.RunQuery("DELETE FROM " + TABLE_NAME + " " + condition);

            // 3. bat 파일 실행
            RunBatchFile(TABLE_NAME);

            //4 CSV 파일 삭제
            new FileInfo(saveFile.FileName).Delete();
        }

        private SaveFileDialog ConvertCSV(ArrayList TABLE_LIST, string TABLE_NAME)
        {
            // CSV 파일 생성
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.InitialDirectory = Application.StartupPath + "/" + Variable.USE_DB_PATH;
            saveFile.DefaultExt = "csv";
            saveFile.Filter = "CSV file (*.csv)|*.csv| All Files (*.*)|*.*";
            saveFile.Title = "Save an CSV File";
            saveFile.FileName = Application.StartupPath + "/" + Variable.USE_DB_PATH + "/" + TABLE_NAME + ".csv";

            try
            {
                using (var writer = new StreamWriter(saveFile.FileName))
                {
                    // CsvHelper 패키지
                    using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
                    {
                        // 컬럼표시 제거
                        csv.Configuration.HasHeaderRecord = false;
                        csv.WriteRecords(TABLE_LIST);
                    }
                }
            }
            catch (ApplicationException ae) { MessageBox.Show("파일이 열려있는지 확인하세요\n" + ae.ToString(), "[오 류]", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ee) { MessageBox.Show("Error : " + ee.ToString(), "[오 류]", MessageBoxButtons.OK, MessageBoxIcon.Warning); }

            return saveFile;
        }

        private void RunBatchFile(string TABLE_NAME)
        {
            // DB 암호화 해제
            if (Variable.DB_PASSWORD_FLAG) { new SQLQueryExecute().SetPassword(false); }

            // Batch 파일 실행
            try
            {
                int ExitCode;
                Process proc = null;

                string _batDir = string.Format(@"../System/DatabaseCSV/");
                proc = new Process();
                proc.StartInfo.WorkingDirectory = _batDir;
                proc.StartInfo.FileName = "CSV_" + TABLE_NAME + ".bat";
                proc.StartInfo.CreateNoWindow = false;
                proc.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
                proc.Start();
                proc.WaitForExit();
                ExitCode = proc.ExitCode;
                proc.Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }

            // DB 암호화 복구
            if (Variable.DB_PASSWORD_FLAG) { new SQLQueryExecute().SetPassword(true); }
        }
    }
}
