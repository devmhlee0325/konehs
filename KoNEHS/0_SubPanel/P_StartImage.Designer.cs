namespace KoNEHS
{
    partial class P_StartImage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(P_StartImage));
            this.pictureBox_Start = new System.Windows.Forms.PictureBox();
            this.label_VersionInfo = new System.Windows.Forms.Label();
            this.label_VersionDate = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Start)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox_Start
            // 
            this.pictureBox_Start.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox_Start.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_Start.Image")));
            this.pictureBox_Start.Location = new System.Drawing.Point(0, 0);
            this.pictureBox_Start.Name = "pictureBox_Start";
            this.pictureBox_Start.Size = new System.Drawing.Size(1264, 702);
            this.pictureBox_Start.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_Start.TabIndex = 0;
            this.pictureBox_Start.TabStop = false;
            // 
            // label_VersionInfo
            // 
            this.label_VersionInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label_VersionInfo.BackColor = System.Drawing.Color.Transparent;
            this.label_VersionInfo.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_VersionInfo.ForeColor = System.Drawing.Color.Gainsboro;
            this.label_VersionInfo.Location = new System.Drawing.Point(961, 660);
            this.label_VersionInfo.Name = "label_VersionInfo";
            this.label_VersionInfo.Size = new System.Drawing.Size(300, 15);
            this.label_VersionInfo.TabIndex = 1;
            this.label_VersionInfo.Text = "빌드 정보";
            this.label_VersionInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label_VersionDate
            // 
            this.label_VersionDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label_VersionDate.BackColor = System.Drawing.Color.Transparent;
            this.label_VersionDate.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_VersionDate.ForeColor = System.Drawing.Color.Gainsboro;
            this.label_VersionDate.Location = new System.Drawing.Point(961, 675);
            this.label_VersionDate.Name = "label_VersionDate";
            this.label_VersionDate.Size = new System.Drawing.Size(300, 15);
            this.label_VersionDate.TabIndex = 2;
            this.label_VersionDate.Text = "빌드 날짜";
            this.label_VersionDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // P_StartImage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.label_VersionDate);
            this.Controls.Add(this.label_VersionInfo);
            this.Controls.Add(this.pictureBox_Start);
            this.Name = "P_StartImage";
            this.Size = new System.Drawing.Size(1264, 702);
            this.Load += new System.EventHandler(this.P_StartImage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Start)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox_Start;
        private System.Windows.Forms.Label label_VersionInfo;
        private System.Windows.Forms.Label label_VersionDate;
    }
}
