using GUI_QLBanHang;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DuAnMau
{
    public partial class FrmMain : Form
    {
        public static int session = 0;//kiem tra tình trạng login
        public static int profile = 0;// 
        public static string mail;// truyên email từ frmMain cho các form khác thong qua bien static
        Thread th;//using System.Threading;
        FrmDangNhap dn = new FrmDangNhap();
        public FrmMain()
        {
            InitializeComponent();
        }

        //Thiệt lap phan quyên khi load frmMain
        private void Resetvalue()
        {
            if (session == 1)
            {

                thongtinnvToolStripMenuItem.Text = "Chào, " + FrmMain.mail;
                nhanvienToolStripMenuItem.Visible = true;
                danhMụcToolStripMenuItem.Visible = true;
                dangxuatToolStripMenuItem.Enabled = true;
                thốngKếToolStripMenuItem.Visible = true;
                thongkesanphamToolStripMenuItem.Visible = true;
                ProfileToolStripMenuItem.Visible = true;
                dangnhapToolStripMenuItem.Enabled = false;
                if (int.Parse(dn.vaitro) == 0)//nêu la vai tro nhan vien
                {
                    VaiTroNV(); //chuc nang nhan vien bình thường
                }
            }
            else
            {
                nhanvienToolStripMenuItem.Visible = false;
                danhMụcToolStripMenuItem.Visible = false;
                dangxuatToolStripMenuItem.Enabled = false;
                ProfileToolStripMenuItem.Visible = false;
                thongkesanphamToolStripMenuItem.Visible = false;
                thốngKếToolStripMenuItem.Visible = false;
                dangnhapToolStripMenuItem.Enabled = true;
            }
        }
        private void VaiTroNV()
        {
            nhanvienToolStripMenuItem.Visible = false;
            thốngKếToolStripMenuItem.Visible = false;
        }
        private void FrmMain_Load(object sender, EventArgs e)
        {
            Resetvalue();
            if (profile == 1)// nếu vừa câp nhật mật khẩu thì 
                             //phải login lại, mục 'thong tin nhan vien' ẩn
            {
                thongtinnvToolStripMenuItem.Text = null;
                profile = 0; //ẩn mục 'thong tin nhan vien'
            }
        }
        //CheckExistForm để kiểm tra xem 1 Form với tên nào đó đã hiển thị trong Form Cha (frmMain) chưa? => Trả về True (đã hiển thị) hoặc False (nếu chưa hiển thị).
        private bool CheckExistForm(string name)
        {
            bool check = false;
            foreach (Form frm in this.MdiChildren)
            {
                if (frm.Name == name)
                {
                    check = true;
                    break;
                }
            }
            return check;
        }

        //ActiveChildForm dùng để “Kích hoạt”  – hiển thị lên trên cùng các trong số các Form Con nếu nó đã hiện mà không phải tạo thể hiện mới.
        private void ActiveChildForm(string name)
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm.Name == name)
                {
                    frm.Activate();
                    break;
                }
            }
        }
        private void thôngTinNhaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmThongTinNV profilenv = new FrmThongTinNV(FrmMain.mail);// khơi tạo FrmThongTinNV với email nv

            if (!CheckExistForm("FrmThongTinNV"))
            {
                profilenv.MdiParent = this;
                profilenv.FormClosed += new FormClosedEventHandler(FrmThongTinNV_FormClosed);
                profilenv.Show();
            }
            else
                ActiveChildForm("frmThongTinNV");
        }
        private void khachhangToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Nếu chưa mở
            if (!CheckExistForm("Khach"))
            {
                Khach nv = new Khach();
                nv.MdiParent = this;
                nv.Show();
            }
            else//hiển thị focus
                ActiveChildForm("Khach");
        }

        private void sanphamToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!CheckExistForm("frmHang"))
            {
                th = new Thread(OpenNewForm);//chay lại form đang nhap
                th.SetApartmentState(ApartmentState.STA);
                th.Start();
            }
            else
                ActiveChildForm("frmHang");
        }
        private void OpenNewForm()
        {
            Application.Run(new FrmHang());
        }

        private void dangxuatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            thongtinnvToolStripMenuItem.Text = null;
            session = 0;
            Resetvalue();
        }

        private void thongkesanphamToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!CheckExistForm("FrmThongKe"))
            {
                FrmThongKe nv = new FrmThongKe();
                nv.MdiParent = this;
                nv.Show();
            }
            else
                ActiveChildForm("FrmThongKe");
        }

        private void hosonhanvienToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmThongTinNV profilenv = new FrmThongTinNV(FrmMain.mail);// khơi tạo FrmThongTinNV với email nv

            if (!CheckExistForm("FrmThongTinNV"))
            {
                profilenv.MdiParent = this;
                profilenv.FormClosed += new FormClosedEventHandler(FrmThongTinNV_FormClosed);
                profilenv.Show();
            }
            else
                ActiveChildForm("frmThongTinNV");
        }

        void FrmDangNhap_FormClosed(object sender, FormClosedEventArgs e)
        {
            //when child form is closed, this code is executed        
            this.Refresh();
            FrmMain_Load(sender, e);// load form main again
        }


        void FrmThongTinNV_FormClosed(object sender, FormClosedEventArgs e)
        {
            //when child form is closed, this code is executed
            this.Refresh();

            FrmMain_Load(sender, e);// load form main again
        }

        private void dangnhapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!CheckExistForm("FrmDangNhap"))
            {
                dn = new FrmDangNhap(); // Khởi tạo lại đối tượng FrmDangNhap
                dn.MdiParent = this;
                dn.Show();
                dn.FormClosed += new FormClosedEventHandler(FrmDangNhap_FormClosed);
            }
            else
            {
                ActiveChildForm("FrmDangNhap");

            }
        }
        private void nhanvienToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!CheckExistForm("FrmNhanVien"))
            {
                FrmNhanVien nv = new FrmNhanVien();
                nv.MdiParent = this;
                nv.Show();
            }
            else
                ActiveChildForm("FrmNhanVien");
        }

        private void thoatToolStripMenuItem_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát ứng dụng không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void huongdansudungToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                var path = Path.Combine(Directory.GetCurrentDirectory(), "huongdan.pdf");
                System.Diagnostics.Process.Start(path);
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("Không tìm thấy file!");
            }
        }

        private void gioithieuphanmemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                var path = Path.Combine(Directory.GetCurrentDirectory(), "gioithieu.txt");
                System.Diagnostics.Process.Start(path);
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("Không tìm thấy file!");
            }
        }
    }
}
