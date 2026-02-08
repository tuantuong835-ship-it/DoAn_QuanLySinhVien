using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QuanLySinhVien
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)

        {// 1. Dán địa chỉ em đã copy ở bảng Properties vào giữa dấu ngoặc kép ""
            string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuanLySinhVien;Integrated Security=True;";




            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                // Lệnh tìm tên sinh viên khớp với chữ em gõ trong ô textBox1
                string sql = "SELECT COUNT(*) FROM SinhVien WHERE HoTen = @ten";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ten", textBox1.Text);

                int result = (int)cmd.ExecuteScalar();

                if (result > 0)
                {
                    MessageBox.Show("Dang nhap thanh cong! Chao ban " + textBox1.Text);
                    // 1. Khai báo để máy biết mình muốn mở FormMain
                    FormMain f = new FormMain();

                    // 2. Lệnh để FormMain hiện ra rạng rỡ
                    f.Show();

                    // 3. Lệnh để ẩn cái màn hình đăng nhập hiện tại đi cho đỡ vướng
                    this.Hide();

                    textBox1.Clear(); // Xóa nội dung ô Tên
                    textBox2.Clear(); // Xóa nội dung ô Mật khẩu
                    textBox1.Focus(); // Đưa con trỏ về ô Tên
                }

                else
                {
                    MessageBox.Show("Ten sinh vien nay khong co trong danh sach!");
                }
            }


        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
    }

