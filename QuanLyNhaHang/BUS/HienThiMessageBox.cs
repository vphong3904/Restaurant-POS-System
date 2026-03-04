using QuanLyNhaHang.GUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhaHang.BUS
{
    public static class HienThiMessageBox
    {
        public static DialogResult Show(string title, string message, MessageBoxButtons buttons)
        {
            frm_MessageBox frm = new frm_MessageBox();
            frm.SetData(title, message, buttons);
            return frm.ShowDialog();
        }
    }
}
