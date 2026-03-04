using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhaHang.UC
{
    public partial class HeaderControl : UserControl
    {
        public HeaderControl()
        {
            InitializeComponent();
        }

        private void btn_Minimize_Click(object sender, EventArgs e)
        {
            ParentForm.WindowState = FormWindowState.Minimized;
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_Maximize_Click(object sender, EventArgs e)
        {
            if (ParentForm.WindowState == FormWindowState.Normal)
            {
                ParentForm.WindowState = FormWindowState.Maximized; // Phóng to toàn màn hình
            }
            else
            {
                ParentForm.WindowState = FormWindowState.Normal; // Trả về kích thước ban đầu
            }
        }

        private void btn_Minimize_MouseLeave(object sender, EventArgs e)
        {
            btn_Minimize.BackColor = Color.FromArgb(0, 0, 0);
        }

        private void btn_Maximize_MouseLeave(object sender, EventArgs e)
        {
            btn_Minimize.BackColor = Color.FromArgb(0, 0, 0);
        }

        private void btn_Close_MouseLeave(object sender, EventArgs e)
        {
            btn_Minimize.BackColor = Color.FromArgb(0, 0, 0);
        }

        private void btn_Minimize_MouseEnter(object sender, EventArgs e)
        {
            btn_Minimize.BackColor = Color.FromArgb(170, 170, 170);
        }

        private void btn_Maximize_MouseEnter(object sender, EventArgs e)
        {
            btn_Minimize.BackColor = Color.FromArgb(170, 170, 170);
        }

        private void btn_Close_MouseEnter(object sender, EventArgs e)
        {
            btn_Minimize.BackColor = Color.FromArgb(170, 170, 170);
        }

        private void tlp_ToolComboBox_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
