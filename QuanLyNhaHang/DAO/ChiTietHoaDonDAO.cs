using QuanLyNhaHang.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyNhaHang.DAO
{
    public class ChiTietHoaDonDAO
    {
        private static ChiTietHoaDonDAO instance;

        public static ChiTietHoaDonDAO Instance
        {
            get
            {
                if (instance == null)
                    instance = new ChiTietHoaDonDAO();
                return instance;
            }
            private set => instance = value;
        }

        private ChiTietHoaDonDAO() { }

        // Lấy chi tiết hóa đơn theo HoaDonID

        public List<ChiTietHoaDonDTO> GetByHoaDonID(int hoaDonID)
        {
            List<ChiTietHoaDonDTO> list = new List<ChiTietHoaDonDTO>();

            string query = "SELECT * FROM ChiTietHoaDon WHERE HoaDonID = @HoaDonID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@HoaDonID", SqlDbType.Int) { Value = hoaDonID }
            };

            DataTable data = DataProvider.Instance.ExecuteQuery(query, parameters);

            foreach (DataRow row in data.Rows)
            {
                ChiTietHoaDonDTO chiTiet = new ChiTietHoaDonDTO(row);
                list.Add(chiTiet);
            }

            return list;
        }

        // Thêm chi tiết hóa đơn mới
        // Lấy chi tiết hóa đơn theo mã hóa đơn và mã món ăn
        public ChiTietHoaDonDTO LayChiTietHoaDonTheoMonAn(int hoaDonID, int maMonAn)
        {
            string query = "SELECT * FROM ChiTietHoaDon WHERE HoaDonID = @HoaDonID AND MaMonAn = @MaMonAn";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@HoaDonID", hoaDonID),
                new SqlParameter("@MaMonAn", maMonAn)
            };

            // Lấy dữ liệu từ cơ sở dữ liệu
            DataTable data = DataProvider.Instance.ExecuteQuery(query, parameters);

            // Nếu có dữ liệu thì chuyển nó thành DTO
            if (data.Rows.Count > 0)
            {
                DataRow row = data.Rows[0];

                // Trả về đối tượng DTO từ dữ liệu của row
                return new ChiTietHoaDonDTO(row);  // Sử dụng constructor từ DataRow
            }

            // Trả về null nếu không có kết quả
            return null;
        }


        // Thêm chi tiết hóa đơn mới
        // Cập nhật chi tiết hóa đơn
        public bool CapNhatChiTietHoaDon(ChiTietHoaDonDTO chiTiet)
        {
            string query = @"UPDATE ChiTietHoaDon 
                    SET SoLuong = @SoLuong, 
                        DonGia = @DonGia
                    WHERE ID = @ID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ID", chiTiet.ID),
                new SqlParameter("@SoLuong", chiTiet.SoLuong),
                new SqlParameter("@DonGia", chiTiet.DonGia)
            };

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);
            return result > 0;
        }

        // Thêm chi tiết hóa đơn mới - FIX: không cộng dồn số lượng mà thay thế hoàn toàn
        public bool ThemChiTietHoaDon(ChiTietHoaDonDTO chiTiet)
        {
            ChiTietHoaDonDTO existingChiTiet = LayChiTietHoaDonTheoMonAn(chiTiet.HoaDonID, chiTiet.MaMonAn);
            if (existingChiTiet != null)
            {
                // Không cộng dồn mà gán trực tiếp số lượng mới
                existingChiTiet.SoLuong = chiTiet.SoLuong;
                return CapNhatChiTietHoaDon(existingChiTiet);
            }

            string query = @"INSERT INTO ChiTietHoaDon (HoaDonID, MaMonAn, SoLuong, DonGia) 
                    VALUES (@HoaDonID, @MaMonAn, @SoLuong, @DonGia)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@HoaDonID", chiTiet.HoaDonID),
                new SqlParameter("@MaMonAn", chiTiet.MaMonAn),
                new SqlParameter("@SoLuong", chiTiet.SoLuong),
                new SqlParameter("@DonGia", chiTiet.DonGia),
            };

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);
            return result > 0;
        }

        // Xóa chi tiết hóa đơn theo ID
        public bool DeleteChiTietHoaDon(int id)
        {
            string query = "DELETE FROM ChiTietHoaDon WHERE ID = @ID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ID", SqlDbType.Int) { Value = id }
            };

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);

            return result > 0;
        }

        // Xóa tất cả chi tiết theo HoaDonID
        public bool XoaTheoHoaDon(int hoaDonID)
        {
            string query = "DELETE FROM ChiTietHoaDon WHERE HoaDonID = @HoaDonID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@HoaDonID", SqlDbType.Int) { Value = hoaDonID }
            };

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);

            return result > 0;
        }
        public bool CapNhatSoLuong(int hoaDonID, int maMonAn, int soLuongMoi)
        {
            string query = "UPDATE ChiTietHoaDon SET SoLuong = @SoLuongMoi, ThanhTien = DonGia * @SoLuongMoi WHERE HoaDonID = @HoaDonID AND MaMonAn = @MaMonAn";
            SqlParameter[] parameters = {
                new SqlParameter("@SoLuongMoi", soLuongMoi),
                new SqlParameter("@HoaDonID", hoaDonID),
                new SqlParameter("@MaMonAn", maMonAn)
            };
            return DataProvider.Instance.ExecuteNonQuery(query, parameters) > 0;
        }

    }
}
