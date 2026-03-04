namespace QuanLyNhaHang.UC
{
    partial class uc_CardMonAn
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbl_TenThucAn = new System.Windows.Forms.Label();
            this.lbl_GiaGoc = new System.Windows.Forms.Label();
            this.pnl_Top = new Guna.UI2.WinForms.Guna2Panel();
            this.lbl_GiamGia = new System.Windows.Forms.Label();
            this.lbl_GiaSauGiam = new System.Windows.Forms.Label();
            this.pic_DoAn = new System.Windows.Forms.PictureBox();
            this.pnl_Bottom = new Guna.UI2.WinForms.Guna2Panel();
            this.txt_MoTa = new Guna.UI2.WinForms.Guna2TextBox();
            this.btn_ThemGioHang = new Guna.UI2.WinForms.Guna2Button();
            this.pnl_Top.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_DoAn)).BeginInit();
            this.pnl_Bottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_TenThucAn
            // 
            this.lbl_TenThucAn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lbl_TenThucAn.AutoSize = true;
            this.lbl_TenThucAn.Location = new System.Drawing.Point(110, 10);
            this.lbl_TenThucAn.Margin = new System.Windows.Forms.Padding(10);
            this.lbl_TenThucAn.Name = "lbl_TenThucAn";
            this.lbl_TenThucAn.Size = new System.Drawing.Size(47, 13);
            this.lbl_TenThucAn.TabIndex = 5;
            this.lbl_TenThucAn.Text = "Gà quay";
            // 
            // lbl_GiaGoc
            // 
            this.lbl_GiaGoc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lbl_GiaGoc.AutoSize = true;
            this.lbl_GiaGoc.Location = new System.Drawing.Point(110, 44);
            this.lbl_GiaGoc.Margin = new System.Windows.Forms.Padding(10);
            this.lbl_GiaGoc.Name = "lbl_GiaGoc";
            this.lbl_GiaGoc.Size = new System.Drawing.Size(69, 13);
            this.lbl_GiaGoc.TabIndex = 2;
            this.lbl_GiaGoc.Text = "150000 VNĐ";
            // 
            // pnl_Top
            // 
            this.pnl_Top.Controls.Add(this.lbl_GiamGia);
            this.pnl_Top.Controls.Add(this.lbl_GiaSauGiam);
            this.pnl_Top.Controls.Add(this.pic_DoAn);
            this.pnl_Top.Controls.Add(this.lbl_TenThucAn);
            this.pnl_Top.Controls.Add(this.lbl_GiaGoc);
            this.pnl_Top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_Top.Location = new System.Drawing.Point(0, 0);
            this.pnl_Top.Margin = new System.Windows.Forms.Padding(0);
            this.pnl_Top.Name = "pnl_Top";
            this.pnl_Top.Size = new System.Drawing.Size(262, 89);
            this.pnl_Top.TabIndex = 9;
            // 
            // lbl_GiamGia
            // 
            this.lbl_GiamGia.AutoSize = true;
            this.lbl_GiamGia.Location = new System.Drawing.Point(192, 44);
            this.lbl_GiamGia.Name = "lbl_GiamGia";
            this.lbl_GiamGia.Size = new System.Drawing.Size(27, 13);
            this.lbl_GiamGia.TabIndex = 8;
            this.lbl_GiamGia.Text = "10%";
            // 
            // lbl_GiaSauGiam
            // 
            this.lbl_GiaSauGiam.AutoSize = true;
            this.lbl_GiaSauGiam.Location = new System.Drawing.Point(110, 67);
            this.lbl_GiaSauGiam.Name = "lbl_GiaSauGiam";
            this.lbl_GiaSauGiam.Size = new System.Drawing.Size(53, 13);
            this.lbl_GiaSauGiam.TabIndex = 7;
            this.lbl_GiaSauGiam.Text = "130000 đ";
            // 
            // pic_DoAn
            // 
            this.pic_DoAn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pic_DoAn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_DoAn.Location = new System.Drawing.Point(12, 4);
            this.pic_DoAn.Margin = new System.Windows.Forms.Padding(6);
            this.pic_DoAn.Name = "pic_DoAn";
            this.pic_DoAn.Size = new System.Drawing.Size(82, 79);
            this.pic_DoAn.TabIndex = 6;
            this.pic_DoAn.TabStop = false;
            // 
            // pnl_Bottom
            // 
            this.pnl_Bottom.AutoSize = true;
            this.pnl_Bottom.Controls.Add(this.txt_MoTa);
            this.pnl_Bottom.Controls.Add(this.btn_ThemGioHang);
            this.pnl_Bottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Bottom.Location = new System.Drawing.Point(0, 89);
            this.pnl_Bottom.Name = "pnl_Bottom";
            this.pnl_Bottom.Size = new System.Drawing.Size(262, 100);
            this.pnl_Bottom.TabIndex = 10;
            // 
            // txt_MoTa
            // 
            this.txt_MoTa.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_MoTa.AutoSize = true;
            this.txt_MoTa.BorderRadius = 5;
            this.txt_MoTa.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_MoTa.DefaultText = "Đây là món gà quay truyền thống thơm phức nóng hổi siêu ngon";
            this.txt_MoTa.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_MoTa.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_MoTa.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_MoTa.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_MoTa.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_MoTa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_MoTa.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_MoTa.Location = new System.Drawing.Point(12, 7);
            this.txt_MoTa.Margin = new System.Windows.Forms.Padding(5);
            this.txt_MoTa.Multiline = true;
            this.txt_MoTa.Name = "txt_MoTa";
            this.txt_MoTa.PlaceholderText = "";
            this.txt_MoTa.ReadOnly = true;
            this.txt_MoTa.SelectedText = "";
            this.txt_MoTa.Size = new System.Drawing.Size(235, 47);
            this.txt_MoTa.TabIndex = 8;
            this.txt_MoTa.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_ThemGioHang
            // 
            this.btn_ThemGioHang.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_ThemGioHang.BorderRadius = 5;
            this.btn_ThemGioHang.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_ThemGioHang.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_ThemGioHang.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_ThemGioHang.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_ThemGioHang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_ThemGioHang.ForeColor = System.Drawing.Color.White;
            this.btn_ThemGioHang.Location = new System.Drawing.Point(12, 64);
            this.btn_ThemGioHang.Margin = new System.Windows.Forms.Padding(5);
            this.btn_ThemGioHang.Name = "btn_ThemGioHang";
            this.btn_ThemGioHang.Size = new System.Drawing.Size(235, 30);
            this.btn_ThemGioHang.TabIndex = 7;
            this.btn_ThemGioHang.Text = "Thêm vào giỏ hàng";
            this.btn_ThemGioHang.Click += new System.EventHandler(this.btn_ThemGioHang_Click);
            // 
            // uc_CardMonAn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnl_Bottom);
            this.Controls.Add(this.pnl_Top);
            this.Name = "uc_CardMonAn";
            this.Size = new System.Drawing.Size(262, 189);
            this.pnl_Top.ResumeLayout(false);
            this.pnl_Top.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_DoAn)).EndInit();
            this.pnl_Bottom.ResumeLayout(false);
            this.pnl_Bottom.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_TenThucAn;
        private System.Windows.Forms.Label lbl_GiaGoc;
        private Guna.UI2.WinForms.Guna2Panel pnl_Top;
        private System.Windows.Forms.PictureBox pic_DoAn;
        private Guna.UI2.WinForms.Guna2Panel pnl_Bottom;
        private Guna.UI2.WinForms.Guna2TextBox txt_MoTa;
        private Guna.UI2.WinForms.Guna2Button btn_ThemGioHang;
        private System.Windows.Forms.Label lbl_GiamGia;
        private System.Windows.Forms.Label lbl_GiaSauGiam;
    }
}
