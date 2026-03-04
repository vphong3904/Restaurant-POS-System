using QuanLyNhaHang.BUS;
using QuanLyNhaHang.DTO;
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
    public partial class uc_MonDaDat : UserControl
    {
        private GioHangDTO monAn;
        public event EventHandler ThayDoiGioHang;
        public int MaMon => monAn.MaMonAn;

        public uc_MonDaDat()
        {
            InitializeComponent();
        }
        public void SetData(GioHangDTO monAnGio)
        {
            monAn = monAnGio;

            lbl_TenMon.Text = monAn.TenMonAn;
            CapNhatHienThi(); // cập nhật giao diện
            this.Margin = new Padding(0, 0, 0, 10); // thêm khoảng cách giữa các món
            if (uc_GioHang.Instance != null)
            {
                this.Width = uc_GioHang.Instance.GioHangPanel.ClientSize.Width;  // -10 để tránh tràn scroll ngang
            }
        }
        private void CapNhatHienThi()
        {
            txt_SoLuong.Text = monAn.SoLuong.ToString(); // Số lượng chính xác từ giỏ hàng
            txt_SoLuong.ForeColor = Color.Black;
            txt_SoLuong.FillColor = SystemColors.Control;

            decimal giaGoc = monAn.GiaGoc * monAn.SoLuong;
            decimal soTienGiam = 0;
            decimal giaSauGiam = monAn.ThanhTien;

            if (monAn.PhanTramGiam.HasValue && monAn.PhanTramGiam > 0)
            {
                soTienGiam = monAn.GiaGoc * ((decimal)monAn.PhanTramGiam / 100) * monAn.SoLuong;
            }
            else if (monAn.SoTienGiam.HasValue && monAn.SoTienGiam > 0)
            {
                soTienGiam = (decimal)monAn.SoTienGiam * monAn.SoLuong;
            }

            if (soTienGiam > 0)
            {
                lbl_Gia.Text = $"{giaGoc.ToString("N0")} đ - {soTienGiam.ToString("N0")} đ = {giaSauGiam.ToString("N0")} đ";
            }
            else
            {
                lbl_Gia.Text = $"{giaSauGiam.ToString("N0")} đ";
            }
        }


        private void btn_GiamSL_Click(object sender, EventArgs e)
        {
            if (monAn.SoLuong > 1)
            {
                GioHangBUS.Instance.GiamSoLuong(monAn.MaMonAn); // Trừ trong BUS
                CapNhatHienThi();
            }
            else
            {
                GioHangBUS.Instance.XoaMon(monAn.MaMonAn); // Xóa khỏi giỏ
                ThayDoiGioHang?.Invoke(this, EventArgs.Empty); // Gọi để uc_GioHang xóa control này
                return;
            }
            ThayDoiGioHang?.Invoke(this, EventArgs.Empty); // Cập nhật tổng tiền
        }

        private void btn_TangSL_Click(object sender, EventArgs e)
        {
            GioHangBUS.Instance.TangSoLuong(monAn.MaMonAn); // Cập nhật trong BUS
            CapNhatHienThi(); // Refresh lại UI
            ThayDoiGioHang?.Invoke(this, EventArgs.Empty); // Gọi event để cập nhật tổng tiền
        }

        private void txt_SoLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho nhập số và xóa
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txt_SoLuong_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CapNhatSoLuongTuTextBox();
                e.Handled = true;
                e.SuppressKeyPress = true; // chặn beep
                this.Parent.Focus(); // chuyển focus ra ngoài để trigger Leave
            }
        }

        private void txt_SoLuong_Leave(object sender, EventArgs e)
        {
            CapNhatSoLuongTuTextBox();
        }
        private void CapNhatSoLuongTuTextBox()
        {
            if (int.TryParse(txt_SoLuong.Text, out int soLuongMoi))
            {
                if (soLuongMoi <= 0)
                {
                    GioHangBUS.Instance.XoaMon(monAn.MaMonAn);  // Nếu số lượng <= 0, xóa món khỏi giỏ
                    this.Dispose();  // Hoặc xóa item ra khỏi control
                }
                else
                {
                    // Cập nhật số lượng món ăn
                    GioHangBUS.Instance.CapNhatSoLuong(monAn.MaMonAn, soLuongMoi);
                    monAn.SoLuong = soLuongMoi; // Cập nhật lại số lượng trong giao diện
                    CapNhatHienThi();
                }

                ThayDoiGioHang?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                // Nếu nhập không hợp lệ, trả lại giá trị cũ
                txt_SoLuong.Text = monAn.SoLuong.ToString();
            }
        }

        public void ThietLapCheDo(bool choPhepChinhSua)
        {
            btn_TangSL.Visible = choPhepChinhSua;
            btn_GiamSL.Visible = choPhepChinhSua;
            txt_SoLuong.Enabled = choPhepChinhSua;
        }
    }
}
