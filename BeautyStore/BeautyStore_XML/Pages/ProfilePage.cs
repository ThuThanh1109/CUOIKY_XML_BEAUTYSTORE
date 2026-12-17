using System;
using System.Drawing;
using System.Windows.Forms;

namespace BeautyStore_XML
{
    internal sealed class ProfilePage : StorePage
    {
        readonly int userId;
        readonly string fullName;
        readonly bool admin;

        public ProfilePage(int id, string fullName, bool isAdmin) : base("profile", "Tài khoản của tôi")
        {
            userId = id;
            this.fullName = fullName;
            admin = isAdmin;
            BuildProfile();
        }

        void BuildProfile()
        {
            var old = Ui.Text(230);
            var next = Ui.Text(230);
            var again = Ui.Text(230);
            old.UseSystemPasswordChar = next.UseSystemPasswordChar = again.UseSystemPasswordChar = true;
            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.White,
                Padding = new Padding(24),
                AutoScroll = true
            };
            panel.Controls.Add(Ui.Label(fullName + "  •  " + (admin ? "Quản trị viên" : "Nhân viên")));
            panel.Controls.Add(Ui.Label("Mật khẩu hiện tại"));
            panel.Controls.Add(old);
            panel.Controls.Add(Ui.Label("Mật khẩu mới"));
            panel.Controls.Add(next);
            panel.Controls.Add(Ui.Label("Nhập lại mật khẩu"));
            panel.Controls.Add(again);
            panel.Controls.Add(
                Ui.Button(
                    "Đổi mật khẩu",
                    () =>
                    {
                        Ui.Require(
                            next.Text.Length >= 8 && next.Text.Length <= 100 && next.Text == again.Text,
                            "Mật khẩu mới ít nhất 8 ký tự và phải khớp.");
                        Ui.Require(
                            Db.Exec(
                                "UPDATE NguoiDung "
                                    + "SET MatKhauHash=HASHBYTES('SHA2_256',CONVERT(nvarchar(4000),@n)) "
                                    + "WHERE MaND=@id "
                                    + "AND MatKhauHash=HASHBYTES('SHA2_256',CONVERT(nvarchar(4000),@o))",
                                Db.P("@n", next.Text),
                                Db.P("@o", old.Text),
                                Db.P("@id", userId)) == 1,
                            "Mật khẩu hiện tại không đúng.");
                        old.Clear();
                        next.Clear();
                        again.Clear();
                        MessageBox.Show("Đổi mật khẩu thành công.");
                    },
                    Ui.Accent,
                    180));
            SetContent("Thông tin cá nhân", "Đổi mật khẩu đăng nhập hệ thống.", panel);
        }
    }
}
