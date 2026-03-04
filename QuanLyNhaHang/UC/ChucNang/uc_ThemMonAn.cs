using Guna.UI2.WinForms;
using QuanLyNhaHang.BUS;
using QuanLyNhaHang.DTO;
using QuanLyNhaHang.GUI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhaHang.UC.ChucNang
{
    public partial class uc_ThemMonAn : UserControl
    {
        public event EventHandler<MonAnDTO> OnSaved;
        private bool anhMacDinh = false;
        public uc_ThemMonAn()
        {
            InitializeComponent();
            LayDSDanhMucComboBox();
            txt_DuongDan.Enabled = false;

        }

        private void uc_ThemMonAn_Load(object sender, EventArgs e)
        {
            num_GiaGoc.KeyDown += GunaNumeric_KeyDown;
            num_GiaGoc.Leave += GunaNumeric_Leave;

            num_PhanTramGiam.KeyDown += GunaNumeric_KeyDown;
            num_PhanTramGiam.Leave += GunaNumeric_Leave;

            num_SoTienGiam.KeyDown += GunaNumeric_KeyDown;
            num_SoTienGiam.Leave += GunaNumeric_Leave;
        }
        public void LayDSDanhMucComboBox()
        {
            List<DanhMucDTO> dsDanhMuc = DanhMucBUS.Instance.GetAllDanhMuc();
            cmb_DanhMuc.DataSource = dsDanhMuc;
            cmb_DanhMuc.DisplayMember = "TenDanhMuc";
            cmb_DanhMuc.ValueMember = "MaDanhMuc";
        }

        private void lbl_BackToUc_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var mainForm = this.FindForm() as frm_MainForm;
            if (mainForm != null)
            {
                var ucMonAn = new uc_MonAn();
                mainForm.ShowControl(ucMonAn);
            }
        }

        private string duongDanDayDu;

        private void btn_LoadAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Title = "Chọn ảnh";
            open.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (open.ShowDialog() == DialogResult.OK)
            {
                string fullPath = open.FileName;

                // Hiển thị ảnh
                pic_MonAn.SizeMode = PictureBoxSizeMode.StretchImage;
                pic_MonAn.Image = Image.FromFile(fullPath);

                // Lấy TÊN file ảnh (VD: pho_bo.png)
                string fileName = Path.GetFileName(fullPath);

                // Gán vào textbox hoặc biến để lưu về sau
                txt_DuongDan.Text = fileName;

                // Lưu đường dẫn đầy đủ nếu muốn copy ảnh vào thư mục Images
                duongDanDayDu = fullPath;
            }
        }

        private string SaveDefaultImageAndReturnFileName()
        {
            try
            {
                // Lấy thư mục gốc của project
                string projectRoot = Path.Combine(Directory.GetParent(Application.StartupPath).Parent.FullName);
                string folderSave = Path.Combine(projectRoot, "Images");

                // Tạo thư mục nếu chưa có
                if (!Directory.Exists(folderSave))
                    Directory.CreateDirectory(folderSave);

                // Tên file cố định cho ảnh mặc định
                string fileName = "LogoApp.png";
                string targetPath = Path.Combine(folderSave, fileName);

                // Kiểm tra xem ảnh mặc định đã tồn tại chưa
                if (!File.Exists(targetPath))
                {
                    // Nếu chưa tồn tại, tạo mới từ Resources
                    using (Bitmap bmp = new Bitmap(Properties.Resources.LogoApp))
                    {
                        bmp.Save(targetPath, System.Drawing.Imaging.ImageFormat.Png);
                    }
                }

                anhMacDinh = true;

                // Gán lại đường dẫn đầy đủ
                duongDanDayDu = targetPath;

                return fileName;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu ảnh mặc định: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            string tenMon = txt_TenMon.Text.Trim();
            if (string.IsNullOrWhiteSpace(tenMon))
            {
                MessageBox.Show("Vui lòng nhập tên món ăn!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_TenMon.Focus();
                return;
            }

            if (!decimal.TryParse(num_GiaGoc.Text, out decimal giaGoc))
            {
                MessageBox.Show("Giá không được để trống!");
                return;
            }

            string moTa = txt_MoTa.Text.Trim();

            string path = string.IsNullOrWhiteSpace(txt_DuongDan.Text) ? SaveDefaultImageAndReturnFileName() : txt_DuongDan.Text.Trim();

            decimal giaDaGiam = giaGoc;
            decimal phanTramGiam = num_PhanTramGiam.Enabled ? num_PhanTramGiam.Value : 0;
            decimal soTienGiam = num_SoTienGiam.Enabled ? num_SoTienGiam.Value : 0;

            // Nếu đang chọn giảm theo phần trăm
            if (num_PhanTramGiam.Enabled && !num_SoTienGiam.Enabled)
            {
                giaDaGiam = giaGoc * (1 - (phanTramGiam / 100));
            }
            // Nếu đang chọn giảm theo số tiền
            else if (num_SoTienGiam.Enabled && !num_PhanTramGiam.Enabled)
            {
                if (soTienGiam > giaGoc)
                {
                    MessageBox.Show("Số tiền giảm không được lớn hơn giá gốc!");
                    return;
                }

                giaDaGiam = giaGoc - soTienGiam;
            }


            int maDanhMuc = cmb_DanhMuc.SelectedValue != null ? Convert.ToInt32(cmb_DanhMuc.SelectedValue) : 0;

            MonAnDTO monAn = new MonAnDTO
            {
                TenMonAn = tenMon,
                MoTa = moTa,
                Gia = giaDaGiam,
                Path = path,
                MaDanhMuc = maDanhMuc,
                GiaGoc = giaGoc,
                PhanTramGiam = phanTramGiam,
                SoTienGiam = soTienGiam
            };

            string projectRoot = Path.Combine(Directory.GetParent(Application.StartupPath).Parent.FullName);
            string folderSave = Path.Combine(projectRoot, "Images");

            if (!Directory.Exists(folderSave))
                Directory.CreateDirectory(folderSave);

            string originalFileName = Path.GetFileName(duongDanDayDu);
            string fileNameOnly = Path.GetFileNameWithoutExtension(originalFileName);
            string ext = Path.GetExtension(originalFileName);
            string fileName = originalFileName;

            string targetPath = Path.Combine(folderSave, fileName);
            int count = 1;

            if (!anhMacDinh)
            {
                // Nếu file đã tồn tại thì thêm hậu tố để tránh trùng
                while (File.Exists(targetPath))
                {
                    fileName = $"{fileNameOnly}-{count}{ext}";
                    targetPath = Path.Combine(folderSave, fileName);
                    count++;
                }

                // Dùng duongDanDayDu là đường dẫn gốc để sao chép
                File.Copy(duongDanDayDu, targetPath);
            }

            monAn.Path = fileName;

            bool add = MonAnBUS.Instance.InsertMonAn(monAn);
            if (add)
            {

                DialogResult result = HienThiMessageBox.Show("Thành công", "Thêm thành công, bạn có muốn trở về không?", MessageBoxButtons.YesNo);
                OnSaved?.Invoke(this, monAn);
                // Nếu YES thì mới thoát, còn NO thì giữ nguyên màn hình
                if (result == DialogResult.Yes)
                {
                    var mainForm = this.FindForm() as frm_MainForm;
                    if (mainForm != null)
                    {
                        var ucMonAn = new uc_MonAn();
                        mainForm.ShowControl(ucMonAn);
                    }
                }
            }
            else
            {
                HienThiMessageBox.Show("Thất bại", "Thêm thất bại!", MessageBoxButtons.OK);
            }
        }


        private void TinhGiaSauGiam()
        {
            decimal giaGoc = num_GiaGoc.Value;
            decimal giaDaGiam = giaGoc;

            if (num_PhanTramGiam.Enabled && !num_SoTienGiam.Enabled)
            {
                decimal phanTram = num_PhanTramGiam.Value;
                giaDaGiam = giaGoc * (1 - phanTram / 100);
            }
            else if (num_SoTienGiam.Enabled && !num_PhanTramGiam.Enabled)
            {
                decimal soTien = num_SoTienGiam.Value;
                giaDaGiam = giaGoc - soTien;
            }
            else
            {
                // Nếu cả hai đều enabled hoặc đều disabled thì giữ giá gốc
                giaDaGiam = giaGoc;
            }

            // Đảm bảo không âm
            if (giaDaGiam < 0)
                giaDaGiam = 0;

            txt_GiaSauGiam.Text = Math.Round(giaDaGiam, 2).ToString("0.00");
        }


        private void num_PhanTramGiam_ValueChanged(object sender, EventArgs e)
        {

            if (num_PhanTramGiam.Value > 0)
            {
                num_SoTienGiam.Enabled = false;
            }
            else
            {
                num_SoTienGiam.Enabled = true;
            }


            TinhGiaSauGiam();
        }

        private void num_SoTienGiam_ValueChanged(object sender, EventArgs e)
        {
            if (num_SoTienGiam.Value > 0)
            {
                num_PhanTramGiam.Enabled = false;
            }
            else
            {
                num_PhanTramGiam.Enabled = true;
            }

            TinhGiaSauGiam();
        }

        private void num_GiaGoc_ValueChanged(object sender, EventArgs e)
        {
            TinhGiaSauGiam();
        }
        private void GunaNumeric_KeyDown(object sender, KeyEventArgs e)
        {
            var num = sender as Guna.UI2.WinForms.Guna2NumericUpDown;
            if (e.KeyCode == Keys.Enter)
            {
                HandleNumericText(num);
                e.Handled = true;
                e.SuppressKeyPress = true;

                // Move focus để "kết thúc" control
                this.SelectNextControl(num, true, true, true, true);
            }
        }

        private void GunaNumeric_Leave(object sender, EventArgs e)
        {
            var num = sender as Guna.UI2.WinForms.Guna2NumericUpDown;
            HandleNumericText(num);
        }

        private void HandleNumericText(Guna.UI2.WinForms.Guna2NumericUpDown num)
        {
            if (string.IsNullOrWhiteSpace(num.Text))
            {
                num.Value = 0;
                num.Text = "0.00";
                return;
            }

            if (decimal.TryParse(num.Text, out decimal parsed))
            {
                parsed = Math.Round(parsed, 2);
                parsed = Math.Max(num.Minimum, Math.Min(num.Maximum, parsed));
                num.Value = parsed;
                num.Text = parsed.ToString("0.00");
            }
            else
            {
                num.Value = 0;
                num.Text = "0.00";
            }
        }
    }
}