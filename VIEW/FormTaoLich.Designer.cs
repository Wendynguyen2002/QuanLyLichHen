namespace QuanLyLichHen.VIEW
{
    partial class FormTaoLich
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.comboBoxSetTime = new System.Windows.Forms.ComboBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.radioButtonKhong = new System.Windows.Forms.RadioButton();
            this.radioButtonCo = new System.Windows.Forms.RadioButton();
            this.buttonXacNhan = new System.Windows.Forms.Button();
            this.dateTimePickerKThuc = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerBDau = new System.Windows.Forms.DateTimePicker();
            this.textBoxLHDiaDiem = new System.Windows.Forms.TextBox();
            this.textBoxLHTen = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxSDT = new System.Windows.Forms.TextBox();
            this.textBoxHoTen = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.buttonAddBan = new System.Windows.Forms.Button();
            this.buttonDeleteBan = new System.Windows.Forms.Button();
            this.buttonShowNhom = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.buttonShowAll = new System.Windows.Forms.Button();
            this.buttonSearch = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.comboBoxSetTime);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.buttonXacNhan);
            this.groupBox1.Controls.Add(this.dateTimePickerKThuc);
            this.groupBox1.Controls.Add(this.dateTimePickerBDau);
            this.groupBox1.Controls.Add(this.textBoxLHDiaDiem);
            this.groupBox1.Controls.Add(this.textBoxLHTen);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(5, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(245, 436);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Nhập chi tiết Lịch hẹn";
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(25, 231);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(150, 16);
            this.label7.TabIndex = 11;
            this.label7.Text = "Cài báo thức";
            // 
            // comboBoxSetTime
            // 
            this.comboBoxSetTime.FormattingEnabled = true;
            this.comboBoxSetTime.Items.AddRange(new object[] {
            "0",
            "30 minutes",
            "60 minutes",
            "2 hours",
            "24 hours"});
            this.comboBoxSetTime.Location = new System.Drawing.Point(24, 253);
            this.comboBoxSetTime.Name = "comboBoxSetTime";
            this.comboBoxSetTime.Size = new System.Drawing.Size(197, 24);
            this.comboBoxSetTime.TabIndex = 10;
            this.comboBoxSetTime.SelectedIndexChanged += new System.EventHandler(this.comboBoxSetTime_SelectedIndexChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.radioButtonKhong);
            this.groupBox2.Controls.Add(this.radioButtonCo);
            this.groupBox2.Location = new System.Drawing.Point(23, 293);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(197, 84);
            this.groupBox2.TabIndex = 9;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Mời bạn bè:";
            // 
            // radioButtonKhong
            // 
            this.radioButtonKhong.AutoSize = true;
            this.radioButtonKhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButtonKhong.Location = new System.Drawing.Point(17, 48);
            this.radioButtonKhong.Name = "radioButtonKhong";
            this.radioButtonKhong.Size = new System.Drawing.Size(70, 21);
            this.radioButtonKhong.TabIndex = 1;
            this.radioButtonKhong.TabStop = true;
            this.radioButtonKhong.Text = "Không";
            this.radioButtonKhong.UseVisualStyleBackColor = true;
            this.radioButtonKhong.CheckedChanged += new System.EventHandler(this.radioButtonKhong_CheckedChanged);
            // 
            // radioButtonCo
            // 
            this.radioButtonCo.AutoSize = true;
            this.radioButtonCo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButtonCo.Location = new System.Drawing.Point(17, 21);
            this.radioButtonCo.Name = "radioButtonCo";
            this.radioButtonCo.Size = new System.Drawing.Size(46, 21);
            this.radioButtonCo.TabIndex = 0;
            this.radioButtonCo.TabStop = true;
            this.radioButtonCo.Text = "Có";
            this.radioButtonCo.UseVisualStyleBackColor = true;
            this.radioButtonCo.CheckedChanged += new System.EventHandler(this.radioButtonCo_CheckedChanged);
            // 
            // buttonXacNhan
            // 
            this.buttonXacNhan.Location = new System.Drawing.Point(28, 389);
            this.buttonXacNhan.Name = "buttonXacNhan";
            this.buttonXacNhan.Size = new System.Drawing.Size(182, 34);
            this.buttonXacNhan.TabIndex = 8;
            this.buttonXacNhan.Text = "LƯU";
            this.buttonXacNhan.UseVisualStyleBackColor = true;
            this.buttonXacNhan.Click += new System.EventHandler(this.buttonXacNhan_Click);
            // 
            // dateTimePickerKThuc
            // 
            this.dateTimePickerKThuc.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dateTimePickerKThuc.Location = new System.Drawing.Point(24, 200);
            this.dateTimePickerKThuc.Name = "dateTimePickerKThuc";
            this.dateTimePickerKThuc.Size = new System.Drawing.Size(197, 22);
            this.dateTimePickerKThuc.TabIndex = 7;
            this.dateTimePickerKThuc.ValueChanged += new System.EventHandler(this.dateTimePickerKThuc_ValueChanged);
            // 
            // dateTimePickerBDau
            // 
            this.dateTimePickerBDau.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dateTimePickerBDau.Location = new System.Drawing.Point(24, 146);
            this.dateTimePickerBDau.Name = "dateTimePickerBDau";
            this.dateTimePickerBDau.Size = new System.Drawing.Size(197, 22);
            this.dateTimePickerBDau.TabIndex = 6;
            this.dateTimePickerBDau.ValueChanged += new System.EventHandler(this.dateTimePickerBDau_ValueChanged);
            // 
            // textBoxLHDiaDiem
            // 
            this.textBoxLHDiaDiem.Location = new System.Drawing.Point(24, 93);
            this.textBoxLHDiaDiem.Name = "textBoxLHDiaDiem";
            this.textBoxLHDiaDiem.Size = new System.Drawing.Size(198, 22);
            this.textBoxLHDiaDiem.TabIndex = 5;
            this.textBoxLHDiaDiem.TextChanged += new System.EventHandler(this.textBoxLHDiaDiem_TextChanged);
            // 
            // textBoxLHTen
            // 
            this.textBoxLHTen.Location = new System.Drawing.Point(24, 40);
            this.textBoxLHTen.Name = "textBoxLHTen";
            this.textBoxLHTen.Size = new System.Drawing.Size(198, 22);
            this.textBoxLHTen.TabIndex = 4;
            this.textBoxLHTen.TextChanged += new System.EventHandler(this.textBoxLHTen_TextChanged);
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(21, 180);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Kết thúc";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(21, 126);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Bắt đầu";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(21, 73);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Địa điểm";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(21, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tên";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(32, 15);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(73, 16);
            this.label5.TabIndex = 1;
            this.label5.Text = "Nhập SĐT:";
            // 
            // textBoxSDT
            // 
            this.textBoxSDT.Location = new System.Drawing.Point(111, 9);
            this.textBoxSDT.Name = "textBoxSDT";
            this.textBoxSDT.Size = new System.Drawing.Size(161, 22);
            this.textBoxSDT.TabIndex = 2;
            this.textBoxSDT.TextChanged += new System.EventHandler(this.textBoxSDT_TextChanged);
            // 
            // textBoxHoTen
            // 
            this.textBoxHoTen.Location = new System.Drawing.Point(111, 37);
            this.textBoxHoTen.Name = "textBoxHoTen";
            this.textBoxHoTen.Size = new System.Drawing.Size(161, 22);
            this.textBoxHoTen.TabIndex = 4;
            this.textBoxHoTen.TextChanged += new System.EventHandler(this.textBoxHoTen_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(32, 43);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(64, 16);
            this.label6.TabIndex = 3;
            this.label6.Text = "Nhập tên:";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(30, 75);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(491, 117);
            this.dataGridView1.TabIndex = 5;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // buttonAddBan
            // 
            this.buttonAddBan.Location = new System.Drawing.Point(296, 198);
            this.buttonAddBan.Name = "buttonAddBan";
            this.buttonAddBan.Size = new System.Drawing.Size(115, 23);
            this.buttonAddBan.TabIndex = 6;
            this.buttonAddBan.Text = "Thêm vào nhóm";
            this.buttonAddBan.UseVisualStyleBackColor = true;
            this.buttonAddBan.Click += new System.EventHandler(this.buttonAddBan_Click);
            // 
            // buttonDeleteBan
            // 
            this.buttonDeleteBan.Location = new System.Drawing.Point(293, 144);
            this.buttonDeleteBan.Name = "buttonDeleteBan";
            this.buttonDeleteBan.Size = new System.Drawing.Size(98, 23);
            this.buttonDeleteBan.TabIndex = 7;
            this.buttonDeleteBan.Text = "Xoá";
            this.buttonDeleteBan.UseVisualStyleBackColor = true;
            this.buttonDeleteBan.Click += new System.EventHandler(this.buttonDeleteBan_Click);
            // 
            // buttonShowNhom
            // 
            this.buttonShowNhom.Location = new System.Drawing.Point(103, 144);
            this.buttonShowNhom.Name = "buttonShowNhom";
            this.buttonShowNhom.Size = new System.Drawing.Size(98, 23);
            this.buttonShowNhom.TabIndex = 8;
            this.buttonShowNhom.Text = "Show DS";
            this.buttonShowNhom.UseVisualStyleBackColor = true;
            this.buttonShowNhom.Click += new System.EventHandler(this.buttonShowNhom_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox3);
            this.panel1.Controls.Add(this.buttonShowAll);
            this.panel1.Controls.Add(this.buttonSearch);
            this.panel1.Controls.Add(this.buttonAddBan);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.textBoxHoTen);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.textBoxSDT);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Enabled = false;
            this.panel1.Location = new System.Drawing.Point(256, 20);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(540, 428);
            this.panel1.TabIndex = 9;
            this.panel1.Visible = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.dataGridView2);
            this.groupBox3.Controls.Add(this.buttonShowNhom);
            this.groupBox3.Controls.Add(this.buttonDeleteBan);
            this.groupBox3.Location = new System.Drawing.Point(3, 237);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(534, 186);
            this.groupBox3.TabIndex = 11;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Danh sách thành viên:";
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(27, 21);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView2.Size = new System.Drawing.Size(491, 117);
            this.dataGridView2.TabIndex = 6;
            this.dataGridView2.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellContentClick);
            // 
            // buttonShowAll
            // 
            this.buttonShowAll.Location = new System.Drawing.Point(106, 198);
            this.buttonShowAll.Name = "buttonShowAll";
            this.buttonShowAll.Size = new System.Drawing.Size(98, 23);
            this.buttonShowAll.TabIndex = 10;
            this.buttonShowAll.Text = "Hiển thị";
            this.buttonShowAll.UseVisualStyleBackColor = true;
            this.buttonShowAll.Click += new System.EventHandler(this.buttonShowAll_Click);
            // 
            // buttonSearch
            // 
            this.buttonSearch.Location = new System.Drawing.Point(278, 9);
            this.buttonSearch.Name = "buttonSearch";
            this.buttonSearch.Size = new System.Drawing.Size(98, 23);
            this.buttonSearch.TabIndex = 9;
            this.buttonSearch.Text = "Tìm kiếm";
            this.buttonSearch.UseVisualStyleBackColor = true;
            this.buttonSearch.Click += new System.EventHandler(this.buttonSearch_Click);
            // 
            // FormTaoLich
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBox1);
            this.Name = "FormTaoLich";
            this.Text = "FormTaoLich";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dateTimePickerKThuc;
        private System.Windows.Forms.DateTimePicker dateTimePickerBDau;
        private System.Windows.Forms.TextBox textBoxLHDiaDiem;
        private System.Windows.Forms.TextBox textBoxLHTen;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonXacNhan;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton radioButtonKhong;
        private System.Windows.Forms.RadioButton radioButtonCo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxSDT;
        private System.Windows.Forms.TextBox textBoxHoTen;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button buttonAddBan;
        private System.Windows.Forms.Button buttonDeleteBan;
        private System.Windows.Forms.Button buttonShowNhom;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button buttonShowAll;
        private System.Windows.Forms.Button buttonSearch;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox comboBoxSetTime;
    }
}