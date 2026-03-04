using QuanLyNhaHang.BUS;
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
    public partial class uc_Ban : UserControl
    {
        public static uc_Ban Instance { get; private set; }
        public frm_MainForm mainForm;
        public uc_POS ucPOS;
        public uc_Ban(frm_MainForm mainForm, uc_POS ucPOS)
        {
            InitializeComponent();
            Instance = this;
            this.mainForm = mainForm;
            this.ucPOS = ucPOS;
            ShowGioHangToPanel();
            ShowChonBanToPanel();
            PanelBan = false;
        }

        public static bool PanelBan
        {
            get => Instance.pnl_Right.Visible;
            set => Instance.pnl_Right.Visible = value;
        }


        public void ShowChonBanToPanel()
        {
            // Tạo thể hiện của uc_ChonBan, truyền vào các tham số cần thiết
            uc_ChonBan ucChonBan = new uc_ChonBan();
            pnl_Left.Controls.Clear();
            pnl_Left.Controls.Add(ucChonBan);
            ucChonBan.Dock = DockStyle.Fill;
        }

        public void ShowGioHangToPanel()
        {
            // Đảm bảo rằng uc_GioHang là đối tượng của UserControl
            uc_GioHang ucGioHang = uc_GioHang.Instance;
            uc_GioHang.Instance.LoadLaiGioHang(false);
            pnl_HoaDon.Controls.Clear();
            pnl_HoaDon.Controls.Add(ucGioHang);
            ucGioHang.Dock = DockStyle.Fill;
            txt_TongTienGoc.Enabled = false;
            txt_TongSauGiam.Enabled = false;
            txt_TongGiamGia.Enabled = false;
        }
        public void CapNhatThongTinBan(int soBan, string maHoaDon)
        {
            lbl_Ban.Text = $"Bàn {soBan}";
            lbl_MaHD.Text = $"Mã Hóa Đơn: {maHoaDon}";
            txt_TongTienGoc.Text = $"{uc_GioHang.Instance.TinhTongTienGoc():N0} đ";
            txt_TongSauGiam.Text = $"={uc_GioHang.Instance.TinhTongTien():N0} đ";
            txt_TongGiamGia.Text = $"-{uc_GioHang.Instance.TinhTongGiamGia():N0} đ";
        }

        private void btn_ThanhToan_Click(object sender, EventArgs e)
        {
            string banText = lbl_Ban.Text;
            if (string.IsNullOrEmpty(banText) || !banText.Contains("Bàn "))
            {
                MessageBox.Show("Vui lòng chọn bàn trước khi thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string banNumber = banText.Replace("Bàn ", "");
            int soBan;
            if (!int.TryParse(banNumber, out soBan))
            {
                MessageBox.Show("Số bàn không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var ban = BanBUS.Instance.GetBanBySoBan(soBan);
            if (ban == null)
            {
                MessageBox.Show("Không tìm thấy thông tin bàn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var hoaDon = HoaDonBUS.Instance.LayHoaDonChuaThanhToanTheoBan(ban.ID);
            if (hoaDon == null)
            {
                MessageBox.Show("Bàn này chưa có hóa đơn cần thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var ucPOS = new uc_POS(mainForm);
            mainForm.ShowControl(ucPOS);
            ucPOS.TraVeBanDaChon(ban);
        }
    }
}
