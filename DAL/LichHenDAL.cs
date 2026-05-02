using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyLichHen.DAL
{
    public class LichHenDAL
    {
        // QuanLyCalendarEntities là tên cái Context của ông, check trong file .Context.cs nhé
        QuanLyCalendarEntities db = new QuanLyCalendarEntities();
        // Lấy tất cả lịch hẹn của 1 user cụ thể:
        public List<Appointment> GetAppointmentsByUserId(int userId)
        {
            // EF nó hay ở chỗ: x.User, x.GroupMeeting là nó tự JOIN dùm mình luôn
            return db.Appointments
                     .Where(x => x.OwnerID == userId)
                     .ToList();
        }
        // Lấy danh sách tất cả User để hiện lên Grid chọn bạn bè
        public List<User> GetAllUsers()
        {
            return db.Users.ToList();
        }

    }
}
