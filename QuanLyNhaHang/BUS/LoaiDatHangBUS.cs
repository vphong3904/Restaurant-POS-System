using QuanLyNhaHang.DAO;
using QuanLyNhaHang.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhaHang.BUS
{
    public class LoaiDatHangBUS
    {
        private static LoaiDatHangBUS instance;

        public static LoaiDatHangBUS Instance
        {
            get
            {
                if (instance == null)
                    instance = new LoaiDatHangBUS();
                return instance;
            }
            private set => instance = value;
        }

        private LoaiDatHangBUS() { }
        public List<LoaiDatHangDTO> GetAllLoaiDat()
        {
            return LoaiDatHangDAO.GetAllLoaiDat();
        }
    }
}
