namespace KoNEHS
{
    partial class P1_SourceEditor
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(P1_SourceEditor));
            this.fpSpread_SourceList = new FarPoint.Win.Spread.FpSpread();
            this.fpSpread_SourceList_Sheet1 = new FarPoint.Win.Spread.SheetView();
            this.fpSpread_InvestList = new FarPoint.Win.Spread.FpSpread();
            this.fpSpread_InvestList_Sheet1 = new FarPoint.Win.Spread.SheetView();
            this.fpSpread_InvestList_Sheet2 = new FarPoint.Win.Spread.SheetView();
            this.fpSpread_InvestList_Sheet3 = new FarPoint.Win.Spread.SheetView();
            this.fpSpread_InvestList_Sheet4 = new FarPoint.Win.Spread.SheetView();
            this.Panel_InvestList = new System.Windows.Forms.TableLayoutPanel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.Btn_Excel = new DevExpress.XtraEditors.SimpleButton();
            this.Btn_Update = new DevExpress.XtraEditors.SimpleButton();
            this.Btn_Apply = new DevExpress.XtraEditors.SimpleButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.Tab_Basic = new DevExpress.XtraEditors.SimpleButton();
            this.Tab_Sample = new DevExpress.XtraEditors.SimpleButton();
            this.Tab_EH = new DevExpress.XtraEditors.SimpleButton();
            this.Tab_CE = new DevExpress.XtraEditors.SimpleButton();
            this.Panel_ListCount = new System.Windows.Forms.TableLayoutPanel();
            this.label_CountValue = new System.Windows.Forms.Label();
            this.label_CountText01 = new System.Windows.Forms.Label();
            this.label_CountText02 = new System.Windows.Forms.Label();
            this.Btn_Cancel = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_SourceList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_SourceList_Sheet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_InvestList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_InvestList_Sheet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_InvestList_Sheet2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_InvestList_Sheet3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_InvestList_Sheet4)).BeginInit();
            this.Panel_InvestList.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.Panel_ListCount.SuspendLayout();
            this.SuspendLayout();
            // 
            // fpSpread_SourceList
            // 
            this.fpSpread_SourceList.AccessibleDescription = "";
            this.fpSpread_SourceList.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fpSpread_SourceList.Location = new System.Drawing.Point(10, 10);
            this.fpSpread_SourceList.Name = "fpSpread_SourceList";
            this.fpSpread_SourceList.Sheets.AddRange(new FarPoint.Win.Spread.SheetView[] {
            this.fpSpread_SourceList_Sheet1});
            this.fpSpread_SourceList.Size = new System.Drawing.Size(1044, 188);
            this.fpSpread_SourceList.TabIndex = 1051;
            // 
            // fpSpread_SourceList_Sheet1
            // 
            this.fpSpread_SourceList_Sheet1.Reset();
            this.fpSpread_SourceList_Sheet1.SheetName = "Sheet1";
            // Formulas and custom names must be loaded with R1C1 reference style
            this.fpSpread_SourceList_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.R1C1;
            this.fpSpread_SourceList_Sheet1.ColumnFooter.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_SourceList_Sheet1.ColumnFooter.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_SourceList_Sheet1.ColumnFooter.DefaultStyle.Locked = false;
            this.fpSpread_SourceList_Sheet1.ColumnFooterSheetCornerStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_SourceList_Sheet1.ColumnFooterSheetCornerStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_SourceList_Sheet1.ColumnFooterSheetCornerStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.fpSpread_SourceList_Sheet1.ColumnFooterSheetCornerStyle.Locked = false;
            this.fpSpread_SourceList_Sheet1.ColumnFooterSheetCornerStyle.Parent = "CornerFooterDefaultEnhanced";
            this.fpSpread_SourceList_Sheet1.ColumnFooterSheetCornerStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.fpSpread_SourceList_Sheet1.ColumnHeader.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_SourceList_Sheet1.ColumnHeader.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_SourceList_Sheet1.ColumnHeader.DefaultStyle.Locked = false;
            this.fpSpread_SourceList_Sheet1.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_SourceList_Sheet1.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_SourceList_Sheet1.DefaultStyle.Locked = false;
            this.fpSpread_SourceList_Sheet1.FilterBar.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_SourceList_Sheet1.FilterBar.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_SourceList_Sheet1.FilterBar.DefaultStyle.Locked = false;
            this.fpSpread_SourceList_Sheet1.FilterBarHeaderStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_SourceList_Sheet1.FilterBarHeaderStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_SourceList_Sheet1.FilterBarHeaderStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.fpSpread_SourceList_Sheet1.FilterBarHeaderStyle.Locked = false;
            this.fpSpread_SourceList_Sheet1.FilterBarHeaderStyle.Parent = "RowHeaderDefaultEnhanced";
            this.fpSpread_SourceList_Sheet1.FilterBarHeaderStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.fpSpread_SourceList_Sheet1.RowHeader.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_SourceList_Sheet1.RowHeader.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_SourceList_Sheet1.RowHeader.DefaultStyle.Locked = false;
            this.fpSpread_SourceList_Sheet1.SheetCornerStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_SourceList_Sheet1.SheetCornerStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_SourceList_Sheet1.SheetCornerStyle.Locked = false;
            this.fpSpread_SourceList_Sheet1.SheetCornerStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.Center;
            this.fpSpread_SourceList_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.A1;
            // 
            // fpSpread_InvestList
            // 
            this.fpSpread_InvestList.AccessibleDescription = "";
            this.fpSpread_InvestList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Panel_InvestList.SetColumnSpan(this.fpSpread_InvestList, 2);
            this.fpSpread_InvestList.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.fpSpread_InvestList.Location = new System.Drawing.Point(0, 60);
            this.fpSpread_InvestList.Margin = new System.Windows.Forms.Padding(0);
            this.fpSpread_InvestList.Name = "fpSpread_InvestList";
            this.fpSpread_InvestList.Sheets.AddRange(new FarPoint.Win.Spread.SheetView[] {
            this.fpSpread_InvestList_Sheet1,
            this.fpSpread_InvestList_Sheet2,
            this.fpSpread_InvestList_Sheet3,
            this.fpSpread_InvestList_Sheet4});
            this.fpSpread_InvestList.Size = new System.Drawing.Size(1044, 338);
            this.fpSpread_InvestList.TabIndex = 1052;
            // 
            // fpSpread_InvestList_Sheet1
            // 
            this.fpSpread_InvestList_Sheet1.Reset();
            this.fpSpread_InvestList_Sheet1.SheetName = "Sheet1";
            // Formulas and custom names must be loaded with R1C1 reference style
            this.fpSpread_InvestList_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.R1C1;
            this.fpSpread_InvestList_Sheet1.ColumnFooter.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet1.ColumnFooter.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet1.ColumnFooter.DefaultStyle.Locked = false;
            this.fpSpread_InvestList_Sheet1.ColumnFooterSheetCornerStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet1.ColumnFooterSheetCornerStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet1.ColumnFooterSheetCornerStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.fpSpread_InvestList_Sheet1.ColumnFooterSheetCornerStyle.Locked = false;
            this.fpSpread_InvestList_Sheet1.ColumnFooterSheetCornerStyle.Parent = "CornerFooterDefaultEnhanced";
            this.fpSpread_InvestList_Sheet1.ColumnFooterSheetCornerStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.fpSpread_InvestList_Sheet1.ColumnHeader.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet1.ColumnHeader.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet1.ColumnHeader.DefaultStyle.Locked = false;
            this.fpSpread_InvestList_Sheet1.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet1.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet1.DefaultStyle.Locked = false;
            this.fpSpread_InvestList_Sheet1.FilterBar.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet1.FilterBar.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet1.FilterBar.DefaultStyle.Locked = false;
            this.fpSpread_InvestList_Sheet1.FilterBarHeaderStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet1.FilterBarHeaderStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet1.FilterBarHeaderStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.fpSpread_InvestList_Sheet1.FilterBarHeaderStyle.Locked = false;
            this.fpSpread_InvestList_Sheet1.FilterBarHeaderStyle.Parent = "RowHeaderDefaultEnhanced";
            this.fpSpread_InvestList_Sheet1.FilterBarHeaderStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.fpSpread_InvestList_Sheet1.RowHeader.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet1.RowHeader.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet1.RowHeader.DefaultStyle.Locked = false;
            this.fpSpread_InvestList_Sheet1.SheetCornerStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet1.SheetCornerStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet1.SheetCornerStyle.Locked = false;
            this.fpSpread_InvestList_Sheet1.SheetCornerStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.Center;
            this.fpSpread_InvestList_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.A1;
            // 
            // fpSpread_InvestList_Sheet2
            // 
            this.fpSpread_InvestList_Sheet2.Reset();
            this.fpSpread_InvestList_Sheet2.SheetName = "Sheet2";
            // Formulas and custom names must be loaded with R1C1 reference style
            this.fpSpread_InvestList_Sheet2.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.R1C1;
            this.fpSpread_InvestList_Sheet2.ColumnFooter.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet2.ColumnFooter.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet2.ColumnFooter.DefaultStyle.Locked = false;
            this.fpSpread_InvestList_Sheet2.ColumnFooterSheetCornerStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet2.ColumnFooterSheetCornerStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet2.ColumnFooterSheetCornerStyle.Locked = false;
            this.fpSpread_InvestList_Sheet2.ColumnHeader.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet2.ColumnHeader.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet2.ColumnHeader.DefaultStyle.Locked = false;
            this.fpSpread_InvestList_Sheet2.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet2.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet2.DefaultStyle.Locked = false;
            this.fpSpread_InvestList_Sheet2.FilterBar.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet2.FilterBar.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet2.FilterBar.DefaultStyle.Locked = false;
            this.fpSpread_InvestList_Sheet2.FilterBarHeaderStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet2.FilterBarHeaderStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet2.FilterBarHeaderStyle.Locked = false;
            this.fpSpread_InvestList_Sheet2.RowHeader.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet2.RowHeader.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet2.RowHeader.DefaultStyle.Locked = false;
            this.fpSpread_InvestList_Sheet2.SheetCornerStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet2.SheetCornerStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet2.SheetCornerStyle.Locked = false;
            this.fpSpread_InvestList_Sheet2.SheetCornerStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.Center;
            this.fpSpread_InvestList_Sheet2.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.A1;
            // 
            // fpSpread_InvestList_Sheet3
            // 
            this.fpSpread_InvestList_Sheet3.Reset();
            this.fpSpread_InvestList_Sheet3.SheetName = "Sheet3";
            // Formulas and custom names must be loaded with R1C1 reference style
            this.fpSpread_InvestList_Sheet3.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.R1C1;
            this.fpSpread_InvestList_Sheet3.ColumnFooter.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet3.ColumnFooter.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet3.ColumnFooter.DefaultStyle.Locked = false;
            this.fpSpread_InvestList_Sheet3.ColumnFooterSheetCornerStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet3.ColumnFooterSheetCornerStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet3.ColumnFooterSheetCornerStyle.Locked = false;
            this.fpSpread_InvestList_Sheet3.ColumnHeader.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet3.ColumnHeader.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet3.ColumnHeader.DefaultStyle.Locked = false;
            this.fpSpread_InvestList_Sheet3.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet3.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet3.DefaultStyle.Locked = false;
            this.fpSpread_InvestList_Sheet3.FilterBar.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet3.FilterBar.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet3.FilterBar.DefaultStyle.Locked = false;
            this.fpSpread_InvestList_Sheet3.FilterBarHeaderStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet3.FilterBarHeaderStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet3.FilterBarHeaderStyle.Locked = false;
            this.fpSpread_InvestList_Sheet3.RowHeader.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet3.RowHeader.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet3.RowHeader.DefaultStyle.Locked = false;
            this.fpSpread_InvestList_Sheet3.SheetCornerStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet3.SheetCornerStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet3.SheetCornerStyle.Locked = false;
            this.fpSpread_InvestList_Sheet3.SheetCornerStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.Center;
            this.fpSpread_InvestList_Sheet3.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.A1;
            // 
            // fpSpread_InvestList_Sheet4
            // 
            this.fpSpread_InvestList_Sheet4.Reset();
            this.fpSpread_InvestList_Sheet4.SheetName = "Sheet4";
            // Formulas and custom names must be loaded with R1C1 reference style
            this.fpSpread_InvestList_Sheet4.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.R1C1;
            this.fpSpread_InvestList_Sheet4.ColumnFooter.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet4.ColumnFooter.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet4.ColumnFooter.DefaultStyle.Locked = false;
            this.fpSpread_InvestList_Sheet4.ColumnFooterSheetCornerStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet4.ColumnFooterSheetCornerStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet4.ColumnFooterSheetCornerStyle.Locked = false;
            this.fpSpread_InvestList_Sheet4.ColumnHeader.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet4.ColumnHeader.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet4.ColumnHeader.DefaultStyle.Locked = false;
            this.fpSpread_InvestList_Sheet4.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet4.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet4.DefaultStyle.Locked = false;
            this.fpSpread_InvestList_Sheet4.FilterBar.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet4.FilterBar.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet4.FilterBar.DefaultStyle.Locked = false;
            this.fpSpread_InvestList_Sheet4.FilterBarHeaderStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet4.FilterBarHeaderStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet4.FilterBarHeaderStyle.Locked = false;
            this.fpSpread_InvestList_Sheet4.RowHeader.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet4.RowHeader.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet4.RowHeader.DefaultStyle.Locked = false;
            this.fpSpread_InvestList_Sheet4.SheetCornerStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet4.SheetCornerStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_InvestList_Sheet4.SheetCornerStyle.Locked = false;
            this.fpSpread_InvestList_Sheet4.SheetCornerStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.Center;
            this.fpSpread_InvestList_Sheet4.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.A1;
            // 
            // Panel_InvestList
            // 
            this.Panel_InvestList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Panel_InvestList.ColumnCount = 2;
            this.Panel_InvestList.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.Panel_InvestList.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.Panel_InvestList.Controls.Add(this.flowLayoutPanel1, 1, 3);
            this.Panel_InvestList.Controls.Add(this.panel1, 0, 0);
            this.Panel_InvestList.Controls.Add(this.Panel_ListCount, 0, 1);
            this.Panel_InvestList.Controls.Add(this.fpSpread_InvestList, 0, 2);
            this.Panel_InvestList.Location = new System.Drawing.Point(10, 225);
            this.Panel_InvestList.Margin = new System.Windows.Forms.Padding(0);
            this.Panel_InvestList.Name = "Panel_InvestList";
            this.Panel_InvestList.RowCount = 4;
            this.Panel_InvestList.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.Panel_InvestList.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.Panel_InvestList.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.Panel_InvestList.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.Panel_InvestList.Size = new System.Drawing.Size(1044, 430);
            this.Panel_InvestList.TabIndex = 1064;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel1.Controls.Add(this.Btn_Excel);
            this.flowLayoutPanel1.Controls.Add(this.Btn_Update);
            this.flowLayoutPanel1.Controls.Add(this.Btn_Cancel);
            this.flowLayoutPanel1.Controls.Add(this.Btn_Apply);
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(644, 400);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(400, 30);
            this.flowLayoutPanel1.TabIndex = 1066;
            // 
            // Btn_Excel
            // 
            this.Btn_Excel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.Btn_Excel.Appearance.BackColor = System.Drawing.Color.White;
            this.Btn_Excel.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(232)))), ((int)(((byte)(234)))));
            this.Btn_Excel.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Btn_Excel.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.Btn_Excel.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Excel.Appearance.Options.UseBackColor = true;
            this.Btn_Excel.Appearance.Options.UseFont = true;
            this.Btn_Excel.AppearanceHovered.BackColor = System.Drawing.Color.Gainsboro;
            this.Btn_Excel.AppearanceHovered.BackColor2 = System.Drawing.Color.Silver;
            this.Btn_Excel.AppearanceHovered.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_Excel.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Excel.AppearanceHovered.Options.UseBackColor = true;
            this.Btn_Excel.AppearanceHovered.Options.UseFont = true;
            this.Btn_Excel.AppearancePressed.BackColor = System.Drawing.Color.White;
            this.Btn_Excel.AppearancePressed.BackColor2 = System.Drawing.Color.White;
            this.Btn_Excel.AppearancePressed.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_Excel.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.Btn_Excel.AppearancePressed.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Excel.AppearancePressed.Options.UseBackColor = true;
            this.Btn_Excel.AppearancePressed.Options.UseFont = true;
            this.Btn_Excel.AppearancePressed.Options.UseForeColor = true;
            this.Btn_Excel.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.Btn_Excel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_Excel.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("Btn_Excel.ImageOptions.Image")));
            this.Btn_Excel.Location = new System.Drawing.Point(285, 0);
            this.Btn_Excel.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Btn_Excel.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Btn_Excel.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.Btn_Excel.Name = "Btn_Excel";
            this.Btn_Excel.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Btn_Excel.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Btn_Excel.Size = new System.Drawing.Size(115, 30);
            this.Btn_Excel.TabIndex = 1065;
            this.Btn_Excel.Text = "엑셀다운로드";
            // 
            // Btn_Update
            // 
            this.Btn_Update.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.Btn_Update.Appearance.BackColor = System.Drawing.Color.White;
            this.Btn_Update.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(232)))), ((int)(((byte)(234)))));
            this.Btn_Update.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Btn_Update.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.Btn_Update.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Update.Appearance.Options.UseBackColor = true;
            this.Btn_Update.Appearance.Options.UseFont = true;
            this.Btn_Update.AppearanceHovered.BackColor = System.Drawing.Color.Gainsboro;
            this.Btn_Update.AppearanceHovered.BackColor2 = System.Drawing.Color.Silver;
            this.Btn_Update.AppearanceHovered.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_Update.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Update.AppearanceHovered.Options.UseBackColor = true;
            this.Btn_Update.AppearanceHovered.Options.UseFont = true;
            this.Btn_Update.AppearancePressed.BackColor = System.Drawing.Color.White;
            this.Btn_Update.AppearancePressed.BackColor2 = System.Drawing.Color.White;
            this.Btn_Update.AppearancePressed.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_Update.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.Btn_Update.AppearancePressed.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Update.AppearancePressed.Options.UseBackColor = true;
            this.Btn_Update.AppearancePressed.Options.UseFont = true;
            this.Btn_Update.AppearancePressed.Options.UseForeColor = true;
            this.Btn_Update.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.Btn_Update.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_Update.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("Btn_Update.ImageOptions.Image")));
            this.Btn_Update.Location = new System.Drawing.Point(205, 0);
            this.Btn_Update.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Btn_Update.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Btn_Update.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.Btn_Update.Name = "Btn_Update";
            this.Btn_Update.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Btn_Update.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Btn_Update.Size = new System.Drawing.Size(75, 30);
            this.Btn_Update.TabIndex = 1065;
            this.Btn_Update.Text = "수정";
            // 
            // Btn_Apply
            // 
            this.Btn_Apply.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.Btn_Apply.Appearance.BackColor = System.Drawing.Color.White;
            this.Btn_Apply.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(232)))), ((int)(((byte)(234)))));
            this.Btn_Apply.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Btn_Apply.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.Btn_Apply.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Apply.Appearance.Options.UseBackColor = true;
            this.Btn_Apply.Appearance.Options.UseFont = true;
            this.Btn_Apply.AppearanceHovered.BackColor = System.Drawing.Color.Gainsboro;
            this.Btn_Apply.AppearanceHovered.BackColor2 = System.Drawing.Color.Silver;
            this.Btn_Apply.AppearanceHovered.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_Apply.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Apply.AppearanceHovered.Options.UseBackColor = true;
            this.Btn_Apply.AppearanceHovered.Options.UseFont = true;
            this.Btn_Apply.AppearancePressed.BackColor = System.Drawing.Color.White;
            this.Btn_Apply.AppearancePressed.BackColor2 = System.Drawing.Color.White;
            this.Btn_Apply.AppearancePressed.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_Apply.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.Btn_Apply.AppearancePressed.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Apply.AppearancePressed.Options.UseBackColor = true;
            this.Btn_Apply.AppearancePressed.Options.UseFont = true;
            this.Btn_Apply.AppearancePressed.Options.UseForeColor = true;
            this.Btn_Apply.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.Btn_Apply.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_Apply.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("Btn_Apply.ImageOptions.Image")));
            this.Btn_Apply.Location = new System.Drawing.Point(45, 0);
            this.Btn_Apply.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Btn_Apply.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Btn_Apply.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.Btn_Apply.Name = "Btn_Apply";
            this.Btn_Apply.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Btn_Apply.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Btn_Apply.Size = new System.Drawing.Size(75, 30);
            this.Btn_Apply.TabIndex = 1065;
            this.Btn_Apply.Text = "저장";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Panel_InvestList.SetColumnSpan(this.panel1, 2);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.Tab_Basic);
            this.panel1.Controls.Add(this.Tab_Sample);
            this.panel1.Controls.Add(this.Tab_EH);
            this.panel1.Controls.Add(this.Tab_CE);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1044, 30);
            this.panel1.TabIndex = 1136;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.BackColor = System.Drawing.Color.Black;
            this.pictureBox1.Location = new System.Drawing.Point(0, 29);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1044, 1);
            this.pictureBox1.TabIndex = 1131;
            this.pictureBox1.TabStop = false;
            // 
            // Tab_Basic
            // 
            this.Tab_Basic.Appearance.BackColor = System.Drawing.Color.White;
            this.Tab_Basic.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(232)))), ((int)(((byte)(234)))));
            this.Tab_Basic.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Tab_Basic.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.Tab_Basic.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Tab_Basic.Appearance.Options.UseBackColor = true;
            this.Tab_Basic.Appearance.Options.UseFont = true;
            this.Tab_Basic.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray;
            this.Tab_Basic.AppearanceDisabled.Options.UseForeColor = true;
            this.Tab_Basic.AppearanceHovered.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Tab_Basic.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Tab_Basic.AppearanceHovered.Options.UseFont = true;
            this.Tab_Basic.AppearancePressed.BackColor = System.Drawing.Color.White;
            this.Tab_Basic.AppearancePressed.BackColor2 = System.Drawing.Color.White;
            this.Tab_Basic.AppearancePressed.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Tab_Basic.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.Tab_Basic.AppearancePressed.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Tab_Basic.AppearancePressed.Options.UseBackColor = true;
            this.Tab_Basic.AppearancePressed.Options.UseFont = true;
            this.Tab_Basic.AppearancePressed.Options.UseForeColor = true;
            this.Tab_Basic.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.Tab_Basic.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Tab_Basic.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("Tab_Basic.ImageOptions.Image")));
            this.Tab_Basic.Location = new System.Drawing.Point(0, 0);
            this.Tab_Basic.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Tab_Basic.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Tab_Basic.Name = "Tab_Basic";
            this.Tab_Basic.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Tab_Basic.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Tab_Basic.Size = new System.Drawing.Size(90, 30);
            this.Tab_Basic.TabIndex = 1132;
            this.Tab_Basic.Text = "기본사항";
            // 
            // Tab_Sample
            // 
            this.Tab_Sample.Appearance.BackColor = System.Drawing.Color.White;
            this.Tab_Sample.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(232)))), ((int)(((byte)(234)))));
            this.Tab_Sample.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Tab_Sample.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.Tab_Sample.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Tab_Sample.Appearance.Options.UseBackColor = true;
            this.Tab_Sample.Appearance.Options.UseFont = true;
            this.Tab_Sample.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray;
            this.Tab_Sample.AppearanceDisabled.Options.UseForeColor = true;
            this.Tab_Sample.AppearanceHovered.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Tab_Sample.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Tab_Sample.AppearanceHovered.Options.UseFont = true;
            this.Tab_Sample.AppearancePressed.BackColor = System.Drawing.Color.White;
            this.Tab_Sample.AppearancePressed.BackColor2 = System.Drawing.Color.White;
            this.Tab_Sample.AppearancePressed.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Tab_Sample.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.Tab_Sample.AppearancePressed.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Tab_Sample.AppearancePressed.Options.UseBackColor = true;
            this.Tab_Sample.AppearancePressed.Options.UseFont = true;
            this.Tab_Sample.AppearancePressed.Options.UseForeColor = true;
            this.Tab_Sample.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.Tab_Sample.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Tab_Sample.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("Tab_Sample.ImageOptions.Image")));
            this.Tab_Sample.Location = new System.Drawing.Point(91, 0);
            this.Tab_Sample.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Tab_Sample.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Tab_Sample.Name = "Tab_Sample";
            this.Tab_Sample.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Tab_Sample.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Tab_Sample.Size = new System.Drawing.Size(110, 30);
            this.Tab_Sample.TabIndex = 1135;
            this.Tab_Sample.Text = "시료채취 현황";
            // 
            // Tab_EH
            // 
            this.Tab_EH.Appearance.BackColor = System.Drawing.Color.White;
            this.Tab_EH.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(232)))), ((int)(((byte)(234)))));
            this.Tab_EH.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Tab_EH.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.Tab_EH.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Tab_EH.Appearance.Options.UseBackColor = true;
            this.Tab_EH.Appearance.Options.UseFont = true;
            this.Tab_EH.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray;
            this.Tab_EH.AppearanceDisabled.Options.UseForeColor = true;
            this.Tab_EH.AppearanceHovered.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Tab_EH.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Tab_EH.AppearanceHovered.Options.UseFont = true;
            this.Tab_EH.AppearancePressed.BackColor = System.Drawing.Color.White;
            this.Tab_EH.AppearancePressed.BackColor2 = System.Drawing.Color.White;
            this.Tab_EH.AppearancePressed.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Tab_EH.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.Tab_EH.AppearancePressed.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Tab_EH.AppearancePressed.Options.UseBackColor = true;
            this.Tab_EH.AppearancePressed.Options.UseFont = true;
            this.Tab_EH.AppearancePressed.Options.UseForeColor = true;
            this.Tab_EH.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.Tab_EH.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Tab_EH.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("Tab_EH.ImageOptions.Image")));
            this.Tab_EH.Location = new System.Drawing.Point(202, 0);
            this.Tab_EH.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Tab_EH.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Tab_EH.Name = "Tab_EH";
            this.Tab_EH.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Tab_EH.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Tab_EH.Size = new System.Drawing.Size(140, 30);
            this.Tab_EH.TabIndex = 1133;
            this.Tab_EH.Text = "환경유해인자 결과";
            // 
            // Tab_CE
            // 
            this.Tab_CE.Appearance.BackColor = System.Drawing.Color.White;
            this.Tab_CE.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(232)))), ((int)(((byte)(234)))));
            this.Tab_CE.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Tab_CE.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.Tab_CE.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Tab_CE.Appearance.Options.UseBackColor = true;
            this.Tab_CE.Appearance.Options.UseFont = true;
            this.Tab_CE.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray;
            this.Tab_CE.AppearanceDisabled.Options.UseForeColor = true;
            this.Tab_CE.AppearanceHovered.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Tab_CE.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Tab_CE.AppearanceHovered.Options.UseFont = true;
            this.Tab_CE.AppearancePressed.BackColor = System.Drawing.Color.White;
            this.Tab_CE.AppearancePressed.BackColor2 = System.Drawing.Color.White;
            this.Tab_CE.AppearancePressed.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Tab_CE.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.Tab_CE.AppearancePressed.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Tab_CE.AppearancePressed.Options.UseBackColor = true;
            this.Tab_CE.AppearancePressed.Options.UseFont = true;
            this.Tab_CE.AppearancePressed.Options.UseForeColor = true;
            this.Tab_CE.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.Tab_CE.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Tab_CE.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("Tab_CE.ImageOptions.Image")));
            this.Tab_CE.Location = new System.Drawing.Point(343, 0);
            this.Tab_CE.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Tab_CE.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Tab_CE.Name = "Tab_CE";
            this.Tab_CE.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Tab_CE.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Tab_CE.Size = new System.Drawing.Size(110, 30);
            this.Tab_CE.TabIndex = 1134;
            this.Tab_CE.Text = "임상검사 결과";
            // 
            // Panel_ListCount
            // 
            this.Panel_ListCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.Panel_ListCount.AutoSize = true;
            this.Panel_ListCount.ColumnCount = 3;
            this.Panel_ListCount.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 15F));
            this.Panel_ListCount.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.Panel_ListCount.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.Panel_ListCount.Controls.Add(this.label_CountValue, 1, 0);
            this.Panel_ListCount.Controls.Add(this.label_CountText01, 0, 0);
            this.Panel_ListCount.Controls.Add(this.label_CountText02, 2, 0);
            this.Panel_ListCount.Location = new System.Drawing.Point(0, 40);
            this.Panel_ListCount.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.Panel_ListCount.Name = "Panel_ListCount";
            this.Panel_ListCount.RowCount = 1;
            this.Panel_ListCount.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.Panel_ListCount.Size = new System.Drawing.Size(154, 15);
            this.Panel_ListCount.TabIndex = 1065;
            // 
            // label_CountValue
            // 
            this.label_CountValue.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label_CountValue.AutoSize = true;
            this.label_CountValue.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_CountValue.ForeColor = System.Drawing.Color.SteelBlue;
            this.label_CountValue.Location = new System.Drawing.Point(20, 0);
            this.label_CountValue.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label_CountValue.Name = "label_CountValue";
            this.label_CountValue.Size = new System.Drawing.Size(14, 15);
            this.label_CountValue.TabIndex = 1065;
            this.label_CountValue.Text = "0";
            this.label_CountValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label_CountText01
            // 
            this.label_CountText01.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label_CountText01.AutoSize = true;
            this.label_CountText01.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_CountText01.Location = new System.Drawing.Point(0, 0);
            this.label_CountText01.Margin = new System.Windows.Forms.Padding(0);
            this.label_CountText01.Name = "label_CountText01";
            this.label_CountText01.Size = new System.Drawing.Size(15, 15);
            this.label_CountText01.TabIndex = 1064;
            this.label_CountText01.Text = "총";
            // 
            // label_CountText02
            // 
            this.label_CountText02.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label_CountText02.AutoSize = true;
            this.label_CountText02.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_CountText02.Location = new System.Drawing.Point(34, 0);
            this.label_CountText02.Margin = new System.Windows.Forms.Padding(0);
            this.label_CountText02.Name = "label_CountText02";
            this.label_CountText02.Size = new System.Drawing.Size(119, 15);
            this.label_CountText02.TabIndex = 1066;
            this.label_CountText02.Text = "건이 검색되었습니다";
            // 
            // Btn_Cancel
            // 
            this.Btn_Cancel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.Btn_Cancel.Appearance.BackColor = System.Drawing.Color.White;
            this.Btn_Cancel.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(232)))), ((int)(((byte)(234)))));
            this.Btn_Cancel.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Btn_Cancel.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.Btn_Cancel.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Cancel.Appearance.Options.UseBackColor = true;
            this.Btn_Cancel.Appearance.Options.UseFont = true;
            this.Btn_Cancel.AppearanceHovered.BackColor = System.Drawing.Color.Gainsboro;
            this.Btn_Cancel.AppearanceHovered.BackColor2 = System.Drawing.Color.Silver;
            this.Btn_Cancel.AppearanceHovered.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_Cancel.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Cancel.AppearanceHovered.Options.UseBackColor = true;
            this.Btn_Cancel.AppearanceHovered.Options.UseFont = true;
            this.Btn_Cancel.AppearancePressed.BackColor = System.Drawing.Color.White;
            this.Btn_Cancel.AppearancePressed.BackColor2 = System.Drawing.Color.White;
            this.Btn_Cancel.AppearancePressed.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_Cancel.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.Btn_Cancel.AppearancePressed.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Cancel.AppearancePressed.Options.UseBackColor = true;
            this.Btn_Cancel.AppearancePressed.Options.UseFont = true;
            this.Btn_Cancel.AppearancePressed.Options.UseForeColor = true;
            this.Btn_Cancel.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.Btn_Cancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_Cancel.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.Btn_Cancel.Location = new System.Drawing.Point(125, 0);
            this.Btn_Cancel.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Btn_Cancel.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Btn_Cancel.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.Btn_Cancel.Name = "Btn_Cancel";
            this.Btn_Cancel.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Btn_Cancel.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Btn_Cancel.Size = new System.Drawing.Size(75, 30);
            this.Btn_Cancel.TabIndex = 1137;
            this.Btn_Cancel.Text = "취소";
            // 
            // P1_SourceEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.Panel_InvestList);
            this.Controls.Add(this.fpSpread_SourceList);
            this.Name = "P1_SourceEditor";
            this.Size = new System.Drawing.Size(1064, 662);
            this.Load += new System.EventHandler(this.P1_SourceEditor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_SourceList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_SourceList_Sheet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_InvestList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_InvestList_Sheet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_InvestList_Sheet2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_InvestList_Sheet3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_InvestList_Sheet4)).EndInit();
            this.Panel_InvestList.ResumeLayout(false);
            this.Panel_InvestList.PerformLayout();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.Panel_ListCount.ResumeLayout(false);
            this.Panel_ListCount.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private FarPoint.Win.Spread.FpSpread fpSpread_SourceList;
        private FarPoint.Win.Spread.SheetView fpSpread_SourceList_Sheet1;
        private FarPoint.Win.Spread.FpSpread fpSpread_InvestList;
        private FarPoint.Win.Spread.SheetView fpSpread_InvestList_Sheet1;
        private System.Windows.Forms.TableLayoutPanel Panel_InvestList;
        private System.Windows.Forms.TableLayoutPanel Panel_ListCount;
        private System.Windows.Forms.Label label_CountText02;
        private System.Windows.Forms.Label label_CountText01;
        private System.Windows.Forms.Label label_CountValue;
        private System.Windows.Forms.PictureBox pictureBox1;
        private DevExpress.XtraEditors.SimpleButton Tab_Sample;
        private DevExpress.XtraEditors.SimpleButton Tab_CE;
        private DevExpress.XtraEditors.SimpleButton Tab_EH;
        private DevExpress.XtraEditors.SimpleButton Tab_Basic;
        private FarPoint.Win.Spread.SheetView fpSpread_InvestList_Sheet2;
        private FarPoint.Win.Spread.SheetView fpSpread_InvestList_Sheet3;
        private FarPoint.Win.Spread.SheetView fpSpread_InvestList_Sheet4;
        private System.Windows.Forms.Panel panel1;
        private DevExpress.XtraEditors.SimpleButton Btn_Excel;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private DevExpress.XtraEditors.SimpleButton Btn_Update;
        private DevExpress.XtraEditors.SimpleButton Btn_Apply;
        private DevExpress.XtraEditors.SimpleButton Btn_Cancel;
    }
}
