using FarPoint.Win.Spread;
using KoNEHS.Models;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace KoNEHS
{
    public class FS_ReportRequiredInfoWarning : Form
    {
        private readonly DataTable missingItems;
        private FpSpread fpSpreadMissing;
        private Label labelMessage;
        private Button btnExcel;
        private Button btnContinue;
        private System.ComponentModel.IContainer components;
        private Button btnCancel;

        public FS_ReportRequiredInfoWarning(DataTable missingItems)
        {
            this.missingItems = missingItems == null ? ReportRequiredInfoChecker.CreateMissingItemsTable() : missingItems.Copy();
            InitializeComponent();
            BindSpread(fpSpreadMissing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FS_ReportRequiredInfoWarning));
            this.labelMessage = new System.Windows.Forms.Label();
            this.fpSpreadMissing = new FarPoint.Win.Spread.FpSpread();
            this.btnExcel = new System.Windows.Forms.Button();
            this.btnContinue = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpreadMissing)).BeginInit();
            this.SuspendLayout();
            // 
            // labelMessage
            // 
            this.labelMessage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelMessage.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelMessage.Location = new System.Drawing.Point(18, 16);
            this.labelMessage.Name = "labelMessage";
            this.labelMessage.Size = new System.Drawing.Size(662, 74);
            this.labelMessage.TabIndex = 0;
            this.labelMessage.Text = "문구 관리에서 해당 연령대의 단위 및 95백분위수 값을 확인해 주세요.\r\n누락된 상태로 출력하면 결과지가 불완전할 수 있습니다.\r\n계속 출력하려면" +
    " [계속 출력], 입력을 보완하려면 [출력 취소]를 선택해 주세요.";
            // 
            // fpSpreadMissing
            // 
            this.fpSpreadMissing.AccessibleDescription = "";
            this.fpSpreadMissing.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fpSpreadMissing.HorizontalScrollBar.Buttons = new FarPoint.Win.Spread.FpScrollBarButtonCollection("BackwardLineButton,ThumbTrack,ForwardLineButton");
            this.fpSpreadMissing.HorizontalScrollBar.Name = "";
            this.fpSpreadMissing.HorizontalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.AsNeeded;
            this.fpSpreadMissing.Location = new System.Drawing.Point(18, 96);
            this.fpSpreadMissing.Name = "fpSpreadMissing";
            this.fpSpreadMissing.Size = new System.Drawing.Size(662, 228);
            this.fpSpreadMissing.TabIndex = 1;
            this.fpSpreadMissing.TabStripPolicy = FarPoint.Win.Spread.TabStripPolicy.Never;
            this.fpSpreadMissing.VerticalScrollBar.Buttons = new FarPoint.Win.Spread.FpScrollBarButtonCollection("BackwardLineButton,ThumbTrack,ForwardLineButton");
            this.fpSpreadMissing.VerticalScrollBar.Name = "";
            this.fpSpreadMissing.VerticalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.AsNeeded;
            // 
            // btnExcel
            // 
            this.btnExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnExcel.Location = new System.Drawing.Point(18, 338);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(120, 32);
            this.btnExcel.TabIndex = 2;
            this.btnExcel.Text = "엑셀 다운로드";
            this.btnExcel.UseVisualStyleBackColor = true;
            this.btnExcel.Click += new System.EventHandler(this.BtnExcel_Click);
            // 
            // btnContinue
            // 
            this.btnContinue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnContinue.Location = new System.Drawing.Point(446, 338);
            this.btnContinue.Name = "btnContinue";
            this.btnContinue.Size = new System.Drawing.Size(110, 32);
            this.btnContinue.TabIndex = 3;
            this.btnContinue.Text = "계속 출력";
            this.btnContinue.UseVisualStyleBackColor = true;
            this.btnContinue.Click += new System.EventHandler(this.BtnContinue_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.Location = new System.Drawing.Point(570, 338);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 32);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "출력 취소";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            // 
            // FS_ReportRequiredInfoWarning
            // 
            this.ClientSize = new System.Drawing.Size(700, 381);
            this.Controls.Add(this.labelMessage);
            this.Controls.Add(this.fpSpreadMissing);
            this.Controls.Add(this.btnExcel);
            this.Controls.Add(this.btnContinue);
            this.Controls.Add(this.btnCancel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(680, 420);
            this.Name = "FS_ReportRequiredInfoWarning";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "필수 출력정보 누락 안내";
            this.TopMost = true;
            ((System.ComponentModel.ISupportInitialize)(this.fpSpreadMissing)).EndInit();
            this.ResumeLayout(false);

        }

        private void BindSpread(FpSpread spread)
        {
            spread.Sheets.Count = 1;
            SheetView sheet = spread.Sheets[0];
            sheet.DataSource = missingItems.Copy();
            sheet.Protect = true;

            if (sheet.ColumnHeader.RowCount < 1)
                sheet.ColumnHeader.RowCount = 1;

            sheet.ColumnHeader.Cells.Get(0, 0).Text = ReportRequiredInfoChecker.ColumnMaterialClass;
            sheet.ColumnHeader.Cells.Get(0, 1).Text = ReportRequiredInfoChecker.ColumnMedia;
            sheet.ColumnHeader.Cells.Get(0, 2).Text = ReportRequiredInfoChecker.ColumnMaterialName;
            sheet.ColumnHeader.Cells.Get(0, 3).Text = ReportRequiredInfoChecker.ColumnAge;

            sheet.Columns.Get(0).Width = 160F;
            sheet.Columns.Get(1).Width = 140F;
            sheet.Columns.Get(2).Width = 260F;
            sheet.Columns.Get(3).Width = 80F;
        }

        private void BtnExcel_Click(object sender, EventArgs e)
        {
            using (FpSpread exportSpread = new FpSpread())
            {
                BindSpread(exportSpread);
                string fileName = DateTime.Now.ToString("yyMMdd") + "_필수출력정보_누락목록";
                string message = new SpreadHelper.ExportHelper().ExcelSaveDialog(exportSpread, fileName);

                if (!string.IsNullOrWhiteSpace(message))
                    MessageBox.Show(this, message, "알림");
            }
        }

        private void BtnContinue_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Yes;
            Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.No;
            Close();
        }
    }
}
