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
    public partial class frm_XeRa : Office2007RibbonForm
    {
        public frm_XeRa()
        {
            InitializeComponent();
        }
        XeRaVao dll = new XeRaVao();
        DataTable dt = new DataTable();
        ConnectDB cn = new ConnectDB();
        FilterInfoCollection videoDevices;
        public static VideoCaptureDevice videoSourcetruoc = new VideoCaptureDevice();
        public static VideoCaptureDevice videoSourcesau = new VideoCaptureDevice();
       
        void videoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            pictureBoxTruoc1.Image = (Bitmap)eventArgs.Frame.Clone();
            pictureBoxSau1.Image = (Bitmap)eventArgs.Frame.Clone();
        }

        public Image byteArrayToImage(byte[] byteArrayIn)
        {
            Image returnImage = null;
            using (MemoryStream ms = new MemoryStream(byteArrayIn))
            {
                returnImage = Image.FromStream(ms);
            }
            return returnImage;
        }
        private bool checkMaThe(string Mathe)
        {
            string check = cn.LoadLable("Select count(*) from THE where sothe=N'" + Mathe + "'");
            if (check == "0")
            { return false; }
            else
            { return true; }
        }
        string ID = "";
        private void button1_Click(object sender, EventArgs e)
        {
            if (checkMaThe(txtsothe.Text.ToUpper()))
            {
                dt.Clear();
               
                
                dt = dll.CheckXeRa(txtsothe.Text.ToUpper());
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        txtloaixe.Text = dr["loaixe"].ToString();
                        txtgia.Text = dr["giatien"].ToString();
                        txtbienso.Text = dr["biensoxe"].ToString();
                        try
                        {
                            txtgiovao.Value = (DateTime)dr["NgayGioVao"];
                        }
                        catch
                        { }
                        pictureBoxTruoc.Image = byteArrayToImage((byte[])dr["AnhPhiaTruoc"]);
                        pictureBoxSau.Image = byteArrayToImage((byte[])dr["AnhPhiaSau"]);
                        ID = dr["ID"].ToString();
                    }
                }
                else
                { MessageBox.Show("Số thẻ không tồn tại hoặc thẻ chưa được sử dụng.", "Cảnh báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Information); }
            }
            else
            {
                MessageBox.Show("Số thẻ không tồn tại.", "Cảnh báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

            }

        }

        private void btltiepnha_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(ID))
            { MessageBox.Show("Chưa nhập số thẻ hoặc số thẻ không đúng.", "Cảnh báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Information); }
            else
            {
                dll.XeRa(int.Parse(ID));
                MessageBox.Show("Thành công", "Kiểm tra xe ra", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                txtloaixe.Text = "";
                txtgia.Text = "";
                txtbienso.Text = "";
                txtsothe.Text = "";
                pictureBoxTruoc.Image = null;
                pictureBoxSau.Image = null;
                ID = string.Empty;
            }
        }
        private void frm_XeRa_Load(object sender, EventArgs e)
        {

            
           // cn.LoadCombobox(cbloaixe, "Select * from LOAIXE", "loaixe", "maloai");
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
        private void frm_XeRa_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBoxTruoc_Click(object sender, EventArgs e)
        {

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

        private void frm_XeRa_Load_1(object sender, EventArgs e)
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

                pictureBoxTruoc1.Image = null;
                pictureBoxTruoc1.Invalidate();
                pictureBoxSau1.Image = null;
                pictureBoxSau1.Invalidate();
            }
            else
            {
                videoSourcetruoc = new VideoCaptureDevice(videoDevices[cbtruoc.SelectedIndex].MonikerString);
                videoSourcetruoc.NewFrame += videoSource_NewFrame;
                videoSourcetruoc.Start();
            }
        }
    }
}
