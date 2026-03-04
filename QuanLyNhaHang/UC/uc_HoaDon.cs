using QuanLyNhaHang.BUS;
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
    public partial class uc_HoaDon : UserControl
    {
        public uc_BaseView baseView;
        public uc_HoaDon()
        {
            InitializeComponent();
            BaseViewChange();
        }

        private void uc_HoaDon_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private void LoadData()
        {
            baseView.SetDataSource(HoaDonBUS.Instance.GetAllHoaDon());
        }

        private void BaseViewChange()
        {
            baseView = new uc_BaseView();
            baseView.Dock = DockStyle.Fill;
            baseView.LabelTitle = "Danh Sách Hóa Đơn";
            baseView.XoaButtonAdd = false;

            // Thiết lập DataPropertyName cho các cột khác

            this.Controls.Add(baseView);
            LoadData();
            baseView.DataGridViewControl.CellFormatting += DataGridViewControl_CellFormatting;
            // Đặt DataPropertyName cho các cột khác - buộc phải có các cột này trong database sql
            foreach (string columnName in new[] { "ID", "MaSoHD", "NhanVienID", "BanID", "LoaiDat", "NgayLap", "GioThanhToan", "TongTien", "GhiChu", "TrangThai" })
            {
                if (baseView.DataGridViewControl.Columns[columnName] != null)
                {
                    baseView.DataGridViewControl.Columns[columnName].DataPropertyName = columnName;
                }
            }

            //Tên cột trong bảng hiển thị
            foreach (string columnName in new[] { "ID", "Mã hóa đơn", "Nhân viên", "Bàn", "Loại đặt", "Ngày lập", "Giờ thanh toán", "Tổng tiền","Ghi chú","Trạng thái" })
            {
                if (baseView.DataGridViewControl.Columns[columnName] != null)
                {
                    baseView.DataGridViewControl.Columns[columnName].HeaderText = columnName;
                }
            }
            // cập nhật giao diện xong trước khi cập nhật ảnh
            Application.DoEvents();
        }
        private void DataGridViewControl_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Chỉ xử lý cột hình ảnh
            if (baseView.DataGridViewControl.Columns[e.ColumnIndex].Name == "HinhAnh" && e.RowIndex >= 0 && e.Value == null)
            {
                DataGridViewRow row = baseView.DataGridViewControl.Rows[e.RowIndex];

                // Lấy đường dẫn ảnh từ cột Path
                if (row.Cells["Path"]?.Value != null)
                {
                    string imageFileName = row.Cells["Path"].Value.ToString();

                    if (!string.IsNullOrEmpty(imageFileName))
                    {
                        string imagesDirectory = ImageBUS.GetProjectImagesPath();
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
    }
}
