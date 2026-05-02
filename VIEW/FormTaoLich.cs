using QuanLyLichHen.BLL;
using QuanLyLichHen.DAL;
using QuanLyLichHen.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyLichHen.VIEW
{
    public partial class FormTaoLich : Form
    {
        // Khai báo delegate cho MainForm
        public delegate void XuLyLapLich();
        public XuLyLapLich LapLichThanhCong;

        LichHenBLL bll = new LichHenBLL();
        private int? editAppID = null;
        private int ownerId;
        private List<UserDTO> danhSachMoi = new List<UserDTO>(); // Dùng DS tạm

        public FormTaoLich(int idUser)
        {
            InitializeComponent();
            this.ownerId = idUser;

        }

        public FormTaoLich(int idUser, AppointmentDTO dto)
        {
            InitializeComponent();
            this.ownerId = idUser;
            this.editAppID = dto.AppID; // Lưu ID lại để tí nữa Update
            



            // Đổ dữ liệu cũ lên các ô nhập
            textBoxLHTen.Text = dto.AppName;
            textBoxLHDiaDiem.Text = dto.AppLocation;
            dateTimePickerBDau.Value = dto.StartTime;
            dateTimePickerKThuc.Value = dto.EndTime;

            // 2. Nạp danh sách bạn bè hiện tại vào Grid
            // Giả sử bll có hàm GetParticipantsByAppID trả về List<UserDTO>
            danhSachMoi = bll.GetParticipantsByAppID(dto.AppID);
            if (danhSachMoi.Count > 0)
            {
                radioButtonCo.Checked = true;
                dataGridView2.DataSource = danhSachMoi;
                FormatGrid2();
            }

            var currentReminders = bll.GetReminderByAppID(dto.AppID);

            if (currentReminders != null && currentReminders.Count > 0)
            {
                int minutes = currentReminders[0].ThoiGianNhacTruoc;
                // Tìm index tương ứng trong mảng { 0, 30, 60, 120, 1440 }
                if (minutes == 30) comboBoxSetTime.SelectedIndex = 1;
                else if (minutes == 60) comboBoxSetTime.SelectedIndex = 2;
                else if (minutes == 120) comboBoxSetTime.SelectedIndex = 3;
                else if (minutes == 1440) comboBoxSetTime.SelectedIndex = 4;
                else comboBoxSetTime.SelectedIndex = 0;
            }
            else
            {
                comboBoxSetTime.SelectedIndex = 0;
            }



            buttonXacNhan.Text = "Cập Nhật"; // Đổi tên nút cho đúng ngữ cảnh
        }

        private int TinhPhutTuComboBox()
        {
            // Dùng Dictionary hoặc mảng để map Index với giá trị sẽ chuyên nghiệp hơn switch case
            int[] minutes = { 0, 30, 60, 120, 1440 };
            int index = comboBoxSetTime.SelectedIndex;
            return (index >= 0 && index < minutes.Length) ? minutes[index] : 0;
        }



        private void buttonXacNhan_Click(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            // 1. Validation
            if (string.IsNullOrWhiteSpace(textBoxLHTen.Text) || string.IsNullOrWhiteSpace(textBoxLHDiaDiem.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }
            if (dateTimePickerBDau.Value < now )
            {
                MessageBox.Show("Không thể tạo lịch trong quá khứ!");
                return;
            }
            if (dateTimePickerKThuc.Value <= dateTimePickerBDau.Value)
            {
                MessageBox.Show("Thời gian kết thúc phải sau thời gian bắt đầu!");
                return;
            }
            if (bll.IsTrungLich(ownerId, dateTimePickerBDau.Value, dateTimePickerKThuc.Value, editAppID))
            {
                MessageBox.Show("Bạn đã có lịch khác trong thời gian này!");
                return;
            }
            try
            {
                // Tạo đối tượng Appointment tạm để xử lý
                Appointment ap = new Appointment
                {
                    AppName = textBoxLHTen.Text.Trim(),
                    AppLocation = textBoxLHDiaDiem.Text.Trim(),
                    StartTime = dateTimePickerBDau.Value,
                    EndTime = dateTimePickerKThuc.Value,
                    OwnerID = this.ownerId
                };

                // --- THÊM MỚI ---
                if (editAppID == null)
                {
                    // BƯỚC MỚI: Kiểm tra trùng tên tương đối + đúng thời gian
                    // Hàm GetExistingAppointment bạn đã viết ở BLL
                    var existingApp = bll.GetExistingAppointment(ap.AppName, ap.StartTime);

                    if (existingApp != null && existingApp.OwnerID != this.ownerId)
                    {
                        var result = MessageBox.Show(
                            $"Hệ thống tìm thấy lịch tương tự: '{existingApp.AppName}' do người khác tạo.\n" +
                            "Bạn có muốn THAM GIA vào nhóm này thay vì tạo lịch mới không?",
                            "Phát hiện lịch trùng",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                        {
                            // Thực hiện Join vào group có sẵn
                            if (bll.AddParticipant(existingApp.AppID, this.ownerId))
                            {
                                MessageBox.Show("Đã tham gia nhóm thành công!");
                                LapLichThanhCong?.Invoke();
                                this.Close();
                                return; // Thoát luôn, không chạy phần lưu lịch mới bên dưới
                            }
                        }
                    }

                    // Nếu không trùng hoặc chọn "No" -> Tiến hành lưu lịch mới như cũ
                    int newAppID = bll.AddLichHenAndGetID(ap);

                    if (newAppID != -1)
                    {
                        // Bước 2: Lưu Reminder (Nếu có chọn)
                        if (comboBoxSetTime.SelectedIndex > 0)
                        {
                            Reminder rm = new Reminder
                            {
                                AppID = newAppID,
                                ThoiGianNhacTruoc = TinhPhutTuComboBox(),
                                StatusThongBao = false
                            };
                            bll.AddReminder(rm);
                        }

                        // Bước 3: Lưu bạn bè (Nếu chọn "Có")
                        if (radioButtonCo.Checked && danhSachMoi.Count > 0)
                        {
                            foreach (var user in danhSachMoi)
                            {
                                bll.AddParticipant(newAppID, user.UserId);
                            }
                        }

                        MessageBox.Show("Thêm lịch hẹn mới thành công!");
                        LapLichThanhCong?.Invoke();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Không lưu được lịch hẹn vào CSDL!");
                    }
                }
                // --- CHẾ ĐỘ SỬA ---
                else
                {
                    ap.AppID = (int)this.editAppID;
                    int minutes = TinhPhutTuComboBox();
                    bool coMoi = radioButtonCo.Checked;

                    if (bll.UpdateFullLichHen(ap, minutes, danhSachMoi, coMoi))
                    {
                        MessageBox.Show("Cập nhật lịch hẹn thành công!");
                        LapLichThanhCong?.Invoke();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Có lỗi xảy ra khi cập nhật!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message);
            }
        }


        private void textBoxLHTen_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxLHDiaDiem_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePickerBDau_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePickerBDau.Value < DateTime.Now)
            {
                dateTimePickerBDau.BackColor = Color.Red;
            }
            else
            {
                dateTimePickerBDau.BackColor = Color.White;
            }
        }

        private void dateTimePickerKThuc_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePickerKThuc.Value < DateTime.Now)
            {
                dateTimePickerKThuc.BackColor = Color.Red;
            }
            else
            {
                dateTimePickerKThuc.BackColor = Color.White;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        

        private void textBoxSDT_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxHoTen_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonShowAll_Click(object sender, EventArgs e)
        {

        }

        private void buttonAddBan_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                // Lấy User đang chọn ở Grid trên
                var selectedUser = (UserDTO)dataGridView1.CurrentRow.DataBoundItem;

                // Kiểm tra xem đã có trong danh sách mời chưa
                if (!danhSachMoi.Any(u => u.UserId == selectedUser.UserId))
                {
                    danhSachMoi.Add(selectedUser);
                    // Cập nhật Grid dưới
                    dataGridView2.DataSource = null;
                    dataGridView2.DataSource = danhSachMoi;
                    FormatGrid2();


                }
                else
                {
                    MessageBox.Show("Người này đã có trong danh sách mời!");
                }
            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonShowNhom_Click(object sender, EventArgs e)
        {

        }

        // Xoá bạn khỏi danh sách Mời
        private void buttonDeleteBan_Click(object sender, EventArgs e)
        {
            
            if (dataGridView2.CurrentRow != null)
            {
                var user = (UserDTO)dataGridView2.CurrentRow.DataBoundItem;
                danhSachMoi.Remove(user);
                dataGridView2.DataSource = null; // Reset để cập nhật lại
                dataGridView2.DataSource = danhSachMoi;
                FormatGrid2();
            }
        }
        

        private void comboBoxSetTime_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void radioButtonCo_CheckedChanged(object sender, EventArgs e)
        {
            panel1.Enabled = radioButtonCo.Checked;
            panel1.Visible = radioButtonCo.Checked;
        }

        private void radioButtonKhong_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonKhong.Checked) radioButtonCo_CheckedChanged(sender, e);
        }

        private void FormatGrid()
        {

            if (dataGridView1.Columns["UserID"] != null)
            {
                dataGridView1.Columns["UserID"].Visible = false;
            }
            if (dataGridView1.Columns["OwnerID"] != null)
            {
                dataGridView1.Columns["OwnerID"].Visible = false;
            }

            if (dataGridView1.Columns["AppName"] != null)
            {
                dataGridView1.Columns["AppName"].HeaderText = "Tên Lịch Hẹn";
            }
        }

        private void FormatGrid2()
        {

            if (dataGridView2.Columns["UserID"] != null)
            {
                dataGridView2.Columns["UserID"].Visible = false;
            }
            if (dataGridView2.Columns["OwnerID"] != null)
            {
                dataGridView2.Columns["OwnerID"].Visible = false;
            }

            if (dataGridView2.Columns["AppName"] != null)
            {
                dataGridView2.Columns["AppName"].HeaderText = "Tên Lịch Hẹn";
            }
        }




        private void buttonSearch_Click(object sender, EventArgs e)
        {
            string sdt = textBoxSDT.Text.Trim();
            string ten = textBoxHoTen.Text.Trim();

            // Gọi hàm search đa năng
            
            List<UserDTO> dsKetQua = bll.SearchUserDTOs(sdt, ten);

            if (dsKetQua.Count > 0)
            {
                dataGridView1.DataSource = dsKetQua;
                FormatGrid();
            }
            else
            {
                MessageBox.Show("Không tìm thấy thành viên nào khớp với thông tin!");
                dataGridView1.DataSource = null;
            }
        }



    }
}
