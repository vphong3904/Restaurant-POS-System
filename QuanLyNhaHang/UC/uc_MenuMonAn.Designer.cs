namespace QuanLyNhaHang.UC
{
    partial class uc_MenuMonAn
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
            this.txt_Search = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnl_SearchBar = new Guna.UI2.WinForms.Guna2Panel();
            this.btn_Search = new Guna.UI2.WinForms.Guna2Button();
            this.pnl_Bottom = new Guna.UI2.WinForms.Guna2Panel();
            this.flp_DanhSachMonAn = new System.Windows.Forms.FlowLayoutPanel();
            this.flp_DanhMuc = new System.Windows.Forms.FlowLayoutPanel();
            this.pnl_SearchBar.SuspendLayout();
            this.pnl_Bottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // txt_Search
            // 
            this.txt_Search.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Search.DefaultText = "";
            this.txt_Search.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_Search.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_Search.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_Search.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_Search.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_Search.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_Search.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Search.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_Search.Location = new System.Drawing.Point(0, 0);
            this.txt_Search.Margin = new System.Windows.Forms.Padding(0);
            this.txt_Search.Name = "txt_Search";
            this.txt_Search.PlaceholderText = "Tìm kiếm món ăn";
            this.txt_Search.SelectedText = "";
            this.txt_Search.Size = new System.Drawing.Size(669, 50);
            this.txt_Search.TabIndex = 1;
            this.txt_Search.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_Search_KeyDown);
            // 
            // pnl_SearchBar
            // 
            this.pnl_SearchBar.Controls.Add(this.txt_Search);
            this.pnl_SearchBar.Controls.Add(this.btn_Search);
            this.pnl_SearchBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_SearchBar.Location = new System.Drawing.Point(0, 0);
            this.pnl_SearchBar.Name = "pnl_SearchBar";
            this.pnl_SearchBar.Size = new System.Drawing.Size(804, 50);
            this.pnl_SearchBar.TabIndex = 5;
            // 
            // btn_Search
            // 
            this.btn_Search.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_Search.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_Search.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_Search.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_Search.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_Search.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Search.ForeColor = System.Drawing.Color.White;
            this.btn_Search.Location = new System.Drawing.Point(669, 0);
            this.btn_Search.Margin = new System.Windows.Forms.Padding(0);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Size = new System.Drawing.Size(135, 50);
            this.btn_Search.TabIndex = 2;
            this.btn_Search.Text = "Tìm";
            this.btn_Search.Click += new System.EventHandler(this.btn_Search_Click);
            // 
            // pnl_Bottom
            // 
            this.pnl_Bottom.AutoScroll = true;
            this.pnl_Bottom.AutoScrollMargin = new System.Drawing.Size(0, 10);
            this.pnl_Bottom.Controls.Add(this.flp_DanhSachMonAn);
            this.pnl_Bottom.Controls.Add(this.pnl_SearchBar);
            this.pnl_Bottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Bottom.Location = new System.Drawing.Point(99, 0);
            this.pnl_Bottom.Name = "pnl_Bottom";
            this.pnl_Bottom.Size = new System.Drawing.Size(804, 470);
            this.pnl_Bottom.TabIndex = 8;
            // 
            // flp_DanhSachMonAn
            // 
            this.flp_DanhSachMonAn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flp_DanhSachMonAn.Location = new System.Drawing.Point(0, 50);
            this.flp_DanhSachMonAn.Name = "flp_DanhSachMonAn";
            this.flp_DanhSachMonAn.Size = new System.Drawing.Size(804, 420);
            this.flp_DanhSachMonAn.TabIndex = 6;
            // 
            // flp_DanhMuc
            // 
            this.flp_DanhMuc.Dock = System.Windows.Forms.DockStyle.Left;
            this.flp_DanhMuc.Location = new System.Drawing.Point(0, 0);
            this.flp_DanhMuc.Name = "flp_DanhMuc";
            this.flp_DanhMuc.Size = new System.Drawing.Size(99, 470);
            this.flp_DanhMuc.TabIndex = 9;
            // 
            // uc_MenuMonAn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnl_Bottom);
            this.Controls.Add(this.flp_DanhMuc);
            this.Name = "uc_MenuMonAn";
            this.Size = new System.Drawing.Size(903, 470);
            this.pnl_SearchBar.ResumeLayout(false);
            this.pnl_Bottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2TextBox txt_Search;
        private Guna.UI2.WinForms.Guna2Panel pnl_SearchBar;
        private Guna.UI2.WinForms.Guna2Button btn_Search;
        private Guna.UI2.WinForms.Guna2Panel pnl_Bottom;
        private System.Windows.Forms.FlowLayoutPanel flp_DanhMuc;
        private System.Windows.Forms.FlowLayoutPanel flp_DanhSachMonAn;
    }
}
