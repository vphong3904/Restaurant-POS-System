using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyNhaHang.BUS;
using QuanLyNhaHang.DAO;
using QuanLyNhaHang.DTO;
using QuanLyNhaHang.GUI;
using QuanLyNhaHang.UC;
using System.Text.RegularExpressions;

namespace QuanLyNhaHang.GUI
{
    public partial class frm_LoginForm : Form
    {
        public frm_LoginForm()
        {
            InitializeComponent();
            btn_HideShow.Image = Properties.Resources.hide__1_;
            
            
        }

        private void btn_HideShow_Click(object sender, EventArgs e)
        {
            if (txt_Password.PasswordChar == '\u25CF') // Nếu đang ẩn
            {
                txt_Password.PasswordChar = '\0'; // Hiện mật khẩu
                btn_HideShow.Image = Properties.Resources.visible; // Đổi icon mắt mở
            }
            else // Nếu đang hiện
            {
                txt_Password.PasswordChar = '\u25CF'; // Ẩn mật khẩu
                btn_HideShow.Image = Properties.Resources.hide__1_; // Đổi icon mắt đóng
            }
        }

        private void btn_LogIn_Click(object sender, EventArgs e)
        {
            string email = txt_Username.Text.Trim();
            string password = txt_Password.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Email không được để trống!\nVui lòng nhập Email!");
                txt_Username.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Mật khẩu không được để trống!\nVui lòng nhập mật khẩu!");
                txt_Password.Focus();
                return;
            }
            string emailPattern = @"^[a-zA-Z0-9]+@[a-zA-Z0-9]+\.[a-zA-Z]{2,}$";
            if (!Regex.IsMatch(email, emailPattern))
            {
                MessageBox.Show("Định dạng email không hợp lệ! Vui lòng nhập email có định dạng hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra đăng nhập
            TaiKhoanDTO taiKhoan = TaiKhoanBUS.Instance.KiemTraDangNhap(email, password);
            if (taiKhoan == null)
            {
                MessageBox.Show("Email hoặc mật khẩu không đúng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (taiKhoan.TrangThai == 1)
            {
                MessageBox.Show("Tài khoản của bạn đã bị khóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            frm_MainForm mainForm = new frm_MainForm();
            mainForm.WindowState = this.WindowState;
            if (this.WindowState != FormWindowState.Maximized)
                mainForm.Size = this.Size;
            mainForm.Show();
            this.Hide();
        }
    }
}
