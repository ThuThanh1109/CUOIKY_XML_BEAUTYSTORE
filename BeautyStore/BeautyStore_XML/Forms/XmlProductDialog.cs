using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Xml.Linq;

namespace BeautyStore_XML
{
    internal sealed class XmlProductDialog : Form
    {
        private readonly TextBox code = Ui.Text();
        private readonly TextBox productName = Ui.Text();
        private readonly TextBox category = Ui.Text();
        private readonly TextBox brand = Ui.Text();
        private readonly TextBox price = Ui.Text();
        private readonly TextBox stock = Ui.Text();
        private readonly TextBox expiry = Ui.Text();
        private readonly CheckBox active = new CheckBox { Checked = true, Text = "Đang bán", AutoSize = true };
        private readonly Action<XElement> save;

        public XmlProductDialog(XElement current, Action<XElement> saveProduct)
        {
            save = saveProduct;
            Text = current == null ? "Thêm mỹ phẩm vào XML" : "Sửa mỹ phẩm trong XML";
            Font = new Font("Segoe UI", 10f);
            AutoScaleMode = AutoScaleMode.Font;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(550, 488);
            MinimumSize = new Size(480, 440);
            BackColor = Ui.Pale;
            AutoScroll = true;
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Top, ColumnCount = 2, AutoSize = true, Padding = new Padding(16)
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            Controls.Add(panel);
            AddField(panel, "Mã sản phẩm", code);
            AddField(panel, "Tên mỹ phẩm", productName);
            AddField(panel, "Danh mục", category);
            AddField(panel, "Thương hiệu", brand);
            AddField(panel, "Đơn giá (đ)", price);
            AddField(panel, "Tồn kho", stock);
            AddField(panel, "Hạn (dd/MM/yyyy)", expiry);
            AddField(panel, "Trạng thái", active);

            expiry.Text = DateTime.Today.AddYears(1).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            stock.Text = "0";
            if (current != null)
            {
                code.Text = (string)current.Element("MaSP");
                code.ReadOnly = true;
                productName.Text = (string)current.Element("TenSP");
                category.Text = (string)current.Element("DanhMuc");
                brand.Text = (string)current.Element("ThuongHieu");
                price.Text = ((decimal)current.Element("DonGia")).ToString("0", CultureInfo.InvariantCulture);
                stock.Text = (string)current.Element("TonKho");
                expiry.Text = ((DateTime)current.Element("HanSuDung")).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                active.Checked = (bool)current.Element("HoatDong");
            }

            var actions = Ui.Bar();
            var submit = Ui.Button("Lưu XML", SaveProduct);
            var cancel = Ui.Button("Hủy", Close, Ui.Info);
            Ui.Add(actions, submit, cancel);
            panel.Controls.Add(actions, 1, 8);
            AcceptButton = submit;
            CancelButton = cancel;
        }

        private static void AddField(TableLayoutPanel panel, string label, Control field)
        {
            int row = panel.Controls.Count / 2;
            field.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            panel.Controls.Add(Ui.Label(label), 0, row);
            panel.Controls.Add(field, 1, row);
        }

        private void SaveProduct()
        {
            int amount, quantity;
            DateTime date;
            Ui.Require(int.TryParse(price.Text, out amount) && amount > 0 && amount <= 999999999,
                "Đơn giá phải là số nguyên từ 1 đến 999999999, không nhập dấu phân cách.");
            Ui.Require(int.TryParse(stock.Text, out quantity) && quantity >= 0 && quantity <= 1000000,
                "Tồn kho phải là số nguyên từ 0 đến 1000000.");
            Ui.Require(DateTime.TryParseExact(expiry.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out date), "Nhập ngày hợp lệ theo mẫu dd/MM/yyyy.");
            var product = new XElement("SanPham",
                new XElement("MaSP", code.Text.Trim()),
                new XElement("TenSP", productName.Text.Trim()),
                new XElement("DanhMuc", category.Text.Trim()),
                new XElement("ThuongHieu", brand.Text.Trim()),
                new XElement("DonGia", amount),
                new XElement("TonKho", quantity),
                new XElement("HanSuDung", date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
                new XElement("HoatDong", active.Checked));
            save(product);
            DialogResult = DialogResult.OK;
        }
    }
}
