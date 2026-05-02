using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static QuanLyLichHen.VIEW.FormDangKy;
using QuanLyLichHen.DAL;
using QuanLyLichHen.BLL;

namespace QuanLyLichHen.VIEW
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxSDT.Text))
            {
                MessageBox.Show("Lỗi: Nhập số điện thoại vào!");
                return;
            }
            // BLL để check SĐT:
            TruyCapBLL bll = new TruyCapBLL();
            var us = bll.Login(textBoxSDT.Text);
            if (us != null)
            {
                MainForm frmMain = new MainForm(us.UserID);
                frmMain.Show(); // Mở Form chính lên
                this.Hide(); // Ẩn cái Form Login này đi cho gọn máy
            }
            else
            {
                MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác!");
            }


        }

        private void buttonDangKy_Click(object sender, EventArgs e)
        {
            
            FormDangKy frmDangKy = new FormDangKy();
            //Khi bên kia xong việc => Chạy Fill data của t
            frmDangKy.DangKyThanhCong = new XuLyDangKy(FillData);
            frmDangKy.ShowDialog(); // Mở xong là Login bị "đóng băng" cho tới khi tắt ĐK
        }

        // Hàm này sẽ tự động chạy khi Form ĐK đóng lại
        private void FillData(string sdt)
        {
            textBoxSDT.Text = sdt; // Tự điền SĐT vừa đăng ký vào ô đăng nhập
            buttonLogin.Focus(); //Nhảy vào nút đăng nhập lun
        }

        private void textBoxSDT_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
