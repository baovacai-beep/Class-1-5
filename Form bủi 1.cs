using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Buổi_1_Bảo
{
    public partial class txtHoGiaBao : Form
    {
        public txtHoGiaBao()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Console.OutputEncoding = Encoding.Unicode;
            txtHoTen.Text = "Vui lòng nhập họ tên";
            btntdd.Text = "Thêm";
            lblistHoGiaBao.Text = "";
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
         
          
        }

        private void btntdd_MouseClick(object sender, MouseEventArgs e)
        {
            string hoTen = txtHoTen.Text.Trim();
            Console.OutputEncoding = Encoding.Unicode;
            if (lblistHoGiaBao.Items.Contains(hoTen))
            {
                MessageBox.Show("Tên này đã có trong danh sách rồi!", "Lỗi trùng tên");
            }
            else
                lblistHoGiaBao.Items.Add(txtHoTen.Text);
        }
        private void txtHoGiaBao_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            DialogResult r;
            r = MessageBox.Show("Bạn có thực sự muốn thoát không?", "Xác nhận thoát",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question,
                                MessageBoxDefaultButton.Button1);

            if (r == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
