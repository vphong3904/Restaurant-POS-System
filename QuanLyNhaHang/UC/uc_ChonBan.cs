using Guna.UI2.WinForms;
using QuanLyNhaHang.BUS;
using QuanLyNhaHang.DTO;
using QuanLyNhaHang.GUI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyNhaHang.UC
{
    public enum ChucNangChonBan
    {
        DatBan,
        QuanLyBan,
        ChuyenBan,
        GopBan
    }

    public partial class uc_ChonBan : UserControl
    {
        public uc_ChonBan() : this(ChucNangChonBan.QuanLyBan) { }
        private frm_MainForm mainForm;
        private uc_POS ucPOS;
        private Action<BanDTO> onBanChonCallback;
        private ChucNangChonBan chucNang;

        public uc_ChonBan(ChucNangChonBan chucNang, Action<BanDTO> onBanChonCallback = null, frm_MainForm mainForm = null, uc_POS ucPOS = null)
        {
            InitializeComponent();
            this.chucNang = chucNang;
            this.onBanChonCallback = onBanChonCallback;
            this.mainForm = mainForm;
            this.ucPOS = ucPOS;

            flp_ListBan.AutoScroll = true;
            flp_ListBan.WrapContents = true;
            flp_ListBan.FlowDirection = FlowDirection.LeftToRight;
        }

        private void uc_Ban_Load(object sender, EventArgs e)
        {
            List<KhuVucDTO> dsKhuVuc = KhuVucBUS.Instance.GetAllKhuVuc();
            cmb_KhuVuc.DataSource = dsKhuVuc;
            cmb_KhuVuc.DisplayMember = "TenKhu";
            cmb_KhuVuc.ValueMember = "ID";

            var khuVucA = dsKhuVuc.FirstOrDefault(k => k.TenKhu == "KhuA");
            if (khuVucA != null)
            {
                cmb_KhuVuc.SelectedValue = khuVucA.ID;
                LoadDanhSachBan(khuVucA.ID);
                UpdateMoTaTextBox();
            }
        }

        private void UpdateMoTaTextBox()
        {
            if (cmb_KhuVuc.SelectedItem is KhuVucDTO khuVuc)
                txt_MoTa.Text = khuVuc.MoTa ?? string.Empty;
            else
                txt_MoTa.Text = string.Empty;
        }

        private void cmb_KhuVuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_KhuVuc.SelectedValue != null && int.TryParse(cmb_KhuVuc.SelectedValue.ToString(), out int khuVucID))
            {
                LoadDanhSachBan(khuVucID);
                UpdateMoTaTextBox();
            }
        }

        private void LoadDanhSachBan(int khuVucID)
        {
            flp_ListBan.Controls.Clear();
            var dsBan = BanBUS.Instance.GetBanByKhuVuc(khuVucID);
            foreach (var ban in dsBan)
            {
                if (ban.ID > 0)
                {
                    var btn = TaoButtonBan(ban);
                    flp_ListBan.Controls.Add(btn);
                }
            }
        }

        private Guna2Button TaoButtonBan(BanDTO ban)
        {
            var btn = new Guna2Button
            {
                Text = $"Bàn {ban.SoBan}",
                Width = 100,
                Height = 60,
                Margin = new Padding(5),
                Tag = ban
            };

            switch (ban.TrangThai)
            {
                case 0: btn.FillColor = Color.LimeGreen; break;
                case 1: btn.FillColor = Color.Orange; break;
                default: btn.FillColor = Color.Gray; break;
            }

            btn.Click += BtnBan_Click;

            return btn;
        }

        private void BtnBan_Click(object sender, EventArgs e)
        {
            var btn = sender as Guna2Button;
            var ban = btn.Tag as BanDTO;

            switch (chucNang)
            {
                case ChucNangChonBan.DatBan:
                    if (ban.TrangThai == 0)
                    {
                        // Khi chọn bàn đặt hàng, gọi lại callback và hiển thị giao diện POS
                        onBanChonCallback?.Invoke(ban);
                        mainForm?.ShowControl(ucPOS);
                    }
                    else
                    {
                        HienThiMessageBox.Show("Bàn đang được sử dụng!", "Thông báo", MessageBoxButtons.OK);
                        onBanChonCallback?.Invoke(ban);
                        mainForm?.ShowControl(ucPOS);
                    }
                    break;

                case ChucNangChonBan.ChuyenBan:
                case ChucNangChonBan.GopBan:
                    onBanChonCallback?.Invoke(ban);
                    break;

                case ChucNangChonBan.QuanLyBan:
                    {
                        var hoaDon = HoaDonBUS.Instance.LayHoaDonChuaThanhToanTheoBan(ban.ID);

                        if (hoaDon != null)
                        {
                            uc_Ban.PanelBan = true;
                            uc_GioHang.Instance.CapNhatGioHangVoiChiTietHoaDon(hoaDon.ID,false);
                            uc_Ban.Instance.CapNhatThongTinBan(ban.ID, hoaDon.MaSoHD);
                            if (ban.TrangThai == 1)
                            {
                                HienThiMessageBox.Show("Bàn đang được sử dụng!", "Thông báo", MessageBoxButtons.OK);
                            }

                        }
                        else
                        {
                            uc_Ban.PanelBan = false; ;
                            if (ban.TrangThai == 0) // Bàn đang phục vụ
                            {
                                // Lấy lại form chính và uc_POS từ uc_Ban
                                var ucBan = (uc_Ban)this.Parent.Parent;
                                var mainForm = ucBan.mainForm;  // hoặc dùng truyền trực tiếp qua constructor
                                var ucPOS = new uc_POS(mainForm);
                                mainForm.ShowControl(ucPOS);
                                ucPOS.TraVeBanDaChon(ban); // set bàn và hóa đơn vào POS
                            }
                        }
                    }
                    break;
            }
        }

        private void btn_ResetBanTrong_Click(object sender, EventArgs e)
        {
            if (cmb_KhuVuc.SelectedValue == null) return;
            int khuVucID = Convert.ToInt32(cmb_KhuVuc.SelectedValue);
            var dsBan = BanBUS.Instance.GetBanByKhuVuc(khuVucID);

            foreach (var ban in dsBan)
            {
                if (ban.TrangThai != 1) continue;

                var hoaDon = HoaDonBUS.Instance.LayHoaDonChuaThanhToanTheoBan(ban.ID);

                if (hoaDon == null)
                {
                    BanBUS.Instance.CapNhatTrangThaiBan(ban.ID, 0);
                }
                else
                {
                    var chiTietList = ChiTietHoaDonBUS.Instance.LayChiTietTheoHoaDon(hoaDon.ID);
                    if (chiTietList == null || chiTietList.Count == 0)
                    {
                        BanBUS.Instance.CapNhatTrangThaiBan(ban.ID, 0);
                        HoaDonBUS.Instance.XoaHoaDon(hoaDon.ID);
                    }
                }
            }

            LoadDanhSachBan(khuVucID);
            MessageBox.Show("Đã cập nhật các bàn trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
