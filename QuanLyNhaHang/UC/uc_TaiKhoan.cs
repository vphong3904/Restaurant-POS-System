using QuanLyNhaHang.BUS;
using QuanLyNhaHang.DTO;
using QuanLyNhaHang.GUI;
using QuanLyNhaHang.UC.ChucNang;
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
    public partial class uc_TaiKhoan : UserControl
    {
        public uc_BaseView baseView;
        public uc_TaiKhoan()
        {
            InitializeComponent();
            BaseViewChange();
        }

        private void uc_TaiKhoan_Load(object sender, EventArgs e)
        {
            LoadData();

        }
        private void LoadData()
        {
            baseView.SetDataSource(TaiKhoanBUS.Instance.LayDanhSachTaiKhoan());
        }

        private void BaseViewChange()
        {
            baseView = new uc_BaseView();
            baseView.Dock = DockStyle.Fill;
            baseView.LabelTitle = "Danh Sách Tài Khoản";
            baseView.ButtonText = "Thêm Tài Khoản";
            baseView.AddNewItemClicked -= BaseView_AddNewItemClicked;
            baseView.AddNewItemClicked += BaseView_AddNewItemClicked;
            baseView.OnEditClicked -= BaseView_OnEditClicked;
            baseView.OnEditClicked += BaseView_OnEditClicked;
            baseView.OnDeleteClicked -= BaseView_OnDeleteClicked;
            baseView.OnDeleteClicked += BaseView_OnDeleteClicked;

            // Thiết lập DataPropertyName cho các cột khác

            this.Controls.Add(baseView);
            LoadData();
            baseView.DataGridViewControl.CellFormatting += DataGridViewControl_CellFormatting;

            if (baseView.DataGridViewControl.Columns["HinhAnh"] != null)
                baseView.DataGridViewControl.Columns.Remove("HinhAnh");

            // Thiết lập lại cột hình ảnh với cấu hình đầy đủ hơn
            if (!baseView.DataGridViewControl.Columns.Contains("HinhAnh"))
            {
                DataGridViewImageColumn imageColumn = new DataGridViewImageColumn
                {
                    Name = "HinhAnh",
                    HeaderText = "Hinh avatar",
                    Width = 150,
                    ImageLayout = DataGridViewImageCellLayout.Stretch,
                    DefaultCellStyle = { NullValue = null }
                };

                // Thêm cột tại vị trí thứ 1 nếu có đủ cột, không thì thêm vào cuối
                if (baseView.DataGridViewControl.Columns.Count > 1)
                {
                    baseView.DataGridViewControl.Columns.Insert(1, imageColumn);
                }
                else
                {
                    baseView.DataGridViewControl.Columns.Add(imageColumn);
                }
            }

            // Đặt DataPropertyName cho các cột khác - buộc phải có các cột này trong database sql
            foreach (string columnName in new[] { "ID", "Email", "MatKhau", "TenHienThi", "Avatar", "LoaiTaiKhoan", "TrangThai"})
            {
                if (baseView.DataGridViewControl.Columns[columnName] != null)
                {
                    baseView.DataGridViewControl.Columns[columnName].DataPropertyName = columnName;
                }
            }

            //Tên cột trong bảng hiển thị
            foreach (string columnName in new[] { "ID", "Email", "Mật khẩu", "Tên Hiển Thị", "Avatar", "Loại tài khoản", "Trạng thái" })
            {
                if (baseView.DataGridViewControl.Columns[columnName] != null)
                {
                    baseView.DataGridViewControl.Columns[columnName].HeaderText = columnName;
                }
            }
            // cập nhật giao diện xong trước khi cập nhật ảnh
            Application.DoEvents();
            LoadHinhAnhChoTatCaHang();
        }

        private void LoadHinhAnhChoTatCaHang()
        {

            foreach (DataGridViewRow row in baseView.DataGridViewControl.Rows)
            {
                if (row.Cells["Avatar"]?.Value != null)
                {
                    string imageFileName = row.Cells["Avatar"].Value.ToString();

                    if (!string.IsNullOrEmpty(imageFileName))
                    {
                        string imagePath = ImageBUS.GetImageFullPath(imageFileName);
                        Console.WriteLine($"Path đang kiểm tra: {imagePath}");
                        Console.WriteLine($"File.Exists: {File.Exists(imagePath)}");

                        if (File.Exists(imagePath))
                        {
                            try
                            {
                                // Load ảnh vào MemoryStream để tránh bị cache và giữ file lock
                                byte[] imageBytes = File.ReadAllBytes(imagePath);
                                using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                                {
                                    using (MemoryStream ms = new MemoryStream())
                                    {
                                        fs.CopyTo(ms);
                                        ms.Position = 0; // Reset stream về đầu
                                        Image imgCopy = Image.FromStream(ms);
                                        row.Cells["HinhAnh"].Value = new Bitmap(imgCopy);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Lỗi load ảnh [{imagePath}]: {ex.Message}");
                                row.Cells["HinhAnh"].Value = null;
                            }
                        }
                        else
                        {
                            Console.WriteLine($"Không tìm thấy ảnh: {imagePath}");
                            row.Cells["HinhAnh"].Value = null;
                        }
                    }
                }
            }

            baseView.DataGridViewControl.Refresh();
        }

        private void DataGridViewControl_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Chỉ xử lý cột hình ảnh
            if (baseView.DataGridViewControl.Columns[e.ColumnIndex].Name == "HinhAnh" && e.RowIndex >= 0 && e.Value == null)
            {
                DataGridViewRow row = baseView.DataGridViewControl.Rows[e.RowIndex];

                // Lấy đường dẫn ảnh từ cột Avatar
                if (row.Cells["Avatar"]?.Value != null)
                {
                    string imageFileName = row.Cells["Avatar"].Value.ToString();

                    if (!string.IsNullOrEmpty(imageFileName))
                    {
                        string imagePath = ImageBUS.GetImageFullPath(imageFileName);

                        if (File.Exists(imagePath))
                        {
                            try
                            {
                                // Load ảnh vào MemoryStream để tránh bị cache và giữ file lock
                                using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                                using (MemoryStream ms = new MemoryStream())
                                {
                                    fs.CopyTo(ms);
                                    ms.Position = 0;
                                    e.Value = new Bitmap(Image.FromStream(ms));
                                }
                                e.FormattingApplied = true;
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Lỗi load ảnh [{imagePath}]: {ex.Message}");
                                e.Value = null;
                            }
                        }
                        else
                        {
                            Console.WriteLine($"Không tìm thấy ảnh: {imagePath}");
                            e.Value = null;
                        }
                    }
                }
            }
        }
        private void BaseView_AddNewItemClicked(object sender, EventArgs e)
        {
            var mainForm = this.FindForm() as frm_MainForm;
            if (mainForm != null)
            {
                var ucThemTaiKhoan = new uc_ThemTaiKhoan();
                mainForm.ShowControl(ucThemTaiKhoan);
                ucThemTaiKhoan.OnSaved += (s, args) =>
                {
                };
            }
        }

        private void BaseView_OnEditClicked(object sender, object e)
        {
            if (e is TaiKhoanDTO tk)
            {
                var mainForm = this.FindForm() as frm_MainForm;
                if (mainForm != null)
                {
                    var ucSuaTK = new uc_SuaTaiKhoan(tk); // Truyền món ăn cần sửa
                    mainForm.ShowControl(ucSuaTK);

                    ucSuaTK.OnUpdated += (s, args) =>
                    {
                        var ucTaiKhoan = new uc_TaiKhoan();
                        mainForm.ShowControl(ucTaiKhoan); // Load lại danh sách
                    };
                }
            }
            else
            {
                MessageBox.Show("Dữ liệu không hợp lệ để sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void BaseView_OnDeleteClicked(object sender, object e)
        {
            if (e is TaiKhoanDTO tk)
            {
                DialogResult result = HienThiMessageBox.Show($"Xoá tài khoản [{tk.Email}]?", "Bạn có chắc chắn xóa không xóa sẽ ko thể khôi phục được!", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    if (TaiKhoanBUS.Instance.XoaTaiKhoan(tk.ID))
                    {
                        // Xoá ảnh vật lý nếu tồn tại
                        if (!string.IsNullOrEmpty(tk.Avatar))
                        {
                            string projectRoot = Path.Combine(Directory.GetParent(Application.StartupPath).Parent.FullName);
                            string folderSave = Path.Combine(projectRoot, "Images");
                            string imagePath = Path.Combine(folderSave, tk.Avatar);

                            if (File.Exists(imagePath))
                            {
                                try
                                {
                                    File.Delete(imagePath); // Xoá đúng file ảnh
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"Lỗi khi xoá ảnh: {ex.Message}");
                                }
                            }
                        }

                        HienThiMessageBox.Show("Thành công", "Xóa thành công!", MessageBoxButtons.OK);
                        LoadData();
                    }
                    else
                    {
                        HienThiMessageBox.Show("Thất bại", "Xóa thất bại!", MessageBoxButtons.OK);
                    }
                }
            }
            else
            {
                MessageBox.Show("Dữ liệu không hợp lệ để xoá!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
