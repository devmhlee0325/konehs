using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.XtraReports.UI;

namespace KHBM.Helpers
{
    public class XRTableCellSpan
    {

        public void ColumnSpan(XRTableRow xrRow, XRTableCell baseCell, XRTableCell mergeCell)
        {
            ColumnSpan(xrRow, baseCell, new XRTableCell[] { mergeCell });
        }
        public void ColumnSpan(XRTableRow xrRow, XRTableCell baseCell, XRTableCell[] mergeCells)
        {
            foreach (var item in mergeCells)
            {
                baseCell.WidthF += item.WidthF;
                item.WidthF = 0;
                item.Visible = false;
            }
        }

        public XRTableCell RowSpanSameCells(XRTableCell baseCell, XRTableCell mergeCell)
        {
            XRTableCell newBaseCell = null;
            if (baseCell != null && baseCell.Text.Equals(mergeCell.Text))
            {
                baseCell.RowSpan += 1;
                mergeCell.Text = string.Empty;
                newBaseCell = baseCell;
            }
            else
            {
                newBaseCell = mergeCell;
            }
            return newBaseCell;
        }

    }
}
