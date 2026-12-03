/*
    CAI DAT MOI DATABASE QUAN LY CUA HANG DIEN THOAI
    LUU Y: Moi lan chay script nay, database QuanLyCuaHangDienThoai hien co se bi xoa va tao lai.
    Toan bo du lieu cu trong database nay se mat. Hay sao luu truoc neu can giu du lieu.
*/
USE master;
GO
IF DB_ID(N'QuanLyCuaHangDienThoai') IS NOT NULL
BEGIN
    ALTER DATABASE QuanLyCuaHangDienThoai SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyCuaHangDienThoai;
END;
GO
CREATE DATABASE QuanLyCuaHangDienThoai;
GO

USE QuanLyCuaHangDienThoai;
GO

CREATE TABLE dbo.KhachHang
(
    MaKhachHang INT IDENTITY(1000000,1) NOT NULL PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SoDienThoai NVARCHAR(15) NOT NULL,
    DiaChi NVARCHAR(200) NULL,
    CONSTRAINT UQ_KhachHang_SoDienThoai UNIQUE (SoDienThoai)
);
GO

CREATE TABLE dbo.DienThoai
(
    MaDienThoai INT IDENTITY(1000000,1) NOT NULL PRIMARY KEY,
    TenDienThoai NVARCHAR(150) NOT NULL,
    Hang NVARCHAR(100) NOT NULL,
    MauSac NVARCHAR(50) NOT NULL,
    RAM NVARCHAR(20) NOT NULL,
    BoNhoTrong NVARCHAR(20) NOT NULL,
    GiaNhap DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (GiaNhap >= 0),
    GiaBan DECIMAL(18,2) NOT NULL CHECK (GiaBan > 0),
    SoLuong INT NOT NULL DEFAULT 0 CHECK (SoLuong >= 0),
    TonToiThieu INT NOT NULL DEFAULT 0 CHECK (TonToiThieu >= 0),
    BaoHanhThang INT NOT NULL DEFAULT 12 CHECK (BaoHanhThang >= 0),
    DuongDanAnh NVARCHAR(500) NULL
);
GO
CREATE UNIQUE INDEX UX_DienThoai_CauHinh ON dbo.DienThoai(TenDienThoai, MauSac, RAM, BoNhoTrong);
GO

CREATE TABLE dbo.HoaDon
(
    MaHoaDon INT IDENTITY(1000000,1) NOT NULL PRIMARY KEY,
    MaKhachHang INT NOT NULL,
    NgayLap DATETIME NOT NULL DEFAULT GETDATE(),
    TongTien DECIMAL(18,2) NOT NULL CHECK (TongTien >= 0),
    CONSTRAINT FK_HoaDon_KhachHang FOREIGN KEY (MaKhachHang)
        REFERENCES dbo.KhachHang(MaKhachHang)
);
GO

CREATE TABLE dbo.ChiTietHoaDon
(
    MaHoaDon INT NOT NULL,
    MaDienThoai INT NOT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGia DECIMAL(18,2) NOT NULL CHECK (DonGia > 0),
    ThanhTien DECIMAL(18,2) NOT NULL CHECK (ThanhTien >= 0),
    CONSTRAINT PK_ChiTietHoaDon PRIMARY KEY (MaHoaDon, MaDienThoai),
    CONSTRAINT FK_ChiTietHoaDon_HoaDon FOREIGN KEY (MaHoaDon)
        REFERENCES dbo.HoaDon(MaHoaDon),
    CONSTRAINT FK_ChiTietHoaDon_DienThoai FOREIGN KEY (MaDienThoai)
        REFERENCES dbo.DienThoai(MaDienThoai)
);
GO

CREATE TABLE dbo.NhaCungCap
(
    MaNCC INT IDENTITY(1000000,1) NOT NULL PRIMARY KEY,
    TenNCC NVARCHAR(150) NOT NULL,
    SDT NVARCHAR(15) NOT NULL,
    Email NVARCHAR(120) NULL,
    DiaChi NVARCHAR(200) NULL,
    TrangThai BIT NOT NULL DEFAULT 1,
    CONSTRAINT UQ_NhaCungCap_SDT UNIQUE (SDT)
);
GO

