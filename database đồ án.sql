
USE Quanlycoffee;
GO

-- 1. Bảng Loại Sản Phẩm
CREATE TABLE LoaiSP (
    MaLoai VARCHAR(20) PRIMARY KEY,
    TenLoai NVARCHAR(100) NOT NULL
);

-- 2. Bảng Sản Phẩm (Menu)
CREATE TABLE SanPham (
    MaSP VARCHAR(20) PRIMARY KEY,
    TenSP NVARCHAR(100) NOT NULL,
    DonGiaHienTai DECIMAL(18, 2),
    MaLoai VARCHAR(20),
    FOREIGN KEY (MaLoai) REFERENCES LoaiSP(MaLoai)
);

-- 3. Bảng Bàn (Để biết khách ngồi đâu)
CREATE TABLE Ban (
    MaBan VARCHAR(20) PRIMARY KEY,
    TenBan NVARCHAR(50),
    TrangThai NVARCHAR(50) -- 'Trống' hoặc 'Có khách'
);

-- 4. Bảng Nhân Viên (Chỉ lưu thông tin cơ bản & Tài khoản đăng nhập)
CREATE TABLE NhanVien (
    MaNV VARCHAR(20) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    NgaySinh DATE,
    GioiTinh NVARCHAR(10),
    SDT VARCHAR(15),
    ChucVu NVARCHAR(50),
    TenDangNhap VARCHAR(50) UNIQUE,
    MatKhau VARCHAR(255),
    PhanQuyen NVARCHAR(50)
);

-- 5. Bảng Nhà Cung Cấp
CREATE TABLE NhaCungCap (
    MaNCC VARCHAR(20) PRIMARY KEY,
    TenNCC NVARCHAR(100),
    SDT VARCHAR(15),
    DiaChi NVARCHAR(255)
);

-- 6. Bảng Nguyên Liệu (Quản lý kho thực tế)
CREATE TABLE NguyenLieu (
    MaNL VARCHAR(20) PRIMARY KEY,
    TenNL NVARCHAR(100),
    DonViTinh NVARCHAR(20), -- Thùng, Bao, Hộp, Túi
    SoLuongTon FLOAT
);

-- 7. Bảng Hóa Đơn (Bán hàng)
CREATE TABLE HoaDon (
    MaHD VARCHAR(20) PRIMARY KEY,
    NgayLap DATETIME DEFAULT GETDATE(),
    TongTien DECIMAL(18, 2),
    MaNV VARCHAR(20),
    MaBan VARCHAR(20),
    TrangThai NVARCHAR(50), -- 'Chưa thanh toán' hoặc 'Đã thanh toán'
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
    FOREIGN KEY (MaBan) REFERENCES Ban(MaBan)
);

-- 8. Chi Tiết Hóa Đơn
CREATE TABLE ChiTietHoaDon (
    MaHD VARCHAR(20),
    MaSP VARCHAR(20),
    SoLuong INT,
    DonGiaLuuTru DECIMAL(18, 2),
    PRIMARY KEY (MaHD, MaSP),
    FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);

