using System;
using System.Windows.Forms;

namespace BeautyStore_XML
{
    internal sealed class CategoriesPage : StorePage
    {
        readonly DataGridView categories = Ui.Grid();
        readonly TextBox catName = Ui.Text(240);
        int selectedCategory;

        public CategoriesPage() : base("categories", "🗂 Danh mục")
        {
            BuildCategories();
        }

        public override void Reload()
        {
            ResetCategory();
        }

        void BuildCategories()
        {
            var b = Ui.Bar();
            Ui.Add(
                b,
                Ui.Label("Tên danh mục"),
                catName,
                Ui.Button("➕ Thêm", () => SaveCategory(false), Ui.Accent),
                Ui.Button("✏ Sửa", () => SaveCategory(true), Ui.Info),
                Ui.Button(
                    "🗑 Xóa",
                    () =>
                    {
                        Ui.Require(selectedCategory > 0, "Chọn danh mục.");
                        if (MessageBox.Show("Xóa danh mục?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {
                            Db.Exec(
                                "DELETE DanhMuc WHERE MaDM=@id AND NOT EXISTS(SELECT 1 FROM SanPham WHERE MaDM=@id)",
                                Db.P("@id", selectedCategory));
                            var d = Db.Table(
                                "SELECT MaDM FROM DanhMuc WHERE MaDM=@id",
                                Db.P("@id", selectedCategory));
                            Ui.Require(d.Rows.Count == 0, "Danh mục đang có sản phẩm.");
                            ResetCategory();
                        }
                    },
                    Ui.Danger),
                Ui.Button("🔄 Làm mới", ResetCategory, Ui.Success));
            SetContent("Quản lý danh mục", "Thêm, sửa hoặc xóa danh mục mỹ phẩm.", categories, b);
            categories.CellClick += (s, e) => Ui.Safe(() =>
            {
                if (e.RowIndex < 0)
                    return;
                selectedCategory = (int)Ui.Cell(categories, "MaDM");
                catName.Text = (string)Ui.Cell(categories, "TenDM");
            });
        }

        void LoadCategories()
        {
            var d = Db.Table("SELECT * FROM DanhMuc ORDER BY TenDM");
            Ui.Bind(categories, d);
        }

        void ResetCategory()
        {
            selectedCategory = 0;
            catName.Clear();
            LoadCategories();
        }

        void SaveCategory(bool edit)
        {
            Ui.Require(
                catName.Text.Trim().Length > 0 && catName.Text.Trim().Length <= 100,
                "Nhập tên danh mục hợp lệ.");
            Ui.Require(!edit || selectedCategory > 0, "Chọn danh mục.");
            Db.Exec(
                edit ? "UPDATE DanhMuc SET TenDM=@n WHERE MaDM=@id" : "INSERT DanhMuc(TenDM) VALUES(@n)",
                Db.P("@n", catName.Text.Trim()),
                Db.P("@id", selectedCategory));
            ResetCategory();
        }
    }
}
