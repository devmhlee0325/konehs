using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

using System.Data;
using DevExpress.XtraCharts;
using System.Windows.Forms;

namespace KoNEHS
{
    public partial class R1_ReportChart : DevExpress.XtraReports.UI.XtraReport
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private DataTable dt { get; set; }

        const string S_VALUE = "측정결과";
        const string S_HBM1 = "HBM Ⅰ";
        const string S_HBM2 = "HBM Ⅱ";
        const string S_REF = "참고값";
        const string S_MAXVALUE = "최대값";

        public R1_ReportChart(DataRow row)
        {
            InitializeComponent();

            dt = new DataTable();
            for(int column = 0; column < row.Table.Columns.Count; column++)
            {
                dt.Columns.Add(row.Table.Columns[column].ColumnName, typeof(string));
            }
            dt.Rows.Add(row.ItemArray);

            InitView();
        }

        private void InitView()
        {
            // 테이블 색상 설정
            Set_TableColor();

            // 차트 설정
            Set_ChartView();

            // 개행 설정
            xrCell_DETAIL.BeforePrint += DevExpressHelper.Report.ExportHelper.XRLabel_BeforePrintEvent;
        }

        private void Set_ChartView()
        {
            xrChart1.Controls.Clear();            

            string[] SeriesGroup = new string[] { S_VALUE, S_HBM1, S_HBM2, S_REF, S_MAXVALUE };            

            double[] dataA = new double[SeriesGroup.Length]; // 측정결과
            double[] dataB = new double[SeriesGroup.Length]; // HBM1
            double[] dataC = new double[SeriesGroup.Length]; // HBM2
            double[] dataD = new double[SeriesGroup.Length]; // 참고값
            double[] dataE = new double[SeriesGroup.Length]; // 최대값

            //Series GroupA = new Series(S_VALUE, ViewType.Bar);
            //Series GroupB = new Series(S_HBM1, ViewType.Bar);
            //Series GroupC = new Series(S_HBM2, ViewType.Bar);
            //Series GroupD = new Series(S_REF, ViewType.Bar);
            //Series GroupE = new Series(S_MAXVALUE, ViewType.Bar);
            Series GroupAll = new Series();

            if (dt.Rows[0]["VAL"].ToString() != "" && dt.Rows[0]["VAL"].ToString() != "-")
                dataA[0] = double.Parse(dt.Rows[0]["VAL"].ToString());
            else
                dataA[0] = 0;

            if (dt.Rows[0]["STD_HBM1"].ToString() != "" && dt.Rows[0]["STD_HBM1"].ToString() != "-")
                dataB[1] = double.Parse(dt.Rows[0]["STD_HBM1"].ToString());
            else
                dataB[1] = 0;

            if (dt.Rows[0]["STD_HBM2"].ToString() != "" && dt.Rows[0]["STD_HBM2"].ToString() != "-")
                dataC[2] = double.Parse(dt.Rows[0]["STD_HBM2"].ToString());
            else
                dataC[2] = 0;

            if (dt.Rows[0]["STD_REF"].ToString() != "" && dt.Rows[0]["STD_REF"].ToString() != "-")
                dataD[3] = double.Parse(dt.Rows[0]["STD_REF"].ToString());
            else
                dataD[3] = 0;

            if (dt.Rows[0]["STD_MAX"].ToString() != "" && dt.Rows[0]["STD_MAX"].ToString() != "-")
                dataE[4] = double.Parse(dt.Rows[0]["STD_MAX"].ToString());
            else
                dataE[4] = 0;

            for (int cnt = 0; cnt < SeriesGroup.Length; cnt++)
            {                
                //GroupA.Points.Add(new SeriesPoint(SeriesGroup[cnt], dataA[cnt]));                
                //GroupB.Points.Add(new SeriesPoint(SeriesGroup[cnt], dataB[cnt]));                
                //GroupC.Points.Add(new SeriesPoint(SeriesGroup[cnt], dataC[cnt]));                
                //GroupD.Points.Add(new SeriesPoint(SeriesGroup[cnt], dataD[cnt]));
                //GroupE.Points.Add(new SeriesPoint(SeriesGroup[cnt], dataE[cnt]));

                GroupAll.Points.Add(new SeriesPoint(SeriesGroup[cnt], dataA[cnt]));
                GroupAll.Points.Add(new SeriesPoint(SeriesGroup[cnt], dataB[cnt]));
                GroupAll.Points.Add(new SeriesPoint(SeriesGroup[cnt], dataC[cnt]));
                GroupAll.Points.Add(new SeriesPoint(SeriesGroup[cnt], dataD[cnt]));
                GroupAll.Points.Add(new SeriesPoint(SeriesGroup[cnt], dataE[cnt]));
            }

            //xrChart1.Series.Add(GroupA);
            //xrChart1.Series.Add(GroupB);
            //xrChart1.Series.Add(GroupC);
            //xrChart1.Series.Add(GroupD);
            //xrChart1.Series.Add(GroupE);
            xrChart1.Series.Add(GroupAll);
            xrChart1.AnchorVertical = VerticalAnchorStyles.Both;
        }

        private void Set_TableColor()
        {
            // MTRL_CLS_B 의 종류마다 Table 색상 변경
            Color MainColor = new Fn_ReportColor().TableColor(dt.Rows[0]["MTRL_CLS_B"].ToString(), true);
            Color SubColor = new Fn_ReportColor().TableColor(dt.Rows[0]["MTRL_CLS_B"].ToString(), false);

            // 컬럼 색상 적용
            //Title_Group.BackColor = MainColor;
            Title_MEDIA.BackColor = MainColor;
            Title_KOR.BackColor = MainColor;
            Title_VALUE.BackColor = MainColor;
            Title_HBM1.BackColor = SubColor;
            Title_HBM2.BackColor = SubColor;
            Title_REF.BackColor = SubColor;
            Title_CHART.BackColor = SubColor;

            // 셀 색상 적용
            xrCell_MEDIA.BorderColor = MainColor;
            xrCell_KOR.BorderColor = MainColor;
            xrCell_VALUE.BorderColor = MainColor;
            xrCell_HBM1.BorderColor = MainColor;
            xrCell_HBM2.BorderColor = MainColor;
            xrCell_REF.BorderColor = MainColor;
            //xrCell_DETAIL.BorderColor = SubColor;
            //xrChart1.BorderColor = SubColor;

            xrTableRow_Data.BorderColor = SubColor;
        }
    }
}
