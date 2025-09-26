CREATE DATABASE QuanLySinhVien;
GO

USE QuanLySinhVien;
GO

CREATE TABLE LopHoc (
    MaLop VARCHAR(10) PRIMARY KEY,        
    TenLop NVARCHAR(100) NOT NULL,        
    Khoa NVARCHAR(100) NOT NULL,           
    NamNhapHoc INT CHECK (NamNhapHoc >= 2000 AND NamNhapHoc <= YEAR(GETDATE())) 
);
CREATE TABLE SinhVien (
    MaSV VARCHAR(10) PRIMARY KEY,         
    HoTen NVARCHAR(100) NOT NULL,         
    NgaySinh DATE NOT NULL,                
    GioiTinh NVARCHAR(10) CHECK (GioiTinh IN (N'Nam', N'Nữ')), 
    DiaChi NVARCHAR(255),                  
    MaLop VARCHAR(10) NOT NULL,            
    FOREIGN KEY (MaLop) REFERENCES LopHoc(MaLop) ON DELETE CASCADE
);
CREATE TABLE MonHoc (
    MaMon VARCHAR(10) PRIMARY KEY,         
    TenMon NVARCHAR(100) NOT NULL,         
    SoTinChi INT CHECK (SoTinChi > 0),     
    HocKy INT CHECK (HocKy BETWEEN 1 AND 8) 
);
CREATE TABLE KetQua (
    MaSV VARCHAR(10),
    MaMon VARCHAR(10),
    Diem FLOAT CHECK (Diem BETWEEN 0 AND 10),
    PRIMARY KEY (MaSV, MaMon),
    FOREIGN KEY (MaSV) REFERENCES SinhVien(MaSV) ON DELETE CASCADE,
    FOREIGN KEY (MaMon) REFERENCES MonHoc(MaMon) ON DELETE CASCADE
);