-- 9. Phiếu Nhập Kho (Quản lý hàng về)
CREATE TABLE PhieuNhap (
    MaPN VARCHAR(20) PRIMARY KEY,
    NgayNhap DATETIME DEFAULT GETDATE(),
    TongTienNhap DECIMAL(18, 2),
    MaNCC VARCHAR(20),
    MaNV VARCHAR(20),
    FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

-- 10. Chi Tiết Phiếu Nhập
CREATE TABLE ChiTietPhieuNhap (
    MaPN VARCHAR(20),
    MaNL VARCHAR(20),
    SoLuongNhap FLOAT,
    DonGiaNhap DECIMAL(18, 2),
    PRIMARY KEY (MaPN, MaNL),
    FOREIGN KEY (MaPN) REFERENCES PhieuNhap(MaPN),
    FOREIGN KEY (MaNL) REFERENCES NguyenLieu(MaNL)
);

-----------------------------------------------------------
-- DỮ LIỆU MẪU (LÀM SẠCH)
-----------------------------------------------------------
SET DATEFORMAT dmy;

-- 5 Nhân viên (Bỏ hết các cột liên quan đến lương)
INSERT INTO NhanVien (MaNV, HoTen, NgaySinh, GioiTinh, SDT, ChucVu, TenDangNhap, MatKhau, PhanQuyen) VALUES 
('NV01', N'Đào Thị Hải Hậu', '15/05/1977', N'Nữ', '0912345678', N'Quản lý', 'admin', 'admin@', N'Admin'),
('NV02', N'Thiều Anh Tú', '22/06/2006', N'Nam', '0987654321', N'Pha chế', 'thieutu', '123@', N'Nhân viên'),
('NV03', N'Nguyễn Tuyết Mai', '10/11/2006', N'Nữ', '0901122334', N'Phục vụ', 'tuyetmai', '124@', N'Nhân viên'),
('NV04', N'Lê Thu Hà', '25/08/2006', N'Nữ', '0944556677', N'Pha chế', 'thuha', '125@', N'Nhân viên'),
('NV05', N'Đoàn Duy Long', '26/10/2006', N'Nam', '0333444555', N'Phục vụ', 'doanlong', '126@', N'Nhân viên'),
('NV06', N'Đỗ Tiến Toàn', '26/09/2006', N'Nam', '0333444565', N'Pha chế', 'tientoan', '127@', N'Nhân viên'),
('NV07', N'Đỗ Hoàng Anh', '12/10/2006', N'Nam', '0333444512', N'Pha chế', 'hoanganh', '128@', N'Nhân viên'),
('NV08', N'Nguyễn Minh Đức', '26/02/2006', N'Nam', '0333433555', N'Phục vụ', 'minhduc', '129@', N'Nhân viên');

-- Menu quán (Các món hot)
INSERT INTO LoaiSP VALUES ('L01', N'Cà phê'), ('L02', N'Nước ép'), ('L03',N'Trà'), ('L04', N'Hướng Dương'), ('L05',N'Bánh ngọt');
INSERT INTO SanPham VALUES 
('SP01', N'Cà phê trứng', 40000, 'L01'),
('SP02', N'Cà phê muối', 40000, 'L01'),
('SP03', N'Cà phê cốt dừa', 40000, 'L01'),
('SP04', N'Cacao', 35000, 'L01'),
('SP05', N'Bạc xỉu', 40000, 'L01'),
('SP06', N'Coffee phin số 1(Sữa / Đen)', 28000, 'L01'),
('SP07', N'Coffee phin năng lượng(Sữa / Đen)', 30000, 'L01'),
('SP08', N'Coffee phin số 4(Sữa / Đen)', 35000, 'L01'),
('SP09', N'Coffee phin số 5(Sữa / Đen)', 50000, 'L01'),
('SP10', N'Coffee phin số 8(Sữa / Đen)', 50000, 'L01'),
('SP11', N'Cappuccino(Nóng / Đá)', 40000, 'L01'),
('SP12', N'Latte(Nóng / Đá)', 40000, 'L01'),
('SP13', N'Nước ép can', 40000, 'L02'),
('SP14', N'Nước ép dứa', 40000, 'L02'),
('SP15', N'Nước ép dưa hấu', 35000, 'L02'),
('SP16', N'Nước dừa', 40000, 'L02'),
('SP17', N'Nước ép chanh leo', 40000, 'L02'),
('SP18', N'Nước ép táo', 40000, 'L02'),
('SP19', N'Nước ép ổi', 40000, 'L02'),
('SP20', N'Trà gừng táo đỏ', 40000, 'L03'),
('SP21', N'Trà hoa cúc', 40000, 'L03'),
('SP22', N'Trà thảo mộc', 40000, 'L03'),
('SP23', N'Trà linh chi', 40000, 'L03'),
('SP24', N'Bánh Mochi dâu', 25000, 'L05'),
('SP25', N'Phô Mai bơ tỏi', 25000, 'L05'),
('SP26', N'Cake ớt Hàn Quốc', 25000, 'L05'),
('SP27', N'Bánh Mouse Socola ly', 50000, 'L05'),
('SP28', N'Bánh Panna Cotta chanh dây ly', 50000, 'L05'),
('SP29', N'Hướng dương nguyên vị', 15000, 'L04'),
('SP30', N'Hướng dương vị dừa', 15000, 'L04');

-- Kho hàng (Nhập thực tế theo thùng/bao)
INSERT INTO NguyenLieu (MaNL, TenNL, DonViTinh, SoLuongTon) VALUES 
-- Danh mục Cà phê (Thùng 10 gói)
('NL01', N'Cà phê phin số 1 (5 gói)', N'Thùng', 3),
('NL02', N'Cà phê phin số 5 (5 gói)', N'Thùng', 3),
('NL03', N'Cà phê phin số 4 (5 gói)', N'Thùng', 3),
('NL04', N'Cà phê phin số 8 (5 gói)', N'Thùng', 3),
('NL05', N'Cà phê năng lượng (5 gói)', N'Thùng', 5),

-- Danh mục Trà (Thùng 5 gói/hộp)
('NL06', N'Trà gừng táo đỏ (20 gói)', N'Thùng', 3),
('NL07', N'Trà hoa cúc (20 gói)', N'Thùng', 3),
('NL08', N'Trà thảo mộc (20 gói)', N'Thùng', 3),
('NL09', N'Trà linh chi (20 gói)', N'Thùng', 3),

-- Danh mục Bánh (Tối đa 10 hộp, mỗi hộp 10 cái)
('NL10', N'Hộp Bánh Mochi dâu (10 cái)', N'Hộp', 5),
('NL11', N'Hộp Bánh Phô mai bơ tỏi (10 cái)', N'Hộp', 5),
('NL12', N'Hộp Bánh Mouse Socola (10 cái)', N'Hộp', 5),
('NL13', N'Hộp Bánh Panna Cotta (10 cái)', N'Hộp', 5),
('NL14', N'Cake ớt Hàn Quốc (10 cái)', N'Hộp', 5),

-- Danh mục phụ liệu bắt buộc (Thùng/Bao)
('NL15', N'Lon Cốt dừa (5 lon)', N'Thùng', 5),
('NL16', N'Sữa đặc (20 hộp)', N'Thùng', 3),
('NL17', N'Đường trắng (100 gói)', N'Bao', 3),
('NL18', N'Hướng dương nguyên vị (50 gói)', N'Thùng', 5),
('NL19', N'Hướng dương vị dừa (50 gói)', N'Thùng', 5);


select * from NhanVien
select * from SanPham
select * from NguyenLieu
select * from LoaiSP
select * from HoaDon
select * from Ban
select * from ChiTietHoaDon

SELECT ct.MaHD, ct.MaSP, sp.TenSP, ct.SoLuong, 
       ct.DonGiaLuuTru, 
       (ct.SoLuong * ct.DonGiaLuuTru) AS ThanhTien,
       sp.MaLoai  -- ← thêm dòng này
FROM ChiTietHoaDon ct
JOIN SanPham sp ON ct.MaSP = sp.MaSP
WHERE ct.MaHD = @MaHD

CREATE TRIGGER trg_UpdateTongTien
ON ChiTietHoaDon
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    -- Cập nhật lại cột TongTien trong bảng HoaDon dựa trên các món trong ChiTietHoaDon
    UPDATE HoaDon
    SET TongTien = (SELECT ISNULL(SUM(SoLuong * DonGiaLuuTru), 0) 
                    FROM ChiTietHoaDon 
                    WHERE ChiTietHoaDon.MaHD = HoaDon.MaHD)
    WHERE MaHD IN (SELECT MaHD FROM inserted UNION SELECT MaHD FROM deleted);
END;
GO

--thêm phương thức thanh toán hóa đơn vào HoaDon

ALTER TABLE HoaDon
ADD HinhThucThanhToan NVARCHAR(50);


--thêm cột trạng thái vào SanPham
ALTER TABLE SanPham ADD TrangThai NVARCHAR(50) DEFAULT N'Đang bán'


-- cập nhật các món hiện tại thành trạng thái đang bán
UPDATE SanPham 
SET TrangThai = N'Đang bán' 
WHERE TrangThai IS NULL;







-- 1. Tìm và xóa mặc định cũ (Cách thủ công an toàn)
DECLARE @default_name NVARCHAR(255);

SELECT @default_name = d.name
FROM sys.default_constraints d
INNER JOIN sys.columns c ON d.parent_column_id = c.column_id
WHERE d.parent_object_id = OBJECT_ID('SanPham')
AND c.name = 'TrangThai';

-- Nếu tìm thấy thì xóa nó đi
IF @default_name IS NOT NULL
    EXEC('ALTER TABLE SanPham DROP CONSTRAINT ' + @default_name);

-- 2. Thiết lập mặc định mới là 'Đang bán'
ALTER TABLE SanPham ADD CONSTRAINT DF_SanPham_TrangThai DEFAULT N'Đang bán' FOR TrangThai;

-- 3. Cập nhật luôn những dòng đang NULL cho đồng bộ
UPDATE SanPham SET TrangThai = N'Đang bán' WHERE TrangThai IS NULL;


-- Báo cao doanh thu

CREATE PROC sp_LayBaoCaoDoanhThu1
    @TuNgay DATETIME,
    @DenNgay DATETIME
AS
BEGIN
    SELECT 
        MaBan AS [Mã bàn], 
        MaHD AS [Mã hóa đơn], 
        NgayLap AS [Thời gian], 
        TongTien AS [Tổng tiền],
        TrangThai AS [Trạng thái],
        HinhThucThanhToan AS [PTTT] -- Giả sử cột phương thức thanh toán của b tên là PTTT
    FROM HoaDon 
    WHERE NgayLap >= @TuNgay AND NgayLap <= @DenNgay 
    AND TrangThai = N'Đã thanh toán'
END

--thêm cột trạng thái cho LoaiSP
ALTER TABLE LoaiSP ADD TrangThai NVARCHAR(50) DEFAULT N'Đang bán' WITH VALUES;



