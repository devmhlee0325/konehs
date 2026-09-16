using System;
using System.Data;

namespace KoNEHS.Models
{
    class ReportRequiredInfoChecker
    {
        public const string ColumnMaterialClass = "물질분류";
        public const string ColumnMedia = "시료구분";
        public const string ColumnMaterialName = "물질명";
        public const string ColumnAge = "나이";

        public static DataTable CreateMissingItemsTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add(ColumnMaterialClass);
            table.Columns.Add(ColumnMedia);
            table.Columns.Add(ColumnMaterialName);
            table.Columns.Add(ColumnAge);
            return table;
        }

        public static DataTable CollectMissingItems(DataTable reportRows, string age)
        {
            DataTable missingItems = CreateMissingItemsTable();
            if (reportRows == null)
                return missingItems;

            foreach (DataRow row in reportRows.Rows)
            {
                if (!IsMissingRequiredInfo(row))
                    continue;

                AddDistinctMissingItem(
                    missingItems,
                    GetString(row, "MTRL_CLS_A"),
                    GetString(row, "MTRL_MEDIA"),
                    GetString(row, "MTRL_NAME"),
                    age);
            }

            return missingItems;
        }

        public static void MergeMissingItems(DataTable target, DataTable source)
        {
            if (target == null || source == null)
                return;

            foreach (DataRow row in source.Rows)
            {
                AddDistinctMissingItem(
                    target,
                    GetString(row, ColumnMaterialClass),
                    GetString(row, ColumnMedia),
                    GetString(row, ColumnMaterialName),
                    GetString(row, ColumnAge));
            }
        }

        private static bool IsMissingRequiredInfo(DataRow row)
        {
            string unit = GetString(row, "UNIT");
            string stdMax = GetString(row, "STD_MAX");

            return string.IsNullOrWhiteSpace(unit)
                || string.IsNullOrWhiteSpace(stdMax)
                || stdMax == "-";
        }

        private static void AddDistinctMissingItem(DataTable table, string materialClass, string media, string materialName, string age)
        {
            foreach (DataRow row in table.Rows)
            {
                if (GetString(row, ColumnMaterialClass) == materialClass
                    && GetString(row, ColumnMedia) == media
                    && GetString(row, ColumnMaterialName) == materialName
                    && GetString(row, ColumnAge) == age)
                {
                    return;
                }
            }

            table.Rows.Add(materialClass, media, materialName, age);
        }

        private static string GetString(DataRow row, string columnName)
        {
            if (row == null || row.Table == null || !row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                return string.Empty;

            return Convert.ToString(row[columnName]).Trim();
        }
    }
}
