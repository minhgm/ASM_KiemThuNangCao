using System;
using System.Data;
using System.Windows.Forms;
using BUS_QLBanHang;
using System.IO;

namespace GUI_QLBanHang
{
    public partial class FrmThongKe : Form
    {
        BUS_SanPham busSanPham = new BUS_SanPham();

        public FrmThongKe()
        {
            InitializeComponent();
        }
        private void FrmThongKe_Load(object sender, EventArgs e)
        {
            LoadDataNhapKho();
            LoadDataTonKho();
            LoadGridview_ThongKeNhapKho();
            LoadGridview_ThongKeTonKho();
        }

        private void LoadDataNhapKho()
        {
            DataTable dt = busSanPham.ThongKeHang();
            dgvnhapkho.DataSource = dt;
        }

        private void LoadDataTonKho()
        {
            DataTable dt = busSanPham.ThongKeTonKho();
            dgvtk.DataSource = dt;
        }

        private void LoadGridview_ThongKeNhapKho()
        {
            dgvnhapkho.AutoResizeColumns();
            dgvnhapkho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvnhapkho.DataSource = busSanPham.ThongKeHang();

            if (dgvnhapkho.Columns.Count >= 3) // Kiểm tra số lượng cột trước khi đặt HeaderText
            {
                dgvnhapkho.Columns[0].HeaderText = "Mã nhân viên";
                dgvnhapkho.Columns[1].HeaderText = "Tên nhân viên";
                dgvnhapkho.Columns[2].HeaderText = "Số lượng sản phẩm nhập";
                dgvnhapkho.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvnhapkho.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void LoadGridview_ThongKeTonKho()
        {
            dgvtk.AutoResizeColumns();
            dgvtk.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvtk.DataSource = busSanPham.ThongKeTonKho();

            if (dgvtk.Columns.Count >= 2) // Kiểm tra số lượng cột trước khi đặt HeaderText
            {
                dgvtk.Columns[0].HeaderText = "Tên sản phẩm";
                dgvtk.Columns[1].HeaderText = "Số lượng tồn";
                dgvtk.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvtk.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

    }
}