CREATE TABLE dbo.TaiKhoan
(
    TenDangNhap NVARCHAR(50) NOT NULL PRIMARY KEY,
    MatKhauHash VARBINARY(64) NULL,
    Salt VARBINARY(32) NULL,
    HoTen NVARCHAR(100) NOT NULL,
    VaiTro NVARCHAR(50) NOT NULL,
    TrangThai BIT NOT NULL DEFAULT 1,
    NgayTao DATETIME NOT NULL DEFAULT GETDATE()
);
GO

CREATE TABLE dbo.VatTu
(
    MaVT INT IDENTITY(1000000,1) NOT NULL PRIMARY KEY,
    TenVT NVARCHAR(150) NOT NULL,
    DonViTinh NVARCHAR(30) NOT NULL,
    DonGiaNhap DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (DonGiaNhap >= 0),
    TonToiThieu INT NOT NULL DEFAULT 0 CHECK (TonToiThieu >= 0),
    SoLuongDau INT NOT NULL DEFAULT 0 CHECK (SoLuongDau >= 0),
    TrangThai BIT NOT NULL DEFAULT 1,
    GhiChu NVARCHAR(250) NULL,
    CONSTRAINT UQ_VatTu_TenVT UNIQUE (TenVT)
);
GO

CREATE TABLE dbo.PhieuNhap
(
    MaPN INT IDENTITY(1000000,1) NOT NULL PRIMARY KEY,
    MaNCC INT NOT NULL,
    TenDangNhap NVARCHAR(50) NOT NULL,
    NgayNhap DATETIME NOT NULL DEFAULT GETDATE(),
    TongTien DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (TongTien >= 0),
    GhiChu NVARCHAR(250) NULL,
    CONSTRAINT FK_PhieuNhap_NhaCungCap FOREIGN KEY (MaNCC)
        REFERENCES dbo.NhaCungCap(MaNCC),
    CONSTRAINT FK_PhieuNhap_TaiKhoan FOREIGN KEY (TenDangNhap)
        REFERENCES dbo.TaiKhoan(TenDangNhap)
);
GO

-- Một dòng phiếu nhập chỉ tham chiếu một loại hàng: điện thoại hoặc vật tư.
CREATE TABLE dbo.ChiTietPhieuNhap
(
    MaCTPN INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MaPN INT NOT NULL,
    MaVT INT NULL,
    MaDienThoai INT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGiaNhap DECIMAL(18,2) NOT NULL CHECK (DonGiaNhap >= 0),
    ThanhTien AS (CONVERT(DECIMAL(18,2), SoLuong * DonGiaNhap)) PERSISTED,
    CONSTRAINT CK_ChiTietPhieuNhap_MatHang CHECK
        ((MaVT IS NOT NULL AND MaDienThoai IS NULL) OR (MaVT IS NULL AND MaDienThoai IS NOT NULL)),
    CONSTRAINT FK_ChiTietPhieuNhap_PhieuNhap FOREIGN KEY (MaPN)
        REFERENCES dbo.PhieuNhap(MaPN),
    CONSTRAINT FK_ChiTietPhieuNhap_VatTu FOREIGN KEY (MaVT)
        REFERENCES dbo.VatTu(MaVT),
    CONSTRAINT FK_ChiTietPhieuNhap_DienThoai FOREIGN KEY (MaDienThoai)
        REFERENCES dbo.DienThoai(MaDienThoai)
);
GO
CREATE UNIQUE INDEX UX_ChiTietPhieuNhap_VatTu ON dbo.ChiTietPhieuNhap(MaPN, MaVT) WHERE MaVT IS NOT NULL;
CREATE UNIQUE INDEX UX_ChiTietPhieuNhap_DienThoai ON dbo.ChiTietPhieuNhap(MaPN, MaDienThoai) WHERE MaDienThoai IS NOT NULL;
GO

