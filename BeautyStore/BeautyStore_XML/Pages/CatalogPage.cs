using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BeautyStore_XML
{
    internal sealed class CatalogPage : StorePage
    {
        readonly FlowLayoutPanel catalogCards = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            WrapContents = true,
            BackColor = Ui.Pale,
            Padding = new Padding(4)
        };
        readonly TextBox catalogSearch = Ui.Text(240);
        readonly Action<string> choose;

        public CatalogPage(Action<string> choose) : base("catalog", "Danh sách mỹ phẩm")
        {
            this.choose = choose;
            BuildCatalog();
        }

        public override void Reload()
        {
            LoadCatalog();
        }

        void BuildCatalog()
        {
            var bar = Ui.Bar();
            Ui.Add(
                bar,
                Ui.Label("Tìm tên / thương hiệu"),
                catalogSearch,
                Ui.Button("Tìm", LoadCatalog, Ui.Accent),
                Ui.Button("Làm mới", () =>
                {
                    catalogSearch.Clear();
                    LoadCatalog();
                }, Ui.Info));
            SetContent(
                "Danh sách mỹ phẩm",
                "Chọn sản phẩm còn hàng để chuyển đến màn hình bán hàng.",
                catalogCards,
                bar);
        }

        void LoadCatalog()
        {
            var data = Db.Table(
                "SELECT * FROM vw_SanPham WHERE HoatDong=1 "
                    + "AND (TenSP LIKE N'%'+@q+N'%' OR MaSP LIKE N'%'+@q+N'%' OR ThuongHieu LIKE N'%'+@q+N'%') "
                    + "ORDER BY TenSP",
                Db.P("@q", catalogSearch.Text.Trim()));
            catalogCards.SuspendLayout();
            try
            {
                while (catalogCards.Controls.Count > 0)
                    catalogCards.Controls[0].Dispose();
                foreach (DataRow r in data.Rows)
                {
                    string code = (string)r["MaSP"], title = (string)r["TenSP"];
                    int stock = (int)r["TonKho"];
                    DateTime expiry = (DateTime)r["HanSuDung"];
                    var card = new Panel
                    {
                        Width = 236,
                        Height = 252,
                        BackColor = Color.White,
                        Margin = new Padding(8)
                    };
                    card.Paint += (o, e) =>
                    {
                        using (var pen = new Pen(Ui.Border))
                            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                    };
                    var art = new Panel
                    {
                        Location = new Point(10, 10),
                        Size = new Size(216, 83),
                        BackColor = Ui.AccentLight
                    };
                    art.Paint += (o, e) => DrawBottle(e.Graphics, art.ClientRectangle, (string)r["TenDM"]);
                    card.Controls.Add(art);
                    card.Controls.Add(
                        new Label
                        {
                            Text = title,
                            Location = new Point(12, 101),
                            Size = new Size(212, 43),
                            Font = new Font("Segoe UI Semibold", 11f),
                            ForeColor = Ui.Forest
                        });
                    card.Controls.Add(
                        new Label
                        {
                            Text = r["ThuongHieu"] + "  •  " + code,
                            Location = new Point(12, 146),
                            Size = new Size(212, 20),
                            ForeColor = Ui.Ink,
                            AutoEllipsis = true
                        });
                    card.Controls.Add(
                        new Label
                        {
                            Text = Convert.ToDecimal(r["DonGia"]).ToString("N0") + " đ",
                            Location = new Point(12, 172),
                            AutoSize = true,
                            Font = new Font("Segoe UI Semibold", 13f),
                            ForeColor = Ui.Accent
                        });
                    card.Controls.Add(
                        new Label
                        {
                            Text = "Kho: " + stock,
                            Location = new Point(151, 176),
                            AutoSize = true,
                            ForeColor = stock <= 5 ? Ui.Danger : Ui.Success
                        });
                    var b = Ui.Button("Chọn mua", () =>
                    {
                        choose(code);
                    }, Ui.Accent, 210);
                    b.Location = new Point(9, 207);
                    b.Width = 216;
                    b.Enabled = stock > 0 && expiry.Date >= DateTime.Today;
                    card.Controls.Add(b);
                    catalogCards.Controls.Add(card);
                }
            }
            finally
            {
                catalogCards.ResumeLayout();
            }
        }

        static void DrawBottle(Graphics g, Rectangle r, string category)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int x = r.Width / 2;
            using (var shadow = new SolidBrush(Color.FromArgb(30, 39, 62, 49)))
                g.FillEllipse(shadow, x - 31, 70, 62, 8);
            using (var dark = new SolidBrush(Ui.Forest))
            using (var rose = new SolidBrush(Ui.Accent))
            using (var white = new SolidBrush(Color.White))
            {
                if (category == "Trang điểm")
                {
                    g.FillRectangle(dark, x - 12, 33, 24, 40);
                    g.FillRectangle(rose, x - 9, 9, 18, 31);
                    g.FillRectangle(white, x - 10, 49, 20, 9);
                }
                else
                {
                    g.FillRectangle(dark, x - 14, 7, 28, 12);
                    g.FillRectangle(rose, x - 25, 19, 50, 53);
                    g.FillRectangle(white, x - 21, 35, 42, 21);
                }
            }
        }
    }
}
