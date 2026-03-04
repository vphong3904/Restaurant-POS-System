using QuanLyNhaHang.DAO;
using QuanLyNhaHang.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhaHang.BUS
{
    public class BanBUS
    {
        private static BanBUS instance;

        public static BanBUS Instance
        {
            get
            {
                if (instance == null)
                    instance = new BanBUS();
                return instance;
            }
            private set => instance = value;
        }

        private BanBUS() { }

        public List<BanDTO> GetAllBan()
        {
            return BanDAO.Instance.GetAll();
        }

        public bool InsertBan(int soBan, int soChoNgoi, int trangThai, int khuVucID)
        {
            BanDTO ban = new BanDTO
            {
                SoBan = soBan,
                SoChoNgoi = soChoNgoi,
                TrangThai = trangThai,
                KhuVucID = khuVucID
            };
            return BanDAO.Instance.InsertBan(ban);
        }

        public List<BanDTO> GetBanByKhuVuc(int khuVucID)
        {
            return BanDAO.Instance.GetBanByKhuVuc(khuVucID);
        }
        public BanDTO GetBanBySoBan(int soBan)
        {
            return BanDAO.Instance.GetBanBySoBan(soBan);
        }

        public bool CapNhatTrangThaiBan(int banID, int trangThai)
        {
            return BanDAO.Instance.CapNhatTrangThaiBan(banID, trangThai);
        }

        public bool InsertBan(BanDTO ban)
        {
            return BanDAO.Instance.InsertBan(ban);
        }

        public bool UpdateBan(int id, int soBan, int soChoNgoi, int trangThai, int khuVucID)
        {
            BanDTO ban = new BanDTO
            {
                ID = id,
                SoBan = soBan,
                SoChoNgoi = soChoNgoi,
                TrangThai = trangThai,
                KhuVucID = khuVucID
            };
            return BanDAO.Instance.UpdateBan(ban);
        }

        public bool UpdateBan(BanDTO ban)
        {
            return BanDAO.Instance.UpdateBan(ban);
        }

        public bool DeleteBan(int id)
        {
            return BanDAO.Instance.DeleteBan(id);
        }
    }
}
