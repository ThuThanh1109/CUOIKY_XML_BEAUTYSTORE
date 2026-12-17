using System;
using System.Drawing;
using System.Windows.Forms;

namespace BeautyStore_XML
{
    public class Login : Form
    {
        public int UserId;
        public string FullName;
        public bool IsAdmin;
        readonly TextBox user = Ui.Text(250);
        readonly TextBox pass = Ui.Text(250);

        public Login()
        {
            Text = "Đăng nhập";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowIcon = false;
            BackColor = Ui.Pale;
            Font = new Font("Segoe UI", 10.5f);
            AutoScaleMode = AutoScaleMode.None;

            // Dùng chiều cao phông chữ để giữ khoảng cách khi Windows phóng to màn hình.
            int unit = Font.Height;
            int margin = 2 * unit;
            int width = 17 * unit;
            int top = unit * 3 / 2;

            var brand = new Label
            {
                Text = "BeautyStore",
                Font = new Font("Georgia", 28f, FontStyle.Regular),
                ForeColor = Ui.AccentDark,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(margin, top, width, 3 * unit)
            };
            Controls.Add(brand);
            top = brand.Bottom + unit;

            pass.UseSystemPasswordChar = true;
            top = AddField("Tên đăng nhập", user, margin, top, width, 0) + unit;
            top = AddField("Mật khẩu", pass, margin, top, width, 1) + unit * 2 / 3;

            var show = new CheckBox
            {
                Text = "Hiện mật khẩu",
                ForeColor = Ui.Ink,
                Location = new Point(margin, top),
                AutoSize = true,
                TabIndex = 2
            };
            show.CheckedChanged += (sender, args) => pass.UseSystemPasswordChar = !show.Checked;
            Controls.Add(show);

            var login = new Button
            {
                Text = "Đăng nhập",
                FlatStyle = FlatStyle.Flat,
                BackColor = Ui.Accent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Bounds = new Rectangle(margin, show.Bottom + unit, width, unit * 9 / 4),
                TabIndex = 3
            };
            login.FlatAppearance.BorderSize = 0;
            login.FlatAppearance.MouseOverBackColor = Ui.AccentDark;
            login.FlatAppearance.MouseDownBackColor = Ui.Forest;
            login.Click += (sender, args) => Ui.Safe(SignIn);
            Controls.Add(login);

            ClientSize = new Size(width + 2 * margin, login.Bottom + unit * 3 / 2);
            AcceptButton = login;
            ActiveControl = user;
        }

        private int AddField(string caption, TextBox input, int left, int top, int width, int index)
        {
            int unit = Font.Height;
            var label = new Label
            {
                Text = caption,
                Font = new Font("Segoe UI Semibold", 10f),
                ForeColor = Ui.Ink,
                TextAlign = ContentAlignment.MiddleLeft,
                Bounds = new Rectangle(left, top, width, unit + 4)
            };
            Controls.Add(label);

            var frame = new Panel
            {
                BackColor = Color.White,
                Bounds = new Rectangle(left, label.Bottom + unit / 4, width, 2 * unit),
                TabIndex = index,
                TabStop = false
            };
            input.AccessibleName = caption;
            input.BorderStyle = BorderStyle.None;
            input.Font = Font;
            input.ForeColor = Ui.Ink;
            input.BackColor = Color.White;
            input.Width = width - unit;
            input.Location = new Point(unit / 2, (frame.Height - input.PreferredHeight) / 2);
            input.TabIndex = 0;

            frame.Paint += (sender, args) =>
            {
                var border = input.Focused ? Ui.Accent : Color.FromArgb(178, 194, 183);
                ControlPaint.DrawBorder(args.Graphics, frame.ClientRectangle, border, ButtonBorderStyle.Solid);
            };
            frame.Click += (sender, args) => input.Focus();
            label.Click += (sender, args) => input.Focus();
            input.Enter += (sender, args) => frame.Invalidate();
            input.Leave += (sender, args) => frame.Invalidate();
            frame.Controls.Add(input);
            Controls.Add(frame);
            return frame.Bottom;
        }

        void SignIn()
        {
            Ui.Require(
                user.Text.Trim().Length > 0 && pass.Text.Length > 0,
                "Vui lòng nhập tài khoản và mật khẩu.");
            var dt = Db.Table(
                "SELECT MaND,HoTen,VaiTro FROM NguoiDung WHERE TenDangNhap=@u "
                    + "AND MatKhauHash=HASHBYTES('SHA2_256',CONVERT(nvarchar(4000),@p))",
                Db.P("@u", user.Text.Trim()),
                Db.P("@p", pass.Text));
            Ui.Require(dt.Rows.Count == 1, "Sai tên đăng nhập hoặc mật khẩu.");
            UserId = (int)dt.Rows[0]["MaND"];
            FullName = (string)dt.Rows[0]["HoTen"];
            IsAdmin = (string)dt.Rows[0]["VaiTro"] == "Admin";
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
