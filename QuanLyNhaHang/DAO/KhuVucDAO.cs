using QuanLyNhaHang.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyNhaHang.DAO
{
    public class KhuVucDAO
    {
        private static KhuVucDAO instance;

        public static KhuVucDAO Instance
        {
            get
            {
                if (instance == null)
                    instance = new KhuVucDAO();
                return instance;
            }
            private set => instance = value;
        }

        private KhuVucDAO() { }

        public List<KhuVucDTO> GetAll()
        {
            List<KhuVucDTO> khuVucList = new List<KhuVucDTO>();
            string query = "SELECT * FROM KhuVuc";
            DataTable data = DataProvider.Instance.ExecuteQuery(query);

            foreach (DataRow row in data.Rows)
            {
                khuVucList.Add(new KhuVucDTO
                {
                    ID = Convert.ToInt32(row["ID"]),
                    TenKhu = row["TenKhu"].ToString(),
                    MoTa = row["MoTa"]?.ToString()
                });
            }
            return khuVucList;
        }
        public KhuVucDTO GetKhuVucByID(int khuVucID)
        {
            string query = "SELECT * FROM KhuVuc WHERE ID = @khuVucID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@khuVucID", SqlDbType.Int) { Value = khuVucID }
            };
            DataTable data = DataProvider.Instance.ExecuteQuery(query, parameters);
            if (data.Rows.Count > 0)
            {
                DataRow row = data.Rows[0];
                return new KhuVucDTO
                {
                    ID = (int)row["ID"],
                    TenKhu = row["TenKhu"].ToString(),
                    MoTa = row["MoTa"].ToString()
                };
            }
            return null; // Nếu không tìm thấy khu vực
        }

        public int GetKhuVucByName(string tenKhu)
        {
            int khuVucID = -1; // Giá trị trả về mặc định nếu không tìm thấy
            string query = "SELECT KhuVucID FROM KhuVuc WHERE TenKhu = @TenKhu";

            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@TenKhu", SqlDbType.NVarChar) { Value = tenKhu }
            };

            DataTable data = DataProvider.Instance.ExecuteQuery(query, parameters);

            if (data.Rows.Count > 0)
            {
                khuVucID = Convert.ToInt32(data.Rows[0]["KhuVucID"]);
            }

            return khuVucID;
        }



        public bool InsertKhuVuc(KhuVucDTO khuVuc)
        {
            string query = "INSERT INTO KhuVuc (TenKhu, MoTa) VALUES (@TenKhu, @MoTa)";

            SqlParameter[] parameters = new SqlParameter[2];
            parameters[0] = new SqlParameter("@TenKhu", SqlDbType.NVarChar) { Value = khuVuc.TenKhu };
            parameters[1] = new SqlParameter("@MoTa", SqlDbType.NVarChar) { Value = khuVuc.MoTa ?? (object)DBNull.Value };

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);
            return result > 0;
        }

        public bool UpdateKhuVuc(KhuVucDTO khuVuc)
        {
            string query = "UPDATE KhuVuc SET TenKhu = @TenKhu, MoTa = @MoTa WHERE ID = @ID";

            SqlParameter[] parameters = new SqlParameter[3];
            parameters[0] = new SqlParameter("@TenKhu", SqlDbType.NVarChar) { Value = khuVuc.TenKhu };
            parameters[1] = new SqlParameter("@MoTa", SqlDbType.NVarChar) { Value = khuVuc.MoTa ?? (object)DBNull.Value };
            parameters[2] = new SqlParameter("@ID", SqlDbType.Int) { Value = khuVuc.ID };

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);
            return result > 0;
        }

        public bool DeleteKhuVuc(int id)
        {
            string query = "DELETE FROM KhuVuc WHERE ID = @ID";

            SqlParameter[] parameters = new SqlParameter[1];
            parameters[0] = new SqlParameter("@ID", SqlDbType.Int) { Value = id };

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);
            return result > 0;
        }
    }
}
