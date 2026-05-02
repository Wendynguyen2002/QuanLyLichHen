using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyLichHen.DAL;
using QuanLyLichHen.BLL;
using QuanLyLichHen.DTO;

namespace QuanLyLichHen.VIEW
{
    public partial class MainForm : Form
    {
        LichHenBLL bll = new LichHenBLL();
        private int selectedAppID = -1; // Biến tạm lưu ID Lịch đang chọn trên bảng Grid
        private int idLogin;
        List<int> danhSachAppDaBao = new List<int>();
        private List<AppointmentDTO> FilterLich = new List<AppointmentDTO>();
        

        public MainForm(int id)
        {
            InitializeComponent();
            this.idLogin = id;
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Chào User có ID là: " + idLogin);
            LoadLich();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit(); // Tắt một phát là đi hết
        }

        //1. Create (Thêm)
        private void buttonThemLich_Click(object sender, EventArgs e)
        {
            FormTaoLich frmTaoLich = new FormTaoLich(this.idLogin);
            frmTaoLich.LapLichThanhCong = LoadLich;
            frmTaoLich.ShowDialog();
            
        }


        //2. Read (R) Hiển thị Lịch lên Grid
        private void LoadLich()
        {
            try
            {
                
                // Nạp tất cả lịch của user từ DB vào biến tạm trên RAM
                FilterLich = bll.getFullLich(this.idLogin);
                
                // Sau khi nạp xong, phải gọi hàm Hiển thị để lọc theo điều kiện đang chọn trên UI
                HienThiTheoBoLoc();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp dữ liệu: " + ex.Message);
            }
        }



        private void HienThiTheoBoLoc()
        {
            if (FilterLich == null || FilterLich.Count == 0)
            {
                dataGridView1.DataSource = null;
                return;
            }

            // --- BƯỚC 1: LẤY DỮ LIỆU GỐC ---
            var query = FilterLich.Where(x => x.StartTime >= DateTime.Now);

            // --- BƯỚC 2: LỌC THEO COMBOBOX (Lịch của tôi / Lịch tạo ra) ---
            // Giả sử: Index 0 là Tất cả, Index 1 là Lịch tôi tạo
            if (comboBoxSearch.SelectedIndex == 1)
            {
                // Chỉ lấy những lịch có OwnerID trùng với ID người đang đăng nhập
                // Lưu ý: Ông cần đảm bảo AppointmentDTO có chứa field OwnerID nhé
                query = query.Where(x => x.OwnerID == this.idLogin);
            }
            else if (comboBoxSearch.SelectedIndex == 2)
            {
                // Ví dụ: Lịch được người khác mời (OwnerID khác mình)
                query = query.Where(x => x.OwnerID != this.idLogin);
            }

            // --- BƯỚC 3: LỌC THEO THỜI GIAN (Ngày/Tuần/Tháng) ---
            // Chỉ lọc thời gian nếu có RadioButton được chọn
            if (radioButtonNgay.Checked || radioButtonTuan.Checked || radioButtonThang.Checked)
            {
                DateTime selectedDate = monthCalendar1.SelectionStart.Date;

                if (radioButtonNgay.Checked)
                {
                    query = query.Where(x => x.StartTime.Date == selectedDate);
                }
                else if (radioButtonTuan.Checked)
                {
                    int diff = (selectedDate.DayOfWeek == DayOfWeek.Sunday) ? 6 : (int)selectedDate.DayOfWeek - 1;
                    DateTime startOfWeek = selectedDate.AddDays(-diff).Date;
                    DateTime endOfWeek = startOfWeek.AddDays(7).Date;
                    query = query.Where(x => x.StartTime.Date >= startOfWeek && x.StartTime.Date < endOfWeek);
                }
                else if (radioButtonThang.Checked)
                {
                    query = query.Where(x => x.StartTime.Month == selectedDate.Month && x.StartTime.Year == selectedDate.Year);
                }
            }

            // --- BƯỚC 4: HIỂN THỊ ---
            var list = query.ToList();

            dataGridView1.DataSource = null;   // ⚠ reset trước
            dataGridView1.DataSource = list;   // ⚠ set lại
            FormatGrid();
        }

