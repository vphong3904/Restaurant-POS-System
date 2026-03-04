using QuanLyNhaHang.BUS;
using QuanLyNhaHang.DAO;
using QuanLyNhaHang.DTO;
using QuanLyNhaHang.GUI;
using QuanLyNhaHang.UC.ChucNang;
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

namespace QuanLyNhaHang.UC
{
    public partial class uc_ThanhToan : UserControl
    {
        private uc_POS ucPOS;
        private frm_MainForm mainForm;
        public static uc_ThanhToan Instance;
        private BanDTO ban;
        private int selectedBanID = -1; // Biến lưu trữ BanID đã chọn
        private bool isProcessing = false;
        private HoaDonDTO hoaDonDangOrder = null;
        public int? CurrentHoaDonID { get; set; } = null;


        public uc_ThanhToan(frm_MainForm mainForm, uc_POS ucPOS)
        {
            InitializeComponent();
            // Lưu tham chiếu đến MainForm
            uc_ThanhToan.Instance = this;
            this.mainForm = mainForm;
            this.ucPOS = ucPOS;
            LayDataLoaiDat();
            txt_SoBan.Enabled = false;
        }

        private void LayDataLoaiDat()
        {
            cmb_LoaiDatHang.DataSource = LoaiDatHangBUS.Instance.GetAllLoaiDat();
            cmb_LoaiDatHang.DisplayMember = "TenLoaiDat";
            cmb_LoaiDatHang.ValueMember = "MaLoaiDat";
        }
        public void SetGhiChu(string ghiChu)
        {
            txt_GhiChu.Text = ghiChu;
        }

        public void SetLoaiDatHang(int index)
        {
            if (cmb_LoaiDatHang.Items.Count > index && index >= 0)
            {
                cmb_LoaiDatHang.SelectedIndex = index;
            }
            var hoaDon = HoaDonBUS.Instance.LayHoaDonChuaThanhToanTheoBan(ban.ID);
            if (cmb_LoaiDatHang.SelectedIndex == 1)
            {

                if (hoaDon != null)
                {
                    btn_ThanhToan.Enabled = true;
                }
                else btn_ThanhToan.Enabled = false;
                btn_DatBan.Enabled = true;
                btn_ChonBan.Enabled = true;
            }
        }

        public void ResetThanhToanNeuGioHangTrong()
        {
            var gioHang = GioHangBUS.Instance.LayGioHang();

            if (gioHang.Count == 0)
            {
                lbl_TamTinh.Text = "0 đ";
                lbl_GiamGia.Text = "0 đ";
                lbl_CanTra.Text = "0 đ";
                num_TienKhachDua.Value = 0;
                lbl_TienThoi.Text = "0 đ";
                lbl_TienThoi.ForeColor = Color.Green;
                btn_ThanhToan.Enabled = false;
                txt_GhiChu.Text = String.Empty;
            }
            else
            {
                btn_ThanhToan.Enabled = true;
            }
        }

        private void btn_XoaHet_Click(object sender, EventArgs e)
        {
            uc_GioHang.Instance.XoaTatCaMon();
            ResetThanhToanNeuGioHangTrong();
        }

        public void CapNhatTongTien()
        {
            decimal tongTienTruocGiam = uc_GioHang.Instance.TinhTongTienGoc();
            decimal tongTienSauGiam = uc_GioHang.Instance.TinhTongTien();
            decimal tongTienGiam = uc_GioHang.Instance.TinhTongGiamGia();

            lbl_TamTinh.Text = $"{tongTienTruocGiam:N0} đ";
            lbl_GiamGia.Text = $"{tongTienGiam:N0} đ";
            lbl_CanTra.Text = $"{tongTienSauGiam:N0} đ";

            TinhTienThoi();
        }

        private void TinhTienThoi()
        {
            decimal tongTien = uc_GioHang.Instance.TinhTongTien();
            decimal khachDua = num_TienKhachDua.Value;

            decimal tienThoi = khachDua - tongTien;
            if (tienThoi < 0)
            {
                lbl_TienThoi.Text = "Chưa đủ tiền!";
                lbl_TienThoi.ForeColor = Color.Red;
            }
            else
            {
                lbl_TienThoi.Text = tienThoi.ToString("N0") + " đ";
                lbl_TienThoi.ForeColor = Color.Green;
            }
        }

        private void num_TienKhachDua_ValueChanged(object sender, EventArgs e)
        {
            TinhTienThoi();
        }

