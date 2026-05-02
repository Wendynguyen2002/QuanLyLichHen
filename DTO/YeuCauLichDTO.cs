using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyLichHen.DTO
{
    // Gom dữ liệu từ VIEW LapLich -> BLL để lưu
    public class YeuCauLichDTO
    {
        public string AppName { get; set; }
        public string AppLocation { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int OwnerID { get; set; }

        public string MeetingLink { get; set; }

        // Danh sách ID những người được chọn bên Grid bạn bè
        public List<int> SelectedUserIDs { get; set; }
    }
}
