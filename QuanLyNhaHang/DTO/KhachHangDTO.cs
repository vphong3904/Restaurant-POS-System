using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhaHang.DTO
{
    public class KhachHangDTO
    {
        public int ID { get; set; }
        public string HoTen { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }
        public DateTime NgayDangKy { get; set; }

        public KhachHangDTO() { }

        public KhachHangDTO(int id, string hoTen, string sdt, string email, string diaChi, DateTime ngayDangKy)
        {
            ID = id;
            HoTen = hoTen;
            SDT = sdt;
            Email = email;
            DiaChi = diaChi;
            NgayDangKy = ngayDangKy;
        }

        public KhachHangDTO(DataRow row)
        {
            ID = Convert.ToInt32(row["ID"]);
            HoTen = row["HoTen"].ToString();
            SDT = row["SDT"].ToString();
            Email = row["Email"] != DBNull.Value ? row["Email"].ToString() : null;
            DiaChi = row["DiaChi"] != DBNull.Value ? row["DiaChi"].ToString() : null;
            NgayDangKy = Convert.ToDateTime(row["NgayDangKy"]);
        }
    }
}
