using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using FarPoint.Win.Spread;
using System.Text.RegularExpressions;

namespace SpreadHelper
{
    /// <summary>
    /// 시트 데이터 정보
    /// </summary>
    public class SpreadInfo
    {
        public SpreadInfo() { }

        /// <summary>
        /// 체크된 ROW COUNT
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="column">CHECKBOX COLUMN</param>
        /// <returns>COUNT</returns>
        public int CheckCount(SheetView sheet, int column)
        {
            int check_cnt = 0;
            for (int row = 0; row < sheet.Rows.Count; row++)
            {
                if (sheet.Cells.Get(row, column).Text == "True") { check_cnt++; }
            }
            return check_cnt;
        }

        /// <summary>
        /// 체크된 ROW 위치
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="column">CHECKBOX COLUMN</param>
        /// <returns>ROW INDEX</returns>
        public int CheckOneRowIndex(SheetView sheet, int column)
        {
            int rows_idx = 0;
            for (int row = 0; row < sheet.Rows.Count; row++)
            {
                if (sheet.Cells.Get(row, column).Text == "True") { rows_idx = row; break; }
            }
            return rows_idx;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="column">CHECKBOX COLUMN</param>
        /// <returns></returns>
        public int[] CheckRowsIndex(SheetView sheet, int column)
        {
            int[] rows_idx = new int[] { };
            for (int row = 0; row < sheet.Rows.Count; row++)
            {
                if (sheet.Cells.Get(row, column).Text == "True")
                {
                    Array.Resize(ref rows_idx, rows_idx.Length + 1);
                    rows_idx[rows_idx.Length - 1] = row;
                }
            }
            return rows_idx;
        }

        /// <summary>
        /// Byte에 따른 컬럼길이 반환
        /// </summary>
        /// <param name="str">컬럼명</param>
        /// <param name="ratio">길이비율(기본 6.66)</param>
        /// <param name="min_width">최소길이(기본 100F)</param>
        /// <param name="max_width">최대길이(기본 200F)</param>
        /// <returns></returns>
        public float AutoColumnWidth(string str, float ratio = (float)(20.0 / 3), float min_width = 100F, float max_width = 200F)
        {
            // 적당한 비율 계산
            float colwidth = Encoding.Default.GetBytes(str).Length * ratio;

            // 최소값 이상 최대값 미만으로 설정
            if (colwidth < min_width) { colwidth = min_width; }
            if (colwidth > max_width) { colwidth = max_width; }

            return colwidth;
        }

        /// <summary>
        /// Byte에 따른 컬럼길이 반환(2개 이상)
        /// </summary>
        /// <param name="arr_str">컬럼명(배열)</param>
        /// <param name="ratio">길이비율(기본 6.66)</param>
        /// <param name="min_width">최소길이(기본 100F)</param>
        /// <param name="max_width">최대길이(기본 200F)</param>
        /// <returns></returns>
        public float AutoColumnWidth(string[] arr_str, float ratio = (float)(20.0 / 3), float min_width = 100F, float max_width = 200F)
        {
            string str = "";

            // Byte가 가장 큰 변수 입력
            for (int row = 0; row < arr_str.Length; row++)
            {
                if (Encoding.Default.GetBytes(str).Length < Encoding.Default.GetBytes(arr_str[row]).Length)
                {
                    str = arr_str[row];
                }
            }

            // 적당한 비율 계산
            float colwidth = Encoding.Default.GetBytes(str).Length * ratio;

            // 최소값 이상 최대값 미만으로 설정
            if (colwidth < min_width) { colwidth = min_width; }
            if (colwidth > max_width) { colwidth = max_width; }

            return colwidth;
        }

        /// <summary>
        /// DataTable Column 변환
        /// </summary>
        /// <param name="sheet">시트</param>
        /// <param name="cols">컬럼</param>
        /// <returns></returns>
        public DataTable FindColumn(SheetView sheet, int cols)
        {
            // 컬럼명 저장
            string cols_name = sheet.Columns.Get(cols).Label;

            // 테이블 생성
            DataTable dt = new DataTable();

            // 컬럼 생성
            DataColumn dc = new DataColumn();
            dc.ColumnName = cols_name;
            dt.Columns.Add(dc);

            // 데이터 입력
            for (int row = 0; row < sheet.Rows.Count; row++)
            {
                DataRow dr = dt.NewRow();
                dr[cols_name] = sheet.Cells.Get(row, cols).Text;
                dt.Rows.Add(dr);
            }
            return dt;
        }

        /// <summary>
        /// DataTable Cell 변환
        /// </summary>
        /// <param name="sheet">시트</param>
        /// <param name="rows"></param>
        /// <param name="cols">컬럼</param>
        /// <returns></returns>
        public DataTable FindCell(SheetView sheet, int rows, int cols)
        {
            // 컬럼명 저장
            string cols_name = sheet.Columns.Get(cols).Label;

            // 테이블 생성
            DataTable dt = new DataTable();

            // 컬럼 생성
            DataColumn dc = new DataColumn();
            dc.ColumnName = cols_name;
            dt.Columns.Add(dc);

            // 데이터 입력
            DataRow dr = dt.NewRow();
            dr[cols_name] = sheet.Cells.Get(rows, cols).Text;
            dt.Rows.Add(dr);
            return dt;
        }
    }
}
