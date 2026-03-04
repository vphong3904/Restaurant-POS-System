using QuanLyNhaHang.DAO;
using QuanLyNhaHang.DTO;
using System.Collections.Generic;

namespace QuanLyNhaHang.BUS
{
    public class TaiKhoanBUS
    {
        private static TaiKhoanBUS instance;
        public static TaiKhoanBUS Instance
        {
            get
            {
                if (instance == null)
                    instance = new TaiKhoanBUS();
                return instance;
            }
        }

        private TaiKhoanBUS() { }

        public List<TaiKhoanDTO> LayDanhSachTaiKhoan()
        {
            return TaiKhoanDAO.Instance.GetAllTaiKhoan();
        }

        public bool ThemTaiKhoan(TaiKhoanDTO tk)
        {
            return TaiKhoanDAO.Instance.InsertTaiKhoan(tk.Email, tk.MatKhau, tk.TenHienThi, tk.Avatar, tk.LoaiTaiKhoan, tk.TrangThai);
        }
        public bool SuaTaiKhoan(TaiKhoanDTO tk)
        {
            return TaiKhoanDAO.Instance.UpdateTaiKhoan(tk.ID, tk.Email, tk.MatKhau, tk.TenHienThi, tk.Avatar, tk.LoaiTaiKhoan, tk.TrangThai);
        }

        public bool XoaTaiKhoan(int id)
        {
            return TaiKhoanDAO.Instance.DeleteTaiKhoan(id);
        }

        public TaiKhoanDTO KiemTraDangNhap(string email, string matKhau)
        {
            return TaiKhoanDAO.Instance.KiemTraDangNhap(email, matKhau);
        }

        public bool DoiMatKhau(int id, string matKhauMoi)
        {
            return TaiKhoanDAO.Instance.DoiMatKhau(id, matKhauMoi);
        }
    }
}
