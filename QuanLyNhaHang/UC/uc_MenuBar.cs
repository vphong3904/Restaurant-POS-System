using QuanLyNhaHang.GUI;
using QuanLyNhaHang.UC.ChucNang;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Guna.UI2.Native.WinApi;

namespace QuanLyNhaHang.UC
{
    public partial class uc_MenuBar : UserControl
    {
        public uc_MenuBar()
        {
            InitializeComponent();
            pic_Avatar.SizeMode = PictureBoxSizeMode.StretchImage;
            this.Resize += MenuBarUC_Resize;
        }

        private void MenuBar_Load(object sender, EventArgs e)
        {

        }

        bool navGiaoDichExpand = false;
        bool navQuanLyExpand = false;
        bool navTaiChinhExpand = false;

        int targetHeightGiaoDich;
        int targetHeightQuanLy;
        int targetHeightTaiChinh;

        // Kích thước mở rộng khác nhau
        const int expandedHeightGiaoDich = 135;
        const int expandedHeightQuanLy = 180;
        const int expandedHeightTaiChinh = 135;
        const int collapsedHeight = 40;
        const int step = 5;

        // Xác định panel nào đang thay đổi kích thước
        string activePanel = "";

        private void menuTransition_Tick(object sender, EventArgs e)
        {
            if (activePanel == "GiaoDich")
            {
                TransitionPanel(flp_navGiaoDich, ref navGiaoDichExpand, ref targetHeightGiaoDich);
            }
            else if (activePanel == "QuanLy")
            {
                TransitionPanel(flp_navQuanLy, ref navQuanLyExpand, ref targetHeightQuanLy);
            }
            else if (activePanel == "TaiChinh")
            {
                TransitionPanel(flp_navTaiChinh, ref navTaiChinhExpand, ref targetHeightTaiChinh);
            }
        }

        private void TransitionPanel(FlowLayoutPanel panel, ref bool isExpanded, ref int targetHeight)
        {

            if (isExpanded == false)
            {
                panel.Height += step;
                if (panel.Height >= targetHeight)
                {
                    panel.Height = targetHeight;
                    menuTransition.Stop();
                    isExpanded = true;
                }
            }
            else
            {
                panel.Height -= step;
                if (panel.Height <= targetHeight)
                {
                    panel.Height = targetHeight;
                    menuTransition.Stop();
                    isExpanded = false;
                }
            }
        }
        private void CollapseOtherPanels(string currentPanel)
        {
            if (currentPanel != "GiaoDich" && navGiaoDichExpand)
            {
                flp_navGiaoDich.Height = collapsedHeight;
                navGiaoDichExpand = false;
            }
            if (currentPanel != "QuanLy" && navQuanLyExpand)
            {
                flp_navQuanLy.Height = collapsedHeight;
                navQuanLyExpand = false;
            }
            if (currentPanel != "TaiChinh" && navTaiChinhExpand)
            {
                flp_navTaiChinh.Height = collapsedHeight;
                navTaiChinhExpand = false;
            }
        }
        private void btn_GiaoDich_Click(object sender, EventArgs e)
        {
            if (!menuTransition.Enabled)
            {
                if (!navGiaoDichExpand) // Chỉ thu nhỏ panel khác nếu đang mở panel này
                {
                    CollapseOtherPanels("GiaoDich");
                }
                activePanel = "GiaoDich"; // gắn GiaoDich cho activePanel
                targetHeightGiaoDich = navGiaoDichExpand ? collapsedHeight : expandedHeightGiaoDich;
                menuTransition.Start();
            }
        }
        private void btn_QuanLy_Click(object sender, EventArgs e)
        {
            if (!menuTransition.Enabled)
            {
                if (!navQuanLyExpand) // Chỉ thu nhỏ panel khác nếu đang mở panel này
                {
                    CollapseOtherPanels("QuanLy");
                }
                activePanel = "QuanLy";
                targetHeightQuanLy = navQuanLyExpand ? collapsedHeight : expandedHeightQuanLy;
                menuTransition.Start();
            }
        }

