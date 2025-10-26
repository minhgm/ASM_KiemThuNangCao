using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS_QLBanHang;
using DTO_QLBanHang;
using Microsoft.Win32; 
namespace DuAnMau
{
    public partial class FrmDangNhap : Form
    {
        BUS_NhanVien busNhanVien = new BUS_QLBanHang.BUS_NhanVien();
        public string email { set; get; }
        public string matkhau { get; set; }
        public string vaitro { set; get; }//đang nhap thành công, kiem tra vai tro
        public FrmDangNhap()
        {
            InitializeComponent();
        }
        private void btndangnhap_Click(object sender, EventArgs e)
        {
            DTO_NhanVien nv = new DTO_NhanVien();
            nv.EmailNV = txtemail.Text;
            nv.MatKhau = encryption(txtmatkhau.Text); // Mã hóa mật khẩu để so sánh với CSDL

            if (busNhanVien.NhanVienDangNhap(nv)) // Đăng nhập thành công
            {
                FrmMain.mail = nv.EmailNV; // Truyền email đăng nhập cho FrmMain
                DataTable dt = busNhanVien.VaiTroNhanVien(nv.EmailNV);
                vaitro = dt.Rows[0][0].ToString(); // Lấy vai trò nhân viên
                MessageBox.Show("Đăng nhập thành công");

                FrmMain.session = 1; // Cập nhật trạng thái đăng nhập

                // Nếu checkbox được chọn, lưu thông tin vào Registry
                if (chkghinhotk.Checked)
                {
                    RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\DuAnMau");
                    key.SetValue("SavedEmail", txtemail.Text);
                    key.SetValue("SavedPassword", txtmatkhau.Text); // Lưu mật khẩu (Không khuyến khích)
                    key.Close();
                }
                else // Nếu bỏ chọn, xóa thông tin đã lưu
                {
                    RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\DuAnMau");
                    key.DeleteValue("SavedEmail", false);
                    key.DeleteValue("SavedPassword", false);
                    key.Close();
                }

                this.Close();
            }
            else
            {
                MessageBox.Show("Đăng nhập không thành công, kiểm tra lại email hoặc mật khẩu");
                txtemail.Text = null;
                txtmatkhau.Text = null;
                txtemail.Focus();
            }
        }
        //ma hóa md5 password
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
        private void btnthoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void FrmDangNhap_Load(object sender, EventArgs e)
        {
            FrmMain.session = 0; // Chưa đăng nhập

            // Lấy thông tin từ Registry
            RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\DuAnMau");
            if (key != null)
            {
                if (key.GetValue("SavedEmail") != null)
                {
                    txtemail.Text = key.GetValue("SavedEmail").ToString();
                    txtmatkhau.Text = key.GetValue("SavedPassword")?.ToString(); // Lấy mật khẩu
                    chkghinhotk.Checked = true;
                }
                key.Close();
            }
        }
        private void btnQuenmk_Click(object sender, EventArgs e)
        {
            if (txtemail.Text != "")
            {
                if (busNhanVien.NhanVienQuenMatKhau(txtemail.Text))//show form input email. If true will send pass random
                {
                    StringBuilder builder = new StringBuilder();
                    builder.Append(RandomString(4, true));
                    builder.Append(RandomNumber(1000, 9999));
                    builder.Append(RandomString(2, false));
                    MessageBox.Show(builder.ToString());
                    string matkhaumoi = encryption(builder.ToString());
                    busNhanVien.TaoMatKhau(txtemail.Text, matkhaumoi);// update new pass to database
                    SendMail(txtemail.Text, builder.ToString());// send new pass to email
                }
                else
                {
                    MessageBox.Show("Email khong ton tai, vui long nhap lai email!");
                }
            }
            else
            {
                MessageBox.Show("Ban can nhap email nhan thong tin phuc hoi mat khau!");
                txtemail.Focus();
            }
        }
        //Tao chuoi ngau nhien
        public string RandomString(int size, bool lowerCase)
        {
            StringBuilder builder = new StringBuilder();
            Random random = new Random();
            char ch;
            for (int i = 0; i < size; i++)
            {
                ch = Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65)));
                builder.Append(ch);
            }
            if (lowerCase)
                return builder.ToString().ToLower();
            return builder.ToString();
        }
        //Tao so ngau nhien
        public int RandomNumber(int min, int max)
        {
            Random random = new Random();
            return random.Next(min, max);
        }
        // send mail
        public void SendMail(string email, string matkhau)
        {
            try
            {
                //Now we must create a new Smtp client to send our email.
                SmtpClient client = new SmtpClient("smtp.gmail.com", 587);   //smtp.gmail.com // For Gmail
                //Authentication.
                //This is where the valid email account comes into play. You must have a valid email
                //account(with password) to give our program a place to send the mail from.
                NetworkCredential cred = new NetworkCredential("work.anhkhoa2607@gmail.com", "kzop xsnd dkdu mpns");
                //To send an email we must first create a new mailMessage(an email) to send.
                MailMessage Msg = new MailMessage();
                // Sender e-mail address.
                Msg.From = new MailAddress("work.anhkhoa2607@gmail.com");//Nothing But Above Credentials or your credentials (*******@gmail.com)
                // Recipient e-mail address.
                Msg.To.Add(email);
                // Assign the subject of our message.
                Msg.Subject = "Bạn đã sử dụng tính năng Quên Mật Khẩu";
                // Create the content(body) of our message.
                Msg.Body = "Chào anh/chị. Mật khẩu mới truy cập phần mềm là " + matkhau;
                // Send our account login details to the client.s
                client.Credentials = cred;
                //Enabling SSL(Secure Sockets Layer, encyription) is reqiured by most email providers to send mail
                client.EnableSsl = true;
                client.Send(Msg);// Send our email.
                //Confirmation After Click the Button
                MessageBox.Show("Một email khôi phục đã được gửi đến bạn!");
            }
            catch (Exception ex)
            {
                // If Mail Doesnt Send Error Mesage Will Be Displayed
                MessageBox.Show(ex.Message);
            }
        }
    }
}
