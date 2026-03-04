namespace QuanLyNhaHang.UC
{
    partial class uc_POS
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
            this.uc_MenuMonAn1 = new QuanLyNhaHang.UC.uc_MenuMonAn();
            this.pnl_Left.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Left
            // 
            this.pnl_Left.Controls.Add(this.uc_MenuMonAn1);
            this.pnl_Left.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_Left.Location = new System.Drawing.Point(0, 0);
            this.pnl_Left.Name = "pnl_Left";
            this.pnl_Left.Size = new System.Drawing.Size(628, 800);
            this.pnl_Left.TabIndex = 0;
            // 
            // pnl_Right
            // 
            this.pnl_Right.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Right.Location = new System.Drawing.Point(628, 0);
            this.pnl_Right.Name = "pnl_Right";
            this.pnl_Right.Size = new System.Drawing.Size(372, 800);
            this.pnl_Right.TabIndex = 1;
            // 
            // uc_MenuMonAn1
            // 
            this.uc_MenuMonAn1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uc_MenuMonAn1.Location = new System.Drawing.Point(0, 0);
            this.uc_MenuMonAn1.Name = "uc_MenuMonAn1";
            this.uc_MenuMonAn1.Size = new System.Drawing.Size(628, 800);
            this.uc_MenuMonAn1.TabIndex = 0;
            // 
            // uc_POS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnl_Right);
            this.Controls.Add(this.pnl_Left);
            this.Name = "uc_POS";
            this.Size = new System.Drawing.Size(1000, 800);
            this.Load += new System.EventHandler(this.uc_POS_Load);
            this.Resize += new System.EventHandler(this.uc_POS_Resize);
            this.pnl_Left.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2Panel pnl_Left;
        private uc_MenuMonAn uc_MenuMonAn1;
        private Guna.UI2.WinForms.Guna2Panel pnl_Right;
    }
}
