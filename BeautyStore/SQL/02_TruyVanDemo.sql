USE dbQUANLYMYPHAM;
GO
SELECT * FROM dbo.vw_SanPham;
EXEC dbo.sp_TimSanPham N'serum';
SELECT * FROM dbo.vw_HoaDon ORDER BY NgayLap DESC;
SELECT * FROM dbo.ChiTietHoaDon;
SELECT * FROM dbo.vw_SanPham WHERE TonKho<=5 AND HoatDong=1;
SELECT * FROM dbo.vw_SanPham WHERE HanSuDung<=DATEADD(day,30,CAST(GETDATE() AS date)) AND HoatDong=1;
SELECT CAST(NgayLap AS date) Ngay, COUNT(*) SoHoaDon,SUM(TongTien) DoanhThu FROM dbo.HoaDon GROUP BY CAST(NgayLap AS date);
-- Demo SQL Server XML: tạo XML từ bảng sản phẩm và truy vấn XQuery
DECLARE @x xml=(SELECT MaSP,TenSP,DonGia,TonKho FROM dbo.SanPham FOR XML PATH('SanPham'),ROOT('DanhSachSanPham'),TYPE);
SELECT @x AS XMLSanPham;
SELECT N.value('(MaSP/text())[1]','nvarchar(20)') MaSP,N.value('(TenSP/text())[1]','nvarchar(150)') TenSP FROM @x.nodes('/DanhSachSanPham/SanPham[TonKho <= 5]') T(N);

-- Thống kê hiệu suất bán hàng theo từng nhân viên (tương ứng thống kê người dùng EcoTrack)
SELECT n.MaND,n.HoTen,n.VaiTro,COUNT(h.MaHD) AS SoHoaDon,ISNULL(SUM(h.TongTien),0) AS DoanhThu
FROM dbo.NguoiDung n LEFT JOIN dbo.HoaDon h ON h.MaND=n.MaND
GROUP BY n.MaND,n.HoTen,n.VaiTro ORDER BY DoanhThu DESC;

-- Sản phẩm bán chạy
SELECT s.MaSP,s.TenSP,SUM(d.SoLuong) AS SoLuong,SUM(d.SoLuong*d.DonGia) AS DoanhThu
FROM dbo.ChiTietHoaDon d JOIN dbo.SanPham s ON d.MaSP=s.MaSP
GROUP BY s.MaSP,s.TenSP ORDER BY SoLuong DESC;
