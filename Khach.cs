using BUS_QLBanHang;
using DTO_QLBanHang;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DuAnMau
{
    public partial class Khach : Form
    {
        BUS_Khach busKhach = new BUS_Khach();

        public Khach()
        {
            InitializeComponent();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            string tenKhach = txtTenkhach.Text.Trim();
            string dienThoai = txtDienthoai.Text.Trim();
            string diaChi = txtDiachi.Text.Trim();

            // Kiểm tra tên khách hàng (chỉ cho phép chữ cái và khoảng trắng)
            if (!Regex.IsMatch(tenKhach, @"^[\p{L} ]+$"))
            {
                MessageBox.Show("Tên khách hàng không được chứa số hoặc ký tự đặc biệt!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra số điện thoại (phải có đúng 10 chữ số)
            if (!Regex.IsMatch(dienThoai, @"^\d{10}$"))
            {
                MessageBox.Show("Số điện thoại phải có đúng 10 chữ số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DTO_Khach khach = new DTO_Khach(dienThoai, tenKhach, diaChi, rbNam.Checked ? "Nam" : "Nữ", "NV001");

            if (busKhach.InsertKhach(khach))
            {
                MessageBox.Show("Thêm khách hàng thành công!");
                dgvkhach.DataSource = busKhach.GetKhach();
            }
            else
            {
                MessageBox.Show("Thêm khách hàng thất bại!");
            }
        }
        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            string dienThoai = txttimKiem.Text;
            dgvkhach.DataSource = busKhach.SearchKhach(dienThoai);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string dienThoai = txtDienthoai.Text;
            if (busKhach.DeleteKhach(dienThoai))
            {
                MessageBox.Show("Xóa khách hàng thành công!");
                dgvkhach.DataSource = busKhach.GetKhach();
            }
            else
            {
                MessageBox.Show("Xóa khách hàng thất bại!");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string tenKhach = txtTenkhach.Text.Trim();
            string dienThoai = txtDienthoai.Text.Trim();
            string diaChi = txtDiachi.Text.Trim();

            if (!Regex.IsMatch(tenKhach, @"^[\p{L} ]+$"))
            {
                MessageBox.Show("Tên khách hàng không được chứa số hoặc ký tự đặc biệt!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Regex.IsMatch(dienThoai, @"^\d{10}$"))
            {
                MessageBox.Show("Số điện thoại phải có đúng 10 chữ số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DTO_Khach khach = new DTO_Khach(dienThoai, tenKhach, diaChi, rbNam.Checked ? "Nam" : "Nữ", "NV001");

            if (busKhach.UpdateKhach(khach))
            {
                MessageBox.Show("Cập nhật khách hàng thành công!");
                dgvkhach.DataSource = busKhach.GetKhach();
            }
            else
            {
                MessageBox.Show("Cập nhật khách hàng thất bại!");
            }
        }
        private void Khach_Load(object sender, EventArgs e)
        {
            dgvkhach.DataSource = busKhach.GetKhach();
            dgvkhach.CellClick += dgvkhach_CellClick;
        }

        private void dgvkhach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Đảm bảo không click vào tiêu đề cột
            {
                dgvkhach.ClearSelection(); // Xóa chọn trước đó
                dgvkhach.Rows[e.RowIndex].Selected = true; // Chọn toàn bộ dòng mới

                // Hiển thị dữ liệu của dòng được chọn lên các TextBox
                txtDienthoai.Text = dgvkhach.Rows[e.RowIndex].Cells["DienThoai"].Value.ToString();
                txtTenkhach.Text = dgvkhach.Rows[e.RowIndex].Cells["TenKhach"].Value.ToString();
                txtDiachi.Text = dgvkhach.Rows[e.RowIndex].Cells["DiaChi"].Value.ToString();

                string phai = dgvkhach.Rows[e.RowIndex].Cells["Phai"].Value.ToString();
                rbNam.Checked = phai == "Nam";
                rbNu.Checked = phai != "Nam";
            }
        }

        private void btnBoqua_Click(object sender, EventArgs e)
        {
           
        }
    }
}