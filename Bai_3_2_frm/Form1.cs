using System;
using System.Drawing;
using System.Windows.Forms;

namespace Bai_3_2_frm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private Color mauThemBanDau;
        private Color mauSuaBanDau;
        private Color mauXoaBanDau;
        private void Form1_Load(object sender, EventArgs e)
        {
            mauThemBanDau = btnThem.BackColor;
            mauSuaBanDau = btnSua.BackColor;
            mauXoaBanDau = btnXoa.BackColor;

            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;

            // Chỉ thêm cột ở đây nếu bạn chưa tạo cột trong Designer.
            if (listView1.Columns.Count == 0)
            {
                listView1.Columns.Add("First Name", 120);
                listView1.Columns.Add("Last Name", 120);
                listView1.Columns.Add("Phone", 120);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (firstName == "" || lastName == "" || phone == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ First Name, Last Name và Phone.");
                return;
            }

            ListViewItem item = new ListViewItem(firstName);
            item.SubItems.Add(lastName);
            item.SubItems.Add(phone);
            listView1.Items.Add(item);

            XoaNoiDung();
            HienThongBao(btnThem, "Đã thêm thành công.", Color.LightGreen);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa.");
                return;
            }

            ListViewItem item = listView1.SelectedItems[0];

            item.Text = txtFirstName.Text.Trim();
            item.SubItems[1].Text = txtLastName.Text.Trim();
            item.SubItems[2].Text = txtPhone.Text.Trim();

            XoaNoiDung();
            HienThongBao(btnSua, "Đã sửa thành công.", Color.Orange);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa.");
                return;
            }

            ListViewItem item = listView1.SelectedItems[0];
            listView1.Items.Remove(item);

            XoaNoiDung();
            HienThongBao(btnXoa, "Đã xóa thành công.", Color.LightCoral);
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
                return;

            ListViewItem item = listView1.SelectedItems[0];

            txtFirstName.Text = item.Text;
            txtLastName.Text = item.SubItems[1].Text;
            txtPhone.Text = item.SubItems[2].Text;
        }

        private void XoaNoiDung()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPhone.Clear();
            txtFirstName.Focus();
        }
        private void HienThongBao(Button button, string message, Color color)
        {
            // Đưa các nút về màu ban đầu
            btnThem.BackColor = mauThemBanDau;
            btnSua.BackColor = mauSuaBanDau;
            btnXoa.BackColor = mauXoaBanDau;

            // Tô màu nút vừa được bấm
            button.BackColor = color;
            button.FlatStyle = FlatStyle.Flat;

            MessageBox.Show(message, "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void txt_FirstName_TextChanged(object sender, EventArgs e) { }
        private void txtLastName_TextChanged(object sender, EventArgs e) { }
        private void txtPhone_TextChanged(object sender, EventArgs e) { }
    }
}