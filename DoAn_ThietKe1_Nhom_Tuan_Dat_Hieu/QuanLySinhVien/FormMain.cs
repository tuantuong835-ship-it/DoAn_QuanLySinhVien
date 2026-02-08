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
    public partial class FormMain : Form
    {
        string cnStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuanLySinhVien;Integrated Security=True";
        public FormMain()
        {
            InitializeComponent();
        }
        // Nhấp đúp vào khoảng trống trên FormMain để máy tự tạo hàm này
        private void FormMain_Load(object sender, EventArgs e)
        {
            // 1. Chuỗi kết nối đến file Database của em


            using (SqlConnection conn = new SqlConnection(cnStr))
            {
                try
                {
                    conn.Open();
                    // 2. Lấy dữ liệu từ bảng SinhVien
                    string sql = "SELECT * FROM SinhVien";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    // 3. Hiển thị lên cái bảng xám dataGridView1
                    dataGridView1.DataSource = dt;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối: " + ex.Message);
                }
            }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtMaSV.Text = row.Cells[0].Value.ToString(); // Cột Id
                txtHoTen.Text = row.Cells[1].Value.ToString(); // Cột Họ Tên
                txtLop.Text = row.Cells[2].Value.ToString(); // Cột Lớp
            }

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtMaSV_TextChanged(object sender, EventArgs e)
        {
            if (txtMaSV.Text == "" || txtHoTen.Text == "" || txtLop.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cnStr))
                {
                    conn.Open();
                    // Câu lệnh SQL để chèn dữ liệu
                    string sql = "INSERT INTO SinhVien (Id, HoTen, Lop) VALUES (@id, @name, @class)";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    // Lấy dữ liệu từ 3 ô TextBox em đã đặt tên (txtMaSV, txtHoTen, txtLop)
                    cmd.Parameters.AddWithValue("@id", txtMaSV.Text);
                    cmd.Parameters.AddWithValue("@name", txtHoTen.Text);
                    cmd.Parameters.AddWithValue("@class", txtLop.Text);

                    cmd.ExecuteNonQuery(); // Thực hiện lệnh lưu
                    MessageBox.Show("Thêm sinh viên thành công!");

                    // Gọi lại hàm load bảng để cập nhật danh sách mới ngay lập tức
                    FormMain_Load(sender, e);

                    // Xóa chữ trong các ô nhập để chuẩn bị nhập tiếp
                    txtMaSV.Clear(); txtHoTen.Clear(); txtLop.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message);
            }

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Hiện bảng hỏi cho chắc chắn trước khi xóa
            DialogResult dr = MessageBox.Show("Bạn có thực sự muốn xóa sinh viên này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(cnStr))
                    {
                        conn.Open();
                        // Lệnh SQL: Xóa người có Id trùng với ô Ma SV
                        string sql = "DELETE FROM SinhVien WHERE Id = @id";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@id", txtMaSV.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Đã xóa thành công!");

                        // Cập nhật lại danh sách và dọn dẹp ô nhập
                        FormMain_Load(sender, e);
                        txtMaSV.Clear(); txtHoTen.Clear(); txtLop.Clear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cnStr))
                {
                    conn.Open();
                    // Lệnh SQL: Cập nhật Họ Tên và Lớp tại nơi có Id trùng khớp
                    string sql = "UPDATE SinhVien SET HoTen = @name, Lop = @class WHERE Id = @id";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    // Truyền dữ liệu từ các ô TextBox vào câu lệnh
                    cmd.Parameters.AddWithValue("@id", txtMaSV.Text);
                    cmd.Parameters.AddWithValue("@name", txtHoTen.Text);
                    cmd.Parameters.AddWithValue("@class", txtLop.Text);

                    cmd.ExecuteNonQuery(); // Thực thi lệnh cập nhật
                    MessageBox.Show("Cập nhật thông tin thành công!");

                    // Tải lại bảng để thấy thông tin mới
                    FormMain_Load(sender, e);

                    // Dọn dẹp ô nhập
                    txtMaSV.Clear(); txtHoTen.Clear(); txtLop.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message);
            }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

            using (SqlConnection cn = new SqlConnection(cnStr))
            {
                // Lệnh tìm kiếm: Lọc những người có Họ Tên giống với nội dung em đang gõ
                string sql = "SELECT * FROM SinhVien WHERE HoTen LIKE @tk OR MaSV LIKE @tk";
                SqlDataAdapter da = new SqlDataAdapter(sql, cn);

                // Thêm dấu % để tìm kiếm tương đối (gõ chữ 'A' sẽ ra 'An', 'Anh'...)
                da.SelectCommand.Parameters.AddWithValue("@tk", "%" + txtTimKiem.Text + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt; // Bảng tự động cập nhật danh sách đã lọc
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cnStr))
                {
                    conn.Open();
                    // Lệnh SQL dùng từ khóa LIKE để tìm gần đúng theo Họ Tên
                    string sql = "SELECT * FROM SinhVien WHERE HoTen LIKE @name";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    // Thêm dấu % vào hai đầu để máy tìm bất kỳ ai có chứa chữ em đang gõ
                    cmd.Parameters.AddWithValue("@name", "%" + txtTimKiem.Text + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Cập nhật lại kết quả lọc lên bảng xám
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có thực sự muốn thoát chương trình?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                Application.Exit();
            }

        }

        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(cnStr))
            {
                string sql = "INSERT INTO SinhVien(MaSV, HoTen, Lop) VALUES (@masv, @hoten, @lop)";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@masv", txtMaSV.Text);
                cmd.Parameters.AddWithValue("@hoten", txtHoTen.Text);
                cmd.Parameters.AddWithValue("@lop", txtLop.Text);

                cn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Đã thêm sinh viên thành công!");
                LoadData(); // Gọi hàm này để bảng tự cập nhật ngay
            }
        }
        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            // Bước 1: Hỏi xác nhận trước khi xóa (cho chắc chắn)
            DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                using (SqlConnection cn = new SqlConnection(cnStr))
                {
                    // Bước 2: Lệnh xóa dựa trên Mã SV em nhập ở ô txtMaSV
                    string sql = "DELETE FROM SinhVien WHERE MaSV = @masv";
                    SqlCommand cmd = new SqlCommand(sql, cn);
                    cmd.Parameters.AddWithValue("@masv", txtMaSV.Text);

                    cn.Open();
                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Đã xóa thành công!");
                        LoadData(); // Bước 3: Gọi hàm này để bảng tự mất dòng vừa xóa ngay lập tức
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy Mã SV này!");
                    }
                }
            }
        }


        private void btnSua_Click_1(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(cnStr))
            {
                string sql = "UPDATE SinhVien SET HoTen = @hoten, Lop = @lop WHERE MaSV = @masv";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@masv", txtMaSV.Text);
                cmd.Parameters.AddWithValue("@hoten", txtHoTen.Text);
                cmd.Parameters.AddWithValue("@lop", txtLop.Text);

                cn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Đã sửa thành công!");
                LoadData(); // Để bảng hiện tên mới ngay
            }

        }
        void LoadData()
        {
            using (SqlConnection cn = new SqlConnection(cnStr))
            {
                cn.Open();
                string sql = "SELECT * FROM SinhVien";
                SqlDataAdapter da = new SqlDataAdapter(sql, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtMaSV.Text = row.Cells[0].Value.ToString();
                txtHoTen.Text = row.Cells[1].Value.ToString();
                txtLop.Text = row.Cells[2].Value.ToString();
            }
        }

        
            private void btnMoFormDiem_Click(object sender, EventArgs e)
        {
            // Tạo lệnh gọi FormDiem (là cái Form có code LoadData của em)
            FormDiem frm = new FormDiem();

            // Hiện Form Điểm lên
            frm.ShowDialog();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
} // DẤU NGOẶC CUỐI CÙNG KẾT THÚC FILE
