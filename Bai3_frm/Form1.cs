using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai3_frm
{
    public partial class frm1 : Form
    {
        public frm1()
        {
            InitializeComponent();

            btnHo.Click += btnHo_Click;
            btnTen.Click += btnTen_Click;
            btnHoTen.Click += btnHoTen_Click;
            btnKetThuc.Click += btnKetThuc_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
        }

        // Button Ho
        private void btnHo_Click(object sender, EventArgs e)
        {
            lblHoTen.Text = txtHo.Text;
        }

        private void btnHo_Click_1(object sender, EventArgs e)
        {
            btnHo_Click(sender, e);
        }

        // Button Ten
        private void btnTen_Click(object sender, EventArgs e)
        {
            lblHoTen.Text = txtTen.Text;
        }

        // Button Ho Ten
        private void btnHoTen_Click(object sender, EventArgs e)
        {
            lblHoTen.Text = txtHo.Text + " " + txtTen.Text;
        }

        // Double Click Label
        private void lblHoTen_DoubleClick(object sender, EventArgs e)
        {
            lblHoTen.Text = "";
        }

        // Button Ket Thuc
        private void btnKetThuc_Click(object sender, EventArgs e)
        {
            DialogResult traloi = MessageBox.Show(
                "Bạn có muốn thoát chương trình không?",
                "Thông báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (traloi == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}