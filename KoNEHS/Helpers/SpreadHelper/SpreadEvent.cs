using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;
using System.Drawing;
using System.Reflection;
using System.ComponentModel;
using FarPoint.Win.Spread;

namespace SpreadHelper
{
    public class SpreadEvent
    {
        FpSpread spread;
        SheetView sheets;
        private int column_ck = 0;
        private int column_bt = -1;

        /// <summary>
        /// SHEET 이벤트 선언(중복선언시 오류)
        /// </summary>
        /// <param name="fp"></param>
        /// <param name="resize"></param>
        public SpreadEvent(FpSpread fp, bool resize = true)
        {
            spread = fp;

            // Resize 관련
            if (resize) { fp.Resize += new EventHandler(this.fpSpread_Resize); }

            // Editor 관련
            //fp.EditModeOff += new EventHandler(this.fpSpread_EditModeOff);
        }

        /// <summary>
        /// SHEET 이벤트 선언(중복선언시 오류)
        /// </summary>
        /// <param name="fp"></param>
        /// <param name="sht"></param>
        /// <param name="resize"></param>
        public SpreadEvent(FpSpread fp, SheetView sht, bool resize = true)
        {
            spread = fp;
            sheets = sht;

            // Resize 관련
            if (resize) { fp.Resize += new EventHandler(this.fpSpread_Resize); }

            // Editor 관련
            //fp.EditModeOff += new EventHandler(this.fpSpread_EditModeOff);
        }

