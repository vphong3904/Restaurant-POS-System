using QuanLyNhaHang.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyNhaHang.DAO
{
    public class TaiKhoanDAO
    {
        private static TaiKhoanDAO instance;
        public static TaiKhoanDAO Instance
        {
            get
            {
                if (instance == null)
                    instance = new TaiKhoanDAO();
                return instance;
            }
        }

        private TaiKhoanDAO() { }

        public List<TaiKhoanDTO> GetAllTaiKhoan()
        {
            List<TaiKhoanDTO> list = new List<TaiKhoanDTO>();
            string query = "SELECT * FROM TaiKhoan";
            DataTable data = DataProvider.Instance.ExecuteQuery(query);

            foreach (DataRow row in data.Rows)
            {
                TaiKhoanDTO taiKhoan = new TaiKhoanDTO(row);
                list.Add(taiKhoan);
            }

            return list;
        }

        public bool InsertTaiKhoan(string email, string matKhau, string tenHienThi, string avatar, int loaiTaiKhoan,int trangThai)
        {
            string query = @"INSERT INTO TaiKhoan (Email, MatKhau, TenHienThi, Avatar, LoaiTaiKhoan, TrangThai)
                             VALUES (@Email, @MatKhau, @TenHienThi, @Avatar, @LoaiTaiKhoan, @trangThai)";

            SqlParameter[] parameters =
            {
                new SqlParameter("@Email", email),
                new SqlParameter("@MatKhau", matKhau),
                new SqlParameter("@TenHienThi", tenHienThi),
                new SqlParameter("@Avatar", avatar),
                new SqlParameter("@LoaiTaiKhoan", loaiTaiKhoan),
                new SqlParameter("@TrangThai", trangThai)
            };

            return DataProvider.Instance.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool UpdateTaiKhoan(int id, string email, string matKhau, string tenHienThi, string avatar, int loaiTaiKhoan, int trangThai)
        {
            string query = @"UPDATE TaiKhoan 
                             SET Email = @Email, MatKhau = @MatKhau, TenHienThi = @TenHienThi, 
                                 Avatar = @Avatar, LoaiTaiKhoan = @LoaiTaiKhoan, TrangThai = @TrangThai 
                             WHERE ID = @ID";

            SqlParameter[] parameters =
            {
                new SqlParameter("@Email", email),
                new SqlParameter("@MatKhau", matKhau),
                new SqlParameter("@TenHienThi", tenHienThi),
                new SqlParameter("@Avatar", avatar),
                new SqlParameter("@LoaiTaiKhoan", loaiTaiKhoan),
                new SqlParameter("@TrangThai", trangThai),
                new SqlParameter("@ID", id)
            };

            return DataProvider.Instance.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteTaiKhoan(int id)
        {
            string query = "DELETE FROM TaiKhoan WHERE ID = @ID";
            SqlParameter[] parameters =
            {
                new SqlParameter("@ID", id)
            };

            return DataProvider.Instance.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool KiemTraTonTai(string email)
        {
            string query = "SELECT COUNT(*) FROM TaiKhoan WHERE Email = @Email";
            SqlParameter[] parameters =
            {
                new SqlParameter("@Email", email)
            };

            int count = (int)DataProvider.Instance.ExecuteScalar(query, parameters);
            return count > 0;
        }

        public TaiKhoanDTO KiemTraDangNhap(string email, string matKhau)
        {
            string query = "SELECT * FROM TaiKhoan WHERE Email = @Email";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Email", email)
            };

            DataTable result = DataProvider.Instance.ExecuteQuery(query, parameters);

            if (result.Rows.Count == 0)
                return null;

            TaiKhoanDTO taiKhoan = new TaiKhoanDTO(result.Rows[0]);

            if (taiKhoan.MatKhau != matKhau)
                return null;

            return taiKhoan;
        }


        public bool DoiMatKhau(int id, string matKhauMoi)
        {
            string query = "UPDATE TaiKhoan SET MatKhau = @MatKhauMoi WHERE ID = @ID";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MatKhauMoi", matKhauMoi),
                new SqlParameter("@ID", id)
            };

            return DataProvider.Instance.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}
