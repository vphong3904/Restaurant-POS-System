using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhaHang.DTO
{
    public class DanhMucDTO
    {
        public int MaDanhMuc { get; set; }
        public string TenDanhMuc { get; set; }

        public DanhMucDTO() { }

        public DanhMucDTO(int maDanhMuc, string tenDanhMuc)
        {
            MaDanhMuc = maDanhMuc;
            TenDanhMuc = tenDanhMuc;
        }

        public DanhMucDTO(DataRow row)
        {
            MaDanhMuc = Convert.ToInt32(row["MaDanhMuc"]);
            TenDanhMuc = row["TenDanhMuc"].ToString();
        }
    }
}