        /// <summary>
        /// CELL CHECK DECOR 이벤트
        /// </summary>
        /// <param name="sheet">SHEET</param>
        /// <param name="col_ck">CHECK BOX COLUMN</param>
        /// <param name="CheckAll">CHECK 여부</param>
        public static void Decor_AllCellCheck(SheetView sheet, int col_ck, bool CheckAll = false)
        {
            Color RowsBackColor = CheckAll ? Variable.BACKCOLOR_CHECKROW : Color.White;
            Color RowsForeColor = CheckAll ? Variable.FORECOLOR_CHECKROW : Color.Black;
            for (int row = 0; row < sheet.Rows.Count; row++)
            {
                if (sheet.Rows.Get(row).Visible)
                {
                    sheet.Cells.Get(row, col_ck).Value = CheckAll;
                    sheet.Rows.Get(row).BackColor = RowsBackColor;
                    sheet.Rows.Get(row).ForeColor = RowsForeColor;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sheet"></param>
        /// <param name="rows"></param>
        /// <param name="col_ck"></param>
        /// <param name="CheckRow"></param>
        internal static void Decor_OneCellCheck(SheetView sheet, int rows, int col_ck, bool CheckRow = false)
        {
            Color RowsBackColor = CheckRow ? Variable.BACKCOLOR_CHECKROW : Color.White;
            Color RowsForeColor = CheckRow ? Variable.FORECOLOR_CHECKROW : Color.Black;
            sheet.Cells.Get(rows, col_ck).Value = CheckRow;
            sheet.Rows.Get(rows).BackColor = RowsBackColor;
            sheet.Rows.Get(rows).ForeColor = RowsForeColor;
        }

        /// <summary>
        /// SHEET RESIZE ALL 이벤트
        /// </summary>
        public void Evnet_ResizeAll()
        {
            spread.Resize += new EventHandler(this.fpSpread_ResizeAll);
        }

        /// <summary>
        /// SHEET 체크박스 이벤트
        /// </summary>
        /// <param name="col_ck"></param>
        public void Event_CheckHeader(int col_ck = 0)
        {
            column_ck = col_ck;
            spread.CellClick += new CellClickEventHandler(fpSpread_HeaderCheckBox);
        }

        /// <summary>
        /// SHEET ROW 선택 이벤트(단일)
        /// </summary>
        /// <param name="col_ck"></param>
        public void Event_CellOnerow(int col_ck = 0)
        {
            column_ck = col_ck;
            spread.CellClick += new CellClickEventHandler(fpSpread_Onerow_CellClick);
            spread.ButtonClicked += new EditorNotifyEventHandler(fpSpread_Onerow_CheckClick);
            spread.SelectionChanged += new SelectionChangedEventHandler(fpSpread_Onerow_SelectionChanged);
        }

        /// <summary>
        /// SHEET ROW 선택 이벤트(다중)
        /// </summary>
        /// <param name="col_ck"></param>
        public void Event_CellOverlap(int col_ck = 0)
        {
            column_ck = col_ck;
            spread.CellClick += new CellClickEventHandler(fpSpread_Overlap_CellClick);
            spread.ButtonClicked += new EditorNotifyEventHandler(fpSpread_Overlap_CheckClick);
        }

        /// <summary>
        /// SHEET 드래그 이벤트
        /// </summary>
        /// <param name="col_ck"></param>
        //public void Event_CellDragrow(int col_ck = 0)
        //{
        //    column_ck = col_ck;
        //    spread.CellClick += new CellClickEventHandler(fpSpread_Dragrow_CellClick);
        //    spread.SelectionChanged += new SelectionChangedEventHandler(fpSpread_Dragrow_SelectionChanged);
        //}

        /// <summary>
        /// SHEET 드래그 이벤트(누적)
        /// </summary>
        /// <param name="col_ck"></param>
        //public void Event_CellDragOverlap(int col_ck = 0)
        //{
        //    column_ck = col_ck;
        //    spread.SelectionChanged += new SelectionChangedEventHandler(fpSpread_DragOverlap_SelectionChanged);
        //}

        /// <summary>
        /// SHEET 체크박스 이벤트(누적)
        /// </summary>
        /// <param name="col_ck"></param>
        public void Event_CheckOverlap(int col_ck = 0)
        {
            column_ck = col_ck;
            spread.ButtonClicked += new EditorNotifyEventHandler(fpSpread_Overlap_CheckClick);
        }

        /// <summary>
        /// SHEET 드래그 이벤트(체크박스 누적)
        /// </summary>
        /// <param name="col_ck"></param>
        public void Event_CheckDragOverlap(int col_ck = 0)
        {
            column_ck = col_ck;
            //spread.CellClick += new CellClickEventHandler(fpSpread_CheckDragOverlap_CellClick);
            spread.CellClick += new CellClickEventHandler(fpSpread_Checkbox_CellClick);
            spread.SelectionChanged += new SelectionChangedEventHandler(fpSpread_DragOverlap_SelectionChanged);
        }

        /// <summary>
        /// SHEET 버튼 선택 이벤트
        /// </summary>
        /// <param name="col_ck"></param>
        /// <param name="col_bt"></param>
        public void Event_ButtonOnerow(int col_ck = 0, int col_bt = -1)
        {
            column_ck = col_ck;
            column_bt = col_bt;
            spread.ButtonClicked += new EditorNotifyEventHandler(fpSpread_Onerow_ButtonClick);
        }

        /// <summary>
        /// SHEET 버튼 선택 이벤트(다중)
        /// </summary>
        /// <param name="col_ck"></param>
        /// <param name="col_bt"></param>
        public void Event_ButtonOverlap(int col_ck = 0, int col_bt = -1)
        {
            column_ck = col_ck;
            column_bt = col_bt;
            spread.ButtonClicked += new EditorNotifyEventHandler(fpSpread_Overlap_ButtonClick);
        }

        private void fpSpread_HeaderCheckBox(object sender, CellClickEventArgs e)
        {
            SheetView sheet = ((FpSpread)sender).ActiveSheet;

            if (e.ColumnHeader && e.Column == column_ck)
            {
                bool flag = false;

                if (sheet.ColumnHeader.Cells.Get(e.Row, e.Column).Value != null)
                    flag = (bool)sheet.ColumnHeader.Cells.Get(e.Row, e.Column).Value;
                else
                    flag = false;

                sheet.ColumnHeader.Cells.Get(e.Row, e.Column).Value = !flag;
                Decor_AllCellCheck(sheet, column_ck, !flag);
            }
        }

        private void fpSpread_Onerow_CellClick(object sender, CellClickEventArgs e)
        {
            SheetView sheet = ((FpSpread)sender).ActiveSheet;

            // sheets 등록하였으나 활성 sheet와 다른 경우 예외처리
            if (sheets != null && sheet != sheets) { return; }

            if (!e.ColumnHeader && e.Column == column_ck)
            {
                // 초기화
                //for (int row_all = 0; row_all < sheet.Rows.Count; row_all++)
                //{
                //    sheet.Cells.Get(row_all, column_ck).Value = false;
                //    sheet.Rows.Get(row_all).BackColor = Color.White;
                //    sheet.Rows.Get(row_all).ForeColor = Color.Black;
                //}
                Decor_AllCellCheck(sheet, column_ck, false);

                // 선택 Row 이벤트
                sheet.Rows.Get(e.Row).BackColor = Variable.BACKCOLOR_CHECKROW;
                sheet.Rows.Get(e.Row).ForeColor = Variable.FORECOLOR_CHECKROW;
            }
            else if (!e.ColumnHeader)
            {
                // 초기화
                //for (int row_all = 0; row_all < sheet.Rows.Count; row_all++)
                //{
                //    sheet.Cells.Get(row_all, column_ck).Value = false;
                //    sheet.Rows.Get(row_all).BackColor = Color.White;
                //    sheet.Rows.Get(row_all).ForeColor = Color.Black;
                //}
                Decor_AllCellCheck(sheet, column_ck, false);

                // 선택 Row 이벤트
                sheet.Cells.Get(e.Row, column_ck).Text = "True";
                sheet.Rows.Get(e.Row).BackColor = Variable.BACKCOLOR_CHECKROW;
                sheet.Rows.Get(e.Row).ForeColor = Variable.FORECOLOR_CHECKROW;
            }
        }

        private void fpSpread_Onerow_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SheetView sheet = ((FpSpread)sender).ActiveSheet;

            // sheets 등록하였으나 활성 sheet와 다른 경우 예외처리
            if (sheets != null && sheet != sheets) { return; }

            // 초기화
            //for (int row_all = 0; row_all < sheet.Rows.Count; row_all++)
            //{
            //    sheet.Cells.Get(row_all, column_ck).Value = false;
            //    sheet.Rows.Get(row_all).BackColor = Color.White;
            //    sheet.Rows.Get(row_all).ForeColor = Color.Black;
            //}
            Decor_AllCellCheck(sheet, column_ck, false);

            // 선택 Row 이벤트
            new SpreadFunc().CheckRow(sheet, sheet.ActiveRowIndex, column_ck);
            sheet.Rows.Get(sheet.ActiveRowIndex).BackColor = Variable.BACKCOLOR_CHECKROW;
            sheet.Rows.Get(sheet.ActiveRowIndex).ForeColor = Variable.FORECOLOR_CHECKROW;
        }

        private void fpSpread_Overlap_CellClick(object sender, CellClickEventArgs e)
        {
            SheetView sheet = ((FpSpread)sender).ActiveSheet;

            // sheets 등록하였으나 활성 sheet와 다른 경우 예외처리
            if (sheets != null && sheet != sheets) { return; }

            int active_row = 0;

            if (e.Row > sheet.Rows.Count - 1) { active_row = 0; }
            else { active_row = e.Row; }

            if (!e.ColumnHeader && e.Column == column_ck) { }
            else if (!e.ColumnHeader)
            {
                if (sheet.Cells.Get(active_row, column_ck).Text == "True")
                {
                    //sheet.Cells.Get(active_row, column_ck).Value = false;
                    //sheet.Rows.Get(active_row).BackColor = Color.White;
                    //sheet.Rows.Get(active_row).ForeColor = Color.Black;
                    Decor_OneCellCheck(sheet, active_row, column_ck, false);
                }
                else
                {
                    //sheet.Cells.Get(active_row, column_ck).Value = true;
                    //sheet.Rows.Get(active_row).BackColor = Variable.BACKCOLOR_CHECKROW;
                    //sheet.Rows.Get(active_row).ForeColor = Variable.FORECOLOR_CHECKROW;
                    Decor_OneCellCheck(sheet, active_row, column_ck, true);
                }
            }
        }
        private void fpSpread_Dragrow_CellClick(object sender, CellClickEventArgs e)
        {
            SheetView sheet = ((FpSpread)sender).ActiveSheet;

            // sheets 등록하였으나 활성 sheet와 다른 경우 예외처리
            if (sheets != null && sheet != sheets) { return; }

            // 선택 초기화
            Decor_AllCellCheck(sheet, column_ck, false);
        }

        private void fpSpread_Dragrow_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SheetView sheet = ((FpSpread)sender).ActiveSheet;

            // sheets 등록하였으나 활성 sheet와 다른 경우 예외처리
            if (sheets != null && sheet != sheets) { return; }

            for (int row = e.Range.Row; row < e.Range.Row + e.Range.RowCount; row++)
            {
                Decor_OneCellCheck(sheet, row, column_ck, true);
            }
        }
        private void fpSpread_DragOverlap_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SheetView sheet = ((FpSpread)sender).ActiveSheet;

            // sheets 등록하였으나 활성 sheet와 다른 경우 예외처리
            if (sheets != null && sheet != sheets) { return; }

            // Drag 시작부분 체크박스 체크 여부
            bool check_flag = true;
            if (sheet.Cells.Get(e.Range.Row, column_ck).Text == "True")
            {
                check_flag = false;
            }

            for (int row = e.Range.Row; row < e.Range.Row + e.Range.RowCount; row++)
            {
                Decor_OneCellCheck(sheet, row, column_ck, check_flag);
            }
        }

