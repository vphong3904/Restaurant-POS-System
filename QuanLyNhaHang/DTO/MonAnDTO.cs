using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QuanLyNhaHang.DTO
{
    public class MonAnDTO
    {
        public int MaMonAn { get; set; }
        public string TenMonAn { get; set; }
        public string MoTa { get; set; }
        public decimal Gia { get; set; }
        public string Path { get; set; }
        public decimal GiaGoc { get; set; }
        public decimal? PhanTramGiam { get; set; }
        public decimal? SoTienGiam { get; set; }
        public int MaDanhMuc { get; set; }

        public MonAnDTO() { }

        public MonAnDTO(int maMonAn, string tenMonAn, string moTa, decimal gia,
                string path, decimal giaGoc, decimal? phanTramGiam, decimal? soTienGiam, int maDanhMuc)
        {
            MaMonAn = maMonAn;
            TenMonAn = tenMonAn;
            MoTa = moTa;
            Gia = gia;
            Path = path;
            GiaGoc = giaGoc;
            PhanTramGiam = phanTramGiam;
            SoTienGiam = soTienGiam;
            MaDanhMuc = maDanhMuc;
        }

        public MonAnDTO(DataRow row)
        {
            MaMonAn = Convert.ToInt32(row["MaMonAn"]);
            TenMonAn = row["TenMonAn"].ToString();
            MoTa = row["MoTa"] != DBNull.Value ? row["MoTa"].ToString() : null;
            Gia = Convert.ToDecimal(row["Gia"]);
            Path = row["Path"] != DBNull.Value ? row["Path"].ToString() : null;
            GiaGoc = Convert.ToDecimal(row["GiaGoc"]);
            PhanTramGiam = row["PhanTramGiam"] != DBNull.Value ? Convert.ToDecimal(row["PhanTramGiam"]) : (decimal?)0;
            SoTienGiam = row["SoTienGiam"] != DBNull.Value ? Convert.ToDecimal(row["SoTienGiam"]) : (decimal?)0;
            MaDanhMuc = Convert.ToInt32(row["MaDanhMuc"]);
        }
    }
}
