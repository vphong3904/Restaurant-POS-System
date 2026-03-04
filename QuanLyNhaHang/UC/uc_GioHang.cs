using QuanLyNhaHang.BUS;
using QuanLyNhaHang.DTO;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyNhaHang.UC
{
    public partial class uc_GioHang : UserControl
    {
        public static uc_GioHang Instance;
        private List<uc_MonDaDat> danhSachMon = new List<uc_MonDaDat>();
        public FlowLayoutPanel GioHangPanel => flp_GioHang;

        public uc_GioHang()
        {
            InitializeComponent();
            Instance = this;
            flp_GioHang.Dock = DockStyle.Fill;
            flp_GioHang.WrapContents = false;
            flp_GioHang.FlowDirection = FlowDirection.TopDown;
            flp_GioHang.AutoScroll = true;
            this.Resize += (s, e) => CapNhatChieuRongMonAn();
        }

        private void CapNhatUI()
        {
            CapNhatChieuRongMonAn();
            uc_ThanhToan.Instance?.CapNhatTongTien();
        }
        private void CapNhatChieuRongMonAn()
        {
            foreach (var mon in danhSachMon)
            {
                mon.Width = flp_GioHang.ClientSize.Width;
            }
        }

        public void CapNhatHoacThemMon(MonAnDTO monAn, bool chiXem)
        {
            if (monAn == null) return;

            var gioHang = GioHangBUS.Instance.LayGioHang(); // Gọi 1 lần duy nhất
            var monGio = gioHang.FirstOrDefault(m => m.MaMonAn == monAn.MaMonAn);
            if (monGio == null) return;

            if (flp_GioHang.Controls.Count == 1 && flp_GioHang.Controls[0] is Label lbl && lbl.Text.Contains("trống"))
                flp_GioHang.Controls.Clear();

            var daCo = danhSachMon.FirstOrDefault(m => m.MaMon == monAn.MaMonAn);
            if (daCo != null)
            {
                daCo.SetData(monGio);
                daCo.ThietLapCheDo(chiXem);
            }
            else
            {
                var monControl = new uc_MonDaDat();
                monControl.SetData(monGio);
                monControl.ThietLapCheDo(chiXem);
                monControl.Margin = new Padding(0, 0, 0, 0);

                monControl.ThayDoiGioHang += (s, e) =>
                {
                    var uc = s as uc_MonDaDat;
                    if (uc != null)
                    {
                        var gio = GioHangBUS.Instance.LayGioHang(); // Gọi 1 lần ở đây
                        var tonTai = gio.Any(g => g.MaMonAn == uc.MaMon);

                        if (!tonTai)
                        {
                            danhSachMon.Remove(uc);
                            flp_GioHang.Controls.Remove(uc);

                            if (!gio.Any())
                            {
                                HienThiGioHangTrong();
                                uc_ThanhToan.Instance?.ResetThanhToanNeuGioHangTrong();
                            }
                        }
                        else
                        {
                            var monMoi = gio.First(m => m.MaMonAn == uc.MaMon);
                            uc.SetData(monMoi);
                        }
                    }

                    uc_ThanhToan.Instance?.CapNhatTongTien();
                };

                danhSachMon.Add(monControl);
                flp_GioHang.Controls.Add(monControl);
            }
            CapNhatUI();
        }

        public void LoadLaiGioHang(bool chiXem)
        {
            danhSachMon.Clear();
            flp_GioHang.Controls.Clear();

            var ds = GioHangBUS.Instance.LayGioHang();
            if (ds.Count == 0)
            {
                HienThiGioHangTrong();
                return;
            }

            foreach (var item in ds)
            {
                CapNhatHoacThemMon(new MonAnDTO
                {
                    MaMonAn = item.MaMonAn,
                    TenMonAn = item.TenMonAn,
                    Gia = item.Gia
                }, chiXem);
            }
        }

        public void ThemMonSoLuong(MonAnDTO monAn, int soLuong)
        {
            // Call modified ThemMon method with quantity
            GioHangBUS.Instance.ThemMon(monAn, soLuong);

            // Update UI
            LoadLaiGioHang(true);
        }
        public void CapNhatGioHangVoiChiTietHoaDon(int hoaDonID, bool chiXem)
        {
            danhSachMon.Clear();
            flp_GioHang.Controls.Clear();
            GioHangBUS.Instance.XoaTatCa();

            var chiTietHoaDon = ChiTietHoaDonBUS.Instance.LayChiTietTheoHoaDon(hoaDonID);

            if (chiTietHoaDon.Count > 0)
            {
                foreach (var item in chiTietHoaDon)
                {
                    var monAn = MonAnBUS.Instance.GetMonAnByID(item.MaMonAn);
                    if (monAn != null)
                    {
                        monAn.GiaGoc = monAn.GiaGoc; // nếu chưa set
                        ThemMonSoLuong(monAn, item.SoLuong); // chỉ thêm vào danh sách
                    }
                    else MessageBox.Show("Món đã bị xóa nhưng vẫn còn trong hóa đơn");
                }
                LoadLaiGioHang(chiXem);
                CapNhatUI();
            }
            else
            {
                HienThiGioHangTrong();
                uc_ThanhToan.Instance?.ResetThanhToanNeuGioHangTrong();
            }
        }





        private void HienThiGioHangTrong()
        {
            var lbl = new Label
            {
                Text = "Giỏ hàng đang trống...",
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Italic)
            };
            flp_GioHang.Controls.Add(lbl);
            CapNhatChieuRongMonAn();
        }

        public void XoaTatCaMon()
        {
            GioHangBUS.Instance.XoaTatCa();
            LoadLaiGioHang(true);
        }

        public decimal TinhTongTien()
        {
            return GioHangBUS.Instance.LayGioHang().Sum(m => m.Gia * m.SoLuong); // giá sau giảm
        }

        public decimal TinhTongTienGoc()
        {
            return GioHangBUS.Instance.LayGioHang().Sum(m => m.GiaGoc * m.SoLuong); // dùng giá gốc đã lưu
        }

        public decimal TinhTongGiamGia()
        {
            return TinhTongTienGoc() - TinhTongTien();
        }
    }
}
