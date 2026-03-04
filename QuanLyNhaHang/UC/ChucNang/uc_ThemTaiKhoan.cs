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
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhaHang.UC.ChucNang
{
    public partial class uc_ThemTaiKhoan : UserControl
    {
        public event EventHandler<TaiKhoanDTO> OnSaved;
        private bool anhMacDinh = false;
        public uc_ThemTaiKhoan()
        {
            InitializeComponent();
            LoadComboBoxTrangThai();
            LoadComboBoxLoaiTK();
            txt_DuongDan.Enabled = false;
            
        }
        
        private void LoadComboBoxTrangThai()
        {
            cmb_TrangThai.Items.Add(new ComboBoxItemBUS(0, "Hoạt động"));
            cmb_TrangThai.Items.Add(new ComboBoxItemBUS(1, "Bị khóa"));
            cmb_TrangThai.SelectedIndex = 0; //Mặc định là hoạt động
        }
        private void LoadComboBoxLoaiTK()
        {
            cmb_LoaiTK.Items.Add(new ComboBoxItemBUS(0, "Admin"));
            cmb_LoaiTK.Items.Add(new ComboBoxItemBUS(1, "Sub Admin"));
            cmb_LoaiTK.Items.Add(new ComboBoxItemBUS(2, "Nhân viên"));
            cmb_LoaiTK.SelectedIndex = 2; //Mặc định là nhân viên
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
                pic_Avatar.SizeMode = PictureBoxSizeMode.StretchImage;
                pic_Avatar.Image = Image.FromFile(fullPath);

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

        private void lbl_BackToUc_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var mainForm = this.FindForm() as frm_MainForm;
            if (mainForm != null)
            {
                var ucTaiKhoan = new uc_TaiKhoan();
                mainForm.ShowControl(ucTaiKhoan);
            }
        }
        private void btn_Save_Click(object sender, EventArgs e)
        {
            string email = txt_Email.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Vui lòng nhập email!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_Email.Focus();
                return;
            }

            string emailPattern = @"^[a-zA-Z0-9]+@[a-zA-Z0-9]+\.[a-zA-Z]{2,}$";
            if (!Regex.IsMatch(email, emailPattern))
            {
                MessageBox.Show("Định dạng email không hợp lệ! Vui lòng nhập email có định dạng hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_Email.Focus();
                return;
            }

            string matKhau = txt_MatKhau.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_MatKhau.Focus();
                return;
            }

            string nhapLaiMK = txt_NhapLaiMK.Text.Trim();
            if (string.IsNullOrWhiteSpace(nhapLaiMK))
            {
                MessageBox.Show("Vui lòng nhập lại đúng mật khẩu!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_MatKhau.Focus();
                return;
            }

            if (nhapLaiMK != matKhau)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp. Vui lòng nhập lại mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_NhapLaiMK.Focus();
                return;
            }

            string tenHienThi = txt_TenHienThi.Text;
            string avatar = string.IsNullOrWhiteSpace(txt_DuongDan.Text) ? SaveDefaultImageAndReturnFileName() : txt_DuongDan.Text.Trim();
            int loaiTK = cmb_LoaiTK.SelectedValue != null ? Convert.ToInt32(cmb_LoaiTK.SelectedIndex) : 0;
            int loaiTrangThai = cmb_TrangThai.SelectedValue != null ? Convert.ToInt32(cmb_TrangThai.SelectedIndex) : 0;

            TaiKhoanDTO taiKhoan = new TaiKhoanDTO
            {
                Email = email,
                MatKhau = matKhau,
                TenHienThi = tenHienThi,
                Avatar = avatar,
                LoaiTaiKhoan = loaiTK,
                TrangThai = loaiTrangThai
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

            taiKhoan.Avatar = fileName;

            bool add = TaiKhoanBUS.Instance.ThemTaiKhoan(taiKhoan);
            if (add)
            {

                DialogResult result = HienThiMessageBox.Show("Thành công", "Thêm thành công, bạn có muốn trở về không?", MessageBoxButtons.YesNo);
                OnSaved?.Invoke(this, taiKhoan);
                // Nếu YES thì mới thoát, còn NO thì giữ nguyên màn hình
                if (result == DialogResult.Yes)
                {
                    var mainForm = this.FindForm() as frm_MainForm;
                    if (mainForm != null)
                    {
                        var ucTaiKhoan = new uc_TaiKhoan();
                        mainForm.ShowControl(ucTaiKhoan);
                    }
                }
            }
            else
            {
                HienThiMessageBox.Show("Thất bại", "Thêm thất bại!", MessageBoxButtons.OK);
            }
        }
    }
}
