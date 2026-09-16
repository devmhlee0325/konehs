namespace KoNEHS
{
    partial class FS_LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FS_LoginForm));
            this.Image_Login = new System.Windows.Forms.PictureBox();
            this.tableLayoutPanel_PW = new System.Windows.Forms.TableLayoutPanel();
            this.textBox_PW = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel_ID = new System.Windows.Forms.TableLayoutPanel();
            this.textBox_ID = new System.Windows.Forms.TextBox();
            this.label_Descriptive = new System.Windows.Forms.Label();
            this.Image_Header = new System.Windows.Forms.PictureBox();
            this.Image_Exit = new System.Windows.Forms.PictureBox();
            this.pictureBox_User = new System.Windows.Forms.PictureBox();
            this.checkEdit1 = new DevExpress.XtraEditors.CheckEdit();
            ((System.ComponentModel.ISupportInitialize)(this.Image_Login)).BeginInit();
            this.tableLayoutPanel_PW.SuspendLayout();
            this.tableLayoutPanel_ID.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Image_Header)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Image_Exit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_User)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEdit1.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // Image_Login
            // 
            this.Image_Login.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Image_Login.Image = ((System.Drawing.Image)(resources.GetObject("Image_Login.Image")));
            this.Image_Login.Location = new System.Drawing.Point(508, 171);
            this.Image_Login.Name = "Image_Login";
            this.Image_Login.Size = new System.Drawing.Size(107, 77);
            this.Image_Login.TabIndex = 1060;
            this.Image_Login.TabStop = false;
            // 
            // tableLayoutPanel_PW
            // 
            this.tableLayoutPanel_PW.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tableLayoutPanel_PW.ColumnCount = 1;
            this.tableLayoutPanel_PW.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 64.00966F));
            this.tableLayoutPanel_PW.Controls.Add(this.textBox_PW, 0, 0);
            this.tableLayoutPanel_PW.Location = new System.Drawing.Point(240, 215);
            this.tableLayoutPanel_PW.Name = "tableLayoutPanel_PW";
            this.tableLayoutPanel_PW.RowCount = 1;
            this.tableLayoutPanel_PW.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel_PW.Size = new System.Drawing.Size(255, 34);
            this.tableLayoutPanel_PW.TabIndex = 1059;
            // 
            // textBox_PW
            // 
            this.textBox_PW.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_PW.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_PW.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.textBox_PW.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.textBox_PW.Location = new System.Drawing.Point(12, 8);
            this.textBox_PW.Name = "textBox_PW";
            this.textBox_PW.Size = new System.Drawing.Size(230, 18);
            this.textBox_PW.TabIndex = 2;
            this.textBox_PW.Text = "비밀번호";
            // 
            // tableLayoutPanel_ID
            // 
            this.tableLayoutPanel_ID.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tableLayoutPanel_ID.ColumnCount = 1;
            this.tableLayoutPanel_ID.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 64.00966F));
            this.tableLayoutPanel_ID.Controls.Add(this.textBox_ID, 0, 0);
            this.tableLayoutPanel_ID.Location = new System.Drawing.Point(240, 171);
            this.tableLayoutPanel_ID.Name = "tableLayoutPanel_ID";
            this.tableLayoutPanel_ID.RowCount = 1;
            this.tableLayoutPanel_ID.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel_ID.Size = new System.Drawing.Size(255, 34);
            this.tableLayoutPanel_ID.TabIndex = 1058;
            // 
            // textBox_ID
            // 
            this.textBox_ID.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_ID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_ID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.textBox_ID.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.textBox_ID.Location = new System.Drawing.Point(12, 8);
            this.textBox_ID.Name = "textBox_ID";
            this.textBox_ID.Size = new System.Drawing.Size(230, 18);
            this.textBox_ID.TabIndex = 1;
            this.textBox_ID.Text = "아이디";
            // 
            // label_Descriptive
            // 
            this.label_Descriptive.AutoSize = true;
            this.label_Descriptive.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Descriptive.Location = new System.Drawing.Point(235, 120);
            this.label_Descriptive.Name = "label_Descriptive";
            this.label_Descriptive.Size = new System.Drawing.Size(254, 40);
            this.label_Descriptive.TabIndex = 1063;
            this.label_Descriptive.Text = "안녕하세요!\r\n로그인을 하신 후 이용이 가능합니다";
            // 
            // Image_Header
            // 
            this.Image_Header.BackColor = System.Drawing.Color.Transparent;
            this.Image_Header.Location = new System.Drawing.Point(0, 6);
            this.Image_Header.Name = "Image_Header";
            this.Image_Header.Size = new System.Drawing.Size(650, 64);
            this.Image_Header.TabIndex = 1015;
            this.Image_Header.TabStop = false;
            // 
            // Image_Exit
            // 
            this.Image_Exit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Image_Exit.Image = ((System.Drawing.Image)(resources.GetObject("Image_Exit.Image")));
            this.Image_Exit.Location = new System.Drawing.Point(586, 28);
            this.Image_Exit.Name = "Image_Exit";
            this.Image_Exit.Size = new System.Drawing.Size(25, 25);
            this.Image_Exit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Image_Exit.TabIndex = 1020;
            this.Image_Exit.TabStop = false;
            // 
            // pictureBox_User
            // 
            this.pictureBox_User.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox_User.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox_User.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_User.Image")));
            this.pictureBox_User.Location = new System.Drawing.Point(508, 128);
            this.pictureBox_User.Name = "pictureBox_User";
            this.pictureBox_User.Size = new System.Drawing.Size(32, 32);
            this.pictureBox_User.TabIndex = 1064;
            this.pictureBox_User.TabStop = false;
            // 
            // checkEdit1
            // 
            this.checkEdit1.Location = new System.Drawing.Point(240, 255);
            this.checkEdit1.Name = "checkEdit1";
            this.checkEdit1.Properties.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkEdit1.Properties.Appearance.Options.UseFont = true;
            this.checkEdit1.Properties.Caption = "ID 저장";
            this.checkEdit1.Size = new System.Drawing.Size(75, 21);
            this.checkEdit1.TabIndex = 1065;
            // 
            // FS_LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(650, 350);
            this.Controls.Add(this.checkEdit1);
            this.Controls.Add(this.pictureBox_User);
            this.Controls.Add(this.label_Descriptive);
            this.Controls.Add(this.Image_Login);
            this.Controls.Add(this.tableLayoutPanel_PW);
            this.Controls.Add(this.tableLayoutPanel_ID);
            this.Controls.Add(this.Image_Exit);
            this.Controls.Add(this.Image_Header);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FS_LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "로그인";
            this.Load += new System.EventHandler(this.FS_LoginForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Image_Login)).EndInit();
            this.tableLayoutPanel_PW.ResumeLayout(false);
            this.tableLayoutPanel_PW.PerformLayout();
            this.tableLayoutPanel_ID.ResumeLayout(false);
            this.tableLayoutPanel_ID.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Image_Header)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Image_Exit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_User)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEdit1.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox Image_Login;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel_PW;
        private System.Windows.Forms.TextBox textBox_PW;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel_ID;
        private System.Windows.Forms.TextBox textBox_ID;
        private System.Windows.Forms.Label label_Descriptive;
        private System.Windows.Forms.PictureBox Image_Header;
        private System.Windows.Forms.PictureBox Image_Exit;
        private System.Windows.Forms.PictureBox pictureBox_User;
        private DevExpress.XtraEditors.CheckEdit checkEdit1;
    }
}