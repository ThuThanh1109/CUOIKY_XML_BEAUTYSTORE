using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BeautyStore_XML
{
    internal sealed class DashboardPage : StorePage
    {
        readonly Dictionary<string, Label> metrics = new Dictionary<string, Label>();
        readonly DataGridView recent = Ui.Grid();
        readonly string fullName;
        readonly int userId;
        readonly bool admin;
        readonly Action<string> navigate;

        public DashboardPage(int id, string fullName, bool isAdmin, Action<string> navigate) : base(
            "dashboard",
            "Tổng quan")
        {
            userId = id;
            this.fullName = fullName;
            admin = isAdmin;
            this.navigate = navigate;
            BuildDashboard();
        }

        public override void Reload()
        {
            LoadDashboard();
        }

        Control Metric(string key, string title, string glyph, Color color)
        {
            var p = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 10, 10),
                BackColor = Color.White,
                MinimumSize = new Size(0, 110)
            };
            p.Paint += (o, e) =>
            {
                using (var pen = new Pen(Ui.Border))
                    e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
                using (var brush = new SolidBrush(color))
                    e.Graphics.FillRectangle(brush, 0, 0, 4, p.Height);
            };
            p.Controls.Add(
                new PictureBox
                {
                    Image = Ui.Icon(glyph, color, 27),
                    Location = new Point(14, 14),
                    Size = new Size(32, 32),
                    SizeMode = PictureBoxSizeMode.CenterImage
                });
            var metricTitle = new Label
            {
                Text = title,
                ForeColor = Color.FromArgb(97, 113, 104),
                Location = new Point(52, 14),
                Width = 155,
                Height = 39,
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 9.5f)
            };
            p.Controls.Add(metricTitle);
            p.Resize += (o, e) => metricTitle.Width = Math.Max(30, p.Width - 60);
            var l = new Label
            {
                Text = "—",
                ForeColor = Ui.Forest,
                Location = new Point(14, 54),
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
                Width = 210,
                Height = 43,
                AutoEllipsis = true,
                Font = new Font("Segoe UI Semibold", 19f)
            };
            metrics[key] = l;
            p.Controls.Add(l);
            p.Resize += (o, e) => l.Width = Math.Max(30, p.Width - 24);
            return p;
        }

        void BuildDashboard()
        {
            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = Ui.Pale
            };
            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));
            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 124));
            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var hero = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Ui.Accent,
                Margin = new Padding(0, 0, 10, 12)
            };
            hero.Paint += (o, e) =>
            {
                if (hero.Width > 0 && hero.Height > 0)
                {
                    using (var b = new LinearGradientBrush(
                        hero.ClientRectangle,
                        Ui.AccentLight,
                        Color.FromArgb(244, 239, 226),
                        0f))
                        e.Graphics.FillRectangle(b, hero.ClientRectangle);
                }
            };
            hero.Controls.Add(
                new Label
                {
                    Text = "Chào mừng trở lại, " + fullName + "!",
                    Location = new Point(20, 13),
                    AutoSize = true,
                    ForeColor = Ui.AccentDark,
                    BackColor = Color.Transparent,
                    Font = new Font("Segoe UI Semibold", 20f)
                });
            hero.Controls.Add(
                new Label
                {
                    Text = "Quản lý bán hàng • Kho mỹ phẩm • Báo cáo XML",
                    Location = new Point(23, 53),
                    AutoSize = true,
                    ForeColor = Ui.AccentDark,
                    BackColor = Color.Transparent,
                    Font = new Font("Segoe UI", 10f)
                });
            body.Controls.Add(hero, 0, 0);
            var cards = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Ui.Pale
            };
            for (int i = 0; i < 4; i++)
                cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            cards.Controls.Add(Metric("products", "Mỹ phẩm đang bán", "\uE719", Ui.Accent), 0, 0);
            cards.Controls.Add(
                Metric(
                    "revenue",
                    admin ? "Doanh thu hôm nay" : "Doanh thu của tôi",
                    "\uE8C7",
                    Color.FromArgb(52, 137, 107)),
                1,
                0);
            cards.Controls.Add(
                Metric(
                    "orders",
                    admin ? "Hóa đơn hôm nay" : "Hóa đơn của tôi",
                    "\uE8A5",
                    Color.FromArgb(87, 111, 177)),
                2,
                0);
            cards.Controls.Add(
                Metric("low", "Sắp hết hàng / hạn", "\uE7BA", Color.FromArgb(190, 116, 57)),
                3,
                0);
            body.Controls.Add(cards, 0, 1);
            var row = Ui.Bar();
            row.Dock = DockStyle.Fill;
            Ui.Add(
                row,
                Ui.Label("Hóa đơn gần đây"),
                Ui.Button("Bán hàng", () => navigate("sales"), Ui.Accent),
                Ui.Button("Làm mới", LoadDashboard, Ui.Info));
            body.Controls.Add(row, 0, 2);
            body.Controls.Add(recent, 0, 3);
            SetContent("Tổng quan cửa hàng", "Dữ liệu cập nhật trực tiếp từ SQL Server.", body);
            recent.CellDoubleClick += (o, e) =>
            {
                if (e.RowIndex >= 0)
                    navigate("invoices");
            };
        }

        void LoadDashboard()
        {
            var r = Db.Table(
                "SELECT (SELECT COUNT(*) FROM SanPham "
                    + "WHERE HoatDong=1) AS Products, (SELECT ISNULL(SUM(TongTien),0) FROM HoaDon "
                    + "WHERE CAST(NgayLap AS date)=CAST(GETDATE() AS date) "
                    + "AND (@admin=1 OR MaND=@nd)) AS Revenue, (SELECT COUNT(*) FROM HoaDon "
                    + "WHERE CAST(NgayLap AS date)=CAST(GETDATE() AS date) "
                    + "AND (@admin=1 OR MaND=@nd)) AS Orders, (SELECT COUNT(*) FROM SanPham "
                    + "WHERE HoatDong=1 "
                    + "AND (TonKho<=5 OR HanSuDung<=DATEADD(day,30,CAST(GETDATE() AS date)))) AS Low",
                Db.P("@admin", admin),
                Db.P("@nd", userId)).Rows[0];
            metrics["products"].Text = r["Products"].ToString();
            metrics["revenue"].Text = Convert.ToDecimal(r["Revenue"]).ToString("N0") + " đ";
            metrics["orders"].Text = r["Orders"].ToString();
            metrics["low"].Text = r["Low"].ToString();
            Ui.Bind(
                recent,
                Db.Table(
                    "SELECT TOP 10 v.* FROM vw_HoaDon v JOIN HoaDon h ON v.MaHD=h.MaHD "
                        + "WHERE (@admin=1 OR h.MaND=@nd) ORDER BY v.NgayLap DESC,v.MaHD DESC",
                    Db.P("@admin", admin),
                    Db.P("@nd", userId)));
        }
    }
}
