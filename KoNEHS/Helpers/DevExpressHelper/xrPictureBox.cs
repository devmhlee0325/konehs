using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace DevExpressHelper.Control
{
    /// <summary>
    /// DevExpress PictureBox Function
    /// </summary>
    public class xrPictureBox
    {
        /// <summary>
        /// 이미지파일 출력
        /// </summary>
        /// <param name="picture">xrPictureBox Name</param>
        /// <param name="filepathname">파일경로명</param>
        public void View(DevExpress.XtraReports.UI.XRPictureBox picture, string filepathname)
        {
            using (var fs = File.Open(filepathname, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                byte[] bytes;
                bytes = new byte[fs.Length];
                fs.Read(bytes, 0, (int)fs.Length);
                Image image = Image.FromStream(fs);
                picture.Image = image;
                picture.Sizing = DevExpress.XtraPrinting.ImageSizeMode.ZoomImage;
            }
        }
    }
}
