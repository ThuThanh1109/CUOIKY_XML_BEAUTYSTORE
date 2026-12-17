using System;
using System.Drawing;
using System.Windows.Forms;

namespace BeautyStore_XML
{
    internal sealed class ProductsPage : StorePage
    {
        readonly DataGridView products = Ui.Grid();
        readonly TextBox code = Ui.Text(100), name = Ui.Text(220), brand = Ui.Text(160), search = Ui.Text(230);
        readonly ComboBox category = Ui.Combo();
        readonly Action exportProducts;
        string selectedCode;
        bool loading;
        readonly NumericUpDown price = new NumericUpDown
        {
            Maximum = 999999999,
            Minimum = 1,
            Increment = 1000,
            ThousandsSeparator = true,
            Width = 130,
            Margin = new Padding(4, 8, 4, 4),
            Font = new Font("Segoe UI", 10f)
        };
        readonly NumericUpDown stock = new NumericUpDown
        {
            Maximum = 1000000,
            Width = 90,
            Margin = new Padding(4, 8, 4, 4),
            Font = new Font("Segoe UI", 10f)
        };
        readonly DateTimePicker expiry = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            Width = 135,
            Margin = new Padding(4, 8, 4, 4),
            Font = new Font("Segoe UI", 10f)
        };
        readonly CheckBox active = new CheckBox
        {
            Text = "Đang bán",
            AutoSize = true,
            Checked = true,
            Margin = new Padding(4, 12, 4, 4),
            Font = new Font("Segoe UI Semibold", 9.5f),
            ForeColor = Ui.Ink
        };

        public ProductsPage(Action exportProducts) : base("products", "🧴 Mỹ phẩm")
        {
            this.exportProducts = exportProducts;
            BuildProducts();
        }

        public override void Reload()
        {
            category.DisplayMember = "TenDM";
            category.ValueMember = "MaDM";
            category.DataSource = Db.Table("SELECT MaDM,TenDM FROM DanhMuc ORDER BY TenDM");
            if (selectedCode != null)
                ClearProduct();
            else
                LoadProducts();
        }

        void LoadProducts()
        {
            loading = true;
            try
            {
                Ui.Bind(
                    products,
                    Db.Table("EXEC dbo.sp_TimSanPham @TuKhoa", Db.P("@TuKhoa", search.Text.Trim())));
                products.ClearSelection();
            }
            finally
            {
                loading = false;
            }
        }

        void BuildProducts()
        {
            var b = Ui.Bar();
            Ui.Add(
                b,
                Ui.Label("Mã SP"),
                code,
                Ui.Label("Tên mỹ phẩm"),
                name,
                Ui.Label("Danh mục"),
                category,
                Ui.Label("Thương hiệu"),
                brand);
            var b2 = Ui.Bar();
            Ui.Add(
                b2,
                Ui.Label("Đơn giá (đ)"),
                price,
                Ui.Label("Tồn kho"),
                stock,
                Ui.Label("Hạn sử dụng"),
                expiry,
                active);
            var a = Ui.Bar();
            Ui.Add(
                a,
                Ui.Button("➕ Thêm", () => SaveProduct(false), Ui.Accent),
                Ui.Button("✏ Sửa", () => SaveProduct(true), Ui.Info),
                Ui.Button("⛔ Ngừng bán", StopProduct, Ui.Danger),
                Ui.Button("🔄 Làm mới", ClearProduct, Ui.Success),
                Ui.Label("Tìm kiếm"),
                search,
                Ui.Button("🔍 Tìm", LoadProducts, Ui.AccentDark),
                Ui.Button("📄 Xuất XML", exportProducts, Ui.Info, 124));
            a.Controls.Add(Ui.Button("Xóa hẳn", DeleteProduct, Ui.Danger, 96));
            SetContent(
                "Quản lý mỹ phẩm",
                "Thêm, sửa, tìm kiếm và xuất dữ liệu mỹ phẩm sang XML.",
                products,
                b,
                b2,
                a);
            products.CellClick += (s, e) => Ui.Safe(() =>
            {
                if (e.RowIndex < 0 || loading)
                    return;
                selectedCode = Convert.ToString(Ui.Cell(products, "MaSP"));
                code.Text = selectedCode;
                code.ReadOnly = true;
                name.Text = Convert.ToString(Ui.Cell(products, "TenSP"));
                brand.Text = Convert.ToString(Ui.Cell(products, "ThuongHieu"));
                category.SelectedValue = Ui.Cell(products, "MaDM");
                price.Value = Convert.ToDecimal(Ui.Cell(products, "DonGia"));
                stock.Value = Convert.ToDecimal(Ui.Cell(products, "TonKho"));
                expiry.Value = Convert.ToDateTime(Ui.Cell(products, "HanSuDung"));
                active.Checked = Convert.ToBoolean(Ui.Cell(products, "HoatDong"));
            });
        }

