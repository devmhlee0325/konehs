using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;

namespace KoNEHS.Report
{
    public partial class R3_ResultOpinStr : DevExpress.XtraReports.UI.XtraReport
    {
        //public XRTable Content
        //{
        //    get { return xrTable1; }
        //    set { xrTable1 = value; }
        //}
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);
        public R3_ResultOpinStr()
        {
            InitializeComponent();
        }

        //public void ContentSet(DataTable table)
        //{
        //    xrTable1.BeginInit();

        //    for(int row = 0; row < table.Rows.Count; row++)
        //    {
        //        var newRow = xrTable1.InsertRowBelow(xrTable1.Rows.LastRow);
        //        //XRPictureBox pb = new XRPictureBox();
        //        //pb.ImageSource = new DevExpress.XtraPrinting.Drawing.ImageSource(Properties.Resources._3p_dot);
        //        //pb.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage;
        //        //pb.SizeF = new SizeF(10f, 10f);
        //        //newRow.Cells[0].Controls.Add(pb);
        //        newRow.Cells[0].Text = $"●";
        //        newRow.Cells[0].Font = FontManager.customFont(8, ExtFontStyle.SemiBold);
        //        newRow.Cells[1].Text = $"{table.Rows[row]["OPIN_STR"]}";
        //        newRow.Cells[1].Font = FontManager.customFont(9, ExtFontStyle.SemiBold);

        //        //newRow.SizeF
        //        xrTable1.Rows.Add(newRow);
        //    }

        //    xrTable1.DeleteRow(xrTable1.Rows.FirstRow);
        //    xrTable1.EndInit();
        //}

        public void ContentSet(DataTable table)
        {
            xrTable1.BeginInit();
            string sql = "SELECT * FROM " + Variable.T_MTRL_OPIN;
            var opinTable = (DataTable)conn.LoadQueryTable(sql);

            string[] opin = new string[table.Rows.Count];
            for (int row = 0; row < table.Rows.Count; row++)
            {
                var selectOpin = opinTable.Select($"MTRL_CODE = '{table.Rows[row]["MTRL_CODE"]}' AND MTRL_MEDIA = '{table.Rows[row]["MTRL_MEDIA_CD"]}'");

                string val = table.Rows[row]["VAL"].ToString();
                string hbm1 = table.Rows[row]["STD_HBM1"].ToString();
                string hbm2 = table.Rows[row]["STD_HBM2"].ToString();
                string max = table.Rows[row]["STD_MAX"].ToString();

                double value = double.Parse(val);
                double targetVal = 0;

                if (hbm1 != "-" && hbm2 == "-")
                {
                    targetVal = double.Parse(hbm1);

                    if (value < targetVal)
                        opin[row] = selectOpin[0].Field<string>("OPIN_MIN_HBM1");
                    else if (value >= targetVal)
                        opin[row] = selectOpin[0].Field<string>("OPIN_MIN_HBM2");
                }
                else if (hbm1 == "-" && hbm2 != "-")
                {
                    targetVal = double.Parse(hbm2);

                    if (value <= targetVal)
                    {
                        opin[row] = selectOpin[0].Field<string>("OPIN_MIN_HBM1");
                    }
                    else if (value > targetVal)
                    {
                        opin[row] = selectOpin[0].Field<string>("OPIN_MAX_HBM2");
                    }
                }
                else if (hbm1 != "-" && hbm2 != "-")
                {
                    double hbm1Val = double.Parse(hbm1);
                    double hbm2Val = double.Parse(hbm2);

                    if (value < hbm1Val)
                        opin[row] = selectOpin[0].Field<string>("OPIN_MIN_HBM1");
                    else if (value <= hbm2Val)
                        opin[row] = selectOpin[0].Field<string>("OPIN_MIN_HBM2");
                    else if (value > hbm2Val)
                        opin[row] = selectOpin[0].Field<string>("OPIN_MAX_HBM2");
                }
                else if (max != "-")
                {
                    targetVal = double.Parse(max);

                    if (value < targetVal)
                        opin[row] = selectOpin[0].Field<string>("OPIN_MID");
                    else if (value >= targetVal)
                        opin[row] = selectOpin[0].Field<string>("OPIN_MAX");
                }
            }


            if (opin.All(x => string.IsNullOrEmpty(x)))
            {
                var newRow = xrTable1.InsertRowBelow(xrTable1.Rows.LastRow);

                InitDotImage(newRow.Cells[0]);
                newRow.Cells[1].Text = $"귀하의 경우 환경유해물질이 검출되었으나 일반인의 대부분(95%)에서 나타나는 범위에 속합니다.";
                newRow.Cells[1].Font = FontManager.customFont(9, ExtFontStyle.SemiBold);

                //newRow.SizeF
                xrTable1.Rows.Add(newRow);
            }
            else
            {
                for (int row = 0; row < table.Rows.Count; row++)
                {
                    if (opin[row]  == null || opin[row] == "")
                        continue;

                    var newRow = xrTable1.InsertRowBelow(xrTable1.Rows.LastRow);

                    InitDotImage(newRow.Cells[0]);
                    newRow.Cells[1].Text = opin[row];
                    newRow.Cells[1].Font = FontManager.customFont(9, ExtFontStyle.SemiBold);

                    //newRow.SizeF
                    xrTable1.Rows.Add(newRow);
                }
            }


            xrTable1.DeleteRow(xrTable1.Rows.FirstRow);
            xrTable1.EndInit();
        }

        private void InitDotImage(XRTableCell cell)
        {
            XRPictureBox picture = new XRPictureBox();
            picture.ImageSource = xrPictureBox1.ImageSource;
            picture.SizeF = new SizeF(10, 10);
            picture.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0);
            picture.LocationF = new PointF(0, 3);
            cell.Controls.Add(picture);
        }
    }
}
