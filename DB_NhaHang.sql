CREATE DATABASE DB_NhaHang;
GO
USE DB_NhaHang;
GO



-- Bảng tài khoản
CREATE TABLE TaiKhoan (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Email NVARCHAR(100) NOT NULL UNIQUE,                -- Dùng email để đăng nhập (bắt buộc, không null)
    MatKhau NVARCHAR(255) NOT NULL,                     -- Mật khẩu
    TenHienThi NVARCHAR(50) NULL,                       -- Tên người dùng (hiển thị)
    Avatar NVARCHAR(255) NULL,                          -- Đường dẫn ảnh đại diện
    LoaiTaiKhoan TINYINT NOT NULL 
        CHECK (LoaiTaiKhoan IN (0, 1, 2)),              -- 0: Admin, 1: Sub Admin, 2: Nhân viên
    TrangThai TINYINT NOT NULL DEFAULT 0 
        CHECK (TrangThai IN (0, 1))                     -- 0: Hoạt động, 1: Bị khóa
);


-- Bảng nhân viên
CREATE TABLE NhanVien (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    NgaySinh DATE NOT NULL,
    GioiTinh NVARCHAR(10) CHECK (GioiTinh IN (N'Nam', N'Nữ', N'Khác')),
    SDT VARCHAR(15) UNIQUE NOT NULL,
    DiaChi NVARCHAR(255),
    Avatar NVARCHAR(255) NULL,  -- Ảnh đại diện
    Luong DECIMAL(10,2) NOT NULL,
    TaiKhoanID INT UNIQUE,
    FOREIGN KEY (TaiKhoanID) REFERENCES TaiKhoan(ID) ON DELETE SET NULL
);

-- Bảng admin
CREATE TABLE Admin (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SDT VARCHAR(15) UNIQUE NOT NULL,
    Avatar NVARCHAR(255) NULL,  -- Ảnh đại diện
    TaiKhoanID INT UNIQUE NOT NULL,
    FOREIGN KEY (TaiKhoanID) REFERENCES TaiKhoan(ID) ON DELETE CASCADE
);

-- Bảng Danh Mục (Nhóm món chính như Gà, Vịt, Trà, Cà phê...)
CREATE TABLE DanhMuc (
    MaDanhMuc INT PRIMARY KEY IDENTITY(1,1),
    TenDanhMuc NVARCHAR(255) NOT NULL
);

-- Bảng Menu Món Ăn (Chứa các món ăn cụ thể)
CREATE TABLE MonAn (
    MaMonAn INT PRIMARY KEY IDENTITY(1,1),
    TenMonAn NVARCHAR(255) NOT NULL,
    MoTa NVARCHAR(500),
    Gia DECIMAL(10,2) NOT NULL CHECK (Gia >= 0),
    Path NVARCHAR(255),
	GiaGoc DECIMAL(10,2) NULL, -- Giá gốc (có thể NULL nếu không có giảm)
	PhanTramGiam DECIMAL(5,2) CHECK (PhanTramGiam BETWEEN 0 AND 100),
    SoTienGiam DECIMAL(10,2) CHECK (SoTienGiam >= 0),
    MaDanhMuc INT NOT NULL,
    FOREIGN KEY (MaDanhMuc) REFERENCES DanhMuc(MaDanhMuc) ON DELETE NO ACTION
);

-- Bảng khu vực của bàn
CREATE TABLE KhuVuc (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    TenKhu NVARCHAR(50) UNIQUE NOT NULL,
    MoTa NVARCHAR(255) NULL
);

-- Bảng bàn ăn
CREATE TABLE Ban (
    ID INT IDENTITY(0,1) PRIMARY KEY,
    SoBan INT UNIQUE NOT NULL,
    SoChoNgoi INT NOT NULL CHECK (SoChoNgoi > 0),  
    TrangThai TINYINT NOT NULL DEFAULT 0 CHECK (TrangThai IN (0, 1, 2)), -- 0: Trống, 1: Đã Đặt, 2: Đang Sử Dụng
    KhuVucID INT NOT NULL,
    FOREIGN KEY (KhuVucID) REFERENCES KhuVuc(ID) ON DELETE CASCADE
);

-- Bảng loại đặt hàng
CREATE TABLE LoaiDatHang (
    MaLoaiDat INT PRIMARY KEY NOT NULL,
    TenLoaiDat NVARCHAR(100) NOT NULL
);

