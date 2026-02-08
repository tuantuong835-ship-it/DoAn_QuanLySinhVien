using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLySinhVien
{
    public partial class FormDiem : Form
    {
        string cnStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuanLySinhVien;Integrated Security=True";

        public FormDiem()
        {
            InitializeComponent();
            LoadDiem();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(cnStr))
            {
                cn.Open();
                // Câu lệnh SQL chèn dữ liệu vào bảng Diem
                string sql = "INSERT INTO Diem (MaSV, MaMH, Diem) VALUES (@masv, @mamh, @diem)";
                SqlCommand cmd = new SqlCommand(sql, cn);

                // Truyền giá trị từ các ô đã đặt tên ở trên vào tham số
                cmd.Parameters.AddWithValue("@masv", cboMaSV.Text);
                cmd.Parameters.AddWithValue("@mamh", cboMaMH.Text);
                cmd.Parameters.AddWithValue("@diem", txtDiem.Text);


                // Thực hiện lệnh lưu
                cmd.ExecuteNonQuery();

                // DÁN DÒNG NÀY VÀO ĐÂY:
                LoadDiem();

                // Sau đó mới hiện thông báo
                MessageBox.Show("Đã lưu điểm thành công!");
            }

        }


        void LoadDiem()
        {
            using (SqlConnection cn = new SqlConnection(cnStr))
            {
                cn.Open();
                // Chỉ dùng lệnh SELECT để lấy dữ liệu hiện lên bảng
                string sql = "SELECT * FROM Diem ORDER BY Diem DESC";
                SqlDataAdapter da = new SqlDataAdapter(sql, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvDiem.DataSource = dt;
            }
        }
        

        private void dgvDiem_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtDiem_TextChanged(object sender, EventArgs e)
        {

        }

        private void cboMaSV_SelectedIndexChanged(object sender, EventArgs e)
        {
            void LoadSV()
            {
                using (SqlConnection cn = new SqlConnection(cnStr))
                {
                    cn.Open();
                    // Lấy Mã SV và Họ Tên từ bảng SinhVien
                    string sql = "SELECT MaSV, HoTen FROM SinhVien";
                    SqlDataAdapter da = new SqlDataAdapter(sql, cn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Đổ dữ liệu vào ComboBox (đúng tên cboMaSV em đã đặt)
                    cboMaSV.DataSource = dt;
                    cboMaSV.DisplayMember = "HoTen"; // Hiện tên cho em dễ chọn
                    cboMaSV.ValueMember = "MaSV";    // Nhưng khi lưu sẽ lấy Mã SV
                }
            }
        }

        private void FormDiem_Load(object sender, EventArgs e)
        {
            LoadSV();   // Đổ danh sách sinh viên vào ô chọn
            LoadData(); // Đổ danh sách điểm vào bảng GridView
        }

        void LoadSV()
        {
            using (SqlConnection cn = new SqlConnection(cnStr))
            {
                string sql = "SELECT MaSV, HoTen FROM SinhVien";
                SqlDataAdapter da = new SqlDataAdapter(sql, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cboMaSV.DataSource = dt;
                cboMaSV.DisplayMember = "HoTen"; // Hiện tên sinh viên
                cboMaSV.ValueMember = "MaSV";    // Lưu mã sinh viên
            }
        }

        private void cboMaMH_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
   
void LoadData()
        {
            using (SqlConnection cn = new SqlConnection(cnStr))
            {
                cn.Open();
                string sql = "SELECT * FROM Diem"; // Lấy dữ liệu từ bảng điểm em đã tạo
                SqlDataAdapter da = new SqlDataAdapter(sql, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                {
                    // ... code SqlConnection ...
                    dgvDiem.AutoGenerateColumns = false; // Tắt chế độ tự tạo cột
                    dgvDiem.DataSource = dt;
                }
                dgvDiem.DataSource = dt; // Hiện dữ liệu lên bảng em đã kéo vào giao diện
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        
            private void btnSua_Click(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(cnStr))
            {
                cn.Open();
                // Lệnh UPDATE dùng để tìm đúng Mã SV và Mã MH để ghi đè điểm mới
                string sql = "UPDATE Diem SET Diem = @diem WHERE MaSV = @masv AND MaMH = @mamh";

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@masv", cboMaSV.Text);
                cmd.Parameters.AddWithValue("@mamh", cboMaMH.Text);
                cmd.Parameters.AddWithValue("@diem", txtDiem.Text);

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("Đã cập nhật (sửa) điểm thành công!");
                    LoadDiem(); // Cập nhật lại bảng ngay lập tức
                    txtDiem.Clear(); // Xóa trắng ô điểm sau khi sửa
                                     // Xóa nhanh nội dung trong ô nhập điểm
                    txtDiem.Clear();

                    // Đưa con trỏ chuột quay lại ô chọn sinh viên để nhập tiếp
                    cboMaSV.Focus();

                }
                else
                {
                    MessageBox.Show("Không tìm thấy dữ liệu để sửa. Vui lòng kiểm tra lại Mã SV và Mã MH!");
                }
            }
        }

        
            private void btnXoa_Click(object sender, EventArgs e)
        {
            // 1. Hỏi xác nhận trước khi xóa cho chắc chắn
            DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa điểm này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (dr == DialogResult.Yes)
            {
                using (SqlConnection cn = new SqlConnection(cnStr))
                {
                    cn.Open();
                    // Lệnh DELETE để xóa dòng dữ liệu
                    string sql = "DELETE FROM Diem WHERE MaSV = @masv AND MaMH = @mamh";

                    SqlCommand cmd = new SqlCommand(sql, cn);
                    cmd.Parameters.AddWithValue("@masv", cboMaSV.Text);
                    cmd.Parameters.AddWithValue("@mamh", cboMaMH.Text);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Đã xóa điểm thành công!");
                        LoadDiem(); // Tải lại bảng để thấy dòng đó biến mất
                        txtDiem.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy dữ liệu để xóa!");
                    }
                }
            }
        }

        
            private void dgvDiem_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Lấy dòng đang chọn
            int i = e.RowIndex;
            if (i >= 0)
            {
                // Đẩy dữ liệu từ bảng lên các ô nhập liệu
                cboMaSV.Text = dgvDiem.Rows[i].Cells[0].Value.ToString();
                cboMaMH.Text = dgvDiem.Rows[i].Cells[1].Value.ToString();
                txtDiem.Text = dgvDiem.Rows[i].Cells[2].Value.ToString();
            }
        }

        private void dgvDiem_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
    }
    
    


