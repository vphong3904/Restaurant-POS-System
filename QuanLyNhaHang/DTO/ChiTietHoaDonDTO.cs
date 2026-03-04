using System;
using System.Collections.Generic;
using System.Data;

namespace QuanLyNhaHang.DTO
{
    public class ChiTietHoaDonDTO
    {
        public int ID { get; set; }
        public int HoaDonID { get; set; }
        public int MaMonAn { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien => DonGia * SoLuong;

        public ChiTietHoaDonDTO(int hoaDonID, int maMonAn, int soLuong, decimal donGia)
        {
            HoaDonID = hoaDonID;
            MaMonAn = maMonAn;
            SoLuong = soLuong;
            DonGia = donGia;
        }

        public ChiTietHoaDonDTO(DataRow row)
        {
            ID = Convert.ToInt32(row["ID"]);
            HoaDonID = Convert.ToInt32(row["HoaDonID"]);
            MaMonAn = Convert.ToInt32(row["MaMonAn"]);
            SoLuong = Convert.ToInt32(row["SoLuong"]);
            DonGia = Convert.ToDecimal(row["DonGia"]);
        }
    }
}
