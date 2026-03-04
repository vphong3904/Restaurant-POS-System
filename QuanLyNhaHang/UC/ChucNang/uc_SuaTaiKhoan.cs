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
    public partial class uc_SuaTaiKhoan : UserControl
    {
        private TaiKhoanDTO tkHienTai;
        private string duongDanDayDu;
        public event EventHandler<TaiKhoanDTO> OnUpdated;
        public uc_SuaTaiKhoan(TaiKhoanDTO tk)
        {
            InitializeComponent();
            tkHienTai = tk;
            LoadComboBoxTrangThai();
            LoadComboBoxLoaiTK();
            HienThiThongTin();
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
        private string anhCu;
        private bool daChonAnhMoi = false;
        private void HienThiThongTin()
        {
            if (tkHienTai == null) return;

            anhCu = tkHienTai.Avatar;

            txt_Email.Text = tkHienTai.Email;
            txt_MatKhau.Text = tkHienTai.MatKhau;
            txt_NhapLaiMK.Text = tkHienTai.MatKhau;
            txt_TenHienThi.Text = tkHienTai.TenHienThi;
            txt_DuongDan.Text = tkHienTai.Avatar;
            cmb_LoaiTK.SelectedIndex = tkHienTai.LoaiTaiKhoan;
            cmb_TrangThai.SelectedIndex = tkHienTai.TrangThai;

            string imagePath = ImageBUS.GetImageFullPath(tkHienTai.Avatar);
            if (File.Exists(imagePath))
            {
                pic_Avatar.SizeMode = PictureBoxSizeMode.StretchImage;
                pic_Avatar.Image = LoadAnh(imagePath);
            }
            else
            {
                pic_Avatar.Image = null; // Nếu không tìm thấy ảnh cũ, có thể để ảnh trống
            }
        }

        // Sửa phương thức LoadAnh để tránh lỗi khóa file
        private Image LoadAnh(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    MessageBox.Show("File không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }

                // Đọc toàn bộ nội dung file vào bộ nhớ và tạo ảnh từ đó
                byte[] imageData = File.ReadAllBytes(path);
                using (MemoryStream ms = new MemoryStream(imageData))
                {
                    return new Bitmap(ms);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải ảnh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Sửa phương thức btn_LoadAnh_Click
        private void btn_LoadAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Title = "Chọn ảnh";
            open.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (open.ShowDialog() == DialogResult.OK)
            {
                // Giải phóng ảnh hiện tại nếu có
                if (pic_Avatar.Image != null)
                {
                    Image oldImage = pic_Avatar.Image;
                    pic_Avatar.Image = null;
                    oldImage.Dispose();
                }

                // Đảm bảo GC thu hồi tài nguyên
                GC.Collect();
                GC.WaitForPendingFinalizers();

                string fullPath = open.FileName;
                try
                {
                    // Đọc ảnh vào bộ nhớ để tránh khóa file
                    byte[] imageData = File.ReadAllBytes(fullPath);
                    using (MemoryStream ms = new MemoryStream(imageData))
                    {
                        pic_Avatar.Image = new Bitmap(ms);
                    }

                    string fileName = Path.GetFileName(fullPath);
                    txt_DuongDan.Text = fileName;
                    duongDanDayDu = fullPath;
                    daChonAnhMoi = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải ảnh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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
        private void btn_ResetAnh_Click(object sender, EventArgs e)
        {
            // Lấy thư mục gốc của project
            string projectRoot = Path.Combine(Directory.GetParent(Application.StartupPath).Parent.FullName);
            string folderSave = Path.Combine(projectRoot, "Images");

            // Tên file ảnh mặc định
            string fileName = "LogoApp.png";
            string targetPath = Path.Combine(folderSave, fileName);
            string tempPath = Path.Combine(folderSave, "temp_" + Guid.NewGuid().ToString() + ".png");

            // Nếu ảnh hiện tại đã là ảnh mặc định thì không cần reset lại
            if (txt_DuongDan.Text == fileName)
            {
                MessageBox.Show("Ảnh hiện tại đã là ảnh mặc định rồi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // Giải phóng ảnh hiện tại nếu có
                if (pic_Avatar.Image != null)
                {
                    Image oldImage = pic_Avatar.Image;
                    pic_Avatar.Image = null;
                    oldImage.Dispose();
                }

                // Đảm bảo GC thu hồi tài nguyên
                GC.Collect();
                GC.WaitForPendingFinalizers();

                // Tạo thư mục nếu chưa có
                if (!Directory.Exists(folderSave))
                    Directory.CreateDirectory(folderSave);

                // Tạo ảnh mặc định từ resource (nếu chưa tồn tại hoặc đang bị khóa)
                Bitmap logoAppBitmap = new Bitmap(Properties.Resources.LogoApp);

                // Lưu vào file tạm trước
                logoAppBitmap.Save(tempPath, System.Drawing.Imaging.ImageFormat.Png);

                // Dùng ảnh từ file tạm
                Bitmap displayImage = new Bitmap(tempPath);
                pic_Avatar.SizeMode = PictureBoxSizeMode.StretchImage;
                pic_Avatar.Image = displayImage;

                // Giải phóng bitmap gốc
                logoAppBitmap.Dispose();

                // Cập nhật thông tin ảnh
                txt_DuongDan.Text = fileName;
                duongDanDayDu = targetPath;
                daChonAnhMoi = true;
                anhCu = fileName;

                MessageBox.Show("Đã reset ảnh về mặc định!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Thử sao chép file tạm vào file đích nếu có thể
                try
                {
                    // Đợi một chút để hệ thống giải phóng tài nguyên
                    System.Threading.Thread.Sleep(100);

                    if (File.Exists(targetPath))
                    {
                        // Thử xóa file đích nếu đã tồn tại
                        File.Delete(targetPath);
                    }

                    // Sao chép file tạm thành file đích
                    File.Copy(tempPath, targetPath);

                    // Xóa file tạm
                    File.Delete(tempPath);
                }
                catch
                {
                    // Nếu không thể cập nhật file đích, chỉ sử dụng file tạm và không báo lỗi
                    // vì người dùng đã thấy ảnh được reset thành công
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đặt lại ảnh mặc định: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            int loaiTK = cmb_LoaiTK.SelectedValue != null ? Convert.ToInt32(cmb_LoaiTK.SelectedIndex) : 0;
            int trangThai = cmb_TrangThai.SelectedValue != null ? Convert.ToInt32(cmb_TrangThai.SelectedIndex) : 0;
            TaiKhoanDTO taiKhoan = new TaiKhoanDTO
            {
                ID = tkHienTai.ID,
                Email = email,
                MatKhau = matKhau,
                TenHienThi = tenHienThi,
                Avatar = anhCu,
                LoaiTaiKhoan = loaiTK,
                TrangThai = trangThai
            };

            // Lấy thư mục lưu ảnh
            string projectRoot = Directory.GetParent(Application.StartupPath).Parent.FullName;
            string folderSave = Path.Combine(projectRoot, "Images");
            if (!Directory.Exists(folderSave))
                Directory.CreateDirectory(folderSave);

            // Lưu đường dẫn đầy đủ của ảnh cũ để sử dụng sau này
            string oldImageFullPath = string.IsNullOrEmpty(anhCu) ? "" : Path.Combine(folderSave, anhCu);

            if (daChonAnhMoi && !string.IsNullOrEmpty(duongDanDayDu))
            {
                // Lưu ảnh mới
                string originalFileName = Path.GetFileName(duongDanDayDu);
                string fileNameOnly = Path.GetFileNameWithoutExtension(originalFileName);
                string ext = Path.GetExtension(originalFileName);
                string newFileName = originalFileName;

                string newImagePath = Path.Combine(folderSave, newFileName);
                string tempPath = Path.Combine(folderSave, "temp_" + Guid.NewGuid().ToString() + ext);
                int count = 1;

                // Đảm bảo tên file không trùng
                while (File.Exists(newImagePath) && !string.Equals(newImagePath, oldImageFullPath, StringComparison.OrdinalIgnoreCase))
                {
                    newFileName = $"{fileNameOnly}-{count}{ext}";
                    newImagePath = Path.Combine(folderSave, newFileName);
                    count++;
                }

                // Giải phóng tài nguyên ảnh đang hiển thị trước khi thay đổi
                Image tempImage = pic_Avatar.Image;
                pic_Avatar.Image = null;

                try
                {
                    // Đọc ảnh gốc vào bộ nhớ
                    byte[] imageData = File.ReadAllBytes(duongDanDayDu);

                    // Lưu vào file tạm trước
                    File.WriteAllBytes(tempPath, imageData);

                    // Thử sao chép từ file tạm vào đường dẫn đích
                    try
                    {
                        // Đợi một chút để hệ thống giải phóng tài nguyên
                        System.Threading.Thread.Sleep(100);

                        if (File.Exists(newImagePath))
                        {
                            // Thử xóa file đích nếu đã tồn tại
                            File.Delete(newImagePath);
                        }

                        // Sao chép file tạm thành file đích
                        File.Copy(tempPath, newImagePath);
                        taiKhoan.Avatar = newFileName; // Cập nhật tên ảnh mới

                        // Xóa file tạm
                        File.Delete(tempPath);
                    }
                    catch
                    {
                        // Nếu không thể lưu vào đường dẫn đích, sử dụng file tạm làm đường dẫn chính
                        string tempFileName = Path.GetFileName(tempPath);
                        taiKhoan.Avatar = tempFileName;
                    }

                    // Tải lại ảnh đã lưu để hiển thị
                    using (MemoryStream ms = new MemoryStream(imageData))
                    {
                        pic_Avatar.Image = new Bitmap(ms);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi lưu ảnh: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    pic_Avatar.Image = tempImage;
                    return;
                }
                finally
                {
                    // Giải phóng ảnh cũ nếu có
                    if (tempImage != null && tempImage != pic_Avatar.Image)
                        tempImage.Dispose();
                }
            }

            // Cập nhật món ăn trong database
            bool updated = TaiKhoanBUS.Instance.SuaTaiKhoan(taiKhoan);

            if (updated)
            {
                // Nếu cập nhật thành công và đã chọn ảnh mới, xóa ảnh cũ (nếu có)
                if (daChonAnhMoi && !string.IsNullOrEmpty(anhCu) && !string.Equals(taiKhoan.Avatar, anhCu, StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        // Đảm bảo GC thu hồi tài nguyên trước khi xóa
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        if (File.Exists(oldImageFullPath))
                            File.Delete(oldImageFullPath);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Không thể xóa ảnh cũ: {ex.Message}");
                        // Không hiển thị lỗi này cho người dùng vì cập nhật đã thành công
                    }
                }
                HienThiMessageBox.Show("Thành công", "Cập nhật thành công!", MessageBoxButtons.OK);
                OnUpdated?.Invoke(this, taiKhoan);
            }
            else
            {
                HienThiMessageBox.Show("Thất bại", "Cập nhật thất bại!", MessageBoxButtons.OK);
            }
        }
    }
}