        void ClearProduct()
        {
            selectedCode = null;
            code.ReadOnly = false;
            code.Clear();
            name.Clear();
            brand.Clear();
            price.Value = 1;
            stock.Value = 0;
            expiry.Value = DateTime.Today.AddYears(1);
            active.Checked = true;
            search.Clear();
            if (category.Items.Count > 0)
                category.SelectedIndex = 0;
            LoadProducts();
        }

        void SaveProduct(bool edit)
        {
            Ui.Require(
                edit ? selectedCode != null : selectedCode == null,
                edit ? "Chọn sản phẩm cần sửa." : "Bấm Làm mới trước khi thêm.");
            Ui.Require(
                code.Text.Trim().Length > 0 && name.Text.Trim().Length > 0 && brand.Text.Trim().Length > 0
                    && category.SelectedValue != null,
                "Nhập đủ thông tin sản phẩm.");
            Ui.Require(
                code.Text.Trim().Length <= 20 && name.Text.Trim().Length <= 150 && brand.Text.Trim().Length <= 100,
                "Thông tin vượt độ dài cho phép.");
            var sql = edit ? "UPDATE SanPham "
                + "SET TenSP=@n,MaDM=@d,ThuongHieu=@b,DonGia=@p,TonKho=@s,HanSuDung=@h,HoatDong=@a "
                + "WHERE MaSP=@c" : "INSERT SanPham(MaSP,TenSP,MaDM,ThuongHieu,DonGia,TonKho,HanSuDung,HoatDong) "
                + "VALUES(@c,@n,@d,@b,@p,@s,@h,@a)";
            Db.Exec(
                sql,
                Db.P("@c", code.Text.Trim()),
                Db.P("@n", name.Text.Trim()),
                Db.P("@d", category.SelectedValue),
                Db.P("@b", brand.Text.Trim()),
                Db.P("@p", price.Value),
                Db.P("@s", (int)stock.Value),
                Db.P("@h", expiry.Value.Date),
                Db.P("@a", active.Checked));
            ClearProduct();
            MessageBox.Show("Đã lưu sản phẩm.");
        }

        void StopProduct()
        {
            Ui.Require(selectedCode != null, "Chọn sản phẩm cần ngừng bán.");
            if (MessageBox.Show(
                "Ngừng bán sản phẩm này? Hóa đơn cũ vẫn được giữ.",
                "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            Db.Exec("UPDATE SanPham SET HoatDong=0 WHERE MaSP=@c", Db.P("@c", selectedCode));
            ClearProduct();
        }

        void DeleteProduct()
        {
            Ui.Require(selectedCode != null, "Chọn mỹ phẩm cần xóa.");
            if (MessageBox.Show("Xóa vĩnh viễn mỹ phẩm chưa có hóa đơn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            Ui.Require(
                Db.Exec(
                    "DELETE SanPham WHERE MaSP=@id AND NOT EXISTS(SELECT 1 FROM ChiTietHoaDon "
                        + "WHERE MaSP=@id)",
                    Db.P("@id", selectedCode)) == 1,
                "Sản phẩm đã phát sinh hóa đơn. Hãy chọn Ngừng bán.");
            ClearProduct();
        }
    }
}
