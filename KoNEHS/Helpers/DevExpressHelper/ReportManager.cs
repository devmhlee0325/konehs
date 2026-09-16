namespace KoNEHS.Helpers
{
    public class ReportManager
    {
        /// <summary>
        /// 레포트 PDF 출력
        /// </summary>
        /// <param name="file_no"></param>
        /// <param name="srvy_id"></param>
        /// <returns>출력 경로</returns>
        public string ExportPDF(string file_no, string srvy_id, bool isOverwrite = true)
        {
            // 폴더 생성
            string reportDir = System.IO.Path.Combine(Variable.OUTPUT_DIR, "Report", file_no);
            WinFormHelper.Function.FileHelper.CreateDirectory(reportDir);

            // 레포트 생성
            var rpt = new R1_Report(file_no, srvy_id);
            rpt.CreateDocument();
            string reportPath = System.IO.Path.Combine(reportDir, $"{srvy_id}.pdf");

            // 레포트가 이미 존재하며 덮어쓰기 안하는 경우 통과
            if (System.IO.File.Exists(reportPath) == true && isOverwrite == false)
                return reportPath;

            // 레포트 저장
            new DevExpressHelper.Control.xtraReport().ExportPDF(rpt, reportPath);
            return reportPath;
        }
    }
}
