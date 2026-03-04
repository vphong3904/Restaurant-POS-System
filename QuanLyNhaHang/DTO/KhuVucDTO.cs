using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhaHang.DTO
{
    public class KhuVucDTO
    {
        public int ID { get; set; }
        public string TenKhu { get; set; }
        public string MoTa { get; set; }

        public KhuVucDTO() { }

        public KhuVucDTO(int id, string tenKhu, string moTa)
        {
            ID = id;
            TenKhu = tenKhu;
            MoTa = moTa;
        }

        public KhuVucDTO(DataRow row)
        {
            ID = Convert.ToInt32(row["ID"]);
            TenKhu = row["TenKhu"].ToString();
            MoTa = row["MoTa"] != DBNull.Value ? row["MoTa"].ToString() : null;
        }
    }
}
