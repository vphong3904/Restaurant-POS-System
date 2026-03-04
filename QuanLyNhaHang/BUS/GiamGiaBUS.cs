using QuanLyNhaHang.DAO;
using QuanLyNhaHang.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhaHang.BUS
{
    public class GiamGiaBUS
    {
        private static GiamGiaBUS instance;

        public static GiamGiaBUS Instance
        {
            get
            {
                if (instance == null)
                    instance = new GiamGiaBUS();
                return instance;
            }
            private set => instance = value;
        }

        private GiamGiaBUS() { }

        // Lấy danh sách tất cả mã giảm giá
        public List<GiamGiaDTO> GetListGiamGia()
        {
            return GiamGiaDAO.Instance.GetListGiamGia();
        }

        // Lấy mã giảm giá theo mã
        public GiamGiaDTO GetGiamGiaByMa(string maGiamGia)
        {
            if (string.IsNullOrEmpty(maGiamGia))
                return null;

            return GiamGiaDAO.Instance.GetGiamGiaByMa(maGiamGia);
        }

        // Thêm mã giảm giá mới
        public bool ThemGiamGia(GiamGiaDTO giamGia)
        {
            // Kiểm tra dữ liệu đầu vào
            if (giamGia == null || string.IsNullOrEmpty(giamGia.MaGiamGia))
                return false;

            // Kiểm tra mã giảm giá đã tồn tại chưa
            GiamGiaDTO existing = GetGiamGiaByMa(giamGia.MaGiamGia);
            if (existing != null)
                return false;

            // Kiểm tra các giá trị hợp lệ
            if (giamGia.PhanTramGiam < 0 || giamGia.PhanTramGiam > 100)
                return false;

            if (giamGia.SoTienGiam < 0)
                return false;

            if (giamGia.DieuKienToiThieu < 0)
                return false;

            // Kiểm tra ngày hợp lệ
            if (giamGia.NgayKetThuc.HasValue && giamGia.NgayBatDau > giamGia.NgayKetThuc.Value)
                return false;

            return GiamGiaDAO.Instance.InsertGiamGia(giamGia);
        }

        // Cập nhật mã giảm giá
        public bool CapNhatGiamGia(GiamGiaDTO giamGia)
        {
            // Kiểm tra dữ liệu đầu vào
            if (giamGia == null || giamGia.ID <= 0)
                return false;

            // Kiểm tra các giá trị hợp lệ
            if (giamGia.PhanTramGiam < 0 || giamGia.PhanTramGiam > 100)
                return false;

            if (giamGia.SoTienGiam < 0)
                return false;

            if (giamGia.DieuKienToiThieu < 0)
                return false;

            // Kiểm tra ngày hợp lệ
            if (giamGia.NgayKetThuc.HasValue && giamGia.NgayBatDau > giamGia.NgayKetThuc.Value)
                return false;

            return GiamGiaDAO.Instance.UpdateGiamGia(giamGia);
        }

        // Vô hiệu hóa mã giảm giá
        public bool VoHieuHoaGiamGia(int id)
        {
            if (id <= 0)
                return false;

            return GiamGiaDAO.Instance.DisableGiamGia(id);
        }

        // Xóa mã giảm giá
        public bool XoaGiamGia(int id)
        {
            if (id <= 0)
                return false;

            return GiamGiaDAO.Instance.DeleteGiamGia(id);
        }

        // Lấy danh sách mã giảm giá có hiệu lực
        public List<GiamGiaDTO> GetListGiamGiaCoHieuLuc()
        {
            return GiamGiaDAO.Instance.GetListGiamGiaCoHieuLuc();
        }

        // Tính toán giá trị giảm giá cho một hóa đơn
        public decimal TinhGiamGia(GiamGiaDTO giamGia, decimal tongTien)
        {
            if (giamGia == null || tongTien < giamGia.DieuKienToiThieu)
                return 0;

            // Kiểm tra mã giảm giá có còn hiệu lực
            if (giamGia.TrangThai != 1)
                return 0;

            DateTime now = DateTime.Now;
            if (now < giamGia.NgayBatDau || (giamGia.NgayKetThuc.HasValue && now > giamGia.NgayKetThuc.Value))
                return 0;

            decimal giaTienGiam = 0;

            // Tính theo phần trăm
            if (giamGia.PhanTramGiam > 0)
            {
                giaTienGiam = tongTien * giamGia.PhanTramGiam / 100;
            }

            // Tính theo số tiền cố định
            if (giamGia.SoTienGiam > 0)
            {
                // Nếu cả hai loại giảm giá được áp dụng, chọn giá trị lớn hơn
                giaTienGiam = Math.Max(giaTienGiam, giamGia.SoTienGiam);
            }

            // Giá trị giảm không được vượt quá tổng tiền
            return Math.Min(giaTienGiam, tongTien);
        }

        // Kiểm tra mã giảm giá có thể áp dụng cho hóa đơn không
        public bool KiemTraGiamGiaHopLe(GiamGiaDTO giamGia, decimal tongTien)
        {
            if (giamGia == null)
                return false;

            // Kiểm tra điều kiện tối thiểu
            if (tongTien < giamGia.DieuKienToiThieu)
                return false;

            // Kiểm tra trạng thái
            if (giamGia.TrangThai != 1)
                return false;

            // Kiểm tra thời hạn
            DateTime now = DateTime.Now;
            if (now < giamGia.NgayBatDau || (giamGia.NgayKetThuc.HasValue && now > giamGia.NgayKetThuc.Value))
                return false;

            return true;
        }
    }
}
