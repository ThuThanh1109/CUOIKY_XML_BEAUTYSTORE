using System;
using System.Data;
using System.Linq;

namespace BeautyStore_XML
{
    internal static class ProductImporter
    {
        private const string UpsertProduct = @"
            IF EXISTS (SELECT 1 FROM SanPham WHERE MaSP = @c)
                UPDATE SanPham
                SET TenSP = @n, MaDM = @d, ThuongHieu = @b, DonGia = @p,
                    TonKho = @s, HanSuDung = @h, HoatDong = @a
                WHERE MaSP = @c
            ELSE
                INSERT SanPham (MaSP, TenSP, MaDM, ThuongHieu, DonGia, TonKho, HanSuDung, HoatDong)
                VALUES (@c, @n, @d, @b, @p, @s, @h, @a)";

        // Chỉ thêm hoặc cập nhật theo mã. Sản phẩm vắng trong XML vẫn còn trong SQL.
        public static int ImportProducts(string path)
        {
            var nodes = ProductXmlStore.Load(path).Root.Elements("SanPham").ToList();
            using (var connection = Db.Open())
            using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    foreach (var product in nodes)
                    {
                        string categoryName = (string)product.Element("DanhMuc");
                        int categoryId = Convert.ToInt32(
                            Db.Scalar(
                                connection,
                                transaction,
                                "SELECT MaDM FROM DanhMuc WHERE TenDM=@n",
                                Db.P("@n", categoryName)) ?? 0);
                        if (categoryId == 0)
                        {
                            categoryId = Convert.ToInt32(Db.Scalar(
                                connection, transaction,
                                "INSERT DanhMuc(TenDM) OUTPUT INSERTED.MaDM VALUES(@n)",
                                Db.P("@n", categoryName)));
                        }
                        Db.Exec(
                            connection,
                            transaction,
                            UpsertProduct,
                            Db.P("@c", ((string)product.Element("MaSP")).Trim()),
                            Db.P("@n", (string)product.Element("TenSP")),
                            Db.P("@d", categoryId),
                            Db.P("@b", (string)product.Element("ThuongHieu")),
                            Db.P("@p", (decimal)product.Element("DonGia")),
                            Db.P("@s", (int)product.Element("TonKho")),
                            Db.P("@h", ((DateTime)product.Element("HanSuDung")).Date),
                            Db.P("@a", (bool)product.Element("HoatDong")));
                    }
                    transaction.Commit();
                    return nodes.Count;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}
