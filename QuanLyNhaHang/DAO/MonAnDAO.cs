using QuanLyNhaHang.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Management.Instrumentation;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhaHang.DAO
{
    public class MonAnDAO
    {
        private static MonAnDAO instance;

        public static MonAnDAO Instance
        {
            get
            {
                if (instance == null)
                    instance = new MonAnDAO();
                return instance;
            }
            private set => instance = value;
        }

        private MonAnDAO() { }

        public List<MonAnDTO> GetAllMonAn()
        {
            List<MonAnDTO> monAnList = new List<MonAnDTO>();

            string query = "SELECT * FROM MonAn";

            DataTable data = DataProvider.Instance.ExecuteQuery(query);

            foreach (DataRow row in data.Rows)
            {
                MonAnDTO monAn = new MonAnDTO(row);
                monAnList.Add(monAn);
            }

            return monAnList;
        }

        public MonAnDTO GetMonAnByID(int maMonAn)
        {
            string query = "SELECT * FROM MonAn WHERE MaMonAn = @MaMonAn";

            SqlParameter[] parameters = new SqlParameter[1];
            parameters[0] = new SqlParameter("@MaMonAn", SqlDbType.Int);
            parameters[0].Value = maMonAn;

            DataTable data = DataProvider.Instance.ExecuteQuery(query, parameters);

            if (data.Rows.Count > 0)
                return new MonAnDTO(data.Rows[0]);

            return null;
        }

        public List<MonAnDTO> GetMonAnByDanhMuc(int maDanhMuc)
        {
            List<MonAnDTO> monAnList = new List<MonAnDTO>();
            try
            {
                string query = "SELECT * FROM MonAn WHERE MaDanhMuc = @MaDanhMuc";

                SqlParameter[] parameters = new SqlParameter[1];
                parameters[0] = new SqlParameter("@MaDanhMuc", SqlDbType.Int);
                parameters[0].Value = maDanhMuc;

                DataTable data = DataProvider.Instance.ExecuteQuery(query, parameters);

                foreach (DataRow row in data.Rows)
                {
                    MonAnDTO monAn = new MonAnDTO(row);
                    monAnList.Add(monAn);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi lấy danh sách món ăn: " + ex.Message);
            }
            return monAnList;
        }

        public List<MonAnDTO> SearchMonAnByTen(string tenMonAn)
        {
            List<MonAnDTO> monAnList = new List<MonAnDTO>();

            try
            {
                string query = "SELECT * FROM MonAn WHERE LOWER(TenMonAn) COLLATE Latin1_General_CI_AI LIKE @TenMonAn";

                SqlParameter[] parameters = new SqlParameter[1];
                parameters[0] = new SqlParameter("@TenMonAn", SqlDbType.NVarChar);
                parameters[0].Value = "%" + tenMonAn.ToLower() + "%";

                DataTable data = DataProvider.Instance.ExecuteQuery(query, parameters);

                foreach (DataRow row in data.Rows)
                {
                    MonAnDTO monAn = new MonAnDTO(row);
                    monAnList.Add(monAn);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi tìm kiếm danh sách món ăn: " + ex.Message);
            }

            return monAnList;
        }

        public List<MonAnDTO> SearchMonAnByTenAndDanhMuc(string tenMonAn, int maDanhMuc)
        {
            List<MonAnDTO> monAnList = new List<MonAnDTO>();

            try
            {
                string query = "SELECT * FROM MonAn WHERE LOWER(TenMonAn) COLLATE Latin1_General_CI_AI LIKE @TenMonAn AND MaDanhMuc = @MaDanhMuc";

                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@TenMonAn", SqlDbType.NVarChar) { Value = "%" + tenMonAn.ToLower() + "%" },
            new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = maDanhMuc }
                };

                DataTable data = DataProvider.Instance.ExecuteQuery(query, parameters);

                foreach (DataRow row in data.Rows)
                {
                    MonAnDTO monAn = new MonAnDTO(row);
                    monAnList.Add(monAn);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi tìm kiếm theo tên + danh mục: " + ex.Message);
            }

            return monAnList;
        }




        public bool InsertMonAn(string tenMonAn, string moTa, decimal gia, string path, int maDanhMuc, decimal giaGoc, decimal? phanTramGiam, decimal? soTienGiam)
        {
            string query = @"INSERT INTO MonAn (TenMonAn, MoTa, Gia, Path, MaDanhMuc, GiaGoc, PhanTramGiam, SoTienGiam) 
                     VALUES (@TenMonAn, @MoTa, @Gia, @Path, @MaDanhMuc, @GiaGoc, @PhanTramGiam, @SoTienGiam)";

            SqlParameter[] parameters = new SqlParameter[8];
            parameters[0] = new SqlParameter("@TenMonAn", SqlDbType.NVarChar) { Value = tenMonAn };
            parameters[1] = new SqlParameter("@MoTa", SqlDbType.NVarChar) { Value = moTa ?? (object)DBNull.Value };
            parameters[2] = new SqlParameter("@Gia", SqlDbType.Decimal) { Value = gia };
            parameters[3] = new SqlParameter("@Path", SqlDbType.NVarChar) { Value = path ?? (object)DBNull.Value };
            parameters[4] = new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = maDanhMuc };
            parameters[5] = new SqlParameter("@GiaGoc", SqlDbType.Decimal) { Value = giaGoc };
            parameters[6] = new SqlParameter("@PhanTramGiam", SqlDbType.Decimal) { Value = (object)phanTramGiam ?? DBNull.Value };
            parameters[7] = new SqlParameter("@SoTienGiam", SqlDbType.Decimal) { Value = (object)soTienGiam ?? DBNull.Value };

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);
            return result > 0;
        }


        public bool UpdateMonAn(int maMonAn, string tenMonAn, string moTa, decimal gia, string path, int maDanhMuc, decimal giaGoc, decimal? phanTramGiam, decimal? soTienGiam)
        {
            string query = @"UPDATE MonAn 
                     SET TenMonAn = @TenMonAn, 
                         MoTa = @MoTa, 
                         Gia = @Gia, 
                         Path = @Path,
                         MaDanhMuc = @MaDanhMuc,
                         GiaGoc = @GiaGoc,
                         PhanTramGiam = @PhanTramGiam,
                         SoTienGiam = @SoTienGiam
                     WHERE MaMonAn = @MaMonAn";

            SqlParameter[] parameters = new SqlParameter[9];
            parameters[0] = new SqlParameter("@TenMonAn", SqlDbType.NVarChar) { Value = tenMonAn };
            parameters[1] = new SqlParameter("@MoTa", SqlDbType.NVarChar) { Value = moTa ?? (object)DBNull.Value };
            parameters[2] = new SqlParameter("@Gia", SqlDbType.Decimal) { Value = gia };
            parameters[3] = new SqlParameter("@Path", SqlDbType.NVarChar) { Value = path ?? (object)DBNull.Value };
            parameters[4] = new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = maDanhMuc };
            parameters[5] = new SqlParameter("@GiaGoc", SqlDbType.Decimal) { Value = giaGoc};
            parameters[6] = new SqlParameter("@PhanTramGiam", SqlDbType.Decimal) { Value = (object)phanTramGiam ?? DBNull.Value };
            parameters[7] = new SqlParameter("@SoTienGiam", SqlDbType.Decimal) { Value = (object)soTienGiam ?? DBNull.Value };
            parameters[8] = new SqlParameter("@MaMonAn", SqlDbType.Int) { Value = maMonAn };

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);
            return result > 0;
        }

        public bool DeleteMonAn(int maMonAn)
        {
            string query = "DELETE FROM MonAn WHERE MaMonAn = @MaMonAn";

            SqlParameter[] parameters = new SqlParameter[1];
            parameters[0] = new SqlParameter("@MaMonAn", SqlDbType.Int);
            parameters[0].Value = maMonAn;

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);

            return result > 0;
        }
    }
}