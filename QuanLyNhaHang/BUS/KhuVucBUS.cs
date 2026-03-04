using QuanLyNhaHang.DAO;
using QuanLyNhaHang.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhaHang.BUS
{
    public class KhuVucBUS
    {
        private static KhuVucBUS instance;

        public static KhuVucBUS Instance
        {
            get
            {
                if (instance == null)
                    instance = new KhuVucBUS();
                return instance;
            }
            private set => instance = value;
        }

        private KhuVucBUS() { }

        public List<KhuVucDTO> GetAllKhuVuc()
        {
            return KhuVucDAO.Instance.GetAll();
        }
        public KhuVucDTO GetKhuVucByID(int khuVucID)
        {
            return KhuVucDAO.Instance.GetKhuVucByID(khuVucID);
        }

        public int GetKhuVucByName(string tenKhu)
        {
            if (string.IsNullOrWhiteSpace(tenKhu))
            {
                throw new ArgumentException("Tên khu không được để trống.");
            }

            return KhuVucDAO.Instance.GetKhuVucByName(tenKhu);
        }

        public bool InsertKhuVuc(string tenKhu, string moTa)
        {
            KhuVucDTO khuVuc = new KhuVucDTO
            {
                TenKhu = tenKhu,
                MoTa = moTa
            };
            return KhuVucDAO.Instance.InsertKhuVuc(khuVuc);
        }

        public bool InsertKhuVuc(KhuVucDTO khuVuc)
        {
            return KhuVucDAO.Instance.InsertKhuVuc(khuVuc);
        }

        public bool UpdateKhuVuc(int id, string tenKhu, string moTa)
        {
            KhuVucDTO khuVuc = new KhuVucDTO
            {
                ID = id,
                TenKhu = tenKhu,
                MoTa = moTa
            };
            return KhuVucDAO.Instance.UpdateKhuVuc(khuVuc);
        }

        public bool UpdateKhuVuc(KhuVucDTO khuVuc)
        {
            return KhuVucDAO.Instance.UpdateKhuVuc(khuVuc);
        }

        public bool DeleteKhuVuc(int id)
        {
            return KhuVucDAO.Instance.DeleteKhuVuc(id);
        }
    }
}
