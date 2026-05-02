using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyLichHen.DTO
{
    public class AppointmentDTO
    {
        public int AppID { get; set; }
        public string AppName { get; set; }
        public string AppLocation { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        // Tên người tạo (Lấy từ x.User.UserName trong BLL)
        public string OwnerName { get; set; }
        public int OwnerID { get; set; }

        // Chữ "Nhóm" hoặc "Cá nhân" (Do BLL tự tính toán)
        public string LoaiLich { get; set; }

        public string MeetingLink { get; set; }

    }
}
