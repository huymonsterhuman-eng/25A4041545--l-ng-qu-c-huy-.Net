namespace Bai3C4
{
    partial class Form1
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
            this.lblmasinhvien = new System.Windows.Forms.Label();
            this.lbltensinhvien = new System.Windows.Forms.Label();
            this.lbldate = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtmasinhvien = new System.Windows.Forms.TextBox();
            this.txttensinhvien = new System.Windows.Forms.TextBox();
            this.txtdtb = new System.Windows.Forms.TextBox();
            this.btnnhap = new System.Windows.Forms.Button();
            this.lblketqua = new System.Windows.Forms.Label();
            this.cbochuyennganh = new System.Windows.Forms.ComboBox();
            this.dtpngaysinh = new System.Windows.Forms.DateTimePicker();
            this.btnreset = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblmasinhvien
            // 
            this.lblmasinhvien.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmasinhvien.Location = new System.Drawing.Point(151, 74);
            this.lblmasinhvien.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblmasinhvien.Name = "lblmasinhvien";
            this.lblmasinhvien.Size = new System.Drawing.Size(109, 28);
            this.lblmasinhvien.TabIndex = 0;
            this.lblmasinhvien.Text = "Mã sinh viên";
            this.lblmasinhvien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbltensinhvien
            // 
            this.lbltensinhvien.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltensinhvien.Location = new System.Drawing.Point(151, 154);
            this.lbltensinhvien.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbltensinhvien.Name = "lbltensinhvien";
            this.lbltensinhvien.Size = new System.Drawing.Size(109, 28);
            this.lbltensinhvien.TabIndex = 1;
            this.lbltensinhvien.Text = "Tên sinh viên";
            this.lbltensinhvien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbltensinhvien.Click += new System.EventHandler(this.label2_Click);
            // 
            // lbldate
            // 
            this.lbldate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldate.Location = new System.Drawing.Point(151, 234);
            this.lbldate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbldate.Name = "lbldate";
            this.lbldate.Size = new System.Drawing.Size(109, 28);
            this.lbldate.TabIndex = 2;
            this.lbldate.Text = "Ngày sinh";
            this.lbldate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(151, 314);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(109, 28);
            this.label4.TabIndex = 3;
            this.label4.Text = "Chuyên ngành";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(151, 394);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(109, 28);
            this.label5.TabIndex = 4;
            this.label5.Text = "Điểm trung bình";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(151, 500);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(109, 28);
            this.label6.TabIndex = 5;
            this.label6.Text = "Kết quả";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtmasinhvien
            // 
            this.txtmasinhvien.Location = new System.Drawing.Point(282, 77);
            this.txtmasinhvien.Name = "txtmasinhvien";
            this.txtmasinhvien.Size = new System.Drawing.Size(238, 22);
            this.txtmasinhvien.TabIndex = 6;
            this.txtmasinhvien.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txttensinhvien
            // 
            this.txttensinhvien.Location = new System.Drawing.Point(282, 157);
            this.txttensinhvien.Name = "txttensinhvien";
            this.txttensinhvien.Size = new System.Drawing.Size(238, 22);
            this.txttensinhvien.TabIndex = 7;
            // 
            // txtdtb
            // 
            this.txtdtb.Location = new System.Drawing.Point(282, 397);
            this.txtdtb.Name = "txtdtb";
            this.txtdtb.Size = new System.Drawing.Size(238, 22);
            this.txtdtb.TabIndex = 10;
            this.txtdtb.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtdtb_KeyPress);
            // 
            // btnnhap
            // 
            this.btnnhap.Location = new System.Drawing.Point(286, 459);
            this.btnnhap.Name = "btnnhap";
            this.btnnhap.Size = new System.Drawing.Size(92, 32);
            this.btnnhap.TabIndex = 11;
            this.btnnhap.Text = "Nhập";
            this.btnnhap.UseVisualStyleBackColor = true;
            this.btnnhap.Click += new System.EventHandler(this.btnnhap_Click);
            // 
            // lblketqua
            // 
            this.lblketqua.Location = new System.Drawing.Point(620, 78);
            this.lblketqua.Name = "lblketqua";
            this.lblketqua.Size = new System.Drawing.Size(430, 449);
            this.lblketqua.TabIndex = 12;
            // 
            // cbochuyennganh
            // 
            this.cbochuyennganh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbochuyennganh.FormattingEnabled = true;
            this.cbochuyennganh.Items.AddRange(new object[] {
            "CNTT",
            "HTTTQL",
            "Ngân hàng",
            "Tài chính"});
            this.cbochuyennganh.Location = new System.Drawing.Point(282, 314);
            this.cbochuyennganh.Name = "cbochuyennganh";
            this.cbochuyennganh.Size = new System.Drawing.Size(238, 24);
            this.cbochuyennganh.TabIndex = 13;
            // 
            // dtpngaysinh
            // 
            this.dtpngaysinh.Location = new System.Drawing.Point(282, 235);
            this.dtpngaysinh.Name = "dtpngaysinh";
            this.dtpngaysinh.Size = new System.Drawing.Size(238, 22);
            this.dtpngaysinh.TabIndex = 14;
            // 
            // btnreset
            // 
            this.btnreset.Location = new System.Drawing.Point(420, 459);
            this.btnreset.Name = "btnreset";
            this.btnreset.Size = new System.Drawing.Size(92, 32);
            this.btnreset.TabIndex = 15;
            this.btnreset.Text = "Reset";
            this.btnreset.UseVisualStyleBackColor = true;
            this.btnreset.Click += new System.EventHandler(this.btnreset_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.btnreset);
            this.Controls.Add(this.dtpngaysinh);
            this.Controls.Add(this.cbochuyennganh);
            this.Controls.Add(this.lblketqua);
            this.Controls.Add(this.btnnhap);
            this.Controls.Add(this.txtdtb);
            this.Controls.Add(this.txttensinhvien);
            this.Controls.Add(this.txtmasinhvien);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lbldate);
            this.Controls.Add(this.lbltensinhvien);
            this.Controls.Add(this.lblmasinhvien);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblmasinhvien;
        private System.Windows.Forms.Label lbltensinhvien;
        private System.Windows.Forms.Label lbldate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtmasinhvien;
        private System.Windows.Forms.TextBox txttensinhvien;
        private System.Windows.Forms.TextBox txtdtb;
        private System.Windows.Forms.Button btnnhap;
        private System.Windows.Forms.Label lblketqua;
        private System.Windows.Forms.ComboBox cbochuyennganh;
        private System.Windows.Forms.DateTimePicker dtpngaysinh;
        private System.Windows.Forms.Button btnreset;
    }
}