        private void fpSpread_CheckDragOverlap_CellClick(object sender, CellClickEventArgs e)
        {
            SheetView sheet = ((FpSpread)sender).ActiveSheet;

            // 예외처리
            if (e.ColumnHeader) { return; }
            if (e.Column == column_ck) { return; }

            // sheets 등록하였으나 활성 sheet와 다른 경우 예외처리
            if (sheets != null && sheet != sheets) { return; }

            // 마우스 우클릭 예외처리
            if (e.Button == MouseButtons.Right)
            {
                // 다른 체크박스가 있는지 확인
                bool flag_check = false;
                for (int row = 0; row < sheet.Rows.Count; row++)
                {
                    if (sheet.Cells.Get(row, column_ck).Text == "True") { flag_check = true; }
                }

                // 다른 체크박스가 없는 경우만 진행
                if (!flag_check && sheet.Cells.Get(e.Row, column_ck).Text != "True")
                {
                    sheet.Cells.Get(e.Row, column_ck).Value = true;
                    Decor_OneCellCheck(sheet, e.Row, column_ck, true);
                }
                return;
            }

            // CheckBox 선택이 아닌 경우 선택 초기화
            Decor_AllCellCheck(sheet, column_ck, false);
        }
        private void fpSpread_Checkbox_CellClick(object sender, CellClickEventArgs e)
        {
            SheetView sheet = ((FpSpread)sender).ActiveSheet;

            // 예외처리
            if (e.ColumnHeader) { return; }

            // 체크박스 클릭 시 이벤트 실행
            if (e.Column == column_ck)
            {
                bool flag = true;
                if (sheet.Cells.Get(e.Row, column_ck).Text == "True")
                {
                    flag = false;
                }

                Decor_OneCellCheck(sheet, e.Row, column_ck, flag);
            }
        }

