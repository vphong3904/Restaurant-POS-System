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
    public class DanhMucDAO
    {
        private static DanhMucDAO instance;

        public static DanhMucDAO Instance
        {
            get
            {
                if (instance == null)
                    instance = new DanhMucDAO();
                return instance;
            }
            private set => instance = value;
        }

        private DanhMucDAO() { }

        public static List<DanhMucDTO> GetAllDanhMuc()
        {
            List<DanhMucDTO> danhMucList = new List<DanhMucDTO>();
            try
            {
                string query = "SELECT * FROM DanhMuc";

                DataTable data = DataProvider.Instance.ExecuteQuery(query);

                foreach (DataRow row in data.Rows)
                {
                    DanhMucDTO danhMuc = new DanhMucDTO(row);
                    danhMucList.Add(danhMuc);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi lấy danh sách món ăn: " + ex.Message);
            }

            return danhMucList;
        }

        public DanhMucDTO GetDanhMucByID(int maDanhMuc)
        {
            string query = "SELECT * FROM DanhMuc WHERE MaDanhMuc = @MaDanhMuc";

            SqlParameter[] parameters = new SqlParameter[1];
            parameters[0] = new SqlParameter("@MaDanhMuc", SqlDbType.Int);
            parameters[0].Value = maDanhMuc;

            DataTable data = DataProvider.Instance.ExecuteQuery(query, parameters);

            if (data.Rows.Count > 0)
                return new DanhMucDTO(data.Rows[0]);

            return null;
        }

        public bool InsertDanhMuc(string tenDanhMuc)
        {
            string query = "INSERT INTO DanhMuc (TenDanhMuc, MaLoai) VALUES (@TenDanhMuc, @MaLoai)";

            SqlParameter[] parameters = new SqlParameter[1];
            parameters[0] = new SqlParameter("@TenDanhMuc", SqlDbType.NVarChar);
            parameters[0].Value = tenDanhMuc;

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);

            return result > 0;
        }

        public bool UpdateDanhMuc(int maDanhMuc, string tenDanhMuc)
        {
            string query = "UPDATE DanhMuc SET TenDanhMuc = @TenDanhMuc WHERE MaDanhMuc = @MaDanhMuc";

            SqlParameter[] parameters = new SqlParameter[2];
            parameters[0] = new SqlParameter("@MaDanhMuc", SqlDbType.Int);
            parameters[0].Value = maDanhMuc;

            parameters[1] = new SqlParameter("@TenDanhMuc", SqlDbType.NVarChar);
            parameters[1].Value = tenDanhMuc;

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);

            return result > 0;
        }

        public bool DeleteDanhMuc(int maDanhMuc)
        {
            string query = "DELETE FROM DanhMuc WHERE MaDanhMuc = @MaDanhMuc";

            SqlParameter[] parameters = new SqlParameter[1];
            parameters[0] = new SqlParameter("@MaDanhMuc", SqlDbType.Int);
            parameters[0].Value = maDanhMuc;

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);

            return result > 0;
        }
    }
}