        private void btn_TinhTienThua_Click(object sender, EventArgs e)
        {
            TinhTienThoi();
        }
        public void CapNhatHoaDon(int banID)
        {
            HoaDonDTO hoaDon = HoaDonBUS.Instance.LayHoaDonChuaThanhToanTheoBan(banID);

            if (hoaDon != null)
            {
                lbl_CanTra.Text = hoaDon.TongTien.ToString("N0") + " đ";
                txt_GhiChu.Text = hoaDon.GhiChu ?? String.Empty;

                // Load lại giỏ hàng trước khi thêm
                uc_GioHang.Instance?.LoadLaiGioHang(true);

                var chiTietHoaDonList = ChiTietHoaDonBUS.Instance.LayChiTietTheoHoaDon(hoaDon.ID);
                foreach (var chiTiet in chiTietHoaDonList)
                {
                    var monAn = MonAnBUS.Instance.GetMonAnByID(chiTiet.MaMonAn);
                    uc_ThanhToan.Instance.ThemMonVaoGioHang(monAn, chiTiet.SoLuong);
                }
            }
            else
            {
                HienThiMessageBox.Show("Thông báo", "Không có hóa đơn chờ thanh toán cho bàn này.", MessageBoxButtons.OK);
            }
        }


        public void ThemMonVaoGioHang(MonAnDTO monAn, int soLuong)
        {
            for (int i = 0; i < soLuong; i++)
            {
                uc_GioHang.Instance?.ThemMonSoLuong(monAn, soLuong);
            }
        }

        public void SetBan(BanDTO ban)
        {
            if (ban != null)
            {
                var khu = KhuVucBUS.Instance.GetKhuVucByID(ban.KhuVucID);
                txt_SoBan.Text = $"{khu.TenKhu} - Bàn {ban.SoBan}";
                selectedBanID = ban.ID;
                this.ban = ban;
                CapNhatTongTien();
            }
        }

        // Nút chọn bàn
        private void btn_ChonBan_Click(object sender, EventArgs e)
        {
            var ucChonBan = new uc_ChonBan(
                ChucNangChonBan.DatBan, // Chọn chế độ Đặt bàn
                (banDuocChon) =>
                {
                    this.ban = banDuocChon;
                    XuLyBanDuocChon();
                },
                mainForm,
                ucPOS
            );

            mainForm.ShowControl(ucChonBan);
        }


        private void XuLyBanDuocChon()
        {
            // Xóa giỏ hàng hiện tại để tránh dồn dữ liệu
            uc_GioHang.Instance.XoaTatCaMon();

            hoaDonDangOrder = null;
            CurrentHoaDonID = null;
            txt_GhiChu.Text = String.Empty;
            ResetThanhToanNeuGioHangTrong();

            this.selectedBanID = ban.ID;

            if (ban.TrangThai == 1)
            {
                var hoaDon = HoaDonBUS.Instance.LayHoaDonChuaThanhToanTheoBan(ban.ID);
                if (hoaDon != null)
                {
                    this.CurrentHoaDonID = hoaDon.ID;
                    txt_GhiChu.Text = hoaDon.GhiChu ?? String.Empty;
                    uc_GioHang.Instance.CapNhatGioHangVoiChiTietHoaDon(hoaDon.ID, true);
                    HienThiMessageBox.Show("Thông báo", $"Đã load món từ hóa đơn có sẵn (Mã: {hoaDon.MaSoHD})", MessageBoxButtons.OK);
                    btn_ThanhToan.Enabled = true;
                }
                else
                {
                    HienThiMessageBox.Show("Thông báo", "Không có hóa đơn chưa thanh toán cho bàn này.", MessageBoxButtons.OK);
                }
            }
            else
            {
                HienThiMessageBox.Show("Thông báo", "Bàn trống, bạn có thể bắt đầu đặt món.", MessageBoxButtons.OK);
            }

            SetBan(ban);
            CapNhatTongTien();
        }

