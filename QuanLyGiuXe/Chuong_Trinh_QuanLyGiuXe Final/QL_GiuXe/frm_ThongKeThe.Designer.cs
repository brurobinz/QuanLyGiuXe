namespace QL_GiuXe
{
    partial class frm_ThongKeThe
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
            this.cbtinhtrang = new System.Windows.Forms.ComboBox();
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
            this.panel1.Controls.Add(this.cbtinhtrang);
            this.panel1.Controls.Add(this.optr);
            this.panel1.Controls.Add(this.optc);
            this.panel1.Controls.Add(this.Button1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.ForeColor = System.Drawing.Color.Blue;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(949, 98);
            this.panel1.TabIndex = 22;
            // 
            // cbtinhtrang
            // 
            this.cbtinhtrang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbtinhtrang.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cbtinhtrang.FormattingEnabled = true;
            this.cbtinhtrang.Items.AddRange(new object[] {
            "Thẻ bị mất",
            "Đang sử dụng",
            "Hỏng",
            "Đang chờ cấp"});
            this.cbtinhtrang.Location = new System.Drawing.Point(489, 35);
            this.cbtinhtrang.Name = "cbtinhtrang";
            this.cbtinhtrang.Size = new System.Drawing.Size(275, 27);
            this.cbtinhtrang.TabIndex = 111;
            // 
            // optr
            // 
            this.optr.AutoSize = true;
            this.optr.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optr.ForeColor = System.Drawing.Color.Blue;
            this.optr.Location = new System.Drawing.Point(391, 35);
            this.optr.Name = "optr";
            this.optr.Size = new System.Drawing.Size(87, 23);
            this.optr.TabIndex = 61;
            this.optr.TabStop = true;
            this.optr.Text = "Tình trạng";
            this.optr.UseVisualStyleBackColor = true;
            // 
            // optc
            // 
            this.optc.AutoSize = true;
            this.optc.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optc.ForeColor = System.Drawing.Color.Blue;
            this.optc.Location = new System.Drawing.Point(391, 12);
            this.optc.Name = "optc";
            this.optc.Size = new System.Drawing.Size(65, 23);
            this.optc.TabIndex = 61;
            this.optc.TabStop = true;
            this.optc.Text = "Tất cả";
            this.optc.UseVisualStyleBackColor = true;
            // 
            // Button1
            // 
            this.Button1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button1.ForeColor = System.Drawing.Color.Blue;
            this.Button1.Image = global::QL_GiuXe.Properties.Resources.print;
            this.Button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Button1.Location = new System.Drawing.Point(770, 12);
            this.Button1.Name = "Button1";
            this.Button1.Size = new System.Drawing.Size(146, 50);
            this.Button1.TabIndex = 5;
            this.Button1.Text = "In danh sách";
            this.Button1.UseVisualStyleBackColor = true;
            this.Button1.Click += new System.EventHandler(this.Button1_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.reportViewer1);
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(5, 1);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(949, 488);
            this.panel2.TabIndex = 27;
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer1.Location = new System.Drawing.Point(0, 98);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(949, 390);
            this.reportViewer1.TabIndex = 23;
            // 
            // frm_ThongKeThe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(959, 491);
            this.Controls.Add(this.panel2);
            this.Name = "frm_ThongKeThe";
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
        private System.Windows.Forms.ComboBox cbtinhtrang;
    }
}