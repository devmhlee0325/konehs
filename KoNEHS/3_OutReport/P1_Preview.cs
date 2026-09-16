using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using DevExpress.XtraReports.UI;
using KoNEHS.Report;
using DevExpress.XtraPrinting;

namespace KoNEHS
{
    public partial class P1_Preview : UserControl
    {
        private string FILE_NO { get; set; }
        private string SRVY_ID { get; set; }

        public P1_Preview()
        {
            InitializeComponent();
        }

        public P1_Preview(string file_no, string srvy_id)
        {
            InitializeComponent();
            FILE_NO = file_no;
            SRVY_ID = srvy_id;
        }

        private void P1_Preview_Load(object sender, EventArgs e)
        {
            Init_PreviewReport();

            // 이벤트 추가
            Btn_SavePDF.Click += new EventHandler(Btn_SavePDF_Click);
            Btn_PrintReport.Click += new EventHandler(Btn_PrintReport_Click);
        }

        private void Init_PreviewReport()
        {
            P2_ReportPreview report = new P2_ReportPreview(FILE_NO, SRVY_ID);
            new WinFormHelper.Control.PanelHelper(this.ParentForm, Panel_Sub2, report);
        }

        private void Btn_PrintReport_Click(object sender, EventArgs e)
        {
            // 미리보기 출력
            var report = new R1_Report(FILE_NO, SRVY_ID);
            //var reportResult = new R4_ResultReport(FILE_NO, SRVY_ID);
            report.CreateDocument();
            //reportResult.CreateDocument();
           // report.ModifyDocument(x => { x.AddPages(reportResult.Pages); });
            report.ShowPreview();
        }

        private void Btn_SavePDF_Click(object sender, EventArgs e)
        {
            // PDF 저장
            R1_Report report = new R1_Report(FILE_NO, SRVY_ID);
            //var reportResult = new R4_ResultReport(FILE_NO, SRVY_ID);
            report.CreateDocument();
            //reportResult.CreateDocument();
            //report.ModifyDocument(x => { x.AddPages(reportResult.Pages); });
            // 파일명 지정
            string filename = DateTime.Now.ToString("yyMMdd") + "_다운로드";

            // Save Dialog 실행
            //new DevExpressHelper.Control.xtraReport().ExportPDF(report, filename);
            (bool saveFlag, string message) = new DevExpressHelper.Report.ExportHelper().ExportPDF(report, filename);

            if(saveFlag)
                MessageBox.Show(message, "알림");
        }
    }
}
