using QuanLyNhaHang.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhaHang.DAO
{
    public class LoaiDatHangDAO
    {
        public static LoaiDatHangDAO instance;

        public static LoaiDatHangDAO Instance
        {
            get
            {
                if (instance == null)
                    instance = new LoaiDatHangDAO();
                return instance;
            }
            private set => instance = value;
        }

        private LoaiDatHangDAO() { }

        public static List<LoaiDatHangDTO> GetAllLoaiDat()
        {
            List<LoaiDatHangDTO> loaiDatList = new List<LoaiDatHangDTO>();
            try
            {
                string query = "SELECT * FROM LoaiDatHang";

                DataTable data = DataProvider.Instance.ExecuteQuery(query);

                foreach (DataRow row in data.Rows)
                {
                    LoaiDatHangDTO loaiDat = new LoaiDatHangDTO(row);
                    loaiDatList.Add(loaiDat);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi lấy danh sách món ăn: " + ex.Message);
            }

            return loaiDatList;
        }
    }
}