CREATE TABLE dbo.PhieuXuat
(
    MaPX INT IDENTITY(1000000,1) NOT NULL PRIMARY KEY,
    TenDangNhap NVARCHAR(50) NOT NULL,
    NgayXuat DATETIME NOT NULL DEFAULT GETDATE(),
    NguoiNhan NVARCHAR(100) NULL,
    LyDo NVARCHAR(150) NOT NULL,
    GhiChu NVARCHAR(250) NULL,
    CONSTRAINT FK_PhieuXuat_TaiKhoan FOREIGN KEY (TenDangNhap)
        REFERENCES dbo.TaiKhoan(TenDangNhap)
);
GO

-- Phiếu xuất có thể ghi nhận cả điện thoại, phụ kiện và cáp sạc tặng kèm.
CREATE TABLE dbo.ChiTietPhieuXuat
(
    MaCTPX INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MaPX INT NOT NULL,
    MaVT INT NULL,
    MaDienThoai INT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGiaXuat DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (DonGiaXuat >= 0),
    ThanhTien AS (CONVERT(DECIMAL(18,2), SoLuong * DonGiaXuat)) PERSISTED,
    CONSTRAINT CK_ChiTietPhieuXuat_MatHang CHECK
        ((MaVT IS NOT NULL AND MaDienThoai IS NULL) OR (MaVT IS NULL AND MaDienThoai IS NOT NULL)),
    CONSTRAINT FK_ChiTietPhieuXuat_PhieuXuat FOREIGN KEY (MaPX)
        REFERENCES dbo.PhieuXuat(MaPX),
    CONSTRAINT FK_ChiTietPhieuXuat_VatTu FOREIGN KEY (MaVT)
        REFERENCES dbo.VatTu(MaVT),
    CONSTRAINT FK_ChiTietPhieuXuat_DienThoai FOREIGN KEY (MaDienThoai)
        REFERENCES dbo.DienThoai(MaDienThoai)
);
GO
CREATE UNIQUE INDEX UX_ChiTietPhieuXuat_VatTu ON dbo.ChiTietPhieuXuat(MaPX, MaVT) WHERE MaVT IS NOT NULL;
CREATE UNIQUE INDEX UX_ChiTietPhieuXuat_DienThoai ON dbo.ChiTietPhieuXuat(MaPX, MaDienThoai) WHERE MaDienThoai IS NOT NULL;
GO

-- View gom ton kho dien thoai va phu kien.
CREATE VIEW dbo.TonKho
AS
WITH NhapDienThoai AS
(
    SELECT MaDienThoai, SUM(SoLuong) AS TongNhap
    FROM dbo.ChiTietPhieuNhap
    WHERE MaDienThoai IS NOT NULL
    GROUP BY MaDienThoai
),
XuatDienThoai AS
(
    SELECT MaDienThoai, SUM(SoLuong) AS TongXuat
    FROM dbo.ChiTietPhieuXuat
    WHERE MaDienThoai IS NOT NULL
    GROUP BY MaDienThoai
),
BanDienThoai AS
(
    SELECT MaDienThoai, SUM(SoLuong) AS TongBan
    FROM dbo.ChiTietHoaDon
    GROUP BY MaDienThoai
),
NhapVatTu AS
(
    SELECT MaVT, SUM(SoLuong) AS TongNhap
    FROM dbo.ChiTietPhieuNhap
    WHERE MaVT IS NOT NULL
    GROUP BY MaVT
),
XuatVatTu AS
(
    SELECT MaVT, SUM(SoLuong) AS TongXuat
    FROM dbo.ChiTietPhieuXuat
    WHERE MaVT IS NOT NULL
    GROUP BY MaVT
)
SELECT
    N'Điện thoại' AS LoaiHang,
    dt.MaDienThoai,
    CAST(NULL AS INT) AS MaVT,
    RIGHT('00000000' + CONVERT(VARCHAR(8), dt.MaDienThoai), 8) AS MaHienThi,
    dt.TenDienThoai AS TenHang,
    dt.MauSac,
    dt.RAM,
    dt.BoNhoTrong,
    N'Cái' AS DonViTinh,
    dt.SoLuong - ISNULL(nd.TongNhap, 0) + ISNULL(xd.TongXuat, 0) + ISNULL(bd.TongBan, 0) AS SoLuongDau,
    ISNULL(nd.TongNhap, 0) AS TongNhap,
    ISNULL(xd.TongXuat, 0) + ISNULL(bd.TongBan, 0) AS TongXuat,
    dt.SoLuong AS SoLuongTon,
    dt.TonToiThieu,
    CASE WHEN dt.SoLuong = 0 THEN N'Hết hàng'
         WHEN dt.SoLuong <= dt.TonToiThieu THEN N'Sắp hết'
         ELSE N'Đủ hàng' END AS TinhTrang,
    dt.GiaNhap AS DonGiaNhap,
    CAST(1 AS BIT) AS TrangThai
