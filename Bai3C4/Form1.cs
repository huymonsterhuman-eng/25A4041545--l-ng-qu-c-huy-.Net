using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai3C4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtdtb_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép nhập số, dấu chấm thập phân và phím xóa(backspace)
    if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // Chỉ cho phép một dấu chấm thập phân
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void btnnhap_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = txtmasinhvien.Text;
                string hoten = txttensinhvien.Text;
                DateTime ns = dtpngaysinh.Value;
                string chuyennganh = cbochuyennganh.Text;
                double dtb = double.Parse(txtdtb.Text);

                if(string.IsNullOrEmpty(chuyennganh))
                {
                    MessageBox.Show("Vui lòng chọn chuyên ngành!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                SinhVienChuyenNganh sv = new SinhVienChuyenNganh(ma, hoten, ns, chuyennganh, dtb);
                lblketqua.Text = sv.getInfor();
            }

            catch (FormatException)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ và chính xác thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            txtmasinhvien.Text = "";
            txttensinhvien.Text = "";
            dtpngaysinh.Value = DateTime.Now;
            cbochuyennganh.SelectedIndex = -1;
            txtdtb.Text = "";
        }
    }
}
