using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BeautyStore_XML
{
    internal sealed class SalesPage : StorePage
    {
        readonly DataGridView sales = Ui.Grid(), cartGrid = Ui.Grid();
        readonly TextBox saleSearch = Ui.Text(230);
        readonly ComboBox buyer = Ui.Combo(220);
        readonly Label total = Ui.Label("Tổng tiền: 0 đ");
        readonly int userId;
        readonly NumericUpDown qty = new NumericUpDown
        {
            Minimum = 1,
            Maximum = 1000000,
            Width = 85,
            Margin = new Padding(4, 8, 4, 4),
            Font = new Font("Segoe UI", 10f)
        };
        readonly DataTable cart = new DataTable();

        public SalesPage(int id) : base("sales", "🛒 Bán hàng")
        {
            userId = id;
            cart.Columns.Add("MaSP", typeof(string));
            cart.Columns.Add("TenSP", typeof(string));
            cart.Columns.Add("SoLuong", typeof(int));
            cart.Columns.Add("DonGia", typeof(decimal));
            cart.Columns.Add("ThanhTien", typeof(decimal), "SoLuong * DonGia");
            cart.PrimaryKey = new[]
            {
                cart.Columns["MaSP"]
            };
            BuildSales();
        }

        public override void Reload()
        {
            LoadSales();
            LoadBuyers();
        }

        public void FindProduct(string code)
        {
            saleSearch.Text = code;
        }

        void LoadBuyers()
        {
            var d = Db.Table("SELECT MaKH,HoTen + N' - '+DienThoai AS Ten FROM KhachHang ORDER BY HoTen");
            var r = d.NewRow();
            r[0] = 0;
            r[1] = "Khách lẻ";
            d.Rows.InsertAt(r, 0);
            int old = buyer.SelectedValue is int ? (int)buyer.SelectedValue : 0;
            buyer.DisplayMember = "Ten";
            buyer.ValueMember = "MaKH";
            buyer.DataSource = d;
            buyer.SelectedValue = old;
            if (buyer.SelectedIndex < 0)
                buyer.SelectedIndex = 0;
        }

        void LoadSales()
        {
            Ui.Bind(
                sales,
                Db.Table(
                    "SELECT MaSP,TenSP,ThuongHieu,DonGia,TonKho,HanSuDung FROM vw_SanPham "
                        + "WHERE HoatDong=1 AND TonKho>0 AND HanSuDung>=CAST(GETDATE() AS date) "
                        + "AND (MaSP LIKE N'%'+@q+N'%' OR TenSP LIKE N'%'+@q+N'%') ORDER BY TenSP",
                    Db.P("@q", saleSearch.Text.Trim())));
        }

        void BuildSales()
        {
            var bar = Ui.Bar();
            Ui.Add(
                bar,
                Ui.Label("Tìm mỹ phẩm"),
                saleSearch,
                Ui.Button("🔍 Tìm", LoadSales, Ui.AccentDark),
                Ui.Label("Số lượng"),
                qty,
                Ui.Button("🛍 Thêm vào giỏ", AddCart, Ui.Accent));
            var checkout = Ui.Bar();
            Ui.Add(
                checkout,
                Ui.Label("Khách hàng"),
                buyer,
                Ui.Button(
                    "➖ Bỏ dòng",
                    () =>
                    {
                        string c = Convert.ToString(Ui.Cell(cartGrid, "MaSP"));
                        cart.Rows.Remove(cart.Rows.Find(c));
                        UpdateTotal();
                    },
                    Ui.Info),
                Ui.Button("🧹 Xóa giỏ", () =>
                {
                    cart.Clear();
                    UpdateTotal();
                }, Ui.Danger),
                total,
                Ui.Button("💳 Thanh toán", Checkout, Ui.Success, 132));
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = Ui.Pale
            };
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 52));
            panel.Controls.Add(bar, 0, 0);
            panel.Controls.Add(sales, 0, 1);
            panel.Controls.Add(checkout, 0, 2);
            panel.Controls.Add(cartGrid, 0, 3);
            SetContent(
                "Bán hàng tại quầy",
                "Chọn mỹ phẩm, thêm vào giỏ và lập hóa đơn ngay trên hệ thống.",
                panel);
            Ui.Bind(cartGrid, cart);
        }

        void AddCart()
        {
            string c = Convert.ToString(Ui.Cell(sales, "MaSP"));
            var r = cart.Rows.Find(c);
            int n = (int)qty.Value + (r == null ? 0 : (int)r["SoLuong"]);
            Ui.Require(n <= Convert.ToInt32(Ui.Cell(sales, "TonKho")), "Không đủ tồn kho.");
            if (r == null)
                cart.Rows.Add(c, Ui.Cell(sales, "TenSP"), n, Ui.Cell(sales, "DonGia"));
            else
                r["SoLuong"] = n;
            UpdateTotal();
        }

        void UpdateTotal()
        {
            total.Text = "Tổng tiền: " + cart.AsEnumerable().Sum(r => r.Field<decimal>("ThanhTien")).ToString("N0")
                + " đ";
        }

        void Checkout()
        {
            Ui.Require(cart.Rows.Count > 0, "Giỏ hàng trống.");
            if (MessageBox.Show("Xác nhận thanh toán?", "Hóa đơn", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            int customerId = buyer.SelectedValue is int ? (int)buyer.SelectedValue : 0;
            int id = CheckoutService.CreateInvoice(userId, customerId, cart);
            cart.Clear();
            UpdateTotal();
            MessageBox.Show("Thanh toán thành công. Mã hóa đơn: " + id);
            LoadSales();
        }
    }
}
