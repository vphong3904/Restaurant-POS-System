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
namespace QuanLyNhaHang.UC
{
    public partial class uc_CardMonAn : UserControl
    {
        private MonAnDTO monAn;

        // Khai báo sự kiện khi click vào nút thêm vào giỏ hàng
        public event EventHandler<MonAnDTO> ThemVaoGioHangClick;

        public uc_CardMonAn()
        {
            InitializeComponent();
            txt_MoTa.Enabled = false;
            pic_DoAn.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        public void SetData(MonAnDTO monAn)
        {
            this.monAn = monAn;

            lbl_TenThucAn.Text = monAn.TenMonAn;
            txt_MoTa.Text = monAn.MoTa;

            decimal giaGoc = monAn.GiaGoc;
            decimal giaSauGiam = giaGoc;
            string textGiamGia = "";

            // Áp dụng giảm giá nếu có
            if (monAn.PhanTramGiam.HasValue && monAn.PhanTramGiam.Value > 0)
            {
                giaSauGiam = giaGoc - (giaGoc * monAn.PhanTramGiam.Value / 100);
                textGiamGia = $"-{monAn.PhanTramGiam.Value}%";
            }
            else if (monAn.SoTienGiam.HasValue && monAn.SoTienGiam.Value > 0)
            {
                giaSauGiam = giaGoc - monAn.SoTienGiam.Value;
                textGiamGia = $"-{monAn.SoTienGiam.Value.ToString("N0")} đ";
            }

            // Hiển thị giá và giảm giá
            if (giaSauGiam < giaGoc)
            {
                lbl_GiaGoc.Text = giaGoc.ToString("N0") + "đ";
                lbl_GiaGoc.Font = new Font(lbl_GiaGoc.Font, FontStyle.Strikeout);

                lbl_GiaSauGiam.Text = giaSauGiam.ToString("N0") + "đ";
                lbl_GiaSauGiam.Visible = true;

                lbl_GiamGia.Text = textGiamGia;
                lbl_GiamGia.Visible = true;
            }
            else
            {
                lbl_GiaGoc.Text = giaGoc.ToString("N0") + "đ";
                lbl_GiaGoc.Font = new Font(lbl_GiaGoc.Font, FontStyle.Regular);
                lbl_GiaSauGiam.Visible = false;
                lbl_GiamGia.Visible = false;
            }

            string projectRoot = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\.."));
            string fullPath = Path.Combine(projectRoot, "Images", monAn.Path);

            if (File.Exists(fullPath))
            {
                pic_DoAn.Image = Image.FromFile(fullPath);
            }
            else
            {
                pic_DoAn.Image = Properties.Resources.LogoApp;
            }
        }



        // Xử lý sự kiện khi click vào nút thêm vào giỏ hàng

        private void btn_ThemGioHang_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem monAn có hợp lệ không trước khi thêm vào giỏ hàng
                if (monAn == null)
                {
                    MessageBox.Show("Món ăn không hợp lệ!");
                    return;
                }

                // Kiểm tra xem món ăn đã có trong giỏ hàng chưa
                var gioHang = GioHangBUS.Instance.LayGioHang();
                var monGioHang = gioHang?.FirstOrDefault(m => m.MaMonAn == monAn.MaMonAn);

                if (monGioHang != null)
                {
                    // Nếu món ăn đã có trong giỏ, tăng số lượng
                    GioHangBUS.Instance.TangSoLuong(monAn.MaMonAn);
                }
                else
                {
                    // Nếu món ăn chưa có trong giỏ, thêm món vào giỏ
                    GioHangBUS.Instance.ThemMonVaoGioHang(monAn);
                }

                // Cập nhật giỏ hàng sau khi thêm món
                if (this.InvokeRequired)
                {
                    // Nếu cần, gọi hàm trong luồng UI
                    this.Invoke(new Action(() =>
                    {
                        uc_GioHang.Instance.CapNhatHoacThemMon(monAn,true);
                    }));
                }
                else
                {
                    // Nếu đã ở trong luồng UI, gọi trực tiếp
                    uc_GioHang.Instance.CapNhatHoacThemMon(monAn,true);
                }
            }
            catch (Exception ex)
            {
                // Xử lý lỗi nếu có
                MessageBox.Show("Có lỗi khi thêm món vào giỏ hàng: " + ex.Message);
            }
        }

    }
}
