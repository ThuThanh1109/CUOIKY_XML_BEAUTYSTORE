-- Dữ liệu giả lập cho đồ án. Không xóa hoặc ghi đè dữ liệu nghiệp vụ cũ.
USE dbQUANLYMYPHAM;
GO
SET XACT_ABORT ON;
BEGIN TRY
BEGIN TRAN;
IF OBJECT_ID(N'dbo.BeautyDemoV3',N'U') IS NULL CREATE TABLE dbo.BeautyDemoV3(Id int PRIMARY KEY);
IF OBJECT_ID(N'dbo.BeautyDemoV4',N'U') IS NULL CREATE TABLE dbo.BeautyDemoV4(Id int PRIMARY KEY);
IF NOT EXISTS(SELECT 1 FROM dbo.BeautyDemoV4 WHERE Id=1)
BEGIN
IF NOT EXISTS(SELECT 1 FROM DanhMuc WHERE TenDM=N'Chăm sóc da') INSERT DanhMuc(TenDM) VALUES(N'Chăm sóc da');
IF NOT EXISTS(SELECT 1 FROM DanhMuc WHERE TenDM=N'Trang điểm') INSERT DanhMuc(TenDM) VALUES(N'Trang điểm');
IF NOT EXISTS(SELECT 1 FROM DanhMuc WHERE TenDM=N'Chăm sóc tóc') INSERT DanhMuc(TenDM) VALUES(N'Chăm sóc tóc');
IF NOT EXISTS(SELECT 1 FROM DanhMuc WHERE TenDM=N'Chăm sóc cơ thể') INSERT DanhMuc(TenDM) VALUES(N'Chăm sóc cơ thể');
IF NOT EXISTS(SELECT 1 FROM DanhMuc WHERE TenDM=N'Nước hoa') INSERT DanhMuc(TenDM) VALUES(N'Nước hoa');
IF NOT EXISTS(SELECT 1 FROM DanhMuc WHERE TenDM=N'Dụng cụ làm đẹp') INSERT DanhMuc(TenDM) VALUES(N'Dụng cụ làm đẹp');
IF NOT EXISTS(SELECT 1 FROM DanhMuc WHERE TenDM=N'Chăm sóc môi') INSERT DanhMuc(TenDM) VALUES(N'Chăm sóc môi');
IF NOT EXISTS(SELECT 1 FROM DanhMuc WHERE TenDM=N'Chăm sóc mắt') INSERT DanhMuc(TenDM) VALUES(N'Chăm sóc mắt');
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO001') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO001',N'Sữa rửa mặt Dịu nhẹ',MaDM,N'Pure Skin',110000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc da';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO002') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO002',N'Kem chống nắng SPF 50',MaDM,N'Sun Glow',141000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc da';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO003') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO003',N'Serum Vitamin C',MaDM,N'Pure Skin',172000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc da';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO004') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO004',N'Kem dưỡng Ceramide',MaDM,N'Pure Skin',203000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc da';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO005') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO005',N'Toner Cấp ẩm',MaDM,N'Pure Skin',234000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc da';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO006') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO006',N'Mặt nạ Tràm trà',MaDM,N'Pure Skin',265000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc da';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO007') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO007',N'Kem nền Mịn lì',MaDM,N'Rose Studio',296000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Trang điểm';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO008') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO008',N'Phấn má Hồng đào',MaDM,N'Rose Studio',327000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Trang điểm';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO009') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO009',N'Phấn phủ Kiềm dầu',MaDM,N'Rose Studio',358000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Trang điểm';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO010') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO010',N'Son tint Bóng nhẹ',MaDM,N'Rose Studio',389000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Trang điểm';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO011') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO011',N'Bảng phấn mắt Nude',MaDM,N'Rose Studio',420000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Trang điểm';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO012') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO012',N'Mascara Dài mi',MaDM,N'Rose Studio',451000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Trang điểm';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO013') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO013',N'Dầu gội Phục hồi',MaDM,N'Herbal Care',92000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc tóc';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO014') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO014',N'Dầu xả Suôn mượt',MaDM,N'Herbal Care',123000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc tóc';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO015') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO015',N'Ủ tóc Dưỡng sâu',MaDM,N'Herbal Care',154000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc tóc';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO016') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO016',N'Tinh dầu tóc Argan',MaDM,N'Herbal Care',185000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc tóc';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO017') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO017',N'Sữa tắm Hoa nhài',MaDM,N'Herbal Care',216000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc cơ thể';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO018') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO018',N'Sữa dưỡng thể Yến mạch',MaDM,N'Herbal Care',247000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc cơ thể';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO019') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO019',N'Tẩy da chết Đường nâu',MaDM,N'Herbal Care',278000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc cơ thể';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO020') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO020',N'Kem tay Bơ hạt mỡ',MaDM,N'Herbal Care',309000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc cơ thể';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO021') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO021',N'Nước hoa Hoa trắng',MaDM,N'Mellow',340000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Nước hoa';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO022') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO022',N'Nước hoa Gỗ tuyết tùng',MaDM,N'Mellow',371000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Nước hoa';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO023') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO023',N'Xịt thơm Cam bergamot',MaDM,N'Mellow',402000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Nước hoa';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO024') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO024',N'Nước hoa Trà xanh',MaDM,N'Mellow',433000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Nước hoa';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO025') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO025',N'Cọ nền Đầu tròn',MaDM,N'Studio Tools',464000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Dụng cụ làm đẹp';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO026') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO026',N'Bông mút Mềm',MaDM,N'Studio Tools',105000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Dụng cụ làm đẹp';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO027') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO027',N'Cọ má Đầu vát',MaDM,N'Studio Tools',136000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Dụng cụ làm đẹp';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO028') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO028',N'Bông tẩy trang Cotton',MaDM,N'Studio Tools',167000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Dụng cụ làm đẹp';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO029') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO029',N'Son dưỡng Không màu',MaDM,N'Lip Lab',198000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc môi';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO030') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO030',N'Mặt nạ môi Qua đêm',MaDM,N'Lip Lab',229000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc môi';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO031') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO031',N'Tẩy da chết môi Đường',MaDM,N'Lip Lab',260000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc môi';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO032') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO032',N'Son dưỡng Hồng nhẹ',MaDM,N'Lip Lab',291000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc môi';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO033') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO033',N'Kem mắt Caffeine',MaDM,N'Eye Lab',322000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc mắt';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO034') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO034',N'Mặt nạ mắt Hydrogel',MaDM,N'Eye Lab',353000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc mắt';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO035') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO035',N'Gel mắt Cấp ẩm',MaDM,N'Eye Lab',384000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc mắt';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO036') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO036',N'Serum mắt Peptide',MaDM,N'Eye Lab',415000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc mắt';
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888001') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Nguyễn Thảo Vy',N'0900888001');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888002') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Lê Hà My',N'0900888002');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888003') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Trần Ngọc Linh',N'0900888003');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888004') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Phạm Bảo An',N'0900888004');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888005') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Võ Hoàng Yến',N'0900888005');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888006') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Đặng Khánh Ly',N'0900888006');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888007') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Nguyễn Minh Châu',N'0900888007');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888008') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Trần Thanh Trúc',N'0900888008');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888009') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Lê Phương Anh',N'0900888009');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888010') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Hồ Kim Ngân',N'0900888010');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888011') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Nguyễn Tú Anh',N'0900888011');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888012') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Phan Gia Hân',N'0900888012');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888013') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Đỗ Như Ý',N'0900888013');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888014') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Vũ Bích Ngọc',N'0900888014');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888015') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Lê Quỳnh Chi',N'0900888015');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888016') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Trần Hồng Nhung',N'0900888016');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888017') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Phạm An Nhiên',N'0900888017');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888018') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Nguyễn Diễm My',N'0900888018');
IF NOT EXISTS(SELECT 1 FROM NguoiDung WHERE TenDangNhap=N'nhanvien2') INSERT NguoiDung(TenDangNhap,MatKhauHash,HoTen,VaiTro) VALUES(N'nhanvien2',HASHBYTES('SHA2_256',N'NhanVien@123'),N'Lê Bảo Ngọc',N'NhanVien');
IF NOT EXISTS(SELECT 1 FROM NguoiDung WHERE TenDangNhap=N'nhanvien3') INSERT NguoiDung(TenDangNhap,MatKhauHash,HoTen,VaiTro) VALUES(N'nhanvien3',HASHBYTES('SHA2_256',N'NhanVien@123'),N'Nguyễn Khánh An',N'NhanVien');
IF NOT EXISTS(SELECT 1 FROM NguoiDung WHERE TenDangNhap=N'nhanvien4') INSERT NguoiDung(TenDangNhap,MatKhauHash,HoTen,VaiTro) VALUES(N'nhanvien4',HASHBYTES('SHA2_256',N'NhanVien@123'),N'Trần Hà Linh',N'NhanVien');
IF NOT EXISTS(SELECT 1 FROM NguoiDung WHERE TenDangNhap=N'nhanvien5') INSERT NguoiDung(TenDangNhap,MatKhauHash,HoTen,VaiTro) VALUES(N'nhanvien5',HASHBYTES('SHA2_256',N'NhanVien@123'),N'Phạm Hoàng Mai',N'NhanVien');
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO037') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO037',N'Kem dưỡng phục hồi Ceramide',MaDM,N'Cloud Beauty',289000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc da';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO038') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO038',N'Má hồng kem đào',MaDM,N'Cloud Beauty',209000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Trang điểm';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO039') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO039',N'Dầu dưỡng tóc Argan',MaDM,N'Botanic Lab',259000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc tóc';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO040') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO040',N'Sữa tắm hoa nhài',MaDM,N'Botanic Lab',189000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc cơ thể';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO041') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO041',N'Nước hoa trà trắng',MaDM,N'Mellow',490000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Nước hoa';
IF NOT EXISTS(SELECT 1 FROM SanPham WHERE MaSP=N'DEMO042') INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) SELECT N'DEMO042',N'Mặt nạ môi ban đêm',MaDM,N'Lip Lab',179000,80,DATEADD(month,24,CAST(GETDATE() AS date)),1 FROM DanhMuc WHERE TenDM=N'Chăm sóc môi';
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888019') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Nguyễn Hoài An',N'0900888019');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888020') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Trần Thu Hà',N'0900888020');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888021') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Lê Minh Châu',N'0900888021');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888022') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Phạm Ánh Dương',N'0900888022');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888023') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Võ Mai Anh',N'0900888023');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888024') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Đặng Bảo Trâm',N'0900888024');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888025') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Ngô Thanh Lam',N'0900888025');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888026') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Đỗ Ngọc Hân',N'0900888026');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888027') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Bùi Hải Yến',N'0900888027');
IF NOT EXISTS(SELECT 1 FROM KhachHang WHERE DienThoai=N'0900888028') INSERT KhachHang(HoTen,DienThoai) VALUES(N'Hoàng Linh Đan',N'0900888028');
-- Nếu đã nạp 50 hóa đơn V3 thì chỉ thêm 50; nếu chưa, tạo 100 hóa đơn.
DECLARE @i int=0,@limit int=100,@hd int,@nd int,@kh int,@sp nvarchar(20),@n int,@price decimal(18,0),@j int,@lines int,@sum decimal(18,0);
IF EXISTS(SELECT 1 FROM dbo.BeautyDemoV3 WHERE Id=1) SET @limit=50;
WHILE @i<@limit
BEGIN
 SET @nd=NULL;
 SELECT @nd=MaND FROM NguoiDung WHERE TenDangNhap=CASE WHEN @i%5=0 THEN N'nhanvien' ELSE N'nhanvien'+CONVERT(nvarchar(2),@i%5+1) END AND VaiTro=N'NhanVien';
 IF @nd IS NULL SET @nd=(SELECT TOP 1 MaND FROM NguoiDung WHERE VaiTro=N'Admin' ORDER BY MaND);
 SET @kh=(SELECT MaKH FROM KhachHang WHERE DienThoai=N'0900888'+RIGHT(N'000'+CONVERT(nvarchar(3),@i%28+1),3));
 INSERT HoaDon(NgayLap,MaND,MaKH,TongTien) VALUES(DATEADD(day,-(@i%30),SYSDATETIME()),@nd,@kh,0);
 SET @hd=CONVERT(int,SCOPE_IDENTITY()); SET @j=0; SET @sum=0; SET @lines=2+@i%2;
 WHILE @j<@lines
 BEGIN
  SET @sp=NULL; SET @n=1+(@i+@j)%3;
  SELECT TOP 1 @sp=MaSP,@price=DonGia FROM SanPham WHERE MaSP LIKE N'DEMO[0-9][0-9][0-9]' AND TonKho>=@n AND HoatDong=1 AND HanSuDung>=CAST(GETDATE() AS date) AND NOT EXISTS(SELECT 1 FROM ChiTietHoaDon WHERE MaHD=@hd AND MaSP=SanPham.MaSP) ORDER BY ABS(CHECKSUM(MaSP+CONVERT(nvarchar(20),@i)+N'-'+CONVERT(nvarchar(20),@j))%100000);
  IF @sp IS NULL THROW 51000,N'Không đủ sản phẩm demo hợp lệ để tạo hóa đơn.',1;
  UPDATE SanPham SET TonKho=TonKho-@n WHERE MaSP=@sp AND TonKho>=@n;
  IF @@ROWCOUNT<>1 THROW 51000,N'Không đủ tồn kho demo.',1;
  INSERT ChiTietHoaDon(MaHD,MaSP,SoLuong,DonGia) VALUES(@hd,@sp,@n,@price);
  SET @sum+=@n*@price; SET @j+=1;
 END;
 UPDATE HoaDon SET TongTien=@sum WHERE MaHD=@hd;
 SET @i+=1;
