using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhaHang.GUI
{
    public partial class frm_MessageBox : Form
    {
        public frm_MessageBox()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            lbl_Message.Left = (this.ClientSize.Width - lbl_Message.Width) / 4;
            lbl_Message.Top = (this.ClientSize.Height - lbl_Message.Height) / 4;
        }

        public void SetData(string title, string message, MessageBoxButtons buttons)
        {
            lbl_Title.Text = title;
            lbl_Message.Text = message;

            if (buttons == MessageBoxButtons.OK)
            {
                btn_Yes.Location = new Point(130, 110);
                btn_Yes.Text = "OK";
                btn_No.Visible = false;
            }
            else if (buttons == MessageBoxButtons.YesNo)
            {
                btn_Yes.Text = "Yes";
                btn_No.Text = "No";
                btn_No.Visible = true;
            }
        }

        private void btn_Yes_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Yes;
            this.Close();
        }

        private void btn_No_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
            this.Close();
        }
    }
}
