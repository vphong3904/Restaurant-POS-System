using QuanLyNhaHang.GUI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhaHang.UC
{
    public partial class MenuBarControl : UserControl
    {
        public event EventHandler<string> MenuButtonClick;
        public MenuBarControl()
        {
            InitializeComponent();
        }

        private void btn_TablesForm_Click(object sender, EventArgs e)
        {
            MenuButtonClick?.Invoke(this, "TablesForm");
        }

        private void btn_OrderForm_Click(object sender, EventArgs e)
        {
            MenuButtonClick?.Invoke(this, "OrderForm");
        }

        private void btn_BillingAndPayment_Click(object sender, EventArgs e)
        {
            MenuButtonClick?.Invoke(this, "BillingAndPaymentForm");
        }

        private void btn_OrderHistoryForm_Click(object sender, EventArgs e)
        {
            MenuButtonClick?.Invoke(this, "OrderHistoryForm");
        }

        private void btn_Setting_Click(object sender, EventArgs e)
        {
            MenuButtonClick?.Invoke(this, "SettingForm");
        }

        private void btn_LogOut_Click(object sender, EventArgs e)
        {
            MenuButtonClick?.Invoke(this, "Logout");
        }
    }
}