            // Nút Đặt Bàn
        private void btn_DatBan_Click(object sender, EventArgs e)
        {
            if (isProcessing) return;
            isProcessing = true;

            try
            {
                var gioHang = GioHangBUS.Instance.LayGioHang();
                if (gioHang == null || gioHang.Count == 0 || gioHang.All(m => m.SoLuong <= 0))
                {
                    HienThiMessageBox.Show("Thông báo", "Giỏ hàng đang trống, không thể đặt bàn!", MessageBoxButtons.OK);
                    return;
                }

                if (selectedBanID == -1)
                {
                    HienThiMessageBox.Show("Thông báo", "Vui lòng chọn bàn trước khi đặt!", MessageBoxButtons.OK);
                    return;
                }

                if (cmb_LoaiDatHang.SelectedValue == null)
                {
                    HienThiMessageBox.Show("Thông báo", "Vui lòng chọn loại đặt hàng!", MessageBoxButtons.OK);
                    return;
                }

                int banID = (ban?.ID ?? selectedBanID) > 0 ? (ban?.ID ?? selectedBanID) : -1;

                int loaiDat = Convert.ToInt32(cmb_LoaiDatHang.SelectedValue);
                string ghiChu = txt_GhiChu.Text.Trim();
                int nhanVienID = 1;

                HoaDonDTO hoaDon = hoaDonDangOrder ?? HoaDonBUS.Instance.LayHoaDonChuaThanhToanTheoBan(banID);

                if (hoaDon == null)
                {
                    // Tạo mới hóa đơn
                    hoaDon = GioHangBUS.Instance.DatBan(banID, loaiDat, nhanVienID, ghiChu);
                    if (hoaDon == null)
                    {
                        HienThiMessageBox.Show("Lỗi","Đặt bàn thất bại. Vui lòng thử lại!", MessageBoxButtons.OK);
                        return;
                    }

                    HienThiMessageBox.Show("Thành công", $"Đặt bàn thành công. Mã hóa đơn: {hoaDon.MaSoHD}", MessageBoxButtons.OK);
                }
                else
                {
                    // Cập nhật hóa đơn
                    bool isUpdated = GioHangBUS.Instance.ThemMonVaoHoaDon(hoaDon.ID);
                    if (!isUpdated)
                    {
                        HienThiMessageBox.Show("Lỗi","Thêm món vào hóa đơn thất bại!", MessageBoxButtons.OK);
                        return;
                    }

                    HoaDonBUS.Instance.CapNhatHoaDon(hoaDon.ID, loaiDat, ghiChu);
                    HienThiMessageBox.Show("Thành công",$"Đã cập nhật hóa đơn: {hoaDon.MaSoHD}", MessageBoxButtons.OK);
                }

                // Hỏi tiếp tục order
                DialogResult result = HienThiMessageBox.Show("Tiếp tục", "Bạn có muốn order thêm món không?", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    hoaDonDangOrder = hoaDon;
                    btn_DatBan.Enabled = true;
                    btn_ThanhToan.Enabled = true;
                    uc_GioHang.Instance.CapNhatGioHangVoiChiTietHoaDon(hoaDon.ID, true);
                    return;
                }
            }
            finally
            {
                isProcessing = false;
            }
            ResetSauKhiDatBan();
        }


        private void ResetSauKhiDatBan()
        {
            uc_GioHang.Instance.XoaTatCaMon(); // Xóa giỏ hàng và cập nhật giao diện
            hoaDonDangOrder = null;
            txt_SoBan.Text = string.Empty;
            txt_GhiChu.Text = string.Empty;
            selectedBanID = -1;
            this.ban = null;
            ResetThanhToanNeuGioHangTrong();
            btn_DatBan.Enabled = false;
            btn_ThanhToan.Enabled = false;
        }

