using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KoNEHS.Models
{
    class SQL
    {
        public static string SRVY_INFO(string srvy_id, string file_no)
        {
            // 기본정보
            string sql_list = "";
            sql_list = " SELECT SF.FILE_NAME, "
                     + "  SI.SRVY_ID, SI.SRVY_DATE, SI.NAME, SI.AGE, "
                     + "  COALESCE(NULLIF(SI.UR_CODE, ''), "
                     + "    CASE "
                     + "      WHEN SI.AGE <> '' AND SI.AGE NOT GLOB '*[^0-9]*' AND CAST(SI.AGE AS INTEGER) >= 0 AND CAST(SI.AGE AS INTEGER) <= 5 THEN 'S06' "
                     + "      WHEN SI.AGE <> '' AND SI.AGE NOT GLOB '*[^0-9]*' AND CAST(SI.AGE AS INTEGER) >= 6 AND CAST(SI.AGE AS INTEGER) <= 12 THEN 'S03' "
                     + "      WHEN SI.AGE <> '' AND SI.AGE NOT GLOB '*[^0-9]*' AND CAST(SI.AGE AS INTEGER) >= 13 AND CAST(SI.AGE AS INTEGER) <= 18 THEN 'S04' "
                     + "      WHEN SI.AGE <> '' AND SI.AGE NOT GLOB '*[^0-9]*' AND CAST(SI.AGE AS INTEGER) >= 19 THEN 'S05' "
                     + "      ELSE 'S00' END) AS UR_CODE, "
                     + "  SI.GENDER, SI.ZIP, SI.ADDRESS, "
                     + "  SI.BL_AT, SI.BL_QY, SI.UR_AT, SI.UR_QY "
                     + " FROM " + Variable.T_SRVY_FILE + " SF "
                     + " LEFT OUTER JOIN " + Variable.T_SRVY_INF + " SI ON SF.FILE_NO = SI.FILE_NO "
                     + " WHERE SF.FILE_NO = '" + file_no + "' AND SI.SRVY_ID = '" + srvy_id + "' ";
            return sql_list;
        }

        //public static string SRVY_RESULT(string file_stage, string cls_a)
        //{
        //    // 환경유해인자/임상결과 물질 조회
        //    string sql_list = "";
        //    sql_list = " SELECT CM1.MTRL_CLS_A AS GPA_CODE, CM2.MTRL_CLS_B AS GPB_CODE, SD.MTRL_MEDIA AS MD_CODE, M.MTRL_CODE, "
        //             + "  CM1.DESC_KOR AS GPA_NAME, CM2.DESC_KOR AS GPB_NAME, CM3.DESC_KOR AS MD_NAME, M.DESC_KOR AS MTRL_NAME, M.ATTRIBUTE1, MS.UNIT, SD.MTRL_CODE AS EXCEL_NAME, SD.MTRL_MEDIA "
        //             + " FROM " + Variable.T_SRVY_DET + " SD "
        //             + " LEFT OUTER JOIN " + Variable.T_MTRL_INF + " M ON SD.MTRL_CODE = M.MTRL_CODE "
        //             + " LEFT OUTER JOIN " + Variable.T_MTRL_STD + " MS ON M.MTRL_CODE = MS.MTRL_CODE "
        //             + " LEFT OUTER JOIN " + Variable.T_MTRL_INF + " CM1 ON CM1.MODULE = 'MTRL_CLS_A' AND M.MTRL_CLS_A = CM1.MTRL_CLS_A AND CM1.DEL_FLAG = 'N' "
        //             + " LEFT OUTER JOIN " + Variable.T_MTRL_INF + " CM2 ON CM2.MODULE = 'MTRL_CLS_B' AND M.MTRL_CLS_B = CM2.MTRL_CLS_B AND CM2.DEL_FLAG = 'N' "
        //             + " LEFT OUTER JOIN " + Variable.T_MTRL_INF + " CM3 ON CM3.MODULE = 'MTRL_MEDIA' AND SD.MTRL_MEDIA = CM3.MTRL_MEDIA AND CM3.DEL_FLAG = 'N' "
        //             + " WHERE SD.FILE_STAGE = '" + file_stage + "' AND GPA_CODE = '" + cls_a + "' AND SD.DEL_FLAG = 'N'"
        //             + " GROUP BY SD.MTRL_CODE, SD.MTRL_MEDIA ORDER BY M.MTRL_CODE ";
        //    return sql_list;
        //}
        public static string SRVY_RESULT(string file_stage, string cls_a)
        {
            // 환경유해인자/임상결과 물질 조회
            string sql_list = "";
            sql_list = " SELECT CM1.MTRL_CLS_A AS GPA_CODE, CM2.MTRL_CLS_B AS GPB_CODE, SD.MTRL_MEDIA AS MD_CODE, M.MTRL_CODE, "
                     + "  CM1.DESC_KOR AS GPA_NAME, CM2.DESC_KOR AS GPB_NAME, CM3.DESC_KOR AS MD_NAME, M.DESC_KOR AS MTRL_NAME, M.ATTRIBUTE1, "
                     + " (SELECT MS.UNIT FROM T_MTRL_STD MS WHERE SD.MTRL_CODE = MS.MTRL_CODE AND SD.MTRL_MEDIA = MS.MTRL_MEDIA "
                     + " ORDER BY CASE MS.UR_CODE WHEN 'S05' THEN 1 WHEN 'S00' THEN 2 ELSE 3 END LIMIT 1 ) AS UNIT, "
                     + " SD.MTRL_CODE AS EXCEL_NAME, SD.MTRL_MEDIA "
                     + " FROM " + Variable.T_SRVY_DET + " SD "
                     + " LEFT OUTER JOIN " + Variable.T_MTRL_INF + " M ON SD.MTRL_CODE = M.MTRL_CODE "
                     + " LEFT OUTER JOIN " + Variable.T_MTRL_INF + " CM1 ON CM1.MODULE = 'MTRL_CLS_A' AND M.MTRL_CLS_A = CM1.MTRL_CLS_A AND CM1.DEL_FLAG = 'N' "
                     + " LEFT OUTER JOIN " + Variable.T_MTRL_INF + " CM2 ON CM2.MODULE = 'MTRL_CLS_B' AND M.MTRL_CLS_B = CM2.MTRL_CLS_B AND CM2.DEL_FLAG = 'N' "
                     + " LEFT OUTER JOIN " + Variable.T_MTRL_INF + " CM3 ON CM3.MODULE = 'MTRL_MEDIA' AND SD.MTRL_MEDIA = CM3.MTRL_MEDIA AND CM3.DEL_FLAG = 'N' "
                     + " WHERE SD.FILE_STAGE = '" + file_stage + "' AND GPA_CODE = '" + cls_a + "' AND SD.DEL_FLAG = 'N'"
                     + " GROUP BY SD.MTRL_CODE, SD.MTRL_MEDIA ORDER BY M.MTRL_CODE ";
            return sql_list;
        }

        //public static string SRVY_REPORT(string srvy_id, string file_no)
        //{
        //    string sql_list = "";
        //    sql_list = " SELECT "
        //             + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = '" + Variable.MTRL_GA + "' AND MTRL_CLS_A = T.MTRL_CLS_A) AS 'MTRL_CLS_A', "
        //             + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = '" + Variable.MTRL_GB + "' AND MTRL_CLS_B = T.MTRL_CLS_B) AS 'MTRL_CLS_B', "
        //             + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = '" + Variable.MTRL_MD + "' AND MTRL_MEDIA = T.MTRL_MEDIA) AS 'MTRL_MEDIA', "
        //             + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = '" + Variable.MTRL_CD + "' AND MTRL_CODE = T.MTRL_CODE) AS 'MTRL_NAME', "
        //             + "  T.UR_CODE, T.FILE_STAGE, T.VAL, COALESCE(NULLIF(T.STD_MIN, ''), '-') AS 'STD_MIN', COALESCE(NULLIF(T.STD_MAX, ''), '-') AS 'STD_MAX', COALESCE(NULLIF(T.STD_HBM1, ''), '-') AS 'STD_HBM1', COALESCE(NULLIF(T.STD_HBM2, ''), '-') AS 'STD_HBM2', COALESCE(NULLIF(T.STD_REF, ''), '-') AS 'STD_REF', T.UNIT, "
        //             + "  (CASE "
        //             + "   WHEN T.VAL = '' THEN T.OPIN_NONE "
        //             + "   WHEN T.VAL <= T.STD_MIN AND T.OPIN_MIN <> '' THEN T.OPIN_MIN "
        //             + "   WHEN T.VAL < T.STD_MAX AND T.OPIN_MID <> '' THEN T.OPIN_MID "
        //             + "   WHEN T.VAL >= T.STD_MAX AND T.OPIN_MAX <> '' THEN T.OPIN_MAX "
        //             + "   WHEN T.VAL < T.STD_HBM1 AND T.OPIN_MIN_HBM1 <> '' THEN T.OPIN_MIN_HBM1 "
        //             + "   WHEN T.VAL <= T.STD_HBM2 AND T.OPIN_MIN_HBM2 <> '' THEN T.OPIN_MIN_HBM2 "
        //             + "   WHEN T.VAL > T.STD_HBM2 AND T.OPIN_MAX_HBM2 <> '' THEN T.OPIN_MAX_HBM2 "
        //             + "   WHEN T.VAL < T.STD_REF AND T.OPIN_MIN_REF <> '' THEN T.OPIN_MIN_REF "
        //             + "   WHEN T.VAL >= T.STD_REF AND T.OPIN_MAX_REF <> '' THEN T.OPIN_MAX_REF "
        //             + "   ELSE T.OPIN_ALL END) AS 'OPIN_STR', T.OPIN_ALL "
        //             + " FROM ( "
        //             + "  SELECT *, (SELECT CAST(significant(VALUE, 3) AS DOUBLE) FROM " + Variable.T_SRVY_DET + " WHERE SRVY_ID = SI.SRVY_ID AND MTRL_CODE = M.MTRL_CODE) AS 'VAL' "
        //             + "  FROM " + Variable.T_SRVY_INF + " SI, " + Variable.T_MTRL_MSR + " MR "
        //             + "  INNER JOIN " + Variable.T_MTRL_INF + " M ON MR.MTRL_CODE = M.MTRL_CODE AND MR.MTRL_MEDIA = M.MTRL_MEDIA "
        //             + "  INNER JOIN " + Variable.T_MTRL_OPIN + " MP ON M.MTRL_CODE = MP.MTRL_CODE AND M.MTRL_MEDIA = MP.MTRL_MEDIA "
        //             + "  INNER JOIN " + Variable.T_MTRL_STD + " MS ON M.MTRL_CODE = MS.MTRL_CODE AND M.MTRL_MEDIA = MS.MTRL_MEDIA "
        //             + "   AND MS.UR_CODE = (CASE "
        //             + "    WHEN SI.AGE >= 15 AND SI.AGE <= 49 AND SI.GENDER = 'F' AND MS.UR_CODE = 'S01' THEN 'S01' " // 가임기 여성
        //             + "    WHEN SI.AGE >= 14 AND SI.GENDER = 'M' AND MS.UR_CODE = 'S02' THEN 'S02' " // 14세 이상 남성 및 그 외 일반인
        //             + "    WHEN SI.AGE <= 13 AND MS.UR_CODE = 'S03' THEN 'S03' " // 어린이
        //             + "    WHEN SI.AGE >= 14 AND AGE <= 19 AND MS.UR_CODE = 'S04' THEN 'S04' " // 청소년
        //             + "    WHEN SI.AGE >= 20 AND MS.UR_CODE = 'S05' THEN 'S05' " // 성인
        //             + "    WHEN MS.UR_CODE = 'S00' THEN 'S00' ELSE 'N' END) " // 전체
        //             + "  WHERE SI.SRVY_ID = '" + srvy_id + "' AND MS.UR_CODE IS NOT NULL AND VAL IS NOT NULL AND SI.FILE_NO = '" + file_no + "'"
        //             + "  ORDER BY (CASE WHEN M.MTRL_CLS_A = '' THEN 1 ELSE 0 END), "
        //             + "   (SELECT CAST(SORT_ORDER AS INTEGER) FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CLS_A' AND MTRL_CLS_A = M.MTRL_CLS_A), M.MTRL_CLS_B, "
        //             + "   (SELECT CAST(SORT_ORDER AS INTEGER) FROM " + Variable.T_CD_MST + " WHERE MODULE = 'MODULE' AND CODE = M.MODULE), M.MTRL_CODE, "
        //             + "   (SELECT CAST(SORT_ORDER AS INTEGER) FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = M.MTRL_MEDIA) "
        //             + " ) T ";
        //    return sql_list;
        //}
        //public static string SRVY_REPORT(string srvy_id, string file_no, string ur_code)
        //{
        //    string sql_list = "";
        //    sql_list = " SELECT "
        //             + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = '" + Variable.MTRL_GA + "' AND MTRL_CLS_A = T.MTRL_CLS_A) AS 'MTRL_CLS_A', "
        //             + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = '" + Variable.MTRL_GB + "' AND MTRL_CLS_B = T.MTRL_CLS_B) AS 'MTRL_CLS_B', "
        //             + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = '" + Variable.MTRL_MD + "' AND MTRL_MEDIA = T.MTRL_MEDIA) AS 'MTRL_MEDIA', "
        //             + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = '" + Variable.MTRL_CD + "' AND MTRL_CODE = T.MTRL_CODE) AS 'MTRL_NAME', "
        //             + "  T.UR_CODE, T.FILE_STAGE, COALESCE(NULLIF(T.VAL, ''), '0') AS VAL, COALESCE(NULLIF(T.STD_MIN, ''), '-') AS 'STD_MIN', COALESCE(NULLIF(T.STD_MAX, ''), '-') AS 'STD_MAX', COALESCE(NULLIF(T.STD_HBM1, ''), '-') AS 'STD_HBM1', COALESCE(NULLIF(T.STD_HBM2, ''), '-') AS 'STD_HBM2', COALESCE(NULLIF(T.STD_REF, ''), '-') AS 'STD_REF', T.UNIT, "
        //             + "  COALESCE(NULLIF((CASE "
        //             + "   WHEN T.VAL = '' THEN T.OPIN_NONE "           // 공백일 때
        //             + "   WHEN T.VAL < T.STD_HBM1 AND T.OPIN_MIN_HBM1 <> '' THEN T.OPIN_MIN_HBM1 "     //HBM1 미만
        //             + "   WHEN T.VAL <= T.STD_HBM2 AND T.OPIN_MIN_HBM2 <> '' THEN T.OPIN_MIN_HBM2 "    // HBM2 이하
        //             + "   WHEN T.VAL > T.STD_HBM2 AND T.OPIN_MAX_HBM2 <> '' THEN T.OPIN_MAX_HBM2 "     // GBM2 초과    
        //             + "   WHEN T.VAL < T.STD_MAX AND T.OPIN_MID <> '' THEN T.OPIN_MID "                // 95분위수 미만
        //             + "   WHEN T.VAL >= T.STD_MAX AND T.OPIN_MAX <> '' THEN T.OPIN_MAX "               // 95분위수 이상
        //             + "   WHEN T.VAL <= T.STD_MIN AND T.OPIN_MIN <> '' THEN T.OPIN_MIN "               // 최소값 이하
        //             + "   WHEN T.VAL < T.STD_REF AND T.OPIN_MIN_REF <> '' THEN T.OPIN_MIN_REF "
        //             + "   WHEN T.VAL >= T.STD_REF AND T.OPIN_MAX_REF <> '' THEN T.OPIN_MAX_REF "
        //             + "   ELSE T.OPIN_ALL END), ''), '귀하의 경우 환경유해물질이 검출되었으나 일반인의 대부분(95%)에서 나타나는 범위에 속합니다.') AS 'OPIN_STR', T.OPIN_ALL "
        //             + " FROM ( "                                         
        //             + "  SELECT *, SD.VALUE AS VAL "
        //             + "  FROM T_SRVY_DET SD "
        //             + "  LEFT OUTER JOIN T_SRVY_INF SI ON SD.SRVY_ID = SI.SRVY_ID AND SD.FILE_NO = SI.FILE_NO "
        //             + "  LEFT OUTER JOIN T_MTRL_MSR MR ON SD.MTRL_CODE = MR.MTRL_CODE AND SD.MTRL_MEDIA = mr.MTRL_MEDIA "
        //             + "  LEFT OUTER JOIN T_MTRL_MST M ON MR.MTRL_CODE = M.MTRL_CODE AND MR.MTRL_MEDIA = M.MTRL_MEDIA "
        //             + "  LEFT OUTER JOIN T_MTRL_OPIN MP ON M.MTRL_CODE = MP.MTRL_CODE AND M.MTRL_MEDIA = MP.MTRL_MEDIA "
        //             + "  LEFT OUTER JOIN T_MTRL_STD MS ON M.MTRL_CODE = MS.MTRL_CODE AND M.MTRL_MEDIA = MS.MTRL_MEDIA   AND MS.UR_CODE = '" + ur_code + "'  "
        //             + "  WHERE SD.SRVY_ID = '" + srvy_id + "' AND SD.FILE_NO = '" + file_no + "'  "
        //             + "  ORDER BY (CASE WHEN M.MTRL_CLS_A = '' THEN 1 ELSE 0 END), "
        //             + "   (SELECT CAST(SORT_ORDER AS INTEGER) FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CLS_A' AND MTRL_CLS_A = M.MTRL_CLS_A), M.MTRL_CLS_B, "
        //             + "   (SELECT CAST(SORT_ORDER AS INTEGER) FROM " + Variable.T_CD_MST + " WHERE MODULE = 'MODULE' AND CODE = M.MODULE), M.MTRL_CODE, "
        //             + "   (SELECT CAST(SORT_ORDER AS INTEGER) FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = M.MTRL_MEDIA) "
        //             + " ) T ";
        //    return sql_list;
        //}
        public static string SRVY_REPORT(string srvy_id, string file_no, string ur_code)
        {
            string sql_list = "";
            sql_list = " SELECT "
                     + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = '" + Variable.MTRL_GA + "' AND MTRL_CLS_A = T.MTRL_CLS_A) AS 'MTRL_CLS_A', "
                     + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = '" + Variable.MTRL_GB + "' AND MTRL_CLS_B = T.MTRL_CLS_B) AS 'MTRL_CLS_B', "
                     + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = '" + Variable.MTRL_MD + "' AND MTRL_MEDIA = T.MTRL_MEDIA) AS 'MTRL_MEDIA', "
                     + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = '" + Variable.MTRL_CD + "' AND MTRL_CODE = T.MTRL_CODE) AS 'MTRL_NAME', "
                     + "  T.UR_CODE, T.FILE_STAGE, COALESCE(NULLIF(T.VAL, ''), '0') AS VAL, COALESCE(NULLIF(T.STD_MIN, ''), '-') AS 'STD_MIN', COALESCE(NULLIF(T.STD_MAX, ''), '-') AS 'STD_MAX', COALESCE(NULLIF(T.STD_HBM1, ''), '-') AS 'STD_HBM1', COALESCE(NULLIF(T.STD_HBM2, ''), '-') AS 'STD_HBM2', COALESCE(NULLIF(T.STD_REF, ''), '-') AS 'STD_REF', T.UNIT, "
                     + "  T.MTRL_MEDIA AS 'MTRL_MEDIA_CD', T.MTRL_CODE, T.DESC_SHT "
                     + " FROM ( "
                     + "  SELECT *, SD.VALUE AS VAL "
                     + "  FROM T_SRVY_DET SD "
                     + "  LEFT OUTER JOIN T_SRVY_INF SI ON SD.SRVY_ID = SI.SRVY_ID AND SD.FILE_NO = SI.FILE_NO "
                     + "  LEFT OUTER JOIN T_MTRL_MSR MR ON SD.MTRL_CODE = MR.MTRL_CODE AND SD.MTRL_MEDIA = mr.MTRL_MEDIA "
                     + "  LEFT OUTER JOIN T_MTRL_MST M ON MR.MTRL_CODE = M.MTRL_CODE AND MR.MTRL_MEDIA = M.MTRL_MEDIA "
                     + "  LEFT OUTER JOIN T_MTRL_OPIN MP ON M.MTRL_CODE = MP.MTRL_CODE AND M.MTRL_MEDIA = MP.MTRL_MEDIA "
                     + "  LEFT OUTER JOIN T_MTRL_STD MS ON M.MTRL_CODE = MS.MTRL_CODE AND M.MTRL_MEDIA = MS.MTRL_MEDIA   AND MS.UR_CODE = '" + ur_code + "'  "
                     + "  WHERE SD.SRVY_ID = '" + srvy_id + "' AND SD.FILE_NO = '" + file_no + "' AND MR.DEL_FLAG = 'N' "
                     + "  ORDER BY (CASE WHEN M.MTRL_CLS_A = '' THEN 1 ELSE 0 END), "
                     + "   (SELECT CAST(SORT_ORDER AS INTEGER) FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CLS_A' AND MTRL_CLS_A = M.MTRL_CLS_A), "
                     + "   (SELECT CAST(SORT_ORDER AS INTEGER) FROM T_MTRL_MST WHERE MODULE = 'MTRL_CLS_B' AND MTRL_CLS_B = M.MTRL_CLS_B), "
                     + "   (SELECT CAST(SORT_ORDER AS INTEGER) FROM " + Variable.T_CD_MST + " WHERE MODULE = 'MODULE' AND CODE = M.MODULE), "
                     + "   (SELECT CAST(SORT_ORDER AS INTEGER) FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = M.MTRL_MEDIA), "
                     + "   (SELECT CAST(SORT_ORDER AS INTEGER) FROM T_MTRL_MST WHERE MODULE = 'MTRL_CODE' AND MTRL_CODE = M.MTRL_CODE) "
                     + " ) T ";
            return sql_list;
        }

        public static string GetUrCode(string age)
        {
            string urCode = "";
            int val = -1;

            if (!Int32.TryParse(age, out val))
                return "S00";

            if (val >= 0 && val <= 5)
                urCode = "S06";
            else if (val >= 6 && val <= 12)
                urCode = "S03";
            else if (val >= 13 && val <= 18)
                urCode = "S04";
            else if (val >= 19)
                urCode = "S05";
            else
                urCode = "S00";
            return urCode;
        }

        public static string GetUrCodeBySubject(string subjectValue, string legacyAge)
        {
            string normalizedValue = NormalizeSubjectValue(subjectValue);
            if (normalizedValue == "S06" || normalizedValue == "S03" || normalizedValue == "S04" || normalizedValue == "S05")
                return normalizedValue;

            if (string.IsNullOrWhiteSpace(subjectValue))
                return GetUrCode(legacyAge);

            return "S00";
        }

        public static string GetUrCodeByRequiredSubject(string subjectValue)
        {
            string normalizedValue = NormalizeSubjectValue(subjectValue);
            if (normalizedValue == "S06" || normalizedValue == "S03" || normalizedValue == "S04" || normalizedValue == "S05")
                return normalizedValue;

            return "S00";
        }

        public static string GetUrName(string urCode)
        {
            switch (NormalizeSubjectValue(urCode))
            {
                case "S06":
                    return "\uC601\uC720\uC544";
                case "S03":
                    return "\uCD08\uB4F1\uD559\uC0DD";
                case "S04":
                    return "\uC911\uACE0\uB4F1\uD559\uC0DD";
                case "S05":
                    return "\uC131\uC778";
                default:
                    return "";
            }
        }

        public static DataTable GetUrSubjectGroups()
        {
            DataTable table = new DataTable();
            table.Columns.Add("CODE");
            table.Columns.Add("DESC_KOR");

            table.Rows.Add("S06", "\uC601\uC720\uC544");
            table.Rows.Add("S03", "\uCD08\uB4F1\uD559\uC0DD");
            table.Rows.Add("S04", "\uC911\uACE0\uB4F1\uD559\uC0DD");
            table.Rows.Add("S05", "\uC131\uC778");

            return table;
        }

        private static string NormalizeSubjectValue(string subjectValue)
        {
            if (string.IsNullOrWhiteSpace(subjectValue))
                return "";

            string value = subjectValue.Trim().ToUpperInvariant();
            switch (value)
            {
                case "S06":
                case "\uC601\uC720\uC544":
                    return "S06";
                case "S03":
                case "\uCD08\uB4F1\uD559\uC0DD":
                case "\uCD08\uB4F1\uD559\uC0DD(\uC5B4\uB9B0\uC774)":
                    return "S03";
                case "S04":
                case "\uC911\uACE0\uB4F1\uD559\uC0DD":
                case "\uC911\uACE0\uB4F1\uD559\uC0DD(\uCCAD\uC18C\uB144)":
                    return "S04";
                case "S05":
                case "\uC131\uC778":
                    return "S05";
                default:
                    return "";
            }
        }
    }
}
