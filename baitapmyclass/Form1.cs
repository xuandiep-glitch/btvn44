using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace baitapmyclass
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void TXTHOTEN_TextChanged(object sender, EventArgs e)
        {
            // Có thể để trống
        }

        private void DATE_ValueChanged(object sender, EventArgs e)
        {
            // Có thể để trống
        }

        // Xử lý logic Giới tính: Nếu chọn Nam thì bỏ chọn Nữ
        private void checkBoxNAM_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxNAM.Checked)
            {
                checkBoxNU.Checked = false;
            }
        }

        // Xử lý logic Giới tính: Nếu chọn Nữ thì bỏ chọn Nam
        private void checkBoxNU_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxNU.Checked)
            {
                checkBoxNAM.Checked = false;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Đặt ngày mặc định là ngày hiện tại (tùy chọn)
            DATE.Value = DateTime.Now;
        }

        // Các Checkbox sở thích (TT, PA, DL)
        private void checkBoxTT_CheckedChanged(object sender, EventArgs e)
        {
            // Để trống hoặc xử lý nếu cần
        }

        private void checkBoxPA_CheckedChanged(object sender, EventArgs e)
        {
            // Để trống hoặc xử lý nếu cần
        }

        private void checkBoxDL_CheckedChanged(object sender, EventArgs e)
        {
            // Để trống hoặc xử lý nếu cần
        }

        // NÚT XUẤT THÔNG TIN
        private void BTNXUATTT_Click(object sender, EventArgs e)
        {
            // 1. Lấy Họ Tên
            string hoTen = TXTHOTEN.Text.Trim();
            if (string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show("Vui lòng nhập họ tên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TXTHOTEN.Focus();
                return;
            }

            // 2. Lấy Ngày Sinh (định dạng ngày/tháng/năm)
            string ngaySinh = DATE.Value.ToString("dd/MM/yyyy");

            // 3. Lấy Giới Tính
            string gioiTinh = "Chưa xác định";
            if (checkBoxNAM.Checked)
            {
                gioiTinh = "Nam";
            }
            else if (checkBoxNU.Checked)
            {
                gioiTinh = "Nữ";
            }

            // 4. Lấy Sở Thích (Cộng dồn chuỗi)
            string soThich = "";
            if (checkBoxTT.Checked)
            {
                soThich += "Thể thao, ";
            }
            if (checkBoxPA.Checked)
            {
                soThich += "Phim ảnh, ";
            }
            if (checkBoxDL.Checked)
            {
                soThich += "Du lịch, ";
            }

            // Xóa dấu phẩy và khoảng trắng thừa ở cuối chuỗi sở thích (nếu có)
            if (soThich.Length > 0)
            {
                soThich = soThich.Remove(soThich.Length - 2);
            }
            else
            {
                soThich = "Không có";
            }

            // 5. Hiển thị thông báo
            string thongBao = string.Format("Họ tên: {0}\nNgày sinh: {1}\nGiới tính: {2}\nSở thích: {3}",
                                            hoTen, ngaySinh, gioiTinh, soThich);

            MessageBox.Show(thongBao, "Thông tin cá nhân", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}