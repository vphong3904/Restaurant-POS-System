using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhaHang.DTO
{
    public class HoaDonDTO
    {
      
        public int ID { get; set; }
        public string MaSoHD { get; set; } // Mã hóa đơn
        public int NhanVienID { get; set; }
        public int BanID { get; set; }
        public int LoaiDat { get; set; } // 1: Tại quán, 2: Mang về, ...
        public DateTime NgayLap { get; set; }
        public DateTime? GioThanhToan { get; set; } // Có thể null
        public decimal TongTien { get; set; }
        public string GhiChu { get; set; } // Ghi chú
        public byte TrangThai { get; set; } // 0: Chờ thanh toán, 1: Đã thanh toán, 2: Hủy


        public HoaDonDTO(int id, string maSoHD, int nhanVienID, int banID, int loaiDat, DateTime ngayLap, DateTime? gioThanhToan, decimal tongTien, string ghiChu, byte trangThai)
        {
            ID = id;
            MaSoHD = maSoHD;
            NhanVienID = nhanVienID;
            BanID = banID;
            LoaiDat = loaiDat;
            NgayLap = ngayLap;
            GioThanhToan = gioThanhToan;
            TongTien = tongTien;
            GhiChu = ghiChu;
            TrangThai = trangThai;
        }
        public HoaDonDTO(DataRow row)
        {
            ID = Convert.ToInt32(row["ID"]);
            MaSoHD = row["MaSoHD"].ToString();
            NhanVienID = Convert.ToInt32(row["NhanVienID"]);
            BanID = Convert.ToInt32(row["BanID"]);
            LoaiDat = Convert.ToInt32(row["LoaiDat"]);
            NgayLap = Convert.ToDateTime(row["NgayLap"]);
            GioThanhToan = row["GioThanhToan"] != DBNull.Value ? Convert.ToDateTime(row["GioThanhToan"]) : (DateTime?)null;
            TongTien = Convert.ToDecimal(row["TongTien"]);
            GhiChu = row["GhiChu"] != DBNull.Value ? row["GhiChu"].ToString() : null;
            TrangThai = Convert.ToByte(row["TrangThai"]);
        }

    }
}
