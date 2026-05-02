CREATE DATABASE QuanLyCalendar;
GO
USE QuanLyCalendar;
GO

-- 1. Bảng Người dùng
CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    UserName NVARCHAR(100) NOT NULL,
    SDT VARCHAR(100) UNIQUE
);

-- 2. Bảng Cha: Appointments
CREATE TABLE Appointments (
    AppID INT PRIMARY KEY IDENTITY(1,1),
    AppName NVARCHAR(200) NOT NULL,
    AppLocation NVARCHAR(200),
    StartTime DATETIME NOT NULL,
    EndTime DATETIME NOT NULL,
    OwnerID INT NOT NULL,
    FOREIGN KEY (OwnerID) REFERENCES Users(UserID)
);


-- 4. Bảng Con: Group
CREATE TABLE GroupMeetings (
    GroupID INT PRIMARY KEY,
    MeetingLink NVARCHAR(500) NULL,
    FOREIGN KEY (GroupID) REFERENCES Appointments(AppID) ON DELETE CASCADE
);

-- 5. Bảng Danh sách thành viên (Participants)
CREATE TABLE ThanhVienGroup (
    GroupID INT,
    UserID INT,
    PRIMARY KEY (GroupID, UserID),
    FOREIGN KEY (GroupID) REFERENCES GroupMeetings(GroupID) ON DELETE CASCADE,
    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);


-- 1. Chèn 5 User mẫu (Sinh viên IT Đà Nẵng)
INSERT INTO Users (UserName, SDT) VALUES 
(N'Nguyễn Văn An', '0346821403'),
(N'Trần Thị Bình', '0872331344'),
(N'Lê Hoàng Chúc', '0983124566'),
(N'Phạm Minh Đức', '0983455677'),
(N'Võ Thị Em', '0346821412');

-- 2. Chèn 3 Appointment Cá nhân (AppType = 1)
-- Giả sử UserID 1, 2, 3 tự lên lịch riêng
INSERT INTO Appointments (AppName, AppLocation, StartTime, EndTime, OwnerID) VALUES 
(N'Đi khám răng', N'Nha khoa Da Nang', '2026-05-01 08:00:00', '2026-05-01 09:30:00', 1), --An từ 8h->9h30
(N'Tự học Python', N'Thư viện BK', '2026-05-01 14:00:00', '2026-05-01 16:00:00', 2), --Bình 2pm ->4pm
(N'Chạy bộ công viên', N'Công viên 29/3', '2026-05-02 05:30:00', '2026-05-02 07:00:00', 3); --Chúc 5h30->7h

-- 3. Chèn 2 Appointment Nhóm (AppType = 2)
-- Lấy AppID sinh ra để chèn vào GroupMeetings
-- Giả sử ID tự tăng tiếp theo là 4 và 5
INSERT INTO Appointments (AppName, AppLocation, StartTime, EndTime, OwnerID) VALUES 
(N'Họp nhóm PBL 3', N'Cà phê HighLands', '2026-05-03 10:00:00', '2026-05-03 11:00:00', 1), -- Owner là An 10h->11h
(N'Học nhóm OOAD', N'Google Meet', '2026-05-03 19:00:00', '2026-05-03 21:00:00', 4); -- Owner là Đức 7pm->9p.m

-- 4. Chèn thông tin chi tiết cho Group (MeetingLink)
-- Phải khớp AppID với bảng Appointments ở trên
INSERT INTO GroupMeetings (GroupID, MeetingLink) VALUES 
(4, NULL),
(5, N'https://meet.google.com/abc-xyz');

-- 5. Chèn thành viên vào nhóm (ThanhVienGroup)
-- Nhóm 4 (Họp PBL): Có An (Owner), Bình và Chúc join vô
INSERT INTO ThanhVienGroup (GroupID, UserID) VALUES 
(4, 1), -- Owner
(4, 2), -- Join
(4, 3); -- Join

-- Nhóm 5 (Học KAN): Có Đức (Owner), An và Em join vô
INSERT INTO ThanhVienGroup (GroupID, UserID) VALUES 
(5, 4), -- Owner
(5, 1), -- Join
(5, 5); -- Join


CREATE TABLE Reminder (
    ReID INT PRIMARY KEY IDENTITY(1,1),
    AppID INT NOT NULL,
    ThoiGianNhacTruoc INT NOT NULL,
    StatusThongBao BIT DEFAULT 0,
    FOREIGN KEY (AppID) REFERENCES Appointments(AppID) ON DELETE CASCADE
);

INSERT INTO Reminder (AppID, ThoiGianNhacTruoc,StatusThongBao)
VALUES 
(1, 60,0),
(2, 60,0),
(3, 60,0),
(4, 60,0),
(5, 60,0);