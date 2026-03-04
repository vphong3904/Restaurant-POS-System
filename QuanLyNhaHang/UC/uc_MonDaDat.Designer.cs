namespace QuanLyNhaHang.UC
{
    partial class uc_MonDaDat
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
            this.lbl_TenMon = new System.Windows.Forms.Label();
            this.lbl_Gia = new System.Windows.Forms.Label();
            this.pnl_MonAn = new Guna.UI2.WinForms.Guna2Panel();
            this.pnl_ControlTangGiamSL = new Guna.UI2.WinForms.Guna2Panel();
            this.txt_SoLuong = new Guna.UI2.WinForms.Guna2TextBox();
            this.btn_GiamSL = new Guna.UI2.WinForms.Guna2Button();
            this.btn_TangSL = new Guna.UI2.WinForms.Guna2Button();
            this.pnl_MonAn.SuspendLayout();
            this.pnl_ControlTangGiamSL.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_TenMon
            // 
            this.lbl_TenMon.AutoSize = true;
            this.lbl_TenMon.BackColor = System.Drawing.Color.White;
            this.lbl_TenMon.Location = new System.Drawing.Point(20, 10);
            this.lbl_TenMon.Name = "lbl_TenMon";
            this.lbl_TenMon.Size = new System.Drawing.Size(43, 13);
            this.lbl_TenMon.TabIndex = 0;
            this.lbl_TenMon.Text = "Món ăn";
            // 
            // lbl_Gia
            // 
            this.lbl_Gia.AutoSize = true;
            this.lbl_Gia.BackColor = System.Drawing.Color.White;
            this.lbl_Gia.Location = new System.Drawing.Point(20, 45);
            this.lbl_Gia.Name = "lbl_Gia";
            this.lbl_Gia.Size = new System.Drawing.Size(43, 13);
            this.lbl_Gia.TabIndex = 1;
            this.lbl_Gia.Text = "Giá tiền";
            // 
            // pnl_MonAn
            // 
            this.pnl_MonAn.BorderThickness = 1;
            this.pnl_MonAn.Controls.Add(this.pnl_ControlTangGiamSL);
            this.pnl_MonAn.Controls.Add(this.lbl_TenMon);
            this.pnl_MonAn.Controls.Add(this.lbl_Gia);
            this.pnl_MonAn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_MonAn.FillColor = System.Drawing.Color.White;
            this.pnl_MonAn.Location = new System.Drawing.Point(0, 0);
            this.pnl_MonAn.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.pnl_MonAn.Name = "pnl_MonAn";
            this.pnl_MonAn.Size = new System.Drawing.Size(317, 71);
            this.pnl_MonAn.TabIndex = 2;
            // 
            // pnl_ControlTangGiamSL
            // 
            this.pnl_ControlTangGiamSL.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnl_ControlTangGiamSL.Controls.Add(this.txt_SoLuong);
            this.pnl_ControlTangGiamSL.Controls.Add(this.btn_TangSL);
            this.pnl_ControlTangGiamSL.Controls.Add(this.btn_GiamSL);
            this.pnl_ControlTangGiamSL.FillColor = System.Drawing.Color.White;
            this.pnl_ControlTangGiamSL.Location = new System.Drawing.Point(193, 0);
            this.pnl_ControlTangGiamSL.Name = "pnl_ControlTangGiamSL";
            this.pnl_ControlTangGiamSL.Size = new System.Drawing.Size(124, 33);
            this.pnl_ControlTangGiamSL.TabIndex = 5;
            // 
            // txt_SoLuong
            // 
            this.txt_SoLuong.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_SoLuong.DefaultText = "1";
            this.txt_SoLuong.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_SoLuong.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_SoLuong.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_SoLuong.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_SoLuong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_SoLuong.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_SoLuong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_SoLuong.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_SoLuong.Location = new System.Drawing.Point(41, 0);
            this.txt_SoLuong.Name = "txt_SoLuong";
            this.txt_SoLuong.PlaceholderText = "";
            this.txt_SoLuong.SelectedText = "";
            this.txt_SoLuong.Size = new System.Drawing.Size(42, 33);
            this.txt_SoLuong.TabIndex = 6;
            this.txt_SoLuong.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_SoLuong.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_SoLuong_KeyDown);
            this.txt_SoLuong.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_SoLuong_KeyPress);
            this.txt_SoLuong.Leave += new System.EventHandler(this.txt_SoLuong_Leave);
            // 
            // btn_GiamSL
            // 
            this.btn_GiamSL.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_GiamSL.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_GiamSL.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_GiamSL.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_GiamSL.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_GiamSL.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_GiamSL.ForeColor = System.Drawing.Color.White;
            this.btn_GiamSL.Location = new System.Drawing.Point(0, 0);
            this.btn_GiamSL.Margin = new System.Windows.Forms.Padding(0);
            this.btn_GiamSL.Name = "btn_GiamSL";
            this.btn_GiamSL.Size = new System.Drawing.Size(41, 33);
            this.btn_GiamSL.TabIndex = 5;
            this.btn_GiamSL.Text = "-";
            this.btn_GiamSL.Click += new System.EventHandler(this.btn_GiamSL_Click);
            // 
            // btn_TangSL
            // 
            this.btn_TangSL.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_TangSL.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_TangSL.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_TangSL.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_TangSL.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_TangSL.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_TangSL.ForeColor = System.Drawing.Color.White;
            this.btn_TangSL.Location = new System.Drawing.Point(83, 0);
            this.btn_TangSL.Margin = new System.Windows.Forms.Padding(0);
            this.btn_TangSL.Name = "btn_TangSL";
            this.btn_TangSL.Size = new System.Drawing.Size(41, 33);
            this.btn_TangSL.TabIndex = 7;
            this.btn_TangSL.Text = "+";
            this.btn_TangSL.Click += new System.EventHandler(this.btn_TangSL_Click);
            // 
            // uc_MonDaDat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnl_MonAn);
            this.Name = "uc_MonDaDat";
            this.Size = new System.Drawing.Size(317, 71);
            this.pnl_MonAn.ResumeLayout(false);
            this.pnl_MonAn.PerformLayout();
            this.pnl_ControlTangGiamSL.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbl_TenMon;
        private System.Windows.Forms.Label lbl_Gia;
        private Guna.UI2.WinForms.Guna2Panel pnl_MonAn;
        private Guna.UI2.WinForms.Guna2Panel pnl_ControlTangGiamSL;
        private Guna.UI2.WinForms.Guna2Button btn_TangSL;
        private Guna.UI2.WinForms.Guna2Button btn_GiamSL;
        private Guna.UI2.WinForms.Guna2TextBox txt_SoLuong;
    }
}
