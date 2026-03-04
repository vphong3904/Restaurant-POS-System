using QuanLyNhaHang.BUS;
using QuanLyNhaHang.DTO;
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
    public partial class uc_POS : UserControl
    {
        private uc_ThanhToan ucThanhToan;
        private BanDTO ban;
        private frm_MainForm mainForm;
        public uc_POS(frm_MainForm mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
            ucThanhToan = new uc_ThanhToan(mainForm, this);
            // Add ucThanhToan to pnl_Right or another container
            pnl_Right.Controls.Add(ucThanhToan);
            ucThanhToan.Dock = DockStyle.Fill;
        }

        private void uc_POS_Load(object sender, EventArgs e)
        {
            int width = this.ClientSize.Width;
            int height = this.ClientSize.Height;

            pnl_Left.Width = (int)(width * 0.7); // 70% chiều ngang
            pnl_Left.Height = height;
            pnl_Left.Location = new Point(0, 0);

            pnl_Right.Width = width - pnl_Left.Width;
            pnl_Right.Height = height;
            pnl_Right.Location = new Point(pnl_Left.Right, 0);
        }

        private void uc_POS_Resize(object sender, EventArgs e)
        {
            uc_POS_Load(sender,e);
        }
        public void CapNhatThongTinThanhToan(BanDTO ban, HoaDonDTO hoaDon)
        {
            ucThanhToan.SetBan(ban);
            ucThanhToan.CurrentHoaDonID = hoaDon.ID;
            ucThanhToan.CapNhatTongTien();
            if (!string.IsNullOrEmpty(hoaDon.GhiChu))
            {
                ucThanhToan.SetGhiChu(hoaDon.GhiChu);
            }

            ucThanhToan.SetLoaiDatHang(1);
        }
        public void TraVeBanDaChon(BanDTO ban)
        {
            this.ban = ban;
            var hoaDon = HoaDonBUS.Instance.LayHoaDonChuaThanhToanTheoBan(ban.ID);
            if (hoaDon != null)
            {
                ucThanhToan.SetBan(ban);
                ucThanhToan.CurrentHoaDonID = hoaDon.ID;
                uc_GioHang.Instance.CapNhatGioHangVoiChiTietHoaDon(hoaDon.ID, true);
                ucThanhToan.CapNhatTongTien();
                ucThanhToan.SetLoaiDatHang(1);
                if (!string.IsNullOrEmpty(hoaDon.GhiChu))
                {
                    ucThanhToan.SetGhiChu(hoaDon.GhiChu);
                }
            }
            else
            {
                ucThanhToan.SetBan(ban);
                ucThanhToan.CapNhatTongTien();
                ucThanhToan.SetLoaiDatHang(1);
                HienThiMessageBox.Show("Bạn có thể bắt đầu đặt món", "Thông báo", MessageBoxButtons.OK);
            }
        }
    }
}
