using QuanLyNhaHang.BUS;
using QuanLyNhaHang.DTO;
using QuanLyNhaHang.GUI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhaHang.UC.ChucNang
{
    public partial class uc_SuaMonAn : UserControl
    {
        private MonAnDTO monAnHienTai;
        private string duongDanDayDu;

        public event EventHandler<MonAnDTO> OnUpdated;

        public uc_SuaMonAn(MonAnDTO monAn)
        {
            InitializeComponent();
            monAnHienTai = monAn;
            LayDSDanhMucComboBox();
            HienThiThongTin();
            txt_DuongDan.Enabled = false;
        }

        private void uc_SuaMonAn_Load(object sender, EventArgs e)
        {
            num_GiaGoc.KeyDown += GunaNumeric_KeyDown;
            num_GiaGoc.Leave += GunaNumeric_Leave;

            num_PhanTramGiam.KeyDown += GunaNumeric_KeyDown;
            num_PhanTramGiam.Leave += GunaNumeric_Leave;

            num_SoTienGiam.KeyDown += GunaNumeric_KeyDown;
            num_SoTienGiam.Leave += GunaNumeric_Leave;
        }

        private void LayDSDanhMucComboBox()
        {
            List<DanhMucDTO> dsDanhMuc = DanhMucBUS.Instance.GetAllDanhMuc();
            cmb_DanhMuc.DataSource = dsDanhMuc;
            cmb_DanhMuc.DisplayMember = "TenDanhMuc";
            cmb_DanhMuc.ValueMember = "MaDanhMuc";
        }

        private string anhCu;
        private bool daChonAnhMoi = false;
        private void HienThiThongTin()
        {
            if (monAnHienTai == null) return;

            anhCu = monAnHienTai.Path;

            txt_TenMon.Text = monAnHienTai.TenMonAn;
            txt_MoTa.Text = monAnHienTai.MoTa;
            txt_GiaSauGiam.Text = monAnHienTai.Gia.ToString();
            txt_DuongDan.Text = monAnHienTai.Path;
            cmb_DanhMuc.SelectedValue = monAnHienTai.MaDanhMuc;
            num_GiaGoc.Text = monAnHienTai.GiaGoc.ToString();
            num_PhanTramGiam.Text = monAnHienTai.PhanTramGiam.ToString();
            num_SoTienGiam.Text = monAnHienTai.SoTienGiam.ToString();

            string imagePath = ImageBUS.GetImageFullPath(monAnHienTai.Path);
            if (File.Exists(imagePath))
            {
                pic_MonAn.SizeMode = PictureBoxSizeMode.StretchImage;
                pic_MonAn.Image = LoadAnh(imagePath);
            }
            else
            {
                pic_MonAn.Image = null; // Nếu không tìm thấy ảnh cũ, có thể để ảnh trống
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
                if (pic_MonAn.Image != null)
                {
                    Image oldImage = pic_MonAn.Image;
                    pic_MonAn.Image = null;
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
                        pic_MonAn.Image = new Bitmap(ms);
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
                var ucMonAn = new uc_MonAn();
                mainForm.ShowControl(ucMonAn);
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
                if (pic_MonAn.Image != null)
                {
                    Image oldImage = pic_MonAn.Image;
                    pic_MonAn.Image = null;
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
                pic_MonAn.SizeMode = PictureBoxSizeMode.StretchImage;
                pic_MonAn.Image = displayImage;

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
            string tenMon = txt_TenMon.Text.Trim();
            if (string.IsNullOrWhiteSpace(tenMon))
            {
                MessageBox.Show("Vui lòng nhập tên món ăn!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_TenMon.Focus();
                return;
            }

            // Sử dụng trực tiếp giá trị từ NumericUpDown thay vì parse lại text
            decimal giaGoc = num_GiaGoc.Value;
            string moTa = txt_MoTa.Text.Trim();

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

            // Tạo đối tượng MonAnDTO với MaMonAn từ món ăn hiện tại
            MonAnDTO monAn = new MonAnDTO
            {
                MaMonAn = monAnHienTai.MaMonAn, // QUAN TRỌNG: Thêm MaMonAn để cập nhật đúng bản ghi
                TenMonAn = tenMon,
                MoTa = moTa,
                Gia = giaDaGiam,
                Path = anhCu, // Mặc định giữ đường dẫn ảnh cũ
                MaDanhMuc = maDanhMuc,
                GiaGoc = giaGoc,
                PhanTramGiam = phanTramGiam,
                SoTienGiam = soTienGiam
            };

            // Lấy thư mục lưu ảnh
            string projectRoot = Directory.GetParent(Application.StartupPath).Parent.FullName;
            string folderSave = Path.Combine(projectRoot, "Images");
            if (!Directory.Exists(folderSave))
                Directory.CreateDirectory(folderSave);

            // Lưu đường dẫn đầy đủ của ảnh cũ để sử dụng sau này
            string oldImageFullPath = string.IsNullOrEmpty(anhCu) ? "" : Path.Combine(folderSave, anhCu);

            // Trong phương thức btn_Save_Click, thay thế phần xử lý ảnh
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
                Image tempImage = pic_MonAn.Image;
                pic_MonAn.Image = null;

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
                        monAn.Path = newFileName; // Cập nhật tên ảnh mới

                        // Xóa file tạm
                        File.Delete(tempPath);
                    }
                    catch
                    {
                        // Nếu không thể lưu vào đường dẫn đích, sử dụng file tạm làm đường dẫn chính
                        string tempFileName = Path.GetFileName(tempPath);
                        monAn.Path = tempFileName;
                    }

                    // Tải lại ảnh đã lưu để hiển thị
                    using (MemoryStream ms = new MemoryStream(imageData))
                    {
                        pic_MonAn.Image = new Bitmap(ms);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi lưu ảnh: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    pic_MonAn.Image = tempImage;
                    return;
                }
                finally
                {
                    // Giải phóng ảnh cũ nếu có
                    if (tempImage != null && tempImage != pic_MonAn.Image)
                        tempImage.Dispose();
                }
            }

            // Cập nhật món ăn trong database
            bool updated = MonAnBUS.Instance.UpdateMonAn(monAn);

            if (updated)
            {
                // Nếu cập nhật thành công và đã chọn ảnh mới, xóa ảnh cũ (nếu có)
                if (daChonAnhMoi && !string.IsNullOrEmpty(anhCu) && !string.Equals(monAn.Path, anhCu, StringComparison.OrdinalIgnoreCase))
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
                OnUpdated?.Invoke(this, monAn);
            }
            else
            {
                HienThiMessageBox.Show("Thất bại", "Cập nhật thất bại!", MessageBoxButtons.OK);
            }
        }
    }
}
