using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;

namespace KoNEHS.Report
{
    public partial class R4_ResultTable : DevExpress.XtraReports.UI.XtraReport
    {

        public R4_ResultTable()
        {
            InitializeComponent();

            ReportFontSet();
        }

        private void ReportFontSet()
        {
            xrTableCell1.Font = FontManager.customFont(10, ExtFontStyle.ExtraBold);
            xrTableCell15.Font = FontManager.customFont(10, ExtFontStyle.ExtraBold);
            xrTableCell2.Font = FontManager.customFont(9, ExtFontStyle.Light);
            //xrTableCell2.Font = new Font("맑은 고딕", 9);
            xrTableCell3.Font = FontManager.customFont(10, ExtFontStyle.Light);
            xrTableCell4.Font = FontManager.customFont(10, ExtFontStyle.Light);
            xrTableCell5.Font = FontManager.customFont(10, ExtFontStyle.Light);
            //xrTableCell6.Font = FontManager.customFont(10, ExtFontStyle.Light);
            //xrTableCell13.Font = FontManager.customFont(10, ExtFontStyle.Light);

            xrTableCell17.Font = FontManager.customFont(10, ExtFontStyle.ExtraBold);
            xrTableCell19.Font = FontManager.customFont(10, ExtFontStyle.ExtraBold);
            xrTableCell20.Font = FontManager.customFont(10, ExtFontStyle.ExtraBold);
            xrTableCell21.Font = FontManager.customFont(10, ExtFontStyle.ExtraBold);
            xrTableCell22.Font = FontManager.customFont(10, ExtFontStyle.ExtraBold);
            //xrTableCell23.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            //xrTableCell31.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
            //xrTableCell32.Font = FontManager.customFont(10, ExtFontStyle.SemiBold);
        }

