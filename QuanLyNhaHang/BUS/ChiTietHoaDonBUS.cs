using QuanLyNhaHang.DAO;
using QuanLyNhaHang.DTO;
using System.Collections.Generic;

namespace QuanLyNhaHang.BUS
{
    public class ChiTietHoaDonBUS
    {
        private static ChiTietHoaDonBUS instance;

        public static ChiTietHoaDonBUS Instance
        {
            get
            {
                if (instance == null)
                    instance = new ChiTietHoaDonBUS();
                return instance;
            }
            private set => instance = value;
        }

        private ChiTietHoaDonBUS() { }

        // Lấy chi tiết hóa đơn theo HoaDonID
        public List<ChiTietHoaDonDTO> LayChiTietTheoHoaDon(int hoaDonID)
        {
            return ChiTietHoaDonDAO.Instance.GetByHoaDonID(hoaDonID);
        }
        public ChiTietHoaDonDTO LayChiTietHoaDonTheoMonAn(int hoaDonID, int maMonAn)
        {
            // Gọi DAO để lấy chi tiết hóa đơn
            return ChiTietHoaDonDAO.Instance.LayChiTietHoaDonTheoMonAn(hoaDonID, maMonAn);
        }
        // Thêm chi tiết hóa đơn
        public bool ThemChiTietHoaDon(ChiTietHoaDonDTO chiTiet)
        {
            return ChiTietHoaDonDAO.Instance.ThemChiTietHoaDon(chiTiet);
        }
        // Cập nhật chi tiết
        public bool CapNhatChiTietHoaDon(ChiTietHoaDonDTO chiTiet)
        {
            return ChiTietHoaDonDAO.Instance.CapNhatChiTietHoaDon(chiTiet);
        }

        // Xóa chi tiết hóa đơn theo ID
        public bool XoaChiTiet(int id)
        {
            return ChiTietHoaDonDAO.Instance.DeleteChiTietHoaDon(id);
        }

        // Xóa tất cả chi tiết theo HoaDonID
        public bool XoaTatCaTheoHoaDon(int hoaDonID)
        {
            return ChiTietHoaDonDAO.Instance.XoaTheoHoaDon(hoaDonID);
        }
        public bool CapNhatSoLuong(int hoaDonID, int maMonAn, int soLuongMoi)
        {
            return ChiTietHoaDonDAO.Instance.CapNhatSoLuong(hoaDonID, maMonAn, soLuongMoi);
        }
    }
}
