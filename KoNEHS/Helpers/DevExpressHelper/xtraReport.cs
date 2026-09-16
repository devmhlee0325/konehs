using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;
using DevExpress.DocumentServices.ServiceModel.DataContracts;
using DevExpress.Security;
using DevExpress.XtraEditors;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace DevExpressHelper.Control
{
    /// <summary>
    /// DevExpress Report Function
    /// </summary>
    public class xtraReport
    {
        /// <summary>
        /// 레포트 PDF 출력
        /// </summary>
        /// <param name="report">레포트</param>
        /// <param name="filename">파일명</param>
        public void ExportPDFDialog(DevExpress.XtraReports.UI.XtraReport report, string filename)
        {
            // Save Dialog 실행
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.InitialDirectory = Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop);
            saveFile.DefaultExt = "pdf";
            saveFile.Filter = "PDF (*.pdf)|*.pdf";
            saveFile.Title = "Save an Excel File";
            saveFile.FileName = filename;

            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                DevExpressHelper.Loading.Open();
                DevExpressHelper.Loading.Text("레포트를 저장하는 중입니다");
                ExportPDF(report, saveFile.FileName);
                DevExpressHelper.Loading.Close();
                XtraMessageBox.Show("레포트를 저장하였습니다.", "알림");
            }
        }

        public void ExportPDF(DevExpress.XtraReports.UI.XtraReport report, string saveFilePath)
        {
            try
            {
                DevExpress.XtraPrinting.PdfExportOptions pdfOptions = report.ExportOptions.Pdf;
                pdfOptions.ConvertImagesToJpeg = false;
                pdfOptions.ImageQuality = DevExpress.XtraPrinting.PdfJpegImageQuality.Highest;

                // Checks the validity of PDF export options 
                // and return a list of any detected inconsistencies.
                IList<string> result = pdfOptions.Validate();
                if (result.Count > 0)
                    XtraMessageBox.Show(String.Join(Environment.NewLine, result));
                else
                    report.ExportToPdf(saveFilePath, pdfOptions);
            }
            catch (ApplicationException ex) { XtraMessageBox.Show("같은 이름의 파일이 열려있는지 확인하세요", "오류"); }
            catch (Exception ex) { XtraMessageBox.Show("Error: " + ex.ToString()); }
        }     
    }
}
