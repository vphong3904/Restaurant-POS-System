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
    public class KhachHangDAO
    {
        private static KhachHangDAO instance;

        public static KhachHangDAO Instance
        {
            get
            {
                if (instance == null)
                    instance = new KhachHangDAO();
                return instance;
            }
            private set => instance = value;
        }

        private KhachHangDAO() { }

        public List<KhachHangDTO> GetAllKhachHang()
        {
            List<KhachHangDTO> khachHangList = new List<KhachHangDTO>();

            string query = "SELECT * FROM KhachHang";

            DataTable data = DataProvider.Instance.ExecuteQuery(query);

            foreach (DataRow row in data.Rows)
            {
                KhachHangDTO khachHang = new KhachHangDTO(row);
                khachHangList.Add(khachHang);
            }

            return khachHangList;
        }

        public KhachHangDTO GetKhachHangByID(int id)
        {
            string query = "SELECT * FROM KhachHang WHERE ID = @ID";

            SqlParameter[] parameters = new SqlParameter[1];
            parameters[0] = new SqlParameter("@ID", SqlDbType.Int);
            parameters[0].Value = id;

            DataTable data = DataProvider.Instance.ExecuteQuery(query, parameters);

            if (data.Rows.Count > 0)
                return new KhachHangDTO(data.Rows[0]);

            return null;
        }

        public KhachHangDTO GetKhachHangBySDT(string sdt)
        {
            string query = "SELECT * FROM KhachHang WHERE SDT = @SDT";

            SqlParameter[] parameters = new SqlParameter[1];
            parameters[0] = new SqlParameter("@SDT", SqlDbType.VarChar);
            parameters[0].Value = sdt;

            DataTable data = DataProvider.Instance.ExecuteQuery(query, parameters);

            if (data.Rows.Count > 0)
                return new KhachHangDTO(data.Rows[0]);

            return null;
        }

        public bool InsertKhachHang(string hoTen, string sdt, string email, string diaChi)
        {
            string query = @"INSERT INTO KhachHang (HoTen, SDT, Email, DiaChi) 
                        VALUES (@HoTen, @SDT, @Email, @DiaChi)";

            SqlParameter[] parameters = new SqlParameter[4];
            parameters[0] = new SqlParameter("@HoTen", SqlDbType.NVarChar);
            parameters[0].Value = hoTen;

            parameters[1] = new SqlParameter("@SDT", SqlDbType.VarChar);
            parameters[1].Value = sdt;

            parameters[2] = new SqlParameter("@Email", SqlDbType.NVarChar);
            parameters[2].Value = email ?? (object)DBNull.Value;

            parameters[3] = new SqlParameter("@DiaChi", SqlDbType.NVarChar);
            parameters[3].Value = diaChi ?? (object)DBNull.Value;

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);

            return result > 0;
        }

        public bool UpdateKhachHang(int id, string hoTen, string sdt, string email, string diaChi)
        {
            string query = @"UPDATE KhachHang 
                        SET HoTen = @HoTen, SDT = @SDT, Email = @Email, DiaChi = @DiaChi 
                        WHERE ID = @ID";

            SqlParameter[] parameters = new SqlParameter[5];
            parameters[0] = new SqlParameter("@ID", SqlDbType.Int);
            parameters[0].Value = id;

            parameters[1] = new SqlParameter("@HoTen", SqlDbType.NVarChar);
            parameters[1].Value = hoTen;

            parameters[2] = new SqlParameter("@SDT", SqlDbType.VarChar);
            parameters[2].Value = sdt;

            parameters[3] = new SqlParameter("@Email", SqlDbType.NVarChar);
            parameters[3].Value = email ?? (object)DBNull.Value;

            parameters[4] = new SqlParameter("@DiaChi", SqlDbType.NVarChar);
            parameters[4].Value = diaChi ?? (object)DBNull.Value;

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);

            return result > 0;
        }

        public bool DeleteKhachHang(int id)
        {
            string query = "DELETE FROM KhachHang WHERE ID = @ID";

            SqlParameter[] parameters = new SqlParameter[1];
            parameters[0] = new SqlParameter("@ID", SqlDbType.Int);
            parameters[0].Value = id;

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);

            return result > 0;
        }
    }
}
