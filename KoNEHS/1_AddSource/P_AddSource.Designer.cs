namespace KoNEHS
{
    partial class P_AddSource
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(P_AddSource));
            this.Panel_LeftImage = new System.Windows.Forms.PictureBox();
            this.LeftMenu01 = new DevExpress.XtraEditors.SimpleButton();
            this.LeftMenu02 = new DevExpress.XtraEditors.SimpleButton();
            this.Panel_LeftMenu = new System.Windows.Forms.TableLayoutPanel();
            this.Btn_Home = new DevExpress.XtraEditors.SimpleButton();
            this.Panel_Sub1 = new System.Windows.Forms.Panel();
            this.label_Title = new System.Windows.Forms.Label();
            this.Image_Title = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.Panel_LeftImage)).BeginInit();
            this.Panel_LeftMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Image_Title)).BeginInit();
            this.SuspendLayout();
            // 
            // Panel_LeftImage
            // 
            this.Panel_LeftImage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.Panel_LeftImage.BackColor = System.Drawing.Color.GhostWhite;
            this.Panel_LeftImage.Location = new System.Drawing.Point(0, 0);
            this.Panel_LeftImage.Name = "Panel_LeftImage";
            this.Panel_LeftImage.Size = new System.Drawing.Size(200, 703);
            this.Panel_LeftImage.TabIndex = 1054;
            this.Panel_LeftImage.TabStop = false;
            // 
            // LeftMenu01
            // 
            this.LeftMenu01.Appearance.BackColor = System.Drawing.Color.Lavender;
            this.LeftMenu01.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LeftMenu01.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.LeftMenu01.Appearance.Options.UseBackColor = true;
            this.LeftMenu01.Appearance.Options.UseFont = true;
            this.LeftMenu01.Appearance.Options.UseTextOptions = true;
            this.LeftMenu01.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            this.LeftMenu01.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.LeftMenu01.Cursor = System.Windows.Forms.Cursors.Hand;
            this.LeftMenu01.Enabled = false;
            this.LeftMenu01.Image = ((System.Drawing.Image)(resources.GetObject("LeftMenu01.Image")));
            this.LeftMenu01.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.LeftMenu01.Location = new System.Drawing.Point(1, 1);
            this.LeftMenu01.LookAndFeel.SkinName = "Office 2013 Light Gray";
            this.LeftMenu01.LookAndFeel.UseDefaultLookAndFeel = false;
            this.LeftMenu01.Margin = new System.Windows.Forms.Padding(0);
            this.LeftMenu01.Name = "LeftMenu01";
            this.LeftMenu01.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.LeftMenu01.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.LeftMenu01.Size = new System.Drawing.Size(197, 37);
            this.LeftMenu01.TabIndex = 1056;
            this.LeftMenu01.Text = "파일 등록";
            // 
            // LeftMenu02
            // 
            this.LeftMenu02.Appearance.BackColor = System.Drawing.Color.Lavender;
            this.LeftMenu02.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LeftMenu02.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.LeftMenu02.Appearance.Options.UseBackColor = true;
            this.LeftMenu02.Appearance.Options.UseFont = true;
            this.LeftMenu02.Appearance.Options.UseTextOptions = true;
            this.LeftMenu02.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            this.LeftMenu02.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.LeftMenu02.Cursor = System.Windows.Forms.Cursors.Hand;
            this.LeftMenu02.Enabled = false;
            this.LeftMenu02.Image = ((System.Drawing.Image)(resources.GetObject("LeftMenu02.Image")));
            this.LeftMenu02.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.LeftMenu02.Location = new System.Drawing.Point(1, 39);
            this.LeftMenu02.LookAndFeel.SkinName = "Office 2013 Light Gray";
            this.LeftMenu02.LookAndFeel.UseDefaultLookAndFeel = false;
            this.LeftMenu02.Margin = new System.Windows.Forms.Padding(0);
            this.LeftMenu02.Name = "LeftMenu02";
            this.LeftMenu02.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.LeftMenu02.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.LeftMenu02.Size = new System.Drawing.Size(197, 37);
            this.LeftMenu02.TabIndex = 1055;
            this.LeftMenu02.Text = "조회 및 수정";
            // 
            // Panel_LeftMenu
            // 
            this.Panel_LeftMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(196)))), ((int)(((byte)(213)))));
            this.Panel_LeftMenu.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.Panel_LeftMenu.ColumnCount = 1;
            this.Panel_LeftMenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.Panel_LeftMenu.Controls.Add(this.LeftMenu01, 0, 0);
            this.Panel_LeftMenu.Controls.Add(this.LeftMenu02, 0, 1);
            this.Panel_LeftMenu.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Panel_LeftMenu.Location = new System.Drawing.Point(0, 0);
            this.Panel_LeftMenu.Name = "Panel_LeftMenu";
            this.Panel_LeftMenu.RowCount = 2;
            this.Panel_LeftMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.Panel_LeftMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.Panel_LeftMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.Panel_LeftMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.Panel_LeftMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.Panel_LeftMenu.Size = new System.Drawing.Size(199, 77);
            this.Panel_LeftMenu.TabIndex = 1060;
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
            this.Btn_Home.Location = new System.Drawing.Point(1169, 10);
            this.Btn_Home.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Btn_Home.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Btn_Home.Name = "Btn_Home";
            this.Btn_Home.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Btn_Home.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Btn_Home.Size = new System.Drawing.Size(85, 30);
            this.Btn_Home.TabIndex = 1061;
            this.Btn_Home.Text = "메인으로";
            // 
            // Panel_Sub1
            // 
            this.Panel_Sub1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Panel_Sub1.Location = new System.Drawing.Point(200, 40);
            this.Panel_Sub1.Name = "Panel_Sub1";
            this.Panel_Sub1.Size = new System.Drawing.Size(1064, 662);
            this.Panel_Sub1.TabIndex = 1064;
            // 
            // label_Title
            // 
            this.label_Title.AutoSize = true;
            this.label_Title.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Title.Location = new System.Drawing.Point(235, 17);
            this.label_Title.Name = "label_Title";
            this.label_Title.Size = new System.Drawing.Size(87, 21);
            this.label_Title.TabIndex = 1065;
            this.label_Title.Text = "SUB TITLE";
            // 
            // Image_Title
            // 
            this.Image_Title.Image = ((System.Drawing.Image)(resources.GetObject("Image_Title.Image")));
            this.Image_Title.Location = new System.Drawing.Point(215, 20);
            this.Image_Title.Name = "Image_Title";
            this.Image_Title.Size = new System.Drawing.Size(16, 16);
            this.Image_Title.TabIndex = 1066;
            this.Image_Title.TabStop = false;
            // 
            // P_AddSource
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.Image_Title);
            this.Controls.Add(this.label_Title);
            this.Controls.Add(this.Panel_Sub1);
            this.Controls.Add(this.Btn_Home);
            this.Controls.Add(this.Panel_LeftMenu);
            this.Controls.Add(this.Panel_LeftImage);
            this.Name = "P_AddSource";
            this.Size = new System.Drawing.Size(1264, 702);
            this.Load += new System.EventHandler(this.P_AddSource_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Panel_LeftImage)).EndInit();
            this.Panel_LeftMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Image_Title)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox Panel_LeftImage;
        private DevExpress.XtraEditors.SimpleButton LeftMenu01;
        private DevExpress.XtraEditors.SimpleButton LeftMenu02;
        private System.Windows.Forms.TableLayoutPanel Panel_LeftMenu;
        private DevExpress.XtraEditors.SimpleButton Btn_Home;
        private System.Windows.Forms.Panel Panel_Sub1;
        private System.Windows.Forms.Label label_Title;
        private System.Windows.Forms.PictureBox Image_Title;
    }
}
