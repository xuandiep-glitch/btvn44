using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace btbuoi4._1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        public void NhanTenDangNhap(string tenDangNhap)
        {
            // Gán lời chào vào label1
            name.Text = "Chào mừng: " + tenDangNhap;

            // Nếu bạn muốn hiện cả vào cái ô txtf2 thì dùng dòng dưới (nếu không thì bỏ qua)
            // txtf2.Text = tenDangNhap; 
        }
        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}


