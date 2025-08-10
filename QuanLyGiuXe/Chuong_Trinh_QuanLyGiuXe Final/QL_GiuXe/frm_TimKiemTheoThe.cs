using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DataAccess;
using BusinessLogic;
namespace QL_GiuXe
{
    public partial class frm_TimKiemTheoThe : DevComponents.DotNetBar.Office2007RibbonForm
    {
        public frm_TimKiemTheoThe()
        {
            InitializeComponent();
        }
        ConnectDB cn = new ConnectDB();
        public void hienthi()
        {
            string sql = @"SELECT * FROM THE WHERE sothe=N'" + txtma.Text + "'";
            msds.DataSource = cn.taobang(sql);
        }
        private void frm_TimKiemTheoThe_Load(object sender, EventArgs e)
        {
            
        }

        private void bttim_Click(object sender, EventArgs e)
        {
            hienthi();
        }
    }
}
