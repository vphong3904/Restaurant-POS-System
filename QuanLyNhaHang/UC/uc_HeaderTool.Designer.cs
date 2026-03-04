namespace QuanLyNhaHang.UC
{
    partial class uc_HeaderTool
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
            this.tlp_Tool = new System.Windows.Forms.TableLayoutPanel();
            this.btn_Close = new System.Windows.Forms.Button();
            this.btn_Minimize = new System.Windows.Forms.Button();
            this.btn_Maximize = new System.Windows.Forms.Button();
            this.tlp_Tool.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlp_Tool
            // 
            this.tlp_Tool.AutoSize = true;
            this.tlp_Tool.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlp_Tool.BackColor = System.Drawing.Color.White;
            this.tlp_Tool.ColumnCount = 3;
            this.tlp_Tool.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlp_Tool.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlp_Tool.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlp_Tool.Controls.Add(this.btn_Close, 2, 0);
            this.tlp_Tool.Controls.Add(this.btn_Minimize, 0, 0);
            this.tlp_Tool.Controls.Add(this.btn_Maximize, 1, 0);
            this.tlp_Tool.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Tool.Location = new System.Drawing.Point(0, 0);
            this.tlp_Tool.Name = "tlp_Tool";
            this.tlp_Tool.RowCount = 1;
            this.tlp_Tool.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Tool.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tlp_Tool.Size = new System.Drawing.Size(91, 30);
            this.tlp_Tool.TabIndex = 4;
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
            // uc_HeaderTool
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tlp_Tool);
            this.Name = "uc_HeaderTool";
            this.Size = new System.Drawing.Size(91, 30);
            this.tlp_Tool.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlp_Tool;
        private System.Windows.Forms.Button btn_Close;
        private System.Windows.Forms.Button btn_Minimize;
        private System.Windows.Forms.Button btn_Maximize;
    }
}
