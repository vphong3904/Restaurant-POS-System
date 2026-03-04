using QuanLyNhaHang.BUS;
using QuanLyNhaHang.UC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace QuanLyNhaHang.GUI
{
    public partial class frm_MainForm : Form
    {
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;
        uc_MenuBar menuBar = new uc_MenuBar();

        private void uc_Header_MouseDown(object sender, MouseEventArgs e)
        {
            // Khi click uc_Header thì kéo form
            ReleaseCapture();
            SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
        }
        private void EnableDrag(Control control)
        {
            control.MouseDown += (s, e) =>
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            };

            // Đệ quy cho control con
            foreach (Control child in control.Controls)
            {
                EnableDrag(child);
            }
        }
        public int CurrentHoaDonID { get; set; }
        public frm_MainForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            EnableDrag(uc_HeaderConTrol);
            this.Resize += frm_MainForm_Resize;
            // Khởi tạo UserControl
            pnl_Menu.Controls.Add(menuBar);

            // Đặt kích thước ban đầu
            menuBar.Dock = DockStyle.Fill;
            btn_ThuPhong.Click += btn_ThuPhong_Click;
            menuBar.SetAvatarSize(40, 40);
            menuBar.SetProfileSize(40, 40);
            ucPOS = new uc_POS(this);
            ShowControl(ucPOS);
        }
        public uc_POS ucPOS;
        protected override void WndProc(ref Message m)
        {
            var ketQua = ResizeForm.XuLyResize(this, m);
            if (ketQua != IntPtr.Zero)
            {
                m.Result = ketQua;
                return;
            }

            base.WndProc(ref m);
        }

        bool isCollapsed = true; // Trạng thái của menu (đóng/mở)
        int expandedWidth = 200;  // Chiều rộng khi mở
        int collapsedWidth = 40;   // Chiều rộng khi thu nhỏ

        public void thuPhong()
        {
            if (isCollapsed)
            {
                // Mở menu
                pnl_Menu.Width = expandedWidth;
                isCollapsed = false;
                menuBar.SetAvatarSize(88,88);
                menuBar.SetProfileSize(200,88);
            }
            else
            {
                // Thu nhỏ menu
                pnl_Menu.Width = collapsedWidth;
                isCollapsed = true;
                menuBar.SetAvatarSize(40,40);
                menuBar.SetProfileSize(40,40);
            }
        }

        private void btn_ThuPhong_Click(object sender, EventArgs e)
        {
            thuPhong();
        }

        private Dictionary<string, UserControl> _userControls = new Dictionary<string, UserControl>();

        public void ShowControl(UserControl uc)
        {
            // Kiểm tra nếu UserControl đã tồn tại trong _userControls
            string key = _userControls.FirstOrDefault(x => x.Value == uc).Key;

            if (key == null)
            {
                // Thêm mới nếu chưa có
                key = uc.GetType().Name + Guid.NewGuid().ToString();
                _userControls[key] = uc;
            }

            pnl_Main.Controls.Clear(); // Xóa tất cả các control cũ
            pnl_Main.Controls.Add(uc); // Thêm UserControl mới
            uc.Dock = DockStyle.Fill; // Đặt UserControl này đầy form
            uc.BringToFront(); // Đưa nó lên trên cùng
        }


        private void frm_MainForm_Resize(object sender, EventArgs e)
        {
            pnl_WrapForm.Size = new Size(this.Width - 10, this.Height - 10);
            pnl_WrapForm.Location = new Point(5, 5);
        }
    }
}
