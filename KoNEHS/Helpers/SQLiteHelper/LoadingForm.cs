using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SQLiteHelper
{
    internal partial class LoadingForm : Form
    {
        private static LoadingForm Loading;

        /// <summary>
        /// LOADING OPEN
        /// </summary>
        internal static void OpenForm()
        {
            if (!(Loading == null)) { Loading.Close(); }
            Loading = new LoadingForm();
            Loading.Show();
        }

        /// <summary>
        /// LOADING CLOSE
        /// </summary>
        internal static void CloseForm()
        {
            if (!(Loading == null)) { Loading.Close(); }
        }

        /// <summary>
        /// LOADING TEXT 변경
        /// </summary>
        /// <param name="label_main">LOADING 제목</param>
        /// <param name="label_sub">LOADING 내용</param>
        internal static void EditText(string label_main, string label_sub)
        {
            Loading.label_Main.Text = label_main;
            Loading.label_Sub.Text = label_sub;
        }

        private LoadingForm()
        {
            InitializeComponent();

            label_Main.Text = "잠시만 기다려 주세요";
            label_Sub.Text = "Loading..";
        }
    }
}
