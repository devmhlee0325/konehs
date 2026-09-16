using KoNEHS.Report;
using System;
using System.Windows.Forms;

namespace KoNEHS
{
    public partial class P2_ReportPreview : UserControl
    {
        R1_Report R1_REPORT;
        private string FILE_NO { get; set; }
        private string SRVY_ID { get; set; }

        public P2_ReportPreview()
        {
            InitializeComponent();
        }

        public P2_ReportPreview(string file_no, string srvy_id)
        {
            InitializeComponent();
            FILE_NO = file_no;
            SRVY_ID = srvy_id;
        }

        private void documentViewer1_Load(object sender, EventArgs e)
        {
            //R4_ResultReport result = null;
            if (FILE_NO != null && SRVY_ID != null)
            {
                R1_REPORT = new R1_Report(FILE_NO, SRVY_ID);
                //result = new R4_ResultReport(FILE_NO, SRVY_ID);
            }
            else
            { 
                R1_REPORT = new R1_Report();
                //result = new R4_ResultReport();
            }

            R1_REPORT.CreateDocument();
            //result.CreateDocument();
            //R1_REPORT.ModifyDocument(x => { x.AddPages(result.Pages); });

            documentViewer1.DocumentSource = R1_REPORT;
            documentViewer1.PrintingSystem.ExecCommand(DevExpress.XtraPrinting.PrintingSystemCommand.ZoomToPageWidth);
        }
    }
}
