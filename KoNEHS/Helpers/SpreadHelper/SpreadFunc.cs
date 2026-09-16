using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;
using System.Drawing;
using System.Text.RegularExpressions;
using FarPoint.Win.Spread;
using GrapeCity.Win.Spread.InputMan.CellType;

namespace SpreadHelper
{
    /// <summary>
    /// 시트 컨트롤 함수
    /// </summary>
    public class SpreadFunc
    {
        public SpreadFunc() { }

        /// <summary>
        /// Sheet 문구 입력
        /// </summary>
        /// <param name="sheet"></param>
        /// <param name="str"></param>
        /// <param name="title"></param>
        /// <param name="rowHeight"></param>
        /// <returns></returns>
        public SheetView ShowTextLine(SheetView sheet, string str, string title = null, int rowHeight = 100)
        {
            // Sheet 초기화
            sheet.Rows.Clear();
            sheet.RowCount = 1;
            sheet.ColumnCount = 1;

            if (string.IsNullOrEmpty(title))
            {
                sheet.ColumnHeader.Visible = false;
            }
            else
            {
                sheet.ColumnHeader.Visible = true;
                sheet.ColumnHeader.Rows.Count = 1;
                sheet.ColumnHeader.Cells.Get(0, 0).Text = title;
            }

            // 문구 입력
            sheet.Cells.Get(0, 0).Text = str;
            sheet.Cells.Get(0, 0).HorizontalAlignment = CellHorizontalAlignment.Center;
            sheet.Cells.Get(0, 0).VerticalAlignment = CellVerticalAlignment.Center;

            // Sheet Design
            sheet.Rows.Get(0).Height = rowHeight;
            new SpreadDesign().SheetColumnWidth(sheet);

            return sheet;
        }

        /// <summary>
        /// CELL NUMBER 추가
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="column">컬럼지정</param>
        /// <returns></returns>
        public SheetView InputRowNumber(SheetView sheet, int column)
        {
            for (int row = 0; row < sheet.Rows.Count; row++)
            {
                sheet.Cells.Get(row, column).Text = (row + 1).ToString();
            }

            return sheet;
        }

        /// <summary>
        /// COLUMN HEADER CHECKBOX 추가
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="column_ck">적용 COLUMN</param>
        /// <param name="check_flag">초기 체크여부</param>
        /// <returns></returns>
        public SheetView AddCheckBoxColumnHeader(SheetView sheet, int column_ck, bool check_flag = true)
        {
            // HEADER 필수 선택
            sheet.ColumnHeader.Cells.Get(0, column_ck).CellType = new FarPoint.Win.Spread.CellType.CheckBoxCellType();
            sheet.ColumnHeader.Cells.Get(0, column_ck).Value = check_flag;

            // CHECKBOX CELL TYPE 설정
            sheet.Columns.Get(column_ck).CellType = new FarPoint.Win.Spread.CellType.CheckBoxCellType();
            sheet.Columns.Get(column_ck).Locked = false;

            // CHECKBOX CELL 선택 상태로 초기화
            if (check_flag)
            {
                for (int row = 0; row < sheet.Rows.Count; row++)
                {
                    //sheet.Cells.Get(row, column_ck).Text = "True";
                    if (sheet.Rows.Get(row).Visible) { sheet.Cells.Get(row, column_ck).Value = true; }
                }
            }

            return sheet;
        }

        /// <summary>
        /// COLUMN CHECKBOX 추가
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="column">CHECKBOX COLUMN</param>
        /// <returns></returns>
        public SheetView AddCheckBoxColumn(SheetView sheet, int column)
        {
            // 체크박스 설정
            FarPoint.Win.Spread.CellType.CheckBoxCellType cbc = new FarPoint.Win.Spread.CellType.CheckBoxCellType();
            sheet.Columns.Get(column).CellType = cbc;

            // 셀 LOCK 해제
            sheet.Columns.Get(column).Locked = false;

            // SHEET 색상 초기화
            for (int row = 0; row < sheet.Rows.Count; row++) { sheet.Rows.Get(row).BackColor = Color.White; }

            return sheet;
        }

        /// <summary>
        /// 특정 ROW CHECK
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="click_row">적용 ROW</param>
        /// <param name="column">CHECKBOX COLUMN</param>
        public void CheckRow(SheetView sheet, int click_row, int column)
        {
            for (int row = 0; row < sheet.Rows.Count; row++)
            {
                sheet.Cells.Get(row, column).Value = false;
            }
            // 예외처리
            if (click_row > -1) { sheet.Cells.Get(click_row, column).Value = true; }
        }