CREATE TABLE HoaDon (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    MaSoHD VARCHAR(20) UNIQUE, -- Mã hóa đơn hiển thị (tuỳ ý sinh ra)
    NhanVienID INT NOT NULL,
    BanID INT NOT NULL,
    LoaiDat INT NOT NULL, -- 1: Tại quán, 2: Mang về, ...
    NgayLap DATETIME DEFAULT GETDATE(),
    GioThanhToan DATETIME NULL,
    TongTien DECIMAL(10,2) NOT NULL DEFAULT 0,
    GhiChu NVARCHAR(255) NULL,
    TrangThai TINYINT NOT NULL DEFAULT 0 CHECK (TrangThai IN (0, 1, 2))
    -- 0: Chờ thanh toán | 1: Đã thanh toán | 2: Hủy
,
    FOREIGN KEY (NhanVienID) REFERENCES NhanVien(ID) ON DELETE CASCADE,
    FOREIGN KEY (BanID) REFERENCES Ban(ID) ON DELETE CASCADE,
    FOREIGN KEY (LoaiDat) REFERENCES LoaiDatHang(MaLoaiDat)
);

CREATE TABLE ChiTietHoaDon (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    HoaDonID INT NOT NULL,
    MaMonAn INT NOT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGia DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (HoaDonID) REFERENCES HoaDon(ID) ON DELETE CASCADE,
    FOREIGN KEY (MaMonAn) REFERENCES MonAn(MaMonAn) ON DELETE CASCADE
);

INSERT INTO TaiKhoan (Email, MatKhau, TenHienThi, Avatar, LoaiTaiKhoan, TrangThai)
VALUES
(N'admin1@nhahang.com', N'123', N'Admin 1', NULL, 0, 0),
(N'nhanvien1@nhahang.com', N'1234', N'Nhân viên 1', NULL, 2, 0),
(N'nhanvien2@nhahang.com', N'1234', N'Nhân viên 2', NULL, 2, 0),
(N'subadmin1@nhahang.com', N'123', N'Sub Admin 1', NULL, 1, 0);


INSERT INTO NhanVien (HoTen, NgaySinh, GioiTinh, SDT, DiaChi, Avatar, Luong, TaiKhoanID)
VALUES
(N'Nguyễn Thanh Trúc', '1985-07-12', N'Nữ', '0987654321', N'12 Đường Cách Mạng Tháng 8, Quận 1, TP.HCM', NULL, 11000000, 2),
(N'Phạm Quốc Đạt', '1993-11-23', N'Nam', '0976543210', N'34 Đường Võ Thị Sáu, Quận 3, TP.HCM', NULL, 9500000, 3),
(N'Nguyễn Văn A', '1991-08-15',  N'Nam', '0923645273', N'98 Ngô Gia Tự Q5 TP.HCM', NULL, 15500000, 4);

INSERT INTO Admin (HoTen, SDT, Avatar, TaiKhoanID)
VALUES
(N'Châu Vinh Phong', '0912345678', NULL, 1); --Duy Nhất

INSERT INTO KhuVuc (TenKhu, MoTa) 
VALUES 
(N'Khu A', N'Khu vực sang trọng, view đẹp'),
(N'Khu B', N'Khu vực gia đình, không gian rộng rãi'),
(N'Khu C', N'Khu vực thường, dành cho khách lẻ');

DECLARE @KhuA INT, @KhuB INT, @KhuC INT;

SELECT @KhuA = ID FROM KhuVuc WHERE TenKhu = N'Khu A';
SELECT @KhuB = ID FROM KhuVuc WHERE TenKhu = N'Khu B';
SELECT @KhuC = ID FROM KhuVuc WHERE TenKhu = N'Khu C';



INSERT INTO Ban (SoBan, SoChoNgoi, TrangThai, KhuVucID) VALUES 
(0, 4, 0, @KhuA); -- Bàn để lưu tạm hóa đơn mang đi để thanh toán

INSERT INTO Ban (SoBan, SoChoNgoi, TrangThai, KhuVucID) VALUES
-- Bàn khu A
(1, 4, 0, @KhuA),
(2, 4, 0, @KhuA),
(3, 4, 1, @KhuA),
(4, 4, 0, @KhuA),
(5, 4, 0, @KhuA),

