using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace BeautyStore_XML
{
    internal sealed class StatisticsPage : StorePage
    {
        readonly DataGridView stats = Ui.Grid();
        readonly Label kpi = Ui.Label("");
        readonly DateTimePicker from = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            Width = 125,
            Font = new Font("Segoe UI", 10f)
        };
        readonly DateTimePicker to = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            Width = 125,
            Font = new Font("Segoe UI", 10f)
        };

        public StatisticsPage() : base("stats", "📊 Thống kê")
        {
            BuildStats();
        }

        public override void Reload()
        {
            LoadStats();
        }

        void BuildStats()
        {
            from.Value = DateTime.Today.AddDays(-30);
            to.Value = DateTime.Today;
            var b = Ui.Bar();
            Ui.Add(
                b,
                Ui.Label("Từ ngày"),
                from,
                Ui.Label("Đến ngày"),
                to,
                Ui.Button("📈 Doanh thu", LoadStats, Ui.Accent),
                Ui.Button(
                    "⚠ Sắp hết hàng",
                    () => Ui.Bind(
                        stats,
                        Db.Table("SELECT * FROM vw_SanPham WHERE TonKho<=5 AND HoatDong=1 ORDER BY TonKho")),
                    Ui.Info,
                    132),
                Ui.Button(
                    "⏰ Sắp/hết hạn",
                    () => Ui.Bind(
                        stats,
                        Db.Table("SELECT * FROM vw_SanPham "
                            + "WHERE HanSuDung<=DATEADD(day,30,CAST(GETDATE() AS date)) AND HoatDong=1 "
                            + "ORDER BY HanSuDung")),
                    Ui.Danger,
                    132),
                Ui.Button("📄 Xuất báo cáo", ExportStats, Ui.Success, 132),
                Ui.Button("Theo nhân viên", () => Ui.Bind(stats, StaffStats()), Ui.Info, 125),
                Ui.Button("Bán chạy", () => Ui.Bind(stats, BestSellers()), Ui.Info),
                Ui.Button("Theo khách hàng", () => Ui.Bind(stats, CustomerStats()), Ui.Info, 145),
                Ui.Button("Biểu đồ", ShowRevenueChart, Ui.Accent),
                Ui.Button(
                    "Xuất nhân viên",
                    () => TableReport.Export(StaffStats(), "ThongKeNhanVien", "Thống kê theo nhân viên"),
                    Ui.Success,
                    130));
            var info = Ui.Bar();
            info.Controls.Add(kpi);
            SetContent(
                "Thống kê bán hàng",
                "Theo dõi doanh thu, hàng sắp hết và sản phẩm sắp hết hạn.",
                stats,
                b,
                info);
        }

        DataTable Revenue()
        {
            Ui.Require(from.Value.Date <= to.Value.Date, "Khoảng ngày không hợp lệ.");
            return Db.Table(
                "SELECT CAST(NgayLap AS date) AS Ngay,COUNT(*) AS SoHoaDon,SUM(TongTien) AS DoanhThu "
                    + "FROM HoaDon WHERE NgayLap>=@f AND NgayLap<@t "
                    + "GROUP BY CAST(NgayLap AS date) ORDER BY Ngay",
                Db.P("@f", from.Value.Date),
                Db.P("@t", to.Value.Date.AddDays(1)));
        }

        void LoadStats()
        {
            var d = Revenue();
            Ui.Bind(stats, d);
            kpi.Text = "💰 Doanh thu trong kỳ: " + d.AsEnumerable().Sum(r => r.Field<decimal>("DoanhThu")).ToString("N0")
                + " đ     |     🧾 Hóa đơn: " + d.AsEnumerable().Sum(r => r.Field<int>("SoHoaDon"));
        }

        void ExportStats()
        {
            using (var d = new FolderBrowserDialog())
            {
                if (d.ShowDialog() != DialogResult.OK)
                    return;
                XmlService.Revenue(
                    Revenue(),
                    from.Value.Date,
                    to.Value.Date,
                    Path.Combine(d.SelectedPath, "DoanhThu.xml"));
            }
        }

        DataTable StaffStats()
        {
            Ui.Require(from.Value.Date <= to.Value.Date, "Khoảng ngày không hợp lệ.");
            return Db.Table(
                "SELECT n.MaND,n.HoTen,n.VaiTro,COUNT(h.MaHD) AS SoHoaDon,ISNULL(SUM(h.TongTien),0) AS DoanhThu "
                    + "FROM NguoiDung n LEFT JOIN HoaDon h ON h.MaND=n.MaND AND h.NgayLap>=@f "
                    + "AND h.NgayLap<@t GROUP BY n.MaND,n.HoTen,n.VaiTro ORDER BY DoanhThu DESC",
                Db.P("@f", from.Value.Date),
                Db.P("@t", to.Value.Date.AddDays(1)));
        }

        DataTable BestSellers()
        {
            Ui.Require(from.Value.Date <= to.Value.Date, "Khoảng ngày không hợp lệ.");
            return Db.Table(
                "SELECT d.MaSP,s.TenSP,SUM(d.SoLuong) AS SoLuong,SUM(d.SoLuong*d.DonGia) AS DoanhThu "
                    + "FROM ChiTietHoaDon d JOIN SanPham s ON s.MaSP=d.MaSP "
                    + "JOIN HoaDon h ON h.MaHD=d.MaHD WHERE h.NgayLap>=@f AND h.NgayLap<@t "
                    + "GROUP BY d.MaSP,s.TenSP ORDER BY SoLuong DESC",
                Db.P("@f", from.Value.Date),
                Db.P("@t", to.Value.Date.AddDays(1)));
        }

        DataTable CustomerStats()
        {
            Ui.Require(from.Value.Date <= to.Value.Date, "Khoảng ngày không hợp lệ.");
            return Db.Table(
                "SELECT k.MaKH,k.HoTen,k.DienThoai,COUNT(h.MaHD) AS SoHoaDon,ISNULL(SUM(h.TongTien),0) AS DoanhThu "
                    + "FROM KhachHang k LEFT JOIN HoaDon h ON h.MaKH=k.MaKH AND h.NgayLap>=@f "
                    + "AND h.NgayLap<@t GROUP BY k.MaKH,k.HoTen,k.DienThoai ORDER BY DoanhThu DESC",
                Db.P("@f", from.Value.Date),
                Db.P("@t", to.Value.Date.AddDays(1)));
        }

        void ShowRevenueChart()
        {
            RevenueChart.Show(this, Revenue());
        }
    }
}
