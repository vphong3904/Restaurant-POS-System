using QuanLyNhaHang.DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhaHang.DAO
{
    public class HoaDonDAO
    {
        private static HoaDonDAO instance;

        public static HoaDonDAO Instance
        {
            get
            {
                if (instance == null)
                    instance = new HoaDonDAO();
                return instance;
            }
            private set => instance = value;
        }

        private HoaDonDAO() { }

        public List<HoaDonDTO> GetAllHoaDon()
        {
            List<HoaDonDTO> hoaDonList = new List<HoaDonDTO>();

            string query = "SELECT * FROM HoaDon";

            DataTable data = DataProvider.Instance.ExecuteQuery(query);

            foreach (DataRow row in data.Rows)
            {
                HoaDonDTO hoaDon = new HoaDonDTO(row);
                hoaDonList.Add(hoaDon);
            }

            return hoaDonList;
        }

        // Tạo hóa đơn mới khi khách chọn bàn
        public HoaDonDTO InsertHoaDon(int nhanVienID, int banID, int loaiDat, string ghiChu, decimal tongTien, string maSoHD)
        {
            // Kiểm tra xem bàn đã có hóa đơn chưa thanh toán hay chưa
            if (KiemTraConHoaDonChuaThanhToan(banID))
            {
                throw new Exception("Bàn này đã có hóa đơn chưa thanh toán. Vui lòng xử lý hóa đơn hiện tại trước khi tạo mới.");
            }

            string query = @"INSERT INTO HoaDon (MaSoHD, NhanVienID, BanID, LoaiDat, NgayLap, TongTien, GhiChu, TrangThai)
                    OUTPUT INSERTED.ID
                    VALUES (@MaSoHD, @NhanVienID, @BanID, @LoaiDat, GETDATE(), @TongTien, @GhiChu, 0)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaSoHD", maSoHD),
                new SqlParameter("@NhanVienID", nhanVienID),
                new SqlParameter("@BanID", banID),
                new SqlParameter("@LoaiDat", loaiDat),
                new SqlParameter("@TongTien", tongTien),
                new SqlParameter("@GhiChu", string.IsNullOrEmpty(ghiChu) ? DBNull.Value : (object)ghiChu)
            };

            object result = DataProvider.Instance.ExecuteScalar(query, parameters);

            if (result != null)
            {
                int id = Convert.ToInt32(result);
                return new HoaDonDTO(
                    id,
                    maSoHD,
                    nhanVienID,
                    banID,
                    loaiDat,
                    DateTime.Now,
                    null,
                    tongTien,
                    ghiChu,
                    0);
            }

            return null;
        }

        public bool KiemTraConHoaDonChuaThanhToan(int banID)
        {
            string query = "SELECT COUNT(*) FROM HoaDon WHERE BanID = @BanID AND TrangThai = 0";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@BanID", banID)
            };

            object result = DataProvider.Instance.ExecuteScalar(query, parameters);

            return Convert.ToInt32(result) > 0;
        }


        // Lấy hóa đơn chưa thanh toán theo bàn
        public HoaDonDTO LayHoaDonChuaThanhToanTheoBan(int banID)
        {
            string query = @"SELECT * FROM HoaDon 
                           WHERE BanID = @BanID AND TrangThai = 0";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@BanID", banID)
            };

            DataTable data = DataProvider.Instance.ExecuteQuery(query, parameters);

            if (data.Rows.Count > 0)
                return new HoaDonDTO(data.Rows[0]);

            return null;
        }
        public bool XoaHoaDon(int hoaDonID)
        {
            // Xóa chi tiết hóa đơn trước
            string queryChiTiet = "DELETE FROM ChiTietHoaDon WHERE HoaDonID = @HoaDonID";
            SqlParameter[] paramChiTiet = new SqlParameter[]
            {
                new SqlParameter("@HoaDonID", hoaDonID)
            };
            DataProvider.Instance.ExecuteNonQuery(queryChiTiet, paramChiTiet);

            // Xóa hóa đơn
            string queryHoaDon = "DELETE FROM HoaDon WHERE ID = @HoaDonID";
            SqlParameter[] paramHoaDon = new SqlParameter[]
            {
                new SqlParameter("@HoaDonID", hoaDonID)
            };

            int rowsAffected = DataProvider.Instance.ExecuteNonQuery(queryHoaDon, paramHoaDon);
            return rowsAffected > 0;
        }

        // Thanh toán hóa đơn
        public bool ThanhToanHoaDon(int hoaDonID)
        {
            try
            {
                string query = @"UPDATE HoaDon 
                               SET TrangThai = 1, GioThanhToan = @GioThanhToan 
                               WHERE ID = @HoaDonID;
                               
                               DECLARE @BanID INT;
                               SELECT @BanID = BanID FROM HoaDon WHERE ID = @HoaDonID;
                               
                               UPDATE Ban 
                               SET TrangThai = 0 
                               WHERE ID = @BanID;";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@HoaDonID", hoaDonID),
                    new SqlParameter("@GioThanhToan", DateTime.Now)
                };

                int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);
                return result > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi thanh toán hóa đơn: " + ex.Message);
            }
        }

        // Cập nhật thông tin hóa đơn (ghi chú, loại đặt...)
        public bool CapNhatHoaDon(int hoaDonID, int loaiDat, string ghiChu)
        {
            string query = @"UPDATE HoaDon SET LoaiDat = @LoaiDat, GhiChu = @GhiChu WHERE ID = @HoaDonID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@HoaDonID", hoaDonID),
                new SqlParameter("@LoaiDat", loaiDat),
                new SqlParameter("@GhiChu", string.IsNullOrEmpty(ghiChu) ? DBNull.Value : (object)ghiChu)
            };

            return DataProvider.Instance.ExecuteNonQuery(query, parameters) > 0;
        }


        // Cập nhật tổng tiền hóa đơn
        public bool CapNhatTongTienHoaDon(int hoaDonID)
        {
            string query = @"UPDATE HoaDon
                     SET TongTien = (
                         SELECT SUM(SoLuong * DonGia)
                         FROM ChiTietHoaDon
                         WHERE HoaDonID = @HoaDonID
                     )
                     WHERE ID = @HoaDonID";

            SqlParameter[] parameters = {
                new SqlParameter("@HoaDonID", hoaDonID)
            };

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);
            return result > 0;
        }

    }
}
