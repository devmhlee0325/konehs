namespace KoNEHS
{
    partial class P1_SourceUpload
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(P1_SourceUpload));
            this.Btn_LoadFile = new DevExpress.XtraEditors.SimpleButton();
            this.fpSpread_SourceList = new FarPoint.Win.Spread.FpSpread();
            this.fpSpread_SourceList_Sheet1 = new FarPoint.Win.Spread.SheetView();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.comboBox_SG = new System.Windows.Forms.ComboBox();
            this.textBox_UserName = new System.Windows.Forms.TextBox();
            this.label_UserName = new System.Windows.Forms.Label();
            this.label_FileName = new System.Windows.Forms.Label();
            this.Btn_Search = new DevExpress.XtraEditors.SimpleButton();
            this.Panel_ListCount = new System.Windows.Forms.TableLayoutPanel();
            this.label_CountText02 = new System.Windows.Forms.Label();
            this.label_CountText01 = new System.Windows.Forms.Label();
            this.label_CountValue = new System.Windows.Forms.Label();
            this.Btn_Stage = new DevExpress.XtraEditors.SimpleButton();
            this.Btn_Form = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_SourceList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_SourceList_Sheet1)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.Panel_ListCount.SuspendLayout();
            this.SuspendLayout();
            // 
            // Btn_LoadFile
            // 
            this.Btn_LoadFile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_LoadFile.Appearance.BackColor = System.Drawing.Color.White;
            this.Btn_LoadFile.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(232)))), ((int)(((byte)(234)))));
            this.Btn_LoadFile.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Btn_LoadFile.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.Btn_LoadFile.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_LoadFile.Appearance.Options.UseBackColor = true;
            this.Btn_LoadFile.Appearance.Options.UseFont = true;
            this.Btn_LoadFile.AppearanceHovered.BackColor = System.Drawing.Color.Gainsboro;
            this.Btn_LoadFile.AppearanceHovered.BackColor2 = System.Drawing.Color.Silver;
            this.Btn_LoadFile.AppearanceHovered.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_LoadFile.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_LoadFile.AppearanceHovered.Options.UseBackColor = true;
            this.Btn_LoadFile.AppearanceHovered.Options.UseFont = true;
            this.Btn_LoadFile.AppearancePressed.BackColor = System.Drawing.Color.White;
            this.Btn_LoadFile.AppearancePressed.BackColor2 = System.Drawing.Color.White;
            this.Btn_LoadFile.AppearancePressed.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_LoadFile.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.Btn_LoadFile.AppearancePressed.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_LoadFile.AppearancePressed.Options.UseBackColor = true;
            this.Btn_LoadFile.AppearancePressed.Options.UseFont = true;
            this.Btn_LoadFile.AppearancePressed.Options.UseForeColor = true;
            this.Btn_LoadFile.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.Btn_LoadFile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_LoadFile.Image = ((System.Drawing.Image)(resources.GetObject("Btn_LoadFile.Image")));
            this.Btn_LoadFile.Location = new System.Drawing.Point(939, 73);
            this.Btn_LoadFile.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Btn_LoadFile.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Btn_LoadFile.Name = "Btn_LoadFile";
            this.Btn_LoadFile.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Btn_LoadFile.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Btn_LoadFile.Size = new System.Drawing.Size(115, 30);
            this.Btn_LoadFile.TabIndex = 1058;
            this.Btn_LoadFile.Text = "파일불러오기";
            // 
            // fpSpread_SourceList
            // 
            this.fpSpread_SourceList.AccessibleDescription = "";
            this.fpSpread_SourceList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fpSpread_SourceList.Location = new System.Drawing.Point(10, 105);
            this.fpSpread_SourceList.Name = "fpSpread_SourceList";
            this.fpSpread_SourceList.Sheets.AddRange(new FarPoint.Win.Spread.SheetView[] {
            this.fpSpread_SourceList_Sheet1});
            this.fpSpread_SourceList.Size = new System.Drawing.Size(1044, 518);
            this.fpSpread_SourceList.TabIndex = 1059;
            // 
            // fpSpread_SourceList_Sheet1
            // 
            this.fpSpread_SourceList_Sheet1.Reset();
            this.fpSpread_SourceList_Sheet1.SheetName = "Sheet1";
            // Formulas and custom names must be loaded with R1C1 reference style
            this.fpSpread_SourceList_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.R1C1;
            this.fpSpread_SourceList_Sheet1.ColumnFooterSheetCornerStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.fpSpread_SourceList_Sheet1.ColumnFooterSheetCornerStyle.NoteIndicatorColor = System.Drawing.Color.Red;
            this.fpSpread_SourceList_Sheet1.ColumnFooterSheetCornerStyle.Parent = "CornerFooterDefaultEnhanced";
            this.fpSpread_SourceList_Sheet1.ColumnFooterSheetCornerStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.fpSpread_SourceList_Sheet1.FilterBarHeaderStyle.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.General;
            this.fpSpread_SourceList_Sheet1.FilterBarHeaderStyle.NoteIndicatorColor = System.Drawing.Color.Red;
            this.fpSpread_SourceList_Sheet1.FilterBarHeaderStyle.Parent = "RowHeaderDefaultEnhanced";
            this.fpSpread_SourceList_Sheet1.FilterBarHeaderStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.General;
            this.fpSpread_SourceList_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.A1;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tableLayoutPanel1.Controls.Add(this.comboBox_SG, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.textBox_UserName, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.label_UserName, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.label_FileName, 0, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(10, 10);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(956, 47);
            this.tableLayoutPanel1.TabIndex = 1060;
            // 
            // comboBox_SG
            // 
            this.comboBox_SG.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.comboBox_SG.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_SG.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.comboBox_SG.FormattingEnabled = true;
            this.comboBox_SG.Location = new System.Drawing.Point(154, 12);
            this.comboBox_SG.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.comboBox_SG.Name = "comboBox_SG";
            this.comboBox_SG.Size = new System.Drawing.Size(200, 23);
            this.comboBox_SG.TabIndex = 1065;
            // 
            // textBox_UserName
            // 
            this.textBox_UserName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.textBox_UserName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_UserName.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.textBox_UserName.Location = new System.Drawing.Point(635, 11);
            this.textBox_UserName.Margin = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.textBox_UserName.Name = "textBox_UserName";
            this.textBox_UserName.Size = new System.Drawing.Size(250, 25);
            this.textBox_UserName.TabIndex = 1061;
            // 
            // label_UserName
            // 
            this.label_UserName.AutoSize = true;
            this.label_UserName.BackColor = System.Drawing.Color.GhostWhite;
            this.label_UserName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_UserName.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_UserName.Location = new System.Drawing.Point(477, 1);
            this.label_UserName.Margin = new System.Windows.Forms.Padding(0);
            this.label_UserName.Name = "label_UserName";
            this.label_UserName.Size = new System.Drawing.Size(142, 45);
            this.label_UserName.TabIndex = 105;
            this.label_UserName.Text = "등록자";
            this.label_UserName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_FileName
            // 
            this.label_FileName.AutoSize = true;
            this.label_FileName.BackColor = System.Drawing.Color.GhostWhite;
            this.label_FileName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_FileName.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_FileName.Location = new System.Drawing.Point(1, 1);
            this.label_FileName.Margin = new System.Windows.Forms.Padding(0);
            this.label_FileName.Name = "label_FileName";
            this.label_FileName.Size = new System.Drawing.Size(142, 45);
            this.label_FileName.TabIndex = 106;
            this.label_FileName.Text = "조사 기수";
            this.label_FileName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.Btn_Search.Image = ((System.Drawing.Image)(resources.GetObject("Btn_Search.Image")));
            this.Btn_Search.Location = new System.Drawing.Point(969, 10);
            this.Btn_Search.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Btn_Search.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Btn_Search.Name = "Btn_Search";
            this.Btn_Search.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.Btn_Search.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Btn_Search.Size = new System.Drawing.Size(85, 47);
            this.Btn_Search.TabIndex = 1061;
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
            this.Panel_ListCount.Location = new System.Drawing.Point(10, 80);
            this.Panel_ListCount.Margin = new System.Windows.Forms.Padding(0);
            this.Panel_ListCount.Name = "Panel_ListCount";
            this.Panel_ListCount.RowCount = 1;
            this.Panel_ListCount.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.Panel_ListCount.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.Panel_ListCount.Size = new System.Drawing.Size(154, 20);
            this.Panel_ListCount.TabIndex = 1064;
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
            // Btn_Stage
            // 
            this.Btn_Stage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_Stage.Appearance.BackColor = System.Drawing.Color.White;
            this.Btn_Stage.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(232)))), ((int)(((byte)(234)))));
            this.Btn_Stage.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Btn_Stage.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.Btn_Stage.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Stage.Appearance.Options.UseBackColor = true;
            this.Btn_Stage.Appearance.Options.UseFont = true;
            this.Btn_Stage.AppearanceHovered.BackColor = System.Drawing.Color.Gainsboro;
            this.Btn_Stage.AppearanceHovered.BackColor2 = System.Drawing.Color.Silver;
            this.Btn_Stage.AppearanceHovered.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_Stage.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Stage.AppearanceHovered.Options.UseBackColor = true;
            this.Btn_Stage.AppearanceHovered.Options.UseFont = true;
            this.Btn_Stage.AppearancePressed.BackColor = System.Drawing.Color.White;
            this.Btn_Stage.AppearancePressed.BackColor2 = System.Drawing.Color.White;
            this.Btn_Stage.AppearancePressed.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_Stage.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.Btn_Stage.AppearancePressed.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Stage.AppearancePressed.Options.UseBackColor = true;
            this.Btn_Stage.AppearancePressed.Options.UseFont = true;
            this.Btn_Stage.AppearancePressed.Options.UseForeColor = true;
            this.Btn_Stage.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.Btn_Stage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_Stage.Image = ((System.Drawing.Image)(resources.GetObject("Btn_Stage.Image")));
            this.Btn_Stage.Location = new System.Drawing.Point(729, 73);
            this.Btn_Stage.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Btn_Stage.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Btn_Stage.Name = "Btn_Stage";
            this.Btn_Stage.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Btn_Stage.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Btn_Stage.Size = new System.Drawing.Size(85, 30);
            this.Btn_Stage.TabIndex = 1148;
            this.Btn_Stage.Text = "기수설정";
            // 
            // Btn_Form
            // 
            this.Btn_Form.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_Form.Appearance.BackColor = System.Drawing.Color.White;
            this.Btn_Form.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(232)))), ((int)(((byte)(234)))));
            this.Btn_Form.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Btn_Form.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.Btn_Form.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Form.Appearance.Options.UseBackColor = true;
            this.Btn_Form.Appearance.Options.UseFont = true;
            this.Btn_Form.AppearanceHovered.BackColor = System.Drawing.Color.Gainsboro;
            this.Btn_Form.AppearanceHovered.BackColor2 = System.Drawing.Color.Silver;
            this.Btn_Form.AppearanceHovered.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_Form.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Form.AppearanceHovered.Options.UseBackColor = true;
            this.Btn_Form.AppearanceHovered.Options.UseFont = true;
            this.Btn_Form.AppearancePressed.BackColor = System.Drawing.Color.White;
            this.Btn_Form.AppearancePressed.BackColor2 = System.Drawing.Color.White;
            this.Btn_Form.AppearancePressed.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_Form.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.Btn_Form.AppearancePressed.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Form.AppearancePressed.Options.UseBackColor = true;
            this.Btn_Form.AppearancePressed.Options.UseFont = true;
            this.Btn_Form.AppearancePressed.Options.UseForeColor = true;
            this.Btn_Form.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.Btn_Form.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_Form.Image = ((System.Drawing.Image)(resources.GetObject("Btn_Form.Image")));
            this.Btn_Form.Location = new System.Drawing.Point(819, 73);
            this.Btn_Form.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Btn_Form.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Btn_Form.Name = "Btn_Form";
            this.Btn_Form.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Btn_Form.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Btn_Form.Size = new System.Drawing.Size(115, 30);
            this.Btn_Form.TabIndex = 1149;
            this.Btn_Form.Text = "양식다운로드";
            // 
            // P1_SourceUpload
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.Btn_Form);
            this.Controls.Add(this.Btn_Stage);
            this.Controls.Add(this.Panel_ListCount);
            this.Controls.Add(this.Btn_Search);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.fpSpread_SourceList);
            this.Controls.Add(this.Btn_LoadFile);
            this.Name = "P1_SourceUpload";
            this.Size = new System.Drawing.Size(1064, 662);
            this.Load += new System.EventHandler(this.P1_SourceUpload_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_SourceList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread_SourceList_Sheet1)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.Panel_ListCount.ResumeLayout(false);
            this.Panel_ListCount.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton Btn_LoadFile;
        private FarPoint.Win.Spread.FpSpread fpSpread_SourceList;
        private FarPoint.Win.Spread.SheetView fpSpread_SourceList_Sheet1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TextBox textBox_UserName;
        private System.Windows.Forms.Label label_UserName;
        private System.Windows.Forms.Label label_FileName;
        private DevExpress.XtraEditors.SimpleButton Btn_Search;
        private System.Windows.Forms.TableLayoutPanel Panel_ListCount;
        private System.Windows.Forms.Label label_CountText02;
        private System.Windows.Forms.Label label_CountText01;
        private System.Windows.Forms.Label label_CountValue;
        private System.Windows.Forms.ComboBox comboBox_SG;
        private DevExpress.XtraEditors.SimpleButton Btn_Stage;
        private DevExpress.XtraEditors.SimpleButton Btn_Form;
    }
}
