using QuanLyLichHen.DAL;
using QuanLyLichHen.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;


namespace QuanLyLichHen.BLL
{
    public class LichHenBLL
    {
        
        //======== LICH HẸN APPOINTMENT ========
        // 1.Hàm phụ trợ Map giữa Appointment DTO và DAL
        public List<AppointmentDTO> MapToDTO(List<Appointment> dsDAL)
        {

            var lDTO = dsDAL.Select(a => new AppointmentDTO {
                AppID = a.AppID,
                AppName = a.AppName,
                AppLocation = a.AppLocation,
                StartTime = a.StartTime,
                EndTime = a.EndTime,
                OwnerName = a.User != null ? a.User.UserName : "",
                OwnerID = a.OwnerID,
                LoaiLich = (a.GroupMeeting == null) ? "Cá nhân" : "Nhóm",
                MeetingLink = (a.GroupMeeting!=null)? a.GroupMeeting.MeetingLink:""
            }).ToList();
            return lDTO;

        }
        // 2.a Hàm lấy full lich có tôi
        public List<AppointmentDTO> getFullLich(int idUser)
        {
            using (var db = new QuanLyCalendarEntities())
            {
                var lFullDAL = db.Appointments
                            .Include(a => a.User)
                            .Include(a => a.GroupMeeting)
                            .Include(a => a.GroupMeeting.ThanhVienGroups)
                            .Where(a => a.OwnerID == idUser
                            || (a.GroupMeeting != null && a.GroupMeeting.ThanhVienGroups.Any(u => u.UserID == idUser && u.IsActive == true))).ToList();
                return (MapToDTO(lFullDAL));
            }
        }

        // 2.b Hàm chỉ lấy lịch do tôi tạo ra:
        public List<AppointmentDTO> getMyOwnLich(int idUser)
        {
            using (var db = new QuanLyCalendarEntities())
            {
                var lFullDAL = db.Appointments
                .Include(a => a.User)
                .Include(a => a.GroupMeeting)
                .Where(a => a.OwnerID == idUser)
                .ToList();

                return MapToDTO(lFullDAL);
            }
        }

        // Nhóm C (thêm DL)
        public int AddLichHenAndGetID(Appointment ap)
        {
            try
            {
                using (var db = new QuanLyCalendarEntities())
                {
                    db.Appointments.Add(ap);
                    db.SaveChanges(); // Lưu xuống SQL

                    // Sau dòng này, ap.AppID đã tự động có giá trị (ví dụ: 10, 11, 12...)
                    return ap.AppID;
                }
            }
            catch
            {
                return -1; // Trả về -1 nếu thất bại
            }
        }

        // Nhóm U (thêm Update DL)
        public bool UpdateLichHen(Appointment ap)
        {
            try
            {
                using (var db = new QuanLyCalendarEntities())
                {

                    var result = db.Appointments.Find(ap.AppID);
                    if (result != null)
                    {

                        result.AppName = ap.AppName;
                        result.AppLocation = ap.AppLocation;
                        result.StartTime = ap.StartTime;
                        result.EndTime = ap.EndTime;
                        result.OwnerID = ap.OwnerID;
                        db.SaveChanges();
                        return true;
                    }
                }
               
                return false;
            }
            catch(Exception ex) {
                // Log lỗi ex ở đây
                return false; }
        }

