using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Diagnostics;

namespace KoNEHS
{
    public partial class FS_ButtonArea : Form
    {
        public FS_ButtonArea()
        {
            InitializeComponent();
        }

        private void FS_ButtonArea_Load(object sender, EventArgs e)
        {
            Trace.WriteLine("===== Trace Start =====");
            Trace.WriteLine("123");
            Trace.WriteLine("===== Trace End =====");
        }
    }
}
