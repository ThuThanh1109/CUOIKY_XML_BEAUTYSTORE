using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace BeautyStore_XML
{
    public sealed class MainForm : Form
    {
        readonly bool admin;
        public bool Logout { get; private set; }
        readonly TabControl tabs = new TabControl
        {
            Dock = DockStyle.Fill,
            Appearance = TabAppearance.FlatButtons,
            SizeMode = TabSizeMode.Fixed,
            ItemSize = new Size(1, 1),
            Multiline = true
        };
        readonly string fullName;
        readonly Dictionary<string, Button> nav = new Dictionary<string, Button>();
        Label topTitle;

        public MainForm(int id, string fullName, bool isAdmin)
        {
            admin = isAdmin;
            Text = "BeautyStore • Quản lý cửa hàng mỹ phẩm";
            Size = new Size(1400, 850);
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1100, 700);
            Font = new Font("Segoe UI", 10f);
            BackColor = Ui.Pale;
            this.fullName = fullName;
            Controls.Add(tabs);
            // Chỉ khởi tạo các màn hình phù hợp với vai trò đăng nhập.
            var salesPage = new SalesPage(id);
            var xmlPage = new XmlPage(admin);
            tabs.TabPages.Add(new DashboardPage(id, fullName, admin, SelectPage));
            tabs.TabPages.Add(new CatalogPage(code =>
            {
                salesPage.FindProduct(code);
                SelectPage("sales");
            }));
            if (admin)
            {
                tabs.TabPages.Add(new ProductsPage(xmlPage.ExportProducts));
                tabs.TabPages.Add(new CategoriesPage());
                tabs.TabPages.Add(new BrandsPage());
            }

            tabs.TabPages.Add(new CustomersPage(admin));
            tabs.TabPages.Add(salesPage);
            tabs.TabPages.Add(new InvoicesPage(id, admin));
            if (admin)
            {
                tabs.TabPages.Add(new StatisticsPage());
                tabs.TabPages.Add(new AccountsPage(id));
            }

            tabs.TabPages.Add(xmlPage);
            tabs.TabPages.Add(new ProfilePage(id, fullName, admin));
            Controls.Add(BuildSidebar());
            Controls.Add(BuildTopBar());
            SelectPage("dashboard");
            Shown += (sender, args) => ActivatePage();
            tabs.SelectedIndexChanged += (sender, args) => ActivatePage();
        }

        void ActivatePage()
        {
            var page = tabs.SelectedTab as StorePage;
            if (page == null)
                return;
            UpdateNavigation();
            Ui.Safe(page.Reload);
        }

        Control BuildTopBar()
        {
            var top = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.White,
                Padding = new Padding(20, 8, 20, 8)
            };
            var right = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 385,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 4, 0, 0)
            };
            right.Controls.Add(
                Ui.Button(
                    "Đăng xuất",
                    () =>
                    {
                        if (MessageBox.Show("Đăng xuất khỏi BeautyStore?", "Xác nhận",
                            MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {
                            Logout = true;
                            Close();
                        }
                    },
                    Ui.Accent,
                    115));
            var who = new Label
            {
                Text = fullName + "\n" + (admin ? "Quản trị viên" : "Nhân viên bán hàng"),
                AutoSize = false,
                Width = 235,
                Height = 48,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Ui.Ink,
                Font = new Font("Segoe UI", 10f),
                AutoEllipsis = true
            };
            right.Controls.Add(who);
            top.Controls.Add(right);
            topTitle = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Tổng quan",
                Font = new Font("Segoe UI Semibold", 18f),
                ForeColor = Ui.Forest,
                TextAlign = ContentAlignment.MiddleLeft
            };
            top.Controls.Add(topTitle);
            topTitle.SendToBack();
            top.Paint += (o, e) =>
            {
                using (var pen = new Pen(Ui.Border))
                    e.Graphics.DrawLine(pen, 0, top.Height - 1, top.Width, top.Height - 1);
            };
            return top;
        }

        Control BuildSidebar()
        {
            var side = new Panel
            {
                Dock = DockStyle.Left,
                Width = 240,
                BackColor = Color.White,
                Padding = new Padding(12)
            };
            var logo = new Panel
            {
                Dock = DockStyle.Top,
                Height = 74,
                BackColor = Color.White
            };
            var logoIcon = new PictureBox
            {
                Image = Ui.Icon("\uE719", Color.White, 36),
                SizeMode = PictureBoxSizeMode.CenterImage,
                BackColor = Ui.Accent,
                Location = new Point(3, 10),
                Size = new Size(49, 49)
            };
            logo.Controls.Add(logoIcon);
            logo.Controls.Add(
                new Label
                {
                    Text = "BEAUTY",
                    Location = new Point(62, 9),
                    AutoSize = true,
                    Font = new Font("Segoe UI Semibold", 19f),
                    ForeColor = Ui.Forest
                });
            logo.Controls.Add(
                new Label
                {
                    Text = "STORE  /  POS",
                    Location = new Point(65, 44),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9f),
                    ForeColor = Color.FromArgb(97, 113, 104)
                });
            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.White
            };
            var subtitle = new Label
            {
                Text = "KHÔNG GIAN LÀM VIỆC",
                ForeColor = Color.FromArgb(97, 113, 104),
                Font = new Font("Segoe UI Semibold", 8.5f),
                Width = 184,
                Height = 23,
                TextAlign = ContentAlignment.MiddleLeft
            };
            flow.Controls.Add(subtitle);
            AddNav(flow, "dashboard", "Tổng quan", "\uE80F");
            AddNav(flow, "catalog", "Danh sách mỹ phẩm", "\uE719");
            if (admin)
            {
                AddNav(flow, "products", "Quản lý mỹ phẩm", "\uE7B8");
                AddNav(flow, "categories", "Danh mục", "\uE8B7");
                AddNav(flow, "brands", "Thương hiệu", "\uE8EC");
            }

            AddNav(flow, "customers", "Khách hàng", "\uE716");
            AddNav(flow, "sales", "Bán hàng", "\uE7BF");
            AddNav(flow, "invoices", "Lịch sử hóa đơn", "\uE8A5");
            if (admin)
            {
                AddNav(flow, "stats", "Thống kê", "\uE9D9");
                AddNav(flow, "accounts", "Quản lý tài khoản", "\uE77B");
            }

            AddNav(flow, "xml", "Trung tâm XML", "\uE943");
            AddNav(flow, "profile", "Tài khoản của tôi", "\uE713");
            var foot = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 35,
                Text = "BEAUTYSTORE  •  4.1",
                ForeColor = Color.FromArgb(97, 113, 104),
                Font = new Font("Segoe UI", 9f),
                TextAlign = ContentAlignment.MiddleLeft
            };
            flow.Resize += (o, e) =>
            {
                foreach (Control child in flow.Controls)
                    child.Width = Math.Max(100, flow.ClientSize.Width - 22);
            };
            side.Controls.Add(flow);
            side.Controls.Add(foot);
            side.Controls.Add(logo);
            return side;
        }

        void AddNav(FlowLayoutPanel f, string key, string title, string glyph)
        {
            var b = new Button
            {
                Text = title,
                Tag = title,
                Width = 184,
                Height = 35,
                Margin = new Padding(0, 0, 0, 2),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Ui.Forest,
                Font = new Font("Segoe UI Semibold", 10f),
                Image = Ui.Icon(glyph, Ui.AccentDark, 20),
                ImageAlign = ContentAlignment.MiddleLeft,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Ui.AccentLight;
            b.FlatAppearance.MouseDownBackColor = Ui.AccentLight;
            b.Click += (o, e) => Ui.Safe(() => SelectPage(key));
            nav[key] = b;
            f.Controls.Add(b);
        }

        void SelectPage(string key)
        {
            if (tabs.TabPages.ContainsKey(key))
            {
                tabs.SelectedTab = tabs.TabPages[key];
                UpdateNavigation();
            }
        }

        void UpdateNavigation()
        {
            if (tabs.SelectedTab == null)
                return;
            foreach (var x in nav)
            {
                x.Value.BackColor = x.Key == tabs.SelectedTab.Name ? Ui.AccentLight : Color.White;
            }

            if (topTitle != null && nav.ContainsKey(tabs.SelectedTab.Name))
                topTitle.Text = (string)nav[tabs.SelectedTab.Name].Tag;
        }
    }
}