        //private void fpSpread_CheckDragOverlap_SelectionChanging(object sender, SelectionChangingEventArgs e)
        //{

        //}

        //private void fpSpread_CheckDragOverlap_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{

        //}

        private void fpSpread_Onerow_CheckClick(object sender, EditorNotifyEventArgs e)
        {
            SheetView sheet = ((FpSpread)sender).ActiveSheet;

            // sheets 등록하였으나 활성 sheet와 다른 경우 예외처리
            if (sheets != null && sheet != sheets) { return; }

            int active_row = 0;
            if (e.Row > sheet.Rows.Count - 1) { active_row = 0; }
            else { active_row = e.Row; }

            sheet.Cells.Get(active_row, column_ck).Value = true;
        }
        private void fpSpread_Overlap_CheckClick(object sender, EditorNotifyEventArgs e)
        {
            SheetView sheet = ((FpSpread)sender).ActiveSheet;

            // sheets 등록하였으나 활성 sheet와 다른 경우 예외처리
            if (sheets != null && sheet != sheets) { return; }

            int active_row = 0;
            if (e.Row > sheet.Rows.Count - 1) { active_row = 0; }
            else { active_row = e.Row; }

            if (e.Column == column_ck)
            {
                if (sheet.Cells.Get(active_row, column_ck).Text == "True")
                {
                    sheet.Rows.Get(active_row).BackColor = Variable.BACKCOLOR_CHECKROW;
                    sheet.Rows.Get(active_row).ForeColor = Variable.FORECOLOR_CHECKROW;
                }
                else
                {
                    sheet.Rows.Get(active_row).BackColor = Color.White;
                    sheet.Rows.Get(active_row).ForeColor = Color.Black;
                }
            }
        }

