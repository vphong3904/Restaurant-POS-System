using Microsoft.Reporting.WinForms;
using QuanLyNhaHang.DTO;
using QuanLyNhaHang.HoaDonDataSetTableAdapters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhaHang.GUI
{
    public partial class frm_ReportHoaDon : Form
    {
        private int hoaDonID;
        public frm_ReportHoaDon(int id)
        {
            InitializeComponent();
            hoaDonID = id;
        }


            private void frm_ReportHoaDon_Load(object sender, EventArgs e)
        {
            try
            {
                var adapter = new HoaDonTableAdapter();
                var dt = new HoaDonDataSet.HoaDonDataTable();
                adapter.Fill(dt, hoaDonID);
                this.reportViewer1.LocalReport.ReportEmbeddedResource = "QuanLyNhaHang.Reports.Bill.rdlc";
                this.reportViewer1.LocalReport.DataSources.Clear();
                this.reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("HoaDon", dt.AsEnumerable()));
                this.reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}