-- Bàn khu B
(6, 6, 0, @KhuB),
(7, 6, 1, @KhuB),
(8, 6, 0, @KhuB),
(9, 6, 1, @KhuB),
(10, 6, 0, @KhuB),

-- Bàn khu C
(11, 2, 0, @KhuC),
(12, 2, 0, @KhuC),
(13, 2, 0, @KhuC),
(14, 2, 0, @KhuC),
(15, 2, 0, @KhuC);


-- Món ăn
INSERT INTO DanhMuc (TenDanhMuc) VALUES (N'Món gà');
INSERT INTO DanhMuc(TenDanhMuc) VALUES (N'Món vịt');

-- Đồ uống
INSERT INTO DanhMuc (TenDanhMuc) VALUES (N'Trà');
INSERT INTO DanhMuc (TenDanhMuc) VALUES (N'Cà phê');

-- Món gà
INSERT INTO MonAn (TenMonAn, MoTa, Gia, Path, GiaGoc, PhanTramGiam, SoTienGiam, MaDanhMuc)
VALUES (N'Gà quay mật ong', N'Gà quay da giòn phủ mật ong', 170000, N'ga_quay_mat_ong.jpg', 170000, 0, 0, 1);

INSERT INTO MonAn (TenMonAn, MoTa, Gia, Path, GiaGoc, PhanTramGiam, SoTienGiam, MaDanhMuc)
VALUES (N'Gà hấp muối sả', N'Gà hấp với sả, giữ nguyên hương vị', 125000, N'ga_hap_muoi.jpg', 130000, 0, 5000, 1);

-- Món vịt
INSERT INTO MonAn (TenMonAn, MoTa, Gia, Path, GiaGoc, PhanTramGiam, SoTienGiam, MaDanhMuc)
VALUES (N'Vịt quay Bắc Kinh', N'Vịt quay kiểu Bắc Kinh với lớp da giòn', 252000, N'vit_quay_bac_kinh.jpg', 280000, 10, 0, 2);

INSERT INTO MonAn (TenMonAn, MoTa, Gia, Path, GiaGoc, PhanTramGiam, SoTienGiam, MaDanhMuc)
VALUES (N'Vịt kho gừng', N'Vịt kho với gừng thơm ngon', 120000, N'vit_kho_gung.jpg', 120000, 0, 0, 2);

-- Đồ uống - Trà
INSERT INTO MonAn (TenMonAn, MoTa, Gia, Path, GiaGoc, PhanTramGiam, SoTienGiam, MaDanhMuc)
VALUES (N'Trà đào cam sả', N'Trà đào tươi mát kết hợp cam sả', 45000, N'tra_dao_cam_sa.jpg', 50000, 10, 0, 3);

INSERT INTO MonAn (TenMonAn, MoTa, Gia, Path, GiaGoc, PhanTramGiam, SoTienGiam, MaDanhMuc)
VALUES (N'Trà sữa trân châu', N'Trà sữa kết hợp trân châu dai giòn', 40000, N'tra_sua.jpg', 40000, 0, 0, 3);

-- Đồ uống - Cà phê
INSERT INTO MonAn (TenMonAn, MoTa, Gia, Path, GiaGoc, PhanTramGiam, SoTienGiam, MaDanhMuc)
VALUES (N'Bạc xỉu', N'Cà phê sữa đặc vị ngọt dịu', 35000, N'bac_xiu.jpg', 37000, 0 , 2000, 4);

INSERT INTO MonAn (TenMonAn, MoTa, Gia, Path, GiaGoc, PhanTramGiam, SoTienGiam, MaDanhMuc)
VALUES (N'Cà phê phin đen', N'Cà phê đậm đà pha phin truyền thống', 30000, N'cafe_phin_den.jpg', 30000, 0, 0, 4);

INSERT INTO LoaiDatHang (MaLoaiDat, TenLoaiDat)
VALUES (0,N'Mang đi'), (1,N'Tại chỗ');


INSERT INTO HoaDon (MaSoHD, NhanVienID, BanID, LoaiDat, NgayLap, GioThanhToan, TongTien, GhiChu, TrangThai)
VALUES 
('HD00001', 1, 3, 1, '2025-04-14 18:30:00', '2025-04-14 20:15:00', 385000, N'Khách VIP', 1),
('HD00002', 2, 7, 1, '2025-04-15 12:45:00', '2025-04-15 14:30:00', 570000, NULL, 1);

