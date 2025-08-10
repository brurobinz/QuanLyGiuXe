using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;
using DataAccess;
using System.IO;
using BusinessLogic.Entities;
using DevComponents.DotNetBar;
namespace QL_GiuXe
{
    public partial class frm_XeVao : Office2007RibbonForm
    {
        public frm_XeVao()
        {
            InitializeComponent();
        }
        ConnectDB cn = new ConnectDB();
        FilterInfoCollection videoDevices;
        public static VideoCaptureDevice videoSourcetruoc = new VideoCaptureDevice();
        public static VideoCaptureDevice videoSourcesau = new VideoCaptureDevice();
        XeRaVao dll = new XeRaVao();
        void videoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            pictureBoxTruoc.Image = (Bitmap)eventArgs.Frame.Clone();
            pictureBoxSau.Image = (Bitmap)eventArgs.Frame.Clone();
        }
        private void frm_XeVao_Load(object sender, EventArgs e)
        {

            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            foreach (FilterInfo device in videoDevices)
            {
                cbtruoc.Items.Add(device.Name);
                cbsau.Items.Add(device.Name);
            }



            cbsau.SelectedIndex = 0;
            cbtruoc.SelectedIndex = 0;

            if (videoSourcetruoc.IsRunning)
            {
                videoSourcetruoc.Stop();

                pictureBoxTruoc.Image = null;
                pictureBoxTruoc.Invalidate();
                pictureBoxSau.Image = null;
                pictureBoxSau.Invalidate();
            }
            else
            {
                videoSourcetruoc = new VideoCaptureDevice(videoDevices[cbtruoc.SelectedIndex].MonikerString);
                videoSourcetruoc.NewFrame += videoSource_NewFrame;
                videoSourcetruoc.Start();
            }
            cn.LoadCombobox(cbloaixe, "Select * from LOAIXE", "loaixe", "maloai");
        }
        public string GetGia()
        {
            return cn.LoadLable(@"SELECT     giatien
FROM         LOAIXE where maloai=N'" + cbloaixe.SelectedValue.ToString() + "'");
        }
        private void cbloaixe_SelectedIndexChanged(object sender, EventArgs e)
        {
            try { txtgia.Text = GetGia(); }
            catch
            { }
        }
        public byte[] ImageToByteArray(Image img)
        {
            byte[] b;
            using (MemoryStream ms = new MemoryStream())
            {
                img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                b = ms.ToArray();
            }
            return b;
        }
        public byte[] Getanhtruoc()
        {
            return ImageToByteArray((Image)pictureBoxTruoc.Image.Clone());
        }
        public byte[] GetanhSau()
        {
            return ImageToByteArray((Image)pictureBoxSau.Image.Clone());
        }
        private void btltiepnha_Click(object sender, EventArgs e)
        {
            Getanhtruoc();
            if (string.IsNullOrEmpty(cbloaixe.Text) || string.IsNullOrEmpty(txtsothe.Text) || string.IsNullOrEmpty(txtbienso.Text))
            {
                MessageBox.Show("Vui lòng nhập đủ thông tin.", "Cảnh báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

            }
            else
            {
                if (checkMaThe(txtsothe.Text.ToUpper()))
                {
                    if (CheckTheDangSuDung(txtsothe.Text.ToUpper()))
                    {
                        try
                        {
                            XEVO ck = new XEVO();
                            ck.NgayGioVao = DateTime.Now;
                            ck.maloai = cbloaixe.SelectedValue.ToString();
                            ck.sothe = txtsothe.Text.ToUpper();
                            ck.manv = frm_DangNhap.MANV;
                            ck.biensoxe = txtbienso.Text;
                            ck.AnhPhiaTruoc = Getanhtruoc();
                            ck.AnhPhiaSau = GetanhSau();
                            dll.XeVao(ck);
                            MessageBox.Show("Thành công.", "Tiếp nhận xe vào bãi", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                            txtsothe.Text = "";
                            txtbienso.Text = "";
                        }
                        catch
                        { }
                    }
                    else
                    {
                        MessageBox.Show("Thẻ đã sử dụng.", "Cảnh báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

                    }
                }
                else
                {
                    MessageBox.Show("Số thẻ không tồn tại.", "Cảnh báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

                }

            }
        }
        private bool checkMaThe(string Mathe)
        {
            string check = cn.LoadLable("Select count(*) from THE where sothe=N'" + Mathe + "'");
            if (check == "0")
            { return false; }
            else
            { return true; }
        }
        private bool CheckTheDangSuDung(string Mathe)
        {
            string check = cn.LoadLable("SELECT     count(*) FROM         XEVO where TinhTrang=0  and   sothe=N'" + Mathe + "'");
            if (check == "0")
            { return true; }
            else
            { return false; }
        }
        private void cbtruoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            videoSourcetruoc = new VideoCaptureDevice();



            if (videoSourcetruoc.IsRunning)
            {
                videoSourcetruoc.Stop();
                pictureBoxTruoc.Image = null;
                pictureBoxTruoc.Invalidate();

            }
            else
            {
                videoSourcetruoc = new VideoCaptureDevice(videoDevices[cbtruoc.SelectedIndex].MonikerString);
                videoSourcetruoc.NewFrame += videoSource_NewFrame;
                videoSourcetruoc.Start();
            }
        }
        private void cbsau_SelectedIndexChanged(object sender, EventArgs e)
        {
            videoSourcesau = new VideoCaptureDevice();



            if (videoSourcesau.IsRunning)
            {
                videoSourcesau.Stop();
                pictureBoxSau.Image = null;
                pictureBoxSau.Invalidate();
            }
            else
            {
                videoSourcesau = new VideoCaptureDevice(videoDevices[cbsau.SelectedIndex].MonikerString);
                videoSourcesau.NewFrame += videoSource_NewFrame;
                videoSourcesau.Start();
            }
        }
        private void frm_XeVao_FormClosed(object sender, FormClosedEventArgs e)
        {

        }


    }
}