        // Nút Thanh Toán
        private void btn_ThanhToan_Click(object sender, EventArgs e)
        {
            int loaiDatHang = Convert.ToInt32(cmb_LoaiDatHang.SelectedValue);

            // Nếu là mang đi (loaiDatHang = 0)
            if (loaiDatHang == 0)
            {
                var gioHang = GioHangBUS.Instance.LayGioHang();
                if (gioHang == null || gioHang.Count == 0 || gioHang.All(m => m.SoLuong <= 0))
                {
                    HienThiMessageBox.Show("Thông báo", "Giỏ hàng đang trống, không thể thanh toán!", MessageBoxButtons.OK);
                    return;
                }

                if (num_TienKhachDua.Value < GioHangBUS.Instance.TinhTongTien())
                {
                    HienThiMessageBox.Show("Cảnh báo", "Số tiền khách đưa chưa đủ để thanh toán!", MessageBoxButtons.OK);
                    return;
                }

                // Sử dụng bàn ID 0 cho đơn mang đi
                int banID = 0;
                string ghiChu = txt_GhiChu.Text.Trim();
                int nhanVienID = 1;

                try
                {
                    // Tạo hóa đơn mới cho đơn mang đi và đánh dấu là đã thanh toán ngay lập tức
                    HoaDonDTO hoaDon = GioHangBUS.Instance.DatBan(banID, loaiDatHang, nhanVienID, ghiChu);

                    if (hoaDon != null)
                    {
                        // Đánh dấu hóa đơn đã thanh toán ngay lập tức
                        bool thanhToanThanhCong = HoaDonBUS.Instance.ThanhToanHoaDon(hoaDon.ID);

                        if (thanhToanThanhCong)
                        {
                            TinhTienThoi();
                            HienThiMessageBox.Show("Thành công", $"Đã tạo và thanh toán hóa đơn mang đi thành công! Mã hóa đơn: {hoaDon.MaSoHD}", MessageBoxButtons.OK);
                            frm_ReportHoaDon frm = new frm_ReportHoaDon(hoaDon.ID);
                            frm.Show();
                            // Reset sau khi thanh toán
                            uc_GioHang.Instance.XoaTatCaMon();
                            ResetThanhToanNeuGioHangTrong();
                            txt_GhiChu.Text = string.Empty;
                        }
                        else
                        {
                            HienThiMessageBox.Show("Lỗi", "Thanh toán không thành công!", MessageBoxButtons.OK);
                        }
                    }
                    else
                    {
                        HienThiMessageBox.Show("Lỗi", "Không thể tạo hóa đơn mang đi!", MessageBoxButtons.OK);
                    }
                }
                catch (Exception ex)
                {
                    HienThiMessageBox.Show("Lỗi", $"Lỗi khi thanh toán: {ex.Message}", MessageBoxButtons.OK);
                }
            }
            // Xử lý cho trường hợp tại chỗ (loaiDatHang = 1)
            else
            {
                if (this.ban == null)
                {
                    HienThiMessageBox.Show("Thông báo", "Vui lòng chọn một bàn để thanh toán.", MessageBoxButtons.OK);
                    return;
                }

                var hoaDon = HoaDonBUS.Instance.LayHoaDonChuaThanhToanTheoBan(ban.ID);
                if (hoaDon == null)
                {
                    HienThiMessageBox.Show("Thông báo", "Không có hóa đơn chưa thanh toán cho bàn này. Vui lòng chọn món và đặt hàng!", MessageBoxButtons.OK);
                    return;
                }

                if (num_TienKhachDua.Value < GioHangBUS.Instance.TinhTongTien())
                {
                    HienThiMessageBox.Show("Cảnh báo", "Số tiền khách đưa chưa đủ để thanh toán!", MessageBoxButtons.OK);
                    return;
                }

                bool thanhToanThanhCong = HoaDonBUS.Instance.ThanhToanHoaDon(hoaDon.ID);

                if (thanhToanThanhCong)
                {
                    TinhTienThoi();

                    bool conHoaDonChuaThanhToan = HoaDonBUS.Instance.KiemTraConHoaDonChuaThanhToan(ban.ID);

                    if (!conHoaDonChuaThanhToan)
                    {
                        bool capNhatBanThanhCong = BanBUS.Instance.CapNhatTrangThaiBan(ban.ID, 0);
                        if (capNhatBanThanhCong)
                        {
                            this.ban.TrangThai = 0;
                            HienThiMessageBox.Show("Thanh toán thành công! Bàn đã được đặt về trạng thái trống","Thông báo", MessageBoxButtons.OK);
                            frm_ReportHoaDon frm = new frm_ReportHoaDon(hoaDon.ID);
                            frm.Show();
                        }
                        else
                        {
                            HienThiMessageBox.Show("Thanh toán thành công! Nhưng không thể cập nhật trạng thái bàn","Thông báo", MessageBoxButtons.OK);
                        }
                    }
                    else
                    {
                        HienThiMessageBox.Show("Thanh toán thành công!", "Thông báo", MessageBoxButtons.OK);
                    }

                    uc_GioHang.Instance.XoaTatCaMon();
                    ResetThanhToanNeuGioHangTrong();
                    txt_SoBan.Text = string.Empty;
                    txt_GhiChu.Text = string.Empty;
                    selectedBanID = -1;
                    this.ban = null;
                }
                else
                {
                    HienThiMessageBox.Show("Thanh toán không thành công!", "Thông báo", MessageBoxButtons.OK);
                }
            }
        }


        private void cmb_LoaiDatHang_SelectedIndexChanged(object sender, EventArgs e)
            {
                int selectedIndex = cmb_LoaiDatHang.SelectedIndex;

                // Kiểm tra giá trị SelectedIndex
                if (selectedIndex == 1) // Tại chỗ (index = 1)
                {
                    btn_ChonBan.Enabled = true;  // Enable btn_ChonBan
                    btn_DatBan.Enabled = true;   // Enable btn_DatBan
                    btn_ThanhToan.Enabled = false; // Disable btn_ThanhToan
                }
                else if (selectedIndex == 0) // Mang đi (index = 0)
                {
                    btn_ChonBan.Enabled = false; // Disable btn_ChonBan
                    btn_DatBan.Enabled = false;  // Disable btn_DatBan
                    btn_ThanhToan.Enabled = true; // Enable btn_ThanhToan
                }
            }
        }
}