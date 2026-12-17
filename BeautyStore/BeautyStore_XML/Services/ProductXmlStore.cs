using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;

namespace BeautyStore_XML
{
    // Các thao tác ở đây chỉ thay đổi tệp XML. Không có lệnh ghi SQL.
    internal static class ProductXmlStore
    {
        public static XDocument Load(string path)
        {
            using (var reader = XmlReader.Create(path, ReaderSettings()))
            {
                var document = XDocument.Load(reader, LoadOptions.SetLineInfo);
                Validate(document);
                return document;
            }
        }

        public static XmlReaderSettings ReaderSettings()
        {
            return new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                MaxCharactersInDocument = 20000000
            };
        }

        public static void Validate(XDocument document)
        {
            if (document.Root == null || document.Root.Name != "DanhSachSanPham")
                throw new InvalidDataException("Cần tệp có thẻ gốc DanhSachSanPham.");

            string schema = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", "SanPham.xsd");
            var schemas = new XmlSchemaSet { XmlResolver = null };
            using (var reader = XmlReader.Create(schema, ReaderSettings()))
                schemas.Add(null, reader);

            // XSD kiểm tra thứ tự các thẻ, giá, tồn kho, hạn dùng và kiểu dữ liệu.
            document.Validate(schemas, (sender, error) =>
            {
                throw new InvalidDataException("XML không hợp lệ theo XSD. " + error.Message);
            });

            // Tránh trùng mã khi nhập vào SQL Server không phân biệt hoa/thường.
            var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var product in document.Root.Elements("SanPham"))
            {
                string code = GetCode(product);
                if (!codes.Add(code))
                    throw new InvalidDataException("Trùng mã mỹ phẩm " + code + ".");
            }
        }

        public static void ThemSanPham(string path, XElement product)
        {
            var document = Load(path);
            string code = GetCode(product);
            if (Find(document, code) != null)
                throw new InvalidOperationException("Mã " + code + " đã có trong tệp.");

            document.Root.Add(new XElement(product));
            Save(path, document);
        }

        public static void SuaSanPham(string path, string code, XElement product)
        {
            var document = Load(path);
            var current = RequireProduct(document, code);
            if (GetCode(current) != GetCode(product))
                throw new InvalidOperationException("Không được đổi mã khi sửa mỹ phẩm.");

            current.ReplaceWith(new XElement(product));
            Save(path, document);
        }

        public static void XoaSanPham(string path, string code)
        {
            var document = Load(path);
            var current = RequireProduct(document, code);
            current.Remove();
            Save(path, document);
        }

        public static XElement RequireProduct(XDocument document, string code)
        {
            var product = Find(document, code);
            if (product == null)
                throw new InvalidOperationException("Không tìm thấy mã " + code + ". Hãy tải lại XML.");
            return product;
        }

        private static XElement Find(XDocument document, string code)
        {
            return document.Root.Elements("SanPham").FirstOrDefault(product =>
                string.Equals(GetCode(product), code.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        private static string GetCode(XElement product)
        {
            string code = (string)product.Element("MaSP");
            if (string.IsNullOrWhiteSpace(code))
                throw new InvalidDataException("Mã mỹ phẩm không được để trống.");
            return code.Trim();
        }

        public static void SaveSource(string path, string source)
        {
            using (var text = new StringReader(source))
            using (var reader = XmlReader.Create(text, ReaderSettings()))
                Save(path, XDocument.Load(reader));
        }

        // Kiểm tra trước khi ghi. Tệp cũ vẫn còn nếu dữ liệu sai hoặc ghi tệp tạm thất bại.
        public static void Save(string path, XDocument document)
        {
            Validate(document);
            string target = Path.GetFullPath(path);
            string temporary = target + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                document.Declaration = new XDeclaration("1.0", "utf-8", null);
                document.Save(temporary);
                if (File.Exists(target))
                    File.Replace(temporary, target, null);
                else
                    File.Move(temporary, target);
            }
            finally
            {
                if (File.Exists(temporary))
                    File.Delete(temporary);
            }
        }
    }
}
