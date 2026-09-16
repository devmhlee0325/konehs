using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;

namespace KoNEHS
{
    class Fn_CodeManager
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        /// <summary>
        /// 성별코드 찾기
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public string Find_GenderCode(string str)
        {
            string gender_code;
            string sql_list = "SELECT CODE FROM " + Variable.T_CD_MST + " WHERE MODULE = 'SRVY_SEX' AND ATTRIBUTE1 LIKE '%" + str + "%'";
            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);
            gender_code = ds_list.Tables[0].Rows[0]["CODE"].ToString();
            return gender_code;
        }

        public string CreateStageCode()
        {
            string stage_code;
            string sql_list = "SELECT PRINTF('%02d', MAX(CAST(CODE AS INTEGER)) + 1) AS 'NEW_CODE' FROM " + Variable.T_CD_MST + " WHERE MODULE = 'SRVY_STAGE' ";
            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);
            stage_code = ds_list.Tables[0].Rows[0]["NEW_CODE"].ToString();
            return stage_code;
        }
    }
}
