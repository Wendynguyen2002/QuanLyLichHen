using QuanLyLichHen.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyLichHen.BLL
{
    public class TruyCapBLL
    {
        QuanLyCalendarEntities db = new QuanLyCalendarEntities();

        // 1.Hàm check đăng ký khi tài khoản đã tồn tại
        public bool IsSDTDaTonTai(string sdt)
        {
            return db.Users.Any(u => u.SDT == sdt);
        }


        // 3. Hàm Đăng ký tài khoản
        public bool DangKyTaiKhoan(User newUser)
        {
            try
            {
                // Bước 1: Check xem số điện thoại này có ai dùng chưa
                if (IsSDTDaTonTai(newUser.SDT))
                {
                    return false; // Đã tồn tại thì không cho đăng ký
                }

                // Bước 2: Thêm mới và lưu vào DB
                db.Users.Add(newUser);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                // Có lỗi hệ thống (ví dụ mất kết nối DB)
                return false;
            }
        }

        //Hàm kiểm tra đăng nhập
        public User Login(string sdt)
        {
            // Tìm user khớp cả SDT và Password
            // Trả về User nếu thấy, trả về null nếu không thấy
            return db.Users.FirstOrDefault(u => u.SDT == sdt);
        }

    }
}
