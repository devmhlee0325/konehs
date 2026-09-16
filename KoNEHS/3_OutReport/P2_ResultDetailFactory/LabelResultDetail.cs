using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KoNEHS._3_OutReport.P2_ResultDetailFactory
{
    public class LabelResultDetail : IResultDetailState
    {
        public Control CreateControl() => new Label();

        public void DecorateControl(Control control)
        {
            if (control is Label label)
            {
                label.Dock = DockStyle.Fill;
                label.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                label.Padding = new Padding(5);
                label.Margin = new Padding(0);
                label.Font = new Font("맑은 고딕", 9, FontStyle.Regular);
                label.TextAlign = ContentAlignment.MiddleLeft;
                label.AutoSize = true;
                label.AutoEllipsis = true;
            }
        }

        public void SetSaveButtonVisibility(SimpleButton[] editButton, SimpleButton[] saveButton)
        {
            foreach (var button in editButton)
                button.Visible = true;
            foreach (var button in saveButton)
                button.Visible = false;
        }
    }
}
