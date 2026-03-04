using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhaHang.DTO
{
    public class LoaiDatHangDTO
    {
        public int MaLoaiDat { get; set; }
        public string TenLoaiDat { get; set; }

        public LoaiDatHangDTO() { }

        public LoaiDatHangDTO(int maLoaiDat, string tenLoaiDat)
        {
            MaLoaiDat = maLoaiDat;
            TenLoaiDat = tenLoaiDat;
        }

        public LoaiDatHangDTO(DataRow row)
        {
            MaLoaiDat = Convert.ToInt32(row["MaLoaiDat"]);
            TenLoaiDat = row["TenLoaiDat"].ToString();
        }
    }
}
