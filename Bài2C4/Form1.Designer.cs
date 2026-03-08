namespace Bài2C4
{
    partial class frmdayso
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
            this.txtnhap = new System.Windows.Forms.TextBox();
            this.lblnhap = new System.Windows.Forms.Label();
            this.lbldayso = new System.Windows.Forms.Label();
            this.lbltongdayso = new System.Windows.Forms.Label();
            this.lblsapxep = new System.Windows.Forms.Label();
            this.btntinhtong = new System.Windows.Forms.Button();
            this.btnsapxep = new System.Windows.Forms.Button();
            this.btnlamlai = new System.Windows.Forms.Button();
            this.btnthoat = new System.Windows.Forms.Button();
            this.btnnhap = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtnhap
            // 
            this.txtnhap.Location = new System.Drawing.Point(261, 87);
            this.txtnhap.Name = "txtnhap";
            this.txtnhap.Size = new System.Drawing.Size(213, 20);
            this.txtnhap.TabIndex = 0;
            this.txtnhap.TextChanged += new System.EventHandler(this.txtnhap_TextChanged);
            // 
            // lblnhap
            // 
            this.lblnhap.AutoSize = true;
            this.lblnhap.Location = new System.Drawing.Point(201, 90);
            this.lblnhap.Name = "lblnhap";
            this.lblnhap.Size = new System.Drawing.Size(54, 13);
            this.lblnhap.TabIndex = 1;
            this.lblnhap.Text = "Nhập n = ";
            // 
            // lbldayso
            // 
            this.lbldayso.Location = new System.Drawing.Point(201, 135);
            this.lbldayso.Name = "lbldayso";
            this.lbldayso.Size = new System.Drawing.Size(273, 21);
            this.lbldayso.TabIndex = 2;
            this.lbldayso.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbldayso.Click += new System.EventHandler(this.label2_Click);
            // 
            // lbltongdayso
            // 
            this.lbltongdayso.Location = new System.Drawing.Point(201, 185);
            this.lbltongdayso.Name = "lbltongdayso";
            this.lbltongdayso.Size = new System.Drawing.Size(273, 21);
            this.lbltongdayso.TabIndex = 3;
            this.lbltongdayso.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblsapxep
            // 
            this.lblsapxep.Location = new System.Drawing.Point(201, 230);
            this.lblsapxep.Name = "lblsapxep";
            this.lblsapxep.Size = new System.Drawing.Size(273, 21);
            this.lblsapxep.TabIndex = 4;
            this.lblsapxep.Click += new System.EventHandler(this.label4_Click);
            // 
            // btntinhtong
            // 
            this.btntinhtong.Location = new System.Drawing.Point(177, 307);
            this.btntinhtong.Name = "btntinhtong";
            this.btntinhtong.Size = new System.Drawing.Size(100, 35);
            this.btntinhtong.TabIndex = 5;
            this.btntinhtong.Text = "Tính Tổng";
            this.btntinhtong.UseVisualStyleBackColor = true;
            this.btntinhtong.Click += new System.EventHandler(this.btntinhtong_Click);
            // 
            // btnsapxep
            // 
            this.btnsapxep.Location = new System.Drawing.Point(321, 307);
            this.btnsapxep.Name = "btnsapxep";
            this.btnsapxep.Size = new System.Drawing.Size(100, 35);
            this.btnsapxep.TabIndex = 6;
            this.btnsapxep.Text = "Sắp xếp";
            this.btnsapxep.UseVisualStyleBackColor = true;
            this.btnsapxep.Click += new System.EventHandler(this.btnsapxep_Click);
            // 
            // btnlamlai
            // 
            this.btnlamlai.Location = new System.Drawing.Point(465, 307);
            this.btnlamlai.Name = "btnlamlai";
            this.btnlamlai.Size = new System.Drawing.Size(100, 35);
            this.btnlamlai.TabIndex = 7;
            this.btnlamlai.Text = "Làm lại";
            this.btnlamlai.UseVisualStyleBackColor = true;
            this.btnlamlai.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnthoat
            // 
            this.btnthoat.Location = new System.Drawing.Point(609, 307);
            this.btnthoat.Name = "btnthoat";
            this.btnthoat.Size = new System.Drawing.Size(100, 35);
            this.btnthoat.TabIndex = 8;
            this.btnthoat.Text = "Thoát";
            this.btnthoat.UseVisualStyleBackColor = true;
            this.btnthoat.Click += new System.EventHandler(this.btnthoat_Click);
            // 
            // btnnhap
            // 
            this.btnnhap.Location = new System.Drawing.Point(33, 307);
            this.btnnhap.Name = "btnnhap";
            this.btnnhap.Size = new System.Drawing.Size(100, 35);
            this.btnnhap.TabIndex = 9;
            this.btnnhap.Text = "Nhập";
            this.btnnhap.UseVisualStyleBackColor = true;
            this.btnnhap.Click += new System.EventHandler(this.button5_Click);
            // 
            // frmdayso
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnnhap);
            this.Controls.Add(this.btnthoat);
            this.Controls.Add(this.btnlamlai);
            this.Controls.Add(this.btnsapxep);
            this.Controls.Add(this.btntinhtong);
            this.Controls.Add(this.lblsapxep);
            this.Controls.Add(this.lbltongdayso);
            this.Controls.Add(this.lbldayso);
            this.Controls.Add(this.lblnhap);
            this.Controls.Add(this.txtnhap);
            this.Name = "frmdayso";
            this.Text = "Day so";
            this.Load += new System.EventHandler(this.frmdayso_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtnhap;
        private System.Windows.Forms.Label lblnhap;
        private System.Windows.Forms.Label lbldayso;
        private System.Windows.Forms.Label lbltongdayso;
        private System.Windows.Forms.Label lblsapxep;
        private System.Windows.Forms.Button btntinhtong;
        private System.Windows.Forms.Button btnsapxep;
        private System.Windows.Forms.Button btnlamlai;
        private System.Windows.Forms.Button btnthoat;
        private System.Windows.Forms.Button btnnhap;
    }
}

