namespace QuanLyNhaHang.GUI
{
    partial class frm_MainForm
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
            this.pnl_WrapForm = new System.Windows.Forms.Panel();
            this.pnl_Main = new Guna.UI2.WinForms.Guna2Panel();
            this.btn_ThuPhong = new System.Windows.Forms.Button();
            this.pnl_Menu = new Guna.UI2.WinForms.Guna2Panel();
            this.pnl_Top = new Guna.UI2.WinForms.Guna2Panel();
            this.uc_HeaderTool1 = new QuanLyNhaHang.UC.uc_HeaderTool();
            this.uc_HeaderConTrol = new QuanLyNhaHang.UC.uc_HeaderControl();
            this.pnl_WrapForm.SuspendLayout();
            this.pnl_Top.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_WrapForm
            // 
            this.pnl_WrapForm.BackColor = System.Drawing.SystemColors.Control;
            this.pnl_WrapForm.Controls.Add(this.pnl_Main);
            this.pnl_WrapForm.Controls.Add(this.pnl_Menu);
            this.pnl_WrapForm.Controls.Add(this.pnl_Top);
            this.pnl_WrapForm.Location = new System.Drawing.Point(-2, 2);
            this.pnl_WrapForm.Name = "pnl_WrapForm";
            this.pnl_WrapForm.Size = new System.Drawing.Size(953, 547);
            this.pnl_WrapForm.TabIndex = 0;
            // 
            // pnl_Main
            // 
            this.pnl_Main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Main.Location = new System.Drawing.Point(40, 31);
            this.pnl_Main.Name = "pnl_Main";
            this.pnl_Main.Size = new System.Drawing.Size(913, 516);
            this.pnl_Main.TabIndex = 7;
            // 
            // btn_ThuPhong
            // 
            this.btn_ThuPhong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btn_ThuPhong.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_ThuPhong.FlatAppearance.BorderSize = 0;
            this.btn_ThuPhong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ThuPhong.ForeColor = System.Drawing.Color.White;
            this.btn_ThuPhong.Location = new System.Drawing.Point(0, 0);
            this.btn_ThuPhong.Name = "btn_ThuPhong";
            this.btn_ThuPhong.Size = new System.Drawing.Size(40, 31);
            this.btn_ThuPhong.TabIndex = 14;
            this.btn_ThuPhong.Text = "=";
            this.btn_ThuPhong.UseVisualStyleBackColor = false;
            // 
            // pnl_Menu
            // 
            this.pnl_Menu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnl_Menu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_Menu.Location = new System.Drawing.Point(0, 31);
            this.pnl_Menu.Name = "pnl_Menu";
            this.pnl_Menu.Size = new System.Drawing.Size(40, 516);
            this.pnl_Menu.TabIndex = 6;
            // 
            // pnl_Top
            // 
            this.pnl_Top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnl_Top.Controls.Add(this.uc_HeaderConTrol);
            this.pnl_Top.Controls.Add(this.uc_HeaderTool1);
            this.pnl_Top.Controls.Add(this.btn_ThuPhong);
            this.pnl_Top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_Top.Location = new System.Drawing.Point(0, 0);
            this.pnl_Top.Name = "pnl_Top";
            this.pnl_Top.Size = new System.Drawing.Size(953, 31);
            this.pnl_Top.TabIndex = 5;
            // 
            // uc_HeaderTool1
            // 
            this.uc_HeaderTool1.Dock = System.Windows.Forms.DockStyle.Right;
            this.uc_HeaderTool1.Location = new System.Drawing.Point(862, 0);
            this.uc_HeaderTool1.Name = "uc_HeaderTool1";
            this.uc_HeaderTool1.Size = new System.Drawing.Size(91, 31);
            this.uc_HeaderTool1.TabIndex = 16;
            // 
            // uc_HeaderConTrol
            // 
            this.uc_HeaderConTrol.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uc_HeaderConTrol.Location = new System.Drawing.Point(40, 0);
            this.uc_HeaderConTrol.Name = "uc_HeaderConTrol";
            this.uc_HeaderConTrol.Size = new System.Drawing.Size(822, 31);
            this.uc_HeaderConTrol.TabIndex = 15;
            this.uc_HeaderConTrol.MouseDown += new System.Windows.Forms.MouseEventHandler(this.uc_Header_MouseDown);
            // 
            // frm_MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(22)))), ((int)(((byte)(55)))));
            this.ClientSize = new System.Drawing.Size(950, 550);
            this.Controls.Add(this.pnl_WrapForm);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_MainForm";
            this.Resize += new System.EventHandler(this.frm_MainForm_Resize);
            this.pnl_WrapForm.ResumeLayout(false);
            this.pnl_Top.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_WrapForm;
        private Guna.UI2.WinForms.Guna2Panel pnl_Main;
        private Guna.UI2.WinForms.Guna2Panel pnl_Menu;
        private Guna.UI2.WinForms.Guna2Panel pnl_Top;
        private System.Windows.Forms.Button btn_ThuPhong;
        private UC.uc_HeaderControl uc_HeaderConTrol;
        private UC.uc_HeaderTool uc_HeaderTool1;
    }
}