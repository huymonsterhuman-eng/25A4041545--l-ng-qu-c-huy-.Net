using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Frmtinhtong : Form
    {
        public Frmtinhtong()
        {
            InitializeComponent();
        }

        private void Frmtinhtong_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            float tong = float.Parse(txtsonguyena.Text) + float.Parse(txtsonguyenb.Text);
            lblketqua.Text = txtsonguyena.Text + " + " + txtsonguyenb.Text + " = " + tong;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            float hieu = float.Parse(txtsonguyena.Text) - float.Parse(txtsonguyenb.Text);
            lblketqua.Text = txtsonguyena.Text + " - " + txtsonguyenb.Text + " = " + hieu;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            lblketqua.Text = "";
            txtsonguyena.Text = "";
            txtsonguyenb.Text = "";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
