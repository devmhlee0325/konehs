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
    public class TextBoxResultDetail : IResultDetailState
    {
        public Control CreateControl() => new TextBox();

        public void DecorateControl(Control control)
        {
            if (control is TextBox textBox)
            {
                //textBox.Dock = DockStyle.Fill;
                textBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                textBox.Margin = new Padding(5, 0, 5, 0);
                textBox.Font = new Font("맑은 고딕", 9, FontStyle.Regular);
                textBox.TextAlign = HorizontalAlignment.Left;
                textBox.BorderStyle = BorderStyle.None;
                
            }
            else if (control is Label label)
            {
                label.Dock = DockStyle.Fill;
                label.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                label.Padding = new Padding(5);
                label.Margin = new Padding(0);
                label.Font = new Font("맑은 고딕", 9, FontStyle.Regular);
                label.TextAlign = ContentAlignment.MiddleLeft;
            }
        }

        public void SetSaveButtonVisibility(SimpleButton[] editButton, SimpleButton[] saveButton)
        {
            foreach (var button in editButton)
                button.Visible = false;
            foreach (var button in saveButton)
                button.Visible = true;
        }
    }
}
