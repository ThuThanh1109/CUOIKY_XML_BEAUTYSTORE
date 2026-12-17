using System;
using System.Windows.Forms;

namespace BeautyStore_XML
{
    internal sealed class AccountsPage : StorePage
    {
        readonly DataGridView accounts = Ui.Grid();
        readonly TextBox accountUser = Ui.Text(150), accountName = Ui.Text(200), accountPass = Ui.Text(150),
            accountSearch = Ui.Text(180);
        readonly int userId;
        readonly ComboBox role = Ui.Combo(130);
        int accountId;

        public AccountsPage(int id) : base("accounts", "Tài khoản")
        {
            userId = id;
            BuildAccounts();
        }

        public override void Reload()
        {
            ResetAccount();
        }

        void BuildAccounts()
        {
            role.Items.AddRange(new object[]
            {
                "Admin",
                "NhanVien"
            });
            role.SelectedIndex = 1;
            accountPass.UseSystemPasswordChar = true;
            var b = Ui.Bar();
            Ui.Add(
                b,
                Ui.Label("Tên đăng nhập"),
                accountUser,
                Ui.Label("Họ tên"),
                accountName,
                Ui.Label("Vai trò"),
                role,
                Ui.Label("Mật khẩu mới"),
                accountPass);
            var a = Ui.Bar();
            Ui.Add(
                a,
                Ui.Button("Thêm", () => SaveAccount(false), Ui.Accent),
                Ui.Button("Sửa / đặt mật khẩu", () => SaveAccount(true), Ui.Info, 150),
                Ui.Button("Xóa", DeleteAccount, Ui.Danger),
                Ui.Button("Làm mới", ResetAccount, Ui.Success),
                accountSearch,
                Ui.Button("Tìm", LoadAccounts, Ui.Info));
            SetContent(
                "Quản lý tài khoản",
                "Thêm nhân viên, phân quyền và đặt lại mật khẩu. Mật khẩu không hiển thị trong bảng.",
                accounts,
                b,
                a);
            accounts.CellClick += (o, e) => Ui.Safe(() =>
            {
                if (e.RowIndex < 0)
                    return;
                accountId = (int)Ui.Cell(accounts, "MaND");
                accountUser.Text = (string)Ui.Cell(accounts, "TenDangNhap");
                accountName.Text = (string)Ui.Cell(accounts, "HoTen");
                role.SelectedItem = (string)Ui.Cell(accounts, "VaiTro");
                accountPass.Clear();
            });
        }

        void LoadAccounts()
        {
            Ui.Bind(
                accounts,
                Db.Table(
                    "SELECT MaND,TenDangNhap,HoTen,VaiTro FROM NguoiDung "
                        + "WHERE TenDangNhap LIKE N'%'+@q+N'%' OR HoTen LIKE N'%'+@q+N'%' ORDER BY MaND",
                    Db.P("@q", accountSearch.Text.Trim())));
        }

        void ResetAccount()
        {
            accountId = 0;
            accountUser.Clear();
            accountName.Clear();
            accountPass.Clear();
            role.SelectedIndex = 1;
            accountSearch.Clear();
            LoadAccounts();
        }

        void SaveAccount(bool edit)
        {
            Ui.Require((!edit || accountId > 0), "Chọn tài khoản cần sửa.");
            Ui.Require(
                accountUser.Text.Trim().Length > 0 && accountUser.Text.Trim().Length <= 50 && accountName.Text.Trim().Length > 0
                    && accountName.Text.Trim().Length <= 100 && role.SelectedItem != null,
                "Nhập đầy đủ thông tin hợp lệ.");
            string pass = accountPass.Text;
            Ui.Require(
                (edit && pass.Length == 0) || (pass.Length >= 8 && pass.Length <= 100),
                "Mật khẩu mới từ 8 đến 100 ký tự.");
            Ui.Require(!edit || accountId != userId || role.Text == "Admin",
                "Không thể tự bỏ quyền quản trị.");
            var sql = edit ? "UPDATE NguoiDung SET TenDangNhap=@u,HoTen=@n,VaiTro=@r,MatKhauHash=CASE "
                + "WHEN @p=N'' THEN MatKhauHash ELSE HASHBYTES('SHA2_256',CONVERT(nvarchar(4000),@p)) END "
                + "WHERE MaND=@id" : "INSERT NguoiDung(TenDangNhap,HoTen,VaiTro,MatKhauHash) "
                + "VALUES(@u,@n,@r,HASHBYTES('SHA2_256',CONVERT(nvarchar(4000),@p)))";
            Db.Exec(
                sql,
                Db.P("@u", accountUser.Text.Trim()),
                Db.P("@n", accountName.Text.Trim()),
                Db.P("@r", role.Text),
                Db.P("@p", pass),
                Db.P("@id", accountId));
            ResetAccount();
            MessageBox.Show("Đã lưu tài khoản.");
        }

        void DeleteAccount()
        {
            Ui.Require(accountId > 0 && accountId != userId, "Không thể xóa tài khoản đang đăng nhập.");
            if (MessageBox.Show("Xóa tài khoản chưa phát sinh hóa đơn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            Ui.Require(
                Db.Exec(
                    "DELETE NguoiDung WHERE MaND=@id AND NOT EXISTS(SELECT 1 FROM HoaDon WHERE MaND=@id)",
                    Db.P("@id", accountId)) == 1,
                "Tài khoản đã phát sinh hóa đơn, không thể xóa.");
            ResetAccount();
        }
    }
}