        /// <summary>
        /// ROW CELL CHECK (DESIGN 포함)
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="click_row">적용 ROW</param>
        /// <param name="column">CHECKBOX COLUMN</param>
        public void CheckCellRowDesign(SheetView sheet, int click_row, int column)
        {
            //for (int row = 0; row < sheet.Rows.Count; row++)
            //{
            //    SpreadEvent.Decor_OneCellCheck(sheet, click_row, column, false);
            //}
            // 모든 셀 체크 해제
            SpreadEvent.Decor_AllCellCheck(sheet, column, false);
            // 예외처리
            if (click_row > -1) { SpreadEvent.Decor_OneCellCheck(sheet, click_row, column, true); }
        }

        /// <summary>
        /// ROW CHECKBOX CHECK
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="click_row">적용 ROW</param>
        /// <param name="column">CHECKBOX COLUMN</param>
        /// <param name="check">CHECK 처리</param>
        public void CheckBoxRowDesign(SheetView sheet, int click_row, int column, bool check = false)
        {
            // 체크 여부 확인
            bool flag = sheet.Cells.Get(click_row, column).Text == "True" ? true : false;

            // 1개 Row만 체크
            if (check)
            {
                for (int row = 0; row < sheet.Rows.Count; row++)
                {
                    sheet.Cells.Get(row, column).Value = false;
                }
                if (click_row > -1) { sheet.Cells.Get(click_row, column).Value = flag; }
            }
            //SpreadEvent.Decor_OneCellCheck(sheet, click_row, column, true);
            SpreadEvent.Decor_OneCellCheck(sheet, click_row, column, flag);
        }

        /// <summary>
        /// CELL TYPE 설정
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="type">CELLTYPE</param>
        /// <param name="columnA">적용 COLUMN(시작)</param>
        /// <param name="columnB">적용 COLUMN(끝)</param>
        /// <param name="min">최소값(0)/NCT,PCT적용</param>
        /// <param name="max">최대값(1)/NCT적용 / PCT 기본값(MaxValue)은 1이며 값 수정시 변경됨</param>
        /// <param name="val_decimal">소수점/NCT적용</param>
        /// <returns></returns>
        public SheetView SheetCellType(SheetView sheet, string type, int columnA, int columnB, int min = 0, int max = int.MaxValue, int val_decimal = 5)
        {
            if (type == Variable.TYPE_NCT)
            {
                FarPoint.Win.Spread.CellType.NumberCellType nct = new FarPoint.Win.Spread.CellType.NumberCellType();
                nct.FixedPoint = false;
                nct.DecimalPlaces = val_decimal;
                nct.MinimumValue = min;
                nct.MaximumValue = max;
                for (int col = columnA; col <= columnB; col++)
                {
                    sheet.Columns.Get(col).CellType = nct;
                }
            }
            if (type == Variable.TYPE_PCT)
            {
                FarPoint.Win.Spread.CellType.PercentCellType pct = new FarPoint.Win.Spread.CellType.PercentCellType();
                pct.MinimumValue = min;
                pct.MaximumValue = (max == int.MaxValue) ? 1 : max;
                for (int col = columnA; col <= columnB; col++)
                {
                    sheet.Columns.Get(col).CellType = pct;
                }
            }
            if (type == Variable.TYPE_GCT)
            {
                FarPoint.Win.Spread.CellType.GeneralCellType gct = new FarPoint.Win.Spread.CellType.GeneralCellType();
                sheet.Columns.Get(columnA, columnB).CellType = gct;
            }
            if (type == Variable.TYPE_TCT)
            {
                FarPoint.Win.Spread.CellType.TextCellType tct = new FarPoint.Win.Spread.CellType.TextCellType();
                sheet.Columns.Get(columnA, columnB).CellType = tct;
            }
            return sheet;
        }

        /// <summary>
        /// CELL COLUMN 자동 병합
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="column">병합 COLUMN</param>
        /// <returns></returns>
        public SheetView CellMerge(SheetView sheet, int column)
        {
            // 컬럼 병합
            sheet.SetRowMerge(-1, FarPoint.Win.Spread.Model.MergePolicy.None);
            sheet.SetColumnMerge(column, FarPoint.Win.Spread.Model.MergePolicy.Always);
            sheet.FpSpread.SetBounds(sheet.FpSpread.Bounds.X, sheet.FpSpread.Bounds.Y, sheet.FpSpread.Bounds.Width, sheet.FpSpread.Bounds.Height);

            return sheet;
        }

