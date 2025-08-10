using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataAccess;

namespace QL_GiuXe
{
    public partial class frm_TimKiemThongTinGuiXe : DevComponents.DotNetBar.Office2007RibbonForm
    {
        public frm_TimKiemThongTinGuiXe()
        {
            InitializeComponent();
        }
        ConnectDB cn = new ConnectDB();
        private void frm_TimKiemThongTinGuiXe_Load(object sender, EventArgs e)
        {
            

        }

        private void cmdxem_Click(object sender, EventArgs e)
        {
            try
            {
                string SQL = @"SELECT     XEVO.NgayGioVao, XEVO.NgayGioRa, XEVO.sothe, LOAIXE.loaixe, LOAIXE.giatien, NHANVIEN.hoten, XEVO.biensoxe, XEVO.TinhTrang
FROM         XEVO INNER JOIN
                      NHANVIEN ON XEVO.manv = NHANVIEN.manv INNER JOIN
                      LOAIXE ON XEVO.maloai = LOAIXE.maloai";
                if(op2.Checked)
                {
                    string Sqltimkiem = SQL + " where XEVO.biensoxe = N'"+txttt.Text+"'";
                    msds.DataSource = cn.taobang(Sqltimkiem);
                }
                if (op1.Checked)
                {
                    string Sqltimkiem = SQL + " where XEVO.sothe = N'" + txttt.Text + "'";
                    msds.DataSource = cn.taobang(Sqltimkiem);
                }
            }
            catch
            { }
        }
    }
}
