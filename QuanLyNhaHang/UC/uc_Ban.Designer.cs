namespace QuanLyNhaHang.UC
{
    partial class uc_Ban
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
            this.pnl_Left = new Guna.UI2.WinForms.Guna2Panel();
            this.pnl_Right = new Guna.UI2.WinForms.Guna2Panel();
            this.pnl_Top = new Guna.UI2.WinForms.Guna2Panel();
            this.pnl_HoaDon = new Guna.UI2.WinForms.Guna2Panel();
            this.pnl_Ban = new Guna.UI2.WinForms.Guna2Panel();
            this.lbl_Ban = new System.Windows.Forms.Label();
            this.lbl_MaHD = new System.Windows.Forms.Label();
            this.lbl_TongSauGiam = new System.Windows.Forms.Label();
            this.lbl_TongGiamGia = new System.Windows.Forms.Label();
            this.lbl_TongTienGoc = new System.Windows.Forms.Label();
            this.txt_TongTienGoc = new Guna.UI2.WinForms.Guna2TextBox();
            this.txt_TongGiamGia = new Guna.UI2.WinForms.Guna2TextBox();
            this.txt_TongSauGiam = new Guna.UI2.WinForms.Guna2TextBox();
            this.btn_ThanhToan = new Guna.UI2.WinForms.Guna2Button();
            this.pnl_Right.SuspendLayout();
            this.pnl_Top.SuspendLayout();
            this.pnl_Ban.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Left
            // 
            this.pnl_Left.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Left.Location = new System.Drawing.Point(0, 0);
            this.pnl_Left.Name = "pnl_Left";
            this.pnl_Left.Size = new System.Drawing.Size(663, 544);
            this.pnl_Left.TabIndex = 0;
            // 
            // pnl_Right
            // 
            this.pnl_Right.Controls.Add(this.btn_ThanhToan);
            this.pnl_Right.Controls.Add(this.txt_TongSauGiam);
            this.pnl_Right.Controls.Add(this.txt_TongGiamGia);
            this.pnl_Right.Controls.Add(this.txt_TongTienGoc);
            this.pnl_Right.Controls.Add(this.lbl_TongTienGoc);
            this.pnl_Right.Controls.Add(this.lbl_TongGiamGia);
            this.pnl_Right.Controls.Add(this.lbl_TongSauGiam);
            this.pnl_Right.Controls.Add(this.pnl_Top);
            this.pnl_Right.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnl_Right.Location = new System.Drawing.Point(663, 0);
            this.pnl_Right.Name = "pnl_Right";
            this.pnl_Right.Size = new System.Drawing.Size(285, 544);
            this.pnl_Right.TabIndex = 1;
            // 
            // pnl_Top
            // 
            this.pnl_Top.Controls.Add(this.pnl_HoaDon);
            this.pnl_Top.Controls.Add(this.pnl_Ban);
            this.pnl_Top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_Top.Location = new System.Drawing.Point(0, 0);
            this.pnl_Top.Name = "pnl_Top";
            this.pnl_Top.Size = new System.Drawing.Size(285, 334);
            this.pnl_Top.TabIndex = 1;
            // 
            // pnl_HoaDon
            // 
            this.pnl_HoaDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_HoaDon.Location = new System.Drawing.Point(0, 37);
            this.pnl_HoaDon.Name = "pnl_HoaDon";
            this.pnl_HoaDon.Size = new System.Drawing.Size(285, 297);
            this.pnl_HoaDon.TabIndex = 4;
            // 
            // pnl_Ban
            // 
            this.pnl_Ban.Controls.Add(this.lbl_MaHD);
            this.pnl_Ban.Controls.Add(this.lbl_Ban);
            this.pnl_Ban.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_Ban.Location = new System.Drawing.Point(0, 0);
            this.pnl_Ban.Name = "pnl_Ban";
            this.pnl_Ban.Size = new System.Drawing.Size(285, 37);
            this.pnl_Ban.TabIndex = 3;
            // 
            // lbl_Ban
            // 
            this.lbl_Ban.AutoSize = true;
            this.lbl_Ban.Location = new System.Drawing.Point(6, 9);
            this.lbl_Ban.Name = "lbl_Ban";
            this.lbl_Ban.Size = new System.Drawing.Size(29, 13);
            this.lbl_Ban.TabIndex = 2;
            this.lbl_Ban.Text = "Bàn:";
            // 
            // lbl_MaHD
            // 
            this.lbl_MaHD.AutoSize = true;
            this.lbl_MaHD.Location = new System.Drawing.Point(82, 9);
            this.lbl_MaHD.Name = "lbl_MaHD";
            this.lbl_MaHD.Size = new System.Drawing.Size(47, 13);
            this.lbl_MaHD.TabIndex = 2;
            this.lbl_MaHD.Text = "Mã HD: ";
            // 
            // lbl_TongSauGiam
            // 
            this.lbl_TongSauGiam.AutoSize = true;
            this.lbl_TongSauGiam.Location = new System.Drawing.Point(6, 434);
            this.lbl_TongSauGiam.Name = "lbl_TongSauGiam";
            this.lbl_TongSauGiam.Size = new System.Drawing.Size(80, 13);
            this.lbl_TongSauGiam.TabIndex = 3;
            this.lbl_TongSauGiam.Text = "Tổng sau giảm:";
            // 
            // lbl_TongGiamGia
            // 
            this.lbl_TongGiamGia.AutoSize = true;
            this.lbl_TongGiamGia.Location = new System.Drawing.Point(6, 391);
            this.lbl_TongGiamGia.Name = "lbl_TongGiamGia";
            this.lbl_TongGiamGia.Size = new System.Drawing.Size(80, 13);
            this.lbl_TongGiamGia.TabIndex = 4;
            this.lbl_TongGiamGia.Text = "Tổng tiền giảm:";
            // 
            // lbl_TongTienGoc
            // 
            this.lbl_TongTienGoc.AutoSize = true;
            this.lbl_TongTienGoc.Location = new System.Drawing.Point(6, 351);
            this.lbl_TongTienGoc.Name = "lbl_TongTienGoc";
            this.lbl_TongTienGoc.Size = new System.Drawing.Size(55, 13);
            this.lbl_TongTienGoc.TabIndex = 5;
            this.lbl_TongTienGoc.Text = "Tổng tiền:";
            // 
            // txt_TongTienGoc
            // 
            this.txt_TongTienGoc.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_TongTienGoc.DefaultText = "";
            this.txt_TongTienGoc.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_TongTienGoc.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_TongTienGoc.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_TongTienGoc.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_TongTienGoc.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_TongTienGoc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_TongTienGoc.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_TongTienGoc.Location = new System.Drawing.Point(92, 340);
            this.txt_TongTienGoc.Name = "txt_TongTienGoc";
            this.txt_TongTienGoc.PlaceholderText = "";
            this.txt_TongTienGoc.SelectedText = "";
            this.txt_TongTienGoc.Size = new System.Drawing.Size(190, 36);
            this.txt_TongTienGoc.TabIndex = 6;
            this.txt_TongTienGoc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txt_TongGiamGia
            // 
            this.txt_TongGiamGia.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_TongGiamGia.DefaultText = "";
            this.txt_TongGiamGia.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_TongGiamGia.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_TongGiamGia.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_TongGiamGia.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_TongGiamGia.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_TongGiamGia.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_TongGiamGia.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_TongGiamGia.Location = new System.Drawing.Point(92, 382);
            this.txt_TongGiamGia.Name = "txt_TongGiamGia";
            this.txt_TongGiamGia.PlaceholderText = "";
            this.txt_TongGiamGia.SelectedText = "";
            this.txt_TongGiamGia.Size = new System.Drawing.Size(190, 36);
            this.txt_TongGiamGia.TabIndex = 7;
            this.txt_TongGiamGia.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txt_TongSauGiam
            // 
            this.txt_TongSauGiam.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_TongSauGiam.DefaultText = "";
            this.txt_TongSauGiam.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_TongSauGiam.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_TongSauGiam.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_TongSauGiam.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_TongSauGiam.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_TongSauGiam.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_TongSauGiam.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_TongSauGiam.Location = new System.Drawing.Point(92, 424);
            this.txt_TongSauGiam.Name = "txt_TongSauGiam";
            this.txt_TongSauGiam.PlaceholderText = "";
            this.txt_TongSauGiam.SelectedText = "";
            this.txt_TongSauGiam.Size = new System.Drawing.Size(190, 36);
            this.txt_TongSauGiam.TabIndex = 8;
            this.txt_TongSauGiam.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btn_ThanhToan
            // 
            this.btn_ThanhToan.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_ThanhToan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_ThanhToan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_ThanhToan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_ThanhToan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_ThanhToan.ForeColor = System.Drawing.Color.White;
            this.btn_ThanhToan.Location = new System.Drawing.Point(61, 477);
            this.btn_ThanhToan.Name = "btn_ThanhToan";
            this.btn_ThanhToan.Size = new System.Drawing.Size(180, 45);
            this.btn_ThanhToan.TabIndex = 9;
            this.btn_ThanhToan.Text = "Thanh toán";
            this.btn_ThanhToan.Click += new System.EventHandler(this.btn_ThanhToan_Click);
            // 
            // uc_Ban
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnl_Left);
            this.Controls.Add(this.pnl_Right);
            this.Name = "uc_Ban";
            this.Size = new System.Drawing.Size(948, 544);
            this.pnl_Right.ResumeLayout(false);
            this.pnl_Right.PerformLayout();
            this.pnl_Top.ResumeLayout(false);
            this.pnl_Ban.ResumeLayout(false);
            this.pnl_Ban.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnl_Left;
        private Guna.UI2.WinForms.Guna2Panel pnl_Right;
        private uc_GioHang uc_GioHang1;
        private Guna.UI2.WinForms.Guna2Panel pnl_Top;
        private System.Windows.Forms.Label lbl_Ban;
        private Guna.UI2.WinForms.Guna2Panel pnl_Ban;
        private Guna.UI2.WinForms.Guna2Panel pnl_HoaDon;
        private System.Windows.Forms.Label lbl_MaHD;
        private System.Windows.Forms.Label lbl_TongGiamGia;
        private System.Windows.Forms.Label lbl_TongSauGiam;
        private System.Windows.Forms.Label lbl_TongTienGoc;
        private Guna.UI2.WinForms.Guna2TextBox txt_TongSauGiam;
        private Guna.UI2.WinForms.Guna2TextBox txt_TongGiamGia;
        private Guna.UI2.WinForms.Guna2TextBox txt_TongTienGoc;
        private Guna.UI2.WinForms.Guna2Button btn_ThanhToan;
    }
}
