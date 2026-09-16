namespace KoNEHS
{
    partial class P1_ResultList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(P1_ResultList));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.dateTimePicker_End = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker_Start = new System.Windows.Forms.DateTimePicker();
            this.textBox_Source = new System.Windows.Forms.TextBox();
            this.label_Search01 = new System.Windows.Forms.Label();
            this.label_Search04 = new System.Windows.Forms.Label();
            this.textBox_Name = new System.Windows.Forms.TextBox();
            this.label_Search02 = new System.Windows.Forms.Label();
            this.textBox_RegNo = new System.Windows.Forms.TextBox();
            this.label_Search03 = new System.Windows.Forms.Label();
            this.Btn_Search = new DevExpress.XtraEditors.SimpleButton();
            this.Panel_ListCount = new System.Windows.Forms.TableLayoutPanel();
            this.label_CountText02 = new System.Windows.Forms.Label();
            this.label_CountText01 = new System.Windows.Forms.Label();
            this.label_CountValue = new System.Windows.Forms.Label();
            this.fpSpread_InvestList = new FarPoint.Win.Spread.FpSpread();
            this.fpSpread_InvestList_Sheet1 = new FarPoint.Win.Spread.SheetView();
            this.Btn_SaveAllPDF = new DevExpress.XtraEditors.SimpleButton();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.Total_Page = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.Current_Page = new System.Windows.Forms.Label();
            this.Btn_RightPage = new DevExpress.XtraEditors.SimpleButton();
            this.Btn_LeftPage = new DevExpress.XtraEditors.SimpleButton();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.Panel_ListCount.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_InvestList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_InvestList_Sheet1)).BeginInit();
            this.tableLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.textBox_Source, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label_Search01, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.label_Search04, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.textBox_Name, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label_Search02, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.textBox_RegNo, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.label_Search03, 0, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(10, 12);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(956, 97);
            this.tableLayoutPanel1.TabIndex = 1062;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.dateTimePicker_End, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.dateTimePicker_Start, 0, 0);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(573, 49);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 47F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(382, 47);
            this.tableLayoutPanel2.TabIndex = 1148;
            // 
            // dateTimePicker_End
            // 
            this.dateTimePicker_End.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dateTimePicker_End.CalendarFont = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.dateTimePicker_End.CustomFormat = "yyyy-MM-dd";
            this.dateTimePicker_End.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.dateTimePicker_End.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker_End.Location = new System.Drawing.Point(196, 11);
            this.dateTimePicker_End.Margin = new System.Windows.Forms.Padding(5, 0, 10, 0);
            this.dateTimePicker_End.MaxDate = new System.DateTime(2100, 12, 31, 0, 0, 0, 0);
            this.dateTimePicker_End.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            this.dateTimePicker_End.Name = "dateTimePicker_End";
            this.dateTimePicker_End.Size = new System.Drawing.Size(176, 25);
            this.dateTimePicker_End.TabIndex = 1147;
            this.dateTimePicker_End.Value = new System.DateTime(2020, 1, 1, 0, 0, 0, 0);
            // 
            // dateTimePicker_Start
            // 
            this.dateTimePicker_Start.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dateTimePicker_Start.CalendarFont = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.dateTimePicker_Start.CustomFormat = "yyyy-MM-dd";
            this.dateTimePicker_Start.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.dateTimePicker_Start.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker_Start.Location = new System.Drawing.Point(10, 11);
            this.dateTimePicker_Start.Margin = new System.Windows.Forms.Padding(10, 0, 5, 0);
            this.dateTimePicker_Start.MaxDate = new System.DateTime(2100, 12, 31, 0, 0, 0, 0);
            this.dateTimePicker_Start.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            this.dateTimePicker_Start.Name = "dateTimePicker_Start";
            this.dateTimePicker_Start.Size = new System.Drawing.Size(176, 25);
            this.dateTimePicker_Start.TabIndex = 1146;
            this.dateTimePicker_Start.Value = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
            // 
            // textBox_Source
            // 
            this.textBox_Source.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.textBox_Source.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Source.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.textBox_Source.Location = new System.Drawing.Point(154, 12);
            this.textBox_Source.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.textBox_Source.Name = "textBox_Source";
            this.textBox_Source.Size = new System.Drawing.Size(265, 25);
            this.textBox_Source.TabIndex = 3;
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
            this.label_Search01.Size = new System.Drawing.Size(142, 47);
            this.label_Search01.TabIndex = 106;
            this.label_Search01.Text = "파일명";
            this.label_Search01.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Search04
            // 
            this.label_Search04.AutoSize = true;
            this.label_Search04.BackColor = System.Drawing.Color.GhostWhite;
            this.label_Search04.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Search04.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Search04.Location = new System.Drawing.Point(430, 49);
            this.label_Search04.Margin = new System.Windows.Forms.Padding(0);
            this.label_Search04.Name = "label_Search04";
            this.label_Search04.Size = new System.Drawing.Size(142, 47);
            this.label_Search04.TabIndex = 1064;
            this.label_Search04.Text = "조사일자";
            this.label_Search04.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox_Name
            // 
            this.textBox_Name.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.textBox_Name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Name.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.textBox_Name.Location = new System.Drawing.Point(154, 60);
            this.textBox_Name.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.textBox_Name.Name = "textBox_Name";
            this.textBox_Name.Size = new System.Drawing.Size(265, 25);
            this.textBox_Name.TabIndex = 1064;
            // 
            // label_Search02
            // 
            this.label_Search02.AutoSize = true;
            this.label_Search02.BackColor = System.Drawing.Color.GhostWhite;
            this.label_Search02.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Search02.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Search02.Location = new System.Drawing.Point(430, 1);
            this.label_Search02.Margin = new System.Windows.Forms.Padding(0);
            this.label_Search02.Name = "label_Search02";
            this.label_Search02.Size = new System.Drawing.Size(142, 47);
            this.label_Search02.TabIndex = 1065;
            this.label_Search02.Text = "등록번호";
            this.label_Search02.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox_RegNo
            // 
            this.textBox_RegNo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.textBox_RegNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_RegNo.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.textBox_RegNo.Location = new System.Drawing.Point(583, 12);
            this.textBox_RegNo.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.textBox_RegNo.Name = "textBox_RegNo";
            this.textBox_RegNo.Size = new System.Drawing.Size(362, 25);
            this.textBox_RegNo.TabIndex = 1063;
            // 
            // label_Search03
            // 
            this.label_Search03.AutoSize = true;
            this.label_Search03.BackColor = System.Drawing.Color.GhostWhite;
            this.label_Search03.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Search03.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Search03.Location = new System.Drawing.Point(1, 49);
            this.label_Search03.Margin = new System.Windows.Forms.Padding(0);
            this.label_Search03.Name = "label_Search03";
            this.label_Search03.Size = new System.Drawing.Size(142, 47);
            this.label_Search03.TabIndex = 1063;
            this.label_Search03.Text = "성명";
            this.label_Search03.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Btn_Search
            // 
            this.Btn_Search.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_Search.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(112)))), ((int)(((byte)(129)))));
            this.Btn_Search.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(86)))), ((int)(((byte)(100)))));
            this.Btn_Search.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Btn_Search.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.Btn_Search.Appearance.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.Btn_Search.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Search.Appearance.Options.UseBackColor = true;
            this.Btn_Search.Appearance.Options.UseFont = true;
            this.Btn_Search.Appearance.Options.UseForeColor = true;
            this.Btn_Search.AppearanceHovered.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(86)))), ((int)(((byte)(100)))));
            this.Btn_Search.AppearanceHovered.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(61)))), ((int)(((byte)(71)))));
            this.Btn_Search.AppearanceHovered.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_Search.AppearanceHovered.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.Btn_Search.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Search.AppearanceHovered.Options.UseBackColor = true;
            this.Btn_Search.AppearanceHovered.Options.UseFont = true;
            this.Btn_Search.AppearanceHovered.Options.UseForeColor = true;
            this.Btn_Search.AppearancePressed.BorderColor = System.Drawing.Color.Gray;
            this.Btn_Search.AppearancePressed.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_Search.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.Btn_Search.AppearancePressed.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Search.AppearancePressed.Options.UseBorderColor = true;
            this.Btn_Search.AppearancePressed.Options.UseFont = true;
            this.Btn_Search.AppearancePressed.Options.UseForeColor = true;
            this.Btn_Search.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.Btn_Search.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_Search.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("Btn_Search.ImageOptions.Image")));
            this.Btn_Search.Location = new System.Drawing.Point(969, 12);
            this.Btn_Search.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Btn_Search.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Btn_Search.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Btn_Search.Name = "Btn_Search";
            this.Btn_Search.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.Btn_Search.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Btn_Search.Size = new System.Drawing.Size(85, 97);
            this.Btn_Search.TabIndex = 1063;
            this.Btn_Search.Text = "검색";
            // 
            // Panel_ListCount
            // 
            this.Panel_ListCount.AutoSize = true;
            this.Panel_ListCount.ColumnCount = 3;
            this.Panel_ListCount.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 15F));
            this.Panel_ListCount.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.Panel_ListCount.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.Panel_ListCount.Controls.Add(this.label_CountText02, 2, 0);
            this.Panel_ListCount.Controls.Add(this.label_CountText01, 0, 0);
            this.Panel_ListCount.Controls.Add(this.label_CountValue, 1, 0);
            this.Panel_ListCount.Location = new System.Drawing.Point(10, 128);
            this.Panel_ListCount.Margin = new System.Windows.Forms.Padding(0);
            this.Panel_ListCount.Name = "Panel_ListCount";
            this.Panel_ListCount.RowCount = 1;
            this.Panel_ListCount.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.Panel_ListCount.Size = new System.Drawing.Size(154, 23);
            this.Panel_ListCount.TabIndex = 1064;
            // 
            // label_CountText02
            // 
            this.label_CountText02.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label_CountText02.AutoSize = true;
            this.label_CountText02.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_CountText02.Location = new System.Drawing.Point(34, 4);
            this.label_CountText02.Margin = new System.Windows.Forms.Padding(0);
            this.label_CountText02.Name = "label_CountText02";
            this.label_CountText02.Size = new System.Drawing.Size(119, 15);
            this.label_CountText02.TabIndex = 1066;
            this.label_CountText02.Text = "건이 검색되었습니다";
            // 
            // label_CountText01
            // 
            this.label_CountText01.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label_CountText01.AutoSize = true;
            this.label_CountText01.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_CountText01.Location = new System.Drawing.Point(0, 4);
            this.label_CountText01.Margin = new System.Windows.Forms.Padding(0);
            this.label_CountText01.Name = "label_CountText01";
            this.label_CountText01.Size = new System.Drawing.Size(15, 15);
            this.label_CountText01.TabIndex = 1064;
            this.label_CountText01.Text = "총";
            // 
            // label_CountValue
            // 
            this.label_CountValue.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label_CountValue.AutoSize = true;
            this.label_CountValue.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_CountValue.ForeColor = System.Drawing.Color.SteelBlue;
            this.label_CountValue.Location = new System.Drawing.Point(20, 4);
            this.label_CountValue.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label_CountValue.Name = "label_CountValue";
            this.label_CountValue.Size = new System.Drawing.Size(14, 15);
            this.label_CountValue.TabIndex = 1065;
            this.label_CountValue.Text = "0";
            this.label_CountValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // fpSpread_InvestList
            // 
            this.fpSpread_InvestList.AccessibleDescription = "";
            this.fpSpread_InvestList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fpSpread_InvestList.Location = new System.Drawing.Point(10, 158);
            this.fpSpread_InvestList.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.fpSpread_InvestList.Name = "fpSpread_InvestList";
            this.fpSpread_InvestList.Sheets.AddRange(new FarPoint.Win.Spread.SheetView[] {
            this.fpSpread_InvestList_Sheet1});
            this.fpSpread_InvestList.Size = new System.Drawing.Size(1044, 569);
            this.fpSpread_InvestList.TabIndex = 1065;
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
            // Btn_SaveAllPDF
            // 
            this.Btn_SaveAllPDF.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_SaveAllPDF.Appearance.BackColor = System.Drawing.Color.White;
            this.Btn_SaveAllPDF.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(232)))), ((int)(((byte)(234)))));
            this.Btn_SaveAllPDF.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Btn_SaveAllPDF.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.Btn_SaveAllPDF.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_SaveAllPDF.Appearance.Options.UseBackColor = true;
            this.Btn_SaveAllPDF.Appearance.Options.UseFont = true;
            this.Btn_SaveAllPDF.AppearanceHovered.BackColor = System.Drawing.Color.Gainsboro;
            this.Btn_SaveAllPDF.AppearanceHovered.BackColor2 = System.Drawing.Color.Silver;
            this.Btn_SaveAllPDF.AppearanceHovered.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_SaveAllPDF.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_SaveAllPDF.AppearanceHovered.Options.UseBackColor = true;
            this.Btn_SaveAllPDF.AppearanceHovered.Options.UseFont = true;
            this.Btn_SaveAllPDF.AppearancePressed.BackColor = System.Drawing.Color.White;
            this.Btn_SaveAllPDF.AppearancePressed.BackColor2 = System.Drawing.Color.White;
            this.Btn_SaveAllPDF.AppearancePressed.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_SaveAllPDF.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.Btn_SaveAllPDF.AppearancePressed.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_SaveAllPDF.AppearancePressed.Options.UseBackColor = true;
            this.Btn_SaveAllPDF.AppearancePressed.Options.UseFont = true;
            this.Btn_SaveAllPDF.AppearancePressed.Options.UseForeColor = true;
            this.Btn_SaveAllPDF.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.Btn_SaveAllPDF.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_SaveAllPDF.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("Btn_SaveAllPDF.ImageOptions.Image")));
            this.Btn_SaveAllPDF.Location = new System.Drawing.Point(939, 120);
            this.Btn_SaveAllPDF.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Btn_SaveAllPDF.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Btn_SaveAllPDF.Margin = new System.Windows.Forms.Padding(0);
            this.Btn_SaveAllPDF.Name = "Btn_SaveAllPDF";
            this.Btn_SaveAllPDF.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Btn_SaveAllPDF.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Btn_SaveAllPDF.Size = new System.Drawing.Size(115, 35);
            this.Btn_SaveAllPDF.TabIndex = 1145;
            this.Btn_SaveAllPDF.Text = "PDF 일괄저장";
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.tableLayoutPanel3.ColumnCount = 5;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayoutPanel3.Controls.Add(this.Total_Page, 3, 0);
            this.tableLayoutPanel3.Controls.Add(this.label2, 2, 0);
            this.tableLayoutPanel3.Controls.Add(this.Current_Page, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.Btn_RightPage, 4, 0);
            this.tableLayoutPanel3.Controls.Add(this.Btn_LeftPage, 0, 0);
            this.tableLayoutPanel3.Location = new System.Drawing.Point(437, 730);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(190, 37);
            this.tableLayoutPanel3.TabIndex = 1149;
            // 
            // Total_Page
            // 
            this.Total_Page.AutoSize = true;
            this.Total_Page.BackColor = System.Drawing.Color.GhostWhite;
            this.Total_Page.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Total_Page.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Total_Page.Location = new System.Drawing.Point(105, 0);
            this.Total_Page.Margin = new System.Windows.Forms.Padding(0);
            this.Total_Page.Name = "Total_Page";
            this.Total_Page.Size = new System.Drawing.Size(40, 37);
            this.Total_Page.TabIndex = 1151;
            this.Total_Page.Text = "0";
            this.Total_Page.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.GhostWhite;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.Location = new System.Drawing.Point(85, 0);
            this.label2.Margin = new System.Windows.Forms.Padding(0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(20, 37);
            this.label2.TabIndex = 1151;
            this.label2.Text = "/";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Current_Page
            // 
            this.Current_Page.AutoSize = true;
            this.Current_Page.BackColor = System.Drawing.Color.GhostWhite;
            this.Current_Page.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Current_Page.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Current_Page.Location = new System.Drawing.Point(45, 0);
            this.Current_Page.Margin = new System.Windows.Forms.Padding(0);
            this.Current_Page.Name = "Current_Page";
            this.Current_Page.Size = new System.Drawing.Size(40, 37);
            this.Current_Page.TabIndex = 1150;
            this.Current_Page.Text = "0";
            this.Current_Page.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Btn_RightPage
            // 
            this.Btn_RightPage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_RightPage.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(112)))), ((int)(((byte)(129)))));
            this.Btn_RightPage.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(86)))), ((int)(((byte)(100)))));
            this.Btn_RightPage.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Btn_RightPage.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.Btn_RightPage.Appearance.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.Btn_RightPage.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_RightPage.Appearance.Options.UseBackColor = true;
            this.Btn_RightPage.Appearance.Options.UseFont = true;
            this.Btn_RightPage.Appearance.Options.UseForeColor = true;
            this.Btn_RightPage.AppearanceHovered.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(86)))), ((int)(((byte)(100)))));
            this.Btn_RightPage.AppearanceHovered.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(61)))), ((int)(((byte)(71)))));
            this.Btn_RightPage.AppearanceHovered.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_RightPage.AppearanceHovered.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.Btn_RightPage.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_RightPage.AppearanceHovered.Options.UseBackColor = true;
            this.Btn_RightPage.AppearanceHovered.Options.UseFont = true;
            this.Btn_RightPage.AppearanceHovered.Options.UseForeColor = true;
            this.Btn_RightPage.AppearancePressed.BorderColor = System.Drawing.Color.Gray;
            this.Btn_RightPage.AppearancePressed.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_RightPage.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.Btn_RightPage.AppearancePressed.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_RightPage.AppearancePressed.Options.UseBorderColor = true;
            this.Btn_RightPage.AppearancePressed.Options.UseFont = true;
            this.Btn_RightPage.AppearancePressed.Options.UseForeColor = true;
            this.Btn_RightPage.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.Btn_RightPage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_RightPage.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("Btn_RightPage.ImageOptions.Image")));
            this.Btn_RightPage.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
            this.Btn_RightPage.Location = new System.Drawing.Point(148, 4);
            this.Btn_RightPage.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Btn_RightPage.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Btn_RightPage.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Btn_RightPage.Name = "Btn_RightPage";
            this.Btn_RightPage.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.Btn_RightPage.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Btn_RightPage.Size = new System.Drawing.Size(39, 29);
            this.Btn_RightPage.TabIndex = 1151;
            this.Btn_RightPage.Click += new System.EventHandler(this.Btn_RightPage_Click);
            // 
            // Btn_LeftPage
            // 
            this.Btn_LeftPage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_LeftPage.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(112)))), ((int)(((byte)(129)))));
            this.Btn_LeftPage.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(86)))), ((int)(((byte)(100)))));
            this.Btn_LeftPage.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Btn_LeftPage.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.Btn_LeftPage.Appearance.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.Btn_LeftPage.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_LeftPage.Appearance.Options.UseBackColor = true;
            this.Btn_LeftPage.Appearance.Options.UseFont = true;
            this.Btn_LeftPage.Appearance.Options.UseForeColor = true;
            this.Btn_LeftPage.AppearanceHovered.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(86)))), ((int)(((byte)(100)))));
            this.Btn_LeftPage.AppearanceHovered.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(61)))), ((int)(((byte)(71)))));
            this.Btn_LeftPage.AppearanceHovered.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_LeftPage.AppearanceHovered.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.Btn_LeftPage.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_LeftPage.AppearanceHovered.Options.UseBackColor = true;
            this.Btn_LeftPage.AppearanceHovered.Options.UseFont = true;
            this.Btn_LeftPage.AppearanceHovered.Options.UseForeColor = true;
            this.Btn_LeftPage.AppearancePressed.BorderColor = System.Drawing.Color.Gray;
            this.Btn_LeftPage.AppearancePressed.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_LeftPage.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.Btn_LeftPage.AppearancePressed.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_LeftPage.AppearancePressed.Options.UseBorderColor = true;
            this.Btn_LeftPage.AppearancePressed.Options.UseFont = true;
            this.Btn_LeftPage.AppearancePressed.Options.UseForeColor = true;
            this.Btn_LeftPage.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.Btn_LeftPage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_LeftPage.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("Btn_LeftPage.ImageOptions.Image")));
            this.Btn_LeftPage.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
            this.Btn_LeftPage.Location = new System.Drawing.Point(3, 4);
            this.Btn_LeftPage.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Btn_LeftPage.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Btn_LeftPage.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Btn_LeftPage.Name = "Btn_LeftPage";
            this.Btn_LeftPage.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.Btn_LeftPage.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Btn_LeftPage.Size = new System.Drawing.Size(39, 29);
            this.Btn_LeftPage.TabIndex = 1150;
            this.Btn_LeftPage.Click += new System.EventHandler(this.Btn_LeftPage_Click);
            // 
            // P1_ResultList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel3);
            this.Controls.Add(this.Btn_SaveAllPDF);
            this.Controls.Add(this.fpSpread_InvestList);
            this.Controls.Add(this.Panel_ListCount);
            this.Controls.Add(this.Btn_Search);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "P1_ResultList";
            this.Size = new System.Drawing.Size(1064, 772);
            this.Load += new System.EventHandler(this.P1_ResultList_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.Panel_ListCount.ResumeLayout(false);
            this.Panel_ListCount.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_InvestList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_InvestList_Sheet1)).EndInit();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TextBox textBox_RegNo;
        private System.Windows.Forms.TextBox textBox_Source;
        private System.Windows.Forms.TextBox textBox_Name;
        private System.Windows.Forms.Label label_Search01;
        private System.Windows.Forms.Label label_Search03;
        private System.Windows.Forms.Label label_Search02;
        private System.Windows.Forms.Label label_Search04;
        private DevExpress.XtraEditors.SimpleButton Btn_Search;
        private System.Windows.Forms.TableLayoutPanel Panel_ListCount;
        private System.Windows.Forms.Label label_CountText02;
        private System.Windows.Forms.Label label_CountText01;
        private System.Windows.Forms.Label label_CountValue;
        private FarPoint.Win.Spread.FpSpread fpSpread_InvestList;
        private FarPoint.Win.Spread.SheetView fpSpread_InvestList_Sheet1;
        private DevExpress.XtraEditors.SimpleButton Btn_SaveAllPDF;
        private System.Windows.Forms.DateTimePicker dateTimePicker_Start;
        private System.Windows.Forms.DateTimePicker dateTimePicker_End;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Label Total_Page;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label Current_Page;
        private DevExpress.XtraEditors.SimpleButton Btn_RightPage;
        private DevExpress.XtraEditors.SimpleButton Btn_LeftPage;
    }
}
