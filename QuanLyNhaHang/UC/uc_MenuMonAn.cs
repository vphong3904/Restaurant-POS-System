using Guna.UI2.WinForms;
using QuanLyNhaHang.BUS;
using QuanLyNhaHang.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Menu;

namespace QuanLyNhaHang.UC
{
    public partial class uc_MenuMonAn : UserControl
    {
        private int maDanhMucDangChon = -1;
        private Label lbl_ThongBao;

        public uc_MenuMonAn()
        {
            InitializeComponent();
            flp_DanhSachMonAn.AutoScroll = true;
            flp_DanhSachMonAn.WrapContents = true;
            flp_DanhSachMonAn.FlowDirection = FlowDirection.LeftToRight;

            flp_DanhMuc.AutoScroll = true;
            flp_DanhMuc.WrapContents = false; ;
            flp_DanhMuc.FlowDirection = FlowDirection.TopDown;

            LoadDanhMucButtons();
        }
        private void LoadDanhMucButtons()
        {
            flp_DanhMuc.Controls.Clear();
            flp_DanhMuc.Margin = new Padding(0, 0, 0, 0);
            // 💡 Tạo nút "Tất cả"
            Guna2Button btn_TatCa = new Guna2Button();
            btn_TatCa.Text = "Tất cả";
            btn_TatCa.Height = 50;
            btn_TatCa.Width = flp_DanhMuc.Width;
            btn_TatCa.FillColor = Color.LightCoral;
            btn_TatCa.AutoSize = false;
            btn_TatCa.Margin = new Padding(0,0,0,0);

            btn_TatCa.Click += (s, e) =>
            {
                LoadTatCaMonAn(); // Hàm load toàn bộ món ăn không lọc danh mục
            };

            flp_DanhMuc.Controls.Add(btn_TatCa);
            flp_DanhMuc.PerformLayout();
            flp_DanhMuc.Refresh();

            // 🧩 Các nút danh mục khác
            List<DanhMucDTO> danhMucList = DanhMucBUS.Instance.GetAllDanhMuc();

            foreach (DanhMucDTO dm in danhMucList)
            {
                Guna2Button btn = new Guna2Button();
                btn.Text = dm.TenDanhMuc;
                btn.Tag = dm.MaDanhMuc;
                btn.Height = 50;
                btn.Width = flp_DanhMuc.Width;
                btn.AutoSize = false;
                btn.Margin = new Padding(0,0,0,0);

                btn.Click += (s, e) =>
                {
                    int maDanhMuc = (int)((Guna2Button)s).Tag;
                    maDanhMucDangChon = maDanhMuc;
                    LoadMonAnTheoDanhMuc(maDanhMuc);
                };

                flp_DanhMuc.Controls.Add(btn);
                flp_DanhMuc.PerformLayout();
                flp_DanhMuc.Refresh();
            }
        }

        private void LoadMonAnTheoDanhMuc(int maDanhMuc)
        {
            flp_DanhSachMonAn.Controls.Clear();
            flp_DanhSachMonAn.Margin = new Padding(0, 0, 0, 0);

            List<MonAnDTO> monAnList = MonAnBUS.Instance.GetMonAnByDanhMuc(maDanhMuc);

            foreach (MonAnDTO monAn in monAnList)
            {
                uc_CardMonAn card = new uc_CardMonAn();
                card.SetData(monAn); // dùng hàm SetData(MonAnDTO) bên trong UC
                card.ThemVaoGioHangClick += Card_ThemVaoGioHangClick;
                flp_DanhSachMonAn.Controls.Add(card);
            }
        }

        private void LoadTatCaMonAn()
        {
            maDanhMucDangChon = -1;

            flp_DanhSachMonAn.Controls.Clear();
            flp_DanhSachMonAn.Margin = new Padding(0, 0, 0, 0);

            List<MonAnDTO> monAnList = MonAnBUS.Instance.GetAllMonAn();

            foreach (MonAnDTO monAn in monAnList)
            {
                uc_CardMonAn card = new uc_CardMonAn();
                card.SetData(monAn);
                card.ThemVaoGioHangClick += Card_ThemVaoGioHangClick;
                flp_DanhSachMonAn.Controls.Add(card);
            }
        }
        private void AddThongBaoLabel()
        {
            lbl_ThongBao = new Label()
            {
                Text = "Không tìm thấy món nào!",
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Italic)
            };
        }

        private void txt_Search_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_Search.PerformClick();
            }
        }
        private void Card_ThemVaoGioHangClick(object sender, MonAnDTO monAn)
        {
            GioHangBUS.Instance.ThemMon(monAn); // Thêm vào giỏ

            uc_GioHang.Instance.CapNhatHoacThemMon(monAn, false); // Load lại giỏ hàng
        }


        private void btn_Search_Click(object sender, EventArgs e)
        {
            string tuKhoa = txt_Search.Text.Trim();
            List<MonAnDTO> ketQua = new List<MonAnDTO>();

            if (maDanhMucDangChon == -1)
            {
                // Tìm trong tất cả
                ketQua = MonAnBUS.Instance.SearchMonAnByTen(tuKhoa);
            }
            else
            {
                // Tìm trong danh mục cụ thể
                ketQua = MonAnBUS.Instance.SearchMonAnByTenAndDanhMuc(tuKhoa, maDanhMucDangChon);
            }

            flp_DanhSachMonAn.Controls.Clear(); // Xoá trước

            if (ketQua.Count == 0)
            {
                AddThongBaoLabel();
                flp_DanhSachMonAn.Controls.Add(lbl_ThongBao);
            }
            else
            {

                foreach (MonAnDTO mon in ketQua)
                {
                    uc_CardMonAn card = new uc_CardMonAn();
                    card.SetData(mon);
                    card.ThemVaoGioHangClick += Card_ThemVaoGioHangClick;
                    flp_DanhSachMonAn.Controls.Add(card);
                }
            }
        }
    }
}
