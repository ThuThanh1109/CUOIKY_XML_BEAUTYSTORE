using System;
using System.Windows.Forms;

namespace BeautyStore_XML
{
    internal sealed class BrandsPage : StorePage
    {
        readonly DataGridView brands = Ui.Grid();
        readonly TextBox newBrand = Ui.Text(220);

        public BrandsPage() : base("brands", "Thương hiệu")
        {
            BuildBrands();
        }

        public override void Reload()
        {
            LoadBrands();
        }

        void BuildBrands()
        {
            var b = Ui.Bar();
            Ui.Add(
                b,
                Ui.Label("Tên thương hiệu mới"),
                newBrand,
                Ui.Button("Đổi tên", RenameBrand, Ui.Accent),
                Ui.Button("Làm mới", LoadBrands, Ui.Info));
            SetContent(
                "Quản lý thương hiệu",
                "Thương hiệu được lưu cùng mỹ phẩm; thêm thương hiệu khi thêm sản phẩm, đổi tên đồng loạt tại đây.",
                brands,
                b);
        }

        void LoadBrands()
        {
            Ui.Bind(
                brands,
                Db.Table("SELECT ThuongHieu,COUNT(*) AS SoSanPham,SUM(TonKho) AS TonKho FROM SanPham "
                    + "GROUP BY ThuongHieu ORDER BY ThuongHieu"));
        }

        void RenameBrand()
        {
            string old = Convert.ToString(Ui.Cell(brands, "ThuongHieu")), next = newBrand.Text.Trim();
            Ui.Require(next.Length > 0 && next.Length <= 100, "Nhập tên thương hiệu hợp lệ.");
            if (MessageBox.Show(
                "Đổi tên thương hiệu cho toàn bộ mỹ phẩm liên quan?",
                "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            Db.Exec(
                "UPDATE SanPham SET ThuongHieu=@n WHERE ThuongHieu=@o",
                Db.P("@n", next),
                Db.P("@o", old));
            newBrand.Clear();
            LoadBrands();
        }
    }
}
