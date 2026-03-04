namespace QuanLyNhaHang.UC
{
    partial class uc_HeaderControl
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
            this.tlp_LogoTittle = new System.Windows.Forms.TableLayoutPanel();
            this.pic_LogoApp = new System.Windows.Forms.PictureBox();
            this.lbl_TittleQLNH = new System.Windows.Forms.Label();
            this.pnl_HeaderBar.SuspendLayout();
            this.tlp_LogoTittle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_LogoApp)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_HeaderBar
            // 
            this.pnl_HeaderBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(22)))), ((int)(((byte)(55)))));
            this.pnl_HeaderBar.Controls.Add(this.tlp_LogoTittle);
            this.pnl_HeaderBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_HeaderBar.Location = new System.Drawing.Point(0, 0);
            this.pnl_HeaderBar.Name = "pnl_HeaderBar";
            this.pnl_HeaderBar.Size = new System.Drawing.Size(650, 29);
            this.pnl_HeaderBar.TabIndex = 0;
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
            // uc_HeaderControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnl_HeaderBar);
            this.Name = "uc_HeaderControl";
            this.Size = new System.Drawing.Size(650, 29);
            this.pnl_HeaderBar.ResumeLayout(false);
            this.pnl_HeaderBar.PerformLayout();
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
    }
}
