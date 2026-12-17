using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;

namespace BeautyStore_XML
{
    internal sealed class XmlPage : StorePage
    {
        readonly bool admin;
        readonly Label xmlStatus = Ui.Label("Chưa mở XML");
        readonly TextBox xmlSearch = Ui.Text(170);
        readonly TextBox advancedXPath = Ui.Text(290);
        readonly DataGridView xmlGrid = Ui.Grid();
        string xmlPath;

        public XmlPage(bool isAdmin) : base("xml", "Trung tâm XML")
        {
            admin = isAdmin;
            BuildXml();
        }

        void BuildXml()
        {
            var files = Ui.Bar();
            Ui.Add(files, Ui.Button("Mở XML", OpenXml, Ui.Info), Ui.Button("Xem nguồn", ViewXml, Ui.Info));
            if (admin)
            {
                Ui.Add(
                    files,
                    Ui.Button("Tạo XML mới", NewXml),
                    Ui.Button("SQL → XML", ExportProducts),
                    Ui.Button("XML → SQL", ImportXml));
            }
            var tools = Ui.Bar();
            Ui.Add(
                tools,
                Ui.Label("Tên / mã"),
                xmlSearch,
                Ui.Button("Tìm XPath", SearchXml),
                Ui.Label("Biểu thức"),
                advancedXPath,
                Ui.Button("Chạy XPath", AdvancedSearch));
            var actions = Ui.Bar();
            if (admin)
            {
                Ui.Add(
                    actions,
                    Ui.Button("Thêm XML", AddProduct),
                    Ui.Button("Sửa XML", EditProduct, Ui.Info),
                    Ui.Button("Xóa XML", DeleteProduct, Ui.Danger),
                    Ui.Button("Sửa nguồn", EditXml, Ui.Info));
            }
            Ui.Add(actions, Ui.Button("Kiểm tra XSD", CheckSchema), Ui.Button("XSLT → HTML", ExportHtml));
            var info = Ui.Bar();
            info.Controls.Add(xmlStatus);
            SetContent(
                "Trung tâm XML",
                admin
                    ? "Thêm, sửa và xóa chỉ thay đổi tệp. Chọn XML → SQL khi muốn nhập dữ liệu vào cửa hàng."
                    : "Mở danh sách mỹ phẩm để tra cứu, kiểm tra XSD và xuất HTML.",
                xmlGrid,
                files,
                actions,
                tools,
                info);
        }

        void CheckSchema()
        {
            RequireFile();
            ProductXmlStore.Load(xmlPath);
            MessageBox.Show("XML hợp lệ theo SanPham.xsd.");
        }

        void ExportHtml()
        {
            RequireFile();
            ProductXmlStore.Load(xmlPath);
            using (var dialog = new SaveFileDialog
            {
                Filter = "HTML|*.html",
                FileName = "DanhSachMyPham.html"
            })
            {
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;
                Ui.Require(
                    !string.Equals(
                        Path.GetFullPath(xmlPath),
                        Path.GetFullPath(dialog.FileName),
                        StringComparison.OrdinalIgnoreCase),
                    "Hãy chọn tên khác tệp XML.");
                XmlService.Transform(xmlPath, "SanPham.xslt", dialog.FileName);
            }
        }

        void RequireFile()
        {
            Ui.Require(xmlPath != null, "Hãy mở hoặc tạo XML trước.");
        }

        void RequireAdmin()
        {
            Ui.Require(admin, "Chỉ quản trị viên được sửa dữ liệu XML.");
        }

        void DisplayFile(string path)
        {
            var data = XmlService.Search(path, "");
            xmlPath = path;
            xmlSearch.Clear();
            advancedXPath.Clear();
            xmlStatus.Text = "Đang mở • " + Path.GetFileName(path) + "     |     " + data.Rows.Count
                + " sản phẩm";
            xmlGrid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            Ui.Bind(xmlGrid, data);
            xmlGrid.ClearSelection();
        }

        string SelectedCode()
        {
            RequireFile();
            Ui.Require(
                xmlGrid.Columns.Contains("MaSP") && xmlGrid.SelectedRows.Count == 1,
                "Nhấn Tìm XPath để xem danh sách, sau đó chọn một dòng mỹ phẩm.");
            return Convert.ToString(xmlGrid.SelectedRows[0].Cells["MaSP"].Value);
        }

        void AddProduct()
        {
            RequireAdmin();
            RequireFile();
            using (var dialog = new XmlProductDialog(
                null,
                product => ProductXmlStore.ThemSanPham(xmlPath, product)))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    DisplayFile(xmlPath);
            }
        }

