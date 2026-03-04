using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhaHang.DTO
{
    public class BanDTO
    {
        public int ID { get; set; }
        public int SoBan { get; set; }
        public int SoChoNgoi { get; set; }
        public int TrangThai { get; set; } // 0: Trống, 1: Đã Đặt, 2: Đang Sử Dụng
        public int KhuVucID { get; set; }

        public BanDTO() { }

        public BanDTO(int id, int soBan, int soChoNgoi, int trangThai, int khuVucID)
        {
            ID = id;
            SoBan = soBan;
            SoChoNgoi = soChoNgoi;
            TrangThai = trangThai;
            KhuVucID = khuVucID;
        }

        public BanDTO(DataRow row)
        {
            ID = Convert.ToInt32(row["ID"]);
            SoBan = Convert.ToInt32(row["SoBan"]);
            SoChoNgoi = Convert.ToInt32(row["SoChoNgoi"]);
            TrangThai = Convert.ToInt32(row["TrangThai"]);
            KhuVucID = Convert.ToInt32(row["KhuVucID"]);
        }

        public string TrangThaiString
        {
            get
            {
                switch (TrangThai)
                {
                    case 0: return "Trống";
                    case 1: return "Đang Sử Dụng";
                    default: return "Không xác định";
                }
            }
        }
    }
}
