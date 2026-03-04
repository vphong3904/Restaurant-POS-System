namespace QuanLyNhaHang.UC
{
    partial class HeaderControl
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
            this.pnl_HeaderBar = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_Close = new System.Windows.Forms.Button();
            this.btn_Minimize = new System.Windows.Forms.Button();
            this.btn_Maximize = new System.Windows.Forms.Button();
            this.tlp_LogoTittle = new System.Windows.Forms.TableLayoutPanel();
            this.pic_LogoApp = new System.Windows.Forms.PictureBox();
            this.lbl_TittleQLNH = new System.Windows.Forms.Label();
            this.pnl_HeaderBar.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tlp_LogoTittle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_LogoApp)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_HeaderBar
            // 
            this.pnl_HeaderBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(22)))), ((int)(((byte)(55)))));
            this.pnl_HeaderBar.Controls.Add(this.tableLayoutPanel1);
            this.pnl_HeaderBar.Controls.Add(this.tlp_LogoTittle);
            this.pnl_HeaderBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_HeaderBar.Location = new System.Drawing.Point(0, 0);
            this.pnl_HeaderBar.Name = "pnl_HeaderBar";
            this.pnl_HeaderBar.Size = new System.Drawing.Size(650, 29);
            this.pnl_HeaderBar.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.AutoSize = true;
            this.tableLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.Controls.Add(this.btn_Close, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.btn_Minimize, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btn_Maximize, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(559, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(91, 29);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // btn_Close
            // 
            this.btn_Close.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_Close.BackColor = System.Drawing.Color.White;
            this.btn_Close.FlatAppearance.BorderSize = 0;
            this.btn_Close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Close.Image = global::QuanLyNhaHang.Properties.Resources.close;
            this.btn_Close.Location = new System.Drawing.Point(65, 3);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.Size = new System.Drawing.Size(23, 23);
            this.btn_Close.TabIndex = 6;
            this.btn_Close.UseVisualStyleBackColor = false;
            this.btn_Close.Click += new System.EventHandler(this.btn_Close_Click);
            // 
            // btn_Minimize
            // 
            this.btn_Minimize.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_Minimize.BackColor = System.Drawing.Color.White;
            this.btn_Minimize.FlatAppearance.BorderSize = 0;
            this.btn_Minimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Minimize.Image = global::QuanLyNhaHang.Properties.Resources.minimize_sign;
            this.btn_Minimize.Location = new System.Drawing.Point(3, 4);
            this.btn_Minimize.Name = "btn_Minimize";
            this.btn_Minimize.Size = new System.Drawing.Size(25, 21);
            this.btn_Minimize.TabIndex = 4;
            this.btn_Minimize.UseVisualStyleBackColor = false;
            this.btn_Minimize.Click += new System.EventHandler(this.btn_Minimize_Click);
            // 
            // btn_Maximize
            // 
            this.btn_Maximize.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_Maximize.BackColor = System.Drawing.Color.White;
            this.btn_Maximize.FlatAppearance.BorderSize = 0;
            this.btn_Maximize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Maximize.Image = global::QuanLyNhaHang.Properties.Resources.restore__1_;
            this.btn_Maximize.Location = new System.Drawing.Point(34, 3);
            this.btn_Maximize.Name = "btn_Maximize";
            this.btn_Maximize.Size = new System.Drawing.Size(25, 23);
            this.btn_Maximize.TabIndex = 5;
            this.btn_Maximize.UseVisualStyleBackColor = false;
            this.btn_Maximize.Click += new System.EventHandler(this.btn_Maximize_Click);
            // 
            // tlp_LogoTittle
            // 
            this.tlp_LogoTittle.AutoSize = true;
            this.tlp_LogoTittle.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlp_LogoTittle.ColumnCount = 2;
            this.tlp_LogoTittle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlp_LogoTittle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlp_LogoTittle.Controls.Add(this.pic_LogoApp, 0, 0);
            this.tlp_LogoTittle.Controls.Add(this.lbl_TittleQLNH, 1, 0);
            this.tlp_LogoTittle.Dock = System.Windows.Forms.DockStyle.Left;
            this.tlp_LogoTittle.Location = new System.Drawing.Point(0, 0);
            this.tlp_LogoTittle.Name = "tlp_LogoTittle";
            this.tlp_LogoTittle.RowCount = 1;
            this.tlp_LogoTittle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_LogoTittle.Size = new System.Drawing.Size(146, 29);
            this.tlp_LogoTittle.TabIndex = 1;
            // 
            // pic_LogoApp
            // 
            this.pic_LogoApp.BackgroundImage = global::QuanLyNhaHang.Properties.Resources.LogoApp;
            this.pic_LogoApp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_LogoApp.Location = new System.Drawing.Point(3, 3);
            this.pic_LogoApp.Name = "pic_LogoApp";
            this.pic_LogoApp.Size = new System.Drawing.Size(23, 23);
            this.pic_LogoApp.TabIndex = 0;
            this.pic_LogoApp.TabStop = false;
            // 
            // lbl_TittleQLNH
            // 
            this.lbl_TittleQLNH.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_TittleQLNH.AutoSize = true;
            this.lbl_TittleQLNH.ForeColor = System.Drawing.Color.White;
            this.lbl_TittleQLNH.Location = new System.Drawing.Point(32, 8);
            this.lbl_TittleQLNH.Name = "lbl_TittleQLNH";
            this.lbl_TittleQLNH.Size = new System.Drawing.Size(111, 13);
            this.lbl_TittleQLNH.TabIndex = 1;
            this.lbl_TittleQLNH.Text = "App quản lý nhà hàng";
            // 
            // HeaderControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnl_HeaderBar);
            this.Name = "HeaderControl";
            this.Size = new System.Drawing.Size(650, 29);
            this.pnl_HeaderBar.ResumeLayout(false);
            this.pnl_HeaderBar.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tlp_LogoTittle.ResumeLayout(false);
            this.tlp_LogoTittle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_LogoApp)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_HeaderBar;
        private System.Windows.Forms.TableLayoutPanel tlp_LogoTittle;
        private System.Windows.Forms.PictureBox pic_LogoApp;
        private System.Windows.Forms.Label lbl_TittleQLNH;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button btn_Close;
        private System.Windows.Forms.Button btn_Minimize;
        private System.Windows.Forms.Button btn_Maximize;
    }
}
