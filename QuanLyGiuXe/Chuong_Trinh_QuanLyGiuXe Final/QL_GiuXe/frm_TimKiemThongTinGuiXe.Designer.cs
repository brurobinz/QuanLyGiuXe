namespace QL_GiuXe
{
    partial class frm_TimKiemThongTinGuiXe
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.msds = new DevComponents.DotNetBar.Controls.DataGridViewX();
            this.NgayGioVao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgayGioRa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sothe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loaixe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.giatien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hoten = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.biensoxe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TinhTrang = new DevComponents.DotNetBar.Controls.DataGridViewCheckBoxXColumn();
            this.op2 = new System.Windows.Forms.RadioButton();
            this.op1 = new System.Windows.Forms.RadioButton();
            this.txttt = new System.Windows.Forms.TextBox();
            this.Panel1 = new System.Windows.Forms.Panel();
            this.cmdxem = new System.Windows.Forms.Button();
            this.Label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.msds)).BeginInit();
            this.Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // msds
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.NullValue = null;
            this.msds.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.msds.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Blue;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Blue;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.msds.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.msds.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.msds.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.NgayGioVao,
            this.NgayGioRa,
            this.sothe,
            this.loaixe,
            this.giatien,
            this.hoten,
            this.biensoxe,
            this.TinhTrang});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Blue;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Blue;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.msds.DefaultCellStyle = dataGridViewCellStyle4;
            this.msds.Dock = System.Windows.Forms.DockStyle.Fill;
            this.msds.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(170)))), ((int)(((byte)(170)))));
            this.msds.Location = new System.Drawing.Point(5, 103);
            this.msds.Name = "msds";
            this.msds.ReadOnly = true;
            this.msds.Size = new System.Drawing.Size(1062, 375);
            this.msds.TabIndex = 67;
            // 
            // NgayGioVao
            // 
            this.NgayGioVao.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.NgayGioVao.DataPropertyName = "NgayGioVao";
            this.NgayGioVao.HeaderText = "Giờ vào";
            this.NgayGioVao.Name = "NgayGioVao";
            this.NgayGioVao.ReadOnly = true;
            // 
            // NgayGioRa
            // 
            this.NgayGioRa.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.NgayGioRa.DataPropertyName = "NgayGioRa";
            this.NgayGioRa.HeaderText = "Giờ ra";
            this.NgayGioRa.Name = "NgayGioRa";
            this.NgayGioRa.ReadOnly = true;
            // 
            // sothe
            // 
            this.sothe.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.sothe.DataPropertyName = "sothe";
            this.sothe.HeaderText = "Số thẻ";
            this.sothe.Name = "sothe";
            this.sothe.ReadOnly = true;
            // 
            // loaixe
            // 
            this.loaixe.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.loaixe.DataPropertyName = "loaixe";
            this.loaixe.HeaderText = "Loại xe";
            this.loaixe.Name = "loaixe";
            this.loaixe.ReadOnly = true;
            // 
            // giatien
            // 
            this.giatien.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.giatien.DataPropertyName = "giatien";
            this.giatien.HeaderText = "Giá";
            this.giatien.Name = "giatien";
            this.giatien.ReadOnly = true;
            // 
            // hoten
            // 
            this.hoten.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.hoten.DataPropertyName = "hoten";
            this.hoten.HeaderText = "Nhân viên nhận";
            this.hoten.Name = "hoten";
            this.hoten.ReadOnly = true;
            // 
            // biensoxe
            // 
            this.biensoxe.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.biensoxe.DataPropertyName = "biensoxe";
            this.biensoxe.HeaderText = "Biển số xe";
            this.biensoxe.Name = "biensoxe";
            this.biensoxe.ReadOnly = true;
            // 
            // TinhTrang
            // 
            this.TinhTrang.Checked = true;
            this.TinhTrang.CheckState = System.Windows.Forms.CheckState.Indeterminate;
            this.TinhTrang.CheckValue = null;
            this.TinhTrang.DataPropertyName = "TinhTrang";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.TinhTrang.DefaultCellStyle = dataGridViewCellStyle3;
            this.TinhTrang.HeaderText = "Đã ra";
            this.TinhTrang.Name = "TinhTrang";
            this.TinhTrang.ReadOnly = true;
            // 
            // op2
            // 
            this.op2.AutoSize = true;
            this.op2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.op2.ForeColor = System.Drawing.Color.Blue;
            this.op2.Location = new System.Drawing.Point(497, 56);
            this.op2.Name = "op2";
            this.op2.Size = new System.Drawing.Size(174, 23);
            this.op2.TabIndex = 6;
            this.op2.TabStop = true;
            this.op2.Text = "Tìm Kiếm Theo Biển Số";
            this.op2.UseVisualStyleBackColor = true;
            // 
            // op1
            // 
            this.op1.AutoSize = true;
            this.op1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.op1.ForeColor = System.Drawing.Color.Blue;
            this.op1.Location = new System.Drawing.Point(690, 56);
            this.op1.Name = "op1";
            this.op1.Size = new System.Drawing.Size(170, 23);
            this.op1.TabIndex = 5;
            this.op1.TabStop = true;
            this.op1.Text = "Tìm Kiếm Theo Số Thẻ";
            this.op1.UseVisualStyleBackColor = true;
            // 
            // txttt
            // 
            this.txttt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttt.ForeColor = System.Drawing.Color.Blue;
            this.txttt.Location = new System.Drawing.Point(497, 24);
            this.txttt.Name = "txttt";
            this.txttt.Size = new System.Drawing.Size(363, 26);
            this.txttt.TabIndex = 4;
            // 
            // Panel1
            // 
            this.Panel1.Controls.Add(this.cmdxem);
            this.Panel1.Controls.Add(this.op2);
            this.Panel1.Controls.Add(this.op1);
            this.Panel1.Controls.Add(this.txttt);
            this.Panel1.Controls.Add(this.Label3);
            this.Panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.Panel1.Location = new System.Drawing.Point(5, 1);
            this.Panel1.Name = "Panel1";
            this.Panel1.Size = new System.Drawing.Size(1062, 102);
            this.Panel1.TabIndex = 66;
            // 
            // cmdxem
            // 
            this.cmdxem.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.cmdxem.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdxem.ForeColor = System.Drawing.Color.Blue;
            this.cmdxem.Image = global::QL_GiuXe.Properties.Resources.Search;
            this.cmdxem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmdxem.Location = new System.Drawing.Point(896, 24);
            this.cmdxem.Name = "cmdxem";
            this.cmdxem.Size = new System.Drawing.Size(154, 43);
            this.cmdxem.TabIndex = 7;
            this.cmdxem.Text = "Xem Thông Tin";
            this.cmdxem.UseVisualStyleBackColor = false;
            this.cmdxem.Click += new System.EventHandler(this.cmdxem_Click);
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.ForeColor = System.Drawing.Color.Blue;
            this.Label3.Location = new System.Drawing.Point(348, 27);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(133, 19);
            this.Label3.TabIndex = 3;
            this.Label3.Text = "Thông Tin Tìm Kiếm";
            // 
            // frm_TimKiemThongTinGuiXe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1072, 480);
            this.Controls.Add(this.msds);
            this.Controls.Add(this.Panel1);
            this.Name = "frm_TimKiemThongTinGuiXe";
            this.Text = "Tìm kiếm thông tin xe ra vào";
            this.Load += new System.EventHandler(this.frm_TimKiemThongTinGuiXe_Load);
            ((System.ComponentModel.ISupportInitialize)(this.msds)).EndInit();
            this.Panel1.ResumeLayout(false);
            this.Panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.Button cmdxem;
        private DevComponents.DotNetBar.Controls.DataGridViewX msds;
        internal System.Windows.Forms.RadioButton op2;
        internal System.Windows.Forms.RadioButton op1;
        internal System.Windows.Forms.TextBox txttt;
        internal System.Windows.Forms.Panel Panel1;
        internal System.Windows.Forms.Label Label3;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayGioVao;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayGioRa;
        private System.Windows.Forms.DataGridViewTextBoxColumn sothe;
        private System.Windows.Forms.DataGridViewTextBoxColumn loaixe;
        private System.Windows.Forms.DataGridViewTextBoxColumn giatien;
        private System.Windows.Forms.DataGridViewTextBoxColumn hoten;
        private System.Windows.Forms.DataGridViewTextBoxColumn biensoxe;
        private DevComponents.DotNetBar.Controls.DataGridViewCheckBoxXColumn TinhTrang;
    }
}