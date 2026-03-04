using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhaHang.DTO
{
    public class GiamGiaDTO
    {
        public int ID { get; set; }
        public string MaGiamGia { get; set; }
        public decimal PhanTramGiam { get; set; }
        public decimal SoTienGiam { get; set; }
        public decimal DieuKienToiThieu { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime? NgayKetThuc { get; set; }
        public byte TrangThai { get; set; } // 0: Không hoạt động, 1: Hoạt động

        public GiamGiaDTO()
        {
            NgayBatDau = DateTime.Now;
            TrangThai = 1;
        }

        public GiamGiaDTO(int id, string maGiamGia, decimal phanTramGiam, decimal soTienGiam,
                          decimal dieuKienToiThieu, DateTime ngayBatDau, DateTime? ngayKetThuc, byte trangThai)
        {
            ID = id;
            MaGiamGia = maGiamGia;
            PhanTramGiam = phanTramGiam;
            SoTienGiam = soTienGiam;
            DieuKienToiThieu = dieuKienToiThieu;
            NgayBatDau = ngayBatDau;
            NgayKetThuc = ngayKetThuc;
            TrangThai = trangThai;
        }

        // Phương thức kiểm tra mã giảm giá có hợp lệ không
        public bool IsValid()
        {
            // Kiểm tra ngày hết hạn
            if (NgayKetThuc.HasValue && NgayKetThuc.Value < DateTime.Now)
                return false;

            // Kiểm tra trạng thái
            if (TrangThai != 1)
                return false;

            return true;
        }
    }
}