FROM dbo.DienThoai dt
LEFT JOIN NhapDienThoai nd ON nd.MaDienThoai=dt.MaDienThoai
LEFT JOIN XuatDienThoai xd ON xd.MaDienThoai=dt.MaDienThoai
LEFT JOIN BanDienThoai bd ON bd.MaDienThoai=dt.MaDienThoai
UNION ALL
SELECT
    N'Phụ kiện' AS LoaiHang,
    CAST(NULL AS INT) AS MaDienThoai,
    vt.MaVT,
    RIGHT('00000000' + CONVERT(VARCHAR(8), vt.MaVT), 8) AS MaHienThi,
    vt.TenVT AS TenHang,
    CAST(NULL AS NVARCHAR(50)) AS MauSac,
    CAST(NULL AS NVARCHAR(20)) AS RAM,
    CAST(NULL AS NVARCHAR(20)) AS BoNhoTrong,
    vt.DonViTinh,
    vt.SoLuongDau,
    ISNULL(nv.TongNhap, 0) AS TongNhap,
    ISNULL(xv.TongXuat, 0) AS TongXuat,
    vt.SoLuongDau + ISNULL(nv.TongNhap, 0) - ISNULL(xv.TongXuat, 0) AS SoLuongTon,
    vt.TonToiThieu,
    CASE WHEN vt.SoLuongDau + ISNULL(nv.TongNhap, 0) - ISNULL(xv.TongXuat, 0) <= 0 THEN N'Hết hàng'
         WHEN vt.SoLuongDau + ISNULL(nv.TongNhap, 0) - ISNULL(xv.TongXuat, 0) <= vt.TonToiThieu THEN N'Sắp hết'
         ELSE N'Đủ hàng' END AS TinhTrang,
    vt.DonGiaNhap,
    vt.TrangThai
FROM dbo.VatTu vt
LEFT JOIN NhapVatTu nv ON nv.MaVT=vt.MaVT
LEFT JOIN XuatVatTu xv ON xv.MaVT=vt.MaVT;
GO

-- Moi dong DienThoai la mot phien ban mau/RAM/bo nho rieng. TonToiThieu duoc dat rieng cho tung phien ban.
INSERT INTO dbo.DienThoai(TenDienThoai, Hang, MauSac, RAM, BoNhoTrong, GiaNhap, GiaBan, SoLuong, TonToiThieu, BaoHanhThang)
VALUES
(N'iPhone 15', N'Apple', N'Đen', N'6GB', N'128GB', 14500000, 17990000, 10, 2, 12),
(N'iPhone 15', N'Apple', N'Hồng', N'6GB', N'128GB', 14500000, 17990000, 4, 1, 12),
(N'iPhone 15 Pro', N'Apple', N'Titan tự nhiên', N'8GB', N'256GB', 22000000, 25990000, 5, 1, 12),
(N'Samsung Galaxy S24', N'Samsung', N'Xám', N'8GB', N'256GB', 15000000, 18990000, 8, 2, 12),
(N'Samsung Galaxy A55', N'Samsung', N'Xanh dương', N'8GB', N'128GB', 6500000, 8990000, 15, 3, 12),
(N'Xiaomi 14T', N'Xiaomi', N'Titan đen', N'12GB', N'256GB', 8500000, 11990000, 12, 2, 18),
(N'OPPO Reno12', N'OPPO', N'Bạc', N'12GB', N'256GB', 7000000, 9990000, 9, 2, 12),
(N'Vivo V40', N'Vivo', N'Tím', N'12GB', N'256GB', 7800000, 10990000, 7, 2, 12),
(N'Realme 13 Pro', N'Realme', N'Vàng', N'8GB', N'256GB', 6800000, 9490000, 6, 1, 12);
GO

