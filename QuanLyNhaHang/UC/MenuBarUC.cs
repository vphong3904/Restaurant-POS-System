using QuanLyNhaHang.GUI;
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
    public partial class MenuBarUC : UserControl
    {
        public MenuBarUC()
        {
            InitializeComponent();
        }
        private void guna2Button6_Click(object sender, EventArgs e)
        {
            frm_LoginForm login = new frm_LoginForm();
            login.Show();
            ParentForm.Hide();
        }

        private void MenuBar_Load(object sender, EventArgs e)
        {

        }

        private void btn_DangXuat_Click(object sender, EventArgs e)
        {
            frm_LoginForm login = new frm_LoginForm();
            login.Show();
            ParentForm.Hide();
        }
    }
}
