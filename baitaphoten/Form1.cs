using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace baitaphoten
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            // Thường không cần xử lý click vào label
        }

        // Sự kiện khi thay đổi text trong ô Họ Tên (nếu cần xử lý realtime)
        private void txthoten_TextChanged(object sender, EventArgs e)
        {
            // Có thể để trống hoặc dùng để bật/tắt nút bấm
        }

        private void txtten_TextChanged(object sender, EventArgs e)
        {
            // Có thể để trống
        }

        // Nút Tách Họ (Lấy Họ và Tên đệm)
        private void btnho_Click(object sender, EventArgs e)
        {
            string hoTen = txthoten.Text.Trim(); // Lấy chuỗi và xóa khoảng trắng thừa đầu cuối

            // Tìm vị trí khoảng trắng cuối cùng
            int lastSpaceIndex = hoTen.LastIndexOf(' ');

            if (lastSpaceIndex != -1)
            {
                // Cắt từ đầu đến khoảng trắng cuối cùng
                // Ví dụ: "Nguyễn Văn A" -> lastSpaceIndex nằm sau chữ Văn
                // Substring(0, index) sẽ lấy "Nguyễn Văn"
                // Lưu ý: Bạn cần chắc chắn trên form có TextBox tên là txtho
                txthoten.Text = hoTen.Substring(0, lastSpaceIndex);
            }
            else
            {
                // Trường hợp chỉ có 1 từ (Ví dụ nhập mỗi "Tùng") thì không có họ
                txthoten.Text = "";
            }
        }

        // Nút Tách Tên
        private void btnten_Click(object sender, EventArgs e)
        {
            string hoTen = txthoten.Text.Trim();
            int lastSpaceIndex = hoTen.LastIndexOf(' ');

            if (lastSpaceIndex != -1)
            {
                // Cắt từ sau khoảng trắng cuối cùng đến hết chuỗi
                // Ví dụ: "Nguyễn Văn A" -> Lấy từ vị trí lastSpaceIndex + 1 sẽ được "A"
                txtten.Text = hoTen.Substring(lastSpaceIndex + 1);
            }
            else
            {
                // Trường hợp chỉ có 1 từ thì đó chính là tên
                txtten.Text = hoTen;
            }
        }

        // Nút Họ Tên (Thường dùng để Gộp lại hoặc Hiển thị đầy đủ sau khi chỉnh sửa Ho/Ten)
        private void btnhoten_Click(object sender, EventArgs e)
        {
            // Cách 1: Gộp từ ô Họ và ô Tên vào ô Họ Tên
            // txthoten.Text = txtho.Text.Trim() + " " + txtten.Text.Trim();

            // Cách 2: (Phổ biến hơn trong bài tập này) Xử lý cả Họ và Tên cùng lúc khi click nút này
            btnho_Click(sender, e);  // Gọi hàm tách họ
            btnten_Click(sender, e); // Gọi hàm tách tên
        }

        // Nút Kết Thúc
        private void btnketthuc_Click(object sender, EventArgs e)
        {
            // Hiển thị hộp thoại xác nhận trước khi thoát
            DialogResult hoi = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (hoi == DialogResult.Yes)
            {
                this.Close(); // Đóng Form hiện tại
                // Hoặc dùng Application.Exit(); để tắt toàn bộ ứng dụng
            }
        }
    }
}