INSERT INTO dbo.KhachHang(HoTen, SoDienThoai, DiaChi)
VALUES
(N'Trần Tuấn Kiệt', N'0915832047', N'Bắc Ninh'),
(N'Trần Văn Thọ', N'0982674513', N'Hà Nội'),
(N'Lưu Mạnh Toàn', N'0906348271', N'Bắc Giang'),
(N'Nguyễn Hoàng Nam', N'0971425863', N'Hải Phòng'),
(N'Phạm Minh Anh', N'0938251704', N'Hà Nội'),
(N'Lê Quốc Bảo', N'0967314825', N'Bắc Ninh'),
(N'Đỗ Thanh Tùng', N'0942586137', N'Thái Nguyên'),
(N'Vũ Thị Lan', N'0927461850', N'Hưng Yên'),
(N'Hoàng Gia Huy', N'0884137296', N'Hải Dương'),
(N'Bùi Ngọc Hà', N'0859263147', N'Hà Nội');
GO

INSERT INTO dbo.NhaCungCap(TenNCC, SDT, Email, DiaChi, TrangThai)
VALUES
(N'Công ty Phụ kiện Sao Việt', N'0912000101', N'saoviet@example.com', N'Hà Nội', 1),
(N'Nhà phân phối Minh Phát', N'0912000102', N'minhphat@example.com', N'Bắc Ninh', 1),
(N'Điện tử Thành Công', N'0912000103', N'thanhcong@example.com', N'Hải Phòng', 1);
GO

-- Tran Van Tho la nguoi quan ly kho.
INSERT INTO dbo.TaiKhoan(TenDangNhap, HoTen, VaiTro, TrangThai)
VALUES
(N'tho.kho', N'Trần Văn Thọ', N'Quản lý kho', 1),
(N'kiet.kho', N'Trần Tuấn Kiệt', N'Nhân viên kho', 1),
(N'toan.kho', N'Lưu Mạnh Toàn', N'Nhân viên kho', 1);
GO

INSERT INTO dbo.VatTu(TenVT, DonViTinh, DonGiaNhap, TonToiThieu, SoLuongDau, TrangThai, GhiChu)
VALUES
(N'Ốp lưng silicon', N'Cái', 25000, 10, 10, 1, N'Ốp lưng điện thoại'),
(N'Kính cường lực', N'Miếng', 15000, 10, 1, 1, N'Kính bảo vệ màn hình'),
(N'Cáp sạc USB-C', N'Sợi', 60000, 10, 80, 1, N'Cáp sạc tặng kèm một sợi cho mỗi điện thoại bán ra'),
(N'Củ sạc 20W', N'Cái', 90000, 5, 0, 1, N'Củ sạc nhanh'),
(N'Tai nghe Bluetooth', N'Cái', 220000, 3, 0, 1, N'Tai nghe không dây'),
(N'Giá đỡ điện thoại', N'Cái', 40000, 5, 0, 1, N'Phụ kiện để bàn'),
(N'Khay SIM', N'Cái', 12000, 5, 0, 1, N'Linh kiện thay thế');
GO

-- Tao phieu nhap mau cho ca dien thoai va phu kien.
DECLARE @MaNCC INT = (SELECT TOP 1 MaNCC FROM dbo.NhaCungCap ORDER BY MaNCC);
DECLARE @TenDangNhap NVARCHAR(50) = N'tho.kho';
DECLARE @MaPN INT;
DECLARE @MaPX INT;
DECLARE @MaDienThoai INT = (SELECT TOP 1 MaDienThoai FROM dbo.DienThoai WHERE TenDienThoai=N'iPhone 15' AND MauSac=N'Đen');
DECLARE @MaCapSac INT = (SELECT TOP 1 MaVT FROM dbo.VatTu WHERE TenVT=N'Cáp sạc USB-C');

INSERT INTO dbo.PhieuNhap(MaNCC, TenDangNhap, NgayNhap, TongTien, GhiChu)
VALUES (@MaNCC, @TenDangNhap, GETDATE(), 2300000, N'Phiếu nhập hàng mẫu gồm điện thoại và phụ kiện');
SET @MaPN = CONVERT(INT, SCOPE_IDENTITY());

