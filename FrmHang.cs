using System;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using BUS_QLBanHang;
using DTO_QLBanHang;
using System.IO;

namespace DuAnMau
{
    public partial class FrmHang : Form
    {
        BUS_SanPham busSanPham = new BUS_SanPham();
        private bool isAdding = false; // Biến kiểm tra trạng thái thêm/sửa
        public FrmHang()
        {
            InitializeComponent();
        }
        private void FrmHang_Load(object sender, EventArgs e)
        {
            LoadData();
            dgvhang.CellClick += dgvhang_CellClick;
        }

        private void LoadData()
        {
            dgvhang.DataSource = busSanPham.GetSanPham();
            ResetForm();
        }
        private void ResetForm()
        {
            txtMahang.Text = "";
            txtTenhang.Text = "";
            txtSoluong.Text = "";
            txtDongianhap.Text = "";
            txtDongiaban.Text = "";
            txthinh.Text = "";
            txtGhichu.Text = "";
            pbHinh.Image = null;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = false;
            txtMahang.ReadOnly = true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu đầu vào
            if (!Regex.IsMatch(txtTenhang.Text, @"^[\p{L} ]+$"))
            {
                MessageBox.Show("Tên hàng không được chứa số hoặc ký tự đặc biệt!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Regex.IsMatch(txtSoluong.Text, @"^\d+$"))
            {
                MessageBox.Show("Số lượng phải là số nguyên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Regex.IsMatch(txtDongianhap.Text, @"^\d+(\.\d{1,2})?$") || !Regex.IsMatch(txtDongiaban.Text, @"^\d+(\.\d{1,2})?$"))
            {
                MessageBox.Show("Đơn giá phải là số hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tạo đối tượng DTO_SanPham
            DTO_SanPham sp = new DTO_SanPham(
                txtTenhang.Text,
                int.Parse(txtSoluong.Text),
                float.Parse(txtDongianhap.Text),
                float.Parse(txtDongiaban.Text),
                txthinh.Text,
                txtGhichu.Text,
                "NV001" // Mã nhân viên
            );

            // Thêm vào CSDL
            if (busSanPham.InsertSanPham(sp))
            {
                MessageBox.Show("Thêm sản phẩm thành công!");
                LoadData();  // Tải lại danh sách sản phẩm
                ResetForm(); // Xóa dữ liệu nhập sau khi thêm
            }
            else
            {
                MessageBox.Show("Thêm sản phẩm thất bại!");
            }
        }



        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem đã chọn sản phẩm chưa
            if (string.IsNullOrEmpty(txtMahang.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra dữ liệu đầu vào
            if (!Regex.IsMatch(txtTenhang.Text, @"^[\p{L} ]+$"))
            {
                MessageBox.Show("Tên hàng không được chứa số hoặc ký tự đặc biệt!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Regex.IsMatch(txtSoluong.Text, @"^\d+$"))
            {
                MessageBox.Show("Số lượng phải là số nguyên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Regex.IsMatch(txtDongianhap.Text, @"^\d+(\.\d{1,2})?$") || !Regex.IsMatch(txtDongiaban.Text, @"^\d+(\.\d{1,2})?$"))
            {
                MessageBox.Show("Đơn giá phải là số hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tạo đối tượng DTO_SanPham để cập nhật
            DTO_SanPham sp = new DTO_SanPham(
                txtTenhang.Text,
                int.Parse(txtSoluong.Text),
                float.Parse(txtDongianhap.Text),
                float.Parse(txtDongiaban.Text),
                txthinh.Text,
                txtGhichu.Text,
                "NV001" // Mã nhân viên
            )
            {
                MaHang = int.Parse(txtMahang.Text) // Lấy mã sản phẩm cần cập nhật
            };

            // Gọi BUS cập nhật dữ liệu
            if (busSanPham.UpdateSanPham(sp))
            {
                MessageBox.Show("Cập nhật sản phẩm thành công!");
                LoadData();  // Tải lại danh sách sản phẩm
            }
            else
            {
                MessageBox.Show("Cập nhật sản phẩm thất bại!");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMahang.Text == "")
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maHang = int.Parse(txtMahang.Text);
            if (busSanPham.DeleteSanPham(maHang))
            {
                MessageBox.Show("Xóa sản phẩm thành công!");
                LoadData();
            }
            else
            {
                MessageBox.Show("Xóa sản phẩm thất bại!");
            }
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            string tenHang = txtTimkiem.Text.Trim();
            if (tenHang == "")
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dt = busSanPham.SearchSanPham(tenHang);
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                dgvhang.DataSource = dt;
            }
        }

        private void btnMo_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Ảnh (*.jpg;*.png;*.jpeg)|*.jpg;*.png;*.jpeg";
                openFileDialog.Title = "Chọn ảnh sản phẩm";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;  // Đường dẫn gốc của ảnh
                    string fileName = Path.GetFileName(filePath); // Tên ảnh
                    string saveDir = Path.Combine(Application.StartupPath, "Resources");
                    string savePath = Path.Combine(saveDir, fileName);

                    try
                    {
                        // Kiểm tra nếu thư mục Resources chưa tồn tại thì tạo mới
                        if (!Directory.Exists(saveDir))
                        {
                            Directory.CreateDirectory(saveDir);
                        }

                        // Mở ảnh từ tệp gốc
                        using (Image originalImage = Image.FromFile(filePath))
                        {
                            int newWidth = 119;
                            int newHeight = 142;

                            // Tạo ảnh mới với kích thước cố định
                            using (Bitmap resizedImage = new Bitmap(newWidth, newHeight))
                            {
                                using (Graphics g = Graphics.FromImage(resizedImage))
                                {
                                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                                    g.DrawImage(originalImage, 0, 0, newWidth, newHeight);
                                }

                                // Lưu ảnh mới với đường dẫn savePath
                                resizedImage.Save(savePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                            }
                        }

                        // Giải phóng ảnh trước khi load ảnh mới vào PictureBox
                        if (pbHinh.Image != null)
                        {
                            pbHinh.Image.Dispose();
                        }

                        // Hiển thị ảnh mới
                        pbHinh.Image = Image.FromFile(savePath);
                        txthinh.Text = fileName;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi lưu ảnh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        private void dgvhang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvhang.Rows[e.RowIndex];

                txtMahang.Text = row.Cells["MaHang"].Value.ToString();
                txtTenhang.Text = row.Cells["TenHang"].Value.ToString();
                txtSoluong.Text = row.Cells["SoLuong"].Value.ToString();
                txtDongianhap.Text = row.Cells["DonGiaNhap"].Value.ToString();
                txtDongiaban.Text = row.Cells["DonGiaBan"].Value.ToString();
                txthinh.Text = row.Cells["HinhAnh"].Value.ToString();
                txtGhichu.Text = row.Cells["GhiChu"].Value.ToString();

                // Hiển thị ảnh từ thư mục Resources
                string imagePath = Path.Combine(Application.StartupPath, "Resources", txthinh.Text);
                pbHinh.Image = File.Exists(imagePath) ? Image.FromFile(imagePath) : null;

                // Bật nút "Lưu" và "Xóa", tắt nút "Thêm"
                btnLuu.Enabled = true;
                btnXoa.Enabled = true;
                btnThem.Enabled = false;
            }
        }

        private void btnBoqua_Click(object sender, EventArgs e)
        {
           ResetForm();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e) // Tải lại
        {
            LoadData();
        }
    }
}
