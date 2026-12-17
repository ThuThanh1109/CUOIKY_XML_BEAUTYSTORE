using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace BeautyStore_XML
{
    // Dùng cùng lớp nghiệp vụ với ứng dụng, trên tệp tạm và không truy cập SQL.
    internal static class XmlTests
    {
        private static void Check(bool ok, string label)
        {
            if (!ok) throw new Exception(label);
            Console.WriteLine("PASS  " + label);
        }

        private static void ExpectRejected(string path, Action change, string label)
        {
            byte[] original = File.ReadAllBytes(path);
            bool failed = false;
            try { change(); }
            catch (InvalidOperationException) { failed = true; }
            catch (InvalidDataException) { failed = true; }
            Check(failed && original.SequenceEqual(File.ReadAllBytes(path)), label);
        }

        private static int Main()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "test.xml");
            try
            {
                ProductXmlStore.Save(path, new XDocument(new XElement("DanhSachSanPham")));
                Check(!ProductXmlStore.Load(path).Root.HasElements, "Create empty XML");

                var product = new XElement("SanPham",
                    new XElement("MaSP", "TEST01"),
                    new XElement("TenSP", "Sữa rửa mặt & dưỡng ẩm"),
                    new XElement("DanhMuc", "Chăm sóc da"),
                    new XElement("ThuongHieu", "Beauty"),
                    new XElement("DonGia", 150000),
                    new XElement("TonKho", 4),
                    new XElement("HanSuDung", "2030-06-30"),
                    new XElement("HoatDong", true));

                ProductXmlStore.ThemSanPham(path, product);
                Check(XmlService.Search(path, "sữa").Rows.Count == 1, "Add and search with XPath");
                var other = new XElement(product);
                other.SetElementValue("MaSP", "test01");
                ExpectRejected(path, () => ProductXmlStore.ThemSanPham(path, other), "Duplicate ID");
                product.SetElementValue("TonKho", 7);
                ProductXmlStore.SuaSanPham(path, "TEST01", product);
                Check((int)ProductXmlStore.Load(path).Root.Element("SanPham").Element("TonKho") == 7, "Edit");
                product.SetElementValue("TonKho", -1);
                ExpectRejected(path, () => ProductXmlStore.SuaSanPham(path, "TEST01", product),
                    "Reject invalid stock and keep original file");
                ExpectRejected(path, () => ProductXmlStore.XoaSanPham(path, "INVALID"), "Missing ID");
                ProductXmlStore.XoaSanPham(path, "TEST01");
                Check(!ProductXmlStore.Load(path).Root.HasElements, "Delete");
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
                return 1;
            }
        }
    }
}