INSERT INTO dbo.ChiTietPhieuNhap(MaPN, MaDienThoai, SoLuong, DonGiaNhap)
VALUES (@MaPN, @MaDienThoai, 2, 14500000);
UPDATE dbo.DienThoai SET SoLuong=SoLuong+2, GiaNhap=14500000 WHERE MaDienThoai=@MaDienThoai;

INSERT INTO dbo.ChiTietPhieuNhap(MaPN, MaVT, SoLuong, DonGiaNhap)
SELECT @MaPN, vt.MaVT, ds.SoLuong, ds.DonGia
FROM (VALUES
    (N'Ốp lưng silicon', 50, CAST(25000 AS DECIMAL(18,2))),
    (N'Kính cường lực', 60, CAST(15000 AS DECIMAL(18,2))),
    (N'Cáp sạc USB-C', 10, CAST(60000 AS DECIMAL(18,2)))
) AS ds(TenVT, SoLuong, DonGia)
INNER JOIN dbo.VatTu AS vt ON vt.TenVT = ds.TenVT;

-- Cap nhat gia nhap tong tren phieu nhap mau theo cac dong da ghi.
UPDATE dbo.PhieuNhap
SET TongTien = (SELECT SUM(ThanhTien) FROM dbo.ChiTietPhieuNhap WHERE MaPN=@MaPN)
WHERE MaPN=@MaPN;

INSERT INTO dbo.PhieuXuat(TenDangNhap, NgayXuat, NguoiNhan, LyDo, GhiChu)
VALUES (@TenDangNhap, GETDATE(), N'Quầy bán hàng', N'Xuất phụ kiện bán lẻ', N'Phiếu xuất mẫu');
SET @MaPX = CONVERT(INT, SCOPE_IDENTITY());

INSERT INTO dbo.ChiTietPhieuXuat(MaPX, MaVT, SoLuong, DonGiaXuat)
SELECT @MaPX, vt.MaVT, ds.SoLuong, ds.DonGia
FROM (VALUES
    (N'Ốp lưng silicon', 5, CAST(35000 AS DECIMAL(18,2))),
    (N'Kính cường lực', 8, CAST(25000 AS DECIMAL(18,2)))
) AS ds(TenVT, SoLuong, DonGia)
INNER JOIN dbo.VatTu AS vt ON vt.TenVT = ds.TenVT;
GO

-- Lich su mua hang mau cua khach hang de kiem tra tab Lich su mua hang.
DECLARE @MaCapSacMau INT = (SELECT TOP 1 MaVT FROM dbo.VatTu WHERE TenVT=N'Cáp sạc USB-C');
DECLARE @MaKhachHangKiet INT = (SELECT TOP 1 MaKhachHang FROM dbo.KhachHang WHERE HoTen=N'Trần Tuấn Kiệt');
DECLARE @MaKhachHangToan INT = (SELECT TOP 1 MaKhachHang FROM dbo.KhachHang WHERE HoTen=N'Lưu Mạnh Toàn');
DECLARE @MaIPhoneBan INT = (SELECT TOP 1 MaDienThoai FROM dbo.DienThoai WHERE TenDienThoai=N'iPhone 15' AND MauSac=N'Đen');
DECLARE @MaSamsungBan INT = (SELECT TOP 1 MaDienThoai FROM dbo.DienThoai WHERE TenDienThoai=N'Samsung Galaxy A55' AND MauSac=N'Xanh dương');
DECLARE @MaXiaomiBan INT = (SELECT TOP 1 MaDienThoai FROM dbo.DienThoai WHERE TenDienThoai=N'Xiaomi 14T' AND MauSac=N'Titan đen');
DECLARE @MaHDMau INT;
DECLARE @MaPhieuXuatCap INT;
DECLARE @TongTienMau DECIMAL(18,2);

