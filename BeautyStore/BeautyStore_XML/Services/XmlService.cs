using System;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace BeautyStore_XML
{
    static class XmlService
    {
        static string Report(string n)
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", n);
        }

        static string Date(object o)
        {
            return Convert.ToDateTime(o).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        static XElement Product(DataRow r)
        {
            return new XElement(
                "SanPham",
                new XElement("MaSP", r["MaSP"]),
                new XElement("TenSP", r["TenSP"]),
                new XElement("DanhMuc", r["TenDM"]),
                new XElement("ThuongHieu", r["ThuongHieu"]),
                new XElement("DonGia", r.Field<decimal>("DonGia")),
                new XElement("TonKho", r["TonKho"]),
                new XElement("HanSuDung", Date(r["HanSuDung"])),
                new XElement("HoatDong", r.Field<bool>("HoatDong")));
        }

        public static void ExportProducts(DataTable data, string path)
        {
            var products = data.AsEnumerable().Select(Product);
            ProductXmlStore.Save(path, new XDocument(new XElement("DanhSachSanPham", products)));
        }

        // Tạo chuỗi XPath an toàn ngay cả khi từ khóa có cả hai loại dấu nháy.
        static string Literal(string s)
        {
            if (!s.Contains("'"))
                return "'" + s + "'";
            if (!s.Contains("\""))
                return "\"" + s + "\"";
            return "concat(" + string.Join(",\"'\",", s.Split('\'').Select(x => "'" + x + "'")) + ")";
        }

        public static DataTable Search(string path, string keyword)
        {
            var doc = ProductXmlStore.Load(path);
            var dt = new DataTable();
            foreach (string n in new[]
            {
                "MaSP",
                "TenSP",
                "DanhMuc",
                "ThuongHieu",
                "DonGia",
                "TonKho",
                "HanSuDung",
                "HoatDong"
            })
                dt.Columns.Add(n);
            string xpath = "/DanhSachSanPham/SanPham";
            if (keyword.Length > 0)
            {
                const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZÀÁẢÃẠĂẰẮẲẴẶÂẦẤẨẪẬĐÈÉẺẼẸÊỀẾỂỄỆÌÍỈĨỊÒÓỎÕỌÔỒỐỔỖỘƠỜỚỞỠỢÙÚỦŨỤƯỪỨỬỮỰỲÝỶỸỴ",
                    lower = "abcdefghijklmnopqrstuvwxyzàáảãạăằắẳẵặâầấẩẫậđèéẻẽẹêềếểễệìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵ";
                string a = Literal(keyword.ToLowerInvariant());
                xpath += "[contains(translate(TenSP,'" + upper + "','" + lower + "')," + a
                    + ") or contains(translate(MaSP,'" + upper + "','" + lower + "')," + a + ")]";
            }

            foreach (var p in doc.XPathSelectElements(xpath))
                dt.Rows.Add(dt.Columns.Cast<DataColumn>().Select(c => (object)(string)p.Element(c.ColumnName)).ToArray());
            return dt;
        }

        static XElement Row(string name, DataRow r)
        {
            return new XElement(
                name,
                r.Table.Columns.Cast<DataColumn>().Select(
                    c => new XElement(
                        c.ColumnName,
                        r[c] is DateTime ? ((DateTime)r[c]).ToString(
                            "yyyy-MM-dd HH:mm:ss",
                            CultureInfo.InvariantCulture) : r[c])));
        }

        public static void Invoice(DataTable h, DataTable lines, string path)
        {
            var root = Row("HoaDon", h.Rows[0]);
            root.Add(new XElement("ChiTiet", lines.AsEnumerable().Select(r => Row("Dong", r))));
            new XDocument(root).Save(path);
            Transform(path, "HoaDon.xslt", Path.ChangeExtension(path, "html"));
        }

        public static void Revenue(DataTable d, DateTime from, DateTime to, string path)
        {
            new XDocument(
                new XElement(
                    "BaoCao",
                    new XAttribute("TuNgay", Date(from)),
                    new XAttribute("DenNgay", Date(to)),
                    d.AsEnumerable().Select(r => Row("Dong", r)))).Save(path);
            Transform(path, "DoanhThu.xslt", Path.ChangeExtension(path, "html"));
        }

        public static void Transform(string path, string stylesheet, string output)
        {
            var t = new XslCompiledTransform();
            using (var r = XmlReader.Create(Report(stylesheet), ProductXmlStore.ReaderSettings()))
                t.Load(r, XsltSettings.Default, null);
            using (var r = XmlReader.Create(path, ProductXmlStore.ReaderSettings()))
            using (var w = XmlWriter.Create(output, t.OutputSettings))
            {
                var args = new XsltArgumentList();
                string full = Path.GetFullPath(path);
                string outDir = Path.GetDirectoryName(Path.GetFullPath(output)) + Path.DirectorySeparatorChar;
                args.AddParam("xmlFile", "", new Uri(outDir).MakeRelativeUri(new Uri(full)).ToString());
                t.Transform(r, args, w);
            }

            OpenReport(output);
        }

        static void OpenReport(string output)
        {
            System.Windows.Forms.MessageBox.Show("Đã tạo báo cáo: " + output);
            try
            {
                Process.Start(new ProcessStartInfo(output)
                {
                    UseShellExecute = true
                });
            }
            catch (Exception error)
            {
                System.Windows.Forms.MessageBox.Show("Không mở được trình duyệt. " + error.Message);
            }
        }
    }
}
