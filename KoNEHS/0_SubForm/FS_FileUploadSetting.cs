using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KoNEHS
{
    public partial class FS_FileUploadSetting : Form
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        DataTable dt_excel;

        public FS_FileUploadSetting()
        {
            InitializeComponent();
        }

        private void FS_FileUploadSetting_Load(object sender, EventArgs e)
        {
            // 컨트롤 초기화
            Init_SetControl();

            // Form 명칭
            this.Text = label_TITLE_MAIN.Text;

            // 이벤트 추가
            new WinFormHelper.Event.FormMoveHelper(this, Image_Header);
            Btn_LoadFile.Click += new EventHandler(Btn_LoadFile_Click);
            Btn_Stage.Click += new EventHandler(Btn_Stage_Click);
            Btn_Apply.Click += new EventHandler(Btn_Apply_Click);
            Btn_Close.Click += new EventHandler(Btn_Close_Click);
            Image_Exit.Click += new EventHandler(Btn_Close_Click);
        }

        private void Init_SetControl()
        {
            string sql_list;
            DataSet ds_list;

            // ComboBox 설정: 조사 차수/기수
            sql_list = " SELECT MODULE, CODE, DESC_KOR, DESC_ENG, DESC_SHT "
                     + " FROM " + Variable.T_CD_MST + ""
                     + " WHERE MODULE = 'SRVY_STAGE' AND DEL_FLAG = 'N' "
                     + " ORDER BY CAST(SORT_ORDER AS INTEGER) ";
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            new WinFormHelper.Control.ComboBoxHelper(comboBox_SG, ds_list, "CODE", "DESC_KOR", "선택하세요");

            // 컨트롤 상태 초기화
            fn_ControlState(false);
        }

        private void fn_LoadFile()
        {
            // 파일 업로드
            OpenFileDialog openDlg = new OpenFileDialog();
            openDlg.Filter = "Excel 통합 문서(*.xlsx)|*.xls*"; //모든 파일(*.*)|*.*
            if (openDlg.ShowDialog() == DialogResult.OK)
            {
                // 1.엑셀 DataTable 입력: OLEDB 오류시 Interop Excel 진행
                dt_excel = new LoadExcel().OpenXmlWorkbook(openDlg.FileName);

                if (dt_excel == null)
                {
                    return; //error
                }


                // 2.컬럼명 Validation
                if (!fn_Validation_ExcelColumn(dt_excel)) 
                {
                    string msg = "엑셀 양식이 변경 또는 삭제되어 정확한 결과를 보장할 수 없습니다."
                                + "\n데이터는 처리되지만, 분석 결과에 오류가 발생할 수 있습니다."
                                + "\n원본 양식을 유지해주세요.";
                    MessageBox.Show(new Form { TopMost = true }, msg, "알림", MessageBoxButtons.OK); return; 
                }

                int validationNum = DatetimeFormatValidation(dt_excel);
                if (validationNum > 0) 
                {
                    if (validationNum == 1)
                    { MessageBox.Show("조사일자 양식에 맞지 않습니다.", "알림"); return; }
                    else if (validationNum == 2)
                    { MessageBox.Show("나이 양식에 맞지 않습니다.", "알림"); return; }
                    else if (validationNum == 3)
                    { MessageBox.Show("대상자 구분은 영유아, 초등학생, 중고등학생, 성인 또는 S06, S03, S04, S05 중 하나로 입력해 주세요.", "알림"); return; }
                }

                // 3. 파일명 등록
                textBox_FN.Text = openDlg.SafeFileName;

                // 4. 컨트롤 상태 변경
                fn_ControlState(true);
            }
        }

        private void fn_ControlState(bool flag_file)
        {
            // 컨트롤 상태 변경
            if (!flag_file)
            {
                textBox_FN.Text = "파일을 선택하세요";
                textBox_FN.Enabled = false;
                comboBox_SG.Enabled = false;
                textBox_RN.Enabled = false;
                textBox_RK.Enabled = false;
            }
            else
            {
                textBox_FN.Enabled = true;
                comboBox_SG.Enabled = true;
                textBox_RN.Enabled = true;
                textBox_RK.Enabled = true;
            }
        }

        private bool fn_Validation()
        {
            if (!textBox_FN.Enabled) { MessageBox.Show("파일을 선택하세요", "알림"); return false; }
            if (comboBox_SG.SelectedIndex == 0) { MessageBox.Show("조사 차수를 선택하세요", "알림"); return false; }
            if (textBox_RN.Text.Trim().Length == 0) { MessageBox.Show("등록자를 입력하세요", "알림"); return false; }

            return true;
        }

        private bool fn_Validation_ExcelColumn(DataTable dt)
        {
            string sql_list;

            // 컬럼명 검색
            sql_list = " SELECT CODE, DESC_KOR FROM " + Variable.T_CD_MST + " "
                     + " WHERE MODULE = 'SRVY_EXCEL_NAME' AND DEL_FLAG = 'N' "
                     + " ORDER BY CAST(SORT_ORDER AS INTEGER) ";
            DataTable ds_col = (DataTable)conn.LoadQueryTable(sql_list);

            //컬럼명 일치여부 확인
            for (int col = 0; col < ds_col.Rows.Count; col++)
            {
                if (ds_col.Rows[col]["CODE"].ToString() == dt.Columns[col].ColumnName.ToString()) { }
                else return false;

                if (ds_col.Rows[col]["DESC_KOR"].ToString() == dt.Rows[0][col].ToString()) { }
                else return false;
            }

            // 모든 검사를 통과했다면 true 반환
            return true;
        }

        private int DatetimeFormatValidation(DataTable dt)
        {
            // 1. "SRVY_DATE" 컬럼이 DataTable에 존재하는지 확인
            if (!dt.Columns.Contains("SRVY_DATE"))
            {
                return 1; // "SRVY_DATE" 컬럼을 찾을 수 없습니다.
            }
            if (!dt.Columns.Contains("UR_CODE"))
            {
                return 3;
            }

            // 2. SRVY_DATE 컬럼의 데이터를 1번째 행부터 검사 (인덱스 1부터 시작)
            string dateFormat = "yyyy-MM-dd"; // 검사할 날짜 형식
            CultureInfo culture = CultureInfo.InvariantCulture; // 엄격한 형식 검사

            // for 루프를 사용하여 인덱스 1부터 시작하여 dt.Rows.Count 전까지 순회합니다.
            // dt.Rows.Count가 0 또는 1인 경우 이 루프는 실행되지 않습니다 (올바른 동작).
            for (int i = 1; i < dt.Rows.Count; i++)
            {
                // 현재 행(i번째 행)을 가져옵니다.
                DataRow row = dt.Rows[i];

                // 등록번호(SRVY_ID)가 비어있는 행은 저장 대상이 아니므로 검증에서 제외
                if (dt.Columns.Contains("SRVY_ID") && string.IsNullOrWhiteSpace(Convert.ToString(row["SRVY_ID"])))
                    continue;

                // SRVY_DATE 컬럼의 값을 가져옵니다.
                object dateValue = row["SRVY_DATE"];
                object ageValue = row["AGE"];
                object urCodeValue = row["UR_CODE"];

                // DBNull.Value 또는 null 인 경우 (값이 비어있음) - 유효성 검사 실패 처리
                if (dateValue == DBNull.Value || dateValue == null)
                {
                    return 1;
                }

                if (ageValue == DBNull.Value || ageValue == null)
                    return 2;
                if (urCodeValue == DBNull.Value || urCodeValue == null)
                    return 3;

                // 값을 string으로 안전하게 변환합니다.
                string dateString = Convert.ToString(dateValue);
                string ageString = Convert.ToString(ageValue);
                string urCodeString = Convert.ToString(urCodeValue);

                // 변환된 문자열이 비어있거나 공백만 포함하는 경우 - 유효성 검사 실패 처리
                if (string.IsNullOrWhiteSpace(dateString))
                {
                    return 1;
                }

                if (!Int32.TryParse(ageString, out int age))
                {
                    return 2;
                }
                if (Models.SQL.GetUrCodeByRequiredSubject(urCodeString) == "S00")
                {
                    return 3;
                }

                // DateTime.TryParseExact를 사용하여 지정된 형식으로 정확하게 파싱 가능한지 확인
                DateTime parsedDate;
                if (!DateTime.TryParseExact(dateString, dateFormat, culture, DateTimeStyles.None, out parsedDate))
                {
                    // 파싱 실패: 입력 문자열이 "yyyy-MM-dd" 형식과 정확히 일치하지 않음
                    return 1; // 1번째 행부터 형식 잘못된 데이터를 발견했습니다.
                }

                // 이 행은 형식이 맞음. 다음 행으로 넘어갑니다.
            }

            // *** SRVY_DATE 컬럼 데이터 형식 유효성 검사 끝 ***
            return 0;
        }

        private bool fn_SaveDataTable(DataTable dt_excel, string file_name)
        {
            string sql_list;
            string file_no;
            string sql_save;
            string sql_delete;

            string file_Stage = comboBox_SG.SelectedValue.ToString();
            string file_RegName = textBox_RN.Text;
            string file_Remarks = textBox_RK.Text;

            // 로딩창 실행
            DevExpressHelper.Loading.Open();

            // FILE_NO 검색
            sql_list = " SELECT IFNULL(MAX(FILE_NO), 0) + 1 FROM " + Variable.T_SRVY_INF + "";
            DataSet ds_fn = (DataSet)conn.LoadQuery(sql_list);
            file_no = ds_fn.Tables[0].Rows[0][0].ToString();

            // 컬럼명 검색
            sql_list = " SELECT CODE, DESC_KOR FROM " + Variable.T_CD_MST + " "
                     + " WHERE MODULE = 'SRVY_EXCEL_NAME' AND DEL_FLAG = 'N' "
                     + " ORDER BY SORT_ORDER ";
            DataTable ds_col = (DataTable)conn.LoadQueryTable(sql_list);

            // 업로드 실패시 데이터 삭제 쿼리문
            sql_delete = "DELETE FROM " + Variable.T_SRVY_FILE + " WHERE FILE_NO = '" + file_no + "';"
                       + "DELETE FROM " + Variable.T_SRVY_INF + " WHERE FILE_NO = '" + file_no + "';"
                       + "DELETE FROM " + Variable.T_SRVY_DET + " WHERE FILE_NO = '" + file_no + "';";


            try
            {
                // T_SRVY_FILE 업로드 쿼리문
                sql_save = " INSERT OR IGNORE INTO " + Variable.T_SRVY_FILE + " VALUES( " + file_no + ", "
                     + "  '" + file_Stage + "', "
                     + "  '" + file_name.Substring(0, file_name.LastIndexOf('.')) + "', "
                     + "  '" + file_RegName + "', "
                     + "  '" + file_Remarks + "', "
                     + "  NULL, 'N', '" + DateTime.Now.ToString("yyyy-MM-dd") + "', NULL "
                     + " ); ";

                conn.SaveQuery(sql_save); 
            } catch { DevExpressHelper.Loading.Close(); conn.SaveQuery(sql_delete);  return false; }

            try
            {
                // T_SRVY_INF 업로드 쿼리문
                sql_save = " INSERT OR IGNORE INTO " + Variable.T_SRVY_INF
                         + " (FILE_NO, FILE_STAGE, SRVY_ID, SRVY_DATE, NAME, AGE, UR_CODE, GENDER, ZIP, AREA, ADDRESS, BL_AT, BL_QY, UR_AT, UR_QY, REMARKS, SORT_ORDER, DEL_FLAG, REG_DATE, UPD_DATE) VALUES ";
                bool hasSurveyRows = false;
                for (int row = 1; row < dt_excel.Rows.Count; row++)
                {
                    // ID가 빈칸이 아니면 진행
                    if (!string.IsNullOrWhiteSpace(GetExcelValue(dt_excel.Rows[row], "SRVY_ID")))
                    {
                        // 성별코드 부여
                        string gender = GetExcelValue(dt_excel.Rows[row], "GENDER");
                        string gender_code = new Fn_CodeManager().Find_GenderCode(gender);
                        string age = GetExcelValue(dt_excel.Rows[row], "AGE");
                        string urCode = Models.SQL.GetUrCodeByRequiredSubject(GetExcelValue(dt_excel.Rows[row], "UR_CODE"));
                        if (urCode == "S00")
                            throw new InvalidOperationException("Invalid UR_CODE");

                        // 날짜형식 변환
                        DateTime datefmt;
                        string date_desc;
                        try { 
                            datefmt = Convert.ToDateTime(GetExcelValue(dt_excel.Rows[row], "SRVY_DATE"));
                            date_desc = string.Format("{0:yyyy-MM-dd}", datefmt);
                        }
                        catch { DevExpressHelper.Loading.Close(); date_desc = GetExcelValue(dt_excel.Rows[row], "SRVY_DATE"); }
                    
                
                        sql_save += "( " + file_no + ", "
                                  + SqlValue(file_Stage) + ","
                                  + SqlValue(GetExcelValue(dt_excel.Rows[row], "SRVY_ID")) + ","
                                  + SqlValue(date_desc) + ","
                                  + SqlValue(GetExcelValue(dt_excel.Rows[row], "NAME")) + ","
                                  + SqlValue(age) + ","
                                  + SqlValue(urCode) + ","
                                  + SqlValue(gender_code) + ","
                                  + SqlValue(GetExcelValue(dt_excel.Rows[row], "ZIP").PadLeft(5, '0')) + ","
                                  + SqlValue(GetExcelValue(dt_excel.Rows[row], "AREA")) + ","
                                  + SqlValue(GetExcelValue(dt_excel.Rows[row], "ADDRESS")) + ","
                                  + SqlValue(GetExcelValue(dt_excel.Rows[row], "BL_AT")) + ","
                                  + SqlValue(GetExcelValue(dt_excel.Rows[row], "BL_QY")) + ","
                                  + SqlValue(GetExcelValue(dt_excel.Rows[row], "UR_AT")) + ","
                                  + SqlValue(GetExcelValue(dt_excel.Rows[row], "UR_QY")) + ","
                                  + " NULL,'" + (row + 1) + "','N','" + DateTime.Now.ToString("yyyy-MM-dd") + "',NULL"
                                  + "),";
                        hasSurveyRows = true;
                    }
                }
                if (!hasSurveyRows)
                    throw new InvalidOperationException("No survey rows");
                sql_save = sql_save.Substring(0, sql_save.Length - 1);
                conn.SaveQuery(sql_save); 
            } catch (Exception ex){ DevExpressHelper.Loading.Close(); conn.SaveQuery(sql_delete); return false; }


            if(dt_excel.Columns.Count > ds_col.Rows.Count)
            {
                try
                {
                    // T_SRVY_DET 업로드 쿼리문
                    sql_save = " INSERT OR IGNORE INTO " + Variable.T_SRVY_DET + " VALUES ";
                    for (int row = 1; row < dt_excel.Rows.Count; row++)
                    {
                        for (int col = ds_col.Rows.Count; col < dt_excel.Columns.Count; col++)
                        {
                            // ID가 빈칸이 아니면 진행
                            if (!string.IsNullOrWhiteSpace(GetExcelValue(dt_excel.Rows[row], "SRVY_ID")))
                            {
                                string[] colName = dt_excel.Columns[col].ColumnName.ToString().Split('_');
                                sql_save += "( " + file_no + ", "
                                          + " '" + file_Stage + "',"
                                          + SqlValue(GetExcelValue(dt_excel.Rows[row], "SRVY_ID")) + ","
                                          + " '" + colName[1] + "',"
                                          + " '" + dt_excel.Rows[row][col].ToString() + "',"
                                          + " NULL,'" + row.ToString() + "','N','" + DateTime.Now.ToString("yyyy-MM-dd") + "',NULL,"
                                          + " '" + colName[0] + "'"
                                          + "),";
                            }
                        }
                    }
                    sql_save = sql_save.Substring(0, sql_save.Length - 1);
                    conn.SaveQuery(sql_save);
                }
                catch { DevExpressHelper.Loading.Close(); conn.SaveQuery(sql_delete); return false; }
            }

            // 로딩창 닫기
            DevExpressHelper.Loading.Close();

            //// 엑셀 컬럼명이 물질명과 맵핑되는지 확인
            //sql_list = "SELECT ATTRIBUTE1 FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_CODE'";
            //DataSet ds_match = (DataSet)conn.LoadQuery(sql_list);
            //for (int col = ds_col.Rows.Count; col < dt_excel.Columns.Count; col++)
            //{
            //    //string[] colName = dt_excel.Columns[col].ColumnName.ToString().Split('_');
            //    string colName = dt_excel.Rows[0][col].ToString();
            //    if (ds_match.Tables[0].Select("ATTRIBUTE1 = '" + colName + "'").Count() == 0)
            //    {
            //        new FS_MatchMaterialName(colName).ShowDialog();
            //    }
            //}

            return true;
        }

        private string GetExcelValue(DataRow row, string columnName)
        {
            if (row.Table.Columns.Contains(columnName) == false)
                return "";

            return row[columnName] == null ? "" : row[columnName].ToString();
        }

        private string SqlValue(string value)
        {
            return " '" + (value ?? "").Replace("'", "''") + "'";
        }

        private void Btn_LoadFile_Click(object sender, EventArgs e)
        {
            // 파일 Load
            fn_LoadFile();
        }

        private void Btn_Stage_Click(object sender, EventArgs e)
        {
            new FS_SearchStage().ShowDialog();
            Init_SetControl();
        }

        private void Btn_Apply_Click(object sender, EventArgs e)
        {
            // 예외처리
            if (!fn_Validation()) { return; }

            // 데이터 저장, 데이터 업로드 예외처리
            if (!fn_SaveDataTable(dt_excel, textBox_FN.Text)) { MessageBox.Show("데이터 업로드 실패", "알림"); return; }

            // 정상처리 완료
            DialogResult = DialogResult.Yes;

            this.Close();
        }

        private void Btn_Close_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.No;
            this.Close();
        }
    }
    public class LoadExcel
    {
        /// <summary>
        /// DocumentFormat.OpenXml 패키지 설치 필요
        /// </summary>
        /// <param name="path"></param>
        /// <param name="sheet_no"></param>
        /// <param name="f_clean"></param>
        /// <returns></returns>
        public DataTable OpenXmlWorkbook(string path, int sheet_no = 0, bool f_clean = true)
        {
            DataTable dt = new DataTable();

            try
            {
                DevExpressHelper.Loading.Open();

                using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(path, false))
                {
                    WorkbookPart workbookPart = spreadsheetDocument.WorkbookPart;
                    Sheet sheet = workbookPart.Workbook.Sheets.GetFirstChild<Sheet>();
                    string relationshipId = sheet.Id.Value;
                    WorksheetPart worksheetPart = (WorksheetPart)spreadsheetDocument.WorkbookPart.GetPartById(relationshipId);
                    Worksheet worksheet = worksheetPart.Worksheet;
                    SheetData sheetData = worksheet.GetFirstChild<SheetData>();

                    bool isFirstRow = true;
                    int rowCnt = 0;
                    foreach (Row r in sheetData.Elements<Row>())
                    {
                        if (rowCnt == 2) { rowCnt++; continue; }

                        DataRow tempRow = dt.NewRow();
                        int colIndex = 0;

                        foreach (Cell c in r.Elements<Cell>())
                        {
                            // 셀의 실제 열 인덱스를 구함 (A = 1, B = 2, ...)
                            if (c.CellReference == null)
                                continue;
                            int actualColumnIndex = GetColumnIndex(c.CellReference);

                            // 빈 셀이 있을 경우 colIndex와 actualColumnIndex 비교하여 빈 값 추가
                            while (colIndex < actualColumnIndex)
                            {
                                // 빈 헤더 열 추가
                                if (isFirstRow)
                                    dt.Columns.Add($"Column {colIndex + 1}");
                                else
                                    tempRow[colIndex] = string.Empty; // 빈 데이터
                                colIndex++;
                            }

                            // 셀 값 가져오기
                            string cellValue = GetFormattedCellValue(spreadsheetDocument, c);

                            // Add columns to DataTable
                            if (isFirstRow)
                                dt.Columns.Add(cellValue);
                            else
                            {
                                if (colIndex >= tempRow.ItemArray.Length)
                                    break;
                                tempRow[colIndex] = cellValue;
                            }
                            colIndex++;
                        }

                        // 남은 열에 대해 빈 값을 처리
                        while (colIndex < dt.Columns.Count)
                        {
                            if (!isFirstRow)
                                tempRow[colIndex] = string.Empty; // 빈 데이터
                            colIndex++;
                        }

                        if (!isFirstRow)
                        {
                            if (tempRow[0] == "" || tempRow[1] == "" || tempRow[2] == "" || tempRow[3] == "" || tempRow[4] == "" || tempRow[5] == "")
                                continue;

                            dt.Rows.Add(tempRow);
                        }

                        isFirstRow = false; // Skip header after first iteration
                        rowCnt++;
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(new Form { TopMost = true }, ex.Message, "error");
                dt = null;
            }
            finally
            {
                DevExpressHelper.Loading.Close();
            }
         

            //if (f_clean)
            //{
            //    dt = CleanDataTable(dt);
            //}

            return dt;
        }
        // 셀의 열 인덱스를 구하는 도우미 함수
        private int GetColumnIndex(string cellReference)
        {
            // CellReference에서 열 이름만 추출 (예: "A1" -> "A")
            string columnName = new string(cellReference.Where(char.IsLetter).ToArray());
            int columnIndex = 0;
            int multiplier = 1;

            // 열 이름을 인덱스로 변환 (A = 1, B = 2, ..., Z = 26, AA = 27, ...)
            foreach (char c in columnName.Reverse())
            {
                columnIndex += (c - 'A' + 1) * multiplier;
                multiplier *= 26;
            }

            return columnIndex - 1; // 0 기반 인덱스로 변환
        }

        // 셀 값 가져오기 및 형식 처리
        private string GetFormattedCellValue(SpreadsheetDocument document, Cell cell)
        {
            string value = cell.CellValue?.InnerText ?? string.Empty;

            if (cell.DataType != null && cell.DataType.Value == CellValues.SharedString)
            {
                // 셀이 공유 문자열로 저장된 경우
                return document.WorkbookPart.SharedStringTablePart.SharedStringTable
                    .Elements<SharedStringItem>()
                    .ElementAt(int.Parse(value)).InnerText;
            }
            else if (IsCellDateFormatted(document, cell))
            {
                // 날짜 형식인 경우
                double oaDate;
                if (double.TryParse(value, out oaDate))
                {
                    DateTime date = DateTime.FromOADate(oaDate);
                    return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                }
            }
            else if (cell.DataType == null)
            {
                // 일반 숫자나 텍스트 처리 (셀 유형이 명시되지 않은 경우)
                return value;
            }

            return value;
        }

        //// 셀이 날짜 형식인지 확인
        //private bool IsCellDateFormatted(SpreadsheetDocument document, Cell cell)
        //{
        //    if (cell.StyleIndex == null)
        //        return false;

        //    var stylesPart = document.WorkbookPart.WorkbookStylesPart;
        //    var cellFormat = (CellFormat)stylesPart.Stylesheet.CellFormats
        //        .ElementAt((int)cell.StyleIndex.Value);

        //    if (cellFormat.NumberFormatId != null)
        //    {
        //        // Excel에서 14 ~ 22는 날짜 형식을 의미
        //        uint[] dateFormatIds = { 14, 15, 16, 17, 18, 19, 20, 21, 22 };
        //        if (Array.Exists(dateFormatIds, id => id == cellFormat.NumberFormatId.Value))
        //        {
        //            return true;
        //        }
        //    }
        //    return false;
        //}

        // 셀이 날짜 형식인지 확인
        private bool IsCellDateFormatted(SpreadsheetDocument document, Cell cell)
        {
            if (cell.StyleIndex == null)
                return false;

            var stylesPart = document.WorkbookPart.WorkbookStylesPart;
            if (stylesPart?.Stylesheet?.CellFormats == null)
                return false;

            // CellFormats에서 특정 인덱스의 요소를 가져옴
            var cellFormatElement = stylesPart.Stylesheet.CellFormats
                .ElementAt((int)cell.StyleIndex.Value);

            // 요소가 CellFormat인지 확인 후 캐스팅
            if (cellFormatElement is CellFormat cellFormat)
            {
                if (cellFormat.NumberFormatId != null)
                {
                    // Excel에서 14 ~ 22는 날짜 형식을 의미
                    uint[] dateFormatIds = { 14, 15, 16, 17, 18, 19, 20, 21, 22 };
                    if (Array.Exists(dateFormatIds, id => id == cellFormat.NumberFormatId.Value))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // DataTable 정리 메서드
        private DataTable CleanDataTable(DataTable dt_excel)
        {
            for (int col = dt_excel.Columns.Count - 1; col >= 0; col--)
            {
                bool f_pass = false;
                for (int row = dt_excel.Rows.Count - 1; row >= 0; row--)
                {
                    if (dt_excel.Rows[row][col].ToString().Trim().Length > 0) { f_pass = true; break; }
                }
                if (!f_pass) { dt_excel.Columns.RemoveAt(col); }
            }

            for (int row = dt_excel.Rows.Count - 1; row >= 0; row--)
            {
                bool f_pass = false;
                for (int col = dt_excel.Columns.Count - 1; col >= 0; col--)
                {
                    if (dt_excel.Rows[row][col].ToString().Trim().Length > 0) { f_pass = true; break; }
                }
                if (!f_pass) { dt_excel.Rows.RemoveAt(row); }
            }

            return dt_excel;
        }
    }
}
