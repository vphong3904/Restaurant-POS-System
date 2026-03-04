using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhaHang.DTO
{
    public class TaiKhoanDTO
    {

        public int ID { get; set; }
        public string Email { get; set; }
        public string MatKhau { get; set; }
        public string TenHienThi { get; set; }
        public string Avatar { get; set; }
        public int LoaiTaiKhoan { get; set; }
        public int TrangThai { get; set; }
        public TaiKhoanDTO() { }
        public TaiKhoanDTO(string email, string matKhau, string tenHienThi,
                          string avatar, int loaiTaiKhoan, int trangThai)
        {
            Email = email;
            MatKhau = matKhau;
            TenHienThi = tenHienThi;
            Avatar = avatar;
            LoaiTaiKhoan = loaiTaiKhoan;
            TrangThai = trangThai;
        }

        // constructor từ datarow (dùng khi lấy từ database)
        public TaiKhoanDTO(DataRow row)
        {
            ID = Convert.ToInt32(row["ID"]);
            Email = row["Email"].ToString();
            MatKhau = row["MatKhau"].ToString();
            TenHienThi = row["TenHienThi"].ToString();
            Avatar = row["Avatar"].ToString();
            LoaiTaiKhoan = Convert.ToInt32(row["LoaiTaiKhoan"]);
            TrangThai = Convert.ToInt32(row["TrangThai"]);
        }

    }
}
