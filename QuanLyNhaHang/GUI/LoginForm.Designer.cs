namespace QuanLyNhaHang.GUI
{
    partial class frm_LoginForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnl_Bottom = new System.Windows.Forms.Panel();
            this.btn_LogIn = new Guna.UI2.WinForms.Guna2Button();
            this.btn_HideShow = new Guna.UI2.WinForms.Guna2Button();
            this.pnl_DangNhap = new Guna.UI2.WinForms.Guna2Panel();
            this.pnl_Password = new Guna.UI2.WinForms.Guna2Panel();
            this.txt_Password = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbl_Password = new System.Windows.Forms.Label();
            this.pnl_Username = new Guna.UI2.WinForms.Guna2Panel();
            this.txt_Username = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbl_Username = new System.Windows.Forms.Label();
            this.pic_App = new System.Windows.Forms.PictureBox();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.pnl_Top = new Guna.UI2.WinForms.Guna2Panel();
            this.headerControl2 = new QuanLyNhaHang.UC.uc_HeaderControl();
            this.uc_HeaderTool1 = new QuanLyNhaHang.UC.uc_HeaderTool();
            this.pnl_Bottom.SuspendLayout();
            this.pnl_DangNhap.SuspendLayout();
            this.pnl_Password.SuspendLayout();
            this.pnl_Username.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_App)).BeginInit();
            this.pnl_Top.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Bottom
            // 
            this.pnl_Bottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            this.pnl_Bottom.Controls.Add(this.btn_LogIn);
            this.pnl_Bottom.Controls.Add(this.btn_HideShow);
            this.pnl_Bottom.Controls.Add(this.pnl_DangNhap);
            this.pnl_Bottom.Controls.Add(this.pic_App);
            this.pnl_Bottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Bottom.Location = new System.Drawing.Point(0, 0);
            this.pnl_Bottom.Name = "pnl_Bottom";
            this.pnl_Bottom.Size = new System.Drawing.Size(383, 450);
            this.pnl_Bottom.TabIndex = 6;
            // 
            // btn_LogIn
            // 
            this.btn_LogIn.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_LogIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(22)))), ((int)(((byte)(55)))));
            this.btn_LogIn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_LogIn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_LogIn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_LogIn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_LogIn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(22)))), ((int)(((byte)(55)))));
            this.btn_LogIn.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_LogIn.ForeColor = System.Drawing.Color.White;
            this.btn_LogIn.Location = new System.Drawing.Point(127, 361);
            this.btn_LogIn.Name = "btn_LogIn";
            this.btn_LogIn.Size = new System.Drawing.Size(134, 33);
            this.btn_LogIn.TabIndex = 7;
            this.btn_LogIn.Text = "Đăng nhập";
            this.btn_LogIn.Click += new System.EventHandler(this.btn_LogIn_Click);
            // 
            // btn_HideShow
            // 
            this.btn_HideShow.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_HideShow.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_HideShow.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_HideShow.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_HideShow.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_HideShow.FillColor = System.Drawing.Color.White;
            this.btn_HideShow.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_HideShow.ForeColor = System.Drawing.Color.White;
            this.btn_HideShow.Image = global::QuanLyNhaHang.Properties.Resources.visible;
            this.btn_HideShow.Location = new System.Drawing.Point(314, 287);
            this.btn_HideShow.Name = "btn_HideShow";
            this.btn_HideShow.Size = new System.Drawing.Size(27, 24);
            this.btn_HideShow.TabIndex = 6;
            this.btn_HideShow.Click += new System.EventHandler(this.btn_HideShow_Click);
            // 
            // pnl_DangNhap
            // 
            this.pnl_DangNhap.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnl_DangNhap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(22)))), ((int)(((byte)(55)))));
            this.pnl_DangNhap.Controls.Add(this.pnl_Password);
            this.pnl_DangNhap.Controls.Add(this.pnl_Username);
            this.pnl_DangNhap.Location = new System.Drawing.Point(60, 259);
            this.pnl_DangNhap.Name = "pnl_DangNhap";
            this.pnl_DangNhap.Size = new System.Drawing.Size(248, 82);
            this.pnl_DangNhap.TabIndex = 5;
            // 
            // pnl_Password
            // 
            this.pnl_Password.Controls.Add(this.txt_Password);
            this.pnl_Password.Controls.Add(this.lbl_Password);
            this.pnl_Password.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_Password.Location = new System.Drawing.Point(0, 49);
            this.pnl_Password.Name = "pnl_Password";
            this.pnl_Password.Size = new System.Drawing.Size(248, 33);
            this.pnl_Password.TabIndex = 12;
            // 
            // txt_Password
            // 
            this.txt_Password.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Password.DefaultText = "";
            this.txt_Password.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_Password.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_Password.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_Password.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_Password.Dock = System.Windows.Forms.DockStyle.Right;
            this.txt_Password.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_Password.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Password.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_Password.Location = new System.Drawing.Point(67, 0);
            this.txt_Password.Name = "txt_Password";
            this.txt_Password.PasswordChar = '●';
            this.txt_Password.PlaceholderText = "";
            this.txt_Password.SelectedText = "";
            this.txt_Password.Size = new System.Drawing.Size(181, 33);
            this.txt_Password.TabIndex = 11;
            // 
            // lbl_Password
            // 
            this.lbl_Password.AutoSize = true;
            this.lbl_Password.ForeColor = System.Drawing.Color.White;
            this.lbl_Password.Location = new System.Drawing.Point(3, 9);
            this.lbl_Password.Name = "lbl_Password";
            this.lbl_Password.Size = new System.Drawing.Size(53, 13);
            this.lbl_Password.TabIndex = 10;
            this.lbl_Password.Text = "Password";
            // 
            // pnl_Username
            // 
            this.pnl_Username.Controls.Add(this.txt_Username);
            this.pnl_Username.Controls.Add(this.lbl_Username);
            this.pnl_Username.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_Username.Location = new System.Drawing.Point(0, 0);
            this.pnl_Username.Name = "pnl_Username";
            this.pnl_Username.Size = new System.Drawing.Size(248, 33);
            this.pnl_Username.TabIndex = 6;
            // 
            // txt_Username
            // 
            this.txt_Username.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Username.DefaultText = "";
            this.txt_Username.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_Username.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_Username.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_Username.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_Username.Dock = System.Windows.Forms.DockStyle.Right;
            this.txt_Username.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_Username.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Username.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_Username.Location = new System.Drawing.Point(67, 0);
            this.txt_Username.Name = "txt_Username";
            this.txt_Username.PlaceholderText = "";
            this.txt_Username.SelectedText = "";
            this.txt_Username.Size = new System.Drawing.Size(181, 33);
            this.txt_Username.TabIndex = 11;
            // 
            // lbl_Username
            // 
            this.lbl_Username.AutoSize = true;
            this.lbl_Username.ForeColor = System.Drawing.Color.White;
            this.lbl_Username.Location = new System.Drawing.Point(3, 9);
            this.lbl_Username.Name = "lbl_Username";
            this.lbl_Username.Size = new System.Drawing.Size(55, 13);
            this.lbl_Username.TabIndex = 10;
            this.lbl_Username.Text = "Username";
            // 
            // pic_App
            // 
            this.pic_App.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pic_App.BackgroundImage = global::QuanLyNhaHang.Properties.Resources.LogoApp;
            this.pic_App.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_App.Location = new System.Drawing.Point(103, 48);
            this.pic_App.Name = "pic_App";
            this.pic_App.Size = new System.Drawing.Size(180, 164);
            this.pic_App.TabIndex = 4;
            this.pic_App.TabStop = false;
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.TargetControl = this;
            // 
            // pnl_Top
            // 
            this.pnl_Top.AutoSize = true;
            this.pnl_Top.Controls.Add(this.headerControl2);
            this.pnl_Top.Controls.Add(this.uc_HeaderTool1);
            this.pnl_Top.Location = new System.Drawing.Point(0, 0);
            this.pnl_Top.Name = "pnl_Top";
            this.pnl_Top.Size = new System.Drawing.Size(383, 29);
            this.pnl_Top.TabIndex = 6;
            // 
            // headerControl2
            // 
            this.headerControl2.AutoSize = true;
            this.headerControl2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(22)))), ((int)(((byte)(55)))));
            this.headerControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerControl2.Location = new System.Drawing.Point(0, 0);
            this.headerControl2.Name = "headerControl2";
            this.headerControl2.Size = new System.Drawing.Size(292, 29);
            this.headerControl2.TabIndex = 0;
            // 
            // uc_HeaderTool1
            // 
            this.uc_HeaderTool1.Dock = System.Windows.Forms.DockStyle.Right;
            this.uc_HeaderTool1.Location = new System.Drawing.Point(292, 0);
            this.uc_HeaderTool1.Name = "uc_HeaderTool1";
            this.uc_HeaderTool1.Size = new System.Drawing.Size(91, 29);
            this.uc_HeaderTool1.TabIndex = 2;
            // 
            // frm_LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(383, 450);
            this.Controls.Add(this.pnl_Top);
            this.Controls.Add(this.pnl_Bottom);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_LoginForm";
            this.pnl_Bottom.ResumeLayout(false);
            this.pnl_DangNhap.ResumeLayout(false);
            this.pnl_Password.ResumeLayout(false);
            this.pnl_Password.PerformLayout();
            this.pnl_Username.ResumeLayout(false);
            this.pnl_Username.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_App)).EndInit();
            this.pnl_Top.ResumeLayout(false);
            this.pnl_Top.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Bottom;
        private Guna.UI2.WinForms.Guna2Panel pnl_DangNhap;
        private Guna.UI2.WinForms.Guna2Panel pnl_Password;
        private Guna.UI2.WinForms.Guna2TextBox txt_Password;
        private System.Windows.Forms.Label lbl_Password;
        private Guna.UI2.WinForms.Guna2Panel pnl_Username;
        private Guna.UI2.WinForms.Guna2TextBox txt_Username;
        private System.Windows.Forms.Label lbl_Username;
        private System.Windows.Forms.PictureBox pic_App;
        private Guna.UI2.WinForms.Guna2Button btn_HideShow;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private UC.uc_HeaderControl headerControl2;
        private Guna.UI2.WinForms.Guna2Panel pnl_Top;
        private Guna.UI2.WinForms.Guna2Button btn_LogIn;
        private UC.uc_HeaderTool uc_HeaderTool1;
    }
}