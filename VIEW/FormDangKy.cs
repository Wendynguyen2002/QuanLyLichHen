using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyLichHen.BLL;
using QuanLyLichHen.DAL;


namespace QuanLyLichHen.VIEW
{
    public partial class FormDangKy : Form
    {
        public delegate void XuLyDangKy(string sdt);
        public XuLyDangKy DangKyThanhCong;
        public FormDangKy()
        {
            InitializeComponent();
        }


        private void buttonDangKy_Click(object sender, EventArgs e)
        {
            // 1.Gom DL từ các ô => Tạo User mới
            User nUs = new User();
            nUs.SDT = textBoxSDT.Text;
            nUs.UserName = textBoxName.Text;
            // Sau bổ sung pass: nUs.Password = txtPassword.Text; // Nên check txtPassword == txtConfirmPassword trước ở đây
            TruyCapBLL bll = new TruyCapBLL();
            if (bll.DangKyTaiKhoan(nUs))
            {
                MessageBox.Show("Đăng ký thành công!");
                
                // Sau khi lưu thành công:
                if (DangKyThanhCong != null)
                {
                    DangKyThanhCong(nUs.SDT); // Bắn SĐT về cho Login
                }
                this.Close(); // Đóng Form đăng ký lại
            }
            else
            {
                MessageBox.Show("Số điện thoại đã tồn tại hoặc có lỗi xảy ra!");
            }
        }

        private void textBoxSDT_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