INSERT INTO HoaDon (MaSoHD, NhanVienID, BanID, LoaiDat, NgayLap, GioThanhToan, TongTien, GhiChu, TrangThai)
VALUES 
('HD00003', 1, 0, 0, '2025-04-15 19:20:00', '2025-04-15 19:20:00', 252000, N'Khách đặt trước', 1);

-- Insert ChiTietHoaDon
INSERT INTO ChiTietHoaDon (HoaDonID, MaMonAn, SoLuong, DonGia)
VALUES
(1, 1, 1, 170000), -- Gà quay mật ong
(1, 5, 3, 45000),  -- Trà đào cam sả
(1, 7, 2, 35000),  -- Bạc xỉu
(2, 3, 1, 252000), -- Vịt quay Bắc Kinh
(2, 2, 2, 125000), -- Gà hấp muối sả
(2, 6, 1, 40000),  -- Trà sữa trân châu
(2, 8, 1, 30000), -- Cà phê phin đen
(3, 3, 1, 252000); --Vịt quay Bắc Kinh mang đi

select * from TaiKhoan
select * from NhanVien
select * from Admin
select * from Ban
select * from LoaiDatHang
select * from KhuVuc
select * from DanhMuc
select * from MonAn
select * from HoaDon
select * from ChiTietHoaDon
--DBCC CHECKIDENT ('HoaDon', RESEED, 0); -- Tái tạo lại IDENTITY bắt đầu từ 1
--DBCC CHECKIDENT ('ChiTietHoaDon', RESEED, 0); -- Tái tạo lại IDENTITY bắt đầu từ 1
SELECT 
    h.MaSoHD, 
    ld.TenLoaiDat, 
    h.NgayLap, 
    h.GioThanhToan, 
    b.SoBan, 
    kv.TenKhu,
    nv.HoTen AS TenNhanVien,
    ma.TenMonAn, 
    ct.SoLuong,
    CAST(ma.GiaGoc AS decimal(10, 2)) AS GiaGoc,
    CASE 
        WHEN ma.SoTienGiam != 0 THEN CAST(ROUND(ma.SoTienGiam, 2) AS decimal(10, 2))
        WHEN ma.PhanTramGiam != 0 THEN CAST(ROUND((ma.GiaGoc * ma.PhanTramGiam / 100), 2) AS decimal(10, 2))
        ELSE 0
    END AS GiamGiaTrenMotMon,
    CAST(ct.DonGia AS decimal(10, 2)) AS DonGia,
    CAST((ct.SoLuong * ct.DonGia) AS decimal(10, 2)) AS ThanhTien,
    
    CAST((
        SELECT SUM(ma2.GiaGoc * ct2.SoLuong) 
        FROM ChiTietHoaDon ct2
        JOIN MonAn ma2 ON ct2.MaMonAn = ma2.MaMonAn
        WHERE ct2.HoaDonID = h.ID
    ) AS decimal(10, 2)) AS TongTienTruocGiam,

    CAST((
        SELECT SUM(
            CASE 
                WHEN ma2.SoTienGiam != 0 THEN ma2.SoTienGiam * ct2.SoLuong
                WHEN ma2.PhanTramGiam != 0 THEN (ma2.GiaGoc * ma2.PhanTramGiam / 100) * ct2.SoLuong
                ELSE 0
            END)
        FROM ChiTietHoaDon ct2
        JOIN MonAn ma2 ON ct2.MaMonAn = ma2.MaMonAn
        WHERE ct2.HoaDonID = h.ID
    ) AS decimal(10, 2)) AS TongTienGiam,    
	CAST(h.TongTien AS decimal(10, 2)) AS TongTienSauGiam
FROM HoaDon h
JOIN Ban b ON h.BanID = b.ID
JOIN KhuVuc kv ON b.KhuVucID = kv.ID
JOIN NhanVien nv ON h.NhanVienID = nv.ID
JOIN ChiTietHoaDon ct ON h.ID = ct.HoaDonID
JOIN MonAn ma ON ct.MaMonAn = ma.MaMonAn
JOIN LoaiDatHang ld ON h.LoaiDat = ld.MaLoaiDat
WHERE h.ID = 4;