        private void btn_TaiChinh_Click(object sender, EventArgs e)
        {
            if (!menuTransition.Enabled)
            {
                if (!navTaiChinhExpand) // Chỉ thu nhỏ panel khác nếu đang mở panel này
                {
                    CollapseOtherPanels("TaiChinh");
                }
                activePanel = "TaiChinh";
                targetHeightTaiChinh = navTaiChinhExpand ? collapsedHeight : expandedHeightTaiChinh;
                menuTransition.Start();
            }
        }

        public Panel PanelAvatar
        {
            get { return pnl_Avatar; }
        }

        public Panel PanelProfile
        {
            get { return pnl_Profile; }
        }

        public void SetAvatarSize(int width, int height)
        {
            pnl_Avatar.Width = width;
            pnl_Avatar.Height = height;
        }

        public void SetProfileSize(int width, int height)
        {
            pnl_Profile.Width = width;
            pnl_Profile.Height = height;
        }

        private void btn_DangXuat_Click(object sender, EventArgs e)
        {
            frm_LoginForm login = new frm_LoginForm();
            login.Show();
            ParentForm.Hide();
        }

        private void MenuBarUC_Resize(object sender, EventArgs e)
        {
            int totalHeight = this.Height; // Chiều cao tổng của menuSidebar (UserControl)

            // Chia chiều cao theo tỉ lệ mong muốn
            int topHeight = (int)(totalHeight * 0.75);  // 75% tổng chiều cao
            int bottomHeight = (int)(totalHeight * 0.25); // 25% tổng chiều cao

            // Cập nhật kích thước
            flp_MenuTop.Height = topHeight;
            flp_MenuBottom.Height = bottomHeight;
        }

        private void btn_POS_Click(object sender, EventArgs e)
        {
            var mainForm = (frm_MainForm)this.FindForm();
            if (mainForm != null)
            {
                var uc = new uc_POS(mainForm);
                mainForm.ShowControl(uc);
            }
        }

        private void btn_SoLieu_Click(object sender, EventArgs e)
        {
            var mainForm = (frm_MainForm)this.FindForm();
            if (mainForm != null)
            {
                var uc = new uc_SoLieu();
                mainForm.ShowControl(uc);
            }
        }

        private void btn_ChiTieu_Click(object sender, EventArgs e)
        {
            var mainForm = (frm_MainForm)this.FindForm();
            if (mainForm != null)
            {
                var uc = new uc_ChiTieu();
                mainForm.ShowControl(uc);
            }
        }

        private void btn_BaoCao_Click(object sender, EventArgs e)
        {
            var mainForm = (frm_MainForm)this.FindForm();
            if (mainForm != null)
            {
                var uc = new uc_BaoCao();
                mainForm.ShowControl(uc);
            }
        }

        private void btn_CaiDat_Click(object sender, EventArgs e)
        {
            var mainForm = (frm_MainForm)this.FindForm();
            if (mainForm != null)
            {
                var uc = new uc_CaiDat();
                mainForm.ShowControl(uc);
            }
        }
        private void btn_QLBan_Click(object sender, EventArgs e)
        {
            var mainForm = (frm_MainForm)this.FindForm();
            if (mainForm != null)
            {
                var uc = new uc_Ban(mainForm,null);
                mainForm.ShowControl(uc);
            }
        }

        private void btn_QLTaiKhoan_Click(object sender, EventArgs e)
        {
            var mainForm = (frm_MainForm)this.FindForm();
            if (mainForm != null)
            {
                var uc = new uc_TaiKhoan();
                mainForm.ShowControl(uc);
            }
        }

        private void btn_QLMonAn_Click(object sender, EventArgs e)
        {
            var mainForm = (frm_MainForm)this.FindForm();
            if (mainForm != null)
            {
                var uc = new uc_MonAn();
                mainForm.ShowControl(uc);
            }
        }

        private void btn_HoaDon_Click(object sender, EventArgs e)
        {
            var mainform = (frm_MainForm)this.FindForm();
            if (mainform != null)
            {
                var uc = new uc_HoaDon();
                mainform.ShowControl(uc);
            }
        }
    }
}
