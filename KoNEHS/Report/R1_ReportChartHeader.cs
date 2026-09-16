using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

namespace KoNEHS
{
    public partial class R1_ReportChartHeader : DevExpress.XtraReports.UI.XtraReport
    {
        public R1_ReportChartHeader(string group)
        {
            InitializeComponent();

            Init_SetControl(group);

            xrTableRow_Column.Visible = false;
            xrTable_Column.LocationF = new PointF(0, 0);
        }

        private void Init_SetControl(string group)
        {
            Color MainColor = new Fn_ReportColor().TableColor(group);
            Color SubColor = new Fn_ReportColor().TableColor(group, false);

            // 컬럼 색상 적용
            Title_Group.BackColor = MainColor;
            Title_MEDIA.BackColor = MainColor;
            Title_KOR.BackColor = MainColor;
            Title_VALUE.BackColor = MainColor;
            Title_HBM1.BackColor = SubColor;
            Title_HBM2.BackColor = SubColor;
            Title_REF.BackColor = SubColor;
            Title_CHART.BackColor = SubColor;
        }
    }
}
