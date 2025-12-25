using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;

namespace btvn6
{
    public partial class frmStudent : Form
    {
        // SỬA: Dùng tên class do Wizard sinh ra (thường là SchoolDBEntities)
        SchoolDBEntities1 db = new SchoolDBEntities1();
        BindingSource bs = new BindingSource();

        public frmStudent()
        {
            InitializeComponent();
        }



        private void frmStudent_Load(object sender, EventArgs e)
        {
            // 1. Tải dữ liệu
            db.Students.Load();

            // 2. Gán vào BindingSource
            bs.DataSource = db.Students.Local.ToBindingList();
            dgvStudents.DataSource = bs;

            // Ẩn cột ID
            if (dgvStudents.Columns["StudentId"] != null)
                dgvStudents.Columns["StudentId"].Visible = false;

            // 3. Binding Textbox (GIỮ NGUYÊN)
            // Lưu ý: Đảm bảo các TextBox bên giao diện đã đặt tên đúng (txtFullName, txtAge...)
            txtFullName.DataBindings.Add("Text", bs, "FullName", true, DataSourceUpdateMode.OnPropertyChanged);
            txtAge.DataBindings.Add("Text", bs, "Age", true, DataSourceUpdateMode.OnPropertyChanged);
            cmbMajor.DataBindings.Add("Text", bs, "Major", true, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var std = new Students(); // Class Student đã được Wizard tự tạo
            std.FullName = txtFullName.Text;

            int age;
            int.TryParse(txtAge.Text, out age);
            std.Age = age;

            std.Major = cmbMajor.Text;

            db.Students.Add(std);
            db.SaveChanges(); // Lưu vào SQL

            MessageBox.Show("Thêm thành công!");
            bs.MoveLast();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (bs.Current != null && MessageBox.Show("Xóa nhé?", "Cảnh báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                db.Students.Remove((Students)bs.Current);
                db.SaveChanges();
                bs.RemoveCurrent();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (bs.Current != null)
            {
                bs.EndEdit();
                db.SaveChanges(); // Tự động cập nhật dòng đang chọn xuống SQL
                MessageBox.Show("Đã sửa xong!");
            }
        }
        // ĐIỀU HƯỚNG (Giữ nguyên)
        private void btnPrevious_Click(object sender, EventArgs e) => bs.MovePrevious();
        private void btnNext_Click(object sender, EventArgs e) => bs.MoveNext();
    }
}
