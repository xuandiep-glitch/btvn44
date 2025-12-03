using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace btbuoi4._1
{
    public partial class btnlogin : Form
    {
        public btnlogin()
        {
            InitializeComponent();
        }
        public delegate void DelTruyenData(string text);
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra dữ liệu (textBox1 là User, textBox2 là Pass)
            if (string.IsNullOrEmpty(txtU.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo");
                return;
            }

            if (string.IsNullOrEmpty(txtP.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo");
                return;
            }

            // 2. Xử lý Delegate truyền sang FormMain
            // Lưu ý: Bạn phải đảm bảo đã tạo FormMain và hàm NhanTenDangNhap như bài trước
            Form2 frmMain = new Form2();

            // Khởi tạo delegate trỏ tới hàm NhanTenDangNhap bên FormMain
            DelTruyenData del = new DelTruyenData(frmMain.NhanTenDangNhap);

            // Thực thi delegate (gửi text từ textBox1 sang)
            del(this.txtU.Text);

            // 3. Ẩn form đăng nhập và hiện form chính
            frmMain.Show();
            this.Hide();
        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
