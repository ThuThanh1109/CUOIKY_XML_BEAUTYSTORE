-- Chạy toàn bộ trong SQL Server Management Studio (SSMS).
USE master;
GO
IF DB_ID(N'dbQUANLYMYPHAM') IS NULL CREATE DATABASE dbQUANLYMYPHAM;
GO
USE dbQUANLYMYPHAM;
GO
IF OBJECT_ID('dbo.NguoiDung','U') IS NULL
BEGIN
CREATE TABLE NguoiDung(MaND int IDENTITY PRIMARY KEY, TenDangNhap nvarchar(50) NOT NULL UNIQUE, MatKhauHash varbinary(32) NOT NULL, HoTen nvarchar(100) NOT NULL, VaiTro nvarchar(20) NOT NULL CHECK(VaiTro IN(N'Admin',N'NhanVien')));
CREATE TABLE DanhMuc(MaDM int IDENTITY PRIMARY KEY, TenDM nvarchar(100) NOT NULL UNIQUE);
CREATE TABLE SanPham(MaSP nvarchar(20) PRIMARY KEY, TenSP nvarchar(150) NOT NULL, MaDM int NOT NULL REFERENCES DanhMuc(MaDM), ThuongHieu nvarchar(100) NOT NULL, DonGia decimal(18,0) NOT NULL CHECK(DonGia>0), TonKho int NOT NULL CHECK(TonKho>=0), HanSuDung date NOT NULL, HoatDong bit NOT NULL DEFAULT 1);
CREATE TABLE KhachHang(MaKH int IDENTITY PRIMARY KEY, HoTen nvarchar(100) NOT NULL, DienThoai nvarchar(20) NOT NULL UNIQUE);
CREATE TABLE HoaDon(MaHD int IDENTITY PRIMARY KEY, NgayLap datetime2 NOT NULL DEFAULT SYSDATETIME(), MaND int NOT NULL REFERENCES NguoiDung(MaND), MaKH int NULL REFERENCES KhachHang(MaKH), TongTien decimal(18,0) NOT NULL CHECK(TongTien>=0));
CREATE TABLE ChiTietHoaDon(MaHD int NOT NULL REFERENCES HoaDon(MaHD), MaSP nvarchar(20) NOT NULL REFERENCES SanPham(MaSP), SoLuong int NOT NULL CHECK(SoLuong>0), DonGia decimal(18,0) NOT NULL CHECK(DonGia>0), PRIMARY KEY(MaHD,MaSP));
INSERT NguoiDung(TenDangNhap,MatKhauHash,HoTen,VaiTro) VALUES
(N'admin',HASHBYTES('SHA2_256',N'Admin@123'),N'Quản trị viên',N'Admin'),
(N'nhanvien',HASHBYTES('SHA2_256',N'NhanVien@123'),N'Nhân viên bán hàng',N'NhanVien');
INSERT DanhMuc(TenDM) VALUES(N'Chăm sóc da'),(N'Trang điểm'),(N'Chăm sóc tóc'),(N'Chăm sóc cơ thể');
INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung) VALUES
(N'MP001',N'Sữa rửa mặt dịu nhẹ',1,N'Pure Skin',189000,30,DATEADD(month,24,CAST(GETDATE() AS date))),
(N'MP002',N'Kem chống nắng SPF 50',1,N'Sun Glow',259000,25,DATEADD(month,18,CAST(GETDATE() AS date))),
(N'MP003',N'Serum dưỡng ẩm HA',1,N'Pure Skin',320000,15,DATEADD(month,15,CAST(GETDATE() AS date))),
(N'MP004',N'Son môi lì màu hồng đất',2,N'Rose Studio',199000,20,DATEADD(month,24,CAST(GETDATE() AS date))),
(N'MP005',N'Phấn phủ kiềm dầu',2,N'Rose Studio',245000,4,DATEADD(month,12,CAST(GETDATE() AS date))),
(N'MP006',N'Dầu gội phục hồi',3,N'Herbal Care',179000,18,DATEADD(month,24,CAST(GETDATE() AS date))),
(N'MP007',N'Sữa dưỡng thể',4,N'Herbal Care',215000,10,DATEADD(day,20,CAST(GETDATE() AS date))),
(N'MP008',N'Nước tẩy trang',1,N'Pure Skin',159000,40,DATEADD(month,18,CAST(GETDATE() AS date)));
INSERT KhachHang(HoTen,DienThoai) VALUES(N'Nguyễn Minh Anh',N'0900000001'),(N'Trần Ngọc Mai',N'0900000002');
END;
GO
CREATE OR ALTER VIEW dbo.vw_SanPham AS
SELECT s.MaSP,s.TenSP,s.MaDM,d.TenDM,s.ThuongHieu,s.DonGia,s.TonKho,s.HanSuDung,s.HoatDong FROM dbo.SanPham s JOIN dbo.DanhMuc d ON s.MaDM=d.MaDM;
GO
CREATE OR ALTER VIEW dbo.vw_HoaDon AS
SELECT h.MaHD,h.NgayLap,n.HoTen AS NhanVien,ISNULL(k.HoTen,N'Khách lẻ') AS KhachHang,h.TongTien FROM dbo.HoaDon h JOIN dbo.NguoiDung n ON h.MaND=n.MaND LEFT JOIN dbo.KhachHang k ON h.MaKH=k.MaKH;
GO
CREATE OR ALTER PROCEDURE dbo.sp_TimSanPham @TuKhoa nvarchar(150) AS
SELECT * FROM dbo.vw_SanPham WHERE MaSP LIKE N'%'+@TuKhoa+N'%' OR TenSP LIKE N'%'+@TuKhoa+N'%' OR ThuongHieu LIKE N'%'+@TuKhoa+N'%';
GO
