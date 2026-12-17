using System;
using System.Drawing;
using System.Windows.Forms;

namespace BeautyStore_XML
{
    static class Ui
    {
        public static readonly Color Forest = Color.FromArgb(39, 62, 49);

        public static void Safe(Action action)
        {
            try
            {
                action();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public static readonly Color Accent = Color.FromArgb(63, 111, 91);
        public static readonly Color AccentDark = Color.FromArgb(41, 77, 62);
        public static readonly Color AccentLight = Color.FromArgb(230, 241, 233);
        public static readonly Color Pale = Color.FromArgb(247, 247, 241);
        public static readonly Color White = Color.White;
        public static readonly Color Ink = Color.FromArgb(39, 54, 46);
        public static readonly Color Border = Color.FromArgb(222, 230, 221);
        public static readonly Color Success = Color.FromArgb(52, 137, 107);
        public static readonly Color Danger = Color.FromArgb(181, 71, 83);
        public static readonly Color Info = Color.FromArgb(87, 113, 117);

        public static Button Button(string text, Action act, Color? back = null, int minWidth = 112)
        {
            var baseColor = back ?? Accent;
            var b = new Button
            {
                Text = text,
                AutoSize = true,
                MinimumSize = new Size(minWidth, 34),
                Height = 34,
                FlatStyle = FlatStyle.Flat,
                BackColor = baseColor,
                ForeColor = White,
                Margin = new Padding(3),
                Padding = new Padding(10, 0, 10, 0),
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI Semibold", 9.75f)
            };
            b.FlatAppearance.BorderSize = 0;
            b.AutoEllipsis = true;
            string glyph = ActionGlyph(text);
            if (glyph != null)
            {
                b.Text = CleanText(text);
                b.Image = Icon(glyph, White, 17);
                b.ImageAlign = ContentAlignment.MiddleLeft;
                b.TextImageRelation = TextImageRelation.ImageBeforeText;
            }

            b.MouseEnter += (s, e) =>
            {
                b.BackColor = ControlPaint.Dark(baseColor, 0.08f);
            };
            b.MouseLeave += (s, e) =>
            {
                b.BackColor = baseColor;
            };
            b.Click += (s, e) => Safe(act);
            return b;
        }

        public static Label Label(string t)
        {
            return new Label
            {
                Text = t,
                AutoSize = true,
                ForeColor = Ink,
                Margin = new Padding(4, 12, 4, 4),
                Font = new Font("Segoe UI Semibold", 9.5f)
            };
        }

        public static TextBox Text(int width = 160)
        {
            return new TextBox
            {
                Width = width,
                Margin = new Padding(4, 8, 4, 4),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10f)
            };
        }

        public static ComboBox Combo(int width = 160)
        {
            return new ComboBox
            {
                Width = width,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(4, 8, 4, 4),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f)
            };
        }

        public static FlowLayoutPanel Bar()
        {
            return new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                WrapContents = true,
                Padding = new Padding(8, 5, 8, 5),
                BackColor = White,
                Margin = new Padding(0, 0, 0, 10)
            };
        }

        public static Panel HeaderBlock(string title, string subtitle)
        {
            var p = new Panel
            {
                Dock = DockStyle.Top,
                Height = 66,
                BackColor = Pale,
                Padding = new Padding(14, 10, 14, 8)
            };
            var t = new Label
            {
                Text = title,
                AutoSize = true,
                ForeColor = AccentDark,
                Font = new Font("Segoe UI Semibold", 16f, FontStyle.Bold),
                Location = new Point(12, 3)
            };
            var s = new Label
            {
                Text = subtitle,
                AutoSize = true,
                ForeColor = Color.FromArgb(97, 113, 104),
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(14, 38)
            };
            p.Controls.Add(t);
            p.Controls.Add(s);
            return p;
        }

        public static void Add(FlowLayoutPanel p, params Control[] controls)
        {
            p.Controls.AddRange(controls);
        }

