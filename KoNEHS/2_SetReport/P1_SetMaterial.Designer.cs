namespace KoNEHS
{
    partial class P1_SetMaterial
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(P1_SetMaterial));
            this.Panel_ListCount = new System.Windows.Forms.TableLayoutPanel();
            this.label_CountText02 = new System.Windows.Forms.Label();
            this.label_CountText01 = new System.Windows.Forms.Label();
            this.label_CountValue = new System.Windows.Forms.Label();
            this.fpSpread_MaterialList = new FarPoint.Win.Spread.FpSpread();
            this.fpSpread_MaterialList_Sheet1 = new FarPoint.Win.Spread.SheetView();
            this.Btn_Search = new DevExpress.XtraEditors.SimpleButton();
            this.Btn_RegHazard = new DevExpress.XtraEditors.SimpleButton();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.comboBox3 = new System.Windows.Forms.ComboBox();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.textBox_Search = new System.Windows.Forms.TextBox();
            this.comboBox4 = new System.Windows.Forms.ComboBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label_Search01 = new System.Windows.Forms.Label();
            this.label_Search04 = new System.Windows.Forms.Label();
            this.label_Search03 = new System.Windows.Forms.Label();
            this.label_Search02 = new System.Windows.Forms.Label();
            this.Panel_ListCount.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_MaterialList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_MaterialList_Sheet1)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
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
            this.Panel_ListCount.Location = new System.Drawing.Point(10, 110);
            this.Panel_ListCount.Margin = new System.Windows.Forms.Padding(0);
            this.Panel_ListCount.Name = "Panel_ListCount";
            this.Panel_ListCount.RowCount = 1;
            this.Panel_ListCount.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.Panel_ListCount.Size = new System.Drawing.Size(154, 20);
            this.Panel_ListCount.TabIndex = 1065;
            // 
            // label_CountText02
            // 
            this.label_CountText02.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label_CountText02.AutoSize = true;
            this.label_CountText02.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_CountText02.Location = new System.Drawing.Point(34, 2);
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
            this.label_CountText01.Location = new System.Drawing.Point(0, 2);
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
            this.label_CountValue.Location = new System.Drawing.Point(20, 2);
            this.label_CountValue.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label_CountValue.Name = "label_CountValue";
            this.label_CountValue.Size = new System.Drawing.Size(14, 15);
            this.label_CountValue.TabIndex = 1065;
            this.label_CountValue.Text = "0";
            this.label_CountValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // fpSpread_MaterialList
            // 
            this.fpSpread_MaterialList.AccessibleDescription = "";
            this.fpSpread_MaterialList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fpSpread_MaterialList.Location = new System.Drawing.Point(10, 135);
            this.fpSpread_MaterialList.Name = "fpSpread_MaterialList";
            this.fpSpread_MaterialList.Sheets.AddRange(new FarPoint.Win.Spread.SheetView[] {
            this.fpSpread_MaterialList_Sheet1});
            this.fpSpread_MaterialList.Size = new System.Drawing.Size(1044, 488);
            this.fpSpread_MaterialList.TabIndex = 1066;
            // 
            // fpSpread_MaterialList_Sheet1
            // 
            this.fpSpread_MaterialList_Sheet1.Reset();
            this.fpSpread_MaterialList_Sheet1.SheetName = "Sheet1";
            // Formulas and custom names must be loaded with R1C1 reference style
            this.fpSpread_MaterialList_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.R1C1;
            this.fpSpread_MaterialList_Sheet1.ColumnFooter.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_MaterialList_Sheet1.ColumnFooter.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_MaterialList_Sheet1.ColumnFooter.DefaultStyle.Locked = false;
            this.fpSpread_MaterialList_Sheet1.ColumnFooterSheetCornerStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_MaterialList_Sheet1.ColumnFooterSheetCornerStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_MaterialList_Sheet1.ColumnFooterSheetCornerStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.fpSpread_MaterialList_Sheet1.ColumnFooterSheetCornerStyle.Locked = false;
            this.fpSpread_MaterialList_Sheet1.ColumnFooterSheetCornerStyle.Parent = "CornerFooterDefaultEnhanced";
            this.fpSpread_MaterialList_Sheet1.ColumnFooterSheetCornerStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.fpSpread_MaterialList_Sheet1.ColumnHeader.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_MaterialList_Sheet1.ColumnHeader.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_MaterialList_Sheet1.ColumnHeader.DefaultStyle.Locked = false;
            this.fpSpread_MaterialList_Sheet1.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_MaterialList_Sheet1.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_MaterialList_Sheet1.DefaultStyle.Locked = false;
            this.fpSpread_MaterialList_Sheet1.FilterBar.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_MaterialList_Sheet1.FilterBar.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_MaterialList_Sheet1.FilterBar.DefaultStyle.Locked = false;
            this.fpSpread_MaterialList_Sheet1.FilterBarHeaderStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_MaterialList_Sheet1.FilterBarHeaderStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_MaterialList_Sheet1.FilterBarHeaderStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.fpSpread_MaterialList_Sheet1.FilterBarHeaderStyle.Locked = false;
            this.fpSpread_MaterialList_Sheet1.FilterBarHeaderStyle.Parent = "RowHeaderDefaultEnhanced";
            this.fpSpread_MaterialList_Sheet1.FilterBarHeaderStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.fpSpread_MaterialList_Sheet1.RowHeader.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_MaterialList_Sheet1.RowHeader.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_MaterialList_Sheet1.RowHeader.DefaultStyle.Locked = false;
            this.fpSpread_MaterialList_Sheet1.SheetCornerStyle.BackColor = System.Drawing.Color.Empty;
            this.fpSpread_MaterialList_Sheet1.SheetCornerStyle.ForeColor = System.Drawing.Color.Empty;
            this.fpSpread_MaterialList_Sheet1.SheetCornerStyle.Locked = false;
            this.fpSpread_MaterialList_Sheet1.SheetCornerStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.Center;
            this.fpSpread_MaterialList_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.A1;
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
            this.Btn_Search.Location = new System.Drawing.Point(969, 10);
            this.Btn_Search.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Btn_Search.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Btn_Search.Name = "Btn_Search";
            this.Btn_Search.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.Btn_Search.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Btn_Search.Size = new System.Drawing.Size(85, 83);
            this.Btn_Search.TabIndex = 1067;
            this.Btn_Search.Text = "검색";
            // 
            // Btn_RegHazard
            // 
            this.Btn_RegHazard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_RegHazard.Appearance.BackColor = System.Drawing.Color.White;
            this.Btn_RegHazard.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(232)))), ((int)(((byte)(234)))));
            this.Btn_RegHazard.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Btn_RegHazard.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.Btn_RegHazard.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_RegHazard.Appearance.Options.UseBackColor = true;
            this.Btn_RegHazard.Appearance.Options.UseFont = true;
            this.Btn_RegHazard.AppearanceHovered.BackColor = System.Drawing.Color.Gainsboro;
            this.Btn_RegHazard.AppearanceHovered.BackColor2 = System.Drawing.Color.Silver;
            this.Btn_RegHazard.AppearanceHovered.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_RegHazard.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_RegHazard.AppearanceHovered.Options.UseBackColor = true;
            this.Btn_RegHazard.AppearanceHovered.Options.UseFont = true;
            this.Btn_RegHazard.AppearancePressed.BackColor = System.Drawing.Color.White;
            this.Btn_RegHazard.AppearancePressed.BackColor2 = System.Drawing.Color.White;
            this.Btn_RegHazard.AppearancePressed.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_RegHazard.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.Btn_RegHazard.AppearancePressed.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_RegHazard.AppearancePressed.Options.UseBackColor = true;
            this.Btn_RegHazard.AppearancePressed.Options.UseFont = true;
            this.Btn_RegHazard.AppearancePressed.Options.UseForeColor = true;
            this.Btn_RegHazard.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.Btn_RegHazard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_RegHazard.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("Btn_RegHazard.ImageOptions.Image")));
            this.Btn_RegHazard.Location = new System.Drawing.Point(969, 103);
            this.Btn_RegHazard.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Btn_RegHazard.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Btn_RegHazard.Name = "Btn_RegHazard";
            this.Btn_RegHazard.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Btn_RegHazard.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Btn_RegHazard.Size = new System.Drawing.Size(85, 30);
            this.Btn_RegHazard.TabIndex = 1068;
            this.Btn_RegHazard.Text = "신규등록";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tableLayoutPanel1.ColumnCount = 6;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 13.34F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 13.33F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 13.33F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.Controls.Add(this.comboBox3, 5, 0);
            this.tableLayoutPanel1.Controls.Add(this.comboBox2, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.label1, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.comboBox1, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label_Search01, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.label_Search03, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label_Search02, 2, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(10, 10);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(956, 83);
            this.tableLayoutPanel1.TabIndex = 1069;
            // 
            // comboBox3
            // 
            this.comboBox3.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.comboBox3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox3.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.comboBox3.FormattingEnabled = true;
            this.comboBox3.Location = new System.Drawing.Point(772, 9);
            this.comboBox3.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.comboBox3.Name = "comboBox3";
            this.comboBox3.Size = new System.Drawing.Size(173, 23);
            this.comboBox3.TabIndex = 1068;
            // 
            // comboBox2
            // 
            this.comboBox2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox2.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new System.Drawing.Point(455, 9);
            this.comboBox2.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(169, 23);
            this.comboBox2.TabIndex = 1068;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.GhostWhite;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(635, 1);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 40);
            this.label1.TabIndex = 1069;
            this.label1.Text = "시료";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel1.SetColumnSpan(this.tableLayoutPanel2, 5);
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.Controls.Add(this.textBox_Search, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(128, 42);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(827, 40);
            this.tableLayoutPanel2.TabIndex = 1068;
            // 
            // textBox_Search
            // 
            this.textBox_Search.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.textBox_Search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Search.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.textBox_Search.Location = new System.Drawing.Point(10, 7);
            this.textBox_Search.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.textBox_Search.Name = "textBox_Search";
            this.textBox_Search.Size = new System.Drawing.Size(486, 25);
            this.textBox_Search.TabIndex = 3;
            // 
            // comboBox4
            // 
            this.comboBox4.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.comboBox4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox4.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.comboBox4.FormattingEnabled = true;
            this.comboBox4.Location = new System.Drawing.Point(781, 104);
            this.comboBox4.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.comboBox4.Name = "comboBox4";
            this.comboBox4.Size = new System.Drawing.Size(173, 23);
            this.comboBox4.TabIndex = 1067;
            this.comboBox4.Visible = false;
            // 
            // comboBox1
            // 
            this.comboBox1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(138, 9);
            this.comboBox1.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(169, 23);
            this.comboBox1.TabIndex = 1063;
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
            this.label_Search01.Size = new System.Drawing.Size(126, 40);
            this.label_Search01.TabIndex = 106;
            this.label_Search01.Text = "구분";
            this.label_Search01.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Search04
            // 
            this.label_Search04.AutoSize = true;
            this.label_Search04.BackColor = System.Drawing.Color.GhostWhite;
            this.label_Search04.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Search04.Location = new System.Drawing.Point(723, 110);
            this.label_Search04.Margin = new System.Windows.Forms.Padding(0);
            this.label_Search04.Name = "label_Search04";
            this.label_Search04.Size = new System.Drawing.Size(60, 17);
            this.label_Search04.TabIndex = 1064;
            this.label_Search04.Text = "사용여부";
            this.label_Search04.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label_Search04.Visible = false;
            // 
            // label_Search03
            // 
            this.label_Search03.AutoSize = true;
            this.label_Search03.BackColor = System.Drawing.Color.GhostWhite;
            this.label_Search03.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Search03.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Search03.Location = new System.Drawing.Point(1, 42);
            this.label_Search03.Margin = new System.Windows.Forms.Padding(0);
            this.label_Search03.Name = "label_Search03";
            this.label_Search03.Size = new System.Drawing.Size(126, 40);
            this.label_Search03.TabIndex = 1063;
            this.label_Search03.Text = "검색어";
            this.label_Search03.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Search02
            // 
            this.label_Search02.AutoSize = true;
            this.label_Search02.BackColor = System.Drawing.Color.GhostWhite;
            this.label_Search02.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Search02.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Search02.Location = new System.Drawing.Point(318, 1);
            this.label_Search02.Margin = new System.Windows.Forms.Padding(0);
            this.label_Search02.Name = "label_Search02";
            this.label_Search02.Size = new System.Drawing.Size(126, 40);
            this.label_Search02.TabIndex = 1065;
            this.label_Search02.Text = "분류";
            this.label_Search02.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // P1_SetMaterial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.Btn_RegHazard);
            this.Controls.Add(this.Btn_Search);
            this.Controls.Add(this.fpSpread_MaterialList);
            this.Controls.Add(this.comboBox4);
            this.Controls.Add(this.Panel_ListCount);
            this.Controls.Add(this.label_Search04);
            this.Name = "P1_SetMaterial";
            this.Size = new System.Drawing.Size(1064, 662);
            this.Load += new System.EventHandler(this.P1_SetMaterial_Load);
            this.Panel_ListCount.ResumeLayout(false);
            this.Panel_ListCount.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_MaterialList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_MaterialList_Sheet1)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TableLayoutPanel Panel_ListCount;
        private System.Windows.Forms.Label label_CountText02;
        private System.Windows.Forms.Label label_CountText01;
        private System.Windows.Forms.Label label_CountValue;
        private FarPoint.Win.Spread.FpSpread fpSpread_MaterialList;
        private FarPoint.Win.Spread.SheetView fpSpread_MaterialList_Sheet1;
        private DevExpress.XtraEditors.SimpleButton Btn_Search;
        private DevExpress.XtraEditors.SimpleButton Btn_RegHazard;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.ComboBox comboBox3;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TextBox textBox_Search;
        private System.Windows.Forms.ComboBox comboBox4;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label_Search01;
        private System.Windows.Forms.Label label_Search03;
        private System.Windows.Forms.Label label_Search02;
        private System.Windows.Forms.Label label_Search04;
    }
}
