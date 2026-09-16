namespace KoNEHS
{
    partial class P_StatsResult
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(P_StatsResult));
            this.label_Title = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.Btn_Home = new DevExpress.XtraEditors.SimpleButton();
            this.Btn_List = new DevExpress.XtraEditors.SimpleButton();
            this.Image_Title = new System.Windows.Forms.PictureBox();
            this.fpSpread_StatsResult = new FarPoint.Win.Spread.FpSpread();
            this.fpSpread_StatsResult_Sheet1 = new FarPoint.Win.Spread.SheetView();
            this.vSpread = new FarPoint.Win.Spread.FpSpread();
            this.vSpread_Sheet = new FarPoint.Win.Spread.SheetView();
            this.TabTablePanel = new System.Windows.Forms.TableLayoutPanel();
            this.CK_AVG = new System.Windows.Forms.CheckBox();
            this.CK_STD = new System.Windows.Forms.CheckBox();
            this.CK_GEO = new System.Windows.Forms.CheckBox();
            this.CK_25P = new System.Windows.Forms.CheckBox();
            this.CK_50P = new System.Windows.Forms.CheckBox();
            this.CK_95P = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.CK_Total = new System.Windows.Forms.CheckBox();
            this.CK_Infants = new System.Windows.Forms.CheckBox();
            this.CK_Elementary = new System.Windows.Forms.CheckBox();
            this.CK_MiddleHigh = new System.Windows.Forms.CheckBox();
            this.CK_Adult = new System.Windows.Forms.CheckBox();
            this.label_Search01 = new System.Windows.Forms.Label();
            this.Btn_Excel = new DevExpress.XtraEditors.SimpleButton();
            this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            this.CK_75P = new System.Windows.Forms.CheckBox();
            this.flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Image_Title)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_StatsResult)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_StatsResult_Sheet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vSpread)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vSpread_Sheet)).BeginInit();
            this.TabTablePanel.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.flowLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label_Title
            // 
            this.label_Title.AutoSize = true;
            this.label_Title.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Title.Location = new System.Drawing.Point(35, 19);
            this.label_Title.Name = "label_Title";
            this.label_Title.Size = new System.Drawing.Size(87, 21);
            this.label_Title.TabIndex = 1079;
            this.label_Title.Text = "SUB TITLE";
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel1.Controls.Add(this.Btn_Home);
            this.flowLayoutPanel1.Controls.Add(this.Btn_List);
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(1054, 10);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(200, 30);
            this.flowLayoutPanel1.TabIndex = 1082;
            // 
            // Btn_Home
            // 
            this.Btn_Home.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_Home.Appearance.BackColor = System.Drawing.Color.White;
            this.Btn_Home.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(232)))), ((int)(((byte)(234)))));
            this.Btn_Home.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Btn_Home.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.Btn_Home.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Home.Appearance.Options.UseBackColor = true;
            this.Btn_Home.Appearance.Options.UseFont = true;
            this.Btn_Home.AppearanceHovered.BackColor = System.Drawing.Color.Gainsboro;
            this.Btn_Home.AppearanceHovered.BackColor2 = System.Drawing.Color.Silver;
            this.Btn_Home.AppearanceHovered.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_Home.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Home.AppearanceHovered.Options.UseBackColor = true;
            this.Btn_Home.AppearanceHovered.Options.UseFont = true;
            this.Btn_Home.AppearancePressed.BackColor = System.Drawing.Color.White;
            this.Btn_Home.AppearancePressed.BackColor2 = System.Drawing.Color.White;
            this.Btn_Home.AppearancePressed.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_Home.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.Btn_Home.AppearancePressed.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Home.AppearancePressed.Options.UseBackColor = true;
            this.Btn_Home.AppearancePressed.Options.UseFont = true;
            this.Btn_Home.AppearancePressed.Options.UseForeColor = true;
            this.Btn_Home.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.Btn_Home.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_Home.Image = ((System.Drawing.Image)(resources.GetObject("Btn_Home.Image")));
            this.Btn_Home.Location = new System.Drawing.Point(115, 0);
            this.Btn_Home.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Btn_Home.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Btn_Home.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.Btn_Home.Name = "Btn_Home";
            this.Btn_Home.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Btn_Home.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Btn_Home.Size = new System.Drawing.Size(85, 30);
            this.Btn_Home.TabIndex = 1130;
            this.Btn_Home.Text = "메인으로";
            // 
            // Btn_List
            // 
            this.Btn_List.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_List.Appearance.BackColor = System.Drawing.Color.White;
            this.Btn_List.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(232)))), ((int)(((byte)(234)))));
            this.Btn_List.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Btn_List.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.Btn_List.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_List.Appearance.Options.UseBackColor = true;
            this.Btn_List.Appearance.Options.UseFont = true;
            this.Btn_List.AppearanceHovered.BackColor = System.Drawing.Color.Gainsboro;
            this.Btn_List.AppearanceHovered.BackColor2 = System.Drawing.Color.Silver;
            this.Btn_List.AppearanceHovered.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_List.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_List.AppearanceHovered.Options.UseBackColor = true;
            this.Btn_List.AppearanceHovered.Options.UseFont = true;
            this.Btn_List.AppearancePressed.BackColor = System.Drawing.Color.White;
            this.Btn_List.AppearancePressed.BackColor2 = System.Drawing.Color.White;
            this.Btn_List.AppearancePressed.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_List.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.Btn_List.AppearancePressed.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_List.AppearancePressed.Options.UseBackColor = true;
            this.Btn_List.AppearancePressed.Options.UseFont = true;
            this.Btn_List.AppearancePressed.Options.UseForeColor = true;
            this.Btn_List.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.Btn_List.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_List.Image = ((System.Drawing.Image)(resources.GetObject("Btn_List.Image")));
            this.Btn_List.Location = new System.Drawing.Point(20, 0);
            this.Btn_List.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Btn_List.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Btn_List.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.Btn_List.Name = "Btn_List";
            this.Btn_List.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Btn_List.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Btn_List.Size = new System.Drawing.Size(85, 30);
            this.Btn_List.TabIndex = 1131;
            this.Btn_List.Text = "목록으로";
            // 
            // Image_Title
            // 
            this.Image_Title.Image = ((System.Drawing.Image)(resources.GetObject("Image_Title.Image")));
            this.Image_Title.Location = new System.Drawing.Point(15, 22);
            this.Image_Title.Name = "Image_Title";
            this.Image_Title.Size = new System.Drawing.Size(16, 16);
            this.Image_Title.TabIndex = 1080;
            this.Image_Title.TabStop = false;
            // 
            // fpSpread_StatsResult
            // 
            this.fpSpread_StatsResult.AccessibleDescription = "fpSpread_StatsResult, Sheet1, Row 0, Column 0, ";
            this.fpSpread_StatsResult.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fpSpread_StatsResult.Location = new System.Drawing.Point(9, 99);
            this.fpSpread_StatsResult.Name = "fpSpread_StatsResult";
            this.fpSpread_StatsResult.Sheets.AddRange(new FarPoint.Win.Spread.SheetView[] {
            this.fpSpread_StatsResult_Sheet1});
            this.fpSpread_StatsResult.Size = new System.Drawing.Size(1245, 590);
            this.fpSpread_StatsResult.TabIndex = 1084;
            // 
            // fpSpread_StatsResult_Sheet1
            // 
            this.fpSpread_StatsResult_Sheet1.Reset();
            this.fpSpread_StatsResult_Sheet1.SheetName = "Sheet1";
            // Formulas and custom names must be loaded with R1C1 reference style
            this.fpSpread_StatsResult_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.R1C1;
            this.fpSpread_StatsResult_Sheet1.ColumnFooter.DefaultStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.fpSpread_StatsResult_Sheet1.ColumnFooter.DefaultStyle.NoteIndicatorColor = System.Drawing.Color.Red;
            this.fpSpread_StatsResult_Sheet1.ColumnFooter.DefaultStyle.Parent = "ColumnHeaderDefaultEnhanced";
            this.fpSpread_StatsResult_Sheet1.ColumnFooter.DefaultStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.fpSpread_StatsResult_Sheet1.ColumnFooterSheetCornerStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.fpSpread_StatsResult_Sheet1.ColumnFooterSheetCornerStyle.NoteIndicatorColor = System.Drawing.Color.Red;
            this.fpSpread_StatsResult_Sheet1.ColumnFooterSheetCornerStyle.Parent = "CornerFooterDefaultEnhanced";
            this.fpSpread_StatsResult_Sheet1.ColumnFooterSheetCornerStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.fpSpread_StatsResult_Sheet1.ColumnHeader.DefaultStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.fpSpread_StatsResult_Sheet1.ColumnHeader.DefaultStyle.NoteIndicatorColor = System.Drawing.Color.Red;
            this.fpSpread_StatsResult_Sheet1.ColumnHeader.DefaultStyle.Parent = "ColumnHeaderDefaultEnhanced";
            this.fpSpread_StatsResult_Sheet1.ColumnHeader.DefaultStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.fpSpread_StatsResult_Sheet1.DefaultStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.fpSpread_StatsResult_Sheet1.DefaultStyle.NoteIndicatorColor = System.Drawing.Color.Red;
            this.fpSpread_StatsResult_Sheet1.DefaultStyle.Parent = "DataAreaDefault";
            this.fpSpread_StatsResult_Sheet1.DefaultStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.fpSpread_StatsResult_Sheet1.FilterBar.DefaultStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.fpSpread_StatsResult_Sheet1.FilterBar.DefaultStyle.NoteIndicatorColor = System.Drawing.Color.Red;
            this.fpSpread_StatsResult_Sheet1.FilterBar.DefaultStyle.Parent = "FilterBarDefaultEnhanced";
            this.fpSpread_StatsResult_Sheet1.FilterBar.DefaultStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.fpSpread_StatsResult_Sheet1.FilterBarHeaderStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.fpSpread_StatsResult_Sheet1.FilterBarHeaderStyle.NoteIndicatorColor = System.Drawing.Color.Red;
            this.fpSpread_StatsResult_Sheet1.FilterBarHeaderStyle.Parent = "RowHeaderDefaultEnhanced";
            this.fpSpread_StatsResult_Sheet1.FilterBarHeaderStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.fpSpread_StatsResult_Sheet1.RowHeader.DefaultStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.fpSpread_StatsResult_Sheet1.RowHeader.DefaultStyle.NoteIndicatorColor = System.Drawing.Color.Red;
            this.fpSpread_StatsResult_Sheet1.RowHeader.DefaultStyle.Parent = "RowHeaderDefaultEnhanced";
            this.fpSpread_StatsResult_Sheet1.RowHeader.DefaultStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.fpSpread_StatsResult_Sheet1.SheetCornerStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.fpSpread_StatsResult_Sheet1.SheetCornerStyle.NoteIndicatorColor = System.Drawing.Color.Red;
            this.fpSpread_StatsResult_Sheet1.SheetCornerStyle.Parent = "CornerDefaultEnhanced";
            this.fpSpread_StatsResult_Sheet1.SheetCornerStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.fpSpread_StatsResult_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.A1;
            // 
            // vSpread
            // 
            this.vSpread.AccessibleDescription = "vSpread, Sheet1, Row 5, Column 1, ";
            this.vSpread.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.vSpread.Location = new System.Drawing.Point(842, 99);
            this.vSpread.Name = "vSpread";
            this.vSpread.Sheets.AddRange(new FarPoint.Win.Spread.SheetView[] {
            this.vSpread_Sheet});
            this.vSpread.Size = new System.Drawing.Size(412, 590);
            this.vSpread.TabIndex = 1085;
            // 
            // vSpread_Sheet
            // 
            this.vSpread_Sheet.Reset();
            this.vSpread_Sheet.SheetName = "Sheet1";
            // Formulas and custom names must be loaded with R1C1 reference style
            this.vSpread_Sheet.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.R1C1;
            this.vSpread_Sheet.ActiveColumnIndex = 1;
            this.vSpread_Sheet.ActiveRowIndex = 5;
            this.vSpread_Sheet.ColumnFooter.DefaultStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.vSpread_Sheet.ColumnFooter.DefaultStyle.NoteIndicatorColor = System.Drawing.Color.Red;
            this.vSpread_Sheet.ColumnFooter.DefaultStyle.Parent = "ColumnHeaderDefaultEnhanced";
            this.vSpread_Sheet.ColumnFooter.DefaultStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.vSpread_Sheet.ColumnFooterSheetCornerStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.vSpread_Sheet.ColumnFooterSheetCornerStyle.NoteIndicatorColor = System.Drawing.Color.Red;
            this.vSpread_Sheet.ColumnFooterSheetCornerStyle.Parent = "CornerFooterDefaultEnhanced";
            this.vSpread_Sheet.ColumnFooterSheetCornerStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.vSpread_Sheet.ColumnHeader.DefaultStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.vSpread_Sheet.ColumnHeader.DefaultStyle.NoteIndicatorColor = System.Drawing.Color.Red;
            this.vSpread_Sheet.ColumnHeader.DefaultStyle.Parent = "ColumnHeaderDefaultEnhanced";
            this.vSpread_Sheet.ColumnHeader.DefaultStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.vSpread_Sheet.Columns.Get(1).Width = 101F;
            this.vSpread_Sheet.DefaultStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.vSpread_Sheet.DefaultStyle.NoteIndicatorColor = System.Drawing.Color.Red;
            this.vSpread_Sheet.DefaultStyle.Parent = "DataAreaDefault";
            this.vSpread_Sheet.DefaultStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.vSpread_Sheet.FilterBar.DefaultStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.vSpread_Sheet.FilterBar.DefaultStyle.NoteIndicatorColor = System.Drawing.Color.Red;
            this.vSpread_Sheet.FilterBar.DefaultStyle.Parent = "FilterBarDefaultEnhanced";
            this.vSpread_Sheet.FilterBar.DefaultStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.vSpread_Sheet.FilterBarHeaderStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.vSpread_Sheet.FilterBarHeaderStyle.NoteIndicatorColor = System.Drawing.Color.Red;
            this.vSpread_Sheet.FilterBarHeaderStyle.Parent = "RowHeaderDefaultEnhanced";
            this.vSpread_Sheet.FilterBarHeaderStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.vSpread_Sheet.RowHeader.DefaultStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.vSpread_Sheet.RowHeader.DefaultStyle.NoteIndicatorColor = System.Drawing.Color.Red;
            this.vSpread_Sheet.RowHeader.DefaultStyle.Parent = "RowHeaderDefaultEnhanced";
            this.vSpread_Sheet.RowHeader.DefaultStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.vSpread_Sheet.SheetCornerStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.vSpread_Sheet.SheetCornerStyle.NoteIndicatorColor = System.Drawing.Color.Red;
            this.vSpread_Sheet.SheetCornerStyle.Parent = "CornerDefaultEnhanced";
            this.vSpread_Sheet.SheetCornerStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.vSpread_Sheet.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.A1;
            // 
            // TabTablePanel
            // 
            this.TabTablePanel.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.TabTablePanel.ColumnCount = 4;
            this.TabTablePanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 115F));
            this.TabTablePanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 365F));
            this.TabTablePanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 115F));
            this.TabTablePanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.TabTablePanel.Controls.Add(this.flowLayoutPanel2, 3, 0);
            this.TabTablePanel.Controls.Add(this.label1, 2, 0);
            this.TabTablePanel.Controls.Add(this.tableLayoutPanel1, 1, 0);
            this.TabTablePanel.Controls.Add(this.label_Search01, 0, 0);
            this.TabTablePanel.Location = new System.Drawing.Point(9, 55);
            this.TabTablePanel.Name = "TabTablePanel";
            this.TabTablePanel.RowCount = 1;
            this.TabTablePanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.TabTablePanel.Size = new System.Drawing.Size(1090, 42);
            this.TabTablePanel.TabIndex = 1086;
            // 
            // CK_AVG
            // 
            this.CK_AVG.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CK_AVG.AutoSize = true;
            this.CK_AVG.Checked = true;
            this.CK_AVG.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CK_AVG.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.CK_AVG.Location = new System.Drawing.Point(10, 10);
            this.CK_AVG.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.CK_AVG.Name = "CK_AVG";
            this.CK_AVG.Size = new System.Drawing.Size(74, 19);
            this.CK_AVG.TabIndex = 1093;
            this.CK_AVG.Text = "산술평균";
            this.CK_AVG.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.CK_AVG.UseVisualStyleBackColor = true;
            // 
            // CK_STD
            // 
            this.CK_STD.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CK_STD.AutoSize = true;
            this.CK_STD.Checked = true;
            this.CK_STD.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CK_STD.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.CK_STD.Location = new System.Drawing.Point(94, 10);
            this.CK_STD.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.CK_STD.Name = "CK_STD";
            this.CK_STD.Size = new System.Drawing.Size(74, 19);
            this.CK_STD.TabIndex = 1094;
            this.CK_STD.Text = "기하평균";
            this.CK_STD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.CK_STD.UseVisualStyleBackColor = true;
            // 
            // CK_GEO
            // 
            this.CK_GEO.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CK_GEO.AutoSize = true;
            this.CK_GEO.Checked = true;
            this.CK_GEO.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CK_GEO.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.CK_GEO.Location = new System.Drawing.Point(178, 10);
            this.CK_GEO.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.CK_GEO.Name = "CK_GEO";
            this.CK_GEO.Size = new System.Drawing.Size(48, 19);
            this.CK_GEO.TabIndex = 1095;
            this.CK_GEO.Text = "STD";
            this.CK_GEO.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.CK_GEO.UseVisualStyleBackColor = true;
            // 
            // CK_25P
            // 
            this.CK_25P.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CK_25P.AutoSize = true;
            this.CK_25P.Checked = true;
            this.CK_25P.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CK_25P.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.CK_25P.Location = new System.Drawing.Point(236, 10);
            this.CK_25P.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.CK_25P.Name = "CK_25P";
            this.CK_25P.Size = new System.Drawing.Size(51, 19);
            this.CK_25P.TabIndex = 1096;
            this.CK_25P.Text = "25th";
            this.CK_25P.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.CK_25P.UseVisualStyleBackColor = true;
            // 
            // CK_50P
            // 
            this.CK_50P.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CK_50P.AutoSize = true;
            this.CK_50P.Checked = true;
            this.CK_50P.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CK_50P.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.CK_50P.Location = new System.Drawing.Point(297, 10);
            this.CK_50P.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.CK_50P.Name = "CK_50P";
            this.CK_50P.Size = new System.Drawing.Size(51, 19);
            this.CK_50P.TabIndex = 1099;
            this.CK_50P.Text = "50th";
            this.CK_50P.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.CK_50P.UseVisualStyleBackColor = true;
            // 
            // CK_95P
            // 
            this.CK_95P.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CK_95P.AutoSize = true;
            this.CK_95P.Checked = true;
            this.CK_95P.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CK_95P.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.CK_95P.Location = new System.Drawing.Point(419, 10);
            this.CK_95P.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.CK_95P.Name = "CK_95P";
            this.CK_95P.Size = new System.Drawing.Size(51, 19);
            this.CK_95P.TabIndex = 1099;
            this.CK_95P.Text = "95th";
            this.CK_95P.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.CK_95P.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.GhostWhite;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(483, 1);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(115, 40);
            this.label1.TabIndex = 108;
            this.label1.Text = "통계 데이터";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 5;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.Controls.Add(this.CK_Total, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.CK_Infants, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.CK_Elementary, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.CK_MiddleHigh, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.CK_Adult, 4, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(117, 1);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.Size = new System.Drawing.Size(365, 40);
            this.tableLayoutPanel1.TabIndex = 1097;
            // 
            // CK_Total
            // 
            this.CK_Total.AutoSize = true;
            this.CK_Total.Checked = true;
            this.CK_Total.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CK_Total.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CK_Total.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.CK_Total.Location = new System.Drawing.Point(10, 3);
            this.CK_Total.Margin = new System.Windows.Forms.Padding(10, 3, 3, 3);
            this.CK_Total.Name = "CK_Total";
            this.CK_Total.Size = new System.Drawing.Size(50, 34);
            this.CK_Total.TabIndex = 1087;
            this.CK_Total.Text = "전체";
            this.CK_Total.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.CK_Total.UseVisualStyleBackColor = true;
            // 
            // CK_Infants
            // 
            this.CK_Infants.AutoSize = true;
            this.CK_Infants.Checked = true;
            this.CK_Infants.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CK_Infants.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CK_Infants.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.CK_Infants.Location = new System.Drawing.Point(66, 3);
            this.CK_Infants.Name = "CK_Infants";
            this.CK_Infants.Size = new System.Drawing.Size(62, 34);
            this.CK_Infants.TabIndex = 1088;
            this.CK_Infants.Text = "영유아";
            this.CK_Infants.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.CK_Infants.UseVisualStyleBackColor = true;
            // 
            // CK_Elementary
            // 
            this.CK_Elementary.AutoSize = true;
            this.CK_Elementary.Checked = true;
            this.CK_Elementary.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CK_Elementary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CK_Elementary.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.CK_Elementary.Location = new System.Drawing.Point(134, 3);
            this.CK_Elementary.Name = "CK_Elementary";
            this.CK_Elementary.Size = new System.Drawing.Size(74, 34);
            this.CK_Elementary.TabIndex = 1089;
            this.CK_Elementary.Text = "초등학생";
            this.CK_Elementary.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.CK_Elementary.UseVisualStyleBackColor = true;
            // 
            // CK_MiddleHigh
            // 
            this.CK_MiddleHigh.AutoSize = true;
            this.CK_MiddleHigh.Checked = true;
            this.CK_MiddleHigh.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CK_MiddleHigh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CK_MiddleHigh.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.CK_MiddleHigh.Location = new System.Drawing.Point(214, 3);
            this.CK_MiddleHigh.Name = "CK_MiddleHigh";
            this.CK_MiddleHigh.Size = new System.Drawing.Size(86, 34);
            this.CK_MiddleHigh.TabIndex = 1090;
            this.CK_MiddleHigh.Text = "중고등학생";
            this.CK_MiddleHigh.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.CK_MiddleHigh.UseVisualStyleBackColor = true;
            // 
            // CK_Adult
            // 
            this.CK_Adult.AutoSize = true;
            this.CK_Adult.Checked = true;
            this.CK_Adult.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CK_Adult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CK_Adult.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.CK_Adult.Location = new System.Drawing.Point(306, 3);
            this.CK_Adult.Name = "CK_Adult";
            this.CK_Adult.Size = new System.Drawing.Size(56, 34);
            this.CK_Adult.TabIndex = 1091;
            this.CK_Adult.Text = "성인";
            this.CK_Adult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.CK_Adult.UseVisualStyleBackColor = true;
            // 
            // label_Search01
            // 
            this.label_Search01.AutoSize = true;
            this.label_Search01.BackColor = System.Drawing.Color.GhostWhite;
            this.label_Search01.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Search01.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Search01.Location = new System.Drawing.Point(1, 1);
            this.label_Search01.Margin = new System.Windows.Forms.Padding(0);
            this.label_Search01.Name = "label_Search01";
            this.label_Search01.Size = new System.Drawing.Size(115, 40);
            this.label_Search01.TabIndex = 107;
            this.label_Search01.Text = "연령 구분";
            this.label_Search01.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Btn_Excel
            // 
            this.Btn_Excel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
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
            this.Btn_Excel.Image = ((System.Drawing.Image)(resources.GetObject("Btn_Excel.Image")));
            this.Btn_Excel.Location = new System.Drawing.Point(1139, 67);
            this.Btn_Excel.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Btn_Excel.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Btn_Excel.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.Btn_Excel.Name = "Btn_Excel";
            this.Btn_Excel.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Btn_Excel.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Btn_Excel.Size = new System.Drawing.Size(115, 30);
            this.Btn_Excel.TabIndex = 1087;
            this.Btn_Excel.Text = "엑셀다운로드";
            // 
            // flowLayoutPanel2
            // 
            this.flowLayoutPanel2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.flowLayoutPanel2.Controls.Add(this.CK_AVG);
            this.flowLayoutPanel2.Controls.Add(this.CK_STD);
            this.flowLayoutPanel2.Controls.Add(this.CK_GEO);
            this.flowLayoutPanel2.Controls.Add(this.CK_25P);
            this.flowLayoutPanel2.Controls.Add(this.CK_50P);
            this.flowLayoutPanel2.Controls.Add(this.CK_75P);
            this.flowLayoutPanel2.Controls.Add(this.CK_95P);
            this.flowLayoutPanel2.Location = new System.Drawing.Point(599, 1);
            this.flowLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";
            this.flowLayoutPanel2.Size = new System.Drawing.Size(490, 40);
            this.flowLayoutPanel2.TabIndex = 1099;
            // 
            // CK_75P
            // 
            this.CK_75P.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CK_75P.AutoSize = true;
            this.CK_75P.Checked = true;
            this.CK_75P.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CK_75P.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.CK_75P.Location = new System.Drawing.Point(358, 10);
            this.CK_75P.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.CK_75P.Name = "CK_75P";
            this.CK_75P.Size = new System.Drawing.Size(51, 19);
            this.CK_75P.TabIndex = 1100;
            this.CK_75P.Text = "75th";
            this.CK_75P.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.CK_75P.UseVisualStyleBackColor = true;
            // 
            // P_StatsResult
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.Btn_Excel);
            this.Controls.Add(this.TabTablePanel);
            this.Controls.Add(this.fpSpread_StatsResult);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.Image_Title);
            this.Controls.Add(this.label_Title);
            this.Controls.Add(this.vSpread);
            this.Name = "P_StatsResult";
            this.Size = new System.Drawing.Size(1264, 702);
            this.Load += new System.EventHandler(this.P_StatsResult_Load);
            this.flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Image_Title)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_StatsResult)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_StatsResult_Sheet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vSpread)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vSpread_Sheet)).EndInit();
            this.TabTablePanel.ResumeLayout(false);
            this.TabTablePanel.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.flowLayoutPanel2.ResumeLayout(false);
            this.flowLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox Image_Title;
        private System.Windows.Forms.Label label_Title;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private DevExpress.XtraEditors.SimpleButton Btn_Home;
        private DevExpress.XtraEditors.SimpleButton Btn_List;
        private FarPoint.Win.Spread.FpSpread fpSpread_StatsResult;
        private FarPoint.Win.Spread.SheetView fpSpread_StatsResult_Sheet1;
        private FarPoint.Win.Spread.FpSpread vSpread;
        private FarPoint.Win.Spread.SheetView vSpread_Sheet;
        private System.Windows.Forms.TableLayoutPanel TabTablePanel;
        private System.Windows.Forms.CheckBox CK_Total;
        private System.Windows.Forms.CheckBox CK_Infants;
        private System.Windows.Forms.CheckBox CK_Elementary;
        private System.Windows.Forms.CheckBox CK_MiddleHigh;
        private System.Windows.Forms.CheckBox CK_Adult;
        private System.Windows.Forms.CheckBox CK_25P;
        private System.Windows.Forms.CheckBox CK_GEO;
        private System.Windows.Forms.CheckBox CK_STD;
        private System.Windows.Forms.CheckBox CK_AVG;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label_Search01;
        private System.Windows.Forms.CheckBox CK_95P;
        private System.Windows.Forms.CheckBox CK_50P;
        private DevExpress.XtraEditors.SimpleButton Btn_Excel;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private System.Windows.Forms.CheckBox CK_75P;
    }
}
