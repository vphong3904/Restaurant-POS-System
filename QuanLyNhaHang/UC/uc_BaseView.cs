using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Guna.UI2.WinForms;
using QuanLyNhaHang.DAO;
using QuanLyNhaHang.GUI;

namespace QuanLyNhaHang.UC
{
    public partial class uc_BaseView : UserControl
    {
        public event EventHandler AddNewItemClicked;
        public uc_BaseView()
        {
            InitializeComponent();
            btn_ThemMoi.Click -= btn_ThemMoi_Click;
            btn_ThemMoi.Click += btn_ThemMoi_Click;
            dgv_DataBase.CellClick -= dgv_DataBase_CellClick;
            dgv_DataBase.CellClick += dgv_DataBase_CellClick;
        }

        public string LabelTitle
        {
            get { return lbl_Base.Text; }
            set { lbl_Base.Text = value; }
        }

        public string ButtonText
        {
            get { return btn_ThemMoi.Text; }
            set { btn_ThemMoi.Text = value; }
        }
        public bool XoaButtonAdd
        {
            get { return btn_ThemMoi.Visible; }
            set { btn_ThemMoi.Visible = value; }
        }

       public DataGridView DataGridViewControl
        {
            get { return dgv_DataBase; }
        }
        public void LoadData(DataTable dataTable)
        {
            dgv_DataBase.DataSource = dataTable;
        }

        // Phương thức để truy vấn và cập nhật DataGridView
        //public void LoadDataFromQuery(string query, SqlParameter[] parameters = null)
        //{
        //    // Giả sử bạn có một lớp DataAccess với phương thức ExecuteQuery
        //    DataTable result = DataProvider.ExecuteQuery(query, parameters);
        //    LoadData(result);
        //}

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // Có thể thêm các xử lý khi load form ở đây
        }

        private void btn_ThemMoi_Click(object sender, EventArgs e)
        {
            AddNewItemClicked?.Invoke(this, e);
        }

        public event EventHandler<object> OnEditClicked;

        public event EventHandler<object> OnDeleteClicked;

        private void dgv_DataBase_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && e.RowIndex < dgv_DataBase.Rows.Count && e.ColumnIndex < dgv_DataBase.Columns.Count)
            {
                string columnName = dgv_DataBase.Columns[e.ColumnIndex].Name;

                // Kiểm tra row còn tồn tại
                if (e.RowIndex < dgv_DataBase.Rows.Count)
                {
                    object item = dgv_DataBase.Rows[e.RowIndex].DataBoundItem;

                    if (columnName == "EditColumn")
                    {
                        OnEditClicked?.Invoke(this, item);
                    }
                    else if (columnName == "DeleteColumn")
                    {
                        OnDeleteClicked?.Invoke(this, item);
                    }
                }
            }
        }
        public void SetDataSource(object dataList)
        {
            BindingSource bindSource = new BindingSource();
            bindSource.DataSource = dataList;
            dgv_DataBase.DataSource = bindSource;
            dgv_DataBase.ColumnHeadersHeight = 35;
            dgv_DataBase.RowTemplate.Height = 85;
            // Auto-format nếu cần, hoặc để từng uc con tự xử lý cột riêng
            dgv_DataBase.AutoGenerateColumns = true;
            dgv_DataBase.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // Thêm cột sửa & xóa nếu chưa có
            AddEditDeleteColumns();
        }

        private void AddEditDeleteColumns()
        {
            if (!dgv_DataBase.Columns.Contains("EditColumn"))
            {
                DataGridViewImageColumn editCol = new DataGridViewImageColumn
                {
                    Name = "EditColumn",
                    HeaderText = "",
                    Width = 35,
                    Image = Properties.Resources.maintenance, // Icon sửa
                    ImageLayout = DataGridViewImageCellLayout.NotSet,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                };
                dgv_DataBase.Columns.Add(editCol);
            }

            if (!dgv_DataBase.Columns.Contains("DeleteColumn"))
            {
                DataGridViewImageColumn deleteCol = new DataGridViewImageColumn
                {
                    Name = "DeleteColumn",
                    HeaderText = "",
                    Width = 35,
                    Image = Properties.Resources.delete, // Icon xóa (png)
                    ImageLayout = DataGridViewImageCellLayout.NotSet,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                };
                dgv_DataBase.Columns.Add(deleteCol);
            }
        }
    }
}
