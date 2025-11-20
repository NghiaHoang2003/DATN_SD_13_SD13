/* =============================================================
   PROJECT: QUẢN LÝ CHI TIÊU CÁ NHÂN (SD13)
   DATABASE SCRIPT - FINAL VERSION
   ============================================================= */

-- 1. TẠO DATABASE
CREATE DATABASE QuanLyChiTieu_SD13_Database;
GO

USE QuanLyChiTieu_SD13_Database;
GO

/* =============================================================
   PHẦN 1: CÁC BẢNG DANH MỤC GỐC (LEVEL 0)
   Không phụ thuộc vào bảng nào khác.
   ============================================================= */

-- Bảng: Tiền Tệ
CREATE TABLE TienTe (
    MaTienID CHAR(3) PRIMARY KEY, -- Ví dụ: VND, USD
    TenTienTe NVARCHAR(50) NOT NULL,
    KyHieu NVARCHAR(5) NOT NULL
);
GO

-- Thêm dữ liệu mẫu cho Tiền Tệ
INSERT INTO TienTe (MaTienID, TenTienTe, KyHieu) VALUES 
('VND', N'Việt Nam Đồng', N'₫'),
('USD', N'Đô la Mỹ', N'$');
GO

-- Bảng: Người Dùng
CREATE TABLE NguoiDung (
    NguoiDungID INT PRIMARY KEY IDENTITY(1,1),
    HoTen NVARCHAR(100) NOT NULL,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    MatKhau NVARCHAR(MAX) NOT NULL,
    AnhDaiDien NVARCHAR(MAX) NULL,
    NgaySinh DATE NULL,
    GioiTinh TINYINT NULL,
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    TrangThai TINYINT NOT NULL DEFAULT 1, -- 1=Hoạt động
    VaiTro TINYINT NOT NULL DEFAULT 0     -- 0=User, 1=Admin
);
GO

/* =============================================================
   PHẦN 2: CÁC BẢNG CON CẤP 1 (LEVEL 1)
   Phụ thuộc vào NguoiDung hoặc TienTe.
   ============================================================= */

-- Bảng: Cài Đặt (Quan hệ 1-1 với Người Dùng)
CREATE TABLE CaiDat (
    NguoiDungID INT PRIMARY KEY, -- PK vừa là FK
    MauSac TINYINT NOT NULL DEFAULT 0,
    HienThiThongBao BIT NOT NULL DEFAULT 1,
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_CaiDat_NguoiDung FOREIGN KEY (NguoiDungID) 
        REFERENCES NguoiDung(NguoiDungID) ON DELETE CASCADE
);
GO

-- Bảng: Ví Tiền
CREATE TABLE ViTien (
    ViTienID INT PRIMARY KEY IDENTITY(1,1),
    NguoiDungID INT NOT NULL,
    TenVi NVARCHAR(100) NOT NULL,
    SoDu DECIMAL(18, 2) NOT NULL DEFAULT 0,
    LoaiVi TINYINT NOT NULL DEFAULT 1, -- 1=Tiền mặt, 2=NH...
    MaTienID CHAR(3) NOT NULL DEFAULT 'VND',
    VaiTro TINYINT NOT NULL DEFAULT 0,

    CONSTRAINT FK_ViTien_NguoiDung FOREIGN KEY (NguoiDungID) 
        REFERENCES NguoiDung(NguoiDungID) ON DELETE CASCADE,
    CONSTRAINT FK_ViTien_TienTe FOREIGN KEY (MaTienID) 
        REFERENCES TienTe(MaTienID)
);
GO

-- Bảng: Danh Mục
CREATE TABLE DanhMuc (
    DanhMucID INT PRIMARY KEY IDENTITY(1,1),
    NguoiDungID INT NOT NULL,
    TenDanhMuc NVARCHAR(100) NOT NULL,
    Loai TINYINT NOT NULL, -- 1=Chi, 2=Thu
    BieuTuong NVARCHAR(100) NULL,
    MoTa NVARCHAR(255) NULL,
    MauSac NVARCHAR(10) NULL,

    CONSTRAINT FK_DanhMuc_NguoiDung FOREIGN KEY (NguoiDungID) 
        REFERENCES NguoiDung(NguoiDungID) 
        -- Không Cascade, xử lý bằng logic nghiệp vụ
);
GO

-- Bảng: Mục Tiêu Tài Chính
CREATE TABLE MucTieuTaiChinh (
    MucTieuID INT PRIMARY KEY IDENTITY(1,1),
    NguoiDungID INT NOT NULL,
    TenMucTieu NVARCHAR(100) NOT NULL,
    SoTienMucTieu DECIMAL(18, 2) NOT NULL,
    SoTienDaDat DECIMAL(18, 2) NOT NULL DEFAULT 0,
    HanHoanThanh DATE NULL,
    TrangThai TINYINT NOT NULL DEFAULT 1,

    CONSTRAINT FK_MucTieu_NguoiDung FOREIGN KEY (NguoiDungID) 
        REFERENCES NguoiDung(NguoiDungID) ON DELETE CASCADE
);
GO

-- Bảng: Lịch Sử Đăng Nhập
CREATE TABLE LichSuDangNhap (
    LichSuID INT PRIMARY KEY IDENTITY(1,1),
    NguoiDungID INT NOT NULL,
    ThoiGianDangNhap DATETIME NOT NULL DEFAULT GETDATE(),
    TenThietBiDN NVARCHAR(255) NULL,
    DiaChiIP NVARCHAR(50) NULL,

    CONSTRAINT FK_LichSu_NguoiDung FOREIGN KEY (NguoiDungID) 
        REFERENCES NguoiDung(NguoiDungID) ON DELETE CASCADE
);
GO

