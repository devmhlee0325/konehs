using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpreadHelper
{
    public class SpreadDesign
    {
        FarPoint.Win.Spread.SheetView SHEETS = null;

        /// <summary>
        /// SHEET DESIGN
        /// </summary>
        public SpreadDesign() { }

        /// <summary>
        /// SPREAD SHEET DESIGN 초기화
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="Edit_Flag">SHEET 수정여부</param>
        public SpreadDesign(FarPoint.Win.Spread.SheetView sheet, bool Edit_Flag = false)
        {
            // 예외처리
            if (sheetValidation(sheet) == false)
                return;

            Init_DesignCommon(sheet);
            if (!Edit_Flag) { Init_DesignView(sheet); }
            if (Edit_Flag) { Init_DesignEdit(sheet); }

            SHEETS = sheet;
        }

        /// <summary>
        /// SPREAD SHEET DESIGN 초기화
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="EditTypes">SHEET 모드</param>
        public SpreadDesign(FarPoint.Win.Spread.SheetView sheet, SheetEditTypes EditTypes)
        {
            // 예외처리
            if (sheetValidation(sheet) == false)
                return;

            Init_DesignCommon(sheet);
            if (EditTypes == SheetEditTypes.Editable) { Init_DesignEdit(sheet); }
            if (EditTypes == SheetEditTypes.NoEditRow) { Init_DesignView(sheet); }
            if (EditTypes == SheetEditTypes.NoEditExtended)
            {
                Init_DesignView(sheet);
                sheet.OperationMode = FarPoint.Win.Spread.OperationMode.ExtendedSelect;
            }
        }

        private bool sheetValidation(FarPoint.Win.Spread.SheetView sheet)
        {
            if (sheet.Columns.Count == 0) return false;

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        public void ReadOnly()
        {
            // 스프레드시트 외부설정
            SHEETS.FpSpread.FocusRenderer = new FarPoint.Win.Spread.SolidFocusIndicatorRenderer(Variable.BACKCOLOR_CHECKROW, 1);
            SHEETS.FpSpread.EditModeReplace = true;
            SHEETS.Rows.Default.Locked = true;
            SHEETS.OperationMode = FarPoint.Win.Spread.OperationMode.Normal;
        }

        private void Init_DesignCommon(FarPoint.Win.Spread.SheetView sheet)
        {
            // 스프레드시트 외부설정
            FarPoint.Win.Spread.FlatScrollBarRenderer flatBarRenderer = new FarPoint.Win.Spread.FlatScrollBarRenderer();
            flatBarRenderer.BackColor = System.Drawing.Color.White;
            sheet.FpSpread.VerticalScrollBar.Renderer = flatBarRenderer;
            sheet.FpSpread.HorizontalScrollBar.Renderer = flatBarRenderer;
            sheet.FpSpread.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            sheet.FpSpread.SelectionRenderer = new FarPoint.Win.Spread.GradientSelectionRenderer(Variable.BACKCOLOR_CHECKROW, Variable.BACKCOLOR_CHECKROW, System.Drawing.Drawing2D.LinearGradientMode.Vertical, 10);
            sheet.FpSpread.TabStripPolicy = FarPoint.Win.Spread.TabStripPolicy.Never;

            // 이벤트 설정
            sheet.FpSpread.SubEditorOpening += new FarPoint.Win.Spread.SubEditorOpeningEventHandler(fpSpread_SubEditorOpening);
            sheet.FpSpread.CellClick += new FarPoint.Win.Spread.CellClickEventHandler(this.fpSpread_CellClick);
            sheet.FpSpread.CellDoubleClick += new FarPoint.Win.Spread.CellClickEventHandler(this.fpSpread_CellClick);

            // Cursor 설정
            sheet.FpSpread.SetCursor(FarPoint.Win.Spread.CursorType.Normal, System.Windows.Forms.Cursors.Hand);
            sheet.FpSpread.SetCursor(FarPoint.Win.Spread.CursorType.GrayArea, System.Windows.Forms.Cursors.Default);
            sheet.FpSpread.SetCursor(FarPoint.Win.Spread.CursorType.LockedCell, System.Windows.Forms.Cursors.Default);

            // Sheet 배경 설정
            //sheet.ActiveSkin = FarPoint.Win.Spread.DefaultSkins.Simple2;
            sheet.ActiveSkin = Variable.SHEET_SKINS;
            sheet.GrayAreaBackColor = System.Drawing.Color.White;

            // Sheet 색상/폰트 외부 설정
            if (Variable.BACKCOLOR_CORNER == null) { Variable.BACKCOLOR_CORNER = System.Drawing.Color.White; }
            if (Variable.FORECOLOR_COLUMN == null) { Variable.FORECOLOR_COLUMN = System.Drawing.Color.Black; }
            if (Variable.BACKCOLOR_COLUMN == null) { Variable.BACKCOLOR_COLUMN = System.Drawing.Color.White; }
            if (Variable.FORECOLOR_ROW == null) { Variable.FORECOLOR_ROW = System.Drawing.Color.Black; }
            if (Variable.BACKCOLOR_ROW == null) { Variable.BACKCOLOR_ROW = System.Drawing.Color.White; }
            if (Variable.FONT_COLHEAD == null) { Variable.FONT_COLHEAD = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129))); }
            if (Variable.FONT_ROWHEAD == null) { Variable.FONT_ROWHEAD = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129))); }
            if (Variable.FONT_CELL == null) { Variable.FONT_CELL = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129))); }
            sheet.SheetCorner.DefaultStyle.BackColor = Variable.BACKCOLOR_CORNER;
            sheet.ColumnHeader.DefaultStyle.ForeColor = Variable.FORECOLOR_COLUMN;
            sheet.ColumnHeader.DefaultStyle.BackColor = Variable.BACKCOLOR_COLUMN;
            sheet.RowHeader.DefaultStyle.ForeColor = Variable.FORECOLOR_ROW;
            sheet.RowHeader.DefaultStyle.BackColor = Variable.BACKCOLOR_ROW;
            sheet.ColumnHeader.DefaultStyle.Font = Variable.FONT_COLHEAD;
            sheet.RowHeader.DefaultStyle.Font = Variable.FONT_ROWHEAD;
            sheet.DefaultStyle.Font = Variable.FONT_CELL;

            // Column Header 설정
            sheet.ColumnHeader.DefaultStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.Center;
            sheet.ColumnHeader.DefaultStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.Center;
            sheet.ColumnHeader.DefaultStyle.CanFocus = false;
            sheet.ColumnHeader.Columns.Default.CanFocus = false;
            sheet.ColumnHeader.Rows.Default.CanFocus = false;
            sheet.ColumnHeader.Rows.Default.Height = 36F;

            // Row Header 설정
            sheet.RowHeader.Visible = false;
            sheet.RowHeader.Columns.Default.Width = 35F;

            // Cells 설정
            sheet.Rows.Default.Height = 30F;
            sheet.Rows.Default.ForeColor = Variable.FORECOLOR_ROW;
            sheet.Rows.Default.BackColor = Variable.BACKCOLOR_ROW;
            //sheet.Rows.Default.CellPadding = new FarPoint.Win.Spread.CellPadding(1, 1, 1, 1);
        }

        private void Init_DesignView(FarPoint.Win.Spread.SheetView sheet)
        {
            // 스프레드시트 외부설정
            sheet.FpSpread.FocusRenderer = new FarPoint.Win.Spread.SolidFocusIndicatorRenderer(Variable.BACKCOLOR_CHECKROW, 0);
            sheet.FpSpread.VerticalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.Never;
            sheet.FpSpread.HorizontalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.AsNeeded;

            // Column Header 설정
            sheet.Columns.Get(0, sheet.Columns.Count - 1).Resizable = false;

            // Cells 설정
            sheet.Rows.Default.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.Center;
            sheet.Rows.Default.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.Center;
            sheet.FpSpread.EditModeReplace = false;
            sheet.Rows.Default.Locked = true;
            sheet.OperationMode = FarPoint.Win.Spread.OperationMode.RowMode;
            //sheet.OperationMode = FarPoint.Win.Spread.OperationMode.ExtendedSelect;

            // Cell Type 설정
            Set_CellTypeGeneral(sheet, "-");

            // 드래그 옵션
            sheet.FpSpread.AllowDragFill = false;

            // 툴팁 관련
            sheet.FpSpread.TextTipPolicy = FarPoint.Win.Spread.TextTipPolicy.Floating;
            sheet.FpSpread.TextTipDelay = 100;
        }

        private void Init_DesignEdit(FarPoint.Win.Spread.SheetView sheet)
        {
            // 스프레드시트 외부설정
            sheet.FpSpread.FocusRenderer = new FarPoint.Win.Spread.SolidFocusIndicatorRenderer(Variable.BACKCOLOR_CHECKROW, 1);
            sheet.FpSpread.VerticalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.AsNeeded;
            sheet.FpSpread.HorizontalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.AsNeeded;

            // Column Header 설정
            sheet.Columns.Get(0, sheet.Columns.Count - 1).Resizable = true;

            // Cells 설정
            sheet.Rows.Default.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.Left;
            sheet.Rows.Default.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.Center;
            sheet.FpSpread.EditModeReplace = true;
            sheet.Rows.Default.Locked = false;
            sheet.OperationMode = FarPoint.Win.Spread.OperationMode.Normal;

            // Sheet CellType 설정
            Set_CellTypeGeneral(sheet, "");

            // 드래그 옵션
            sheet.FpSpread.AllowDragFill = true;
            sheet.FpSpread.RangeDragFillMode = FarPoint.Win.Spread.DragFillMode.Copy;

            // DEL 키 작업
            Set_DeleteKey(sheet);

            sheet.FpSpread.EditModeOff += new EventHandler(new SpreadEvent(sheet.FpSpread, false).fpSpread_EditModeOff);
        }

        private void Set_CellTypeGeneral(FarPoint.Win.Spread.SheetView sheet, string str_null)
        {
            // Sheet CellType 설정
            FarPoint.Win.Spread.CellType.GeneralCellType gct = new FarPoint.Win.Spread.CellType.GeneralCellType();
            gct.NullDisplay = str_null;
            sheet.Rows.Default.CellType = gct;
        }

        private void Set_DeleteKey(FarPoint.Win.Spread.SheetView sheet)
        {
            // DEL 키 작업
            sheet.OperationMode = FarPoint.Win.Spread.OperationMode.Normal;
            sheet.SelectionUnit = FarPoint.Win.Spread.Model.SelectionUnit.Cell;
            sheet.SelectionPolicy = FarPoint.Win.Spread.Model.SelectionPolicy.MultiRange;
            FarPoint.Win.Spread.InputMap inputmap = new FarPoint.Win.Spread.InputMap();
            inputmap = sheet.FpSpread.GetInputMap(FarPoint.Win.Spread.InputMapMode.WhenFocused);
            inputmap.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Delete, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.ClearSelectedCellsData);
            inputmap = sheet.FpSpread.GetInputMap(FarPoint.Win.Spread.InputMapMode.WhenAncestorOfFocused);
            inputmap.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Delete, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.ClearSelectedCellsData);
        }

        /// <summary>
        /// SHEET SCROLL 추가(가장 넓은 컬럼)
        /// </summary>
        /// <param name="sheet"></param>
        /// <param name="vs_width">Vertical Scroll 너비</param>
        /// <returns></returns>
        public FarPoint.Win.Spread.SheetView SheetVScroll(FarPoint.Win.Spread.SheetView sheet, int vs_width = 17)
        {
            // 경우에 따라 스크롤 생성
            sheet.FpSpread.VerticalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.AsNeeded;

            // Form 최소화 오류 수정
            if (sheet.FpSpread.Width < 200) { return sheet; }

            // 가장 넓은 컬럼 선택
            int max_no = 0;
            float max_width = 0;
            for (int col = 0; col < sheet.Columns.Count; col++)
            {
                if (sheet.Columns.Get(col).Width > max_width) { max_width = sheet.Columns.Get(col).Width; max_no = col; }
            }

            // 시트와 스프레드 크기 비교
            double height_st = (sheet.Rows.Default.Height * sheet.Rows.Count) + sheet.ColumnHeader.Rows.Default.Height;
            double height_fp = sheet.FpSpread.Height - 2;
            if (height_st > height_fp && sheet.Columns.Get(max_no).Width > vs_width) { sheet.Columns.Get(max_no).Width -= vs_width; }

            return sheet;
        }

        /// <summary>
        /// SHEET SCROLL 추가(가장 넓은 컬럼)
        /// </summary>
        /// <param name="sheet"></param>
        /// <param name="vs_width">Vertical Scroll 너비(DX14 Default 21)</param>
        /// <returns></returns>
        //public FarPoint.Win.Spread.SheetView SheetVScroll14(FarPoint.Win.Spread.SheetView sheet, int vs_width = 21)
        //{
        //    // 경우에 따라 스크롤 생성
        //    sheet.FpSpread.VerticalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.AsNeeded;

        //    // Form 최소화 오류 수정
        //    if (sheet.FpSpread.Width < 200) { return sheet; }

        //    // 가장 넓은 컬럼 선택
        //    int max_no = 0;
        //    float max_width = 0, all_width = 0;
        //    for (int col = 0; col < sheet.Columns.Count; col++)
        //    {
        //        if (sheet.Columns.Get(col).Width > max_width) { max_width = sheet.Columns.Get(col).Width; max_no = col; }
        //        all_width += sheet.Columns.Get(col).Width;
        //    }

        //    // 이미 공간이 충분히 있다면 종료
        //    if (all_width < sheet.FpSpread.Width - vs_width) { return sheet; }

        //    // 시트 높이비교 관련 변수 설정
        //    double height_fp = sheet.FpSpread.Height - 2; // 스프레드 크기
        //    double height_st = 0; // 시트 총 높이 = 컬럼해더 높이 + 셀 전체높이
        //    for (int row = 0; row < sheet.ColumnHeader.Rows.Count; row++) { if (!sheet.ColumnHeader.Rows.Get(row).Visible) { continue; } height_st += sheet.ColumnHeader.Rows.Get(row).Height; }
        //    for (int row = 0; row < sheet.Rows.Count; row++) { if (!sheet.Rows.Get(row).Visible) { continue; } height_st += sheet.Rows.Get(row).Height; }

        //    // 시트와 스프레드 크기 비교
        //    //double height_st = (sheet.Rows.Default.Height * sheet.Rows.Count) + sheet.ColumnHeader.Rows.Default.Height;
        //    //double height_fp = sheet.FpSpread.Height - 2;
        //    if (height_st > height_fp && sheet.Columns.Get(max_no).Width > vs_width) { sheet.Columns.Get(max_no).Width -= vs_width; }

        //    return sheet;
        //}

        public FarPoint.Win.Spread.SheetView SheetVScroll14(FarPoint.Win.Spread.SheetView sheet, int vs_width = 21)
        {
            // 경우에 따라 스크롤 생성
            sheet.FpSpread.VerticalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.AsNeeded;

            // Form 최소화 오류 수정
            if (sheet.FpSpread.Width < 200) { return sheet; }

            // 컬럼 전체길이
            float all_width = 0;
            for (int col = 0; col < sheet.Columns.Count; col++)
            {
                all_width += sheet.Columns.Get(col).Width;
            }

            // 이미 공간이 충분히 있다면 종료
            if (all_width < sheet.FpSpread.Width - vs_width) { return sheet; }

            // 시트 높이비교 관련 변수 설정
            double height_fp = sheet.FpSpread.Height - 2; // 스프레드 크기
            double height_st = 0; // 시트 총 높이 = 컬럼해더 높이 + 셀 전체높이
            for (int row = 0; row < sheet.ColumnHeader.Rows.Count; row++) { if (!sheet.ColumnHeader.Rows.Get(row).Visible) { continue; } height_st += sheet.ColumnHeader.Rows.Get(row).Height; }
            for (int row = 0; row < sheet.Rows.Count; row++) { if (!sheet.Rows.Get(row).Visible) { continue; } height_st += sheet.Rows.Get(row).Height; }

            // 시트와 스프레드 크기 비교
            //if (height_st > height_fp && sheet.Columns.Get(max_no).Width > vs_width) { sheet.Columns.Get(max_no).Width -= vs_width; }
            if (height_st > height_fp) { SheetColumnWidth(sheet, vs_width); }

            return sheet;
        }

        /// <summary>
        /// SHEET SCROLL 추가(컬럼 선택)
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="row">기준 ROW</param>
        /// <param name="col_last">변경 COLUMN</param>
        /// <returns></returns>
        public FarPoint.Win.Spread.SheetView SheetVScroll(FarPoint.Win.Spread.SheetView sheet, int row, int col_last)
        {
            if (sheet.Rows.Count > row && sheet.FpSpread.VerticalScrollBarPolicy == FarPoint.Win.Spread.ScrollBarPolicy.Never)
            {
                sheet.FpSpread.VerticalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.Always;
                sheet.Columns.Get(col_last).Width -= 18;
            }

            return sheet;
        }

        /// <summary>
        /// SHEET 크기에 따른 COLUMN 너비 설정/COLUMN에 TAG 지정하여 너비 고정
        /// </summary>
        /// <param name="sheet">SHEET</param>
        //public void SheetColumnWidth(FarPoint.Win.Spread.SheetView sheet)
        //{
        //    // 전체 너비에 대한 비율 적용
        //    int SheetWidth = sheet.FpSpread.Width - 2;
        //    float[] ColWidth = new float[sheet.Columns.Count];
        //    float SumWidth = 0;
        //    float MaxColWidth = 0;
        //    int MaxColNo = 0;
        //    float FixWidth = 0;

        //    // 컬럼별 너비 저장
        //    for (int col = 0; col < sheet.Columns.Count; col++)
        //    {
        //        ColWidth[col] = sheet.Columns.Get(col).Width;
        //        if (!sheet.Columns.Get(col).Visible) { ColWidth[col] = 0; }
        //    }

        //    // Form 최소화 오류 수정
        //    if (sheet.FpSpread.Width < 200) { return; }

        //    // 고정 컬럼 확인            
        //    for (int col = 0; col < sheet.Columns.Count; col++)
        //    {
        //        try { if (sheet.Columns.Get(col).Tag.ToString().Length > 0) { FixWidth += sheet.Columns.Get(col).Width; } } catch { }
        //    }
        //    SheetWidth = SheetWidth - Convert.ToInt32(FixWidth);

        //    // 컬럼별 너비 비율 계산후 적용
        //    string str_tag = "";
        //    for (int col = 0; col < sheet.Columns.Count; col++)
        //    {
        //        try { str_tag = sheet.Columns.Get(col).Tag.ToString(); } catch { str_tag = ""; }
        //        if (str_tag.Length > 0) continue;

        //        sheet.Columns.Get(col).Width = (float)(SheetWidth * ((float)ColWidth[col] / (ColWidth.Sum() - FixWidth)));
        //        SumWidth += sheet.Columns.Get(col).Width;

        //        if (MaxColWidth < sheet.Columns.Get(col).Width)
        //        {
        //            MaxColWidth = sheet.Columns.Get(col).Width;
        //            MaxColNo = col;
        //        }
        //    }

        //    // 너비가 넘치는 부분 처리: 가장 넓은 컬럼 늘이기
        //    if (SheetWidth > SumWidth)
        //    {
        //        for (float overwidth = SheetWidth - SumWidth; overwidth > 0; overwidth--)
        //        {
        //            sheet.Columns.Get(MaxColNo).Width += 1;
        //        }
        //    }
        //    // 너비가 넘치는 부분 처리: 가장 넓은 컬럼 줄이기
        //    if (SheetWidth < SumWidth)
        //    {
        //        for (float overwidth = SumWidth - SheetWidth; overwidth > 0; overwidth--)
        //        {
        //            sheet.Columns.Get(MaxColNo).Width -= 1;
        //        }
        //    }
        //}

        /// <summary>
        /// SHEET 크기에 따른 COLUMN 너비 설정/COLUMN에 TAG 지정하여 너비 고정
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="width_space">빈 공간 추가</param>
        //public void SheetColumnWidth(FarPoint.Win.Spread.SheetView sheet, int width_space = 0)
        //{
        //    // 전체 너비에 대한 비율 적용
        //    int SheetWidth = sheet.FpSpread.Width - width_space - 2; // BorderStyle
        //    float[] ColWidth = new float[sheet.Columns.Count];
        //    float FixWidth = 0;
        //    float SizeableWidth = 0;
        //    int col_sizeable = 0;

        //    // 컬럼별 너비 저장
        //    for (int col = 0; col < sheet.Columns.Count; col++)
        //    {
        //        ColWidth[col] = sheet.Columns.Get(col).Width;
        //        if (!sheet.Columns.Get(col).Visible) { ColWidth[col] = 0; }
        //    }

        //    // Form 최소화 오류 수정
        //    if (sheet.FpSpread.Width < 200) { return; }

        //    // 고정 컬럼 확인            
        //    for (int col = 0; col < sheet.Columns.Count; col++)
        //    {
        //        if (sheet.Columns.Get(col).Tag is null) { }
        //        else if (sheet.Columns.Get(col).Tag.ToString().Length > 0) { FixWidth += sheet.Columns.Get(col).Width; }

        //        //try { if (sheet.Columns.Get(col).Tag.ToString().Length > 0) { FixWidth += sheet.Columns.Get(col).Width; } } catch { }
        //    }
        //    SheetWidth = SheetWidth - Convert.ToInt32(FixWidth);
        //    SizeableWidth = SheetWidth;

        //    // 컬럼별 너비 비율 계산후 적용
        //    string str_tag = "";
        //    for (int col = 0; col < sheet.Columns.Count; col++)
        //    {
        //        if (sheet.Columns.Get(col).Tag is null) { str_tag = ""; }
        //        else { str_tag = sheet.Columns.Get(col).Tag.ToString(); }

        //        //try { str_tag = sheet.Columns.Get(col).Tag.ToString(); } catch { str_tag = ""; }
        //        if (str_tag.Length > 0) continue;

        //        try { sheet.Columns.Get(col).Width = (int)(SheetWidth * ((float)ColWidth[col] / (ColWidth.Sum() - FixWidth))); } catch { }
        //        SizeableWidth -= sheet.Columns.Get(col).Width;

        //        //if (col_sizeable == 0 && sheet.Columns.Get(col_sizeable).Visible) { col_sizeable = col; }
        //        if (sheet.Columns.Get(col_sizeable).Visible) { col_sizeable = col; }
        //    }

        //    //if (SizeableWidth == 0) { }
        //    //else if (col_sizeable > 0) { sheet.Columns.Get(col_sizeable).Width += SizeableWidth; }
        //}
        public void SheetColumnWidth(FarPoint.Win.Spread.SheetView sheet, int width_space = 0)
        {
            // 전체 너비에 대한 비율 적용
            int sheetWidth = sheet.FpSpread.Width - width_space - 2; // BorderStyle
            int[] columnWidth = new int[sheet.Columns.Count];

            // 예외처리1: Form 최소화 오류 수정
            if (sheet.FpSpread.Width < 200)
                return;

            // 컬럼별 너비 저장
            bool isNonFix = false;
            for (int col = 0; col < sheet.Columns.Count; col++)
            {
                // 너비 저장
                columnWidth[col] = Convert.ToInt32(sheet.Columns.Get(col).Width);

                // 숨김컬럼 처리
                if (!sheet.Columns.Get(col).Visible) { columnWidth[col] = 0; continue; }

                // 고정컬럼 처리
                if (sheet.Columns.Get(col).Tag is null) { }
                else if (sheet.Columns.Get(col).Tag.ToString().Length > 0) { sheetWidth -= columnWidth[col]; columnWidth[col] = 0; continue; }

                // 변경 가능한 컬럼 확인
                if (columnWidth[col] > 0)
                    isNonFix = true;
            }

            // 예외처리2: 변경 가능한 컬럼이 없는경우 종료
            if (isNonFix == false)
                return;

            // 컬럼별 너비 비율 계산후 적용
            int nonFixWidth = sheetWidth;
            for (int col = 0; col < sheet.Columns.Count; col++)
            {
                // 숨김컬럼 or 고정컬럼 의 경우 반복문 종료
                if (columnWidth[col] == 0)
                    continue;

                // 컬럼크기 조절
                int nowWidth = (int)(sheetWidth * ((float)columnWidth[col] / (columnWidth.Sum())));
                sheet.Columns.Get(col).Width = nowWidth;
                nonFixWidth -= nowWidth; // 잔여컬럼 계산
            }

            // 잔여컬럼 처리
            int columns = -1;
            while (nonFixWidth != 0)
            {
                // 컬럼 순차 탐색
                columns = (columns + 1 >= sheet.Columns.Count) ? 0 : columns + 1;

                // 숨김컬럼 or 고정컬럼 의 경우 반복문 종료
                if (columnWidth[columns] == 0)
                    continue;

                // 잔여컬럼 처리
                int lengths = (nonFixWidth > 0) ? 1 : -1;
                sheet.Columns.Get(columns).Width += lengths;
                nonFixWidth -= lengths;
            }
        }

        /// <summary>
        /// SHEET 크기에 따른 COLUMN 너비 설정
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="startColumn">적용 COLUMN(시작)</param>
        /// <param name="endColumn">적용 COLUMN(끝)</param>
        /// <param name="width_space">빈 공간 추가</param>
        //public void SheetColumnWidth(FarPoint.Win.Spread.SheetView sheet, int start, int end, int fix_width)
        //{
        //    // 전체 너비에 대한 비율 적용
        //    int SheetWidth = sheet.FpSpread.Width - fix_width - 2;
        //    int SetColCount = end - start + 1;
        //    float[] ColWidth = new float[sheet.Columns.Count];
        //    float SumWidth = 0;
        //    float MaxColWidth = 0;
        //    int MaxColNo = 0;

        //    // 컬럼별 너비 저장
        //    for (int col = 0; col < sheet.Columns.Count; col++)
        //    {
        //        ColWidth[col] = sheet.Columns.Get(col).Width;
        //        if (!sheet.Columns.Get(col).Visible) { ColWidth[col] = 0; }
        //    }

        //    // Form 최소화 오류 수정
        //    if (sheet.FpSpread.Width < 200) { return; }

        //    // 컬럼별 너비 비율 계산후 적용
        //    for (int col = 0; col < SetColCount; col++)
        //    {
        //        //sheet.Columns.Get(start + col).Width = (float)(SheetWidth * ((float)ColWidth[start + col] / ColWidth.Sum()));
        //        try { sheet.Columns.Get(start + col).Width = (float)(SheetWidth * ((float)ColWidth[start + col] / (ColWidth.Sum() - fix_width))); } catch { }
        //        SumWidth += sheet.Columns.Get(start + col).Width;

        //        if (MaxColWidth < sheet.Columns.Get(start + col).Width)
        //        {
        //            MaxColWidth = sheet.Columns.Get(start + col).Width;
        //            MaxColNo = start + col;
        //        }
        //    }

        //    // 너비가 넘치는 부분 처리: 가장 넓은 컬럼 늘이기
        //    if (SheetWidth > SumWidth)
        //    {
        //        for (float overwidth = SheetWidth - SumWidth; overwidth > 0; overwidth--)
        //        {
        //            sheet.Columns.Get(MaxColNo).Width += 1;
        //        }
        //    }
        //    // 너비가 넘치는 부분 처리: 가장 넓은 컬럼 줄이기
        //    if (SheetWidth < SumWidth)
        //    {
        //        for (float overwidth = SumWidth - SheetWidth; overwidth > 0; overwidth--)
        //        {
        //            sheet.Columns.Get(MaxColNo).Width -= 1;
        //        }
        //    }
        //}
        public void SheetColumnWidth(FarPoint.Win.Spread.SheetView sheet, int startColumn, int endColumn, int width_space = 0)
        {
            // 전체 너비에 대한 비율 적용
            int sheetWidth = sheet.FpSpread.Width - width_space - 2; // BorderStyle
            int[] columnWidth = new int[sheet.Columns.Count];

            // 예외처리1: Form 최소화 오류 수정
            if (sheet.FpSpread.Width < 200)
                return;

            // 컬럼별 너비 저장
            bool isNonFix = false;
            for (int col = 0; col < sheet.Columns.Count; col++)
            {
                // 너비 저장
                columnWidth[col] = Convert.ToInt32(sheet.Columns.Get(col).Width);

                // 숨김컬럼 처리
                if (!sheet.Columns.Get(col).Visible) { columnWidth[col] = 0; continue; }

                // 고정컬럼 처리
                if (sheet.Columns.Get(col).Tag is null) { }
                else if (sheet.Columns.Get(col).Tag.ToString().Length > 0) { sheetWidth -= columnWidth[col]; columnWidth[col] = 0; continue; }

                // 적용범위 설정
                if (col < startColumn) { columnWidth[col] = 0; continue; }
                if (col > endColumn) { columnWidth[col] = 0; continue; }

                // 변경 가능한 컬럼 확인
                if (columnWidth[col] > 0)
                    isNonFix = true;
            }

            // 예외처리2: 변경 가능한 컬럼이 없는경우 종료
            if (isNonFix == false)
                return;

            // 컬럼별 너비 비율 계산후 적용
            int nonFixWidth = sheetWidth;
            for (int col = 0; col < sheet.Columns.Count; col++)
            {
                // 숨김컬럼 or 고정컬럼 의 경우 반복문 종료
                if (columnWidth[col] == 0)
                    continue;

                // 컬럼크기 조절
                int nowWidth = (int)(sheetWidth * ((float)columnWidth[col] / (columnWidth.Sum())));
                sheet.Columns.Get(col).Width = nowWidth;
                nonFixWidth -= nowWidth; // 잔여컬럼 계산
            }

            // 잔여컬럼 처리
            int columns = -1;
            while (nonFixWidth != 0)
            {
                // 컬럼 순차 탐색
                columns = (columns + 1 >= sheet.Columns.Count) ? 0 : columns + 1;

                // 숨김컬럼 or 고정컬럼 의 경우 반복문 종료
                if (columnWidth[columns] == 0)
                    continue;

                // 잔여컬럼 처리
                int lengths = (nonFixWidth > 0) ? 1 : -1;
                sheet.Columns.Get(columns).Width += lengths;
                nonFixWidth -= lengths;
            }
        }

        //public void SheetColumnWidth(FarPoint.Win.Spread.SheetView sheet, int start, int end, int fix_width)
        //{
        //    // 전체 너비에 대한 비율 적용
        //    int SetColCount = end - start + 1;
        //    int SheetWidth = sheet.FpSpread.Width - fix_width - 2; // BorderStyle
        //    float[] ColWidth = new float[sheet.Columns.Count];
        //    float SizeableWidth = 0;
        //    int col_sizeable = 0;

        //    // 컬럼별 너비 저장
        //    for (int col = 0; col < sheet.Columns.Count; col++)
        //    {
        //        ColWidth[col] = sheet.Columns.Get(col).Width;
        //        if (!sheet.Columns.Get(col).Visible) { ColWidth[col] = 0; }
        //    }

        //    // Form 최소화 오류 수정
        //    if (sheet.FpSpread.Width < 200) { return; }

        //    // 컬럼별 너비 비율 계산후 적용
        //    for (int col = 0; col < SetColCount; col++)
        //    {
        //        sheet.Columns.Get(start + col).Width = (float)(SheetWidth * ((float)ColWidth[start + col] / (ColWidth.Sum() - fix_width)));
        //    }

        //    if (SizeableWidth == 0) { }
        //    else if (col_sizeable > 0) { sheet.Columns.Get(col_sizeable).Width += SizeableWidth; }
        //}

        /// <summary>
        /// CELL 길이에 따른 COLUMN 너비 설정
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="column">적용 COLUMN</param>
        /// <returns></returns>
        public FarPoint.Win.Spread.SheetView SheetColumnOverWidth(FarPoint.Win.Spread.SheetView sheet, int column)
        {
            // 지정된 너비보다 내용이 크면 자동으로 너비 설정
            if (sheet.Columns.Get(column).Width < sheet.Columns.Get(column).GetPreferredWidth())
            {
                sheet.Columns.Get(column).Width = sheet.Columns.Get(column).GetPreferredWidth();
            }

            return sheet;
        }

        /// <summary>
        /// CELL 길이에 따른 COLUMN 너비 설정
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="columnA">적용 COLUMN(시작)</param>
        /// <param name="columnB">적용 COLUMN(끝)</param>
        /// <returns></returns>
        public FarPoint.Win.Spread.SheetView SheetColumnOverWidth(FarPoint.Win.Spread.SheetView sheet, int columnA, int columnB)
        {
            // 지정된 너비보다 내용이 크면 자동으로 너비 설정
            for (int col = columnA; col <= columnB; col++)
            {
                if (sheet.Columns.Get(col).Width < sheet.Columns.Get(col).GetPreferredWidth())
                {
                    sheet.Columns.Get(col).Width = sheet.Columns.Get(col).GetPreferredWidth();
                }
            }

            return sheet;
        }

        private void fpSpread_CellClick(object sender, FarPoint.Win.Spread.CellClickEventArgs e)
        {
            if (e.ColumnHeader) { e.Cancel = true; return; }
        }

        private void fpSpread_SubEditorOpening(object sender, FarPoint.Win.Spread.SubEditorOpeningEventArgs e)
        {
            e.Cancel = true;
        }
    }

    public enum SheetEditTypes
    {
        Editable = 0,
        NoEditRow = 1,
        NoEditExtended = 2
    }
}
