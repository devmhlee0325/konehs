using KoNEHS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace KoNEHS.Tests
{
    internal static class Program
    {
        private static int Main()
        {
            var tests = new Action[]
            {
                GetUrCode_MapsConfiguredAgeRanges,
                GetUrCodeBySubject_MapsCodesAndDisplayNames,
                GetUrCodeByRequiredSubject_RejectsBlankAndInvalidValues,
                GetUrSubjectGroups_ReturnsEditableComboboxChoices,
                SrvyReport_UsesExplicitSubjectGroupWhenAgeDisagrees,
                SrvyReport_DoesNotAutoFillMissingUnitAndKeepsBlankValuesAsZero,
                ReportRequiredInfo_FindsMissingUnitAndPercentileRows,
                ReportRequiredInfo_DeduplicatesRowsAndKeepsRequestedColumns
            };

            var failures = new List<string>();
            foreach (var test in tests)
            {
                try
                {
                    test();
                    Console.WriteLine("PASS " + test.Method.Name);
                }
                catch (Exception ex)
                {
                    failures.Add(test.Method.Name + ": " + ex.Message);
                    Console.WriteLine("FAIL " + test.Method.Name);
                    Console.WriteLine(ex.Message);
                }
            }

            if (failures.Count == 0)
                return 0;

            Console.WriteLine();
            Console.WriteLine("Failures:");
            foreach (var failure in failures)
                Console.WriteLine("- " + failure);
            return 1;
        }

        private static void GetUrCode_MapsConfiguredAgeRanges()
        {
            AssertEqual("S06", SQL.GetUrCode("0"), "age 0 should be infant");
            AssertEqual("S06", SQL.GetUrCode("5"), "age 5 should be infant");
            AssertEqual("S03", SQL.GetUrCode("6"), "age 6 should be elementary");
            AssertEqual("S03", SQL.GetUrCode("12"), "age 12 should be elementary");
            AssertEqual("S04", SQL.GetUrCode("13"), "age 13 should be youth");
            AssertEqual("S04", SQL.GetUrCode("18"), "age 18 should be youth");
            AssertEqual("S05", SQL.GetUrCode("19"), "age 19 should be adult");
            AssertEqual("S00", SQL.GetUrCode(""), "blank age should be unknown");
        }

        private static void GetUrCodeBySubject_MapsCodesAndDisplayNames()
        {
            AssertEqual("S06", SQL.GetUrCodeBySubject("S06", ""), "S06 code should stay infant");
            AssertEqual("S03", SQL.GetUrCodeBySubject("S03", ""), "S03 code should stay elementary");
            AssertEqual("S04", SQL.GetUrCodeBySubject("S04", "12"), "explicit S04 should override age");
            AssertEqual("S05", SQL.GetUrCodeBySubject("S05", ""), "S05 code should stay adult");

            AssertEqual("S06", SQL.GetUrCodeBySubject("\uC601\uC720\uC544", ""), "infant display name should map to S06");
            AssertEqual("S03", SQL.GetUrCodeBySubject("\uCD08\uB4F1\uD559\uC0DD", ""), "elementary display name should map to S03");
            AssertEqual("S04", SQL.GetUrCodeBySubject("\uC911\uACE0\uB4F1\uD559\uC0DD", ""), "youth display name should map to S04");
            AssertEqual("S05", SQL.GetUrCodeBySubject("\uC131\uC778", ""), "adult display name should map to S05");

            AssertEqual("S03", SQL.GetUrCodeBySubject("", "12"), "blank subject should fall back to legacy age");
            AssertEqual("S00", SQL.GetUrCodeBySubject("UNKNOWN", ""), "invalid subject without age should be unknown");
            AssertEqual("\uC911\uACE0\uB4F1\uD559\uC0DD", SQL.GetUrName("S04"), "S04 display name should be youth");
        }

        private static void GetUrCodeByRequiredSubject_RejectsBlankAndInvalidValues()
        {
            AssertEqual("S04", SQL.GetUrCodeByRequiredSubject("\uC911\uACE0\uB4F1\uD559\uC0DD"), "valid display name should map to S04");
            AssertEqual("S04", SQL.GetUrCodeByRequiredSubject("S04"), "valid code should map to S04");
            AssertEqual("S00", SQL.GetUrCodeByRequiredSubject(""), "blank required subject should be rejected");
            AssertEqual("S00", SQL.GetUrCodeByRequiredSubject("UNKNOWN"), "invalid required subject should be rejected");
        }

        private static void GetUrSubjectGroups_ReturnsEditableComboboxChoices()
        {
            DataTable groups = SQL.GetUrSubjectGroups();

            AssertEqual("2", groups.Columns.Count.ToString(), "subject group table should expose code and display name");
            AssertEqual("4", groups.Rows.Count.ToString(), "subject group table should contain four editable choices");
            AssertEqual("S06", groups.Rows[0]["CODE"].ToString(), "first subject group should be infant code");
            AssertEqual("\uC601\uC720\uC544", groups.Rows[0]["DESC_KOR"].ToString(), "first subject group should be infant display");
            AssertEqual("S03", groups.Rows[1]["CODE"].ToString(), "second subject group should be elementary code");
            AssertEqual("S04", groups.Rows[2]["CODE"].ToString(), "third subject group should be youth code");
            AssertEqual("S05", groups.Rows[3]["CODE"].ToString(), "fourth subject group should be adult code");
        }

        private static void SrvyReport_UsesExplicitSubjectGroupWhenAgeDisagrees()
        {
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "srvy-report-urcode-fixture.db");
            if (File.Exists(dbPath))
                File.Delete(dbPath);

            ExecuteSql(dbPath, @"
CREATE TABLE T_SRVY_INF (FILE_NO TEXT, SRVY_ID TEXT, AGE TEXT, UR_CODE TEXT);
CREATE TABLE T_SRVY_DET (FILE_NO TEXT, FILE_STAGE TEXT, SRVY_ID TEXT, MTRL_CODE TEXT, VALUE TEXT, DEL_FLAG TEXT, MTRL_MEDIA TEXT);
CREATE TABLE T_MTRL_MSR (FILE_STAGE TEXT, MTRL_CLS_A TEXT, MTRL_CLS_B TEXT, MTRL_CODE TEXT, MTRL_MEDIA TEXT, DEL_FLAG TEXT);
CREATE TABLE T_MTRL_MST (MODULE TEXT, MTRL_CLS_A TEXT, MTRL_CLS_B TEXT, MTRL_CODE TEXT, MTRL_MEDIA TEXT, DESC_KOR TEXT, DESC_SHT TEXT, SORT_ORDER TEXT, DEL_FLAG TEXT);
CREATE TABLE T_MTRL_OPIN (MTRL_CODE TEXT, MTRL_MEDIA TEXT);
CREATE TABLE T_MTRL_STD (MTRL_CODE TEXT, MTRL_MEDIA TEXT, UR_CODE TEXT, UNIT TEXT, STD_HBM1 TEXT, STD_HBM2 TEXT, STD_REF TEXT, STD_MIN TEXT, STD_MAX TEXT, DEL_FLAG TEXT);
CREATE TABLE Z_CODE_MST (MODULE TEXT, CODE TEXT, SORT_ORDER TEXT);

INSERT INTO T_SRVY_INF VALUES ('1', 'YOUTH_BY_CODE', '12', 'S04');
INSERT INTO Z_CODE_MST VALUES ('MODULE', 'MTRL_CODE', '1');
INSERT INTO T_MTRL_MST VALUES ('MTRL_CLS_A', 'A', '', '', '', 'Group A', '', '1', 'N');
INSERT INTO T_MTRL_MST VALUES ('MTRL_CLS_B', 'A', 'B', '', '', 'Group B', '', '1', 'N');
INSERT INTO T_MTRL_MST VALUES ('MTRL_MEDIA', '', '', '', 'SR', 'Blood', '', '1', 'N');
INSERT INTO T_MTRL_MST VALUES ('MTRL_CODE', 'A', 'B', 'PFOA', 'SR', 'PFOA', 'PFOA', '1', 'N');
INSERT INTO T_MTRL_MSR VALUES ('06', 'A', 'B', 'PFOA', 'SR', 'N');
INSERT INTO T_MTRL_OPIN VALUES ('PFOA', 'SR');
INSERT INTO T_SRVY_DET VALUES ('1', '06', 'YOUTH_BY_CODE', 'PFOA', '1.23', 'N', 'SR');
INSERT INTO T_MTRL_STD VALUES ('PFOA', 'SR', 'S03', 'child-unit', NULL, NULL, NULL, NULL, '3.3', 'N');
INSERT INTO T_MTRL_STD VALUES ('PFOA', 'SR', 'S04', 'youth-unit', NULL, NULL, NULL, NULL, '4.4', 'N');
");

            string urCode = SQL.GetUrCodeBySubject("S04", "12");
            string reportSql = SQL.SRVY_REPORT("YOUTH_BY_CODE", "1", urCode);
            string[] row = ParseRows(ExecuteSql(dbPath,
                "SELECT MTRL_CODE, UNIT, STD_MAX FROM (" + reportSql + ") ORDER BY MTRL_CODE;"), 3)
                .Single();

            AssertEqual("PFOA", row[0], "material should be returned");
            AssertEqual("youth-unit", row[1], "explicit subject group should choose S04 unit even when age is 12");
            AssertEqual("4.4", row[2], "explicit subject group should choose S04 percentile even when age is 12");
        }

        private static void SrvyReport_DoesNotAutoFillMissingUnitAndKeepsBlankValuesAsZero()
        {
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "srvy-report-fixture.db");
            if (File.Exists(dbPath))
                File.Delete(dbPath);

            ExecuteSql(dbPath, @"
CREATE TABLE T_SRVY_INF (FILE_NO TEXT, SRVY_ID TEXT, AGE TEXT);
CREATE TABLE T_SRVY_DET (FILE_NO TEXT, FILE_STAGE TEXT, SRVY_ID TEXT, MTRL_CODE TEXT, VALUE TEXT, DEL_FLAG TEXT, MTRL_MEDIA TEXT);
CREATE TABLE T_MTRL_MSR (FILE_STAGE TEXT, MTRL_CLS_A TEXT, MTRL_CLS_B TEXT, MTRL_CODE TEXT, MTRL_MEDIA TEXT, DEL_FLAG TEXT);
CREATE TABLE T_MTRL_MST (MODULE TEXT, MTRL_CLS_A TEXT, MTRL_CLS_B TEXT, MTRL_CODE TEXT, MTRL_MEDIA TEXT, DESC_KOR TEXT, DESC_SHT TEXT, SORT_ORDER TEXT, DEL_FLAG TEXT);
CREATE TABLE T_MTRL_OPIN (MTRL_CODE TEXT, MTRL_MEDIA TEXT);
CREATE TABLE T_MTRL_STD (MTRL_CODE TEXT, MTRL_MEDIA TEXT, UR_CODE TEXT, UNIT TEXT, STD_HBM1 TEXT, STD_HBM2 TEXT, STD_REF TEXT, STD_MIN TEXT, STD_MAX TEXT, DEL_FLAG TEXT);
CREATE TABLE Z_CODE_MST (MODULE TEXT, CODE TEXT, SORT_ORDER TEXT);

INSERT INTO T_SRVY_INF VALUES ('1', 'YOUTH', '13');
INSERT INTO Z_CODE_MST VALUES ('MODULE', 'MTRL_CODE', '1');

INSERT INTO T_MTRL_MST VALUES ('MTRL_CLS_A', 'A', '', '', '', 'Group A', '', '1', 'N');
INSERT INTO T_MTRL_MST VALUES ('MTRL_CLS_B', 'A', 'B', '', '', 'Group B', '', '1', 'N');
INSERT INTO T_MTRL_MST VALUES ('MTRL_MEDIA', '', '', '', 'SR', 'Blood', '', '1', 'N');
INSERT INTO T_MTRL_MST VALUES ('MTRL_CODE', 'A', 'B', 'PFOA', 'SR', 'PFOA', 'PFOA', '1', 'N');
INSERT INTO T_MTRL_MST VALUES ('MTRL_CODE', 'A', 'B', 'BLANK', 'SR', 'Blank Value', 'BLK', '2', 'N');

INSERT INTO T_MTRL_MSR VALUES ('06', 'A', 'B', 'PFOA', 'SR', 'N');
INSERT INTO T_MTRL_MSR VALUES ('06', 'A', 'B', 'BLANK', 'SR', 'N');
INSERT INTO T_MTRL_OPIN VALUES ('PFOA', 'SR');
INSERT INTO T_MTRL_OPIN VALUES ('BLANK', 'SR');

INSERT INTO T_SRVY_DET VALUES ('1', '06', 'YOUTH', 'PFOA', '1.23', 'N', 'SR');
INSERT INTO T_SRVY_DET VALUES ('1', '06', 'YOUTH', 'BLANK', '', 'N', 'SR');

INSERT INTO T_MTRL_STD VALUES ('PFOA', 'SR', 'S04', '', NULL, NULL, NULL, NULL, '9.9', 'N');
INSERT INTO T_MTRL_STD VALUES ('PFOA', 'SR', 'S05', 'ug/L', NULL, NULL, NULL, NULL, '10', 'N');
INSERT INTO T_MTRL_STD VALUES ('BLANK', 'SR', 'S04', 'mg/L', NULL, NULL, NULL, NULL, '5', 'N');
");

            string reportSql = SQL.SRVY_REPORT("YOUTH", "1", "S04");
            var rows = ParseRows(ExecuteSql(dbPath,
                "SELECT MTRL_CODE, VAL, UNIT, STD_MAX FROM (" + reportSql + ") ORDER BY MTRL_CODE;"), 4)
                .ToDictionary(row => row[0], row => row);

            AssertEqual("0", rows["BLANK"][1], "blank analysis value should keep the legacy 0 display");
            AssertEqual("", rows["PFOA"][2], "unit should not fall back to another age group");
            AssertEqual("9.9", rows["PFOA"][3], "youth percentile should remain the S04 STD_MAX");
        }

        private static void ReportRequiredInfo_FindsMissingUnitAndPercentileRows()
        {
            DataTable reportRows = CreateReportRows();
            reportRows.Rows.Add("Perfluoro", "Blood", "PFOA", "", "9.9");
            reportRows.Rows.Add("Perfluoro", "Blood", "PFOS", "ug/L", "-");
            reportRows.Rows.Add("Metal", "Urine", "Cd", "ug/L", "5.0");

            DataTable missingRows = ReportRequiredInfoChecker.CollectMissingItems(reportRows, "13");

            AssertEqual("2", missingRows.Rows.Count.ToString(), "unit and percentile missing rows should be collected");
            AssertEqual("PFOA", missingRows.Rows[0]["물질명"].ToString(), "missing unit material should be listed");
            AssertEqual("PFOS", missingRows.Rows[1]["물질명"].ToString(), "missing percentile material should be listed");
            AssertEqual("13", missingRows.Rows[0]["나이"].ToString(), "age should be copied to missing list");
        }

        private static void ReportRequiredInfo_DeduplicatesRowsAndKeepsRequestedColumns()
        {
            DataTable reportRows = CreateReportRows();
            reportRows.Rows.Add("Perfluoro", "Blood", "PFOA", "", "9.9");
            reportRows.Rows.Add("Perfluoro", "Blood", "PFOA", "", "9.9");

            DataTable missingRows = ReportRequiredInfoChecker.CollectMissingItems(reportRows, "13");

            AssertEqual("1", missingRows.Rows.Count.ToString(), "same material/media/age should be listed once");
            AssertEqual("4", missingRows.Columns.Count.ToString(), "missing list should keep requested column count");
            AssertEqual("물질분류", missingRows.Columns[0].ColumnName, "first column should be material class");
            AssertEqual("시료구분", missingRows.Columns[1].ColumnName, "second column should be sample media");
            AssertEqual("물질명", missingRows.Columns[2].ColumnName, "third column should be material name");
            AssertEqual("나이", missingRows.Columns[3].ColumnName, "fourth column should be age");
        }

        private static DataTable CreateReportRows()
        {
            DataTable table = new DataTable();
            table.Columns.Add("MTRL_CLS_A");
            table.Columns.Add("MTRL_MEDIA");
            table.Columns.Add("MTRL_NAME");
            table.Columns.Add("UNIT");
            table.Columns.Add("STD_MAX");
            return table;
        }

        private static string ExecuteSql(string dbPath, string sql)
        {
            var process = new Process();
            process.StartInfo.FileName = FindSqlite();
            process.StartInfo.Arguments = Quote(dbPath);
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardInput = true;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.Start();
            process.StandardInput.WriteLine(".mode tabs");
            process.StandardInput.WriteLine(".headers off");
            process.StandardInput.WriteLine(sql);
            process.StandardInput.Close();
            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit();

            if (process.ExitCode != 0)
                throw new InvalidOperationException("sqlite3 failed: " + error);

            return output.Replace("\r\n", "\n").TrimEnd('\n');
        }

        private static IEnumerable<string[]> ParseRows(string output, int expectedColumns)
        {
            if (string.IsNullOrWhiteSpace(output))
                yield break;

            foreach (string line in output.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string[] columns = line.Split('\t');
                if (columns.Length != expectedColumns)
                    throw new InvalidOperationException("Unexpected column count. Expected " + expectedColumns + ", got " + columns.Length + ": " + line);
                yield return columns;
            }
        }

        private static string FindRepoRoot()
        {
            var directory = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (directory != null)
            {
                if (File.Exists(Path.Combine(directory.FullName, "KoNEHS.sln")))
                    return directory.FullName;
                directory = directory.Parent;
            }

            throw new DirectoryNotFoundException("Could not locate repository root from " + AppDomain.CurrentDomain.BaseDirectory);
        }

        private static string FindSqlite()
        {
            string pathValue = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
            foreach (string path in pathValue.Split(Path.PathSeparator))
            {
                if (string.IsNullOrWhiteSpace(path))
                    continue;

                string candidate = Path.Combine(path.Trim(), "sqlite3.exe");
                if (File.Exists(candidate))
                    return candidate;
            }

            string anacondaSqlite = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "anaconda3", "Library", "bin", "sqlite3.exe");
            if (File.Exists(anacondaSqlite))
                return anacondaSqlite;

            return "sqlite3.exe";
        }

        private static string Quote(string value)
        {
            return "\"" + value.Replace("\"", "\\\"") + "\"";
        }

        private static void AssertEqual(string expected, string actual, string message)
        {
            if (!string.Equals(expected, actual, StringComparison.Ordinal))
                throw new InvalidOperationException(message + ". Expected '" + expected + "', actual '" + actual + "'.");
        }
    }
}
