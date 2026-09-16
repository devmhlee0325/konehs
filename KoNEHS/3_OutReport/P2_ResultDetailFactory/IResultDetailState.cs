using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KoNEHS._3_OutReport.P2_ResultDetailFactory
{
    public interface IResultDetailState
    {
        Control CreateControl();
        void DecorateControl(Control control);
        void SetSaveButtonVisibility(SimpleButton[] editButton, SimpleButton[] saveButton);
    }
}
