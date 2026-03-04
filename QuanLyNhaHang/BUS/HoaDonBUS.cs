using System;
using System.Collections.Generic;
using QuanLyNhaHang.DAO;
using QuanLyNhaHang.DTO;

namespace QuanLyNhaHang.BUS
{
    public class HoaDonBUS
    {
        private static HoaDonBUS instance;

        public static HoaDonBUS Instance
        {
            get
            {
                if (instance == null)
                    instance = new HoaDonBUS();
                return instance;
            }
            private set => instance = value;
        }

        private HoaDonBUS() { }
        public List<HoaDonDTO> GetAllHoaDon()
        {
            return HoaDonDAO.Instance.GetAllHoaDon();
        }

        // Tạo hóa đơn mới
        public HoaDonDTO TaoHoaDon(int nhanVienID, int banID, int loaiDat, string ghiChu, decimal tongTien, string maSoHD)
        {
            return HoaDonDAO.Instance.InsertHoaDon(nhanVienID, banID, loaiDat, ghiChu, tongTien, maSoHD);
        }

        // Lấy hóa đơn chưa thanh toán theo bàn
        public HoaDonDTO LayHoaDonChuaThanhToanTheoBan(int banID)
        {
            return HoaDonDAO.Instance.LayHoaDonChuaThanhToanTheoBan(banID);
        }

        // Thanh toán hóa đơn
        public bool ThanhToanHoaDon(int hoaDonID)
        {
            return HoaDonDAO.Instance.ThanhToanHoaDon(hoaDonID);
        }

        // Cập nhật tổng tiền hóa đơn
        public bool CapNhatTongTienHoaDon(int hoaDonID)
        {
            return HoaDonDAO.Instance.CapNhatTongTienHoaDon(hoaDonID);
        }

        public bool KiemTraConHoaDonChuaThanhToan(int banID)
        {
            return HoaDonDAO.Instance.KiemTraConHoaDonChuaThanhToan(banID);
        }
        public bool CapNhatHoaDon(int hoaDonID, int loaiDat, string ghiChu)
        {
            return HoaDonDAO.Instance.CapNhatHoaDon(hoaDonID, loaiDat, ghiChu);
        }
        public bool XoaHoaDon(int hoaDonID)
        {
            return HoaDonDAO.Instance.XoaHoaDon(hoaDonID);
        }

    }
}
