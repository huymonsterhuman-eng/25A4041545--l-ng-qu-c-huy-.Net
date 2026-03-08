using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Bài2C4
{
  

    public partial class frmdayso : Form
    {
        Random rd = new Random();
        List<int> danhsach = new List<int>();
        public frmdayso()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            
            if (int.Parse(txtnhap.Text) > 0)
            {
                string chuoihienthi = " ";
                danhsach.Clear();
                for (int i = 0; i < int.Parse(txtnhap.Text); i++)
                {
                    int songaunhien = rd.Next(1, 101);
                    danhsach.Add(songaunhien);
                    chuoihienthi += songaunhien + " ";
                }
                lbldayso.Text = "Day so: " + chuoihienthi;

            }
            else
            {
                MessageBox.Show("Vui lòng nhập số nguyên dương!");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            txtnhap.Text = "";
            lbldayso.Text = "";
            lbltongdayso.Text = "";
            lblsapxep.Text = "";
        }

        private void frmdayso_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtnhap_TextChanged(object sender, EventArgs e)
        {

        }

        private void btntinhtong_Click(object sender, EventArgs e)
        {
            int sum = 0;
            if (lbldayso.Text != "") 
            {
                foreach(int i in danhsach)
                {
                    sum += i;
                }
                lbltongdayso.Text = "Tong day so: " + sum + "";
            }
            else
            {
                MessageBox.Show("Vui long nhap day so truoc!");
            }
        }

        private void btnsapxep_Click(object sender, EventArgs e)
        {
            if (lbldayso.Text!= "")
            {
               danhsach.Sort();
                string chuoihienthi = " ";
                foreach (int i in danhsach)
                {
                    chuoihienthi += i + " ";
                }
                lblsapxep.Text = "Day so: " + chuoihienthi;
            }
            else
            {
                MessageBox.Show("Vui long nhap day so truoc!");
            }
        }
    }
}
