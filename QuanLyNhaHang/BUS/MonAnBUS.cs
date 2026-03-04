using QuanLyNhaHang.DAO;
using QuanLyNhaHang.DTO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhaHang.BUS
{
    public class MonAnBUS
    {
        private static MonAnBUS instance;

        public static MonAnBUS Instance
        {
            get
            {
                if (instance == null)
                    instance = new MonAnBUS();
                return instance;
            }
            private set => instance = value;
        }

        private MonAnBUS() { }

        public List<MonAnDTO> GetAllMonAn()
        {
            return MonAnDAO.Instance.GetAllMonAn();
        }

        public MonAnDTO GetMonAnByID(int maMonAn)
        {
            return MonAnDAO.Instance.GetMonAnByID(maMonAn);
        }

        public List<MonAnDTO> GetMonAnByDanhMuc(int maDanhMuc)
        {
            return MonAnDAO.Instance.GetMonAnByDanhMuc(maDanhMuc);
        }
        public List<MonAnDTO> SearchMonAnByTen(string tenMonAn)
        {
            return MonAnDAO.Instance.SearchMonAnByTen(tenMonAn);
        }        
        public List<MonAnDTO> SearchMonAnByTenAndDanhMuc(string tenMonAn, int maDanhMuc)
        {
            return MonAnDAO.Instance.SearchMonAnByTenAndDanhMuc (tenMonAn, maDanhMuc);
        }
        public bool InsertMonAn(string tenMonAn, string moTa, decimal gia, string path, int maDanhMuc, decimal giaGoc, decimal? phanTramGiam, decimal? soTienGiam)
        {
            return MonAnDAO.Instance.InsertMonAn(tenMonAn, moTa, gia, path, maDanhMuc, giaGoc, phanTramGiam, soTienGiam);
        }

        public bool InsertMonAn(MonAnDTO monAn)
        {

            return InsertMonAn(monAn.TenMonAn, monAn.MoTa, monAn.Gia, monAn.Path, monAn.MaDanhMuc, monAn.GiaGoc, monAn.PhanTramGiam, monAn.SoTienGiam);
        }


        public bool UpdateMonAn(int maMonAn, string tenMonAn, string moTa, decimal gia, string path, int maDanhMuc, decimal giaGoc, decimal? phanTramGiam, decimal? soTienGiam)
        {
            return MonAnDAO.Instance.UpdateMonAn(maMonAn, tenMonAn, moTa, gia, path, maDanhMuc, giaGoc, phanTramGiam, soTienGiam);
        }


        public bool UpdateMonAn(MonAnDTO monAn)
        {
            return UpdateMonAn(monAn.MaMonAn, monAn.TenMonAn, monAn.MoTa, monAn.Gia, monAn.Path, monAn.MaDanhMuc,
                monAn.GiaGoc, monAn.PhanTramGiam, monAn.SoTienGiam);
        }


        public bool DeleteMonAn(int maMonAn)
        {
            // Kiểm tra món ăn tồn tại
            MonAnDTO monAn = GetMonAnByID(maMonAn);

            // TODO: Kiểm tra xem món ăn có đang được sử dụng trong bảng khác không
            // Ví dụ: Kiểm tra trong bảng ChiTietHoaDon
            // bool isUsed = ChiTietHoaDonBUS.Instance.CheckMonAnExistsInHoaDon(maMonAn);
            // if (isUsed)
            //     return false;

            return MonAnDAO.Instance.DeleteMonAn(maMonAn);
        }


        public List<MonAnDTO> GetMonAnTheoGia(decimal giaMin, decimal giaMax)
        {
            if (giaMin < 0 || giaMax < giaMin)
                return new List<MonAnDTO>();

            return GetAllMonAn().Where(monAn => monAn.Gia >= giaMin && monAn.Gia <= giaMax).ToList();
        }

        public List<MonAnDTO> SortMonAnByPrice(bool isAscending = true)
        {
            if (isAscending)
                return GetAllMonAn().OrderBy(monAn => monAn.Gia).ToList();
            else
                return GetAllMonAn().OrderByDescending(monAn => monAn.Gia).ToList();
        }

        public List<MonAnDTO> SortMonAnByName(bool isAscending = true)
        {
            if (isAscending)
                return GetAllMonAn().OrderBy(monAn => monAn.TenMonAn).ToList();
            else
                return GetAllMonAn().OrderByDescending(monAn => monAn.TenMonAn).ToList();
        }

        public decimal GetMaxPrice()
        {
            var monAns = GetAllMonAn();
            if (monAns.Count == 0)
                return 0;

            return monAns.Max(monAn => monAn.Gia);
        }

        public decimal GetMinPrice()
        {
            var monAns = GetAllMonAn();
            if (monAns.Count == 0)
                return 0;

            return monAns.Min(monAn => monAn.Gia);
        }
    }
}
