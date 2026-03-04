using QuanLyNhaHang.DAO;
using QuanLyNhaHang.DTO;
using QuanLyNhaHang.UC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhaHang.BUS
{
    public class GioHangBUS
    {

        private static GioHangBUS instance;
        public static GioHangBUS Instance
        {
            get
            {
                if (instance == null)
                    instance = new GioHangBUS();
                return instance;
            }
        }

        private List<GioHangDTO> gioHang = new List<GioHangDTO>();

        public void ThemMon(MonAnDTO monAn, int soLuong = 1)
        {
            var item = gioHang.FirstOrDefault(m => m.MaMonAn == monAn.MaMonAn);
            if (item != null)
            {
                // Set quantity directly instead of incrementing
                item.SoLuong = soLuong;
            }
            else
            {
                decimal giaGoc = monAn.GiaGoc;
                decimal giaSauGiam = giaGoc;

                if (monAn.PhanTramGiam.HasValue && monAn.PhanTramGiam > 0)
                    giaSauGiam = giaGoc - (giaGoc * monAn.PhanTramGiam.Value / 100);
                else if (monAn.SoTienGiam.HasValue && monAn.SoTienGiam > 0)
                    giaSauGiam = giaGoc - monAn.SoTienGiam.Value;

                gioHang.Add(new GioHangDTO
                {
                    MaMonAn = monAn.MaMonAn,
                    TenMonAn = monAn.TenMonAn,
                    Gia = giaSauGiam,
                    GiaGoc = giaGoc,
                    PhanTramGiam = monAn.PhanTramGiam,
                    SoTienGiam = monAn.SoTienGiam,
                    SoLuong = soLuong
                });
            }
        }
        public void ThemMonVaoGioHang(MonAnDTO monAn)
        {
            // Kiểm tra món đã có trong giỏ chưa
            var monGioHang = gioHang.FirstOrDefault(m => m.MaMonAn == monAn.MaMonAn);

            if (monGioHang != null)
            {
                // Nếu có rồi thì tăng số lượng
                monGioHang.SoLuong++;
            }
            else
            {
                decimal giaGoc = monAn.GiaGoc;
                decimal giaSauGiam = giaGoc;

                if (monAn.PhanTramGiam.HasValue && monAn.PhanTramGiam > 0)
                    giaSauGiam = giaGoc - (giaGoc * monAn.PhanTramGiam.Value / 100);
                else if (monAn.SoTienGiam.HasValue && monAn.SoTienGiam > 0)
                    giaSauGiam = giaGoc - monAn.SoTienGiam.Value;
                // Nếu chưa có thì thêm món mới với số lượng 1
                gioHang.Add(new GioHangDTO
                {
                    MaMonAn = monAn.MaMonAn,
                    TenMonAn = monAn.TenMonAn,
                    Gia = giaSauGiam,
                    GiaGoc = giaGoc,
                    PhanTramGiam = monAn.PhanTramGiam,
                    SoTienGiam = monAn.SoTienGiam,
                    SoLuong = 1
                });
            }
        }


        public void XoaMon(int maMonAn)
        {
            gioHang.RemoveAll(m => m.MaMonAn == maMonAn);
        }

        public void TangSoLuong(int maMonAn)
        {
            var item = gioHang.FirstOrDefault(m => m.MaMonAn == maMonAn);
            if (item != null)
                item.SoLuong++;
        }

        public void GiamSoLuong(int maMonAn)
        {
            var item = gioHang.FirstOrDefault(m => m.MaMonAn == maMonAn);
            if (item != null && item.SoLuong > 1)
                item.SoLuong--;
        }

        public void CapNhatSoLuong(int maMonAn, int soLuong)
        {
            var item = gioHang.FirstOrDefault(m => m.MaMonAn == maMonAn);
            if (item != null)
            {
                item.SoLuong = soLuong;
                if (item.SoLuong <= 0)
                    gioHang.Remove(item);
            }
        }
        public List<GioHangDTO> LayGioHang() => gioHang;

        public decimal TinhTongTien() => gioHang.Sum(m => m.ThanhTien);

        // Thêm phương thức cho việc đặt bàn
        public HoaDonDTO DatBan(int banID, int loaiDat, int nhanVienID, string ghiChu)
        {
            string maSoHD = $"HD{DateTime.Now:yyyyMMddHHmmss}";
            decimal tongTien = TinhTongTien(); // Tính tổng tiền từ giỏ hàng

            // Tạo hóa đơn mới và nhận về đối tượng có ID
            HoaDonDTO hoaDon = HoaDonBUS.Instance.TaoHoaDon(nhanVienID, banID, loaiDat, ghiChu, tongTien, maSoHD);

            // Kiểm tra nếu tạo thất bại
            if (hoaDon == null || hoaDon.ID <= 0)
            {
                return null;
            }

            // Thêm chi tiết hóa đơn từ giỏ hàng
            foreach (var item in gioHang)
            {
                var chiTietHoaDon = new ChiTietHoaDonDTO(hoaDon.ID, item.MaMonAn, item.SoLuong, item.Gia);
                ChiTietHoaDonBUS.Instance.ThemChiTietHoaDon(chiTietHoaDon);  // Gọi để insert chi tiết vào DB
            }

            // Cập nhật trạng thái bàn thành 1 (đang sử dụng)
            BanBUS.Instance.CapNhatTrangThaiBan(banID, 1);

            // Xóa giỏ hàng sau khi đặt bàn
            XoaTatCa();

            return hoaDon;
        }

        public bool ThemMonVaoHoaDon(int hoaDonID)
        {
            var gioHang = LayGioHang();
            if (gioHang == null || !gioHang.Any())
            {
                return false;
            }

            bool success = true;
            foreach (var item in gioHang)
            {
                if (item.SoLuong <= 0) continue; // Skip items with invalid quantity

                var chiTiet = new ChiTietHoaDonDTO(
                    hoaDonID: hoaDonID,
                    maMonAn: item.MaMonAn,
                    soLuong: item.SoLuong,
                    donGia: item.GiaGoc
                );

                // This calls the fixed ThemChiTietHoaDon method that replaces quantities
                success &= ChiTietHoaDonDAO.Instance.ThemChiTietHoaDon(chiTiet);
            }

            if (success)
            {
                success &= HoaDonDAO.Instance.CapNhatTongTienHoaDon(hoaDonID);
            }

            return success;
        }

        public void XoaTatCa()
        {
            gioHang.Clear();
        }
    }
}
