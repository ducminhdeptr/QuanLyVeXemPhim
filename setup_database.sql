USE master;
-- KIỂM TRA VÀ XÓA DATABASE CŨ NẾU TỒN TẠI (Giúp chạy lại script không bị lỗi)
-- =======================================================================
IF DB_ID('QuanLyDatVePhim') IS NOT NULL
BEGIN
    ALTER DATABASE QuanLyDatVePhim SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyDatVePhim;
END
GO

-- Tạo cơ sở dữ liệu mới
CREATE DATABASE QuanLyDatVePhim;
GO

USE QuanLyDatVePhim;
GO

-- 0. Bảng Tài Khoản (Được thêm vào để phục vụ xác thực)
CREATE TABLE TaiKhoan (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(50) NOT NULL, -- 'Admin', 'User'
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

-- 1. Bảng Thể loại
CREATE TABLE TheLoai (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TenTheLoai NVARCHAR(100) NOT NULL
);

-- 2. Bảng Phim
CREATE TABLE Phim (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TenPhim NVARCHAR(255) NOT NULL,
    ThoiLuong INT NOT NULL, -- Thời lượng (phút)
    MoTa NVARCHAR(MAX),
    HinhAnh VARCHAR(MAX),
    TheLoai_Id INT NOT NULL,
    TrangThai NVARCHAR(50) NOT NULL, -- 'Đang chiếu', 'Sắp chiếu'
    NgayTao DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Phim_TheLoai FOREIGN KEY (TheLoai_Id) REFERENCES TheLoai(Id)
);

-- 3. Bảng Suất chiếu
CREATE TABLE SuatChieu (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Phim_Id INT NOT NULL,
    TenPhong NVARCHAR(50) NOT NULL,
    NgayChieu DATE NOT NULL,
    GioBatDau TIME NOT NULL,
    GiaVe DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_SuatChieu_Phim FOREIGN KEY (Phim_Id) REFERENCES Phim(Id)
);

-- 4. Bảng Hóa đơn
CREATE TABLE HoaDon (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TenKhachHang NVARCHAR(255) NOT NULL,
    SoDienThoai VARCHAR(20) NOT NULL,
    Email VARCHAR(255),
    TongTien DECIMAL(18,2) NOT NULL,
    TrangThai NVARCHAR(50) DEFAULT N'Chờ thanh toán', -- 'Chờ thanh toán', 'Đã thanh toán', 'Đã hủy'
    NgayDat DATETIME DEFAULT GETDATE()
);

-- 5. Bảng Chi tiết vé
CREATE TABLE ChiTietVe (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    HoaDon_Id INT NOT NULL,
    SuatChieu_Id INT NOT NULL,
    MaGhe VARCHAR(10) NOT NULL,
    GiaTien DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_ChiTietVe_DonHang FOREIGN KEY (HoaDon_Id) REFERENCES HoaDon(Id),
    CONSTRAINT FK_ChiTietVe_SuatChieu FOREIGN KEY (SuatChieu_Id) REFERENCES SuatChieu(Id),
    -- Ràng buộc quan trọng: Không cho phép trùng mã ghế trong cùng một suất chiếu
    CONSTRAINT UQ_SuatChieu_MaGhe UNIQUE (SuatChieu_Id, MaGhe)
);
GO

-- =======================================================================
-- THÊM DỮ LIỆU MẪU (20 dòng mỗi bảng, chèn tường minh cột Id)
-- =======================================================================

-- Dữ liệu bảng TheLoai
SET IDENTITY_INSERT TheLoai ON;
INSERT INTO TheLoai (Id, TenTheLoai) VALUES 
(1, N'Hành động'), (2, N'Hài kịch'), (3, N'Tình cảm'), (4, N'Viễn tưởng'),
(5, N'Kinh dị'), (6, N'Hoạt hình'), (7, N'Tâm lý'), (8, N'Hình sự'),
(9, N'Phiêu lưu'), (10, N'Tài liệu'), (11, N'Chiến tranh'), (12, N'Nhạc kịch'),
(13, N'Thể thao'), (14, N'Gia đình'), (15, N'Cổ trang'), (16, N'Thần thoại'),
(17, N'Bí ẩn'), (18, N'Giật gân'), (19, N'Tiểu sử'), (20, N'Viễn tây');
SET IDENTITY_INSERT TheLoai OFF;
GO

-- Dữ liệu bảng Phim
SET IDENTITY_INSERT Phim ON;
INSERT INTO Phim (Id, TenPhim, ThoiLuong, MoTa, HinhAnh, TheLoai_Id, TrangThai) VALUES 
(1, N'Mai', 120, N'Phim tâm lý tình cảm của Trấn Thành', 'https://images.unsplash.com/photo-1536440136628-849c177e76a1?w=500', 7, N'Đang chiếu'),
(2, N'Lật Mặt 7', 115, N'Phim gia đình cảm động', 'https://images.unsplash.com/photo-1489599849927-2ee91cede3ba?w=500', 14, N'Đang chiếu'),
(3, N'Godzilla x Kong', 130, N'Siêu quái vật đại chiến', 'https://images.unsplash.com/photo-1594909122845-11baa439b7bf?w=500', 4, N'Đang chiếu'),
(4, N'Kung Fu Panda 4', 94, N'Gấu Po tái xuất', 'https://images.unsplash.com/photo-1534447677768-be436bb09401?w=500', 6, N'Đang chiếu'),
(5, N'Dune 2', 166, N'Cuộc chiến trên hành tinh cát', 'https://images.unsplash.com/photo-1509198397868-475647b2a1e5?w=500', 4, N'Đang chiếu'),
(6, N'Exhuma', 134, N'Phim kinh dị Hàn Quốc', 'https://images.unsplash.com/photo-1509248961158-e54f6934749c?w=500', 5, N'Đang chiếu'),
(7, N'Đào, Phở và Piano', 100, N'Bức tranh Hà Nội năm 1946', 'https://images.unsplash.com/photo-1440404653325-ab127d49abc1?w=500', 11, N'Đang chiếu'),
(8, N'Deadpool & Wolverine', 127, N'Siêu anh hùng Marvel', 'https://images.unsplash.com/photo-1635805737707-575885ab0820?w=500', 1, N'Sắp chiếu'),
(9, N'Inside Out 2', 100, N'Cảm xúc tuổi dậy thì', 'https://images.unsplash.com/photo-1608889175123-8ec330b86f84?w=500', 6, N'Sắp chiếu'),
(10, N'A Quiet Place: Day One', 110, N'Ngày đầu tiên quái vật đến', 'https://images.unsplash.com/photo-1518709268805-4e9042af9f23?w=500', 5, N'Sắp chiếu'),
(11, N'Furiosa', 148, N'Tiền truyện Mad Max', 'https://images.unsplash.com/photo-1536440136628-849c177e76a1?w=500', 1, N'Đang chiếu'),
(12, N'Kẻ Trộm Mặt Trăng 4', 95, N'Gru và gia đình mới', 'https://images.unsplash.com/photo-1534447677768-be436bb09401?w=500', 6, N'Sắp chiếu'),
(13, N'Bố Già', 128, N'Phim gia đình Việt Nam', 'https://images.unsplash.com/photo-1489599849927-2ee91cede3ba?w=500', 14, N'Đang chiếu'),
(14, N'Mắt Biếc', 117, N'Chuyện tình buồn', 'https://images.unsplash.com/photo-1509198397868-475647b2a1e5?w=500', 3, N'Đang chiếu'),
(15, N'Fast & Furious 10', 141, N'Hành động đua xe', 'https://images.unsplash.com/photo-1594909122845-11baa439b7bf?w=500', 1, N'Đang chiếu'),
(16, N'Oppenheimer', 180, N'Cha đẻ bom nguyên tử', 'https://images.unsplash.com/photo-1440404653325-ab127d49abc1?w=500', 19, N'Đang chiếu'),
(17, N'Avatar 2', 192, N'Thế giới nước Pandora', 'https://images.unsplash.com/photo-1509248961158-e54f6934749c?w=500', 4, N'Đang chiếu'),
(18, N'Joker: Folie à Deux', 130, N'Tiếp nối câu chuyện Joker', 'https://images.unsplash.com/photo-1635805737707-575885ab0820?w=500', 7, N'Sắp chiếu'),
(19, N'Spider-Man: Beyond the Spider-Verse', 140, N'Người nhện đa vũ trụ', 'https://images.unsplash.com/photo-1608889175123-8ec330b86f84?w=500', 6, N'Sắp chiếu'),
(20, N'Móng Vuốt', 105, N'Sinh tồn trong rừng sâu', 'https://images.unsplash.com/photo-1518709268805-4e9042af9f23?w=500', 18, N'Sắp chiếu');
SET IDENTITY_INSERT Phim OFF;
GO

-- Dữ liệu bảng SuatChieu 
SET IDENTITY_INSERT SuatChieu ON;
INSERT INTO SuatChieu (Id, Phim_Id, TenPhong, NgayChieu, GioBatDau, GiaVe) VALUES 
(1, 1, N'Phòng 01', '2026-06-05', '09:00:00', 80000),
(2, 1, N'Phòng 02', '2026-06-05', '12:00:00', 80000),
(3, 2, N'Phòng 03', '2026-06-05', '10:00:00', 90000),
(4, 3, N'Phòng 01', '2026-06-05', '14:00:00', 100000),
(5, 4, N'Phòng IMAX', '2026-06-05', '16:30:00', 150000),
(6, 5, N'Phòng 02', '2026-06-06', '19:00:00', 120000),
(7, 6, N'Phòng 04', '2026-06-06', '21:00:00', 85000),
(8, 7, N'Phòng 01', '2026-06-06', '08:00:00', 70000),
(9, 11, N'Phòng IMAX', '2026-06-06', '20:00:00', 150000),
(10, 13, N'Phòng 03', '2026-06-07', '18:00:00', 80000),
(11, 14, N'Phòng 02', '2026-06-07', '14:30:00', 80000),
(12, 15, N'Phòng 04', '2026-06-07', '10:15:00', 100000),
(13, 16, N'Phòng 01', '2026-06-08', '09:00:00', 90000),
(14, 17, N'Phòng IMAX', '2026-06-08', '13:00:00', 160000),
(15, 1, N'Phòng 02', '2026-06-08', '20:00:00', 90000),
(16, 2, N'Phòng 03', '2026-06-09', '11:00:00', 80000),
(17, 3, N'Phòng 04', '2026-06-09', '16:00:00', 100000),
(18, 4, N'Phòng 01', '2026-06-09', '18:45:00', 85000),
(19, 5, N'Phòng IMAX', '2026-06-10', '09:30:00', 150000),
(20, 6, N'Phòng 02', '2026-06-10', '22:30:00', 80000);
SET IDENTITY_INSERT SuatChieu OFF;
GO

-- Dữ liệu bảng HoaDon (Sử dụng ngày trong các tháng 3, 4, 5, 6 năm 2026 để tính tăng trưởng doanh thu)
SET IDENTITY_INSERT HoaDon ON;
INSERT INTO HoaDon (Id, TenKhachHang, SoDienThoai, Email, TongTien, TrangThai, NgayDat) VALUES 
(1, N'Nguyễn Văn A', '0901234567', 'a@gmail.com', 160000, N'Đã thanh toán', '2026-03-05 14:00:00'),
(2, N'Trần Thị B', '0912345678', 'b@gmail.com', 80000, N'Chờ thanh toán', '2026-03-12 18:00:00'),
(3, N'Lê Văn C', '0923456789', 'c@gmail.com', 180000, N'Đã thanh toán', '2026-03-20 20:00:00'),
(4, N'Phạm Thị D', '0934567890', 'd@gmail.com', 300000, N'Đã hủy', '2026-04-01 10:00:00'),
(5, N'Hoàng Văn E', '0945678901', 'e@gmail.com', 150000, N'Đã thanh toán', '2026-04-10 15:30:00'),
(6, N'Ngô Thị F', '0956789012', 'f@gmail.com', 240000, N'Đã thanh toán', '2026-04-15 19:00:00'),
(7, N'Bùi Văn G', '0967890123', 'g@gmail.com', 85000, N'Chờ thanh toán', '2026-04-25 12:15:00'),
(8, N'Đặng Thị H', '0978901234', 'h@gmail.com', 140000, N'Đã thanh toán', '2026-04-28 21:00:00'),
(9, N'Đỗ Văn I', '0989012345', 'i@gmail.com', 300000, N'Chờ thanh toán', '2026-05-02 11:00:00'),
(10, N'Hồ Thị K', '0990123456', 'k@gmail.com', 160000, N'Đã thanh toán', '2026-05-05 16:00:00'),
(11, N'Dương Văn L', '0801234567', 'l@gmail.com', 80000, N'Đã hủy', '2026-05-10 14:00:00'),
(12, N'Lý Thị M', '0812345678', 'm@gmail.com', 200000, N'Đã thanh toán', '2026-05-15 17:30:00'),
(13, N'Đinh Văn N', '0823456789', 'n@gmail.com', 180000, N'Đã thanh toán', '2026-05-20 20:00:00'),
(14, N'Vũ Thị O', '0834567890', 'o@gmail.com', 320000, N'Chờ thanh toán', '2026-05-25 15:00:00'),
(15, N'Chu Văn P', '0845678901', 'p@gmail.com', 90000, N'Đã thanh toán', '2026-05-28 22:00:00'),
(16, N'Trương Thị Q', '0856789012', 'q@gmail.com', 160000, N'Đã thanh toán', '2026-06-01 09:00:00'),
(17, N'Lâm Văn R', '0867890123', 'r@gmail.com', 200000, N'Chờ thanh toán', '2026-06-01 10:00:00'),
(18, N'Mai Thị S', '0878901234', 's@gmail.com', 170000, N'Đã hủy', '2026-06-01 11:00:00'),
(19, N'Phan Văn T', '0889012345', 't@gmail.com', 300000, N'Đã thanh toán', '2026-06-01 13:00:00'),
(20, N'Tô Thị U', '0890123456', 'u@gmail.com', 80000, N'Đã thanh toán', '2026-06-01 14:00:00');
SET IDENTITY_INSERT HoaDon OFF;
GO

-- Dữ liệu bảng ChiTietVe
SET IDENTITY_INSERT ChiTietVe ON;
INSERT INTO ChiTietVe (Id, HoaDon_Id, SuatChieu_Id, MaGhe, GiaTien) VALUES 
(1, 1, 1, 'A1', 80000),
(2, 1, 1, 'A2', 80000),
(3, 2, 2, 'B5', 80000),
(4, 3, 3, 'C1', 90000),
(5, 3, 3, 'C2', 90000),
(6, 4, 4, 'D5', 100000),
(7, 4, 4, 'D6', 100000),
(8, 4, 4, 'D7', 100000),
(9, 5, 5, 'E1', 150000),
(10, 6, 6, 'F4', 120000),
(11, 6, 6, 'F5', 120000),
(12, 7, 7, 'G10', 85000),
(13, 8, 8, 'H1', 70000),
(14, 8, 8, 'H2', 70000),
(15, 9, 9, 'I5', 150000),
(16, 9, 9, 'I6', 150000),
(17, 10, 10, 'J1', 80000),
(18, 10, 10, 'J2', 80000),
(19, 11, 11, 'K5', 80000),
(20, 12, 12, 'L1', 100000);
SET IDENTITY_INSERT ChiTietVe OFF;
GO

-- Thêm tài khoản admin và user mẫu (Mật khẩu đã băm BCrypt của 'admin123' và 'user123')
INSERT INTO TaiKhoan (Username, PasswordHash, Role, CreatedAt) VALUES 
('admin', '$2a$11$Gj8gHg974MfpBZGHH4FHDuf4mhxbNnM4EQAmHNvfHfw72ovdJQXya', 'Admin', GETDATE()),
('user', '$2a$11$l8cBJXdPf0BhGKCDWNXmt.PrvypjEIqkSZdtZQQJetGC6r5zHOoze', 'User', GETDATE());
GO
