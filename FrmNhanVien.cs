using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO_QLBanHang;
using BUS_QLBanHang;
using System.Net.Mail;
using System.Net;
using System.Security.Cryptography;

namespace DuAnMau
{
    public partial class FrmNhanVien : Form
    {
        BUS_NhanVien busNhanVien = new BUS_QLBanHang.BUS_NhanVien();
        public FrmNhanVien()
        {
            InitializeComponent();
        }

        private void FrmNhanVien_Load(object sender, EventArgs e)
        {
            ResetValues();
            LoadGridview_NhanVien();
        }
        private void ResetValues()
        {
            txttimKiem.Text = "Nhập tên nhân viên";
            txtemail.Text = null;
            txtTennv.Text = null;
            txtDiachi.Text = null;
            txtemail.Enabled = false;
            txtTennv.Enabled = false;
            txtDiachi.Enabled = false;
            rbNhanvien.Enabled = false;
            rbQuantri.Enabled = false;
            rbHoatDong.Enabled = false;
            rbNgung.Enabled = false;
            btnThem.Enabled = true;
            btnLuu.Enabled = false;
            btnDong.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }
        private void LoadGridview_NhanVien()
        {
            dgvNhanvien.DataSource = busNhanVien.getNhanVien();
            dgvNhanvien.Columns[0].HeaderText = "Email";
            dgvNhanvien.Columns[1].HeaderText = "Tên Nhân Viên";
            dgvNhanvien.Columns[2].HeaderText = "Địa chỉ";
            dgvNhanvien.Columns[3].HeaderText = "Vai Trò";
            dgvNhanvien.Columns[4].HeaderText = "Tình Trạng";
        }
        private void btnBoqua_Click(object sender, EventArgs e)
        {
            ResetValues();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtemail.Text = null;
            txtTennv.Text = null;
            txtDiachi.Text = null;
            txtTennv.Enabled = true;
            txtemail.Enabled = true;
            txtDiachi.Enabled = true;
            rbNhanvien.Enabled = true;
            rbQuantri.Enabled = true;
            rbNgung.Enabled = true;
            rbHoatDong.Enabled = true;
            btnLuu.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            rbNhanvien.Checked = false;
            rbNgung.Checked = false;
            rbQuantri.Checked = false;
            rbHoatDong.Checked = false;
            txtemail.Focus();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public string encryption(string password)
        {
            MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
            byte[] encrypt;
            UTF8Encoding encode = new UTF8Encoding();
            //encrypt the given password string into Encrypted data  
            encrypt = md5.ComputeHash(encode.GetBytes(password));
            StringBuilder encryptdata = new StringBuilder();
            //Create a new string by using the encrypted data  
            for (int i = 0; i < encrypt.Length; i++)
            {
                encryptdata.Append(encrypt[i].ToString());
            }
            return encryptdata.ToString();
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            string email;
            int role = 0;//vai tro nhan vien
            if (rbQuantri.Checked)
                role = 1;//quản trị
            int tinhtrang = 0;//ngừng hoạt động
            if (rbHoatDong.Checked)
                tinhtrang = 1;// hoạt đọng
            if (txtemail.Text.Trim().Length == 0)// kiem tra phai nhap email
            {
                MessageBox.Show("Bạn phải nhập email", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtemail.Focus();
                return;
            }
            else if (!IsValid(txtemail.Text.Trim()))
            {
                MessageBox.Show("Bạn phải nhập đúng định dang email", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtemail.Focus();
                return;
            }
            if (txtTennv.Text.Trim().Length == 0)// kiem tra phai nhap data
            {
                MessageBox.Show("Bạn phải nhập tên nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTennv.Focus();
                return;
            }
            else if (txtDiachi.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập địa chỉ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDiachi.Focus();
                return;
            }
            if (rbQuantri.Checked == false && rbNhanvien.Checked == false)// kiem tra phai check tình trạng
            {
                MessageBox.Show("Bạn phải chon vai trò nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTennv.Focus();
                return;
            }
            if (rbHoatDong.Checked == false && rbNgung.Checked == false)// kiem tra phai check tình trạng
            {
                MessageBox.Show("Bạn phải chon tình trạng nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTennv.Focus();
                return;
            }
            else
            {
                
                 string mk = encryption("abc@123");
                // Tạo DTo
                DTO_NhanVien nv = new DTO_NhanVien(txtemail.Text, txtTennv.Text, txtDiachi.Text, role, tinhtrang, mk); // Vì ID tự tăng nên để ID số gì cũng dc
                if (busNhanVien.insertNhanVien(nv))
                {
                    MessageBox.Show("Thêm thành công");
                    ResetValues();
                    LoadGridview_NhanVien(); // refresh datagridview
                    email = txtemail.Text;
                    SendMail(nv.EmailNV);
                }
                else
                {
                    MessageBox.Show("Thêm ko thành công");
                }
            }
        }
        public bool IsValid(string emailaddress)// check rule email
        {
            try
            {
                MailAddress m = new MailAddress(emailaddress);

                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }
        public void SendMail(string email)
        {
            try
            {

                // Gửi email.
                // Tạo một đối tượng SmtpClient mới để gửi email.

                SmtpClient client = new SmtpClient("smtp.gmail.com", 587);   //smtp.gmail.com // For Gmail
                                                                             //smtp.live.com // Windows live / Hotmail
                                                                             //smtp.mail.yahoo.com // Yahoo
                                                                             //smtp.aim.com // AIM
                                                                             //my.inbox.com // Inbox

                //Xác thực.
                //Đây là nơi tài khoản email hợp lệ được sử dụng. Bạn cần có một tài khoản email hợp lệ (cùng với mật khẩu) để cung cấp cho chương trình của chúng ta một nơi gửi email.


                NetworkCredential cred = new NetworkCredential("work.anhkhoa2607@gmail.com", "kzop xsnd dkdu mpns");

                //Để gửi email, trước tiên chúng ta phải tạo một đối tượng mailMessage (một email) để gửi.
                MailMessage Msg = new MailMessage();

                // Địa chỉ email người gửi.
                Msg.From = new MailAddress("work.anhkhoa2607@gmail.com");// Phải trùng với thông tin xác thực ở trên hoặc thông tin đăng nhập của bạn (*******@gmail.com)


                // Địa chỉ email người nhận.
                Msg.To.Add(email);

                // Gán chủ đề cho email.
                Msg.Subject = "Chao mừng thanh vien mới";

                // Tạo nội dung (body) của email.
                Msg.Body = "Chào anh/chị. Mật khẩu truy cập phần mềm là abc@123, anh/chi vui lòng đăng nhập vào phần mềm và đổi mật khẩu ";

                // Cung cấp thông tin đăng nhập tài khoản cho máy khách (client).
                client.Credentials = cred;

                // Kích hoạt SSL (Secure Sockets Layer, mã hóa), yêu cầu bắt buộc của hầu hết các nhà cung cấp email để gửi thư.
                client.EnableSsl = true;
                // Gửi email.
                client.Send(Msg);
                // Xác nhận sau khi bấm nút gửi
                MessageBox.Show("Your Mail is sended");
            }
            catch (Exception ex)
            {
                // Nếu email không được gửi, thông báo lỗi sẽ hiển thị.
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtTennv.Text.Trim().Length == 0)// kiem tra phai nhap data
            {
                MessageBox.Show("Bạn phải nhập tên nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTennv.Focus();
                return;
            }
            else if (txtDiachi.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập địa chỉ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDiachi.Focus();
                return;
            }
            else
            {
                int role = 0;//vai tro nhan vien
                if (rbQuantri.Checked)
                    role = 1;//quản trị
                int tinhtrang = 0;//ngừng hoạt động
                if (rbHoatDong.Checked)
                    tinhtrang = 1;// hoạt đọng
                // Tạo DTo
                DTO_NhanVien nv = new DTO_NhanVien(txtemail.Text, txtTennv.Text, txtDiachi.Text, role, tinhtrang); // Vì ID tự tăng nên để ID số gì cũng dc
                if (MessageBox.Show("Bạn có chắc muốn chỉnh sửa", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    == DialogResult.Yes)
                {
                    //do something if YES
                    if (busNhanVien.UpdateNhanVien(nv))
                    {
                        MessageBox.Show("Sửa thành công");
                        ResetValues();
                        LoadGridview_NhanVien(); // refresh datagridview
                    }
                    else
                    {
                        MessageBox.Show("Sửa ko thành công");
                    }
                }
                else
                {
                    ResetValues();
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string email = txtemail.Text;
            if (MessageBox.Show("Bạn có chắc muốn xóa dữ liệu", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                //do something if YES
                if (busNhanVien.DeleteNnhanVien(email))
                {
                    MessageBox.Show("Xóa dữ liệu thành công");
                    ResetValues();
                    LoadGridview_NhanVien(); // refresh datagridview
                }
                else
                {
                    MessageBox.Show("Xóa không thành công");
                }
            }
            else
            {
                //do something if NO
                ResetValues();
            }
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            string tenNV = txttimKiem.Text.Trim();
            if (!string.IsNullOrEmpty(tenNV) && tenNV != "Nhập tên nhân viên")
            {
                dgvNhanvien.DataSource = busNhanVien.SearchNhanVien(tenNV);
            }
            else
            {
                MessageBox.Show("Vui lòng nhập tên nhân viên để tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dgvNhanvien_Click(object sender, EventArgs e)
        {
            if (dgvNhanvien.Rows.Count > 1)
            {
                btnLuu.Enabled = false;
                txtTennv.Enabled = true;
                txtDiachi.Enabled = true;
                rbQuantri.Enabled = true;
                rbNhanvien.Enabled = true;
                rbHoatDong.Enabled = true;
                rbNgung.Enabled = true;
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
                //show data from selected row to controls
                txtemail.Text = dgvNhanvien.CurrentRow.Cells["email"].Value.ToString();
                txtTennv.Text = dgvNhanvien.CurrentRow.Cells["TenNv"].Value.ToString();
                txtDiachi.Text = dgvNhanvien.CurrentRow.Cells["diaChi"].Value.ToString();
                //if (int.Parse(dgvNhanvien.CurrentRow.Cells["vaiTro"].Value.ToString()) == 1)
                //    rbQuantri.Checked = true;
                //else
                //    rbNhanvien.Checked = true;
                //if (int.Parse(dgvNhanvien.CurrentRow.Cells["tinhTrang"].Value.ToString()) == 1)
                //    rbHoatDong.Checked = true;
                //else
                //    rbNgung.Checked = true;
                // Kiểm tra và lấy giá trị cột "vaiTro"
                var cellVaiTro = dgvNhanvien.CurrentRow.Cells["vaiTro"].Value;
                if (cellVaiTro != null && int.TryParse(cellVaiTro.ToString(), out int vaiTro))
                {
                    rbQuantri.Checked = (vaiTro == 1);
                    rbNhanvien.Checked = (vaiTro != 1);
                }

                // Kiểm tra và lấy giá trị cột "tinhTrang"
                var cellTinhTrang = dgvNhanvien.CurrentRow.Cells["tinhTrang"].Value;
                if (cellTinhTrang != null && int.TryParse(cellTinhTrang.ToString(), out int tinhTrang))
                {
                    rbHoatDong.Checked = (tinhTrang == 1);
                    rbNgung.Checked = (tinhTrang != 1);
                }

            }
            else
            {
                MessageBox.Show("Bảng không tồn tại dữ liệu", "Thông báo", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
    }
}