-- Hoa don thu nhat: khach mua iPhone va Samsung.
SELECT @TongTienMau = SUM(GiaBan)
FROM dbo.DienThoai WHERE MaDienThoai IN (@MaIPhoneBan, @MaSamsungBan);
INSERT INTO dbo.HoaDon(MaKhachHang, NgayLap, TongTien)
VALUES (@MaKhachHangKiet, DATEADD(DAY, -2, GETDATE()), @TongTienMau);
SET @MaHDMau = CONVERT(INT, SCOPE_IDENTITY());
INSERT INTO dbo.ChiTietHoaDon(MaHoaDon, MaDienThoai, SoLuong, DonGia, ThanhTien)
SELECT @MaHDMau, MaDienThoai, 1, GiaBan, GiaBan
FROM dbo.DienThoai WHERE MaDienThoai IN (@MaIPhoneBan, @MaSamsungBan);
UPDATE dbo.DienThoai SET SoLuong=SoLuong-1 WHERE MaDienThoai IN (@MaIPhoneBan, @MaSamsungBan);
INSERT INTO dbo.PhieuXuat(TenDangNhap, NgayXuat, NguoiNhan, LyDo, GhiChu)
VALUES (N'tho.kho', DATEADD(DAY, -2, GETDATE()), N'Trần Tuấn Kiệt', N'Tặng cáp sạc theo hóa đơn', N'Tặng 2 cáp sạc kèm hóa đơn mẫu');
SET @MaPhieuXuatCap = CONVERT(INT, SCOPE_IDENTITY());
INSERT INTO dbo.ChiTietPhieuXuat(MaPX, MaVT, SoLuong, DonGiaXuat)
VALUES (@MaPhieuXuatCap, @MaCapSacMau, 2, 0);

-- Hoa don thu hai: khach mua Xiaomi.
SELECT @TongTienMau = GiaBan FROM dbo.DienThoai WHERE MaDienThoai=@MaXiaomiBan;
INSERT INTO dbo.HoaDon(MaKhachHang, NgayLap, TongTien)
VALUES (@MaKhachHangToan, DATEADD(DAY, -1, GETDATE()), @TongTienMau);
SET @MaHDMau = CONVERT(INT, SCOPE_IDENTITY());
INSERT INTO dbo.ChiTietHoaDon(MaHoaDon, MaDienThoai, SoLuong, DonGia, ThanhTien)
SELECT @MaHDMau, MaDienThoai, 1, GiaBan, GiaBan
FROM dbo.DienThoai WHERE MaDienThoai=@MaXiaomiBan;
UPDATE dbo.DienThoai SET SoLuong=SoLuong-1 WHERE MaDienThoai=@MaXiaomiBan;
INSERT INTO dbo.PhieuXuat(TenDangNhap, NgayXuat, NguoiNhan, LyDo, GhiChu)
VALUES (N'tho.kho', DATEADD(DAY, -1, GETDATE()), N'Lưu Mạnh Toàn', N'Tặng cáp sạc theo hóa đơn', N'Tặng 1 cáp sạc kèm hóa đơn mẫu');
SET @MaPhieuXuatCap = CONVERT(INT, SCOPE_IDENTITY());
INSERT INTO dbo.ChiTietPhieuXuat(MaPX, MaVT, SoLuong, DonGiaXuat)
VALUES (@MaPhieuXuatCap, @MaCapSacMau, 1, 0);
GO

SELECT N'Database QuanLyCuaHangDienThoai da duoc tao.' AS ThongBao;
SELECT * FROM dbo.TonKho ORDER BY LoaiHang, TenHang;
SELECT TenDangNhap, HoTen, VaiTro FROM dbo.TaiKhoan
ORDER BY CASE WHEN VaiTro=N'Quản lý kho' THEN 0 ELSE 1 END, HoTen;
SELECT SUM(SoLuong) AS TongDienThoaiTrongKho FROM dbo.DienThoai;
SELECT TenHang AS MatHang, SoLuongTon AS SoLuongCapSac FROM dbo.TonKho
WHERE LoaiHang=N'Phụ kiện' AND TenHang=N'Cáp sạc USB-C';
SELECT h.MaHoaDon, h.NgayLap, k.HoTen AS KhachHang, k.SoDienThoai, h.TongTien
FROM dbo.HoaDon h INNER JOIN dbo.KhachHang k ON h.MaKhachHang=k.MaKhachHang
ORDER BY h.MaHoaDon DESC;
GO