END;
IF NOT EXISTS(SELECT 1 FROM dbo.BeautyDemoV3 WHERE Id=1) INSERT dbo.BeautyDemoV3 VALUES(1);
INSERT dbo.BeautyDemoV4 VALUES(1);
END;
COMMIT;
PRINT N'Dữ liệu demo V4 đã sẵn sàng; chạy lại không tạo trùng.';
END TRY
BEGIN CATCH
IF @@TRANCOUNT>0 ROLLBACK;
THROW;
END CATCH;
GO
SELECT (SELECT COUNT(*) FROM SanPham) AS MyPham,(SELECT COUNT(*) FROM DanhMuc) AS DanhMuc,(SELECT COUNT(DISTINCT ThuongHieu) FROM SanPham) AS ThuongHieu,(SELECT COUNT(*) FROM KhachHang) AS KhachHang,(SELECT COUNT(*) FROM HoaDon) AS HoaDon,(SELECT COUNT(*) FROM ChiTietHoaDon) AS ChiTietHoaDon;
SELECT COUNT(*) AS SoHoaDon,SUM(TongTien) AS DoanhThu FROM HoaDon;
-- Kết quả sau đây phải rỗng: đối chiếu tổng hóa đơn và chi tiết.
SELECT h.MaHD,h.TongTien,ISNULL(SUM(d.SoLuong*d.DonGia),0) AS TongChiTiet FROM HoaDon h LEFT JOIN ChiTietHoaDon d ON h.MaHD=d.MaHD GROUP BY h.MaHD,h.TongTien HAVING h.TongTien<>ISNULL(SUM(d.SoLuong*d.DonGia),0);