        /// <summary>
        /// CELL COLUMN GROUP 사용자 병합
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="fixrow">고정 ROW</param>
        /// <param name="column">병합 COLUMN</param>
        /// <returns></returns>
        public SheetView CellMergeGroup(SheetView sheet, int fixrow, int column)
        {
            string[] arr_val = new string[fixrow];
            bool flag = false;

            for (int row = 0; row < sheet.Rows.Count; row += fixrow)
            {
                // 초기값 FALSE
                flag = false;

                // 배열에 값 대입: 값이 있으면 일단 TRUE
                for (int rowF = 0; rowF < fixrow; rowF++)
                {
                    arr_val[rowF] = sheet.Cells.Get(row + rowF, column).Text;
                    flag = true;
                }

                // 유효한 병합컬럼 확인: 맞지 않으면 FALSE
                for (int rowA = 0; rowA < fixrow; rowA++)
                {
                    for (int rowB = rowA; rowB < fixrow; rowB++)
                    {
                        if (!arr_val[rowA].Equals(arr_val[rowB])) { flag = false; }
                    }
                }

                // 컬럼 강제변환
                if (flag) { sheet.Cells.Get(row, column).RowSpan = fixrow; }
            }

            return sheet;
        }

        /// <summary>
        /// ColumnHeader Filter 설정
        /// </summary>
        /// <param name="sheet"></param>
        /// <param name="cols"></param>
        /// <returns></returns>
        public SheetView ColumnFilter(SheetView sheet, int cols)
        {
            sheet.AutoFilterMode = AutoFilterMode.EnhancedContextMenu;
            sheet.AutoSortEnhancedContextMenu = true;
            sheet.Columns.Get(cols).AllowAutoFilter = true;
            sheet.Columns.Get(cols).AllowAutoSort = true;

            return sheet;
        }

        /// <summary>
        /// ColumnHeader Filter 설정
        /// </summary>
        /// <param name="sheet"></param>
        /// <param name="columnA"></param>
        /// <param name="columnB"></param>
        /// <returns></returns>
        public SheetView ColumnFilter(SheetView sheet, int columnA, int columnB)
        {
            sheet.AutoFilterMode = AutoFilterMode.EnhancedContextMenu;
            sheet.AutoSortEnhancedContextMenu = true;
            sheet.Columns.Get(columnA, columnB).AllowAutoFilter = true;
            sheet.Columns.Get(columnA, columnB).AllowAutoSort = true;

            return sheet;
        }

        /// <summary>
        /// 빈CELL 일괄 문자열 변환
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="column">COLUMN</param>
        /// <param name="str">변경 문자열</param>
        /// <returns></returns>
        public SheetView ConvertBlankCell(SheetView sheet, int column, string str)
        {
            for (int row = 0; row < sheet.Rows.Count; row++)
            {
                if (sheet.Cells.Get(row, column).Text.Equals("") || sheet.Cells.Get(row, column).Text.Equals(null))
                {
                    sheet.Cells.Get(row, column).Text = str;
                }
            }
            return sheet;
        }

        /// <summary>
        /// 빈CELL 일괄 문자열 변환
        /// </summary>
        /// <param name="sheet"></param>
        /// <param name="columnA">COLUMN(시작)</param>
        /// <param name="columnB">COLUMN(끝)</param>
        /// <param name="str">변경 문자열</param>
        /// <returns></returns>
        public SheetView ConvertBlankCell(SheetView sheet, int columnA, int columnB, string str)
        {
            for (int col = columnA; col <= columnB; col++)
            {
                for (int row = 0; row < sheet.Rows.Count; row++)
                {
                    if (sheet.Cells.Get(row, col).Text.Equals("") || sheet.Cells.Get(row, col).Text.Equals(null))
                    {
                        sheet.Cells.Get(row, col).Text = str;
                    }
                }
            }
            return sheet;
        }

        /// <summary>
        /// CELL 지수형 표시
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="columnA">COLUMN(시작)</param>
        /// <param name="columnB">COLUMN(끝)</param>
        /// <param name="max_point">기준소수점</param>
        /// <returns></returns>
        public SheetView ExponentPoint(SheetView sheet, int columnA, int columnB, int max_point = 5)
        {
            FarPoint.Win.Spread.CellType.GeneralCellType gct = new FarPoint.Win.Spread.CellType.GeneralCellType();
            sheet.Columns.Get(columnA, columnB).CellType = gct;

            double? value;
            for (int row = 0; row < sheet.Rows.Count; row++)
            {
                for (int col = columnA; col <= columnB; col++)
                {
                    // 소수점이 긴 숫자만 변환
                    try { value = Convert.ToDouble(sheet.Cells.Get(row, col).Value); } catch { value = 0; }
                    if (value.ToString().Length > max_point && value != 0)
                    {
                        sheet.Cells.Get(row, col).Value = string.Format("{0:0.000E+0}", value);
                    }
                }
            }

            return sheet;
        }