        public void TableSet(DataTable table)
        {
            xrTable1.BeginInit();
            // table에 MTRL_CLS_B, MTRL_MEDIA 컬럼으로 group by한 datatalbe 생성
            DataTable newTable = new DataView(table).ToTable(true, "MTRL_CLS_B");

            int idxGrpSpan = 1;
            int idxClsSpan = 1;
            foreach (DataRow row in newTable.Rows)
            {
                IEnumerable<DataRow> result = from s in table.AsEnumerable()
                                              where s.Field<string>("MTRL_CLS_B") == row.Field<string>("MTRL_CLS_B")
                                              select s;

                DataTable selecTable = result.CopyToDataTable();

                DataTable mediaNewTable = new DataView(selecTable).ToTable(true, "MTRL_CLS_B", "MTRL_MEDIA");

                foreach (DataRow mediaRow in mediaNewTable.Rows)
                {
                    IEnumerable<DataRow> mediaResult = from s in table.AsEnumerable()
                                                  where s.Field<string>("MTRL_CLS_B") == mediaRow.Field<string>("MTRL_CLS_B")
                                                        && s.Field<string>("MTRL_MEDIA") == mediaRow.Field<string>("MTRL_MEDIA")
                                                  select s;

                    DataTable mediaSelectTable = mediaResult.CopyToDataTable();

                    for (int rowCnt = 0; rowCnt < mediaSelectTable.Rows.Count; rowCnt++)
                    {
                        var newRow = xrTable1.InsertRowBelow(xrTable1.Rows.LastRow);

                        if (mediaSelectTable.Rows[rowCnt]["MTRL_CLS_B"].ToString() == "프탈레이트 대사체")
                        {
                            string str = $"{mediaSelectTable.Rows[rowCnt]["MTRL_NAME"]} ({mediaSelectTable.Rows[rowCnt]["DESC_SHT"]}) ";
                            newRow.Cells[2].Text = str;
                            if (str.Length > 15)
                                newRow.HeightF += 25 * ((str.Length / 15) - 1);
                        }
                        else
                        {
                            string str = mediaSelectTable.Rows[rowCnt]["MTRL_NAME"].ToString();
                            newRow.Cells[2].Text = str;
                            if (str.Length > 15)
                                newRow.HeightF += 25 * ((str.Length / 15) - 1);
                        }
                        
                        newRow.Cells[0].Text = mediaSelectTable.Rows[rowCnt]["MTRL_CLS_B"].ToString();
                        newRow.Cells[1].Text = mediaSelectTable.Rows[rowCnt]["MTRL_MEDIA"].ToString();                        
                        newRow.Cells[3].Text = mediaSelectTable.Rows[rowCnt]["UNIT"].ToString();

                        // VAL 컬럼 처리
                        string valString = mediaSelectTable.Rows[rowCnt]["VAL"].ToString();
                        //FontColor(mediaSelectTable.Rows[rowCnt], newRow);
                        double val;

                        if (double.TryParse(valString, out val))
                        {
                            string formattedVal;
                            double absVal = Math.Abs(val); // 절대값 기준으로 정수부 자릿수 판단

                            // 1. 정수부가 세 자리 이상 (예: 100 이상)
                            if (absVal >= 100)
                            {
                                // 소수부를 없애고 정수부만 표시
                                formattedVal = val.ToString("0");
                            }
                            // 2. 정수부가 두 자리 (예: 10 이상 100 미만)
                            else if (absVal >= 10)
                            {
                                // 소수부 첫째 자리까지 표시
                                formattedVal = val.ToString("0.0");
                            }
                            // 3. 정수부가 한 자리 (예: 1 이상 10 미만)
                            else if (absVal >= 1)
                            {
                                // 소수부 둘째 자리까지 표시
                                formattedVal = val.ToString("0.00");
                            }
                            else if (absVal == 0)
                            {
                                // 소수부 둘째 자리까지 표시
                                formattedVal = val.ToString("0");
                            }
                            // 4. 정수부가 없음 (예: 1 미만)
                            else
                            {
                                // 소수부 셋째 자리까지 표시 (넷째 자리에서 반올림)
                                formattedVal = val.ToString("0.000");
                            }
                            newRow.Cells[4].Text = formattedVal;

                            FontColor(formattedVal, mediaSelectTable.Rows[rowCnt]["STD_MAX"].ToString(), newRow);
                        }
                        else
                        {
                            // 숫자 변환에 실패하면 원래 문자열을 그대로 사용
                            newRow.Cells[4].Text = valString;

                            FontColor(valString, mediaSelectTable.Rows[rowCnt]["STD_MAX"].ToString(), newRow);
                        }

                        // STD_MAX 컬럼 처리
                        string maxString = mediaSelectTable.Rows[rowCnt]["STD_MAX"].ToString();
                        double max;

                        if (double.TryParse(maxString, out max))
                        {
                            string formattedMax;
                            double absMax = Math.Abs(max); // 절대값 기준으로 정수부 자릿수 판단

                            // 1. 정수부가 세 자리 이상 (예: 100 이상)
                            if (absMax >= 100)
                            {
                                // 소수부를 없애고 정수부만 표시
                                formattedMax = max.ToString("0");
                            }
                            // 2. 정수부가 두 자리 (예: 10 이상 100 미만)
                            else if (absMax >= 10)
                            {
                                // 소수부 첫째 자리까지 표시
                                formattedMax = max.ToString("0.0");
                            }
                            // 3. 정수부가 한 자리 (예: 1 이상 10 미만)
                            else if (absMax >= 1)
                            {
                                // 소수부 둘째 자리까지 표시
                                formattedMax = max.ToString("0.00");
                            }
                            else if (absMax == 0)
                                formattedMax = max.ToString("0");
                            // 4. 정수부가 없음 (예: 1 미만)
                            else
                            {
                                // 소수부 셋째 자리까지 표시 (넷째 자리에서 반올림)
                                formattedMax = max.ToString("0.000");
                            }
                            newRow.Cells[5].Text = formattedMax;
                        }
                        else
                        {
                            // 숫자 변환에 실패하면 원래 문자열을 그대로 사용
                            newRow.Cells[5].Text = maxString;
                        }


                        newRow.HeightF = 30;

                        xrTable1.Rows.Add(newRow);
                    }

                    xrTable1.Rows[idxClsSpan].Cells[1].RowSpan = mediaSelectTable.Rows.Count + 1;
                    idxClsSpan += mediaSelectTable.Rows.Count;
                }

                xrTable1.Rows[idxGrpSpan].Cells[0].RowSpan = selecTable.Rows.Count + 1;
                idxGrpSpan += selecTable.Rows.Count;
            }

            // 첫 번째 행을 삭제합니다.
            if (xrTable1.Rows.Count > 0)
            {
                xrTable1.DeleteRow(xrTable1.Rows.FirstRow);
            }

            xrTable1.EndInit();
        }

        private void FontColor(string val, string maxString, XRTableRow xrTableRow)
        {
            if (double.TryParse(val, out double value))
            {

            }
            else
                value = 0;

            double targetVal = 0;


            //4. 95백분위수값 있을 때
            if (maxString != "-")
            {
                targetVal = double.Parse(maxString);

                //이상 => OPIN_MAX
                if (value > targetVal)
                {
                    //xrTableRow.Cells[4].BackColor = Color.FromArgb(234, 242, 250);
                    xrTableRow.Cells[4].ForeColor = Color.FromArgb(0, 72, 255);
                }
                else
                {
                    //xrTableRow.Cells[4].BackColor = Color.Transparent;
                    xrTableRow.Cells[4].ForeColor = Color.Black;
                }
            }
            else
            {
                //xrTableRow.Cells[4].BackColor = Color.Transparent;
                xrTableRow.Cells[4].ForeColor = Color.Black;
            }
        }

        private void xrTable1_SizeChanged(object sender, ChangeEventArgs e)
        {
            var location = xrTable1.LocationF;
            xrPanel2.LocationF = new PointF(0, location.Y + xrTable1.HeightF - 1);
        }
    }
}
