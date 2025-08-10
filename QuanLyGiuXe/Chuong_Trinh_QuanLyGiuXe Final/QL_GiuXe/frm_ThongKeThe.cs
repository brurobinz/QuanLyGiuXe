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
    public partial class frm_ThongKeThe : Office2007RibbonForm
    {
        ConnectDB cn = new ConnectDB();
        //DataSet ds;
        //SqlDataAdapter da;
        DataTable dt;
        public frm_ThongKeThe()
        {
            InitializeComponent();
        }

        private void frm_ThongKeThe_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                this.reportViewer1.RefreshReport();
                  string sql="";
                  if (optc.Checked)
                  {
                      sql = @"SELECT        THE.* FROM            THE";
                  }
                  else
                  {
                      sql = @"SELECT        THE.* FROM            THE  where Tinhtrang =N'"+cbtinhtrang.Text+"'";
                  }

                
                reportViewer1.Reset();
                dt = cn.taobang(sql);
                reportViewer1.LocalReport.ReportEmbeddedResource = "QL_GiuXe.R_TheXe.rdlc";
                reportViewer1.LocalReport.DataSources.Clear();
                Microsoft.Reporting.WinForms.ReportDataSource newDataSource = new Microsoft.Reporting.WinForms.ReportDataSource("DataSet1", dt);
                reportViewer1.LocalReport.DataSources.Add(newDataSource);
                reportViewer1.RefreshReport();
                reportViewer1.LocalReport.DisplayName = "Báo Cáo";
                reportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
                reportViewer1.ZoomPercent = 50;
            }
            catch (Exception se)
            {
            }
        }
    }
}
