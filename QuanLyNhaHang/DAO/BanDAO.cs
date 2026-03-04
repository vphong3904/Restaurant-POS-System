using QuanLyNhaHang.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyNhaHang.DAO
{
    public class BanDAO
    {
        private static BanDAO instance;

        public static BanDAO Instance
        {
            get
            {
                if (instance == null)
                    instance = new BanDAO();
                return instance;
            }
            private set => instance = value;
        }

        private BanDAO() { }

        public List<BanDTO> GetAll()
        {
            List<BanDTO> list = new List<BanDTO>();
            string query = "SELECT * FROM Ban";
            DataTable data = DataProvider.Instance.ExecuteQuery(query);

            foreach (DataRow row in data.Rows)
            {
                list.Add(new BanDTO(row));
            }

            return list;
        }
        public BanDTO GetBanBySoBan(int soBan)
        {
            string query = "SELECT * FROM Ban WHERE SoBan = @SoBan";
            SqlParameter[] parameters = {
                new SqlParameter("@SoBan", SqlDbType.Int) { Value = soBan }
            };

            DataTable data = DataProvider.Instance.ExecuteQuery(query, parameters);

            if (data.Rows.Count > 0)
            {
                return new BanDTO(data.Rows[0]);
            }

            return null;
        }
        public List<BanDTO> GetBanByKhuVuc(int khuVucID)
        {
            List<BanDTO> list = new List<BanDTO>();
            string query = "SELECT * FROM Ban WHERE KhuVucID = @KhuVucID";
            SqlParameter[] parameters = {
                new SqlParameter("@KhuVucID", SqlDbType.Int) { Value = khuVucID }
            };
            DataTable data = DataProvider.Instance.ExecuteQuery(query, parameters);
            foreach (DataRow row in data.Rows)
            {
                list.Add(new BanDTO(row));
            }
            return list;
        }

        public int GetKhuVucIDByTenKhu(string tenKhu)
        {
            string query = "SELECT ID FROM KhuVuc WHERE TenKhu = @TenKhu";

            // Sử dụng mảng SqlParameter[] để khai báo tham số
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@TenKhu", SqlDbType.NVarChar) { Value = tenKhu }
            };

            DataTable data = DataProvider.Instance.ExecuteQuery(query, parameters);

            if (data.Rows.Count > 0)
            {
                return (int)data.Rows[0]["ID"];
            }

            return -1; // Trả về -1 nếu không tìm thấy khu vực
        }

        public bool CapNhatTrangThaiBan(int banID, int trangThai)
        {
            string query = "UPDATE Ban SET TrangThai = @TrangThai WHERE ID = @BanID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@TrangThai", trangThai),
                new SqlParameter("@BanID", banID)
            };

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);

            return result > 0;
        }

        public bool InsertBan(BanDTO ban)
        {
            string query = "INSERT INTO Ban (SoBan, SoChoNgoi, TrangThai, KhuVucID) VALUES (@SoBan, @SoChoNgoi, @TrangThai, @KhuVucID)";

            SqlParameter[] parameters = new SqlParameter[4];
            parameters[0] = new SqlParameter("@SoBan", SqlDbType.Int) { Value = ban.SoBan };
            parameters[1] = new SqlParameter("@SoChoNgoi", SqlDbType.Int) { Value = ban.SoChoNgoi };
            parameters[2] = new SqlParameter("@TrangThai", SqlDbType.Int) { Value = ban.TrangThai };
            parameters[3] = new SqlParameter("@KhuVucID", SqlDbType.Int) { Value = ban.KhuVucID };

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);
            return result > 0;
        }

        public bool UpdateBan(BanDTO ban)
        {
            string query = @"UPDATE Ban 
                             SET SoBan = @SoBan, SoChoNgoi = @SoChoNgoi, TrangThai = @TrangThai, KhuVucID = @KhuVucID 
                             WHERE ID = @ID";

            SqlParameter[] parameters = new SqlParameter[5];
            parameters[0] = new SqlParameter("@SoBan", SqlDbType.Int) { Value = ban.SoBan };
            parameters[1] = new SqlParameter("@SoChoNgoi", SqlDbType.Int) { Value = ban.SoChoNgoi };
            parameters[2] = new SqlParameter("@TrangThai", SqlDbType.Int) { Value = ban.TrangThai };
            parameters[3] = new SqlParameter("@KhuVucID", SqlDbType.Int) { Value = ban.KhuVucID };
            parameters[4] = new SqlParameter("@ID", SqlDbType.Int) { Value = ban.ID };

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);
            return result > 0;
        }

        public bool DeleteBan(int id)
        {
            string query = "DELETE FROM Ban WHERE ID = @ID";

            SqlParameter[] parameters = new SqlParameter[1];
            parameters[0] = new SqlParameter("@ID", SqlDbType.Int) { Value = id };

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);
            return result > 0;
        }
    }
}
