using DataAccess;
using DevComponents.DotNetBar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QL_GiuXe
{
    public partial class frm_ThongKeDoanhThu : Office2007RibbonForm
    {
        ConnectDB cn = new ConnectDB();
      //  DataSet ds;
       // SqlDataAdapter da;
        DataTable dt;
        public frm_ThongKeDoanhThu()
        {
            InitializeComponent();
        }

        private void frm_ThongKeThe_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
            cn.LoadCombobox(cbnhanvien, "Select * from NHANVIEN", "hoten", "manv");
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                this.reportViewer1.RefreshReport();
                  string sql="";
                  string DoanhThu = "";
                  string tungay = txttungay.Value.ToString("dd/MM/yyyy HH:mm:ss") ;
                  string DenNgay = txttoingay.Value.ToString("dd/MM/yyyy HH:mm:ss");
                  if (optc.Checked)
                  {
                      sql = @"SELECT        XEVO.NgayGioVao, XEVO.NgayGioRa, XEVO.sothe, LOAIXE.loaixe, LOAIXE.giatien, NHANVIEN.hoten, XEVO.biensoxe, XEVO.TinhTrang
FROM            XEVO INNER JOIN
                         NHANVIEN ON XEVO.manv = NHANVIEN.manv INNER JOIN
                         LOAIXE ON XEVO.maloai = LOAIXE.maloai where (Convert(Datetime,XEVO.NgayGioVao,103)>=Convert(Datetime,'" + tungay +
                         "',103) and Convert(Datetime,XEVO.NgayGioVao,103)<=Convert(Datetime,'" + DenNgay + "',103))";
                     DoanhThu=  cn.LoadLable(@"SELECT     SUM(LOAIXE.giatien) AS TongTien
FROM         XEVO INNER JOIN
                      LOAIXE ON XEVO.maloai = LOAIXE.maloai  where (Convert(Datetime,XEVO.NgayGioVao,103)>=Convert(Datetime,'" + tungay +
                         "',103) and Convert(Datetime,XEVO.NgayGioVao,103)<=Convert(Datetime,'" + DenNgay + "',103))");
                  }
                  else
                  {
                      sql = @"SELECT        XEVO.NgayGioVao, XEVO.NgayGioRa, XEVO.sothe, LOAIXE.loaixe, LOAIXE.giatien, NHANVIEN.hoten, XEVO.biensoxe, XEVO.TinhTrang
FROM            XEVO INNER JOIN
                         NHANVIEN ON XEVO.manv = NHANVIEN.manv INNER JOIN
                         LOAIXE ON XEVO.maloai = LOAIXE.maloai where (Convert(Datetime,XEVO.NgayGioVao,103)>=Convert(Datetime,'" + tungay +
                           "',103) and Convert(Datetime,XEVO.NgayGioVao,103)<=Convert(Datetime,'" + DenNgay + "',103)) and  NHANVIEN.manv=N'" + cbnhanvien.SelectedValue.ToString() + "'";
                    DoanhThu=  cn.LoadLable(@"SELECT     SUM(LOAIXE.giatien) AS TongTien
FROM         XEVO INNER JOIN
                      LOAIXE ON XEVO.maloai = LOAIXE.maloai  where (Convert(Datetime,XEVO.NgayGioVao,103)>=Convert(Datetime,'" + tungay +
                           "',103) and Convert(Datetime,XEVO.NgayGioVao,103)<=Convert(Datetime,'" + DenNgay + "',103)) and  XEVO.manv=N'" + cbnhanvien.SelectedValue.ToString() + "'");
                  }

                
                reportViewer1.Reset();
                dt = cn.taobang(sql);
                reportViewer1.LocalReport.ReportEmbeddedResource = "QL_GiuXe.R_DoanhThu.rdlc";
                reportViewer1.LocalReport.DataSources.Clear();
                Microsoft.Reporting.WinForms.ReportDataSource newDataSource = new Microsoft.Reporting.WinForms.ReportDataSource("DataSet1", dt);
                reportViewer1.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("TongTien", DoanhThu));
                reportViewer1.LocalReport.DataSources.Add(newDataSource);
                reportViewer1.RefreshReport();
                reportViewer1.LocalReport.DisplayName = "Báo Cáo";
                reportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
                reportViewer1.ZoomPercent = 50;
            }
            catch (Exception)
            {
            }
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}