        private void FormatGrid()
        {
            
            if (dataGridView1.Columns["AppID"] != null)
            {
                dataGridView1.Columns["AppID"].Visible = false;
            }
            if (dataGridView1.Columns["OwnerID"] != null)
            {
                dataGridView1.Columns["OwnerID"].Visible = false;
            }

            if (dataGridView1.Columns["AppName"] != null)
            {
                dataGridView1.Columns["AppName"].HeaderText = "Tên Lịch Hẹn";
            }
            

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        } 


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var selectedLich = (AppointmentDTO)dataGridView1.CurrentRow.DataBoundItem;
            selectedAppID = selectedLich.AppID;

            // Nếu ID người đang đăng nhập khác với OwnerID của lịch
            if (idLogin != selectedLich.OwnerID)
            {
                buttonUpdate.Enabled = false;
                buttonDelete.Enabled = false;
                MessageBox.Show("Bạn chỉ là thành viên, không có quyền sửa/xóa.");
            }
            else
            {
                buttonUpdate.Enabled = true;
                buttonDelete.Enabled = true;
                
            }
        }

        private void buttonXemLich_Click(object sender, EventArgs e)
        {

        }

        //3. Delete ( D)
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (selectedAppID == -1)
            {
                MessageBox.Show("Vui lòng chọn một lịch hẹn để xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa lịch này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                
                if (bll.DeleteLichHen(selectedAppID))
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadLich(); // Nạp lại bảng
                    selectedAppID = -1; // Reset
                }
            }
            



        }

        //4.Update(U)
        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (selectedAppID == -1)
            {
                MessageBox.Show("Vui lòng chọn một lịch hẹn để sửa!");
                return;
            }

            // Lấy DTO từ dòng đang chọn
            
            AppointmentDTO selectedDTO = (AppointmentDTO)dataGridView1.CurrentRow.DataBoundItem;

            // Truyền sang FormTaoLich (Sử dụng Constructor có DTO)
            FormTaoLich frmSua = new FormTaoLich(this.idLogin, selectedDTO);
            frmSua.LapLichThanhCong = LoadLich;
            frmSua.ShowDialog();
            selectedAppID = -1;


        }

        private void radioButtonNgay_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButtonTuan_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButtonThang_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void monthCalendar1_DateSelected(object sender, DateRangeEventArgs e)
        {
            HienThiTheoBoLoc();
        }

       

        private void comboBoxSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienThiTheoBoLoc();
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {

        }

        private void buttonShow_Click(object sender, EventArgs e)
        {
            // 2. Reset ComboBox về "Tất cả" = Index 0)
            comboBoxSearch.SelectedIndex = 0;

            // 3. Bỏ chọn các RadioButton thời gian
            radioButtonNgay.Checked = false;
            radioButtonTuan.Checked = false;
            radioButtonThang.Checked = false;

            // 4. Hiển thị lại toàn bộ
            HienThiTheoBoLoc();
            FormatGrid();
        }

        private void timerReminder_Tick(object sender, EventArgs e)
        {
            // 1. Lấy thời gian hiện tại (làm tròn đến phút để so sánh)
            DateTime now = DateTime.Now;
            DateTime currentMinute = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0);

            // 2. Kiểm tra nếu danh sách lịch trống thì không làm gì cả
            if (FilterLich == null || FilterLich.Count == 0) return;

            foreach (var app in FilterLich)
            {
                // 3. Lấy thời gian của lịch hẹn (cũng làm tròn đến phút)
                DateTime appMinute = new DateTime(app.StartTime.Year, app.StartTime.Month, app.StartTime.Day,
                                                  app.StartTime.Hour, app.StartTime.Minute, 0);

                // 4. SO SÁNH: Nếu thời gian hiện tại trùng khớp với thời gian đã set
                if (currentMinute == appMinute)
                {
                    // 5. Kiểm tra xem lịch này đã hiện thông báo chưa (tránh lặp lại trong cùng 1 phút đó)
                    if (!danhSachAppDaBao.Contains(app.AppID))
                    {
                        danhSachAppDaBao.Add(app.AppID); // Đánh dấu đã báo

                        // 6. Hiển thị MessageBox
                        MessageBox.Show(
                            $"ĐÚNG GIỜ HẸN!\n\n" +
                            $"Nội dung: {app.AppName}\n" +
                            $"Thời gian: {app.StartTime:HH:mm dd/MM/yyyy}",
                            "Nhắc nhở hệ thống",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information,
                            MessageBoxDefaultButton.Button1,
                            MessageBoxOptions.ServiceNotification // Nhảy lên trên cùng màn hình
                        );
                    }
                }
            }
        }

        
    }
}
