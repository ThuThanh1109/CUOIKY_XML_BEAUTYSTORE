using System;
using System.Linq;
using System.Windows.Forms;

namespace BeautyStore_XML
{
    internal sealed class CustomersPage : StorePage
    {
        readonly DataGridView customers = Ui.Grid();
        readonly TextBox customerName = Ui.Text(200), phone = Ui.Text(160);
        readonly bool admin;
        int selectedCustomer;

        public CustomersPage(bool isAdmin) : base("customers", "👥 Khách hàng")
        {
            admin = isAdmin;
            BuildCustomers();
        }

        public override void Reload()
        {
            ResetCustomer();
        }

        void BuildCustomers()
        {
            var b = Ui.Bar();
            Ui.Add(
                b,
                Ui.Label("Họ tên"),
                customerName,
                Ui.Label("Điện thoại"),
                phone,
                Ui.Button("➕ Thêm", () => SaveCustomer(false), Ui.Accent),
                Ui.Button("✏ Sửa", () => SaveCustomer(true), Ui.Info),
                Ui.Button("🔄 Làm mới", ResetCustomer, Ui.Success));
            if (admin)
            {
                b.Controls.Add(
                    Ui.Button(
                        "🗑 Xóa",
                        () =>
                        {
                            Ui.Require(selectedCustomer > 0, "Chọn khách hàng.");
                            if (MessageBox.Show("Xóa khách hàng?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                                return;
                            int n = Db.Exec(
                                "DELETE KhachHang WHERE MaKH=@id AND NOT EXISTS(SELECT 1 FROM HoaDon WHERE MaKH=@id)",
                                Db.P("@id", selectedCustomer));
                            Ui.Require(n > 0, "Khách đã có hóa đơn, không thể xóa.");
                            ResetCustomer();
                        },
                        Ui.Danger));
            }
            SetContent(
                "Quản lý khách hàng",
                "Lưu thông tin khách hàng phục vụ bán hàng và tra cứu hóa đơn.",
                customers,
                b);
            customers.CellClick += (s, e) => Ui.Safe(() =>
            {
                if (e.RowIndex < 0)
                    return;
                selectedCustomer = (int)Ui.Cell(customers, "MaKH");
                customerName.Text = (string)Ui.Cell(customers, "HoTen");
                phone.Text = (string)Ui.Cell(customers, "DienThoai");
            });
        }

        void LoadCustomers()
        {
            Ui.Bind(customers, Db.Table("SELECT * FROM KhachHang ORDER BY MaKH"));
        }

        void ResetCustomer()
        {
            selectedCustomer = 0;
            customerName.Clear();
            phone.Clear();
            LoadCustomers();
        }

        void SaveCustomer(bool edit)
        {
            Ui.Require(
                customerName.Text.Trim().Length > 0 && customerName.Text.Trim().Length <= 100 && phone.Text.Trim().Length >= 8
                    && phone.Text.Trim().Length <= 20 && phone.Text.Trim().All(char.IsDigit),
                "Nhập họ tên và số điện thoại hợp lệ.");
            Ui.Require(!edit || selectedCustomer > 0, "Chọn khách hàng.");
            Db.Exec(
                edit ? "UPDATE KhachHang SET HoTen=@n,DienThoai=@p WHERE MaKH=@id"
                    : "INSERT KhachHang(HoTen,DienThoai) VALUES(@n,@p)",
                Db.P("@n", customerName.Text.Trim()),
                Db.P("@p", phone.Text.Trim()),
                Db.P("@id", selectedCustomer));
            ResetCustomer();
        }
    }
}