        void EditProduct()
        {
            RequireAdmin();
            string code = SelectedCode();
            var current = ProductXmlStore.RequireProduct(ProductXmlStore.Load(xmlPath), code);
            using (var dialog = new XmlProductDialog(
                current,
                product => ProductXmlStore.SuaSanPham(xmlPath, code, product)))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    DisplayFile(xmlPath);
            }
        }

        void DeleteProduct()
        {
            RequireAdmin();
            string code = SelectedCode();
            if (MessageBox.Show(
                "Xóa " + code + " khỏi tệp XML? Dữ liệu SQL vẫn giữ nguyên.",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;
            ProductXmlStore.XoaSanPham(xmlPath, code);
            DisplayFile(xmlPath);
        }

        void NewXml()
        {
            RequireAdmin();
            using (var d = new SaveFileDialog
            {
                Filter = "XML|*.xml",
                FileName = "SanPhamMoi.xml"
            })
            {
                if (d.ShowDialog() != DialogResult.OK)
                    return;
                ProductXmlStore.Save(d.FileName, new XDocument(new XElement("DanhSachSanPham")));
                DisplayFile(d.FileName);
            }
        }

        void OpenXml()
        {
            using (var d = new OpenFileDialog
            {
                Filter = "XML|*.xml"
            })
            {
                if (d.ShowDialog() == DialogResult.OK)
                    DisplayFile(d.FileName);
            }
        }

        public void ExportProducts()
        {
            RequireAdmin();
            using (var d = new SaveFileDialog
            {
                Filter = "XML|*.xml",
                FileName = "SanPham.xml"
            })
            {
                if (d.ShowDialog() != DialogResult.OK)
                    return;
                var data = Db.Table("SELECT * FROM vw_SanPham ORDER BY MaSP");
                XmlService.ExportProducts(data, d.FileName);
                DisplayFile(d.FileName);
                MessageBox.Show("Đã xuất dữ liệu SQL sang XML.");
            }
        }

        void SearchXml()
        {
            RequireFile();
            xmlGrid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            var data = XmlService.Search(xmlPath, xmlSearch.Text.Trim());
            Ui.Bind(xmlGrid, data);
            xmlGrid.ClearSelection();
            xmlStatus.Text = Path.GetFileName(xmlPath) + "     |     Tìm thấy " + data.Rows.Count + " sản phẩm";
        }

        void ImportXml()
        {
            RequireAdmin();
            RequireFile();
            if (MessageBox.Show(
                "Nhập các mã mới, cập nhật thông tin và tồn kho theo XML cho mã đã có. Bạn có chắc chắn?",
                "Xác nhận nhập XML",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            int n = ProductImporter.ImportProducts(xmlPath);
            MessageBox.Show("Đã nhập/cập nhật " + n + " sản phẩm.");
        }

        void ViewXml()
        {
            RequireFile();
            ShowXmlEditor(false);
        }

        void EditXml()
        {
            RequireAdmin();
            RequireFile();
            ShowXmlEditor(true);
        }

        void ShowXmlEditor(bool edit)
        {
            using (var window = new Form
            {
                Text = edit ? "Chỉnh sửa nguồn XML" : "Xem nguồn XML",
                StartPosition = FormStartPosition.CenterParent,
                Size = new Size(900, 650),
                Font = new Font("Segoe UI", 10f),
                BackColor = Ui.Pale
            })
            {
                var box = new TextBox
                {
                    Dock = DockStyle.Fill,
                    Multiline = true,
                    ScrollBars = ScrollBars.Both,
                    WordWrap = false,
                    Font = new Font("Consolas", 11f),
                    Text = ProductXmlStore.Load(xmlPath).ToString(),
                    ReadOnly = !edit,
                    MaxLength = 20000000
                };
                var bar = Ui.Bar();
                if (edit)
                {
                    bar.Controls.Add(Ui.Button("Chèn sản phẩm mẫu", () => InsertExample(box), Ui.Info,
                        155));
                    bar.Controls.Add(
                        Ui.Button(
                            "Kiểm tra / lưu",
                            () =>
                            {
                                ProductXmlStore.SaveSource(xmlPath, box.Text);
                                window.DialogResult = DialogResult.OK;
                            },
                            Ui.Accent,
                            155));
                }
                bar.Controls.Add(Ui.Button("Đóng", window.Close, Ui.Info));
                window.Controls.Add(box);
                window.Controls.Add(bar);
                if (window.ShowDialog(this) == DialogResult.OK)
                    DisplayFile(xmlPath);
            }
        }

        static void InsertExample(TextBox box)
        {
            XDocument document;
            using (var input = new StringReader(box.Text))
            using (var reader = XmlReader.Create(input, ProductXmlStore.ReaderSettings()))
            {
                document = XDocument.Load(reader);
            }

            Ui.Require(document.Root.Name == "DanhSachSanPham", "Cần thẻ gốc DanhSachSanPham.");
            var next = 1;
            var codes = document.Root.Elements("SanPham").Select(node => (string)node.Element("MaSP")).ToList();
            while (codes.Contains("MP_NEW" + next))
                next++;
            document.Root.Add(
                new XElement(
                    "SanPham",
                    new XElement("MaSP", "MP_NEW" + next),
                    new XElement("TenSP", "Mỹ phẩm mới"),
                    new XElement("DanhMuc", "Chăm sóc da"),
                    new XElement("ThuongHieu", "Beauty"),
                    new XElement("DonGia", 100000),
                    new XElement("TonKho", 10),
                    new XElement(
                        "HanSuDung",
                        DateTime.Today.AddYears(1).ToString(
                            "yyyy-MM-dd",
                            System.Globalization.CultureInfo.InvariantCulture)),
                    new XElement("HoatDong", true)));
            box.Text = document.ToString();
        }

        void AdvancedSearch()
        {
            RequireFile();
            Ui.Require(
                advancedXPath.Text.Trim().Length > 0,
                "Nhập XPath, ví dụ /DanhSachSanPham/SanPham[DonGia > 200000]");
            var doc = ProductXmlStore.Load(xmlPath);
            var result = doc.XPathEvaluate(advancedXPath.Text.Trim());
            var data = new DataTable();
            data.Columns.Add("KetQua");
            var nodes = result as System.Collections.IEnumerable;
            if (nodes != null && !(result is string))
            {
                foreach (var node in nodes)
                    data.Rows.Add(Convert.ToString(node));
            }
            else
                data.Rows.Add(Convert.ToString(result));
            Ui.Bind(xmlGrid, data);
            xmlStatus.Text = Path.GetFileName(xmlPath) + "     |     Kết quả XPath nâng cao";
            xmlGrid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            xmlGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }
    }
}