        private void fpSpread_Onerow_ButtonClick(object sender, EditorNotifyEventArgs e)
        {
            SheetView sheet = ((FpSpread)sender).ActiveSheet;

            if (e.Column == column_bt)
            {
                // 초기화
                for (int row_all = 0; row_all < sheet.Rows.Count; row_all++)
                {
                    sheet.Cells.Get(row_all, column_ck).Value = false;
                    sheet.Rows.Get(row_all).BackColor = Color.White;
                    sheet.Rows.Get(row_all).ForeColor = Color.Black;
                }

                // 선택 Row 이벤트
                sheet.Rows.Get(e.Row).BackColor = Variable.BACKCOLOR_CHECKROW;
                sheet.Rows.Get(e.Row).ForeColor = Variable.FORECOLOR_CHECKROW;
            }
        }
        private void fpSpread_Overlap_ButtonClick(object sender, EditorNotifyEventArgs e)
        {
            SheetView sheet = ((FpSpread)sender).ActiveSheet;
            int active_row = 0;

            if (e.Row > sheet.Rows.Count - 1) { active_row = 0; }
            else { active_row = e.Row; }

            if (e.Column == column_bt)
            {
                if (sheet.Cells.Get(active_row, column_ck).Text == "True")
                {
                    sheet.Cells.Get(active_row, column_ck).Value = false;
                    sheet.Rows.Get(active_row).BackColor = Color.White;
                    sheet.Rows.Get(active_row).ForeColor = Color.Black;
                }
                else
                {
                    sheet.Cells.Get(active_row, column_ck).Value = true;
                    sheet.Rows.Get(active_row).BackColor = Variable.BACKCOLOR_CHECKROW;
                    sheet.Rows.Get(active_row).ForeColor = Variable.FORECOLOR_CHECKROW;
                }
            }
        }


        private void fpSpread_Resize(object sender, EventArgs e)
        {
            SheetView sheet = ((FpSpread)sender).ActiveSheet;
            new SpreadDesign().SheetColumnWidth(sheet);
            new SpreadDesign().SheetVScroll14(sheet);
        }
        private void fpSpread_ResizeAll(object sender, EventArgs e)
        {
            FpSpread spread = (FpSpread)sender;
            for (int idx = 0; idx < spread.Sheets.Count; idx++)
            {
                new SpreadDesign().SheetColumnWidth(spread.Sheets[idx]);
                new SpreadDesign().SheetVScroll14(spread.Sheets[idx]);
            }
        }
        internal void fpSpread_EditModeOff(object sender, EventArgs e)
        {
            // Focus 한칸 아래로 이동
            FpSpread spread = (FpSpread)sender;
            SheetView sheet = spread.ActiveSheet;
            sheet.ActiveRowIndex = sheet.ActiveRowIndex + 1;
        }
    }
}
