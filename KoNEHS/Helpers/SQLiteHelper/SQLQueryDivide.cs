using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SQLiteHelper
{
    public class SQLQueryDivide
    {
        // DB 연결
        SQLQueryExecute conn = new SQLQueryExecute();

        public SQLQueryDivide() { }

        /// <summary>
        /// 쿼리문 분할 실행
        /// </summary>
        /// <param name="sql">SQL QUERY 실행문</param>
        /// <param name="sql_default">SQL QUERY 선언문</param>
        /// <param name="row">현재 ROW</param>
        /// <param name="div">분할기준 ROW</param>
        /// <returns></returns>
        public string Save(string sql, string sql_default, int row, int div)
        {
            if ((row + 1) % div == 0)
            {
                sql = sql.Substring(0, sql.Length - 1);
                conn.SaveQuery(sql);
                sql = sql_default;
            }

            return sql;
        }

        /// <summary>
        /// 쿼리문 분할 실행
        /// </summary>
        /// <param name="sql">SQL QUERY 실행문</param>
        /// <param name="sql_default">SQL QUERY 선언문</param>
        /// <param name="row">현재 ROW</param>
        /// <param name="row_max">최대 ROW</param>
        /// <param name="div">분할기준 ROW</param>
        /// <returns></returns>
        public string Save(string sql, string sql_default, int row, int row_max, int div)
        {
            if ((row + 1) % div == 0)
            {
                LoadingForm.EditText("잠시만 기다려 주세요", "저장중 입니다 (" + (row + 1) / div + "/" + row_max / div + ")");
                sql = sql.Substring(0, sql.Length - 1);
                conn.SaveQuery(sql);
                sql = sql_default;
            }

            return sql;
        }

        /// <summary>
        /// 쿼리문 분할 실행
        /// </summary>
        /// <param name="sql">SQL QUERY 실행문</param>
        /// <param name="sql_default">SQL QUERY 선언문</param>
        /// <param name="row">현재 ROW</param>
        /// <param name="col">현재 COLUMN</param>
        /// <param name="row_max">최대 ROW</param>
        /// <param name="col_max">최대 COLUMN</param>
        /// <param name="div">분할기준 ROW</param>
        /// <returns></returns>
        public string Save(string sql, string sql_default, int row, int col, int row_max, int col_max, int div)
        {
            if (((row * col_max) + col + 1) % div == 0)
            {
                LoadingForm.EditText("잠시만 기다려 주세요", "저장중 입니다 (" + (((row * col_max) + col + 1) / div) + "/" + (row_max * col_max) / div + ")");
                sql = sql.Substring(0, sql.Length - 1);
                conn.SaveQuery(sql);
                sql = sql_default;
            }

            return sql;
        }
    }
}
