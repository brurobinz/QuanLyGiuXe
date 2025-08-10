namespace QL_GiuXe
{
    partial class frm_ThongKeChamCong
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.txttoingay = new System.Windows.Forms.DateTimePicker();
            this.txttungay = new System.Windows.Forms.DateTimePicker();
            this.Label2 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.cbnhanvien = new System.Windows.Forms.ComboBox();
            this.optr = new System.Windows.Forms.RadioButton();
            this.optc = new System.Windows.Forms.RadioButton();
            this.Button1 = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.txttoingay);
            this.panel1.Controls.Add(this.txttungay);
            this.panel1.Controls.Add(this.Label2);
            this.panel1.Controls.Add(this.Label1);
            this.panel1.Controls.Add(this.cbnhanvien);
            this.panel1.Controls.Add(this.optr);
            this.panel1.Controls.Add(this.optc);
            this.panel1.Controls.Add(this.Button1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1058, 133);
            this.panel1.TabIndex = 22;
            // 
            // txttoingay
            // 
            this.txttoingay.CustomFormat = "dd/MM/yyyy HH:mm";
            this.txttoingay.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttoingay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.txttoingay.Location = new System.Drawing.Point(662, 24);
            this.txttoingay.Name = "txttoingay";
            this.txttoingay.Size = new System.Drawing.Size(169, 26);
            this.txttoingay.TabIndex = 114;
            // 
            // txttungay
            // 
            this.txttungay.CustomFormat = "dd/MM/yyyy HH:mm";
            this.txttungay.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttungay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.txttungay.Location = new System.Drawing.Point(415, 24);
            this.txttungay.Name = "txttungay";
            this.txttungay.Size = new System.Drawing.Size(159, 26);
            this.txttungay.TabIndex = 115;
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.ForeColor = System.Drawing.Color.Blue;
            this.Label2.Location = new System.Drawing.Point(580, 24);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(61, 19);
            this.Label2.TabIndex = 113;
            this.Label2.Text = "Tới ngày";
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.Color.Blue;
            this.Label1.Location = new System.Drawing.Point(350, 24);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(59, 19);
            this.Label1.TabIndex = 112;
            this.Label1.Text = "Từ ngày";
            // 
            // cbnhanvien
            // 
            this.cbnhanvien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbnhanvien.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cbnhanvien.FormattingEnabled = true;
            this.cbnhanvien.Location = new System.Drawing.Point(448, 55);
            this.cbnhanvien.Name = "cbnhanvien";
            this.cbnhanvien.Size = new System.Drawing.Size(383, 27);
            this.cbnhanvien.TabIndex = 111;
            // 
            // optr
            // 
            this.optr.AutoSize = true;
            this.optr.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optr.ForeColor = System.Drawing.Color.Blue;
            this.optr.Location = new System.Drawing.Point(354, 56);
            this.optr.Name = "optr";
            this.optr.Size = new System.Drawing.Size(88, 23);
            this.optr.TabIndex = 61;
            this.optr.TabStop = true;
            this.optr.Text = "Nhân viên";
            this.optr.UseVisualStyleBackColor = true;
            // 
            // optc
            // 
            this.optc.AutoSize = true;
            this.optc.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optc.ForeColor = System.Drawing.Color.Blue;
            this.optc.Location = new System.Drawing.Point(354, 85);
            this.optc.Name = "optc";
            this.optc.Size = new System.Drawing.Size(125, 23);
            this.optc.TabIndex = 61;
            this.optc.TabStop = true;
            this.optc.Text = "Tất cả nhân viên";
            this.optc.UseVisualStyleBackColor = true;
            // 
            // Button1
            // 
            this.Button1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Button1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button1.ForeColor = System.Drawing.Color.Blue;
            this.Button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Button1.Location = new System.Drawing.Point(872, 33);
            this.Button1.Name = "Button1";
            this.Button1.Size = new System.Drawing.Size(139, 45);
            this.Button1.TabIndex = 5;
            this.Button1.Text = "In danh sách";
            this.Button1.UseVisualStyleBackColor = false;
            this.Button1.Click += new System.EventHandler(this.Button1_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.reportViewer1);
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(5, 1);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1058, 488);
            this.panel2.TabIndex = 27;
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer1.Location = new System.Drawing.Point(0, 133);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(1058, 355);
            this.reportViewer1.TabIndex = 23;
            // 
            // frm_ThongKeChamCong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1068, 491);
            this.Controls.Add(this.panel2);
            this.Name = "frm_ThongKeChamCong";
            this.Text = "Thống kê thẻ";
            this.Load += new System.EventHandler(this.frm_ThongKeThe_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        internal System.Windows.Forms.Button Button1;
        private System.Windows.Forms.Panel panel2;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.RadioButton optr;
        private System.Windows.Forms.RadioButton optc;
        private System.Windows.Forms.ComboBox cbnhanvien;
        internal System.Windows.Forms.DateTimePicker txttoingay;
        internal System.Windows.Forms.DateTimePicker txttungay;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.Label Label1;
    }
}