-- Bảng: Thông Báo
CREATE TABLE ThongBao (
    ThongBaoID INT PRIMARY KEY IDENTITY(1,1),
    NguoiDungID INT NOT NULL,
    NoiDung NVARCHAR(500) NOT NULL,
    LoaiThongBao TINYINT NOT NULL,
    NgayGui DATETIME NOT NULL DEFAULT GETDATE(),
    DaDoc BIT NOT NULL DEFAULT 0,

    CONSTRAINT FK_ThongBao_NguoiDung FOREIGN KEY (NguoiDungID) 
        REFERENCES NguoiDung(NguoiDungID) ON DELETE CASCADE
);
GO

/* =============================================================
   PHẦN 3: CÁC BẢNG NGHIỆP VỤ CẤP 2 (LEVEL 2)
   Phụ thuộc vào DanhMuc, ViTien...
   ============================================================= */

-- Bảng: Ngân Sách
CREATE TABLE NganSach (
    NganSachID INT PRIMARY KEY IDENTITY(1,1),
    NguoiDungID INT NOT NULL,
    DanhMucID INT NOT NULL,
    SoTienToiDa DECIMAL(18, 2) NOT NULL,
    Thang TINYINT NOT NULL,
    Nam INT NOT NULL,
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    TrangThai TINYINT NOT NULL DEFAULT 1,

    CONSTRAINT FK_NganSach_NguoiDung FOREIGN KEY (NguoiDungID) 
        REFERENCES NguoiDung(NguoiDungID),
    CONSTRAINT FK_NganSach_DanhMuc FOREIGN KEY (DanhMucID) 
        REFERENCES DanhMuc(DanhMucID) 
        ON DELETE NO ACTION -- QUAN TRỌNG: Chặn xóa danh mục nếu đang có ngân sách
);
GO

-- Bảng: Giao Dịch (Trái tim của hệ thống)
CREATE TABLE GiaoDich (
    GiaoDichID INT PRIMARY KEY IDENTITY(1,1),
    NguoiDungID INT NOT NULL,
    ViTienID INT NOT NULL,
    DanhMucID INT NOT NULL,
    SoTien DECIMAL(18, 2) NOT NULL,
    Loai TINYINT NOT NULL, -- 1=Chi, 2=Thu
    NgayGiaoDich DATETIME NOT NULL,
    GhiChu NVARCHAR(500) NULL,
    HinhAnhHoaDon NVARCHAR(MAX) NULL,
    DinhKy BIT NOT NULL DEFAULT 0, -- 0=Thủ công, 1=Tự động

    CONSTRAINT FK_GiaoDich_NguoiDung FOREIGN KEY (NguoiDungID) REFERENCES NguoiDung(NguoiDungID),
    CONSTRAINT FK_GiaoDich_ViTien FOREIGN KEY (ViTienID) REFERENCES ViTien(ViTienID),
    CONSTRAINT FK_GiaoDich_DanhMuc FOREIGN KEY (DanhMucID) REFERENCES DanhMuc(DanhMucID),
    CONSTRAINT CHK_GiaoDich_SoTien CHECK (SoTien > 0)
);
GO

-- Bảng: Thu Nhập Định Kỳ (Template tự động)
CREATE TABLE ThuNhapDinhKy (
    ThuNhapID INT PRIMARY KEY IDENTITY(1,1),
    NguoiDungID INT NOT NULL,
    ViTienID INT NOT NULL,
    DanhMucID INT NOT NULL,
    SoTien DECIMAL(18, 2) NOT NULL,
    ChuKy TINYINT NOT NULL,
    NgayBatDau DATE NOT NULL,
    NgayKetThuc DATE NULL,
    TrangThai TINYINT NOT NULL DEFAULT 1,

    CONSTRAINT FK_ThuNhapDinhKy_NguoiDung FOREIGN KEY (NguoiDungID) REFERENCES NguoiDung(NguoiDungID) ON DELETE CASCADE,
    CONSTRAINT FK_ThuNhapDinhKy_ViTien FOREIGN KEY (ViTienID) REFERENCES ViTien(ViTienID),
    CONSTRAINT FK_ThuNhapDinhKy_DanhMuc FOREIGN KEY (DanhMucID) REFERENCES DanhMuc(DanhMucID)
);
GO

-- Bảng: Chi Tiêu Định Kỳ (Template tự động)
CREATE TABLE ChiTieuDinhKy (
    ChiTieuID INT PRIMARY KEY IDENTITY(1,1),
    NguoiDungID INT NOT NULL,
    ViTienID INT NOT NULL,
    DanhMucID INT NOT NULL,
    SoTien DECIMAL(18, 2) NOT NULL,
    ChuKy TINYINT NOT NULL,
    NgayBatDau DATE NOT NULL,
    NgayKetThuc DATE NULL,
    TrangThai TINYINT NOT NULL DEFAULT 1,

    CONSTRAINT FK_ChiTieuDinhKy_NguoiDung FOREIGN KEY (NguoiDungID) REFERENCES NguoiDung(NguoiDungID) ON DELETE CASCADE,
    CONSTRAINT FK_ChiTieuDinhKy_ViTien FOREIGN KEY (ViTienID) REFERENCES ViTien(ViTienID),
    CONSTRAINT FK_ChiTieuDinhKy_DanhMuc FOREIGN KEY (DanhMucID) REFERENCES DanhMuc(DanhMucID)
);
GO

