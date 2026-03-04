namespace QuanLyNhaHang.UC
{
    partial class uc_ChonBan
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
            this.cmb_KhuVuc = new Guna.UI2.WinForms.Guna2ComboBox();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.txt_MoTa = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbl_MoTa = new System.Windows.Forms.Label();
            this.flp_ListBan = new System.Windows.Forms.FlowLayoutPanel();
            this.btn_ResetBanTrong = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmb_KhuVuc
            // 
            this.cmb_KhuVuc.BackColor = System.Drawing.Color.Transparent;
            this.cmb_KhuVuc.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmb_KhuVuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_KhuVuc.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmb_KhuVuc.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmb_KhuVuc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmb_KhuVuc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmb_KhuVuc.ItemHeight = 30;
            this.cmb_KhuVuc.Location = new System.Drawing.Point(3, 0);
            this.cmb_KhuVuc.Name = "cmb_KhuVuc";
            this.cmb_KhuVuc.Size = new System.Drawing.Size(196, 36);
            this.cmb_KhuVuc.TabIndex = 0;
            this.cmb_KhuVuc.SelectedIndexChanged += new System.EventHandler(this.cmb_KhuVuc_SelectedIndexChanged);
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Controls.Add(this.btn_ResetBanTrong);
            this.guna2Panel1.Controls.Add(this.txt_MoTa);
            this.guna2Panel1.Controls.Add(this.lbl_MoTa);
            this.guna2Panel1.Controls.Add(this.cmb_KhuVuc);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(772, 43);
            this.guna2Panel1.TabIndex = 1;
            // 
            // txt_MoTa
            // 
            this.txt_MoTa.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_MoTa.DefaultText = "";
            this.txt_MoTa.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_MoTa.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_MoTa.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_MoTa.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_MoTa.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_MoTa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_MoTa.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_MoTa.Location = new System.Drawing.Point(258, 1);
            this.txt_MoTa.Name = "txt_MoTa";
            this.txt_MoTa.PlaceholderText = "";
            this.txt_MoTa.ReadOnly = true;
            this.txt_MoTa.SelectedText = "";
            this.txt_MoTa.Size = new System.Drawing.Size(386, 36);
            this.txt_MoTa.TabIndex = 2;
            // 
            // lbl_MoTa
            // 
            this.lbl_MoTa.AutoSize = true;
            this.lbl_MoTa.Location = new System.Drawing.Point(215, 12);
            this.lbl_MoTa.Name = "lbl_MoTa";
            this.lbl_MoTa.Size = new System.Drawing.Size(37, 13);
            this.lbl_MoTa.TabIndex = 1;
            this.lbl_MoTa.Text = "Mô tả:";
            // 
            // flp_ListBan
            // 
            this.flp_ListBan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flp_ListBan.Location = new System.Drawing.Point(0, 43);
            this.flp_ListBan.Name = "flp_ListBan";
            this.flp_ListBan.Size = new System.Drawing.Size(772, 354);
            this.flp_ListBan.TabIndex = 2;
            // 
            // btn_ResetBanTrong
            // 
            this.btn_ResetBanTrong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_ResetBanTrong.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_ResetBanTrong.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_ResetBanTrong.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_ResetBanTrong.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_ResetBanTrong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_ResetBanTrong.ForeColor = System.Drawing.Color.White;
            this.btn_ResetBanTrong.Location = new System.Drawing.Point(661, 0);
            this.btn_ResetBanTrong.Name = "btn_ResetBanTrong";
            this.btn_ResetBanTrong.Size = new System.Drawing.Size(108, 36);
            this.btn_ResetBanTrong.TabIndex = 3;
            this.btn_ResetBanTrong.Text = "Reset bàn trống";
            this.btn_ResetBanTrong.Click += new System.EventHandler(this.btn_ResetBanTrong_Click);
            // 
            // uc_Ban
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.flp_ListBan);
            this.Controls.Add(this.guna2Panel1);
            this.Name = "uc_Ban";
            this.Size = new System.Drawing.Size(772, 397);
            this.Load += new System.EventHandler(this.uc_Ban_Load);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2ComboBox cmb_KhuVuc;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private System.Windows.Forms.FlowLayoutPanel flp_ListBan;
        private Guna.UI2.WinForms.Guna2TextBox txt_MoTa;
        private System.Windows.Forms.Label lbl_MoTa;
        private Guna.UI2.WinForms.Guna2Button btn_ResetBanTrong;
    }
}
