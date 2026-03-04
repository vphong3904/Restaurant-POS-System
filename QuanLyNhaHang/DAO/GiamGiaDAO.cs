using QuanLyNhaHang.DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace QuanLyNhaHang.DAO
{
    public class GiamGiaDAO
    {
        private static GiamGiaDAO instance;

        public static GiamGiaDAO Instance
        {
            get
            {
                if (instance == null)
                    instance = new GiamGiaDAO();
                return instance;
            }
            private set => instance = value;
        }

        private GiamGiaDAO() { }

        // Lấy danh sách mã giảm giá
        public List<GiamGiaDTO> GetListGiamGia()
        {
            List<GiamGiaDTO> listGiamGia = new List<GiamGiaDTO>();

            string query = "SELECT * FROM GiamGia";

            DataTable data = DataProvider.Instance.ExecuteQuery(query);

            foreach (DataRow row in data.Rows)
            {
                GiamGiaDTO giamGia = new GiamGiaDTO(
                    (int)row["ID"],
                    row["MaGiamGia"].ToString(),
                    (decimal)row["PhanTramGiam"],
                    (decimal)row["SoTienGiam"],
                    (decimal)row["DieuKienToiThieu"],
                    (DateTime)row["NgayBatDau"],
                    row["NgayKetThuc"] == DBNull.Value ? (DateTime?)null : (DateTime)row["NgayKetThuc"],
                    (byte)row["TrangThai"]
                );

                listGiamGia.Add(giamGia);
            }

            return listGiamGia;
        }

        // Lấy mã giảm giá theo mã
        public GiamGiaDTO GetGiamGiaByMa(string maGiamGia)
        {
            string query = "SELECT * FROM GiamGia WHERE MaGiamGia = @MaGiamGia";

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@MaGiamGia", SqlDbType.VarChar);
            parameter[0].Value = maGiamGia;

            DataTable data = DataProvider.Instance.ExecuteQuery(query, parameter);

            if (data.Rows.Count > 0)
            {
                DataRow row = data.Rows[0];

                return new GiamGiaDTO(
                    (int)row["ID"],
                    row["MaGiamGia"].ToString(),
                    (decimal)row["PhanTramGiam"],
                    (decimal)row["SoTienGiam"],
                    (decimal)row["DieuKienToiThieu"],
                    (DateTime)row["NgayBatDau"],
                    row["NgayKetThuc"] == DBNull.Value ? (DateTime?)null : (DateTime)row["NgayKetThuc"],
                    (byte)row["TrangThai"]
                );
            }

            return null;
        }

        // Thêm mã giảm giá mới
        public bool InsertGiamGia(GiamGiaDTO giamGia)
        {
            string query = @"INSERT INTO GiamGia (MaGiamGia, PhanTramGiam, SoTienGiam, DieuKienToiThieu, NgayBatDau, NgayKetThuc, TrangThai) 
                         VALUES (@MaGiamGia, @PhanTramGiam, @SoTienGiam, @DieuKienToiThieu, @NgayBatDau, @NgayKetThuc, @TrangThai)";

            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@MaGiamGia", SqlDbType.VarChar) { Value = giamGia.MaGiamGia },
            new SqlParameter("@PhanTramGiam", SqlDbType.Decimal) { Value = giamGia.PhanTramGiam },
            new SqlParameter("@SoTienGiam", SqlDbType.Decimal) { Value = giamGia.SoTienGiam },
            new SqlParameter("@DieuKienToiThieu", SqlDbType.Decimal) { Value = giamGia.DieuKienToiThieu },
            new SqlParameter("@NgayBatDau", SqlDbType.Date) { Value = giamGia.NgayBatDau },
            new SqlParameter("@NgayKetThuc", SqlDbType.Date) { Value = giamGia.NgayKetThuc.HasValue ? giamGia.NgayKetThuc : (object)DBNull.Value },
            new SqlParameter("@TrangThai", SqlDbType.TinyInt) { Value = giamGia.TrangThai }
            };

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);

            return result > 0;
        }

        // Cập nhật mã giảm giá
        public bool UpdateGiamGia(GiamGiaDTO giamGia)
        {
            string query = @"UPDATE GiamGia 
                         SET PhanTramGiam = @PhanTramGiam,
                             SoTienGiam = @SoTienGiam,
                             DieuKienToiThieu = @DieuKienToiThieu,
                             NgayBatDau = @NgayBatDau,
                             NgayKetThuc = @NgayKetThuc,
                             TrangThai = @TrangThai
                         WHERE ID = @ID";

            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@ID", SqlDbType.Int) { Value = giamGia.ID },
            new SqlParameter("@PhanTramGiam", SqlDbType.Decimal) { Value = giamGia.PhanTramGiam },
            new SqlParameter("@SoTienGiam", SqlDbType.Decimal) { Value = giamGia.SoTienGiam },
            new SqlParameter("@DieuKienToiThieu", SqlDbType.Decimal) { Value = giamGia.DieuKienToiThieu },
            new SqlParameter("@NgayBatDau", SqlDbType.Date) { Value = giamGia.NgayBatDau },
            new SqlParameter("@NgayKetThuc", SqlDbType.Date) { Value = giamGia.NgayKetThuc.HasValue ? giamGia.NgayKetThuc : (object)DBNull.Value },
            new SqlParameter("@TrangThai", SqlDbType.TinyInt) { Value = giamGia.TrangThai }
            };

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameters);

            return result > 0;
        }

        // Vô hiệu hóa mã giảm giá
        public bool DisableGiamGia(int id)
        {
            string query = "UPDATE GiamGia SET TrangThai = 0 WHERE ID = @ID";

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@ID", SqlDbType.Int);
            parameter[0].Value = id;

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameter);

            return result > 0;
        }

        // Xóa mã giảm giá
        public bool DeleteGiamGia(int id)
        {
            string query = "DELETE FROM GiamGia WHERE ID = @ID";

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@ID", SqlDbType.Int);
            parameter[0].Value = id;

            int result = DataProvider.Instance.ExecuteNonQuery(query, parameter);

            return result > 0;
        }

        // Lấy danh sách mã giảm giá có hiệu lực
        public List<GiamGiaDTO> GetListGiamGiaCoHieuLuc()
        {
            List<GiamGiaDTO> listGiamGia = new List<GiamGiaDTO>();

            string query = @"SELECT * FROM GiamGia 
                         WHERE TrangThai = 1 
                           AND NgayBatDau <= GETDATE() 
                           AND (NgayKetThuc IS NULL OR NgayKetThuc >= GETDATE())";

            DataTable data = DataProvider.Instance.ExecuteQuery(query);

            foreach (DataRow row in data.Rows)
            {
                GiamGiaDTO giamGia = new GiamGiaDTO(
                    (int)row["ID"],
                    row["MaGiamGia"].ToString(),
                    (decimal)row["PhanTramGiam"],
                    (decimal)row["SoTienGiam"],
                    (decimal)row["DieuKienToiThieu"],
                    (DateTime)row["NgayBatDau"],
                    row["NgayKetThuc"] == DBNull.Value ? (DateTime?)null : (DateTime)row["NgayKetThuc"],
                    (byte)row["TrangThai"]
                );

                listGiamGia.Add(giamGia);
            }

            return listGiamGia;
        }
    }
}