        /// <summary>
        /// CELL 소수점 표시
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="columnA">COLUMN(시작)</param>
        /// <param name="columnB">COLUMN(끝)</param>
        /// <returns></returns>
        public SheetView DecimalPoint(SheetView sheet, int columnA, int columnB)
        {
            FarPoint.Win.Spread.CellType.NumberCellType nct = new FarPoint.Win.Spread.CellType.NumberCellType();
            sheet.Columns.Get(columnA, columnB).CellType = nct;
            nct.FixedPoint = false;
            nct.DecimalPlaces = 5;

            return sheet;
        }

        /// <summary>
        /// CELL 구분자 표시
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="columnA">COLUMN(시작)</param>
        /// <param name="columnB">COLUMN(끝)</param>
        /// <returns></returns>
        public SheetView SeparatorPoint(SheetView sheet, int columnA, int columnB)
        {
            FarPoint.Win.Spread.CellType.NumberCellType nct = new FarPoint.Win.Spread.CellType.NumberCellType();
            sheet.Columns.Get(columnA, columnB).CellType = nct;
            nct.FixedPoint = false;
            nct.DecimalPlaces = 0;
            nct.Separator = ",";
            nct.ShowSeparator = true;

            return sheet;
        }

        /// <summary>
        /// SHEET 버튼 추가
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="column">적용 COLUMN</param>
        /// <param name="image">버튼 이미지</param>
        /// <returns></returns>
        public SheetView AddSheetButton(SheetView sheet, int column, Bitmap image)
        {
            // Sheet 버튼 생성
            FarPoint.Win.Spread.CellType.ButtonCellType bct = new FarPoint.Win.Spread.CellType.ButtonCellType();
            bct.Picture = image;
            bct.BackgroundStyle = FarPoint.Win.BackStyle.Default;
            bct.ButtonColor = Color.White;
            sheet.Columns.Get(column).CellType = bct;
            sheet.Columns.Get(column).Locked = false;
            sheet.Columns.Get(column).CellPadding = new CellPadding(5, 0, 5, 0);

            return sheet;
        }

        /// <summary>
        /// SHEET 버튼 추가
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="row">적용 ROW</param>
        /// <param name="column">적용 COLUMN</param>
        /// <param name="image">버튼 이미지</param>
        /// <returns></returns>
        public SheetView AddSheetButton(SheetView sheet, int row, int column, Bitmap image)
        {
            // Sheet 버튼 생성
            FarPoint.Win.Spread.CellType.ButtonCellType bct = new FarPoint.Win.Spread.CellType.ButtonCellType();
            bct.Picture = image;
            bct.BackgroundStyle = FarPoint.Win.BackStyle.Default;
            bct.ButtonColor = Color.White;
            sheet.Cells.Get(row, column).CellType = bct;
            sheet.Cells.Get(row, column).Locked = false;
            sheet.Columns.Get(column).CellPadding = new CellPadding(5, 0, 5, 0);

            return sheet;
        }

        /// <summary>
        /// SHEET 버튼 추가
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="column">적용 COLUMN</param>
        /// <param name="image">버튼 이미지</param>
        /// <param name="text">버튼 텍스트</param>
        /// <returns></returns>
        public SheetView AddSheetButton(SheetView sheet, int column, Bitmap image, string text)
        {
            // Sheet 버튼 생성
            FarPoint.Win.Spread.CellType.ButtonCellType bct = new FarPoint.Win.Spread.CellType.ButtonCellType();
            bct.Picture = image;
            bct.BackgroundStyle = FarPoint.Win.BackStyle.Default;
            bct.ButtonColor = Color.White;
            bct.Text = text;
            bct.TextAlign = FarPoint.Win.ButtonTextAlign.TextRightPictLeft;
            sheet.Columns.Get(column).CellType = bct;
            sheet.Columns.Get(column).Locked = false;
            sheet.Columns.Get(column).CellPadding = new CellPadding(5, 0, 5, 0);

            return sheet;
        }

        /// <summary>
        /// SHEET 사이드 버튼 추가
        /// </summary>
        /// <param name="btn_image">버튼 이미지</param>
        /// <param name="btn_tag">버튼 TAG</param>
        /// <returns></returns>
        public GcTextBoxCellType AddSheetSideButton(Image btn_image, string btn_tag = "")
        {
            GcTextBoxCellType btn_side = new GcTextBoxCellType();
            btn_side.Multiline = true;
            btn_side.SideButtons.Add(new SideButtonInfo() { Image = btn_image, ButtonWidth = 30, Position = LeftRightAlignment.Right });
            btn_side.SideButtons[0].Tag = btn_tag;

            return btn_side;
        }
    }
}
