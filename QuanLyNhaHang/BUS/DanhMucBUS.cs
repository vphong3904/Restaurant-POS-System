using QuanLyNhaHang.DAO;
using QuanLyNhaHang.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhaHang.BUS
{
    public class DanhMucBUS
    {
        private static DanhMucBUS instance;

        public static DanhMucBUS Instance
        {
            get
            {
                if (instance == null)
                    instance = new DanhMucBUS();
                return instance;
            }
            private set => instance = value;
        }

        private DanhMucBUS() { }
        public List<DanhMucDTO> GetAllDanhMuc()
        {
            return DanhMucDAO.GetAllDanhMuc();
        }
    }
}