        public static DataGridView Grid()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = White,
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 42,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                GridColor = Border
            };
            g.RowTemplate.Height = 34;
            g.ColumnHeadersDefaultCellStyle.BackColor = AccentLight;
            g.ColumnHeadersDefaultCellStyle.ForeColor = AccentDark;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 246);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(221, 238, 226);
            g.DefaultCellStyle.SelectionForeColor = Ink;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 10f);
            g.DefaultCellStyle.Padding = new Padding(5, 0, 5, 0);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 0, 5, 0);
            return g;
        }

        public static void Bind(DataGridView g, object data)
        {
            g.DataSource = data;
            g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            foreach (DataGridViewColumn c in g.Columns)
            {
                c.SortMode = DataGridViewColumnSortMode.Automatic;
                c.HeaderText = ColumnTitle(c.Name);
                c.MinimumWidth = 65;
                if (c.Name == "TenSP")
                {
                    c.FillWeight = 220;
                    c.MinimumWidth = 150;
                    c.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                }
                if (c.Name == "MaDM" && g.Columns.Contains("TenDM") && g.Columns.Contains("MaSP"))
                    c.Visible = false;
                if (c.Name == "HoatDong")
                    c.FillWeight = 70;
                switch (c.Name)
                {
                    case "DonGia":
                    case "TongTien":
                    case "ThanhTien":
                    case "DoanhThu":
                        c.DefaultCellStyle.Format = "N0";
                        break;
                    case "HanSuDung":
                    case "Ngay":
                        c.DefaultCellStyle.Format = "dd/MM/yyyy";
                        break;
                    case "NgayLap":
                        c.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                        break;
                }
            }
        }

        public static string ColumnTitle(string name)
        {
            switch (name)
            {
                case "MaDH":
                    return "Mã đơn";
                case "TrangThai":
                    return "Trạng thái";
                case "NgayDat":
                    return "Ngày đặt";
                case "MaSP":
                    return "Mã SP";
                case "TenSP":
                    return "Tên mỹ phẩm";
                case "MaDM":
                    return "Mã DM";
                case "TenDM":
                    return "Danh mục";
                case "MaND":
                    return "Mã NV";
                case "MaKH":
                    return "Mã KH";
                case "TenDangNhap":
                    return "Tên đăng nhập";
                case "VaiTro":
                    return "Vai trò";
                case "HoTen":
                    return "Họ tên";
                case "NhanVien":
                    return "Nhân viên";
                case "KhachHang":
                    return "Khách hàng";
                case "MaHD":
                    return "Mã HĐ";
                case "NgayLap":
                    return "Ngày lập";
                case "TongTien":
                    return "Tổng tiền";
                case "SoLuong":
                    return "Số lượng";
                case "DoanhThu":
                    return "Doanh thu";
                case "SoHoaDon":
                    return "Số hóa đơn";
                case "DonGia":
                    return "Đơn giá";
                case "KetQua":
                    return "Kết quả XPath";
                case "DienThoai":
                    return "Điện thoại";
                case "DanhMuc":
                    return "Danh mục";
                case "SoSanPham":
                    return "Số sản phẩm";
                case "ThuongHieu":
                    return "Thương hiệu";
                case "TonKho":
                    return "Tồn kho";
                case "HanSuDung":
                    return "Hạn sử dụng";
                case "HoatDong":
                    return "Đang bán";
                case "ThanhTien":
                    return "Thành tiền";
                case "Ngay":
                    return "Ngày";
                default:
                    return name;
            }
        }

        public static Bitmap Icon(string glyph, Color color, int size)
        {
            var b = new Bitmap(size + 4, size + 4);
            using (var g = Graphics.FromImage(b))
            using (var font = new Font("Segoe MDL2 Assets", size, GraphicsUnit.Pixel))
            using (var brush = new SolidBrush(color))
            using (var sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            {
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                g.DrawString(glyph, font, brush, new RectangleF(0, 0, b.Width, b.Height), sf);
            }

            return b;
        }

        static string CleanText(string text)
        {
            int i = 0;
            while (i < text.Length && !char.IsLetterOrDigit(text, i))
                i++;
            return i < text.Length ? text.Substring(i) : text;
        }

        static string ActionGlyph(string text)
        {
            string t = CleanText(text).ToLowerInvariant();
            if (t.StartsWith("thêm") || t.StartsWith("tạo") || t.StartsWith("chèn"))
                return "\uE710";
            if (t.StartsWith("sửa") || t.StartsWith("đổi"))
                return "\uE70F";
            if (t.StartsWith("xóa") || t.StartsWith("ngừng") || t.StartsWith("bỏ"))
                return "\uE74D";
            if (t.StartsWith("tìm") || t.StartsWith("xpath") || t.StartsWith("chạy xpath"))
                return "\uE721";
            if (t.StartsWith("làm mới"))
                return "\uE72C";
            if (t.StartsWith("xuất") || t.StartsWith("sql"))
                return "\uE74E";
            if (t.StartsWith("mở") || t.StartsWith("xem"))
                return "\uE8E5";
            if (t.StartsWith("thanh toán") || t.StartsWith("chọn mua"))
                return "\uE7BF";
            if (t.StartsWith("đăng"))
                return "\uE8AC";
            if (t.StartsWith("kiểm tra"))
                return "\uE73E";
            return null;
        }

        public static object Cell(DataGridView g, string n)
        {
            if (g.CurrentRow == null)
                throw new InvalidOperationException("Vui lòng chọn một dòng.");
            return g.CurrentRow.Cells[n].Value;
        }

        public static void Require(bool ok, string m)
        {
            if (!ok)
                throw new InvalidOperationException(m);
        }
    }
}