        // U-v2
        // full lịch hẹn
        public bool UpdateFullLichHen(Appointment ap, int minutes, List<UserDTO> danhSachMoi, bool coNguoiThamGia)
        {
            try
            {
                using (var db = new QuanLyCalendarEntities())
                {
                    var result = db.Appointments.Find(ap.AppID);
                    if (result == null) return false;

                    // 1. Update Appointment
                    result.AppName = ap.AppName;
                    result.AppLocation = ap.AppLocation;
                    result.StartTime = ap.StartTime;
                    result.EndTime = ap.EndTime;
                    result.OwnerID = ap.OwnerID;

                    // 2. Reminder
                    var oldReminders = db.Reminders.Where(r => r.AppID == ap.AppID);
                    db.Reminders.RemoveRange(oldReminders);

                    if (minutes > 0)
                    {
                        db.Reminders.Add(new Reminder
                        {
                            AppID = ap.AppID,
                            ThoiGianNhacTruoc = minutes,
                            StatusThongBao = false
                        });
                    }

                    // 3. Participants
                    var oldParticipants = db.ThanhVienGroups.Where(p => p.GroupID == ap.AppID);
                    db.ThanhVienGroups.RemoveRange(oldParticipants);

                    if (coNguoiThamGia && danhSachMoi != null)
                    {
                        foreach (var user in danhSachMoi)
                        {
                            db.ThanhVienGroups.Add(new ThanhVienGroup
                            {
                                GroupID = ap.AppID,
                                UserID = user.UserId
                            });
                        }
                    }

                    db.SaveChanges(); // ✅ CHỈ 1 LẦN
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        // Nhóm Delete (Xoá DL)
        public bool DeleteLichHen(int appId)
        {
            try
            {
                using (var db = new QuanLyCalendarEntities())
                {
                    var target = db.Appointments.Find(appId);
                    if (target != null)
                    {
                        db.Appointments.Remove(target);
                        db.SaveChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception ex) { 
                //Log lỗi ở đây
                return false; }
        }


        public Appointment GetExistingAppointment(string name, DateTime start)
        {
            // 1. Chuẩn hóa tên nhập
            string searchName = name.ToLower().Trim();
            using (var db = new QuanLyCalendarEntities())
            {
                // 2. Tìm trong DB: 
                // - StartTime phải khớp tuyệt đối
                // - AppName chứa chuỗi searchName (Tương đối)
                return db.Appointments.FirstOrDefault(a =>
                a.StartTime == start &&
                a.AppName.ToLower().Contains(searchName));
            }
        }



//==============NGƯỜI USER ===============
        //Đổi List UserDAL => UserDTO: để hiển thị
        public List<UserDTO> MapToUserDTO(List<User> dSUs)
        {
            var dsD = dSUs.Select(d => new UserDTO
            {
                UserId = d.UserID,
                UserName = d.UserName,
                SDT = d.SDT
            }).ToList();
            return dsD;
        }

        // Đổi User DTO-> DAL
        public User MapToUserDAL(UserDTO us)
        {
            using (var db = new QuanLyCalendarEntities())
            {
                int iD = us.UserId;
                User a = db.Users.Find(iD);
                return a;
            }
        }

        //Hàm đổi DAL -> DTO để đi hiển thị Grid 
        public UserDTO MapToUserDTO(User d)
        {
            if (d == null) return null;
            return new UserDTO
            {
                UserId = d.UserID,
                UserName = d.UserName,
                SDT = d.SDT
            };
        }

        //Tìm kiếm theo SDT để hiển thị
        public UserDTO SearchBySDT(string sdt)
        {
            using (var db = new QuanLyCalendarEntities())
            {
                var userDAL = db.Users.FirstOrDefault(u => u.SDT == sdt);
                return MapToUserDTO(userDAL);
            }
        }


        // Tìm kiếm theo SDT hoặc Tên => Ra danh sách
        public List<UserDTO> SearchUserDTOs(string sdt, string ten)
        {
            using (var db = new QuanLyCalendarEntities())
            {
                // Lấy toàn bộ danh sách dưới dạng IQueryable (chưa tải về RAM ngay)
                var query = db.Users.AsQueryable();

                // Nếu có nhập SDT thì lọc theo SDT
                if (!string.IsNullOrWhiteSpace(sdt))
                {
                    query = query.Where(u => u.SDT.Contains(sdt));
                }

                // Nếu có nhập tên thì lọc tiếp theo tên (dùng Contains để search gần đúng)
                if (!string.IsNullOrWhiteSpace(ten))
                {
                    query = query.Where(u => u.UserName.Contains(ten));
                }

                // Cuối cùng mới thực thi và Map sang DTO
                var resultDAL = query.ToList();
                return MapToUserDTO(resultDAL); // Dùng hàm Map list 
            }
        }










        // CREATE - Thêm người join vào Lịch hẹn
        public bool AddParticipant(int appId, int userIdMoi)
        {
            try
            {
                using (var db = new QuanLyCalendarEntities())
                {
                    var app = db.Appointments
                                .Include(a => a.GroupMeeting)
                                .FirstOrDefault(a => a.AppID == appId);

                    if (app == null) return false;

                    if (userIdMoi == app.OwnerID) return true;

                    if (app.GroupMeeting == null)
                    {
                        app.GroupMeeting = new GroupMeeting
                        {
                            GroupID = app.AppID,
                            MeetingLink = ""
                        };

                        db.ThanhVienGroups.Add(new ThanhVienGroup
                        {
                            GroupID = app.AppID,
                            UserID = app.OwnerID,
                            IsActive = true
                        });
                    }

                    int idNhom = app.GroupMeeting.GroupID;

                    bool daCo = db.ThanhVienGroups
                                  .Any(tv => tv.GroupID == idNhom && tv.UserID == userIdMoi);

                    if (!daCo)
                    {
                        db.ThanhVienGroups.Add(new ThanhVienGroup
                        {
                            GroupID = idNhom,
                            UserID = userIdMoi,
                            IsActive = true
                        });
                    }

                    db.SaveChanges();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }


        public List<UserDTO> GetParticipantsByAppID(int AppId)
        {
            // Lấy danh sách User thông qua bảng trung gian ThanhVienGroups
            using (var db = new QuanLyCalendarEntities())
            {
                var listUser = db.ThanhVienGroups
                             .Where(tv => tv.GroupID == AppId && tv.IsActive == true)
                             .Select(tv => tv.User)
                             .ToList();

                if (listUser == null || !listUser.Any())
                    return new List<UserDTO>();

                return MapToUserDTO(listUser);
            }
        }

        //Xoá sạch thành viên trong 1 group 
        // Xoá sạch thành viên và group để lịch trở thành "Cá nhân"
        public void DeleteParticipantsByAppID(int appId)
        {
            using (var db = new QuanLyCalendarEntities())
            {
                var group = db.GroupMeetings.Find(appId);
                if (group != null)
                {
                    db.GroupMeetings.Remove(group);
                    db.SaveChanges();
                }
            }
        }

        public bool UpdateUser(UserDTO usDto)
        {
            try
            {
                using (var db = new QuanLyCalendarEntities())
                {
                    // Bước 1: Tìm đúng "bản gốc" đang nằm trong Database
                    var userInDb = db.Users.Find(usDto.UserId);

                    if (userInDb != null)
                    {
                        // Bước 2: Chỉ đè những thứ được phép thay đổi
                        userInDb.UserName = usDto.UserName;
                        userInDb.SDT = usDto.SDT;
                        // Những thứ như Password, Role... không có trong DTO nên sẽ KHÔNG bị mất

                        // Bước 3: Lưu lại
                        db.SaveChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
               
                return false;
            }
        }






        //============NHẮC NHỞ=============
        // Thêm Reminder
        public bool AddReminder(Reminder rm)
        {
            try
            {
                using (var db = new QuanLyCalendarEntities())
                {
                    db.Reminders.Add(rm);
                    db.SaveChanges();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        // Xoá Reminders theo Lịch hẹn
        public void DeleteReminderByAppID(int appId)
        {
            using (var db = new QuanLyCalendarEntities())
            {
                var reminders = db.Reminders.Where(r => r.AppID == appId).ToList();
                if (reminders.Any())
                {
                    db.Reminders.RemoveRange(reminders);
                    db.SaveChanges();
                }
            }
        }
        // Read Reminders theo ID Lịch hẹn
        public List<Reminder> GetReminderByAppID(int AppID)
        {
            using (var db = new QuanLyCalendarEntities())
            {
                var reminders = db.Reminders.Where(r => r.AppID == AppID).ToList();
                return reminders;
            }
        }

        // Tìm các appointment có tôi tham gia
        public List<AppointmentDTO> GetMyIncomingReminders(int userId)
        {
            try
            {
                using (var db = new QuanLyCalendarEntities())
                {
                    DateTime bayGio = DateTime.Now;

                    // 1. Lấy tất cả lịch liên quan (Chủ sở hữu hoặc Thành viên trong nhóm)
                    // Lưu ý: Dùng Include để load sẵn Reminder, tránh việc gọi DB liên tục trong vòng lặp
                    var dsLich = db.Appointments
                        .Include(a => a.Reminders)
                        .Where(a => a.OwnerID == userId ||
                               (a.GroupMeeting != null && a.GroupMeeting.ThanhVienGroups.Any(tv => tv.UserID == userId)))
                        .ToList();

                    // 2. Lọc ra các lịch thỏa mãn điều kiện thời gian nhắc nhở
                    var canThongBao = dsLich.Where(a =>
                    {
                        // Lấy nhắc nhở đầu tiên của lịch này (nếu có)
                        var rm = a.Reminders.FirstOrDefault();
                        if (rm == null) return false;

                        // Tính thời điểm nổ chuông = (Giờ bắt đầu) - (Số phút nhắc trước)
                        DateTime thoiDiemNhac = a.StartTime.AddMinutes(-rm.ThoiGianNhacTruoc);

                        // Điều kiện nổ MessageBox:
                        // - Đã đến hoặc qua giờ nhắc (bayGio >= thoiDiemNhac)
                        // - Nhưng lịch chưa thực sự bắt đầu (bayGio < a.StartTime)
                        return bayGio >= thoiDiemNhac && bayGio < a.StartTime;
                    })
                    .Select(a => new AppointmentDTO
                    {
                        AppID = a.AppID,
                        AppName = a.AppName,
                        StartTime = a.StartTime,
                        AppLocation = a.AppLocation // Lấy thêm địa điểm để hiện MessageBox cho đầy đủ
                    })
                    .ToList();

                    return canThongBao;
                }
            }
            catch (Exception ex)
            {
                // Nếu có lỗi (mất kết nối DB...) thì trả về list rỗng để App không bị crash
                return new List<AppointmentDTO>();
            }
        }



        // Check date
        public bool IsTrungLich(int userId, DateTime start, DateTime end, int? excludeAppID = null)
        {
            using (var db = new QuanLyCalendarEntities())
            {
                var query = db.Appointments.Where(a =>
                (a.OwnerID == userId ||
                 (a.GroupMeeting != null && a.GroupMeeting.ThanhVienGroups.Any(tv => tv.UserID == userId)))
            );

                // Nếu đang sửa thì loại chính nó ra
                if (excludeAppID != null)
                {
                    query = query.Where(a => a.AppID != excludeAppID);
                }

                return query.Any(a =>
                    a.StartTime < end && a.EndTime > start
                );
            }
        }
        public double getTimeSet(int appId)
        {
            using (var db = new QuanLyCalendarEntities())
            {
                var b = db.Reminders.FirstOrDefault(x => x.AppID == appId);
                if (b == null) { return 0; }
                else { return (double)b.ThoiGianNhacTruoc; }
            }

        } 

    }
}
